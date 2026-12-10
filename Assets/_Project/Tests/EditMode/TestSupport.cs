using System;
using System.Collections.Generic;
using System.IO;
using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish.Tests
{
	internal sealed class FakeClock : IClock
	{
		public DateTime UtcNow { get; set; }
		public double MonotonicSeconds { get; set; }
	}

	internal static class TestClock
	{
		public static readonly DateTime UtcNow = new(2026, 11, 18, 12, 0, 0, DateTimeKind.Utc);
	}

	internal static class TestCurriculum
	{
		public static Curriculum Create()
		{
			return new Curriculum
			{
				units = new[]
				{
					new Unit
					{
						id = "test.greetings",
						level = "A1",
						theme = "people",
						title = "Greetings",
						goal = "Greet someone.",
						rule = "Use a greeting.",
						exercises = new[]
						{
							new Exercise
							{
								id = "test.greetings.01",
								prompt = "Reply to a greeting.",
								context = "A coworker says hello.",
								answers = new[] { "hello" },
								options = Array.Empty<string>(),
								hint = "Use a short greeting.",
								explanation = "Hello is a common greeting.",
								lesson = 1,
								stage = LessonStage.Recall
							}
						}
					}
				},
				placement = Array.Empty<PlacementItem>()
			};
		}
	}

	internal sealed class MemoryRepository : IProfileRepository
	{
		public bool Fail;
		public bool HoldWrites;
		public bool CheckpointUnavailable;
		public int Writes;
		public readonly List<Profile> Snapshots = new();
		public readonly List<ProfileSaveState> SaveStates = new();
		public Profile Snapshot;
		public SessionCheckpoint Checkpoint;
		private AwaitableCompletionSource _pendingWrite;

		public void CompletePendingWrite()
		{
			var pendingWrite = _pendingWrite;
			if (pendingWrite == null)
				throw new InvalidOperationException("There is no pending write.");

			_pendingWrite = null;
			pendingWrite.SetResult();
		}

		public async Awaitable<Profile> LoadAsync()
		{
			await Awaitable.MainThreadAsync();
			return Snapshot?.Copy() ?? new Profile();
		}

		public async Awaitable<ProfileSaveState> LoadStateAsync()
		{
			await Awaitable.MainThreadAsync();
			return new ProfileSaveState
			{
				profile = Snapshot?.Copy() ?? new Profile(),
				checkpoint = Checkpoint?.Copy(),
				checkpointUnavailable = CheckpointUnavailable
			};
		}

		public Awaitable SaveAsync(Profile snapshot) => SaveAsync(snapshot, null);

		public async Awaitable SaveAsync(Profile snapshot, SessionCheckpoint checkpoint)
		{
			if (CheckpointUnavailable)
				throw new InvalidOperationException("Unavailable checkpoint must be explicitly discarded before saving.");

			await WriteAsync(snapshot, checkpoint);
		}

		public async Awaitable DiscardUnavailableCheckpointAsync(Profile snapshot)
		{
			if (!CheckpointUnavailable)
				throw new InvalidOperationException("There is no unavailable checkpoint to discard.");

			await WriteAsync(snapshot, null);
			CheckpointUnavailable = false;
		}

		private async Awaitable WriteAsync(Profile snapshot, SessionCheckpoint checkpoint)
		{
			Writes++;
			Snapshots.Add(snapshot.Copy());
			SaveStates.Add(new ProfileSaveState { profile = snapshot.Copy(), checkpoint = checkpoint?.Copy() });
			if (HoldWrites)
			{
				var pendingWrite = new AwaitableCompletionSource();
				_pendingWrite = pendingWrite;
				await pendingWrite.Awaitable;
				_pendingWrite = null;
			}
			else
				await Awaitable.MainThreadAsync();

			if (Fail)
				throw new IOException("Simulated unavailable disk.");

			Snapshot = snapshot.Copy();
			Checkpoint = checkpoint?.Copy();
		}
	}
}