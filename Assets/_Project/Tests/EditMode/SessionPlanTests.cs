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
				resumeUnitId = "a1.introductions",
				maxRepairs = 2
			};
			var restoredRequest = JsonUtility.FromJson<SessionRequest>(JsonUtility.ToJson(request));

			Assert.That(restoredRequest.source, Is.EqualTo(request.source));
			Assert.That(restoredRequest.budget, Is.EqualTo(request.budget));
			Assert.That(restoredRequest.seed, Is.EqualTo(request.seed));
			Assert.That(restoredRequest.resumeUnitId, Is.EqualTo(request.resumeUnitId));
			Assert.That(restoredRequest.maxRepairs, Is.EqualTo(request.maxRepairs));

			var plan = new SessionPlan
			{
				id = "session-001",
				source = request.source,
				resumeUnitId = request.resumeUnitId,
				budget = request.budget,
				seed = request.seed,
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

		[TestCase(5, 5)]
		[TestCase(10, 10)]
		[TestCase(15, 15)]
		public void PlannerUsesTheRequestedBudgetAsAFiniteStepLimit(int budget, int expectedSteps)
		{
			var exercises = Enumerable.Range(0, 20).Select(index => Exercise("new." + index)).ToArray();
			var plan = SessionPlanner.Build(Request(budget, 27), CurriculumWith(exercises), new Profile(), Now);

			Assert.That(plan.steps, Has.Length.EqualTo(expectedSteps));
			Assert.That(plan.steps.Select(x => x.exerciseId).Distinct().Count(), Is.EqualTo(expectedSteps));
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
			var partial = SessionPlanner.Build(
				request,
				new Curriculum
				{
					units = new[]
					{
						new Unit { id = "available.unit", exercises = new[] { Exercise("available.exercise"), null, Exercise("") } },
						null,
						new Unit { id = "", exercises = new[] { Exercise("unavailable.exercise") } }
					}
				},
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
			Assert.That(partial.steps[0].unitId, Is.EqualTo("available.unit"));
			Assert.That(partial.steps[0].exerciseId, Is.EqualTo("available.exercise"));
		}

		private static readonly DateTime Now = new(2026, 12, 8, 12, 0, 0, DateTimeKind.Utc);

		private static SessionRequest Request(int budget, int seed) => new()
		{
			source = "today",
			budget = budget,
			seed = seed,
			maxRepairs = 2
		};

		private static Curriculum CurriculumWith(params Exercise[] exercises) => new()
		{
			units = new[] { new Unit { id = "unit.a", exercises = exercises } }
		};

		private static Exercise Exercise(string id) => new() { id = id };
	}
}