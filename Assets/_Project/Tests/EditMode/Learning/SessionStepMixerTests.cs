using System;
using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class SessionStepMixerTests
	{
		private static readonly DateTime Now = new(2026, 12, 25, 12, 0, 0, DateTimeKind.Utc);

		[Test]
		public void ReviewsBreakARunOfNewCardsWithoutChangingTheirAuthoredOrder()
		{
			var plan = Arrange(
				Review("r1", Kind.Blocks),
				Review("r2", Kind.Blocks),
				Review("r3", Kind.Blocks),
				New("n1", Kind.Choice),
				New("n2", Kind.Choice),
				New("n3", Kind.Choice),
				New("n4", Kind.Choice)
			);

			Assert.That(LongestRun(plan.Select(id => id[0] == 'n' ? Kind.Choice : Kind.Blocks)), Is.EqualTo(SessionStepMixer.MaxFormatRun));
			Assert.That(plan.Where(id => id.StartsWith("n", StringComparison.Ordinal)),
				Is.EqualTo(new[] { "n1", "n2", "n3", "n4" }));
			Assert.That(plan.Take(2), Is.EqualTo(new[] { "r1", "r2" }));
		}

		[Test]
		public void DueReviewsStayFirstAndInDueOrderWhenNoRunIsTooLong()
		{
			var plan = Arrange(
				Review("r1", Kind.Choice),
				Review("r2", Kind.Blocks),
				Review("r3", Kind.Choice),
				New("n1", Kind.Blocks),
				New("n2", Kind.Choice)
			);

			Assert.That(plan, Is.EqualTo(new[] { "r1", "r2", "r3", "n1", "n2" }));
		}

		[Test]
		public void ReviewsOfOneFormatAreSeparatedByOtherReviews()
		{
			var plan = Arrange(
				Review("r1", Kind.Choice),
				Review("r2", Kind.Choice),
				Review("r3", Kind.Choice),
				Review("r4", Kind.Blocks),
				New("n1", Kind.Pairs)
			);

			Assert.That(plan, Is.EqualTo(new[] { "r1", "r2", "r4", "r3", "n1" }));
		}

		[Test]
		public void PlanEndsOnARecalledCardBeforeAMerelyRecognisedOne()
		{
			var plan = Arrange(
				Review("recalled", Kind.Typing, 2, 1),
				Review("recognised", Kind.Typing, 1),
				Review("failed", Kind.Choice),
				New("n1", Kind.Choice),
				New("n2", Kind.Pairs)
			);

			Assert.That(plan, Is.EqualTo(new[] { "recognised", "failed", "n1", "n2", "recalled" }));
		}

		[Test]
		public void PlanEndsOnACardAnsweredBeforeWhenNothingWasRecalled()
		{
			var plan = Arrange(
				Review("answered", Kind.Typing, 1),
				Review("unsure", Kind.Choice),
				New("n1", Kind.Pairs)
			);

			Assert.That(plan, Is.EqualTo(new[] { "unsure", "n1", "answered" }));
		}

		[Test]
		public void OnlyDueReviewOpensThePlanInsteadOfWaitingForItsEnd()
		{
			var plan = Arrange(Review("recalled", Kind.Typing, 2, 1), New("n1", Kind.Choice), New("n2", Kind.Pairs));

			Assert.That(plan, Is.EqualTo(new[] { "recalled", "n1", "n2" }));
		}

		[Test]
		public void FailedReviewNeverClosesThePlan()
		{
			var failed = Review("failed", Kind.Choice, 3, 3);
			failed.Progress.failed = true;

			Assert.That(Arrange(failed, New("n1", Kind.Pairs)), Is.EqualTo(new[] { "failed", "n1" }));
		}

		[Test]
		public void UnavoidableRunKeepsEveryCardAndTheAuthoredOrder()
		{
			var ids = Enumerable.Range(1, 6).Select(index => "n" + index).ToArray();

			Assert.That(Arrange(ids.Select(id => New(id, Kind.Choice)).ToArray()), Is.EqualTo(ids));
		}

		[Test]
		public void TodayPlannerMixesWhileReviewOnlyKeepsDueOrder()
		{
			var cards = Enumerable.Range(1, 5).Select(index => Review("r" + index, index < 4 ? Kind.Choice : Kind.Blocks))
				.ToArray();
			for (int index = 0; index < cards.Length; index++)
				cards[index].Progress.dueTicks = Now.AddDays(index - 10).Ticks;
			var curriculum = CurriculumOf(cards);
			var profile = ProfileOf(cards);

			var today = Plan(SessionPlanner.TodaySource, curriculum, profile);
			var reviewOnly = Plan(SessionPlanner.ReviewOnlySource, curriculum, profile);

			Assert.That(today, Is.EqualTo(new[] { "r1", "r2", "r4", "r3", "r5" }));
			Assert.That(reviewOnly, Is.EqualTo(new[] { "r1", "r2", "r3", "r4", "r5" }));
		}

		private enum Kind
		{
			Choice,
			Blocks,
			Pairs,
			Typing
		}

		private static string[] Plan(string source, Curriculum curriculum, Profile profile) => SessionPlanner.Build(
			new SessionRequest { source = source, budget = 5, seed = 3, maxRepairs = 2 },
			curriculum,
			profile,
			Now
		).steps.Select(step => step.exerciseId).ToArray();

		private static string[] Arrange(params TestCard[] cards)
		{
			var steps = cards.Select(card => new SessionStep { unitId = "unit", exerciseId = card.Exercise.id }).ToArray();
			return SessionStepMixer.Arrange(steps, CurriculumOf(cards), ProfileOf(cards), null)
				.Select(step => step.exerciseId)
				.ToArray();
		}

		private static int LongestRun(IEnumerable<Kind> plan)
		{
			int longest = 0;
			int run = 0;
			Kind? previous = null;
			foreach (var kind in plan)
			{
				run = kind == previous ? run + 1 : 1;
				previous = kind;
				longest = Math.Max(longest, run);
			}
			return longest;
		}

		private static Curriculum CurriculumOf(TestCard[] cards) => new()
		{
			units = new[] { new Unit { id = "unit", level = "B1", exercises = cards.Select(card => card.Exercise).ToArray() } }
		};

		private static Profile ProfileOf(TestCard[] cards) => new()
		{
			attempts = 20,
			items = cards.Where(card => card.Progress != null).Select(card => card.Progress).ToList()
		};

		private static TestCard New(string id, Kind kind) => new(id, kind, null);

		private static TestCard Review(string id, Kind kind, int successes = 0, int recalls = 0) => new(
			id,
			kind,
			new ExerciseProgress { id = id, successes = successes, recalls = recalls, dueTicks = Now.AddDays(-1).Ticks }
		);

		private sealed class TestCard
		{
			public TestCard(string id, Kind kind, ExerciseProgress progress)
			{
				Kind = kind;
				Progress = progress;
				Exercise = new Exercise
				{
					id = id,
					answers = new[] { "we agree" },
					options = kind == Kind.Choice ? new[] { "we agree", "we agrees" } : Array.Empty<string>(),
					tokens = kind == Kind.Blocks ? new[] { "we", "agree" } : null,
					pairs = kind == Kind.Pairs
						? new[]
						{
							new MatchPair { left = "a", right = "1" },
							new MatchPair { left = "b", right = "2" },
							new MatchPair { left = "c", right = "3" }
						}
						: null,
					openResponse = kind == Kind.Typing
				};
			}

			public Kind Kind { get; }
			public Exercise Exercise { get; }
			public ExerciseProgress Progress { get; }
		}
	}
}
