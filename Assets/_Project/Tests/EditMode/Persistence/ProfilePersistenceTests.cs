using System;
using System.Collections;
using System.IO;
using LearnEnglish.Core;
using NUnit.Framework;
using RD.Save;
using UnityEngine;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class ProfilePersistenceTests : LearningTestBase
	{
		protected override bool SharesCurriculum => true;

		[UnityTest]
		public IEnumerator ProgressRoundTripsAndOptionsBecomeRecallAfterRestart()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			var repository = new ProfileRepository(new SaveStore(directory), _curriculum);
			var profile = LearningPolicy.Record(new Profile(), First.id, Card, true, false, _now, false);
			profile.courseStartLevel = First.level;
			profile.courseUnit = First.id;
			var save = repository.SaveAsync(profile).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			var loaded = load.GetResult();
			Assert.That(loaded.items[0].dueTicks, Is.EqualTo(profile.items[0].dueTicks));
			Assert.That(loaded.courseStartLevel, Is.EqualTo(First.level));
			Assert.That(loaded.courseUnit, Is.EqualTo(First.id));
			var session = new LessonSession(_curriculum, repository, loaded);
			session.Start(First, _now.AddDays(1));
			Assert.That(session.Current.id, Is.EqualTo(Card.id));
			Assert.That(session.UsesChoices, Is.False);
		}

		[UnityTest]
		public IEnumerator DamagedSaveIsPreserved()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(directory);
			string path = Path.Combine(directory, ProfileRepository.Slot + ".json");
			const string damaged = "{ definitely not valid JSON";
			File.WriteAllText(path, damaged);
			var repository = new ProfileRepository(new SaveStore(directory), _curriculum);
			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			Assert.Throws<InvalidSaveDataException>(() => load.GetResult());
			Assert.That(File.ReadAllText(path), Is.EqualTo(damaged));
		}

		[UnityTest]
		public IEnumerator MissingSchemaCannotBecomeAnEmptyProfile()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(directory);
			string path = Path.Combine(directory, ProfileRepository.Slot + ".json");
			File.WriteAllText(path, "{}");
			var repository = new ProfileRepository(new SaveStore(directory), _curriculum);
			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			Assert.Throws<InvalidSaveDataException>(() => load.GetResult());
			Assert.That(File.ReadAllText(path), Is.EqualTo("{}"));
		}
	}
}