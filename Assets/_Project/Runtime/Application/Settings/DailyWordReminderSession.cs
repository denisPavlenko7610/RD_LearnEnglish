using System;
using LearnEnglish.Core;

namespace LearnEnglish
{
	public sealed class DailyWordReminderSession
	{
		public const int ScheduledDays = 365;
		public const int FirstNotificationId = 41000;
		private readonly DailyWordCatalog _catalog;
		private readonly IDailyWordNotificationScheduler _scheduler;
		private string _scheduledLevel;
		private string _scheduledTimeZoneId;
		private DateTime _scheduledFirstFireTime;
		private TimeSpan _scheduledOffset;
		private bool _scheduleActive;
		private bool _inactiveStateCleared;

		public bool IsSupported => _scheduler.IsSupported;

		public DailyWordReminderSession(DailyWordCatalog catalog, IDailyWordNotificationScheduler scheduler)
		{
			_catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
			_catalog.Validate();
			_scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
		}

		public void Enable(
			string level,
			DateTime localNow,
			Func<string, string> titleForLevel,
			Func<DailyWordEntry, string> bodyForEntry
		)
		{
			if (!_scheduler.IsSupported)
				return;

			_scheduler.RequestPermission();
			Schedule(level, localNow, titleForLevel, bodyForEntry);
		}

		public void Refresh(
			bool enabled,
			string level,
			DateTime localNow,
			Func<string, string> titleForLevel,
			Func<DailyWordEntry, string> bodyForEntry
		)
		{
			if (!_scheduler.IsSupported)
				return;

			if (!enabled || !_scheduler.HasPermission)
			{
				CancelScheduledNotifications();
				return;
			}

			Schedule(level, localNow, titleForLevel, bodyForEntry);
		}

		public void Disable()
		{
			if (_scheduler.IsSupported)
				CancelScheduledNotifications();
		}

		private void Schedule(
			string level,
			DateTime localNow,
			Func<string, string> titleForLevel,
			Func<DailyWordEntry, string> bodyForEntry
		)
		{
			if (!DailyWordLevel.IsKnown(level))
				throw new ArgumentException("Unknown daily word level.", nameof(level));
			if (localNow.Kind == DateTimeKind.Utc)
				throw new ArgumentException("Notification scheduling requires local time.", nameof(localNow));
			if (titleForLevel == null)
				throw new ArgumentNullException(nameof(titleForLevel));
			if (bodyForEntry == null)
				throw new ArgumentNullException(nameof(bodyForEntry));

			var fireTime = localNow.Date.AddHours(12);
			if (fireTime <= localNow)
				fireTime = fireTime.AddDays(1);
			string timeZoneId = TimeZoneInfo.Local.Id;
			TimeSpan offset = TimeZoneInfo.Local.GetUtcOffset(fireTime);
			if (_scheduleActive && _scheduledLevel == level && _scheduledFirstFireTime == fireTime &&
				_scheduledTimeZoneId == timeZoneId && _scheduledOffset == offset)
				return;

			CancelScheduledNotifications();
			_inactiveStateCleared = false;

			string title = titleForLevel(level);
			for (int day = 0; day < ScheduledDays; day++)
			{
				var notificationDate = fireTime.AddDays(day);
				var entry = DailyWordSelector.ForDate(_catalog, level, notificationDate);
				_scheduler.Schedule(
					FirstNotificationId + day,
					title,
					bodyForEntry(entry),
					notificationDate
				);
			}

			_scheduledLevel = level;
			_scheduledFirstFireTime = fireTime;
			_scheduledTimeZoneId = timeZoneId;
			_scheduledOffset = offset;
			_scheduleActive = true;
		}

		private void CancelScheduledNotifications()
		{
			if (_inactiveStateCleared && !_scheduleActive)
				return;

			for (int day = 0; day < ScheduledDays; day++)
				_scheduler.Cancel(FirstNotificationId + day);

			_scheduledLevel = null;
			_scheduledTimeZoneId = null;
			_scheduledFirstFireTime = default;
			_scheduledOffset = default;
			_scheduleActive = false;
			_inactiveStateCleared = true;
		}
	}
}