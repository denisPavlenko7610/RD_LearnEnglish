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
	public sealed class MissionKeyboardPlayModeTests : BootFlowTestBase
	{
		[UnityTest]
		public IEnumerator MissionKeyboardRestoresResponseFocusAndGuardsEnterAndEscape()
		{
			WriteRouteProfile("a2.past");
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			OpenTodayDetails();
			Press("time5");
			StartToday(view);
			yield return AdvanceToMission();

			var answer = Root.Q<TextField>("missionAnswer");
			var lessonScroll = Root.Q<ScrollView>("lessonScreen");
			yield return WaitFor(
				() => Root.panel.focusController.focusedElement == answer && lessonScroll.worldBound.Overlaps(answer.worldBound),
				"mission response receives visible keyboard focus"
			);
			SendKey(answer, KeyCode.Escape);
			Assert.That(Shown("lessonExitConfirmation"), Is.True);
			var panelSettings = UnityEngine.Object.FindAnyObjectByType<UIDocument>().panelSettings;
			float originalScale = panelSettings.scale;
			foreach (float scale in new[] { 1f, 1.25f, 1.5f })
			{
				panelSettings.scale = scale;
				yield return null;
				var stay = Root.Q<Button>("lessonExitStay");
				var confirm = Root.Q<Button>("lessonExitConfirm");
				yield return WaitFor(
					() =>
					{
						var viewport = lessonScroll.contentViewport.worldBound;
						return viewport.Contains(stay.worldBound.min) && viewport.Contains(stay.worldBound.max) &&
							viewport.Contains(confirm.worldBound.min) && viewport.Contains(confirm.worldBound.max);
					},
					$"exit confirmation fits the viewport at scale {scale}"
				);
			}
			panelSettings.scale = originalScale;
			yield return null;
			Press("lessonExitStay");
			yield return WaitFor(
				() => Root.panel.focusController.focusedElement == answer && lessonScroll.worldBound.Overlaps(answer.worldBound),
				"cancelled lesson exit restores response focus"
			);
			Assert.That(Shown("missionResult"), Is.False);

			Press("missionModelReveal");
			answer.value = Root.Q<Label>("missionModelPhrase").text;
			SendKey(answer, KeyCode.Return);
			SendKey(answer, KeyCode.Return);
			yield return WaitFor(
				() => ReadStoredCheckpoint()?.missionCheckpoint?.evidence?.Length == 1 &&
					answer.enabledInHierarchy && Root.panel.focusController.focusedElement == answer &&
					lessonScroll.worldBound.Overlaps(answer.worldBound),
				"mission save completes and restores response focus"
			);

			Assert.That(ReadStoredCheckpoint().missionCheckpoint.evidence, Has.Length.EqualTo(1));
			var mission = GetPrivateMember<MissionSession>(view, "MissionPresenter.MissionSession");
			SetPrivateMember(mission, "_pendingCheckpoint", ReadStoredCheckpoint());
			InvokePrivate(view, "MissionPresenter.RenderMission");
			Assert.That(Root.Q<Label>("missionSaveStatus").text, Does.Contain("сохран"));
			Assert.That(Root.Q<Button>("missionRetry").enabledSelf, Is.True);
			Assert.That(answer.enabledSelf, Is.False);
			SendKey(Root.Q<Button>("missionRetry"), KeyCode.Escape);
			Assert.That(Root.Q<Button>("lessonExitConfirm").enabledSelf, Is.False);
			Assert.That(Root.Q<Label>("lessonExitNote").text, Does.Contain("несохранён"));
			Press("lessonExitStay");
			yield return WaitFor(
				() => Root.panel.focusController.focusedElement == Root.Q<Button>("missionRetry") &&
					lessonScroll.worldBound.Overlaps(Root.Q<Button>("missionRetry").worldBound),
				"pending save restores focus to retry"
			);
			Press("missionRetry");
			yield return WaitFor(
				() => !mission.HasPendingSave && answer.enabledSelf && Root.panel.focusController.focusedElement == answer &&
					lessonScroll.worldBound.Overlaps(answer.worldBound),
				"retry persists once and restores response focus"
			);
			Assert.That(ReadStoredCheckpoint().missionCheckpoint.evidence, Has.Length.EqualTo(1));

			var missionDefinition = GetPrivateMember<MissionDefinition>(view, "MissionPresenter._missionDefinition");
			string checkpointBeforeUnavailable = JsonUtility.ToJson(ReadStoredCheckpoint());
			SetPrivateMember(view, "MissionPresenter._missionDefinition", null);
			answer.value = "A response while authored content is unavailable.";
			Press("missionSubmit");
			Assert.That(
				Root.Q<Label>("missionSaveStatus").text,
				Is.EqualTo("Этот диалог временно недоступен. Учебный прогресс не изменён.")
			);
			Assert.That(JsonUtility.ToJson(ReadStoredCheckpoint()), Is.EqualTo(checkpointBeforeUnavailable));
			SetPrivateMember(view, "MissionPresenter._missionDefinition", missionDefinition);

			answer.value = "Unsubmitted text must not be stored.";
			SendKey(answer, KeyCode.Escape);
			Assert.That(Shown("lessonExitConfirmation"), Is.True);
			Assert.That(Shown("missionResult"), Is.False);
			Press("lessonExitConfirm");
			yield return WaitFor(() => Root.Q<Label>("missionResultTitle").text == "Диалог остановлен");

			Assert.That(ReadStoredCheckpoint().missionCheckpoint.evidence, Has.Length.EqualTo(1));
		}
	}
}