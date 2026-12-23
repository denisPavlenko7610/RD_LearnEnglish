using System;
using System.Collections.Generic;
using System.Linq;

namespace LearnEnglish.Core
{
	public readonly struct AnswerWord
	{
		public string Text { get; }
		public bool Differs { get; }

		public AnswerWord(string text, bool differs)
		{
			Text = text;
			Differs = differs;
		}
	}

	public sealed class AnswerDifference
	{
		public IReadOnlyList<AnswerWord> Given { get; }
		public IReadOnlyList<AnswerWord> Expected { get; }

		private AnswerDifference(IReadOnlyList<AnswerWord> given, IReadOnlyList<AnswerWord> expected)
		{
			Given = given;
			Expected = expected;
		}

		public static AnswerDifference Compare(string given, string[] answers)
		{
			if (answers == null || answers.Length == 0)
				throw new ArgumentException("At least one authored answer is required.", nameof(answers));

			string[] givenWords = Split(given);
			string[] closest = null;
			int[,] closestLengths = null;
			int closestDistance = int.MaxValue;
			foreach (string answer in answers)
			{
				string[] words = Split(answer);
				int[,] lengths = CommonLengths(givenWords, words);
				int distance = givenWords.Length + words.Length - 2 * lengths[0, 0];
				if (distance >= closestDistance)
					continue;

				closest = words;
				closestLengths = lengths;
				closestDistance = distance;
			}

			return Mark(givenWords, closest, closestLengths);
		}

		private static AnswerDifference Mark(string[] given, string[] expected, int[,] lengths)
		{
			bool hasCommonWords = lengths[0, 0] > 0;
			bool[] givenMatched = new bool[given.Length];
			bool[] expectedMatched = new bool[expected.Length];
			int i = 0;
			int j = 0;
			while (i < given.Length && j < expected.Length)
			{
				if (AnswerMatcher.Normalize(given[i]) == AnswerMatcher.Normalize(expected[j]))
				{
					givenMatched[i++] = true;
					expectedMatched[j++] = true;
				}
				else if (lengths[i + 1, j] >= lengths[i, j + 1])
					i++;
				else
					j++;
			}

			return new AnswerDifference(
				given.Select((word, index) => new AnswerWord(word, hasCommonWords && !givenMatched[index])).ToArray(),
				expected.Select((word, index) => new AnswerWord(word, hasCommonWords && !expectedMatched[index])).ToArray()
			);
		}

		private static int[,] CommonLengths(string[] left, string[] right)
		{
			var lengths = new int[left.Length + 1, right.Length + 1];
			for (int i = left.Length - 1; i >= 0; i--)
				for (int j = right.Length - 1; j >= 0; j--)
					lengths[i, j] = AnswerMatcher.Normalize(left[i]) == AnswerMatcher.Normalize(right[j])
						? lengths[i + 1, j + 1] + 1
						: Math.Max(lengths[i + 1, j], lengths[i, j + 1]);
			return lengths;
		}

		private static string[] Split(string value) =>
			(value ?? string.Empty).Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
	}
}
