using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
	public sealed class MissionChatPlayModeTests : BootFlowTestBase
	{
		private SessionCheckpoint[] ReadStoredCheckpoints()
		{
			var checkpoints = new List<SessionCheckpoint>();
			string skillPath = Path.Combine(_directory, SkillProfileRepository.Slot + ".json");
			if (File.Exists(skillPath))
			{
				var skillProfile = JsonUtility.FromJson<SkillProfile>(ReadSave(skillPath));
				skillProfile.Normalize();
				if (skillProfile.sessionCheckpoint != null && !skillProfile.sessionCheckpoint.IsEmpty)
					checkpoints.Add(skillProfile.sessionCheckpoint);
			}

			string profilePath = Path.Combine(_directory, ProfileRepository.Slot + ".json");
			if (File.Exists(profilePath))
			{
				var checkpoint = JsonUtility.FromJson<ProfileDocument>(ReadSave(profilePath)).CheckpointOrNull;
				if (checkpoint != null)
					checkpoints.Add(checkpoint);
			}

			return checkpoints.Where(checkpoint => checkpoint != null).ToArray();
		}

		[UnityTest]
		public IEnumerator MissionChatKeepsOnlyAuthoredSelfCheckAndRetriesExitCheckpointSafely()
		{
			WriteRouteProfile("a2.past");
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text),
				"home before authored clinic mission"
			);

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			OpenTodayDetails();
			Press("time5");
			StartToday(view);
			yield return AdvanceToMission();

			Assert.That(Root.Q<Button>("missionSpeak"), Is.Null);
			Assert.That(Root.Q<Label>("missionAudioStatus"), Is.Null);
			Assert.That(Root.Q<Label>("missionRole").text, Is.EqualTo("Sam · администратор клиники"));
			StringAssert.Contains("Попросите перенести", Root.Q<Label>("missionGoal").text);
			Assert.That(Root.Q<Label>("missionSpeaker0").text, Is.EqualTo("Sam · администратор клиники"));
			StringAssert.Contains("Tuesday at 10 a.m.", Root.Q<Label>("missionText0").text);

			const string unlistedResponse = "Could you change my visit to later?";
			Root.Q<TextField>("missionAnswer").value = unlistedResponse;
			Press("missionSubmit");
			yield return WaitFor(
				() => Shown("missionFeedback") && Root.Q<Label>("missionSaveStatus").text.Contains("Самопроверка"),
				"saved self-check feedback for unlisted response"
			);
			StringAssert.Contains("Could we move the appointment to the afternoon?", Root.Q<Label>("missionFeedback").text);
			Assert.That(Root.Q<Label>("missionText1").text, Is.EqualTo("Ответ для самопроверки"));
			var checkpoint = ReadStoredCheckpoint();
			Assert.That(checkpoint.missionCheckpoint.evidence[0].outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			StringAssert.DoesNotContain(unlistedResponse, JsonUtility.ToJson(checkpoint));

			Press("missionHint");
			Assert.That(Shown("missionHintText"), Is.True);
			StringAssert.Contains("Could I have an afternoon appointment", Root.Q<Label>("missionHintText").text);
			Root.Q<TextField>("missionAnswer").value = "Could I have an afternoon appointment?";
			Press("missionSubmit");
			yield return WaitFor(() => Root.Q<Label>("missionPrompt").text.Contains("Подтвердите"));
			checkpoint = ReadStoredCheckpoint();
			Assert.That(checkpoint.missionCheckpoint.evidence, Has.Length.EqualTo(2));
			Assert.That(checkpoint.missionCheckpoint.evidence[1].assisted, Is.True);
			Assert.That(checkpoint.missionCheckpoint.evidence[1].responseAlternative, Is.EqualTo("Could I have an afternoon appointment?"));
			StringAssert.DoesNotContain(unlistedResponse, JsonUtility.ToJson(checkpoint));
			string missionEvidenceBeforeExit = JsonUtility.ToJson(checkpoint.missionCheckpoint.evidence);

			Press("homeButton");
			yield return WaitFor(
				() => Root.Q<Label>("missionResultTitle").text == "Диалог остановлен",
				"persisted exit state for clinic mission"
			);
			Assert.That(ReadStoredCheckpoint().missionCheckpoint.state, Is.EqualTo(MissionRunState.Exited));
			Press("missionFinish");
			yield return WaitFor(
				() => Shown("homeScreen") ||
					Root.Q<Label>("missionResultNote")?.text.Contains("Не удалось сохранить") == true,
				"mission checkpoint clear or retryable save error"
			);
			if (!Shown("homeScreen"))
			{
				StringAssert.Contains("Не удалось сохранить", Root.Q<Label>("missionResultNote").text);
				var checkpointAfterFailedClose = ReadStoredCheckpoint();
				Assert.That(checkpointAfterFailedClose, Is.Not.Null);
				Assert.That(checkpointAfterFailedClose.missionCheckpoint.state, Is.EqualTo(MissionRunState.Exited));
				Assert.That(
					JsonUtility.ToJson(checkpointAfterFailedClose.missionCheckpoint.evidence),
					Is.EqualTo(missionEvidenceBeforeExit)
				);
				Press("missionFinish");
				yield return WaitFor(() => Shown("homeScreen"), "retry clearing the exited mission checkpoint");
			}
			Assert.That(ReadStoredCheckpoints(), Is.Empty);
		}

		[UnityTest]
		public IEnumerator MissionAsyncFailureLogsFullExceptionAndPreservesRunningMission()
		{
			WriteRouteProfile("a2.past");
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			OpenTodayDetails();
			Press("time5");
			StartToday(view);
			yield return AdvanceToMission();

			var mission = GetPrivateMember<MissionSession>(view, "MissionPresenter.MissionSession");
			SetPrivateMember(view, "MissionPresenter._missionDefinition", null);
			const string answer = "Could you repeat that, please?";
			Root.Q<TextField>("missionAnswer").value = answer;
			LogAssert.Expect(LogType.Warning, new Regex(
				@"Mission response evaluation failed: System\.ArgumentNullException: Value cannot be null\."
			));
			Press("missionSubmit");
			yield return WaitFor(() => Root.Q<Label>("missionSaveStatus").text.Contains("временно недоступен"));

			Assert.That(mission.State, Is.EqualTo(MissionSessionState.Running));
			Assert.That(Root.Q<TextField>("missionAnswer").value, Is.EqualTo(answer));
		}

		[UnityTest]
		public IEnumerator MissionChatCanReachCompletedResultWithoutConfirmingMastery()
		{
			WriteRouteProfile("a2.past");
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			OpenTodayDetails();
			Press("time5");
			StartToday(view);
			yield return AdvanceToMission();

			Root.Q<TextField>("missionAnswer").value = "Could we move the appointment to the afternoon?";
			Press("missionSubmit");
			yield return WaitFor(() => Root.Q<Label>("missionPrompt").text.Contains("Подтвердите"));
			Root.Q<TextField>("missionAnswer").value = "That time works for me.";
			Press("missionSubmit");
			yield return WaitFor(() => Root.Q<Label>("missionResultTitle").text == "Диалог завершён");
			Assert.That(ReadStoredCheckpoint().missionCheckpoint.state, Is.EqualTo(MissionRunState.Completed));
			Assert.That(Root.Q<Label>("lessonEvidence").text, Does.Contain("не подтверждает"));
			Assert.That(Shown("missionPlanSummary"), Is.True);
			Assert.That(Shown("missionPlanCanDo"), Is.False);
			Assert.That(Shown("missionContinue"), Is.True);
			Press("missionContinue");
			yield return WaitFor(() => Shown("lessonIntro"));
			Assert.That(Shown("missionPanel"), Is.False);
			Assert.That(Root.Q<Label>("lessonStep").text, Does.StartWith("Шаг 1 из "));
			Press("homeButton");
			yield return WaitFor(() => Shown("homeScreen"));
			Assert.That(ReadStoredCheckpoints(), Is.Empty);
		}
	}
}