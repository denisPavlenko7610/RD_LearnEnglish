using System;
using System.Globalization;
using System.Linq;
using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class StoryProgressSession
	{
		private readonly StoryContentCatalog _catalog;
		private readonly IStoryProgressRepository _repository;
		private readonly IClock _clock;
		private StoryProgressDocument _progress;
		private StoryProgressDocument _pendingSave;
		private int _pendingEpisodeIndex;
		private bool _pendingAtCompletion;
		private int _currentEpisodeIndex;

		public StoryDefinition[] Stories => _catalog.AvailableStories.Select(story => story.Copy()).ToArray();
		public StoryDefinition CurrentStory { get; private set; }
		public StoryEpisodeDefinition CurrentEpisode => CurrentStory?.episodes[_currentEpisodeIndex];
		public int CurrentEpisodeIndex => _currentEpisodeIndex;
		public int CurrentEpisodeNumber => CurrentStory == null ? 0 : _currentEpisodeIndex + 1;
		public int CurrentEpisodeCount => CurrentStory?.episodes.Length ?? 0;
		public bool AtCompletion { get; private set; }
		public string SelectedChoiceId { get; private set; } = string.Empty;
		public bool CanGoPrevious => CurrentStory != null && _currentEpisodeIndex > 0 && !HasPendingSave;
		public bool HasPendingSave => _pendingSave != null;
		public bool WritesBlocked => _repository.WritesBlocked;

		public StoryProgressSession(
			StoryContentCatalog catalog,
			IStoryProgressRepository repository,
			StoryProgressDocument progress,
			IClock clock
		)
		{
			_catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
			_repository = repository ?? throw new ArgumentNullException(nameof(repository));
			_progress = progress?.Copy() ?? throw new ArgumentNullException(nameof(progress));
			_progress.Validate();
			_clock = clock ?? throw new ArgumentNullException(nameof(clock));
		}

		public StoryProgressEntry ProgressFor(string storyId) =>
			_progress.stories.SingleOrDefault(progress => progress.storyId == storyId)?.Copy();

		public void OpenStory(string storyId)
		{
			if (HasPendingSave)
				throw new InvalidOperationException("Retry the pending story progress save before opening another story.");

			var story = _catalog.FindStory(storyId);
			if (story == null)
				throw new ArgumentException("Story is not in the content catalog.", nameof(storyId));

			CurrentStory = story.Copy();
			var progress = ProgressFor(storyId);
			int resumeIndex = progress == null || progress.completed
				? 0
				: Array.FindIndex(CurrentStory.episodes, episode => episode.id == progress.resumeEpisodeId);
			_currentEpisodeIndex = resumeIndex < 0 ? 0 : resumeIndex;
			AtCompletion = false;
			SelectedChoiceId = string.Empty;
		}

		public void CloseStory()
		{
			if (HasPendingSave)
				throw new InvalidOperationException("Retry the pending story progress save before leaving the reader.");

			CurrentStory = null;
			_currentEpisodeIndex = 0;
			AtCompletion = false;
			SelectedChoiceId = string.Empty;
		}

		public void SelectChoice(string choiceId)
		{
			var episode = CurrentEpisode ?? throw new InvalidOperationException("No story is open.");
			if (episode.choices.All(choice => choice.id != choiceId))
				throw new ArgumentException("Story choice is not part of the current episode.", nameof(choiceId));

			SelectedChoiceId = choiceId;
		}

		public async Awaitable ContinueAsync()
		{
			EnsureStoryOpen();
			if (HasPendingSave)
				throw new InvalidOperationException("Retry the pending story progress save first.");

			if (AtCompletion)
			{
				await ReplayAsync();
				return;
			}

			bool atCompletion = _currentEpisodeIndex == CurrentStory.episodes.Length - 1;
			int targetIndex = atCompletion ? _currentEpisodeIndex : _currentEpisodeIndex + 1;
			string targetEpisodeId = atCompletion ? CurrentStory.episodes[0].id : CurrentStory.episodes[targetIndex].id;
			var candidate = _progress.Copy();
			var record = GetOrCreateProgress(candidate, CurrentStory.id);
			record.resumeEpisodeId = targetEpisodeId;
			record.lastReadUtc = UtcNowString();
			if (atCompletion)
			{
				record.completed = true;
				if (string.IsNullOrEmpty(record.completedUtc))
					record.completedUtc = record.lastReadUtc;
			}

			await SaveNavigationAsync(candidate, targetIndex, atCompletion);
		}

		public async Awaitable PreviousAsync()
		{
			EnsureStoryOpen();
			if (HasPendingSave)
				throw new InvalidOperationException("Retry the pending story progress save first.");
			if (_currentEpisodeIndex == 0)
				return;

			int targetIndex = _currentEpisodeIndex - 1;
			var candidate = _progress.Copy();
			var record = GetOrCreateProgress(candidate, CurrentStory.id);
			record.resumeEpisodeId = CurrentStory.episodes[targetIndex].id;
			record.lastReadUtc = UtcNowString();
			await SaveNavigationAsync(candidate, targetIndex, false);
		}

		public async Awaitable ReplayAsync()
		{
			EnsureStoryOpen();
			if (HasPendingSave)
				throw new InvalidOperationException("Retry the pending story progress save first.");

			var candidate = _progress.Copy();
			var record = GetOrCreateProgress(candidate, CurrentStory.id);
			record.resumeEpisodeId = CurrentStory.episodes[0].id;
			record.lastReadUtc = UtcNowString();
			await SaveNavigationAsync(candidate, 0, false);
		}

		public async Awaitable RetryPendingSaveAsync()
		{
			if (_pendingSave == null)
				throw new InvalidOperationException("There is no story progress save to retry.");

			var snapshot = _pendingSave.Copy();
			await _repository.SaveAsync(snapshot);
			_progress = snapshot;
			_currentEpisodeIndex = _pendingEpisodeIndex;
			AtCompletion = _pendingAtCompletion;
			_pendingSave = null;
			SelectedChoiceId = string.Empty;
		}

		private async Awaitable SaveNavigationAsync(
			StoryProgressDocument candidate,
			int targetEpisodeIndex,
			bool atCompletion
		)
		{
			candidate.Validate();
			if (_repository.WritesBlocked)
			{
				_progress = candidate;
				_currentEpisodeIndex = targetEpisodeIndex;
				AtCompletion = atCompletion;
				SelectedChoiceId = string.Empty;
				return;
			}

			_pendingSave = candidate.Copy();
			_pendingEpisodeIndex = targetEpisodeIndex;
			_pendingAtCompletion = atCompletion;
			await _repository.SaveAsync(_pendingSave.Copy());
			_progress = _pendingSave;
			_currentEpisodeIndex = targetEpisodeIndex;
			AtCompletion = atCompletion;
			_pendingSave = null;
			SelectedChoiceId = string.Empty;
		}

		private void EnsureStoryOpen()
		{
			if (CurrentStory == null)
				throw new InvalidOperationException("No story is open.");
		}

		private static StoryProgressEntry GetOrCreateProgress(StoryProgressDocument document, string storyId)
		{
			var record = document.stories.SingleOrDefault(progress => progress.storyId == storyId);
			if (record != null)
				return record;

			record = new StoryProgressEntry { storyId = storyId };
			document.stories = document.stories.Append(record).ToArray();
			return record;
		}

		private string UtcNowString() =>
			_clock.UtcNow.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture);
	}
}