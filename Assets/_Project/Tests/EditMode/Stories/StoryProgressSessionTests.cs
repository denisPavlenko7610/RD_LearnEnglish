using System;
using System.Collections;
using System.IO;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class StoryProgressSessionTests
	{
		private const string StoryId = "story.sample.delivery";

		private sealed class MemoryRepository : IStoryProgressRepository
		{
			public StoryProgressDocument Stored = new();
			public bool WritesBlocked { get; set; }
			public bool FailNextWrite { get; set; }
			public int SaveCalls { get; private set; }

			public async Awaitable<StoryProgressDocument> LoadAsync()
			{
				await Awaitable.MainThreadAsync();
				return Stored.Copy();
			}

			public async Awaitable SaveAsync(StoryProgressDocument snapshot)
			{
				SaveCalls++;
				await Awaitable.MainThreadAsync();
				if (FailNextWrite)
				{
					FailNextWrite = false;
					throw new IOException("Simulated progress write failure.");
				}

				Stored = snapshot.Copy();
			}
		}

		private sealed class FixedClock : IClock
		{
			public DateTime UtcNow => new(2026, 12, 11, 9, 0, 0, DateTimeKind.Utc);
			public double MonotonicSeconds => 0d;
		}

		[TestCase("catalog")]
		[TestCase("repository")]
		[TestCase("progress")]
		[TestCase("clock")]
		public void ConstructorRejectsNullRequiredDependencies(string argumentName)
		{
			StoryContentCatalog catalog = StoryContent();
			IStoryProgressRepository repository = new MemoryRepository();
			StoryProgressDocument progress = new();
			IClock clock = new FixedClock();
			switch (argumentName)
			{
				case "catalog":
					catalog = null;
					break;
				case "repository":
					repository = null;
					break;
				case "progress":
					progress = null;
					break;
				case "clock":
					clock = null;
					break;
			}

			var exception = Assert.Throws<ArgumentNullException>(() =>
				new StoryProgressSession(catalog, repository, progress, clock));

			Assert.That(exception.ParamName, Is.EqualTo(argumentName));
		}

		[Test]
		public void OpenStoryRejectsUnknownStoryWithoutChangingSessionState()
		{
			var repository = new MemoryRepository();
			var session = CreateSession(repository, new StoryProgressDocument());

			var exception = Assert.Throws<ArgumentException>(() => session.OpenStory("story.sample.missing"));

			Assert.That(exception.ParamName, Is.EqualTo("storyId"));
			Assert.That(exception.Message, Does.StartWith("Story is not in the content catalog."));
			Assert.That(session.CurrentStory, Is.Null);
			Assert.That(session.HasPendingSave, Is.False);
			Assert.That(repository.SaveCalls, Is.Zero);
		}

		[UnityTest]
		public IEnumerator ContinueDoesNotRequireChoiceAndStoresOnlyReadingProgress()
		{
			var repository = new MemoryRepository();
			var session = CreateSession(repository, new StoryProgressDocument());
			session.OpenStory(StoryId);

			var next = session.ContinueAsync().GetAwaiter();
			while (!next.IsCompleted)
				yield return null;
			next.GetResult();

			Assert.That(session.CurrentEpisodeIndex, Is.EqualTo(1));
			Assert.That(session.SelectedChoiceId, Is.Empty);
			Assert.That(repository.Stored.stories, Has.Length.EqualTo(1));
			Assert.That(repository.Stored.stories[0].resumeEpisodeId, Is.EqualTo("story.sample.delivery.episode.2"));
			Assert.That(repository.Stored.stories[0].completed, Is.False);
			Assert.That(repository.Stored.stories[0].lastReadUtc, Is.EqualTo("2026-12-11T09:00:00.0000000Z"));
		}

		[UnityTest]
		public IEnumerator CompletedStoryCanBeReopenedFromTheBeginningAndReread()
		{
			var repository = new MemoryRepository();
			var session = CreateSession(repository, new StoryProgressDocument());
			session.OpenStory(StoryId);

			for (int i = 0; i < 3; i++)
			{
				var nextEpisode = session.ContinueAsync().GetAwaiter();
				while (!nextEpisode.IsCompleted)
					yield return null;
				nextEpisode.GetResult();
			}

			var finish = session.ContinueAsync().GetAwaiter();
			while (!finish.IsCompleted)
				yield return null;
			finish.GetResult();
			Assert.That(session.AtCompletion, Is.True);
			Assert.That(repository.Stored.stories[0].completed, Is.True);
			Assert.That(repository.Stored.stories[0].resumeEpisodeId, Is.EqualTo("story.sample.delivery.episode.1"));

			var replay = session.ContinueAsync().GetAwaiter();
			while (!replay.IsCompleted)
				yield return null;
			replay.GetResult();
			Assert.That(session.CurrentEpisodeIndex, Is.Zero);
			Assert.That(session.AtCompletion, Is.False);
			Assert.That(repository.Stored.stories[0].completed, Is.True);
		}

		[UnityTest]
		public IEnumerator IncompleteStoryResumesAndCanMoveBack()
		{
			var repository = new MemoryRepository
			{
				Stored = new StoryProgressDocument
				{
					stories = new[]
					{
						new StoryProgressEntry
						{
							storyId = StoryId,
							resumeEpisodeId = "story.sample.delivery.episode.3",
							lastReadUtc = "2026-12-10T09:00:00.0000000Z"
						}
					}
				}
			};
			var session = CreateSession(repository, repository.Stored);
			session.OpenStory(StoryId);
			Assert.That(session.CurrentEpisodeIndex, Is.EqualTo(2));

			var previous = session.PreviousAsync().GetAwaiter();
			while (!previous.IsCompleted)
				yield return null;
			previous.GetResult();

			Assert.That(session.CurrentEpisodeIndex, Is.EqualTo(1));
			Assert.That(repository.Stored.stories.Single().resumeEpisodeId,
				Is.EqualTo("story.sample.delivery.episode.2"));
		}

		[UnityTest]
		public IEnumerator FailedProgressWriteRetriesTheSameNavigationOnly()
		{
			var repository = new MemoryRepository { FailNextWrite = true };
			var session = CreateSession(repository, new StoryProgressDocument());
			session.OpenStory(StoryId);
			var next = session.ContinueAsync().GetAwaiter();
			while (!next.IsCompleted)
				yield return null;

			Assert.Throws<IOException>(() => next.GetResult());
			Assert.That(session.CurrentEpisodeIndex, Is.Zero);
			Assert.That(session.HasPendingSave, Is.True);
			Assert.That(repository.Stored.stories, Is.Empty);

			var retry = session.RetryPendingSaveAsync().GetAwaiter();
			while (!retry.IsCompleted)
				yield return null;
			retry.GetResult();

			Assert.That(session.CurrentEpisodeIndex, Is.EqualTo(1));
			Assert.That(session.HasPendingSave, Is.False);
			Assert.That(repository.SaveCalls, Is.EqualTo(2));
			Assert.That(repository.Stored.stories.Single().resumeEpisodeId,
				Is.EqualTo("story.sample.delivery.episode.2"));
		}

		[UnityTest]
		public IEnumerator OpenStoryRejectsPendingSaveWithoutChangingCurrentStory()
		{
			var repository = new MemoryRepository { FailNextWrite = true };
			var session = CreateSession(repository, new StoryProgressDocument());
			session.OpenStory(StoryId);
			var navigation = session.ContinueAsync().GetAwaiter();
			while (!navigation.IsCompleted)
				yield return null;

			Assert.Throws<IOException>(() => navigation.GetResult());
			Assert.That(session.HasPendingSave, Is.True);

			var exception = Assert.Throws<InvalidOperationException>(() => session.OpenStory(StoryId));

			Assert.That(exception.Message,
				Is.EqualTo("Retry the pending story progress save before opening another story."));
			Assert.That(session.CurrentStory.id, Is.EqualTo(StoryId));
			Assert.That(session.CurrentEpisodeIndex, Is.Zero);
			Assert.That(session.HasPendingSave, Is.True);
		}

		[UnityTest]
		public IEnumerator CloseStoryRejectsPendingSaveWithoutChangingCurrentStory()
		{
			var repository = new MemoryRepository { FailNextWrite = true };
			var session = CreateSession(repository, new StoryProgressDocument());
			session.OpenStory(StoryId);
			var navigation = session.ContinueAsync().GetAwaiter();
			while (!navigation.IsCompleted)
				yield return null;

			Assert.Throws<IOException>(() => navigation.GetResult());
			Assert.That(session.HasPendingSave, Is.True);

			var exception = Assert.Throws<InvalidOperationException>(() => session.CloseStory());

			Assert.That(exception.Message,
				Is.EqualTo("Retry the pending story progress save before leaving the reader."));
			Assert.That(session.CurrentStory.id, Is.EqualTo(StoryId));
			Assert.That(session.CurrentEpisodeIndex, Is.Zero);
			Assert.That(session.HasPendingSave, Is.True);
		}

		[UnityTest]
		public IEnumerator ReadOnlyProgressStillAllowsReadingAndMovingForward()
		{
			var repository = new MemoryRepository { WritesBlocked = true };
			var session = CreateSession(repository, new StoryProgressDocument());
			session.OpenStory(StoryId);

			var next = session.ContinueAsync().GetAwaiter();
			while (!next.IsCompleted)
				yield return null;
			next.GetResult();

			Assert.That(session.WritesBlocked, Is.True);
			Assert.That(session.CurrentEpisodeIndex, Is.EqualTo(1));
			Assert.That(repository.SaveCalls, Is.Zero);
		}

		[Test]
		public void ProgressDocumentRejectsUnsupportedVersionsAndDuplicateStories()
		{
			Assert.Throws<ArgumentException>(() => new StoryProgressDocument { version = 2 }.Validate());
			var record = new StoryProgressEntry
			{
				storyId = StoryId,
				resumeEpisodeId = "story.sample.delivery.episode.1",
				lastReadUtc = "2026-12-11T09:00:00.0000000Z"
			};
			Assert.Throws<ArgumentException>(() => new StoryProgressDocument
			{
				stories = new[] { record, record.Copy() }
			}.Validate());
		}

		[Test]
		public void SelectChoiceRequiresAnOpenStory()
		{
			var repository = new MemoryRepository();
			var session = CreateSession(repository, new StoryProgressDocument());

			var exception = Assert.Throws<InvalidOperationException>(() => session.SelectChoice("choice.contact-service"));

			Assert.That(exception.Message, Is.EqualTo("No story is open."));
			Assert.That(session.SelectedChoiceId, Is.Empty);
			Assert.That(repository.SaveCalls, Is.Zero);
		}

		[Test]
		public void SelectChoiceRejectsChoiceOutsideCurrentEpisode()
		{
			var repository = new MemoryRepository();
			var session = CreateSession(repository, new StoryProgressDocument());
			session.OpenStory(StoryId);

			var exception = Assert.Throws<ArgumentException>(() => session.SelectChoice("choice.not-authored"));

			Assert.That(exception.ParamName, Is.EqualTo("choiceId"));
			Assert.That(exception.Message, Does.StartWith("Story choice is not part of the current episode."));
			Assert.That(session.SelectedChoiceId, Is.Empty);
			Assert.That(repository.SaveCalls, Is.Zero);
		}

		[Test]
		public void SelectChoiceStoresAnAuthoredChoice()
		{
			var repository = new MemoryRepository();
			var session = CreateSession(repository, new StoryProgressDocument());
			session.OpenStory(StoryId);

			session.SelectChoice("choice.contact-service");

			Assert.That(session.SelectedChoiceId, Is.EqualTo("choice.contact-service"));
			Assert.That(repository.SaveCalls, Is.Zero);
		}

		[Test]
		public void CloseStoryClearsCurrentStoryAndSelection()
		{
			var repository = new MemoryRepository();
			var session = CreateSession(repository, new StoryProgressDocument());
			session.OpenStory(StoryId);
			session.SelectChoice("choice.contact-service");

			session.CloseStory();

			Assert.That(session.CurrentStory, Is.Null);
			Assert.That(session.CurrentEpisode, Is.Null);
			Assert.That(session.CurrentEpisodeIndex, Is.Zero);
			Assert.That(session.AtCompletion, Is.False);
			Assert.That(session.SelectedChoiceId, Is.Empty);
			Assert.That(repository.SaveCalls, Is.Zero);
		}

		[UnityTest]
		public IEnumerator ReplayReturnsToTheFirstEpisodeAndPersistsReadingProgress()
		{
			var repository = new MemoryRepository
			{
				Stored = new StoryProgressDocument
				{
					stories = new[]
					{
						new StoryProgressEntry
						{
							storyId = StoryId,
							resumeEpisodeId = "story.sample.delivery.episode.3",
							lastReadUtc = "2026-12-10T09:00:00.0000000Z"
						}
					}
				}
			};
			var session = CreateSession(repository, repository.Stored);
			session.OpenStory(StoryId);
			Assert.That(session.CurrentEpisodeIndex, Is.EqualTo(2));

			var replay = session.ReplayAsync().GetAwaiter();
			while (!replay.IsCompleted)
				yield return null;
			replay.GetResult();

			Assert.That(session.CurrentEpisodeIndex, Is.Zero);
			Assert.That(session.AtCompletion, Is.False);
			Assert.That(session.HasPendingSave, Is.False);
			Assert.That(repository.SaveCalls, Is.EqualTo(1));
			Assert.That(repository.Stored.stories.Single().resumeEpisodeId,
				Is.EqualTo("story.sample.delivery.episode.1"));
			Assert.That(repository.Stored.stories.Single().lastReadUtc,
				Is.EqualTo("2026-12-11T09:00:00.0000000Z"));
		}

		[Test]
		public void RetryPendingSaveRequiresAFailedSave()
		{
			var repository = new MemoryRepository();
			var session = CreateSession(repository, new StoryProgressDocument());

			var retry = session.RetryPendingSaveAsync().GetAwaiter();
			var exception = Assert.Throws<InvalidOperationException>(() => retry.GetResult());

			Assert.That(exception.Message, Is.EqualTo("There is no story progress save to retry."));
			Assert.That(session.HasPendingSave, Is.False);
			Assert.That(repository.SaveCalls, Is.Zero);
		}

		[UnityTest]
		public IEnumerator ContinueRejectsPendingSaveWithoutMutatingNavigation()
		{
			var repository = new MemoryRepository { FailNextWrite = true };
			var session = CreateSession(repository, new StoryProgressDocument());
			session.OpenStory(StoryId);
			yield return FailNextNavigation(session);

			var continuation = session.ContinueAsync().GetAwaiter();
			var exception = Assert.Throws<InvalidOperationException>(() => continuation.GetResult());

			Assert.That(exception.Message, Is.EqualTo("Retry the pending story progress save first."));
			Assert.That(session.CurrentEpisodeIndex, Is.Zero);
			Assert.That(session.HasPendingSave, Is.True);
			Assert.That(repository.SaveCalls, Is.EqualTo(1));
		}

		[UnityTest]
		public IEnumerator PreviousRejectsPendingSaveWithoutMutatingNavigation()
		{
			var repository = new MemoryRepository { FailNextWrite = true };
			var progress = new StoryProgressDocument
			{
				stories = new[]
				{
					new StoryProgressEntry
					{
						storyId = StoryId,
						resumeEpisodeId = "story.sample.delivery.episode.2",
						lastReadUtc = "2026-12-10T09:00:00.0000000Z"
					}
				}
			};
			var session = CreateSession(repository, progress);
			session.OpenStory(StoryId);
			yield return FailNextNavigation(session);

			var previous = session.PreviousAsync().GetAwaiter();
			var exception = Assert.Throws<InvalidOperationException>(() => previous.GetResult());

			Assert.That(exception.Message, Is.EqualTo("Retry the pending story progress save first."));
			Assert.That(session.CurrentEpisodeIndex, Is.EqualTo(1));
			Assert.That(session.HasPendingSave, Is.True);
			Assert.That(repository.SaveCalls, Is.EqualTo(1));
		}

		[UnityTest]
		public IEnumerator ReplayRejectsPendingSaveWithoutMutatingNavigation()
		{
			var repository = new MemoryRepository { FailNextWrite = true };
			var session = CreateSession(repository, new StoryProgressDocument());
			session.OpenStory(StoryId);
			yield return FailNextNavigation(session);

			var replay = session.ReplayAsync().GetAwaiter();
			var exception = Assert.Throws<InvalidOperationException>(() => replay.GetResult());

			Assert.That(exception.Message, Is.EqualTo("Retry the pending story progress save first."));
			Assert.That(session.CurrentEpisodeIndex, Is.Zero);
			Assert.That(session.HasPendingSave, Is.True);
			Assert.That(repository.SaveCalls, Is.EqualTo(1));
		}

		private static StoryProgressSession CreateSession(MemoryRepository repository, StoryProgressDocument progress) =>
			new(StoryContent(), repository, progress, new FixedClock());

		private static IEnumerator FailNextNavigation(StoryProgressSession session)
		{
			var navigation = session.ContinueAsync().GetAwaiter();
			while (!navigation.IsCompleted)
				yield return null;

			Assert.Throws<IOException>(() => navigation.GetResult());
		}

		private static StoryContentCatalog StoryContent()
		{
			var catalog = new StoryContentCatalog
			{
				stories = new[] { StoryDefinitionTestsFixture() }
			};
			catalog.Validate();
			return catalog;
		}

		private static StoryDefinition StoryDefinitionTestsFixture() => new()
		{
			contentVersion = StoryDefinition.CurrentContentVersion,
			id = StoryId,
			title = "A delivery update",
			level = "B1",
			status = UnitStatus.Reviewed,
			episodes = Enumerable.Range(1, 4).Select(index => new StoryEpisodeDefinition
			{
				id = "story.sample.delivery.episode." + index,
				text = "Maya checks the delivery details during episode " + index + ".",
				choices = index == 1
					? new[] { new StoryChoiceDefinition { id = "choice.contact-service", text = "Contact the service." } }
					: Array.Empty<StoryChoiceDefinition>()
			}).ToArray()
		};
	}
}