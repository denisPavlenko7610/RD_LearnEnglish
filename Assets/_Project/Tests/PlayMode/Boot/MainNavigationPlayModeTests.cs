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
		public IEnumerator BackClosesLayersThenReturnsToTodayAndLeavesOnlyFromThere()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && Shown("mainNavigation"));
			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			Assert.That(GetPrivateMember<bool>(view, "BackLeavesApp"), Is.False);

			int exits = 0;
			SetPrivateMember(view, "LeaveApp", (Action)(() => exits++));
			SendKey(Root.Q("homeScreen"), KeyCode.Escape);
			Assert.That(exits, Is.Zero);

			SetPrivateMember(view, "BackLeavesApp", true);
			Press("mainNavPractice");
			Press("subjectWork");
			Press("settingsButton");
			SendKey(Root.Q("settingsScreen"), KeyCode.Escape);
			Assert.That(Shown("practiceTopic"), Is.True);
			SendKey(Root.Q("homeScreen"), KeyCode.Escape);
			Assert.That(Shown("practiceCatalog"), Is.True);
			SendKey(Root.Q("homeScreen"), KeyCode.Escape);
			AssertSection("mainNavToday");
			Assert.That(Shown("todaySection"), Is.True);
			Assert.That(exits, Is.Zero);

			SendKey(Root.Q("homeScreen"), KeyCode.Escape);
			Assert.That(exits, Is.EqualTo(1));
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
			var roadmap = Root.Q<ListView>("courseRoadmapListA1");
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
		public IEnumerator PracticeToolsKeepTheSectionTabsAndShareOneBackRule()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && Shown("mainNavigation"));
			Press("mainNavPractice");

			foreach (var (open, screen, back) in new[]
				{
					("vocabularyButton", "vocabularyScreen", "vocabularyBack"),
					("pictureVocabularyButton", "vocabularyScreen", "vocabularyBack"),
					("phrasebookButton", "vocabularyScreen", "vocabularyBack"),
					("personalVocabularyButton", "personalVocabularyScreen", "personalVocabularyBack"),
					("storiesButton", "storyScreen", "storyLibraryBack")
				})
			{
				Press(open);
				AssertOnlyScreen(screen);
				AssertSection("mainNavPractice");
				Assert.That(Shown("mainNavigation"), Is.True, open);
				Assert.That(Root.Q<Button>(back).text, Is.EqualTo("К практике"), open);
				Press(back);
				AssertOnlyScreen("homeScreen");
				Assert.That(Shown("practiceCatalog"), Is.True, open);

				Press(open);
				SendKey(Root.Q(screen), KeyCode.Escape);
				AssertOnlyScreen("homeScreen");

				Press(open);
				Press("settingsButton");
				AssertOnlyScreen("settingsScreen");
				AssertSection(null);
				Assert.That(HeaderShown("settingsBack"), Is.True, open);
				Assert.That(HeaderShown(back), Is.False, open);
				Press("settingsBack");
				AssertOnlyScreen(screen);
				Assert.That(HeaderShown(back), Is.True, open);
				Press("settingsButton");
				SendKey(Root.Q("settingsScreen"), KeyCode.Escape);
				AssertOnlyScreen(screen);
				AssertSection("mainNavPractice");

				Press("settingsButton");
				Press("mainNavProgress");
				AssertOnlyScreen("progressScreen");
				AssertSection("mainNavProgress");
				Press("mainNavPractice");
				AssertOnlyScreen("homeScreen");

				Press(open);
				Press("mainNavToday");
				AssertOnlyScreen("homeScreen");
				Assert.That(Shown("todaySection"), Is.True, open);
				AssertSection("mainNavToday");
				Press("mainNavPractice");
			}

			Press("subjectWork");
			Assert.That(Shown("practiceTopic"), Is.True);
			SendKey(Root.Q("homeScreen"), KeyCode.Escape);
			Assert.That(Shown("practiceCatalog"), Is.True);
		}

		[UnityTest]
		public IEnumerator LeavingAnOpenStoryByATabReturnsToTheLibraryNextTime()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && Shown("mainNavigation"));
			foreach (string tab in new[] { "mainNavToday", "mainNavProgress" })
			{
				Press("mainNavPractice");
				Press("storiesButton");
				Press("storyCardOpen0");
				Assert.That(Shown("storyReader"), Is.True);
				Assert.That(Root.Q<Button>("storyLibraryBack").text, Is.EqualTo("К историям"));
				Press(tab);
				Press("mainNavPractice");
				Press("storiesButton");
				Assert.That(Shown("storyLibrary"), Is.True);
				Assert.That(Shown("storyReader"), Is.False);
				Press("storyLibraryBack");
				AssertOnlyScreen("homeScreen");
			}
		}

		[UnityTest]
		public IEnumerator PlacementHidesTheTabsKeepsItsStateInSettingsAndStepsBackOneLevel()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && Shown("mainNavigation"));
			Press("welcomeFind");
			Assert.That(Shown("mainNavigation"), Is.False);
			Assert.That(Root.Q<Button>("placementBack").text, Is.EqualTo("К плану дня"));
			Press("placeUnknown");
			string step = Root.Q<Label>("placementStep").text;
			Press("settingsButton");
			AssertOnlyScreen("settingsScreen");
			Assert.That(Shown("mainNavigation"), Is.False);
			Press("settingsDone");
			AssertOnlyScreen("placementScreen");
			Assert.That(Root.Q<Label>("placementStep").text, Is.EqualTo(step));

			Press("placeUnknown");
			Press("placeUnknown");
			Assert.That(Shown("placementResult"), Is.True);
			Press("placementDiagnosticsButton");
			Assert.That(Root.Q<Button>("placementBack").text, Is.EqualTo("К результату"));
			SendKey(Root.Q("placementScreen"), KeyCode.Escape);
			Assert.That(Shown("placementResult"), Is.True);
			Assert.That(Shown("placementDiagnostics"), Is.False);
			Assert.That(Root.Q<Button>("placementBack").text, Is.EqualTo("К плану дня"));

			Press("placementManual");
			AssertOnlyScreen("homeScreen");
			Assert.That(Shown("practiceSection"), Is.True);
			AssertSection("mainNavPractice");
		}

		[UnityTest]
		public IEnumerator LessonHidesTheTabsAndSettingsReturnToTheSameAnswer()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && Shown("mainNavigation"));
			PreferTyping();
			Press("mainNavPractice");
			Press("vocabularyButton");
			Root.Q<TextField>("vocabularySearch").value = "phase out";
			PressVocabularyExercise();
			Assert.That(Shown("mainNavigation"), Is.False);
			Assert.That(Root.Q<Button>("homeButton").text, Is.EqualTo("К словарю"));
			Root.Q<TextField>("answerInput").value = "phase";
			Press("settingsButton");
			Assert.That(Shown("mainNavigation"), Is.False);
			Press("settingsDone");
			AssertOnlyScreen("lessonScreen");
			Assert.That(Root.Q<TextField>("answerInput").value, Is.EqualTo("phase"));

			Press("addExerciseToPersonalVocabulary");
			Assert.That(Shown("mainNavigation"), Is.False);
			Assert.That(Root.Q<Button>("personalVocabularyBack").text, Is.EqualTo("К занятию"));
			Press("personalVocabularyBack");
			AssertOnlyScreen("lessonScreen");
			Press("skipButton");
			yield return WaitFor(() => Shown("advanceButton"));
			Assert.That(Root.Q<Button>("homeButton").text, Is.EqualTo("К словарю"));
			Press("homeButton");
			yield return WaitFor(() => Shown("vocabularyScreen"));
			AssertOnlyScreen("vocabularyScreen");
			Assert.That(Shown("mainNavigation"), Is.True);
		}

		private void AssertOnlyScreen(string expected)
		{
			string[] screens = { "homeScreen", "vocabularyScreen", "personalVocabularyScreen", "progressScreen",
				"storyScreen", "placementScreen", "lessonScreen", "settingsScreen" };
			Assert.That(screens.Where(Shown), Is.EqualTo(new[] { expected }));
		}

		private bool HeaderShown(string button) =>
			Shown(button) && !Root.Q(button).parent.ClassListContains("hidden");

		private void AssertSection(string expected)
		{
			string[] tabs = { "mainNavToday", "mainNavPractice", "mainNavProgress" };
			Assert.That(tabs.SingleOrDefault(tab => Root.Q<Button>(tab).ClassListContains("selected")),
				Is.EqualTo(expected));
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