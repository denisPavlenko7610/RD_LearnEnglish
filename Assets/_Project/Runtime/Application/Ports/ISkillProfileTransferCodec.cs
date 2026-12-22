using LearnEnglish.Core;

namespace LearnEnglish
{
	public interface ISkillProfileTransferCodec
	{
		string Serialize(SkillProfileExportDocument document);
		SkillProfileExportDocument Deserialize(string json);
		bool ProfilesMatch(SkillProfile left, SkillProfile right);
	}
}