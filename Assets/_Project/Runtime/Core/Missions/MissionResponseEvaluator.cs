using System;
using System.Linq;

namespace LearnEnglish.Core
{
	public sealed class MissionResponseEvaluation
	{
		internal MissionResponseEvaluation(string intentId, AnswerEvaluation evaluation)
		{
			IntentId = intentId ?? string.Empty;
			Evaluation = evaluation ?? throw new ArgumentNullException(nameof(evaluation));
		}

		public string IntentId { get; }
		public AnswerEvaluation Evaluation { get; }
	}

	public static class MissionResponseEvaluator
	{
		public static MissionResponseEvaluation Evaluate(MissionNode node, string answer)
		{
			if (node == null)
				throw new ArgumentNullException(nameof(node));
			if (string.IsNullOrWhiteSpace(answer))
				throw new ArgumentException("A mission response is required.", nameof(answer));
			if (node.transitions == null || node.transitions.Length == 0)
				throw new ArgumentException("Mission node has no authored response alternatives.", nameof(node));

			var alternatives = node.transitions
				.Where(transition => transition?.responseAlternatives != null)
				.SelectMany(transition => transition.responseAlternatives)
				.ToArray();
			var evaluation = AnswerEvaluator.EvaluateOpenResponse(answer, alternatives, EvidenceChannel.Writing);
			if (evaluation.Outcome != AnswerOutcome.Correct)
				return new MissionResponseEvaluation(string.Empty, evaluation);

			var matches = node.transitions
				.Where(transition => AnswerMatcher.Matches(answer, transition.responseAlternatives))
				.ToArray();
			if (matches.Length != 1)
				throw new ArgumentException("Mission node response alternatives are invalid or ambiguous.", nameof(node));

			return new MissionResponseEvaluation(matches[0].intentId, evaluation);
		}
	}
}