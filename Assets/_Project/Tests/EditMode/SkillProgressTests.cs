using System;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class SkillProgressTests
	{
		private const string PrimarySkillId = "sense:issue.problem";
		private const string ExposureSkillId = "intent:ask_clarification";
		private const string Utc = "2026-12-09T12:00:00.0000000Z";

		[Test]
		public void AttemptEvidenceKeepsLearningChannelsDistinctThroughJsonRoundTrip()
		{
			string[] channels =
			{
				EvidenceChannel.Viewing,
				EvidenceChannel.Choice,
				EvidenceChannel.Matching,
				EvidenceChannel.Assembly,
				EvidenceChannel.Writing,
				EvidenceChannel.Reading,
				EvidenceChannel.Listening,
				EvidenceChannel.SelfReported
			};

			Assert.That(channels.Distinct(StringComparer.Ordinal).Count(), Is.EqualTo(8));
			foreach (string channel in channels)
			{
				string result = channel == EvidenceChannel.Viewing
					? AttemptOutcome.Exposed
					: channel == EvidenceChannel.SelfReported ? AttemptOutcome.SelfReported : AttemptOutcome.Correct;
				var evidence = CreateEvidence(channel, result);

				evidence.Validate();
				var restored = JsonUtility.FromJson<AttemptEvidence>(JsonUtility.ToJson(evidence));
				restored.Validate();
				Assert.That(restored.channel, Is.EqualTo(channel));
				Assert.That(restored.result, Is.EqualTo(result));
				Assert.That(restored.skillId, Is.EqualTo(PrimarySkillId));
			}

			AttemptEvidence earlierMatchingEvidence = CreateEvidence(EvidenceChannel.Choice, AttemptOutcome.Correct);
			earlierMatchingEvidence.mode = ExerciseMode.Matching;
			Assert.DoesNotThrow(() => earlierMatchingEvidence.Validate());
		}

		[Test]
		public void AttemptEvidenceRejectsInvalidChannelResultTimestampDurationAndTransfer()
		{
			var evidence = CreateEvidence(EvidenceChannel.Choice, AttemptOutcome.Correct);
			evidence.channel = "FuzzyMatch";
			Assert.Throws<ArgumentException>(() => evidence.Validate());

			evidence = CreateEvidence(EvidenceChannel.Choice, "Unknown");
			Assert.Throws<ArgumentException>(() => evidence.Validate());

			evidence = CreateEvidence(EvidenceChannel.SelfReported, AttemptOutcome.SelfReported);
			evidence.mode = ExerciseMode.TypedRecall;
			Assert.Throws<ArgumentException>(() => evidence.Validate());
			evidence.mode = ExerciseMode.SelfCheck;
			Assert.DoesNotThrow(() => evidence.Validate());

			evidence = CreateEvidence(EvidenceChannel.Writing, AttemptOutcome.Correct);
			evidence.utc = "2026-12-09T12:00:00+00:00";
			Assert.Throws<ArgumentException>(() => evidence.Validate());

			evidence = CreateEvidence(EvidenceChannel.Listening, AttemptOutcome.Correct);
			evidence.durationSeconds = -1;
			Assert.Throws<ArgumentException>(() => evidence.Validate());

			evidence = CreateEvidence(EvidenceChannel.Writing, AttemptOutcome.Correct);
			evidence.isTransfer = true;
			evidence.assisted = true;
			evidence.contextId = "work.new_context";
			Assert.Throws<ArgumentException>(() => evidence.Validate());

			evidence.assisted = false;
			evidence.contextId = string.Empty;
			Assert.Throws<ArgumentException>(() => evidence.Validate());
		}

		[Test]
		public void SkillProgressRoundTripsAggregateFieldsAndDetachedHistory()
		{
			var progress = new SkillProgress
			{
				skillId = PrimarySkillId,
				recognitionCount = 3,
				independentCount = 2,
				firstIndependentUtc = "2026-12-01T12:00:00.0000000Z",
				lastIndependentUtc = Utc,
				lastContextId = "work.daily_status",
				distinctContextCount = 2,
				lastDelayedRecallUtc = Utc,
				stage = 2,
				dueUtc = "2026-12-16T12:00:00.0000000Z",
				needsRepair = true,
				repairDueUtc = "2026-12-10T12:00:00.0000000Z"
			};
			progress.AppendEvidence(CreateEvidence(EvidenceChannel.Writing, AttemptOutcome.Correct));

			var restored = JsonUtility.FromJson<SkillProgress>(JsonUtility.ToJson(progress));
			restored.Validate();
			Assert.That(restored.skillId, Is.EqualTo(PrimarySkillId));
			Assert.That(restored.recognitionCount, Is.EqualTo(3));
			Assert.That(restored.independentCount, Is.EqualTo(2));
			Assert.That(restored.firstIndependentUtc, Is.EqualTo("2026-12-01T12:00:00.0000000Z"));
			Assert.That(restored.lastContextId, Is.EqualTo("work.daily_status"));
			Assert.That(restored.distinctContextCount, Is.EqualTo(2));
			Assert.That(restored.lastDelayedRecallUtc, Is.EqualTo(Utc));
			Assert.That(restored.stage, Is.EqualTo(2));
			Assert.That(restored.dueUtc, Is.EqualTo("2026-12-16T12:00:00.0000000Z"));
			Assert.That(restored.needsRepair, Is.True);
			Assert.That(restored.repairDueUtc, Is.EqualTo("2026-12-10T12:00:00.0000000Z"));
			Assert.That(restored.history[0].channel, Is.EqualTo(EvidenceChannel.Writing));

			var copy = restored.Copy();
			restored.history[0].channel = EvidenceChannel.Choice;
			Assert.That(copy.history[0].channel, Is.EqualTo(EvidenceChannel.Writing));
		}

		[Test]
		public void SkillProgressBoundsHistoryAndDoesNotInferMasteryFromExposure()
		{
			var progress = new SkillProgress { skillId = PrimarySkillId };
			var first = CreateEvidence(EvidenceChannel.Viewing, AttemptOutcome.Exposed);
			first.attemptId = "attempt-000";
			progress.AppendEvidence(first);
			first.result = AttemptOutcome.Correct;
			Assert.That(progress.history[0].result, Is.EqualTo(AttemptOutcome.Exposed));

			for (int index = 1; index <= SkillProgress.MaximumHistoryEntries; index++)
			{
				var evidence = CreateEvidence(EvidenceChannel.Viewing, AttemptOutcome.Exposed);
				evidence.attemptId = "attempt-" + index.ToString("D3");
				progress.AppendEvidence(evidence);
			}

			Assert.That(progress.history.Count, Is.EqualTo(SkillProgress.MaximumHistoryEntries));
			Assert.That(progress.history[0].attemptId, Is.EqualTo("attempt-001"));
			Assert.That(progress.history[progress.history.Count - 1].attemptId, Is.EqualTo("attempt-100"));
			Assert.That(progress.recognitionCount, Is.Zero);
			Assert.That(progress.independentCount, Is.Zero);
			Assert.That(progress.firstIndependentUtc, Is.Null);
			Assert.That(progress.lastContextId, Is.Null);
			Assert.That(progress.lastOutcome, Is.EqualTo(AttemptOutcome.Exposed));
			progress.Validate();
		}

		[Test]
		public void SkillProgressRejectsExposureSkillEvidenceAndInconsistentState()
		{
			var progress = new SkillProgress { skillId = PrimarySkillId };
			var exposureEvidence = CreateEvidence(EvidenceChannel.Choice, AttemptOutcome.Correct);
			exposureEvidence.skillId = ExposureSkillId;
			Assert.Throws<ArgumentException>(() => progress.AppendEvidence(exposureEvidence));
			Assert.That(progress.history, Is.Empty);
			Assert.That(progress.independentCount, Is.Zero);

			progress.independentCount = 1;
			progress.firstIndependentUtc = Utc;
			Assert.Throws<ArgumentException>(() => progress.Validate());

			progress = new SkillProgress { skillId = PrimarySkillId, stage = LearningPolicy.ReviewStageCount + 1 };
			Assert.Throws<ArgumentException>(() => progress.Validate());

			progress = new SkillProgress { skillId = PrimarySkillId, repairDueUtc = Utc };
			Assert.Throws<ArgumentException>(() => progress.Validate());

			progress = new SkillProgress { skillId = PrimarySkillId, needsRepair = true };
			Assert.DoesNotThrow(() => progress.Validate());
		}

		[Test]
		public void SkillProgressAllowsUndatedHistoricalCountsAndRejectsDuplicateAttempts()
		{
			var progress = new SkillProgress { skillId = PrimarySkillId, independentCount = 1 };
			Assert.DoesNotThrow(() => progress.Validate());

			var evidence = CreateEvidence(EvidenceChannel.Writing, AttemptOutcome.Correct);
			progress.AppendEvidence(evidence);
			Assert.Throws<ArgumentException>(() => progress.AppendEvidence(evidence.Copy()));
		}

		private static AttemptEvidence CreateEvidence(string channel, string result) => new()
		{
			attemptId = "attempt-001",
			sessionId = "session-001",
			variantId = "b1.work.status.recall.v1",
			skillId = PrimarySkillId,
			contextId = "work.daily_status",
			mode = channel == EvidenceChannel.Matching
				? ExerciseMode.Matching
				: channel == EvidenceChannel.SelfReported ? ExerciseMode.SelfCheck : ExerciseMode.TypedRecall,
			channel = channel,
			result = result,
			utc = Utc,
			durationSeconds = 12
		};
	}
}