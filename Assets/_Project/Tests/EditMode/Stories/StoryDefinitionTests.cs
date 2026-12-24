using System;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class StoryDefinitionTests
	{
		[TestCase("a", true)]
		[TestCase("9", true)]
		[TestCase("story.s01.missing-parcel", true)]
		[TestCase("story_2-beta.part", true)]
		[TestCase(null, false)]
		[TestCase("", false)]
		[TestCase(".story", false)]
		[TestCase("_story", false)]
		[TestCase("-story", false)]
		[TestCase("story.", false)]
		[TestCase("story_", false)]
		[TestCase("story-", false)]
		[TestCase("Story", false)]
		[TestCase("story id", false)]
		[TestCase("story/id", false)]
		[TestCase("caf\u00e9", false)]
		public void IsStableIdAcceptsOnlyLowercaseIdsWithAlphanumericBoundaries(string value, bool expected)
		{
			Assert.That(StoryDefinition.IsStableId(value), Is.EqualTo(expected));
		}

		[Test]
		public void EmptyCatalogIsValidBeforeTheFirstStoryIsAuthored()
		{
			Assert.DoesNotThrow(() => new StoryContentCatalog().Validate());
		}

		[Test]
		public void BuiltInMissingParcelStoryMeetsTheAuthoredReaderContract()
		{
			var resource = Resources.Load<TextAsset>("StoryContent");
			Assert.That(resource, Is.Not.Null);

			var catalog = JsonUtility.FromJson<StoryContentCatalog>(resource.text);
			catalog.Validate();

			var story = catalog.FindStory("story.s01.missing-parcel");
			Assert.That(story, Is.Not.Null);
			Assert.That(story.status, Is.EqualTo(UnitStatus.Reviewed));
			Assert.That(story.level, Is.EqualTo("B1"));
			Assert.That(story.episodes, Has.Length.EqualTo(5));
			Assert.That(story.episodes.Any(episode => episode.choices.Length > 0), Is.True);

			int wordCount = story.episodes.Sum(episode =>
				episode.text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries).Length);
			Assert.That(wordCount, Is.InRange(100, 200));
		}

		[Test]
		public void BuiltInSharedFolderStoryMeetsTheAuthoredReaderContract()
		{
			var resource = Resources.Load<TextAsset>("StoryContent");
			Assert.That(resource, Is.Not.Null);

			var catalog = JsonUtility.FromJson<StoryContentCatalog>(resource.text);
			catalog.Validate();

			var story = catalog.FindStory("story.s02.shared-folder-file");
			Assert.That(story, Is.Not.Null);
			Assert.That(story.status, Is.EqualTo(UnitStatus.Reviewed));
			Assert.That(story.level, Is.EqualTo("B1"));
			Assert.That(story.episodes, Has.Length.EqualTo(5));
			Assert.That(story.episodes.Any(episode => episode.choices.Length > 0), Is.True);

			string storyText = string.Join(" ", story.episodes.Select(episode => episode.text));
			var firstStory = catalog.FindStory("story.s01.missing-parcel");
			Assert.That(firstStory, Is.Not.Null);
			string firstStoryText = string.Join(" ", firstStory.episodes.Select(episode => episode.text));
			Assert.That(storyText, Does.Contain("Maya"));
			Assert.That(storyText, Does.Contain("Sam"));
			Assert.That(firstStoryText, Does.Contain("Sam"));

			int wordCount = story.episodes.Sum(episode =>
				episode.text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries).Length);
			Assert.That(wordCount, Is.InRange(100, 200));
		}

		[Test]
		public void DraftStoryIsHiddenButValidatedStoryIsAvailableWithoutEditorialReview()
		{
			var draft = StoryFixture();
			draft.status = UnitStatus.Draft;
			var validated = StoryFixture();
			validated.id = "story.sample.delivery.validated";
			var catalog = new StoryContentCatalog { stories = new[] { draft, validated } };
			catalog.Validate();

			Assert.That(catalog.AvailableStories, Has.Length.EqualTo(1));
			Assert.That(catalog.AvailableStories[0].id, Is.EqualTo(validated.id));
			Assert.That(catalog.FindStory(draft.id), Is.Null);
			Assert.That(catalog.FindStory(validated.id).id, Is.EqualTo(validated.id));
		}

		[Test]
		public void StoryCopiesEpisodesGlossesAndUnscoredChoices()
		{
			var story = StoryFixture();
			var copy = story.Copy();

			copy.episodes[0].text = "Changed text.";
			copy.episodes[0].glosses[0].meaning = "changed";
			copy.episodes[0].choices[0].text = "Changed choice.";

			Assert.That(story.episodes[0].text, Is.EqualTo("Maya checks the delivery details."));
			Assert.That(story.episodes[0].glosses[0].meaning, Is.EqualTo("сведения"));
			Assert.That(story.episodes[0].choices[0].text, Is.EqualTo("Contact the delivery service."));
		}

		[Test]
		public void StoryRequiresFourToSixEpisodesAndUniqueStableIds()
		{
			var tooShort = StoryFixture();
			tooShort.episodes = new[] { tooShort.episodes[0], tooShort.episodes[1], tooShort.episodes[2] };
			Assert.Throws<ArgumentException>(() => tooShort.Validate());

			var duplicate = StoryFixture();
			duplicate.episodes[1].id = duplicate.episodes[0].id;
			Assert.Throws<ArgumentException>(() => duplicate.Validate());
		}


		[Test]
		public void ChoicesAndGlossesRequireUniqueIdsAndTerms()
		{
			var duplicateChoice = StoryFixture();
			duplicateChoice.episodes[0].choices[1].id = duplicateChoice.episodes[0].choices[0].id;
			Assert.Throws<ArgumentException>(() => duplicateChoice.Validate());

			var duplicateGloss = StoryFixture();
			duplicateGloss.episodes[0].glosses[0].term = duplicateGloss.episodes[0].glosses[1].term;
			Assert.Throws<ArgumentException>(() => duplicateGloss.Validate());
		}

		private static StoryDefinition StoryFixture() => new()
		{
			contentVersion = StoryDefinition.CurrentContentVersion,
			id = "story.sample.delivery",
			title = "A delivery update",
			level = "B1",
			status = UnitStatus.Validated,
			episodes = new[]
			{
				new StoryEpisodeDefinition
				{
					id = "story.sample.delivery.episode.1",
					text = "Maya checks the delivery details.",
					glosses = new[]
					{
						new StoryGlossDefinition { term = "details", meaning = "сведения" },
						new StoryGlossDefinition { term = "delivery", meaning = "доставка" }
					},
					choices = new[]
					{
						new StoryChoiceDefinition { id = "choice.contact-service", text = "Contact the delivery service." },
						new StoryChoiceDefinition { id = "choice.check-address", text = "Check the address first." }
					}
				},
				Episode("story.sample.delivery.episode.2"),
				Episode("story.sample.delivery.episode.3"),
				Episode("story.sample.delivery.episode.4")
			}
		};

		private static StoryEpisodeDefinition Episode(string id) => new()
		{
			id = id,
			text = "The delivery service confirms the next step."
		};

	}
}