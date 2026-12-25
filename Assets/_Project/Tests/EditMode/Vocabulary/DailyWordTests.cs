using System;
using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class DailyWordTests
	{
		[Test]
		public void ResourceCatalogMeetsTheInventoryMinimumForEveryNotificationLevel()
		{
			var catalog = LoadCatalog();
			Assert.DoesNotThrow(catalog.Validate);
			Assert.That(catalog.entries.Length, Is.GreaterThanOrEqualTo(DailyWordCatalog.MinimumTotalEntries));
			foreach (string level in DailyWordLevel.All)
			{
				Assert.That(catalog.entries.Count(entry => entry.level == level && entry.kind == DailyWordKind.Word),
					Is.GreaterThanOrEqualTo(DailyWordCatalog.MinimumWordsPerLevel));
				Assert.That(catalog.entries.Count(entry => entry.level == level && entry.kind == DailyWordKind.PhrasalVerb),
					Is.GreaterThanOrEqualTo(DailyWordCatalog.MinimumPhrasalVerbsPerLevel));
			}
		}

		[Test]
		public void CatalogRejectsMissingTranscription()
		{
			var catalog = LoadCatalog();
			catalog.entries = catalog.entries.ToArray();
			catalog.entries[0] = new DailyWordEntry
			{
				id = catalog.entries[0].id,
				level = DailyWordLevel.A1,
				kind = DailyWordKind.Word,
				term = "day",
				transcription = "deɪ",
				meaning = "день"
			};

			Assert.Throws<ArgumentException>(catalog.Validate);
		}

		[Test]
		public void ExpandAddsCompactPhrasalEntryAndPreservesExistingEntries()
		{
			var existingEntry = new DailyWordEntry { id = "existing-entry" };
			var catalog = new DailyWordCatalog
			{
				entries = new[] { existingEntry },
				additions = new[] { "A1|p|check in|/tʃek ɪn/|зарегистрироваться" }
			};

			catalog.Expand();

			Assert.That(catalog.entries, Has.Length.EqualTo(2));
			Assert.That(catalog.entries[0], Is.SameAs(existingEntry));
			Assert.That(catalog.entries[1].id, Is.EqualTo("dailyword.a1.check-in"));
			Assert.That(catalog.entries[1].level, Is.EqualTo(DailyWordLevel.A1));
			Assert.That(catalog.entries[1].kind, Is.EqualTo(DailyWordKind.PhrasalVerb));
			Assert.That(catalog.entries[1].term, Is.EqualTo("check in"));
			Assert.That(catalog.entries[1].transcription, Is.EqualTo("/tʃek ɪn/"));
			Assert.That(catalog.entries[1].meaning, Is.EqualTo("зарегистрироваться"));
			Assert.That(catalog.additions, Is.Empty);
		}

		[Test]
		public void ExpandLeavesEntriesUnchangedWhenAdditionsAreNullOrEmpty()
		{
			var entries = new[] { new DailyWordEntry { id = "existing-entry" } };
			foreach (string[] additions in new[] { null, Array.Empty<string>() })
			{
				var catalog = new DailyWordCatalog { entries = entries, additions = additions };
				catalog.Expand();

				Assert.That(catalog.entries, Is.SameAs(entries));
				Assert.That(catalog.additions, Is.SameAs(additions));
			}
		}

		[Test]
		public void RouteLevelComesFromTheLastSavedUnitAndA0UsesA1Content()
		{
			var curriculum = new Curriculum
			{
				units = new[]
				{
					new Unit { id = "a0.hello", level = "A0" },
					new Unit { id = "a2.travel", level = "A2" }
				}
			};

			Assert.That(DailyWordLevel.FromProgress(new Profile { lastUnit = "a2.travel" }, curriculum),
				Is.EqualTo(DailyWordLevel.A2));
			Assert.That(DailyWordLevel.FromProgress(new Profile { lastUnit = "a0.hello" }, curriculum),
				Is.EqualTo(DailyWordLevel.A1));
			Assert.That(DailyWordLevel.FromProgress(new Profile(), curriculum), Is.EqualTo(DailyWordLevel.A1));
		}

		[Test]
		public void DateSelectionReturnsEveryLevelEntryBeforeCycling()
		{
			var catalog = LoadCatalog();
			var a1Entries = catalog.entries.Where(entry => entry.level == DailyWordLevel.A1).ToArray();
			var firstDate = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Local);
			var selected = new HashSet<string>(StringComparer.Ordinal);

			for (int day = 0; day < a1Entries.Length; day++)
				Assert.That(selected.Add(DailyWordSelector.ForDate(catalog, DailyWordLevel.A1, firstDate.AddDays(day)).id), Is.True);

			Assert.That(selected, Has.Count.EqualTo(a1Entries.Length));
			Assert.That(DailyWordSelector.ForDate(catalog, DailyWordLevel.A1, firstDate.AddDays(a1Entries.Length)).id,
				Is.EqualTo(DailyWordSelector.ForDate(catalog, DailyWordLevel.A1, firstDate).id));
			Assert.Throws<ArgumentException>(() => DailyWordSelector.ForDate(
				catalog,
				DailyWordLevel.A1,
				DateTime.SpecifyKind(firstDate, DateTimeKind.Utc)
			));
		}

		[Test]
		public void EnablingSchedulesLocalizedContentAtFutureLocalNoons()
		{
			var scheduler = new MemoryScheduler();
			var session = CreateSession(LoadCatalog(), scheduler);
			var now = new DateTime(2026, 1, 1, 11, 30, 0, DateTimeKind.Local);
			session.EnableAsync(
				DailyWordLevel.A1,
				now,
				level => "Слово дня · " + level,
				entry => entry.term + " " + entry.transcription + " — " + entry.meaning
			).GetAwaiter().GetResult();

			Assert.That(scheduler.PermissionRequests, Is.EqualTo(1));
			Assert.That(scheduler.Scheduled, Has.Count.EqualTo(DailyWordReminderSession.ScheduledDays));
			Assert.That(scheduler.Scheduled[0].fireTime,
				Is.EqualTo(new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Local)));
			Assert.That(scheduler.Scheduled[0].title, Is.EqualTo("Слово дня · A1"));
			var firstEntry = DailyWordSelector.ForDate(LoadCatalog(), DailyWordLevel.A1, scheduler.Scheduled[0].fireTime);
			Assert.That(scheduler.Scheduled[0].body,
				Is.EqualTo(firstEntry.term + " " + firstEntry.transcription + " — " + firstEntry.meaning));
			Assert.That(scheduler.Scheduled[0].id, Is.EqualTo(DailyWordReminderSession.FirstNotificationId));
			Assert.That(scheduler.Scheduled[1].fireTime.Hour, Is.EqualTo(12));
		}

		[Test]
		public void DeniedPermissionDoesNotScheduleNotifications()
		{
			var scheduler = new MemoryScheduler { HasNotificationPermission = false };
			var session = CreateSession(LoadCatalog(), scheduler);

			session.EnableAsync(
				DailyWordLevel.A1,
				new DateTime(2026, 1, 1, 11, 30, 0, DateTimeKind.Local),
				level => level,
				entry => entry.term
			).GetAwaiter().GetResult();

			Assert.That(scheduler.PermissionRequests, Is.EqualTo(1));
			Assert.That(scheduler.Scheduled, Is.Empty);
			Assert.That(scheduler.Cancelled, Has.Count.EqualTo(DailyWordReminderSession.ScheduledDays));
		}

		[Test]
		public void RefreshKeepsAnIdenticalScheduleAndMovesPastNoonToTomorrow()
		{
			var scheduler = new MemoryScheduler();
			var session = CreateSession(LoadCatalog(), scheduler);
			var now = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Local);
			session.EnableAsync(DailyWordLevel.A1, now, level => level, entry => entry.term).GetAwaiter().GetResult();
			int initialCancellationCount = scheduler.Cancelled.Count;

			session.RefreshAsync(true, DailyWordLevel.A1, now.AddMinutes(10), level => level, entry => entry.term)
				.GetAwaiter().GetResult();
			Assert.That(scheduler.Cancelled, Has.Count.EqualTo(initialCancellationCount));
			Assert.That(scheduler.Scheduled, Has.Count.EqualTo(DailyWordReminderSession.ScheduledDays));
			Assert.That(scheduler.Scheduled[0].fireTime,
				Is.EqualTo(new DateTime(2026, 1, 2, 12, 0, 0, DateTimeKind.Local)));

			session.RefreshAsync(true, DailyWordLevel.A2, now.AddDays(1), level => level, entry => entry.term)
				.GetAwaiter().GetResult();
			Assert.That(scheduler.Cancelled, Has.Count.EqualTo(initialCancellationCount + DailyWordReminderSession.ScheduledDays));
			Assert.That(scheduler.Scheduled, Has.Count.EqualTo(DailyWordReminderSession.ScheduledDays * 2));
			Assert.That(scheduler.Scheduled[DailyWordReminderSession.ScheduledDays].fireTime,
				Is.EqualTo(new DateTime(2026, 1, 3, 12, 0, 0, DateTimeKind.Local)));
		}

		[TestCase("catalog")]
		[TestCase("scheduler")]
		public void ReminderSessionConstructorRejectsNullRequiredDependencies(string argumentName)
		{
			DailyWordCatalog catalog = LoadCatalog();
			IDailyWordNotificationScheduler scheduler = new MemoryScheduler();
			switch (argumentName)
			{
				case "catalog":
					catalog = null;
					break;
				case "scheduler":
					scheduler = null;
					break;
			}

			var exception = Assert.Throws<ArgumentNullException>(() =>
				new DailyWordReminderSession(catalog, scheduler, ImmediateFrameAsync));

			Assert.That(exception.ParamName, Is.EqualTo(argumentName));
		}

		[Test]
		public void DisableAsyncCancelsScheduledNotifications()
		{
			var scheduler = new MemoryScheduler();
			var session = CreateSession(LoadCatalog(), scheduler);
			var now = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Local);
			session.EnableAsync(DailyWordLevel.A1, now, level => level, entry => entry.term).GetAwaiter().GetResult();
			int cancellationsBeforeDisable = scheduler.Cancelled.Count;

			session.DisableAsync().GetAwaiter().GetResult();

			Assert.That(scheduler.Cancelled.Count,
				Is.EqualTo(cancellationsBeforeDisable + DailyWordReminderSession.ScheduledDays));
			Assert.That(scheduler.Cancelled.Skip(cancellationsBeforeDisable).All(id =>
				id >= DailyWordReminderSession.FirstNotificationId &&
				id < DailyWordReminderSession.FirstNotificationId + DailyWordReminderSession.ScheduledDays), Is.True);
			Assert.That(scheduler.Scheduled, Has.Count.EqualTo(DailyWordReminderSession.ScheduledDays));
		}

		[Test]
		public void DisableAsyncClearsAnEmptyScheduleOnlyOnce()
		{
			var scheduler = new MemoryScheduler();
			var session = CreateSession(LoadCatalog(), scheduler);

			session.DisableAsync().GetAwaiter().GetResult();
			int cancellationsAfterFirstDisable = scheduler.Cancelled.Count;
			session.DisableAsync().GetAwaiter().GetResult();

			Assert.That(cancellationsAfterFirstDisable, Is.EqualTo(DailyWordReminderSession.ScheduledDays));
			Assert.That(scheduler.Cancelled.Count, Is.EqualTo(cancellationsAfterFirstDisable));
		}

		[Test]
		public void DisablingCancelsOnlyOwnedNotifications()
		{
			var scheduler = new MemoryScheduler();
			var session = CreateSession(LoadCatalog(), scheduler);
			var now = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Local);
			session.EnableAsync(DailyWordLevel.A1, now, level => level, entry => entry.term).GetAwaiter().GetResult();
			session.RefreshAsync(false, DailyWordLevel.A1, now, null, null).GetAwaiter().GetResult();

			Assert.That(scheduler.Scheduled, Has.Count.EqualTo(DailyWordReminderSession.ScheduledDays));
			Assert.That(scheduler.Cancelled, Has.Count.EqualTo(DailyWordReminderSession.ScheduledDays * 2));
			Assert.That(scheduler.Cancelled.All(id => id >= DailyWordReminderSession.FirstNotificationId &&
				id < DailyWordReminderSession.FirstNotificationId + DailyWordReminderSession.ScheduledDays), Is.True);
		}

		[Test]
		public void RefreshCancelsOnlyOwnedNotificationsWhenPermissionIsMissing()
		{
			var scheduler = new MemoryScheduler { HasNotificationPermission = false };
			var session = CreateSession(LoadCatalog(), scheduler);
			var now = new DateTime(2026, 1, 1, 13, 0, 0, DateTimeKind.Local);
			session.RefreshAsync(true, DailyWordLevel.A1, now, level => level, entry => entry.term).GetAwaiter()
				.GetResult();

			Assert.That(scheduler.Scheduled, Is.Empty);
			Assert.That(scheduler.PermissionRequests, Is.Zero);
			Assert.That(scheduler.Cancelled, Has.Count.EqualTo(DailyWordReminderSession.ScheduledDays));
			Assert.That(scheduler.Cancelled.All(id => id >= DailyWordReminderSession.FirstNotificationId &&
				id < DailyWordReminderSession.FirstNotificationId + DailyWordReminderSession.ScheduledDays), Is.True);
		}

		private static DailyWordCatalog LoadCatalog()
		{
			var resource = Resources.Load<TextAsset>("DailyWordCatalog");
			Assert.That(resource, Is.Not.Null);
			var vocabularyReference = Resources.Load<TextAsset>("VocabularyReference");
			Assert.That(vocabularyReference, Is.Not.Null);
			var catalog = JsonUtility.FromJson<DailyWordCatalog>(resource.text);
			catalog.Validate(JsonUtility.FromJson<VocabularyReference>(vocabularyReference.text));
			return catalog;
		}

		private static DailyWordReminderSession CreateSession(DailyWordCatalog catalog, MemoryScheduler scheduler) =>
			new(catalog, scheduler, ImmediateFrameAsync);

		private static async Awaitable ImmediateFrameAsync()
		{
			await Awaitable.MainThreadAsync();
		}

		private sealed class MemoryScheduler : IDailyWordNotificationScheduler
		{
			public bool IsSupported => true;
			public bool HasNotificationPermission = true;
			public int PermissionRequests;
			public readonly List<ScheduledNotification> Scheduled = new();
			public readonly List<int> Cancelled = new();

			bool IDailyWordNotificationScheduler.HasPermission => HasNotificationPermission;

			public async Awaitable RequestPermissionAsync()
			{
				PermissionRequests++;
				await Awaitable.MainThreadAsync();
			}

			public void Schedule(int id, string title, string body, DateTime fireTime) =>
				Scheduled.Add(new ScheduledNotification(id, title, body, fireTime));

			public void Cancel(int id) => Cancelled.Add(id);
		}

		private sealed class ScheduledNotification
		{
			public readonly int id;
			public readonly string title;
			public readonly string body;
			public readonly DateTime fireTime;

			public ScheduledNotification(int id, string title, string body, DateTime fireTime)
			{
				this.id = id;
				this.title = title;
				this.body = body;
				this.fireTime = fireTime;
			}
		}
	}
}