using System;
using System.Collections;
using System.IO;
using System.Linq;
using LearnEnglish;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class MissionSessionTests
	{
		[Test]
		public void MeetingMissionRecoversFromIncorrectRescheduleAndKeepsScenarioGoalSeparateFromCanDo()
		{
			var catalog = JsonUtility.FromJson<SkillCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource).text
			);
			var content = JsonUtility.FromJson<MissionContentCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.MissionContentResource).text
			);
			content.Validate(catalog);
			var entry = content.FindEntry("mission.meeting-reschedule");

			Assert.That(entry, Is.Not.Null);
			Assert.That(entry.mission.nodes, Has.Length.EqualTo(5));

			var curriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var lessonCanDos = curriculum.units
				.Where(unit => unit.id == "a2.agree-on-time" || unit.id == "a2.reschedule-meeting")
				.SelectMany(unit => unit.canDo);
			Assert.That(lessonCanDos, Does.Not.Contain(entry.mission.goal));

			var runner = new MissionRunner(entry.mission, catalog);
			Assert.That(runner.SubmitResponse(
				null,
				new AnswerEvaluation(AnswerOutcome.Incorrect, EvidenceChannel.Writing),
				false,
				"meeting-reschedule-incorrect"
			), Is.True);
			Assert.That(runner.CurrentNodeId, Is.EqualTo("meeting-reschedule-clarify"));

			var retryNode = entry.mission.nodes.Single(node => node.id == runner.CurrentNodeId);
			var request = MissionResponseEvaluator.Evaluate(retryNode, "Could we move the meeting to Friday morning?");
			Assert.That(request.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(runner.SubmitResponse(request.IntentId, request.Evaluation, false, "meeting-reschedule-request"), Is.True);
			Assert.That(runner.CurrentNodeId, Is.EqualTo("meeting-time-offer"));

			var offerNode = entry.mission.nodes.Single(node => node.id == runner.CurrentNodeId);
			var confirmation = MissionResponseEvaluator.Evaluate(offerNode, "Friday at 10 a.m. works for me.");
			Assert.That(confirmation.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(runner.SubmitResponse(
				confirmation.IntentId,
				confirmation.Evaluation,
				false,
				"meeting-time-confirmation"
			), Is.True);

			Assert.That(runner.State, Is.EqualTo(MissionRunState.Completed));
			Assert.That(runner.GetResult().CanDoConfirmed, Is.False);
			var transfer = content.EligibleTransferLessons.Single(lesson => lesson.id == "lesson.meeting-time-transfer")
				.variants.Single();
			Assert.That(transfer.contextId, Is.EqualTo("home.neighbor-visit"));
			Assert.That(transfer.contextId, Is.Not.EqualTo(entry.mission.contextId));
		}

		[Test]
		public void DailyStandupMissionResumesAfterIncorrectAnswerAndCompletesItsSeparateTransfer()
		{
			var catalog = JsonUtility.FromJson<SkillCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource).text
			);
			var content = JsonUtility.FromJson<MissionContentCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.MissionContentResource).text
			);
			content.Validate(catalog);
			var entry = content.FindEntry("mission.daily-standup");
			var runner = new MissionRunner(entry.mission, catalog);

			Assert.That(runner.SubmitResponse(
				string.Empty,
				new AnswerEvaluation(AnswerOutcome.Incorrect, EvidenceChannel.Writing),
				false,
				"daily-standup-incorrect"
			), Is.True);
			Assert.That(runner.CurrentNodeId, Is.EqualTo("status-clarify"));

			var resumed = new MissionRunner(
				entry.mission,
				catalog,
				runner.CreateCheckpoint("plan.daily-standup"),
				"plan.daily-standup"
			);
			Assert.That(resumed.CurrentNodeId, Is.EqualTo("status-clarify"));
			Assert.That(resumed.Evidence, Has.Length.EqualTo(1));

			Assert.That(resumed.SubmitResponse(
				"intent:report-work-status",
				new AnswerEvaluation(
					AnswerOutcome.Correct,
					EvidenceChannel.Writing,
					matchedAlternative: "Yes, the crash is fixed."
				),
				false,
				"daily-standup-status"
			), Is.True);
			Assert.That(resumed.CurrentNodeId, Is.EqualTo("testing-status"));

			Assert.That(resumed.SubmitResponse(
				"intent:report-work-status",
				new AnswerEvaluation(
					AnswerOutcome.Correct,
					EvidenceChannel.Writing,
					matchedAlternative: "Not yet. I'll test it this morning."
				),
				false,
				"daily-standup-testing"
			), Is.True);
			Assert.That(resumed.CurrentNodeId, Is.EqualTo("next-step"));

			Assert.That(resumed.SubmitResponse(
				"intent:commit-next-step",
				new AnswerEvaluation(
					AnswerOutcome.Correct,
					EvidenceChannel.Writing,
					matchedAlternative: "Sure, I'll let you know."
				),
				false,
				"daily-standup-follow-up"
			), Is.True);
			Assert.That(resumed.State, Is.EqualTo(MissionRunState.Completed));
			Assert.That(content.EligibleTransferLessons.Single(lesson => lesson.id == "lesson.daily-standup-home-transfer")
				.variants.Single().contextId, Is.EqualTo("home.weekend-housework"));
		}

		[Test]
		public void TaskClarificationMissionRecoversThroughFallbacksAndUsesASeparateDraftTransfer()
		{
			var catalog = JsonUtility.FromJson<SkillCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource).text
			);
			var content = JsonUtility.FromJson<MissionContentCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.MissionContentResource).text
			);
			content.Validate(catalog);
			var entry = content.entries.Single(item => item.mission.id == "mission.task-clarification-solution");
			var transfer = content.transferLessons.Single(lesson => lesson.id == "lesson.task-planning-weekend-transfer")
				.variants.Single();

			Assert.That(entry.status, Is.EqualTo(UnitStatus.Draft));
			Assert.That(entry.mission.nodes, Has.Length.EqualTo(6));
			Assert.That(entry.mission.primarySkillIds, Does.Contain("intent:clarify-task-requirement"));
			Assert.That(entry.mission.primarySkillIds, Does.Contain("intent:propose-work-solution"));
			Assert.That(content.FindEntry(entry.mission.id), Is.Null);
			Assert.That(transfer.status, Is.EqualTo(UnitStatus.Draft));
			Assert.That(transfer.contextId, Is.EqualTo("leisure.rainy-weekend-plans"));
			Assert.That(transfer.contextId, Is.Not.EqualTo(entry.mission.contextId));
			Assert.That(content.EligibleTransferLessons.Any(lesson => lesson.id == "lesson.task-planning-weekend-transfer"), Is.False);

			var missionResponses = entry.mission.nodes
				.Where(node => node.transitions != null)
				.SelectMany(node => node.transitions)
				.SelectMany(transition => transition.responseAlternatives)
				.ToArray();
			Assert.That(transfer.answers.Intersect(missionResponses), Is.Empty);

			var fallbackRunner = new MissionRunner(entry.mission, catalog);
			var unclear = MissionResponseEvaluator.Evaluate(
				entry.mission.nodes.Single(node => node.id == fallbackRunner.CurrentNodeId),
				"I have finished the update already."
			);
			Assert.That(unclear.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(fallbackRunner.SubmitResponse(
				unclear.IntentId,
				unclear.Evaluation,
				false,
				"m04-clarify-fallback"
			), Is.True);
			Assert.That(fallbackRunner.CurrentNodeId, Is.EqualTo("clarify-requirement-retry"));
			SubmitAuthoredResponse(fallbackRunner, entry.mission, "clarify-requirement-retry", "confirm-requirement", "m04-clarify-retry");
			SubmitAuthoredResponse(fallbackRunner, entry.mission, "confirm-requirement", "propose-next-step", "m04-confirm-requirement");

			var unclearProposal = MissionResponseEvaluator.Evaluate(
				entry.mission.nodes.Single(node => node.id == fallbackRunner.CurrentNodeId),
				"I will handle it."
			);
			Assert.That(unclearProposal.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(fallbackRunner.SubmitResponse(
				unclearProposal.IntentId,
				unclearProposal.Evaluation,
				false,
				"m04-proposal-fallback"
			), Is.True);
			Assert.That(fallbackRunner.CurrentNodeId, Is.EqualTo("confirm-plan"));
			SubmitAuthoredResponse(fallbackRunner, entry.mission, "confirm-plan", "plan-confirmed", "m04-confirm-plan");
			Assert.That(fallbackRunner.State, Is.EqualTo(MissionRunState.Completed));

			var directRunner = new MissionRunner(entry.mission, catalog);
			SubmitAuthoredResponse(directRunner, entry.mission, "clarify-requirement", "confirm-requirement", "m04-direct-clarify");
			SubmitAuthoredResponse(directRunner, entry.mission, "confirm-requirement", "propose-next-step", "m04-direct-confirm-requirement");
			SubmitAuthoredResponse(directRunner, entry.mission, "propose-next-step", "confirm-plan", "m04-direct-propose");
			SubmitAuthoredResponse(directRunner, entry.mission, "confirm-plan", "plan-confirmed", "m04-direct-confirm-plan");
			Assert.That(directRunner.State, Is.EqualTo(MissionRunState.Completed));
		}

		[Test]
		public void InterviewMissionSupportsMultipleIntentsSelfCheckAndSeparateTransfer()
		{
			var catalog = JsonUtility.FromJson<SkillCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource).text
			);
			var content = JsonUtility.FromJson<MissionContentCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.MissionContentResource).text
			);
			content.Validate(catalog);
			var entry = content.entries.Single(item => item.mission.id == "mission.b1.work-interview");
			var transfer = content.transferLessons
				.Single(lesson => lesson.id == "lesson.interview-community-project-transfer")
				.variants.Single();

			Assert.That(entry.status, Is.EqualTo(UnitStatus.Draft));
			Assert.That(entry.mission.nodes, Has.Length.EqualTo(6));
			Assert.That(entry.mission.primarySkillIds, Does.Contain("intent:describe-work-experience"));
			Assert.That(entry.mission.primarySkillIds, Does.Contain("intent:explain-work-choice"));
			Assert.That(content.FindEntry(entry.mission.id), Is.Null);
			Assert.That(transfer.status, Is.EqualTo(UnitStatus.Draft));
			Assert.That(transfer.contextId, Is.EqualTo("leisure.community-garden-project"));
			Assert.That(transfer.contextId, Is.Not.EqualTo(entry.mission.contextId));
			Assert.That(content.EligibleTransferLessons.Any(lesson => lesson.id == "lesson.interview-community-project-transfer"), Is.False);

			var followUp = entry.mission.nodes.Single(node => node.id == "short-follow-up");
			Assert.That(followUp.transitions.Select(transition => transition.intentId), Is.EquivalentTo(new[]
			{
				"intent:describe-work-experience",
				"intent:share-project-outcome"
			}));

			var directRunner = new MissionRunner(entry.mission, catalog);
			SubmitAuthoredResponse(directRunner, entry.mission, "share-experience", "reason-for-choice", "m05-direct-experience");
			SubmitAuthoredResponse(directRunner, entry.mission, "reason-for-choice", "short-follow-up", "m05-direct-reason");
			var outcomeResponse = MissionResponseEvaluator.Evaluate(
				followUp,
				"In one release, the tests caught a sign-in issue before launch."
			);
			Assert.That(outcomeResponse.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(outcomeResponse.IntentId, Is.EqualTo("intent:share-project-outcome"));
			Assert.That(directRunner.SubmitResponse(
				outcomeResponse.IntentId,
				outcomeResponse.Evaluation,
				false,
				"m05-direct-follow-up"
			), Is.True);
			Assert.That(directRunner.State, Is.EqualTo(MissionRunState.Completed));
			Assert.That(directRunner.GetResult().CanDoConfirmed, Is.False);

			var fallbackRunner = new MissionRunner(entry.mission, catalog);
			var unclearExperience = MissionResponseEvaluator.Evaluate(
				entry.mission.nodes.Single(node => node.id == fallbackRunner.CurrentNodeId),
				"I did things with a computer."
			);
			Assert.That(unclearExperience.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(fallbackRunner.SubmitResponse(
				unclearExperience.IntentId,
				unclearExperience.Evaluation,
				false,
				"m05-experience-self-check"
			), Is.True);
			Assert.That(fallbackRunner.CurrentNodeId, Is.EqualTo("experience-clarify"));
			SubmitAuthoredResponse(fallbackRunner, entry.mission, "experience-clarify", "reason-for-choice", "m05-experience-retry");

			var unclearReason = MissionResponseEvaluator.Evaluate(
				entry.mission.nodes.Single(node => node.id == fallbackRunner.CurrentNodeId),
				"It was a useful tool."
			);
			Assert.That(unclearReason.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(fallbackRunner.SubmitResponse(
				unclearReason.IntentId,
				unclearReason.Evaluation,
				false,
				"m05-reason-self-check"
			), Is.True);
			Assert.That(fallbackRunner.CurrentNodeId, Is.EqualTo("choice-clarify"));
			SubmitAuthoredResponse(fallbackRunner, entry.mission, "choice-clarify", "short-follow-up", "m05-reason-retry");

			var experienceResponse = MissionResponseEvaluator.Evaluate(
				followUp,
				"I added automated checks to the sign-in flow on a project last year."
			);
			Assert.That(experienceResponse.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(experienceResponse.IntentId, Is.EqualTo("intent:describe-work-experience"));
			Assert.That(fallbackRunner.SubmitResponse(
				experienceResponse.IntentId,
				experienceResponse.Evaluation,
				false,
				"m05-fallback-follow-up"
			), Is.True);
			Assert.That(fallbackRunner.State, Is.EqualTo(MissionRunState.Completed));
			Assert.That(fallbackRunner.GetResult().CanDoConfirmed, Is.False);

			var missionResponses = entry.mission.nodes
				.Where(node => node.transitions != null)
				.SelectMany(node => node.transitions)
				.SelectMany(transition => transition.responseAlternatives)
				.ToArray();
			Assert.That(transfer.answers.Intersect(missionResponses), Is.Empty);
		}

		[Test]
		public void CodeReviewAgreementMissionCoversDisagreementDecisionSummaryAndSeparateTransfer()
		{
			var catalog = JsonUtility.FromJson<SkillCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource).text
			);
			var content = JsonUtility.FromJson<MissionContentCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.MissionContentResource).text
			);
			content.Validate(catalog);
			var entry = content.entries.Single(item => item.mission.id == "mission.b1.code-review-agreement");
			var transfer = content.transferLessons
				.Single(lesson => lesson.id == "lesson.code-review-community-event-transfer")
				.variants.Single();

			Assert.That(entry.status, Is.EqualTo(UnitStatus.Draft));
			Assert.That(entry.mission.nodes, Has.Length.EqualTo(6));
			Assert.That(entry.mission.primarySkillIds, Does.Contain("intent:disagree-politely"));
			Assert.That(entry.mission.primarySkillIds, Does.Contain("intent:commit-next-step"));
			Assert.That(content.FindEntry(entry.mission.id), Is.Null);
			Assert.That(transfer.status, Is.EqualTo(UnitStatus.Draft));
			Assert.That(transfer.contextId, Is.EqualTo("community.book-swap.organizing"));
			Assert.That(transfer.contextId, Is.Not.EqualTo(entry.mission.contextId));
			Assert.That(content.EligibleTransferLessons.Any(lesson => lesson.id == "lesson.code-review-community-event-transfer"), Is.False);

			var disagreement = entry.mission.nodes.Single(node => node.id == "review-proposal");
			Assert.That(disagreement.transitions.Single().intentId, Is.EqualTo("intent:disagree-politely"));
			var compromise = entry.mission.nodes.Single(node => node.id == "suggest-compromise");
			Assert.That(compromise.transitions.Single().intentId, Is.EqualTo("intent:commit-next-step"));
			var summary = entry.mission.nodes.Single(node => node.id == "decision-summary");
			Assert.That(summary.transitions.Single().intentId, Is.EqualTo("intent:commit-next-step"));

			var directRunner = new MissionRunner(entry.mission, catalog);
			SubmitAuthoredResponse(directRunner, entry.mission, "review-proposal", "suggest-compromise", "m06-direct-disagreement");
			SubmitAuthoredResponse(directRunner, entry.mission, "suggest-compromise", "decision-summary", "m06-direct-compromise");
			SubmitAuthoredResponse(directRunner, entry.mission, "decision-summary", "agreement-finished", "m06-direct-summary");
			Assert.That(directRunner.State, Is.EqualTo(MissionRunState.Completed));
			Assert.That(directRunner.GetResult().CanDoConfirmed, Is.False);

			var fallbackRunner = new MissionRunner(entry.mission, catalog);
			var unclearDisagreement = MissionResponseEvaluator.Evaluate(disagreement, "That's fine.");
			Assert.That(unclearDisagreement.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(fallbackRunner.SubmitResponse(
				unclearDisagreement.IntentId,
				unclearDisagreement.Evaluation,
				false,
				"m06-disagreement-self-check"
			), Is.True);
			Assert.That(fallbackRunner.CurrentNodeId, Is.EqualTo("disagreement-clarify"));
			SubmitAuthoredResponse(fallbackRunner, entry.mission, "disagreement-clarify", "suggest-compromise", "m06-disagreement-retry");

			var unclearCompromise = MissionResponseEvaluator.Evaluate(compromise, "Maybe another time.");
			Assert.That(unclearCompromise.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(fallbackRunner.SubmitResponse(
				unclearCompromise.IntentId,
				unclearCompromise.Evaluation,
				false,
				"m06-compromise-self-check"
			), Is.True);
			Assert.That(fallbackRunner.CurrentNodeId, Is.EqualTo("decision-summary"));

			var unclearSummary = MissionResponseEvaluator.Evaluate(summary, "Sounds good.");
			Assert.That(unclearSummary.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(fallbackRunner.SubmitResponse(
				unclearSummary.IntentId,
				unclearSummary.Evaluation,
				false,
				"m06-summary-self-check"
			), Is.True);
			Assert.That(fallbackRunner.CurrentNodeId, Is.EqualTo("summary-clarify"));
			SubmitAuthoredResponse(fallbackRunner, entry.mission, "summary-clarify", "agreement-finished", "m06-summary-retry");
			Assert.That(fallbackRunner.State, Is.EqualTo(MissionRunState.Completed));
			Assert.That(fallbackRunner.GetResult().CanDoConfirmed, Is.False);

			var missionResponses = entry.mission.nodes
				.Where(node => node.transitions != null)
				.SelectMany(node => node.transitions)
				.SelectMany(transition => transition.responseAlternatives)
				.ToArray();
			Assert.That(transfer.answers.Intersect(missionResponses), Is.Empty);
			foreach (string answer in transfer.answers)
			{
				Assert.That(
					AnswerEvaluator.EvaluateTypedRecall(answer, transfer.answers, EvidenceChannel.Writing).Outcome,
					Is.EqualTo(AnswerOutcome.Correct)
				);
			}
			Assert.That(
				AnswerEvaluator.EvaluateTypedRecall("We should keep the smoke tests.", transfer.answers, EvidenceChannel.Writing).Outcome,
				Is.EqualTo(AnswerOutcome.Incorrect)
			);
		}

		[Test]
		public void V1AEverydayMissionsAreReviewedPlayableAndHaveIndependentTransfers()
		{
			var catalog = JsonUtility.FromJson<SkillCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource).text
			);
			var content = JsonUtility.FromJson<MissionContentCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.MissionContentResource).text
			);
			content.Validate(catalog);

			var introduction = content.FindEntry("mission.community-garden-introduction");
			var refund = content.FindEntry("mission.store-item-return");
			var repair = content.FindEntry("mission.household-repair-call");
			Assert.That(introduction, Is.Not.Null);
			Assert.That(refund, Is.Not.Null);
			Assert.That(repair, Is.Not.Null);
			Assert.That(introduction.status, Is.EqualTo(UnitStatus.Reviewed));
			Assert.That(refund.status, Is.EqualTo(UnitStatus.Reviewed));
			Assert.That(repair.status, Is.EqualTo(UnitStatus.Reviewed));
			Assert.That(introduction.mission.nodes, Has.Length.EqualTo(5));
			Assert.That(refund.mission.nodes, Has.Length.EqualTo(4));
			Assert.That(repair.mission.nodes, Has.Length.EqualTo(5));

			AssertReviewedTransfer(
				content,
				introduction,
				"lesson.community-garden-walking-transfer",
				"community.walking-group.first-meeting"
			);
			AssertReviewedTransfer(
				content,
				refund,
				"lesson.online-order-refund-transfer",
				"shopping.online-order.damaged-mug"
			);
			AssertReviewedTransfer(
				content,
				repair,
				"lesson.laundry-repair-transfer",
				"home.laundry-room.washer"
			);

			var directIntroduction = new MissionRunner(introduction.mission, catalog);
			SubmitAuthoredResponse(directIntroduction, introduction.mission, "first-meeting", "weekend-activities", "v1a-intro-direct-1");
			SubmitAuthoredResponse(directIntroduction, introduction.mission, "weekend-activities", "conversation-finished", "v1a-intro-direct-2");
			Assert.That(directIntroduction.State, Is.EqualTo(MissionRunState.Completed));
			Assert.That(directIntroduction.GetResult().CanDoConfirmed, Is.False);

			var introductionFallback = new MissionRunner(introduction.mission, catalog);
			SubmitUnclearResponse(introductionFallback, introduction.mission, "first-meeting", "why-joined", "v1a-intro-fallback");
			SubmitAuthoredResponse(introductionFallback, introduction.mission, "why-joined", "weekend-activities", "v1a-intro-retry");
			SubmitAuthoredResponse(introductionFallback, introduction.mission, "weekend-activities", "conversation-finished", "v1a-intro-finish");
			Assert.That(introductionFallback.State, Is.EqualTo(MissionRunState.Completed));

			var directRefund = new MissionRunner(refund.mission, catalog);
			SubmitAuthoredResponse(directRefund, refund.mission, "item-problem", "refund-choice", "v1a-refund-direct-1");
			SubmitAuthoredResponse(directRefund, refund.mission, "refund-choice", "return-finished", "v1a-refund-direct-2");
			Assert.That(directRefund.State, Is.EqualTo(MissionRunState.Completed));
			Assert.That(directRefund.GetResult().CanDoConfirmed, Is.False);

			var refundFallback = new MissionRunner(refund.mission, catalog);
			SubmitUnclearResponse(refundFallback, refund.mission, "item-problem", "item-clarify", "v1a-refund-fallback");
			SubmitAuthoredResponse(refundFallback, refund.mission, "item-clarify", "refund-choice", "v1a-refund-retry");
			SubmitAuthoredResponse(refundFallback, refund.mission, "refund-choice", "return-finished", "v1a-refund-finish");
			Assert.That(refundFallback.State, Is.EqualTo(MissionRunState.Completed));

			var directRepair = new MissionRunner(repair.mission, catalog);
			SubmitAuthoredResponse(directRepair, repair.mission, "report-problem", "arrange-visit", "v1a-repair-direct-1");
			SubmitAuthoredResponse(directRepair, repair.mission, "arrange-visit", "visit-finished", "v1a-repair-direct-2");
			Assert.That(directRepair.State, Is.EqualTo(MissionRunState.Completed));
			Assert.That(directRepair.GetResult().CanDoConfirmed, Is.False);

			var repairFallback = new MissionRunner(repair.mission, catalog);
			SubmitUnclearResponse(repairFallback, repair.mission, "report-problem", "problem-clarify", "v1a-repair-fallback");
			SubmitAuthoredResponse(repairFallback, repair.mission, "problem-clarify", "arrange-visit", "v1a-repair-retry");
			SubmitAuthoredResponse(repairFallback, repair.mission, "arrange-visit", "visit-finished", "v1a-repair-finish");
			Assert.That(repairFallback.State, Is.EqualTo(MissionRunState.Completed));
		}

		[Test]
		public void V1BWorkMissionsAreReviewedPlayableAndHaveIndependentTransfers()
		{
			var catalog = JsonUtility.FromJson<SkillCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource).text
			);
			var content = JsonUtility.FromJson<MissionContentCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.MissionContentResource).text
			);
			content.Validate(catalog);

			Assert.That(content.entries, Has.Length.EqualTo(21));
			var missionIds = new[]
			{
				"mission.work-cv-screening",
				"mission.work-scope-and-deadline",
				"mission.work-bug-and-architecture-review"
			};
			var lessonIds = new[]
			{
				"lesson.community-project-background-transfer",
				"lesson.community-event-deadline-transfer",
				"lesson.monthly-export-architecture-transfer"
			};
			var contextIds = new[]
			{
				"community.walking-group.volunteer-coordination",
				"community.repair-day.poster-deadline",
				"work.monthly-report.export-options"
			};

			for (var index = 0; index < missionIds.Length; index++)
			{
				var entry = content.FindEntry(missionIds[index]);
				Assert.That(entry, Is.Not.Null, missionIds[index]);
				Assert.That(entry.status, Is.EqualTo(UnitStatus.Reviewed), missionIds[index]);
				Assert.That(entry.mission.nodes, Has.Length.EqualTo(5), missionIds[index]);
				AssertReviewedTransfer(content, entry, lessonIds[index], contextIds[index]);

				var direct = new MissionRunner(entry.mission, catalog);
				CompleteMissionWithAuthoredResponses(direct, entry.mission, "v1b-direct-" + index);

				var startNode = entry.mission.nodes.Single(node => node.id == entry.mission.startNodeId);
				var fallback = new MissionRunner(entry.mission, catalog);
				SubmitUnclearResponse(
					fallback,
					entry.mission,
					startNode.id,
					startNode.fallbackNodeId,
					"v1b-fallback-" + index
				);
				CompleteMissionWithAuthoredResponses(fallback, entry.mission, "v1b-retry-" + index);
			}
		}

		[Test]
		public void V1CCommunicationMissionsAreReviewedPlayableAndHaveIndependentTransfers()
		{
			var catalog = JsonUtility.FromJson<SkillCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource).text
			);
			var content = JsonUtility.FromJson<MissionContentCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.MissionContentResource).text
			);
			content.Validate(catalog);

			Assert.That(content.entries, Has.Length.EqualTo(21));
			Assert.That(content.transferLessons, Has.Length.EqualTo(21));
			Assert.That(
				content.entries.Count(entry => entry.mission.id != "mission.clinic.reschedule"),
				Is.EqualTo(20)
			);
			var missionIds = new[]
			{
				"mission.b1.share-opinion-community-event",
				"mission.b2.release-update-compromise",
				"mission.b2.service-review-action-recap"
			};
			var skillIds = new[]
			{
				"intent:share-opinion-with-reason",
				"intent:negotiate-work-compromise",
				"intent:summarize-agreed-actions"
			};
			var lessonIds = new[]
			{
				"lesson.community-garden-tool-choice-transfer",
				"lesson.support-desk-coverage-transfer",
				"lesson.office-move-action-recap-transfer"
			};
			var contextIds = new[]
			{
				"community.garden.shared-tools",
				"work.support-desk.coverage-plan",
				"work.office-move.action-list"
			};

			for (var index = 0; index < missionIds.Length; index++)
			{
				var entry = content.FindEntry(missionIds[index]);
				Assert.That(entry, Is.Not.Null, missionIds[index]);
				Assert.That(entry.status, Is.EqualTo(UnitStatus.Reviewed), missionIds[index]);
				Assert.That(entry.mission.primarySkillIds, Is.EquivalentTo(new[] { skillIds[index] }));
				Assert.That(entry.mission.nodes, Has.Length.EqualTo(5), missionIds[index]);
				AssertReviewedTransfer(content, entry, lessonIds[index], contextIds[index]);

				var direct = new MissionRunner(entry.mission, catalog);
				CompleteMissionWithAuthoredResponses(direct, entry.mission, "v1c-direct-" + index);

				var startNode = entry.mission.nodes.Single(node => node.id == entry.mission.startNodeId);
				var fallback = new MissionRunner(entry.mission, catalog);
				SubmitUnclearResponse(
					fallback,
					entry.mission,
					startNode.id,
					startNode.fallbackNodeId,
					"v1c-fallback-" + index
				);
				CompleteMissionWithAuthoredResponses(fallback, entry.mission, "v1c-retry-" + index);
			}
		}

		[Test]
		public void V1DAppliedB2MissionsAreReviewedPlayableAndHaveIndependentTransfers()
		{
			var catalog = JsonUtility.FromJson<SkillCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource).text
			);
			var content = JsonUtility.FromJson<MissionContentCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.MissionContentResource).text
			);
			content.Validate(catalog);

			Assert.That(content.entries, Has.Length.EqualTo(21));
			Assert.That(content.transferLessons, Has.Length.EqualTo(21));
			Assert.That(
				content.entries.Count(entry => entry.mission.id != "mission.clinic.reschedule"),
				Is.EqualTo(20)
			);
			var missionIds = new[]
			{
				"mission.b2.shared-report-options",
				"mission.b2.empty-filter-code-review",
				"mission.b2.setup-guide-release-review"
			};
			var skillIds = new[]
			{
				"intent:compare-practical-options",
				"intent:respond-to-review-feedback",
				"intent:disagree-with-evidence"
			};
			var lessonIds = new[]
			{
				"lesson.community-centre-notice-options-transfer",
				"lesson.event-signup-guide-review-transfer",
				"lesson.community-signup-trial-transfer"
			};
			var contextIds = new[]
			{
				"community.centre.notice-formats",
				"community.event-guide.review",
				"community.centre.signup-trial"
			};

			for (var index = 0; index < missionIds.Length; index++)
			{
				var entry = content.FindEntry(missionIds[index]);
				Assert.That(entry, Is.Not.Null, missionIds[index]);
				Assert.That(entry.status, Is.EqualTo(UnitStatus.Reviewed), missionIds[index]);
				Assert.That(entry.mission.primarySkillIds, Is.EquivalentTo(new[] { skillIds[index] }));
				Assert.That(entry.mission.nodes, Has.Length.EqualTo(5), missionIds[index]);
				AssertReviewedTransfer(content, entry, lessonIds[index], contextIds[index]);

				var direct = new MissionRunner(entry.mission, catalog);
				CompleteMissionWithAuthoredResponses(direct, entry.mission, "v1d-direct-" + index);

				var startNode = entry.mission.nodes.Single(node => node.id == entry.mission.startNodeId);
				var fallback = new MissionRunner(entry.mission, catalog);
				SubmitUnclearResponse(
					fallback,
					entry.mission,
					startNode.id,
					startNode.fallbackNodeId,
					"v1d-fallback-" + index
				);
				CompleteMissionWithAuthoredResponses(fallback, entry.mission, "v1d-retry-" + index);
			}
		}

		private static void CompleteMissionWithAuthoredResponses(
			MissionRunner runner,
			MissionDefinition mission,
			string attemptPrefix
		)
		{
			var step = 0;
			while (runner.State != MissionRunState.Completed)
			{
				Assert.That(step, Is.LessThan(mission.nodes.Length));
				var node = mission.nodes.Single(item => item.id == runner.CurrentNodeId);
				Assert.That(node.transitions, Is.Not.Null);
				var transition = node.transitions[0];
				var response = MissionResponseEvaluator.Evaluate(node, transition.responseAlternatives[0]);
				Assert.That(response.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct), node.id);
				Assert.That(runner.SubmitResponse(
					response.IntentId,
					response.Evaluation,
					false,
					attemptPrefix + "-" + step
				), Is.True);
				step++;
			}

			Assert.That(runner.GetResult().CanDoConfirmed, Is.False);
		}

		private static ExerciseVariant AssertReviewedTransfer(
			MissionContentCatalog content,
			MissionContentEntry entry,
			string lessonId,
			string expectedContextId
		)
		{
			var transfer = content.EligibleTransferLessons.Single(lesson => lesson.id == lessonId).variants.Single();
			Assert.That(transfer.status, Is.EqualTo(UnitStatus.Reviewed));
			Assert.That(transfer.contextId, Is.EqualTo(expectedContextId));
			Assert.That(transfer.contextId, Is.Not.EqualTo(entry.mission.contextId));
			Assert.That(entry.mission.primarySkillIds, Does.Contain(transfer.primarySkillId));
			var missionResponses = entry.mission.nodes
				.Where(node => node.transitions != null)
				.SelectMany(node => node.transitions)
				.SelectMany(transition => transition.responseAlternatives)
				.ToArray();
			Assert.That(transfer.answers.Intersect(missionResponses), Is.Empty);
			foreach (string answer in transfer.answers)
			{
				Assert.That(
					AnswerEvaluator.EvaluateTypedRecall(answer, transfer.answers, EvidenceChannel.Writing).Outcome,
					Is.EqualTo(AnswerOutcome.Correct)
				);
			}

			return transfer;
		}

		private static void SubmitUnclearResponse(
			MissionRunner runner,
			MissionDefinition mission,
			string nodeId,
			string fallbackNodeId,
			string attemptId
		)
		{
			Assert.That(runner.CurrentNodeId, Is.EqualTo(nodeId));
			var node = mission.nodes.Single(item => item.id == nodeId);
			var response = MissionResponseEvaluator.Evaluate(node, "Nice weather today.");
			Assert.That(response.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(runner.SubmitResponse(response.IntentId, response.Evaluation, false, attemptId), Is.True);
			Assert.That(runner.CurrentNodeId, Is.EqualTo(fallbackNodeId));
		}

		private static void SubmitAuthoredResponse(
			MissionRunner runner,
			MissionDefinition mission,
			string nodeId,
			string expectedNextNodeId,
			string attemptId
		)
		{
			Assert.That(runner.CurrentNodeId, Is.EqualTo(nodeId));
			var node = mission.nodes.Single(item => item.id == nodeId);
			var response = MissionResponseEvaluator.Evaluate(node, node.transitions[0].responseAlternatives[0]);
			Assert.That(response.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(runner.SubmitResponse(response.IntentId, response.Evaluation, false, attemptId), Is.True);
			Assert.That(runner.CurrentNodeId, Is.EqualTo(expectedNextNodeId));
		}

		[Test]
		public void IncidentMissionClarifiesUnknownResponsesAndProvidesASeparateTransfer()
		{
			var catalog = JsonUtility.FromJson<SkillCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource).text
			);
			var content = JsonUtility.FromJson<MissionContentCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.MissionContentResource).text
			);
			content.Validate(catalog);
			var entry = content.FindEntry("mission.software-incident");

			Assert.That(entry, Is.Not.Null);
			Assert.That(entry.mission.nodes, Has.Length.EqualTo(5));

			var curriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var lessonCanDos = curriculum.units
				.Where(unit => unit.id == "a2.tell-what-happened" || unit.id == "a2.explain-problem")
				.SelectMany(unit => unit.canDo);
			Assert.That(lessonCanDos, Does.Not.Contain(entry.mission.goal));

			var runner = new MissionRunner(entry.mission, catalog);
			var reportNode = entry.mission.nodes.Single(node => node.id == runner.CurrentNodeId);
			var unknown = MissionResponseEvaluator.Evaluate(reportNode, "Everything worked fine.");
			Assert.That(unknown.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(runner.SubmitResponse(
				unknown.IntentId,
				unknown.Evaluation,
				false,
				"software-incident-unknown"
			), Is.True);
			Assert.That(runner.CurrentNodeId, Is.EqualTo("incident-report-clarify"));

			var clarificationNode = entry.mission.nodes.Single(node => node.id == runner.CurrentNodeId);
			var report = MissionResponseEvaluator.Evaluate(
				clarificationNode,
				"I found a bug yesterday. The app doesn't open when I tap the icon."
			);
			Assert.That(report.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(runner.SubmitResponse(
				report.IntentId,
				report.Evaluation,
				false,
				"software-incident-report"
			), Is.True);
			Assert.That(runner.CurrentNodeId, Is.EqualTo("incident-details"));

			var detailsNode = entry.mission.nodes.Single(node => node.id == runner.CurrentNodeId);
			var details = MissionResponseEvaluator.Evaluate(detailsNode, "It happens every time I tap the icon.");
			Assert.That(details.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(runner.SubmitResponse(
				details.IntentId,
				details.Evaluation,
				false,
				"software-incident-details"
			), Is.True);

			Assert.That(runner.State, Is.EqualTo(MissionRunState.Completed));
			Assert.That(runner.GetResult().CanDoConfirmed, Is.False);
			var transfer = content.EligibleTransferLessons.Single(lesson => lesson.id == "lesson.software-incident-transfer")
				.variants.Single();
			Assert.That(transfer.primarySkillId, Is.EqualTo("intent:report-software-incident"));
			Assert.That(transfer.contextId, Is.EqualTo("travel.hotel-booking"));
			Assert.That(transfer.contextId, Is.Not.EqualTo(entry.mission.contextId));
		}

		[Test]
		public void MissionPlanPrunesExerciseStepsToFitMissionAndSeparateTransferCost()
		{
			var content = CreateContent();
			var plan = CreatePlan(10);
			plan.contentVersion = SessionPlanner.SkillContentVersion;
			plan.steps = new[]
			{
				new SessionStep { unitId = "unit.test", exerciseId = "exercise.one", estimatedSeconds = 240 },
				new SessionStep { unitId = "unit.test", exerciseId = "exercise.two", estimatedSeconds = 240, isSkillStep = true }
			};

			var attached = MissionSessionPlanBuilder.Attach(
				plan,
				content.Mission,
				content.Catalog,
				content.Index,
				content.TransferVariant.id
			);

			Assert.That(attached.steps, Has.Length.EqualTo(1));
			Assert.That(attached.contentVersion, Is.EqualTo(SessionPlanner.ContentVersion));
			Assert.That(attached.EstimatedSeconds, Is.EqualTo(375));
			Assert.That(attached.EstimatedSeconds, Is.LessThanOrEqualTo(attached.budget * 60));
			Assert.That(plan.steps, Has.Length.EqualTo(2));
			Assert.That(attached.mission.transfer.contextId, Is.EqualTo("dentist-call"));
		}

		[Test]
		public void MissionPlanRejectsTransferInTheMissionContext()
		{
			var content = CreateContent();
			content.TransferVariant.contextId = content.Mission.contextId;

			Assert.Throws<ArgumentException>(() => MissionSessionPlanBuilder.Attach(
				CreatePlan(10),
				content.Mission,
				content.Catalog,
				content.Index,
				content.TransferVariant.id
			));
		}

		[Test]
		public void MissionPlanCanBeOmittedWhenMissionAndTransferExceedTheBudget()
		{
			var content = CreateContent();
			content.Mission.estimatedSeconds = 200;
			content.TransferVariant.estimatedSeconds = 200;
			var plan = CreatePlan(5);

			Assert.That(MissionSessionPlanBuilder.TryAttach(
				plan,
				content.Mission,
				content.Catalog,
				content.Index,
				content.TransferVariant.id,
				out var attached
			), Is.False);

			Assert.That(attached.mission, Is.Null);
			Assert.That(plan.mission, Is.Null);
		}

		[UnityTest]
		public IEnumerator FailedMissionCheckpointRetriesPersistenceAndRestoresWithoutReplayingNode()
		{
			var content = CreateContent();
			var curriculum = TestCurriculum.Create();
			var repository = new MemoryRepository { Fail = true };
			var profile = new Profile();
			var plan = MissionSessionPlanBuilder.Attach(
				CreatePlan(5),
				content.Mission,
				content.Catalog,
				content.Index,
				content.TransferVariant.id
			);
			var session = new MissionSession(
				curriculum,
				content.Mission,
				content.Catalog,
				content.Index,
				plan,
				repository,
				profile
			);

			var failedSave = session.SubmitResponseAsync(
				null,
				new AnswerEvaluation(AnswerOutcome.Incorrect, EvidenceChannel.Writing),
				false,
				12.5d
			).GetAwaiter();
			while (!failedSave.IsCompleted)
				yield return null;

			Assert.Throws<IOException>(() => failedSave.GetResult());
			Assert.That(session.State, Is.EqualTo(MissionSessionState.SaveError));
			Assert.That(session.CurrentNodeId, Is.EqualTo("node-clarify"));
			Assert.That(repository.Writes, Is.EqualTo(1));
			var failedCheckpoint = repository.SaveStates[0].checkpoint;
			Assert.That(failedCheckpoint.missionCheckpoint.evidence, Has.Length.EqualTo(1));
			Assert.That(failedCheckpoint.activeSeconds, Is.EqualTo(12.5d));

			repository.Fail = false;
			var retry = session.RetrySaveAsync().GetAwaiter();
			while (!retry.IsCompleted)
				yield return null;

			retry.GetResult();
			Assert.That(repository.Writes, Is.EqualTo(2));
			Assert.That(session.HasPendingSave, Is.False);
			Assert.That(
				JsonUtility.ToJson(repository.SaveStates[1].checkpoint),
				Is.EqualTo(JsonUtility.ToJson(failedCheckpoint))
			);
			Assert.That(repository.Snapshot.attempts, Is.Zero);
			Assert.That(profile.attempts, Is.Zero);

			var resumed = new MissionSession(
				curriculum,
				content.Mission,
				content.Catalog,
				content.Index,
				plan,
				repository,
				repository.Snapshot,
				repository.Checkpoint
			);
			Assert.That(resumed.CurrentNodeId, Is.EqualTo("node-clarify"));
			Assert.That(resumed.Evidence, Has.Length.EqualTo(1));
			Assert.That(resumed.Evidence[0].AttemptId,
				Is.EqualTo(failedCheckpoint.missionCheckpoint.evidence[0].attemptId));
			Assert.That(resumed.State, Is.EqualTo(MissionSessionState.Running));
		}

		[UnityTest]
		public IEnumerator ExitBeforeFirstResponseSavesTerminalCheckpointAndRetriesExplicitClear()
		{
			var content = CreateContent();
			var curriculum = TestCurriculum.Create();
			var repository = new MemoryRepository();
			var profile = new Profile { attempts = 4 };
			var plan = MissionSessionPlanBuilder.Attach(
				CreatePlan(5),
				content.Mission,
				content.Catalog,
				content.Index,
				content.TransferVariant.id
			);
			var session = new MissionSession(
				curriculum,
				content.Mission,
				content.Catalog,
				content.Index,
				plan,
				repository,
				profile
			);

			var exit = session.ExitAsync(8d).GetAwaiter();
			while (!exit.IsCompleted)
				yield return null;
			exit.GetResult();

			var terminalCheckpoint = repository.Checkpoint;
			Assert.That(terminalCheckpoint.missionCheckpoint.state, Is.EqualTo(MissionRunState.Exited));
			Assert.That(terminalCheckpoint.missionCheckpoint.evidence, Is.Empty);
			Assert.That(terminalCheckpoint.attemptId, Is.Not.Empty);
			Assert.DoesNotThrow(() => terminalCheckpoint.Validate(curriculum));

			repository.Fail = true;
			var failedClose = session.ClearCheckpointAsync().GetAwaiter();
			while (!failedClose.IsCompleted)
				yield return null;
			Assert.Throws<IOException>(() => failedClose.GetResult());
			Assert.That(session.LastCheckpoint, Is.Not.Null);
			Assert.That(repository.Checkpoint, Is.Not.Null);

			repository.Fail = false;
			var close = session.ClearCheckpointAsync().GetAwaiter();
			while (!close.IsCompleted)
				yield return null;
			close.GetResult();

			Assert.That(repository.Checkpoint, Is.Null);
			Assert.That(session.LastCheckpoint, Is.Null);
			Assert.That(repository.Snapshot.attempts, Is.EqualTo(4));
			Assert.That(repository.Snapshot.items, Is.Empty);
			Assert.That(repository.Writes, Is.EqualTo(3));
		}

		[UnityTest]
		public IEnumerator SkillMissionCheckpointStaysInTheSkillProfileOwner()
		{
			var content = CreateContent();
			var curriculum = TestCurriculum.Create();
			var legacyRepository = new MemoryRepository();
			var skillRepository = new MemorySkillRepository();
			var plan = CreatePlan(5);
			plan.contentVersion = SessionPlanner.SkillContentVersion;
			plan.steps = new[]
			{
				new SessionStep
				{
					unitId = "test.greetings",
					exerciseId = "test.greetings.01",
					estimatedSeconds = 30,
					isSkillStep = true,
					skillId = "chunk:reschedule",
					contextId = "clinic-call",
					mode = ExerciseMode.TypedRecall,
					needsIndependentRecall = true
				}
			};
			plan = MissionSessionPlanBuilder.Attach(
				plan,
				content.Mission,
				content.Catalog,
				content.Index,
				content.TransferVariant.id
			);
			var checkpoint = new SessionCheckpoint
			{
				plan = plan.Copy(),
				cursor = 1,
				outcomes = new[]
				{
					new SessionStepOutcome
					{
						stepIndex = 0,
						exerciseId = "test.greetings.01",
						attemptId = "exercise-attempt-01",
						correct = true,
						answerOutcome = AnswerOutcome.Correct.ToString(),
						isMainPractice = true
					}
				},
				activeSeconds = 30d,
				contentVersion = SessionPlanner.SkillContentVersion,
				attemptId = "exercise-attempt-01"
			};
			var skillProfile = new SkillProfile { sessionCheckpoint = checkpoint.Copy() };
			var session = new MissionSession(
				curriculum,
				content.Mission,
				content.Catalog,
				content.Index,
				plan,
				legacyRepository,
				new Profile(),
				checkpoint,
				skillRepository,
				skillProfile
			);

			var save = session.SubmitResponseAsync(
				null,
				new AnswerEvaluation(AnswerOutcome.Incorrect, EvidenceChannel.Writing),
				false,
				45d
			).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			Assert.That(legacyRepository.Writes, Is.Zero);
			Assert.That(skillRepository.Writes, Is.EqualTo(1));
			Assert.That(skillRepository.Snapshot.sessionCheckpoint.missionCheckpoint.evidence, Has.Length.EqualTo(1));
			Assert.That(skillRepository.Snapshot.sessionCheckpoint.activeSeconds, Is.EqualTo(45d));

			var exit = session.ExitAsync(46d).GetAwaiter();
			while (!exit.IsCompleted)
				yield return null;
			exit.GetResult();
			var close = session.ClearCheckpointAsync().GetAwaiter();
			while (!close.IsCompleted)
				yield return null;
			close.GetResult();

			Assert.That(legacyRepository.Writes, Is.EqualTo(1));
			Assert.That(skillRepository.Writes, Is.EqualTo(3));
			Assert.That(skillRepository.Snapshot.sessionCheckpoint, Is.Null);
		}

		private static SessionPlan CreatePlan(int budget) => new()
		{
			id = "plan.mission.test",
			source = SessionPlanner.TodaySource,
			budget = budget,
			steps = Array.Empty<SessionStep>(),
			contentVersion = SessionPlanner.ContentVersion,
			plannedUtc = "2026-12-10T12:00:00Z"
		};

		private static MissionContent CreateContent()
		{
			var catalog = new SkillCatalog
			{
				skills = new[]
				{
					Skill("chunk:reschedule", SkillKind.Chunk, "Reschedule an appointment."),
					Skill("intent:request_change", SkillKind.Intent, "Ask to change an arrangement.")
				}
			};
			var lesson = new LessonDefinition
			{
				id = "lesson.reschedule",
				title = "Reschedule an appointment",
				goal = "I can ask to move an appointment.",
				skillIds = new[] { "chunk:reschedule" },
				level = "A2",
				theme = "work",
				variants = new[]
				{
					new ExerciseVariant
					{
						id = "variant.reschedule.transfer",
						primarySkillId = "chunk:reschedule",
						contextId = "dentist-call",
						lessonId = "lesson.reschedule",
						mode = ExerciseMode.TypedRecall,
						difficulty = 2,
						stage = LessonStage.Recall,
						estimatedSeconds = 35,
						answers = new[] { "Could we move the appointment?" },
						prompt = "Ask to move the appointment.",
						context = "You need to call the dentist.",
						hint = "Start with Could we...",
						explanation = "Use a polite request to change the time.",
						status = UnitStatus.Reviewed
					}
				}
			};
			var skillIndex = SkillCatalogIndex.Build(catalog, new[] { lesson });
			var mission = new MissionDefinition
			{
				id = "mission.reschedule.call",
				contentVersion = MissionDefinition.CurrentContentVersion,
				goal = "Ask to reschedule an appointment.",
				role = "A customer calling a clinic.",
				introduction = "The appointment time no longer works.",
				contextId = "clinic-call",
				startNodeId = "node-start",
				finalNodeId = "node-final",
				primarySkillIds = new[] { "chunk:reschedule" },
				estimatedSeconds = 100,
				nodes = new[]
				{
					InteractiveNode("node-start", "node-clarify", "node-final"),
					InteractiveNode("node-clarify", "node-final", "node-final"),
					new MissionNode { id = "node-final", npcLine = "Thanks, that works." }
				}
			};
			return new MissionContent(catalog, skillIndex, mission, lesson.variants[0]);
		}

		private static SkillItem Skill(string id, string kind, string meaning) => new()
		{
			id = id,
			kind = kind,
			level = "A2",
			theme = "work",
			title = id,
			meaning = meaning
		};

		private static MissionNode InteractiveNode(string id, string fallback, string next) => new()
		{
			id = id,
			npcLine = "Would another time work for you?",
			learnerPrompt = "Ask to choose a different time.",
			hint = "Start with a polite request.",
			fallbackNodeId = fallback,
			transitions = new[]
			{
				new MissionTransition
				{
					intentId = "intent:request_change",
					nextNodeId = next,
					responseAlternatives = new[] { "Could we move the appointment?" }
				}
			}
		};

		private sealed class MissionContent
		{
			public MissionContent(SkillCatalog catalog, SkillCatalogIndex index, MissionDefinition mission, ExerciseVariant transferVariant)
			{
				Catalog = catalog;
				Index = index;
				Mission = mission;
				TransferVariant = transferVariant;
			}

			public SkillCatalog Catalog { get; }
			public SkillCatalogIndex Index { get; }
			public MissionDefinition Mission { get; }
			public ExerciseVariant TransferVariant { get; }
		}

		private sealed class MemorySkillRepository : ISkillProfileRepository
		{
			public int Writes { get; private set; }
			public SkillProfile Snapshot { get; private set; }

			public async Awaitable<bool> ExistsAsync()
			{
				await Awaitable.MainThreadAsync();
				return Snapshot != null;
			}

			public async Awaitable<SkillProfile> LoadAsync()
			{
				await Awaitable.MainThreadAsync();
				return Snapshot?.Copy() ?? new SkillProfile();
			}

			public async Awaitable SaveAsync(SkillProfile snapshot)
			{
				await Awaitable.MainThreadAsync();
				Writes++;
				Snapshot = snapshot.Copy();
			}
		}
	}
}
