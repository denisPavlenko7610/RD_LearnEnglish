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
	public sealed class TopicNavigationPlayModeTests : BootFlowTestBase
	{
		[UnityTest]
		public IEnumerator ThemeChipFiltersTopicsAndMovesToTheNearestLevelWithContent()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Assert.That(Shown("subjectNote"), Is.False);
			var techCard = Root.Q<Button>("subjectTech");
			Assert.That(techCard.Q<Label>(className: "subject-name").text, Is.Not.Empty);
			Assert.That(techCard.Q<Label>(className: "subject-rung").text, Is.EqualTo("A2"));
			Assert.That(techCard.Q<Label>(className: "subject-evidence").text, Does.Contain(" 0 "));
			Assert.That(Root.Q<Button>("subjectPeople").Q<Label>(className: "subject-rung").text, Is.EqualTo("Старт"));
			Press("subjectTech");
			var tech = curriculum.units.First(x => x.theme == "tech");
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(tech.title));
			Assert.That(Shown("subjectNote"), Is.True);
			Assert.That(Root.Q<Button>("levelA1").ClassListContains("empty"), Is.True);
			Assert.That(Root.Q<Button>("levelA2").ClassListContains("empty"), Is.False);
			Press("levelA1");
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(tech.title));
			Press("subjectAll");
			Assert.That(Shown("subjectNote"), Is.False);
			Assert.That(Root.Q<Button>("levelA1").ClassListContains("empty"), Is.False);
			Assert.That(Shown("ladder"), Is.False);
		}

		[UnityTest]
		public IEnumerator TopicPreviewShowsActivitiesLessonCountAndApproximateTime()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var unit = curriculum.units.First(x => x.exercises.Any(exercise => exercise.options.Length > 0));
			int lessonCount = unit.exercises.Where(exercise => exercise.lesson > 0)
				.Select(exercise => exercise.lesson)
				.Distinct()
				.Count();
			if (lessonCount == 0)
				lessonCount = 1;
			int approximateMinutes = ((unit.exercises.Length * 45 + 299) / 300) * 5;
			if (approximateMinutes == 0)
				approximateMinutes = 5;

			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen"));
			Press("mainNavPractice");
			var search = Root.Q<TextField>("topicSearch");
			search.value = unit.title;
			yield return WaitFor(() => Shown("topicResults"));
			int row = Enumerable.Range(0, 8).First(index => Shown("topicResult" + index) &&
				Root.Q<Button>("topicResult" + index).Q<Label>(className: "ladder-title").text == unit.title);
			Press("topicResult" + row);

			var activities = Root.Q<Label>("topicActivities");
			var estimate = Root.Q<Label>("topicLessonEstimate");
			Assert.That(activities, Is.Not.Null);
			Assert.That(activities.text, Does.Contain("выбор"));
			Assert.That(estimate, Is.Not.Null);
			Assert.That(estimate.text, Does.Contain("Уроки: " + lessonCount));
			Assert.That(estimate.text, Does.Contain("около " + approximateMinutes + " мин"));
		}

		[UnityTest]
		public IEnumerator SearchFindsATopicInBothLanguagesAndKeepsTheTodayRoute()
		{
			Directory.CreateDirectory(_directory);
			File.WriteAllText(
				Path.Combine(_directory, ProfileRepository.Slot + ".json"),
				JsonUtility.ToJson(new Profile { lastUnit = "a1.introductions" })
			);
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));
			string route = Root.Q<Label>("headline").text;
			Press("mainNavPractice");
			var search = Root.Q<TextField>("topicSearch");

			search.value = "travel";
			Assert.That(Shown("topicResult0"), Is.True);
			search.value = "поездка";
			Assert.That(Shown("topicResults"), Is.True);
			Assert.That(Shown("subjectTabs"), Is.False);
			Assert.That(Shown("practiceTools"), Is.False);
			string title = Root.Q<Button>("topicResult0").Q<Label>(className: "ladder-title").text;
			Assert.That(title, Does.Contain("оездк"));
			Press("topicResult0");
			Assert.That(Shown("practiceTopic"), Is.True);
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(title));
			Assert.That(Shown("ladder"), Is.True);
			Assert.That(Root.Q<Label>("headline").text, Is.EqualTo(route));

			Press("practiceBack");
			Assert.That(search.value, Is.EqualTo("поездка"));
			Assert.That(Shown("topicResults"), Is.True);
			search.value = "zzzz";
			Assert.That(Shown("topicResult0"), Is.False);
			Assert.That(Root.Q<Label>("topicResultsNote").text, Is.Not.Empty);
			Press("topicSearchClear");
			Assert.That(search.value, Is.Empty);
			Assert.That(Shown("topicResults"), Is.False);
			Assert.That(Shown("subjectTabs"), Is.True);
			Assert.That(Shown("practiceTools"), Is.True);

			search.value = "travel";
			Press("mainNavPractice");
			Assert.That(search.value, Is.Empty);
			Press("filterWords");
			Press("practiceBack");
			Assert.That(Shown("subjectTabs"), Is.True);
			Assert.That(Root.Q<Button>("filterAll").ClassListContains("selected"), Is.True);
		}

		[UnityTest]
		public IEnumerator CatalogCardsKeepEqualWidthsAndEveryToolHasADescription()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen"));
			Press("mainNavPractice");
			var app = Root.Q("appRoot");
			var tools = Root.Query<Button>(className: "tool-button").ToList();
			Assert.That(tools, Has.Count.EqualTo(6));
			foreach (var tool in tools)
			{
				Assert.That(tool.Q<Label>(className: "tool-name").text, Is.Not.Empty);
				Assert.That(tool.Q<Label>(className: "tool-note").text, Is.Not.Empty);
				Assert.That(tool.Q(className: "tool-icon"), Is.Not.Null);
			}

			foreach (int width in new[] { 1280, 960, 600 })
			{
				Root.style.width = width;
				foreach (string look in new[] { "calm", "city", "manga", "neon", "race" })
				{
					foreach (string name in new[] { "calm", "city", "manga", "neon", "race" })
						app.EnableInClassList("look-" + name, name == look);
					app.EnableInClassList("look-poster", look != "calm");
					for (int frame = 0; frame < 5; frame++)
						yield return null;

					var widths = Root.Query<Button>(className: "subject-card").ToList()
						.Select(card => card.worldBound.width).ToArray();
					Assert.That(widths.Max() - widths.Min(), Is.LessThan(2), look + " at " + width);
					Assert.That(widths.Max(), Is.LessThan(Root.Q("subjectTabs").worldBound.width * 0.6f), look + " at " + width);
				}
			}
		}

		[UnityTest]
		public IEnumerator NextUnitStaysWithinTheSelectedTheme()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var siblings = curriculum.units
				.GroupBy(x => new { x.theme, x.level })
				.First(x => x.Count() > 1)
				.ToArray();
			string subject = char.ToUpperInvariant(siblings[0].theme[0]) + siblings[0].theme.Substring(1);
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Press("subject" + subject);
			Press("level" + siblings[0].level);
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(siblings[0].title));
			Press("nextUnit");
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(siblings[1].title));
			Assert.That(Shown("subjectNote"), Is.True);
		}

		[UnityTest]
		public IEnumerator ThemeLadderListsEveryUnitOfTheChosenThemeAndSelectsOne()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Assert.That(Shown("ladder"), Is.False);
			Press("subjectWork");
			Assert.That(Shown("ladder"), Is.True);
			var units = curriculum.units.Where(x => x.theme == "work").ToArray();
			var rows = Root.Query<Button>(className: "ladder-row").ToList().ToArray();
			var listed = rows.Take(units.Length).ToArray();
			Assert.That(rows.Count(x => !x.ClassListContains("hidden")), Is.EqualTo(units.Length));
			Assert.That(listed[0].Q<Label>(className: "ladder-title").text, Is.EqualTo(units[0].title));
			Assert.That(listed[0].Q<Label>(className: "ladder-level").text, Is.EqualTo(units[0].level));
			Assert.That(listed[0].ClassListContains("selected"), Is.True);
			Assert.That(listed.Count(x => !x.Q<Label>(className: "ladder-tag").ClassListContains("hidden")), Is.EqualTo(1));
			Assert.That(listed[0].Q<Label>(className: "ladder-tag").ClassListContains("hidden"), Is.False);
			int levelSections = units.Select((unit, index) => index == 0 || unit.level != units[index - 1].level).Count(isNewSection => isNewSection);
			Assert.That(
				listed.Count(x => x.Q<Label>(className: "ladder-level").text != string.Empty),
				Is.EqualTo(levelSections)
			);

			int last = units.Length - 1;
			Press("ladderRow" + last.ToString("00"));
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(units[last].title));
			Assert.That(listed[last].ClassListContains("selected"), Is.True);
			Assert.That(listed[0].ClassListContains("selected"), Is.False);
			Press("filterWords");
			Assert.That(Shown("ladder"), Is.False);
		}

		[UnityTest]
		public IEnumerator EveryAvailableThemeOpensItsTopicsAndManualPracticePreservesTodayRoute()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var routeUnit = curriculum.units.Single(unit => unit.id == "a1.introductions");
			var profile = new Profile { lastUnit = routeUnit.id };
			Directory.CreateDirectory(_directory);
			string profilePath = Path.Combine(_directory, ProfileRepository.Slot + ".json");
			File.WriteAllText(profilePath, JsonUtility.ToJson(profile));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var themes = Themes.Ids.Where(theme => curriculum.units.Any(unit => unit.theme == theme)).ToArray();
			Assert.That(themes, Is.Not.Empty);
			foreach (string theme in themes)
			{
				var units = curriculum.units.Where(unit => unit.theme == theme).ToArray();
				string buttonName = "subject" + char.ToUpperInvariant(theme[0]) + theme.Substring(1);
				var subjectButton = Root.Q<Button>(buttonName);
				Assert.That(subjectButton, Is.Not.Null);
				Assert.That(subjectButton.enabledInHierarchy, Is.True);
				Press(subjectButton);

				var rows = Root.Query<Button>(className: "ladder-row").ToList()
					.Where(row => !row.ClassListContains("hidden"))
					.ToArray();
				Assert.That(rows, Has.Length.EqualTo(units.Length));
				for (int index = 0; index < units.Length; index++)
				{
					Assert.That(rows[index].Q<Label>(className: "ladder-title").text, Is.EqualTo(units[index].title));
					Press(rows[index]);
					Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(units[index].title));
					Assert.That(Root.Q<Label>("headline").text, Is.EqualTo(routeUnit.title));
				}

				Press(subjectButton);
				Press(rows[0]);
				Press("startButton");
				var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
				var session = GetPrivateMember<LessonSession>(view, "Session");
				Assert.That(session.Source, Is.EqualTo(SessionPlanner.ManualPracticeSource));
				Assert.That(session.Unit.id, Is.EqualTo(units[0].id));
				Assert.That(session.Profile.lastUnit, Is.EqualTo(routeUnit.id));
				Press("homeButton");
				yield return WaitFor(() => Shown("homeScreen"));
				var saved = JsonUtility.FromJson<Profile>(ReadSave(profilePath));
				Assert.That(saved.lastUnit, Is.EqualTo(routeUnit.id));
			}
		}
	}
}