using UnityEngine;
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
			string[] targets = { EverydayView.MainNavToday, EverydayView.MainNavPractice,
				EverydayView.MainNavProgress };
			foreach (string target in targets)
			{
				_view.B(target).text = _view.T(target);
				string captured = target;
				_view.B(target).clicked += () => NavigateMainNavigation(captured);
			}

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
					_view.PracticePresenter.OpenCatalog();
					if (_view.E(EverydayUi.homeScreen).ClassListContains(EverydayView.Hidden))
						_view.ShowHome();

					ShowHomeTarget();
					break;
				case EverydayView.MainNavProgress:
					if (!_view.ProgressPresenter.ProgressOpen)
						_view.ProgressPresenter.OpenProgress();
					break;
			}
		}

		internal void NavigateToPractice()
		{
			_view.HomeNavigationTarget = EverydayView.MainNavPractice;
			_view.PracticePresenter.OpenCatalog();
			ShowHomeTarget();
		}

		internal void ShowHomeTarget()
		{
			bool showToday = _view.HomeNavigationTarget == EverydayView.MainNavToday;
			_view.E("todaySection").EnableInClassList(EverydayView.Hidden, !showToday);
			_view.E("practiceSection").EnableInClassList(EverydayView.Hidden, showToday);
			_view.B(EverydayUi.homeButton).text = LessonReturnLabel();
			_view.UpdateLessonDock();
			UpdateMainNavigation();

			var home = _view.Root.Q<ScrollView>(nameof(EverydayUi.homeScreen));
			home.scrollOffset = Vector2.zero;
		}

		internal string HomeLabel() => _view.T(_view.HomeNavigationTarget == EverydayView.MainNavToday
			? "backToToday"
			: "backToPractice");

		internal string LessonReturnLabel()
		{
			if (_view.VocabularyPresenter.ReturnToVocabulary)
				return _view.T("vocabularyReturn");

			return _view.PersonalVocabularyPresenter.ReturnToPersonalVocabulary
				? _view.T("personalVocabularyReturn")
				: HomeLabel();
		}

		internal bool GoBack()
		{
			if (DropdownOpen())
				return false;

			if (_view.LessonExitOpen)
				_view.CancelLessonExit();
			else if (_view.SettingsOpen)
				_view.SettingsPresenter.CloseSettings();
			else if (_view.VocabularyPresenter.VocabularyOpen)
				_view.ShowHome();
			else if (_view.PersonalVocabularyPresenter.PersonalVocabularyOpen)
				_view.PersonalVocabularyPresenter.BackFromPersonalVocabulary();
			else if (IsShown("storyScreen"))
				_view.StoriesPresenter.BackFromStoryScreen();
			else if (IsShown("adventureScreen"))
				_view.AdventurePresenter.Back();
			else if (_view.PlacementPresenter.PlacementOpen)
				_view.PlacementPresenter.BackFromPlacement();
			else if (_view.ProgressPresenter.ProgressOpen)
				_view.ProgressPresenter.CloseProgress();
			else if (_view.LessonOpen)
				_view.OpenLessonExitConfirmation();
			else if (_view.HomeNavigationTarget == EverydayView.MainNavPractice && _view.TopicOpen)
				_view.PracticePresenter.ReturnToCatalog();
			else
				return false;

			return true;
		}

		internal bool LeaveFromHome()
		{
			if (!_view.BackLeavesApp || DropdownOpen())
				return false;

			if (!CanNavigateMainNavigation() || _view.SettingsSession.HasPendingSave)
				return true;

			if (_view.HomeNavigationTarget == EverydayView.MainNavPractice)
				NavigateMainNavigation(EverydayView.MainNavToday);
			else
				_view.LeaveApp();

			return true;
		}

		internal bool CanNavigateMainNavigation() => !ActivityOpen() && !_view.Busy &&
			_view.Session?.HasPendingSave != true &&
			_view.PersonalVocabularyPresenter.PersonalVocabularySession?.HasPendingSave != true &&
			_view.StoriesPresenter.StoryProgressSession?.HasPendingSave != true &&
			_view.AdventurePresenter.Session?.HasPendingSave != true;

		internal void UpdateMainNavigation()
		{
			if (_view.Root == null)
				return;

			var navigation = _view.Root.Q<VisualElement>(EverydayView.MainNavigation);
			if (navigation == null)
				return;

			navigation.EnableInClassList(EverydayView.Hidden, ActivityOpen());
			bool canNavigate = CanNavigateMainNavigation();
			string section = CurrentSection();
			foreach (string target in new[] { EverydayView.MainNavToday, EverydayView.MainNavPractice,
				EverydayView.MainNavProgress })
			{
				_view.B(target).SetEnabled(canNavigate);
				_view.B(target).EnableInClassList(EverydayView.Selected, target == section);
			}
		}

		private string CurrentSection()
		{
			if (_view.SettingsOpen)
				return null;

			return _view.ProgressPresenter.ProgressOpen ? EverydayView.MainNavProgress : _view.HomeNavigationTarget;
		}

		private bool ActivityOpen() => _view.LessonOpen || _view.PlacementPresenter.PlacementOpen ||
			IsShown(nameof(EverydayUi.personalEntryForm));

		private bool DropdownOpen() => _view.Root.Q(className: GenericDropdownMenu.ussClassName) != null;

		private bool IsShown(string name) => !_view.E(name).ClassListContains(EverydayView.Hidden);
	}
}