using System;
using System.Collections;
using System.IO;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using RD.Save;
using UnityEngine;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class SessionCheckpointTests : LearningTestBase
	{
		protected override bool SharesCurriculum => true;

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

		[Test]
		public void ProfileDocumentToSaveStateReturnsProfileAndDetachedCheckpoint()
		{
			var profile = LearningPolicy.Record(new Profile(), First.id, Card, true, false, _now);
			profile.confirmedLessons.Add(First.id + ".lesson-1");
			var checkpoint = CreateValidCheckpoint(profile);
			var document = new ProfileDocument
			{
				version = profile.version,
				attempts = profile.attempts,
				lastUnit = profile.lastUnit,
				items = profile.items,
				recentReviews = profile.recentReviews,
				confirmedLessons = profile.confirmedLessons,
				checkpoint = checkpoint
			};

			var state = document.ToSaveState();
			string checkpointExerciseId = checkpoint.plan.steps[0].exerciseId;

			Assert.That(state.profile.version, Is.EqualTo(profile.version));
			Assert.That(state.profile.attempts, Is.EqualTo(profile.attempts));
			Assert.That(state.profile.lastUnit, Is.EqualTo(profile.lastUnit));
			Assert.That(state.profile.items.Single().id, Is.EqualTo(Card.id));
			Assert.That(state.profile.recentReviews, Is.EqualTo(profile.recentReviews));
			Assert.That(state.profile.confirmedLessons, Is.EqualTo(profile.confirmedLessons));
			Assert.That(state.checkpoint, Is.Not.Null);
			Assert.That(state.checkpoint.attemptId, Is.EqualTo(checkpoint.attemptId));
			Assert.That(state.checkpoint, Is.Not.SameAs(checkpoint));
			Assert.That(state.checkpoint.plan, Is.Not.SameAs(checkpoint.plan));
			Assert.That(state.checkpoint.outcomes, Is.Not.SameAs(checkpoint.outcomes));

			checkpoint.cursor = 0;
			checkpoint.plan.steps[0].exerciseId = "changed.exercise";
			checkpoint.outcomes[0].exerciseId = "changed.exercise";

			Assert.That(state.checkpoint.cursor, Is.EqualTo(1));
			Assert.That(state.checkpoint.plan.steps[0].exerciseId, Is.EqualTo(checkpointExerciseId));
			Assert.That(state.checkpoint.outcomes[0].exerciseId, Is.EqualTo(checkpointExerciseId));
		}

		[Test]
		public void ProfileDocumentToSaveStateTreatsEmptyCheckpointAsAbsent()
		{
			var document = new ProfileDocument
			{
				checkpoint = new SessionCheckpoint { plan = new SessionPlan() }
			};

			var state = document.ToSaveState();

			Assert.That(state.profile, Is.Not.Null);
			Assert.That(state.checkpoint, Is.Null);
		}

		[UnityTest]
		public IEnumerator NullStoredProfileIsRejectedAndPreserved()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(directory);
			string path = Path.Combine(directory, ProfileRepository.Slot + ".json");
			const string invalidDocument = "null";
			File.WriteAllText(path, invalidDocument);

			var repository = new ProfileRepository(new SaveStore(directory), _curriculum);
			var load = repository.LoadStateAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			Assert.Throws<InvalidSaveDataException>(() => load.GetResult());
			Assert.That(File.ReadAllText(path), Is.EqualTo(invalidDocument));

			var save = repository.SaveAsync(new Profile()).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			var saveException = Assert.Throws<InvalidOperationException>(() => save.GetResult());

			Assert.That(saveException.Message, Is.EqualTo("Unsupported English profile data is preserved unchanged."));
			Assert.That(File.ReadAllText(path), Is.EqualTo(invalidDocument));
		}

		[UnityTest]
		public IEnumerator DiscardUnavailableCheckpointRejectsWhenNoCheckpointIsUnavailable()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			string path = Path.Combine(directory, ProfileRepository.Slot + ".json");
			var repository = new ProfileRepository(new SaveStore(directory), _curriculum);
			var discard = repository.DiscardUnavailableCheckpointAsync(new Profile()).GetAwaiter();
			while (!discard.IsCompleted)
				yield return null;

			var exception = Assert.Throws<InvalidOperationException>(() => discard.GetResult());

			Assert.That(exception.Message, Is.EqualTo("There is no unavailable checkpoint to discard."));
			Assert.That(File.Exists(path), Is.False);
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
	}
}