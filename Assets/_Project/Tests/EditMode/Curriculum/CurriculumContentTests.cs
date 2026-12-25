using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class CurriculumContentTests : LearningTestBase
	{
		[Test]
		public void EveryRuleCardHasItsFourAuthoredParts()
		{
			foreach (var unit in _curriculum.units)
			{
				Assert.That(unit.pattern, Is.Not.Empty, unit.id);
				Assert.That(unit.mistake, Is.Not.Empty, unit.id);
				Assert.That(unit.Explanation, Is.Not.Empty, unit.id);
				Assert.That(unit.Examples, Is.Not.Empty, unit.id);
				Assert.That(unit.Explanation + "\n\n" + unit.Examples, Is.EqualTo(unit.rule), unit.id);
			}
		}

		[Test]
		public void RuleWithoutExamplesIsOnlyAnExplanation()
		{
			var unit = new Unit { rule = "Пояснение" };

			Assert.That(unit.Explanation, Is.EqualTo("Пояснение"));
			Assert.That(unit.Examples, Is.Empty);
		}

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

		[Test]
		public void SolutionsLessonSeparatesUsefulIntentFromSuggestionFormsAndTransfersBetweenContexts()
		{
			var unit = _curriculum.units.Single(x => x.id == "b1.propose-solutions");
			Assert.That(unit.canDo, Has.Length.GreaterThanOrEqualTo(4));
			Assert.That(unit.LessonCount, Is.EqualTo(unit.canDo.Length));

			AssertAuthoredAnswers(
				unit.exercises.Single(x => x.id == "b1.propose-solutions.recognise-intent"),
				"Hold the review online so remote colleagues can join."
			);
			AssertAuthoredAnswers(
				unit.exercises.Single(x => x.id == "b1.propose-solutions.recognise-we-could"),
				"We could send a short agenda first."
			);
			AssertAuthoredAnswers(
				unit.exercises.Single(x => x.id == "b1.propose-solutions.build-what-if"),
				"What if we moved the review online?"
			);
			AssertAuthoredAnswers(
				unit.exercises.Single(x => x.id == "b1.propose-solutions.use-work"),
				"We could focus on the two open questions first.",
				"What if we focused on the two open questions first?"
			);
			AssertAuthoredAnswers(
				unit.exercises.Single(x => x.id == "b1.propose-solutions.use-everyday"),
				"We could visit the museum instead.",
				"What if we visited the museum instead?"
			);
		}

		[Test]
		public void ExperienceLessonContrastsGeneralExperienceWithDatedWorkAndMapsASeparateTransferContext()
		{
			var unit = _curriculum.units.Single(x => x.id == "b1.share-experience");
			AssertAuthoredAnswers(
				unit.exercises.Single(x => x.id == "b1.share-experience.recall-interview"),
				"I've worked with support teams on several projects.",
				"I've worked on several projects with support teams.",
				"I have worked with support teams on several projects.",
				"I have worked on several projects with support teams."
			);
			AssertAuthoredAnswers(
				unit.exercises.Single(x => x.id == "b1.share-experience.recall-dated-project"),
				"I worked on the online booking feature in 2024."
			);
			var transfer = unit.exercises.Single(x => x.id == "b1.share-experience.use-community-event");
			Assert.That(transfer.context, Does.Contain("местной группы"));
			AssertAuthoredAnswers(
				transfer,
				"I've worked with local volunteers on several events. I worked on the spring fair schedule last year.",
				"I've worked with volunteers on several community events. I worked on the schedule for last year's spring fair.",
				"I have worked with local volunteers on several events. I worked on the spring fair schedule last year.",
				"I have worked with volunteers on several community events. I worked on the schedule for last year's spring fair."
			);
		}

		[Test]
		public void MeetingSummaryLessonChecksNextStepAndPromiseAcrossIndependentContexts()
		{
			var unit = _curriculum.units.Single(x => x.id == "b1.meeting-summary");
			AssertAuthoredAnswers(
				unit.exercises.Single(x => x.id == "b1.meeting-summary.recall-work-summary"),
				"So, the next step is for me to send the revised onboarding draft by Thursday. I'll let you know when it's ready.",
				"I'll send the revised onboarding draft by Thursday, and I'll update you as soon as it's ready.",
				"So, the next step is for me to send the revised onboarding draft by Thursday. I will let you know when it's ready.",
				"I will send the revised onboarding draft by Thursday, and I'll update you as soon as it's ready.",
				"I'll send the revised onboarding draft by Thursday, and I will update you as soon as it's ready.",
				"I will send the revised onboarding draft by Thursday, and I will update you as soon as it's ready."
			);
			var communityEvent = unit.exercises.Single(x => x.id == "b1.meeting-summary.use-community-event");
			Assert.That(communityEvent.context, Does.Contain("местный обмен книгами"));
			AssertAuthoredAnswers(
				communityEvent,
				"So, the next step is to print the signs by Friday. I'll let you know when they're ready.",
				"I'll print the signs by Friday and update you as soon as they're ready.",
				"So, the next step is to print the signs by Friday. I will let you know when they're ready.",
				"So, the next step is to print the signs by Friday. I'll let you know when they are ready.",
				"So, the next step is to print the signs by Friday. I will let you know when they are ready.",
				"I will print the signs by Friday and update you as soon as they're ready.",
				"I'll print the signs by Friday and update you as soon as they are ready.",
				"I will print the signs by Friday and update you as soon as they are ready."
			);
			AssertAuthoredAnswers(
				unit.exercises.Single(x => x.id == "b1.meeting-summary.use-home-repair"),
				"The next step is to get a repair estimate today; I'll let you know the cost tomorrow.",
				"I'll ask for a repair estimate today and tell you the cost tomorrow.",
				"The next step is to get a repair estimate today; I will let you know the cost tomorrow.",
				"I will ask for a repair estimate today and tell you the cost tomorrow."
			);
		}

		[Test]
		public void PoliteDisagreementLessonAcceptsAuthoredParaphrasesAcrossWorkAndEverydayContexts()
		{
			var unit = _curriculum.units.Single(x => x.id == "b1.disagree-politely");
			AssertAuthoredAnswers(
				unit.exercises.Single(x => x.id == "b1.disagree-politely.recall-code-review"),
				"I see your point, but we need these tests to catch regressions.",
				"I understand why you want to remove them, but they help us catch regressions."
			);
			AssertAuthoredAnswers(
				unit.exercises.Single(x => x.id == "b1.disagree-politely.use-work-review"),
				"I see your point about the deadline, but we should keep the tests for the sign-in flow and remove only the duplicates.",
				"I understand the time concern, but removing those checks could let a sign-in bug through; we can trim the redundant tests instead."
			);
			var everyday = unit.exercises.Single(x => x.id == "b1.disagree-politely.use-everyday-choice");
			Assert.That(everyday.context, Does.Contain("сосед"));
			AssertAuthoredAnswers(
				everyday,
				"I see your point, but repairing the desk should cost less.",
				"I'm not sure we need a new desk; a small repair may be enough.",
				"I am not sure we need a new desk; a small repair may be enough."
			);
		}

		private static void AssertAuthoredAnswers(Exercise exercise, params string[] answers)
		{
			Assert.That(exercise.answers, Is.EquivalentTo(answers));
			foreach (string answer in answers)
			{
				Assert.That(
					AnswerEvaluator.Evaluate(answer, exercise.answers, EvidenceChannel.Writing).Outcome,
					Is.EqualTo(AnswerOutcome.Correct)
				);
			}
		}
	}
}