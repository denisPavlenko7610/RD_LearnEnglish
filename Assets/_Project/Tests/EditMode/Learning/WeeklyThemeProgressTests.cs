using System;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class WeeklyThemeProgressTests
	{
		private static readonly DateTime Monday = new(2026, 12, 21, 9, 0, 0, DateTimeKind.Utc);

		[TestCase(null)]
		[TestCase("")]
		[TestCase(" ")]
		public void RecordRejectsMissingLessonIdWithoutChangingProgress(string lessonId)
		{
			var progress = new WeeklyThemeProgress
			{
				week = WeeklyTheme.WeekOf(Monday),
				postcards = 2
			};
			progress.lessons.Add("existing#lesson");

			var exception = Assert.Throws<ArgumentException>(() => progress.Record("unknown", lessonId, Monday));

			Assert.That(exception.ParamName, Is.EqualTo("lessonId"));
			Assert.That(exception.Message, Does.StartWith("Lesson id is required."));
			Assert.That(progress.week, Is.EqualTo(WeeklyTheme.WeekOf(Monday)));
			Assert.That(progress.lessons, Is.EqualTo(new[] { "existing#lesson" }));
			Assert.That(progress.postcards, Is.EqualTo(2));
		}
	}
}