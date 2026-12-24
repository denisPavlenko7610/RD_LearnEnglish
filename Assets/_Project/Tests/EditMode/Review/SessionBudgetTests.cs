using System;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class SessionBudgetTests
	{
		[Test]
		public void SessionBudgetRejectsNullClock()
		{
			var exception = Assert.Throws<ArgumentNullException>(() => new SessionBudget(null));

			Assert.That(exception.ParamName, Is.EqualTo("clock"));
		}

		[TestCase(double.NaN)]
		[TestCase(double.PositiveInfinity)]
		[TestCase(double.NegativeInfinity)]
		[TestCase(-0.5d)]
		public void SessionBudgetRestoreRejectsInvalidElapsedTimeWithoutChangingState(double activeSeconds)
		{
			var budget = new SessionBudget(new FakeClock());
			budget.Choose(10);
			budget.LessonDone("Can do A");

			var exception = Assert.Throws<ArgumentOutOfRangeException>(() => budget.Restore(
				15,
				activeSeconds,
				new[] { new SessionStepOutcome { lessonFinished = true, canDoConfirmed = true, canDo = "Can do B" } }
			));

			Assert.That(exception.ParamName, Is.EqualTo("activeSeconds"));
			Assert.That(budget.Minutes, Is.EqualTo(10));
			Assert.That(budget.ActiveSeconds, Is.Zero);
			Assert.That(budget.Lessons, Is.EqualTo(1));
			Assert.That(budget.CanDo, Is.EqualTo(new[] { "Can do A" }));
		}

		[Test]
		public void SessionBudgetOffersAStopOnlyAfterTheChosenTimeAndOnlyWhenChosen()
		{
			var clock = new FakeClock
			{
				UtcNow = new DateTime(2026, 12, 4, 10, 0, 0, DateTimeKind.Utc),
				MonotonicSeconds = 100d
			};
			var budget = new SessionBudget(clock);
			budget.Begin();
			Assert.That(budget.IsSet, Is.False);
			clock.MonotonicSeconds += TimeSpan.FromHours(3).TotalSeconds;
			Assert.That(budget.Reached, Is.False);

			budget.Choose(5);
			Assert.That(budget.Reached, Is.False);
			budget.Begin();
			clock.MonotonicSeconds += 120d;
			budget.Begin();
			clock.MonotonicSeconds += 174d;
			Assert.That(budget.Reached, Is.False);
			clock.MonotonicSeconds += 6d;
			Assert.That(budget.Reached, Is.True);
		}

		[Test]
		public void SessionBudgetUsesMonotonicTimeAcrossMidnightAndUtcChanges()
		{
			var clock = new FakeClock
			{
				UtcNow = new DateTime(2026, 12, 4, 23, 58, 0, DateTimeKind.Utc),
				MonotonicSeconds = 100d
			};
			var budget = new SessionBudget(clock);
			budget.Choose(5);
			budget.Begin();

			clock.UtcNow = new DateTime(2026, 12, 5, 0, 2, 0, DateTimeKind.Utc);
			clock.MonotonicSeconds += TimeSpan.FromMinutes(4).TotalSeconds;
			Assert.That(budget.Reached, Is.False);

			clock.UtcNow = new DateTime(2026, 12, 4, 12, 0, 0, DateTimeKind.Utc);
			clock.MonotonicSeconds += TimeSpan.FromMinutes(1).TotalSeconds;
			Assert.That(budget.Reached, Is.True);
		}

		[Test]
		public void SessionBudgetExcludesPausedTimeAndResumesFromAccumulatedActiveTime()
		{
			var clock = new FakeClock { MonotonicSeconds = 20d };
			var budget = new SessionBudget(clock);
			budget.Choose(5);
			budget.Begin();

			clock.MonotonicSeconds += 120d;
			budget.Pause();
			clock.UtcNow = new DateTime(2026, 12, 5, 0, 0, 0, DateTimeKind.Utc);
			clock.MonotonicSeconds += TimeSpan.FromHours(3).TotalSeconds;
			Assert.That(budget.Reached, Is.False);

			budget.Resume();
			clock.MonotonicSeconds += 174d;
			Assert.That(budget.Reached, Is.False);
			clock.MonotonicSeconds += 6d;
			Assert.That(budget.Reached, Is.True);
		}

		[Test]
		public void SessionBudgetKeepsEachCanDoOnceAndRestartKeepsTheChosenLength()
		{
			var clock = new FakeClock();
			var budget = new SessionBudget(clock);
			budget.Choose(10);
			budget.Begin();
			clock.MonotonicSeconds = 300d;
			budget.LessonDone("A");
			budget.LessonDone("A");
			budget.LessonDone(null);
			budget.LessonDone("B");
			Assert.That(budget.Lessons, Is.EqualTo(4));
			Assert.That(budget.CanDo, Is.EqualTo(new[] { "A", "B" }));

			budget.Restart();
			Assert.That(budget.Lessons, Is.Zero);
			Assert.That(budget.CanDo, Is.Empty);
			Assert.That(budget.Minutes, Is.EqualTo(10));
			budget.Begin();
			clock.MonotonicSeconds = 899d;
			Assert.That(budget.Reached, Is.False);
			clock.MonotonicSeconds = 900d;
			Assert.That(budget.Reached, Is.True);
		}

		[Test]
		public void SessionBudgetRejectsUnknownLengthsAndChoosingStartsAFreshSession()
		{
			var budget = new SessionBudget(new FakeClock());
			Assert.Throws<ArgumentOutOfRangeException>(() => budget.Choose(7));
			Assert.Throws<ArgumentOutOfRangeException>(() => budget.Choose(-5));

			budget.Choose(15);
			budget.LessonDone("A");
			budget.Choose(0);
			Assert.That(budget.IsSet, Is.False);
			Assert.That(budget.Lessons, Is.Zero);
			Assert.That(budget.CanDo, Is.Empty);
		}

		[Test]
		public void SessionBudgetRestoresElapsedTimeAndSessionOutcomes()
		{
			var clock = new FakeClock { MonotonicSeconds = 50d };
			var budget = new SessionBudget(clock);
			budget.Restore(10, 123.5d, new[]
			{
				new SessionStepOutcome { lessonFinished = true, canDoConfirmed = true, canDo = "Can do A" },
				new SessionStepOutcome { lessonFinished = true, canDoConfirmed = true, canDo = "Can do A" },
				new SessionStepOutcome { lessonFinished = true }
			});

			Assert.That(budget.Minutes, Is.EqualTo(10));
			Assert.That(budget.ActiveSeconds, Is.EqualTo(123.5d));
			Assert.That(budget.Lessons, Is.EqualTo(3));
			Assert.That(budget.CanDo, Is.EqualTo(new[] { "Can do A" }));
			budget.Begin();
			clock.MonotonicSeconds += 4d;
			Assert.That(budget.ActiveSeconds, Is.EqualTo(127.5d));
		}
	}
}