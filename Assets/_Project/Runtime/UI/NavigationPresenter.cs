using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal sealed class NavigationPresenter
	{
		private readonly EverydayView _view;

		internal NavigationPresenter(EverydayView view)
		{
			_view = view;
		}

		internal void BindMainNavigation()
		{
			_view.B(EverydayUi.todayDetailsButton).clicked += ToggleTodayDetails;
			UpdateTodayDetailsButton();

			string[] targets = { EverydayView.MainNavToday, EverydayView.MainNavPractice, EverydayView.MainNavWords,
			EverydayView.MainNavProgress };
			foreach (string target in targets)
			{
				_view.B(target).text = _view.T(target);
				string captured = target;
				_view.B(target).clicked += () => NavigateMainNavigation(captured);
			}

			SetMainNavigationSelection(_view.SelectedNavigationTarget);
			UpdateMainNavigation();
		}

		private void NavigateMainNavigation(string target)
		{
			if (!CanNavigateMainNavigation())
				return;

			if (_view.SettingsOpen)
				_view.SettingsPresenter.CloseSettings();

			switch (target)
			{
				case EverydayView.MainNavToday:
				case EverydayView.MainNavPractice:
					_view.HomeNavigationTarget = target;
					if (_view.E(EverydayUi.homeScreen).ClassListContains(EverydayView.Hidden))
						_view.ShowHome();

					SetMainNavigationSelection(target);
					ShowHomeTarget();
					break;
				case EverydayView.MainNavWords:
					if (_view.PersonalVocabularyPresenter.PersonalVocabularyOpen)
					{
						SetMainNavigationSelection(target);
						return;
					}

					_view.PersonalVocabularyPresenter.OpenPersonalVocabulary();
					break;
				case EverydayView.MainNavProgress:
					if (_view.ProgressPresenter.ProgressOpen)
					{
						SetMainNavigationSelection(target);
						return;
					}

					_view.ProgressPresenter.OpenProgress();
					break;
			}
		}

		internal void NavigateToPractice()
		{
			_view.HomeNavigationTarget = EverydayView.MainNavPractice;
			SetMainNavigationSelection(EverydayView.MainNavPractice);
			ShowHomeTarget();
		}

		internal void ShowHomeTarget()
		{
			bool showToday = _view.HomeNavigationTarget == EverydayView.MainNavToday;
			_view.E("todaySection").EnableInClassList(EverydayView.Hidden, !showToday);
			_view.E("practiceSection").EnableInClassList(EverydayView.Hidden, showToday);
			_view.TodayDetailsOpen = false;
			_view.E(EverydayUi.todayDetails).EnableInClassList(EverydayView.Hidden, true);
			UpdateTodayDetailsButton();

			var home = _view.Root.Q<ScrollView>(nameof(EverydayUi.homeScreen));
			string targetName = showToday ? "todaySection" : "practiceSection";
			home.schedule.Execute(() => home.ScrollTo(_view.E(targetName)));
		}

		private void ToggleTodayDetails()
		{
			_view.TodayDetailsOpen = !_view.TodayDetailsOpen;
			_view.Show(EverydayUi.todayDetails, _view.TodayDetailsOpen);
			UpdateTodayDetailsButton();
		}

		private void UpdateTodayDetailsButton() =>
			_view.B(EverydayUi.todayDetailsButton).text = _view.T(
				_view.TodayDetailsOpen ? "todayDetailsClose" : "todayDetailsOpen"
			);

		private bool CanNavigateMainNavigation()
		{
			if (_view.Busy || _view.LessonOpen || _view.PlacementPresenter.PlacementOpen ||
				_view.VocabularyPresenter.VocabularyOpen ||
				_view.Session?.HasPendingSave == true ||
				_view.PersonalVocabularyPresenter.PersonalVocabularySession?.HasPendingSave == true ||
				_view.SettingsSession?.HasPendingSave == true ||
				_view.StoriesPresenter.StoryProgressSession?.HasPendingSave == true)
				return false;

			return _view.E(EverydayUi.personalEntryForm).ClassListContains(EverydayView.Hidden);
		}

		internal void UpdateMainNavigation()
		{
			if (_view.Root == null)
				return;

			var navigation = _view.Root.Q<VisualElement>(EverydayView.MainNavigation);
			if (navigation == null)
				return;

			bool mainSurfaceVisible = !_view.E(EverydayUi.homeScreen).ClassListContains(EverydayView.Hidden) ||
				!_view.E(EverydayUi.settingsScreen).ClassListContains(EverydayView.Hidden) ||
				!_view.E(EverydayUi.personalVocabularyScreen).ClassListContains(EverydayView.Hidden) ||
				!_view.E("progressScreen").ClassListContains(EverydayView.Hidden);
			bool navigationVisible = mainSurfaceVisible && !_view.LessonOpen &&
				!_view.PlacementPresenter.PlacementOpen && !_view.VocabularyPresenter.VocabularyOpen &&
				_view.E(EverydayUi.personalEntryForm).ClassListContains(EverydayView.Hidden) &&
				_view.E("storyScreen").ClassListContains(EverydayView.Hidden);
			navigation.EnableInClassList(EverydayView.Hidden, !navigationVisible);
			bool canNavigate = navigationVisible && CanNavigateMainNavigation();
			foreach (string target in new[] { EverydayView.MainNavToday, EverydayView.MainNavPractice,
				EverydayView.MainNavWords, EverydayView.MainNavProgress })
				_view.B(target).SetEnabled(canNavigate);
		}

		internal void SetMainNavigationSelection(string target)
		{
			_view.SelectedNavigationTarget = target;
			foreach (string name in new[] { EverydayView.MainNavToday, EverydayView.MainNavPractice,
				EverydayView.MainNavWords, EverydayView.MainNavProgress })
				_view.B(name).EnableInClassList(EverydayView.Selected, name == target);
		}
	}
}
