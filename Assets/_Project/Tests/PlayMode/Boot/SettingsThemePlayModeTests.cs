using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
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
	public sealed class SettingsThemePlayModeTests : BootFlowTestBase
	{
		private static readonly string[] PaletteSurfaceNames = { "--bg", "--surface", "--surface-2", "--surface-3" };
		private static readonly string[] ThemeNames =
		{
			"sunrise", "meadow", "sky", "lavender", "daylight", "dusk", "midnight", "ocean", "forest", "ember"
		};

		[UnityTest]
		public IEnumerator WarmThemeIsDefaultSwitchesLiveAndSurvivesRestart()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			var app = Root.Q("appRoot");
			Assert.That(app.ClassListContains("theme-sunrise"), Is.True);
			Press("settingsButton");
			Assert.That(Shown("settingsScreen"), Is.True);
			Assert.That(Shown("homeScreen"), Is.False);
			Assert.That(Root.Q<Button>("themeSunrise").ClassListContains("selected"), Is.True);
			Press("themeDaylight");
			Assert.That(app.ClassListContains("theme-daylight"), Is.True);
			Assert.That(app.ClassListContains("theme-sunrise"), Is.False);
			Assert.That(Root.Q<Button>("themeDaylight").ClassListContains("selected"), Is.True);
			Assert.That(Root.Q<Button>("themeSunrise").ClassListContains("selected"), Is.False);
			yield return WaitFor(() => !string.IsNullOrEmpty(Root.Q<Label>("settingsStatus").text));

			string path = Path.Combine(_directory, "settings-v1.json");
			Assert.That(ReadSave(path), Does.Contain("daylight"));
			Press("settingsDone");
			Assert.That(Shown("homeScreen"), Is.True);
			Assert.That(Shown("settingsScreen"), Is.False);
			yield return DestroyOwners();

			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Assert.That(Root.Q("appRoot").ClassListContains("theme-daylight"), Is.True);
			Assert.That(Root.Q<Button>("themeDaylight").ClassListContains("selected"), Is.True);
		}

		[UnityTest]
		public IEnumerator AboutCardClosesSettingsAndFocusNoteIsPlainRussian()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen"));
			Press("settingsButton");
			var about = Root.Q("aboutSetting");
			Assert.That(about.parent.IndexOf(about), Is.EqualTo(about.parent.childCount - 1));
			string note = Root.Q<Label>("focusNote").text;
			Assert.That(note, Is.Not.Empty);
			Assert.That(note, Does.Not.Contain("due").And.Not.Contain("speaking"));
		}

		[UnityTest]
		public IEnumerator LookSwitchesLiveKeepsThemeAndSurvivesRestart()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen"));
			var app = Root.Q("appRoot");
			Assert.That(app.ClassListContains("look-city"), Is.True);
			Press("settingsButton");
			foreach (string look in new[] { "Manga", "Neon", "Race", "Calm" })
			{
				Press("look" + look);
				Assert.That(app.ClassListContains("look-" + look.ToLowerInvariant()), Is.True);
				Assert.That(app.ClassListContains("look-poster"), Is.EqualTo(look != "Calm"));
				Assert.That(Root.Q<Button>("look" + look).ClassListContains("selected"), Is.True);
				Assert.That(app.ClassListContains("theme-sunrise"), Is.True);
			}
			Assert.That(app.ClassListContains("look-city"), Is.False);
			string path = Path.Combine(_directory, "settings-v1.json");
			yield return WaitFor(() => File.Exists(path) && ReadSave(path).Contains("calm"));
			yield return DestroyOwners();

			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen"));
			Assert.That(Root.Q("appRoot").ClassListContains("look-calm"), Is.True);
		}

		[UnityTest]
		public IEnumerator BodyTextMeetsContrastTargetAcrossAllThemes()
		{
			string stylesheetPath = Path.Combine(Application.dataPath, "_Project", "Runtime", "UI", "Everyday.uss");
			string stylesheet = File.ReadAllText(stylesheetPath);
			var failures = new List<string>();

			foreach (string theme in ThemeNames)
			{
				Match themeMatch = Regex.Match(
					stylesheet,
					@"[^{}]*\.theme-card\.theme-" + theme + @"\s*\{(?<block>[^}]*)\}",
					RegexOptions.Singleline
				);
				Assert.That(themeMatch.Success, Is.True, "Missing palette declarations for " + theme + ".");
				string block = themeMatch.Groups["block"].Value;

				CheckPaletteRole(block, theme, "--text", null, failures);
				CheckPaletteRole(block, theme, "--text-2", null, failures);
				CheckPaletteRole(block, theme, "--text-3", null, failures);
				CheckPaletteRole(block, theme, "--accent-text", "--accent-soft", failures);
				CheckPaletteRole(block, theme, "--ok", "--ok-soft", failures);
				CheckPaletteRole(block, theme, "--warn", "--warn-soft", failures);

				CheckContrast(
					ReadHex(block, "--on-accent"), ReadHex(block, "--accent"), theme,
					"--on-accent on --accent", failures
				);
				CheckContrast(
					ReadHex(block, "--on-accent"), ReadHex(block, "--accent-hover"), theme,
					"--on-accent on --accent-hover", failures
				);
				CheckContrast(
					ReadHex(block, "--on-cta"), ReadHex(block, "--cta"), theme,
					"--on-cta on --cta", failures
				);
				CheckContrast(
					ReadHex(block, "--on-cta"), ReadHex(block, "--cta-hover"), theme,
					"--on-cta on --cta-hover", failures
				);
				CheckContrast(
					ReadHex(block, "--text"), ReadHex(block, "--art-tint"), theme,
					"--text over the brightest possible tinted illustration pixel", failures
				);
			}

			Assert.That(failures, Is.Empty, string.Join("\n", failures));
			yield return null;
		}

		private static void CheckPaletteRole(
			string block,
			string theme,
			string foregroundName,
			string softBackgroundName,
			List<string> failures
		)
		{
			Color foreground = ReadHex(block, foregroundName);
			Color softBackground = softBackgroundName == null ? default : ReadRgba(block, softBackgroundName);
			for (int index = 0; index < PaletteSurfaceNames.Length; index++)
			{
				Color background = ReadHex(block, PaletteSurfaceNames[index]);
				CheckContrast(foreground, background, theme, foregroundName + " on " + PaletteSurfaceNames[index], failures);
				if (softBackgroundName != null)
				{
					Color compositeBackground = Composite(softBackground, background);
					CheckContrast(
						foreground,
						compositeBackground,
						theme,
						foregroundName + " on " + softBackgroundName + " over " + PaletteSurfaceNames[index],
						failures
					);
				}
			}
		}

		private static void CheckContrast(
			Color foreground,
			Color background,
			string theme,
			string pairing,
			List<string> failures
		)
		{
			double ratio = GetContrastRatio(foreground, background);
			if (ratio < 4.5)
				failures.Add(theme + " " + pairing + " is " + ratio.ToString("F2", CultureInfo.InvariantCulture) + ":1.");
		}

		private static Color ReadHex(string block, string variableName)
		{
			Match match = Regex.Match(
				block,
				Regex.Escape(variableName) + @"\s*:\s*(?<value>#[0-9A-Fa-f]{6})\s*;"
			);
			Assert.That(match.Success, Is.True, "Missing color variable " + variableName + ".");
			string value = match.Groups["value"].Value;
			return new Color(
				Convert.ToInt32(value.Substring(1, 2), 16) / 255f,
				Convert.ToInt32(value.Substring(3, 2), 16) / 255f,
				Convert.ToInt32(value.Substring(5, 2), 16) / 255f,
				1f
			);
		}

		private static Color ReadRgba(string block, string variableName)
		{
			Match match = Regex.Match(
				block,
				Regex.Escape(variableName) + @"\s*:\s*rgba\(\s*(?<red>\d+)\s*,\s*(?<green>\d+)\s*,\s*(?<blue>\d+)\s*,\s*(?<alpha>[\d.]+)\s*\)\s*;"
			);
			Assert.That(match.Success, Is.True, "Missing RGBA variable " + variableName + ".");
			return new Color(
				int.Parse(match.Groups["red"].Value, CultureInfo.InvariantCulture) / 255f,
				int.Parse(match.Groups["green"].Value, CultureInfo.InvariantCulture) / 255f,
				int.Parse(match.Groups["blue"].Value, CultureInfo.InvariantCulture) / 255f,
				float.Parse(match.Groups["alpha"].Value, CultureInfo.InvariantCulture)
			);
		}

		private static Color Composite(Color overlay, Color background)
		{
			float inverseAlpha = 1f - overlay.a;
			return new Color(
				overlay.r * overlay.a + background.r * inverseAlpha,
				overlay.g * overlay.a + background.g * inverseAlpha,
				overlay.b * overlay.a + background.b * inverseAlpha,
				1f
			);
		}

		private static double GetContrastRatio(Color foreground, Color background)
		{
			double foregroundLuminance = GetRelativeLuminance(foreground);
			double backgroundLuminance = GetRelativeLuminance(background);
			double lighter = Math.Max(foregroundLuminance, backgroundLuminance);
			double darker = Math.Min(foregroundLuminance, backgroundLuminance);
			return (lighter + 0.05) / (darker + 0.05);
		}

		private static double GetRelativeLuminance(Color color)
		{
			return 0.2126 * Linearize(color.r) + 0.7152 * Linearize(color.g) + 0.0722 * Linearize(color.b);
		}

		private static double Linearize(double channel)
		{
			return channel <= 0.04045 ? channel / 12.92 : Math.Pow((channel + 0.055) / 1.055, 2.4);
		}
	}
}