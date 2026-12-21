using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using RD.Save;
using UnityEngine;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class LearningTests
	{
		private Curriculum _curriculum;
		private DateTime _now;
		private Unit First => _curriculum.units.Single(x => x.id == "a1.introductions");
		private Unit Second => _curriculum.units[Array.IndexOf(_curriculum.units, First) + 1];
		private Exercise Card => First.exercises[0];

		private SessionCheckpoint CreateValidCheckpoint(Profile profile)
		{
			var plan = SessionPlanner.Build(
				new SessionRequest
				{
					source = SessionPlanner.TodaySource,
					budget = 5,
					seed = profile.attempts,
					resumeUnitId = First.id,
					maxRepairs = 0
				},
				_curriculum,
				profile,
				_now
			);
			var step = plan.steps[0];
			const string attemptId = "checkpoint-attempt";
			return new SessionCheckpoint
			{
				plan = plan,
				cursor = 1,
				outcomes = new[]
				{
					new SessionStepOutcome
					{
						stepIndex = 0,
						exerciseId = step.exerciseId,
						attemptId = attemptId,
						isMainPractice = true
					}
				},
				activeSeconds = 12.5d,
				contentVersion = plan.contentVersion,
				attemptId = attemptId
			};
		}

		[SetUp]
		public void SetUp()
		{
			_curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			foreach (var unit in _curriculum.units)
				unit.status = UnitStatus.Validated;

			_now = TestClock.UtcNow;
		}

		[Test]
		public void MissionOnlyCheckpointMustBeResumedThroughMissionSession()
		{
			var plan = new SessionPlan
			{
				id = "plan.mission-only",
				source = SessionPlanner.TodaySource,
				budget = 5,
				steps = Array.Empty<SessionStep>(),
				contentVersion = SessionPlanner.ContentVersion,
				mission = new MissionSessionPlan
				{
					contentVersion = MissionSessionPlan.CurrentContentVersion,
					missionId = "mission.reschedule",
					missionContextId = "clinic-call",
					estimatedSeconds = 120,
					transfer = new MissionTransferPlan
					{
						skillId = "chunk:reschedule",
						variantId = "variant.reschedule.transfer",
						contextId = "dentist-call",
						estimatedSeconds = 30
					}
				}
			};
			var checkpoint = new SessionCheckpoint
			{
				plan = plan,
				cursor = 0,
				outcomes = Array.Empty<SessionStepOutcome>(),
				activeSeconds = 0d,
				contentVersion = plan.contentVersion,
				attemptId = "mission-entry-attempt"
			};
			var session = new LessonSession(_curriculum, new MemoryRepository(), new Profile());

			Assert.Throws<ArgumentException>(() => session.RestorePlan(checkpoint, _now));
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
		public void V1AEverydayUnitsAreReviewedAndUseExactAuthoredModels()
		{
			var authoredCurriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var unitIds = new[]
			{
				"a2.shop-for-items",
				"a2.ask-directions",
				"a2.phone-calls",
				"b1.meet-new-people",
				"b1.return-refund",
				"b1.household-repair"
			};
			var units = authoredCurriculum.units.Where(unit => unitIds.Contains(unit.id)).ToArray();

			Assert.That(units.Select(unit => unit.id), Is.EquivalentTo(unitIds));
			foreach (var unit in units)
			{
				Assert.That(unit.status, Is.EqualTo(UnitStatus.Reviewed));
				Assert.That(unit.exercises, Has.Length.EqualTo(8));
				Assert.That(unit.canDo, Has.Length.EqualTo(1));
			}

			foreach (string exerciseId in unitIds.Select(id => id + ".06"))
			{
				var exercise = units.SelectMany(unit => unit.exercises).Single(card => card.id == exerciseId);
				foreach (string answer in exercise.answers)
				{
					Assert.That(
						AnswerEvaluator.EvaluateTypedRecall(answer, exercise.answers, EvidenceChannel.Writing).Outcome,
						Is.EqualTo(AnswerOutcome.Correct),
						exerciseId
					);
				}
			}
		}

		[Test]
		public void V1BWorkUnitsCoverFourPracticeDirectionsAndCompleteTheTwentyFourUnitRoute()
		{
			var authoredCurriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var routeUnitIds = new[]
			{
				"a2.ask-to-repeat",
				"a2.agree-on-time",
				"a2.reschedule-meeting",
				"a2.tell-what-happened",
				"a2.explain-problem",
				"b1.learning-progress",
				"b1.clarify-requirements",
				"b1.propose-solutions",
				"b1.explain-reasons",
				"b1.share-experience",
				"b1.disagree-politely",
				"b1.meeting-summary",
				"a2.shop-for-items",
				"a2.ask-directions",
				"a2.phone-calls",
				"b1.meet-new-people",
				"b1.return-refund",
				"b1.household-repair",
				"b1.cv-profile",
				"b1.work-experience",
				"b1.work-requirements",
				"b1.negotiate-deadline",
				"b2.bug-report",
				"b2.architecture-options"
			};
			var routeUnits = routeUnitIds
				.Select(id => authoredCurriculum.units.Single(unit => unit.id == id))
				.ToArray();

			Assert.That(routeUnits, Has.Length.EqualTo(24));
			Assert.That(routeUnits.Any(unit => unit.theme != "work" && unit.theme != "tech"), Is.True);
			Assert.That(routeUnits.Any(unit => unit.theme == "work"), Is.True);

			var workUnitIds = new[]
			{
				"b1.cv-profile",
				"b1.work-experience",
				"b1.work-requirements",
				"b1.negotiate-deadline",
				"b2.bug-report",
				"b2.architecture-options"
			};
			var workUnits = authoredCurriculum.units.Where(unit => workUnitIds.Contains(unit.id)).ToArray();
			Assert.That(workUnits.Select(unit => unit.id), Is.EquivalentTo(workUnitIds));

			foreach (var unit in workUnits)
			{
				Assert.That(unit.status, Is.EqualTo(UnitStatus.Reviewed), unit.id);
				Assert.That(unit.exercises, Has.Length.EqualTo(8), unit.id);
				Assert.That(unit.canDo, Has.Length.EqualTo(1), unit.id);
				Assert.That(unit.exercises.Any(exercise => exercise.prompt.StartsWith("Прочитайте", StringComparison.Ordinal)), Is.True, unit.id);
				Assert.That(unit.exercises.Any(exercise => exercise.HasTranscript), Is.True, unit.id);
				Assert.That(unit.exercises.Any(exercise => exercise.IsDialogue), Is.True, unit.id);

				var writtenTask = unit.exercises.Single(exercise => exercise.openResponse);
				foreach (string answer in writtenTask.answers)
				{
					Assert.That(
						AnswerEvaluator.EvaluateOpenResponse(answer, writtenTask.answers, EvidenceChannel.Writing).Outcome,
						Is.EqualTo(AnswerOutcome.Correct),
						writtenTask.id
					);
				}
				Assert.That(
					AnswerEvaluator.EvaluateOpenResponse(
						"I prefer the other option for my own reasons.",
						writtenTask.answers,
						EvidenceChannel.Writing
					).Outcome,
					Is.EqualTo(AnswerOutcome.NeedsSelfCheck),
					unit.id
				);
			}
		}

		[Test]
		public void V1CCommunicationUnitsCompleteTheThirtyUnitRouteWithoutVocabularyExpansion()
		{
			var authoredCurriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var routeUnitIds = new[]
			{
				"a2.ask-to-repeat",
				"a2.agree-on-time",
				"a2.reschedule-meeting",
				"a2.tell-what-happened",
				"a2.explain-problem",
				"b1.learning-progress",
				"b1.clarify-requirements",
				"b1.propose-solutions",
				"b1.explain-reasons",
				"b1.share-experience",
				"b1.disagree-politely",
				"b1.meeting-summary",
				"a2.shop-for-items",
				"a2.ask-directions",
				"a2.phone-calls",
				"b1.meet-new-people",
				"b1.return-refund",
				"b1.household-repair",
				"b1.cv-profile",
				"b1.work-experience",
				"b1.work-requirements",
				"b1.negotiate-deadline",
				"b2.bug-report",
				"b2.architecture-options",
				"b1.share-opinion",
				"b1.support-a-point",
				"b1.express-concerns",
				"b2.negotiate-compromise",
				"b2.write-clear-email",
				"b2.summarize-discussion"
			};
			var routeUnits = routeUnitIds
				.Select(id => authoredCurriculum.units.Single(unit => unit.id == id))
				.ToArray();

			Assert.That(routeUnits, Has.Length.EqualTo(30));
			Assert.That(routeUnits.Any(unit => unit.theme == "ideas"), Is.True);
			Assert.That(routeUnits.Any(unit => unit.theme == "work"), Is.True);

			var communicationUnitIds = new[]
			{
				"b1.share-opinion",
				"b1.support-a-point",
				"b1.express-concerns",
				"b2.negotiate-compromise",
				"b2.write-clear-email",
				"b2.summarize-discussion"
			};
			var communicationUnits = authoredCurriculum.units
				.Where(unit => communicationUnitIds.Contains(unit.id))
				.ToArray();
			Assert.That(communicationUnits.Select(unit => unit.id), Is.EquivalentTo(communicationUnitIds));

			foreach (var unit in communicationUnits)
			{
				Assert.That(unit.status, Is.EqualTo(UnitStatus.Reviewed), unit.id);
				int expectedExerciseCount = unit.id == "b2.write-clear-email" ? 10 : 8;
				Assert.That(unit.exercises, Has.Length.EqualTo(expectedExerciseCount), unit.id);
				Assert.That(unit.canDo, Has.Length.EqualTo(1), unit.id);
				Assert.That(unit.exercises.Any(exercise => !string.IsNullOrEmpty(exercise.vocabularyTerm)), Is.False, unit.id);
				Assert.That(unit.exercises.Any(exercise => exercise.HasTranscript), Is.False, unit.id);
				int expectedOpenResponseCount = unit.id == "b2.write-clear-email" ? 4 : 1;
				Assert.That(unit.exercises.Count(exercise => exercise.openResponse), Is.EqualTo(expectedOpenResponseCount), unit.id);

				foreach (var writtenTask in unit.exercises.Where(exercise => exercise.openResponse))
				{
					foreach (string answer in writtenTask.answers)
					{
						Assert.That(
							AnswerEvaluator.EvaluateOpenResponse(answer, writtenTask.answers, EvidenceChannel.Writing).Outcome,
							Is.EqualTo(AnswerOutcome.Correct),
							writtenTask.id
						);
					}
				}
			}
		}

		[Test]
		public void V1DAppliedB2UnitsCompleteTheThirtySixUnitRouteWithoutVocabularyExpansion()
		{
			var authoredCurriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var routeUnitIds = new[]
			{
				"a2.ask-to-repeat",
				"a2.agree-on-time",
				"a2.reschedule-meeting",
				"a2.tell-what-happened",
				"a2.explain-problem",
				"b1.learning-progress",
				"b1.clarify-requirements",
				"b1.propose-solutions",
				"b1.explain-reasons",
				"b1.share-experience",
				"b1.disagree-politely",
				"b1.meeting-summary",
				"a2.shop-for-items",
				"a2.ask-directions",
				"a2.phone-calls",
				"b1.meet-new-people",
				"b1.return-refund",
				"b1.household-repair",
				"b1.cv-profile",
				"b1.work-experience",
				"b1.work-requirements",
				"b1.negotiate-deadline",
				"b2.bug-report",
				"b2.architecture-options",
				"b1.share-opinion",
				"b1.support-a-point",
				"b1.express-concerns",
				"b2.negotiate-compromise",
				"b2.write-clear-email",
				"b2.summarize-discussion",
				"b2.weigh-trade-offs",
				"b2.code-review-feedback",
				"b2.write-procedure",
				"b2.follow-complex-instructions",
				"b2.meeting-follow-up",
				"b2.disagree-with-evidence"
			};
			var routeUnits = routeUnitIds
				.Select(id => authoredCurriculum.units.Single(unit => unit.id == id))
				.ToArray();

			Assert.That(routeUnits, Has.Length.EqualTo(36));
			Assert.That(routeUnits.Any(unit => unit.theme == "ideas"), Is.True);
			Assert.That(routeUnits.Any(unit => unit.theme == "work"), Is.True);

			var appliedB2UnitIds = new[]
			{
				"b2.weigh-trade-offs",
				"b2.code-review-feedback",
				"b2.write-procedure",
				"b2.follow-complex-instructions",
				"b2.meeting-follow-up",
				"b2.disagree-with-evidence"
			};
			var appliedB2Units = authoredCurriculum.units
				.Where(unit => appliedB2UnitIds.Contains(unit.id))
				.ToArray();
			Assert.That(appliedB2Units.Select(unit => unit.id), Is.EquivalentTo(appliedB2UnitIds));

			foreach (var unit in appliedB2Units)
			{
				Assert.That(unit.status, Is.EqualTo(UnitStatus.Reviewed), unit.id);
				Assert.That(unit.level, Is.EqualTo("B2"), unit.id);
				bool hasExtendedCoverage = unit.id == "b2.weigh-trade-offs";
				Assert.That(unit.exercises, Has.Length.EqualTo(hasExtendedCoverage ? 12 : 8), unit.id);
				Assert.That(unit.canDo, Has.Length.EqualTo(hasExtendedCoverage ? 2 : 1), unit.id);
				Assert.That(unit.exercises.Any(exercise => !string.IsNullOrEmpty(exercise.vocabularyTerm)), Is.False, unit.id);
				var writtenTasks = unit.exercises.Where(exercise => exercise.openResponse).ToArray();
				Assert.That(writtenTasks, Has.Length.EqualTo(hasExtendedCoverage ? 3 : 1), unit.id);

				foreach (var writtenTask in writtenTasks)
				foreach (string answer in writtenTask.answers)
				{
					Assert.That(
						AnswerEvaluator.EvaluateTypedRecall(answer, writtenTask.answers, EvidenceChannel.Writing).Outcome,
						Is.EqualTo(AnswerOutcome.Correct),
						writtenTask.id
					);
				}
			}
		}

		[Test]
		public void AskToRepeatLessonHasTypedRecallInAddressAndColleagueContexts()
		{
			var unit = _curriculum.units.Single(x => x.id == "a2.ask-to-repeat");
			var exercises = unit.exercises.Where(x => x.lesson == 1).ToArray();
			var recallContexts = exercises.Where(x => x.stage == "recall").Select(x => x.context).ToArray();

			Assert.That(exercises.Length, Is.InRange(4, 10));
			Assert.That(unit.modelPhrase, Is.EqualTo("Could you say that again, please?"));
			Assert.That(recallContexts.Any(context => context.Contains("адрес")), Is.True);
			Assert.That(recallContexts.Any(context => context.Contains("коллег")), Is.True);
			Assert.That(exercises.SelectMany(x => x.answers), Does.Contain("Could you say that again, please?"));
			Assert.That(exercises.SelectMany(x => x.answers), Does.Contain("Could you speak a bit more slowly, please?"));
		}

		[Test]
		public void AgreeOnTimeLessonPracticesAvailabilityAndConfirmationAcrossContexts()
		{
			var unit = _curriculum.units.Single(x => x.id == "a2.agree-on-time");
			var exercises = unit.exercises.Where(x => x.lesson == 1).ToArray();
			var recallContexts = exercises.Where(x => x.stage == "recall").Select(x => x.context).ToArray();

			Assert.That(exercises.Length, Is.InRange(4, 10));
			Assert.That(unit.modelPhrase, Is.EqualTo("Are you free on Friday afternoon?"));
			Assert.That(unit.rule, Does.Contain("Does 3 p.m. work for you?"));
			Assert.That(recallContexts.Any(context => context.Contains("встрет")), Is.True);
			Assert.That(recallContexts.Any(context => context.Contains("гости")), Is.True);
			Assert.That(exercises.SelectMany(x => x.answers), Does.Contain("Are you free on Friday evening?"));
			Assert.That(exercises.SelectMany(x => x.answers), Does.Contain("Does Sunday afternoon work for you?"));
			Assert.That(exercises.SelectMany(x => x.answers), Does.Contain("Yes, that works for me."));
		}

		[Test]
		public void RescheduleLessonPracticesRequestsAndConfirmationInMeetingAndBookingContexts()
		{
			var unit = _curriculum.units.Single(x => x.id == "a2.reschedule-meeting");
			var exercises = unit.exercises.Where(x => x.lesson == 1).ToArray();
			var recallContexts = exercises.Where(x => x.stage == "recall").Select(x => x.context).ToArray();

			Assert.That(unit.status, Is.EqualTo("validated"));
			Assert.That(exercises.Length, Is.EqualTo(8));
			Assert.That(unit.modelPhrase, Is.EqualTo("Could we move our meeting to Thursday afternoon?"));
			Assert.That(unit.rule, Does.Contain("Can we reschedule for this afternoon?"));
			Assert.That(recallContexts.Any(context => context.Contains("звон")), Is.True);
			Assert.That(recallContexts.Any(context => context.Contains("клиник")), Is.True);
			Assert.That(exercises.SelectMany(x => x.answers), Does.Contain("Can I reschedule my appointment for Friday morning?"));
			Assert.That(exercises.SelectMany(x => x.answers), Does.Contain("Friday morning works for me."));
		}

		[Test]
		public void PastEventsLessonPracticesYesterdayAgoAndTransfersRecallToTravel()
		{
			var unit = _curriculum.units.Single(x => x.id == "a2.tell-what-happened");
			var exercises = unit.exercises.Where(x => x.lesson == 1).ToArray();
			var recallContexts = exercises.Where(x => x.stage == "recall").Select(x => x.context).ToArray();
			var authoredUnit = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			).units.Single(x => x.id == unit.id);

			Assert.That(authoredUnit.status, Is.EqualTo("validated"));
			Assert.That(authoredUnit.canDo, Has.Length.EqualTo(1));
			Assert.That(exercises.Length, Is.EqualTo(8));
			Assert.That(unit.modelPhrase, Is.EqualTo("I reported the bug yesterday."));
			Assert.That(unit.rule, Does.Contain("yesterday"));
			Assert.That(unit.rule, Does.Contain("ago"));
			Assert.That(exercises.SelectMany(x => x.answers), Does.Contain("The parcel arrived two days ago."));
			Assert.That(exercises.SelectMany(x => x.answers), Does.Contain("I didn't receive the parcel yesterday."));
			Assert.That(recallContexts.Any(context => context.Contains("платформе") && context.Contains("час назад")), Is.True);
		}

		[Test]
		public void ProblemLessonSeparatesSingularAndPluralNegativesAndTransfersRecallToAnAppliance()
		{
			var unit = _curriculum.units.Single(x => x.id == "a2.explain-problem");
			var exercises = unit.exercises.Where(x => x.lesson == 1).ToArray();
			var recallContexts = exercises.Where(x => x.stage == "recall").Select(x => x.context).ToArray();
			var authoredUnit = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			).units.Single(x => x.id == unit.id);
			var answers = exercises.SelectMany(x => x.answers).ToArray();

			Assert.That(authoredUnit.status, Is.EqualTo("validated"));
			Assert.That(authoredUnit.canDo, Has.Length.EqualTo(1));
			Assert.That(exercises.Length, Is.EqualTo(8));
			Assert.That(unit.modelPhrase, Is.EqualTo("The problem is that the app doesn't open when I tap the icon."));
			Assert.That(unit.rule, Does.Contain("doesn't"));
			Assert.That(unit.rule, Does.Contain("don't"));
			Assert.That(answers, Does.Contain("The problem is that the sign-in page doesn't load when I enter my password."));
			Assert.That(answers, Does.Contain("The sign-in page doesn't load when I enter my password."));
			Assert.That(answers, Does.Contain("The buttons don't respond after I sign in."));
			Assert.That(answers, Does.Not.Contain("The app doesn't opens when I tap the icon."));
			Assert.That(answers, Does.Not.Contain("The buttons doesn't respond after I sign in."));
			Assert.That(recallContexts.Any(context => context.ToLowerInvariant().Contains("coffee machine")), Is.True);
		}

		[Test]
		public void RequirementsLessonClarifiesTicketsAndReviewsTheQuestionInAnOrderContext()
		{
			var unit = _curriculum.units.Single(x => x.id == "b1.clarify-requirements");
			var exercises = unit.exercises.Where(x => x.lesson == 1).ToArray();
			var recall = exercises.Single(x => x.id == "b1.clarify-requirements.recall-soon");
			var authoredUnit = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			).units.Single(x => x.id == unit.id);
			var answers = exercises.SelectMany(x => x.answers).ToArray();

			Assert.That(authoredUnit.status, Is.EqualTo("draft"));
			Assert.That(unit.canDo, Has.Length.EqualTo(1));
			Assert.That(exercises, Has.Length.EqualTo(8));
			Assert.That(unit.modelPhrase, Is.EqualTo("What do you mean by “soon”? Do you mean today?"));
			Assert.That(unit.rule, Does.Contain("What do you mean by"));
			Assert.That(unit.rule, Does.Contain("Do you mean"));
			Assert.That(answers, Does.Contain("What do you mean by soon?"));
			Assert.That(answers, Does.Contain("Do you mean the main entrance to the building?"));
			Assert.That(recall.context, Does.Contain("тикете"));
			Assert.That(recall.reviewContext.context, Does.Contain("интернет-заказа"));
			Assert.That(recall.reviewContext.context, Does.Not.EqualTo(recall.context));
		}

		[Test]
		public void SolutionsLessonSeparatesUsefulIntentFromSuggestionFormsAndTransfersBetweenContexts()
		{
			var unit = _curriculum.units.Single(x => x.id == "b1.propose-solutions");
			var exercises = unit.exercises.Where(x => x.lesson == 1).ToArray();
			var intent = exercises.Single(x => x.id == "b1.propose-solutions.recognise-intent");
			var recall = exercises.Single(x => x.id == "b1.propose-solutions.recall-time");
			var workUse = exercises.Single(x => x.id == "b1.propose-solutions.use-work");
			var everydayUse = exercises.Single(x => x.id == "b1.propose-solutions.use-everyday");
			var authoredUnit = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			).units.Single(x => x.id == unit.id);

			Assert.That(authoredUnit.status, Is.EqualTo("draft"));
			Assert.That(unit.canDo, Has.Length.EqualTo(1));
			Assert.That(exercises, Has.Length.EqualTo(8));
			Assert.That(unit.modelPhrase, Does.Contain("We could"));
			Assert.That(unit.modelPhrase, Does.Contain("What if"));
			Assert.That(unit.rule, Does.Contain("Past Simple"));
			Assert.That(intent.options, Does.Contain(intent.answers.Single()));
			Assert.That(intent.answers.Single(), Does.Not.Contain("We could"));
			Assert.That(intent.answers.Single(), Does.Not.Contain("What if"));
			Assert.That(recall.reviewContext.context, Does.Contain("поужинать"));
			Assert.That(recall.reviewContext.context, Does.Not.EqualTo(recall.context));
			Assert.That(workUse.answers, Has.Length.EqualTo(2));
			Assert.That(workUse.answers[0], Does.StartWith("We could"));
			Assert.That(workUse.answers[1], Does.StartWith("What if"));
			Assert.That(everydayUse.answers, Has.Length.EqualTo(2));
			Assert.That(everydayUse.answers[0], Does.StartWith("We could"));
			Assert.That(everydayUse.answers[1], Does.StartWith("What if"));
		}

		[Test]
		public void ReasonsLessonContrastsBecauseSoAndAlthoughWithTypedChangedDecisionAnswers()
		{
			var unit = _curriculum.units.Single(x => x.id == "b1.explain-reasons");
			var exercises = unit.exercises.Where(x => x.lesson == 1).ToArray();
			var because = exercises.Single(x => x.id == "b1.explain-reasons.recognise-because");
			var so = exercises.Single(x => x.id == "b1.explain-reasons.recognise-so");
			var although = exercises.Single(x => x.id == "b1.explain-reasons.recognise-although");
			var recallAlthough = exercises.Single(x => x.id == "b1.explain-reasons.recall-although");
			var changedDecision = exercises.Single(x => x.id == "b1.explain-reasons.use-changed-decision");
			var authoredUnit = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			).units.Single(x => x.id == unit.id);

			Assert.That(authoredUnit.status, Is.EqualTo("draft"));
			Assert.That(unit.canDo, Has.Length.EqualTo(1));
			Assert.That(exercises, Has.Length.EqualTo(8));
			Assert.That(unit.rule, Does.Contain("because"));
			Assert.That(unit.rule, Does.Contain("So вводит следствие"));
			Assert.That(unit.modelPhrase.Length, Is.LessThanOrEqualTo(80));
			Assert.That(unit.rule, Does.Contain("Although вводит контраст"));
			Assert.That(because.options.Count(option => option == because.answers.Single()), Is.EqualTo(1));
			Assert.That(so.options.Count(option => option == so.answers.Single()), Is.EqualTo(1));
			Assert.That(although.options.Count(option => option == although.answers.Single()), Is.EqualTo(1));
			Assert.That(recallAlthough.stage, Is.EqualTo("recall"));
			Assert.That(recallAlthough.answers, Has.Length.EqualTo(2));
			Assert.That(changedDecision.stage, Is.EqualTo("use"));
			Assert.That(changedDecision.options, Is.Empty);
			Assert.That(changedDecision.answers.Any(answer => answer.Contains("because")), Is.True);
			Assert.That(changedDecision.answers.Any(answer => answer.Contains("so")), Is.True);
			Assert.That(changedDecision.answers.Any(answer => answer.Contains("although") && answer.Contains(", but")), Is.False);

			foreach (string answer in changedDecision.answers)
			{
				Assert.That(
					AnswerEvaluator.EvaluateTypedRecall(answer, changedDecision.answers, EvidenceChannel.Writing).Outcome,
					Is.EqualTo(AnswerOutcome.Correct)
				);
			}
			Assert.That(
				AnswerEvaluator.EvaluateTypedRecall(
					"Although I changed the plan, but the figures needed another check.",
					changedDecision.answers,
					EvidenceChannel.Writing
				).Outcome,
				Is.EqualTo(AnswerOutcome.Incorrect)
			);
		}

		[Test]
		public void ExperienceLessonContrastsGeneralExperienceWithDatedWorkAndMapsASeparateTransferContext()
		{
			var unit = _curriculum.units.Single(x => x.id == "b1.share-experience");
			var exercises = unit.exercises.Where(x => x.lesson == 1).ToArray();
			var presentPerfect = exercises.Single(x => x.id == "b1.share-experience.recognise-experience");
			var pastSimple = exercises.Single(x => x.id == "b1.share-experience.recognise-dated-project");
			var interview = exercises.Single(x => x.id == "b1.share-experience.recall-interview");
			var transfer = exercises.Single(x => x.id == "b1.share-experience.use-community-event");
			var authoredCurriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var authoredUnit = authoredCurriculum.units.Single(x => x.id == unit.id);
			var skillCatalog = JsonUtility.FromJson<SkillCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource).text
			);
			var skillMapping = JsonUtility.FromJson<LegacyProfileMappingManifest>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillMappingResource).text
			);
			var skillLessons = LegacyCurriculumAdapter.Adapt(authoredCurriculum);
			var skillIndex = SkillCatalogIndex.Build(skillCatalog, skillLessons, skillMapping.exerciseSkills);

			Assert.That(authoredUnit.status, Is.EqualTo(UnitStatus.Draft));
			Assert.That(unit.canDo, Has.Length.EqualTo(1));
			Assert.That(exercises, Has.Length.EqualTo(8));
			Assert.That(unit.rule, Does.Contain("Present Perfect"));
			Assert.That(unit.rule, Does.Contain("Past Simple"));
			Assert.That(unit.rule, Does.Contain("Work with"));
			Assert.That(unit.rule, Does.Contain("work on"));
			Assert.That(presentPerfect.options.Count(option => option == presentPerfect.answers.Single()), Is.EqualTo(1));
			Assert.That(pastSimple.options.Count(option => option == pastSimple.answers.Single()), Is.EqualTo(1));
			Assert.That(interview.stage, Is.EqualTo(LessonStage.Recall));
			Assert.That(transfer.stage, Is.EqualTo(LessonStage.Use));
			Assert.That(transfer.options, Is.Empty);
			Assert.That(transfer.answers, Has.Length.EqualTo(2));

			foreach (string answer in interview.answers)
			{
				Assert.That(
					AnswerEvaluator.EvaluateTypedRecall(answer, interview.answers, EvidenceChannel.Writing).Outcome,
					Is.EqualTo(AnswerOutcome.Correct)
				);
			}
			foreach (string answer in transfer.answers)
			{
				Assert.That(
					AnswerEvaluator.EvaluateTypedRecall(answer, transfer.answers, EvidenceChannel.Writing).Outcome,
					Is.EqualTo(AnswerOutcome.Correct)
				);
			}
			Assert.That(
				AnswerEvaluator.EvaluateTypedRecall(
					"I've worked with local volunteers on several events. I have worked on the spring fair schedule last year.",
					transfer.answers,
					EvidenceChannel.Writing
				).Outcome,
				Is.EqualTo(AnswerOutcome.Incorrect)
			);

			const string skillId = "chunk:describe-work-experience";
			Assert.That(skillIndex.FindSkillForExercise(interview.id).id, Is.EqualTo(skillId));
			Assert.That(skillIndex.FindSkillForExercise(transfer.id).id, Is.EqualTo(skillId));
			Assert.That(skillIndex.FindVariant(interview.id).mode, Is.EqualTo(ExerciseMode.TypedRecall));
			Assert.That(skillIndex.FindVariant(transfer.id).mode, Is.EqualTo(ExerciseMode.TypedRecall));
			Assert.That(
				skillIndex.FindContextIdForExercise(interview.id),
				Is.Not.EqualTo(skillIndex.FindContextIdForExercise(transfer.id))
			);
		}

		[Test]
		public void MeetingSummaryLessonChecksNextStepAndPromiseAcrossIndependentContexts()
		{
			var unit = _curriculum.units.Single(x => x.id == "b1.meeting-summary");
			var exercises = unit.exercises.Where(x => x.lesson == 1).ToArray();
			var recognition = exercises.Single(x => x.id == "b1.meeting-summary.recognise-next-step");
			var workSummary = exercises.Single(x => x.id == "b1.meeting-summary.recall-work-summary");
			var communityTransfer = exercises.Single(x => x.id == "b1.meeting-summary.use-community-event");
			var homeTransfer = exercises.Single(x => x.id == "b1.meeting-summary.use-home-repair");
			var authoredCurriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var authoredUnit = authoredCurriculum.units.Single(x => x.id == unit.id);
			var skillCatalog = JsonUtility.FromJson<SkillCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource).text
			);
			var skillMapping = JsonUtility.FromJson<LegacyProfileMappingManifest>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillMappingResource).text
			);
			var lessons = LegacyCurriculumAdapter.Adapt(authoredCurriculum);
			var skillIndex = SkillCatalogIndex.Build(skillCatalog, lessons, skillMapping.exerciseSkills);

			Assert.That(authoredUnit.status, Is.EqualTo(UnitStatus.Draft));
			Assert.That(unit.canDo, Has.Length.EqualTo(1));
			Assert.That(exercises, Has.Length.EqualTo(8));
			Assert.That(unit.rule, Does.Contain("So, the next step is"));
			Assert.That(unit.rule, Does.Contain("I'll let you know"));
			Assert.That(recognition.options.Count(option => option == recognition.answers.Single()), Is.EqualTo(1));
			Assert.That(workSummary.stage, Is.EqualTo(LessonStage.Recall));
			Assert.That(communityTransfer.stage, Is.EqualTo(LessonStage.Use));
			Assert.That(homeTransfer.stage, Is.EqualTo(LessonStage.Use));
			Assert.That(workSummary.answers, Has.Length.EqualTo(2));
			Assert.That(communityTransfer.answers, Has.Length.EqualTo(2));

			foreach (var exercise in new[] { workSummary, communityTransfer, homeTransfer })
			{
				foreach (string answer in exercise.answers)
				{
					Assert.That(
						AnswerEvaluator.EvaluateTypedRecall(answer, exercise.answers, EvidenceChannel.Writing).Outcome,
						Is.EqualTo(AnswerOutcome.Correct)
					);
				}
			}
			Assert.That(
				AnswerEvaluator.EvaluateTypedRecall(
					"So, the next step is to send the draft by Thursday.",
					workSummary.answers,
					EvidenceChannel.Writing
				).Outcome,
				Is.EqualTo(AnswerOutcome.Incorrect)
			);
			Assert.That(
				AnswerEvaluator.EvaluateTypedRecall(
					"We can skip the signs, and I'll let you know when they're ready.",
					communityTransfer.answers,
					EvidenceChannel.Writing
				).Outcome,
				Is.EqualTo(AnswerOutcome.Incorrect)
			);

			const string skillId = "chunk:summarize-next-step";
			Assert.That(skillIndex.FindSkillForExercise(workSummary.id).id, Is.EqualTo(skillId));
			Assert.That(skillIndex.FindSkillForExercise(communityTransfer.id).id, Is.EqualTo(skillId));
			Assert.That(skillIndex.FindSkillForExercise(homeTransfer.id).id, Is.EqualTo(skillId));
			Assert.That(
				skillIndex.FindContextIdForExercise(workSummary.id),
				Is.Not.EqualTo(skillIndex.FindContextIdForExercise(communityTransfer.id))
			);
			Assert.That(
				skillIndex.FindContextIdForExercise(communityTransfer.id),
				Is.Not.EqualTo(skillIndex.FindContextIdForExercise(homeTransfer.id))
			);
		}

		[Test]
		public void PoliteDisagreementLessonAcceptsAuthoredParaphrasesAcrossWorkAndEverydayContexts()
		{
			var unit = _curriculum.units.Single(x => x.id == "b1.disagree-politely");
			var exercises = unit.exercises.Where(x => x.lesson == 1).ToArray();
			var recognition = exercises.Single(x => x.id == "b1.disagree-politely.recognise-polite-disagreement");
			var workRecall = exercises.Single(x => x.id == "b1.disagree-politely.recall-code-review");
			var everydayUse = exercises.Single(x => x.id == "b1.disagree-politely.use-everyday-choice");
			var authoredCurriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var authoredUnit = authoredCurriculum.units.Single(x => x.id == unit.id);
			var skillCatalog = JsonUtility.FromJson<SkillCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource).text
			);
			var skillMapping = JsonUtility.FromJson<LegacyProfileMappingManifest>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillMappingResource).text
			);
			var lessons = LegacyCurriculumAdapter.Adapt(authoredCurriculum);
			var skillIndex = SkillCatalogIndex.Build(skillCatalog, lessons, skillMapping.exerciseSkills);

			Assert.That(authoredUnit.status, Is.EqualTo(UnitStatus.Draft));
			Assert.That(unit.canDo, Has.Length.EqualTo(1));
			Assert.That(exercises, Has.Length.EqualTo(8));
			Assert.That(unit.modelPhrase, Does.Contain("I see your point"));
			Assert.That(unit.modelPhrase, Does.Contain("I'm not sure"));
			Assert.That(unit.rule, Does.Contain("I see your point, but"));
			Assert.That(unit.rule, Does.Contain("I'm not sure"));
			Assert.That(recognition.options.Count(option => option == recognition.answers.Single()), Is.EqualTo(1));
			Assert.That(workRecall.stage, Is.EqualTo(LessonStage.Recall));
			Assert.That(everydayUse.stage, Is.EqualTo(LessonStage.Use));
			Assert.That(workRecall.answers, Has.Length.EqualTo(2));
			Assert.That(everydayUse.answers, Has.Length.EqualTo(2));

			foreach (var exercise in new[] { workRecall, everydayUse })
			{
				foreach (string answer in exercise.answers)
				{
					Assert.That(
						AnswerEvaluator.EvaluateTypedRecall(answer, exercise.answers, EvidenceChannel.Writing).Outcome,
						Is.EqualTo(AnswerOutcome.Correct)
					);
				}
			}
			Assert.That(
				AnswerEvaluator.EvaluateTypedRecall(
					"You're wrong. We should keep these tests.",
					workRecall.answers,
					EvidenceChannel.Writing
				).Outcome,
				Is.EqualTo(AnswerOutcome.Incorrect)
			);
			Assert.That(
				AnswerEvaluator.EvaluateTypedRecall(
					"I agree with you; let's take the car.",
					everydayUse.answers,
					EvidenceChannel.Writing
				).Outcome,
				Is.EqualTo(AnswerOutcome.Incorrect)
			);

			const string skillId = "chunk:disagree-politely";
			Assert.That(skillIndex.FindSkillForExercise(workRecall.id).id, Is.EqualTo(skillId));
			Assert.That(skillIndex.FindSkillForExercise(everydayUse.id).id, Is.EqualTo(skillId));
			Assert.That(
				skillIndex.FindContextIdForExercise(workRecall.id),
				Is.Not.EqualTo(skillIndex.FindContextIdForExercise(everydayUse.id))
			);
		}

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
			Assert.Throws<ArgumentException>(() => _curriculum.Validate());
		}

		[Test]
		public void SenseIdOnAnExerciseWithoutVocabularyIsRejected()
		{
			Card.senseId = "words.orphan";
			Assert.Throws<ArgumentException>(() => _curriculum.Validate());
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
		public void LessonFinishesOnlyWithTheLastNewCardOfThatLesson()
		{
			var cards = First.exercises.Where(x => x.lesson == 1).ToArray();
			Assert.That(First.LessonCount, Is.EqualTo(First.exercises.Max(x => x.lesson)));
			Assert.That(First.LessonSize(1), Is.EqualTo(cards.Length));
			Assert.That(First.PositionInLesson(cards[0]), Is.EqualTo(1));
			Assert.That(First.PositionInLesson(cards[^1]), Is.EqualTo(cards.Length));
			var fresh = new LessonSession(_curriculum, new MemoryRepository(), new Profile());
			fresh.Start(First, _now);
			Assert.That(fresh.Submit(fresh.Current.answers[0], _now), Is.True);
			Assert.That(fresh.LessonFinished, Is.False);
			var profile = new Profile();
			foreach (var card in cards.Take(cards.Length - 1))
				profile = LearningPolicy.Record(profile, First.id, card, true, false, _now, false);
			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);
			session.Start(First, _now);
			Assert.That(session.Current, Is.SameAs(cards[^1]));
			Assert.That(session.Submit(session.Current.answers[0], _now), Is.True);
			Assert.That(session.LessonFinished, Is.True);
			profile = LearningPolicy.Record(profile, First.id, cards[^1], true, false, _now, false);
			var repeat = new LessonSession(_curriculum, new MemoryRepository(), profile);
			repeat.Start(First, _now.AddMinutes(1));
			Assert.That(repeat.Submit(repeat.Current.answers[0], _now.AddMinutes(1)), Is.True);
			Assert.That(repeat.LessonFinished, Is.False);
		}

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
			Assert.Throws<InvalidOperationException>(() => session.Next(_now));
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
		public void NearestUnitFollowsLevelDistanceAndSelectsTheClosestAvailableLevel()
		{
			Assert.That(_curriculum.units[_curriculum.NearestUnit("A0", null)].level, Is.EqualTo("A0"));
			Assert.That(_curriculum.units[_curriculum.NearestUnit("A1", "tech")].level, Is.EqualTo("A2"));
			var people = _curriculum.units[_curriculum.NearestUnit("B2", "people")];
			Assert.That(people.theme, Is.EqualTo("people"));
			Assert.That(people.level, Is.EqualTo("B1"));
			Assert.That(_curriculum.NearestUnit("A1", "unknown"), Is.EqualTo(-1));
		}

		[Test]
		public void ThemeRungIsTheFirstUnitBelowEightyPercentRecalledAndEndsAtTheLastUnit()
		{
			var empty = Enumerable.Empty<string>().ToHashSet();
			var fresh = ThemeLadder.Summarize(_curriculum, "tech", empty);
			var themeUnits = _curriculum.units.Where(x => x.theme == "tech").ToArray();
			Assert.That(fresh.Units, Is.EqualTo(themeUnits.Length));
			Assert.That(fresh.Total, Is.EqualTo(themeUnits.Sum(x => x.exercises.Length)));
			Assert.That(fresh.Recalled, Is.Zero);
			Assert.That(_curriculum.units[fresh.FirstUnit], Is.SameAs(themeUnits.First()));
			Assert.That(_curriculum.units[fresh.RungUnit], Is.SameAs(themeUnits.First()));
			Assert.That(_curriculum.units[fresh.LastUnit], Is.SameAs(themeUnits.Last()));

			var ids = themeUnits.First().exercises.Select(x => x.id).ToArray();
			int needed = (int)Math.Ceiling(ids.Length * ThemeLadder.RungShare);
			var below = ThemeLadder.Summarize(_curriculum, "tech", ids.Take(needed - 1).ToHashSet());
			Assert.That(_curriculum.units[below.RungUnit], Is.SameAs(themeUnits.First()));
			var enough = ThemeLadder.Summarize(_curriculum, "tech", ids.Take(needed).ToHashSet());
			Assert.That(_curriculum.units[enough.RungUnit], Is.SameAs(themeUnits[1]));
			Assert.That(enough.Recalled, Is.EqualTo(needed));

			var all = themeUnits.SelectMany(x => x.exercises).Select(x => x.id).ToHashSet();
			var done = ThemeLadder.Summarize(_curriculum, "tech", all);
			Assert.That(_curriculum.units[done.RungUnit], Is.SameAs(themeUnits.Last()));
			Assert.That(done.Recalled, Is.EqualTo(done.Total));
			var unknown = ThemeLadder.Summarize(_curriculum, "unknown", empty);
			Assert.That(unknown.Units, Is.Zero);
			Assert.That(unknown.RungUnit, Is.EqualTo(-1));
		}

		[Test]
		public void PhrasebookNeedsAnIndependentRecallAndNoPendingMistake()
		{
			Assert.That(LearningPolicy.InPhrasebook(null), Is.False);
			Assert.That(LearningPolicy.InPhrasebook(new ExerciseProgress { successes = 3, recalls = 0 }), Is.False);
			Assert.That(LearningPolicy.InPhrasebook(new ExerciseProgress { recalls = 1 }), Is.True);
			Assert.That(LearningPolicy.InPhrasebook(new ExerciseProgress { recalls = 2, failed = true }), Is.False);
		}

		[Test]
		public void AdjacentUnitStepsThroughTheLevelsOfATheme()
		{
			Assert.That(_curriculum.units[_curriculum.AdjacentUnit("people", "A1", -1)].level, Is.EqualTo("A0"));
			Assert.That(_curriculum.units[_curriculum.AdjacentUnit("people", "A1", 1)].level, Is.EqualTo("A2"));
			Assert.That(_curriculum.AdjacentUnit("tech", "A2", -1), Is.EqualTo(-1));
			Assert.That(_curriculum.units[_curriculum.AdjacentUnit("people", "A2", 1)].level, Is.EqualTo("B1"));
		}

		[Test]
		public void SessionBudgetOffersAStopOnlyAfterTheChosenTimeAndOnlyWhenChosen()
		{
			var clock = new FakeClock
			{
				UtcNow = new DateTime(2026, 12, 4, 10, 0, 0, DateTimeKind.Utc),
				MonotonicSeconds = 100d
			};
			var budget = new SessionBudget(clock);
			budget.Begin();
			Assert.That(budget.IsSet, Is.False);
			clock.MonotonicSeconds += TimeSpan.FromHours(3).TotalSeconds;
			Assert.That(budget.Reached, Is.False);

			budget.Choose(5);
			Assert.That(budget.Reached, Is.False);
			budget.Begin();
			clock.MonotonicSeconds += 120d;
			budget.Begin();
			clock.MonotonicSeconds += 174d;
			Assert.That(budget.Reached, Is.False);
			clock.MonotonicSeconds += 6d;
			Assert.That(budget.Reached, Is.True);
		}

		[Test]
		public void SessionBudgetUsesMonotonicTimeAcrossMidnightAndUtcChanges()
		{
			var clock = new FakeClock
			{
				UtcNow = new DateTime(2026, 12, 4, 23, 58, 0, DateTimeKind.Utc),
				MonotonicSeconds = 100d
			};
			var budget = new SessionBudget(clock);
			budget.Choose(5);
			budget.Begin();

			clock.UtcNow = new DateTime(2026, 12, 5, 0, 2, 0, DateTimeKind.Utc);
			clock.MonotonicSeconds += TimeSpan.FromMinutes(4).TotalSeconds;
			Assert.That(budget.Reached, Is.False);

			clock.UtcNow = new DateTime(2026, 12, 4, 12, 0, 0, DateTimeKind.Utc);
			clock.MonotonicSeconds += TimeSpan.FromMinutes(1).TotalSeconds;
			Assert.That(budget.Reached, Is.True);
		}

		[Test]
		public void SessionBudgetExcludesPausedTimeAndResumesFromAccumulatedActiveTime()
		{
			var clock = new FakeClock { MonotonicSeconds = 20d };
			var budget = new SessionBudget(clock);
			budget.Choose(5);
			budget.Begin();

			clock.MonotonicSeconds += 120d;
			budget.Pause();
			clock.UtcNow = new DateTime(2026, 12, 5, 0, 0, 0, DateTimeKind.Utc);
			clock.MonotonicSeconds += TimeSpan.FromHours(3).TotalSeconds;
			Assert.That(budget.Reached, Is.False);

			budget.Resume();
			clock.MonotonicSeconds += 174d;
			Assert.That(budget.Reached, Is.False);
			clock.MonotonicSeconds += 6d;
			Assert.That(budget.Reached, Is.True);
		}

		[Test]
		public void DueReviewUsesUtcCalendarBoundaryAtMidnight()
		{
			var dueUtc = new DateTime(2026, 12, 5, 0, 0, 0, DateTimeKind.Utc);
			var item = new ExerciseProgress { id = "due.midnight", dueTicks = dueUtc.Ticks };

			Assert.That(LearningPolicy.NeedsReview(item, dueUtc.AddTicks(-1)), Is.False);
			Assert.That(LearningPolicy.NeedsReview(item, dueUtc), Is.True);
		}

		[Test]
		public void SessionBudgetKeepsEachCanDoOnceAndRestartKeepsTheChosenLength()
		{
			var clock = new FakeClock();
			var budget = new SessionBudget(clock);
			budget.Choose(10);
			budget.Begin();
			clock.MonotonicSeconds = 300d;
			budget.LessonDone("A");
			budget.LessonDone("A");
			budget.LessonDone(null);
			budget.LessonDone("B");
			Assert.That(budget.Lessons, Is.EqualTo(4));
			Assert.That(budget.CanDo, Is.EqualTo(new[] { "A", "B" }));

			budget.Restart();
			Assert.That(budget.Lessons, Is.Zero);
			Assert.That(budget.CanDo, Is.Empty);
			Assert.That(budget.Minutes, Is.EqualTo(10));
			budget.Begin();
			clock.MonotonicSeconds = 899d;
			Assert.That(budget.Reached, Is.False);
			clock.MonotonicSeconds = 900d;
			Assert.That(budget.Reached, Is.True);
		}

		[Test]
		public void SessionBudgetRejectsUnknownLengthsAndChoosingStartsAFreshSession()
		{
			var budget = new SessionBudget(new FakeClock());
			Assert.Throws<ArgumentOutOfRangeException>(() => budget.Choose(7));
			Assert.Throws<ArgumentOutOfRangeException>(() => budget.Choose(-5));

			budget.Choose(15);
			budget.LessonDone("A");
			budget.Choose(0);
			Assert.That(budget.IsSet, Is.False);
			Assert.That(budget.Lessons, Is.Zero);
			Assert.That(budget.CanDo, Is.Empty);
		}

		[Test]
		public void NextDueTicksReturnsTheEarliestFutureDateAndIgnoresFailedAndOverdueItems()
		{
			var profile = new Profile();
			Assert.That(LearningPolicy.NextDueTicks(profile, _now), Is.Zero);

			profile.items.Add(new ExerciseProgress { id = "a", dueTicks = _now.AddDays(-1).Ticks });
			profile.items.Add(new ExerciseProgress { id = "b", dueTicks = _now.AddDays(1).Ticks, failed = true });
			Assert.That(LearningPolicy.NextDueTicks(profile, _now), Is.Zero);

			profile.items.Add(new ExerciseProgress { id = "c", dueTicks = _now.AddDays(7).Ticks });
			profile.items.Add(new ExerciseProgress { id = "d", dueTicks = _now.AddDays(3).Ticks });
			Assert.That(LearningPolicy.NextDueTicks(profile, _now), Is.EqualTo(_now.AddDays(3).Ticks));
		}

		private PlacementCheck NewPlacement() => new(_curriculum.placement);

		private static void AnswerBand(PlacementCheck check, string level, params bool[] correct)
		{
			foreach (bool right in correct)
			{
				Assert.That(check.Current.level, Is.EqualTo(level));
				check.Answer(right ? check.Current.answer : check.Current.options.First(x => x != check.Current.answer));
			}
		}

		[Test]
		public void PlacementHasSixHeldOutItemsPerLevelAndCurriculumStillValidates()
		{
			_curriculum.Validate();
			Assert.That(_curriculum.HasPlacement, Is.True);
			Assert.That(_curriculum.placement.Length, Is.EqualTo(24));
			foreach (string level in PlacementCheck.Levels)
				Assert.That(_curriculum.placement.Count(x => x.level == level), Is.EqualTo(PlacementCheck.ItemsPerLevel));

			var exerciseIds = _curriculum.Exercises.Select(x => x.id).ToHashSet();
			Assert.That(_curriculum.placement.Any(x => exerciseIds.Contains(x.id)), Is.False);
		}

		[Test]
		public void PlacementWritingProbesAreHeldOutAndOnlyCompareAuthoredExamples()
		{
			_curriculum.Validate();
			var writingProbes = _curriculum.placementProbes
				.Where(probe => probe.skill == PlacementSkills.Writing).ToArray();
			Assert.That(writingProbes, Has.Length.EqualTo(PlacementCheck.Levels.Length));
			Assert.That(writingProbes.Select(probe => probe.level).OrderBy(level => level),
				Is.EqualTo(PlacementCheck.Levels.OrderBy(level => level)));

			var exerciseIds = _curriculum.Exercises.Select(exercise => exercise.id).ToHashSet();
			Assert.That(writingProbes.Any(probe => exerciseIds.Contains(probe.id)), Is.False);
			Assert.That(writingProbes.Any(probe => _curriculum.placement.Any(item => item.id == probe.id)), Is.False);

			var probe = writingProbes.Single(item => item.level == "A1");
			var diagnostic = new PlacementDiagnostic(probe);
			diagnostic.AnswerWriting(probe.samples[0]);
			Assert.That(diagnostic.WritingAnswered, Is.True);
			Assert.That(diagnostic.WritingMatchesSample, Is.True);
			diagnostic.AnswerWriting("Hi Alex, I work in a café.");
			Assert.That(diagnostic.WritingAnswered, Is.True);
			Assert.That(diagnostic.WritingMatchesSample, Is.False);
		}

		[Test]
		public void PlacementWritingProbeRejectsUntrimmedAuthoredSample()
		{
			var probe = _curriculum.placementProbes.Single(item =>
				item.skill == PlacementSkills.Writing && item.level == "A1");
			probe.samples[0] = " " + probe.samples[0];

			Assert.Throws<ArgumentException>(() => probe.Validate());
		}

		[Test]
		public void PlacementDiagnosticKeepsSpeakingAsSelfReported()
		{
			var writing = _curriculum.placementProbes.Single(probe =>
				probe.skill == PlacementSkills.Writing && probe.level == "A2");
			var diagnostic = new PlacementDiagnostic(writing);

			diagnostic.ReportSpeakingSelfAssessment(PlacementSpeakingSelfReport.NeedSupport);
			Assert.That(diagnostic.SpeakingSelfReport, Is.EqualTo(PlacementSpeakingSelfReport.NeedSupport));
		}

		[Test]
		public void PlacementDiagnosticsCanBeSkippedWithoutAcceptingLaterResponses()
		{
			var writing = _curriculum.placementProbes.Single(probe =>
				probe.skill == PlacementSkills.Writing && probe.level == "B1");
			var diagnostic = new PlacementDiagnostic(writing);

			diagnostic.Skip();

			Assert.That(diagnostic.Skipped, Is.True);
			Assert.Throws<InvalidOperationException>(() => diagnostic.AnswerWriting(writing.samples[0]));
			Assert.Throws<InvalidOperationException>(() =>
				diagnostic.ReportSpeakingSelfAssessment(PlacementSpeakingSelfReport.CanManageFamiliarTopics));
		}

		[Test]
		public void PlacementClimbsToTheTopWhenEveryLevelIsPassed()
		{
			var check = NewPlacement();
			foreach (string level in PlacementCheck.Levels)
				AnswerBand(check, level, true, true, true, true, true, true);

			Assert.That(check.Finished, Is.True);
			Assert.That(check.Answered, Is.EqualTo(24));
			var result = check.Result;
			Assert.That(result.Level, Is.EqualTo("B2"));
			Assert.That(result.ReachedTop, Is.True);
			Assert.That(result.Bands.All(x => x.Passed && x.Correct == 6 && x.Asked == 6), Is.True);
			Assert.Throws<InvalidOperationException>(() => check.Answer("anything"));
		}

		[Test]
		public void PlacementStopsWhenPassMarkIsNoLongerReachableAndCountsDontKnowAsAMiss()
		{
			var check = NewPlacement();
			AnswerBand(check, "A1", true, true, true, true, true, true);
			check.Answer(null);
			Assert.That(check.Finished, Is.False);
			check.Answer(null);
			Assert.That(check.Finished, Is.False);
			check.Answer(null);
			Assert.That(check.Finished, Is.True);
			var result = check.Result;
			Assert.That(result.Level, Is.EqualTo("A1"));
			Assert.That(result.ReachedTop, Is.False);
			Assert.That(result.Bands.Count, Is.EqualTo(2));
			Assert.That(result.Bands[1].Asked, Is.EqualTo(3));
			Assert.That(result.Bands[1].Correct, Is.Zero);
			Assert.That(result.Bands[1].Passed, Is.False);
		}

		[Test]
		public void PlacementContinuesAfterTwoMissesWhenPassMarkRemainsReachable()
		{
			var check = NewPlacement();
			AnswerBand(check, "A1", false, false);
			Assert.That(check.Finished, Is.False);
			Assert.That(check.Current.level, Is.EqualTo("A1"));

			AnswerBand(check, "A1", true, true, true, true);
			Assert.That(check.Finished, Is.False);
			Assert.That(check.Current.level, Is.EqualTo("A2"));
			Assert.That(check.Answered, Is.EqualTo(6));
		}

		[Test]
		public void PlacementPassesALevelWithFourOfSixAndRecommendsStartWhenA1IsNotPassed()
		{
			var passing = NewPlacement();
			AnswerBand(passing, "A1", false, true, false, true, true, true);
			Assert.That(passing.Finished, Is.False);
			Assert.That(passing.Current.level, Is.EqualTo("A2"));

			var failing = NewPlacement();
			AnswerBand(failing, "A1", true, false, true, false, true, false);
			Assert.That(failing.Finished, Is.True);
			Assert.That(failing.Result.Level, Is.EqualTo(PlacementCheck.StartLevel));
			Assert.That(failing.Result.Bands.Single().Correct, Is.EqualTo(3));
			Assert.Throws<InvalidOperationException>(() => _ = NewPlacement().Result);
		}

		[Test]
		public void PlacementNeedsSixItemsPerLevelAndRejectsBrokenItems()
		{
			Assert.Throws<ArgumentException>(() => new PlacementCheck(_curriculum.placement.Skip(1).ToArray()));

			_curriculum.placement[0].options[1] = _curriculum.placement[0].options[0];
			Assert.Throws<ArgumentException>(() => _curriculum.Validate());
		}

		[Test]
		public void CanDoStatementsMatchTheLessonsAndAWrongCountIsRejected()
		{
			_curriculum.Validate();
			var start = _curriculum.units.Where(x => x.level == "A0").ToArray();
			Assert.That(start.All(x => x.canDo != null && x.canDo.Length == x.LessonCount), Is.True);
			start[0].canDo = new[] { "one" };
			Assert.Throws<ArgumentException>(() => _curriculum.Validate());
		}

		[Test]
		public void UnknownThemeIsRejected()
		{
			First.theme = "sports";
			Assert.Throws<ArgumentException>(() => _curriculum.Validate());
		}

		[Test]
		public void LessonNumberWithoutAKnownStageIsRejected()
		{
			Card.stage = null;
			Assert.Throws<ArgumentException>(() => _curriculum.Validate());
			Card.stage = "quiz";
			Assert.Throws<ArgumentException>(() => _curriculum.Validate());
		}

		[Test]
		public void UnitStatusMustBeKnownAndEveryUnitStartsWithAStatus()
		{
			Assert.That(_curriculum.units.All(x => UnitStatus.IsKnown(x.status)), Is.True);
			First.status = "approved";
			Assert.Throws<ArgumentException>(() => _curriculum.Validate());
		}

		[Test]
		public void BlankDescriptorIsRejected()
		{
			First.descriptors = new[] { " " };
			Assert.Throws<ArgumentException>(() => _curriculum.Validate());
		}

		[Test]
		public void BusReferenceUnitHasEveryPartOfTheUnitTemplate()
		{
			var unit = _curriculum.units.Single(x => x.id == "a1.bus-stop");
			var cards = unit.exercises;
			Assert.That(unit.descriptors, Is.Not.Empty);
			Assert.That(unit.modelPhrase, Is.Not.Empty);
			Assert.That(cards.Count(x => !string.IsNullOrEmpty(x.transcript)), Is.GreaterThanOrEqualTo(2));
			Assert.That(cards.Count(x => x.transfer), Is.GreaterThanOrEqualTo(4));
			Assert.That(cards.Count(x => x.IsDialogue), Is.GreaterThanOrEqualTo(3));
			Assert.That(cards.Count(x => x.HasTokens), Is.GreaterThanOrEqualTo(2));
			Assert.That(cards.Count(x => !string.IsNullOrEmpty(x.vocabularyTerm)), Is.GreaterThanOrEqualTo(11));
			Assert.That(cards.Count(x => string.IsNullOrEmpty(x.vocabularyTerm)), Is.GreaterThanOrEqualTo(24));
			Assert.That(
				cards.Take(8).Select(x => x.id),
				Is.EqualTo(Enumerable.Range(1, 8).Select(i => $"a1.bus-stop.{i:00}"))
			);
		}

		[TestCase("  WE   ARE ready!  ", "We are ready", true)]
		[TestCase("We\u00A0are ready", "we are ready", true)]
		[TestCase("cafe\u0301", "café", true)]
		[TestCase("I can’t go", "I can't go", true)]
		[TestCase("were ready", "we're ready", false)]
		[TestCase("can", "can't", false)]
		[TestCase("I have not arrived", "I haven't arrived", false)]
		[TestCase("15", "50", false)]
		[TestCase("is", "was", false)]
		[TestCase("I work yesterday", "I worked yesterday", false)]
		[TestCase("turn off it", "turn it off", false)]
		[TestCase("", "am", false)]
		public void MatchingNormalizesOnlyPermittedDifferences(string answer, string expected, bool matches)
		{
			Assert.That(AnswerMatcher.Matches(answer, new[] { expected }), Is.EqualTo(matches));
		}

		[Test]
		public void DuplicateCorrectChoicesAreRejected()
		{
			Card.options = new[] { Card.answers[0], Card.answers[0] + "." };
			Assert.Throws<ArgumentException>(() => _curriculum.Validate());
		}

		[Test]
		public void A1AssembliesCarryDistractorTilesThatAreNotPartOfAnAcceptedAnswer()
		{
			_curriculum.Validate();
			var assemblies = _curriculum.units.Where(x => x.level == "A1").SelectMany(x => x.exercises)
				.Where(x => x.HasTokens).ToArray();
			Assert.That(assemblies.Length, Is.GreaterThanOrEqualTo(70));
			Assert.That(assemblies.All(x => x.HasDistractors && x.tokens.Length + x.distractors.Length <= Exercise.MaxTiles),
				Is.True);
			var card = assemblies[0];
			string[] authored = card.distractors;
			card.distractors = new[] { card.tokens[0] };
			Assert.Throws<ArgumentException>(() => _curriculum.Validate());
			card.distractors = new[] { "xa", "xb", "xc" };
			Assert.Throws<ArgumentException>(() => _curriculum.Validate());
			card.distractors = authored;
			Card.distractors = new[] { "xa" };
			Assert.Throws<ArgumentException>(() => _curriculum.Validate());
		}

		[Test]
		public void EveryA1UnitHasOneMatchingCardBuiltFromItsOwnVocabulary()
		{
			_curriculum.Validate();
			foreach (var unit in _curriculum.units.Where(x => x.level == "A1"))
			{
				var matching = unit.exercises.Single(x => x.HasPairs);
				Assert.That(matching.stage, Is.EqualTo(LessonStage.Recognise), unit.id);
				foreach (var pair in matching.pairs)
					Assert.That(unit.exercises.Any(x => x.vocabularyTerm == pair.left && x.vocabularyMeaning == pair.right),
						Is.True, matching.id);
			}
			var first = First.exercises.Single(x => x.HasPairs);
			var misplaced = new[] { new MatchPair { left = "a", right = "б" }, first.pairs[1], first.pairs[2] };
			var kept = first.pairs;
			first.pairs = misplaced;
			Assert.Throws<ArgumentException>(() => _curriculum.Validate());
			first.pairs = kept.Take(2).ToArray();
			Assert.Throws<ArgumentException>(() => _curriculum.Validate());
			first.pairs = kept;
			_curriculum.Validate();
		}

		[Test]
		public void MatchingCardIsGuidedOnFirstShowingAndRecordsAMistakeWhenAPairWasWrong()
		{
			var matching = First.exercises.Single(x => x.HasPairs);
			var profile = new Profile();
			foreach (var card in First.exercises.Where(x => x != matching))
				profile = LearningPolicy.Record(profile, First.id, card, true, false, _now, false);
			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);
			session.Start(First, _now);
			Assert.That(session.Current, Is.SameAs(matching));
			Assert.That(session.UsesPairs, Is.True);
			Assert.That(session.UsesChoices, Is.False);
			Assert.That(session.SubmitPairs(false, _now), Is.True);
			Assert.That(session.Correct, Is.False);
			Assert.That(session.SubmitPairs(true, _now), Is.False);
			var clean = new LessonSession(_curriculum, new MemoryRepository(), profile);
			clean.Start(First, _now);
			Assert.That(clean.SubmitPairs(true, _now), Is.True);
			Assert.That(clean.Correct, Is.True);
			var seen = LearningPolicy.Record(profile, First.id, matching, true, false, _now, false);
			Assert.That(seen.items.Single(x => x.id == matching.id).recalls, Is.Zero);
		}

		[Test]
		public void AnswerMutationIsDetachedAndAssistanceDoesNotEstablishMastery()
		{
			var original = new Profile();
			var assisted = LearningPolicy.Record(original, First.id, Card, true, true, _now);
			Assert.That(original.attempts, Is.Zero);
			Assert.That(original.items, Is.Empty);
			Assert.That(assisted.attempts, Is.EqualTo(1));
			Assert.That(assisted.items[0].successes, Is.Zero);
			Assert.That(assisted.items[0].recalls, Is.Zero);
		}

		[Test]
		public void AssistedRepairIsDueTomorrowWithoutChangingIndependentSchedule()
		{
			var profile = LearningPolicy.Record(new Profile(), First.id, Card, true, false, _now);
			profile = LearningPolicy.Record(profile, First.id, Card, true, false, _now.AddDays(1));
			var before = profile.items.Single();
			DateTime assistedAt = _now.AddDays(1).AddHours(1);
			profile = LearningPolicy.Record(profile, First.id, Card, true, true, assistedAt);
			var assisted = profile.items.Single();
			DateTime repairAt = assistedAt.AddDays(1);

			Assert.That(assisted.stage, Is.EqualTo(before.stage));
			Assert.That(assisted.successes, Is.EqualTo(before.successes));
			Assert.That(assisted.recalls, Is.EqualTo(before.recalls));
			Assert.That(assisted.delayedRecalls, Is.EqualTo(before.delayedRecalls));
			Assert.That(assisted.dueTicks, Is.EqualTo(before.dueTicks));
			Assert.That(assisted.repairTicks, Is.EqualTo(repairAt.Ticks));
			Assert.That(LearningPolicy.NeedsReview(assisted, assistedAt), Is.False);
			Assert.That(LearningPolicy.NeedsReview(assisted, repairAt), Is.True);
			Assert.That(LearningPolicy.SelectReview(_curriculum, profile, repairAt).id, Is.EqualTo(Card.id));
			Assert.That(LearningPolicy.NextDueTicks(profile, assistedAt), Is.EqualTo(repairAt.Ticks));
		}

		[Test]
		public void ChoiceRecognitionCannotCountAsRecallOrRetention()
		{
			var profile = LearningPolicy.Record(new Profile(), First.id, Card, true, false, _now, false);
			profile = LearningPolicy.Record(profile, First.id, Card, true, false, _now.AddDays(1), false);
			Assert.That(profile.items[0].successes, Is.EqualTo(2));
			Assert.That(profile.items[0].recalls, Is.Zero);
			Assert.That(profile.items[0].delayedRecalls, Is.Zero);
		}

		[Test]
		public void DelayedTypedRecallRequiresADueDayAndIndependentAnswer()
		{
			var profile = LearningPolicy.Record(new Profile(), First.id, Card, true, false, _now);
			long originalDue = profile.items[0].dueTicks;
			profile = LearningPolicy.Record(profile, First.id, Card, true, false, _now.AddHours(1));
			Assert.That(profile.items[0].dueTicks, Is.EqualTo(originalDue));
			Assert.That(profile.items[0].stage, Is.EqualTo(1));
			Assert.That(profile.items[0].delayedRecalls, Is.Zero);
			profile = LearningPolicy.Record(profile, First.id, Card, true, true, _now.AddDays(1));
			Assert.That(profile.items[0].delayedRecalls, Is.Zero);
			profile = LearningPolicy.Record(profile, First.id, Card, true, false, _now.AddDays(1));
			Assert.That(profile.items[0].delayedRecalls, Is.EqualTo(1));
			Assert.That(profile.items[0].dueTicks, Is.EqualTo(_now.AddDays(4).Ticks));
			Assert.That(profile.items[0].repairTicks, Is.Zero);
		}

		[Test]
		public void DueIndependentSuccessUsesOneThreeSevenFourteenAndThirtyDayIntervals()
		{
			var profile = new Profile();
			DateTime reviewAt = _now;
			int[] intervals = { 1, 3, 7, 14, 30, 30 };

			for (int index = 0; index < intervals.Length; index++)
			{
				profile = LearningPolicy.Record(profile, First.id, Card, true, false, reviewAt);
				var progress = profile.items.Single();
				Assert.That(progress.stage, Is.EqualTo(Math.Min(index + 1, LearningPolicy.ReviewStageCount)));
				Assert.That(progress.dueTicks, Is.EqualTo(reviewAt.AddDays(intervals[index]).Ticks));
				reviewAt = new DateTime(progress.dueTicks, DateTimeKind.Utc);
			}
		}

		[Test]
		public void MistakeWaitsForTwoOtherAttemptsAndSurvivesCopies()
		{
			var profile = LearningPolicy.Record(new Profile(), First.id, Card, true, false, _now.AddDays(-1));
			profile = LearningPolicy.Record(profile, First.id, Card, false, false, _now);
			var failed = profile.items.Single(x => x.id == Card.id);
			Assert.That(failed.failed, Is.True);
			Assert.That(failed.stage, Is.Zero);
			Assert.That(failed.successes, Is.EqualTo(1));
			Assert.That(failed.recalls, Is.EqualTo(1));
			Assert.That(failed.dueTicks, Is.EqualTo(_now.Ticks));
			Assert.That(failed.repairTicks, Is.Zero);
			Assert.That(LearningPolicy.SelectReview(_curriculum, profile.Copy(), _now), Is.Null);
			profile = LearningPolicy.Record(profile, First.id, First.exercises[1], true, false, _now);
			Assert.That(LearningPolicy.SelectReview(_curriculum, profile, _now), Is.Null);
			profile = LearningPolicy.Record(profile, First.id, First.exercises[2], true, false, _now);
			Assert.That(LearningPolicy.SelectReview(_curriculum, profile, _now).id, Is.EqualTo(Card.id));
			profile = LearningPolicy.Record(profile, First.id, Card, true, true, _now);
			var assisted = profile.items.Single(x => x.id == Card.id);
			Assert.That(assisted.failed, Is.True);
			Assert.That(assisted.successes, Is.EqualTo(1));
			Assert.That(assisted.recalls, Is.EqualTo(1));
			Assert.That(assisted.repairTicks, Is.EqualTo(_now.AddDays(1).Ticks));
			Assert.That(LearningPolicy.NeedsReview(assisted, _now), Is.False);
			Assert.That(LearningPolicy.NextDueTicks(profile, _now), Is.EqualTo(assisted.repairTicks));
		}

		[Test]
		public void UnsupportedVersionsAndInvalidEvidenceAreRejected()
		{
			var profile = LearningPolicy.Record(new Profile(), First.id, Card, true, false, _now);
			profile.version++;
			Assert.Throws<ArgumentException>(() => profile.Validate(_curriculum));
			profile.version = Profile.CurrentVersion;
			profile.items[0].recalls = 100;
			Assert.Throws<ArgumentException>(() => profile.Validate(_curriculum));
			profile.items[0].recalls = 1;
			profile.items[0].repairTicks = DateTime.MaxValue.Ticks + 1;
			Assert.Throws<ArgumentException>(() => profile.Validate(_curriculum));
			profile.items[0].repairTicks = 0;
			profile.items[0].id = " ";
			Assert.Throws<ArgumentException>(() => profile.Validate(_curriculum));
		}

		[UnityTest]
		public IEnumerator SessionStateMachineRejectsInvalidTransitionsAndHandlesEmptyContent()
		{
			var repository = new MemoryRepository { HoldWrites = true };
			var session = new LessonSession(_curriculum, repository, new Profile());
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Ready));
			Assert.That(session.Submit("hello", _now), Is.False);
			Assert.That(session.Skip(), Is.False);
			Assert.Throws<InvalidOperationException>(() => session.Next(_now));
			Assert.Throws<InvalidOperationException>(() => session.CompleteLesson());
			Assert.That(session.TryExit(), Is.True);

			session.Start(First, _now);
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Presenting));
			Assert.That(session.Submit(" ", _now), Is.False);
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Presenting));
			Assert.That(session.Submit(session.Current.answers[0], _now), Is.True);
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Answered));
			Assert.That(session.Submit(session.Current.answers[0], _now), Is.False);
			Assert.That(session.Profile.attempts, Is.Zero);

			var save = session.PersistAsync().GetAwaiter();
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Persisting));
			Assert.That(session.TryExit(), Is.False);
			repository.CompletePendingWrite();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Answered));
			Assert.That(session.Profile.attempts, Is.EqualTo(1));
			Assert.That(session.TryExit(), Is.True);
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Ready));
			Assert.That(session.Current, Is.Null);

			First.exercises = Array.Empty<Exercise>();
			session.Start(First, _now);
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Empty));
			Assert.That(session.Current, Is.Null);
			Assert.That(session.Submit("answer", _now), Is.False);
			Assert.That(session.TryExit(), Is.True);
		}

		[UnityTest]
		public IEnumerator PlannedSessionPreservesStepOrderAndExistingExerciseModes()
		{
			var exercises = new[]
			{
				_curriculum.Exercises.First(x => x.options.Length == 0 && !x.HasTokens && !x.HasPairs),
				_curriculum.Exercises.First(x => x.options.Length > 0 && !x.HasTokens && !x.HasPairs),
				_curriculum.Exercises.First(x => x.HasTokens && x.options.Length == 0 && !x.HasPairs),
				_curriculum.Exercises.First(x => x.HasPairs && x.options.Length == 0 && !x.HasTokens)
			};
			var plan = new SessionPlan
			{
				source = SessionPlanner.TodaySource,
				resumeUnitId = First.id,
				id = "test.plan",
				budget = 5,
				maxRepairs = 0,
				contentVersion = SessionPlanner.ContentVersion,
				steps = exercises.Select(exercise =>
				{
					var unit = _curriculum.UnitFor(exercise.id);
					return new SessionStep { unitId = unit.id, exerciseId = exercise.id };
				}).ToArray()
			};
			var repository = new MemoryRepository();
			var session = new LessonSession(_curriculum, repository, new Profile());

			session.StartPlan(plan, _now);

			for (int index = 0; index < exercises.Length; index++)
			{
				Assert.That(session.Current, Is.SameAs(exercises[index]));
				Assert.That(session.PlanStepNumber, Is.EqualTo(index + 1));
				Assert.That(session.PlanStepCount, Is.EqualTo(exercises.Length));
				Assert.That(session.UsesChoices, Is.EqualTo(index == 1));
				Assert.That(session.UsesAssembly, Is.EqualTo(index == 2));
				Assert.That(session.UsesPairs, Is.EqualTo(index == 3));
				Assert.That(session.Skip(), Is.True);
				var save = session.PersistAsync().GetAwaiter();
				while (!save.IsCompleted)
					yield return null;

				save.GetResult();
				Assert.That(session.Profile.attempts, Is.Zero);
				Assert.That(repository.Checkpoint.cursor, Is.EqualTo(index + 1));
				session.Next(_now);
			}

			Assert.That(session.PlanCompleted, Is.True);
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Completed));
			Assert.That(session.Current, Is.Null);
		}

		[UnityTest]
		public IEnumerator PlannedSessionCompletesAfterSavedIncorrectAnswerWithoutClaimingCanDo()
		{
			var curriculum = TestCurriculum.Create();
			var request = new SessionRequest
			{
				source = SessionPlanner.TodaySource,
				budget = 5,
				seed = 42,
				resumeUnitId = "test.greetings",
				maxRepairs = 0
			};
			var plan = SessionPlanner.Build(request, curriculum, new Profile(), _now);
			var session = new LessonSession(curriculum, new MemoryRepository(), new Profile());
			session.StartPlan(plan, _now);

			Assert.That(session.PlanStepCount, Is.EqualTo(1));
			Assert.That(session.Submit("not hello", _now), Is.True);
			Assert.That(session.LessonFinished, Is.True);
			Assert.That(session.CanDoConfirmed, Is.False);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			session.CompleteLesson();
			session.Next(_now);

			Assert.That(session.PlanCompleted, Is.True);
			Assert.That(session.Profile.attempts, Is.EqualTo(1));
			Assert.That(session.Profile.items.Single().recalls, Is.Zero);
			Assert.That(session.CanDoConfirmed, Is.False);
		}

		[UnityTest]
		public IEnumerator CompletedCheckpointClearBlocksOverlapAndCanRetryAfterFailedWrite()
		{
			var curriculum = TestCurriculum.Create();
			var profile = new Profile();
			var repository = new MemoryRepository();
			var plan = SessionPlanner.Build(new SessionRequest
			{
				source = SessionPlanner.TodaySource,
				budget = 5,
				seed = 42,
				resumeUnitId = "test.greetings",
				maxRepairs = 0
			}, curriculum, profile, _now);
			var session = new LessonSession(curriculum, repository, profile);
			session.StartPlan(plan, _now);
			Assert.That(session.Submit("hello", _now), Is.True);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			session.CompleteLesson();
			session.Next(_now);

			repository.HoldWrites = true;
			repository.Fail = true;
			var firstClear = session.ClearCheckpointAsync().GetAwaiter();
			var overlappingClear = session.ClearCheckpointAsync().GetAwaiter();
			bool exitWhileSaving = session.TryExit();
			repository.CompletePendingWrite();
			Assert.Throws<InvalidOperationException>(() => overlappingClear.GetResult());
			Assert.That(exitWhileSaving, Is.False);
			Assert.Throws<IOException>(() => firstClear.GetResult());
			Assert.That(session.LastCheckpoint, Is.Not.Null);
			Assert.That(repository.Writes, Is.EqualTo(2));

			repository.Fail = false;
			repository.HoldWrites = false;
			var retry = session.ClearCheckpointAsync().GetAwaiter();
			while (!retry.IsCompleted)
				yield return null;

			retry.GetResult();
			Assert.That(session.LastCheckpoint, Is.Null);
			Assert.That(repository.Checkpoint, Is.Null);
			Assert.That(repository.Snapshot.attempts, Is.EqualTo(1));
		}

		[UnityTest]
		public IEnumerator PlannedReviewAnswerPreservesSavedCourseRoute()
		{
			var reviewUnit = _curriculum.units.First(x => x.exercises.Length > 0);
			var exercise = reviewUnit.exercises[0];
			var resumeUnit = _curriculum.units.First(x => x.id != reviewUnit.id);
			var profile = LearningPolicy.Record(
				new Profile(), reviewUnit.id, exercise, true, false, _now.AddDays(-3), false);
			profile.items.Single(x => x.id == exercise.id).dueTicks = _now.AddDays(-1).Ticks;
			profile.lastUnit = resumeUnit.id;
			var plan = SessionPlanner.Build(
				new SessionRequest
				{
					source = SessionPlanner.ReviewOnlySource,
					budget = 5,
					seed = 42,
					resumeUnitId = reviewUnit.id,
					maxRepairs = 0
				},
				_curriculum,
				profile,
				_now);
			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);
			session.StartPlan(plan, _now);

			Assert.That(plan.resumeUnitId, Is.EqualTo(resumeUnit.id));
			Assert.That(session.Current, Is.SameAs(exercise));
			Assert.That(session.Submit(exercise.answers[0], _now), Is.True);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			Assert.That(session.Profile.lastUnit, Is.EqualTo(resumeUnit.id));
			session.Next(_now);
			Assert.That(session.PlanCompleted, Is.True);
		}

		[UnityTest]
		public IEnumerator PlannedSessionAddsOnlyConfiguredSpacedRepairsAndRemainsFinite()
		{
			var unit = _curriculum.units.First(x => x.exercises.Count(exercise => exercise.lesson == 1) >= 3);
			var exercises = unit.exercises.Where(x => x.lesson == 1).ToArray();
			var plan = new SessionPlan
			{
				source = SessionPlanner.TodaySource,
				resumeUnitId = unit.id,
				budget = 15,
				maxRepairs = 2,
				contentVersion = SessionPlanner.ContentVersion,
				steps = exercises.Select(exercise => new SessionStep { unitId = unit.id, exerciseId = exercise.id })
					.ToArray()
			};
			var session = new LessonSession(_curriculum, new MemoryRepository(), new Profile());
			session.StartPlan(plan, _now);
			int initialStepCount = session.PlanStepCount;
			int completedSteps = 0;

			while (!session.PlanCompleted)
			{
				Assert.That(session.Current, Is.Not.Null);
				Assert.That(session.PlanStepNumber, Is.EqualTo(completedSteps + 1));
				Assert.That(session.Submit("not an authored answer", _now), Is.True);
				Assert.That(session.CanDoConfirmed, Is.False);
				var save = session.PersistAsync().GetAwaiter();
				while (!save.IsCompleted)
					yield return null;

				save.GetResult();
				if (session.LessonFinished)
					session.CompleteLesson();

				session.Next(_now);
				completedSteps++;
				Assert.That(completedSteps, Is.LessThanOrEqualTo(initialStepCount + 2));
				Assert.That(session.PlanStepCount, Is.LessThanOrEqualTo(initialStepCount + 2));
			}

			Assert.That(completedSteps, Is.EqualTo(initialStepCount + 2));
			Assert.That(session.Profile.attempts, Is.EqualTo(completedSteps));
			Assert.That(session.Profile.items.All(x => x.recalls == 0), Is.True);
		}

		[Test]
		public void SkipDoesNotRecordAnAttemptAndAllowsSafeExit()
		{
			var session = new LessonSession(_curriculum, new MemoryRepository(), new Profile());
			session.Start(First, _now);

			Assert.That(session.Skip(), Is.True);
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Answered));
			Assert.That(session.Skipped, Is.True);
			Assert.That(session.Correct, Is.False);
			Assert.That(session.HasPendingSave, Is.False);
			Assert.That(session.Profile.attempts, Is.Zero);
			Assert.That(session.Submit(session.Current.answers[0], _now), Is.False);
			Assert.That(session.Skip(), Is.False);
			Assert.That(session.TryExit(), Is.True);
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Ready));
			Assert.That(session.Profile.attempts, Is.Zero);
		}

		[UnityTest]
		public IEnumerator SavedLessonCompletionWaitsForExplicitContinue()
		{
			var cards = First.exercises.Where(x => x.lesson == 1).ToArray();
			var profile = new Profile();
			foreach (var card in cards.Take(cards.Length - 1))
				profile = LearningPolicy.Record(profile, First.id, card, true, false, _now, false);

			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);
			session.Start(First, _now);
			Assert.That(session.Current, Is.SameAs(cards[^1]));
			Assert.That(session.Submit(session.Current.answers[0], _now), Is.True);
			Assert.That(session.LessonFinished, Is.True);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			session.CompleteLesson();
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Completed));
			Assert.That(session.Current, Is.SameAs(cards[^1]));
			Assert.Throws<InvalidOperationException>(() => session.CompleteLesson());

			session.Next(_now);
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Presenting));
			Assert.That(session.Current, Is.Not.Null);
		}

		[UnityTest]
		public IEnumerator SaveFailureRetriesSnapshotWithoutReplayingAnswer()
		{
			var repository = new MemoryRepository { Fail = true, HoldWrites = true };
			var session = new LessonSession(_curriculum, repository, new Profile());
			session.Start(First, _now);
			Assert.That(session.Submit(" ", _now), Is.False);
			Assert.That(session.Submit(session.Current.answers[0], _now), Is.True);
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Answered));
			Assert.That(session.Submit(session.Current.answers[0], _now), Is.False);
			string exerciseId = session.Current.id;
			var failure = session.PersistAsync();
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Persisting));
			var failed = failure.GetAwaiter();
			repository.CompletePendingWrite();
			while (!failed.IsCompleted)
				yield return null;

			Assert.Throws<IOException>(() => failed.GetResult());
			Assert.That(session.HasPendingSave, Is.True);
			Assert.That(session.State, Is.EqualTo(LessonSessionState.SaveError));
			Assert.That(session.Profile.attempts, Is.Zero);
			Assert.That(session.Submit(session.Current.answers[0], _now), Is.False);
			Assert.That(session.TryExit(), Is.False);
			Assert.That(repository.Snapshots, Has.Count.EqualTo(1));
			var failedSnapshot = repository.Snapshots[0];
			Assert.That(failedSnapshot.attempts, Is.EqualTo(1));
			Assert.That(failedSnapshot.items.Single().id, Is.EqualTo(exerciseId));
			Assert.That(failedSnapshot.items.Single().lastAttempt, Is.EqualTo(1));
			Assert.Throws<InvalidOperationException>(() => session.Next(_now));
			repository.Fail = false;
			var retry = session.PersistAsync().GetAwaiter();
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Persisting));
			repository.CompletePendingWrite();
			while (!retry.IsCompleted)
				yield return null;

			retry.GetResult();
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Answered));
			Assert.That(session.Profile.attempts, Is.EqualTo(1));
			Assert.That(repository.Snapshot.attempts, Is.EqualTo(1));
			Assert.That(repository.Snapshots, Has.Count.EqualTo(2));
			Assert.That(
				JsonUtility.ToJson(repository.Snapshots[1]),
				Is.EqualTo(JsonUtility.ToJson(failedSnapshot))
			);
			Assert.That(repository.Writes, Is.EqualTo(2));
			Assert.That(session.HasPendingSave, Is.False);
		}

		[UnityTest]
		public IEnumerator PlanCheckpointRetryCommitsTheSameAttemptOnlyOnce()
		{
			var curriculum = TestCurriculum.Create();
			var unit = curriculum.units.Single();
			var repository = new MemoryRepository { Fail = true };
			var session = new LessonSession(curriculum, repository, new Profile());
			var plan = SessionPlanner.Build(new SessionRequest
			{
				source = SessionPlanner.TodaySource,
				budget = 5,
				seed = 0,
				resumeUnitId = unit.id,
				maxRepairs = 2
			}, curriculum, session.Profile, _now);
			session.StartPlan(plan, _now);
			Assert.That(session.Submit(session.Current.answers[0], _now), Is.True);
			var failedSave = session.PersistAsync(12.5d).GetAwaiter();
			while (!failedSave.IsCompleted)
				yield return null;

			Assert.Throws<IOException>(() => failedSave.GetResult());
			Assert.That(session.State, Is.EqualTo(LessonSessionState.SaveError));
			Assert.That(session.Profile.attempts, Is.Zero);
			Assert.That(repository.SaveStates, Has.Count.EqualTo(1));
			var failedCheckpoint = repository.SaveStates[0].checkpoint;
			Assert.That(failedCheckpoint, Is.Not.Null);
			Assert.That(failedCheckpoint.cursor, Is.EqualTo(1));
			Assert.That(failedCheckpoint.activeSeconds, Is.EqualTo(12.5d));
			Assert.That(failedCheckpoint.outcomes, Has.Length.EqualTo(1));

			repository.Fail = false;
			var retry = session.PersistAsync(17.5d).GetAwaiter();
			while (!retry.IsCompleted)
				yield return null;

			retry.GetResult();
			var committedCheckpoint = repository.SaveStates[1].checkpoint;
			Assert.That(session.Profile.attempts, Is.EqualTo(1));
			Assert.That(repository.Snapshot.attempts, Is.EqualTo(1));
			Assert.That(committedCheckpoint.cursor, Is.EqualTo(1));
			Assert.That(committedCheckpoint.activeSeconds, Is.EqualTo(17.5d));
			Assert.That(committedCheckpoint.contentVersion, Is.EqualTo(SessionPlanner.ContentVersion));
			Assert.That(committedCheckpoint.attemptId, Is.EqualTo(failedCheckpoint.attemptId));
			Assert.That(committedCheckpoint.outcomes[0].attemptId, Is.EqualTo(failedCheckpoint.outcomes[0].attemptId));
			Assert.That(session.HasPendingSave, Is.False);
		}

		[UnityTest]
		public IEnumerator PlanCheckpointIncludesRepairUnlockedByCommittedAction()
		{
			var exercises = _curriculum.Exercises
				.Where(card => card.options.Length == 0 && !card.HasTokens && !card.HasPairs)
				.Take(3)
				.ToArray();
			Assert.That(exercises, Has.Length.EqualTo(3));
			var plan = new SessionPlan
			{
				id = "test.repair-checkpoint",
				source = SessionPlanner.TodaySource,
				resumeUnitId = _curriculum.UnitFor(exercises[0].id).id,
				budget = 5,
				maxRepairs = 2,
				contentVersion = SessionPlanner.ContentVersion,
				steps = exercises.Select(exercise => new SessionStep
				{
					unitId = _curriculum.UnitFor(exercise.id).id,
					exerciseId = exercise.id
				}).ToArray()
			};
			var repository = new MemoryRepository();
			var session = new LessonSession(_curriculum, repository, new Profile());
			session.StartPlan(plan, _now);

			for (int index = 0; index < exercises.Length; index++)
			{
				string answer = index == 0 ? "__incorrect_checkpoint_answer__" : exercises[index].answers[0];
				Assert.That(session.Submit(answer, _now), Is.True);
				var save = session.PersistAsync().GetAwaiter();
				while (!save.IsCompleted)
					yield return null;

				save.GetResult();
				if (index + 1 < exercises.Length)
					session.Next(_now);
			}

			var checkpoint = repository.Checkpoint;
			Assert.That(checkpoint.cursor, Is.EqualTo(3));
			Assert.That(checkpoint.plan.steps, Has.Length.EqualTo(4));
			Assert.That(checkpoint.plan.steps[3].isRepair, Is.True);
			Assert.That(checkpoint.plan.steps[3].exerciseId, Is.EqualTo(exercises[0].id));
		}

		[Test]
		public void SessionBudgetRestoresElapsedTimeAndSessionOutcomes()
		{
			var clock = new FakeClock { MonotonicSeconds = 50d };
			var budget = new SessionBudget(clock);
			budget.Restore(10, 123.5d, new[]
			{
				new SessionStepOutcome { lessonFinished = true, canDoConfirmed = true, canDo = "Can do A" },
				new SessionStepOutcome { lessonFinished = true, canDoConfirmed = true, canDo = "Can do A" },
				new SessionStepOutcome { lessonFinished = true }
			});

			Assert.That(budget.Minutes, Is.EqualTo(10));
			Assert.That(budget.ActiveSeconds, Is.EqualTo(123.5d));
			Assert.That(budget.Lessons, Is.EqualTo(3));
			Assert.That(budget.CanDo, Is.EqualTo(new[] { "Can do A" }));
			budget.Begin();
			clock.MonotonicSeconds += 4d;
			Assert.That(budget.ActiveSeconds, Is.EqualTo(127.5d));
		}

		[UnityTest]
		public IEnumerator ProgressRoundTripsAndOptionsBecomeRecallAfterRestart()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			var repository = new ProfileRepository(new SaveStore(directory), _curriculum);
			var profile = LearningPolicy.Record(new Profile(), First.id, Card, true, false, _now, false);
			var save = repository.SaveAsync(profile).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			var loaded = load.GetResult();
			Assert.That(loaded.items[0].dueTicks, Is.EqualTo(profile.items[0].dueTicks));
			var session = new LessonSession(_curriculum, repository, loaded);
			session.Start(First, _now.AddDays(1));
			Assert.That(session.Current.id, Is.EqualTo(Card.id));
			Assert.That(session.UsesChoices, Is.False);
		}

		[UnityTest]
		public IEnumerator EmptyCheckpointShellLoadsAsNoCheckpoint()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			var repository = new ProfileRepository(new SaveStore(directory), _curriculum);
			var profile = new Profile();
			var save = repository.SaveAsync(profile).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			var path = Path.Combine(directory, ProfileRepository.Slot + ".json");
			var document = JsonUtility.FromJson<ProfileDocument>(File.ReadAllText(path));
			Assert.That(document.CheckpointOrNull, Is.Null);

			File.WriteAllText(path, JsonUtility.ToJson(new ProfileDocument
			{
				version = profile.version,
				attempts = profile.attempts,
				lastUnit = profile.lastUnit,
				items = profile.items,
				recentReviews = profile.recentReviews,
				checkpoint = new SessionCheckpoint { plan = new SessionPlan() }
			}));
			var load = repository.LoadStateAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			Assert.That(load.GetResult().checkpoint, Is.Null);
		}

		[UnityTest]
		public IEnumerator IncompleteCheckpointRequiresExplicitDiscardAndPreservesProfile()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(directory);
			string path = Path.Combine(directory, ProfileRepository.Slot + ".json");
			var profile = LearningPolicy.Record(new Profile(), First.id, Card, true, false, _now);
			var document = new ProfileDocument
			{
				version = profile.version,
				attempts = profile.attempts,
				lastUnit = profile.lastUnit,
				items = profile.items,
				recentReviews = profile.recentReviews,
				checkpoint = new SessionCheckpoint { cursor = 1, activeSeconds = 1d }
			};
			string damaged = JsonUtility.ToJson(document);
			File.WriteAllText(path, damaged);
			var repository = new ProfileRepository(new SaveStore(directory), _curriculum);
			var load = repository.LoadStateAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			var saveState = load.GetResult();
			Assert.That(saveState.checkpointUnavailable, Is.True);
			Assert.That(saveState.checkpoint, Is.Null);
			Assert.That(saveState.profile.attempts, Is.EqualTo(profile.attempts));
			Assert.That(File.ReadAllText(path), Is.EqualTo(damaged));

			var blocked = repository.SaveAsync(saveState.profile).GetAwaiter();
			while (!blocked.IsCompleted)
				yield return null;

			Assert.Throws<InvalidOperationException>(() => blocked.GetResult());
			Assert.That(File.ReadAllText(path), Is.EqualTo(damaged));

			var session = new LessonSession(
				_curriculum,
				repository,
				saveState.profile,
				saveState.checkpoint,
				saveState.checkpointUnavailable
			);
			var discard = session.DiscardUnavailableCheckpointAsync().GetAwaiter();
			while (!discard.IsCompleted)
				yield return null;

			discard.GetResult();
			var cleared = JsonUtility.FromJson<ProfileDocument>(File.ReadAllText(path));
			Assert.That(cleared.CheckpointOrNull, Is.Null);
			Assert.That(cleared.ToProfile().attempts, Is.EqualTo(profile.attempts));
			Assert.That(session.CheckpointUnavailable, Is.False);
		}

		[UnityTest]
		public IEnumerator UnsupportedCheckpointContentVersionKeepsCommittedProfile()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			var repository = new ProfileRepository(new SaveStore(directory), _curriculum);
			var profile = LearningPolicy.Record(new Profile(), First.id, Card, true, false, _now);
			var checkpoint = CreateValidCheckpoint(profile);
			var save = repository.SaveAsync(profile, checkpoint).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			string path = Path.Combine(directory, ProfileRepository.Slot + ".json");
			var document = JsonUtility.FromJson<ProfileDocument>(File.ReadAllText(path));
			document.checkpoint.contentVersion = "older-content";
			string staleSave = JsonUtility.ToJson(document);
			File.WriteAllText(path, staleSave);

			var restarted = new ProfileRepository(new SaveStore(directory), _curriculum);
			var load = restarted.LoadStateAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			var state = load.GetResult();
			Assert.That(state.checkpointUnavailable, Is.True);
			Assert.That(state.checkpoint, Is.Null);
			Assert.That(state.profile.attempts, Is.EqualTo(profile.attempts));
			Assert.That(state.profile.items.Single().id, Is.EqualTo(Card.id));
			Assert.That(File.ReadAllText(path), Is.EqualTo(staleSave));
		}

		[UnityTest]
		public IEnumerator MissingCheckpointExerciseKeepsCommittedProfile()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			var repository = new ProfileRepository(new SaveStore(directory), _curriculum);
			var profile = LearningPolicy.Record(new Profile(), First.id, Card, true, false, _now);
			var checkpoint = CreateValidCheckpoint(profile);
			var save = repository.SaveAsync(profile, checkpoint).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			string path = Path.Combine(directory, ProfileRepository.Slot + ".json");
			var document = JsonUtility.FromJson<ProfileDocument>(File.ReadAllText(path));
			document.checkpoint.plan.steps[0].exerciseId = "removed.exercise";
			string staleSave = JsonUtility.ToJson(document);
			File.WriteAllText(path, staleSave);

			var restarted = new ProfileRepository(new SaveStore(directory), _curriculum);
			var load = restarted.LoadStateAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			var state = load.GetResult();
			Assert.That(state.checkpointUnavailable, Is.True);
			Assert.That(state.checkpoint, Is.Null);
			Assert.That(state.profile.attempts, Is.EqualTo(profile.attempts));
			Assert.That(state.profile.items.Single().id, Is.EqualTo(Card.id));
			Assert.That(File.ReadAllText(path), Is.EqualTo(staleSave));
		}

		[UnityTest]
		public IEnumerator UnavailableCheckpointNeedsSuccessfulDiscardBeforeStarting()
		{
			var profile = LearningPolicy.Record(new Profile(), First.id, Card, true, false, _now);
			var repository = new MemoryRepository
			{
				Snapshot = profile.Copy(),
				CheckpointUnavailable = true,
				Fail = true
			};
			var session = new LessonSession(_curriculum, repository, profile, null, true);
			var plan = SessionPlanner.Build(new SessionRequest
			{
				source = SessionPlanner.TodaySource,
				budget = 5,
				seed = profile.attempts,
				resumeUnitId = First.id,
				maxRepairs = 0
			}, _curriculum, profile, _now);

			Assert.Throws<InvalidOperationException>(() => session.StartPlan(plan, _now));
			var failed = session.DiscardUnavailableCheckpointAsync().GetAwaiter();
			while (!failed.IsCompleted)
				yield return null;

			Assert.Throws<IOException>(() => failed.GetResult());
			Assert.That(session.CheckpointUnavailable, Is.True);
			Assert.That(repository.Snapshot.attempts, Is.EqualTo(profile.attempts));

			repository.Fail = false;
			var retry = session.DiscardUnavailableCheckpointAsync().GetAwaiter();
			while (!retry.IsCompleted)
				yield return null;

			retry.GetResult();
			Assert.That(session.CheckpointUnavailable, Is.False);
			Assert.That(repository.Snapshot.attempts, Is.EqualTo(profile.attempts));
			Assert.That(repository.Checkpoint, Is.Null);
			session.StartPlan(plan, _now);
			Assert.That(session.Current, Is.Not.Null);
		}

		[UnityTest]
		public IEnumerator DamagedSaveIsPreserved()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(directory);
			string path = Path.Combine(directory, ProfileRepository.Slot + ".json");
			const string damaged = "{ definitely not valid JSON";
			File.WriteAllText(path, damaged);
			var repository = new ProfileRepository(new SaveStore(directory), _curriculum);
			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			Assert.Throws<InvalidSaveDataException>(() => load.GetResult());
			Assert.That(File.ReadAllText(path), Is.EqualTo(damaged));
		}

		[UnityTest]
		public IEnumerator ReviewCapPersistsAcrossSessionRestarts()
		{
			var profile = new Profile();
			foreach (var exercise in First.exercises)
				profile = LearningPolicy.Record(profile, First.id, exercise, true, false, _now);
			profile.recentReviews = new() { true, false, true, false };
			var repository = new MemoryRepository();
			var session = new LessonSession(_curriculum, repository, profile);
			session.Start(Second, _now.AddDays(2));
			Assert.That(Second.exercises.Contains(session.Current), Is.True);
			session.Submit(session.Current.answers[0], _now.AddDays(2));
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			var restarted = new LessonSession(_curriculum, repository, repository.Snapshot);
			Assert.That(restarted.Profile.recentReviews.Count, Is.EqualTo(4));
			Assert.That(restarted.Profile.lastUnit, Is.EqualTo(Second.id));
		}

		[UnityTest]
		public IEnumerator MissingSchemaCannotBecomeAnEmptyProfile()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(directory);
			string path = Path.Combine(directory, ProfileRepository.Slot + ".json");
			File.WriteAllText(path, "{}");
			var repository = new ProfileRepository(new SaveStore(directory), _curriculum);
			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			Assert.Throws<InvalidSaveDataException>(() => load.GetResult());
			Assert.That(File.ReadAllText(path), Is.EqualTo("{}"));
		}

		[UnityTest]
		public IEnumerator TopicPracticeRespectsMistakeSpacingWhenReviewsAreCapped()
		{
			var profile = new Profile();
			foreach (var card in First.exercises.Skip(1))
				profile = LearningPolicy.Record(profile, First.id, card, true, false, _now);
			profile = LearningPolicy.Record(profile, First.id, Card, false, false, _now);
			profile.recentReviews = new() { true, false, true, false };
			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);
			session.Start(First, _now);
			Assert.That(session.Current.id, Is.Not.EqualTo(Card.id));
			session.Submit(session.Current.answers[0], _now);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			session.Next(_now);
			Assert.That(session.Current.id, Is.Not.EqualTo(Card.id));
			session.Submit(session.Current.answers[0], _now);
			save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			session.Next(_now);
			Assert.That(session.Current.id, Is.EqualTo(Card.id));
		}

		[UnityTest]
		public IEnumerator DueReviewUsesNewContextAndRecordsRecallUnderOriginalId()
		{
			var unit = _curriculum.units.Single(x => x.id == "b1.phrasal-actions");
			var card = unit.exercises[0];
			var repository = new MemoryRepository();
			var fresh = new LessonSession(_curriculum, repository, new Profile());
			fresh.Start(unit, _now);
			Assert.That(fresh.UsesChoices, Is.True);
			Assert.That(fresh.AlternateContext, Is.Null);
			var recognized = LearningPolicy.Record(new Profile(), unit.id, card, true, false, _now, false);
			var session = new LessonSession(_curriculum, repository, recognized);
			session.Start(unit, _now);
			Assert.That(session.AlternateContext, Is.Null);
			var due = _now.AddDays(1);
			session.Start(unit, due);
			Assert.That(session.AlternateContext.context, Does.Contain("radio"));
			Assert.That(session.UsesChoices, Is.False);
			Assert.That(session.Submit("turn it off", due), Is.True);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
			{
				yield return null;
			}
			save.GetResult();
			var saved = repository.Snapshot.items.Single();
			Assert.That(saved.id, Is.EqualTo(card.id));
			Assert.That(saved.delayedRecalls, Is.EqualTo(1));
			Assert.That(session.TryExit(), Is.True);
			session.Start(unit, due.AddDays(3));
			Assert.That(session.Current.id, Is.EqualTo(card.id));
			Assert.That(session.AlternateContext, Is.Null);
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
			{
				profile = LearningPolicy.Record(profile, unit.id, other, true, false, _now);
			}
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
			Assert.Throws<InvalidOperationException>(() => session.Next(_now));
			Assert.That(session.Unit, Is.SameAs(Second));
			Assert.That(session.Current, Is.SameAs(vocabulary));
			Assert.That(session.Profile.lastUnit, Is.EqualTo(Second.id));
		}

		[UnityTest]
		public IEnumerator MainPracticeStoresResumeUnitAndAdvancesAfterUnitCompletion()
		{
			var unit = First;
			var lastExercise = unit.exercises.Last(x =>
				x.options.Length == 0 && !x.HasTokens && !x.HasPairs && !x.HasTranscript && !x.IsOpenResponse
			);
			var profile = new Profile();
			foreach (var exercise in unit.exercises.Where(x => x != lastExercise))
				profile = LearningPolicy.Record(profile, unit.id, exercise, true, false, _now);

			var repository = new MemoryRepository();
			var session = new LessonSession(_curriculum, repository, profile);
			session.Start(unit, _now);
			Assert.That(session.Current, Is.SameAs(lastExercise));
			Assert.That(session.Submit(lastExercise.answers[0], _now), Is.True);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			Assert.That(session.Profile.lastUnit, Is.EqualTo(unit.id));
			Assert.That(session.LessonFinished, Is.True);
			session.CompleteLesson();
			session.Next(_now);
			Assert.That(session.Unit, Is.SameAs(Second));
			Assert.That(session.CurrentExerciseUnit, Is.SameAs(Second));
		}

		[UnityTest]
		public IEnumerator ManualPracticeEndsAfterOneAuthoredLessonAndPreservesResumeUnit()
		{
			var cards = First.exercises.Where(x => x.lesson == 1).ToArray();
			var profile = new Profile { lastUnit = Second.id };
			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);
			session.StartManualPractice(First, _now);

			Assert.That(session.Source, Is.EqualTo(SessionPlanner.ManualPracticeSource));
			Assert.That(session.Current, Is.SameAs(cards[0]));
			for (int index = 0; index < cards.Length; index++)
			{
				Assert.That(session.Current, Is.SameAs(cards[index]));
				Assert.That(session.Submit(session.Current.answers[0], _now), Is.True);
				Assert.That(session.Profile.lastUnit, Is.EqualTo(Second.id));
				var save = session.PersistAsync().GetAwaiter();
				while (!save.IsCompleted)
					yield return null;

				save.GetResult();
				if (index == cards.Length - 1)
				{
					Assert.That(session.LessonFinished, Is.True);
					session.CompleteLesson();
				}
				else
				{
					Assert.That(session.LessonFinished, Is.False);
				}

				session.Next(_now);
			}

			Assert.That(session.State, Is.EqualTo(LessonSessionState.Completed));
			Assert.That(session.Current, Is.Null);
			Assert.That(session.Profile.lastUnit, Is.EqualTo(Second.id));
		}

		[Test]
		public void ManualPracticeStartsWithOnlyUnattemptedCardsFromTheNextLesson()
		{
			var cards = First.exercises.Where(x => x.lesson == 1).ToArray();
			var profile = new Profile();
			foreach (var card in cards.Take(cards.Length - 1))
				profile = LearningPolicy.Record(profile, First.id, card, true, false, _now);
			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);

			session.StartManualPractice(First, _now);

			Assert.That(session.Current, Is.SameAs(cards[^1]));
			Assert.That(session.Submit(cards[^1].answers[0], _now), Is.True);
			Assert.That(session.LessonFinished, Is.True);
		}

		[Test]
		public void ManualPracticeDoesNotPullDueReviewFromAnotherUnit()
		{
			var dueExercise = Second.exercises[0];
			var profile = LearningPolicy.Record(new Profile(), Second.id, dueExercise, true, false, _now);
			profile.items.Single(x => x.id == dueExercise.id).dueTicks = _now.AddDays(-1).Ticks;
			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);

			session.StartManualPractice(First, _now);

			Assert.That(session.Source, Is.EqualTo(SessionPlanner.ManualPracticeSource));
			Assert.That(session.CurrentExerciseUnit, Is.SameAs(First));
			Assert.That(First.exercises, Does.Contain(session.Current));
		}

		[Test]
		public void PersonalVocabularyBuildsStableRecallStepsForTodayAndReviewOnly()
		{
			var entry = CreatePersonalEntry("personal-issue", "issue", "a problem");
			entry.example = "There is an issue with the schedule.";
			_curriculum.SetPersonalVocabularyEntries(new[] { entry });
			var unit = _curriculum.PersonalUnitForEntry(entry.id);

			Assert.That(unit.exercises, Has.Length.EqualTo(2));
			Assert.That(unit.exercises.Select(exercise => exercise.id).Distinct().Count(), Is.EqualTo(2));
			Assert.That(unit.exercises.All(exercise => !exercise.IsDialogue && !exercise.transfer), Is.True);
			Assert.That(PersonalVocabularyCurriculumBuilder.Build(new[] { entry })[0].exercises.Select(exercise => exercise.id),
				Is.EqualTo(unit.exercises.Select(exercise => exercise.id)));

			var profile = LearningPolicy.Record(
				new Profile { lastUnit = First.id }, unit.id, unit.exercises[0], true, false,
				_now.AddDays(-3), updateResumeUnit: false
			);
			profile.items.Single(item => item.id == unit.exercises[0].id).dueTicks = _now.AddDays(-1).Ticks;
			var reviewPlan = SessionPlanner.Build(
				new SessionRequest { source = SessionPlanner.ReviewOnlySource, budget = 5, seed = 4 },
				_curriculum,
				profile,
				_now
			);
			var todayPlan = SessionPlanner.Build(
				new SessionRequest { source = SessionPlanner.TodaySource, budget = 5, seed = 4 },
				_curriculum,
				profile,
				_now
			);

			Assert.That(reviewPlan.steps, Has.Length.EqualTo(1));
			Assert.That(reviewPlan.steps[0].source, Is.EqualTo(SessionPlanner.PersonalVocabularySource));
			Assert.That(reviewPlan.steps[0].personalEntryId, Is.EqualTo(entry.id));
			Assert.That(reviewPlan.personalVocabularyVersion, Is.EqualTo(_curriculum.PersonalVocabularyVersion));
			Assert.That(todayPlan.steps.Any(step => step.source == SessionPlanner.PersonalVocabularySource), Is.True);

			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);
			Assert.That(session.PendingCount(_now), Is.EqualTo(1));
			session.UpdatePersonalVocabularyEntries(Array.Empty<PersonalEntry>());
			Assert.That(session.PendingCount(_now), Is.Zero);
			Assert.That(LearningPolicy.SelectReview(_curriculum, profile, _now), Is.Null);
		}

		[UnityTest]
		public IEnumerator PersonalVocabularyManualRecallSelfChecksUnknownAnswersWithoutClaimingMastery()
		{
			var entry = CreatePersonalEntry("personal-coffee", "coffee", "a drink");
			_curriculum.SetPersonalVocabularyEntries(new[] { entry });
			var session = new LessonSession(_curriculum, new MemoryRepository(), new Profile());
			session.StartManualPractice(_curriculum.PersonalUnitForEntry(entry.id), _now);

			Assert.That(session.CurrentIsPersonalVocabulary, Is.True);
			Assert.That(session.Submit("a different unlisted response", _now), Is.True);
			Assert.That(session.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(session.CanDoConfirmed, Is.False);
			var selfCheckSave = session.PersistAsync().GetAwaiter();
			while (!selfCheckSave.IsCompleted)
				yield return null;
			selfCheckSave.GetResult();
			Assert.That(session.Profile.attempts, Is.Zero);
			Assert.That(session.Profile.items, Is.Empty);

			session.Next(_now);
			Assert.That(session.Submit(session.Current.answers[0], _now), Is.True);
			Assert.That(session.Correct, Is.True);
			Assert.That(session.CanDoConfirmed, Is.False);
			var recallSave = session.PersistAsync().GetAwaiter();
			while (!recallSave.IsCompleted)
				yield return null;
			recallSave.GetResult();

			Assert.That(session.Profile.attempts, Is.EqualTo(1));
			Assert.That(session.Profile.items.Single().recalls, Is.EqualTo(1));
			Assert.That(session.Profile.lastUnit, Is.Empty);
			Assert.That(session.SkillProfile.skills, Is.Empty);
		}

		[UnityTest]
		public IEnumerator PersonalVocabularyCheckpointBecomesUnavailableWhenItsContentChanges()
		{
			var entry = CreatePersonalEntry("personal-meeting", "meeting", "an arranged discussion");
			_curriculum.SetPersonalVocabularyEntries(new[] { entry });
			var unit = _curriculum.PersonalUnitForEntry(entry.id);
			var profile = LearningPolicy.Record(
				new Profile { lastUnit = First.id }, unit.id, unit.exercises[0], true, false,
				_now.AddDays(-3), updateResumeUnit: false
			);
			profile.items.Single(item => item.id == unit.exercises[0].id).dueTicks = _now.AddDays(-1).Ticks;
			var repository = new MemoryRepository();
			var session = new LessonSession(_curriculum, repository, profile);
			var plan = SessionPlanner.Build(
				new SessionRequest { source = SessionPlanner.ReviewOnlySource, budget = 5, seed = 9 },
				_curriculum,
				profile,
				_now
			);
			session.StartPlan(plan, _now);
			Assert.That(session.Submit(session.Current.answers[0], _now), Is.True);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;
			save.GetResult();
			var staleCheckpoint = session.LastCheckpoint;
			Assert.That(session.HasPersonalVocabularyCheckpoint, Is.True);

			entry.example = "The meeting starts at nine.";
			session.UpdatePersonalVocabularyEntries(new[] { entry });

			Assert.That(session.CheckpointUnavailable, Is.True);
			Assert.That(session.LastCheckpoint, Is.Null);
			Assert.Throws<ArgumentException>(() => staleCheckpoint.Validate(_curriculum));
		}

		[Test]
		public void ManualPracticeCanFinishAfterSkippingItsLastCard()
		{
			var session = new LessonSession(_curriculum, new MemoryRepository(), new Profile());
			session.StartManualPractice(First, _now);

			while (session.Current != null)
			{
				Assert.That(session.Skip(), Is.True);
				session.Next(_now);
			}

			Assert.That(session.State, Is.EqualTo(LessonSessionState.Completed));
			Assert.That(session.TryExit(), Is.True);
		}

		[UnityTest]
		public IEnumerator HintLadderMarksResponseAssistedBeforeEveryRungAndStopsAfterModel()
		{
			var session = new LessonSession(_curriculum, new MemoryRepository(), new Profile());
			session.StartManualPractice(First, _now);

			for (int rung = 1; rung <= 4; rung++)
			{
				Assert.That(session.RevealNextHint(), Is.EqualTo(rung));
				Assert.That(session.Assisted, Is.True);
				Assert.That(session.HintRung, Is.EqualTo(rung));
			}

			Assert.That(session.RevealNextHint(), Is.EqualTo(4));
			Assert.That(session.Submit(session.Current.answers[0], _now), Is.True);
			Assert.That(session.Correct, Is.True);
			Assert.That(session.CanDoConfirmed, Is.False);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			var progress = session.Profile.items.Single(x => x.id == session.Current.id);
			Assert.That(progress.successes, Is.Zero);
			Assert.That(progress.recalls, Is.Zero);
			Assert.That(session.RevealNextHint(), Is.Zero);
			Assert.That(session.HintRung, Is.EqualTo(4));
		}

		[Test]
		public void ColdRecallRequiresAnAttemptedExerciseAndAnExitedSession()
		{
			var candidate = _curriculum.Exercises.First(x =>
				x.options.Length > 0 || x.HasTokens || x.HasPairs
			);
			var session = new LessonSession(_curriculum, new MemoryRepository(), new Profile());
			Assert.Throws<ArgumentException>(() => session.StartColdRecall(candidate.id, _now));
			session.StartManualPractice(First, _now);
			Assert.Throws<InvalidOperationException>(() => session.StartColdRecall(candidate.id, _now));
			Assert.That(session.Current, Is.Not.Null);
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Presenting));
		}

		[UnityTest]
		public IEnumerator ColdRecallUsesTypedIndependentEvidenceOnlyAfterTheAnswer()
		{
			var candidate = _curriculum.Exercises.First(x =>
				x.options.Length > 0 || x.HasTokens || x.HasPairs
			);
			var unit = _curriculum.UnitFor(candidate.id);
			var profile = LearningPolicy.Record(new Profile(), unit.id, candidate, true, false, _now.AddDays(-2));
			var previous = profile.items.Single(x => x.id == candidate.id).Copy();
			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);

			session.StartColdRecall(candidate.id, _now);

			Assert.That(session.IsColdRecall, Is.True);
			Assert.That(session.UsesChoices || session.UsesAssembly || session.UsesPairs, Is.False);
			Assert.That(session.Assisted, Is.False);
			Assert.That(session.Profile.attempts, Is.EqualTo(profile.attempts));
			Assert.That(session.Submit(candidate.answers[0], _now), Is.True);
			Assert.That(session.CanDoConfirmed, Is.False);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			var result = session.Profile.items.Single(x => x.id == candidate.id);
			Assert.That(result.successes, Is.EqualTo(previous.successes + 1));
			Assert.That(result.recalls, Is.EqualTo(previous.recalls + 1));
			Assert.That(session.Profile.attempts, Is.EqualTo(profile.attempts + 1));
		}

		[UnityTest]
		public IEnumerator GlobalReviewPreservesResumeUnitAndSelectedCoursePosition()
		{
			var selected = First;
			var owner = _curriculum.units.Single(x => x.id == "b1.phrasal-actions");
			var reviewCard = owner.exercises[0];
			var profile = LearningPolicy.Record(new Profile(), owner.id, reviewCard, true, false, _now.AddDays(-10));
			foreach (var exercise in selected.exercises)
				profile = LearningPolicy.Record(profile, selected.id, exercise, true, false, _now.AddDays(-10));

			string resumeUnit = _curriculum.units[0].id;
			profile.lastUnit = resumeUnit;
			var repository = new MemoryRepository();
			var session = new LessonSession(_curriculum, repository, profile);
			session.Start(selected, _now);
			Assert.That(session.Current, Is.SameAs(reviewCard));
			Assert.That(_curriculum.UnitFor(session.Current.id), Is.SameAs(owner));
			Assert.That(session.CurrentExerciseUnit, Is.SameAs(owner));
			Assert.That(session.Unit, Is.SameAs(selected));
			Assert.That(session.LessonFinished, Is.False);
			Assert.That(session.Submit(reviewCard.answers[0], _now), Is.True);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			Assert.That(session.Profile.items.Single(x => x.id == reviewCard.id).recalls, Is.EqualTo(2));
			Assert.That(session.Profile.lastUnit, Is.EqualTo(resumeUnit));
			session.Next(_now);
			Assert.That(session.Unit, Is.SameAs(selected));
		}

		[Test]
		public void LessonCompletionConfirmsCanDoOnlyAfterIndependentTypedSuccess()
		{
			var incorrect = CreateCompletableLessonSession();
			Assert.That(incorrect.Session.Submit(incorrect.Card.answers[0] + " incorrect", _now), Is.True);
			Assert.That(incorrect.Session.LessonFinished, Is.True);
			Assert.That(incorrect.Session.CanDoConfirmed, Is.False);

			var assisted = CreateCompletableLessonSession();
			assisted.Session.UseHint();
			Assert.That(assisted.Session.Submit(assisted.Card.answers[0], _now), Is.True);
			Assert.That(assisted.Session.LessonFinished, Is.True);
			Assert.That(assisted.Session.CanDoConfirmed, Is.False);

			var guidedCard = First.exercises.First(x =>
				x.lesson > 0 && (x.options.Length > 0 || x.HasTokens || x.HasPairs)
			);
			var guided = CreateCompletableLessonSession(guidedCard);
			Assert.That(guided.Session.Submit(guided.Card.answers[0], _now), Is.True);
			Assert.That(guided.Session.LessonFinished, Is.True);
			Assert.That(guided.Session.CanDoConfirmed, Is.False);

			var independent = CreateCompletableLessonSession();
			Assert.That(independent.Session.Submit(independent.Card.answers[0], _now), Is.True);
			Assert.That(independent.Session.LessonFinished, Is.True);
			Assert.That(independent.Session.CanDoConfirmed, Is.True);
		}

		[UnityTest]
		public IEnumerator IncorrectAnswersUseAtMostTwoSpacedRepairsAndFinishLesson()
		{
			var curriculum = CreateRepairCurriculum();
			var unit = curriculum.units[0];
			var session = new LessonSession(curriculum, new MemoryRepository(), new Profile());
			var presented = new List<string>();
			session.Start(unit, _now);

			for (int attempt = 0; attempt < 24 && !session.LessonFinished; attempt++)
			{
				var exercise = session.Current;
				presented.Add(exercise.id);
				Assert.That(session.Submit(exercise.answers[0] + " incorrect", _now), Is.True);
				var save = session.PersistAsync().GetAwaiter();
				while (!save.IsCompleted)
					yield return null;

				save.GetResult();
				if (!session.LessonFinished)
					session.Next(_now);
			}

			Assert.That(session.LessonFinished, Is.True);
			Assert.That(presented.Distinct().Count(), Is.EqualTo(8));
			Assert.That(presented.Count - 8, Is.InRange(1, 2));
			Assert.That(presented.GroupBy(id => id).All(group => group.Count() <= 2), Is.True);
			for (int index = 1; index < presented.Count; index++)
				Assert.That(presented[index], Is.Not.EqualTo(presented[index - 1]));

			foreach (var repeat in presented
				.GroupBy(id => id)
				.Where(group => group.Count() > 1))
			{
				int first = presented.IndexOf(repeat.Key);
				int second = presented.FindIndex(first + 1, id => id == repeat.Key);
				Assert.That(second - first, Is.GreaterThanOrEqualTo(LearningPolicy.MistakeSpacing + 1));
			}
			Assert.That(session.CanDoConfirmed, Is.False);
		}

		[Test]
		public void FailedOrAssistedVocabularyKeepsChoicesUntilAnUnassistedSuccess()
		{
			var unit = First;
			var card = unit.exercises.First(x => !string.IsNullOrEmpty(x.vocabularyTerm));
			var failed = LearningPolicy.Record(new Profile(), unit.id, card, false, false, _now, false);
			var retry = new LessonSession(_curriculum, new MemoryRepository(), failed);
			retry.StartVocabulary(card.id, _now);
			Assert.That(retry.UsesChoices, Is.True);

			var assisted = LearningPolicy.Record(failed, unit.id, card, true, true, _now);
			var assistedRetry = new LessonSession(_curriculum, new MemoryRepository(), assisted);
			assistedRetry.StartVocabulary(card.id, _now);
			Assert.That(assistedRetry.UsesChoices, Is.True);

			var recognized = LearningPolicy.Record(failed, unit.id, card, true, false, _now, false);
			var recall = new LessonSession(_curriculum, new MemoryRepository(), recognized);
			recall.StartVocabulary(card.id, _now);
			Assert.That(recall.UsesChoices, Is.False);
		}

		[UnityTest]
		public IEnumerator FailedAssemblyAndPairsStayGuidedUntilAnUnassistedSuccess()
		{
			var unit = First;
			var guidedCards = new[]
			{
				unit.exercises.First(x => x.HasTokens),
				unit.exercises.First(x => x.HasPairs)
			};
			foreach (var card in guidedCards)
			{
				var failed = LearningPolicy.Record(new Profile(), unit.id, card, false, false, _now, false);
				foreach (var other in unit.exercises.Where(x => x != card).Take(LearningPolicy.MistakeSpacing))
					failed = LearningPolicy.Record(failed, unit.id, other, true, false, _now, false);

				var session = new LessonSession(_curriculum, new MemoryRepository(), failed);
				session.Start(unit, _now);
				Assert.That(session.Current, Is.SameAs(card));
				Assert.That(session.UsesAssembly, Is.EqualTo(card.HasTokens));
				Assert.That(session.UsesPairs, Is.EqualTo(card.HasPairs));
				bool submitted = card.HasPairs
					? session.SubmitPairs(true, _now)
					: session.Submit(card.answers[0], _now);
				Assert.That(submitted, Is.True);

				var save = session.PersistAsync().GetAwaiter();
				while (!save.IsCompleted)
					yield return null;
				save.GetResult();

				var recovered = session.Profile;
				foreach (var other in unit.exercises.Where(x => x != card))
					recovered = LearningPolicy.Record(recovered, unit.id, other, true, false, _now, false);

				var recall = new LessonSession(_curriculum, new MemoryRepository(), recovered);
				recall.Start(unit, _now);
				Assert.That(recall.Current, Is.SameAs(card));
				Assert.That(recall.UsesAssembly, Is.False);
				Assert.That(recall.UsesPairs, Is.False);
			}
		}

		[Test]
		public void AssistedNewExerciseIsScheduledInsteadOfImmediatelyDue()
		{
			var assisted = LearningPolicy.Record(new Profile(), First.id, Card, true, true, _now);
			var item = assisted.items.Single(x => x.id == Card.id);
			Assert.That(item.successes, Is.Zero);
			Assert.That(item.recalls, Is.Zero);
			Assert.That(item.dueTicks, Is.Zero);
			Assert.That(item.repairTicks, Is.EqualTo(_now.AddDays(1).Ticks));
			Assert.That(LearningPolicy.NeedsReview(item, _now), Is.False);
			Assert.That(LearningPolicy.NextDueTicks(assisted, _now), Is.EqualTo(item.repairTicks));
			Assert.That(LearningPolicy.SelectReview(_curriculum, assisted, _now), Is.Null);
			Assert.That(LearningPolicy.SelectReview(_curriculum, assisted, _now.AddDays(1)), Is.SameAs(Card));
		}

		[UnityTest]
		public IEnumerator VersionOneProfileWithoutRepairTicksStillLoads()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(directory);
			string path = Path.Combine(directory, ProfileRepository.Slot + ".json");
			var profile = LearningPolicy.Record(new Profile(), First.id, Card, true, false, _now);
			string currentJson = JsonUtility.ToJson(profile);
			Assert.That(currentJson, Does.Contain("\"repairTicks\":0"));
			string legacyJson = currentJson.Replace("\"repairTicks\":0,", string.Empty);
			Assert.That(legacyJson, Does.Not.Contain("repairTicks"));
			File.WriteAllText(path, legacyJson);
			var repository = new ProfileRepository(new SaveStore(directory), _curriculum);
			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			var loaded = load.GetResult();
			Assert.That(loaded.version, Is.EqualTo(Profile.CurrentVersion));
			Assert.That(loaded.items.Single(x => x.id == Card.id).repairTicks, Is.Zero);
		}

		[UnityTest]
		public IEnumerator AnonymousSaveFixturesLoadFromSeparateCopies()
		{
			yield return LoadAnonymousSaveFixture("empty", 0, 0, string.Empty, AppThemes.Midnight, false, 0);
			yield return LoadAnonymousSaveFixture("filled", 2, 1, "a0.hello", AppThemes.Ocean, true, 1);
		}

		private IEnumerator LoadAnonymousSaveFixture(
			string fixtureName,
			int expectedAttempts,
			int expectedItems,
			string expectedLastUnit,
			string expectedTheme,
			bool expectedWelcomed,
			int expectedDifficultyAnswers
		)
		{
			string fixtureDirectory = Path.GetFullPath(
				Path.Combine(Application.dataPath, "..", "docs", "LE-003", "fixtures", fixtureName)
			);
			string directory = Path.Combine("TestResults", "saves", "LE-003", Guid.NewGuid().ToString("N"));
			Assert.That(Directory.Exists(directory), Is.False);
			Directory.CreateDirectory(directory);
			try
			{
				File.Copy(
					Path.Combine(fixtureDirectory, ProfileRepository.Slot + ".json"),
					Path.Combine(directory, ProfileRepository.Slot + ".json")
				);
				File.Copy(
					Path.Combine(fixtureDirectory, SettingsRepository.Slot + ".json"),
					Path.Combine(directory, SettingsRepository.Slot + ".json")
				);

				var profileLoad = new ProfileRepository(new SaveStore(directory), _curriculum).LoadAsync().GetAwaiter();
				while (!profileLoad.IsCompleted)
					yield return null;

				var profile = profileLoad.GetResult();
				Assert.That(profile.attempts, Is.EqualTo(expectedAttempts));
				Assert.That(profile.items, Has.Count.EqualTo(expectedItems));
				Assert.That(profile.lastUnit, Is.EqualTo(expectedLastUnit));

				var settingsLoad = new SettingsRepository(new SaveStore(directory)).LoadAsync().GetAwaiter();
				while (!settingsLoad.IsCompleted)
					yield return null;

				var settings = settingsLoad.GetResult();
				Assert.That(settings.theme, Is.EqualTo(expectedTheme));
				Assert.That(settings.welcomed, Is.EqualTo(expectedWelcomed));
				Assert.That(settings.difficulty, Has.Count.EqualTo(expectedDifficultyAnswers));
			}
			finally
			{
				if (Directory.Exists(directory))
					Directory.Delete(directory, true);
			}
		}

		private (LessonSession Session, Exercise Card) CreateCompletableLessonSession(Exercise card = null)
		{
			var unit = First;
			card ??= unit.exercises.First(x =>
				x.lesson > 0 && x.options.Length == 0 && !x.HasTokens && !x.HasPairs);
			var profile = new Profile();
			foreach (var exercise in unit.exercises.Where(x => x.id != card.id))
				profile = LearningPolicy.Record(profile, unit.id, exercise, true, false, _now, false);

			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);
			session.Start(unit, _now);
			Assert.That(session.Current, Is.SameAs(card));
			return (session, card);
		}

		private static PersonalEntry CreatePersonalEntry(string id, string term, string meaning) => new()
		{
			id = id,
			term = term,
			meaning = meaning,
			createdUtc = "2026-11-18T12:00:00.0000000Z"
		};

		private static Curriculum CreateRepairCurriculum() => new()
		{
			units = new[]
			{
				new Unit
				{
					id = "repair.unit",
					level = "A1",
					theme = "people",
					title = "Repair practice",
					goal = "Answer short questions.",
					rule = "Use the authored answer.",
					exercises = Enumerable.Range(1, 8).Select(index => new Exercise
					{
						id = "repair.exercise." + index.ToString("D2"),
						prompt = "Give answer " + index + ".",
						context = "Practice context " + index + ".",
						answers = new[] { "answer " + index },
						options = Array.Empty<string>(),
						hint = "Recall answer " + index + ".",
						explanation = "Answer " + index + " is the expected phrase.",
						lesson = 1,
						stage = LessonStage.Recall
					}).ToArray()
				}
			},
			placement = Array.Empty<PlacementItem>()
		};

	}
}