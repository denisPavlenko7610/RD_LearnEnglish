using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public interface IAdventureProgressRepository
	{
		bool WritesBlocked { get; }
		Awaitable<AdventureProgressDocument> LoadAsync();
		Awaitable SaveAsync(AdventureProgressDocument snapshot);
	}
}
