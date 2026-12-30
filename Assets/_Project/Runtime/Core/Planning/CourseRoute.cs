using System;
using System.Collections.Generic;
using System.Linq;

namespace LearnEnglish.Core
{
	public static class CourseRoute
	{
		public static Unit[] Available(Curriculum curriculum) => Ordered(curriculum)
			.Where(unit => UnitStatus.IsEligibleForToday(unit.status) && unit.exercises is { Length: > 0 })
			.ToArray();

		public static bool PassedByPlacement(Profile profile, Unit unit) =>
			Array.IndexOf(Curriculum.Levels, unit.level) < Array.IndexOf(Curriculum.Levels, profile.courseStartLevel);

		public static Unit NextTopic(Curriculum curriculum, Profile profile)
		{
			var units = Available(curriculum);
			string anchor = string.IsNullOrEmpty(profile.courseUnit) ? profile.lastUnit : profile.courseUnit;
			int start = Math.Max(0, Array.FindIndex(units, unit => unit.id == anchor));
			var attempted = profile.items.Select(item => item.id).ToHashSet(StringComparer.Ordinal);
			return units.Skip(start).FirstOrDefault(unit => !PassedByPlacement(profile, unit) &&
				unit.exercises.Any(exercise => !attempted.Contains(exercise.id))
			);
		}

		public static Unit[] Ordered(Curriculum curriculum) => curriculum.units
			.Where(unit => unit != null && !string.IsNullOrWhiteSpace(unit.id))
			.OrderBy(unit => Array.IndexOf(Curriculum.Levels, unit.level))
			.ToArray();

		public static Unit[] From(Curriculum curriculum, string unitId)
		{
			var ordered = Ordered(curriculum);
			int start = Math.Max(0, Array.FindIndex(ordered, unit => unit.id == unitId));
			return ordered.Skip(start).Concat(ordered.Take(start)).ToArray();
		}

		public static string Resolve(Curriculum curriculum, ICollection<string> introducedExerciseIds, string unitId)
		{
			if (curriculum?.units == null || string.IsNullOrEmpty(unitId))
				return unitId;

			var pending = From(curriculum, unitId).FirstOrDefault(unit =>
				UnitStatus.IsEligibleForToday(unit.status) &&
				unit.exercises != null &&
				unit.exercises.Any(exercise => exercise != null && !introducedExerciseIds.Contains(exercise.id))
			);
			return pending?.id ?? unitId;
		}
	}
}