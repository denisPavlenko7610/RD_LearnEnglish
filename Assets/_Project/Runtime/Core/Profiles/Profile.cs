using System;
using System.Collections.Generic;
using System.Linq;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class Profile
	{
		public const int CurrentVersion = 1;
		public int version = CurrentVersion;
		public int attempts;
		public string lastUnit = "";
		public string courseStartLevel = "";
		public string courseUnit = "";
		public List<ExerciseProgress> items = new();
		public List<bool> recentReviews = new();
		public List<string> confirmedLessons = new();

		public void Validate(Curriculum curriculum)
		{
			if (version != CurrentVersion ||
				attempts < 0 ||
				items == null ||
				recentReviews == null ||
				confirmedLessons == null ||
				confirmedLessons.Any(string.IsNullOrWhiteSpace) ||
				confirmedLessons.Distinct().Count() != confirmedLessons.Count ||
				recentReviews.Count > Math.Min(attempts, LearningPolicy.ReviewWindow - 1) ||
				lastUnit == null ||
				courseStartLevel == null ||
				courseUnit == null ||
				(courseStartLevel.Length > 0 && !Curriculum.Levels.Contains(courseStartLevel)) ||
				(courseUnit.Length > 0 && string.IsNullOrWhiteSpace(courseUnit)) ||
				(lastUnit.Length > 0 && string.IsNullOrWhiteSpace(lastUnit)))
				throw new ArgumentException("Unsupported or invalid profile.");

			var ids = new HashSet<string>();
			foreach (var item in items)
			{
				if (item == null ||
					string.IsNullOrWhiteSpace(item.id) ||
					!ids.Add(item.id) ||
					item.successes < 0 ||
					item.successes > attempts ||
					item.stage < 0 ||
					item.stage > LearningPolicy.ReviewStageCount ||
					item.recalls < 0 ||
					item.recalls > item.successes ||
					item.delayedRecalls < 0 ||
					item.delayedRecalls > item.recalls ||
					item.lastAttempt < 1 ||
					item.lastAttempt > attempts ||
					item.dueTicks < 0 ||
					item.dueTicks > DateTime.MaxValue.Ticks ||
					item.repairTicks < 0 ||
					item.repairTicks > DateTime.MaxValue.Ticks)
					throw new ArgumentException("Invalid exercise progress.");
			}
			if (items.Count > attempts)
				throw new ArgumentException("Invalid attempt count.");
		}

		public Profile Copy() => new()
		{
			version = version,
			attempts = attempts,
			lastUnit = lastUnit,
			courseStartLevel = courseStartLevel,
			courseUnit = courseUnit,
			recentReviews = new List<bool>(recentReviews),
			confirmedLessons = new List<string>(confirmedLessons),
			items = items.Select(x => x.Copy()).ToList()
		};
	}

	[Serializable]
	public sealed class ExerciseProgress
	{
		public string id;
		public int successes;
		public int recalls;
		public int delayedRecalls;
		public int stage;
		public bool failed;
		public long dueTicks;
		public long repairTicks;
		public int lastAttempt;
		public ExerciseProgress Copy() => (ExerciseProgress)MemberwiseClone();
	}
}