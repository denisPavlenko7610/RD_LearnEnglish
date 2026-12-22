using System;
using System.Collections.Generic;
using System.Linq;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class PersonalVocabularyExportDocument
	{
		public const int CurrentFormatVersion = 1;
		public int formatVersion = CurrentFormatVersion;
		public PersonalEntry[] entries = Array.Empty<PersonalEntry>();

		public void Validate(SkillCatalog skillCatalog = null)
		{
			if (formatVersion != CurrentFormatVersion || entries == null || entries.Any(entry => entry == null))
				throw new ArgumentException("Invalid personal vocabulary export document.");

			var ids = new HashSet<string>(StringComparer.Ordinal);
			foreach (var entry in entries)
			{
				entry.Validate(skillCatalog);
				if (!ids.Add(entry.id))
					throw new ArgumentException("Duplicate personal entry ID " + entry.id + ".");
			}
		}

		public PersonalVocabularyExportDocument Copy() => new()
		{
			formatVersion = formatVersion,
			entries = entries?.Select(entry => entry?.Copy()).ToArray()
		};
	}
}