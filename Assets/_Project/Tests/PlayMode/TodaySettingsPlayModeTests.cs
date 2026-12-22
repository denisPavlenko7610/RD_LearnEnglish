using System;
using System.Collections;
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

			var savedSettings = JsonUtility.FromJson<AppSettings>(File.ReadAllText(settingsPath));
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
	}
}