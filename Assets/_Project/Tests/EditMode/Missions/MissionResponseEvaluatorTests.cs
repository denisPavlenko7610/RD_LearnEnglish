using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class MissionResponseEvaluatorTests
	{
		[Test]
		public void AuthoredAlternativeUsesOnlyCaseWhitespaceAndTerminalPunctuationNormalization()
		{
			var result = MissionResponseEvaluator.Evaluate(CreateNode(), "  COULD WE MOVE it to the afternoon!  ");

			Assert.That(result.IntentId, Is.EqualTo("intent:reschedule"));
			Assert.That(result.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(result.Evaluation.MatchedAlternative, Is.EqualTo("Could we move it to the afternoon?"));
		}

		[Test]
		public void UnknownParaphraseNeedsSelfCheckAndDoesNotSelectAnIntent()
		{
			var result = MissionResponseEvaluator.Evaluate(CreateNode(), "Could you change my visit to later?");

			Assert.That(result.IntentId, Is.Empty);
			Assert.That(result.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(result.Evaluation.MatchedAlternative, Is.Empty);
		}

		[Test]
		public void MisspellingIsNotAcceptedAsAnAuthoredMissionResponse()
		{
			var result = MissionResponseEvaluator.Evaluate(CreateNode(), "Could we move the appointmnt to the afternoon?");

			Assert.That(result.IntentId, Is.Empty);
			Assert.That(result.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
		}

		private static MissionNode CreateNode() => new()
		{
			id = "appointment-request",
			transitions = new[]
			{
				new MissionTransition
				{
					intentId = "intent:reschedule",
					nextNodeId = "appointment-confirm",
					responseAlternatives = new[]
					{
						"Could we move it to the afternoon?",
						"Could we move the appointment to the afternoon?"
					}
				}
			}
		};
	}
}