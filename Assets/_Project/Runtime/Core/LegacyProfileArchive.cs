using System;
using System.Collections.Generic;
using System.Linq;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class LegacyProfileArchive
	{
		public int sourceVersion;
		public int attempts;
		public string lastUnit;
		public string resumeUnitId;
		public List<bool> recentReviews = new();
		public List<LegacyExerciseProgress> exercises = new();

		public bool IsEmpty =>
			sourceVersion == 0 &&
			attempts == 0 &&
			string.IsNullOrEmpty(lastUnit) &&
			string.IsNullOrEmpty(resumeUnitId) &&
			(recentReviews == null || recentReviews.Count == 0) &&
			(exercises == null || exercises.Count == 0);

		public void Validate()
		{
			if (sourceVersion != Profile.CurrentVersion ||
				attempts < 0 ||
				lastUnit == null ||
				(lastUnit.Length > 0 && string.IsNullOrWhiteSpace(lastUnit)) ||
				recentReviews == null ||
				recentReviews.Count > Math.Min(attempts, LearningPolicy.ReviewWindow - 1) ||
				exercises == null ||
				exercises.Count > attempts)
				throw new ArgumentException("Invalid legacy profile archive.");

			var ids = new HashSet<string>(StringComparer.Ordinal);
			foreach (var exercise in exercises)
			{
				if (exercise == null || !ids.Add(exercise.exerciseId))
					throw new ArgumentException("Legacy profile archive contains a null or duplicate exercise.");

				exercise.Validate(attempts);
			}
		}

		public LegacyProfileArchive Copy() => new()
		{
			sourceVersion = sourceVersion,
			attempts = attempts,
			lastUnit = lastUnit,
			resumeUnitId = resumeUnitId,
			recentReviews = recentReviews == null ? null : new List<bool>(recentReviews),
			exercises = exercises?.Select(exercise => exercise?.Copy()).ToList()
		};
	}

	[Serializable]
	public sealed class LegacyExerciseProgress
	{
		public string exerciseId;
		public string mappedSkillId;
		public int successes;
		public int recalls;
		public int delayedRecalls;
		public int stage;
		public bool failed;
		public long dueTicks;
		public long repairTicks;
		public int lastAttempt;

		public void Validate(int attempts)
		{
			if (string.IsNullOrWhiteSpace(exerciseId) ||
				(!string.IsNullOrEmpty(mappedSkillId) && string.IsNullOrWhiteSpace(mappedSkillId)) ||
				successes < 0 ||
				successes > attempts ||
				stage < 0 ||
				stage > LearningPolicy.ReviewStageCount ||
				recalls < 0 ||
				recalls > successes ||
				delayedRecalls < 0 ||
				delayedRecalls > recalls ||
				lastAttempt < 1 ||
				lastAttempt > attempts ||
				dueTicks < 0 ||
				dueTicks > DateTime.MaxValue.Ticks ||
				repairTicks < 0 ||
				repairTicks > DateTime.MaxValue.Ticks)
				throw new ArgumentException("Invalid archived legacy exercise progress for " + (exerciseId ?? "<missing>") + ".");
		}

		public LegacyExerciseProgress Copy() => (LegacyExerciseProgress)MemberwiseClone();
	}
}