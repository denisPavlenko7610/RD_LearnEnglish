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
	public sealed class PersonalVocabularyTransferTests
	{
		private sealed class MemoryRepository : IPersonalVocabularyRepository
		{
			public PersonalVocabulary Stored = new();
			public bool WritesBlocked { get; set; }
			public bool FailNextWrite { get; set; }
			public int SaveCalls { get; private set; }

			public async Awaitable<PersonalVocabulary> LoadAsync()
			{
				await Awaitable.MainThreadAsync();
				return Stored.Copy();
			}

			public async Awaitable SaveAsync(PersonalVocabulary snapshot)
			{
				SaveCalls++;
				await Awaitable.MainThreadAsync();
				if (FailNextWrite)
				{
					FailNextWrite = false;
					throw new IOException("Simulated save failure.");
				}

				Stored = snapshot.Copy();
			}
		}

		private sealed class MemoryBackup : IPersonalVocabularyImportBackup
		{
			public PersonalVocabulary Stored;
			public bool Fail { get; set; }
			public int SaveCalls { get; private set; }

			public async Awaitable<string> CreateVerifiedBackupAsync(PersonalVocabulary snapshot)
			{
				SaveCalls++;
				await Awaitable.MainThreadAsync();
				if (Fail)
					throw new IOException("Simulated backup failure.");

				Stored = snapshot.Copy();
				return "backup";
			}
		}

		[Test]
		public void CodecRejectsUnsupportedVersionsAndDuplicateIds()
		{
			var codec = new PersonalVocabularyTransferCodec();
			Assert.Throws<InvalidDataException>(() => codec.Deserialize("{\"formatVersion\":2,\"entries\":[]}"));
			Assert.Throws<InvalidDataException>(() => codec.Deserialize(
				"{\"formatVersion\":1,\"entries\":[" + EntryJson("same", "issue", "a problem") + "," +
				EntryJson("same", "issue", "a topic") + "]}"
			));
		}

		[Test]
		public void CodecSerializeRejectsNullDocument()
		{
			var exception = Assert.Throws<ArgumentNullException>(() =>
				new PersonalVocabularyTransferCodec().Serialize(null));

			Assert.That(exception.ParamName, Is.EqualTo("document"));
		}

		[Test]
		public void CodecMatchesEquivalentVocabularySnapshots()
		{
			var vocabulary = new PersonalVocabulary
			{
				entries = { CreateEntry("coffee", "coffee", "a drink", "I drink coffee.", "Work", true) }
			};

			Assert.That(new PersonalVocabularyTransferCodec().VocabulariesMatch(vocabulary, vocabulary.Copy()), Is.True);
		}

		[Test]
		public void CodecDoesNotMatchDifferentVocabularySnapshots()
		{
			var left = new PersonalVocabulary
			{
				entries = { CreateEntry("coffee", "coffee", "a drink") }
			};
			var right = left.Copy();
			right.entries[0].meaning = "a hot drink";

			Assert.That(new PersonalVocabularyTransferCodec().VocabulariesMatch(left, right), Is.False);
		}

		[TestCase(true, false)]
		[TestCase(false, true)]
		[TestCase(true, true)]
		public void CodecDoesNotMatchNullVocabularySnapshots(bool nullLeft, bool nullRight)
		{
			var vocabulary = new PersonalVocabulary();
			var left = nullLeft ? null : vocabulary;
			var right = nullRight ? null : vocabulary;

			Assert.That(new PersonalVocabularyTransferCodec().VocabulariesMatch(left, right), Is.False);
		}

		[UnityTest]
		public IEnumerator ExportRoundTripPreservesSensesContextsAndFields()
		{
			var repository = new MemoryRepository
			{
				Stored = new PersonalVocabulary
				{
					entries =
					{
						CreateEntry("problem", "issue", "a problem", "I have an issue.", "Work", true),
						CreateEntry("topic", "issue", "a subject being discussed", "Let's discuss this issue.", "Meeting")
					}
				}
			};
			var service = CreateService(repository, new MemoryBackup());

			var export = service.ExportAsync().GetAwaiter();
			while (!export.IsCompleted)
				yield return null;

			var document = new PersonalVocabularyTransferCodec().Deserialize(export.GetResult());
			Assert.That(document.formatVersion, Is.EqualTo(PersonalVocabularyExportDocument.CurrentFormatVersion));
			Assert.That(document.entries, Has.Length.EqualTo(2));
			Assert.That(document.entries[0].term, Is.EqualTo("issue"));
			Assert.That(document.entries[0].meaning, Is.EqualTo("a problem"));
			Assert.That(document.entries[0].example, Is.EqualTo("I have an issue."));
			Assert.That(document.entries[0].sourceNote, Is.EqualTo("Work"));
			Assert.That(document.entries[0].favorite, Is.True);
			Assert.That(document.entries[1].meaning, Is.EqualTo("a subject being discussed"));
			Assert.That(document.entries[1].example, Is.EqualTo("Let's discuss this issue."));
		}

		[UnityTest]
		public IEnumerator MergeDeduplicatesMatchingSenseAndContextButKeepsContextConflictsAndOtherSenses()
		{
			var repository = new MemoryRepository
			{
				Stored = new PersonalVocabulary
				{
					entries =
					{
						CreateEntry("stable-problem", "issue", "a problem", "I have an issue.", "Work"),
						CreateEntry("existing-topic", "issue", "a meeting topic")
					}
				}
			};
			var backup = new MemoryBackup();
			var service = CreateService(repository, backup);
			var incoming = new PersonalVocabularyExportDocument
			{
				entries = new[]
				{
					CreateEntry("copied-problem", " ISSUE ", "a   problem", "I have an issue.", "Work", true),
					CreateEntry("stable-problem", "issue", "a problem", "We found an issue.", "Release"),
					CreateEntry("new-topic", "issue", "a subject for discussion")
				}
			};
			string json = new PersonalVocabularyTransferCodec().Serialize(incoming);

			var previewTask = service.PreviewImportAsync(json).GetAwaiter();
			while (!previewTask.IsCompleted)
				yield return null;
			var preview = previewTask.GetResult();
			Assert.That(preview.CurrentEntryCount, Is.EqualTo(2));
			Assert.That(preview.IncomingEntryCount, Is.EqualTo(3));
			Assert.That(preview.MergeAddedCount, Is.EqualTo(2));
			Assert.That(preview.DuplicateSenseCount, Is.EqualTo(2));
			Assert.That(preview.ContextConflictCount, Is.EqualTo(1));
			Assert.That(preview.MergeEntryIdCollisionCount, Is.EqualTo(1));
			Assert.That(preview.ReplaceEntryCount, Is.EqualTo(3));

			var apply = service.ApplyImportAsync(preview, PersonalVocabularyImportMode.Merge).GetAwaiter();
			while (!apply.IsCompleted)
				yield return null;
			apply.GetResult();

			Assert.That(backup.Stored.entries, Has.Count.EqualTo(2));
			Assert.That(repository.Stored.entries, Has.Count.EqualTo(4));
			Assert.That(repository.Stored.entries.Single(entry => entry.id == "stable-problem").favorite, Is.True);
			Assert.That(repository.Stored.entries.Any(entry => entry.example == "We found an issue."), Is.True);
			Assert.That(repository.Stored.entries.Any(entry => entry.meaning == "a subject for discussion"), Is.True);
			Assert.That(repository.Stored.entries.Select(entry => entry.id).Distinct(StringComparer.Ordinal).Count(), Is.EqualTo(4));
		}

		[UnityTest]
		public IEnumerator ReplaceKeepsImportedContextVariantsAndRemapsChangedSenseIdentity()
		{
			var repository = new MemoryRepository
			{
				Stored = new PersonalVocabulary
				{
					entries = { CreateEntry("shared-id", "issue", "a problem", "Old context", "Local") }
				}
			};
			var backup = new MemoryBackup();
			var service = CreateService(repository, backup);
			var incoming = new PersonalVocabularyExportDocument
			{
				entries = new[]
				{
					CreateEntry("shared-id", "issue", "an important event", "A new context", "Imported"),
					CreateEntry("same-sense-context-2", "issue", "an important event", "Another context", "Imported")
				}
			};
			string json = new PersonalVocabularyTransferCodec().Serialize(incoming);
			var previewTask = service.PreviewImportAsync(json).GetAwaiter();
			while (!previewTask.IsCompleted)
				yield return null;
			var preview = previewTask.GetResult();
			Assert.That(preview.ReplaceEntryCount, Is.EqualTo(2));
			Assert.That(preview.ReplaceRemovedCount, Is.EqualTo(1));
			Assert.That(preview.ReplaceEntryIdCollisionCount, Is.EqualTo(1));

			var apply = service.ApplyImportAsync(preview, PersonalVocabularyImportMode.Replace).GetAwaiter();
			while (!apply.IsCompleted)
				yield return null;
			apply.GetResult();

			Assert.That(backup.Stored.entries.Single().meaning, Is.EqualTo("a problem"));
			Assert.That(repository.Stored.entries, Has.Count.EqualTo(2));
			Assert.That(repository.Stored.entries.Any(entry => entry.id == "shared-id"), Is.False);
			Assert.That(repository.Stored.entries.Select(entry => entry.example), Is.EquivalentTo(new[] { "A new context", "Another context" }));
			Assert.That(repository.Stored.entries.Select(entry => entry.id).Distinct(StringComparer.Ordinal).Count(), Is.EqualTo(2));
		}

		[UnityTest]
		public IEnumerator StalePreviewAndBackupFailureDoNotWriteCurrentVocabulary()
		{
			var repository = new MemoryRepository
			{
				Stored = new PersonalVocabulary { entries = { CreateEntry("one", "coffee", "a drink") } }
			};
			var backup = new MemoryBackup();
			var service = CreateService(repository, backup);
			string json = new PersonalVocabularyTransferCodec().Serialize(new PersonalVocabularyExportDocument
			{
				entries = new[] { CreateEntry("two", "tea", "a drink") }
			});
			var previewTask = service.PreviewImportAsync(json).GetAwaiter();
			while (!previewTask.IsCompleted)
				yield return null;
			var preview = previewTask.GetResult();
			repository.Stored.entries[0].meaning = "changed after preview";

			var staleApply = service.ApplyImportAsync(preview, PersonalVocabularyImportMode.Replace).GetAwaiter();
			while (!staleApply.IsCompleted)
				yield return null;
			Assert.Throws<InvalidOperationException>(() => staleApply.GetResult());
			Assert.That(backup.SaveCalls, Is.Zero);
			Assert.That(repository.SaveCalls, Is.Zero);
			Assert.That(repository.Stored.entries[0].meaning, Is.EqualTo("changed after preview"));

			var freshPreviewTask = service.PreviewImportAsync(json).GetAwaiter();
			while (!freshPreviewTask.IsCompleted)
				yield return null;
			backup.Fail = true;
			var failedBackupApply = service.ApplyImportAsync(freshPreviewTask.GetResult(), PersonalVocabularyImportMode.Replace).GetAwaiter();
			while (!failedBackupApply.IsCompleted)
				yield return null;
			Assert.Throws<IOException>(() => failedBackupApply.GetResult());
			Assert.That(repository.SaveCalls, Is.Zero);
			Assert.That(repository.Stored.entries[0].meaning, Is.EqualTo("changed after preview"));
		}

		[UnityTest]
		public IEnumerator FailedImportWriteLeavesCurrentDataAndBackupAvailable()
		{
			var original = new PersonalVocabulary { entries = { CreateEntry("one", "coffee", "a drink") } };
			var repository = new MemoryRepository { Stored = original.Copy(), FailNextWrite = true };
			var backup = new MemoryBackup();
			var service = CreateService(repository, backup);
			string json = new PersonalVocabularyTransferCodec().Serialize(new PersonalVocabularyExportDocument
			{
				entries = new[] { CreateEntry("two", "tea", "a drink") }
			});
			var previewTask = service.PreviewImportAsync(json).GetAwaiter();
			while (!previewTask.IsCompleted)
				yield return null;
			var apply = service.ApplyImportAsync(previewTask.GetResult(), PersonalVocabularyImportMode.Replace).GetAwaiter();
			while (!apply.IsCompleted)
				yield return null;

			Assert.Throws<IOException>(() => apply.GetResult());
			Assert.That(backup.Stored.entries.Single().id, Is.EqualTo("one"));
			Assert.That(repository.Stored.entries.Single().id, Is.EqualTo("one"));
		}

		private static PersonalVocabularyTransferService CreateService(MemoryRepository repository, MemoryBackup backup) =>
			new(repository, new PersonalVocabularyTransferCodec(), backup);

		private static PersonalEntry CreateEntry(
			string id,
			string term,
			string meaning,
			string example = "",
			string sourceNote = "",
			bool favorite = false
		) => new()
		{
			id = id,
			term = term.Trim(),
			meaning = meaning.Trim(),
			example = example,
			sourceNote = sourceNote,
			createdUtc = "2026-12-11T09:00:00.0000000Z",
			favorite = favorite
		};

		private static string EntryJson(string id, string term, string meaning) =>
			"{\"id\":\"" + id + "\",\"term\":\"" + term + "\",\"meaning\":\"" + meaning +
			"\",\"example\":\"\",\"sourceNote\":\"\",\"skillId\":\"\",\"createdUtc\":\"2026-12-11T09:00:00.0000000Z\",\"favorite\":false}";
	}
}