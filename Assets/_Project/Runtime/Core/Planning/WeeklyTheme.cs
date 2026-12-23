using System;
using System.Collections.Generic;

namespace LearnEnglish.Core
{
	public static class WeeklyTheme
	{
		public const int LessonGoal = 3;
		private static readonly DateTime FirstMonday = new(2026, 1, 5, 0, 0, 0, DateTimeKind.Utc);

		public static int WeekOf(DateTime utcNow) => (int)Math.Floor((utcNow - FirstMonday).TotalDays / 7);

		public static string ThemeOf(DateTime utcNow)
		{
			int index = WeekOf(utcNow) % Themes.Ids.Length;
			return Themes.Ids[index < 0 ? index + Themes.Ids.Length : index];
		}
	}

	[Serializable]
	public sealed class WeeklyThemeProgress
	{
		public int week;
		public List<string> lessons = new();
		public int postcards;

		public int LessonsIn(DateTime utcNow) => week == WeeklyTheme.WeekOf(utcNow) ? lessons.Count : 0;

		public bool Record(string theme, string lessonId, DateTime utcNow)
		{
			if (string.IsNullOrWhiteSpace(lessonId))
				throw new ArgumentException("Lesson id is required.", nameof(lessonId));

			if (theme != WeeklyTheme.ThemeOf(utcNow))
				return false;

			int currentWeek = WeeklyTheme.WeekOf(utcNow);
			if (week != currentWeek)
			{
				week = currentWeek;
				lessons.Clear();
			}
			if (lessons.Count >= WeeklyTheme.LessonGoal || lessons.Contains(lessonId))
				return false;

			lessons.Add(lessonId);
			if (lessons.Count == WeeklyTheme.LessonGoal)
				postcards++;
			return true;
		}

		public void Validate()
		{
			if (postcards < 0 || lessons == null || lessons.Count > WeeklyTheme.LessonGoal ||
				lessons.Exists(string.IsNullOrWhiteSpace))
				throw new ArgumentException("Invalid weekly theme progress.");
		}

		public WeeklyThemeProgress Copy() => new()
		{
			week = week,
			lessons = new List<string>(lessons),
			postcards = postcards
		};
	}
}
