using System;
using System.Collections;
using System.IO;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class PersistenceFailureTests : LearningTestBase
	{
		protected override bool SharesCurriculum => true;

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
	}
}