using System.Collections;
using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class LessonOutcomeTests : LearningTestBase
	{
		protected override bool SharesCurriculum => true;

		private (LessonSession Session, Exercise Card) CreateCompletableLessonSession(
			Exercise card = null,
			bool prefersTyping = true
		)
		{
			var unit = First;
			card ??= unit.exercises.First(x =>
				x.lesson > 0 && x.options.Length == 0 && !x.HasTokens && !x.HasPairs);
			var profile = new Profile();
			foreach (var exercise in unit.exercises.Where(x => x.id != card.id))
				profile = LearningPolicy.Record(profile, unit.id, exercise, true, false, _now, false);

			var session = new LessonSession(_curriculum, new MemoryRepository(), profile)
			{
				PrefersTyping = prefersTyping
			};
			session.Start(unit, _now);
			Assert.That(session.Current, Is.SameAs(card));
			return (session, card);
		}

		private static Curriculum CreateRepairCurriculum() => new()
		{
			units = new[]
			{
				new Unit
				{
					id = "repair.unit",
					level = "A1",
					theme = "people",
					title = "Repair practice",
					goal = "Answer short questions.",
					rule = "Use the authored answer.",
					exercises = Enumerable.Range(1, 8).Select(index => new Exercise
					{
						id = "repair.exercise." + index.ToString("D2"),
						prompt = "Give answer " + index + ".",
						context = "Practice context " + index + ".",
						answers = new[] { "answer " + index },
						options = System.Array.Empty<string>(),
						hint = "Recall answer " + index + ".",
						explanation = "Answer " + index + " is the expected phrase.",
						lesson = 1,
						stage = LessonStage.Recall
					}).ToArray()
				}
			},
			placement = System.Array.Empty<PlacementItem>()
		};

		[Test]
		public void LessonCompletionConfirmsCanDoOnlyAfterIndependentTypedSuccess()
		{
			var incorrect = CreateCompletableLessonSession();
			Assert.That(incorrect.Session.Submit(incorrect.Card.answers[0] + " incorrect", _now), Is.True);
			Assert.That(incorrect.Session.LessonFinished, Is.True);
			Assert.That(incorrect.Session.CanDoConfirmed, Is.False);

			var assisted = CreateCompletableLessonSession();
			assisted.Session.UseHint();
			Assert.That(assisted.Session.Submit(assisted.Card.answers[0], _now), Is.True);
			Assert.That(assisted.Session.LessonFinished, Is.True);
			Assert.That(assisted.Session.CanDoConfirmed, Is.False);

			var guidedCard = First.exercises.First(x =>
				x.lesson > 0 && (x.options.Length > 0 || x.HasTokens || x.HasPairs)
			);
			var guided = CreateCompletableLessonSession(guidedCard);
			Assert.That(guided.Session.Submit(guided.Card.answers[0], _now), Is.True);
			Assert.That(guided.Session.LessonFinished, Is.True);
			Assert.That(guided.Session.CanDoConfirmed, Is.False);

			var blocks = CreateCompletableLessonSession(prefersTyping: false);
			Assert.That(blocks.Session.UsesBlocks, Is.True);
			Assert.That(blocks.Session.Submit(blocks.Card.answers[0], _now), Is.True);
			Assert.That(blocks.Session.CanDoConfirmed, Is.False);

			var independent = CreateCompletableLessonSession();
			Assert.That(independent.Session.Submit(independent.Card.answers[0], _now), Is.True);
			Assert.That(independent.Session.LessonFinished, Is.True);
			Assert.That(independent.Session.CanDoConfirmed, Is.True);
		}

		[UnityTest]
		public IEnumerator IncorrectAnswersUseAtMostTwoSpacedRepairsAndFinishLesson()
		{
			var curriculum = CreateRepairCurriculum();
			var unit = curriculum.units[0];
			var session = new LessonSession(curriculum, new MemoryRepository(), new Profile());
			var presented = new List<string>();
			session.Start(unit, _now);

			for (int attempt = 0; attempt < 24 && !session.LessonFinished; attempt++)
			{
				var exercise = session.Current;
				presented.Add(exercise.id);
				Assert.That(session.Submit(exercise.answers[0] + " incorrect", _now), Is.True);
				var save = session.PersistAsync().GetAwaiter();
				while (!save.IsCompleted)
					yield return null;

				save.GetResult();
				if (!session.LessonFinished)
					session.Next(_now);
			}

			Assert.That(session.LessonFinished, Is.True);
			Assert.That(presented.Distinct().Count(), Is.EqualTo(8));
			Assert.That(presented.Count - 8, Is.InRange(1, 2));
			Assert.That(presented.GroupBy(id => id).All(group => group.Count() <= 2), Is.True);
			for (int index = 1; index < presented.Count; index++)
				Assert.That(presented[index], Is.Not.EqualTo(presented[index - 1]));

			foreach (var repeat in presented
				.GroupBy(id => id)
				.Where(group => group.Count() > 1))
			{
				int first = presented.IndexOf(repeat.Key);
				int second = presented.FindIndex(first + 1, id => id == repeat.Key);
				Assert.That(second - first, Is.GreaterThanOrEqualTo(LearningPolicy.MistakeSpacing + 1));
			}
			Assert.That(session.CanDoConfirmed, Is.False);
		}

		[Test]
		public void LaterTypedReviewConfirmsCanDoExactlyOnce()
		{
			var guidedCard = First.exercises.First(x => x.lesson > 0 && (x.options.Length > 0 || x.HasTokens));
			var guided = CreateCompletableLessonSession(guidedCard);
			Assert.That(guided.Session.Submit(guided.Card.answers[0], _now), Is.True);
			Assert.That(guided.Session.CanDoConfirmed, Is.False);
			var save = guided.Session.PersistAsync().GetAwaiter();
			Assert.That(save.IsCompleted, Is.True);
			var profile = guided.Session.Profile;

			var later = _now.AddDays(2);
			var session = new LessonSession(_curriculum, new MemoryRepository(), profile) { PrefersTyping = true };
			var plan = SessionPlanner.Build(
				new SessionRequest { source = SessionPlanner.ReviewOnlySource, budget = 5, seed = 1 },
				_curriculum, profile, later);
			session.StartPlan(plan, later);
			Assert.That(session.Submit(session.Current.answers[0], later), Is.True);

			Assert.That(session.CanDoConfirmed, Is.True);
		}
	}
}