using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class SentenceMistakeTests : LearningTestBase
	{
		[Test]
		public void FindsTheSingleReplacedWordAndKeepsItsPunctuation()
		{
			var mistake = SentenceMistake.For(Card("Does Friday works for you?", "Does Friday work for you"));

			Assert.That(mistake.Index, Is.EqualTo(2));
			Assert.That(mistake.Fix, Is.EqualTo("work"));
			Assert.That(mistake.IsFixedBy(2, " Work "), Is.True);
			Assert.That(mistake.IsFixedBy(1, "work"), Is.False);
			Assert.That(mistake.IsFixedBy(2, "works"), Is.False);
			Assert.That(mistake.Replace(4, "me"), Is.EqualTo("Does Friday works for me?"));
		}

		[Test]
		public void RejectsAddedRemovedOrSeveralChangedWords()
		{
			Assert.That(SentenceMistake.For(Card("I teacher.", "I am a teacher")), Is.Null);
			Assert.That(SentenceMistake.For(Card("He are from Spain.", "He is from Italy")), Is.Null);
			Assert.That(SentenceMistake.For(Card("Today is monday.", "Today is Monday")), Is.Null);
		}

		[Test]
		public void BothStepsMakeOneRecognitionAttemptAndTypedRecallFollowsSuccess()
		{
			var curriculum = TestCurriculum.Create();
			var unit = curriculum.units[0];
			var card = Prepare(unit.exercises[0]);
			var session = new LessonSession(curriculum, new MemoryRepository(), new Profile());
			session.Start(unit, _now);

			Assert.That(session.UsesMistake, Is.True);
			Assert.That(session.Submit("He is from Italy", _now), Is.False);
			Assert.That(session.SubmitMistake(session.Mistake.Index, " ", _now), Is.False);
			Assert.That(session.SubmitMistake(session.Mistake.Index, "is", _now), Is.True);
			Assert.That(session.Correct, Is.True);
			Assert.That(session.Evaluation.EvidenceKind, Is.EqualTo(EvidenceChannel.Choice));
			Assert.That(session.SubmitMistake(session.Mistake?.Index ?? 0, "is", _now), Is.False);

			var recognized = LearningPolicy.Record(new Profile(), unit.id, card, true, false, _now, false);
			Assert.That(CardFormatPolicy.UsesMistake(card, null,
				CardFormatPolicy.NeedsScaffolding(recognized.items.Single())), Is.False);
		}

		[Test]
		public void AWrongWordIsAnIncorrectAttempt()
		{
			var curriculum = TestCurriculum.Create();
			var unit = curriculum.units[0];
			Prepare(unit.exercises[0]);
			var session = new LessonSession(curriculum, new MemoryRepository(), new Profile());
			session.Start(unit, _now);

			Assert.That(session.SubmitMistake(0, "is", _now), Is.True);
			Assert.That(session.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
		}

		private static Exercise Prepare(Exercise card)
		{
			card.faulty = "He are from Italy.";
			card.answers = new[] { "He is from Italy" };
			card.options = new string[0];
			card.tokens = null;
			card.distractors = null;
			card.pairs = null;
			card.transcript = null;
			card.dialogue = null;
			return card;
		}

		private static Exercise Card(string faulty, string answer) =>
			new() { faulty = faulty, answers = new[] { answer } };
	}
}
