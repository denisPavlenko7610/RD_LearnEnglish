using System;
using System.Collections;
using System.IO;
using LearnEnglish.Core;
using NUnit.Framework;
using RD.Save;
using UnityEngine;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class SkillProfileRepositoryTests
	{
		private const string SkillId = "sense:issue.problem";

		[Test]
		public void EmptySkillProfileIsVersionedAndRoundTripsThroughJson()
		{
			var profile = new SkillProfile();
			profile.Validate();

			var restored = JsonUtility.FromJson<SkillProfile>(JsonUtility.ToJson(profile));
			restored.Validate();
			restored.Normalize();

			Assert.That(restored.version, Is.EqualTo(SkillProfile.CurrentVersion));
			Assert.That(restored.skills, Is.Empty);
			Assert.That(restored.legacyArchive, Is.Null);
			Assert.That(restored.sessionCheckpoint, Is.Null);
		}

		[UnityTest]
		public IEnumerator EmptyJsonCheckpointStubIsNormalizedAndDoesNotBlockSkillProfileWrites()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(directory);
			File.WriteAllText(Path.Combine(directory, SkillProfileRepository.Slot + ".json"),
				JsonUtility.ToJson(new SkillProfile()));
			var repository = new SkillProfileRepository(new SaveStore(directory), TestCurriculum.Create());
			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			var profile = load.GetResult();
			Assert.That(repository.CheckpointUnavailable, Is.False);
			Assert.That(profile.sessionCheckpoint, Is.Null);

			var save = repository.SaveAsync(profile).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;
			save.GetResult();
		}

		[Test]
		public void EmptyLegacyArchiveShellNormalizesButPartialArchiveIsRejected()
		{
			var profile = new SkillProfile { legacyArchive = new LegacyProfileArchive() };
			profile.Normalize();
			profile.Validate();
			Assert.That(profile.legacyArchive, Is.Null);

			profile.legacyArchive = new LegacyProfileArchive { attempts = 1 };
			Assert.Throws<ArgumentException>(() => profile.Validate());
		}

		[UnityTest]
		public IEnumerator V2SlotCoexistsWithReadableV1Profile()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			var curriculum = TestCurriculum.Create();
			var v1 = new ProfileRepository(new SaveStore(directory), curriculum);
			var v2 = new SkillProfileRepository(new SaveStore(directory));
			var loadEmpty = v2.LoadAsync().GetAwaiter();
			while (!loadEmpty.IsCompleted)
				yield return null;

			var empty = loadEmpty.GetResult();
			Assert.That(empty.version, Is.EqualTo(SkillProfile.CurrentVersion));
			Assert.That(empty.skills, Is.Empty);

			var checkpoint = CreateCheckpoint(curriculum);
			var saveV1 = v1.SaveAsync(new Profile(), checkpoint).GetAwaiter();
			while (!saveV1.IsCompleted)
				yield return null;
			saveV1.GetResult();

			var skillProfile = new SkillProfile
			{
				skills = { new SkillProgress { skillId = SkillId } }
			};
			var saveV2 = v2.SaveAsync(skillProfile).GetAwaiter();
			while (!saveV2.IsCompleted)
				yield return null;
			saveV2.GetResult();

			var loadV1 = v1.LoadStateAsync().GetAwaiter();
			while (!loadV1.IsCompleted)
				yield return null;
			var restoredV1 = loadV1.GetResult();
			Assert.That(restoredV1.profile.version, Is.EqualTo(Profile.CurrentVersion));
			Assert.That(restoredV1.checkpoint, Is.Not.Null);
			Assert.That(restoredV1.checkpoint.cursor, Is.EqualTo(checkpoint.cursor));
			Assert.That(restoredV1.checkpoint.attemptId, Is.EqualTo(checkpoint.attemptId));

			var loadV2 = v2.LoadAsync().GetAwaiter();
			while (!loadV2.IsCompleted)
				yield return null;
			var restored = loadV2.GetResult();
			Assert.That(restored.version, Is.EqualTo(SkillProfile.CurrentVersion));
			Assert.That(restored.skills, Has.Count.EqualTo(1));
			Assert.That(restored.skills[0].skillId, Is.EqualTo(SkillId));
			Assert.That(File.Exists(Path.Combine(directory, ProfileRepository.Slot + ".json")), Is.True);
			Assert.That(File.Exists(Path.Combine(directory, SkillProfileRepository.Slot + ".json")), Is.True);
		}

		private static SessionCheckpoint CreateCheckpoint(Curriculum curriculum)
		{
			var unit = curriculum.units[0];
			var plan = SessionPlanner.Build(
				new SessionRequest
				{
					source = SessionPlanner.TodaySource,
					budget = 5,
					seed = 1,
					resumeUnitId = unit.id
				},
				curriculum,
				new Profile(),
				TestClock.UtcNow
			);
			var step = plan.steps[0];
			const string attemptId = "v1-checkpoint-attempt";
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
				activeSeconds = 3d,
				contentVersion = plan.contentVersion,
				attemptId = attemptId
			};
		}

		[UnityTest]
		public IEnumerator UnsupportedVersionIsPreservedAndCannotBeOverwritten()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(directory);
			string path = Path.Combine(directory, SkillProfileRepository.Slot + ".json");
			string unsupported = JsonUtility.ToJson(new SkillProfile { version = SkillProfile.CurrentVersion + 1 });
			File.WriteAllText(path, unsupported);

			var repository = new SkillProfileRepository(new SaveStore(directory));
			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;
			Assert.Throws<InvalidSaveDataException>(() => load.GetResult());

			var blockedSave = repository.SaveAsync(new SkillProfile()).GetAwaiter();
			while (!blockedSave.IsCompleted)
				yield return null;
			Assert.Throws<InvalidOperationException>(() => blockedSave.GetResult());
			Assert.That(File.ReadAllText(path), Is.EqualTo(unsupported));

			var freshRepositorySave = new SkillProfileRepository(new SaveStore(directory))
				.SaveAsync(new SkillProfile()).GetAwaiter();
			while (!freshRepositorySave.IsCompleted)
				yield return null;
			Assert.Throws<InvalidSaveDataException>(() => freshRepositorySave.GetResult());
			Assert.That(File.ReadAllText(path), Is.EqualTo(unsupported));
		}
	}
}