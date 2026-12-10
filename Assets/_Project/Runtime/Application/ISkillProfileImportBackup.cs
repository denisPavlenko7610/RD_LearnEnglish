using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public interface ISkillProfileImportBackup
	{
		Awaitable CreateVerifiedBackupAsync(SkillProfile profile);
	}
}