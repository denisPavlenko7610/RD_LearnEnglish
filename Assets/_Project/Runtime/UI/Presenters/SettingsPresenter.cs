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
		private bool _adventureOpen;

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
			_adventureOpen = !_view.E("adventureScreen").ClassListContains(EverydayView.Hidden);
			_view.Show("adventureScreen", false);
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
				!_view.PlacementPresenter.PlacementOpen && !_storyOpen && !_adventureOpen);
			_view.Show(EverydayUi.placementScreen, _view.PlacementPresenter.PlacementOpen);
			_view.Show("storyScreen", _storyOpen);
			_view.Show("adventureScreen", _adventureOpen);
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

		internal static string TextScaleButtonName(int percent) => "textScale" + percent;

		internal void BindTextScale()
		{
			_view.L("textScaleTitle").text = _view.T("textScaleTitle");
			foreach (int percent in TextScales.All)
			{
				int captured = percent;
				var button = _view.B(TextScaleButtonName(percent));
				button.text = _view.T(TextScaleButtonName(percent));
				button.clicked += () => SelectTextScale(captured);
			}
		}

		internal void SelectTextScale(int percent)
		{
			if (_view.SettingsSession.SelectTextScale(percent))
				ApplyTextScale();

			SaveSettings();
		}

		internal void ApplyTextScale()
		{
			foreach (int percent in TextScales.All)
			{
				bool active = percent == _view.SettingsSession.TextScale;
				_view.E(EverydayUi.appRoot).EnableInClassList(TextScales.ClassName(percent), active);
				_view.B(TextScaleButtonName(percent)).EnableInClassList(EverydayView.Selected, active);
			}

			_view.ProgressPresenter.ApplyTextScale(_view.SettingsSession.TextScale);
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
			_view.L("aboutTitle").text = _view.T("aboutTitle");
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

		internal static string LookCardName(string look) =>
			"look" + char.ToUpperInvariant(look[0]) + look.Substring(1);

		internal void BindLooks()
		{
			foreach (string key in new[] { "looksTitle", "looksNote" })
				_view.L(key).text = _view.T(key);
			foreach (string look in AppLooks.All)
			{
				string captured = look;
				string card = LookCardName(look);
				_view.L(card + "Name").text = _view.T(card + "Name");
				_view.L(card + "Note").text = _view.T(card + "Note");
				_view.L(card + "Sample").text = _view.T("lookSample");
				_view.L(card + "Tag").text = _view.T("themeSelected");
				_view.Root.Q<Button>(card).clicked += () => SelectLook(captured);
			}
		}

		internal void SelectLook(string look)
		{
			if (_view.SettingsSession.SelectLook(look))
				ApplyLook();

			SaveSettings();
		}

		internal void ApplyLook()
		{
			var app = _view.E(EverydayUi.appRoot);
			foreach (string look in AppLooks.All)
			{
				bool active = look == _view.SettingsSession.Look;
				app.EnableInClassList(AppLooks.ClassName(look), active);
				string card = LookCardName(look);
				_view.Root.Q<Button>(card).EnableInClassList(EverydayView.Selected, active);
				_view.Root.Q(card + "Tag").EnableInClassList(EverydayView.Hidden, !active);
			}
			app.EnableInClassList(AppLooks.PosterClass, AppLooks.IsPoster(_view.SettingsSession.Look));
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
