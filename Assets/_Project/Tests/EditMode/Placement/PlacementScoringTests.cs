using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class PlacementScoringTests : LearningTestBase
	{
		private PlacementCheck NewPlacement() => new(_curriculum.placement);

		private static void AnswerBand(PlacementCheck check, string level, params bool[] correct)
		{
			foreach (bool right in correct)
			{
				Assert.That(check.Current.level, Is.EqualTo(level));
				check.Answer(right ? check.Current.answer : check.Current.options.First(x => x != check.Current.answer));
			}
		}

		[Test]
		public void PlacementClimbsToTheTopWhenEveryLevelIsPassed()
		{
			var check = NewPlacement();
			foreach (string level in PlacementCheck.Levels)
				AnswerBand(check, level, true, true, true, true, true, true);

			Assert.That(check.Finished, Is.True);
			Assert.That(check.Answered, Is.EqualTo(24));
			var result = check.Result;
			Assert.That(result.Level, Is.EqualTo("B2"));
			Assert.That(result.ReachedTop, Is.True);
			Assert.That(result.Bands.All(x => x.Passed && x.Correct == 6 && x.Asked == 6), Is.True);
			Assert.Throws<System.InvalidOperationException>(() => check.Answer("anything"));
		}

		[Test]
		public void PlacementStopsWhenPassMarkIsNoLongerReachableAndCountsDontKnowAsAMiss()
		{
			var check = NewPlacement();
			AnswerBand(check, "A1", true, true, true, true, true, true);
			check.Answer(null);
			Assert.That(check.Finished, Is.False);
			check.Answer(null);
			Assert.That(check.Finished, Is.False);
			check.Answer(null);
			Assert.That(check.Finished, Is.True);
			var result = check.Result;
			Assert.That(result.Level, Is.EqualTo("A1"));
			Assert.That(result.ReachedTop, Is.False);
			Assert.That(result.Bands.Count, Is.EqualTo(2));
			Assert.That(result.Bands[1].Asked, Is.EqualTo(3));
			Assert.That(result.Bands[1].Correct, Is.Zero);
			Assert.That(result.Bands[1].Passed, Is.False);
		}

		[Test]
		public void PlacementContinuesAfterTwoMissesWhenPassMarkRemainsReachable()
		{
			var check = NewPlacement();
			AnswerBand(check, "A1", false, false);
			Assert.That(check.Finished, Is.False);
			Assert.That(check.Current.level, Is.EqualTo("A1"));

			AnswerBand(check, "A1", true, true, true, true);
			Assert.That(check.Finished, Is.False);
			Assert.That(check.Current.level, Is.EqualTo("A2"));
			Assert.That(check.Answered, Is.EqualTo(6));
		}

		[Test]
		public void PlacementPassesALevelWithFourOfSixAndRecommendsStartWhenA1IsNotPassed()
		{
			var passing = NewPlacement();
			AnswerBand(passing, "A1", false, true, false, true, true, true);
			Assert.That(passing.Finished, Is.False);
			Assert.That(passing.Current.level, Is.EqualTo("A2"));

			var failing = NewPlacement();
			AnswerBand(failing, "A1", true, false, true, false, true, false);
			Assert.That(failing.Finished, Is.True);
			Assert.That(failing.Result.Level, Is.EqualTo(PlacementCheck.StartLevel));
			Assert.That(failing.Result.Bands.Single().Correct, Is.EqualTo(3));
			Assert.Throws<System.InvalidOperationException>(() => _ = NewPlacement().Result);
		}

		[Test]
		public void PlacementNeedsSixItemsPerLevelAndRejectsBrokenItems()
		{
			Assert.Throws<System.ArgumentException>(() => new PlacementCheck(_curriculum.placement.Skip(1).ToArray()));

			_curriculum.placement[0].options[1] = _curriculum.placement[0].options[0];
			Assert.Throws<System.ArgumentException>(() => _curriculum.Validate());
		}
	}
}