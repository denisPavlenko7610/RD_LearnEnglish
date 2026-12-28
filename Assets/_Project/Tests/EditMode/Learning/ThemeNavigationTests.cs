using System;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class ThemeNavigationTests : LearningTestBase
	{
		protected override bool SharesCurriculum => true;

		[Test]
		public void NearestUnitFollowsLevelDistanceAndSelectsTheClosestAvailableLevel()
		{
			Assert.That(_curriculum.units[_curriculum.NearestUnit("A0", null)].level, Is.EqualTo("A0"));
			Assert.That(_curriculum.units[_curriculum.NearestUnit("A1", "tech")].level, Is.EqualTo("A2"));
			var people = _curriculum.units[_curriculum.NearestUnit("B2", "people")];
			Assert.That(people.theme, Is.EqualTo("people"));
			Assert.That(people.level, Is.EqualTo("B1"));
			Assert.That(_curriculum.NearestUnit("A1", "unknown"), Is.EqualTo(-1));
		}

		[Test]
		public void ThemeRungIsTheFirstUnitBelowEightyPercentRecalledAndEndsAtTheLastUnit()
		{
			var empty = Enumerable.Empty<string>().ToHashSet();
			var fresh = ThemeLadder.Summarize(_curriculum, "tech", empty);
			var themeUnits = _curriculum.units.Where(x => x.theme == "tech").ToArray();
			Assert.That(fresh.Units, Is.EqualTo(themeUnits.Length));
			Assert.That(fresh.Total, Is.EqualTo(themeUnits.Sum(x => x.exercises.Length)));
			Assert.That(fresh.Recalled, Is.Zero);
			Assert.That(_curriculum.units[fresh.FirstUnit], Is.SameAs(themeUnits.First()));
			Assert.That(_curriculum.units[fresh.RungUnit], Is.SameAs(themeUnits.First()));
			Assert.That(_curriculum.units[fresh.LastUnit], Is.SameAs(themeUnits.Last()));

			var ids = themeUnits.First().exercises.Select(x => x.id).ToArray();
			int needed = (int)Math.Ceiling(ids.Length * ThemeLadder.RungShare);
			var below = ThemeLadder.Summarize(_curriculum, "tech", ids.Take(needed - 1).ToHashSet());
			Assert.That(_curriculum.units[below.RungUnit], Is.SameAs(themeUnits.First()));
			var enough = ThemeLadder.Summarize(_curriculum, "tech", ids.Take(needed).ToHashSet());
			Assert.That(_curriculum.units[enough.RungUnit], Is.SameAs(themeUnits[1]));
			Assert.That(enough.Recalled, Is.EqualTo(needed));

			var all = themeUnits.SelectMany(x => x.exercises).Select(x => x.id).ToHashSet();
			var done = ThemeLadder.Summarize(_curriculum, "tech", all);
			Assert.That(_curriculum.units[done.RungUnit], Is.SameAs(themeUnits.Last()));
			Assert.That(done.Recalled, Is.EqualTo(done.Total));
			var unknown = ThemeLadder.Summarize(_curriculum, "unknown", empty);
			Assert.That(unknown.Units, Is.Zero);
			Assert.That(unknown.RungUnit, Is.EqualTo(-1));
		}

		[Test]
		public void AdjacentUnitStepsThroughTheLevelsOfATheme()
		{
			Assert.That(_curriculum.units[_curriculum.AdjacentUnit("people", "A1", -1)].level, Is.EqualTo("A0"));
			Assert.That(_curriculum.units[_curriculum.AdjacentUnit("people", "A1", 1)].level, Is.EqualTo("A2"));
			Assert.That(_curriculum.AdjacentUnit("tech", "A2", -1), Is.EqualTo(-1));
			Assert.That(_curriculum.units[_curriculum.AdjacentUnit("people", "A2", 1)].level, Is.EqualTo("B1"));
		}
	}
}