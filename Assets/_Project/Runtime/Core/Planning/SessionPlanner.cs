using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LearnEnglish.Core
{
	public static class SessionPlanner
	{
		public const string ContentVersion = "legacy-curriculum-v1";
		public const string TodaySource = "today";
		public const string ReviewOnlySource = "review-only";
		public const string ManualPracticeSource = "manual-practice";
		public const string VocabularySource = "vocabulary";
		public const string PersonalVocabularySource = "personal-vocabulary";
		public const string SkillContentVersion = "legacy-curriculum-v1+skill-catalog-v2";
		private const int StepsPerMinute = 1;
		private const int ReviewBacklogLimit = 3;
		private const int MaxTodayNewGoals = 3;
		private const int MaxReviewOnlySteps = 8;
		private const ulong FnvOffset = 14695981039346656037UL;
		private const ulong FnvPrime = 1099511628211UL;

		public static SessionPlan Build(SessionRequest request, Curriculum curriculum, Profile profile, DateTime utcNow) =>
			Build(request, curriculum, profile, utcNow, true);

		internal static SessionPlan BuildInPriorityOrder(
			SessionRequest request,
			Curriculum curriculum,
			Profile profile,
			DateTime utcNow
		) => Build(request, curriculum, profile, utcNow, false);

		private static SessionPlan Build(
			SessionRequest request,
			Curriculum curriculum,
			Profile profile,
			DateTime utcNow,
			bool mixFormats
		)
		{
			if (request == null)
				throw new ArgumentNullException(nameof(request));

			int stepLimit = request.budget switch
			{
				5 => 5 * StepsPerMinute,
				10 => 10 * StepsPerMinute,
				15 => 15 * StepsPerMinute,
				_ => throw new ArgumentOutOfRangeException(nameof(request.budget), "Session budget must be 5, 10, or 15 minutes.")
			};
			if (request.maxRepairs < 0)
				throw new ArgumentOutOfRangeException(nameof(request.maxRepairs));
			if (utcNow.Kind != DateTimeKind.Utc)
				throw new ArgumentException("Planning time must be UTC.", nameof(utcNow));
			string source = request.source ?? "";
			if (source != TodaySource && source != ReviewOnlySource &&
				source != ManualPracticeSource && source != VocabularySource)
				throw new ArgumentException("Unknown session source.", nameof(request.source));
			if (!string.IsNullOrEmpty(request.focus) && !StudyFocus.IsKnown(request.focus))
				throw new ArgumentException("Unknown study focus.", nameof(request.focus));

			var excludedExerciseIds = new HashSet<string>(StringComparer.Ordinal);
			if (request.excludedExerciseIds != null)
			{
				foreach (string exerciseId in request.excludedExerciseIds)
				{
					if (string.IsNullOrWhiteSpace(exerciseId) || !excludedExerciseIds.Add(exerciseId))
						throw new ArgumentException("Excluded exercise IDs must be non-empty and unique.", nameof(request.excludedExerciseIds));
				}
			}

			var available = AvailableExercises(curriculum)
				.Where(candidate => !excludedExerciseIds.Contains(candidate.ExerciseId))
				.ToList();
			var progressById = ProgressById(profile);
			var reviews = new List<Candidate>();
			var unseen = new List<Candidate>();
			int attempts = profile?.attempts ?? 0;
			foreach (var candidate in available)
			{
				if (!progressById.TryGetValue(candidate.ExerciseId, out var progress))
				{
					unseen.Add(candidate);
					continue;
				}

				if (LearningPolicy.NeedsReview(progress, utcNow) &&
					(!progress.failed || attempts - progress.lastAttempt >= LearningPolicy.MistakeSpacing))
					reviews.Add(candidate);
			}

			var random = new DeterministicRandom(request.seed);
			Shuffle(reviews, ref random);
			Shuffle(unseen, ref random);
			string routeUnitId = source == TodaySource ? request.resumeUnitId : null;
			if (source == TodaySource && curriculum?.units != null)
			{
				var introduced = new HashSet<string>(progressById.Keys, StringComparer.Ordinal);
				introduced.UnionWith(request.introducedExerciseIds ?? Array.Empty<string>());
				routeUnitId = CourseRoute.Resolve(curriculum, introduced, request.resumeUnitId);
				unseen = OrderNewCards(unseen, curriculum, routeUnitId, request.focus);
			}

			reviews = reviews
				.OrderByDescending(candidate => progressById[candidate.ExerciseId].failed)
				.ThenBy(candidate => progressById[candidate.ExerciseId].dueTicks)
				.ThenBy(candidate => progressById[candidate.ExerciseId].lastAttempt)
				.ToList();

			List<Candidate> selectedReviews;
			List<Candidate> selectedNew;
			if (source == ReviewOnlySource)
			{
				selectedReviews = SpreadAcrossGoals(reviews, Math.Min(stepLimit, MaxReviewOnlySteps));
				selectedNew = new List<Candidate>();
			}
			else if (source == ManualPracticeSource)
			{
				selectedReviews = new List<Candidate>();
				selectedNew = ManualPracticeCandidates(request.unitId, curriculum, progressById);
			}
			else if (source == VocabularySource)
			{
				selectedReviews = new List<Candidate>();
				selectedNew = new List<Candidate> { VocabularyCandidate(request.exerciseId, curriculum) };
			}
			else
			{
				var availableNew = LimitToGoals(unseen, MaxTodayNewGoals);
				int newLimit = reviews.Count > stepLimit * ReviewBacklogLimit ? stepLimit * 2 / 5 : stepLimit / 2;
				int newCount = Math.Min(availableNew.Count, Math.Max(newLimit, stepLimit - reviews.Count));
				selectedReviews = reviews.Take(stepLimit - newCount).ToList();
				selectedNew = availableNew.Take(newCount).ToList();
			}

			var steps = new List<SessionStep>(selectedReviews.Count + selectedNew.Count);
			int reviewIndex = 0;
			int unseenIndex = 0;
			while (reviewIndex < selectedReviews.Count || unseenIndex < selectedNew.Count)
			{
				if (reviewIndex < selectedReviews.Count)
					steps.Add(ToStep(selectedReviews[reviewIndex++], curriculum));
				if (unseenIndex < selectedNew.Count)
					steps.Add(ToStep(selectedNew[unseenIndex++], curriculum));
			}

			if (mixFormats && source == TodaySource)
				steps = SessionStepMixer.Arrange(steps, curriculum, profile, null).ToList();

			var availableUnitIds = new HashSet<string>(available.Select(x => x.UnitId), StringComparer.Ordinal);
			string resumeUnitId = !string.IsNullOrEmpty(routeUnitId) && curriculum?.units?.Any(unit => unit?.id == routeUnitId) == true
				? routeUnitId
				: availableUnitIds.Contains(profile?.lastUnit ?? "") ? profile.lastUnit : "";
			return new SessionPlan
			{
				id = PlanId(source, request, utcNow, resumeUnitId, steps),
				source = source,
				focus = source == TodaySource ? request.focus : null,
				resumeUnitId = resumeUnitId,
				budget = request.budget,
				seed = request.seed,
				steps = steps.ToArray(),
				maxRepairs = request.maxRepairs,
				plannedUtc = utcNow.ToString("O", CultureInfo.InvariantCulture),
				contentVersion = ContentVersion
			};
		}

		private static SessionStep ToStep(Candidate candidate, Curriculum curriculum)
		{
			string personalEntryId = curriculum.PersonalEntryIdForExercise(candidate.ExerciseId);
			return new SessionStep
			{
				unitId = candidate.UnitId,
				exerciseId = candidate.ExerciseId,
				source = string.IsNullOrEmpty(personalEntryId) ? string.Empty : PersonalVocabularySource,
				personalEntryId = personalEntryId,
				personalEntryVersion = curriculum.PersonalEntryVersion(personalEntryId)
			};
		}

		private static List<Candidate> OrderNewCards(
			List<Candidate> unseen,
			Curriculum curriculum,
			string routeUnitId,
			string focus
		)
		{
			var units = CourseRoute.Ordered(curriculum).ToDictionary(unit => unit.id, StringComparer.Ordinal);
			var order = CourseRoute.From(curriculum, routeUnitId)
				.Select((unit, index) => (unit, index))
				.ToDictionary(pair => pair.unit.id, pair => pair.index, StringComparer.Ordinal);
			var positions = units.Values
				.Where(unit => unit.exercises != null)
				.SelectMany(unit => unit.exercises.Select((exercise, index) => (exercise, index)))
				.Where(pair => pair.exercise?.id != null)
				.GroupBy(pair => pair.exercise.id)
				.ToDictionary(group => group.Key, group => group.First().index, StringComparer.Ordinal);
			var course = unseen.Where(candidate => order.ContainsKey(candidate.UnitId))
				.OrderBy(candidate => candidate.UnitId == routeUnitId ? 0 : 1)
				.ThenBy(candidate => Array.IndexOf(Curriculum.Levels, units[candidate.UnitId].level))
				.ThenBy(candidate => string.IsNullOrEmpty(focus) ? 0 : FocusPriority(focus, curriculum, candidate))
				.ThenBy(candidate => order[candidate.UnitId])
				.ThenBy(candidate => positions.TryGetValue(candidate.ExerciseId, out int position) ? position : 0)
				.ToList();
			var personal = unseen.Where(candidate => !order.ContainsKey(candidate.UnitId)).ToList();
			if (personal.Count > 0)
			{
				var first = personal.Where(candidate => candidate.UnitId == personal[0].UnitId).ToList();
				int insert = course.TakeWhile(candidate => candidate.UnitId == routeUnitId).Count();
				course.InsertRange(insert, first);
				course.AddRange(personal.Where(candidate => candidate.UnitId != personal[0].UnitId));
			}
			return course;
		}

		private static int FocusPriority(string focus, Curriculum curriculum, Candidate candidate)
		{
			var unit = curriculum.UnitById(candidate.UnitId);
			var exercise = unit?.exercises?.SingleOrDefault(item => item.id == candidate.ExerciseId);
			return StudyFocus.Priority(
				focus,
				unit?.theme,
				null,
				exercise?.HasTranscript == true,
				exercise?.IsDialogue == true
			);
		}

		private static List<Candidate> ManualPracticeCandidates(
			string unitId,
			Curriculum curriculum,
			Dictionary<string, ExerciseProgress> progressById
		)
		{
			if (string.IsNullOrWhiteSpace(unitId))
				throw new ArgumentException("Manual practice requires a unit ID.", nameof(unitId));

			var unit = curriculum?.UnitById(unitId);
			if (unit == null)
				throw new ArgumentException("Manual practice unit is not in the curriculum.", nameof(unitId));
			if (unit.exercises == null || unit.exercises.Length == 0)
				return new List<Candidate>();

			var exercises = unit.exercises.Where(x => x != null && !string.IsNullOrEmpty(x.id)).ToArray();
			var lessons = exercises.GroupBy(x => x.lesson).OrderBy(x => x.Key).ToArray();
			var selectedLesson = lessons.FirstOrDefault(lesson => lesson.Any(exercise => !progressById.ContainsKey(exercise.id)));
			if (selectedLesson == null)
				selectedLesson = lessons.FirstOrDefault();
			if (selectedLesson == null)
				return new List<Candidate>();

			var unattempted = selectedLesson.Where(exercise => !progressById.ContainsKey(exercise.id)).ToArray();
			var selectedExercises = unattempted.Length == 0 ? selectedLesson.ToArray() : unattempted;
			return selectedExercises.Select(exercise => new Candidate(unit.id, exercise.id)).ToList();
		}

		private static Candidate VocabularyCandidate(string exerciseId, Curriculum curriculum)
		{
			if (string.IsNullOrWhiteSpace(exerciseId))
				throw new ArgumentException("Vocabulary practice requires an exercise ID.", nameof(exerciseId));

			var unit = curriculum?.PlanningUnits?.FirstOrDefault(x =>
				x != null && x.exercises != null && x.exercises.Any(exercise => exercise?.id == exerciseId));
			var exercise = unit?.exercises?.SingleOrDefault(x => x?.id == exerciseId);
			if (exercise == null || string.IsNullOrWhiteSpace(exercise.vocabularyTerm))
				throw new ArgumentException("Vocabulary exercise is not an authored vocabulary target.", nameof(exerciseId));

			return new Candidate(unit.id, exercise.id);
		}

		private static List<Candidate> LimitToGoals(IEnumerable<Candidate> candidates, int maxGoals)
		{
			var result = new List<Candidate>();
			var selectedGoals = new HashSet<string>(StringComparer.Ordinal);
			foreach (var candidate in candidates)
			{
				if (selectedGoals.Contains(candidate.UnitId) || selectedGoals.Count < maxGoals)
				{
					selectedGoals.Add(candidate.UnitId);
					result.Add(candidate);
				}
			}
			return result;
		}

		private static List<Candidate> SpreadAcrossGoals(IReadOnlyList<Candidate> candidates, int maxSteps)
		{
			var selectedGoals = new HashSet<string>(StringComparer.Ordinal);
			var first = candidates.Where(candidate => selectedGoals.Add(candidate.UnitId)).Take(maxSteps).ToList();
			var rest = candidates.Where(candidate => !first.Contains(candidate)).Take(maxSteps - first.Count);
			var selected = new HashSet<Candidate>(first.Concat(rest));
			return candidates.Where(selected.Contains).ToList();
		}

		private static List<Candidate> AvailableExercises(Curriculum curriculum)
		{
			var result = new List<Candidate>();
			if (curriculum?.units == null)
				return result;

			var unitIds = new HashSet<string>(StringComparer.Ordinal);
			var exerciseIds = new HashSet<string>(StringComparer.Ordinal);
			foreach (var unit in curriculum.PlanningUnits
				.Where(x => x != null && !string.IsNullOrWhiteSpace(x.id))
				.OrderBy(x => x.id, StringComparer.Ordinal))
			{
				if (!UnitStatus.IsEligibleForToday(unit.status) || !unitIds.Add(unit.id) || unit.exercises == null)
					continue;

				foreach (var exercise in unit.exercises
					.Where(x => x != null && !string.IsNullOrWhiteSpace(x.id))
					.OrderBy(x => x.id, StringComparer.Ordinal))
				{
					if (exerciseIds.Add(exercise.id))
						result.Add(new Candidate(unit.id, exercise.id));
				}
			}
			return result;
		}

		private static Dictionary<string, ExerciseProgress> ProgressById(Profile profile)
		{
			var result = new Dictionary<string, ExerciseProgress>(StringComparer.Ordinal);
			if (profile?.items == null)
				return result;

			foreach (var progress in profile.items)
			{
				if (progress != null && !string.IsNullOrWhiteSpace(progress.id) && !result.ContainsKey(progress.id))
					result.Add(progress.id, progress);
			}
			return result;
		}

		private static void Shuffle<T>(IList<T> items, ref DeterministicRandom random)
		{
			for (int index = items.Count - 1; index > 0; index--)
			{
				int other = random.Next(index + 1);
				(items[index], items[other]) = (items[other], items[index]);
			}
		}

		private static string PlanId(
			string source,
			SessionRequest request,
			DateTime utcNow,
			string resumeUnitId,
			IEnumerable<SessionStep> steps
		)
		{
			ulong hash = FnvOffset;
			hash = AddToHash(hash, source);
			hash = AddToHash(hash, request.budget.ToString(CultureInfo.InvariantCulture));
			hash = AddToHash(hash, request.seed.ToString(CultureInfo.InvariantCulture));
			hash = AddToHash(hash, request.maxRepairs.ToString(CultureInfo.InvariantCulture));
			hash = AddToHash(hash, utcNow.Ticks.ToString(CultureInfo.InvariantCulture));
			hash = AddToHash(hash, resumeUnitId);
			foreach (var step in steps)
			{
				hash = AddToHash(hash, step.unitId);
				hash = AddToHash(hash, step.exerciseId);
			}
			return "session-" + hash.ToString("x16", CultureInfo.InvariantCulture);
		}

		private static ulong AddToHash(ulong hash, string value)
		{
			unchecked
			{
				foreach (char character in value)
				{
					hash ^= character;
					hash *= FnvPrime;
				}
				hash ^= byte.MaxValue;
				return hash * FnvPrime;
			}
		}

		private sealed class Candidate
		{
			public string UnitId { get; }
			public string ExerciseId { get; }

			public Candidate(string unitId, string exerciseId)
			{
				UnitId = unitId;
				ExerciseId = exerciseId;
			}
		}

		private struct DeterministicRandom
		{
			private uint _state;

			public DeterministicRandom(int seed)
			{
				_state = unchecked((uint)seed);
				if (_state == 0)
					_state = 0x9E3779B9;
			}

			public int Next(int maximum)
			{
				unchecked
				{
					_state ^= _state << 13;
					_state ^= _state >> 17;
					_state ^= _state << 5;
					return (int)(_state % (uint)maximum);
				}
			}
		}
	}
}