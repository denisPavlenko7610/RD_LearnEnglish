using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class ExerciseVariant
	{
		public string id;
		public string primarySkillId;
		public string[] exposureSkillIds;
		public string contextId;
		public string lessonId;
		public string mode;
		public int difficulty;
		public string stage;
		public int estimatedSeconds;
		public string[] answers;
		public string[] intentAlternatives;
		public string audioId;
		public string prompt;
		public string context;
		public string hint;
		public string explanation;
		public string alternateContext;
		public string alternateHint;
		public string alternateExplanation;
		public string[] options;
		public string[] tokens;
		public string[] distractors;
		public MatchPair[] pairs;
		public string dialogue;
		public string speechText;
		public string recordingVoice;
		public string vocabularyTerm;
		public string vocabularyMeaning;
		public string vocabularyKind;
		public string status;
		public string legacySenseId;
		public bool legacyTransferIntent;
		public bool isLegacy;

		public void Validate()
		{
			if (string.IsNullOrWhiteSpace(id) ||
				string.IsNullOrWhiteSpace(lessonId) ||
				!ExerciseMode.IsKnown(mode) ||
				string.IsNullOrWhiteSpace(prompt) ||
				string.IsNullOrWhiteSpace(context) ||
				string.IsNullOrWhiteSpace(hint) ||
				string.IsNullOrWhiteSpace(explanation) ||
				answers == null ||
				answers.Length == 0 ||
				answers.Any(string.IsNullOrWhiteSpace) ||
				!AreValidIntentAlternatives() ||
				!AreUniqueNonEmpty(exposureSkillIds) ||
				(!string.IsNullOrEmpty(stage) && !LessonStage.IsKnown(stage)))
				throw new ArgumentException("Invalid exercise variant.");

			ValidateMatchingPairs();

			if (!isLegacy &&
				(string.IsNullOrWhiteSpace(primarySkillId) ||
					!IsStableContextId(contextId) ||
					difficulty < 1 ||
					difficulty > 5 ||
					estimatedSeconds <= 0 ||
					!UnitStatus.IsKnown(status) ||
					(mode == ExerciseMode.Listening && string.IsNullOrWhiteSpace(audioId))))
				throw new ArgumentException("Invalid authored exercise variant metadata.");
		}

		private void ValidateMatchingPairs()
		{
			if (mode != ExerciseMode.Matching)
			{
				if (pairs is { Length: > 0 })
					throw new ArgumentException("Only matching variants may define pairs.");

				return;
			}

			if (pairs == null || pairs.Length < Exercise.MinPairs || pairs.Length > Exercise.MaxPairs)
				throw new ArgumentException("Invalid matching pairs for " + id + ".");

			var leftValues = new HashSet<string>(StringComparer.Ordinal);
			var rightValues = new HashSet<string>(StringComparer.Ordinal);
			var pairSkillIds = new HashSet<string>(StringComparer.Ordinal);
			foreach (var pair in pairs)
			{
				if (pair == null ||
					string.IsNullOrWhiteSpace(pair.left) ||
					string.IsNullOrWhiteSpace(pair.right) ||
					!leftValues.Add(AnswerMatcher.Normalize(pair.left)) ||
					!rightValues.Add(AnswerMatcher.Normalize(pair.right)) ||
					(!isLegacy && (string.IsNullOrWhiteSpace(pair.skillId) || !pairSkillIds.Add(pair.skillId))))
					throw new ArgumentException("Invalid matching pair mapping for " + id + ".");
			}

			if (!isLegacy && !pairSkillIds.Contains(primarySkillId))
				throw new ArgumentException("Matching variant " + id + " must map its primary skill to a pair.");
		}

		public bool IsNewContext(ICollection<string> knownContextIds)
		{
			if (!IsStableContextId(contextId) || knownContextIds == null || knownContextIds.Count == 0)
				return false;

			return !knownContextIds.Any(knownContextId =>
				string.Equals(contextId, knownContextId, StringComparison.Ordinal));
		}

		private static bool AreUniqueNonEmpty(string[] values)
		{
			if (values == null)
				return true;

			var uniqueValues = new HashSet<string>(StringComparer.Ordinal);
			foreach (var value in values)
			{
				if (string.IsNullOrWhiteSpace(value) || !uniqueValues.Add(value))
					return false;
			}

			return true;
		}

		private bool AreValidIntentAlternatives()
		{
			if (intentAlternatives == null || intentAlternatives.Length == 0)
				return true;

			if (mode != ExerciseMode.SelfCheck || intentAlternatives.Any(string.IsNullOrWhiteSpace))
				return false;

			var authoredExamples = new HashSet<string>(answers.Select(AnswerMatcher.Normalize), StringComparer.Ordinal);
			return intentAlternatives.All(alternative => authoredExamples.Add(AnswerMatcher.Normalize(alternative)));
		}

		public static bool IsStableContextId(string value)
		{
			if (string.IsNullOrEmpty(value) ||
				!IsLowercaseLetterOrDigit(value[0]) ||
				!IsLowercaseLetterOrDigit(value[value.Length - 1]))
				return false;

			for (int index = 0; index < value.Length; index++)
			{
				char character = value[index];
				if (!IsLowercaseLetterOrDigit(character) && character != '.' && character != '_' && character != '-')
					return false;
			}

			return true;
		}

		private static bool IsLowercaseLetterOrDigit(char character) =>
			character is >= 'a' and <= 'z' or >= '0' and <= '9';
	}

	[Serializable]
	public sealed class LessonDefinition
	{
		public string id;
		public string unitId;
		public string title;
		public string goal;
		public string introduction;
		public string modelPhrase;
		public string[] skillIds;
		public string missionId;
		public string level;
		public string theme;
		public int legacyLessonNumber;
		public bool isLegacy;
		public ExerciseVariant[] variants;

		public void Validate()
		{
			if (string.IsNullOrWhiteSpace(id) ||
				string.IsNullOrWhiteSpace(title) ||
				string.IsNullOrWhiteSpace(goal) ||
				Array.IndexOf(Curriculum.Levels, level) < 0 ||
				(!string.IsNullOrEmpty(theme) && !Themes.IsKnown(theme)) ||
				(!isLegacy && (!Themes.IsKnown(theme) || skillIds == null || skillIds.Length == 0)) ||
				(isLegacy && string.IsNullOrWhiteSpace(unitId)) ||
				!AreUniqueNonEmpty(skillIds) ||
				variants == null ||
				variants.Length == 0 ||
				variants.Any(variant => variant == null) ||
				variants.Select(variant => variant.id).Distinct(StringComparer.Ordinal).Count() != variants.Length)
				throw new ArgumentException("Invalid lesson definition.");

			foreach (var variant in variants)
			{
				variant.Validate();
				if (variant.lessonId != id)
					throw new ArgumentException("Exercise variant belongs to another lesson: " + variant.id);
				if (!isLegacy && !skillIds.Contains(variant.primarySkillId, StringComparer.Ordinal))
					throw new ArgumentException("Exercise variant " + variant.id + " references skill ID " +
						variant.primarySkillId + " outside lesson " + id + ".");

				if (!isLegacy && variant.mode == ExerciseMode.Matching)
				{
					foreach (var pair in variant.pairs)
					{
						if (!skillIds.Contains(pair.skillId, StringComparer.Ordinal))
							throw new ArgumentException("Matching variant " + variant.id + " references skill ID " +
								pair.skillId + " outside lesson " + id + ".");
					}
				}
			}
		}

		private static bool AreUniqueNonEmpty(string[] values)
		{
			if (values == null)
				return true;

			var uniqueValues = new HashSet<string>(StringComparer.Ordinal);
			foreach (var value in values)
			{
				if (string.IsNullOrWhiteSpace(value) || !uniqueValues.Add(value))
					return false;
			}

			return true;
		}
	}

	public static class ExerciseMode
	{
		public const string Recognition = "Recognition";
		public const string Assembly = "Assembly";
		public const string Matching = "Matching";
		public const string Listening = "Listening";
		public const string TypedRecall = "TypedRecall";
		public const string SelfCheck = "SelfCheck";

		public static bool IsKnown(string mode) =>
			mode is Recognition or Assembly or Matching or Listening or TypedRecall or SelfCheck;
	}

	public static class LegacyCurriculumAdapter
	{
		public static LessonDefinition[] Adapt(Curriculum curriculum)
		{
			if (curriculum == null)
				throw new ArgumentNullException(nameof(curriculum));

			curriculum.Validate();
			var lessons = new List<LessonDefinition>();
			foreach (var unit in curriculum.units)
			{
				int[] lessonNumbers = unit.exercises
					.Select(exercise => exercise.lesson)
					.Distinct()
					.OrderBy(lessonNumber => lessonNumber)
					.ToArray();

				foreach (int lessonNumber in lessonNumbers)
				{
					string lessonId = unit.id + ".lesson." + lessonNumber.ToString("D2", CultureInfo.InvariantCulture);
					var lesson = new LessonDefinition
					{
						id = lessonId,
						unitId = unit.id,
						title = unit.title,
						goal = GoalFor(unit, lessonNumber),
						introduction = unit.rule,
						modelPhrase = unit.modelPhrase,
						skillIds = Array.Empty<string>(),
						level = unit.level,
						theme = unit.theme,
						legacyLessonNumber = lessonNumber,
						isLegacy = true,
						variants = unit.exercises
							.Where(exercise => exercise.lesson == lessonNumber)
							.Select(exercise => AdaptExercise(exercise, lessonId, unit.status))
							.ToArray()
					};
					lesson.Validate();
					lessons.Add(lesson);
				}
			}

			return lessons.ToArray();
		}

		private static ExerciseVariant AdaptExercise(Exercise exercise, string lessonId, string status)
		{
			ReviewContext alternateReview = exercise.AlternateReview;
			return new ExerciseVariant
			{
				id = exercise.id,
				lessonId = lessonId,
				mode = ModeFor(exercise),
				answers = Copy(exercise.answers),
				prompt = exercise.prompt,
				context = exercise.context,
				hint = exercise.hint,
				explanation = exercise.explanation,
				alternateContext = alternateReview?.context,
				alternateHint = alternateReview?.hint,
				alternateExplanation = alternateReview?.explanation,
				options = Copy(exercise.options),
				tokens = Copy(exercise.tokens),
				distractors = Copy(exercise.distractors),
				pairs = Copy(exercise.pairs),
				dialogue = exercise.dialogue,
				speechText = exercise.speechText,
				audioId = exercise.audioId,
				recordingVoice = exercise.recordingVoice,
				vocabularyTerm = exercise.vocabularyTerm,
				vocabularyMeaning = exercise.vocabularyMeaning,
				vocabularyKind = exercise.vocabularyKind,
				stage = exercise.stage,
				status = status,
				legacySenseId = exercise.senseId,
				legacyTransferIntent = exercise.transfer,
				isLegacy = true
			};
		}

		private static string GoalFor(Unit unit, int lessonNumber)
		{
			if (lessonNumber > 0 && unit.canDo != null && lessonNumber <= unit.canDo.Length)
				return unit.canDo[lessonNumber - 1];

			return unit.goal;
		}

		private static string ModeFor(Exercise exercise)
		{
			if (exercise.HasPairs)
				return ExerciseMode.Matching;
			if (exercise.HasTokens)
				return ExerciseMode.Assembly;
			if (exercise.HasListeningPrompt)
				return ExerciseMode.Listening;
			if (exercise.options.Length > 0)
				return ExerciseMode.Recognition;

			return ExerciseMode.TypedRecall;
		}

		private static string[] Copy(string[] values) => values == null ? null : (string[])values.Clone();

		private static MatchPair[] Copy(MatchPair[] values)
		{
			if (values == null)
				return null;

			return values.Select(pair => pair == null
				? null
				: new MatchPair { left = pair.left, right = pair.right }).ToArray();
		}
	}
}