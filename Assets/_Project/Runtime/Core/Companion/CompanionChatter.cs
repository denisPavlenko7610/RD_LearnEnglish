using System;
using System.Collections.Generic;
using System.Linq;

namespace LearnEnglish.Core
{
	public static class CompanionChatter
	{
		private const int ShortestClue = 3;

		public static bool IsPlain(string line) => !EnglishWords(line).Any();

		public static bool SharesWord(string line, IEnumerable<string> cardTexts)
		{
			var card = cardTexts.SelectMany(EnglishWords).ToHashSet(StringComparer.OrdinalIgnoreCase);
			return EnglishWords(line).Any(word => card.Any(other => IsSameWord(word, other)));
		}

		public static IEnumerable<string> CardTexts(Exercise exercise)
		{
			var texts = new List<string>
			{
				exercise.prompt, exercise.context, exercise.dialogue, exercise.transcript, exercise.vocabularyTerm,
				exercise.reviewContext?.context
			};
			texts.AddRange(exercise.answers ?? Array.Empty<string>());
			texts.AddRange(exercise.options ?? Array.Empty<string>());
			texts.AddRange(exercise.tokens ?? Array.Empty<string>());
			texts.AddRange(exercise.distractors ?? Array.Empty<string>());
			texts.AddRange(exercise.gapDistractors ?? Array.Empty<string>());
			foreach (var pair in exercise.pairs ?? Array.Empty<MatchPair>())
			{
				texts.Add(pair.left);
				texts.Add(pair.right);
			}

			return texts;
		}

		private static bool IsSameWord(string first, string second)
		{
			if (string.Equals(first, second, StringComparison.OrdinalIgnoreCase))
				return true;
			if (Math.Min(first.Length, second.Length) < ShortestClue)
				return false;

			return first.StartsWith(second, StringComparison.OrdinalIgnoreCase) ||
				second.StartsWith(first, StringComparison.OrdinalIgnoreCase);
		}

		private static IEnumerable<string> EnglishWords(string text)
		{
			int start = -1;
			for (int index = 0; index <= (text?.Length ?? 0); index++)
			{
				bool letter = index < text?.Length && IsLatin(text[index]);
				if (letter && start < 0)
					start = index;
				if (letter || start < 0)
					continue;

				yield return text.Substring(start, index - start);
				start = -1;
			}
		}

		private static bool IsLatin(char letter) => letter is >= 'a' and <= 'z' or >= 'A' and <= 'Z';
	}
}
