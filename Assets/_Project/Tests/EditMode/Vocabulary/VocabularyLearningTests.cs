using System.Collections;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class VocabularyLearningTests : LearningTestBase
	{
		protected override bool SharesCurriculum => true;

		[Test]
		public void A1VocabularyTargetsOfferChoicesFirstAndTypingOnRepeat()
		{
			_curriculum.Validate();
			var lexical = _curriculum.units.Where(x => x.level == "A1").SelectMany(x => x.exercises)
				.Where(x => !string.IsNullOrEmpty(x.vocabularyTerm)).ToArray();
			Assert.That(lexical.Length, Is.GreaterThanOrEqualTo(300));
			Assert.That(lexical.All(x => x.options.Length >= 3), Is.True);
			var card = First.exercises.First(x => !string.IsNullOrEmpty(x.vocabularyTerm));
			var fresh = new LessonSession(_curriculum, new MemoryRepository(), new Profile());
			fresh.StartVocabulary(card.id, _now);
			Assert.That(fresh.UsesChoices, Is.True);
			var seen = LearningPolicy.Record(new Profile(), First.id, card, true, false, _now, false);
			var repeat = new LessonSession(_curriculum, new MemoryRepository(), seen);
			repeat.StartVocabulary(card.id, _now);
			Assert.That(repeat.UsesChoices, Is.False);
			Assert.That(seen.items[0].recalls, Is.Zero);
		}

		[Test]
		public void VocabularySessionKeepsTheMainUnitAndResumeCursor()
		{
			var target = _curriculum.units
				.SelectMany(unit => unit.exercises.Select(exercise => new { Unit = unit, Exercise = exercise }))
				.First(x => !string.IsNullOrEmpty(x.Exercise.vocabularyTerm) && x.Exercise.lesson > 0);
			var mainUnit = _curriculum.units.First(unit => unit != target.Unit);
			var profile = new Profile { lastUnit = mainUnit.id };
			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);

			session.Start(mainUnit, _now);
			Assert.That(session.Source, Is.EqualTo(SessionPlanner.TodaySource));
			session.StartVocabulary(target.Exercise.id, _now);

			Assert.That(session.Source, Is.EqualTo(SessionPlanner.VocabularySource));
			Assert.That(session.Unit, Is.SameAs(mainUnit));
			Assert.That(session.Profile.lastUnit, Is.EqualTo(mainUnit.id));
			Assert.Throws<System.InvalidOperationException>(() => session.Next(_now));
			Assert.That(session.Current, Is.SameAs(target.Exercise));
		}

		[Test]
		public void VocabularyAnswerDoesNotCompleteItsCourseLesson()
		{
			var target = _curriculum.units
				.SelectMany(unit => unit.exercises.Select(exercise => new { Unit = unit, Exercise = exercise }))
				.First(x => !string.IsNullOrEmpty(x.Exercise.vocabularyTerm) && x.Exercise.lesson > 0);
			var profile = new Profile();
			foreach (var exercise in target.Unit.exercises.Where(x =>
				x.lesson == target.Exercise.lesson && x.id != target.Exercise.id))
			{
				profile = LearningPolicy.Record(profile, target.Unit.id, exercise, true, false, _now, false, false, false);
			}

			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);
			session.Start(target.Unit, _now);
			session.StartVocabulary(target.Exercise.id, _now);
			Assert.That(session.Submit(target.Exercise.answers[0], _now), Is.True);

			Assert.That(session.LessonFinished, Is.False);
			Assert.That(session.CanDoConfirmed, Is.False);
		}

		[Test]
		public void A1ComprehensionQuestionsOfferChoicesBeforeTheClosingLessonOnly()
		{
			_curriculum.Validate();
			int choices = 0;
			foreach (var unit in _curriculum.units.Where(x => x.level == "A1"))
			{
				int closing = unit.exercises.Max(x => x.lesson);
				foreach (var card in unit.exercises.Where(x =>
					x.prompt.StartsWith("Прочитайте") && string.IsNullOrEmpty(x.vocabularyTerm) &&
					!x.HasTokens && !x.HasTranscript))
				{
					bool expected = !card.transfer && card.lesson < closing;
					Assert.That(card.options.Length > 0, Is.EqualTo(expected), card.id);
					if (expected)
					{
						choices++;
						Assert.That(card.context, Does.Not.Match("(Write|Напишите|Запишите|Выпишите)[^.]*\\.$"), card.id);
					}
				}
			}
			Assert.That(choices, Is.GreaterThanOrEqualTo(70));
			var reading = First.exercises.Single(x => x.id == "a1.introductions.04");
			Assert.That(reading.options, Has.Length.EqualTo(4));
			var seen = LearningPolicy.Record(new Profile(), First.id, reading, true, false, _now, false);
			Assert.That(seen.items[0].recalls, Is.Zero);
		}

		[Test]
		public void VocabularyMistakeReturnsInAnotherContextAfterTwoAnswers()
		{
			var unit = _curriculum.units.Single(x => x.id == "a1.public-transport-actions");
			var card = unit.exercises.Single(x => x.vocabularyTerm == "get off");
			var profile = LearningPolicy.Record(new Profile(), unit.id, card, false, false, _now);
			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);
			session.Start(unit, _now);
			Assert.That(session.Current, Is.Not.SameAs(card));

			foreach (var other in unit.exercises.Where(x => x != card).Take(LearningPolicy.MistakeSpacing))
				profile = LearningPolicy.Record(profile, unit.id, other, true, false, _now);
			var restarted = new LessonSession(_curriculum, new MemoryRepository(), profile);
			restarted.Start(unit, _now);
			Assert.That(restarted.Current, Is.SameAs(card));
			Assert.That(restarted.AlternateContext.context, Does.Contain("tram"));
		}

		[UnityTest]
		public IEnumerator VocabularyPracticeDoesNotReplaceMainResumeUnitOrAutoAdvance()
		{
			var unit = First;
			var vocabulary = unit.exercises.First(x => !string.IsNullOrEmpty(x.vocabularyTerm));
			var profile = new Profile();
			foreach (var exercise in unit.exercises)
				profile = LearningPolicy.Record(profile, unit.id, exercise, true, false, _now);

			profile.lastUnit = Second.id;
			var repository = new MemoryRepository();
			var session = new LessonSession(_curriculum, repository, profile);
			session.Start(Second, _now);
			session.StartVocabulary(vocabulary.id, _now);
			Assert.That(session.Submit(vocabulary.answers[0], _now), Is.True);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			Assert.Throws<System.InvalidOperationException>(() => session.Next(_now));
			Assert.That(session.Unit, Is.SameAs(Second));
			Assert.That(session.Current, Is.SameAs(vocabulary));
			Assert.That(session.Profile.lastUnit, Is.EqualTo(Second.id));
		}
	}
}