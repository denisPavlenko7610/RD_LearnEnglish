using System;
using System.Collections;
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
	public sealed class TodayOverviewPlayModeTests : BootFlowTestBase
	{
		[UnityTest]
		public IEnumerator TodayKeepsPlanVisibleAndPracticeHasItsOwnSurface()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") &&
				!string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Assert.That(Shown("todaySection"), Is.True);
			Assert.That(Shown("practiceSection"), Is.False);
			AssertTodayOverviewVisible();
			yield return null;
			Assert.That(Root.Q<ScrollView>("homeScreen").scrollOffset.y, Is.Zero);
			var home = Root.Q<ScrollView>("homeScreen").contentViewport.worldBound;
			foreach (string name in new[] { "welcomeTitle", "welcomeZero", "welcomeFind" })
				Assert.That(home.Contains(Root.Q(name).worldBound.center), Is.True, name);
			Assert.That(Root.Q<Label>("todayGoal").text, Is.Not.Empty);
			Assert.That(Root.Q<Label>("todayComposition").text, Is.Not.Empty);
			Press("time5");
			Assert.That(Root.Q<Button>("time5").ClassListContains("selected"), Is.True);
			AssertTodayOverviewVisible();
			Press("mainNavPractice");
			Assert.That(Shown("practiceSection"), Is.True);
			Assert.That(Shown("todaySection"), Is.False);
			Press("mainNavToday");
			Assert.That(Shown("todaySection"), Is.True);
			Assert.That(Shown("practiceSection"), Is.False);
			AssertTodayOverviewVisible();
			Assert.That(Shown("welcomeChoose"), Is.True);
			Press("welcomeChoose");
			Assert.That(Shown("practiceSection"), Is.True);
			Assert.That(Shown("todaySection"), Is.False);
			Assert.That(Shown("welcomeCard"), Is.False);
			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			yield return WaitFor(
				() => !GetPrivateMember<SettingsSession>(view, "SettingsSession").HasPendingSave,
				"welcome choice settings save"
			);
		}

		[UnityTest]
		public IEnumerator TodayOverviewShowsRouteGoalAndPlanPreviewAndStartRemainsOneClick()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var routeUnit = curriculum.units[0];
			var profile = new Profile();
			var request = new SessionRequest
			{
				source = SessionPlanner.TodaySource,
				budget = 10,
				seed = profile.attempts,
				resumeUnitId = routeUnit.id,
				maxRepairs = 2
			};
			var expectedPlan = BuildExpectedPlan(request, curriculum, profile, DateTime.UtcNow);
			Assert.That(expectedPlan.steps, Is.Not.Empty);
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));
			AssertTodayOverviewVisible();

			Assert.That(Root.Q<Button>("time10").ClassListContains("selected"), Is.True);
			Assert.That(Root.Q<Label>("headline").text, Is.EqualTo(routeUnit.title));
			Assert.That(Root.Q<Label>("subtitle").text, Is.EqualTo(routeUnit.goal));
			int newGoalCount = expectedPlan.steps.Select(step => step.unitId).Distinct().Count();
			Assert.That(
				Root.Q<Label>("todayComposition").text,
				Is.EqualTo($"План: {expectedPlan.steps.Length} шагов · повторений: 0 · новых целей: {newGoalCount}"));
			Assert.That(Root.Q<Button>("continueButton").text, Is.EqualTo("Начать занятие"));
			Assert.That(Shown("practiceSection"), Is.False);
			Assert.That(Shown("todayOverview"), Is.True);
			var lightPlan = BuildExpectedPlan(
				new SessionRequest
				{
					source = SessionPlanner.TodaySource,
					budget = 5,
					seed = profile.attempts,
					resumeUnitId = routeUnit.id,
					maxRepairs = 2
				},
				curriculum,
				profile,
				DateTime.UtcNow
			);
			Press("time5");
			Assert.That(
				Root.Q<Label>("todayComposition").text,
				Is.EqualTo($"План: {lightPlan.steps.Length} шагов · повторений: 0 · новых целей: {lightPlan.steps.Select(step => step.unitId).Distinct().Count()}"));
			Assert.That(profile.attempts, Is.Zero);
			Press("time10");

			Press("continueButton");
			Assert.That(Shown("lessonIntro"), Is.True);
			Press("beginButton");
			Assert.That(Root.Q<Label>("lessonStep").text, Is.EqualTo($"Шаг 1 из {expectedPlan.steps.Length}"));
			Press("homeButton");
			Assert.That(Shown("homeScreen"), Is.True);
		}
	}
}