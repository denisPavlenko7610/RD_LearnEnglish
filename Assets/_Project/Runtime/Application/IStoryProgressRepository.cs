using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public interface IStoryProgressRepository
	{
		bool WritesBlocked { get; }
		Awaitable<StoryProgressDocument> LoadAsync();
		Awaitable SaveAsync(StoryProgressDocument snapshot);
	}
}