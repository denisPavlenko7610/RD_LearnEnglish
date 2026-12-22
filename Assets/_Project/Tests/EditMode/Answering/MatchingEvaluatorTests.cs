using System;
using System.Globalization;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class MatchingEvaluatorTests
	{
		private static readonly DateTime ReviewUtc = new(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc);

		[Test]
		public void ResultsAreIndependentPerPairAndOnlyCorrectMatchesCountAsRecognition()
		{
			MatchPair[] pairs = CreatePairs();
			MatchingPairEvaluation[] evaluations = MatchingEvaluator.Evaluate(
				pairs,
				new[] { "meeting", null, "schedule" }
			);

			Assert.That(evaluations.Length, Is.EqualTo(3));
			Assert.That(evaluations[0].PairIndex, Is.Zero);
			Assert.That(evaluations[0].SkillId, Is.EqualTo("sense:daily.routine"));
			Assert.That(evaluations[0].Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
			Assert.That(evaluations[1].SkillId, Is.EqualTo("sense:work.meeting"));
			Assert.That(evaluations[1].Outcome, Is.EqualTo(AnswerOutcome.Skipped));
			Assert.That(evaluations[2].SkillId, Is.EqualTo("sense:work.schedule"));
			Assert.That(evaluations[2].Outcome, Is.EqualTo(AnswerOutcome.Correct));

			var incorrectProgress = ReviewPolicy.Apply(
				CreateProgress("sense:daily.routine"),
				CreateAttempt(evaluations[0], "attempt-incorrect")
			);
			var skippedProgress = ReviewPolicy.Apply(
				CreateProgress("sense:work.meeting"),
				CreateAttempt(evaluations[1], "attempt-skipped")
			);
			var correctProgress = ReviewPolicy.Apply(
				CreateProgress("sense:work.schedule"),
				CreateAttempt(evaluations[2], "attempt-correct")
			);

			Assert.That(incorrectProgress.needsRepair, Is.True);
			Assert.That(incorrectProgress.recognitionCount, Is.Zero);
			Assert.That(skippedProgress.history, Is.Empty);
			Assert.That(skippedProgress.needsRepair, Is.False);
			Assert.That(correctProgress.needsRepair, Is.False);
			Assert.That(correctProgress.recognitionCount, Is.EqualTo(1));
			Assert.That(correctProgress.independentCount, Is.Zero);
			Assert.That(correctProgress.stage, Is.EqualTo(2));
		}

		[Test]
		public void MatchingNormalizesAuthoredOptionTextAndRejectsUnknownOptions()
		{
			MatchingPairEvaluation[] evaluations = MatchingEvaluator.Evaluate(
				CreatePairs(),
				new[] { " ROUTINE! ", " MEETING ", "SCHEDULE." }
			);

			Assert.That(evaluations, Has.All.Property(nameof(MatchingPairEvaluation.Outcome)).EqualTo(AnswerOutcome.Correct));
			Assert.Throws<ArgumentException>(() => MatchingEvaluator.Evaluate(
				CreatePairs(),
				new[] { "unknown", "meeting", "schedule" }
			));
		}

		[Test]
		public void MatchingRequiresOneResponseSlotAndUniqueSkillMappings()
		{
			Assert.Throws<ArgumentException>(() => MatchingEvaluator.Evaluate(CreatePairs(), new[] { "routine" }));

			MatchPair[] pairs = CreatePairs();
			pairs[2].skillId = pairs[1].skillId;
			Assert.Throws<ArgumentException>(() => MatchingEvaluator.Evaluate(
				pairs,
				new[] { "routine", "meeting", "schedule" }
			));

			pairs = CreatePairs();
			pairs[2].right = " MEETING! ";
			Assert.Throws<ArgumentException>(() => MatchingEvaluator.Evaluate(
				pairs,
				new[] { "routine", "meeting", "schedule" }
			));
		}

		private static MatchPair[] CreatePairs() => new[]
		{
			new MatchPair { left = "routine", right = "routine", skillId = "sense:daily.routine" },
			new MatchPair { left = "meeting", right = "meeting", skillId = "sense:work.meeting" },
			new MatchPair { left = "schedule", right = "schedule", skillId = "sense:work.schedule" }
		};

		private static SkillProgress CreateProgress(string skillId) => new()
		{
			skillId = skillId,
			stage = 2,
			dueUtc = FormatUtc(ReviewUtc)
		};

		private static AttemptEvidence CreateAttempt(MatchingPairEvaluation evaluation, string attemptId) => new()
		{
			attemptId = attemptId,
			sessionId = "session-001",
			variantId = "b1.work.matching.v1",
			skillId = evaluation.SkillId,
			contextId = "work.daily_routine",
			mode = ExerciseMode.Matching,
			channel = EvidenceChannel.Matching,
			result = evaluation.Outcome.ToString(),
			utc = FormatUtc(ReviewUtc),
			durationSeconds = 12
		};

		private static string FormatUtc(DateTime utc) => utc.ToString("O", CultureInfo.InvariantCulture);
	}
}