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
	public sealed class WeeklyReviewTests
	{
		private sealed class MemoryRepository : IWeeklyReviewRepository
		{
			public WeeklyReviewDocument Stored;
			public bool WritesBlocked { get; set; }
			public bool FailNextWrite { get; set; }
			public int SaveCalls { get; private set; }

			public async Awaitable<WeeklyReviewDocument> LoadAsync()
			{
				await Awaitable.MainThreadAsync();
				return Stored?.Copy() ?? new WeeklyReviewDocument();
			}

			public async Awaitable SaveAsync(WeeklyReviewDocument snapshot)
			{
				SaveCalls++;
				await Awaitable.MainThreadAsync();
				if (FailNextWrite)
				{
					FailNextWrite = false;
					throw new IOException("Simulated weekly review write failure.");
				}

				Stored = snapshot.Copy();
			}
		}

		private sealed class MutableClock : IClock
		{
			public DateTime UtcNow { get; private set; } = new(2026, 12, 14, 12, 0, 0, DateTimeKind.Utc);
			public double MonotonicSeconds { get; private set; }

			public void SetUtcNow(DateTime utcNow) => UtcNow = utcNow;

			public void SetMonotonicSeconds(double seconds) => MonotonicSeconds = seconds;

			public void Advance(double seconds)
			{
				MonotonicSeconds += seconds;
				UtcNow = UtcNow.AddSeconds(seconds);
			}
		}

		private sealed class SequencedClock : IClock
		{
			private readonly double[] _monotonicValues;
			private int _monotonicReadIndex;

			public DateTime UtcNow { get; } = new(2026, 12, 14, 12, 0, 0, DateTimeKind.Utc);
			public double MonotonicSeconds => _monotonicValues[Math.Min(_monotonicReadIndex++, _monotonicValues.Length - 1)];

			public SequencedClock(params double[] monotonicValues)
			{
				_monotonicValues = monotonicValues;
			}
		}

		private string _directory;

		[SetUp]
		public void SetUp()
		{
			_directory = Path.Combine(Application.temporaryCachePath, "WeeklyReviewTests-" + Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(_directory);
		}

		[TearDown]
		public void TearDown()
		{
			if (Directory.Exists(_directory))
				Directory.Delete(_directory, true);
		}

		[Test]
		public void WeeklyPeriodsStartOnUtcMondayAndRejectCorruptRecords()
		{
			var sunday = new DateTime(2026, 12, 13, 23, 59, 0, DateTimeKind.Utc);
			Assert.That(WeeklyReviewDocument.WeekStartUtc(sunday), Is.EqualTo(new DateTime(2026, 12, 7, 0, 0, 0, DateTimeKind.Utc)));
			Assert.That(WeeklyReviewDocument.WeekStartUtc(sunday.AddMinutes(1)), Is.EqualTo(new DateTime(2026, 12, 14, 0, 0, 0, DateTimeKind.Utc)));

			var invalid = new WeeklyReviewDocument
			{
				weeks = new[] { new WeeklyPracticeWeek { weekStartUtc = "2026-12-14T01:00:00.0000000Z" } }
			};
			Assert.Throws<ArgumentException>(() => invalid.Validate());
			Assert.Throws<ArgumentException>(() => new WeeklyReviewDocument { version = 2 }.Validate());
			Assert.Throws<ArgumentException>(() => new WeeklyReviewDocument
			{
				weeks = new[]
				{
					new WeeklyPracticeWeek { weekStartUtc = "2026-12-14T00:00:00.0000000Z" },
					new WeeklyPracticeWeek { weekStartUtc = "2026-12-14T00:00:00.0000000Z" }
				}
			}.Validate());
		}

		[TestCase(DateTimeKind.Local)]
		[TestCase(DateTimeKind.Unspecified)]
		public void WeekStartUtcRejectsNonUtcTime(DateTimeKind kind)
		{
			DateTime nonUtc = DateTime.SpecifyKind(new DateTime(2026, 12, 14, 12, 0, 0), kind);

			var exception = Assert.Throws<ArgumentException>(() => WeeklyReviewDocument.WeekStartUtc(nonUtc));

			Assert.That(exception.ParamName, Is.EqualTo("utcNow"));
			Assert.That(exception.Message, Does.StartWith("Weekly review time must be UTC."));
		}

		[Test]
		public void ExerciseFormatsMapToDescriptiveStrandsWithoutMasteryClaims()
		{
			Assert.That(PracticeStrand.ForExercise(new Exercise { transcript = "Read." }), Is.EqualTo(PracticeStrand.Input));
			Assert.That(PracticeStrand.ForExercise(new Exercise { options = new[] { "A" } }), Is.EqualTo(PracticeStrand.Input));
			Assert.That(PracticeStrand.ForExercise(new Exercise { tokens = new[] { "word" } }), Is.EqualTo(PracticeStrand.LanguageFocus));
			Assert.That(PracticeStrand.ForExercise(new Exercise { dialogue = "Hello." }), Is.EqualTo(PracticeStrand.Output));
			Assert.That(PracticeStrand.ForExercise(new Exercise()), Is.EqualTo(PracticeStrand.Output));
			Assert.That(PracticeStrand.All, Has.Length.EqualTo(4));
		}

		[TestCase("repository")]
		[TestCase("document")]
		[TestCase("clock")]
		public void SessionConstructorRejectsNullRequiredDependencies(string argumentName)
		{
			IWeeklyReviewRepository repository = new MemoryRepository();
			WeeklyReviewDocument document = new();
			IClock clock = new MutableClock();
			switch (argumentName)
			{
				case "repository":
					repository = null;
					break;
				case "document":
					document = null;
					break;
				case "clock":
					clock = null;
					break;
			}

			var exception = Assert.Throws<ArgumentNullException>(() =>
				new WeeklyReviewSession(repository, document, clock));

			Assert.That(exception.ParamName, Is.EqualTo(argumentName));
		}

		[Test]
		public void TrackActivityRejectsUnknownStrand()
		{
			var repository = new MemoryRepository();
			var session = new WeeklyReviewSession(repository, new WeeklyReviewDocument(), new MutableClock());

			var exception = Assert.Throws<ArgumentException>(() => session.TrackActivity("unknown-strand"));

			Assert.That(exception.ParamName, Is.EqualTo("strand"));
			Assert.That(exception.Message, Does.StartWith("Unknown practice strand."));
			Assert.That(session.HasPendingSave, Is.False);
			Assert.That(repository.SaveCalls, Is.Zero);
		}

		[TestCase(double.NaN)]
		[TestCase(double.PositiveInfinity)]
		[TestCase(double.NegativeInfinity)]
		public void TrackActivityRejectsInvalidMonotonicTime(double monotonicSeconds)
		{
			var repository = new MemoryRepository();
			var clock = new MutableClock();
			clock.SetMonotonicSeconds(monotonicSeconds);
			var session = new WeeklyReviewSession(repository, new WeeklyReviewDocument(), clock);

			var exception = Assert.Throws<InvalidOperationException>(() => session.TrackActivity(PracticeStrand.Input));

			Assert.That(exception.Message, Is.EqualTo("Monotonic clock returned an invalid time."));
			Assert.That(session.HasPendingSave, Is.False);
			Assert.That(repository.SaveCalls, Is.Zero);
		}

		[TestCase(DateTimeKind.Local)]
		[TestCase(DateTimeKind.Unspecified)]
		public void TrackActivityRejectsNonUtcClockTime(DateTimeKind kind)
		{
			var repository = new MemoryRepository();
			var clock = new MutableClock();
			clock.SetUtcNow(DateTime.SpecifyKind(new DateTime(2026, 12, 14, 12, 0, 0), kind));
			var session = new WeeklyReviewSession(repository, new WeeklyReviewDocument(), clock);

			var exception = Assert.Throws<InvalidOperationException>(() => session.TrackActivity(PracticeStrand.Input));

			Assert.That(exception.Message, Is.EqualTo("Weekly review clock must return UTC."));
			Assert.That(session.HasPendingSave, Is.False);
			Assert.That(repository.SaveCalls, Is.Zero);
		}

		[TestCase(double.NaN)]
		[TestCase(double.PositiveInfinity)]
		[TestCase(double.NegativeInfinity)]
		public void RecordUserInteractionRejectsInvalidMonotonicTime(double monotonicSeconds)
		{
			var repository = new MemoryRepository();
			var clock = new SequencedClock(0d, monotonicSeconds);
			var session = new WeeklyReviewSession(repository, new WeeklyReviewDocument(), clock);

			var exception = Assert.Throws<InvalidOperationException>(() =>
				session.RecordUserInteraction(PracticeStrand.Input));

			Assert.That(exception.Message, Is.EqualTo("Monotonic clock returned an invalid time."));
			Assert.That(session.HasPendingSave, Is.False);
			Assert.That(repository.SaveCalls, Is.Zero);
		}

		[Test]
		public void IdleTimeDoesNotKeepAccumulatingAfterAnActivityWindow()
		{
			var repository = new MemoryRepository();
			var clock = new MutableClock();
			var session = new WeeklyReviewSession(repository, new WeeklyReviewDocument(), clock);
			session.TrackActivity(PracticeStrand.Input);

			clock.Advance(60d);
			session.TrackActivity(PracticeStrand.Input);
			clock.Advance(60d);
			session.TrackActivity(PracticeStrand.Input);

			Assert.That(session.CurrentWeek.SecondsFor(PracticeStrand.Input), Is.EqualTo(60d));
		}

		[Test]
		public void ActivityResumesAfterAnInteractionFollowingInactivity()
		{
			var repository = new MemoryRepository();
			var clock = new MutableClock();
			var session = new WeeklyReviewSession(repository, new WeeklyReviewDocument(), clock);
			session.TrackActivity(PracticeStrand.Input);

			clock.Advance(60d);
			session.TrackActivity(PracticeStrand.Input);
			clock.Advance(60d);
			session.RecordUserInteraction(PracticeStrand.Input);
			clock.Advance(10d);
			session.TrackActivity(PracticeStrand.Input);

			Assert.That(session.CurrentWeek.SecondsFor(PracticeStrand.Input), Is.EqualTo(70d));
		}

		[Test]
		public void SuspendedActivityStaysStoppedUntilAUserInteraction()
		{
			var repository = new MemoryRepository();
			var clock = new MutableClock();
			var session = new WeeklyReviewSession(repository, new WeeklyReviewDocument(), clock);
			session.TrackActivity(PracticeStrand.Input);

			clock.Advance(10d);
			session.SuspendTracking();
			clock.Advance(3600d);
			session.TrackActivity(PracticeStrand.Input);
			Assert.That(session.CurrentWeek.SecondsFor(PracticeStrand.Input), Is.EqualTo(10d));

			session.RecordUserInteraction(PracticeStrand.Input);
			clock.Advance(15d);
			session.TrackActivity(PracticeStrand.Input);

			Assert.That(session.CurrentWeek.SecondsFor(PracticeStrand.Input), Is.EqualTo(25d));
		}

		[UnityTest]
		public IEnumerator ActiveTimeUsesSeparateStrandsAndKeepsEarlierWeeks()
		{
			var repository = new MemoryRepository();
			var clock = new MutableClock();
			var session = new WeeklyReviewSession(repository, new WeeklyReviewDocument(), clock);
			foreach (string strand in PracticeStrand.All)
			{
				session.TrackActivity(strand);
				clock.Advance(10d);
				session.TrackActivity(null);
			}

			var current = session.CurrentWeek;
			foreach (string strand in PracticeStrand.All)
				Assert.That(current.SecondsFor(strand), Is.EqualTo(10d));
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;
			save.GetResult();

			clock.Advance(7d * 24d * 60d * 60d);
			Assert.That(session.CurrentWeek.TotalSeconds, Is.Zero);
			session.TrackActivity(PracticeStrand.Output);
			clock.Advance(40d);
			session.TrackActivity(null);
			var nextSave = session.PersistAsync().GetAwaiter();
			while (!nextSave.IsCompleted)
				yield return null;
			nextSave.GetResult();
			Assert.That(repository.Stored.weeks, Has.Length.EqualTo(2));
			Assert.That(repository.Stored.weeks[0].TotalSeconds, Is.EqualTo(40d));
			Assert.That(repository.Stored.weeks[1].outputSeconds, Is.EqualTo(40d));
		}

		[UnityTest]
		public IEnumerator FailedWriteCanRetryWithoutRepeatingActivityMutation()
		{
			var repository = new MemoryRepository { FailNextWrite = true };
			var clock = new MutableClock();
			var session = new WeeklyReviewSession(repository, new WeeklyReviewDocument(), clock);
			session.TrackActivity(PracticeStrand.Input);
			clock.Advance(45d);
			session.TrackActivity(PracticeStrand.Input);

			var failed = session.PersistAsync().GetAwaiter();
			while (!failed.IsCompleted)
				yield return null;
			Assert.Throws<IOException>(() => failed.GetResult());
			Assert.That(session.HasPendingSave, Is.True);
			Assert.That(repository.Stored, Is.Null);

			var retry = session.PersistAsync().GetAwaiter();
			while (!retry.IsCompleted)
				yield return null;
			retry.GetResult();
			Assert.That(repository.Stored.weeks[0].inputSeconds, Is.EqualTo(45d));
			Assert.That(repository.SaveCalls, Is.EqualTo(2));
			Assert.That(session.HasPendingSave, Is.False);
		}

		[UnityTest]
		public IEnumerator SaveAndLoadUseDetachedVersionedSnapshots()
		{
			var repository = new WeeklyReviewRepository(new SaveStore(_directory));
			var document = new WeeklyReviewDocument
			{
				weeks = new[]
				{
					new WeeklyPracticeWeek
					{
						weekStartUtc = "2026-12-14T00:00:00.0000000Z",
						inputSeconds = 120d,
						fluencySeconds = 30d
					}
				}
			};
			var save = repository.SaveAsync(document).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;
			save.GetResult();

			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;
			var restored = load.GetResult();
			restored.weeks[0].inputSeconds = 0d;
			var secondLoad = repository.LoadAsync().GetAwaiter();
			while (!secondLoad.IsCompleted)
				yield return null;
			Assert.That(secondLoad.GetResult().weeks[0].inputSeconds, Is.EqualTo(120d));
			Assert.That(repository.WritesBlocked, Is.False);
		}

		[UnityTest]
		public IEnumerator UnsupportedSaveIsPreservedAndBlocksOverwrite()
		{
			var repository = new WeeklyReviewRepository(new SaveStore(_directory));
			string path = Path.Combine(_directory, WeeklyReviewRepository.Slot + ".json");
			const string unsupported = "{\"version\":2,\"weeks\":[]}";
			File.WriteAllText(path, unsupported);
			LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("Weekly review data is unreadable"));
			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;
			Assert.That(repository.WritesBlocked, Is.True);
			Assert.That(File.ReadAllText(path), Is.EqualTo(unsupported));

			var overwrite = repository.SaveAsync(new WeeklyReviewDocument()).GetAwaiter();
			while (!overwrite.IsCompleted)
				yield return null;
			Assert.Throws<InvalidOperationException>(() => overwrite.GetResult());
			Assert.That(File.ReadAllText(path), Is.EqualTo(unsupported));
		}
	}
}