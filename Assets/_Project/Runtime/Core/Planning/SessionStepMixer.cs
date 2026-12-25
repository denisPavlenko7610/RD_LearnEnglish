using System;
using System.Collections.Generic;
using System.Linq;

namespace LearnEnglish.Core
{
	public static class SessionStepMixer
	{
		public const int MaxFormatRun = 2;
		private const int MinReviewsToHoldOneBack = 2;
		private const long RunPenalty = 1_000_000_000L;
		private const long ClosingPenalty = 1_000_000L;
		private const long NewBeforeReviewPenalty = 1_000L;
		private const int BitsPerCount = 5;
		private const int BitsPerFormat = 3;
		private static readonly int FormatCount = Enum.GetValues(typeof(CardFormat)).Length;

		public static SessionStep[] Arrange(
			IReadOnlyList<SessionStep> steps,
			Curriculum curriculum,
			Profile profile,
			SkillProfile skillProfile
		)
		{
			if (steps == null)
				throw new ArgumentNullException(nameof(steps));
			if (steps.Count < 2)
				return steps.ToArray();
			if (steps.Count >= 1 << BitsPerCount)
				throw new ArgumentException("A session plan is too long to arrange.", nameof(steps));

			var cards = steps
				.Select((step, order) => new Card(
					step,
					order,
					CardFormatPolicy.Resolve(step, curriculum, profile, skillProfile),
					IsReview(step, profile),
					ClosingRank(step, profile, skillProfile)
				))
				.ToArray();
			var closings = cards.Where(card => card.ClosingRank < Card.CannotClose).ToArray();
			if (closings.Length == 0 || cards.Count(card => card.IsReview) < MinReviewsToHoldOneBack)
				return new Search(cards, null).Best().Cards.Select(card => card.Step).ToArray();

			return closings
				.OrderByDescending(card => card.Order)
				.Select(card => new Search(cards, card).Best())
				.OrderBy(result => result.Cost)
				.First()
				.Cards
				.Select(card => card.Step)
				.ToArray();
		}

		private static bool IsReview(SessionStep step, Profile profile) => step.isSkillStep
			? step.isDueReview || step.isRepair
			: step.isRepair || profile?.items?.Any(item => item.id == step.exerciseId) == true;

		private static int ClosingRank(SessionStep step, Profile profile, SkillProfile skillProfile)
		{
			if (step.isRepair)
				return Card.CannotClose;

			if (step.isSkillStep)
			{
				var skill = skillProfile?.skills?.FirstOrDefault(progress => progress.skillId == step.skillId);
				return !step.isDueReview || skill == null || skill.needsRepair ||
					skill.lastOutcome == AttemptOutcome.Incorrect
						? Card.CannotClose
						: skill.independentCount > 0 ? 0 : skill.recognitionCount > 0 ? 1 : Card.CannotClose;
			}

			var item = profile?.items?.FirstOrDefault(progress => progress.id == step.exerciseId);
			return item == null || item.failed
				? Card.CannotClose
				: item.recalls > 0 ? 0 : item.successes > 0 ? 1 : Card.CannotClose;
		}

		private sealed class Search
		{
			private readonly Card[] _newCards;
			private readonly Card[][] _reviews;
			private readonly Card _closing;
			private readonly Dictionary<long, Choice> _known = new();

			public Search(Card[] cards, Card closing)
			{
				_closing = closing;
				_newCards = cards.Where(card => !card.IsReview).ToArray();
				_reviews = Enumerable.Range(0, FormatCount)
					.Select(format => cards
						.Where(card => card.IsReview && card != closing && (int)card.Format == format)
						.ToArray())
					.ToArray();
			}

			public (long Cost, List<Card> Cards) Best()
			{
				var taken = new int[FormatCount];
				int newIndex = 0;
				int last = FormatCount;
				int run = 0;
				long cost = Solve(newIndex, taken, last, run).Cost;
				if (_closing != null)
					cost += _closing.ClosingRank * ClosingPenalty + _reviews.Sum(queue => queue.Count(card => card.Order > _closing.Order));

				var result = new List<Card>();
				while (true)
				{
					var choice = Solve(newIndex, taken, last, run);
					if (choice.Card == null)
						break;

					result.Add(choice.Card);
					int format = (int)choice.Card.Format;
					if (choice.Card.IsReview)
						taken[format]++;
					else
						newIndex++;
					run = NextRun(format, last, run);
					last = format;
				}
				if (_closing != null)
					result.Add(_closing);
				return (cost, result);
			}

			private Choice Solve(int newIndex, int[] taken, int last, int run)
			{
				long key = Key(newIndex, taken, last, run);
				if (_known.TryGetValue(key, out var known))
					return known;

				Choice best = null;
				for (int format = 0; format < FormatCount; format++)
				{
					if (taken[format] >= _reviews[format].Length)
						continue;

					var card = _reviews[format][taken[format]];
					long cost = RunCost(format, last, run) + EarlierReviews(card, taken);
					taken[format]++;
					cost += Solve(newIndex, taken, format, NextRun(format, last, run)).Cost;
					taken[format]--;
					if (best == null || cost < best.Cost)
						best = new Choice(card, cost);
				}

				if (newIndex < _newCards.Length)
				{
					var card = _newCards[newIndex];
					int format = (int)card.Format;
					int waitingReviews = Enumerable.Range(0, FormatCount).Sum(index => _reviews[index].Length - taken[index]);
					long cost = RunCost(format, last, run) + waitingReviews * NewBeforeReviewPenalty +
						Solve(newIndex + 1, taken, format, NextRun(format, last, run)).Cost;
					if (best == null || cost < best.Cost)
						best = new Choice(card, cost);
				}

				best ??= new Choice(null, _closing == null ? 0L : RunCost((int)_closing.Format, last, run));
				_known.Add(key, best);
				return best;
			}

			private int EarlierReviews(Card card, int[] taken)
			{
				int count = 0;
				for (int format = 0; format < FormatCount; format++)
				{
					for (int index = taken[format]; index < _reviews[format].Length; index++)
					{
						if (_reviews[format][index].Order < card.Order)
							count++;
					}
				}
				return count;
			}

			private static long RunCost(int format, int last, int run) =>
				format == last && run >= MaxFormatRun ? RunPenalty : 0L;

			private static int NextRun(int format, int last, int run) =>
				format == last ? Math.Min(run + 1, MaxFormatRun) : 1;

			private static long Key(int newIndex, int[] taken, int last, int run)
			{
				long key = newIndex;
				foreach (int count in taken)
					key = key << BitsPerCount | (uint)count;
				return (key << BitsPerFormat | (uint)last) << BitsPerFormat | (uint)run;
			}
		}

		private sealed class Choice
		{
			public Choice(Card card, long cost)
			{
				Card = card;
				Cost = cost;
			}

			public Card Card { get; }
			public long Cost { get; }
		}

		private sealed class Card
		{
			public const int CannotClose = 2;

			public Card(SessionStep step, int order, CardFormat format, bool isReview, int closingRank)
			{
				Step = step;
				Order = order;
				Format = format;
				IsReview = isReview;
				ClosingRank = closingRank;
			}

			public SessionStep Step { get; }
			public int Order { get; }
			public CardFormat Format { get; }
			public bool IsReview { get; }
			public int ClosingRank { get; }
		}
	}
}
