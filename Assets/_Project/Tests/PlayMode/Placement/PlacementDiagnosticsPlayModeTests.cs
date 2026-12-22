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
	public sealed class PlacementDiagnosticsPlayModeTests : BootFlowTestBase
	{
		[UnityTest]
		public IEnumerator PlacementDiagnosticsUseWritingAndSpeakingSelfReportWithoutProgress()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var writing = curriculum.placementProbes.Single(probe =>
				probe.skill == PlacementSkills.Writing && probe.level == "A1");
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Press("welcomeFind");
			Press("placeUnknown");
			Press("placeUnknown");
			Press("placeUnknown");
			Assert.That(Shown("placementResult"), Is.True);
			Press("placementDiagnosticsButton");
			Assert.That(Shown("placementDiagnostics"), Is.True);
			Assert.That(Root.Q<Label>("placementWritingPrompt").text, Is.EqualTo(writing.prompt));
			Assert.That(Root.Q<TextField>("placementWritingInput"), Is.Not.Null);
			Assert.That(Root.Q("placementListeningPanel"), Is.Null);
			Assert.That(Root.Q("placementListeningUnavailable"), Is.Null);

			Root.Q<TextField>("placementWritingInput").value = writing.samples[0];
			Press("placementWritingCheck");
			Assert.That(Shown("placementWritingSamples"), Is.True);
			StringAssert.Contains("Ответ совпал", Root.Q<Label>("placementWritingStatus").text);
			Press("placementSpeakingFamiliar");
			StringAssert.Contains("не подтверждает навык", Root.Q<Label>("placementSpeakingStatus").text);
			Press("placementProbeSkip");
			Assert.That(Shown("placementResult"), Is.True);
			Press("placementManual");
			Assert.That(Shown("homeScreen"), Is.True);
			StringAssert.Contains("по памяти 0/", Root.Q<Label>("homeCourseProgress").text);
			StringAssert.Contains("через время 0", Root.Q<Label>("homeCourseProgress").text);
			StringAssert.Contains("встречалось 0", Root.Q<Label>("homeCourseProgress").text);
		}

		[UnityTest]
		public IEnumerator PlacementWithNoAnswersRecommendsStartAndLeavingKeepsTheWelcome()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Press("welcomeFind");
			Press("placeUnknown");
			Press("placeUnknown");
			Press("placeUnknown");
			Assert.That(Shown("placementResult"), Is.True);
			StringAssert.Contains("Старт", Root.Q<Label>("placementResultTitle").text);
			Press("placementAgain");
			Assert.That(Shown("placementQuestion"), Is.True);
			Press("placeLeave");
			Assert.That(Shown("homeScreen"), Is.True);
			Assert.That(Shown("placementScreen"), Is.False);
			Assert.That(Shown("welcomeCard"), Is.True);
		}
	}
}