using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class ConversationOrderTests : LearningTestBase
	{
		private const string Dialogue = "Ann: Is it open?\n\nBen: Yes, until six.\n\nAnn: Great, thanks.";

		[Test]
		public void ReadsThreeToFiveDifferentLines()
		{
			var order = ConversationOrder.For(Card(Dialogue));

			Assert.That(order.Lines, Has.Length.EqualTo(3));
			Assert.That(order.IsCorrect(new[] { 0, 1, 2 }), Is.True);
			Assert.That(order.IsCorrect(new[] { 1, 0, 2 }), Is.False);
			Assert.That(order.IsComplete(new[] { 2, 1, 0 }), Is.True);
			Assert.That(order.IsComplete(new[] { 0, 0, 1 }), Is.False);
			Assert.That(order.IsComplete(new[] { 0, 1 }), Is.False);
			Assert.That(ConversationOrder.For(Card("Ann: Hi.\n\nBen: Hi.")), Is.Null);
			Assert.That(ConversationOrder.For(Card("Ann: Hi.\n\nAnn: Hi.\n\nBen: Bye.")), Is.Null);
		}

		[Test]
		public void TheWholeOrderIsOneRecognitionAttemptAndTheQuestionReturnsAfterSuccess()
		{
			var curriculum = TestCurriculum.Create();
			var unit = curriculum.units[0];
			var card = Prepare(unit.exercises[0]);
			var session = new LessonSession(curriculum, new MemoryRepository(), new Profile());
			session.Start(unit, _now);

			Assert.That(session.UsesOrder, Is.True);
			Assert.That(session.UsesChoices, Is.False);
			Assert.That(session.UsesTiles, Is.False);
			Assert.That(session.Submit(card.answers[0], _now), Is.False);
			Assert.That(session.SubmitOrder(new[] { 0, 1 }, _now), Is.False);
			Assert.That(session.SubmitOrder(new[] { 0, 1, 2 }, _now), Is.True);
			Assert.That(session.Correct, Is.True);
			Assert.That(session.Evaluation.EvidenceKind, Is.EqualTo(EvidenceChannel.Choice));

			var recognized = LearningPolicy.Record(new Profile(), unit.id, card, true, false, _now, false);
			Assert.That(CardFormatPolicy.UsesOrder(card, null,
				CardFormatPolicy.NeedsScaffolding(recognized.items.Single())), Is.False);
			Assert.That(CardFormatPolicy.UsesOrder(card, ExerciseMode.Recognition, true), Is.False);
		}

		[Test]
		public void AWrongOrderIsAnIncorrectAttempt()
		{
			var curriculum = TestCurriculum.Create();
			var unit = curriculum.units[0];
			Prepare(unit.exercises[0]);
			var session = new LessonSession(curriculum, new MemoryRepository(), new Profile());
			session.Start(unit, _now);

			Assert.That(session.SubmitOrder(new[] { 2, 1, 0 }, _now), Is.True);
			Assert.That(session.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
		}

		private static Exercise Prepare(Exercise card)
		{
			card.dialogue = Dialogue;
			card.arrange = true;
			card.tokens = null;
			card.distractors = null;
			card.pairs = null;
			card.transcript = null;
			card.faulty = null;
			card.openResponse = false;
			return card;
		}

		private static Exercise Card(string dialogue) => new() { dialogue = dialogue, arrange = true };
	}
}
