using System;
using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class DailyWordReminderSession
	{
		public const int ScheduledDays = 365;
		public const int FirstNotificationId = 41000;
		private const int OperationsPerFrame = 32;
		private readonly DailyWordCatalog _catalog;
		private readonly IDailyWordNotificationScheduler _scheduler;
		private readonly Func<Awaitable> _nextFrameAsync;
		private string _scheduledLevel;
		private string _scheduledTimeZoneId;
		private DateTime _scheduledFirstFireTime;
		private TimeSpan _scheduledOffset;
		private bool _scheduleActive;
		private bool _inactiveStateCleared;
		private bool _permissionRequestPending;
		private bool _scheduleOperationPending;

		public bool IsSupported => _scheduler.IsSupported;
		public bool HasPermission => _scheduler.HasPermission;
		public bool IsPermissionRequestPending => _permissionRequestPending;

		public DailyWordReminderSession(
			DailyWordCatalog catalog,
			IDailyWordNotificationScheduler scheduler,
			Func<Awaitable> nextFrameAsync = null
		)
		{
			_catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
			_catalog.Validate();
			_scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
			_nextFrameAsync = nextFrameAsync ?? (() => Awaitable.NextFrameAsync());
		}

		public async Awaitable EnableAsync(
			string level,
			DateTime localNow,
			Func<string, string> titleForLevel,
			Func<DailyWordEntry, string> bodyForEntry
		)
		{
			if (!_scheduler.IsSupported)
				return;

			await WaitForScheduleOperationAsync();
			_scheduleOperationPending = true;
			try
			{
				_permissionRequestPending = true;
				try
				{
					await _scheduler.RequestPermissionAsync();
				}
				finally
				{
					_permissionRequestPending = false;
				}

				if (!_scheduler.HasPermission)
				{
					await CancelScheduledNotificationsAsync();
					return;
				}

				await ScheduleAsync(level, localNow, titleForLevel, bodyForEntry);
			}
			finally
			{
				_scheduleOperationPending = false;
			}
		}

		public async Awaitable<bool> RefreshAsync(
			bool enabled,
			string level,
			DateTime localNow,
			Func<string, string> titleForLevel,
			Func<DailyWordEntry, string> bodyForEntry
		)
		{
			if (!_scheduler.IsSupported)
				return false;

			if (_permissionRequestPending || _scheduleOperationPending)
				return enabled && _scheduler.HasPermission;

			_scheduleOperationPending = true;
			try
			{
				if (!enabled || !_scheduler.HasPermission)
				{
					await CancelScheduledNotificationsAsync();
					return false;
				}

				await ScheduleAsync(level, localNow, titleForLevel, bodyForEntry);
				return true;
			}
			finally
			{
				_scheduleOperationPending = false;
			}
		}

		public async Awaitable DisableAsync()
		{
			if (!_scheduler.IsSupported)
				return;

			await WaitForScheduleOperationAsync();
			_scheduleOperationPending = true;
			try
			{
				await CancelScheduledNotificationsAsync();
			}
			finally
			{
				_scheduleOperationPending = false;
			}
		}

		private async Awaitable WaitForScheduleOperationAsync()
		{
			while (_scheduleOperationPending)
				await _nextFrameAsync();
		}

		private async Awaitable ScheduleAsync(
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

			await CancelScheduledNotificationsAsync();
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
				if ((day + 1) % OperationsPerFrame == 0)
					await _nextFrameAsync();
			}

			_scheduledLevel = level;
			_scheduledFirstFireTime = fireTime;
			_scheduledTimeZoneId = timeZoneId;
			_scheduledOffset = offset;
			_scheduleActive = true;
		}

		private async Awaitable CancelScheduledNotificationsAsync()
		{
			if (_inactiveStateCleared && !_scheduleActive)
				return;

			for (int day = 0; day < ScheduledDays; day++)
			{
				_scheduler.Cancel(FirstNotificationId + day);
				if ((day + 1) % OperationsPerFrame == 0)
					await _nextFrameAsync();
			}

			if (ScheduledDays % OperationsPerFrame != 0)
				await _nextFrameAsync();

			_scheduledLevel = null;
			_scheduledTimeZoneId = null;
			_scheduledFirstFireTime = default;
			_scheduledOffset = default;
			_scheduleActive = false;
			_inactiveStateCleared = true;
		}
	}
}