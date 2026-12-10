using System;
using System.Linq;

namespace LearnEnglish.Core
{
	public enum AnswerOutcome
	{
		Correct,
		MinorTypo,
		Incorrect,
		NeedsSelfCheck,
		Skipped,
		Unavailable
	}

	public sealed class AnswerEvaluation
	{
		public AnswerEvaluation(
			AnswerOutcome outcome,
			string evidenceKind,
			string canonicalAnswer = null,
			string matchedAlternative = null,
			string errorCategory = null
		)
		{
			if (!Enum.IsDefined(typeof(AnswerOutcome), outcome))
				throw new ArgumentOutOfRangeException(nameof(outcome));
			if (!EvidenceChannel.IsKnown(evidenceKind))
				throw new ArgumentException("Unknown answer evidence kind.", nameof(evidenceKind));

			Outcome = outcome;
			FeedbackKey = FeedbackKeyFor(outcome);
			CanonicalAnswer = canonicalAnswer ?? string.Empty;
			MatchedAlternative = matchedAlternative ?? string.Empty;
			ErrorCategory = errorCategory ?? string.Empty;
			EvidenceKind = evidenceKind ?? string.Empty;
		}

		public AnswerOutcome Outcome { get; }
		public string FeedbackKey { get; }
		public string CanonicalAnswer { get; }
		public string MatchedAlternative { get; }
		public string ErrorCategory { get; }
		public string EvidenceKind { get; }

		private static string FeedbackKeyFor(AnswerOutcome outcome) => outcome switch
		{
			AnswerOutcome.Correct => "answer.correct",
			AnswerOutcome.MinorTypo => "answer.minor_typo",
			AnswerOutcome.Incorrect => "answer.incorrect",
			AnswerOutcome.NeedsSelfCheck => "answer.needs_self_check",
			AnswerOutcome.Skipped => "answer.skipped",
			AnswerOutcome.Unavailable => "answer.unavailable",
			_ => throw new ArgumentOutOfRangeException(nameof(outcome))
		};
	}

	public static class AnswerEvaluator
	{
		public static AnswerEvaluation Evaluate(string answer, string[] acceptedAnswers, string evidenceKind)
		{
			return Evaluate(answer, acceptedAnswers, evidenceKind, false, false);
		}

		public static AnswerEvaluation EvaluateTypedRecall(string answer, string[] acceptedAnswers, string evidenceKind)
		{
			return Evaluate(answer, acceptedAnswers, evidenceKind, true, false);
		}

		public static AnswerEvaluation EvaluateOpenResponse(string answer, string[] acceptedAnswers, string evidenceKind)
		{
			return EvaluateOpenResponse(answer, acceptedAnswers, Array.Empty<string>(), evidenceKind);
		}

		public static AnswerEvaluation EvaluateOpenResponse(
			string answer,
			string[] acceptedAnswers,
			string[] intentAlternatives,
			string evidenceKind
		)
		{
			if (intentAlternatives != null && intentAlternatives.Any(string.IsNullOrWhiteSpace))
				throw new ArgumentException("Intent alternatives must be non-empty authored examples.", nameof(intentAlternatives));

			string[] allAuthoredExamples = acceptedAnswers == null
				? null
				: acceptedAnswers.Concat(intentAlternatives ?? Array.Empty<string>()).ToArray();
			return Evaluate(answer, allAuthoredExamples, evidenceKind, false, true);
		}

		private static AnswerEvaluation Evaluate(
			string answer,
			string[] acceptedAnswers,
			string evidenceKind,
			bool isTypedRecall,
			bool isOpenResponse
		)
		{
			if (string.IsNullOrWhiteSpace(answer))
				throw new ArgumentException("An answer is required for evaluation.", nameof(answer));
			if (acceptedAnswers == null || acceptedAnswers.Length == 0 || acceptedAnswers.Any(string.IsNullOrWhiteSpace))
				throw new ArgumentException("At least one authored accepted answer is required.", nameof(acceptedAnswers));

			string normalizedAnswer = AnswerMatcher.Normalize(answer);
			string matchedAlternative = acceptedAnswers.FirstOrDefault(acceptedAnswer =>
				AnswerMatcher.Normalize(acceptedAnswer) == normalizedAnswer
			);
			AnswerOutcome outcome = matchedAlternative != null
				? AnswerOutcome.Correct
				: isOpenResponse
					? AnswerOutcome.NeedsSelfCheck
					: isTypedRecall && HasUniqueMinorTypo(normalizedAnswer, acceptedAnswers)
						? AnswerOutcome.MinorTypo
						: AnswerOutcome.Incorrect;
			return new AnswerEvaluation(
				outcome,
				evidenceKind,
				acceptedAnswers[0],
				matchedAlternative,
				outcome == AnswerOutcome.MinorTypo ? "spelling" : null
			);
		}

		private static bool HasUniqueMinorTypo(string normalizedAnswer, string[] acceptedAnswers)
		{
			string[] answerWords = normalizedAnswer.Split(' ', StringSplitOptions.RemoveEmptyEntries);
			int candidates = acceptedAnswers
				.Select(AnswerMatcher.Normalize)
				.Distinct(StringComparer.Ordinal)
				.Count(acceptedAnswer => IsOneWordTypo(answerWords, acceptedAnswer.Split(' ', StringSplitOptions.RemoveEmptyEntries)));
			return candidates == 1;
		}

		private static bool IsOneWordTypo(string[] answerWords, string[] acceptedWords)
		{
			if (answerWords.Length == 0 || answerWords.Length != acceptedWords.Length)
				return false;

			int changedWords = 0;
			for (int index = 0; index < answerWords.Length; index++)
			{
				if (answerWords[index] == acceptedWords[index])
					continue;

				changedWords++;
				if (changedWords > 1 || !IsSingleLetterEdit(answerWords[index], acceptedWords[index]))
					return false;
			}

			return changedWords == 1;
		}

		private static bool IsSingleLetterEdit(string answerWord, string acceptedWord)
		{
			if (answerWord.Length < 5 || acceptedWord.Length < 5 ||
				answerWord.Any(character => !char.IsLetter(character)) ||
				acceptedWord.Any(character => !char.IsLetter(character)))
				return false;

			int lengthDifference = answerWord.Length - acceptedWord.Length;
			if (Math.Abs(lengthDifference) > 1)
				return false;

			if (lengthDifference == 0)
			{
				int differences = 0;
				for (int index = 0; index < answerWord.Length; index++)
				{
					if (answerWord[index] != acceptedWord[index])
						differences++;
				}

				return differences == 1;
			}

			string shorter = lengthDifference < 0 ? answerWord : acceptedWord;
			string longer = lengthDifference < 0 ? acceptedWord : answerWord;
			int shorterIndex = 0;
			int longerIndex = 0;
			bool skippedLetter = false;
			while (shorterIndex < shorter.Length && longerIndex < longer.Length)
			{
				if (shorter[shorterIndex] == longer[longerIndex])
				{
					shorterIndex++;
					longerIndex++;
					continue;
				}

				if (skippedLetter)
					return false;

				skippedLetter = true;
				longerIndex++;
			}

			return shorterIndex == shorter.Length &&
				(skippedLetter ? longerIndex == longer.Length : longerIndex == longer.Length - 1);
		}
	}
}