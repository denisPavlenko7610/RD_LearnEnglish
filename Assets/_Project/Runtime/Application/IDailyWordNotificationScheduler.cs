using System;

namespace LearnEnglish
{
	public interface IDailyWordNotificationScheduler
	{
		bool IsSupported { get; }
		bool HasPermission { get; }
		void RequestPermission();
		void Schedule(int id, string title, string body, DateTime fireTime);
		void Cancel(int id);
	}
}