using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class CurriculumValidationTests : LearningTestBase
	{
		[Test]
		public void EveryVocabularyExerciseHasAUniqueSenseIdAndNoOtherExerciseDoes()
		{
			var lexical = _curriculum.Exercises.Where(x => !string.IsNullOrEmpty(x.vocabularyTerm)).ToArray();
			Assert.That(lexical.All(x => !string.IsNullOrWhiteSpace(x.senseId)), Is.True);
			Assert.That(lexical.Select(x => x.senseId).Distinct().Count(), Is.EqualTo(lexical.Length));
			Assert.That(
				_curriculum.Exercises.Except(lexical).All(x => string.IsNullOrEmpty(x.senseId)),
				Is.True
			);
		}

		[Test]
		public void SenseIdCannotBeSharedBetweenExercises()
		{
			var lexical = _curriculum.Exercises.Where(x => !string.IsNullOrEmpty(x.vocabularyTerm)).Take(2).ToArray();
			lexical[1].senseId = lexical[0].senseId;
			Assert.Throws<System.ArgumentException>(() => _curriculum.Validate());
		}

		[Test]
		public void SenseIdOnAnExerciseWithoutVocabularyIsRejected()
		{
			Card.senseId = "words.orphan";
			Assert.Throws<System.ArgumentException>(() => _curriculum.Validate());
		}

		[Test]
		public void EveryUnitHasAKnownThemeAndContiguousLessonsWithStages()
		{
			_curriculum.Validate();
			foreach (var unit in _curriculum.units)
			{
				Assert.That(Themes.IsKnown(unit.theme), Is.True, unit.id);
				var lessons = unit.exercises.Select(x => x.lesson).ToArray();
				Assert.That(lessons, Is.Ordered, unit.id);
				Assert.That(lessons.Distinct(), Is.EqualTo(Enumerable.Range(1, lessons.Max())), unit.id);
				Assert.That(unit.exercises.All(x => LessonStage.IsKnown(x.stage)), Is.True, unit.id);
			}
		}

		[Test]
		public void CanDoStatementsMatchTheLessonsAndAWrongCountIsRejected()
		{
			_curriculum.Validate();
			var start = _curriculum.units.Where(x => x.level == "A0").ToArray();
			Assert.That(start.All(x => x.canDo != null && x.canDo.Length == x.LessonCount), Is.True);
			start[0].canDo = new[] { "one" };
			Assert.Throws<System.ArgumentException>(() => _curriculum.Validate());
		}

		[Test]
		public void UnknownThemeIsRejected()
		{
			First.theme = "sports";
			Assert.Throws<System.ArgumentException>(() => _curriculum.Validate());
		}

		[Test]
		public void LessonNumberWithoutAKnownStageIsRejected()
		{
			Card.stage = null;
			Assert.Throws<System.ArgumentException>(() => _curriculum.Validate());
			Card.stage = "quiz";
			Assert.Throws<System.ArgumentException>(() => _curriculum.Validate());
		}

		[Test]
		public void UnitStatusMustBeKnownAndEveryUnitStartsWithAStatus()
		{
			Assert.That(_curriculum.units.All(x => UnitStatus.IsKnown(x.status)), Is.True);
			First.status = "approved";
			Assert.Throws<System.ArgumentException>(() => _curriculum.Validate());
		}

		[Test]
		public void BlankDescriptorIsRejected()
		{
			First.descriptors = new[] { " " };
			Assert.Throws<System.ArgumentException>(() => _curriculum.Validate());
		}
	}
}