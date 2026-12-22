using System;
using System.Collections.Generic;
using System.Linq;

namespace LearnEnglish.Core
{
	public enum CardProgressState
	{
		NotStarted,
		Practised,
		Recalled,
		Delayed
	}

	public readonly struct ProgressTally
	{
		public ProgressTally(int total, int practised, int recalled, int delayed)
		{
			Total = total;
			Practised = practised;
			Recalled = recalled;
			Delayed = delayed;
		}

		public int Total { get; }
		public int Practised { get; }
		public int Recalled { get; }
		public int Delayed { get; }

		public ProgressTally Add(ProgressTally other) => new(
			Total + other.Total,
			Practised + other.Practised,
			Recalled + other.Recalled,
			Delayed + other.Delayed
		);
	}

	public readonly struct ProgressGain
	{
		public ProgressGain(int practised, int recalled, int delayed)
		{
			Practised = practised;
			Recalled = recalled;
			Delayed = delayed;
		}

		public int Practised { get; }
		public int Recalled { get; }
		public int Delayed { get; }
		public bool IsEmpty => Practised == 0 && Recalled == 0 && Delayed == 0;
	}

	public sealed class CourseProgress
	{
		private readonly Unit[] _units;
		private readonly Dictionary<string, CardProgressState> _states;
		private readonly ProgressTally[] _unitTallies;

		private CourseProgress(Unit[] units, Dictionary<string, CardProgressState> states)
		{
			_units = units;
			_states = states;
			_unitTallies = units.Select(TallyUnit).ToArray();
			Course = _unitTallies.Aggregate(default(ProgressTally), (sum, tally) => sum.Add(tally));
			Topics = units.Count(unit => unit.exercises.Length > 0);
			TopicsStarted = _unitTallies.Count(tally => tally.Practised > 0);
			TopicsRecalled = _unitTallies.Count(tally => tally.Total > 0 && tally.Recalled == tally.Total);
		}

		public ProgressTally Course { get; }
		public int Topics { get; }
		public int TopicsStarted { get; }
		public int TopicsRecalled { get; }

		public static CourseProgress Build(
			Curriculum curriculum,
			Profile profile,
			SkillProfile skillProfile,
			IEnumerable<string> mappedExerciseIds
		)
		{
			if (curriculum == null)
				throw new ArgumentNullException(nameof(curriculum));

			var units = (curriculum.units ?? Array.Empty<Unit>())
				.Where(unit => unit?.exercises != null)
				.ToArray();
			var courseIds = new HashSet<string>(
				units.SelectMany(unit => unit.exercises).Where(exercise => exercise != null).Select(exercise => exercise.id),
				StringComparer.Ordinal
			);
			var mapped = new HashSet<string>(mappedExerciseIds ?? Array.Empty<string>(), StringComparer.Ordinal);
			var states = new Dictionary<string, CardProgressState>(StringComparer.Ordinal);
			foreach (var item in profile?.items ?? Enumerable.Empty<ExerciseProgress>())
			{
				if (item == null || mapped.Contains(item.id) || !courseIds.Contains(item.id))
					continue;

				Raise(states, item.id, item.delayedRecalls > 0
					? CardProgressState.Delayed
					: item.recalls > 0 ? CardProgressState.Recalled : CardProgressState.Practised);
			}

			foreach (var progress in skillProfile?.skills ?? Enumerable.Empty<SkillProgress>())
			{
				foreach (var evidence in progress?.history ?? Enumerable.Empty<AttemptEvidence>())
				{
					if (evidence == null || !courseIds.Contains(evidence.variantId))
						continue;

					Raise(states, evidence.variantId, StateFor(evidence));
				}
			}

			return new CourseProgress(units, states);
		}

		public CardProgressState StateOf(string exerciseId) =>
			exerciseId != null && _states.TryGetValue(exerciseId, out var state) ? state : CardProgressState.NotStarted;

		public ProgressTally ForLevel(string level) => Sum(unit => unit.level == level);

		public ProgressTally ForTheme(string theme) => Sum(unit => unit.theme == theme);

		public ProgressTally ForUnit(string unitId) => Sum(unit => unit.id == unitId);

		public ProgressGain GainsSince(CourseProgress baseline)
		{
			if (baseline == null)
				throw new ArgumentNullException(nameof(baseline));

			int practised = 0;
			int recalled = 0;
			int delayed = 0;
			foreach (var pair in _states)
			{
				var before = baseline.StateOf(pair.Key);
				var after = pair.Value;
				if (before < CardProgressState.Practised && after >= CardProgressState.Practised)
					practised++;
				if (before < CardProgressState.Recalled && after >= CardProgressState.Recalled)
					recalled++;
				if (before < CardProgressState.Delayed && after >= CardProgressState.Delayed)
					delayed++;
			}

			return new ProgressGain(practised, recalled, delayed);
		}

		private ProgressTally Sum(Func<Unit, bool> predicate)
		{
			var sum = default(ProgressTally);
			for (int i = 0; i < _units.Length; i++)
			{
				if (predicate(_units[i]))
					sum = sum.Add(_unitTallies[i]);
			}

			return sum;
		}

		private ProgressTally TallyUnit(Unit unit)
		{
			int practised = 0;
			int recalled = 0;
			int delayed = 0;
			foreach (var exercise in unit.exercises)
			{
				var state = StateOf(exercise?.id);
				if (state >= CardProgressState.Practised)
					practised++;
				if (state >= CardProgressState.Recalled)
					recalled++;
				if (state >= CardProgressState.Delayed)
					delayed++;
			}

			return new ProgressTally(unit.exercises.Length, practised, recalled, delayed);
		}

		private static CardProgressState StateFor(AttemptEvidence evidence)
		{
			if (evidence.result is AttemptOutcome.Skipped or AttemptOutcome.Unavailable or AttemptOutcome.SelfReported)
				return CardProgressState.NotStarted;

			bool independent = evidence.result == AttemptOutcome.Correct && !evidence.assisted &&
				evidence.channel is EvidenceChannel.Writing or EvidenceChannel.Listening;
			if (!independent)
				return CardProgressState.Practised;

			return evidence.isDueReview ? CardProgressState.Delayed : CardProgressState.Recalled;
		}

		private static void Raise(Dictionary<string, CardProgressState> states, string id, CardProgressState state)
		{
			if (state == CardProgressState.NotStarted)
				return;

			if (!states.TryGetValue(id, out var current) || current < state)
				states[id] = state;
		}
	}
}
