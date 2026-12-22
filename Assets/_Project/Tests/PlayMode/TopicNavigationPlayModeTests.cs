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
					Assert.That(Root.Q<Label>("todayGoal").text, Does.Contain(routeUnit.title));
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
				var saved = JsonUtility.FromJson<Profile>(File.ReadAllText(profilePath));
				Assert.That(saved.lastUnit, Is.EqualTo(routeUnit.id));
			}
		}
	}
}