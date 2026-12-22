using System;
using System.Collections.Generic;
using System.Linq;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class DailyWordCatalog
	{
		public const int MinimumTotalEntries = 1000;
		public const int MinimumWordsPerLevel = 175;
		public const int MinimumPhrasalVerbsPerLevel = 25;
		public DailyWordEntry[] entries;
		public string[] additions;

		public void Validate() => Validate(null);

		public void Validate(VocabularyReference vocabularyReference)
		{
			Expand(vocabularyReference);

			if (entries == null || entries.Length == 0)
				throw new ArgumentException("Daily word catalog has no entries.");

			var ids = new HashSet<string>(StringComparer.Ordinal);
			var terms = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			var countsByLevel = DailyWordLevel.All.ToDictionary(level => level, _ => new int[2], StringComparer.Ordinal);
			foreach (var entry in entries)
			{
				if (entry == null ||
					!DailyWordLevel.IsKnown(entry.level) ||
					!HasStableId(entry.id, entry.level) ||
					!ids.Add(entry.id) ||
					!DailyWordKind.IsKnown(entry.kind) ||
					string.IsNullOrWhiteSpace(entry.term) ||
					entry.term != entry.term.Trim() ||
					entry.term.Contains('\n') ||
					string.IsNullOrWhiteSpace(entry.transcription) ||
					entry.transcription[0] != '/' ||
					entry.transcription[entry.transcription.Length - 1] != '/' ||
					string.IsNullOrWhiteSpace(entry.meaning) ||
					entry.meaning != entry.meaning.Trim() ||
					!terms.Add(entry.level + ":" + entry.term))
					throw new ArgumentException("Invalid or duplicate daily word entry " + (entry?.id ?? "<missing>") + ".");

				countsByLevel[entry.level][entry.kind == DailyWordKind.Word ? 0 : 1]++;
			}

			if (entries.Length < MinimumTotalEntries)
				throw new ArgumentException("Daily word catalog does not meet its total inventory minimum.");

			foreach (var level in DailyWordLevel.All)
			{
				if (countsByLevel[level][0] < MinimumWordsPerLevel ||
					countsByLevel[level][1] < MinimumPhrasalVerbsPerLevel)
					throw new ArgumentException("Daily word level " + level + " does not meet its minimum inventory.");
			}
		}

		public void Expand()
		{
			Expand(null);
		}

		private void Expand(VocabularyReference vocabularyReference)
		{
			if (additions == null || additions.Length == 0)
				return;

			var existingEntries = entries ?? Array.Empty<DailyWordEntry>();
			var expandedEntries = new DailyWordEntry[existingEntries.Length + additions.Length];
			Array.Copy(existingEntries, expandedEntries, existingEntries.Length);
			for (int index = 0; index < additions.Length; index++)
			{
				var fields = additions[index]?.Split('|');
				if (fields == null || fields.Length is < 4 or > 5)
					throw new ArgumentException("Invalid compact daily word entry at index " + index + ".");

				string level = fields[0];
				string kind;
				string partOfSpeech = null;
				string term;
				string transcription;
				string meaning;
				if (fields[1] == "p")
				{
					if (fields.Length != 5)
						throw new ArgumentException("Invalid compact daily phrasal entry at index " + index + ".");

					kind = DailyWordKind.PhrasalVerb;
					term = fields[2];
					transcription = fields[3];
					meaning = fields[4];
				}
				else
				{
					partOfSpeech = fields[1] switch
					{
						"n" => "noun",
						"v" => "verb",
						"adj" => "adjective",
						"adv" => "adverb",
						"mod" => "modal auxiliary",
						_ => null
					};
					if (partOfSpeech == null)
						throw new ArgumentException("Unknown compact daily word part of speech at index " + index + ".");

					kind = DailyWordKind.Word;
					term = fields[2];
					transcription = fields[3];
					meaning = fields.Length == 5 ? fields[4] : string.Empty;
				}

				if (kind == DailyWordKind.Word)
				{
					var referenceEntry = vocabularyReference?.entries?.FirstOrDefault(entry =>
						entry != null &&
						entry.level == level &&
						entry.pos == partOfSpeech &&
						string.Equals(entry.term, term, StringComparison.OrdinalIgnoreCase) &&
						!string.IsNullOrWhiteSpace(entry.meaning)
					);
					if (referenceEntry == null)
						throw new ArgumentException("Daily word reference meaning is missing for " + level + ": " + term + ".");

					if (string.IsNullOrWhiteSpace(meaning))
					{
						meaning = referenceEntry.meaning.Split(',')[0]
							.Trim()
							.Replace("[[", string.Empty)
							.Replace("]]", string.Empty);
					}
				}

				string idTerm = term.ToLowerInvariant().Replace(' ', '-');
				expandedEntries[existingEntries.Length + index] = new DailyWordEntry
				{
					id = "dailyword." + level.ToLowerInvariant() + "." + idTerm,
					level = level,
					kind = kind,
					term = term,
					transcription = transcription,
					meaning = meaning
				};
			}

			entries = expandedEntries;
			additions = Array.Empty<string>();
		}

		private static bool HasStableId(string id, string level)
		{
			string prefix = "dailyword." + level.ToLowerInvariant() + ".";
			if (string.IsNullOrEmpty(id) || !id.StartsWith(prefix, StringComparison.Ordinal))
				return false;

			for (int index = prefix.Length; index < id.Length; index++)
			{
				char character = id[index];
				bool isLowercaseLetter = character is >= 'a' and <= 'z';
				bool isDigit = character is >= '0' and <= '9';
				if (!isLowercaseLetter && !isDigit && character != '.' && character != '-')
					return false;
			}

			return id.Length > prefix.Length && id[id.Length - 1] != '.' && id[id.Length - 1] != '-';
		}
	}

	[Serializable]
	public sealed class DailyWordEntry
	{
		public string id;
		public string level;
		public string kind;
		public string term;
		public string transcription;
		public string meaning;
	}

	public static class DailyWordKind
	{
		public const string Word = "word";
		public const string PhrasalVerb = "phrasal";

		public static bool IsKnown(string kind) => kind is Word or PhrasalVerb;
	}

	public static class DailyWordLevel
	{
		public const string A1 = "A1";
		public const string A2 = "A2";
		public const string B1 = "B1";
		public const string B2 = "B2";
		public const string C1 = "C1";

		public static string[] All => new[] { A1, A2, B1, B2, C1 };

		public static bool IsKnown(string level) => level != null && Array.IndexOf(All, level) >= 0;

		public static string FromProgress(Profile profile, Curriculum curriculum)
		{
			if (curriculum?.units == null || curriculum.units.Length == 0)
				return A1;

			var unit = !string.IsNullOrEmpty(profile?.lastUnit)
				? curriculum.units.FirstOrDefault(item => item != null && item.id == profile.lastUnit)
				: null;
			unit ??= curriculum.units.FirstOrDefault(item => item != null);
			return unit?.level == "A0" || !IsKnown(unit?.level) ? A1 : unit.level;
		}
	}

	public static class DailyWordSelector
	{
		private static readonly DateTime Epoch = new(2026, 1, 1);

		public static DailyWordEntry ForDate(DailyWordCatalog catalog, string level, DateTime localDate)
		{
			if (catalog == null)
				throw new ArgumentNullException(nameof(catalog));
			catalog.Expand();
			if (!DailyWordLevel.IsKnown(level))
				throw new ArgumentException("Unknown daily word level.", nameof(level));
			if (localDate.Kind == DateTimeKind.Utc)
				throw new ArgumentException("Daily word selection requires a local calendar date.", nameof(localDate));

			var entries = catalog.entries?.Where(entry => entry != null && entry.level == level).ToArray();
			if (entries == null || entries.Length == 0)
				throw new ArgumentException("Daily word catalog has no entries for level " + level + ".", nameof(catalog));

			int day = (localDate.Date - Epoch).Days;
			int index = day % entries.Length;
			if (index < 0)
				index += entries.Length;
			return entries[index];
		}
	}
}