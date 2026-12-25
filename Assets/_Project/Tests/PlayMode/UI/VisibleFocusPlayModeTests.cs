using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
#if UNITY_EDITOR
using UnityEditor;
#endif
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
	public sealed class VisibleFocusPlayModeTests : BootFlowTestBase
	{
		private static readonly string[] ScrollViewNames =
		{
			"homeScreen",
			"vocabularyScreen",
			"personalVocabularyScreen",
			"progressScreen",
			"storyScreen",
			"adventureScreen",
			"placementScreen",
			"lessonScreen",
			"missionHistory",
			"settingsScreen"
		};
		private static readonly string[] ThemeNames =
		{
			"sunrise", "meadow", "sky", "lavender", "daylight", "dusk", "midnight", "ocean", "forest", "ember"
		};
		private static readonly Color[] ThemeAccents =
		{
			new Color32(193, 39, 26, 255),
			new Color32(12, 107, 79, 255),
			new Color32(21, 80, 196, 255),
			new Color32(122, 40, 184, 255),
			new Color32(20, 22, 26, 255),
			new Color32(255, 107, 125, 255),
			new Color32(79, 216, 255, 255),
			new Color32(34, 211, 197, 255),
			new Color32(180, 226, 74, 255),
			new Color32(255, 122, 47, 255)
		};

		#if UNITY_EDITOR
		private uint _previousWidth;
		private uint _previousHeight;

		[SetUp]
		public void SetFullSizeView()
		{
			PlayModeWindow.GetRenderingResolution(out _previousWidth, out _previousHeight);
			PlayModeWindow.SetCustomRenderingResolution(1280, 720, "Focus 1280x720");
		}

		[TearDown]
		public void RestoreView()
		{
			PlayModeWindow.SetCustomRenderingResolution(_previousWidth, _previousHeight, "Restored");
		}
		#endif

		[UnityTest]
		public IEnumerator InteractiveControlsHaveVisibleFocusInEveryTheme()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && Root.Q<VisualElement>("appRoot") != null);
			var failures = new List<string>();
			foreach (string name in ScrollViewNames)
			{
				var scrollView = Root.Q<ScrollView>(name);
				if (scrollView == null || !scrollView.focusable || scrollView.tabIndex < 0)
					failures.Add($"{name} is not a keyboard tab stop.");
			}

			Press("mainNavProgress");
			var progressScroll = Root.Q<ScrollView>("progressScreen");
			var foldoutToggle = Root.Q<Foldout>("progressBreakdown").Q<Toggle>(className: "unity-foldout__toggle");
			var goalChoice = Root.Q<DropdownField>("weeklyGoalChoice");
			yield return WaitFor(() => Shown("progressScreen") && progressScroll.worldBound.height > 0);

			for (int index = 0; index < ThemeNames.Length; index++)
			{
				SetTheme(ThemeNames[index]);
				yield return VerifyFocusIndicator(foldoutToggle, ThemeAccents[index], "Foldout", ThemeNames[index], failures);
				yield return VerifyFocusIndicator(goalChoice, ThemeAccents[index], "DropdownField", ThemeNames[index], failures);
				yield return VerifyFocusIndicator(progressScroll, ThemeAccents[index], "Progress ScrollView", ThemeNames[index], failures);
			}

			Press("settingsButton");
			yield return WaitFor(() => Shown("settingsScreen"));
			var reminder = Root.Q("dailyWordReminderSetting");
			reminder.RemoveFromClassList("hidden");
			var reminderToggle = Root.Q<Toggle>("dailyWordReminderToggle");
			for (int index = 0; index < ThemeNames.Length; index++)
			{
				SetTheme(ThemeNames[index]);
				yield return VerifyFocusIndicator(reminderToggle, ThemeAccents[index], "Toggle", ThemeNames[index], failures);
			}

			Assert.That(failures, Is.Empty, string.Join("\n", failures));
		}

		private void SetTheme(string theme)
		{
			var app = Root.Q<VisualElement>("appRoot");
			foreach (string themeName in ThemeNames)
				app.RemoveFromClassList("theme-" + themeName);

			app.AddToClassList("theme-" + theme);
		}

		private static IEnumerator VerifyFocusIndicator(
			VisualElement element,
			Color expectedAccent,
			string controlName,
			string theme,
			List<string> failures
		)
		{
			if (element == null)
			{
				failures.Add($"{controlName} is missing in {theme}.");
				yield break;
			}

			element.Focus();
			yield return null;
			if (element.panel?.focusController.focusedElement != element)
			{
				failures.Add($"{controlName} cannot receive focus in {theme}.");
				yield break;
			}

			var style = element.resolvedStyle;
			if (style.borderTopWidth < 2 || style.borderTopColor != expectedAccent)
				failures.Add($"{controlName} has no 2px theme-accent focus border in {theme}: {style.borderTopWidth}px, {style.borderTopColor}.");
		}
	}
}