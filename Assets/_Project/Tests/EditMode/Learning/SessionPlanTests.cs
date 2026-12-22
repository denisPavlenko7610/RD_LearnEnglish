using System;
using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class SessionPlanTests
	{
		[Test]
		public void SessionRequestAndPlanRoundTripThroughJson()
		{
			var request = new SessionRequest
			{
				source = "today",
				budget = 10,
				seed = 42,
				focus = StudyFocus.Work,
				resumeUnitId = "a1.introductions",
				unitId = "a1.services",
				exerciseId = "a1.greeting.01",
				maxRepairs = 2
			};
			var restoredRequest = JsonUtility.FromJson<SessionRequest>(JsonUtility.ToJson(request));

			Assert.That(restoredRequest.source, Is.EqualTo(request.source));
			Assert.That(restoredRequest.budget, Is.EqualTo(request.budget));
			Assert.That(restoredRequest.seed, Is.EqualTo(request.seed));
			Assert.That(restoredRequest.focus, Is.EqualTo(request.focus));
			Assert.That(restoredRequest.resumeUnitId, Is.EqualTo(request.resumeUnitId));
			Assert.That(restoredRequest.unitId, Is.EqualTo(request.unitId));
			Assert.That(restoredRequest.exerciseId, Is.EqualTo(request.exerciseId));
			Assert.That(restoredRequest.maxRepairs, Is.EqualTo(request.maxRepairs));

			var plan = new SessionPlan
			{
				id = "session-001",
				source = request.source,
				resumeUnitId = request.resumeUnitId,
				budget = request.budget,
				seed = request.seed,
				focus = request.focus,
				steps = new[]
				{
					new SessionStep { unitId = "a1.introductions", exerciseId = "a1.greeting.01" },
					new SessionStep { unitId = "a1.introductions", exerciseId = "a1.greeting.02" }
				},
				maxRepairs = request.maxRepairs,
				plannedUtc = "2026-12-08T10:00:00Z",
				contentVersion = "legacy-curriculum-v1"
			};
			var restoredPlan = JsonUtility.FromJson<SessionPlan>(JsonUtility.ToJson(plan));

			Assert.That(restoredPlan.id, Is.EqualTo(plan.id));
			Assert.That(restoredPlan.source, Is.EqualTo(plan.source));
			Assert.That(restoredPlan.resumeUnitId, Is.EqualTo(plan.resumeUnitId));
			Assert.That(restoredPlan.budget, Is.EqualTo(plan.budget));
			Assert.That(restoredPlan.seed, Is.EqualTo(plan.seed));
			Assert.That(restoredPlan.focus, Is.EqualTo(plan.focus));
			Assert.That(restoredPlan.steps, Has.Length.EqualTo(2));
			Assert.That(restoredPlan.steps[0].exerciseId, Is.EqualTo("a1.greeting.01"));
			Assert.That(restoredPlan.steps[1].exerciseId, Is.EqualTo("a1.greeting.02"));
			Assert.That(restoredPlan.steps[0].unitId, Is.EqualTo("a1.introductions"));
			Assert.That(restoredPlan.maxRepairs, Is.EqualTo(plan.maxRepairs));
			Assert.That(restoredPlan.plannedUtc, Is.EqualTo(plan.plannedUtc));
			Assert.That(restoredPlan.contentVersion, Is.EqualTo(plan.contentVersion));
		}

		[Test]
		public void LegacyCurriculumWithoutSessionMetadataRemainsValid()
		{
			const string legacyJson =
				"{\"units\":[{\"id\":\"legacy.unit\",\"level\":\"A1\",\"title\":\"Legacy\",\"goal\":\"Say hello\",\"rule\":\"Use a greeting\",\"exercises\":[{\"id\":\"legacy.exercise\",\"prompt\":\"Say hello\",\"context\":\"At work\",\"hint\":\"A greeting\",\"explanation\":\"Use hello\",\"answers\":[\"hello\"],\"options\":[]}]}]}";
			var curriculum = JsonUtility.FromJson<Curriculum>(legacyJson);

			Assert.DoesNotThrow(() => curriculum.Validate());
			Assert.That(curriculum.UnitFor("legacy.exercise").id, Is.EqualTo("legacy.unit"));
		}

		[Test]
		public void PlannerRejectsUnknownSourceInsteadOfTreatingItAsToday()
		{
			var request = Request(5, 1, "manual-practice-typo");

			Assert.Throws<ArgumentException>(() =>
				SessionPlanner.Build(request, CurriculumWith(Exercise("candidate")), new Profile(), Now));
		}

		[Test]
		public void StudyFocusPrioritizesNewContentWithoutChangingSavedRouteOrProfile()
		{
			var units = Enumerable.Range(0, 3)
				.Select(index => new Unit
				{
					id = "general.unit." + index,
					theme = "people",
					exercises = new[] { Exercise("general.exercise." + index) }
				})
				.Concat(Enumerable.Range(0, 3).Select(index => new Unit
				{
					id = "work.unit." + index,
					theme = "work",
					exercises = new[] { Exercise("work.exercise." + index) }
				}))
				.ToArray();
			var curriculum = CurriculumWithUnits(units);
			var profile = new Profile { lastUnit = "general.unit.0" };
			string originalProfile = JsonUtility.ToJson(profile);
			var generalRequest = Request(5, 43);
			generalRequest.focus = StudyFocus.General;
			var workRequest = Request(5, 43);
			workRequest.focus = StudyFocus.Work;

			var generalPlan = SessionPlanner.Build(generalRequest, curriculum, profile, Now);
			var workPlan = SessionPlanner.Build(workRequest, curriculum, profile, Now);

			Assert.That(generalPlan.steps, Has.Length.EqualTo(3));
			Assert.That(generalPlan.steps.All(step => step.unitId.StartsWith("general.", StringComparison.Ordinal)), Is.True);
			Assert.That(workPlan.steps, Has.Length.EqualTo(3));
			Assert.That(workPlan.steps.All(step => step.unitId.StartsWith("work.", StringComparison.Ordinal)), Is.True);
			Assert.That(generalPlan.resumeUnitId, Is.EqualTo(profile.lastUnit));
			Assert.That(workPlan.resumeUnitId, Is.EqualTo(profile.lastUnit));
			Assert.That(JsonUtility.ToJson(profile), Is.EqualTo(originalProfile));
			Assert.That(generalPlan.focus, Is.EqualTo(StudyFocus.General));
			Assert.That(generalPlan.Copy().focus, Is.EqualTo(StudyFocus.General));
			Assert.That(
				new SessionCheckpoint { plan = generalPlan }.Copy().plan.focus,
				Is.EqualTo(StudyFocus.General)
			);

			var workOnly = CurriculumWithUnits(units.Where(unit => unit.theme == "work").ToArray());
			var fallback = SessionPlanner.Build(generalRequest, workOnly, new Profile(), Now);
			Assert.That(fallback.steps, Is.Not.Empty);
			Assert.That(fallback.steps.All(step => step.unitId.StartsWith("work.", StringComparison.Ordinal)), Is.True);

			var legacyReadingRequest = Request(5, 43);
			legacyReadingRequest.focus = StudyFocus.LegacyListening;
			var legacyReadingPlan = SessionPlanner.Build(legacyReadingRequest, workOnly, new Profile(), Now);
			Assert.That(legacyReadingPlan.steps, Is.Not.Empty);
		}

		[Test]
		public void ManualPracticePlansOneSelectedAuthoredLessonAndPreservesResumeUnit()
		{
			var practiceUnit = new Unit
			{
				id = "manual.unit",
				exercises = new[]
				{
					Exercise("manual.01", 1),
					Exercise("manual.02", 1),
					Exercise("manual.03", 2)
				}
			};
			var resumeUnit = new Unit { id = "route.unit", exercises = new[] { Exercise("route.01") } };
			var profile = new Profile { lastUnit = resumeUnit.id };
			var request = Request(5, 5, SessionPlanner.ManualPracticeSource);
			request.unitId = practiceUnit.id;

			var plan = SessionPlanner.Build(request, CurriculumWithUnits(practiceUnit, resumeUnit), profile, Now);

			Assert.That(plan.source, Is.EqualTo(SessionPlanner.ManualPracticeSource));
			Assert.That(plan.steps, Has.Length.EqualTo(2));
			Assert.That(plan.steps.All(x => x.unitId == practiceUnit.id), Is.True);
			Assert.That(plan.steps.Select(x => x.exerciseId), Is.EqualTo(new[] { "manual.01", "manual.02" }));
			Assert.That(plan.resumeUnitId, Is.EqualTo(resumeUnit.id));
		}

		[Test]
		public void ManualPracticePlanOmitsAlreadyAttemptedCardsFromItsSelectedLesson()
		{
			var practiceUnit = new Unit
			{
				id = "manual.unit",
				exercises = new[] { Exercise("manual.01"), Exercise("manual.02"), Exercise("manual.03", 2) }
			};
			var request = Request(5, 6, SessionPlanner.ManualPracticeSource);
			request.unitId = practiceUnit.id;

			var plan = SessionPlanner.Build(
				request,
				CurriculumWithUnits(practiceUnit),
				ProfileWithDueExercises(new[] { "manual.01" }),
				Now);

			Assert.That(plan.steps.Select(x => x.exerciseId), Is.EqualTo(new[] { "manual.02" }));
		}

		[Test]
		public void VocabularyPlannerSelectsOneAuthoredTargetAndPreservesResumeUnit()
		{
			var vocabularyUnit = new Unit
			{
				id = "words.unit",
				exercises = new[]
				{
					Exercise("words.01", vocabularyTerm: "hello"),
					Exercise("words.02", vocabularyTerm: "goodbye")
				}
			};
			var resumeUnit = new Unit { id = "route.unit", exercises = new[] { Exercise("route.01") } };
			var profile = new Profile { lastUnit = resumeUnit.id };
			var request = Request(15, 7, SessionPlanner.VocabularySource);
			request.exerciseId = "words.02";

			var plan = SessionPlanner.Build(request, CurriculumWithUnits(vocabularyUnit, resumeUnit), profile, Now);

			Assert.That(plan.source, Is.EqualTo(SessionPlanner.VocabularySource));
			Assert.That(plan.steps, Has.Length.EqualTo(1));
			Assert.That(plan.steps[0].unitId, Is.EqualTo(vocabularyUnit.id));
			Assert.That(plan.steps[0].exerciseId, Is.EqualTo(request.exerciseId));
			Assert.That(plan.resumeUnitId, Is.EqualTo(resumeUnit.id));
		}

		[Test]
		public void ReviewOnlyPlannerKeepsTheSavedResumeUnitWhenTheRequestHasAnotherTarget()
		{
			var reviewUnit = new Unit { id = "review.unit", exercises = new[] { Exercise("review.01") } };
			var resumeUnit = new Unit { id = "route.unit", exercises = new[] { Exercise("route.01") } };
			var request = Request(5, 9, SessionPlanner.ReviewOnlySource);
			request.resumeUnitId = "review.unit";
			var profile = ProfileWithDueExercises(new[] { "review.01" });
			profile.lastUnit = resumeUnit.id;

			var plan = SessionPlanner.Build(request, CurriculumWithUnits(reviewUnit, resumeUnit), profile, Now);

			Assert.That(plan.resumeUnitId, Is.EqualTo(resumeUnit.id));
		}

		[Test]
		public void TodayPlannerUsesRequestedResumeUnitInsteadOfASecondaryPracticeTarget()
		{
			var units = new[]
			{
				new Unit { id = "route.unit", exercises = new[] { Exercise("route.01") } },
				new Unit { id = "other.unit", exercises = new[] { Exercise("other.01") } }
			};
			var request = Request(5, 4);
			request.resumeUnitId = "other.unit";

			var plan = SessionPlanner.Build(
				request,
				CurriculumWithUnits(units),
				new Profile { lastUnit = "route.unit" },
				Now);

			Assert.That(plan.resumeUnitId, Is.EqualTo("other.unit"));
		}

		[TestCase(5, 3, 2)]
		[TestCase(10, 5, 5)]
		[TestCase(15, 8, 7)]
		public void TodayPlannerUsesTheRequestedBudgetAndLimitsNewGoals(int budget, int expectedReviews, int expectedNew)
		{
			var reviewUnits = UnitsWithExercises("review", 1, 20);
			var newUnits = UnitsWithExercises("new", 3, 5);
			var curriculum = CurriculumWithUnits(reviewUnits.Concat(newUnits).ToArray());
			var reviewIds = reviewUnits.SelectMany(x => x.exercises).Select(x => x.id);
			var plan = SessionPlanner.Build(Request(budget, 27), curriculum, ProfileWithDueExercises(reviewIds), Now);

			Assert.That(plan.steps, Has.Length.EqualTo(expectedReviews + expectedNew));
			Assert.That(plan.steps.Select(x => x.exerciseId).Distinct().Count(), Is.EqualTo(expectedReviews + expectedNew));
			Assert.That(plan.steps.Count(x => x.exerciseId.StartsWith("review.", StringComparison.Ordinal)), Is.EqualTo(expectedReviews));
			Assert.That(plan.steps.Count(x => x.exerciseId.StartsWith("new.", StringComparison.Ordinal)), Is.EqualTo(expectedNew));
			int newGoalCount = plan.steps.Where(x => x.exerciseId.StartsWith("new.", StringComparison.Ordinal))
				.Select(x => x.unitId).Distinct().Count();
			Assert.That(newGoalCount, Is.InRange(1, 3));
		}

		[Test]
		public void TodayPlannerStartsWithUnseenExercisesFromTheRequestedRouteInAuthoredOrder()
		{
			var routeUnit = new Unit
			{
				id = "route.unit",
				exercises = new[] { Exercise("route.03"), Exercise("route.01"), Exercise("route.02") }
			};
			var otherUnits = UnitsWithExercises("other", 4, 2);
			var request = Request(5, 37);
			request.resumeUnitId = routeUnit.id;

			var plan = SessionPlanner.Build(
				request,
				CurriculumWithUnits(new[] { routeUnit }.Concat(otherUnits).ToArray()),
				new Profile(),
				Now);

			Assert.That(plan.resumeUnitId, Is.EqualTo(routeUnit.id));
			Assert.That(
				plan.steps.Take(routeUnit.exercises.Length).Select(x => x.exerciseId),
				Is.EqualTo(new[] { "route.03", "route.01", "route.02" }));
			Assert.That(plan.steps.Select(x => x.unitId).Distinct().Count(), Is.LessThanOrEqualTo(3));
		}

		[Test]
		public void PlannerIncludesDueReviewAndNewExercisesButSkipsKnownNotDueExercises()
		{
			var curriculum = CurriculumWith(Exercise("due"), Exercise("new"), Exercise("future"));
			var profile = new Profile
			{
				attempts = 2,
				items = new List<ExerciseProgress>
				{
					new() { id = "due", dueTicks = Now.AddDays(-1).Ticks, lastAttempt = 1 },
					new() { id = "future", dueTicks = Now.AddDays(1).Ticks, lastAttempt = 2 }
				}
			};
			var plan = SessionPlanner.Build(Request(5, 11), curriculum, profile, Now);

			Assert.That(plan.steps.Select(x => x.exerciseId), Is.EqualTo(new[] { "due", "new" }));
		}

		[Test]
		public void PlannerOrderIsRepeatableForTheSameSnapshotAndSeed()
		{
			var exercises = Enumerable.Range(0, 8)
				.Select(index => Exercise("review." + index))
				.Concat(Enumerable.Range(0, 8).Select(index => Exercise("new." + index)))
				.ToArray();
			var curriculum = CurriculumWith(exercises);
			var profile = new Profile
			{
				attempts = 8,
				items = Enumerable.Range(0, 8)
					.Select(index => new ExerciseProgress
					{
						id = "review." + index,
						dueTicks = Now.AddDays(-1).Ticks,
						lastAttempt = index + 1
					})
					.ToList()
			};

			var first = SessionPlanner.Build(Request(15, 42), curriculum, profile, Now);
			var second = SessionPlanner.Build(Request(15, 42), curriculum, profile, Now);

			Assert.That(second.steps.Select(x => x.exerciseId), Is.EqualTo(first.steps.Select(x => x.exerciseId)));
			Assert.That(second.id, Is.EqualTo(first.id));
		}

		[Test]
		public void PlannerTerminatesForEmptyAndIncompleteCatalogs()
		{
			var request = Request(15, 3);
			var empty = SessionPlanner.Build(request, new Curriculum { units = Array.Empty<Unit>() }, new Profile(), Now);
			var partialCurriculum = new Curriculum
			{
				units = new[]
				{
					new Unit { id = "available.unit", exercises = new[] { Exercise("available.exercise"), null, Exercise("") } },
					null,
					new Unit { id = "", exercises = new[] { Exercise("unavailable.exercise") } }
				}
			};
			var partial = SessionPlanner.Build(
				request,
				partialCurriculum,
				new Profile
				{
					attempts = 1,
					items = new List<ExerciseProgress>
					{
						new() { id = "unavailable.exercise", dueTicks = Now.AddDays(-1).Ticks, lastAttempt = 1 }
					}
				},
				Now);

			Assert.That(empty.steps, Is.Empty);
			Assert.That(partial.steps, Has.Length.EqualTo(1));
			Assert.That(partial.steps[0].exerciseId, Is.EqualTo("available.exercise"));

			var manualRequest = Request(5, 3, SessionPlanner.ManualPracticeSource);
			manualRequest.unitId = "available.unit";
			var manual = SessionPlanner.Build(manualRequest, partialCurriculum, new Profile(), Now);
			Assert.That(manual.steps, Has.Length.EqualTo(1));
			Assert.That(manual.steps[0].exerciseId, Is.EqualTo("available.exercise"));
		}

		[Test]
		public void TodayPlannerDoesNotDrainALargeOverdueQueueOrExpandBeyondThreeNewGoals()
		{
			var reviewUnits = UnitsWithExercises("review", 1, 100);
			var newUnits = UnitsWithExercises("new", 5, 5);
			var curriculum = CurriculumWithUnits(reviewUnits.Concat(newUnits).ToArray());
			var reviewIds = reviewUnits.SelectMany(x => x.exercises).Select(x => x.id);
			var plan = SessionPlanner.Build(
				Request(15, 19),
				curriculum,
				ProfileWithDueExercises(reviewIds),
				Now);

			int reviewCount = plan.steps.Count(x => x.exerciseId.StartsWith("review.", StringComparison.Ordinal));
			int newCount = plan.steps.Count(x => x.exerciseId.StartsWith("new.", StringComparison.Ordinal));
			Assert.That(plan.steps, Has.Length.EqualTo(15));
			Assert.That(reviewCount, Is.EqualTo(9));
			Assert.That(newCount, Is.EqualTo(6));
			int newGoalCount = plan.steps.Where(x => x.exerciseId.StartsWith("new.", StringComparison.Ordinal))
				.Select(x => x.unitId).Distinct().Count();
			Assert.That(newGoalCount, Is.InRange(1, 3));
		}

		[TestCase(5, 5)]
		[TestCase(10, 8)]
		[TestCase(15, 8)]
		public void ReviewOnlyPlannerSelectsOnlyAFiniteNumberOfDueGoals(int budget, int expectedCount)
		{
			var reviewUnits = UnitsWithExercises("review", 20, 1);
			var newUnits = UnitsWithExercises("new", 10, 1);
			var curriculum = CurriculumWithUnits(reviewUnits.Concat(newUnits).ToArray());
			var reviewIds = reviewUnits.SelectMany(x => x.exercises).Select(x => x.id);
			var plan = SessionPlanner.Build(
				Request(budget, 21, SessionPlanner.ReviewOnlySource),
				curriculum,
				ProfileWithDueExercises(reviewIds),
				Now);

			Assert.That(plan.steps, Has.Length.EqualTo(expectedCount));
			Assert.That(plan.steps.All(x => x.exerciseId.StartsWith("review.", StringComparison.Ordinal)), Is.True);
			Assert.That(plan.steps.Select(x => x.unitId).Distinct().Count(), Is.EqualTo(expectedCount));
		}

		[Test]
		public void ReviewOnlyPlannerPrioritizesEligibleFailuresThenOlderReviews()
		{
			var units = UnitsWithExercises("review", 5, 1);
			var profile = new Profile
			{
				attempts = 5,
				items = new List<ExerciseProgress>
				{
					new() { id = "review.0.0", dueTicks = Now.AddDays(-30).Ticks, lastAttempt = 1 },
					new() { id = "review.1.0", dueTicks = Now.AddDays(-1).Ticks, lastAttempt = 2, failed = true },
					new() { id = "review.2.0", dueTicks = Now.AddDays(-2).Ticks, lastAttempt = 3 },
					new() { id = "review.3.0", dueTicks = Now.AddDays(-5).Ticks, lastAttempt = 4 },
					new() { id = "review.4.0", dueTicks = Now.AddDays(-4).Ticks, lastAttempt = 5 }
				}
			};
			var plan = SessionPlanner.Build(
				Request(5, 31, SessionPlanner.ReviewOnlySource),
				CurriculumWithUnits(units),
				profile,
				Now);

			Assert.That(plan.steps[0].exerciseId, Is.EqualTo("review.1.0"));
			Assert.That(plan.steps[1].exerciseId, Is.EqualTo("review.0.0"));
		}

		[TestCase(true)]
		[TestCase(false)]
		public void TodayPlannerKeepsSinglePoolFallbackFiniteAndGoalBounded(bool hasReviews)
		{
			var exercises = Enumerable.Range(0, 20).Select(index => Exercise("candidate." + index)).ToArray();
			var profile = hasReviews ? ProfileWithDueExercises(exercises.Select(x => x.id)) : new Profile();
			var plan = SessionPlanner.Build(Request(15, 23), CurriculumWith(exercises), profile, Now);

			Assert.That(plan.steps, Has.Length.EqualTo(15));
			Assert.That(plan.steps.Select(x => x.unitId).Distinct().Count(), Is.LessThanOrEqualTo(3));
		}

		private static readonly DateTime Now = new(2026, 12, 8, 12, 0, 0, DateTimeKind.Utc);

		[TestCase(0)]
		[TestCase(1)]
		[TestCase(5)]
		[TestCase(40)]
		public void TodayPlanStaysFullForAnyNumberOfDueReviews(int due)
		{
			var reviewUnits = UnitsWithExercises("review", 1, due == 0 ? 1 : due);
			var newUnits = UnitsWithExercises("new", 3, 10);
			var curriculum = CurriculumWithUnits(reviewUnits.Concat(newUnits).ToArray());
			var dueIds = due == 0
				? Array.Empty<string>()
				: reviewUnits.SelectMany(x => x.exercises).Select(x => x.id).ToArray();

			var plan = SessionPlanner.Build(Request(10, 5), curriculum, ProfileWithDueExercises(dueIds), Now);

			Assert.That(plan.steps, Has.Length.EqualTo(10));
		}

		[TestCase(5, 5)]
		[TestCase(10, 8)]
		public void ReviewOnlyFillsTheCapFromOneTopic(int budget, int cap)
		{
			var unit = UnitsWithExercises("review", 1, 20);

			var plan = SessionPlanner.Build(
				Request(budget, 3, SessionPlanner.ReviewOnlySource),
				CurriculumWithUnits(unit),
				ProfileWithDueExercises(unit[0].exercises.Select(x => x.id)),
				Now);

			Assert.That(plan.steps, Has.Length.EqualTo(cap));
		}

		private static SessionRequest Request(int budget, int seed, string source = SessionPlanner.TodaySource) => new()
		{
			source = source,
			budget = budget,
			seed = seed,
			maxRepairs = 2
		};

		private static Profile ProfileWithDueExercises(IEnumerable<string> exerciseIds)
		{
			var ids = exerciseIds.ToArray();
			return new Profile
			{
				attempts = ids.Length,
				items = ids.Select((id, index) => new ExerciseProgress
				{
					id = id,
					dueTicks = Now.AddDays(-1).Ticks,
					lastAttempt = index + 1
				}).ToList()
			};
		}

		private static Curriculum CurriculumWith(params Exercise[] exercises) => new()
		{
			units = new[] { new Unit { id = "unit.a", exercises = exercises } }
		};

		private static Curriculum CurriculumWithUnits(params Unit[] units) => new() { units = units };

		private static Unit[] UnitsWithExercises(string prefix, int goalCount, int exercisesPerGoal) =>
			Enumerable.Range(0, goalCount)
				.Select(goalIndex => new Unit
				{
					id = prefix + ".unit." + goalIndex,
					goal = prefix + " goal " + goalIndex,
					exercises = Enumerable.Range(0, exercisesPerGoal)
						.Select(exerciseIndex => Exercise(prefix + "." + goalIndex + "." + exerciseIndex))
						.ToArray()
				})
				.ToArray();

		private static Exercise Exercise(string id, int lesson = 1, string vocabularyTerm = null) => new()
		{
			id = id,
			lesson = lesson,
			vocabularyTerm = vocabularyTerm
		};
	}
}