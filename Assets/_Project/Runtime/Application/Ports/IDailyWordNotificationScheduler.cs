using System;
using UnityEngine;

namespace LearnEnglish
{
	public interface IDailyWordNotificationScheduler
	{
		bool IsSupported { get; }
		bool HasPermission { get; }
		Awaitable RequestPermissionAsync();
		void Schedule(int id, string title, string body, DateTime fireTime);
		void Cancel(int id);
	}
}