using System;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class AudioManifestTests
	{
		[Test]
		public void ResourceManifestIndexesAudioAndLegacyExerciseIds()
		{
			var resource = Resources.Load<TextAsset>("AudioManifest");
			Assert.That(resource, Is.Not.Null);
			var manifest = JsonUtility.FromJson<AudioManifest>(resource.text);
			var index = AudioManifestIndex.Build(manifest);

			var byAudioId = index.FindByAudioId("a2.past.18");
			Assert.That(byAudioId, Is.Not.Null);
			Assert.That(byAudioId.cueResourcePath, Is.EqualTo("Listening/A2/a2.past.18"));
			Assert.That(index.FindByLegacyExerciseId("a2.past.18"), Is.SameAs(byAudioId));
		}

		[Test]
		public void DuplicateAudioIdsAreRejected()
		{
			AudioManifestRecord record = CreateRecord();
			var manifest = new AudioManifest
			{
				schemaVersion = AudioManifest.CurrentSchemaVersion,
				records = new[] { record, CreateRecord() }
			};

			var exception = Assert.Throws<ArgumentException>(() => AudioManifestIndex.Build(manifest));
			StringAssert.Contains("audio.test", exception.Message);
		}

		[Test]
		public void DuplicateLegacyExerciseIdsAreRejected()
		{
			AudioManifestRecord first = CreateRecord();
			AudioManifestRecord second = CreateRecord();
			second.audioId = "audio.other";
			var manifest = new AudioManifest
			{
				schemaVersion = AudioManifest.CurrentSchemaVersion,
				records = new[] { first, second }
			};

			var exception = Assert.Throws<ArgumentException>(() => AudioManifestIndex.Build(manifest));
			StringAssert.Contains("exercise.legacy", exception.Message);
		}

		[Test]
		public void RecordRejectsUnsafeAssetPathsAndIncompleteMetadata()
		{
			AudioManifestRecord record = CreateRecord();
			record.clipPath = "Assets/../outside.ogg";
			Assert.Throws<ArgumentException>(() => record.Validate());

			record = CreateRecord();
			record.transcriptExerciseId = null;
			Assert.Throws<ArgumentException>(() => record.Validate());
		}

		private static AudioManifestRecord CreateRecord() => new()
		{
			audioId = "audio.test",
			legacyExerciseId = "exercise.legacy",
			clipPath = "Assets/_Project/Content/Audio/test.ogg",
			cueResourcePath = "Listening/test",
			transcriptExerciseId = "exercise.legacy",
			voiceExerciseId = "exercise.legacy",
			source = "unverified",
			license = "unverified"
		};
	}
}