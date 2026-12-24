using System;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class PersonalVocabularyCurriculumBuilderTests
	{
		private static PersonalEntry CreateEntry(string id, string term, string meaning) => new()
		{
			id = id,
			term = term,
			meaning = meaning,
			createdUtc = "2026-11-18T12:00:00.0000000Z"
		};

		[Test]
		public void ContentVersionRejectsNullEntries()
		{
			var exception = Assert.Throws<ArgumentNullException>(() => PersonalVocabularyCurriculumBuilder.ContentVersion(null));

			Assert.That(exception.ParamName, Is.EqualTo("entries"));
		}

		[Test]
		public void ContentVersionRejectsNullEntry()
		{
			var exception = Assert.Throws<ArgumentException>(() => PersonalVocabularyCurriculumBuilder.ContentVersion(new PersonalEntry[] { null }));

			Assert.That(exception.ParamName, Is.EqualTo("entries"));
			Assert.That(exception.Message, Does.StartWith("Personal vocabulary contains a null entry."));
		}

		[Test]
		public void ContentVersionIsStableAcrossEntryOrderAndChangesWithContent()
		{
			var coffee = CreateEntry("coffee", "coffee", "a drink");
			coffee.example = "I drink coffee every morning.";
			var tea = CreateEntry("tea", "tea", "a hot drink");
			var entries = new[] { coffee, tea };
			var reorderedEntries = new[] { tea, coffee };

			var version = PersonalVocabularyCurriculumBuilder.ContentVersion(entries);

			Assert.That(version, Does.StartWith("personal-vocabulary-v1-"));
			Assert.That(PersonalVocabularyCurriculumBuilder.ContentVersion(reorderedEntries), Is.EqualTo(version));

			var changedCoffee = coffee.Copy();
			changedCoffee.example = "Coffee is served after lunch.";
			Assert.That(PersonalVocabularyCurriculumBuilder.ContentVersion(new[] { changedCoffee, tea }), Is.Not.EqualTo(version));
			Assert.That(PersonalVocabularyCurriculumBuilder.ContentVersion(Array.Empty<PersonalEntry>()), Is.Empty);
		}

		[Test]
		public void UnitIdProducesStableTokenForEntryId()
		{
			var unitId = PersonalVocabularyCurriculumBuilder.UnitId("coffee");

			Assert.That(unitId, Does.Match("^personal-vocabulary\\.[0-9a-f]{16}$"));
			Assert.That(PersonalVocabularyCurriculumBuilder.UnitId("coffee"), Is.EqualTo(unitId));
			Assert.That(PersonalVocabularyCurriculumBuilder.UnitId("tea"), Is.Not.EqualTo(unitId));
		}

		[TestCase(null)]
		[TestCase("")]
		[TestCase(" ")]
		public void UnitIdRejectsMissingEntryId(string entryId)
		{
			var exception = Assert.Throws<ArgumentException>(() => PersonalVocabularyCurriculumBuilder.UnitId(entryId));

			Assert.That(exception.ParamName, Is.EqualTo("value"));
			Assert.That(exception.Message, Does.StartWith("Personal entry ID is required."));
		}

		[Test]
		public void ExerciseIdUsesStableTokenAndDirectionSuffixes()
		{
			var meaningToTermId = PersonalVocabularyCurriculumBuilder.ExerciseId("coffee", true);
			var termToMeaningId = PersonalVocabularyCurriculumBuilder.ExerciseId("coffee", false);

			Assert.That(meaningToTermId, Is.EqualTo(PersonalVocabularyCurriculumBuilder.UnitId("coffee") + ".meaning-to-term"));
			Assert.That(termToMeaningId, Is.EqualTo(PersonalVocabularyCurriculumBuilder.UnitId("coffee") + ".term-to-meaning"));
			Assert.That(meaningToTermId, Is.Not.EqualTo(termToMeaningId));
		}

		[TestCase(null)]
		[TestCase("")]
		[TestCase(" ")]
		public void ExerciseIdRejectsMissingEntryId(string entryId)
		{
			var exception = Assert.Throws<ArgumentException>(() => PersonalVocabularyCurriculumBuilder.ExerciseId(entryId, true));

			Assert.That(exception.ParamName, Is.EqualTo("value"));
			Assert.That(exception.Message, Does.StartWith("Personal entry ID is required."));
		}
	}
}