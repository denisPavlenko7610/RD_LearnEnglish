using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public interface ISettingsRepository
	{
		bool WritesBlocked { get; }
		Awaitable<AppSettings> LoadAsync();
		Awaitable SaveAsync(AppSettings snapshot);
	}
}
