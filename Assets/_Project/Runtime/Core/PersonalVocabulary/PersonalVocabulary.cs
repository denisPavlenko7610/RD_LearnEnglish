using System;
using System.Collections.Generic;
using System.Linq;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class PersonalVocabulary
	{
		public const int CurrentVersion = 1;
		public int version = CurrentVersion;
		public List<PersonalEntry> entries = new();

		public void Validate(SkillCatalog skillCatalog = null)
		{
			if (version != CurrentVersion || entries == null || entries.Any(entry => entry == null))
				throw new ArgumentException("Invalid personal vocabulary document.");

			var ids = new HashSet<string>(StringComparer.Ordinal);
			foreach (var entry in entries)
			{
				entry.Validate(skillCatalog);
				if (!ids.Add(entry.id))
					throw new ArgumentException("Duplicate personal entry ID " + entry.id + ".");
			}
		}

		public PersonalVocabulary Copy() => new()
		{
			version = version,
			entries = entries == null
				? null
				: entries.Select(entry => entry?.Copy()).ToList()
		};
	}
}