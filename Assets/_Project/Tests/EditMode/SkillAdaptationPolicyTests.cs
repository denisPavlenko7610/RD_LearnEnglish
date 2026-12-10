using System;
using System.Globalization;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class SkillAdaptationPolicyTests
	{
		private static readonly DateTime StartUtc = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

		[Test]
		public void EmptyOrInsufficientEvidenceKeepsCurrentDifficulty()
		{
			var empty = SkillAdaptationPolicy.Assess(new SkillProgress { skillId = "sense:issue.problem" });
			var tooFewForSupportReduction = ProgressWith(
				"sense:issue.problem",
				(AttemptOutcome.Correct, EvidenceChannel.Writing),
				(AttemptOutcome.Correct, EvidenceChannel.Listening),
				(AttemptOutcome.Correct, EvidenceChannel.Writing),
				(AttemptOutcome.Correct, EvidenceChannel.Listening)
			);

			Assert.That(empty.IndependentAttemptCount, Is.Zero);
			Assert.That(empty.Accuracy, Is.Zero);
			Assert.That(empty.Recommendation, Is.EqualTo(SkillDifficultyRecommendation.KeepCurrent));
			Assert.That(
				SkillAdaptationPolicy.Assess(tooFewForSupportReduction).Recommendation,
				Is.EqualTo(SkillDifficultyRecommendation.KeepCurrent)
			);
		}

		[Test]
		public void SimplifiesBelowSixtyPercentButNotAtTheBoundary()
		{
			var belowBoundary = ProgressWith(
				"sense:issue.problem",
				(AttemptOutcome.Correct, EvidenceChannel.Writing),
				(AttemptOutcome.Incorrect, EvidenceChannel.Writing),
				(AttemptOutcome.Correct, EvidenceChannel.Listening),
				(AttemptOutcome.Incorrect, EvidenceChannel.Listening),
				(AttemptOutcome.Incorrect, EvidenceChannel.Writing)
			);
			var atBoundary = ProgressWith(
				"sense:issue.resolution",
				(AttemptOutcome.Correct, EvidenceChannel.Writing),
				(AttemptOutcome.Incorrect, EvidenceChannel.Listening),
				(AttemptOutcome.Correct, EvidenceChannel.Listening),
				(AttemptOutcome.Correct, EvidenceChannel.Writing),
				(AttemptOutcome.Incorrect, EvidenceChannel.Writing)
			);

			var below = SkillAdaptationPolicy.Assess(belowBoundary);
			var at = SkillAdaptationPolicy.Assess(atBoundary);

			Assert.That(below.Accuracy, Is.EqualTo(0.4d));
			Assert.That(below.Recommendation, Is.EqualTo(SkillDifficultyRecommendation.ChooseSimplerVariant));
			Assert.That(at.Accuracy, Is.EqualTo(0.6d));
			Assert.That(at.ConsecutiveIncorrectCount, Is.EqualTo(1));
			Assert.That(at.Recommendation, Is.EqualTo(SkillDifficultyRecommendation.KeepCurrent));
		}

		[Test]
		public void TwoConsecutiveIndependentErrorsSimplifyDespiteHigherOverallAccuracy()
		{
			var progress = ProgressWith(
				"sense:issue.problem",
				(AttemptOutcome.Correct, EvidenceChannel.Writing),
				(AttemptOutcome.Correct, EvidenceChannel.Writing),
				(AttemptOutcome.Correct, EvidenceChannel.Listening),
				(AttemptOutcome.Correct, EvidenceChannel.Writing),
				(AttemptOutcome.Correct, EvidenceChannel.Listening),
				(AttemptOutcome.Correct, EvidenceChannel.Writing),
				(AttemptOutcome.Correct, EvidenceChannel.Listening),
				(AttemptOutcome.Correct, EvidenceChannel.Writing),
				(AttemptOutcome.Incorrect, EvidenceChannel.Listening),
				(AttemptOutcome.Incorrect, EvidenceChannel.Writing)
			);

			var assessment = SkillAdaptationPolicy.Assess(progress);

			Assert.That(assessment.Accuracy, Is.EqualTo(0.8d));
			Assert.That(assessment.ConsecutiveIncorrectCount, Is.EqualTo(2));
			Assert.That(assessment.Recommendation, Is.EqualTo(SkillDifficultyRecommendation.ChooseSimplerVariant));
		}

		[Test]
		public void ReducesSupportsOnlyAboveEightyFivePercentWithAtLeastFiveAttempts()
		{
			var belowBoundary = ProgressWith(
				"sense:issue.problem",
				(AttemptOutcome.Correct, EvidenceChannel.Writing),
				(AttemptOutcome.Correct, EvidenceChannel.Listening),
				(AttemptOutcome.Correct, EvidenceChannel.Writing),
				(AttemptOutcome.Correct, EvidenceChannel.Listening),
				(AttemptOutcome.Correct, EvidenceChannel.Writing),
				(AttemptOutcome.Incorrect, EvidenceChannel.Listening)
			);
			var aboveBoundary = ProgressWith(
				"sense:issue.resolution",
				(AttemptOutcome.Correct, EvidenceChannel.Writing),
				(AttemptOutcome.Correct, EvidenceChannel.Listening),
				(AttemptOutcome.Correct, EvidenceChannel.Writing),
				(AttemptOutcome.Correct, EvidenceChannel.Listening),
				(AttemptOutcome.Correct, EvidenceChannel.Writing),
				(AttemptOutcome.Correct, EvidenceChannel.Listening),
				(AttemptOutcome.Incorrect, EvidenceChannel.Writing)
			);

			Assert.That(SkillAdaptationPolicy.Assess(belowBoundary).Accuracy, Is.EqualTo(5d / 6d));
			Assert.That(
				SkillAdaptationPolicy.Assess(belowBoundary).Recommendation,
				Is.EqualTo(SkillDifficultyRecommendation.KeepCurrent)
			);
			Assert.That(SkillAdaptationPolicy.Assess(aboveBoundary).Accuracy, Is.EqualTo(6d / 7d));
			Assert.That(
				SkillAdaptationPolicy.Assess(aboveBoundary).Recommendation,
				Is.EqualTo(SkillDifficultyRecommendation.ReduceSupports)
			);
		}

		[Test]
		public void UsesOnlyTheLatestTenEligibleAttemptsAndIgnoresUnsupportedEvidence()
		{
			var progress = new SkillProgress { skillId = "sense:issue.problem" };
			AddAttempt(progress, AttemptOutcome.Incorrect, EvidenceChannel.Writing);
			AddAttempt(progress, AttemptOutcome.Incorrect, EvidenceChannel.Listening);
			for (int index = 0; index < SkillAdaptationPolicy.MaximumWindowSize; index++)
				AddAttempt(progress, AttemptOutcome.Correct, EvidenceChannel.Writing);

			AddAttempt(progress, AttemptOutcome.Incorrect, EvidenceChannel.Choice);
			AddAttempt(progress, AttemptOutcome.Incorrect, EvidenceChannel.Assembly);
			AddAttempt(progress, AttemptOutcome.Incorrect, EvidenceChannel.Writing, assisted: true);
			AddAttempt(progress, AttemptOutcome.MinorTypo, EvidenceChannel.Writing);
			AddAttempt(progress, AttemptOutcome.NeedsSelfCheck, EvidenceChannel.Listening);

			var assessment = SkillAdaptationPolicy.Assess(progress);

			Assert.That(assessment.IndependentAttemptCount, Is.EqualTo(SkillAdaptationPolicy.MaximumWindowSize));
			Assert.That(assessment.CorrectAttemptCount, Is.EqualTo(SkillAdaptationPolicy.MaximumWindowSize));
			Assert.That(assessment.Recommendation, Is.EqualTo(SkillDifficultyRecommendation.ReduceSupports));
			Assert.That(progress.history, Has.Count.EqualTo(17));
		}

		[Test]
		public void WeakSkillAssessmentDoesNotChangeAnotherSkillsRecommendation()
		{
			var weak = ProgressWith(
				"sense:issue.problem",
				(AttemptOutcome.Incorrect, EvidenceChannel.Writing),
				(AttemptOutcome.Incorrect, EvidenceChannel.Listening)
			);
			var strong = ProgressWith(
				"sense:issue.resolution",
				(AttemptOutcome.Correct, EvidenceChannel.Writing),
				(AttemptOutcome.Correct, EvidenceChannel.Writing),
				(AttemptOutcome.Correct, EvidenceChannel.Listening),
				(AttemptOutcome.Correct, EvidenceChannel.Writing),
				(AttemptOutcome.Correct, EvidenceChannel.Listening),
				(AttemptOutcome.Correct, EvidenceChannel.Writing)
			);

			var weakAssessment = SkillAdaptationPolicy.Assess(weak);
			var strongAssessment = SkillAdaptationPolicy.Assess(strong);

			Assert.That(weakAssessment.SkillId, Is.EqualTo(weak.skillId));
			Assert.That(weakAssessment.Recommendation, Is.EqualTo(SkillDifficultyRecommendation.ChooseSimplerVariant));
			Assert.That(strongAssessment.SkillId, Is.EqualTo(strong.skillId));
			Assert.That(strongAssessment.Recommendation, Is.EqualTo(SkillDifficultyRecommendation.ReduceSupports));
			Assert.That(weak.independentCount, Is.Zero);
			Assert.That(strong.independentCount, Is.Zero);
		}

		[Test]
		public void RejectsNullProgress()
		{
			Assert.Throws<ArgumentNullException>(() => SkillAdaptationPolicy.Assess(null));
		}

		private static SkillProgress ProgressWith(string skillId, params (string result, string channel)[] attempts)
		{
			var progress = new SkillProgress { skillId = skillId };
			for (int index = 0; index < attempts.Length; index++)
				AddAttempt(progress, attempts[index].result, attempts[index].channel, utc: StartUtc.AddMinutes(index));

			return progress;
		}

		private static void AddAttempt(
			SkillProgress progress,
			string result,
			string channel,
			bool assisted = false,
			DateTime? utc = null
		)
		{
			progress.AppendEvidence(new AttemptEvidence
			{
				attemptId = "attempt-" + progress.history.Count.ToString("D3", CultureInfo.InvariantCulture),
				sessionId = "session-001",
				variantId = "lesson.recall.variant",
				skillId = progress.skillId,
				contextId = "work.status",
				mode = ExerciseMode.TypedRecall,
				channel = channel,
				result = result,
				assisted = assisted,
				utc = (utc ?? StartUtc.AddMinutes(progress.history.Count)).ToString("O", CultureInfo.InvariantCulture),
				durationSeconds = 12
			});
		}
	}
}