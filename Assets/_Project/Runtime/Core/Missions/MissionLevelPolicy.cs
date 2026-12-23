using System;
using System.Linq;

namespace LearnEnglish.Core
{
	public static class MissionLevelPolicy
	{
		public static bool Suits(SessionPlan plan, string missionLevel, Curriculum curriculum)
		{
			if (plan == null)
				throw new ArgumentNullException(nameof(plan));

			if (curriculum == null)
				throw new ArgumentNullException(nameof(curriculum));

			if (string.IsNullOrEmpty(missionLevel))
				return true;

			string highest = curriculum.units
				.Where(unit => unit.exercises.Any(exercise =>
					plan.steps.Any(step => !step.isSkillStep && step.exerciseId == exercise.id)))
				.Select(unit => unit.level)
				.OrderBy(level => level, StringComparer.Ordinal)
				.LastOrDefault();
			return highest == null || string.CompareOrdinal(missionLevel, highest) <= 0;
		}
	}
}
