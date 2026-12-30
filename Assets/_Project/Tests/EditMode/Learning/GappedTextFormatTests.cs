using System;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class GappedTextFormatTests : LearningTestBase
	{
		private const string Text = "Please take notes today. We meet by the gate. Bring something warm to wear.";
		private static readonly string[] Words = { "notes", "meet", "wear" };

		[Test]
		public void SplitsTheTextAroundItsWordsAndSharesOneBank()
		{
			var text = GappedText.For(GapCard(Words, "look"));

			Assert.That(text.Bank, Is.EqualTo(new[] { "notes", "meet", "wear", "look" }));
			Assert.That(text.Compose(part => part, index => text.Words[index]), Is.EqualTo(Text));
			Assert.That(text.IsCorrect(Words), Is.True);
			Assert.That(text.IsComplete(new[] { "look", "meet", "wear" }), Is.True);
			Assert.That(text.IsCorrect(new[] { "look", "meet", "wear" }), Is.False);
			Assert.That(text.IsComplete(new[] { "notes", null, "wear" }), Is.False);
			Assert.That(text.IsComplete(new[] { "notes", "notes", "wear" }), Is.False);
			Assert.That(text.IsComplete(new[] { "notes", "other", "wear" }), Is.False);
		}

		[TestCase("notes", "meet")]
		[TestCase("meet", "notes", "wear")]
		[TestCase("notes", "missing", "wear")]
		[TestCase("notes", "bring", "wear")]
		[TestCase("notes", "take notes", "wear")]
		public void RejectsWordsThatDoNotNameThreeToFiveGapsInTextOrder(params string[] words)
		{
			Assert.That(GappedText.For(GapCard(words)), Is.Null);
		}

		[Test]
		public void RejectsARepeatedWordAndARepeatedBankWord()
		{
			var repeated = GapCard(Words);
			repeated.transcript += " Take your notes home.";

			Assert.That(GappedText.For(repeated), Is.Null);
			Assert.That(GappedText.For(GapCard(Words, "meet")), Is.Null);
			Assert.That(GappedText.For(GapCard(Words, "look", "talk", "make")), Is.Null);
		}

		[Test]
		public void TheWholeTextIsOneRecognitionAttemptAndTheQuestionReturnsAfterSuccess()
		{
			var curriculum = TestCurriculum.Create();
			var unit = curriculum.units[0];
			var card = Prepare(unit.exercises[0]);
			var session = new LessonSession(curriculum, new MemoryRepository(), new Profile());
			session.Start(unit, _now);

			Assert.That(session.UsesGaps, Is.True);
			Assert.That(session.UsesTiles, Is.False);
			Assert.That(session.Submit(card.answers[0], _now), Is.False);
			Assert.That(session.SubmitGaps(new[] { "notes", null, "wear" }, _now), Is.False);
			Assert.That(session.SubmitGaps(Words, _now), Is.True);
			Assert.That(session.Correct, Is.True);
			Assert.That(session.Evaluation.EvidenceKind, Is.EqualTo(EvidenceChannel.Choice));

			var recognized = LearningPolicy.Record(new Profile(), unit.id, card, true, false, _now, false);
			Assert.That(CardFormatPolicy.UsesGaps(card, null,
				CardFormatPolicy.NeedsScaffolding(recognized.items.Single())), Is.False);
			Assert.That(CardFormatPolicy.UsesGaps(card, ExerciseMode.Reading, true), Is.False);
		}

		[Test]
		public void OneWrongWordIsAnIncorrectAttemptAndAHintMakesItAssisted()
		{
			var curriculum = TestCurriculum.Create();
			var unit = curriculum.units[0];
			Prepare(unit.exercises[0]);
			var session = new LessonSession(curriculum, new MemoryRepository(), new Profile());
			session.Start(unit, _now);
			session.UseHint();

			Assert.That(session.SubmitGaps(new[] { "look", "meet", "wear" }, _now), Is.True);
			Assert.That(session.Correct, Is.False);
			Assert.That(session.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
			Assert.That(session.Assisted, Is.True);
		}

		[Test]
		public void MixingFormatsIsInvalid()
		{
			var curriculum = TestCurriculum.Create();
			var card = Prepare(curriculum.units[0].exercises[0]);
			Assert.DoesNotThrow(curriculum.Validate);

			card.dialogue = "Ann: Hello.";
			Assert.Throws<ArgumentException>(curriculum.Validate);
		}

		private static Exercise Prepare(Exercise card)
		{
			card.transcript = Text;
			card.gaps = Words;
			card.gapDistractors = new[] { "look" };
			return card;
		}

		private static Exercise GapCard(string[] words, params string[] distractors) => new()
		{
			transcript = Text,
			gaps = words,
			gapDistractors = distractors
		};
	}
}
