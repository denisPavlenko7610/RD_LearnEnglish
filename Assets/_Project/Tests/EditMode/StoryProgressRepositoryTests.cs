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
	public sealed class StoryProgressRepositoryTests
	{
		private string _directory;

		[SetUp]
		public void SetUp()
		{
			_directory = Path.Combine(Application.temporaryCachePath, "StoryProgressTests-" + Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(_directory);
		}

		[TearDown]
		public void TearDown()
		{
			if (Directory.Exists(_directory))
				Directory.Delete(_directory, true);
		}

		[UnityTest]
		public IEnumerator SaveAndLoadUseDetachedVersionedSnapshots()
		{
			var repository = new StoryProgressRepository(new SaveStore(_directory));
			var save = repository.SaveAsync(Document()).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;
			save.GetResult();

			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;
			var restored = load.GetResult();
			restored.stories[0].resumeEpisodeId = "story.sample.delivery.episode.4";

			var secondLoad = repository.LoadAsync().GetAwaiter();
			while (!secondLoad.IsCompleted)
				yield return null;
			Assert.That(secondLoad.GetResult().stories[0].resumeEpisodeId,
				Is.EqualTo("story.sample.delivery.episode.2"));
			Assert.That(repository.WritesBlocked, Is.False);
		}

		[UnityTest]
		public IEnumerator UnsupportedSaveIsPreservedAndBlocksOverwrite()
		{
			var repository = new StoryProgressRepository(new SaveStore(_directory));
			string path = Path.Combine(_directory, StoryProgressRepository.Slot + ".json");
			const string unsupported = "{\"version\":2,\"stories\":[]}";
			File.WriteAllText(path, unsupported);
			string before = File.ReadAllText(path);
			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			Assert.That(repository.WritesBlocked, Is.True);
			Assert.That(load.GetResult().stories, Is.Empty);
			Assert.That(File.ReadAllText(path), Is.EqualTo(before));

			var overwrite = repository.SaveAsync(new StoryProgressDocument()).GetAwaiter();
			while (!overwrite.IsCompleted)
				yield return null;
			Assert.Throws<InvalidOperationException>(() => overwrite.GetResult());
			Assert.That(File.ReadAllText(path), Is.EqualTo(before));
		}

		private static StoryProgressDocument Document() => new()
		{
			stories = new[]
			{
				new StoryProgressEntry
				{
					storyId = "story.sample.delivery",
					resumeEpisodeId = "story.sample.delivery.episode.2",
					lastReadUtc = "2026-12-11T09:00:00.0000000Z"
				}
			}
		};
	}
}