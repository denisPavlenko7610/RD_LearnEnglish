using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LearnEnglish.Core
{
	public static class SessionPlanner
	{
		public const string ContentVersion = "legacy-curriculum-v1";
		private const int StepsPerMinute = 1;
		private const ulong FnvOffset = 14695981039346656037UL;
		private const ulong FnvPrime = 1099511628211UL;

		public static SessionPlan Build(SessionRequest request, Curriculum curriculum, Profile profile, DateTime utcNow)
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

			var available = AvailableExercises(curriculum);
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

			var steps = new List<SessionStep>(Math.Min(stepLimit, reviews.Count + unseen.Count));
			int reviewIndex = 0;
			int unseenIndex = 0;
			bool chooseReview = reviews.Count > 0;
			while (steps.Count < stepLimit && (reviewIndex < reviews.Count || unseenIndex < unseen.Count))
			{
				Candidate next;
				if (chooseReview && reviewIndex < reviews.Count || unseenIndex >= unseen.Count)
					next = reviews[reviewIndex++];
				else
					next = unseen[unseenIndex++];

				steps.Add(new SessionStep { unitId = next.UnitId, exerciseId = next.ExerciseId });
				chooseReview = !chooseReview;
			}

			var availableUnitIds = new HashSet<string>(available.Select(x => x.UnitId), StringComparer.Ordinal);
			string resumeUnitId = availableUnitIds.Contains(request.resumeUnitId ?? "")
				? request.resumeUnitId
				: availableUnitIds.Contains(profile?.lastUnit ?? "") ? profile.lastUnit : "";
			string source = request.source ?? "";
			return new SessionPlan
			{
				id = PlanId(source, request, utcNow, resumeUnitId, steps),
				source = source,
				resumeUnitId = resumeUnitId,
				budget = request.budget,
				seed = request.seed,
				steps = steps.ToArray(),
				maxRepairs = request.maxRepairs,
				plannedUtc = utcNow.ToString("O", CultureInfo.InvariantCulture),
				contentVersion = ContentVersion
			};
		}

		private static List<Candidate> AvailableExercises(Curriculum curriculum)
		{
			var result = new List<Candidate>();
			if (curriculum?.units == null)
				return result;

			var unitIds = new HashSet<string>(StringComparer.Ordinal);
			var exerciseIds = new HashSet<string>(StringComparer.Ordinal);
			foreach (var unit in curriculum.units
				.Where(x => x != null && !string.IsNullOrWhiteSpace(x.id))
				.OrderBy(x => x.id, StringComparer.Ordinal))
			{
				if (!unitIds.Add(unit.id) || unit.exercises == null)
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