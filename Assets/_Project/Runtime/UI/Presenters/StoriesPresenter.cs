using System;
using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal sealed class StoriesPresenter
	{
		private readonly EverydayView _view;

		internal StoriesPresenter(EverydayView view)
		{
			_view = view;
		}

		private const int StoryPageSize = 6;
		private const int StoryGlossRowCount = 8;
		private const int StoryChoiceButtonCount = 3;
		internal StoryProgressSession StoryProgressSession { get; set; }
		private int _storyLibraryPage;

		internal void BindStoryUi()
		{
			_view.B("storiesButton").clicked += OpenStoryLibrary;
			_view.B("storiesButton").SetEnabled(StoryProgressSession != null);
			_view.B("storyLibraryBack").clicked += BackFromStoryScreen;
			_view.B("storyLibraryPrevious").text = _view.T("storyLibraryPrevious");
			_view.B("storyLibraryPrevious").clicked += () => MoveStoryLibraryPage(-1);
			_view.B("storyLibraryNext").text = _view.T("storyLibraryNext");
			_view.B("storyLibraryNext").clicked += () => MoveStoryLibraryPage(1);
			_view.B("storyPrevious").text = _view.T("storyPrevious");
			_view.B("storyPrevious").clicked += PreviousStoryEpisode;
			_view.B("storyAdvance").clicked += ContinueStory;
			_view.B("storyRetry").text = _view.T("storyRetry");
			_view.B("storyRetry").clicked += RetryStoryProgressSave;
			_view.L("storyScreenTitle").text = _view.T("storiesButton");
			_view.L("storyLibraryNote").text = _view.T("storyLibraryNote");
			_view.L("storyLibraryEmpty").text = _view.T("storyLibraryEmpty");
			_view.L("storyProgressWarning").text = _view.T("storyProgressReadOnly");
			_view.L("storyGlossaryTitle").text = _view.T("storyGlossaryTitle");
			_view.L("storyChoicePrompt").text = _view.T("storyChoicePrompt");

			for (int i = 0; i < StoryPageSize; i++)
			{
				int index = i;
				_view.B(StoryCardOpenName(index)).clicked += () => OpenStoryCard(index);
			}

			for (int i = 0; i < StoryGlossRowCount; i++)
			{
				_view.Show(StoryGlossRowName(i), false);
			}

			for (int i = 0; i < StoryChoiceButtonCount; i++)
			{
				int index = i;
				_view.B(StoryChoiceButtonName(index)).clicked += () => SelectStoryChoice(index);
			}
		}

		private void OpenStoryLibrary()
		{
			if (_view.Busy || StoryProgressSession == null || _view.Session.CheckpointUnavailable ||
				StoryProgressSession.HasPendingSave)
				return;

			_view.SettingsOpen = false;
			_view.VocabularyPresenter.VocabularyOpen = false;
			_view.PersonalVocabularyPresenter.PersonalVocabularyOpen = false;
			_view.PlacementPresenter.PlacementOpen = false;
			_view.Show(EverydayUi.homeScreen, false);
			_view.Show(EverydayUi.vocabularyScreen, false);
			_view.Show(EverydayUi.personalVocabularyScreen, false);
			_view.Show(EverydayUi.placementScreen, false);
			_view.Show(EverydayUi.lessonScreen, false);
			_view.Show(EverydayUi.settingsScreen, false);
			_view.Show("storyScreen", true);
			_view.Show("storyLibrary", true);
			_view.Show("storyReader", false);
			_storyLibraryPage = 0;
			UpdateStoryLibrary();
		}

		internal void BackFromStoryScreen()
		{
			if (_view.Busy || StoryProgressSession == null || StoryProgressSession.HasPendingSave)
				return;

			if (StoryProgressSession.CurrentStory != null)
			{
				CloseReader();
				UpdateStoryLibrary();
				return;
			}

			_view.Show("storyScreen", false);
			_view.ShowHome();
		}

		internal void CloseReader()
		{
			if (StoryProgressSession?.CurrentStory == null || StoryProgressSession.HasPendingSave)
				return;

			StoryProgressSession.CloseStory();
			_view.Show("storyReader", false);
			_view.Show("storyLibrary", true);
		}

		private void UpdateStoryLibrary()
		{
			if (StoryProgressSession == null)
				return;

			var stories = StoryProgressSession.Stories;
			int pages = Math.Max(1, (stories.Length + StoryPageSize - 1) / StoryPageSize);
			_storyLibraryPage = Math.Clamp(_storyLibraryPage, 0, pages - 1);
			bool hasStories = stories.Length > 0;
			_view.Show("storyLibraryEmpty", !hasStories);
			_view.Show("storyLibraryPager", stories.Length > StoryPageSize);
			_view.L("storyLibraryPage").text = _view.T("storyLibraryPage", _storyLibraryPage + 1, pages);
			_view.B("storyLibraryPrevious").SetEnabled(!_view.Busy && hasStories && _storyLibraryPage > 0);
			_view.B("storyLibraryNext").SetEnabled(!_view.Busy && hasStories && _storyLibraryPage < pages - 1);
			_view.B("storyLibraryBack").text = _view.NavigationPresenter.HomeLabel();
			_view.B("storyLibraryBack").SetEnabled(!_view.Busy && !StoryProgressSession.HasPendingSave);
			_view.Show("storyProgressWarning", StoryProgressSession.WritesBlocked);

			for (int i = 0; i < StoryPageSize; i++)
			{
				int storyIndex = _storyLibraryPage * StoryPageSize + i;
				bool visible = storyIndex < stories.Length;
				_view.Show(StoryCardName(i), visible);
				if (!visible)
					continue;

				var story = stories[storyIndex];
				var progress = StoryProgressSession.ProgressFor(story.id);
				_view.L(StoryCardTitleName(i)).text = story.title;
				_view.L(StoryCardLevelName(i)).text = _view.T("storyIntendedLevel", story.level);
				_view.L(StoryCardProgressName(i)).text = StoryProgressLabel(story, progress);
				_view.B(StoryCardOpenName(i)).text = _view.T(progress?.completed == true
					? "storyReadAgain"
					: progress == null ? "storyOpen" : "storyContinue");
				_view.B(StoryCardOpenName(i)).SetEnabled(!_view.Busy && !StoryProgressSession.HasPendingSave);
			}
		}

		private string StoryProgressLabel(StoryDefinition story, StoryProgressEntry progress)
		{
			if (progress == null)
				return _view.T("storyNotStarted");
			if (progress.completed)
				return _view.T("storyCompleted");

			int episodeIndex = Array.FindIndex(story.episodes, episode => episode.id == progress.resumeEpisodeId);
			return _view.T("storyContinueAtEpisode", Math.Max(1, episodeIndex + 1));
		}

		private void MoveStoryLibraryPage(int direction)
		{
			if (_view.Busy || StoryProgressSession == null)
				return;

			_storyLibraryPage += direction;
			UpdateStoryLibrary();
		}

		private void OpenStoryCard(int cardIndex)
		{
			if (_view.Busy || StoryProgressSession == null || StoryProgressSession.HasPendingSave)
				return;

			int storyIndex = _storyLibraryPage * StoryPageSize + cardIndex;
			var stories = StoryProgressSession.Stories;
			if (storyIndex < 0 || storyIndex >= stories.Length)
				return;

			try
			{
				StoryProgressSession.OpenStory(stories[storyIndex].id);
				_view.Show("storyLibrary", false);
				_view.Show("storyReader", true);
				RenderStoryReader();
			}
			catch (Exception error)
			{
				Debug.LogWarning("Story could not be opened: " + error);
				_view.L("storyLibraryEmpty").text = _view.T("storyOpenError");
				_view.Show("storyLibraryEmpty", true);
			}
		}

		private void RenderStoryReader()
		{
			if (StoryProgressSession?.CurrentStory == null || StoryProgressSession.CurrentEpisode == null)
				return;

			var story = StoryProgressSession.CurrentStory;
			var episode = StoryProgressSession.CurrentEpisode;
			_view.L("storyReaderTitle").text = story.title;
			_view.L("storyReaderLevel").text = _view.T("storyIntendedLevel", story.level);
			_view.L("storyEpisodeCounter").text = _view.T(
				"storyEpisodeCounter",
				StoryProgressSession.CurrentEpisodeNumber,
				StoryProgressSession.CurrentEpisodeCount
			);
			_view.L("storyEpisodeText").text = episode.text;
			_view.L("storyReaderStatus").text = StoryReaderStatus(story);
			_view.Show("storyProgressWarning", StoryProgressSession.WritesBlocked);
			_view.Show("storyGlossary", episode.glosses.Length > 0);

			for (int i = 0; i < StoryGlossRowCount; i++)
			{
				bool visible = i < episode.glosses.Length;
				_view.Show(StoryGlossRowName(i), visible);
				if (!visible)
					continue;

				_view.L(StoryGlossTermName(i)).text = episode.glosses[i].term;
				_view.L(StoryGlossMeaningName(i)).text = episode.glosses[i].meaning;
			}

			_view.Show("storyChoiceSection", episode.choices.Length > 0);
			for (int i = 0; i < StoryChoiceButtonCount; i++)
			{
				var choiceButton = _view.B(StoryChoiceButtonName(i));
				bool visible = i < episode.choices.Length;
				_view.Show(StoryChoiceButtonName(i), visible);
				if (!visible)
					continue;

				var choice = episode.choices[i];
				choiceButton.text = choice.text;
				choiceButton.SetEnabled(!_view.Busy && !StoryProgressSession.HasPendingSave);
				choiceButton.EnableInClassList(EverydayView.Selected,
					choice.id == StoryProgressSession.SelectedChoiceId);
			}

			_view.B("storyPrevious").SetEnabled(StoryProgressSession.CanGoPrevious && !_view.Busy);
			_view.B("storyAdvance").text = _view.T(StoryProgressSession.AtCompletion
				? "storyReadAgain"
				: StoryProgressSession.CurrentEpisodeIndex == StoryProgressSession.CurrentEpisodeCount - 1
					? "storyFinish"
					: "storyNextEpisode");
			_view.B("storyAdvance").SetEnabled(!_view.Busy && !StoryProgressSession.HasPendingSave);
			_view.Show("storyRetry", StoryProgressSession.HasPendingSave);
			_view.B("storyRetry").SetEnabled(!_view.Busy && StoryProgressSession.HasPendingSave);
			_view.B("storyLibraryBack").text = _view.T("storyReaderBack");
			_view.B("storyLibraryBack").SetEnabled(!_view.Busy && !StoryProgressSession.HasPendingSave);
		}

		private string StoryReaderStatus(StoryDefinition story)
		{
			if (StoryProgressSession.HasPendingSave)
				return _view.T("storyProgressSaveFailed");
			if (StoryProgressSession.WritesBlocked)
				return _view.T("storyProgressReadOnly");
			if (StoryProgressSession.AtCompletion)
				return _view.T("storyCompleteStatus");
			return StoryProgressSession.ProgressFor(story.id)?.completed == true ? _view.T("storyCompleted")
				: string.Empty;
		}

		private void SelectStoryChoice(int choiceIndex)
		{
			var episode = StoryProgressSession?.CurrentEpisode;
			if (_view.Busy || episode == null || choiceIndex < 0 || choiceIndex >= episode.choices.Length)
				return;

			StoryProgressSession.SelectChoice(episode.choices[choiceIndex].id);
			RenderStoryReader();
		}

		private async void ContinueStory()
		{
			if (_view.Busy || StoryProgressSession?.CurrentStory == null || StoryProgressSession.HasPendingSave)
				return;

			await _view.RunBusyAsync(
				async () =>
				{
					await StoryProgressSession.ContinueAsync();
				},
				RenderStoryReader,
				error =>
				{
					Debug.LogWarning("Story progress could not be saved: " + error);
				}
			);
		}

		private async void PreviousStoryEpisode()
		{
			if (_view.Busy || StoryProgressSession?.CurrentStory == null || !StoryProgressSession.CanGoPrevious)
				return;

			await _view.RunBusyAsync(
				async () =>
				{
					await StoryProgressSession.PreviousAsync();
				},
				RenderStoryReader,
				error =>
				{
					Debug.LogWarning("Previous story episode could not be saved: " + error);
				}
			);
		}

		private async void RetryStoryProgressSave()
		{
			if (_view.Busy || StoryProgressSession?.HasPendingSave != true)
				return;

			await _view.RunBusyAsync(
				async () =>
				{
					await StoryProgressSession.RetryPendingSaveAsync();
				},
				RenderStoryReader,
				error =>
				{
					Debug.LogWarning("Story progress retry failed: " + error);
				}
			);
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