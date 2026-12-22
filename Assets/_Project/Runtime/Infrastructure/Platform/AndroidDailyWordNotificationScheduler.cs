using System;
using UnityEngine;

#if UNITY_ANDROID && !UNITY_EDITOR
using Unity.Notifications.Android;
#endif

namespace LearnEnglish
{
	public sealed class AndroidDailyWordNotificationScheduler : IDailyWordNotificationScheduler
	{
		private const string ChannelId = "daily-word";
		private readonly string _channelName;
		private readonly string _channelDescription;
		private bool _channelRegistered;

		public bool IsSupported
		{
			get
			{
#if UNITY_ANDROID && !UNITY_EDITOR
				return true;
#else
				return false;
#endif
			}
		}

		public bool HasPermission
		{
			get
			{
#if UNITY_ANDROID && !UNITY_EDITOR
				return AndroidNotificationCenter.UserPermissionToPost == PermissionStatus.Allowed;
#else
				return false;
#endif
			}
		}

		public AndroidDailyWordNotificationScheduler(string channelName, string channelDescription)
		{
			_channelName = string.IsNullOrWhiteSpace(channelName)
				? throw new ArgumentException("Notification channel name is required.", nameof(channelName))
				: channelName;
			_channelDescription = string.IsNullOrWhiteSpace(channelDescription)
				? throw new ArgumentException("Notification channel description is required.", nameof(channelDescription))
				: channelDescription;
		}

		public async Awaitable RequestPermissionAsync()
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			var request = new PermissionRequest();
			while (request.Status == PermissionStatus.RequestPending)
				await Awaitable.NextFrameAsync();
#else
			await Awaitable.MainThreadAsync();
#endif
		}

		public void Schedule(int id, string title, string body, DateTime fireTime)
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			RegisterChannel();
			var notification = new AndroidNotification
			{
				Title = title,
				Text = body,
				FireTime = fireTime,
				ShouldAutoCancel = true
			};
			AndroidNotificationCenter.SendNotificationWithExplicitID(notification, ChannelId, id);
#endif
		}

		public void Cancel(int id)
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			AndroidNotificationCenter.CancelScheduledNotification(id);
#endif
		}

		private void RegisterChannel()
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			if (_channelRegistered)
				return;

			AndroidNotificationCenter.RegisterNotificationChannel(new AndroidNotificationChannel
			{
				Id = ChannelId,
				Name = _channelName,
				Description = _channelDescription,
				Importance = Importance.Default
			});
			_channelRegistered = true;
#endif
		}
	}
}