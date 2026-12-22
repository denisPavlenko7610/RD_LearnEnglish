using System;
using System.Collections.Generic;

namespace LearnEnglish.Core
{
	public sealed class MatchingPairEvaluation
	{
		internal MatchingPairEvaluation(int pairIndex, string skillId, AnswerOutcome outcome)
		{
			PairIndex = pairIndex;
			SkillId = skillId;
			Outcome = outcome;
		}

		public int PairIndex { get; }
		public string SkillId { get; }
		public AnswerOutcome Outcome { get; }
	}

	public static class MatchingEvaluator
	{
		public static MatchingPairEvaluation[] Evaluate(MatchPair[] pairs, string[] selectedRightByPair)
		{
			if (pairs == null || pairs.Length < Exercise.MinPairs || pairs.Length > Exercise.MaxPairs)
				throw new ArgumentException("Matching pairs must contain between three and four items.", nameof(pairs));
			if (selectedRightByPair == null || selectedRightByPair.Length != pairs.Length)
				throw new ArgumentException("Matching responses must correspond to every authored pair.", nameof(selectedRightByPair));

			var leftValues = new HashSet<string>(StringComparer.Ordinal);
			var rightValues = new HashSet<string>(StringComparer.Ordinal);
			var skillIds = new HashSet<string>(StringComparer.Ordinal);
			foreach (var pair in pairs)
			{
				if (pair == null ||
					string.IsNullOrWhiteSpace(pair.left) ||
					string.IsNullOrWhiteSpace(pair.right) ||
					string.IsNullOrWhiteSpace(pair.skillId) ||
					!leftValues.Add(AnswerMatcher.Normalize(pair.left)) ||
					!rightValues.Add(AnswerMatcher.Normalize(pair.right)) ||
					!skillIds.Add(pair.skillId))
					throw new ArgumentException("Matching pairs must have unique text and skill IDs.", nameof(pairs));
			}

			var evaluations = new MatchingPairEvaluation[pairs.Length];
			for (int index = 0; index < pairs.Length; index++)
			{
				string selectedRight = selectedRightByPair[index];
				AnswerOutcome outcome;
				if (string.IsNullOrWhiteSpace(selectedRight))
				{
					outcome = AnswerOutcome.Skipped;
				}
				else
				{
					string normalizedSelection = AnswerMatcher.Normalize(selectedRight);
					if (!rightValues.Contains(normalizedSelection))
						throw new ArgumentException("Matching response is not an authored option.", nameof(selectedRightByPair));

					outcome = normalizedSelection == AnswerMatcher.Normalize(pairs[index].right)
						? AnswerOutcome.Correct
						: AnswerOutcome.Incorrect;
				}

				evaluations[index] = new MatchingPairEvaluation(index, pairs[index].skillId, outcome);
			}

			return evaluations;
		}
	}
}