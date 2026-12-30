using System;
using System.Collections.Generic;
using System.Linq;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class Curriculum
	{
		public static readonly string[] Levels = { "A0", "A1", "A2", "B1", "B2", "C1" };
		public Unit[] units;
		public PlacementItem[] placement;
		public PlacementProbeItem[] placementProbes;
		[NonSerialized] public VocabularyReference vocabularyReference;
		[NonSerialized] private Unit[] _personalUnits = Array.Empty<Unit>();
		[NonSerialized] private PersonalEntry[] _personalEntries = Array.Empty<PersonalEntry>();
		[NonSerialized] private Unit[] _indexedUnits;
		[NonSerialized] private Dictionary<string, Unit> _unitsById;
		[NonSerialized] private Dictionary<string, Unit> _unitsByExercise;
		public IEnumerable<Unit> PlanningUnits => units.Concat(_personalUnits ?? Array.Empty<Unit>());
		public IEnumerable<Exercise> Exercises => PlanningUnits.SelectMany(x => x.exercises);
		public bool HasPlacement => placement != null && placement.Length > 0;

		public string PersonalEntryVersion(string entryId) => string.IsNullOrEmpty(entryId)
			? string.Empty
			: PersonalVocabularyCurriculumBuilder.ContentVersion(
				(_personalEntries ?? Array.Empty<PersonalEntry>()).Where(entry => entry.id == entryId).ToArray());

		public bool HasCurrentPersonalEntry(SessionStep step)
		{
			string version = PersonalEntryVersion(step.personalEntryId);
			return step.source == SessionPlanner.PersonalVocabularySource
				? version.Length > 0 && step.personalEntryVersion == version
				: string.IsNullOrEmpty(step.personalEntryVersion);
		}

		public void SetPersonalVocabularyEntries(PersonalEntry[] entries)
		{
			if (entries == null)
				throw new ArgumentNullException(nameof(entries));

			var personalUnits = PersonalVocabularyCurriculumBuilder.Build(entries);
			var unitIds = new HashSet<string>(units.Select(unit => unit.id), StringComparer.Ordinal);
			var exerciseIds = new HashSet<string>(units.SelectMany(unit => unit.exercises).Select(exercise => exercise.id),
				StringComparer.Ordinal);
			foreach (var unit in personalUnits)
			{
				if (!unitIds.Add(unit.id))
					throw new ArgumentException("Personal vocabulary unit ID conflicts with the curriculum.", nameof(entries));

				foreach (var exercise in unit.exercises)
				{
					if (!exerciseIds.Add(exercise.id))
						throw new ArgumentException("Personal vocabulary exercise ID conflicts with the curriculum.", nameof(entries));
				}
			}

			_personalUnits = personalUnits;
			_personalEntries = entries.Select(entry => entry.Copy()).ToArray();
			_indexedUnits = null;
		}

		public void Validate()
		{
			if (units == null || units.Length == 0)
				throw new ArgumentException("Curriculum has no units.");

			var unitIds = new HashSet<string>();
			var exerciseIds = new HashSet<string>();
			var senseIds = new HashSet<string>();
			foreach (var unit in units)
			{
				if (unit == null ||
					string.IsNullOrWhiteSpace(unit.id) ||
					!unitIds.Add(unit.id) ||
					Array.IndexOf(Levels, unit.level) < 0 ||
					(!string.IsNullOrEmpty(unit.track) &&
						unit.track != Unit.WordTrack &&
						unit.track != Unit.PhrasalTrack) ||
					(!string.IsNullOrEmpty(unit.status) && !UnitStatus.IsKnown(unit.status)) ||
					(unit.cluster != null && unit.cluster.Length > 0 && string.IsNullOrWhiteSpace(unit.cluster)) ||
					(!string.IsNullOrEmpty(unit.theme) && !Themes.IsKnown(unit.theme)) ||
					(unit.descriptors != null && unit.descriptors.Any(string.IsNullOrWhiteSpace)) ||
					string.IsNullOrWhiteSpace(unit.title) ||
					string.IsNullOrWhiteSpace(unit.goal) ||
					string.IsNullOrWhiteSpace(unit.rule) ||
					unit.exercises == null ||
					unit.exercises.Length == 0 ||
					(unit.canDo != null &&
						unit.canDo.Length > 0 &&
						(unit.canDo.Length != unit.LessonCount || unit.canDo.Any(string.IsNullOrWhiteSpace))))
					throw new ArgumentException("Invalid or duplicate curriculum unit.");

				foreach (var exercise in unit.exercises)
				{
					if (exercise == null ||
						string.IsNullOrWhiteSpace(exercise.id) ||
						!exerciseIds.Add(exercise.id) ||
						string.IsNullOrWhiteSpace(exercise.prompt) ||
						string.IsNullOrWhiteSpace(exercise.context) ||
						string.IsNullOrWhiteSpace(exercise.hint) ||
						string.IsNullOrWhiteSpace(exercise.explanation) ||
						exercise.answers == null ||
						exercise.answers.Length == 0 ||
						exercise.answers.Any(string.IsNullOrWhiteSpace) ||
						exercise.options == null ||
						exercise.lesson < 0 ||
						(exercise.lesson > 0) != !string.IsNullOrEmpty(exercise.stage) ||
						(!string.IsNullOrEmpty(exercise.stage) && !LessonStage.IsKnown(exercise.stage)))
						throw new ArgumentException("Invalid or duplicate curriculum exercise.");

					if (exercise.AlternateReview is { } review &&
						(string.IsNullOrWhiteSpace(review.context) ||
							review.context == exercise.context ||
							string.IsNullOrWhiteSpace(review.hint) ||
							string.IsNullOrWhiteSpace(review.explanation)))
					{
						throw new ArgumentException("Invalid alternate review context for " + exercise.id);
					}
					if (exercise.openResponse &&
						(exercise.options.Length > 0 ||
							exercise.HasTokens ||
							exercise.HasPairs ||
							!string.IsNullOrEmpty(exercise.vocabularyTerm)))
						throw new ArgumentException("Open-response exercises must use the shared typed-answer flow: " + exercise.id);

					bool hasVocabulary = !string.IsNullOrEmpty(exercise.vocabularyTerm) ||
						!string.IsNullOrEmpty(exercise.vocabularyKind) ||
						!string.IsNullOrEmpty(exercise.vocabularyMeaning);
					if (hasVocabulary &&
						(string.IsNullOrWhiteSpace(exercise.vocabularyTerm) ||
							string.IsNullOrWhiteSpace(exercise.vocabularyMeaning) ||
							exercise.vocabularyKind is not ("words" or "expressions" or "phrasal") ||
							exercise.HasTokens ||
							exercise.AlternateReview == null ||
							!AnswerMatcher.Matches(exercise.vocabularyTerm, exercise.answers)))
						throw new ArgumentException("Invalid vocabulary exercise for " + exercise.id);

					if (hasVocabulary != !string.IsNullOrEmpty(exercise.senseId) ||
						(hasVocabulary && (exercise.senseId.Any(char.IsWhiteSpace) || !senseIds.Add(exercise.senseId))))
						throw new ArgumentException("Invalid or duplicate sense ID for " + exercise.id);

					if (exercise.HasTokens &&
						(exercise.tokens.Length < 2 ||
							exercise.tokens.Length > Exercise.MaxTokens ||
							exercise.tokens.Any(x => string.IsNullOrWhiteSpace(x) || x.Any(char.IsWhiteSpace)) ||
							exercise.options.Length > 0 ||
							exercise.IsDialogue ||
							!AnswerMatcher.Matches(string.Join(" ", exercise.tokens), exercise.answers)))
					{
						throw new ArgumentException("Invalid sentence assembly for " + exercise.id);
					}
					if (exercise.HasDistractors &&
						(!exercise.HasTokens ||
							exercise.distractors.Length > Exercise.MaxDistractors ||
							exercise.tokens.Length + exercise.distractors.Length > Exercise.MaxTiles ||
							exercise.distractors.Any(x => string.IsNullOrWhiteSpace(x) || x.Any(char.IsWhiteSpace)) ||
							exercise.distractors.Select(AnswerMatcher.Word).Distinct().Count() != exercise.distractors.Length ||
							exercise.distractors.Any(x => exercise.answers.Any(a => AnswerMatcher.Words(a).Contains(AnswerMatcher.Word(x))))))
					{
						throw new ArgumentException("Invalid distractor tiles for " + exercise.id);
					}
					if (exercise.HasFaulty &&
						(exercise.options.Length > 0 ||
							exercise.HasTokens ||
							exercise.HasPairs ||
							exercise.HasTranscript ||
							exercise.IsOpenResponse ||
							SentenceMistake.For(exercise) == null))
						throw new ArgumentException("Invalid find-the-mistake sentence for " + exercise.id);

					if (exercise.arrange &&
						(exercise.HasTokens ||
							exercise.HasPairs ||
							exercise.HasFaulty ||
							exercise.HasTranscript ||
							exercise.openResponse ||
							ConversationOrder.For(exercise) == null))
						throw new ArgumentException("Invalid conversation order for " + exercise.id);

					if ((exercise.HasGaps || exercise.gapDistractors is { Length: > 0 }) &&
						(exercise.HasTokens ||
							exercise.HasPairs ||
							exercise.HasFaulty ||
							exercise.arrange ||
							exercise.IsOpenResponse ||
							GappedText.For(exercise) == null))
						throw new ArgumentException("Invalid text with gaps for " + exercise.id);

					if (exercise.HasPairs &&
						(exercise.pairs.Length < Exercise.MinPairs ||
							exercise.pairs.Length > Exercise.MaxPairs ||
							exercise.pairs.Any(x => x == null || string.IsNullOrWhiteSpace(x.left) || string.IsNullOrWhiteSpace(x.right)) ||
							exercise.pairs.Select(x => AnswerMatcher.Normalize(x.left)).Distinct().Count() != exercise.pairs.Length ||
							exercise.pairs.Select(x => AnswerMatcher.Normalize(x.right)).Distinct().Count() != exercise.pairs.Length ||
							exercise.options.Length > 0 ||
							exercise.HasTokens ||
							exercise.IsDialogue ||
							!string.IsNullOrEmpty(exercise.vocabularyTerm) ||
							!AnswerMatcher.Matches(exercise.pairs[0].left, exercise.answers)))
					{
						throw new ArgumentException("Invalid matching pairs for " + exercise.id);
					}
					if (exercise.options.Length > 0 &&
						(exercise.options.Length < 2 ||
							exercise.options.Length > 4 ||
							exercise.options.Any(string.IsNullOrWhiteSpace) ||
							exercise.options.Select(AnswerMatcher.Normalize).Distinct().Count() !=
							exercise.options.Length ||
							exercise.options.Count(x => AnswerMatcher.Matches(x, exercise.answers)) != 1))
						throw new ArgumentException("Choice exercise must have exactly one valid option.");
				}
			}
			if (HasPlacement)
				ValidatePlacement(exerciseIds);
			else if (placementProbes is { Length: > 0 })
				throw new ArgumentException("Placement probes require a placement check.");
		}

		private void ValidatePlacement(HashSet<string> exerciseIds)
		{
			var ids = new HashSet<string>();
			foreach (var item in placement)
			{
				if (item == null ||
					string.IsNullOrWhiteSpace(item.id) ||
					!ids.Add(item.id) ||
					exerciseIds.Contains(item.id) ||
					Array.IndexOf(PlacementCheck.Levels, item.level) < 0 ||
					!PlacementSkills.IsKnown(item.skill) ||
					string.IsNullOrWhiteSpace(item.prompt) ||
					string.IsNullOrWhiteSpace(item.text) ||
					string.IsNullOrWhiteSpace(item.answer) ||
					item.options == null ||
					item.options.Length != PlacementItem.OptionCount ||
					item.options.Any(string.IsNullOrWhiteSpace) ||
					item.options.Select(AnswerMatcher.Normalize).Distinct().Count() != PlacementItem.OptionCount ||
					item.options.Count(x => x == item.answer) != 1)
					throw new ArgumentException("Invalid placement item.");
			}
			foreach (string level in PlacementCheck.Levels)
			{
				if (placement.Count(x => x.level == level) != PlacementCheck.ItemsPerLevel)
					throw new ArgumentException("Placement needs six items for each level from A1 to B2.");
			}

			foreach (var probe in placementProbes ?? Array.Empty<PlacementProbeItem>())
			{
				if (probe == null || !ids.Add(probe.id) || exerciseIds.Contains(probe.id))
					throw new ArgumentException("Invalid or duplicate placement probe.");

				probe.Validate();
			}

			foreach (string level in PlacementCheck.Levels)
			{
				if ((placementProbes ?? Array.Empty<PlacementProbeItem>()).Count(x =>
					x.skill == PlacementSkills.Writing && x.level == level) != 1)
					throw new ArgumentException("Placement needs one writing probe for each level from A1 to B2.");
			}
		}

		public int NearestUnit(string level, string theme)
		{
			int target = Array.IndexOf(Levels, level);
			int best = -1;
			int distance = int.MaxValue;
			for (int i = 0; i < units.Length; i++)
			{
				if (theme != null && units[i].theme != theme)
					continue;

				int gap = Math.Abs(Array.IndexOf(Levels, units[i].level) - target);
				if (gap >= distance)
					continue;

				best = i;
				distance = gap;
			}
			return best;
		}

		public int AdjacentUnit(string theme, string level, int direction)
		{
			for (int step = Array.IndexOf(Levels, level) + direction; step >= 0 && step < Levels.Length; step += direction)
			{
				int index = Array.FindIndex(units, x => x.theme == theme && x.level == Levels[step]);
				if (index >= 0)
					return index;
			}
			return -1;
		}

		public Unit UnitFor(string exerciseId)
		{
			IndexUnits();
			return exerciseId != null && _unitsByExercise.TryGetValue(exerciseId, out var unit) &&
				Contains(unit, exerciseId)
					? unit
					: PlanningUnits.Single(x => Contains(x, exerciseId));
		}

		public Unit UnitById(string unitId)
		{
			IndexUnits();
			return unitId != null && _unitsById.TryGetValue(unitId, out var unit) && unit.id == unitId
				? unit
				: PlanningUnits.SingleOrDefault(x => x != null && x.id == unitId);
		}

		private static bool Contains(Unit unit, string exerciseId) => unit.exercises.Any(e => e.id == exerciseId);

		private void IndexUnits()
		{
			if (_indexedUnits != null && _indexedUnits == units)
				return;

			_indexedUnits = units;
			_unitsById = new Dictionary<string, Unit>(StringComparer.Ordinal);
			_unitsByExercise = new Dictionary<string, Unit>(StringComparer.Ordinal);
			foreach (var unit in PlanningUnits)
			{
				if (unit?.id != null)
					_unitsById[unit.id] = unit;
				foreach (var exercise in unit?.exercises ?? Array.Empty<Exercise>())
				{
					if (exercise?.id != null)
						_unitsByExercise[exercise.id] = unit;
				}
			}
		}

		public Unit PersonalUnitForEntry(string entryId) =>
			(_personalUnits ?? Array.Empty<Unit>()).SingleOrDefault(unit => unit.personalEntryId == entryId);

		public string PersonalEntryIdForExercise(string exerciseId) =>
			(_personalUnits ?? Array.Empty<Unit>())
				.SingleOrDefault(unit => unit != null && unit.exercises != null &&
					unit.exercises.Any(exercise => exercise?.id == exerciseId))?.personalEntryId ?? string.Empty;
	}

	[Serializable]
	public sealed class Unit
	{
		public const string WordTrack = "words";
		public const string PhrasalTrack = "phrasal";
		public string track;
		public string id;
		public string level;
		public string cluster;
		public string theme;
		public string status;
		public string[] descriptors;
		public string[] canDo;
		public string title;
		public string goal;
		public string rule;
		public string pattern;
		public string mistake;
		public string[] focus;
		public string wrong;
		public string right;
		public string modelPhrase;
		public Exercise[] exercises;
		[NonSerialized] public string personalEntryId;

		private const string ExamplesSeparator = "\n\n";

		public string Explanation
		{
			get
			{
				int split = rule.IndexOf(ExamplesSeparator, StringComparison.Ordinal);
				return split < 0 ? rule : rule.Substring(0, split);
			}
		}

		public string Examples
		{
			get
			{
				int split = rule.IndexOf(ExamplesSeparator, StringComparison.Ordinal);
				return split < 0 ? string.Empty : rule.Substring(split + ExamplesSeparator.Length);
			}
		}

		public int LessonCount => exercises.Length == 0 ? 0 : exercises.Max(x => x.lesson);

		public int LessonSize(int lesson) => exercises.Count(x => x.lesson == lesson);

		public int PositionInLesson(Exercise exercise) =>
			exercises.TakeWhile(x => x != exercise).Count(x => x.lesson == exercise.lesson) + 1;
	}

	public static class UnitStatus
	{
		public const string Draft = "draft";
		public const string Validated = "validated";
		public const string Reviewed = "reviewed";
		public const string Native = "native";
		public const string Trialled = "trialled";

		public static bool IsKnown(string status) => status is Draft or Validated or Reviewed or Native or Trialled;
		public static bool IsEligibleForToday(string status) =>
			string.IsNullOrEmpty(status) || (IsKnown(status) && status != Draft);
	}

	public static class Themes
	{
		public static readonly string[] Ids =
		{
			"people", "food", "home", "city", "time", "leisure", "work", "health", "tech", "ideas"
		};

		public static bool IsKnown(string theme) => Array.IndexOf(Ids, theme) >= 0;
	}

	public static class LessonStage
	{
		public const string Meet = "meet";
		public const string Recognise = "recognise";
		public const string Build = "build";
		public const string Recall = "recall";
		public const string Use = "use";

		public static bool IsKnown(string stage) => stage is Meet or Recognise or Build or Recall or Use;
	}

	[Serializable]
	public sealed class Exercise
	{
		public const int MaxTokens = 8;
		public const int MaxDistractors = 2;
		public const int MaxTiles = MaxTokens + MaxDistractors;
		public const int MinPairs = 3;
		public const int MaxPairs = 4;
		public const int MaxMistakeWords = 12;
		public string id;
		public string prompt;
		public string context;
		public string[] answers;
		public string[] options;
		public string[] tokens;
		public bool HasTokens => tokens is { Length: > 0 };
		public string[] distractors;
		public bool HasDistractors => distractors is { Length: > 0 };
		public MatchPair[] pairs;
		public bool HasPairs => pairs is { Length: > 0 };
		public bool openResponse;
		public string faulty;
		public bool HasFaulty => !string.IsNullOrWhiteSpace(faulty);
		public string dialogue;
		public bool arrange;
		public string transcript;
		public bool HasTranscript => !string.IsNullOrWhiteSpace(transcript);
		public string[] gaps;
		public string[] gapDistractors;
		public bool HasGaps => gaps is { Length: > 0 };
		public ReviewContext reviewContext;
		public string hint;
		public string explanation;
		public string vocabularyTerm;
		public string vocabularyMeaning;
		public string vocabularyKind;
		public string senseId;
		public bool transfer;
		public int lesson;
		public string stage;
		public ReviewContext AlternateReview => reviewContext is { HasContent: true } ? reviewContext : null;
		public bool IsDialogue => !string.IsNullOrWhiteSpace(dialogue);
		public bool IsOpenResponse => openResponse || IsDialogue;
	}

	[Serializable]
	public sealed class MatchPair
	{
		public string left;
		public string right;
		public string skillId;
	}

	[Serializable]
	public sealed class ReviewContext
	{
		public string context;
		public string hint;
		public string explanation;
		public bool HasContent => !string.IsNullOrEmpty(context) ||
			!string.IsNullOrEmpty(hint) ||
			!string.IsNullOrEmpty(explanation);
	}
}