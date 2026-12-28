using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using RD.Save;
using UnityEngine;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class LegacyProfileCompatibilityTests : LearningTestBase
	{
		protected override bool SharesCurriculum => true;

		[UnityTest]
		public IEnumerator RemovedExerciseProgressLoadsAndRemainsUnchanged()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(directory);
			var curriculum = TestCurriculum.Create();
			var progress = new ExerciseProgress
			{
				id = "exercise.removed",
				successes = 2,
				recalls = 1,
				delayedRecalls = 1,
				stage = 2,
				failed = true,
				dueTicks = 638692416000000000,
				repairTicks = 638693280000000000,
				lastAttempt = 3
			};
			File.WriteAllText(
				Path.Combine(directory, ProfileRepository.Slot + ".json"),
				JsonUtility.ToJson(new ProfileDocument
				{
					version = Profile.CurrentVersion,
					attempts = 3,
					lastUnit = curriculum.units[0].id,
					items = new List<ExerciseProgress> { progress },
					recentReviews = new List<bool>()
				})
			);

			var repository = new ProfileRepository(new SaveStore(directory), curriculum);
			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			var restored = load.GetResult();
			Assert.That(restored.items, Has.Count.EqualTo(1));
			Assert.That(restored.items[0].id, Is.EqualTo(progress.id));
			Assert.That(restored.items[0].successes, Is.EqualTo(progress.successes));
			Assert.That(restored.items[0].recalls, Is.EqualTo(progress.recalls));
			Assert.That(restored.items[0].delayedRecalls, Is.EqualTo(progress.delayedRecalls));
			Assert.That(restored.items[0].stage, Is.EqualTo(progress.stage));
			Assert.That(restored.items[0].failed, Is.EqualTo(progress.failed));
			Assert.That(restored.items[0].dueTicks, Is.EqualTo(progress.dueTicks));
			Assert.That(restored.items[0].repairTicks, Is.EqualTo(progress.repairTicks));
			Assert.That(restored.items[0].lastAttempt, Is.EqualTo(progress.lastAttempt));

			var save = repository.SaveAsync(restored).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;
			save.GetResult();

			var reload = repository.LoadAsync().GetAwaiter();
			while (!reload.IsCompleted)
				yield return null;

			var reloadedProgress = reload.GetResult().items[0];
			Assert.That(reloadedProgress.id, Is.EqualTo(progress.id));
			Assert.That(reloadedProgress.successes, Is.EqualTo(progress.successes));
			Assert.That(reloadedProgress.recalls, Is.EqualTo(progress.recalls));
			Assert.That(reloadedProgress.delayedRecalls, Is.EqualTo(progress.delayedRecalls));
			Assert.That(reloadedProgress.stage, Is.EqualTo(progress.stage));
			Assert.That(reloadedProgress.failed, Is.EqualTo(progress.failed));
			Assert.That(reloadedProgress.dueTicks, Is.EqualTo(progress.dueTicks));
			Assert.That(reloadedProgress.repairTicks, Is.EqualTo(progress.repairTicks));
			Assert.That(reloadedProgress.lastAttempt, Is.EqualTo(progress.lastAttempt));
		}

		[UnityTest]
		public IEnumerator RemovedLastUnitIsPreservedForExplicitAliasResolution()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(directory);
			File.WriteAllText(
				Path.Combine(directory, ProfileRepository.Slot + ".json"),
				JsonUtility.ToJson(new ProfileDocument
				{
					version = Profile.CurrentVersion,
					lastUnit = "unit.removed",
					items = new List<ExerciseProgress>(),
					recentReviews = new List<bool>()
				})
			);

			var curriculum = TestCurriculum.Create();
			var repository = new ProfileRepository(new SaveStore(directory), curriculum);
			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			var profile = load.GetResult();
			Assert.That(profile.lastUnit, Is.EqualTo("unit.removed"));

			string currentUnitId = curriculum.units[0].id;
			var plan = SessionPlanner.Build(
				new SessionRequest
				{
					source = SessionPlanner.TodaySource,
					budget = 5,
					seed = 1,
					resumeUnitId = currentUnitId,
					maxRepairs = 0
				},
				curriculum,
				profile,
				TestClock.UtcNow
			);
			Assert.That(plan.resumeUnitId, Is.EqualTo(currentUnitId));
		}

		[UnityTest]
		public IEnumerator VersionOneProfileWithoutRepairTicksStillLoads()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(directory);
			string path = Path.Combine(directory, ProfileRepository.Slot + ".json");
			var profile = LearningPolicy.Record(new Profile(), First.id, Card, true, false, _now);
			string currentJson = JsonUtility.ToJson(profile);
			Assert.That(currentJson, Does.Contain("\"repairTicks\":0"));
			string legacyJson = currentJson.Replace("\"repairTicks\":0,", string.Empty);
			Assert.That(legacyJson, Does.Not.Contain("repairTicks"));
			File.WriteAllText(path, legacyJson);
			var repository = new ProfileRepository(new SaveStore(directory), _curriculum);
			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			var loaded = load.GetResult();
			Assert.That(loaded.version, Is.EqualTo(Profile.CurrentVersion));
			Assert.That(loaded.items.Single(x => x.id == Card.id).repairTicks, Is.Zero);
		}
	}
}