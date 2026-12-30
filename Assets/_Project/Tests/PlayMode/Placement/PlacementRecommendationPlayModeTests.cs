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
	public sealed class PlacementRecommendationPlayModeTests : BootFlowTestBase
	{
		[UnityTest]
		public IEnumerator PlacementRecommendsALevelStartsEligibleContentAndWritesNoProgress()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Assert.That(Shown("welcomeFind"), Is.True);
			Press("welcomeFind");
			Assert.That(Shown("placementScreen"), Is.True);
			Assert.That(Shown("homeScreen"), Is.False);
			foreach (var item in curriculum.placement)
			{
				Assert.That(Shown("placementQuestion"), Is.True);
				Assert.That(Root.Q<Label>("placementText").text, Is.EqualTo(item.text));
				Press(Enumerable.Range(0, 4).Select(x => "place" + x).First(x => Root.Q<Button>(x).text == item.answer));
			}
			Assert.That(Shown("placementResult"), Is.True);
			Assert.That(Shown("placementQuestion"), Is.False);
			StringAssert.Contains("B2", Root.Q<Label>("placementResultTitle").text);
			Assert.That(Root.Q<Button>("placementStart").text, Is.EqualTo("Начать доступное занятие"));
			Press("placementStart");
			yield return WaitFor(() => Shown("lessonScreen"));
			string startedLevel = Root.Q<Label>("lessonLevel").text;
			Assert.That(
				curriculum.units.Any(unit => unit.level == startedLevel && UnitStatus.IsEligibleForToday(unit.status)),
				Is.True
			);
			var session = GetPrivateMember<LessonSession>(UnityEngine.Object.FindAnyObjectByType<EverydayView>(), "Session");
			Assert.That(session.Profile.attempts, Is.Zero);
		}

		[UnityTest]
		public IEnumerator PlacementManualChoiceShowsLevelTabsAndAllowsAnotherLevel()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Press("welcomeFind");
			foreach (var item in curriculum.placement)
				Press(Enumerable.Range(0, 4).Select(x => "place" + x)
					.First(x => Root.Q<Button>(x).text == item.answer));

			Press("placementManual");
			Assert.That(Shown("homeScreen"), Is.True);
			Assert.That(Shown("levelTabs"), Is.True);
			Assert.That(Root.Q<Button>("levelB2").ClassListContains("selected"), Is.True);
			Press("levelA1");
			Assert.That(Root.Q<Button>("levelA1").ClassListContains("selected"), Is.True);
			Assert.That(Root.Q<Label>("topicTitle").text,
				Is.EqualTo(curriculum.units.First(unit => unit.level == "A1").title));
		}
	}
}