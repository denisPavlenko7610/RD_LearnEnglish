using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public interface ISkillProfileRepository
	{
		Awaitable<bool> ExistsAsync();
		Awaitable<SkillProfile> LoadAsync();
		Awaitable SaveAsync(SkillProfile snapshot);
	}

	public interface ISkillProfileCheckpointRepository : ISkillProfileRepository
	{
		bool CheckpointUnavailable { get; }
		Awaitable DiscardUnavailableCheckpointAsync(SkillProfile snapshot);
	}
}