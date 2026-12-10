using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using LearnEnglish.Core;
using NUnit.Framework;
using RD.Save;
using UnityEngine;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class SkillProfileTransferTests
	{
		private readonly SkillProfileTransferCodec _codec = new();

		[Test]
		public void ExportDocumentRoundTripsProfileAndLegacyArchive()
		{
			var profile = CreateProfileWithArchive("sense:issue.problem");
			var json = _codec.Serialize(new SkillProfileExportDocument { profile = profile });
			var restored = _codec.Deserialize(json);

			Assert.That(restored.formatVersion, Is.EqualTo(SkillProfileExportDocument.CurrentFormatVersion));
			Assert.That(_codec.ProfilesMatch(profile, restored.profile), Is.True);
			Assert.That(restored.profile.legacyArchive.exercises[0].exerciseId, Is.EqualTo("exercise.legacy"));
		}

		[Test]
		public void InvalidJsonAndUnsupportedFormatAreRejected()
		{
			Assert.Throws<InvalidDataException>(() => _codec.Deserialize("not json"));
			Assert.Throws<InvalidDataException>(() => _codec.Deserialize(
				JsonUtility.ToJson(new SkillProfileExportDocument
				{
					formatVersion = SkillProfileExportDocument.CurrentFormatVersion + 1,
					profile = new SkillProfile()
				})
			));
		}

		[UnityTest]
		public IEnumerator ImportPreviewReportsReplacementAndCreatesVerifiedBackup()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			var store = new SaveStore(directory);
			var current = CreateProfile("sense:issue.problem", "sense:removed");
			var repository = new SkillProfileRepository(store);
			var saveCurrent = repository.SaveAsync(current).GetAwaiter();
			while (!saveCurrent.IsCompleted)
				yield return null;
			saveCurrent.GetResult();

			var incoming = CreateProfileWithArchive("sense:issue.problem", "sense:new");
			var service = new SkillProfileTransferService(
				repository,
				_codec,
				new SkillProfileImportBackupRepository(store)
			);
			var previewAwaiter = service.PreviewImportAsync(_codec.Serialize(
				new SkillProfileExportDocument { profile = incoming }
			)).GetAwaiter();
			while (!previewAwaiter.IsCompleted)
				yield return null;
			var preview = previewAwaiter.GetResult();

			Assert.That(preview.AddedSkillIds, Is.EquivalentTo(new[] { "sense:new" }));
			Assert.That(preview.ReplacedSkillIds, Is.EquivalentTo(new[] { "sense:issue.problem" }));
			Assert.That(preview.RemovedSkillIds, Is.EquivalentTo(new[] { "sense:removed" }));
			Assert.That(preview.CurrentLegacyArchiveWillBeReplaced, Is.False);
			Assert.That(preview.IncomingContainsLegacyArchive, Is.True);

			var apply = service.ApplyImportAsync(preview).GetAwaiter();
			while (!apply.IsCompleted)
				yield return null;
			apply.GetResult();

			var loadImported = repository.LoadAsync().GetAwaiter();
			while (!loadImported.IsCompleted)
				yield return null;
			Assert.That(_codec.ProfilesMatch(incoming, loadImported.GetResult()), Is.True);

			var loadBackup = store.LoadAsync<SkillProfile>(SkillProfileImportBackupRepository.BackupSlot).GetAwaiter();
			while (!loadBackup.IsCompleted)
				yield return null;
			var backup = loadBackup.GetResult();
			backup.Normalize();
			backup.Validate();
			Assert.That(_codec.ProfilesMatch(current, backup), Is.True);

			var export = service.ExportAsync().GetAwaiter();
			while (!export.IsCompleted)
				yield return null;
			Assert.That(_codec.ProfilesMatch(incoming, _codec.Deserialize(export.GetResult()).profile), Is.True);
		}

		[UnityTest]
		public IEnumerator InvalidOrUnsupportedImportLeavesCurrentSaveUntouched()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(directory);
			var current = CreateProfile("sense:current");
			string path = Path.Combine(directory, SkillProfileRepository.Slot + ".json");
			File.WriteAllText(path, JsonUtility.ToJson(current));
			string originalJson = File.ReadAllText(path);
			var store = new SaveStore(directory);
			var service = new SkillProfileTransferService(
				new SkillProfileRepository(store),
				_codec,
				new SkillProfileImportBackupRepository(store)
			);

			var invalidJson = service.PreviewImportAsync("not json").GetAwaiter();
			while (!invalidJson.IsCompleted)
				yield return null;
			Assert.Throws<InvalidDataException>(() => invalidJson.GetResult());

			string unsupportedJson = JsonUtility.ToJson(new SkillProfileExportDocument
			{
				formatVersion = SkillProfileExportDocument.CurrentFormatVersion + 1,
				profile = CreateProfile("sense:incoming")
			});
			var unsupported = service.PreviewImportAsync(unsupportedJson).GetAwaiter();
			while (!unsupported.IsCompleted)
				yield return null;
			Assert.Throws<InvalidDataException>(() => unsupported.GetResult());

			Assert.That(File.ReadAllText(path), Is.EqualTo(originalJson));
			Assert.That(File.Exists(Path.Combine(directory, SkillProfileImportBackupRepository.BackupSlot + ".json")), Is.False);
		}

		[UnityTest]
		public IEnumerator StalePreviewAndBackupFailureCannotReplaceCurrentProfile()
		{
			var original = CreateProfile("sense:original");
			var repository = new MemorySkillProfileRepository(original);
			var backup = new MemoryProfileBackup();
			var service = new SkillProfileTransferService(repository, _codec, backup);
			var previewAwaiter = service.PreviewImportAsync(_codec.Serialize(
				new SkillProfileExportDocument { profile = CreateProfile("sense:incoming") }
			)).GetAwaiter();
			while (!previewAwaiter.IsCompleted)
				yield return null;
			var preview = previewAwaiter.GetResult();

			repository.Snapshot = CreateProfile("sense:changed");
			var staleApply = service.ApplyImportAsync(preview).GetAwaiter();
			while (!staleApply.IsCompleted)
				yield return null;
			Assert.Throws<InvalidOperationException>(() => staleApply.GetResult());
			Assert.That(backup.Calls, Is.Zero);
			Assert.That(_codec.ProfilesMatch(CreateProfile("sense:changed"), repository.Snapshot), Is.True);

			var backupFailure = new MemoryProfileBackup { Fail = true };
			var backupFailureRepository = new MemorySkillProfileRepository(original);
			var backupFailureService = new SkillProfileTransferService(backupFailureRepository, _codec, backupFailure);
			var backupFailurePreview = backupFailureService.PreviewImportAsync(_codec.Serialize(
				new SkillProfileExportDocument { profile = CreateProfile("sense:incoming") }
			)).GetAwaiter();
			while (!backupFailurePreview.IsCompleted)
				yield return null;
			var backupFailureApply = backupFailureService.ApplyImportAsync(backupFailurePreview.GetResult()).GetAwaiter();
			while (!backupFailureApply.IsCompleted)
				yield return null;
			Assert.Throws<IOException>(() => backupFailureApply.GetResult());
			Assert.That(backupFailureRepository.SaveCalls, Is.Zero);
			Assert.That(_codec.ProfilesMatch(original, backupFailureRepository.Snapshot), Is.True);
		}

		[UnityTest]
		public IEnumerator FailedProfileWriteLeavesVerifiedPreImportBackup()
		{
			var original = CreateProfile("sense:original");
			var repository = new MemorySkillProfileRepository(original) { FailSave = true };
			var backup = new MemoryProfileBackup();
			var service = new SkillProfileTransferService(repository, _codec, backup);
			var previewAwaiter = service.PreviewImportAsync(_codec.Serialize(
				new SkillProfileExportDocument { profile = CreateProfile("sense:incoming") }
			)).GetAwaiter();
			while (!previewAwaiter.IsCompleted)
				yield return null;
			var apply = service.ApplyImportAsync(previewAwaiter.GetResult()).GetAwaiter();
			while (!apply.IsCompleted)
				yield return null;

			Assert.Throws<IOException>(() => apply.GetResult());
			Assert.That(_codec.ProfilesMatch(original, repository.Snapshot), Is.True);
			Assert.That(backup.Calls, Is.EqualTo(1));
			Assert.That(_codec.ProfilesMatch(original, backup.Snapshot), Is.True);
		}

		private static SkillProfile CreateProfile(params string[] skillIds)
		{
			var profile = new SkillProfile();
			foreach (string skillId in skillIds)
				profile.skills.Add(new SkillProgress { skillId = skillId, recognitionCount = 1 });
			profile.Validate();
			return profile;
		}

		private static SkillProfile CreateProfileWithArchive(params string[] skillIds)
		{
			var profile = CreateProfile(skillIds);
			profile.legacyArchive = new LegacyProfileArchive
			{
				sourceVersion = Profile.CurrentVersion,
				attempts = 1,
				lastUnit = "legacy.deleted",
				resumeUnitId = "test.greetings",
				recentReviews = new List<bool> { true },
				exercises = new List<LegacyExerciseProgress>
				{
					new()
					{
						exerciseId = "exercise.legacy",
						mappedSkillId = string.Empty,
						successes = 1,
						recalls = 1,
						delayedRecalls = 1,
						stage = 1,
						lastAttempt = 1
					}
				}
			};
			profile.Validate();
			return profile;
		}

		private sealed class MemorySkillProfileRepository : ISkillProfileRepository
		{
			public SkillProfile Snapshot { get; set; }
			public bool FailSave { get; set; }
			public int SaveCalls { get; private set; }

			public MemorySkillProfileRepository(SkillProfile snapshot)
			{
				Snapshot = snapshot.Copy();
			}

			public async Awaitable<bool> ExistsAsync()
			{
				await Awaitable.MainThreadAsync();
				return true;
			}

			public async Awaitable<SkillProfile> LoadAsync()
			{
				await Awaitable.MainThreadAsync();
				return Snapshot.Copy();
			}

			public async Awaitable SaveAsync(SkillProfile snapshot)
			{
				SaveCalls++;
				await Awaitable.MainThreadAsync();
				if (FailSave)
					throw new IOException("Simulated profile write failure.");

				Snapshot = snapshot.Copy();
			}
		}

		private sealed class MemoryProfileBackup : ISkillProfileImportBackup
		{
			public SkillProfile Snapshot { get; private set; }
			public bool Fail { get; set; }
			public int Calls { get; private set; }

			public async Awaitable CreateVerifiedBackupAsync(SkillProfile profile)
			{
				Calls++;
				await Awaitable.MainThreadAsync();
				if (Fail)
					throw new IOException("Simulated backup write failure.");

				Snapshot = profile.Copy();
			}
		}
	}
}