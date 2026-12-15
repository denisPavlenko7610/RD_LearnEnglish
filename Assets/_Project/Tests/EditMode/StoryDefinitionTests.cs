using System;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class StoryDefinitionTests
	{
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
			Assert.That(story.episodes.All(episode => string.IsNullOrEmpty(episode.audioId)), Is.True);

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
			Assert.That(story.episodes.All(episode => string.IsNullOrEmpty(episode.audioId)), Is.True);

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
		public void DraftStoryIsValidatedButHiddenFromTheReader()
		{
			var draft = StoryFixture();
			draft.status = UnitStatus.Draft;
			var validated = StoryFixture();
			validated.id = "story.sample.delivery.validated";
			var reviewed = StoryFixture();
			reviewed.id = "story.sample.delivery.reviewed";
			reviewed.status = UnitStatus.Reviewed;
			var catalog = new StoryContentCatalog { stories = new[] { draft, validated, reviewed } };
			catalog.Validate();

			Assert.That(catalog.AvailableStories, Has.Length.EqualTo(1));
			Assert.That(catalog.AvailableStories[0].id, Is.EqualTo(reviewed.id));
			Assert.That(catalog.FindStory(draft.id), Is.Null);
			Assert.That(catalog.FindStory(validated.id), Is.Null);
			Assert.That(catalog.FindStory(reviewed.id).id, Is.EqualTo(reviewed.id));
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
		public void OptionalStoryAudioRequiresAnExactVerifiedManifestRecord()
		{
			var story = StoryFixture();
			story.episodes[0].audioId = "story.audio";
			Assert.Throws<ArgumentException>(() => story.Validate());
			Assert.DoesNotThrow(() => story.Validate(AudioIndex("Commercial use granted")));
			Assert.Throws<ArgumentException>(() => story.Validate(AudioIndex("unverified")));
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

		private static AudioManifestIndex AudioIndex(string license) => AudioManifestIndex.Build(new AudioManifest
		{
			schemaVersion = AudioManifest.CurrentSchemaVersion,
			records = new[]
			{
				new AudioManifestRecord
				{
					audioId = "story.audio",
					clipPath = "Assets/Audio/story.wav",
					cueResourcePath = "Audio/story",
					transcriptExerciseId = "story.sample.delivery.episode.1",
					voiceExerciseId = "story.sample.delivery.episode.1",
					source = "verified-source",
					license = license
				}
			}
		});
	}
}