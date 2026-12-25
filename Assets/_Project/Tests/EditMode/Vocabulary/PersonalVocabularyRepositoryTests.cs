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
	public sealed class PersonalVocabularyRepositoryTests
	{
		[Test]
		public void ConstructorRejectsNullStore()
		{
			var exception = Assert.Throws<ArgumentNullException>(() => new PersonalVocabularyRepository(null));

			Assert.That(exception.ParamName, Is.EqualTo("store"));
		}

		[UnityTest]
		public IEnumerator SeparateSlotLoadsAndRoundTripsPersonalEntries()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			var repository = new PersonalVocabularyRepository(new SaveStore(directory));
			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;
			var vocabulary = load.GetResult();
			Assert.That(vocabulary.entries, Is.Empty);
			Assert.That(repository.WritesBlocked, Is.False);

			vocabulary.entries.Add(new PersonalEntry
			{
				id = "coffee-drink",
				term = "coffee",
				meaning = "a drink",
				createdUtc = "2026-12-11T09:00:00.0000000Z"
			});
			var save = repository.SaveAsync(vocabulary).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;
			save.GetResult();
			Assert.That(File.Exists(Path.Combine(directory, PersonalVocabularyRepository.Slot + ".json")), Is.True);

			var reload = new PersonalVocabularyRepository(new SaveStore(directory)).LoadAsync().GetAwaiter();
			while (!reload.IsCompleted)
				yield return null;
			Assert.That(reload.GetResult().entries[0].meaning, Is.EqualTo("a drink"));
		}

		[UnityTest]
		public IEnumerator NullStoredDocumentIsPreservedAndBlocksWrites()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(directory);
			string path = Path.Combine(directory, PersonalVocabularyRepository.Slot + ".json");
			const string invalidDocument = "null";
			File.WriteAllText(path, invalidDocument);

			var repository = new PersonalVocabularyRepository(new SaveStore(directory));
			LogAssert.Expect(LogType.Warning,
				"Personal vocabulary could not be loaded and is preserved unchanged: Invalid personal vocabulary; original files preserved.");
			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			Assert.That(load.GetResult().entries, Is.Empty);
			Assert.That(repository.WritesBlocked, Is.True);

			var save = repository.SaveAsync(new PersonalVocabulary()).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			Assert.Throws<InvalidOperationException>(() => save.GetResult());
			Assert.That(File.ReadAllText(path), Is.EqualTo(invalidDocument));
		}

		[UnityTest]
		public IEnumerator SaveRejectsNullSnapshot()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			var repository = new PersonalVocabularyRepository(new SaveStore(directory));
			var save = repository.SaveAsync(null).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			var exception = Assert.Throws<ArgumentNullException>(() => save.GetResult());

			Assert.That(exception.ParamName, Is.EqualTo("snapshot"));
		}

		[UnityTest]
		public IEnumerator UnsupportedSaveIsPreservedAndBlocksWrites()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(directory);
			string path = Path.Combine(directory, PersonalVocabularyRepository.Slot + ".json");
			const string unsupported = "{\"version\":2,\"entries\":[]}";
			File.WriteAllText(path, unsupported);

			var repository = new PersonalVocabularyRepository(new SaveStore(directory));
			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;
			Assert.That(load.GetResult().entries, Is.Empty);
			Assert.That(repository.WritesBlocked, Is.True);

			var save = repository.SaveAsync(new PersonalVocabulary()).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;
			Assert.Throws<InvalidOperationException>(() => save.GetResult());
			Assert.That(File.ReadAllText(path), Is.EqualTo(unsupported));
		}
	}
}