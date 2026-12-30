using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace LearnEnglish.Core
{
	public sealed class GappedText
	{
		public const int MinGaps = 3;
		public const int MaxGaps = 5;
		public const int MaxDistractors = 2;
		public const int MaxBankWords = MaxGaps + MaxDistractors;
		private const string WordCharacter = @"[\p{L}\p{N}'\u2019-]";
		private readonly string[] _parts;

		private GappedText(string[] parts, string[] words, string[] bank)
		{
			_parts = parts;
			Words = words;
			Bank = bank;
		}

		public string[] Words { get; }
		public string[] Bank { get; }

		public static GappedText For(Exercise exercise)
		{
			if (exercise == null || !exercise.HasGaps || !exercise.HasTranscript)
				return null;

			string[] words = exercise.gaps;
			string[] distractors = exercise.gapDistractors ?? Array.Empty<string>();
			string[] bank = words.Concat(distractors).ToArray();
			if (words.Length < MinGaps || words.Length > MaxGaps || distractors.Length > MaxDistractors ||
				bank.Any(word => string.IsNullOrEmpty(word) || word.Any(char.IsWhiteSpace) ||
					AnswerMatcher.Word(word) != word) ||
				bank.Distinct(StringComparer.Ordinal).Count() != bank.Length)
				return null;

			var parts = new string[words.Length + 1];
			int position = 0;
			for (int index = 0; index < words.Length; index++)
			{
				var matches = Regex.Matches(
					exercise.transcript,
					"(?<!" + WordCharacter + ")" + Regex.Escape(words[index]) + "(?!" + WordCharacter + ")",
					RegexOptions.IgnoreCase | RegexOptions.CultureInvariant
				);
				if (matches.Count != 1 || matches[0].Value != words[index] || matches[0].Index < position)
					return null;

				parts[index] = exercise.transcript.Substring(position, matches[0].Index - position);
				position = matches[0].Index + matches[0].Length;
			}

			parts[^1] = exercise.transcript.Substring(position);
			return new GappedText(parts, words, bank);
		}

		public bool IsComplete(IReadOnlyList<string> placed) =>
			placed != null && placed.Count == Words.Length && placed.All(word => Bank.Contains(word)) &&
			placed.Distinct(StringComparer.Ordinal).Count() == placed.Count;

		public bool IsCorrect(IReadOnlyList<string> placed) => placed != null && placed.SequenceEqual(Words);

		public string Compose(Func<string, string> text, Func<int, string> gap)
		{
			var result = new StringBuilder(text(_parts[0]));
			for (int index = 0; index < Words.Length; index++)
				result.Append(gap(index)).Append(text(_parts[index + 1]));
			return result.ToString();
		}
	}
}
