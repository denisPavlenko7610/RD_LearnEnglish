using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LearnEnglish.Core
{
	public sealed class TopicSearch
	{
		private const int MinStemLength = 4;
		private const string RussianEndings = "аеёиоуыэюяйь";
		private readonly string[][][] _units;

		public TopicSearch(Curriculum curriculum, Func<string, string> themeName)
		{
			if (curriculum == null)
				throw new ArgumentNullException(nameof(curriculum));
			if (themeName == null)
				throw new ArgumentNullException(nameof(themeName));

			_units = curriculum.units.Select(unit => IndexUnit(unit, themeName)).ToArray();
		}

		public int[] Find(string query)
		{
			var stems = Words(query).Select(Stem).ToArray();
			if (stems.Length == 0)
				return Array.Empty<int>();

			return Enumerable.Range(0, _units.Length)
				.Select(index => (index, rank: Rank(_units[index], stems)))
				.Where(match => match.rank >= 0)
				.OrderBy(match => match.rank)
				.Select(match => match.index)
				.ToArray();
		}

		private static string[][] IndexUnit(Unit unit, Func<string, string> themeName)
		{
			string theme = string.IsNullOrEmpty(unit.theme) ? null : themeName(unit.theme);
			var details = new List<string> { unit.modelPhrase, unit.rule, unit.pattern, unit.mistake };
			details.AddRange(unit.canDo ?? Array.Empty<string>());
			foreach (var exercise in unit.exercises)
			{
				details.Add(exercise.vocabularyTerm);
				details.Add(exercise.vocabularyMeaning);
			}

			return new[]
			{
				IndexWords(unit.title),
				IndexWords(unit.goal, unit.cluster, unit.theme, theme, unit.track, unit.level),
				IndexWords(details.ToArray())
			};
		}

		private static string[] IndexWords(params string[] texts) =>
			texts.SelectMany(Words).Distinct(StringComparer.Ordinal).ToArray();

		private static int Rank(string[][] fields, string[] stems)
		{
			int worst = 0;
			foreach (string stem in stems)
			{
				int rank = Array.FindIndex(fields, words =>
					words.Any(word => word.StartsWith(stem, StringComparison.Ordinal)));
				if (rank < 0)
					return -1;

				worst = Math.Max(worst, rank);
			}

			return worst;
		}

		private static IEnumerable<string> Words(string text)
		{
			if (string.IsNullOrEmpty(text))
				yield break;

			var word = new StringBuilder();
			foreach (char character in text)
			{
				if (char.IsLetterOrDigit(character))
				{
					char lower = char.ToLowerInvariant(character);
					word.Append(lower == 'ё' ? 'е' : lower);
				}
				else if (character is not ('\'' or '’' or 'ʼ') && word.Length > 0)
				{
					yield return word.ToString();
					word.Clear();
				}
			}

			if (word.Length > 0)
				yield return word.ToString();
		}

		private static string Stem(string word)
		{
			int length = word.Length;
			while (length > MinStemLength && RussianEndings.IndexOf(word[length - 1]) >= 0)
				length--;

			if (length > MinStemLength && word[length - 1] == 's' && word[length - 2] != 's')
				length--;

			return word.Substring(0, length);
		}
	}
}
