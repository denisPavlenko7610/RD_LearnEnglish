using System;
using System.Collections;
using System.IO;
using System.Threading;
using LearnEnglish.Core;
using NUnit.Framework;
using RD.Save;
using UnityEngine;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class PersonalVocabularyImportBackupRepositoryTests
	{
		private sealed class MemoryStorage : ISaveStorage
		{
			public string Payload { get; private set; }
			public string WrittenSlot { get; private set; }
			public bool CorruptRead { get; set; }

			public async Awaitable<bool> ExistsAsync(string slotId, CancellationToken cancellationToken = default)
			{
				await Awaitable.MainThreadAsync();
				return Payload != null;
			}

			public async Awaitable<string> ReadAsync(string slotId, CancellationToken cancellationToken = default)
			{
				await Awaitable.MainThreadAsync();
				if (Payload == null)
					throw new FileNotFoundException();

				if (CorruptRead)
				{
					var vocabulary = JsonUtility.FromJson<PersonalVocabulary>(Payload);
					vocabulary.entries[0].meaning = "a different drink";
					Payload = JsonUtility.ToJson(vocabulary);
				}

				return Payload;
			}

			public async Awaitable WriteAsync(string slotId, string payload, CancellationToken cancellationToken = default)
			{
				await Awaitable.MainThreadAsync();
				WrittenSlot = slotId;
				Payload = payload;
			}

			public async Awaitable DeleteAsync(string slotId, CancellationToken cancellationToken = default)
			{
				await Awaitable.MainThreadAsync();
				Payload = null;
			}
		}

		[Test]
		public void ConstructorRejectsNullStore()
		{
			var exception = Assert.Throws<ArgumentNullException>(() =>
				new PersonalVocabularyImportBackupRepository(null, null));

			Assert.That(exception.ParamName, Is.EqualTo("store"));
		}

		[UnityTest]
		public IEnumerator CreateVerifiedBackupRejectsNullSnapshot()
		{
			var repository = CreateRepository(new MemoryStorage());
			var backup = repository.CreateVerifiedBackupAsync(null).GetAwaiter();
			while (!backup.IsCompleted)
				yield return null;

			var exception = Assert.Throws<ArgumentNullException>(() => backup.GetResult());

			Assert.That(exception.ParamName, Is.EqualTo("snapshot"));
		}

		[UnityTest]
		public IEnumerator CreateVerifiedBackupStoresAndTracksVerifiedSnapshot()
		{
			var storage = new MemoryStorage();
			var repository = CreateRepository(storage);
			var snapshot = CreateVocabulary();
			var backup = repository.CreateVerifiedBackupAsync(snapshot).GetAwaiter();
			snapshot.entries[0].meaning = "changed after backup request";
			while (!backup.IsCompleted)
				yield return null;

			string slot = backup.GetResult();
			var restored = JsonUtility.FromJson<PersonalVocabulary>(storage.Payload);

			Assert.That(slot, Does.StartWith(PersonalVocabularyImportBackupRepository.BackupSlotPrefix));
			Assert.That(storage.WrittenSlot, Is.EqualTo(slot));
			Assert.That(repository.LastBackupSlot, Is.EqualTo(slot));
			Assert.That(restored.entries[0].meaning, Is.EqualTo("a drink"));
		}

		[UnityTest]
		public IEnumerator CreateVerifiedBackupRejectsMismatchedReadBack()
		{
			var storage = new MemoryStorage { CorruptRead = true };
			var repository = CreateRepository(storage);
			var backup = repository.CreateVerifiedBackupAsync(CreateVocabulary()).GetAwaiter();
			while (!backup.IsCompleted)
				yield return null;

			Assert.Throws<InvalidSaveDataException>(() => backup.GetResult());
			Assert.That(repository.LastBackupSlot, Is.Null);
		}

		private static PersonalVocabularyImportBackupRepository CreateRepository(MemoryStorage storage) =>
			new(new SaveStore(storage, new UnityJsonSaveSerializer()), null);

		private static PersonalVocabulary CreateVocabulary() => new()
		{
			entries =
			{
				new PersonalEntry
				{
					id = "coffee-drink",
					term = "coffee",
					meaning = "a drink",
					createdUtc = "2026-12-11T09:00:00.0000000Z"
				}
			}
		};
	}
}