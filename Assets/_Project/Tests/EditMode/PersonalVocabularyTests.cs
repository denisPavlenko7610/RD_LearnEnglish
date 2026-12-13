using System;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	[Serializable]
	public sealed class PersonalVocabularyTestDocument
	{
		public PersonalVocabulary vocabulary;
	}

	public sealed class PersonalVocabularyTests
	{
		[Test]
		public void DifferentSensesRoundTripAndRemainDetached()
		{
			var vocabulary = new PersonalVocabulary
			{
				entries =
				{
					CreateEntry("entry-1", "issue", "a problem"),
					CreateEntry("entry-2", "issue", "a subject being discussed")
				}
			};
			vocabulary.Validate();

			var restored = JsonUtility.FromJson<PersonalVocabularyTestDocument>(
				JsonUtility.ToJson(new PersonalVocabularyTestDocument { vocabulary = vocabulary })
			).vocabulary;
			var copy = restored.Copy();
			copy.entries[0].meaning = "changed";

			Assert.That(restored.version, Is.EqualTo(PersonalVocabulary.CurrentVersion));
			Assert.That(restored.entries, Has.Count.EqualTo(2));
			Assert.That(restored.entries[0].term, Is.EqualTo(restored.entries[1].term));
			Assert.That(restored.entries[0].meaning, Is.Not.EqualTo(restored.entries[1].meaning));
			Assert.That(restored.entries[0].meaning, Is.EqualTo("a problem"));
		}

		[Test]
		public void UnsupportedVersionAndDuplicateEntryIdsAreRejected()
		{
			var vocabulary = new PersonalVocabulary { version = PersonalVocabulary.CurrentVersion + 1 };
			Assert.Throws<ArgumentException>(() => vocabulary.Validate());

			vocabulary = new PersonalVocabulary
			{
				entries =
				{
					CreateEntry("same-id", "issue", "a problem"),
					CreateEntry("same-id", "issue", "a discussion topic")
				}
			};
			Assert.Throws<ArgumentException>(() => vocabulary.Validate());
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