using System;
using System.IO;
using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class PersonalVocabularyTransferCodec : IPersonalVocabularyTransferCodec
	{
		private readonly SkillCatalog _skillCatalog;

		public PersonalVocabularyTransferCodec(SkillCatalog skillCatalog = null)
		{
			_skillCatalog = skillCatalog;
		}

		public string Serialize(PersonalVocabularyExportDocument document)
		{
			if (document == null)
				throw new ArgumentNullException(nameof(document));

			var detached = document.Copy();
			detached.Validate(_skillCatalog);
			return JsonUtility.ToJson(detached, true);
		}

		public PersonalVocabularyExportDocument Deserialize(string json)
		{
			if (string.IsNullOrWhiteSpace(json))
				throw new InvalidDataException("Personal vocabulary export JSON cannot be empty.");

			PersonalVocabularyExportDocument document;
			try
			{
				document = JsonUtility.FromJson<PersonalVocabularyExportDocument>(json);
			}
			catch (ArgumentException error)
			{
				throw new InvalidDataException("Personal vocabulary export is not valid JSON.", error);
			}

			if (document == null)
				throw new InvalidDataException("Personal vocabulary export JSON has no document.");

			try
			{
				document.Validate(_skillCatalog);
				return document.Copy();
			}
			catch (ArgumentException error)
			{
				throw new InvalidDataException("Personal vocabulary export has an unsupported version or invalid entries.", error);
			}
		}

		public bool VocabulariesMatch(PersonalVocabulary left, PersonalVocabulary right)
		{
			if (left == null || right == null)
				return false;

			var leftCopy = left.Copy();
			leftCopy.Validate(_skillCatalog);
			var rightCopy = right.Copy();
			rightCopy.Validate(_skillCatalog);
			return JsonUtility.ToJson(leftCopy) == JsonUtility.ToJson(rightCopy);
		}
	}
}