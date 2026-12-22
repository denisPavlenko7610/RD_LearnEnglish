using System;
using System.Collections.Generic;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class PictureVocabularyCatalog
	{
		public const string NatureTheme = "nature";
		public PictureVocabularyEntry[] entries;

		public void Validate()
		{
			if (entries == null || entries.Length == 0)
				throw new ArgumentException("Picture vocabulary catalog has no entries.");

			var ids = new HashSet<string>(StringComparer.Ordinal);
			foreach (var entry in entries)
			{
				if (entry == null ||
					!IsStableId(entry.id) ||
					!ids.Add(entry.id) ||
					!HasTrimmedText(entry.term) ||
					!HasTrimmedText(entry.meaning) ||
					(!string.IsNullOrEmpty(entry.image) && !IsStableId(entry.image)) ||
					(!Themes.IsKnown(entry.theme) && entry.theme != NatureTheme) ||
					entry.rank < 0)
				{
					throw new ArgumentException("Invalid or duplicate picture vocabulary entry " +
						(entry?.id ?? "<missing>") + ".");
				}
			}
		}

		private static bool IsStableId(string value)
		{
			if (string.IsNullOrWhiteSpace(value))
				return false;

			foreach (char character in value)
				if (character is not (>= 'a' and <= 'z' or >= '0' and <= '9' or '-'))
					return false;

			return true;
		}

		private static bool HasTrimmedText(string value) =>
			!string.IsNullOrWhiteSpace(value) && value == value.Trim();
	}

	[Serializable]
	public sealed class PictureVocabularyEntry
	{
		public string id;
		public string term;
		public string meaning;
		public string theme;
		public string image;
		public int rank;
	}
}