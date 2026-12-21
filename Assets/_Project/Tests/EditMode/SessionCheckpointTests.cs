using System;
using System.Collections;
using System.IO;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class SessionCheckpointTests : LearningTestBase
	{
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
	}
}