using System.Collections;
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
	public sealed class MissionAudioPlayModeTests : BootFlowTestBase
	{
		[UnityTest]
		public IEnumerator MissionOffersOptionalModelWithoutBlockingTextPractice()
		{
			WriteRouteProfile("a2.past");
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			OpenTodayDetails();
			StartToday(view);
			yield return AdvanceToMission();

			SetPrivateMember(view, "VocabularyPresenter.WordSpeech", null);
			InvokePrivate(view, "MissionPresenter.RenderMission");
			var storedCheckpoint = JsonUtility.ToJson(ReadStoredCheckpoint());
			Assert.That(Root.Q<Label>("missionAudioStatus"), Is.Null);
			Assert.That(Root.Q<Button>("missionSpeak"), Is.Null);
			Assert.That(Shown("missionModelPhrase"), Is.False);
			Assert.That(Root.Q<TextField>("missionAnswer").enabledSelf, Is.True);
			Assert.That(Root.Q<Button>("missionSubmit").enabledSelf, Is.True);
			Assert.That(Root.Q<Button>("missionRecord"), Is.Not.Null);
			Assert.That(Root.Q<Button>("missionPlayRecording"), Is.Not.Null);
			Assert.That(Root.Q<Button>("missionPlayRecordingSlow"), Is.Not.Null);
			Assert.That(Root.Q<Button>("missionClearRecording"), Is.Not.Null);
			Assert.That(Shown("missionRecorder"), Is.False);
			Press("missionRecorderOpen");
			Assert.That(Shown("missionRecorder"), Is.True);
			Assert.That(Shown("missionPlayRecording"), Is.False);
			Assert.That(Shown("missionClearRecording"), Is.False);

			Press("missionModelReveal");
			Assert.That(Shown("missionModelPhrase"), Is.True);
			Assert.That(Root.Q<Label>("missionModelPhrase").text, Is.Not.Empty);
			Assert.That(Shown("missionModelSpeak"), Is.False);
			Assert.That(JsonUtility.ToJson(ReadStoredCheckpoint()), Is.EqualTo(storedCheckpoint));

			Root.Q<TextField>("missionAnswer").value = Root.Q<Label>("missionModelPhrase").text;
			Press("missionSubmit");
			yield return WaitFor(() => ReadStoredCheckpoint()?.missionCheckpoint?.evidence?.Length == 1);
			Assert.That(ReadStoredCheckpoint().missionCheckpoint.evidence[0].assisted, Is.True);
		}

		[UnityTest]
		public IEnumerator MissionRecordingIsDiscardedWhenLeavingTheMission()
		{
			WriteRouteProfile("a2.past");
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			OpenTodayDetails();
			StartToday(view);
			yield return AdvanceToMission();

			SetPrivateMember(view, "RehearsalPresenter.RehearsalClip", AudioClip.Create("mission-rehearsal", 8, 1, 8000, false));
			SetPrivateMember(view, "RehearsalPresenter.RecordedSamples", 8);
			Press("homeButton");
			yield return WaitFor(() => Root.Q<Label>("missionResultTitle").text == "Диалог остановлен");

			Assert.That(GetPrivateMember<AudioClip>(view, "RehearsalPresenter.RehearsalClip"), Is.Null);
			Assert.That(GetPrivateMember<int>(view, "RehearsalPresenter.RecordedSamples"), Is.Zero);
			Assert.That(Root.Q<Button>("missionPlayRecording").enabledSelf, Is.False);
			Assert.That(Root.Q<Button>("missionPlayRecordingSlow").enabledSelf, Is.False);
		}

		[UnityTest]
		public IEnumerator ApplicationPauseDiscardsMissionRecordingWithoutChangingTheCheckpoint()
		{
			WriteRouteProfile("a2.past");
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			OpenTodayDetails();
			StartToday(view);
			yield return AdvanceToMission();

			string checkpointBefore = JsonUtility.ToJson(ReadStoredCheckpoint());
			SetPrivateMember(view, "RehearsalPresenter.RehearsalClip", AudioClip.Create("mission-rehearsal", 8, 1, 8000, false));
			SetPrivateMember(view, "RehearsalPresenter.RecordedSamples", 8);
			view.SendMessage("OnApplicationPause", true);

			Assert.That(GetPrivateMember<AudioClip>(view, "RehearsalPresenter.RehearsalClip"), Is.Null);
			Assert.That(GetPrivateMember<int>(view, "RehearsalPresenter.RecordedSamples"), Is.Zero);
			Assert.That(Root.Q<Button>("missionPlayRecording").enabledSelf, Is.False);
			Assert.That(Root.Q<Button>("missionPlayRecordingSlow").enabledSelf, Is.False);
			Assert.That(JsonUtility.ToJson(ReadStoredCheckpoint()), Is.EqualTo(checkpointBefore));
		}
	}
}