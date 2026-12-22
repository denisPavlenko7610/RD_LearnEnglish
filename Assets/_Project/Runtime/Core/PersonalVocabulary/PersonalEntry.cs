using System;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class PersonalEntry
	{
		public string id;
		public string term;
		public string meaning;
		public string example;
		public string sourceNote;
		public string skillId;
		public string createdUtc;
		public bool favorite;

		public void Validate(SkillCatalog skillCatalog = null)
		{
			if (string.IsNullOrWhiteSpace(id) || id != id.Trim() ||
				string.IsNullOrWhiteSpace(term) || term != term.Trim() ||
				string.IsNullOrWhiteSpace(meaning) || meaning != meaning.Trim() ||
				!IsOptionalTextValid(example) ||
				!IsOptionalTextValid(sourceNote) ||
				(!string.IsNullOrEmpty(skillId) && (skillId != skillId.Trim() ||
					(skillCatalog != null && skillCatalog.Find(skillId) == null))) ||
				!UtcTimestamp.TryParse(createdUtc, out _))
				throw new ArgumentException("Invalid personal entry " + (id ?? "<missing>") + ".");
		}

		public PersonalEntry Copy() => (PersonalEntry)MemberwiseClone();

		private static bool IsOptionalTextValid(string value) =>
			string.IsNullOrEmpty(value) || value == value.Trim();
	}
}