using System.Linq;
using LearnEnglish;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class MissionCatalogPlayabilityTests : MissionTestBase
	{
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
	}
}