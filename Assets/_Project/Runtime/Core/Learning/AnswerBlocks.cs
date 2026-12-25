using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace LearnEnglish.Core
{
	public sealed class AnswerBlocks
	{
		private const int ShortAnswerWords = 3;
		private const int ShortAnswerDistractors = 3;
		private const int MinimumSingleWordDistractors = 2;
		private const int SameInitialDistractors = 2;

		private enum WordShape
		{
			Plain,
			Name,
			Number,
			Pronoun
		}

		private AnswerBlocks(string[] words, string[] distractors)
		{
			Words = words;
			Distractors = distractors;
		}

		public string[] Words { get; }
		public string[] Distractors { get; }
		public string[] All => Words.Concat(Distractors).ToArray();

		public static AnswerBlocks For(Curriculum curriculum, Unit unit, Exercise exercise)
		{
			if (curriculum == null || unit == null || exercise == null || !string.IsNullOrEmpty(unit.personalEntryId))
				return null;
			if (exercise.HasTokens)
				return new AnswerBlocks(exercise.tokens, exercise.distractors ?? Array.Empty<string>());

			string[] words = exercise.answers[0].TrimEnd().TrimEnd('.', '!', '?')
				.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
			if (words.Length == 0)
				return null;

			string[] distractors = SelectDistractors(curriculum, unit, exercise, words);
			return words.Length == 1 && distractors.Length < MinimumSingleWordDistractors
				? new[] { "yes", "no" }.Contains(AnswerMatcher.Word(words[0])) && distractors.Length == 1
					? new AnswerBlocks(words, distractors)
					: null
				: new AnswerBlocks(Group(words), distractors);
		}

		public static bool IsAvailable(Curriculum curriculum, Unit unit, Exercise exercise)
		{
			if (curriculum == null || unit == null || exercise == null || !string.IsNullOrEmpty(unit.personalEntryId) ||
				(!exercise.HasTokens && exercise.answers is not { Length: > 0 }))
				return false;

			return exercise.HasTokens || exercise.answers[0].Trim().Any(char.IsWhiteSpace) ||
				For(curriculum, unit, exercise) != null;
		}

		private static string[] Group(string[] words)
		{
			if (words.Length <= Exercise.MaxTokens)
				return words;

			return Enumerable.Range(0, Exercise.MaxTokens).Select(index =>
			{
				int start = index * words.Length / Exercise.MaxTokens;
				int end = (index + 1) * words.Length / Exercise.MaxTokens;
				return string.Join(" ", words.Skip(start).Take(end - start));
			}).ToArray();
		}

		private static string[] SelectDistractors(Curriculum curriculum, Unit unit, Exercise exercise, string[] words)
		{
			string answer = AnswerMatcher.Word(words[0]);
			if (words.Length == 1 && answer is "yes" or "no")
				return new[] { MatchCase(answer == "yes" ? "no" : "yes", words[0]) };

			var used = new HashSet<string>(exercise.answers.SelectMany(AnswerMatcher.Words), StringComparer.Ordinal);
			var shape = words.Length == 1 ? ShapeOf(words[0]) : WordShape.Plain;
			if (shape == WordShape.Pronoun)
				shape = WordShape.Plain;
			int limit = words.Length <= ShortAnswerWords ? ShortAnswerDistractors : Exercise.MaxDistractors;
			var selected = new List<string>(limit);

			void Take(IEnumerable<string> candidates, int target)
			{
				if (selected.Count >= target)
					return;

				foreach (string candidate in candidates.OrderBy(word => StableOrder(exercise.id, word)))
				{
					if (selected.Count >= target)
						return;
					if (used.Add(AnswerMatcher.Word(candidate)))
						selected.Add(candidate);
				}
			}

			Take(WordsIn(ReadingText(exercise), shape), shape == WordShape.Plain ? 0 : limit);
			if (words.Length > 1 && QuotesTheAnswer(exercise, words))
				Take(WordsIn(ReadingText(exercise), WordShape.Plain), limit);
			if (shape == WordShape.Number)
			{
				Take(NearbyNumbers(words[0]), limit);
				return selected.ToArray();
			}

			string[] nearby = AnswerWords(unit, exercise, shape).ToArray();
			if (shape == WordShape.Plain && !string.IsNullOrEmpty(exercise.vocabularyTerm))
			{
				var vocabulary = nearby.Concat(LevelVocabulary(curriculum, unit, exercise));
				Take(vocabulary.Where(word => char.ToLowerInvariant(word[0]) == answer[0]), SameInitialDistractors);
			}
			Take(nearby, limit);
			Take(curriculum.units
				.Where(other => other != unit && other.level == unit.level && other.theme == unit.theme)
				.SelectMany(other => AnswerWords(other, exercise, shape)), limit);
			if (shape == WordShape.Name)
				Take(AnswerWords(unit, exercise, WordShape.Plain).Select(word => MatchCase(word, words[0])), limit);
			return selected.ToArray();
		}

		private static bool QuotesTheAnswer(Exercise exercise, string[] words)
		{
			var text = AnswerMatcher.Words(ReadingText(exercise).Replace('\n', ' ')).ToHashSet(StringComparer.Ordinal);
			return words.Count(word => text.Contains(AnswerMatcher.Word(word))) * 2 >= words.Length;
		}

		private static string ReadingText(Exercise exercise) =>
			string.Join("\n", exercise.context, exercise.dialogue, exercise.transcript);

		private static IEnumerable<string> LevelVocabulary(Curriculum curriculum, Unit unit, Exercise exercise) =>
			curriculum.units.Where(other => other.level == unit.level)
				.SelectMany(other => other.exercises)
				.Where(other => other.vocabularyKind == exercise.vocabularyKind &&
					other.vocabularyMeaning != exercise.vocabularyMeaning)
				.Select(other => other.vocabularyTerm)
				.Where(term => !string.IsNullOrWhiteSpace(term))
				.Select(term => term.Split(' ')[0])
				.Where(word => IsEnglish(word) && ShapeOf(word) == WordShape.Plain);

		private static IEnumerable<string> AnswerWords(Unit unit, Exercise exercise, WordShape shape) =>
			unit.exercises
				.Where(other => other != exercise && (string.IsNullOrEmpty(exercise.vocabularyMeaning) ||
					other.vocabularyMeaning != exercise.vocabularyMeaning))
				.SelectMany(other => WordsIn(other.answers[0], shape));

		private static IEnumerable<string> WordsIn(string text, WordShape shape)
		{
			string[] parts = text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
			for (int index = 0; index < parts.Length; index++)
			{
				string word = Regex.Replace(parts[index], @"^[^\p{L}\p{N}]+|[^\p{L}\p{N}]+$", string.Empty);
				if (word.Length == 0 || !IsEnglish(word))
					continue;

				bool startsSentence = parts.Length > 1 && (index == 0 ||
					parts[index - 1].TrimEnd('"', '”', '’', '»')[^1..].IndexOfAny(new[] { '.', '!', '?', ':' }) == 0);
				if (!startsSentence && ShapeOf(word) == shape)
					yield return word;
			}
		}

		private static bool IsEnglish(string word) =>
			word.Length > 0 && word.All(character => !char.IsLetter(character) || character < '\u0250');

		private static WordShape ShapeOf(string word)
		{
			if (word.Any(char.IsDigit))
				return WordShape.Number;

			if (word == "I" || word.StartsWith("I'", StringComparison.Ordinal) ||
				word.StartsWith("I’", StringComparison.Ordinal))
				return WordShape.Pronoun;

			return char.IsUpper(word[0]) ? WordShape.Name : WordShape.Plain;
		}

		private static IEnumerable<string> NearbyNumbers(string number)
		{
			int position = Array.FindLastIndex(number.ToCharArray(), char.IsDigit);
			int digit = number[position] - '0';
			for (int step = 1; step <= ShortAnswerDistractors; step++)
				yield return number.Substring(0, position) + (digit + step) % 10 + number.Substring(position + 1);
		}

		private static string MatchCase(string word, string example) =>
			char.IsUpper(example[0]) ? char.ToUpperInvariant(word[0]) + word.Substring(1) : word;

		private static uint StableOrder(string exerciseId, string word)
		{
			uint hash = 2166136261;
			foreach (char character in exerciseId + "|" + word)
				hash = unchecked((hash ^ character) * 16777619);
			return hash;
		}
	}
}
