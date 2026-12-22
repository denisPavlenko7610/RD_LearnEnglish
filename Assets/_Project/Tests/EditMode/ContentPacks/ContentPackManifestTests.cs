using System;
using System.Reflection;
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
				manifest.skillMappingResource,
				manifest.vocabularyResource
			};
			foreach (string resourceName in resourceNames)
				Assert.That(Resources.Load<TextAsset>(resourceName), Is.Not.Null, resourceName);
			foreach (string resourceName in manifest.variantResources)
				Assert.That(Resources.Load<TextAsset>(resourceName), Is.Not.Null, resourceName);
			Assert.That(Resources.Load<TextAsset>(EnglishBootstrap.StringsResource), Is.Not.Null);
		}

		[Test]
		public void BuiltInLocalizationResourceHasValidEntries()
		{
			var resource = Resources.Load<TextAsset>(EnglishBootstrap.StringsResource);
			var table = JsonUtility.FromJson<LocalizedTable>(resource.text);

			Assert.DoesNotThrow(() => new JsonLocalizationProvider(table));
			Assert.That(Array.Find(table.entries, entry => entry.key == "bootLoading"), Is.Not.Null);
			Assert.That(Array.Find(table.entries, entry => entry.key == "bootRetry"), Is.Not.Null);
			Assert.That(Array.Find(table.entries, entry => entry.key == "bootError"), Is.Not.Null);
		}

		[Test]
		public void LocalizationProviderRejectsNullEntries()
		{
			var exception = Assert.Throws<ArgumentException>(() => new JsonLocalizationProvider(new LocalizedTable
			{
				entries = new LocalizedEntry[] { null }
			}));

			StringAssert.Contains("Invalid localization table", exception.Message);
		}

		[Test]
		public void MissingRequiredResourceNamesPackAndResource()
		{
			var method = typeof(EnglishBootstrap).GetMethod("LoadRequiredResource", BindingFlags.NonPublic | BindingFlags.Static)
				.MakeGenericMethod(typeof(LocalizedTable));
			var exception = Assert.Throws<TargetInvocationException>(() => method.Invoke(null, new object[]
			{
				"missing-resource-for-test",
				"test.pack"
			}));

			Assert.That(exception.InnerException, Is.TypeOf<InvalidOperationException>());
			StringAssert.Contains("test.pack", exception.InnerException.Message);
			StringAssert.Contains("missing-resource-for-test", exception.InnerException.Message);
		}

		[Test]
		public void BootErrorFallbackDoesNotExposeExceptionDetails()
		{
			var method = typeof(EnglishBootstrap).GetMethod("FormatBootError", BindingFlags.NonPublic | BindingFlags.Static);
			Assert.That(method, Is.Not.Null);

			string message = (string)method.Invoke(null, new object[]
			{
				"bootError",
				"Authored boot fallback"
			});

			Assert.That(message, Is.EqualTo("Authored boot fallback"));

			string localizedMessage = (string)method.Invoke(null, new object[]
			{
				"Localized boot error",
				"Authored boot fallback"
			});

			Assert.That(localizedMessage, Is.EqualTo("Localized boot error"));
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
				skillMappingResource = "LegacyProfileMappingManifest",
			vocabularyResource = "VocabularyReference"
		};
	}
}