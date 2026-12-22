using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace LearnEnglish.PlayTests
{
#if UNITY_EDITOR
	[PrebuildSetup("LearnEnglish.Editor.PlayFromBootTestScope")]
	[PostBuildCleanup("LearnEnglish.Editor.PlayFromBootTestScope")]
#endif
	public sealed class TodaySettingsPlayModeTests : BootFlowTestBase
	{
		private sealed class DeniedNotificationScheduler : IDailyWordNotificationScheduler
		{
			public int RequestCount;
			public int ScheduleCount;
			public int CancelCount;
			public readonly HashSet<int> ScheduleFrames = new();
			public readonly HashSet<int> CancelFrames = new();
			public bool IsSupported => true;
			public bool HasPermission { get; set; } = true;

			public async Awaitable RequestPermissionAsync()
			{
				RequestCount++;
				await Awaitable.MainThreadAsync();
			}

			public void Schedule(int id, string title, string body, DateTime fireTime)
			{
				ScheduleCount++;
				ScheduleFrames.Add(Time.frameCount);
			}

			public void Cancel(int id)
			{
				CancelCount++;
				CancelFrames.Add(Time.frameCount);
			}
		}

		[UnityTest]
		public IEnumerator TimeChoiceDefaultsToTenMinutesAndCanChooseALightDayOrFreeTime()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Assert.That(Root.Q<Button>("time10").ClassListContains("selected"), Is.True);
			Assert.That(Root.Q<Button>("timeFree").ClassListContains("selected"), Is.False);
			OpenTodayDetails();
			Press("time5");
			Assert.That(Root.Q<Button>("time5").ClassListContains("selected"), Is.True);
			StringAssert.Contains("Лёгкий день", Root.Q<Label>("timeNote").text);
			Press("timeFree");
			Assert.That(Root.Q<Button>("time5").ClassListContains("selected"), Is.False);
			Assert.That(Root.Q<Button>("timeFree").ClassListContains("selected"), Is.True);
		}

		[UnityTest]
		public IEnumerator LightReturnAndFocusCanBeChangedWithoutBlockingTodayStart()
		{
			var settings = new AppSettings
			{
				welcomed = true,
				lastLearningUtc = DateTime.UtcNow.AddDays(-14).ToString("O")
			};
			Directory.CreateDirectory(_directory);
			string settingsPath = Path.Combine(_directory, SettingsRepository.Slot + ".json");
			File.WriteAllText(settingsPath, JsonUtility.ToJson(settings));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") &&
				!string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Assert.That(Root.Q<Button>("time5").ClassListContains("selected"), Is.True);
			StringAssert.Contains("После перерыва", Root.Q<Label>("timeNote").text);
			Assert.That(Root.Q<Button>("continueButton").enabledSelf, Is.True);
			Press("settingsButton");
			Assert.That(Root.Q<Button>("focusGeneral").ClassListContains("selected"), Is.True);
			Press("focusWork");
			yield return WaitFor(() => Root.Q<Label>("settingsStatus").text == "Настройки сохранены");
			Assert.That(Root.Q<Button>("focusWork").ClassListContains("selected"), Is.True);
			Press("settingsDone");

			var savedSettings = JsonUtility.FromJson<AppSettings>(ReadSave(settingsPath));
			Assert.That(savedSettings.focus, Is.EqualTo(StudyFocus.Work));
			Assert.That(savedSettings.lastLearningUtc, Is.EqualTo(settings.lastLearningUtc));
			Assert.That(Root.Q<Button>("time5").ClassListContains("selected"), Is.True);
			OpenTodayDetails();
			Press("time10");
			Assert.That(Root.Q<Button>("time10").ClassListContains("selected"), Is.True);
			Assert.That(Root.Q<Button>("continueButton").enabledSelf, Is.True);
			Press("continueButton");
			Assert.That(Shown("lessonIntro"), Is.True);
		}

		[UnityTest]
		public IEnumerator DeniedDailyWordPermissionLeavesToggleAndSavedSettingOff()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") &&
				!string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var scheduler = new DeniedNotificationScheduler { HasPermission = false };
			var catalog = LoadDailyWordCatalog();
			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			SetPrivateMember(view, "DailyWordReminderSession", new DailyWordReminderSession(catalog, scheduler));
			Root.Q("dailyWordReminderSetting").EnableInClassList("hidden", false);

			Press("settingsButton");
			var toggle = Root.Q<Toggle>("dailyWordReminderToggle");
			toggle.value = true;
			yield return WaitFor(() => !toggle.value &&
				Root.Q<Label>("settingsStatus").text.Contains("не разрешены"), "denied notification permission feedback");

			Assert.That(scheduler.RequestCount, Is.EqualTo(1));
			Assert.That(scheduler.ScheduleCount, Is.Zero);
			Assert.That(scheduler.CancelCount, Is.EqualTo(DailyWordReminderSession.ScheduledDays));
			var savedSettings = JsonUtility.FromJson<AppSettings>(ReadSave(
				Path.Combine(_directory, SettingsRepository.Slot + ".json")));
			Assert.That(savedSettings.dailyWordReminderEnabled, Is.False);
		}

		[UnityTest]
		public IEnumerator RevokedDailyWordPermissionResetsStoredToggle()
		{
			Directory.CreateDirectory(_directory);
			string settingsPath = Path.Combine(_directory, SettingsRepository.Slot + ".json");
			File.WriteAllText(settingsPath, JsonUtility.ToJson(new AppSettings
			{
				welcomed = true,
				dailyWordReminderEnabled = true
			}));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") &&
				!string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var scheduler = new DeniedNotificationScheduler();
			var catalog = LoadDailyWordCatalog();
			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			SetPrivateMember(view, "DailyWordReminderSession", new DailyWordReminderSession(catalog, scheduler));
			Root.Q("dailyWordReminderSetting").EnableInClassList("hidden", false);
			view.SendMessage("OnApplicationPause", false);
			yield return WaitFor(() => scheduler.ScheduleCount == DailyWordReminderSession.ScheduledDays &&
				scheduler.CancelCount == DailyWordReminderSession.ScheduledDays, "initial daily word schedule");
			Assert.That(scheduler.ScheduleCount, Is.EqualTo(DailyWordReminderSession.ScheduledDays));
			int initialCancellationCount = scheduler.CancelCount;
			scheduler.HasPermission = false;
			view.SendMessage("OnApplicationPause", false);

			yield return WaitFor(() => !Root.Q<Toggle>("dailyWordReminderToggle").value &&
				File.Exists(settingsPath) &&
				!JsonUtility.FromJson<AppSettings>(ReadSave(settingsPath)).dailyWordReminderEnabled,
				"revoked notification permission persistence");

			Assert.That(scheduler.ScheduleCount, Is.EqualTo(DailyWordReminderSession.ScheduledDays));
			Assert.That(scheduler.CancelCount - initialCancellationCount,
				Is.EqualTo(DailyWordReminderSession.ScheduledDays));
		}

		[UnityTest]
		public IEnumerator DailyWordScheduleWorkSpreadsAcrossFrames()
		{
			var scheduler = new DeniedNotificationScheduler();
			var session = new DailyWordReminderSession(LoadDailyWordCatalog(), scheduler);
			var refreshAwaiter = session.RefreshAsync(true, DailyWordLevel.A1,
				new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Local), level => level, entry => entry.term)
				.GetAwaiter();
			yield return WaitFor(() => refreshAwaiter.IsCompleted, "batched daily word schedule");

			Assert.That(refreshAwaiter.GetResult(), Is.True);
			Assert.That(scheduler.ScheduleCount, Is.EqualTo(DailyWordReminderSession.ScheduledDays));
			Assert.That(scheduler.CancelCount, Is.EqualTo(DailyWordReminderSession.ScheduledDays));
			Assert.That(scheduler.ScheduleFrames.Count, Is.GreaterThan(1));
			Assert.That(scheduler.CancelFrames.Count, Is.GreaterThan(1));
			yield return null;
		}

		private static DailyWordCatalog LoadDailyWordCatalog()
		{
			var catalog = JsonUtility.FromJson<DailyWordCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.DailyWordCatalogResource).text);
			var vocabularyReference = JsonUtility.FromJson<VocabularyReference>(
				Resources.Load<TextAsset>("VocabularyReference").text);
			catalog.Validate(vocabularyReference);
			return catalog;
		}
	}
}