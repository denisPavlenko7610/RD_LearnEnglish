using System;
using System.Globalization;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class ReviewPolicyTests
	{
		private const string SkillId = "sense:issue.problem";
		private static readonly DateTime ReviewUtc = new(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc);

		[Test]
		public void ReviewIntervalsCoverEveryStageAndRejectInvalidStages()
		{
			Assert.That(ReviewPolicy.ReviewIntervalDays(0), Is.EqualTo(1));
			Assert.That(ReviewPolicy.ReviewIntervalDays(1), Is.EqualTo(3));
			Assert.That(ReviewPolicy.ReviewIntervalDays(2), Is.EqualTo(7));
			Assert.That(ReviewPolicy.ReviewIntervalDays(3), Is.EqualTo(14));
			Assert.That(ReviewPolicy.ReviewIntervalDays(4), Is.EqualTo(30));
			Assert.That(ReviewPolicy.ReviewIntervalDays(5), Is.EqualTo(30));
			Assert.Throws<ArgumentOutOfRangeException>(() => ReviewPolicy.ReviewIntervalDays(-1));
			Assert.Throws<ArgumentOutOfRangeException>(() => ReviewPolicy.ReviewIntervalDays(6));
		}

		[Test]
		public void ApplyRejectsNullAttempt()
		{
			var exception = Assert.Throws<ArgumentNullException>(() => ReviewPolicy.Apply(null, null));

			Assert.That(exception.ParamName, Is.EqualTo("attempt"));
		}

		[Test]
		public void ApplyRejectsAttemptForDifferentSkill()
		{
			var progress = new SkillProgress { skillId = SkillId };
			var attempt = CreateAttempt("different-skill", AttemptOutcome.Correct, EvidenceChannel.Writing, ReviewUtc);
			attempt.skillId = "sense:issue.resolution";

			var exception = Assert.Throws<ArgumentException>(() => ReviewPolicy.Apply(progress, attempt));

			Assert.That(exception.ParamName, Is.EqualTo("attempt"));
			Assert.That(exception.Message, Does.StartWith("Attempt evidence skill ID does not match progress."));
		}

		[Test]
		public void NeedsReviewRejectsNullProgress()
		{
			var exception = Assert.Throws<ArgumentNullException>(() => ReviewPolicy.NeedsReview(null, ReviewUtc));

			Assert.That(exception.ParamName, Is.EqualTo("progress"));
		}

		[Test]
		public void NeedsReviewRejectsNonUtcTime()
		{
			var progress = new SkillProgress { skillId = SkillId };
			DateTime nonUtc = DateTime.SpecifyKind(ReviewUtc, DateTimeKind.Unspecified);

			var exception = Assert.Throws<ArgumentException>(() => ReviewPolicy.NeedsReview(progress, nonUtc));

			Assert.That(exception.ParamName, Is.EqualTo("utcNow"));
			Assert.That(exception.Message, Does.StartWith("Review time must be UTC."));
		}

		[Test]
		public void DueIndependentSuccessAdvancesEveryStageAndUsesTheNextInterval()
		{
			for (int stage = 0; stage <= ReviewPolicy.ReviewStageCount; stage++)
			{
				var progress = new SkillProgress
				{
					skillId = SkillId,
					stage = stage,
					dueUtc = FormatUtc(ReviewUtc)
				};
				var attempt = CreateAttempt("stage-" + stage, AttemptOutcome.Correct, EvidenceChannel.Writing, ReviewUtc);

				var updated = ReviewPolicy.Apply(progress, attempt);
				int expectedStage = Math.Min(stage + 1, ReviewPolicy.ReviewStageCount);

				Assert.That(updated.stage, Is.EqualTo(expectedStage), "stage " + stage);
				Assert.That(updated.dueUtc, Is.EqualTo(FormatUtc(ReviewUtc.AddDays(ReviewPolicy.ReviewIntervalDays(expectedStage)))), "stage " + stage);
				Assert.That(updated.history[0].isDueReview, Is.True, "stage " + stage);
				Assert.That(updated.independentCount, Is.EqualTo(1), "stage " + stage);
				Assert.That(updated.lastDelayedRecallUtc, Is.EqualTo(FormatUtc(ReviewUtc)), "stage " + stage);
			}
		}

		[Test]
		public void DueBoundaryIsInclusiveAndEarlyIndependentPracticeKeepsSchedule()
		{
			var dueProgress = new SkillProgress { skillId = SkillId, dueUtc = FormatUtc(ReviewUtc) };
			Assert.That(ReviewPolicy.NeedsReview(dueProgress, ReviewUtc.AddTicks(-1)), Is.False);
			Assert.That(ReviewPolicy.NeedsReview(dueProgress, ReviewUtc), Is.True);

			var earlyProgress = new SkillProgress
			{
				skillId = SkillId,
				stage = 2,
				dueUtc = FormatUtc(ReviewUtc.AddDays(1))
			};
			var updated = ReviewPolicy.Apply(
				earlyProgress,
				CreateAttempt("early", AttemptOutcome.Correct, EvidenceChannel.Writing, ReviewUtc)
			);

			Assert.That(updated.stage, Is.EqualTo(2));
			Assert.That(updated.dueUtc, Is.EqualTo(earlyProgress.dueUtc));
			Assert.That(updated.history[0].isDueReview, Is.False);
			Assert.That(updated.independentCount, Is.EqualTo(1));
		}

		[Test]
		public void FirstExposureSchedulesTomorrowWithoutIncreasingRecallStage()
		{
			var updated = ReviewPolicy.Apply(
				null,
				CreateAttempt("first-exposure", AttemptOutcome.Exposed, EvidenceChannel.Viewing, ReviewUtc)
			);

			Assert.That(updated.stage, Is.Zero);
			Assert.That(updated.dueUtc, Is.EqualTo(FormatUtc(ReviewUtc.AddDays(1))));
			Assert.That(updated.recognitionCount, Is.Zero);
			Assert.That(updated.independentCount, Is.Zero);
			Assert.That(ReviewPolicy.NeedsReview(updated, ReviewUtc), Is.False);
			Assert.That(ReviewPolicy.NeedsReview(updated, ReviewUtc.AddDays(1)), Is.True);
		}

		[Test]
		public void RecognitionAndAssistedSuccessDoNotAdvanceStageOrChangeOrdinaryDue()
		{
			var progress = new SkillProgress
			{
				skillId = SkillId,
				stage = 2,
				dueUtc = FormatUtc(ReviewUtc)
			};
			var recognition = ReviewPolicy.Apply(
				progress,
				CreateAttempt("recognition", AttemptOutcome.Correct, EvidenceChannel.Choice, ReviewUtc)
			);

			Assert.That(recognition.stage, Is.EqualTo(2));
			Assert.That(recognition.dueUtc, Is.EqualTo(progress.dueUtc));
			Assert.That(recognition.recognitionCount, Is.EqualTo(1));
			Assert.That(recognition.independentCount, Is.Zero);

			var assembly = ReviewPolicy.Apply(
				progress,
				CreateAttempt("assembly", AttemptOutcome.Correct, EvidenceChannel.Assembly, ReviewUtc)
			);

			Assert.That(assembly.stage, Is.EqualTo(2));
			Assert.That(assembly.dueUtc, Is.EqualTo(progress.dueUtc));
			Assert.That(assembly.independentCount, Is.Zero);

			var assisted = ReviewPolicy.Apply(
				progress,
				CreateAttempt("assisted", AttemptOutcome.Correct, EvidenceChannel.Writing, ReviewUtc, assisted: true)
			);

			Assert.That(assisted.stage, Is.EqualTo(2));
			Assert.That(assisted.dueUtc, Is.EqualTo(progress.dueUtc));
			Assert.That(assisted.needsRepair, Is.True);
			Assert.That(assisted.repairDueUtc, Is.EqualTo(FormatUtc(ReviewUtc.AddDays(1))));
			Assert.That(assisted.history[0].isDueReview, Is.True);
			Assert.That(assisted.independentCount, Is.Zero);
			Assert.That(ReviewPolicy.NeedsReview(assisted, ReviewUtc), Is.False);
			Assert.That(ReviewPolicy.NeedsReview(assisted, ReviewUtc.AddDays(1)), Is.True);
		}

		[Test]
		public void MatchingRecognitionIsTrackedWithoutIndependentRecall()
		{
			var progress = new SkillProgress
			{
				skillId = SkillId,
				stage = 2,
				dueUtc = FormatUtc(ReviewUtc)
			};
			var attempt = CreateAttempt("matching", AttemptOutcome.Correct, "Matching", ReviewUtc);
			attempt.mode = ExerciseMode.Matching;

			var updated = ReviewPolicy.Apply(progress, attempt);

			Assert.That(updated.recognitionCount, Is.EqualTo(1));
			Assert.That(updated.independentCount, Is.Zero);
			Assert.That(updated.stage, Is.EqualTo(progress.stage));
			Assert.That(updated.dueUtc, Is.EqualTo(progress.dueUtc));
		}

		[Test]
		public void AssistedMatchingDoesNotEstablishRecognition()
		{
			var progress = new SkillProgress
			{
				skillId = SkillId,
				stage = 2,
				dueUtc = FormatUtc(ReviewUtc)
			};
			var attempt = CreateAttempt("assisted-matching", AttemptOutcome.Correct, EvidenceChannel.Matching, ReviewUtc);
			attempt.mode = ExerciseMode.Matching;
			attempt.assisted = true;

			var updated = ReviewPolicy.Apply(progress, attempt);

			Assert.That(updated.recognitionCount, Is.Zero);
			Assert.That(updated.independentCount, Is.Zero);
			Assert.That(updated.stage, Is.EqualTo(progress.stage));
		}

		[Test]
		public void TranscriptReadingDoesNotEstablishRecognitionOrIndependentRecall()
		{
			var progress = new SkillProgress
			{
				skillId = SkillId,
				stage = 2,
				dueUtc = FormatUtc(ReviewUtc)
			};
			var attempt = CreateAttempt("transcript-reading", AttemptOutcome.Correct, EvidenceChannel.Reading, ReviewUtc);
			attempt.assisted = true;

			var updated = ReviewPolicy.Apply(progress, attempt);

			Assert.That(updated.recognitionCount, Is.Zero);
			Assert.That(updated.independentCount, Is.Zero);
			Assert.That(updated.stage, Is.EqualTo(progress.stage));
			Assert.That(updated.dueUtc, Is.EqualTo(progress.dueUtc));
		}

		[Test]
		public void SelfReportedSelfCheckIsRecordedSeparatelyWithoutSchedulingOrAdvancingReview()
		{
			var attempt = CreateAttempt(
				"self-reported",
				AttemptOutcome.SelfReported,
				EvidenceChannel.SelfReported,
				ReviewUtc
			);
			attempt.mode = ExerciseMode.SelfCheck;

			var updated = ReviewPolicy.Apply(null, attempt);

			Assert.That(updated.history, Has.Count.EqualTo(1));
			Assert.That(updated.history[0].result, Is.EqualTo(AttemptOutcome.SelfReported));
			Assert.That(updated.history[0].channel, Is.EqualTo(EvidenceChannel.SelfReported));
			Assert.That(updated.history[0].mode, Is.EqualTo(ExerciseMode.SelfCheck));
			Assert.That(updated.recognitionCount, Is.Zero);
			Assert.That(updated.independentCount, Is.Zero);
			Assert.That(updated.stage, Is.Zero);
			Assert.That(updated.dueUtc, Is.Null);
			Assert.That(updated.needsRepair, Is.False);
		}

		[Test]
		public void IncorrectAnswerResetsStageAndWaitsForTomorrowRepairWithoutChangingDue()
		{
			var progress = new SkillProgress
			{
				skillId = SkillId,
				stage = 4,
				dueUtc = FormatUtc(ReviewUtc)
			};
			var updated = ReviewPolicy.Apply(
				progress,
				CreateAttempt("incorrect", AttemptOutcome.Incorrect, EvidenceChannel.Writing, ReviewUtc)
			);

			Assert.That(updated.stage, Is.Zero);
			Assert.That(updated.dueUtc, Is.EqualTo(progress.dueUtc));
			Assert.That(updated.needsRepair, Is.True);
			Assert.That(updated.repairDueUtc, Is.EqualTo(FormatUtc(ReviewUtc.AddDays(1))));
			Assert.That(ReviewPolicy.NeedsReview(updated, ReviewUtc), Is.False);
			Assert.That(ReviewPolicy.NeedsReview(updated, ReviewUtc.AddDays(1)), Is.True);
		}

		[Test]
		public void ApplyAppendsEvidenceAndRetainsOnlyTheNewestHistoryWindow()
		{
			var progress = new SkillProgress { skillId = SkillId };
			for (int index = 0; index < SkillProgress.MaximumHistoryEntries; index++)
			{
				progress.AppendEvidence(CreateAttempt(
					"history-" + index.ToString("D3", CultureInfo.InvariantCulture),
					AttemptOutcome.Exposed,
					EvidenceChannel.Viewing,
					ReviewUtc.AddDays(-SkillProgress.MaximumHistoryEntries + index)
				));
			}

			var updated = ReviewPolicy.Apply(
				progress,
				CreateAttempt("history-latest", AttemptOutcome.Correct, EvidenceChannel.Writing, ReviewUtc)
			);

			Assert.That(updated.history.Count, Is.EqualTo(SkillProgress.MaximumHistoryEntries));
			Assert.That(updated.history[0].attemptId, Is.EqualTo("history-001"));
			Assert.That(updated.history[^1].attemptId, Is.EqualTo("history-latest"));
			Assert.That(updated.lastOutcome, Is.EqualTo(AttemptOutcome.Correct));
			Assert.That(progress.history[0].attemptId, Is.EqualTo("history-000"));
			Assert.That(progress.lastOutcome, Is.EqualTo(AttemptOutcome.Exposed));
		}

		[Test]
		public void SkippedAndUnavailableOutcomesDoNotCreateProgressEvidence()
		{
			var progress = new SkillProgress { skillId = SkillId };
			var skipped = ReviewPolicy.Apply(
				progress,
				CreateAttempt("skipped", AttemptOutcome.Skipped, EvidenceChannel.Writing, ReviewUtc)
			);
			var unavailable = ReviewPolicy.Apply(
				progress,
				CreateAttempt("unavailable", AttemptOutcome.Unavailable, EvidenceChannel.Listening, ReviewUtc)
			);

			Assert.That(skipped.history, Is.Empty);
			Assert.That(skipped.dueUtc, Is.Null);
			Assert.That(unavailable.history, Is.Empty);
			Assert.That(unavailable.dueUtc, Is.Null);
		}

		private static AttemptEvidence CreateAttempt(
			string attemptId,
			string result,
			string channel,
			DateTime utc,
			bool assisted = false
		) => new()
		{
			attemptId = attemptId,
			sessionId = "session-001",
			variantId = "b1.work.status.recall.v1",
			skillId = SkillId,
			contextId = "work.daily_status",
			mode = ExerciseMode.TypedRecall,
			channel = channel,
			result = result,
			assisted = assisted,
			utc = FormatUtc(utc),
			durationSeconds = 12
		};

		private static string FormatUtc(DateTime utc) => utc.ToString("O", CultureInfo.InvariantCulture);
	}
}