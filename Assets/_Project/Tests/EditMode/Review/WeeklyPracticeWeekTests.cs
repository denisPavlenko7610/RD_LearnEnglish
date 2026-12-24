using System;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class WeeklyPracticeWeekTests
	{
		[TestCase(null)]
		[TestCase("")]
		[TestCase("unknown")]
		public void SecondsForRejectsUnknownStrand(string strand)
		{
			var exception = Assert.Throws<ArgumentException>(() => new WeeklyPracticeWeek().SecondsFor(strand));

			Assert.That(exception.ParamName, Is.EqualTo("strand"));
			Assert.That(exception.Message, Does.StartWith("Unknown practice strand."));
		}

		[TestCase(null)]
		[TestCase("")]
		[TestCase("unknown")]
		public void AddSecondsRejectsUnknownStrand(string strand)
		{
			var week = new WeeklyPracticeWeek();

			var exception = Assert.Throws<ArgumentException>(() => week.AddSeconds(strand, 1d));

			Assert.That(exception.Message, Does.StartWith("Invalid weekly practice activity."));
			Assert.That(week.TotalSeconds, Is.Zero);
		}

		[TestCase(double.NaN)]
		[TestCase(double.PositiveInfinity)]
		[TestCase(double.NegativeInfinity)]
		[TestCase(-0.1d)]
		public void AddSecondsRejectsInvalidSeconds(double seconds)
		{
			var week = new WeeklyPracticeWeek();

			var exception = Assert.Throws<ArgumentException>(() => week.AddSeconds(PracticeStrand.Input, seconds));

			Assert.That(exception.Message, Does.StartWith("Invalid weekly practice activity."));
			Assert.That(week.TotalSeconds, Is.Zero);
		}

		[TestCase(PracticeStrand.Input)]
		[TestCase(PracticeStrand.Output)]
		[TestCase(PracticeStrand.LanguageFocus)]
		[TestCase(PracticeStrand.Fluency)]
		public void AddSecondsAccumulatesKnownStrandActivityAndAllowsZero(string strand)
		{
			var week = new WeeklyPracticeWeek();

			week.AddSeconds(strand, 1.5d);
			week.AddSeconds(strand, 0d);

			Assert.That(week.SecondsFor(strand), Is.EqualTo(1.5d));
			Assert.That(week.TotalSeconds, Is.EqualTo(1.5d));
		}
	}
}