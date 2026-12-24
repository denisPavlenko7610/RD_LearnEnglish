using System;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	[TestFixture]
	public sealed class AnswerEvaluationTests
	{
		[TestCase(AnswerOutcome.Correct, "answer.correct")]
		[TestCase(AnswerOutcome.MinorTypo, "answer.minor_typo")]
		[TestCase(AnswerOutcome.Incorrect, "answer.incorrect")]
		[TestCase(AnswerOutcome.NeedsSelfCheck, "answer.needs_self_check")]
		[TestCase(AnswerOutcome.Skipped, "answer.skipped")]
		[TestCase(AnswerOutcome.Unavailable, "answer.unavailable")]
		public void EveryOutcomeHasStableFeedbackAndEvidenceMetadata(AnswerOutcome outcome, string feedbackKey)
		{
			string errorCategory = outcome == AnswerOutcome.MinorTypo ? "spelling" : string.Empty;
			var evaluation = new AnswerEvaluation(
				outcome,
				EvidenceChannel.Writing,
				errorCategory: errorCategory
			);

			Assert.That(evaluation.Outcome, Is.EqualTo(outcome));
			Assert.That(evaluation.FeedbackKey, Is.EqualTo(feedbackKey));
			Assert.That(evaluation.ErrorCategory, Is.EqualTo(errorCategory));
			Assert.That(evaluation.EvidenceKind, Is.EqualTo(EvidenceChannel.Writing));
		}

		[Test]
		public void ConstructorRejectsUndefinedOutcome()
		{
			var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
				new AnswerEvaluation((AnswerOutcome)int.MaxValue, EvidenceChannel.Writing)
			);

			Assert.That(exception.ParamName, Is.EqualTo("outcome"));
		}

		[Test]
		public void ConstructorRejectsUnknownEvidenceKind()
		{
			var exception = Assert.Throws<ArgumentException>(() =>
				new AnswerEvaluation(AnswerOutcome.Correct, "Unknown")
			);

			Assert.That(exception.ParamName, Is.EqualTo("evidenceKind"));
			Assert.That(exception.Message, Does.StartWith("Unknown answer evidence kind."));
		}

		[Test]
		public void ExactEvaluationIsDeterministicAndDoesNotMutateAcceptedAnswers()
		{
			string[] acceptedAnswers = { "I'm ready.", "I am ready" };
			string[] snapshot = (string[])acceptedAnswers.Clone();

			var first = AnswerEvaluator.Evaluate(" I am ready! ", acceptedAnswers, EvidenceChannel.Writing);
			var second = AnswerEvaluator.Evaluate(" I am ready! ", acceptedAnswers, EvidenceChannel.Writing);

			Assert.That(first.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(first.FeedbackKey, Is.EqualTo(second.FeedbackKey));
			Assert.That(first.Outcome, Is.EqualTo(second.Outcome));
			Assert.That(first.CanonicalAnswer, Is.EqualTo("I'm ready."));
			Assert.That(first.MatchedAlternative, Is.EqualTo("I am ready"));
			Assert.That(first.ErrorCategory, Is.EqualTo(second.ErrorCategory));
			Assert.That(first.EvidenceKind, Is.EqualTo(second.EvidenceKind));
			Assert.That(acceptedAnswers, Is.EqualTo(snapshot));
		}

		[Test]
		public void UnlistedAnswerRemainsIncorrectInsteadOfUsingFuzzyMatching()
		{
			var evaluation = AnswerEvaluator.Evaluate("I am ready", new[] { "I'm ready" }, EvidenceChannel.Writing);
			var typedEvaluation = AnswerEvaluator.EvaluateTypedRecall("I am ready", new[] { "I'm ready" }, EvidenceChannel.Writing);

			Assert.That(evaluation.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
			Assert.That(typedEvaluation.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
			Assert.That(evaluation.MatchedAlternative, Is.Empty);
			Assert.That(evaluation.ErrorCategory, Is.Empty);
		}

		[Test]
		public void ExplicitContractionsAndAlternativePhrasesAreAcceptedWithoutExpansion()
		{
			var authoredContraction = AnswerEvaluator.Evaluate(
				"I'm Anna",
				new[] { "I'm Anna.", "My name is Anna.", "I am Anna." },
				EvidenceChannel.Writing
			);
			var authoredParaphrase = AnswerEvaluator.Evaluate(
				"My name is Anna",
				new[] { "I'm Anna.", "My name is Anna.", "I am Anna." },
				EvidenceChannel.Writing
			);
			var unlistedContraction = AnswerEvaluator.Evaluate(
				"I'm Anna",
				new[] { "I am Anna." },
				EvidenceChannel.Writing
			);

			Assert.That(authoredContraction.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(authoredContraction.MatchedAlternative, Is.EqualTo("I'm Anna."));
			Assert.That(authoredParaphrase.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(authoredParaphrase.MatchedAlternative, Is.EqualTo("My name is Anna."));
			Assert.That(unlistedContraction.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
		}

		[Test]
		public void TypedRecallFlagsOnlyOneUnambiguousLongWordEditAsMinorTypo()
		{
			var typo = AnswerEvaluator.EvaluateTypedRecall(
				"The meeting is tomorow",
				new[] { "The meeting is tomorrow" },
				EvidenceChannel.Writing
			);
			var ambiguous = AnswerEvaluator.EvaluateTypedRecall(
				"The tails are long",
				new[] { "The mails are long", "The nails are long" },
				EvidenceChannel.Writing
			);
			var contraction = AnswerEvaluator.EvaluateTypedRecall(
				"We were ready",
				new[] { "We're ready" },
				EvidenceChannel.Writing
			);
			var transposition = AnswerEvaluator.EvaluateTypedRecall(
				"We need the tomororw report",
				new[] { "We need the tomorrow report" },
				EvidenceChannel.Writing
			);
			var substitutionAndInsertion = AnswerEvaluator.EvaluateTypedRecall(
				"We need the tomorruwx report",
				new[] { "We need the tomorrow report" },
				EvidenceChannel.Writing
			);
			var shortWord = AnswerEvaluator.EvaluateTypedRecall(
				"The form is ready",
				new[] { "The firm is ready" },
				EvidenceChannel.Writing
			);
			var numeric = AnswerEvaluator.EvaluateTypedRecall(
				"We need 15 boxes tomorrow",
				new[] { "We need 50 boxes tomorrow" },
				EvidenceChannel.Writing
			);
			var internalPunctuation = AnswerEvaluator.EvaluateTypedRecall(
				"We need re-enter tomorrow",
				new[] { "We need reenter tomorrow" },
				EvidenceChannel.Writing
			);

			Assert.That(typo.Outcome, Is.EqualTo(AnswerOutcome.MinorTypo));
			Assert.That(typo.ErrorCategory, Is.EqualTo("spelling"));
			Assert.That(typo.MatchedAlternative, Is.Empty);
			Assert.That(ambiguous.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
			Assert.That(contraction.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
			Assert.That(transposition.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
			Assert.That(substitutionAndInsertion.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
			Assert.That(shortWord.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
			Assert.That(numeric.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
			Assert.That(internalPunctuation.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
		}

		[Test]
		public void UnknownOpenResponseRequestsSelfCheckInsteadOfIncorrect()
		{
			var evaluation = AnswerEvaluator.EvaluateOpenResponse(
				"That works for me",
				new[] { "Could we move it to the afternoon?" },
				EvidenceChannel.Writing
			);

			Assert.That(evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(evaluation.FeedbackKey, Is.EqualTo("answer.needs_self_check"));
		}

		[Test]
		public void OpenResponseAcceptsExactAuthoredIntentAlternativeButDoesNotScoreKeywords()
		{
			string[] answerModels = { "Could we move it to the afternoon?" };
			string[] intentAlternatives = { "Can we reschedule for this afternoon?" };
			var authoredAlternative = AnswerEvaluator.EvaluateOpenResponse(
				" can we reschedule for this afternoon! ",
				answerModels,
				intentAlternatives,
				EvidenceChannel.Writing
			);
			var keywordOnly = AnswerEvaluator.EvaluateOpenResponse(
				"afternoon",
				answerModels,
				intentAlternatives,
				EvidenceChannel.Writing
			);

			Assert.That(authoredAlternative.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(authoredAlternative.CanonicalAnswer, Is.EqualTo(answerModels[0]));
			Assert.That(authoredAlternative.MatchedAlternative, Is.EqualTo(intentAlternatives[0]));
			Assert.That(keywordOnly.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(keywordOnly.MatchedAlternative, Is.Empty);
			Assert.Throws<ArgumentException>(() => AnswerEvaluator.EvaluateOpenResponse(
				"answer",
				answerModels,
				new[] { " " },
				EvidenceChannel.Writing
			));
		}

		[Test]
		public void InvalidInputsAndEvidenceKindsAreRejected()
		{
			Assert.Throws<ArgumentException>(() =>
				AnswerEvaluator.Evaluate("hello", null, EvidenceChannel.Writing)
			);
			Assert.Throws<ArgumentException>(() =>
				AnswerEvaluator.Evaluate(" ", new[] { "hello" }, EvidenceChannel.Writing)
			);
			Assert.Throws<ArgumentException>(() =>
				AnswerEvaluator.Evaluate("hello", new[] { "hello" }, "Unknown")
			);
			Assert.Throws<ArgumentException>(() =>
				AnswerEvaluator.Evaluate("hello", new[] { "hello" }, string.Empty)
			);
		}
	}
}