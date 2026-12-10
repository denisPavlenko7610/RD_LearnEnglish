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
	public sealed class LegacyProfileMigrationTests
	{
		private const string SkillId = "sense:issue.problem";

		[Test]
		public void MigrationArchivesMappedAndOrphanCountersWithoutCreatingMasteryEvidence()
		{
			var source = CreateProfile();
			var migrated = LegacyProfileMigration.Convert(source, CreateMappingIndex());

			Assert.That(migrated.skills, Is.Empty);
			Assert.That(migrated.legacyArchive.sourceVersion, Is.EqualTo(Profile.CurrentVersion));
			Assert.That(migrated.legacyArchive.attempts, Is.EqualTo(source.attempts));
			Assert.That(migrated.legacyArchive.lastUnit, Is.EqualTo("unit.removed"));
			Assert.That(migrated.legacyArchive.resumeUnitId, Is.EqualTo("test.greetings"));
			Assert.That(migrated.legacyArchive.recentReviews, Is.EqualTo(source.recentReviews));
			Assert.That(migrated.legacyArchive.exercises, Has.Count.EqualTo(2));
			Assert.That(migrated.legacyArchive.exercises[0].mappedSkillId, Is.EqualTo(SkillId));
			Assert.That(migrated.legacyArchive.exercises[0].successes, Is.EqualTo(3));
			Assert.That(migrated.legacyArchive.exercises[0].recalls, Is.EqualTo(2));
			Assert.That(migrated.legacyArchive.exercises[0].delayedRecalls, Is.EqualTo(1));
			Assert.That(migrated.legacyArchive.exercises[0].stage, Is.EqualTo(3));
			Assert.That(migrated.legacyArchive.exercises[1].exerciseId, Is.EqualTo("exercise.deleted"));
			Assert.That(migrated.legacyArchive.exercises[1].mappedSkillId, Is.Empty);
			Assert.That(migrated.legacyArchive.exercises[1].successes, Is.EqualTo(2));
			Assert.That(migrated.legacyArchive.exercises[1].recalls, Is.EqualTo(1));
		}

		[UnityTest]
		public IEnumerator MigrationCreatesVerifiedBackupAndIsIdempotent()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			var store = new SaveStore(directory);
			var sourceDocument = CreateDocument();
			var saveSource = store.SaveAsync(ProfileRepository.Slot, sourceDocument).GetAwaiter();
			while (!saveSource.IsCompleted)
				yield return null;
			saveSource.GetResult();

			var migrationSource = new LegacyProfileMigrationSource(store, TestCurriculum.Create());
			var skillProfiles = new SkillProfileRepository(store);
			var migration = new SkillProfileMigrationService(migrationSource, skillProfiles, CreateMappingIndex());
			var run = migration.MigrateAsync().GetAwaiter();
			while (!run.IsCompleted)
				yield return null;
			Assert.That(run.GetResult(), Is.EqualTo(SkillProfileMigrationOutcome.Migrated));

			var loadBackup = store.LoadAsync<ProfileDocument>(LegacyProfileMigrationSource.BackupSlot).GetAwaiter();
			while (!loadBackup.IsCompleted)
				yield return null;
			Assert.That(JsonUtility.ToJson(loadBackup.GetResult()), Is.EqualTo(JsonUtility.ToJson(sourceDocument)));

			var loadV1 = store.LoadAsync<ProfileDocument>(ProfileRepository.Slot).GetAwaiter();
			while (!loadV1.IsCompleted)
				yield return null;
			Assert.That(JsonUtility.ToJson(loadV1.GetResult()), Is.EqualTo(JsonUtility.ToJson(sourceDocument)));

			var loadV2 = skillProfiles.LoadAsync().GetAwaiter();
			while (!loadV2.IsCompleted)
				yield return null;
			var migrated = loadV2.GetResult();
			Assert.That(migrated.legacyArchive.exercises[1].exerciseId, Is.EqualTo("exercise.deleted"));

			var retry = migration.MigrateAsync().GetAwaiter();
			while (!retry.IsCompleted)
				yield return null;
			Assert.That(retry.GetResult(), Is.EqualTo(SkillProfileMigrationOutcome.ExistingV2));

			var loadAfterRetry = skillProfiles.LoadAsync().GetAwaiter();
			while (!loadAfterRetry.IsCompleted)
				yield return null;
			Assert.That(LegacyProfileMigration.Matches(migrated, loadAfterRetry.GetResult()), Is.True);
		}

		[UnityTest]
		public IEnumerator FailedV2WriteLeavesTheV1ProfileAndVerifiedBackupAvailable()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			var store = new SaveStore(directory);
			var sourceDocument = CreateDocument();
			var saveSource = store.SaveAsync(ProfileRepository.Slot, sourceDocument).GetAwaiter();
			while (!saveSource.IsCompleted)
				yield return null;
			saveSource.GetResult();

			var failingRepository = new FailingSkillProfileRepository();
			var migration = new SkillProfileMigrationService(
				new LegacyProfileMigrationSource(store, TestCurriculum.Create()),
				failingRepository,
				CreateMappingIndex()
			);
			var failedRun = migration.MigrateAsync().GetAwaiter();
			while (!failedRun.IsCompleted)
				yield return null;
			Assert.Throws<IOException>(() => failedRun.GetResult());
			Assert.That(failingRepository.SaveCalls, Is.EqualTo(1));

			var loadV1 = store.LoadAsync<ProfileDocument>(ProfileRepository.Slot).GetAwaiter();
			while (!loadV1.IsCompleted)
				yield return null;
			Assert.That(JsonUtility.ToJson(loadV1.GetResult()), Is.EqualTo(JsonUtility.ToJson(sourceDocument)));

			var backupExists = store.ExistsAsync(LegacyProfileMigrationSource.BackupSlot).GetAwaiter();
			while (!backupExists.IsCompleted)
				yield return null;
			Assert.That(backupExists.GetResult(), Is.True);
		}

		private static LegacyProfileMappingIndex CreateMappingIndex() => LegacyProfileMappingIndex.Build(
			new SkillCatalog
			{
				skills = new[]
				{
					new SkillItem
					{
						id = SkillId,
						kind = SkillKind.Sense,
						level = "A1",
						theme = "work",
						title = "issue (problem)",
						meaning = "a problem that needs attention"
					}
				}
			},
			new[]
			{
				new LessonDefinition
				{
					id = "lesson.current",
					unitId = "test.greetings",
					title = "Current lesson",
					goal = "Use issue in context.",
					level = "A1",
					theme = "people",
					skillIds = Array.Empty<string>(),
					isLegacy = true,
					variants = new[] { CreateLegacyVariant("exercise.current") }
				}
			},
			new LegacyProfileMappingManifest
			{
				exerciseSkills = new[]
				{
					new LegacyExerciseSkillMapping { exerciseId = "exercise.removed-mapped", skillId = SkillId }
				},
				unitAliases = new[]
				{
					new LegacyUnitAlias { legacyUnitId = "unit.removed", currentUnitId = "test.greetings" }
				}
			}
		);

		private static ExerciseVariant CreateLegacyVariant(string id) => new()
		{
			id = id,
			lessonId = "lesson.current",
			mode = ExerciseMode.TypedRecall,
			answers = new[] { "issue" },
			prompt = "What is the issue?",
			context = "A colleague explains a work issue.",
			hint = "It can mean a problem.",
			explanation = "The meaning depends on context.",
			isLegacy = true
		};

		private static Profile CreateProfile() => new()
		{
			attempts = 4,
			lastUnit = "unit.removed",
			recentReviews = { true, false },
			items =
			{
				new ExerciseProgress
				{
					id = "exercise.removed-mapped",
					successes = 3,
					recalls = 2,
					delayedRecalls = 1,
					stage = 3,
					failed = true,
					dueTicks = 638990000000000000,
					repairTicks = 638990000000000000,
					lastAttempt = 4
				},
				new ExerciseProgress
				{
					id = "exercise.deleted",
					successes = 2,
					recalls = 1,
					delayedRecalls = 0,
					stage = 1,
					lastAttempt = 3
				}
			}
		};

		private static ProfileDocument CreateDocument()
		{
			var profile = CreateProfile();
			return new ProfileDocument
			{
				version = profile.version,
				attempts = profile.attempts,
				lastUnit = profile.lastUnit,
				items = profile.items,
				recentReviews = profile.recentReviews
			};
		}

		private sealed class FailingSkillProfileRepository : ISkillProfileRepository
		{
			public int SaveCalls { get; private set; }

			public async Awaitable<bool> ExistsAsync()
			{
				await Awaitable.MainThreadAsync();
				return false;
			}

			public async Awaitable<SkillProfile> LoadAsync()
			{
				await Awaitable.MainThreadAsync();
				return new SkillProfile();
			}

			public async Awaitable SaveAsync(SkillProfile snapshot)
			{
				SaveCalls++;
				await Awaitable.MainThreadAsync();
				throw new IOException("Simulated v2 write failure.");
			}
		}
	}
}