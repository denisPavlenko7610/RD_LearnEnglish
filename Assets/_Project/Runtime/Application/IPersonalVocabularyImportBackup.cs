using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public interface IPersonalVocabularyImportBackup
	{
		Awaitable<string> CreateVerifiedBackupAsync(PersonalVocabulary snapshot);
	}
}