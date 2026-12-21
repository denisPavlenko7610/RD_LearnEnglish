using System;
using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal sealed class SettingsPresenter
	{
		private readonly EverydayView _view;

		internal SettingsPresenter(EverydayView view)
		{
			_view = view;
		}

		internal static string ThemeCardName(string theme) =>
			EverydayView.ThemeCardPrefix + char.ToUpperInvariant(theme[0]) + theme.Substring(1);

		internal void ToggleSettings()
		{
			if (_view.SettingsOpen)
				CloseSettings();
			else
				OpenSettings();
		}

		private void OpenSettings()
		{
			_view.RehearsalPresenter.ClearRehearsal();
			_view.SettingsOpen = true;
			_view.PlacementPresenter.PlacementOpen = false;
			_view.Show(EverydayUi.placementScreen, false);
			_view.Show(EverydayUi.homeScreen, false);
			_view.Show(EverydayUi.lessonScreen, false);
			_view.Show(EverydayUi.settingsScreen, true);
			_view.Show(EverydayUi.vocabularyScreen, false);
			_view.Show(EverydayUi.personalVocabularyScreen, false);
			_view.Show("progressScreen", false);
			_view.B(EverydayUi.settingsButton).EnableInClassList(EverydayView.Selected, true);
			_view.L(EverydayUi.settingsStatus).text = string.Empty;
			RenderFocus();
			_view.Root.Q<ScrollView>(nameof(EverydayUi.settingsScreen)).scrollOffset = Vector2.zero;
		}

		internal void CloseSettings()
		{
			_view.SettingsOpen = false;
			_view.Show(EverydayUi.settingsScreen, false);
			_view.Show(EverydayUi.homeScreen, !_view.LessonOpen && !_view.VocabularyPresenter.VocabularyOpen &&
				!_view.PersonalVocabularyPresenter.PersonalVocabularyOpen && !_view.ProgressPresenter.ProgressOpen);
			_view.Show(EverydayUi.lessonScreen, _view.LessonOpen);
			_view.Show(EverydayUi.vocabularyScreen, _view.VocabularyPresenter.VocabularyOpen);
			_view.Show(EverydayUi.personalVocabularyScreen, _view.PersonalVocabularyPresenter.PersonalVocabularyOpen);
			_view.Show("progressScreen", _view.ProgressPresenter.ProgressOpen);
			_view.B(EverydayUi.settingsButton).EnableInClassList(EverydayView.Selected, false);
		}

		internal void SelectTheme(string theme)
		{
			if (_view.SettingsSession.SelectTheme(theme))
				ApplyTheme();

			SaveSettings();
		}

		internal void SelectFocus(string focus)
		{
			if (_view.SettingsSession.SelectFocus(focus))
				RenderFocus();

			SaveSettings();
		}

		internal void ShowDailyWordReminder(bool visible)
		{
			_view.E("dailyWordReminderSetting").EnableInClassList(EverydayView.Hidden, !visible);
		}

		internal async void SetDailyWordReminder(bool enabled)
		{
			bool changed = _view.SettingsSession.SelectDailyWordReminder(enabled);
			Exception schedulingError = null;
			try
			{
				if (changed)
				{
					string level = DailyWordLevel.FromProgress(_view.Session.Profile, _view.Curriculum);
					if (enabled)
						_view.DailyWordReminderSession.Enable(level, DateTime.Now, DailyWordNotificationTitle,
							DailyWordNotificationBody);
					else
						_view.DailyWordReminderSession.Disable();
				}
			}
			catch (Exception error)
			{
				schedulingError = error;
				Debug.LogWarning("Daily word reminder scheduling failed: " + error.Message);
			}

			try
			{
				await _view.SettingsSession.PersistAsync();
				if (!_view)
					return;
				if (_view.SettingsSession.HasPendingSave)
				{
					_view.L(EverydayUi.settingsStatus).text = _view.T("settingsSaveError");
					return;
				}
				if (schedulingError != null)
				{
					_view.L(EverydayUi.settingsStatus).text = _view.T("dailyWordSchedulingError");
					return;
				}

				_view.L(EverydayUi.settingsStatus).text = _view.T("settingsSaved");
			}
			catch (Exception error)
			{
				Debug.LogWarning("Daily word reminder settings persistence failed: " + error.Message);
				if (_view)
					_view.L(EverydayUi.settingsStatus).text = _view.T("settingsSaveError");
			}
		}

		private string DailyWordNotificationTitle(string level) => _view.T("dailyWordNotificationTitle", level);

		private string DailyWordNotificationBody(DailyWordEntry entry) =>
			_view.T("dailyWordNotificationBody", entry.term, entry.transcription, entry.meaning);

		internal void RefreshDailyWordReminder()
		{
			if (_view.DailyWordReminderSession == null || _view.Session == null ||
				!_view.DailyWordReminderSession.IsSupported)
				return;

			try
			{
				_view.DailyWordReminderSession.Refresh(
					_view.SettingsSession.DailyWordReminderEnabled,
					DailyWordLevel.FromProgress(_view.Session.Profile, _view.Curriculum),
					DateTime.Now,
					DailyWordNotificationTitle,
					DailyWordNotificationBody
				);
			}
			catch (Exception error)
			{
				Debug.LogWarning("Daily word reminder scheduling failed: " + error.Message);
			}
		}

		internal void RenderFocus()
		{
			foreach (string focus in StudyFocus.All)
			{
				string name = "focus" + char.ToUpperInvariant(focus[0]) + focus.Substring(1);
				_view.B(name).EnableInClassList(EverydayView.Selected, focus == _view.SettingsSession.Focus);
			}
		}

		internal void ApplyTheme()
		{
			foreach (string theme in AppThemes.All)
			{
				bool active = theme == _view.SettingsSession.Theme;
				_view.E(EverydayUi.appRoot).EnableInClassList(AppThemes.ClassName(theme), active);
				string card = ThemeCardName(theme);
				_view.Root.Q<Button>(card).EnableInClassList(EverydayView.Selected, active);
				_view.Root.Q(card + "Tag").EnableInClassList(EverydayView.Hidden, !active);
			}
		}

		internal async void SaveSettings(bool announce = true)
		{
			_view.NavigationPresenter.UpdateMainNavigation();
			try
			{
				await _view.SettingsSession.PersistAsync();
				if (!_view || _view.SettingsSession.HasPendingSave)
					return;
				_view.ProgressPresenter.WeeklyGoalSaveFailed = false;
				if (_view.ProgressPresenter.ProgressOpen && !_view.ProgressPresenter.WeeklyGoalSaveFailed)
					_view.L("weeklyGoalStatus").text = _view.T("weeklyGoalSaved");
				if (!announce)
					return;

				_view.L(EverydayUi.settingsStatus).text = _view.T("settingsSaved");
			}
			catch (Exception error)
			{
				Debug.LogWarning("English settings save failed: " + error.Message);
				if (!_view)
					return;
				if (_view.ProgressPresenter.ProgressOpen)
				{
					_view.ProgressPresenter.WeeklyGoalSaveFailed = true;
					_view.L("weeklyGoalStatus").text = _view.T("weeklyGoalSaveFailed");
					_view.Show("weeklyGoalRetry", true);
				}
				if (!announce)
					return;

				_view.L(EverydayUi.settingsStatus).text = _view.T("settingsSaveError");
			}
			finally
			{
				if (_view)
					_view.NavigationPresenter.UpdateMainNavigation();
			}
		}
	}
}
