using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LearnEnglish.Core
{
	public static class PersonalVocabularyCurriculumBuilder
	{
		private const ulong FnvOffset = 14695981039346656037UL;
		private const ulong FnvPrime = 1099511628211UL;

		public static Unit[] Build(PersonalEntry[] entries)
		{
			if (entries == null)
				throw new ArgumentNullException(nameof(entries));

			var ids = new HashSet<string>(StringComparer.Ordinal);
			return entries
				.Select(entry =>
				{
					if (entry == null)
						throw new ArgumentException("Personal vocabulary contains a null entry.", nameof(entries));

					entry.Validate();
					if (!ids.Add(entry.id))
						throw new ArgumentException("Personal vocabulary contains duplicate entry ID " + entry.id + ".", nameof(entries));

					return entry.Copy();
				})
				.OrderBy(entry => entry.id, StringComparer.Ordinal)
				.Select(BuildUnit)
				.ToArray();
		}

		public static string ContentVersion(PersonalEntry[] entries)
		{
			if (entries == null)
				throw new ArgumentNullException(nameof(entries));
			if (entries.Length == 0)
				return string.Empty;
			foreach (var entry in entries)
			{
				if (entry == null)
					throw new ArgumentException("Personal vocabulary contains a null entry.", nameof(entries));
			}

			ulong hash = FnvOffset;
			foreach (var entry in entries.OrderBy(entry => entry.id, StringComparer.Ordinal))
			{
				hash = Add(hash, entry.id);
				hash = Add(hash, entry.term);
				hash = Add(hash, entry.meaning);
				hash = Add(hash, entry.example);
				hash = Add(hash, entry.sourceNote);
			}

			return "personal-vocabulary-v1-" + hash.ToString("x16", CultureInfo.InvariantCulture);
		}

		public static string UnitId(string entryId) => "personal-vocabulary." + Token(entryId);

		public static string ExerciseId(string entryId, bool meaningToTerm) =>
			"personal-vocabulary." + Token(entryId) + (meaningToTerm ? ".meaning-to-term" : ".term-to-meaning");

		private static Unit BuildUnit(PersonalEntry entry)
		{
			string context = FirstNonEmptyOptional(entry.example, entry.sourceNote);
			return new Unit
			{
				id = UnitId(entry.id),
				personalEntryId = entry.id,
				level = "A0",
				theme = "ideas",
				status = string.Empty,
				title = entry.term,
				goal = entry.meaning,
				rule = "Recall this personal entry.",
				exercises = new[]
				{
					CreateExercise(
						ExerciseId(entry.id, true),
						entry.meaning,
						context,
						entry.term,
						FirstNonEmpty(entry.example, entry.sourceNote, entry.meaning),
						entry.meaning
					),
					CreateExercise(
						ExerciseId(entry.id, false),
						entry.term,
						context,
						entry.meaning,
						FirstNonEmpty(entry.example, entry.sourceNote, entry.term),
						entry.meaning
					)
				}
			};
		}

		private static Exercise CreateExercise(
			string id,
			string prompt,
			string context,
			string answer,
			string hint,
			string explanation
		) => new()
		{
			id = id,
			prompt = prompt,
			context = context,
			answers = new[] { answer },
			options = Array.Empty<string>(),
			tokens = Array.Empty<string>(),
			dialogue = string.Empty,
			hint = hint,
			explanation = explanation,
			lesson = 1,
			stage = LessonStage.Recall
		};

		private static string FirstNonEmpty(params string[] values) =>
			values.First(value => !string.IsNullOrWhiteSpace(value));

		private static string FirstNonEmptyOptional(params string[] values) =>
			values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value)) ?? string.Empty;

		private static string Token(string value)
		{
			if (string.IsNullOrWhiteSpace(value))
				throw new ArgumentException("Personal entry ID is required.", nameof(value));

			ulong hash = Add(FnvOffset, value);
			return hash.ToString("x16", CultureInfo.InvariantCulture);
		}

		private static ulong Add(ulong hash, string value)
		{
			unchecked
			{
				foreach (char character in value ?? string.Empty)
				{
					hash ^= character;
					hash *= FnvPrime;
				}

				hash ^= 0xffff;
				return hash * FnvPrime;
			}
		}
	}
}