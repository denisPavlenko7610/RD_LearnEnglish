using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class BundledListeningTests
	{
		[Test]
		public void ExplicitAudioIdUsesBundledPlaybackAndLegacyExercisesKeepTheirId()
		{
			var exercise = new Exercise { id = "exercise.new", audioId = "a2.progress-update.18", speechText = "A transcript." };

			Assert.That(exercise.HasBundledAudio, Is.True);
			Assert.That(exercise.AudioPlaybackId, Is.EqualTo("a2.progress-update.18"));

			exercise.audioId = string.Empty;
			Assert.That(exercise.AudioPlaybackId, Is.EqualTo(exercise.id));
		}

		[Test]
		public void DailyStandupListeningUsesTheExistingOfflineClipAndExactTranscript()
		{
			var curriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var audioManifest = JsonUtility.FromJson<AudioManifest>(
				Resources.Load<TextAsset>(EnglishBootstrap.AudioManifestResource).text
			);
			var exercise = curriculum.units.Single(unit => unit.id == "b1.daily-standup")
				.exercises.Single(card => card.id == "b1.daily-standup.listening");
			var record = AudioManifestIndex.Build(audioManifest).FindByAudioId(exercise.AudioPlaybackId);

			Assert.That(exercise.HasBundledAudio, Is.True);
			Assert.That(record, Is.Not.Null);
			Assert.That(record.transcriptExerciseId, Is.EqualTo("a2.progress-update.18"));
			Assert.That(exercise.speechText, Is.EqualTo(
				curriculum.units.SelectMany(unit => unit.exercises)
					.Single(card => card.id == record.transcriptExerciseId).speechText
			));
			Assert.That(record.source, Is.EqualTo("unverified"));
			Assert.That(record.license, Is.EqualTo("unverified"));
		}

		[Test]
		public void A2UnitsHaveExpectedListeningResourceCoverage()
		{
			var resource = Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource);
			var curriculum = JsonUtility.FromJson<Curriculum>(resource.text);
			curriculum.Validate();
			var audioManifest = JsonUtility.FromJson<AudioManifest>(
				Resources.Load<TextAsset>(EnglishBootstrap.AudioManifestResource).text
			);
			var audioIndex = AudioManifestIndex.Build(audioManifest);
			var a2 = curriculum.units.Where(unit => unit.level == "A2").ToArray();
			Assert.That(a2.Length, Is.EqualTo(36));
			string[] unitsWithoutRecordings =
			{
				"a2.ask-to-repeat",
				"a2.agree-on-time",
				"a2.reschedule-meeting",
				"a2.tell-what-happened",
				"a2.explain-problem",
				"a2.shop-for-items",
				"a2.ask-directions",
				"a2.phone-calls"
			};
			Assert.That(a2.Count(unit => !unitsWithoutRecordings.Contains(unit.id)), Is.EqualTo(28));
			foreach (var unit in a2)
			{
				var recordings = unit.exercises.Where(card => card.HasRecording).ToArray();
				if (unitsWithoutRecordings.Contains(unit.id))
				{
					Assert.That(recordings, Is.Empty, unit.id);
					continue;
				}

				Assert.That(recordings.Length, Is.EqualTo(2), unit.id);
				foreach (var card in recordings)
				{
					var record = audioIndex.FindByLegacyExerciseId(card.id);
					Assert.That(record, Is.Not.Null, card.id);
					Assert.That(record.transcriptExerciseId, Is.EqualTo(card.id), card.id);
					Assert.That(record.voiceExerciseId, Is.EqualTo(card.id), card.id);
					var cue = Resources.Load<ScriptableObject>(record.cueResourcePath);
					Assert.That(cue, Is.Not.Null, card.id);
					using var serializedCue = new SerializedObject(cue);
					var clips = serializedCue.FindProperty("_clips");
					Assert.That(clips.arraySize, Is.EqualTo(1), card.id);
					var clip = clips.GetArrayElementAtIndex(0).FindPropertyRelative("_clip").objectReferenceValue as AudioClip;
					Assert.That(clip, Is.Not.Null, card.id);
					Assert.That(clip.length, Is.InRange(15f, 60f), card.id);
					Assert.That(clip.channels, Is.EqualTo(1), card.id);
				}
			}
		}
	}
}
