using System;
using System.Collections;
using System.IO;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class PersonalVocabularySessionTests
	{
		private sealed class MemoryRepository : IPersonalVocabularyRepository
		{
			public PersonalVocabulary Stored = new();
			public bool WritesBlocked { get; set; }
			public bool FailNextWrite { get; set; }
			public int SaveCalls { get; private set; }

			public async Awaitable<PersonalVocabulary> LoadAsync()
			{
				await Awaitable.MainThreadAsync();
				return Stored.Copy();
			}

			public async Awaitable SaveAsync(PersonalVocabulary snapshot)
			{
				SaveCalls++;
				await Awaitable.MainThreadAsync();
				if (FailNextWrite)
				{
					FailNextWrite = false;
					throw new IOException("Simulated save failure.");
				}

				Stored = snapshot.Copy();
			}
		}

		private sealed class FixedClock : IClock
		{
			public DateTime UtcNow => new(2026, 12, 11, 9, 0, 0, DateTimeKind.Utc);
			public double MonotonicSeconds => 0d;
		}

		[UnityTest]
		public IEnumerator AddPreservesSameTermAsSeparateLearnerSenses()
		{
			var repository = new MemoryRepository();
			var session = new PersonalVocabularySession(repository, new PersonalVocabulary(), new FixedClock());

			var first = session.AddAsync(" issue ", " a problem ", "", " work ").GetAwaiter();
			while (!first.IsCompleted)
				yield return null;
			string firstId = first.GetResult();
			var second = session.AddAsync("issue", "a subject", "", "meeting").GetAwaiter();
			while (!second.IsCompleted)
				yield return null;
			string secondId = second.GetResult();

			Assert.That(firstId, Is.Not.EqualTo(secondId));
			Assert.That(session.Entries, Has.Length.EqualTo(2));
			Assert.That(session.Entries[0].term, Is.EqualTo(session.Entries[1].term));
			Assert.That(session.Entries[0].meaning, Is.Not.EqualTo(session.Entries[1].meaning));
			Assert.That(session.Entries[0].sourceNote, Is.EqualTo("work"));
			Assert.That(session.Entries[0].createdUtc, Is.EqualTo("2026-12-11T09:00:00.0000000Z"));
		}

		[UnityTest]
		public IEnumerator UpdateFavoriteAndDeleteAffectOnlyTheSelectedStableId()
		{
			var repository = new MemoryRepository
			{
				Stored = new PersonalVocabulary
				{
					entries =
					{
						CreateEntry("problem-sense", "issue", "a problem"),
						CreateEntry("topic-sense", "issue", "a topic")
					}
				}
			};
			var session = new PersonalVocabularySession(repository, repository.Stored, new FixedClock());

			var update = session.UpdateAsync("problem-sense", "issue", "a concern", "I have an issue.", "Work")
				.GetAwaiter();
			while (!update.IsCompleted)
				yield return null;
			update.GetResult();
			var favorite = session.SetFavoriteAsync("problem-sense", true).GetAwaiter();
			while (!favorite.IsCompleted)
				yield return null;
			favorite.GetResult();
			var delete = session.DeleteAsync("problem-sense").GetAwaiter();
			while (!delete.IsCompleted)
				yield return null;
			delete.GetResult();

			Assert.That(session.Entries, Has.Length.EqualTo(1));
			Assert.That(session.Entries[0].id, Is.EqualTo("topic-sense"));
			Assert.That(session.Entries[0].meaning, Is.EqualTo("a topic"));
			Assert.That(session.Entries[0].favorite, Is.False);
			Assert.That(repository.Stored.entries, Has.Count.EqualTo(1));
		}

		[UnityTest]
		public IEnumerator FailedWriteRetriesTheSameSnapshotWithoutReapplyingAdd()
		{
			var repository = new MemoryRepository { FailNextWrite = true };
			var session = new PersonalVocabularySession(repository, new PersonalVocabulary(), new FixedClock());
			var write = session.AddAsync("coffee", "a drink", "", "").GetAwaiter();
			while (!write.IsCompleted)
				yield return null;

			Assert.Throws<IOException>(() => write.GetResult());
			Assert.That(session.HasPendingSave, Is.True);
			Assert.That(session.Entries, Is.Empty);
			Assert.That(repository.Stored.entries, Is.Empty);
			Assert.That(repository.SaveCalls, Is.EqualTo(1));

			var retry = session.RetryPendingSaveAsync().GetAwaiter();
			while (!retry.IsCompleted)
				yield return null;
			retry.GetResult();

			Assert.That(session.HasPendingSave, Is.False);
			Assert.That(session.Entries, Has.Length.EqualTo(1));
			Assert.That(repository.Stored.entries, Has.Count.EqualTo(1));
			Assert.That(repository.SaveCalls, Is.EqualTo(2));
		}

		private static PersonalEntry CreateEntry(string id, string term, string meaning) => new()
		{
			id = id,
			term = term,
			meaning = meaning,
			createdUtc = "2026-12-11T09:00:00.0000000Z"
		};
	}
}