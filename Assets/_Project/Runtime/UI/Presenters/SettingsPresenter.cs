using System;
using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal sealed class SettingsPresenter
	{
		private readonly EverydayView _view;
		private bool _storyOpen;

		internal SettingsPresenter(EverydayView view)
		{
			_view = view;
		}

		internal static string ThemeCardName(string theme) =>
			EverydayView.ThemeCardPrefix + char.ToUpperInvariant(theme[0]) + theme.Substring(1);

		private string SaveErrorKey => _view.SettingsSession.IsReadOnly ? "settingsReadOnly" : "settingsSaveError";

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
			_view.L(EverydayUi.settingsStatus).text = _view.SettingsSession.IsReadOnly
				? _view.T("settingsReadOnly")
				: string.Empty;
			_storyOpen = !_view.E("storyScreen").ClassListContains(EverydayView.Hidden);
			_view.Show("storyScreen", false);
			RenderFocus();
			_view.Root.Q<ScrollView>(nameof(EverydayUi.settingsScreen)).scrollOffset = Vector2.zero;
		}

		internal void OpenThemes()
		{
			if (!_view.SettingsOpen)
				ToggleSettings();
			_view.Root.Q<ScrollView>(nameof(EverydayUi.settingsScreen)).scrollOffset = Vector2.zero;
		}

		internal void CloseSettings()
		{
			_view.SettingsOpen = false;
			_view.Show(EverydayUi.settingsScreen, false);
			_view.Show(EverydayUi.homeScreen, !_view.LessonOpen && !_view.VocabularyPresenter.VocabularyOpen &&
				!_view.PersonalVocabularyPresenter.PersonalVocabularyOpen && !_view.ProgressPresenter.ProgressOpen &&
				!_storyOpen);
			_view.Show("storyScreen", _storyOpen);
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

		internal void BindFeel()
		{
			_view.L("feelTitle").text = _view.T("feelTitle");
			_view.L("themesTitle").text = _view.T("themesTitle");
			foreach (string key in new[] { "practiceBannerTitle", "practiceBannerNote" })
				_view.L(key).text = _view.T(key);
			_view.L("feelNote").text = _view.T("feelNote");
			_view.L("artCredits").text = _view.T("artCredits");
			var sounds = _view.Root.Q<Toggle>("soundsToggle");
			sounds.label = _view.T("soundsLabel");
			sounds.SetValueWithoutNotify(_view.SettingsSession.SoundsEnabled);
			sounds.RegisterValueChangedCallback(evt =>
			{
				if (_view.SettingsSession.SelectSounds(evt.newValue))
					SaveSettings();
				_view.EffectsPresenter.Play(SoundEffect.Correct);
			});
			var motion = _view.Root.Q<Toggle>("motionToggle");
			motion.label = _view.T("motionLabel");
			motion.SetValueWithoutNotify(_view.SettingsSession.MotionEnabled);
			motion.RegisterValueChangedCallback(evt =>
			{
				if (!_view.SettingsSession.SelectMotion(evt.newValue))
					return;

				_view.CompanionPresenter.ApplyMotion();
				SaveSettings();
			});
		}

		internal void ShowDailyWordReminder(bool visible)
		{
			_view.E("dailyWordReminderSetting").EnableInClassList(EverydayView.Hidden, !visible);
		}

		internal async void SetDailyWordReminder(bool enabled)
		{
			bool changed = _view.SettingsSession.SelectDailyWordReminder(enabled);
			Exception schedulingError = null;
			bool permissionDenied = false;
			await _view.RunBusyAsync(
				async () =>
				{
					try
					{
						if (changed)
						{
							string level = DailyWordLevel.FromProgress(_view.Session.Profile, _view.Curriculum);
							if (enabled)
							{
								await _view.DailyWordReminderSession.EnableAsync(level, DateTime.Now, DailyWordNotificationTitle,
									DailyWordNotificationBody);
								permissionDenied = !_view.DailyWordReminderSession.HasPermission;
								if (permissionDenied)
								{
									_view.SettingsSession.SelectDailyWordReminder(false);
									_view.Root.Q<Toggle>("dailyWordReminderToggle").SetValueWithoutNotify(false);
								}
							}
							else
								await _view.DailyWordReminderSession.DisableAsync();
						}
					}
					catch (Exception error)
					{
						schedulingError = error;
						Debug.LogWarning("Daily word reminder scheduling failed: " + error);
					}

					await _view.SettingsSession.PersistAsync();
				},
				_view.NavigationPresenter.UpdateMainNavigation,
				error =>
				{
					Debug.LogWarning("Daily word reminder settings persistence failed: " + error);
					_view.L(EverydayUi.settingsStatus).text = _view.T(SaveErrorKey);
				},
				() => _view.L(EverydayUi.settingsStatus).text = _view.T("saving"),
				() =>
				{
					if (_view.SettingsSession.HasPendingSave)
					{
						_view.L(EverydayUi.settingsStatus).text = _view.T(SaveErrorKey);
						return;
					}
					if (schedulingError != null)
					{
						_view.L(EverydayUi.settingsStatus).text = _view.T("dailyWordSchedulingError");
						return;
					}
					if (permissionDenied)
					{
						_view.L(EverydayUi.settingsStatus).text = _view.T("dailyWordPermissionDenied");
						return;
					}

					_view.L(EverydayUi.settingsStatus).text = _view.T("settingsSaved");
				},
				trackBusy: false
			);
		}

		private string DailyWordNotificationTitle(string level) => _view.T("dailyWordNotificationTitle", level);

		private string DailyWordNotificationBody(DailyWordEntry entry) =>
			_view.T("dailyWordNotificationBody", entry.term, entry.transcription, entry.meaning);

		internal async void RefreshDailyWordReminder()
		{
			if (_view.DailyWordReminderSession == null || _view.Session == null ||
				!_view.DailyWordReminderSession.IsSupported)
				return;
			if (_view.DailyWordReminderSession.IsPermissionRequestPending)
				return;

			try
			{
				bool wasEnabled = _view.SettingsSession.DailyWordReminderEnabled;
				bool isEffectivelyEnabled = await _view.DailyWordReminderSession.RefreshAsync(
					wasEnabled,
					DailyWordLevel.FromProgress(_view.Session.Profile, _view.Curriculum),
					DateTime.Now,
					DailyWordNotificationTitle,
					DailyWordNotificationBody
				);
				if (wasEnabled && !isEffectivelyEnabled)
				{
					_view.SettingsSession.SelectDailyWordReminder(false);
					_view.Root.Q<Toggle>("dailyWordReminderToggle").SetValueWithoutNotify(false);
					SaveSettings(false);
				}
			}
			catch (Exception error)
			{
				Debug.LogWarning("Daily word reminder scheduling failed: " + error);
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
			await _view.RunBusyAsync(
				() => _view.SettingsSession.PersistAsync(),
				_view.NavigationPresenter.UpdateMainNavigation,
				error =>
				{
					Debug.LogWarning("English settings save failed: " + error);
					if (_view.ProgressPresenter.ProgressOpen)
					{
						_view.ProgressPresenter.WeeklyGoalSaveFailed = true;
						_view.L("weeklyGoalStatus").text = _view.T("weeklyGoalSaveFailed");
						_view.Show("weeklyGoalRetry", true);
					}
					if (announce)
						_view.L(EverydayUi.settingsStatus).text = _view.T(SaveErrorKey);
				},
				onSuccess: () =>
				{
					if (_view.SettingsSession.HasPendingSave)
						return;

					_view.ProgressPresenter.WeeklyGoalSaveFailed = false;
					if (_view.ProgressPresenter.ProgressOpen)
						_view.L("weeklyGoalStatus").text = _view.T("weeklyGoalSaved");
					if (announce)
						_view.L(EverydayUi.settingsStatus).text = _view.T("settingsSaved");
				},
				trackBusy: false
			);
		}
	}
}
