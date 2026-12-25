using System.Collections;
using System.IO;
using System.Text.RegularExpressions;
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
	public sealed class SaveRecoveryPlayModeTests : BootFlowTestBase
	{
		private IEnumerator Boot()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));
		}

		private void Seed(string slot, string content)
		{
			Directory.CreateDirectory(_directory);
			File.WriteAllText(Path.Combine(_directory, slot + ".json"), content);
		}

		[UnityTest]
		public IEnumerator DamagedSettingsStayReadOnlyWithoutBlockingNavigation()
		{
			Seed(SettingsRepository.Slot, "{");
			LogAssert.ignoreFailingMessages = true;
			yield return Boot();

			Press("settingsButton");
			Assert.That(Root.Q<Label>("settingsStatus").text, Is.Not.Empty);
			Press("focusReading");
			yield return null;
			yield return null;

			Assert.That(Root.Q<Button>("mainNavToday").enabledInHierarchy, Is.True);
			Assert.That(ReadSave(Path.Combine(_directory, SettingsRepository.Slot + ".json")), Is.EqualTo("{"));
		}

		[UnityTest]
		public IEnumerator LegacyFocusIsPersistedOnBoot()
		{
			var settings = new AppSettings { focus = StudyFocus.LegacyListening, welcomed = true };
			Seed(SettingsRepository.Slot, JsonUtility.ToJson(settings));
			yield return Boot();

			string path = Path.Combine(_directory, SettingsRepository.Slot + ".json");
			yield return WaitFor(() => JsonUtility.FromJson<AppSettings>(ReadSave(path)).focus == StudyFocus.Reading);
			Assert.That(Root.Q<Button>("mainNavToday").enabledInHierarchy, Is.True);
		}

		[UnityTest]
		public IEnumerator DamagedSettingsReplacedByTheirBackupAreKeptAside()
		{
			var backup = new AppSettings { focus = StudyFocus.LegacyListening, welcomed = true };
			Seed(SettingsRepository.Slot, "{");
			File.WriteAllText(Path.Combine(_directory, SettingsRepository.Slot + ".json.bak"), JsonUtility.ToJson(backup));
			yield return Boot();

			yield return WaitFor(() => Directory.GetDirectories(_directory, "damaged-*").Length == 1);
			string preserved = Path.Combine(Directory.GetDirectories(_directory, "damaged-*")[0], SettingsRepository.Slot + ".json");
			Assert.That(ReadSave(preserved), Is.EqualTo("{"));
		}

		[UnityTest]
		public IEnumerator ClosingSettingsReturnsToTheStoryScreenOnly()
		{
			yield return Boot();
			Press("storiesButton");
			Assert.That(Shown("storyScreen"), Is.True);

			Press("settingsButton");
			Assert.That(Shown("storyScreen"), Is.False);
			Press("settingsButton");

			Assert.That(Shown("storyScreen"), Is.True);
			Assert.That(Shown("homeScreen"), Is.False);
			Assert.That(Shown("settingsScreen"), Is.False);
		}

		[UnityTest]
		public IEnumerator DamagedProfileIsSetAsideOnlyAfterConfirmation()
		{
			Seed(ProfileRepository.Slot, "{");
			LogAssert.ignoreFailingMessages = true;
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() =>
			{
				var recover = BootRoot?.Q<Button>("bootRecover");
				return recover != null && !recover.ClassListContains("hidden");
			});
			string path = Path.Combine(_directory, ProfileRepository.Slot + ".json");

			Press(BootRoot.Q<Button>("bootRecover"));
			Assert.That(File.Exists(path), Is.True);
			Press(BootRoot.Q<Button>("bootRecover"));

			yield return WaitFor(() => Shown("homeScreen"));
			string[] preserved = Directory.GetDirectories(_directory, "damaged-*");
			Assert.That(preserved, Has.Length.EqualTo(1));
			Assert.That(File.ReadAllText(Path.Combine(preserved[0], ProfileRepository.Slot + ".json")), Is.EqualTo("{"));
		}
	}
}
