using UnityEngine.UIElements;

namespace LearnEnglish
{
	public sealed partial class EverydayView
	{
		private void BindMainNavigation()
		{
			string[] targets = { MainNavToday, MainNavPractice, MainNavWords, MainNavProgress };
			foreach (string target in targets)
			{
				B(target).text = T(target);
				string captured = target;
				B(target).clicked += () => NavigateMainNavigation(captured);
			}

			SetMainNavigationSelection(_selectedNavigationTarget);
			UpdateMainNavigation();
		}

		private void NavigateMainNavigation(string target)
		{
			if (!CanNavigateMainNavigation())
				return;

			if (_settingsOpen)
				CloseSettings();

			switch (target)
			{
				case MainNavToday:
			case MainNavPractice:
				_homeNavigationTarget = target;
				if (E(Ui.homeScreen).ClassListContains(Hidden))
					ShowHome();

				SetMainNavigationSelection(target);
				var home = _root.Q<ScrollView>(nameof(Ui.homeScreen));
				string anchorName = target == MainNavToday ? "todaySection" : "practiceSection";
				home.schedule.Execute(() => home.ScrollTo(E(anchorName)));
				break;
				case MainNavWords:
				if (_personalVocabularyOpen)
				{
					SetMainNavigationSelection(target);
					return;
				}

				OpenPersonalVocabulary();
				break;
				case MainNavProgress:
				if (_progressOpen)
				{
					SetMainNavigationSelection(target);
					return;
				}

				OpenProgress();
				break;
			}
		}

		private bool CanNavigateMainNavigation()
		{
			if (_busy || _lesson || _placementOpen || _vocabularyOpen ||
				_session?.HasPendingSave == true || _personalVocabulary?.HasPendingSave == true ||
				_settings?.HasPendingSave == true || _storyProgress?.HasPendingSave == true)
				return false;

			return E(Ui.personalEntryForm).ClassListContains(Hidden);
		}

		private void UpdateMainNavigation()
		{
			if (_root == null)
				return;

			var navigation = _root.Q<VisualElement>(MainNavigation);
			if (navigation == null)
				return;

			bool mainSurfaceVisible = !E(Ui.homeScreen).ClassListContains(Hidden) ||
				!E(Ui.settingsScreen).ClassListContains(Hidden) ||
				!E(Ui.personalVocabularyScreen).ClassListContains(Hidden) ||
				!E("progressScreen").ClassListContains(Hidden);
			bool navigationVisible = mainSurfaceVisible && !_lesson && !_placementOpen && !_vocabularyOpen &&
				E(Ui.personalEntryForm).ClassListContains(Hidden) && E("storyScreen").ClassListContains(Hidden);
			navigation.EnableInClassList(Hidden, !navigationVisible);
			bool canNavigate = navigationVisible && CanNavigateMainNavigation();
			foreach (string target in new[] { MainNavToday, MainNavPractice, MainNavWords, MainNavProgress })
				B(target).SetEnabled(canNavigate);
		}

		private void SetMainNavigationSelection(string target)
		{
			_selectedNavigationTarget = target;
			foreach (string name in new[] { MainNavToday, MainNavPractice, MainNavWords, MainNavProgress })
				B(name).EnableInClassList(Selected, name == target);
		}
	}
}
