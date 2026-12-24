using System;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class CelebrationTests
	{
		private static readonly DateTime Monday = new(2026, 12, 21, 9, 0, 0, DateTimeKind.Utc);

		[Test]
		public void EmptyProfileHasNoMilestones()
		{
			var progress = Milestones.Evaluate(new Profile(), OneCardCourse());

			Assert.That(progress.Count, Is.EqualTo(Milestones.All.Count));
			Assert.That(progress.Any(item => item.Earned), Is.False);
		}

		[Test]
		public void AssistedSuccessCountsAsPractisedButNotAsRecall()
		{
			var profile = new Profile();
			profile.items.Add(new ExerciseProgress { id = "card", successes = 1 });

			var earned = Milestones.Evaluate(profile, OneCardCourse())
				.Where(item => item.Earned)
				.Select(item => item.Milestone.Id);

			Assert.That(earned, Is.EquivalentTo(new[] { "FirstStep", "Topic1" }));
		}

		[Test]
		public void ValueNeverExceedsTheGoal()
		{
			var profile = new Profile();
			for (int index = 0; index < 12; index++)
				profile.items.Add(new ExerciseProgress { id = "item" + index, successes = 1, recalls = 1 });

			var ten = Milestones.Evaluate(profile, OneCardCourse()).Single(item => item.Milestone.Id == "Recall10");

			Assert.That(ten.Value, Is.EqualTo(10));
			Assert.That(ten.Earned, Is.True);
		}

		[TestCase(2026, 1, 4, 23, 59, 59, -1)]
		[TestCase(2026, 1, 5, 0, 0, 0, 0)]
		[TestCase(2026, 1, 7, 12, 30, 0, 0)]
		[TestCase(2026, 1, 11, 23, 59, 59, 0)]
		[TestCase(2026, 1, 12, 0, 0, 0, 1)]
		public void WeekOfReturnsExpectedIndexAcrossMondayBoundaries(int year, int month, int day, int hour, int minute, int second, int expectedWeek)
		{
			var utcNow = new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);

			Assert.That(WeeklyTheme.WeekOf(utcNow), Is.EqualTo(expectedWeek));
		}

		[Test]
		public void WeeklyThemeIsStableInsideAWeekAndVisitsEverySubject()
		{
			Assert.That(WeeklyTheme.ThemeOf(Monday.AddDays(6)), Is.EqualTo(WeeklyTheme.ThemeOf(Monday)));
			Assert.That(WeeklyTheme.ThemeOf(Monday.AddDays(7)), Is.Not.EqualTo(WeeklyTheme.ThemeOf(Monday)));
			var themes = Enumerable.Range(0, Themes.Ids.Length).Select(week => WeeklyTheme.ThemeOf(Monday.AddDays(week * 7)));
			Assert.That(themes, Is.EquivalentTo(Themes.Ids));
			Assert.That(Themes.Ids, Does.Contain(WeeklyTheme.ThemeOf(new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc))));
		}

		[Test]
		public void ThreeDifferentLessonsEarnOnePostcardThatSurvivesTheNextWeek()
		{
			var progress = new WeeklyThemeProgress();
			string theme = WeeklyTheme.ThemeOf(Monday);

			Assert.That(progress.Record("unknown", "a#1", Monday), Is.False);
			Assert.That(progress.Record(theme, "a#1", Monday), Is.True);
			Assert.That(progress.Record(theme, "a#1", Monday), Is.False);
			Assert.That(progress.Record(theme, "a#2", Monday), Is.True);
			Assert.That(progress.postcards, Is.Zero);
			Assert.That(progress.Record(theme, "b#1", Monday), Is.True);
			Assert.That(progress.postcards, Is.EqualTo(1));
			Assert.That(progress.Record(theme, "b#2", Monday), Is.False);
			Assert.That(progress.LessonsIn(Monday.AddDays(7)), Is.Zero);
			Assert.That(progress.postcards, Is.EqualTo(1));
			Assert.DoesNotThrow(progress.Validate);
		}

		[TestCase("A1", "A2", false)]
		[TestCase("A2", "A2", true)]
		[TestCase("B1", "A2", true)]
		[TestCase("B1", "B2", false)]
		public void DialogueIsNeverHarderThanTheCardsOfThePlan(string cardLevel, string missionLevel, bool suits)
		{
			var curriculum = OneCardCourse();
			curriculum.units[0].level = cardLevel;
			var plan = new SessionPlan { steps = new[] { new SessionStep { exerciseId = "card" } } };

			Assert.That(MissionLevelPolicy.Suits(plan, missionLevel, curriculum), Is.EqualTo(suits));
		}

		private static Curriculum OneCardCourse() => new()
		{
			units = new[] { new Unit { id = "unit", level = "A1", exercises = new[] { new Exercise { id = "card" } } } }
		};
	}
}
