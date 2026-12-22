using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public interface ILegacyProfileMigrationSource
	{
		Awaitable<Profile> LoadAsync();
		Awaitable EnsureBackupAsync();
	}
}