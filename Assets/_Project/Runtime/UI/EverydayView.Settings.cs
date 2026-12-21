using System;
using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	public sealed partial class EverydayView
	{
		private static string ThemeCardName(string theme) =>
			ThemeCardPrefix + char.ToUpperInvariant(theme[0]) + theme.Substring(1);

		private void ToggleSettings()
		{
			if (_settingsOpen)
				CloseSettings();
			else
				OpenSettings();
		}

		private void OpenSettings()
		{
			ClearRehearsal();
			_settingsOpen = true;
			_placementOpen = false;
			Show(Ui.placementScreen, false);
			Show(Ui.homeScreen, false);
			Show(Ui.lessonScreen, false);
			Show(Ui.settingsScreen, true);
			Show(Ui.vocabularyScreen, false);
			Show(Ui.personalVocabularyScreen, false);
			Show("progressScreen", false);
			B(Ui.settingsButton).EnableInClassList(Selected, true);
			L(Ui.settingsStatus).text = string.Empty;
			RenderFocus();
			_root.Q<ScrollView>(nameof(Ui.settingsScreen)).scrollOffset = Vector2.zero;
		}

		private void CloseSettings()
		{
			_settingsOpen = false;
			Show(Ui.settingsScreen, false);
			Show(Ui.homeScreen, !_lesson && !_vocabularyOpen && !_personalVocabularyOpen && !_progressOpen);
			Show(Ui.lessonScreen, _lesson);
			Show(Ui.vocabularyScreen, _vocabularyOpen);
			Show(Ui.personalVocabularyScreen, _personalVocabularyOpen);
			Show("progressScreen", _progressOpen);
			B(Ui.settingsButton).EnableInClassList(Selected, false);
		}

		private void SelectTheme(string theme)
		{
			if (_settings.SelectTheme(theme))
				ApplyTheme();

			SaveSettings();
		}

		private void SelectFocus(string focus)
		{
			if (_settings.SelectFocus(focus))
				RenderFocus();

			SaveSettings();
		}

		private void ShowDailyWordReminder(bool visible)
		{
			E("dailyWordReminderSetting").EnableInClassList(Hidden, !visible);
		}

		private async void SetDailyWordReminder(bool enabled)
		{
			bool changed = _settings.SelectDailyWordReminder(enabled);
			Exception schedulingError = null;
			try
			{
				if (changed)
				{
					string level = DailyWordLevel.FromProgress(_session.Profile, _curriculum);
					if (enabled)
						_dailyWordReminder.Enable(level, DateTime.Now, DailyWordNotificationTitle, DailyWordNotificationBody);
					else
						_dailyWordReminder.Disable();
				}
			}
			catch (Exception error)
			{
				schedulingError = error;
				Debug.LogWarning("Daily word reminder scheduling failed: " + error.Message);
			}

			try
			{
				await _settings.PersistAsync();
				if (!this)
					return;
				if (_settings.HasPendingSave)
				{
					L(Ui.settingsStatus).text = T("settingsSaveError");
					return;
				}
				if (schedulingError != null)
				{
					L(Ui.settingsStatus).text = T("dailyWordSchedulingError");
					return;
				}

				L(Ui.settingsStatus).text = T("settingsSaved");
			}
			catch (Exception error)
			{
				Debug.LogWarning("Daily word reminder settings persistence failed: " + error.Message);
				if (this)
					L(Ui.settingsStatus).text = T("settingsSaveError");
			}
		}

		private string DailyWordNotificationTitle(string level) => T("dailyWordNotificationTitle", level);

		private string DailyWordNotificationBody(DailyWordEntry entry) =>
			T("dailyWordNotificationBody", entry.term, entry.transcription, entry.meaning);

		private void RefreshDailyWordReminder()
		{
			if (_dailyWordReminder == null || _session == null || !_dailyWordReminder.IsSupported)
				return;

			try
			{
				_dailyWordReminder.Refresh(
					_settings.DailyWordReminderEnabled,
					DailyWordLevel.FromProgress(_session.Profile, _curriculum),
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

		private void RenderFocus()
		{
			foreach (string focus in StudyFocus.All)
			{
				string name = "focus" + char.ToUpperInvariant(focus[0]) + focus.Substring(1);
				B(name).EnableInClassList(Selected, focus == _settings.Focus);
			}
		}

		private void ApplyTheme()
		{
			foreach (string theme in AppThemes.All)
			{
				bool active = theme == _settings.Theme;
				E(Ui.appRoot).EnableInClassList(AppThemes.ClassName(theme), active);
				string card = ThemeCardName(theme);
				_root.Q<Button>(card).EnableInClassList(Selected, active);
				_root.Q(card + "Tag").EnableInClassList(Hidden, !active);
			}
		}

		private async void SaveSettings(bool announce = true)
		{
			UpdateMainNavigation();
			try
			{
				await _settings.PersistAsync();
				if (!this || _settings.HasPendingSave)
					return;
				_weeklyGoalSaveFailed = false;
				if (_progressOpen && !_weeklyGoalSaveFailed)
					L("weeklyGoalStatus").text = T("weeklyGoalSaved");
				if (!announce)
					return;

				L(Ui.settingsStatus).text = T("settingsSaved");
			}
			catch (Exception error)
			{
				Debug.LogWarning("English settings save failed: " + error.Message);
				if (!this)
					return;
				if (_progressOpen)
				{
					_weeklyGoalSaveFailed = true;
					L("weeklyGoalStatus").text = T("weeklyGoalSaveFailed");
					Show("weeklyGoalRetry", true);
				}
				if (!announce)
					return;

				L(Ui.settingsStatus).text = T("settingsSaveError");
			}
			finally
			{
				if (this)
					UpdateMainNavigation();
			}
		}
	}
}
