using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class CurriculumContentTests : LearningTestBase
	{
		[Test]
		public void EntireCurriculumHasValidChoicesAndExplanations()
		{
			_curriculum.Validate();
			Assert.That(_curriculum.units.Length, Is.GreaterThanOrEqualTo(72));
			Assert.That(_curriculum.Exercises.Count(), Is.GreaterThanOrEqualTo(344));
			Assert.That(
				_curriculum.Exercises.Count(x => !string.IsNullOrEmpty(x.vocabularyTerm)),
				Is.GreaterThanOrEqualTo(121)
			);
			Assert.That(_curriculum.Exercises.Count(x => x.HasTokens), Is.GreaterThanOrEqualTo(26));
			Assert.That(_curriculum.Exercises.Count(x => x.IsDialogue), Is.GreaterThanOrEqualTo(28));
			Assert.That(
				_curriculum.units.Select(x => x.level).Distinct(),
				Is.EquivalentTo(new[] { "A0", "A1", "A2", "B1", "B2", "C1" })
			);
			Assert.That(_curriculum.units.All(x => x.rule.Contains("\n\n")), Is.True);
		}

		[Test]
		public void B1CorrectionExerciseAcceptsAuthoredVariantsWithContextualFeedback()
		{
			var unit = _curriculum.units.Single(x => x.id == "b1.troubleshooting");
			var correction = unit.exercises.Single(x => x.id == "b1.troubleshooting.13");

			Assert.That(correction.prompt, Is.EqualTo("Исправьте английскую фразу целиком."));
			Assert.That(correction.context, Does.Contain("yesterday"));
			Assert.That(correction.answers, Is.EquivalentTo(new[]
			{
				"The technician checked the connection yesterday",
				"Yesterday, the technician checked the connection",
				"Yesterday the technician checked the connection"
			}));
			Assert.That(correction.hint, Does.Contain("завершён"));
			Assert.That(correction.explanation, Does.Contain("Без такого указания"));
			Assert.That(correction.explanation, Does.Contain("Present Perfect"));

			foreach (string answer in correction.answers)
			{
				Assert.That(
					AnswerEvaluator.Evaluate(answer, correction.answers, EvidenceChannel.Writing).Outcome,
					Is.EqualTo(AnswerOutcome.Correct)
				);
			}

			Assert.That(
				AnswerEvaluator.Evaluate(
					"The technician has checked the connection yesterday",
					correction.answers,
					EvidenceChannel.Writing
				).Outcome,
				Is.EqualTo(AnswerOutcome.Incorrect)
			);

			var currentResult = unit.exercises.Single(x => x.id == "b1.troubleshooting.03");
			Assert.That(currentResult.context, Does.Contain("the error message remains"));
			Assert.That(AnswerMatcher.Matches("restarted", currentResult.answers), Is.True);
		}

		[Test]
		public void B1RealTaskAllowsAuthoredModelsAndNeutralSelfCheckForFreeWording()
		{
			var unit = _curriculum.units.Single(x => x.id == "b1.troubleshooting");
			var task = unit.exercises.Single(x => x.id == "b1.troubleshooting.25");

			Assert.That(task.openResponse, Is.True);
			Assert.That(task.IsOpenResponse, Is.True);
			Assert.That(task.context, Does.Contain("Intent rubric"));
			Assert.That(task.context, Does.Contain("следующий диагностический шаг"));
			Assert.That(task.answers, Has.Length.EqualTo(2));
			Assert.That(task.explanation, Does.Contain("не оценивается автоматически по грамматике"));

			var curriculum = TestCurriculum.Create();
			var exercise = curriculum.units[0].exercises[0];
			exercise.openResponse = true;
			exercise.answers = task.answers;
			var session = new LessonSession(curriculum, new MemoryRepository(), new Profile());
			session.Start(curriculum.units[0], _now);

			Assert.That(
				session.Submit("The sync error is still there. I checked the connection. What should I try next?", _now),
				Is.True
			);
			Assert.That(session.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(session.Profile.items, Is.Empty);
			Assert.That(session.Profile.attempts, Is.Zero);

			foreach (string model in task.answers)
			{
				var modelSession = new LessonSession(curriculum, new MemoryRepository(), new Profile());
				modelSession.Start(curriculum.units[0], _now);
				Assert.That(modelSession.Submit(model, _now), Is.True);
				Assert.That(modelSession.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			}
		}
	}
}