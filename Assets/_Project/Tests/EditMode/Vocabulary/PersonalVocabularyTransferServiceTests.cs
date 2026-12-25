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
	public sealed class PersonalVocabularyTransferServiceTests
	{
		private sealed class MemoryRepository : IPersonalVocabularyRepository
		{
			public PersonalVocabulary Stored = new();
			public bool WritesBlocked { get; set; }
			public bool AlterAfterSave { get; set; }
			public bool BlockNextLoad { get; set; }
			public bool LoadWasBlocked { get; private set; }
			public int SaveCalls { get; private set; }
			public AwaitableCompletionSource<PersonalVocabulary> BlockedLoad { get; } = new();

			public Awaitable<PersonalVocabulary> LoadAsync()
			{
				if (BlockNextLoad)
				{
					BlockNextLoad = false;
					LoadWasBlocked = true;
					return BlockedLoad.Awaitable;
				}

				return Completed(Stored.Copy());
			}

			public async Awaitable SaveAsync(PersonalVocabulary snapshot)
			{
				SaveCalls++;
				await Awaitable.MainThreadAsync();
				Stored = snapshot.Copy();
				if (AlterAfterSave && Stored.entries.Count > 0)
					Stored.entries[0].meaning += " changed";
			}

			public void CompleteBlockedLoad() => BlockedLoad.SetResult(Stored.Copy());
		}

		private sealed class MemoryBackup : IPersonalVocabularyImportBackup
		{
			public PersonalVocabulary Stored;
			public int SaveCalls { get; private set; }

			public async Awaitable<string> CreateVerifiedBackupAsync(PersonalVocabulary snapshot)
			{
				SaveCalls++;
				await Awaitable.MainThreadAsync();
				Stored = snapshot.Copy();
				return "backup";
			}
		}

		private sealed class UnusedRepository : IPersonalVocabularyRepository
		{
			public bool WritesBlocked => false;

			public Awaitable<PersonalVocabulary> LoadAsync() => throw new NotSupportedException();

			public Awaitable SaveAsync(PersonalVocabulary snapshot) => throw new NotSupportedException();
		}

		private sealed class UnusedBackup : IPersonalVocabularyImportBackup
		{
			public Awaitable<string> CreateVerifiedBackupAsync(PersonalVocabulary snapshot) =>
				throw new NotSupportedException();
		}

		[TestCase("repository")]
		[TestCase("codec")]
		[TestCase("backup")]
		public void ConstructorRejectsNullRequiredDependencies(string argumentName)
		{
			IPersonalVocabularyRepository repository = new UnusedRepository();
			IPersonalVocabularyTransferCodec codec = new PersonalVocabularyTransferCodec();
			IPersonalVocabularyImportBackup backup = new UnusedBackup();
			switch (argumentName)
			{
				case "repository":
					repository = null;
					break;
				case "codec":
					codec = null;
					break;
				case "backup":
					backup = null;
					break;
			}

			var exception = Assert.Throws<ArgumentNullException>(() =>
				new PersonalVocabularyTransferService(repository, codec, backup));

			Assert.That(exception.ParamName, Is.EqualTo(argumentName));
		}

		[UnityTest]
		public IEnumerator ApplyImportRejectsNullForeignInvalidAndPreviouslyAppliedPreviews()
		{
			var repository = new MemoryRepository();
			var backup = new MemoryBackup();
			var service = CreateService(repository, backup);
			var foreignService = CreateService(new MemoryRepository(), new MemoryBackup());
			string json = CreateImportJson();
			PersonalVocabularyImportPreview preview = null;
			PersonalVocabularyImportPreview foreignPreview = null;
			yield return CreatePreview(service, json, result => preview = result);
			yield return CreatePreview(foreignService, json, result => foreignPreview = result);

			var nullException = Assert.Throws<ArgumentNullException>(() =>
				service.ApplyImportAsync(null, PersonalVocabularyImportMode.Merge).GetAwaiter().GetResult());
			Assert.That(nullException.ParamName, Is.EqualTo("preview"));

			var ownerException = Assert.Throws<ArgumentException>(() =>
				service.ApplyImportAsync(foreignPreview, PersonalVocabularyImportMode.Merge).GetAwaiter().GetResult());
			Assert.That(ownerException.ParamName, Is.EqualTo("preview"));
			Assert.That(ownerException.Message, Does.Contain("Import preview was created by a different transfer service."));

			var modeException = Assert.Throws<ArgumentOutOfRangeException>(() =>
				service.ApplyImportAsync(preview, (PersonalVocabularyImportMode)99).GetAwaiter().GetResult());
			Assert.That(modeException.ParamName, Is.EqualTo("mode"));

			var apply = service.ApplyImportAsync(preview, PersonalVocabularyImportMode.Merge).GetAwaiter();
			while (!apply.IsCompleted)
				yield return null;
			apply.GetResult();

			var appliedException = Assert.Throws<InvalidOperationException>(() =>
				service.ApplyImportAsync(preview, PersonalVocabularyImportMode.Merge).GetAwaiter().GetResult());
			Assert.That(appliedException.Message, Is.EqualTo("Import preview has already been applied."));
		}

		[UnityTest]
		public IEnumerator ApplyImportRejectsWhenAnotherImportIsInProgress()
		{
			var repository = new MemoryRepository();
			var service = CreateService(repository, new MemoryBackup());
			PersonalVocabularyImportPreview preview = null;
			yield return CreatePreview(service, CreateImportJson(), result => preview = result);
			repository.BlockNextLoad = true;

			var firstApply = service.ApplyImportAsync(preview, PersonalVocabularyImportMode.Merge).GetAwaiter();
			Assert.That(repository.LoadWasBlocked, Is.True);
			var concurrentApply = service.ApplyImportAsync(preview, PersonalVocabularyImportMode.Merge).GetAwaiter();
			repository.CompleteBlockedLoad();
			while (!firstApply.IsCompleted)
				yield return null;
			firstApply.GetResult();

			var exception = Assert.Throws<InvalidOperationException>(() => concurrentApply.GetResult());
			Assert.That(exception.Message, Is.EqualTo("A personal vocabulary import is already in progress."));
		}

		[UnityTest]
		public IEnumerator ApplyImportRejectsWhenVocabularyChangedAfterPreview()
		{
			var repository = new MemoryRepository
			{
				Stored = new PersonalVocabulary { entries = { CreateEntry("current", "coffee", "a drink") } }
			};
			var backup = new MemoryBackup();
			var service = CreateService(repository, backup);
			PersonalVocabularyImportPreview preview = null;
			yield return CreatePreview(service, CreateImportJson(), result => preview = result);
			repository.Stored.entries[0].meaning = "changed after preview";

			var apply = service.ApplyImportAsync(preview, PersonalVocabularyImportMode.Replace).GetAwaiter();
			while (!apply.IsCompleted)
				yield return null;
			var exception = Assert.Throws<InvalidOperationException>(() => apply.GetResult());

			Assert.That(exception.Message,
				Is.EqualTo("Personal vocabulary changed after import preview; create a new preview before importing."));
			Assert.That(backup.SaveCalls, Is.Zero);
			Assert.That(repository.SaveCalls, Is.Zero);
			Assert.That(repository.Stored.entries[0].meaning, Is.EqualTo("changed after preview"));
		}

		[UnityTest]
		public IEnumerator ApplyImportRejectsWhenReadBackDoesNotMatchTheCandidate()
		{
			var repository = new MemoryRepository
			{
				Stored = new PersonalVocabulary { entries = { CreateEntry("current", "coffee", "a drink") } },
				AlterAfterSave = true
			};
			var backup = new MemoryBackup();
			var service = CreateService(repository, backup);
			PersonalVocabularyImportPreview preview = null;
			yield return CreatePreview(service, CreateImportJson(), result => preview = result);

			var apply = service.ApplyImportAsync(preview, PersonalVocabularyImportMode.Replace).GetAwaiter();
			while (!apply.IsCompleted)
				yield return null;
			var exception = Assert.Throws<IOException>(() => apply.GetResult());

			Assert.That(exception.Message,
				Is.EqualTo("Imported personal vocabulary failed read-back verification; the previous vocabulary remains in its verified backup."));
			Assert.That(backup.Stored.entries.Single().id, Is.EqualTo("current"));
			Assert.That(repository.SaveCalls, Is.EqualTo(1));
			Assert.That(repository.Stored.entries.Single().meaning, Is.EqualTo("a drink changed"));
		}

		private static PersonalVocabularyTransferService CreateService(
			IPersonalVocabularyRepository repository,
			IPersonalVocabularyImportBackup backup
		) => new(repository, new PersonalVocabularyTransferCodec(), backup);

		private static string CreateImportJson() => new PersonalVocabularyTransferCodec().Serialize(
			new PersonalVocabularyExportDocument { entries = new[] { CreateEntry("imported", "tea", "a drink") } });

		private static IEnumerator CreatePreview(
			PersonalVocabularyTransferService service,
			string json,
			Action<PersonalVocabularyImportPreview> setPreview
		)
		{
			var preview = service.PreviewImportAsync(json).GetAwaiter();
			while (!preview.IsCompleted)
				yield return null;
			setPreview(preview.GetResult());
		}

		private static Awaitable<T> Completed<T>(T value)
		{
			var source = new AwaitableCompletionSource<T>();
			source.SetResult(value);
			return source.Awaitable;
		}

		private static PersonalEntry CreateEntry(string id, string term, string meaning) => new()
		{
			id = id,
			term = term,
			meaning = meaning,
			createdUtc = "2026-12-11T09:00:00.0000000Z"
		};
	}
}