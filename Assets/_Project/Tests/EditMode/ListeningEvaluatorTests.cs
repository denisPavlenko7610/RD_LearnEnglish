using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class ListeningEvaluatorTests
	{
		[Test]
		public void WithoutPlaybackOrTranscriptListeningIsUnavailable()
		{
			AnswerEvaluation evaluation = ListeningEvaluator.Evaluate("hello", new[] { "hello" }, false, false);

			Assert.That(evaluation.Outcome, Is.EqualTo(AnswerOutcome.Unavailable));
			Assert.That(evaluation.EvidenceKind, Is.EqualTo(EvidenceChannel.Listening));
		}

		[Test]
		public void StartedPlaybackAllowsListeningEvidenceButTranscriptUsesReading()
		{
			AnswerEvaluation listening = ListeningEvaluator.Evaluate(" hello! ", new[] { "hello" }, true, false);
			AnswerEvaluation reading = ListeningEvaluator.Evaluate("hello", new[] { "hello" }, false, true);

			Assert.That(listening.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(listening.EvidenceKind, Is.EqualTo(EvidenceChannel.Listening));
			Assert.That(reading.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(reading.EvidenceKind, Is.EqualTo(EvidenceChannel.Reading));
		}

		[Test]
		public void IncorrectListeningAnswerRemainsIncorrect()
		{
			AnswerEvaluation evaluation = ListeningEvaluator.Evaluate("goodbye", new[] { "hello" }, true, false);

			Assert.That(evaluation.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
			Assert.That(evaluation.EvidenceKind, Is.EqualTo(EvidenceChannel.Listening));
		}
	}
}