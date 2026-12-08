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
		public void EachA2UnitHasTwoPlayableListeningResources()
		{
			var resource = Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource);
			var curriculum = JsonUtility.FromJson<Curriculum>(resource.text);
			curriculum.Validate();
			var a2 = curriculum.units.Where(unit => unit.level == "A2").ToArray();
			Assert.That(a2.Length, Is.EqualTo(28));
			foreach (var unit in a2)
			{
				var recordings = unit.exercises.Where(card => card.HasRecording).ToArray();
				Assert.That(recordings.Length, Is.EqualTo(2), unit.id);
				foreach (var card in recordings)
				{
					var cue = Resources.Load<ScriptableObject>("Listening/A2/" + card.id);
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
