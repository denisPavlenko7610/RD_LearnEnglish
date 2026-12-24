using System;
using System.Collections;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class LessonCheckpointStoreTests
	{
		private static SessionCheckpoint Checkpoint(string id = "plan.saved") => new()
		{
			plan = new SessionPlan
			{
				id = id,
				steps = Array.Empty<SessionStep>()
			}
		};

		[Test]
		public void ConstructorRejectsNullProfileRepository()
		{
			var exception = Assert.Throws<ArgumentNullException>(() =>
				new LessonCheckpointStore(null, null, null, false, false, false, false)
			);

			Assert.That(exception.ParamName, Is.EqualTo("repository"));
		}

		[Test]
		public void RememberStoresADetachedCheckpointAndCanForgetIt()
		{
			var store = new LessonCheckpointStore(new MemoryRepository(), null, null, false, false, false, false);
			var checkpoint = Checkpoint();

			store.Remember(checkpoint);

			var remembered = store.LastCheckpoint;
			Assert.That(remembered, Is.Not.SameAs(checkpoint));
			Assert.That(remembered.plan, Is.Not.SameAs(checkpoint.plan));
			checkpoint.plan.id = "plan.changed";
			Assert.That(store.LastCheckpoint.plan.id, Is.EqualTo("plan.saved"));
			remembered.plan.id = "plan.returned-copy-changed";
			Assert.That(store.LastCheckpoint.plan.id, Is.EqualTo("plan.saved"));

			store.Remember(null);

			Assert.That(store.LastCheckpoint, Is.Null);
		}

		[Test]
		public void MarkUnavailableClearsRememberedCheckpoint()
		{
			var store = new LessonCheckpointStore(
				new MemoryRepository(),
				null,
				Checkpoint(),
				false,
				false,
				true,
				false
			);

			store.MarkUnavailable();

			Assert.That(store.CheckpointUnavailable, Is.True);
			Assert.That(store.CheckpointInSkillProfile, Is.True);
			Assert.That(store.LastCheckpoint, Is.Null);
		}

		[Test]
		public void ForgetClearedResetsCheckpointState()
		{
			var store = new LessonCheckpointStore(
				new MemoryRepository(),
				null,
				Checkpoint(),
				true,
				true,
				true,
				false
			);

			store.ForgetCleared();

			Assert.That(store.CheckpointUnavailable, Is.False);
			Assert.That(store.CheckpointInSkillProfile, Is.False);
			Assert.That(store.LastCheckpoint, Is.Null);
		}

		[UnityTest]
		public IEnumerator SaveSkillProfileRejectsMissingRepository()
		{
			var store = new LessonCheckpointStore(new MemoryRepository(), null, null, false, false, false, false);
			var save = store.SaveSkillProfileAsync(new SkillProfile(), null).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			var exception = Assert.Throws<InvalidOperationException>(() => save.GetResult());

			Assert.That(exception.Message, Is.EqualTo("A skill profile repository is required."));
			Assert.That(store.Saving, Is.False);
		}

		[UnityTest]
		public IEnumerator SaveSkillProfileStoresDetachedCheckpoint()
		{
			var skillRepository = new MemorySkillRepository();
			var store = new LessonCheckpointStore(
				new MemoryRepository(),
				skillRepository,
				null,
				false,
				false,
				false,
				false
			);
			var snapshot = new SkillProfile();
			var checkpoint = Checkpoint();
			var save = store.SaveSkillProfileAsync(snapshot, checkpoint).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();

			Assert.That(skillRepository.Writes, Is.EqualTo(1));
			Assert.That(snapshot.sessionCheckpoint, Is.Not.SameAs(checkpoint));
			Assert.That(skillRepository.Snapshot.sessionCheckpoint.plan.id, Is.EqualTo("plan.saved"));
			Assert.That(store.CheckpointInSkillProfile, Is.True);
			Assert.That(store.LastCheckpoint.plan.id, Is.EqualTo("plan.saved"));
			Assert.That(store.Saving, Is.False);
		}

		[UnityTest]
		public IEnumerator SaveSkillProfileWithoutCheckpointClearsStoredCheckpoint()
		{
			var skillRepository = new MemorySkillRepository();
			var store = new LessonCheckpointStore(
				new MemoryRepository(),
				skillRepository,
				Checkpoint(),
				false,
				false,
				true,
				false
			);
			var snapshot = new SkillProfile();
			var save = store.SaveSkillProfileAsync(snapshot, null).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();

			Assert.That(skillRepository.Snapshot.sessionCheckpoint, Is.Null);
			Assert.That(store.CheckpointInSkillProfile, Is.False);
			Assert.That(store.LastCheckpoint, Is.Null);
		}

		[UnityTest]
		public IEnumerator DiscardUnavailableRejectsRepositoryWithoutExplicitDiscardSupport()
		{
			var profileRepository = new MemoryRepository();
			var skillRepository = new MemorySkillRepository();
			var store = new LessonCheckpointStore(
				profileRepository,
				skillRepository,
				null,
				false,
				true,
				true,
				false
			);
			var discard = store.DiscardUnavailableAsync(new Profile(), new SkillProfile()).GetAwaiter();
			while (!discard.IsCompleted)
				yield return null;

			var exception = Assert.Throws<InvalidOperationException>(() => discard.GetResult());

			Assert.That(exception.Message, Is.EqualTo("Skill checkpoint repository does not support explicit discard."));
			Assert.That(profileRepository.Writes, Is.EqualTo(1));
			Assert.That(skillRepository.Writes, Is.Zero);
			Assert.That(store.CheckpointUnavailable, Is.True);
			Assert.That(store.CheckpointInSkillProfile, Is.True);
			Assert.That(store.Saving, Is.False);
		}

		[UnityTest]
		public IEnumerator DiscardUnavailableClearsBothRepositoriesAndState()
		{
			var profileRepository = new MemoryRepository { CheckpointUnavailable = true };
			var skillRepository = new MemoryCheckpointSkillRepository(true);
			var store = new LessonCheckpointStore(
				profileRepository,
				skillRepository,
				null,
				true,
				true,
				true,
				false
			);
			var skillProfile = new SkillProfile { sessionCheckpoint = Checkpoint() };
			var discard = store.DiscardUnavailableAsync(new Profile(), skillProfile).GetAwaiter();
			while (!discard.IsCompleted)
				yield return null;

			var discardedSkillProfile = discard.GetResult();

			Assert.That(profileRepository.CheckpointUnavailable, Is.False);
			Assert.That(profileRepository.Checkpoint, Is.Null);
			Assert.That(skillRepository.Discards, Is.EqualTo(1));
			Assert.That(skillRepository.Writes, Is.Zero);
			Assert.That(skillRepository.CheckpointUnavailable, Is.False);
			Assert.That(skillRepository.Snapshot.sessionCheckpoint, Is.Null);
			Assert.That(discardedSkillProfile, Is.Not.SameAs(skillProfile));
			Assert.That(discardedSkillProfile.sessionCheckpoint, Is.Null);
			Assert.That(store.CheckpointUnavailable, Is.False);
			Assert.That(store.CheckpointInSkillProfile, Is.False);
			Assert.That(store.LastCheckpoint, Is.Null);
			Assert.That(store.Saving, Is.False);
		}

		[UnityTest]
		public IEnumerator SaveProfilePersistsCheckpointInLegacyRepository()
		{
			var profileRepository = new MemoryRepository();
			var store = new LessonCheckpointStore(profileRepository, null, null, false, false, false, false);
			var checkpoint = Checkpoint();
			var save = store.SaveProfileAsync(new Profile(), checkpoint).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();

			Assert.That(profileRepository.Writes, Is.EqualTo(1));
			Assert.That(profileRepository.Checkpoint.plan.id, Is.EqualTo("plan.saved"));
			Assert.That(store.CheckpointInSkillProfile, Is.False);
			Assert.That(store.LastCheckpoint, Is.Not.SameAs(checkpoint));
			checkpoint.plan.id = "plan.changed";
			Assert.That(store.LastCheckpoint.plan.id, Is.EqualTo("plan.saved"));
			Assert.That(store.Saving, Is.False);
		}

		[UnityTest]
		public IEnumerator ClearRemovesCheckpointFromBothRepositories()
		{
			var profileRepository = new MemoryRepository();
			var skillRepository = new MemorySkillRepository();
			var checkpoint = Checkpoint();
			var store = new LessonCheckpointStore(
				profileRepository,
				skillRepository,
				checkpoint,
				false,
				false,
				true,
				false
			);
			var skillProfile = new SkillProfile { sessionCheckpoint = checkpoint };
			var clear = store.ClearAsync(new Profile(), skillProfile).GetAwaiter();
			while (!clear.IsCompleted)
				yield return null;

			var clearedSkillProfile = clear.GetResult();

			Assert.That(profileRepository.Writes, Is.EqualTo(1));
			Assert.That(profileRepository.Checkpoint, Is.Null);
			Assert.That(skillRepository.Writes, Is.EqualTo(1));
			Assert.That(skillRepository.Snapshot.sessionCheckpoint, Is.Null);
			Assert.That(clearedSkillProfile, Is.Not.SameAs(skillProfile));
			Assert.That(clearedSkillProfile.sessionCheckpoint, Is.Null);
			Assert.That(skillProfile.sessionCheckpoint.plan.id, Is.EqualTo("plan.saved"));
			Assert.That(store.LastCheckpoint, Is.Null);
			Assert.That(store.Saving, Is.False);
		}

		[UnityTest]
		public IEnumerator ClearWithLegacyCheckpointClearsBothRepositories()
		{
			var profileRepository = new MemoryRepository();
			var skillRepository = new MemorySkillRepository();
			var checkpoint = Checkpoint();
			var store = new LessonCheckpointStore(
				profileRepository,
				skillRepository,
				checkpoint,
				false,
				false,
				false,
				false
			);
			var skillProfile = new SkillProfile { sessionCheckpoint = checkpoint };
			var clear = store.ClearAsync(new Profile(), skillProfile).GetAwaiter();
			while (!clear.IsCompleted)
				yield return null;

			var clearedSkillProfile = clear.GetResult();

			Assert.That(skillRepository.Writes, Is.EqualTo(1));
			Assert.That(skillRepository.Snapshot.sessionCheckpoint, Is.Null);
			Assert.That(profileRepository.Writes, Is.EqualTo(1));
			Assert.That(profileRepository.Checkpoint, Is.Null);
			Assert.That(clearedSkillProfile.sessionCheckpoint, Is.Null);
			Assert.That(skillProfile.sessionCheckpoint.plan.id, Is.EqualTo("plan.saved"));
			Assert.That(store.LastCheckpoint, Is.Null);
			Assert.That(store.Saving, Is.False);
		}

		[UnityTest]
		public IEnumerator ClearWithoutSkillRepositoryClearsLegacyCheckpoint()
		{
			var profileRepository = new MemoryRepository();
			var checkpoint = Checkpoint();
			var store = new LessonCheckpointStore(profileRepository, null, checkpoint, false, false, false, false);
			var skillProfile = new SkillProfile { sessionCheckpoint = checkpoint };
			var clear = store.ClearAsync(new Profile(), skillProfile).GetAwaiter();
			while (!clear.IsCompleted)
				yield return null;

			var clearedSkillProfile = clear.GetResult();

			Assert.That(profileRepository.Writes, Is.EqualTo(1));
			Assert.That(profileRepository.Checkpoint, Is.Null);
			Assert.That(clearedSkillProfile.sessionCheckpoint, Is.Null);
			Assert.That(skillProfile.sessionCheckpoint.plan.id, Is.EqualTo("plan.saved"));
			Assert.That(store.LastCheckpoint, Is.Null);
			Assert.That(store.Saving, Is.False);
		}

		private sealed class MemorySkillRepository : ISkillProfileRepository
		{
			public int Writes { get; private set; }
			public SkillProfile Snapshot { get; private set; }

			public async Awaitable<SkillProfile> LoadAsync()
			{
				await Awaitable.MainThreadAsync();
				return Snapshot?.Copy() ?? new SkillProfile();
			}

			public async Awaitable SaveAsync(SkillProfile snapshot)
			{
				await Awaitable.MainThreadAsync();
				Writes++;
				Snapshot = snapshot.Copy();
			}
		}

		private sealed class MemoryCheckpointSkillRepository : ISkillProfileCheckpointRepository
		{
			public bool CheckpointUnavailable { get; private set; }
			public int Writes { get; private set; }
			public int Discards { get; private set; }
			public SkillProfile Snapshot { get; private set; }

			public MemoryCheckpointSkillRepository(bool checkpointUnavailable)
			{
				CheckpointUnavailable = checkpointUnavailable;
			}

			public async Awaitable<SkillProfile> LoadAsync()
			{
				await Awaitable.MainThreadAsync();
				return Snapshot?.Copy() ?? new SkillProfile();
			}

			public async Awaitable SaveAsync(SkillProfile snapshot)
			{
				await Awaitable.MainThreadAsync();
				Writes++;
				Snapshot = snapshot.Copy();
			}

			public async Awaitable DiscardUnavailableCheckpointAsync(SkillProfile snapshot)
			{
				await Awaitable.MainThreadAsync();
				Discards++;
				Snapshot = snapshot.Copy();
				CheckpointUnavailable = false;
			}
		}
	}
}