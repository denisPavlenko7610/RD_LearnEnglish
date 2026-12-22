using System;
using System.Collections.Generic;

namespace LearnEnglish.Core
{
	public static class LegacyProfileMigration
	{
		public static SkillProfile Convert(Profile source, LegacyProfileMappingIndex mappingIndex)
		{
			if (source == null)
				throw new ArgumentNullException(nameof(source));
			if (mappingIndex == null)
				throw new ArgumentNullException(nameof(mappingIndex));

			source.Validate(null);
			string resumeUnitId = mappingIndex.FindUnitIdForLastUnit(source.lastUnit);
			if (string.IsNullOrEmpty(resumeUnitId))
				resumeUnitId = mappingIndex.RecommendedUnitId;

			var archive = new LegacyProfileArchive
			{
				sourceVersion = source.version,
				attempts = source.attempts,
				lastUnit = source.lastUnit,
				resumeUnitId = resumeUnitId,
				recentReviews = new List<bool>(source.recentReviews),
				exercises = new List<LegacyExerciseProgress>(source.items.Count)
			};

			foreach (var item in source.items)
			{
				archive.exercises.Add(new LegacyExerciseProgress
				{
					exerciseId = item.id,
					mappedSkillId = mappingIndex.FindSkillIdForExercise(item.id) ?? string.Empty,
					successes = item.successes,
					recalls = item.recalls,
					delayedRecalls = item.delayedRecalls,
					stage = item.stage,
					failed = item.failed,
					dueTicks = item.dueTicks,
					repairTicks = item.repairTicks,
					lastAttempt = item.lastAttempt
				});
			}

			var migrated = new SkillProfile { legacyArchive = archive };
			migrated.Validate();
			return migrated;
		}

		public static bool Matches(SkillProfile expected, SkillProfile actual)
		{
			if (expected == null || actual == null ||
				expected.version != actual.version ||
				expected.skills == null || actual.skills == null ||
				expected.skills.Count != actual.skills.Count ||
				expected.skills.Count != 0)
				return false;

			return ArchivesMatch(expected.legacyArchive, actual.legacyArchive);
		}

		private static bool ArchivesMatch(LegacyProfileArchive expected, LegacyProfileArchive actual)
		{
			if (expected == null || actual == null ||
				expected.sourceVersion != actual.sourceVersion ||
				expected.attempts != actual.attempts ||
				expected.lastUnit != actual.lastUnit ||
				expected.resumeUnitId != actual.resumeUnitId ||
				expected.recentReviews == null || actual.recentReviews == null ||
				expected.recentReviews.Count != actual.recentReviews.Count ||
				expected.exercises == null || actual.exercises == null ||
				expected.exercises.Count != actual.exercises.Count)
				return false;

			for (int index = 0; index < expected.recentReviews.Count; index++)
			{
				if (expected.recentReviews[index] != actual.recentReviews[index])
					return false;
			}

			for (int index = 0; index < expected.exercises.Count; index++)
			{
				var left = expected.exercises[index];
				var right = actual.exercises[index];
				if (left == null || right == null ||
					left.exerciseId != right.exerciseId ||
					left.mappedSkillId != right.mappedSkillId ||
					left.successes != right.successes ||
					left.recalls != right.recalls ||
					left.delayedRecalls != right.delayedRecalls ||
					left.stage != right.stage ||
					left.failed != right.failed ||
					left.dueTicks != right.dueTicks ||
					left.repairTicks != right.repairTicks ||
					left.lastAttempt != right.lastAttempt)
					return false;
			}

			return true;
		}
	}
}