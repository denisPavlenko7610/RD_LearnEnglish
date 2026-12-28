using System.Collections;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class LessonPracticeRoutingTests : LearningTestBase
	{
		protected override bool SharesCurriculum => true;

		[UnityTest]
		public IEnumerator MainPracticeStoresResumeUnitAndAdvancesAfterUnitCompletion()
		{
			var unit = First;
			var lastExercise = unit.exercises.Last(x =>
				x.options.Length == 0 && !x.HasTokens && !x.HasPairs && !x.HasTranscript && !x.IsOpenResponse
			);
			var profile = new Profile();
			foreach (var exercise in unit.exercises.Where(x => x != lastExercise))
				profile = LearningPolicy.Record(profile, unit.id, exercise, true, false, _now);

			var repository = new MemoryRepository();
			var session = new LessonSession(_curriculum, repository, profile) { PrefersTyping = true };
			session.Start(unit, _now);
			Assert.That(session.Current, Is.SameAs(lastExercise));
			Assert.That(session.Submit(lastExercise.answers[0], _now), Is.True);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			Assert.That(session.Profile.lastUnit, Is.EqualTo(unit.id));
			Assert.That(session.LessonFinished, Is.True);
			session.CompleteLesson();
			session.Next(_now);
			Assert.That(session.Unit, Is.SameAs(Second));
			Assert.That(session.CurrentExerciseUnit, Is.SameAs(Second));
		}

		[UnityTest]
		public IEnumerator ManualPracticeEndsAfterOneAuthoredLessonAndPreservesResumeUnit()
		{
			var cards = First.exercises.Where(x => x.lesson == 1).ToArray();
			var profile = new Profile { lastUnit = Second.id };
			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);
			session.StartManualPractice(First, _now);

			Assert.That(session.Source, Is.EqualTo(SessionPlanner.ManualPracticeSource));
			Assert.That(session.Current, Is.SameAs(cards[0]));
			for (int index = 0; index < cards.Length; index++)
			{
				Assert.That(session.Current, Is.SameAs(cards[index]));
				bool submitted = session.UsesOrder
					? session.SubmitOrder(Enumerable.Range(0, session.Order.Lines.Length).ToArray(), _now)
					: session.Submit(session.Current.answers[0], _now);
				Assert.That(submitted, Is.True);
				Assert.That(session.Profile.lastUnit, Is.EqualTo(Second.id));
				var save = session.PersistAsync().GetAwaiter();
				while (!save.IsCompleted)
					yield return null;

				save.GetResult();
				if (index == cards.Length - 1)
				{
					Assert.That(session.LessonFinished, Is.True);
					session.CompleteLesson();
				}
				else
				{
					Assert.That(session.LessonFinished, Is.False);
				}

				session.Next(_now);
			}

			Assert.That(session.State, Is.EqualTo(LessonSessionState.Completed));
			Assert.That(session.Current, Is.Null);
			Assert.That(session.Profile.lastUnit, Is.EqualTo(Second.id));
		}

		[Test]
		public void ManualPracticeStartsWithOnlyUnattemptedCardsFromTheNextLesson()
		{
			var cards = First.exercises.Where(x => x.lesson == 1).ToArray();
			var profile = new Profile();
			foreach (var card in cards.Take(cards.Length - 1))
				profile = LearningPolicy.Record(profile, First.id, card, true, false, _now);
			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);

			session.StartManualPractice(First, _now);

			Assert.That(session.Current, Is.SameAs(cards[^1]));
			Assert.That(session.Submit(cards[^1].answers[0], _now), Is.True);
			Assert.That(session.LessonFinished, Is.True);
		}

		[Test]
		public void ManualPracticeDoesNotPullDueReviewFromAnotherUnit()
		{
			var dueExercise = Second.exercises[0];
			var profile = LearningPolicy.Record(new Profile(), Second.id, dueExercise, true, false, _now);
			profile.items.Single(x => x.id == dueExercise.id).dueTicks = _now.AddDays(-1).Ticks;
			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);

			session.StartManualPractice(First, _now);

			Assert.That(session.Source, Is.EqualTo(SessionPlanner.ManualPracticeSource));
			Assert.That(session.CurrentExerciseUnit, Is.SameAs(First));
			Assert.That(First.exercises, Does.Contain(session.Current));
		}

		[Test]
		public void ManualPracticeCanFinishAfterSkippingItsLastCard()
		{
			var session = new LessonSession(_curriculum, new MemoryRepository(), new Profile());
			session.StartManualPractice(First, _now);

			while (session.Current != null)
			{
				Assert.That(session.Skip(), Is.True);
				session.Next(_now);
			}

			Assert.That(session.State, Is.EqualTo(LessonSessionState.Completed));
			Assert.That(session.TryExit(), Is.True);
		}
	}
}