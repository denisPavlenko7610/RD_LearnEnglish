using LearnEnglish.Core;

namespace LearnEnglish
{
	public interface IPersonalVocabularyTransferCodec
	{
		string Serialize(PersonalVocabularyExportDocument document);
		PersonalVocabularyExportDocument Deserialize(string json);
		bool VocabulariesMatch(PersonalVocabulary left, PersonalVocabulary right);
	}
}