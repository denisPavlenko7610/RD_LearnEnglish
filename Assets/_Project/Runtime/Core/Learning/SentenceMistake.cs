using System;
using System.Linq;

namespace LearnEnglish.Core
{
	public sealed class SentenceMistake
	{
		private SentenceMistake(string[] words, int index, string fix)
		{
			Words = words;
			Index = index;
			Fix = fix;
		}

		public string[] Words { get; }
		public int Index { get; }
		public string Fix { get; }

		public static SentenceMistake For(Exercise exercise)
		{
			if (exercise == null || !exercise.HasFaulty || exercise.answers is not { Length: > 0 })
				return null;

			string[] words = Split(exercise.faulty);
			string[] corrected = Split(exercise.answers[0]);
			if (words.Length < 2 || words.Length > Exercise.MaxMistakeWords || words.Length != corrected.Length)
				return null;

			int[] differences = Enumerable.Range(0, words.Length)
				.Where(i => AnswerMatcher.Word(words[i]) != AnswerMatcher.Word(corrected[i]))
				.ToArray();
			if (differences.Length != 1)
				return null;

			return new SentenceMistake(words, differences[0], Trim(corrected[differences[0]]));
		}

		public string BareWord(int index) => Trim(Words[index]);

		public bool IsFixedBy(int index, string fix) =>
			index == Index && AnswerMatcher.Word((fix ?? string.Empty).Trim()) == AnswerMatcher.Word(Fix);

		public string Replace(int index, string fix) =>
			string.Join(" ", Words.Select((word, i) => i == index ? ReplaceWord(word, fix.Trim()) : word));

		public static string Instruction(Exercise exercise, string context)
		{
			if (exercise?.faulty == null || context == null ||
				!context.StartsWith(exercise.faulty, StringComparison.Ordinal))
				return context;

			return context.Substring(exercise.faulty.Length).Trim();
		}

		private static string ReplaceWord(string word, string fix)
		{
			string bare = Trim(word);
			return bare.Length == 0 ? fix : word.Replace(bare, fix);
		}

		private static string Trim(string word) => word.Trim('.', ',', '!', '?', ';', ':', '"', '“', '”');

		private static string[] Split(string value) =>
			(value ?? string.Empty).Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
	}
}
