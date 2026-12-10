using System;

namespace LearnEnglish.Core
{
	public enum SkillDifficultyRecommendation
	{
		KeepCurrent,
		ChooseSimplerVariant,
		ReduceSupports
	}

	public readonly struct SkillAdaptationAssessment
	{
		public SkillAdaptationAssessment(
			string skillId,
			int independentAttemptCount,
			int correctAttemptCount,
			int consecutiveIncorrectCount,
			SkillDifficultyRecommendation recommendation
		)
		{
			SkillId = skillId;
			IndependentAttemptCount = independentAttemptCount;
			CorrectAttemptCount = correctAttemptCount;
			ConsecutiveIncorrectCount = consecutiveIncorrectCount;
			Recommendation = recommendation;
		}

		public string SkillId { get; }
		public int IndependentAttemptCount { get; }
		public int CorrectAttemptCount { get; }
		public int ConsecutiveIncorrectCount { get; }
		public double Accuracy => IndependentAttemptCount == 0
			? 0d
			: (double)CorrectAttemptCount / IndependentAttemptCount;
		public SkillDifficultyRecommendation Recommendation { get; }
	}

	public static class SkillAdaptationPolicy
	{
		public const int MaximumWindowSize = 10;
		public const int MinimumAttemptsToReduceSupports = 5;
		public const int SimplifyBelowPercent = 60;
		public const int ReduceSupportsAbovePercent = 85;
		public const int ConsecutiveIncorrectLimit = 2;

		public static SkillAdaptationAssessment Assess(SkillProgress progress)
		{
			if (progress == null)
				throw new ArgumentNullException(nameof(progress));

			progress.Validate();
			int attemptCount = 0;
			int correctCount = 0;
			int consecutiveIncorrectCount = 0;
			bool latestEligibleAttemptsAreIncorrect = true;

			for (int index = progress.history.Count - 1;
				index >= 0 && attemptCount < MaximumWindowSize;
				index--)
			{
				var evidence = progress.history[index];
				if (!IsEligible(evidence))
					continue;

				attemptCount++;
				if (evidence.result == AttemptOutcome.Correct)
				{
					correctCount++;
					latestEligibleAttemptsAreIncorrect = false;
				}
				else if (latestEligibleAttemptsAreIncorrect)
				{
					consecutiveIncorrectCount++;
				}
			}

			var recommendation = Recommend(attemptCount, correctCount, consecutiveIncorrectCount);
			return new SkillAdaptationAssessment(
				progress.skillId,
				attemptCount,
				correctCount,
				consecutiveIncorrectCount,
				recommendation
			);
		}

		private static bool IsEligible(AttemptEvidence evidence) =>
			!evidence.assisted &&
			evidence.channel is EvidenceChannel.Writing or EvidenceChannel.Listening &&
			evidence.result is AttemptOutcome.Correct or AttemptOutcome.Incorrect;

		private static SkillDifficultyRecommendation Recommend(
			int attemptCount,
			int correctCount,
			int consecutiveIncorrectCount
		)
		{
			if (attemptCount == 0)
				return SkillDifficultyRecommendation.KeepCurrent;

			if (correctCount * 100 < attemptCount * SimplifyBelowPercent ||
				consecutiveIncorrectCount >= ConsecutiveIncorrectLimit)
				return SkillDifficultyRecommendation.ChooseSimplerVariant;

			if (attemptCount >= MinimumAttemptsToReduceSupports &&
				correctCount * 100 > attemptCount * ReduceSupportsAbovePercent)
				return SkillDifficultyRecommendation.ReduceSupports;

			return SkillDifficultyRecommendation.KeepCurrent;
		}
	}
}