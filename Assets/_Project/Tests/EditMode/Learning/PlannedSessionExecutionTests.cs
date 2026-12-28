using System.Collections;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class PlannedSessionExecutionTests : LearningTestBase
	{
		protected override bool SharesCurriculum => true;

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
		public IEnumerator PlannedCheckpointRetainsFocusAcrossSaveAndRestore()
		{
			var exercises = First.exercises.Take(2).ToArray();
			var plan = new SessionPlan
			{
				source = SessionPlanner.TodaySource,
				focus = StudyFocus.Work,
				resumeUnitId = First.id,
				id = "test.focus-plan",
				budget = 5,
				maxRepairs = 0,
				contentVersion = SessionPlanner.ContentVersion,
				steps = exercises.Select(exercise => new SessionStep
				{
					unitId = First.id,
					exerciseId = exercise.id
				}).ToArray()
			};
			var repository = new MemoryRepository();
			var session = new LessonSession(_curriculum, repository, new Profile());
			session.StartPlan(plan, _now);

			Assert.That(session.Skip(), Is.True);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			Assert.That(repository.Checkpoint.plan.focus, Is.EqualTo(plan.focus));

			var restored = new LessonSession(_curriculum, repository, repository.Snapshot);
			restored.RestorePlan(repository.Checkpoint.Copy(), _now);
			Assert.That(restored.Current, Is.SameAs(exercises[1]));
			Assert.That(restored.Skip(), Is.True);
			var restoredSave = restored.PersistAsync().GetAwaiter();
			while (!restoredSave.IsCompleted)
				yield return null;

			restoredSave.GetResult();
			Assert.That(repository.Checkpoint.plan.focus, Is.EqualTo(plan.focus));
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
	}
}