using System;
using System.IO;
using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class SkillProfileTransferCodec : ISkillProfileTransferCodec
	{
		public string Serialize(SkillProfileExportDocument document)
		{
			if (document == null)
				throw new ArgumentNullException(nameof(document));

			var detached = document.Copy();
			detached.Normalize();
			detached.Validate();
			return JsonUtility.ToJson(detached, true);
		}

		public SkillProfileExportDocument Deserialize(string json)
		{
			if (string.IsNullOrWhiteSpace(json))
				throw new InvalidDataException("Profile export JSON cannot be empty.");

			SkillProfileExportDocument document;
			try
			{
				document = JsonUtility.FromJson<SkillProfileExportDocument>(json);
			}
			catch (ArgumentException error)
			{
				throw new InvalidDataException("Profile export is not valid JSON.", error);
			}

			if (document == null)
				throw new InvalidDataException("Profile export JSON has no document.");

			try
			{
				document.Normalize();
				document.Validate();
				return document.Copy();
			}
			catch (ArgumentException error)
			{
				throw new InvalidDataException("Profile export has an unsupported version or invalid profile data.", error);
			}
		}

		public bool ProfilesMatch(SkillProfile left, SkillProfile right)
		{
			if (left == null || right == null)
				return false;

			var leftCopy = left.Copy();
			leftCopy.Normalize();
			leftCopy.Validate();
			var rightCopy = right.Copy();
			rightCopy.Normalize();
			rightCopy.Validate();
			return JsonUtility.ToJson(leftCopy) == JsonUtility.ToJson(rightCopy);
		}
	}
}