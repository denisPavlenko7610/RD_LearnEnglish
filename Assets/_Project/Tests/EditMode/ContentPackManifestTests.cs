using System;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class ContentPackManifestTests
	{
		[Test]
		public void BuiltInManifestResolvesEveryContentCategory()
		{
			var resource = Resources.Load<TextAsset>(EnglishBootstrap.ContentPackManifestResource);
			Assert.That(resource, Is.Not.Null);

			var manifest = JsonUtility.FromJson<ContentPackManifest>(resource.text);
			Assert.That(manifest, Is.Not.Null);
			Assert.DoesNotThrow(manifest.Validate);
			Assert.That(manifest.schemaVersion, Is.EqualTo(ContentPackManifest.CurrentSchemaVersion));
			Assert.That(manifest.packId, Is.EqualTo("rd.learn-english.pilot"));
			Assert.That(manifest.packVersion, Is.GreaterThan(0));
			Assert.That(manifest.variantResources, Does.Contain(manifest.unitsResource));
			Assert.That(manifest.variantResources, Does.Contain(manifest.missionsResource));
			var resourceNames = new[]
			{
				manifest.unitsResource,
				manifest.skillsResource,
				manifest.missionsResource,
				manifest.storiesResource,
				manifest.audioResource,
				manifest.skillMappingResource,
				manifest.vocabularyResource
			};
			foreach (string resourceName in resourceNames)
				Assert.That(Resources.Load<TextAsset>(resourceName), Is.Not.Null, resourceName);
			foreach (string resourceName in manifest.variantResources)
				Assert.That(Resources.Load<TextAsset>(resourceName), Is.Not.Null, resourceName);
		}

		[Test]
		public void UnsupportedSchemaVersionNamesThePack()
		{
			var manifest = CreateManifest();
			manifest.schemaVersion++;

			var exception = Assert.Throws<ArgumentException>(manifest.Validate);
			StringAssert.Contains(manifest.packId, exception.Message);
			StringAssert.Contains("schema version", exception.Message);
		}

		[Test]
		public void UnsafeResourcePathNamesThePackAndResource()
		{
			var manifest = CreateManifest();
			manifest.unitsResource = "../Curriculum";

			var exception = Assert.Throws<ArgumentException>(manifest.Validate);
			StringAssert.Contains(manifest.packId, exception.Message);
			StringAssert.Contains("../Curriculum", exception.Message);
		}

		[Test]
		public void MissingVariantSourceIsRejected()
		{
			var manifest = CreateManifest();
			manifest.variantResources = new[] { manifest.unitsResource };

			var exception = Assert.Throws<ArgumentException>(manifest.Validate);
			StringAssert.Contains(manifest.packId, exception.Message);
			StringAssert.Contains("mission resources", exception.Message);
		}

		[Test]
		public void DraftMissionAndItsTransferAreNotAvailableForToday()
		{
			const string missionId = "mission.draft";
			const string variantId = "variant.draft-transfer";
			var content = new MissionContentCatalog
			{
				entries = new[]
				{
					new MissionContentEntry
					{
						mission = new MissionDefinition { id = missionId },
						transferVariantId = variantId,
						status = UnitStatus.Draft
					}
				},
				transferLessons = new[]
				{
					new LessonDefinition
					{
						variants = new[] { new ExerciseVariant { id = variantId } }
					}
				}
			};

			Assert.That(content.FindEntry(missionId), Is.Null);
			Assert.That(content.EligibleTransferLessons, Is.Empty);
		}

		[Test]
		public void DraftTransferDoesNotPublishItsMission()
		{
			const string missionId = "mission.published";
			const string variantId = "variant.draft-transfer";
			var content = new MissionContentCatalog
			{
				entries = new[]
				{
					new MissionContentEntry
					{
						mission = new MissionDefinition { id = missionId },
						transferVariantId = variantId,
						status = UnitStatus.Validated
					}
				},
				transferLessons = new[]
				{
					new LessonDefinition
					{
						variants = new[] { new ExerciseVariant { id = variantId, status = UnitStatus.Draft } }
					}
				}
			};

			Assert.That(content.FindEntry(missionId), Is.Null);
			Assert.That(content.EligibleTransferLessons, Is.Empty);
		}

		private static ContentPackManifest CreateManifest() => new()
		{
			schemaVersion = ContentPackManifest.CurrentSchemaVersion,
			packId = "test.pack",
			packVersion = 1,
			locale = "en",
			unitsResource = "Curriculum",
			skillsResource = "SkillCatalog",
				variantResources = new[] { "Curriculum", "MissionContent" },
				missionsResource = "MissionContent",
				storiesResource = "StoryContent",
				audioResource = "AudioManifest",
			skillMappingResource = "LegacyProfileMappingManifest",
			vocabularyResource = "VocabularyReference"
		};
	}
}