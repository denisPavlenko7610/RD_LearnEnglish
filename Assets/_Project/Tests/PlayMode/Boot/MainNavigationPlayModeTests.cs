using System;
using System.Collections;
using System.IO;
using System.Linq;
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
	public sealed class MainNavigationPlayModeTests : BootFlowTestBase
	{
		[UnityTest]
		public IEnumerator EscapeClosesProgressAndReturnsToHome()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && Shown("mainNavigation"));

			Press("mainNavProgress");
			Assert.That(Shown("progressScreen"), Is.True);
			SendKey(Root.Q<Label>("progressScreenTitle"), KeyCode.Escape);

			Assert.That(Shown("progressScreen"), Is.False);
			Assert.That(Shown("homeScreen"), Is.True);
		}

		[UnityTest]
		public IEnumerator MainNavigationKeepsSavedSettingsAndBlocksUnsavedPersonalEntryExit()
		{
			var settings = new AppSettings
			{
				theme = AppThemes.Ocean,
				focus = StudyFocus.Work,
				welcomed = true,
				lastLearningUtc = DateTime.UtcNow.AddDays(-1).ToString("O")
			};
			Directory.CreateDirectory(_directory);
			string settingsPath = Path.Combine(_directory, SettingsRepository.Slot + ".json");
			File.WriteAllText(settingsPath, JsonUtility.ToJson(settings));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && Shown("mainNavigation"));

			Assert.That(Root.Q<Button>("mainNavToday").text, Is.EqualTo("Сегодня"));
			Assert.That(Root.Q<Button>("mainNavPractice").text, Is.EqualTo("Практика"));
			Assert.That(Root.Q<Button>("mainNavWords"), Is.Null);
			Assert.That(Root.Q<Button>("mainNavProgress").text, Is.EqualTo("Прогресс"));
			AssertTodayOverviewVisible();
			Assert.That(Root.Q<Button>("progressButton").text, Is.EqualTo("Дорожная карта"));
			Press("mainNavPractice");
			Assert.That(Root.Q<Button>("mainNavPractice").ClassListContains("selected"), Is.True);
			Press("personalVocabularyButton");
			Assert.That(Shown("personalVocabularyScreen"), Is.True);
			Assert.That(Shown("personalVocabularyExport"), Is.True);
			Press("personalVocabularyAdd");
			Root.Q<TextField>("personalEntryTerm").value = "meeting";
			Assert.That(Shown("mainNavigation"), Is.False);
			Assert.That(Root.Q<Button>("mainNavProgress").enabledSelf, Is.False);
			Assert.That(Root.Q<TextField>("personalEntryTerm").value, Is.EqualTo("meeting"));
			Press("personalEntryCancel");
			Assert.That(Shown("mainNavigation"), Is.True);

			Press("mainNavProgress");
			Assert.That(Shown("progressScreen"), Is.True);
			var roadmap = Root.Q<ListView>("courseRoadmapList");
			Assert.That(roadmap, Is.Not.Null);
			Assert.That(roadmap.itemsSource.Count, Is.GreaterThan(0));
			Assert.That(Root.Q<Label>("courseRoadmapTitle").text, Is.EqualTo("Темы курса по порядку"));
			Press("mainNavPractice");
			Assert.That(Shown("homeScreen"), Is.True);
			Press("personalVocabularyButton");
			Assert.That(Shown("personalVocabularyScreen"), Is.True);
			Press("mainNavProgress");
			Assert.That(Shown("progressScreen"), Is.True);
			Press("mainNavPractice");
			Assert.That(Shown("homeScreen"), Is.True);
			Assert.That(Root.Q<Button>("mainNavPractice").ClassListContains("selected"), Is.True);
			Press("mainNavProgress");
			Assert.That(Shown("progressScreen"), Is.True);
			Press("settingsButton");
			Assert.That(Root.Q<Button>("themeOcean").ClassListContains("selected"), Is.True);
			Assert.That(Root.Q<Button>("focusWork").ClassListContains("selected"), Is.True);
			Press("themeForest");
			yield return WaitFor(() => Root.Q<Label>("settingsStatus").text == "Настройки сохранены");
			Press("mainNavToday");
			Assert.That(Shown("homeScreen"), Is.True);
			Assert.That(Shown("progressScreen"), Is.False);
			Assert.That(Root.Q<Button>("mainNavToday").ClassListContains("selected"), Is.True);

			var savedSettings = JsonUtility.FromJson<AppSettings>(ReadSave(settingsPath));
			Assert.That(savedSettings.theme, Is.EqualTo(AppThemes.Forest));
			Assert.That(savedSettings.focus, Is.EqualTo(StudyFocus.Work));
			Assert.That(savedSettings.welcomed, Is.True);
			Assert.That(savedSettings.lastLearningUtc, Is.EqualTo(settings.lastLearningUtc));
		}

		[UnityTest]
		public IEnumerator BootPreservesV1ProfileWithoutCreatingOrMigratingV2BeforeFirstRelease()
		{
			var curriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var unit = curriculum.units.Single(item => item.id == "a2.change-booking");
			var profile = LearningPolicy.Record(new Profile(), unit.id, unit.exercises[0], true, false, DateTime.UtcNow);
			var document = new ProfileDocument
			{
				version = profile.version,
				attempts = profile.attempts,
				lastUnit = profile.lastUnit,
				items = profile.items,
				recentReviews = profile.recentReviews
			};
			Directory.CreateDirectory(_directory);
			string v1Path = Path.Combine(_directory, ProfileRepository.Slot + ".json");
			string originalV1 = JsonUtility.ToJson(document);
			File.WriteAllText(v1Path, originalV1);
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Assert.That(ReadSave(v1Path), Is.EqualTo(originalV1));
			Assert.That(File.Exists(Path.Combine(_directory, SkillProfileRepository.Slot + ".json")), Is.False);
		}
	}
}