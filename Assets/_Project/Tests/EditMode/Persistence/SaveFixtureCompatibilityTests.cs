using System;
using System.Collections;
using System.IO;
using LearnEnglish.Core;
using NUnit.Framework;
using RD.Save;
using UnityEngine;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class SaveFixtureCompatibilityTests : LearningTestBase
	{
		protected override bool SharesCurriculum => true;

		[UnityTest]
		public IEnumerator AnonymousSaveFixturesLoadFromSeparateCopies()
		{
			yield return LoadAnonymousSaveFixture("empty", 0, 0, string.Empty, AppThemes.Midnight, false, 0);
			yield return LoadAnonymousSaveFixture("filled", 2, 1, "a0.hello", AppThemes.Ocean, true, 1);
		}

		private IEnumerator LoadAnonymousSaveFixture(
			string fixtureName,
			int expectedAttempts,
			int expectedItems,
			string expectedLastUnit,
			string expectedTheme,
			bool expectedWelcomed,
			int expectedDifficultyAnswers
		)
		{
			string fixtureDirectory = Path.GetFullPath(
				Path.Combine(Application.dataPath, "..", "docs", "LE-003", "fixtures", fixtureName)
			);
			string directory = Path.Combine("TestResults", "saves", "LE-003", Guid.NewGuid().ToString("N"));
			Assert.That(Directory.Exists(directory), Is.False);
			Directory.CreateDirectory(directory);
			try
			{
				File.Copy(
					Path.Combine(fixtureDirectory, ProfileRepository.Slot + ".json"),
					Path.Combine(directory, ProfileRepository.Slot + ".json")
				);
				File.Copy(
					Path.Combine(fixtureDirectory, SettingsRepository.Slot + ".json"),
					Path.Combine(directory, SettingsRepository.Slot + ".json")
				);

				var profileLoad = new ProfileRepository(new SaveStore(directory), _curriculum).LoadAsync().GetAwaiter();
				while (!profileLoad.IsCompleted)
					yield return null;

				var profile = profileLoad.GetResult();
				Assert.That(profile.attempts, Is.EqualTo(expectedAttempts));
				Assert.That(profile.items, Has.Count.EqualTo(expectedItems));
				Assert.That(profile.lastUnit, Is.EqualTo(expectedLastUnit));

				var settingsLoad = new SettingsRepository(new SaveStore(directory)).LoadAsync().GetAwaiter();
				while (!settingsLoad.IsCompleted)
					yield return null;

				var settings = settingsLoad.GetResult();
				Assert.That(settings.theme, Is.EqualTo(expectedTheme));
				Assert.That(settings.welcomed, Is.EqualTo(expectedWelcomed));
				Assert.That(settings.difficulty, Has.Count.EqualTo(expectedDifficultyAnswers));
			}
			finally
			{
				if (Directory.Exists(directory))
					Directory.Delete(directory, true);
			}
		}
	}
}