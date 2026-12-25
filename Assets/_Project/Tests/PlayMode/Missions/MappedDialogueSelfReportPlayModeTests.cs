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
	public sealed class MappedDialogueSelfReportPlayModeTests : BootFlowTestBase
	{
		private static SkillProfile CreateDueAppointmentConfirmationProfile(DateTime utcNow)
		{
			const string skillId = "chunk:confirm-appointment-time";
			var progress = ReviewPolicy.Apply(
				null,
				new AttemptEvidence
				{
					attemptId = "previous-confirmation-attempt",
					sessionId = "previous-confirmation-session",
					variantId = "a2.change-booking.14",
					skillId = skillId,
					contextId = "health.appointment-confirmation.friday",
					mode = ExerciseMode.TypedRecall,
					channel = EvidenceChannel.Writing,
					result = AttemptOutcome.Correct,
					utc = utcNow.AddDays(-4).ToString("O"),
					durationSeconds = 12
				}
			);
			progress.dueUtc = utcNow.AddMinutes(-1).ToString("O");
			var profile = new SkillProfile { skills = new System.Collections.Generic.List<SkillProgress> { progress } };
			profile.Validate();
			return profile;
		}

		[UnityTest]
		public IEnumerator MappedDialogueOffersSelfReportAndPersistsItWithoutChangingReviewSchedule()
		{
			DateTime now = DateTime.UtcNow;
			var skillProfile = CreateDueAppointmentConfirmationProfile(now);
			Directory.CreateDirectory(_directory);
			string skillPath = Path.Combine(_directory, SkillProfileRepository.Slot + ".json");
			File.WriteAllText(skillPath, JsonUtility.ToJson(skillProfile));
			string profilePath = Path.Combine(_directory, ProfileRepository.Slot + ".json");
			var routeProfile = new Profile { lastUnit = "a2.change-booking" };
			File.WriteAllText(profilePath, JsonUtility.ToJson(new ProfileDocument
			{
				version = routeProfile.version,
				attempts = routeProfile.attempts,
				lastUnit = routeProfile.lastUnit,
				items = routeProfile.items,
				recentReviews = routeProfile.recentReviews
			}));
			string dueUtc = skillProfile.skills[0].dueUtc;
			var curriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			int routeIndex = Array.FindIndex(curriculum.units, unit => unit.id == "a2.change-booking");
			Assert.That(routeIndex, Is.GreaterThanOrEqualTo(0));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));
			PreferTyping();

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			SetPrivateMember(view, "SelectedUnitIndex", routeIndex);
			GetPrivateMember<Curriculum>(view, "Curriculum").UnitById("a2.change-booking").status = UnitStatus.Reviewed;
			var skillCatalog = GetPrivateMember<SkillCatalogIndex>(view, "SkillCatalog");
			skillCatalog.FindVariant("a2.change-booking.14").status = UnitStatus.Reviewed;
			skillCatalog.FindVariant("a2.change-booking.16").status = UnitStatus.Reviewed;
			InvokePrivate(view, "PracticePresenter.RenderTopic");
			Press("continueButton");
			if (Shown("lessonIntro"))
				Press("beginButton");

			var session = GetPrivateMember<LessonSession>(view, "Session");
			Assert.That(session.IsPlanSession, Is.True);
			Assert.That(session.Current, Is.Not.Null);
			var planSteps = GetPrivateMember<System.Collections.Generic.List<SessionStep>>(session, "_planSteps");
			int planIndex = GetPrivateMember<int>(session, "_planIndex");
			Assert.That(planSteps[planIndex].skillId, Is.EqualTo("chunk:confirm-appointment-time"));
			Assert.That(session.Current.id, Is.EqualTo("a2.change-booking.16"));
			Assert.That(session.Current.IsOpenResponse, Is.True);
			Assert.That(session.UsesChoices || session.UsesAssembly || session.UsesPairs, Is.False);
			Assert.That(Root.Q<Label>("lessonStep").text, Does.StartWith("Шаг 1 из "));
			Assert.That(Root.Q<Label>("dialogueText").text, Does.Contain("Tuesday"));
			Root.Q<TextField>("answerInput").value = "Yes, Tuesday at three works for me, thank you.";
			Press("checkButton");
			Assert.That(session.Evaluation?.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			yield return WaitFor(() => !session.HasPendingSave || Shown("retryButton"), "mapped-skill answer persistence");
			Assert.That(Shown("retryButton"), Is.False, Root.Q<Label>("saveStatus").text);
			Assert.That(session.CanSelfReport, Is.True);
			Assert.That(Shown("advanceButton"), Is.True);
			Assert.That(Shown("selfReportButton"), Is.True);

			var afterAnswer = JsonUtility.FromJson<SkillProfile>(ReadSave(skillPath));
			Assert.That(afterAnswer.skills.Single().history, Has.Count.EqualTo(1));
			Assert.That(afterAnswer.skills.Single().history[0].attemptId, Is.EqualTo("previous-confirmation-attempt"));
			Assert.That(afterAnswer.sessionCheckpoint.cursor, Is.EqualTo(1));
			Press("selfReportButton");
			yield return WaitFor(() => Shown("selfReportStatus") &&
				Root.Q<Label>("selfReportStatus").text.Contains("не влияет"), "self-report persistence message");

			var afterSelfReport = JsonUtility.FromJson<SkillProfile>(ReadSave(skillPath));
			var updatedProgress = afterSelfReport.skills.Single();
			Assert.That(updatedProgress.history, Has.Count.EqualTo(2));
			Assert.That(updatedProgress.history[1].result, Is.EqualTo(AttemptOutcome.SelfReported));
			Assert.That(updatedProgress.history[1].channel, Is.EqualTo(EvidenceChannel.SelfReported));
			Assert.That(updatedProgress.history[1].mode, Is.EqualTo(ExerciseMode.SelfCheck));
			Assert.That(updatedProgress.recognitionCount, Is.EqualTo(skillProfile.skills[0].recognitionCount));
			Assert.That(updatedProgress.independentCount, Is.EqualTo(skillProfile.skills[0].independentCount));
			Assert.That(updatedProgress.stage, Is.EqualTo(skillProfile.skills[0].stage));
			Assert.That(updatedProgress.dueUtc, Is.EqualTo(dueUtc));
			var unchangedProfile = JsonUtility.FromJson<Profile>(ReadSave(profilePath));
			Assert.That(unchangedProfile.attempts, Is.Zero);
			Assert.That(unchangedProfile.lastUnit, Is.EqualTo("a2.change-booking"));
		}
	}
}