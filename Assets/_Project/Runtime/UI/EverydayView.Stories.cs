using System;
using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	public sealed partial class EverydayView
	{
		private const int StoryPageSize = 6;
		private const int StoryGlossRowCount = 8;
		private const int StoryChoiceButtonCount = 3;
		private StoryProgressSession _storyProgress;
		private int _storyLibraryPage;

		private void BindStoryUi()
		{
			B("storiesButton").text = T("storiesButton");
			B("storiesButton").clicked += OpenStoryLibrary;
			B("storiesButton").SetEnabled(_storyProgress != null);
			B("storyLibraryBack").clicked += BackFromStoryScreen;
			B("storyLibraryPrevious").text = T("storyLibraryPrevious");
			B("storyLibraryPrevious").clicked += () => MoveStoryLibraryPage(-1);
			B("storyLibraryNext").text = T("storyLibraryNext");
			B("storyLibraryNext").clicked += () => MoveStoryLibraryPage(1);
			B("storyPrevious").text = T("storyPrevious");
			B("storyPrevious").clicked += PreviousStoryEpisode;
			B("storyAdvance").clicked += ContinueStory;
			B("storyRetry").text = T("storyRetry");
			B("storyRetry").clicked += RetryStoryProgressSave;
			B("storyAudio").text = T("storyAudio");
			B("storyAudio").clicked += PlayStoryAudio;
			L("storyScreenTitle").text = T("storiesButton");
			L("storyLibraryNote").text = T("storyLibraryNote");
			L("storyLibraryEmpty").text = T("storyLibraryEmpty");
			L("storyProgressWarning").text = T("storyProgressReadOnly");
			L("storyGlossaryTitle").text = T("storyGlossaryTitle");
			L("storyChoicePrompt").text = T("storyChoicePrompt");

			for (int i = 0; i < StoryPageSize; i++)
			{
				int index = i;
				B(StoryCardOpenName(index)).clicked += () => OpenStoryCard(index);
			}

			for (int i = 0; i < StoryGlossRowCount; i++)
			{
				Show(StoryGlossRowName(i), false);
			}

			for (int i = 0; i < StoryChoiceButtonCount; i++)
			{
				int index = i;
				B(StoryChoiceButtonName(index)).clicked += () => SelectStoryChoice(index);
			}
		}

		private void OpenStoryLibrary()
		{
			if (_busy || _storyProgress == null || _session.CheckpointUnavailable || _storyProgress.HasPendingSave)
				return;

			StopWordSpeech();
			_listeningPlayback?.Stop();
			_settingsOpen = false;
			_vocabularyOpen = false;
			_personalVocabularyOpen = false;
			_placementOpen = false;
			Show(Ui.homeScreen, false);
			Show(Ui.vocabularyScreen, false);
			Show(Ui.personalVocabularyScreen, false);
			Show(Ui.placementScreen, false);
			Show(Ui.lessonScreen, false);
			Show(Ui.settingsScreen, false);
			Show("storyScreen", true);
			Show("storyLibrary", true);
			Show("storyReader", false);
			_storyLibraryPage = 0;
			UpdateStoryLibrary();
		}

		private void BackFromStoryScreen()
		{
			if (_busy || _storyProgress == null || _storyProgress.HasPendingSave)
				return;

			StopWordSpeech();
			_listeningPlayback?.Stop();
			if (_storyProgress.CurrentStory != null)
			{
				_storyProgress.CloseStory();
				Show("storyReader", false);
				Show("storyLibrary", true);
				UpdateStoryLibrary();
				return;
			}

			Show("storyScreen", false);
			ShowHome();
		}

		private void UpdateStoryLibrary()
		{
			if (_storyProgress == null)
				return;

			var stories = _storyProgress.Stories;
			int pages = Math.Max(1, (stories.Length + StoryPageSize - 1) / StoryPageSize);
			_storyLibraryPage = Math.Clamp(_storyLibraryPage, 0, pages - 1);
			bool hasStories = stories.Length > 0;
			Show("storyLibraryEmpty", !hasStories);
			Show("storyLibraryPager", stories.Length > StoryPageSize);
			L("storyLibraryPage").text = T("storyLibraryPage", _storyLibraryPage + 1, pages);
			B("storyLibraryPrevious").SetEnabled(!_busy && hasStories && _storyLibraryPage > 0);
			B("storyLibraryNext").SetEnabled(!_busy && hasStories && _storyLibraryPage < pages - 1);
			B("storyLibraryBack").text = T("storyLibraryBack");
			B("storyLibraryBack").SetEnabled(!_busy && !_storyProgress.HasPendingSave);
			Show("storyProgressWarning", _storyProgress.WritesBlocked);

			for (int i = 0; i < StoryPageSize; i++)
			{
				int storyIndex = _storyLibraryPage * StoryPageSize + i;
				bool visible = storyIndex < stories.Length;
				Show(StoryCardName(i), visible);
				if (!visible)
					continue;

				var story = stories[storyIndex];
				var progress = _storyProgress.ProgressFor(story.id);
				L(StoryCardTitleName(i)).text = story.title;
				L(StoryCardLevelName(i)).text = T("storyIntendedLevel", story.level);
				L(StoryCardProgressName(i)).text = StoryProgressLabel(story, progress);
				B(StoryCardOpenName(i)).text = T(progress?.completed == true
					? "storyReadAgain"
					: progress == null ? "storyOpen" : "storyContinue");
				B(StoryCardOpenName(i)).SetEnabled(!_busy && !_storyProgress.HasPendingSave);
			}
		}

		private string StoryProgressLabel(StoryDefinition story, StoryProgressEntry progress)
		{
			if (progress == null)
				return T("storyNotStarted");
			if (progress.completed)
				return T("storyCompleted");

			int episodeIndex = Array.FindIndex(story.episodes, episode => episode.id == progress.resumeEpisodeId);
			return T("storyContinueAtEpisode", Math.Max(1, episodeIndex + 1));
		}

		private void MoveStoryLibraryPage(int direction)
		{
			if (_busy || _storyProgress == null)
				return;

			_storyLibraryPage += direction;
			UpdateStoryLibrary();
		}

		private void OpenStoryCard(int cardIndex)
		{
			if (_busy || _storyProgress == null || _storyProgress.HasPendingSave)
				return;

			int storyIndex = _storyLibraryPage * StoryPageSize + cardIndex;
			var stories = _storyProgress.Stories;
			if (storyIndex < 0 || storyIndex >= stories.Length)
				return;

			try
			{
				_storyProgress.OpenStory(stories[storyIndex].id);
				_listeningPlayback?.Stop();
				Show("storyLibrary", false);
				Show("storyReader", true);
				RenderStoryReader();
			}
			catch (Exception error)
			{
				Debug.LogWarning("Story could not be opened: " + error.Message);
				L("storyLibraryEmpty").text = T("storyOpenError");
				Show("storyLibraryEmpty", true);
			}
		}

		private void RenderStoryReader()
		{
			if (_storyProgress?.CurrentStory == null || _storyProgress.CurrentEpisode == null)
				return;

			var story = _storyProgress.CurrentStory;
			var episode = _storyProgress.CurrentEpisode;
			L("storyReaderTitle").text = story.title;
			L("storyReaderLevel").text = T("storyIntendedLevel", story.level);
			L("storyEpisodeCounter").text = T(
				"storyEpisodeCounter",
				_storyProgress.CurrentEpisodeNumber,
				_storyProgress.CurrentEpisodeCount
			);
			L("storyEpisodeText").text = episode.text;
			L("storyReaderStatus").text = StoryReaderStatus(story);
			Show("storyProgressWarning", _storyProgress.WritesBlocked);
			Show("storyGlossary", episode.glosses.Length > 0);

			for (int i = 0; i < StoryGlossRowCount; i++)
			{
				bool visible = i < episode.glosses.Length;
				Show(StoryGlossRowName(i), visible);
				if (!visible)
					continue;

				L(StoryGlossTermName(i)).text = episode.glosses[i].term;
				L(StoryGlossMeaningName(i)).text = episode.glosses[i].meaning;
			}

			Show("storyChoiceSection", episode.choices.Length > 0);
			for (int i = 0; i < StoryChoiceButtonCount; i++)
			{
				var choiceButton = B(StoryChoiceButtonName(i));
				bool visible = i < episode.choices.Length;
				Show(StoryChoiceButtonName(i), visible);
				if (!visible)
					continue;

				var choice = episode.choices[i];
				choiceButton.text = choice.text;
				choiceButton.SetEnabled(!_busy && !_storyProgress.HasPendingSave);
				choiceButton.EnableInClassList(Selected, choice.id == _storyProgress.SelectedChoiceId);
			}

			bool hasAudio = !string.IsNullOrEmpty(episode.audioId);
			bool audioAvailable = _listeningPlayback?.IsAvailable == true;
			Show("storyAudio", hasAudio);
			Show("storyAudioNote", hasAudio && !audioAvailable);
			L("storyAudioNote").text = T("storyAudioUnavailable");
			B("storyAudio").SetEnabled(hasAudio && audioAvailable && !_busy);
			B("storyPrevious").SetEnabled(_storyProgress.CanGoPrevious && !_busy);
			B("storyAdvance").text = T(_storyProgress.AtCompletion
				? "storyReadAgain"
				: _storyProgress.CurrentEpisodeIndex == _storyProgress.CurrentEpisodeCount - 1
					? "storyFinish"
					: "storyNextEpisode");
			B("storyAdvance").SetEnabled(!_busy && !_storyProgress.HasPendingSave);
			Show("storyRetry", _storyProgress.HasPendingSave);
			B("storyRetry").SetEnabled(!_busy && _storyProgress.HasPendingSave);
			B("storyLibraryBack").text = T("storyReaderBack");
			B("storyLibraryBack").SetEnabled(!_busy && !_storyProgress.HasPendingSave);
		}

		private string StoryReaderStatus(StoryDefinition story)
		{
			if (_storyProgress.HasPendingSave)
				return T("storyProgressSaveFailed");
			if (_storyProgress.WritesBlocked)
				return T("storyProgressReadOnly");
			if (_storyProgress.AtCompletion)
				return T("storyCompleteStatus");
			return _storyProgress.ProgressFor(story.id)?.completed == true ? T("storyCompleted") : string.Empty;
		}

		private void SelectStoryChoice(int choiceIndex)
		{
			var episode = _storyProgress?.CurrentEpisode;
			if (_busy || episode == null || choiceIndex < 0 || choiceIndex >= episode.choices.Length)
				return;

			_storyProgress.SelectChoice(episode.choices[choiceIndex].id);
			RenderStoryReader();
		}

		private async void ContinueStory()
		{
			if (_busy || _storyProgress?.CurrentStory == null || _storyProgress.HasPendingSave)
				return;

			_busy = true;
			RenderStoryReader();
			try
			{
				await _storyProgress.ContinueAsync();
			}
			catch (Exception error)
			{
				Debug.LogWarning("Story progress could not be saved: " + error.Message);
			}
			finally
			{
				if (this)
				{
					_busy = false;
					RenderStoryReader();
				}
			}
		}

		private async void PreviousStoryEpisode()
		{
			if (_busy || _storyProgress?.CurrentStory == null || !_storyProgress.CanGoPrevious)
				return;

			_busy = true;
			RenderStoryReader();
			try
			{
				await _storyProgress.PreviousAsync();
			}
			catch (Exception error)
			{
				Debug.LogWarning("Previous story episode could not be saved: " + error.Message);
			}
			finally
			{
				if (this)
				{
					_busy = false;
					RenderStoryReader();
				}
			}
		}

		private async void RetryStoryProgressSave()
		{
			if (_busy || _storyProgress?.HasPendingSave != true)
				return;

			_busy = true;
			RenderStoryReader();
			try
			{
				await _storyProgress.RetryPendingSaveAsync();
			}
			catch (Exception error)
			{
				Debug.LogWarning("Story progress retry failed: " + error.Message);
			}
			finally
			{
				if (this)
				{
					_busy = false;
					RenderStoryReader();
				}
			}
		}

		private void PlayStoryAudio()
		{
			string audioId = _storyProgress?.CurrentEpisode?.audioId;
			if (string.IsNullOrEmpty(audioId) || _listeningPlayback == null)
				return;

			if (_listeningPlayback.Play(audioId) != AudioPlaybackResult.Started)
			{
				Show("storyAudioNote", true);
				L("storyAudioNote").text = T("storyAudioUnavailable");
			}
		}

		private static string StoryCardName(int index) => "storyCard" + index;
		private static string StoryCardTitleName(int index) => "storyCardTitle" + index;
		private static string StoryCardLevelName(int index) => "storyCardLevel" + index;
		private static string StoryCardProgressName(int index) => "storyCardProgress" + index;
		private static string StoryCardOpenName(int index) => "storyCardOpen" + index;
		private static string StoryGlossRowName(int index) => "storyGlossRow" + index;
		private static string StoryGlossTermName(int index) => "storyGlossTerm" + index;
		private static string StoryGlossMeaningName(int index) => "storyGlossMeaning" + index;
		private static string StoryChoiceButtonName(int index) => "storyChoice" + index;
	}
}