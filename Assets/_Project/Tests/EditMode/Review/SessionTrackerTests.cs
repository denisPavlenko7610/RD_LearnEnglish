using System;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class SessionTrackerTests
	{
		[Test]
		public void TrackerRejectsNullClock()
		{
			var exception = Assert.Throws<ArgumentNullException>(() => new SessionTracker(null));

			Assert.That(exception.ParamName, Is.EqualTo("clock"));
		}

		[TestCase(double.NaN)]
		[TestCase(double.PositiveInfinity)]
		[TestCase(double.NegativeInfinity)]
		[TestCase(-0.5d)]
		public void TrackerRestoreRejectsInvalidElapsedTimeWithoutChangingState(double activeSeconds)
		{
			var tracker = new SessionTracker(new FakeClock());
			tracker.LessonDone("Can do A");

			var exception = Assert.Throws<ArgumentOutOfRangeException>(() => tracker.Restore(
				activeSeconds,
				new[] { new SessionStepOutcome { lessonFinished = true, canDoConfirmed = true, canDo = "Can do B" } }
			));

			Assert.That(exception.ParamName, Is.EqualTo("activeSeconds"));
			Assert.That(tracker.ActiveSeconds, Is.Zero);
			Assert.That(tracker.Lessons, Is.EqualTo(1));
			Assert.That(tracker.CanDo, Is.EqualTo(new[] { "Can do A" }));
		}

		[Test]
		public void TrackerUsesMonotonicTimeAcrossMidnightAndUtcChanges()
		{
			var clock = new FakeClock
			{
				UtcNow = new DateTime(2026, 12, 4, 23, 58, 0, DateTimeKind.Utc),
				MonotonicSeconds = 100d
			};
			var tracker = new SessionTracker(clock);
			tracker.Begin();

			clock.UtcNow = new DateTime(2026, 12, 4, 12, 0, 0, DateTimeKind.Utc);
			clock.MonotonicSeconds += 240d;

			Assert.That(tracker.ActiveSeconds, Is.EqualTo(240d));
		}

		[Test]
		public void TrackerExcludesPausedTimeAndResumesFromAccumulatedActiveTime()
		{
			var clock = new FakeClock { MonotonicSeconds = 20d };
			var tracker = new SessionTracker(clock);
			tracker.Begin();

			clock.MonotonicSeconds += 120d;
			tracker.Pause();
			clock.MonotonicSeconds += 3600d;
			tracker.Resume();
			clock.MonotonicSeconds += 180d;

			Assert.That(tracker.ActiveSeconds, Is.EqualTo(300d));
		}

		[Test]
		public void TrackerKeepsEachCanDoOnceAndRestartClearsTheSession()
		{
			var clock = new FakeClock();
			var tracker = new SessionTracker(clock);
			tracker.Begin();
			clock.MonotonicSeconds = 300d;
			tracker.LessonDone("A");
			tracker.LessonDone("A");
			tracker.LessonDone(null);
			tracker.LessonDone("B");
			Assert.That(tracker.Lessons, Is.EqualTo(4));
			Assert.That(tracker.CanDo, Is.EqualTo(new[] { "A", "B" }));

			tracker.Restart();
			Assert.That(tracker.Lessons, Is.Zero);
			Assert.That(tracker.CanDo, Is.Empty);
			Assert.That(tracker.ActiveSeconds, Is.Zero);
		}

		[Test]
		public void TrackerRestoresElapsedTimeAndSessionOutcomes()
		{
			var clock = new FakeClock { MonotonicSeconds = 50d };
			var tracker = new SessionTracker(clock);
			tracker.Restore(123.5d, new[]
			{
				new SessionStepOutcome { lessonFinished = true, canDoConfirmed = true, canDo = "Can do A" },
				new SessionStepOutcome { lessonFinished = true, canDoConfirmed = true, canDo = "Can do A" },
				new SessionStepOutcome { lessonFinished = true }
			});

			Assert.That(tracker.ActiveSeconds, Is.EqualTo(123.5d));
			Assert.That(tracker.Lessons, Is.EqualTo(3));
			Assert.That(tracker.CanDo, Is.EqualTo(new[] { "Can do A" }));
			tracker.Begin();
			clock.MonotonicSeconds += 4d;
			Assert.That(tracker.ActiveSeconds, Is.EqualTo(127.5d));
		}
	}
}