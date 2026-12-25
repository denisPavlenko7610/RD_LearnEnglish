using System;
using System.Reflection;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class PersonalVocabularyImportPreviewTests
	{
		[Test]
		public void BelongsToRecognizesOnlyItsOwner()
		{
			var owner = new object();
			var preview = CreatePreview(owner, CreateVocabulary("current-entry"), CreateVocabulary("merged-entry"),
				CreateVocabulary("replacement-entry"));

			Assert.That(Invoke<bool>(preview, "BelongsTo", owner), Is.True);
			Assert.That(Invoke<bool>(preview, "BelongsTo", new object()), Is.False);
			Assert.That(Invoke<bool>(preview, "BelongsTo", (object)null), Is.False);
		}

		[Test]
		public void CopyCurrentReturnsDetachedSnapshot()
		{
			var current = CreateVocabulary("current-entry");
			var preview = CreatePreview(new object(), current, CreateVocabulary("merged-entry"),
				CreateVocabulary("replacement-entry"));
			current.entries[0].meaning = "changed after preview";

			var copy = Invoke<PersonalVocabulary>(preview, "CopyCurrent");
			Assert.That(copy.entries[0].meaning, Is.EqualTo("meaning-current-entry"));
			copy.entries[0].meaning = "changed returned copy";

			var secondCopy = Invoke<PersonalVocabulary>(preview, "CopyCurrent");
			Assert.That(secondCopy.entries[0].meaning, Is.EqualTo("meaning-current-entry"));
		}

		[Test]
		public void CopyCurrentSupportsEmptyVocabulary()
		{
			var preview = CreatePreview(new object(), new PersonalVocabulary(), new PersonalVocabulary(),
				new PersonalVocabulary());

			var copy = Invoke<PersonalVocabulary>(preview, "CopyCurrent");
			Assert.That(copy.entries, Is.Empty);
			copy.entries.Add(CreateEntry("added-to-copy"));

			Assert.That(Invoke<PersonalVocabulary>(preview, "CopyCurrent").entries, Is.Empty);
		}

		[Test]
		public void CopyForSelectsAndDetachesTheRequestedModeSnapshot()
		{
			var merged = CreateVocabulary("merged-entry");
			var replacement = CreateVocabulary("replacement-entry");
			var preview = CreatePreview(new object(), CreateVocabulary("current-entry"), merged, replacement);
			merged.entries[0].meaning = "changed after preview";
			replacement.entries[0].meaning = "changed after preview";

			var mergeCopy = Invoke<PersonalVocabulary>(preview, "CopyFor", PersonalVocabularyImportMode.Merge);
			Assert.That(mergeCopy.entries[0].id, Is.EqualTo("merged-entry"));
			Assert.That(mergeCopy.entries[0].meaning, Is.EqualTo("meaning-merged-entry"));
			mergeCopy.entries[0].meaning = "changed returned copy";
			Assert.That(Invoke<PersonalVocabulary>(preview, "CopyFor", PersonalVocabularyImportMode.Merge)
				.entries[0].meaning, Is.EqualTo("meaning-merged-entry"));

			var replaceCopy = Invoke<PersonalVocabulary>(preview, "CopyFor", PersonalVocabularyImportMode.Replace);
			Assert.That(replaceCopy.entries[0].id, Is.EqualTo("replacement-entry"));
			Assert.That(replaceCopy.entries[0].meaning, Is.EqualTo("meaning-replacement-entry"));
		}

		[Test]
		public void CopyForSupportsEmptyModeSnapshot()
		{
			var preview = CreatePreview(new object(), CreateVocabulary("current-entry"), new PersonalVocabulary(),
				CreateVocabulary("replacement-entry"));

			Assert.That(Invoke<PersonalVocabulary>(preview, "CopyFor", PersonalVocabularyImportMode.Merge).entries,
				Is.Empty);
		}

		[Test]
		public void MarkAppliedChangesStateAndRemainsApplied()
		{
			var preview = CreatePreview(new object(), CreateVocabulary("current-entry"), CreateVocabulary("merged-entry"),
				CreateVocabulary("replacement-entry"));

			Assert.That(GetWasApplied(preview), Is.False);
			Invoke(preview, "MarkApplied");
			Assert.That(GetWasApplied(preview), Is.True);
			Invoke(preview, "MarkApplied");
			Assert.That(GetWasApplied(preview), Is.True);
		}

		private static PersonalVocabularyImportPreview CreatePreview(
			object owner,
			PersonalVocabulary current,
			PersonalVocabulary merged,
			PersonalVocabulary replacement
		)
		{
			var constructor = typeof(PersonalVocabularyImportPreview).GetConstructor(
				NonPublicInstance,
				null,
				new[]
				{
					typeof(object), typeof(PersonalVocabulary), typeof(PersonalVocabulary), typeof(PersonalVocabulary),
					typeof(int), typeof(int), typeof(int), typeof(int), typeof(int)
				},
				null
			);
			Assert.That(constructor, Is.Not.Null);
			return (PersonalVocabularyImportPreview)constructor.Invoke(new object[]
			{
				owner, current, merged, replacement, 0, 0, 0, 0, 0
			});
		}

		private static T Invoke<T>(object instance, string methodName, params object[] arguments)
		{
			var method = instance.GetType().GetMethod(methodName, NonPublicInstance);
			Assert.That(method, Is.Not.Null, methodName);
			return (T)method.Invoke(instance, arguments);
		}

		private static void Invoke(object instance, string methodName)
		{
			var method = instance.GetType().GetMethod(methodName, NonPublicInstance);
			Assert.That(method, Is.Not.Null, methodName);
			method.Invoke(instance, null);
		}

		private static bool GetWasApplied(PersonalVocabularyImportPreview preview)
		{
			var property = typeof(PersonalVocabularyImportPreview).GetProperty("WasApplied", NonPublicInstance);
			Assert.That(property, Is.Not.Null);
			return (bool)property.GetValue(preview);
		}

		private static PersonalVocabulary CreateVocabulary(string id) => new()
		{
			entries = { CreateEntry(id) }
		};

		private static PersonalEntry CreateEntry(string id) => new()
		{
			id = id,
			term = "term-" + id,
			meaning = "meaning-" + id
		};

		private static BindingFlags NonPublicInstance => BindingFlags.Instance | BindingFlags.NonPublic;
	}
}