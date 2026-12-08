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
		public int Writes;
		public readonly List<Profile> Snapshots = new();
		public Profile Snapshot;

		public async Awaitable<Profile> LoadAsync()
		{
			await Awaitable.MainThreadAsync();
			return Snapshot?.Copy() ?? new Profile();
		}

		public async Awaitable SaveAsync(Profile snapshot)
		{
			Writes++;
			Snapshots.Add(snapshot.Copy());
			await Awaitable.MainThreadAsync();
			if (Fail)
				throw new IOException("Simulated unavailable disk.");

			Snapshot = snapshot.Copy();
		}
	}
}