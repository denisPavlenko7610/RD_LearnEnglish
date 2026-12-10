using System;
using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	[Serializable]
	public sealed class ProfileSaveState
	{
		public Profile profile = new();
		public SessionCheckpoint checkpoint;
		public bool checkpointUnavailable;
	}

	public interface IProfileRepository
	{
		Awaitable<Profile> LoadAsync();
		Awaitable<ProfileSaveState> LoadStateAsync();
		Awaitable SaveAsync(Profile snapshot);
		Awaitable SaveAsync(Profile snapshot, SessionCheckpoint checkpoint);
		Awaitable DiscardUnavailableCheckpointAsync(Profile snapshot);
	}
}
