using System;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	[Serializable]
	public sealed class PersonalEntryTestDocument
	{
		public PersonalEntry[] entries;
	}

	public sealed class PersonalEntryTests
	{
		[Test]
		public void SameTermCanKeepDistinctMeaningsAndRoundTripAsSeparateEntries()
		{
			var document = new PersonalEntryTestDocument
			{
				entries = new[]
				{
					CreateEntry("personal-entry-1", "issue", "a problem that needs attention", "sense:issue.problem"),
					CreateEntry("personal-entry-2", "issue", "a subject being discussed", "sense:issue.topic")
				}
			};
			document.entries[1].favorite = true;
			var catalog = CreateSkillCatalog();

			foreach (var entry in document.entries)
				entry.Validate(catalog);

			var restored = JsonUtility.FromJson<PersonalEntryTestDocument>(JsonUtility.ToJson(document));

			Assert.That(restored.entries, Has.Length.EqualTo(2));
			Assert.That(restored.entries[0].id, Is.Not.EqualTo(restored.entries[1].id));
			Assert.That(restored.entries[0].term, Is.EqualTo(restored.entries[1].term));
			Assert.That(restored.entries[0].meaning, Is.Not.EqualTo(restored.entries[1].meaning));
			Assert.That(restored.entries[0].skillId, Is.EqualTo("sense:issue.problem"));
			Assert.That(restored.entries[1].skillId, Is.EqualTo("sense:issue.topic"));
			Assert.That(restored.entries[0].example, Is.EqualTo("I have an example."));
			Assert.That(restored.entries[0].sourceNote, Is.EqualTo("Added by the learner."));
			Assert.That(restored.entries[0].createdUtc, Is.EqualTo("2026-12-11T09:00:00.0000000Z"));
			Assert.That(restored.entries[1].favorite, Is.True);
		}

		[Test]
		public void PersonalEntryValidatesRequiredFieldsOptionalTextAndUtcTimestamp()
		{
			var entry = CreateEntry("personal-entry", "coffee", "a drink", null);
			Assert.DoesNotThrow(() => entry.Validate());

			entry.term = " ";
			Assert.Throws<ArgumentException>(() => entry.Validate());

			entry = CreateEntry("personal-entry", "coffee", "a drink", null);
			entry.example = " example ";
			Assert.Throws<ArgumentException>(() => entry.Validate());

			entry = CreateEntry("personal-entry", "coffee", "a drink", null);
			entry.createdUtc = "2026-12-11T09:00:00+00:00";
			Assert.Throws<ArgumentException>(() => entry.Validate());
		}

		[Test]
		public void OptionalSkillMappingMustResolveByExactCatalogId()
		{
			var entry = CreateEntry("personal-entry", "issue", "a problem", "sense:issue.problem");

			Assert.DoesNotThrow(() => entry.Validate(CreateSkillCatalog()));
			entry.skillId = "SENSE:issue.problem";
			Assert.Throws<ArgumentException>(() => entry.Validate(CreateSkillCatalog()));
		}

		[Test]
		public void CopyIsDetachedFromTheOriginalEntry()
		{
			var entry = CreateEntry("personal-entry", "coffee", "a drink", null);
			var copy = entry.Copy();

			copy.meaning = "a different meaning";
			copy.favorite = true;

			Assert.That(entry.meaning, Is.EqualTo("a drink"));
			Assert.That(entry.favorite, Is.False);
			Assert.That(copy.favorite, Is.True);
		}

		private static PersonalEntry CreateEntry(string id, string term, string meaning, string skillId) => new()
		{
			id = id,
			term = term,
			meaning = meaning,
			example = "I have an example.",
			sourceNote = "Added by the learner.",
			skillId = skillId,
			createdUtc = "2026-12-11T09:00:00.0000000Z"
		};

		private static SkillCatalog CreateSkillCatalog() => new()
		{
			skills = new[]
			{
				new SkillItem
				{
					id = "sense:issue.problem",
					kind = SkillKind.Sense,
					level = "A2",
					theme = "work",
					title = "issue: problem",
					meaning = "a problem that needs attention"
				},
				new SkillItem
				{
					id = "sense:issue.topic",
					kind = SkillKind.Sense,
					level = "A2",
					theme = "work",
					title = "issue: topic",
					meaning = "a subject being discussed"
				}
			}
		};
	}
}