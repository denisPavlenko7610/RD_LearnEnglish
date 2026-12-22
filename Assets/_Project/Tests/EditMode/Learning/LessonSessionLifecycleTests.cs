using System;
using System.Collections;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class LessonSessionLifecycleTests : LearningTestBase
	{
		[Test]
		public void LessonFinishesOnlyWithTheLastNewCardOfThatLesson()
		{
			var cards = First.exercises.Where(x => x.lesson == 1).ToArray();
			Assert.That(First.LessonCount, Is.EqualTo(First.exercises.Max(x => x.lesson)));
			Assert.That(First.LessonSize(1), Is.EqualTo(cards.Length));
			Assert.That(First.PositionInLesson(cards[0]), Is.EqualTo(1));
			Assert.That(First.PositionInLesson(cards[^1]), Is.EqualTo(cards.Length));
			var fresh = new LessonSession(_curriculum, new MemoryRepository(), new Profile());
			fresh.Start(First, _now);
			Assert.That(fresh.Submit(fresh.Current.answers[0], _now), Is.True);
			Assert.That(fresh.LessonFinished, Is.False);
			var profile = new Profile();
			foreach (var card in cards.Take(cards.Length - 1))
				profile = LearningPolicy.Record(profile, First.id, card, true, false, _now, false);
			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);
			session.Start(First, _now);
			Assert.That(session.Current, Is.SameAs(cards[^1]));
			Assert.That(session.Submit(session.Current.answers[0], _now), Is.True);
			Assert.That(session.LessonFinished, Is.True);
			profile = LearningPolicy.Record(profile, First.id, cards[^1], true, false, _now, false);
			var repeat = new LessonSession(_curriculum, new MemoryRepository(), profile);
			repeat.Start(First, _now.AddMinutes(1));
			Assert.That(repeat.Submit(repeat.Current.answers[0], _now.AddMinutes(1)), Is.True);
			Assert.That(repeat.LessonFinished, Is.False);
		}

		[UnityTest]
		public IEnumerator SessionStateMachineRejectsInvalidTransitionsAndHandlesEmptyContent()
		{
			var repository = new MemoryRepository { HoldWrites = true };
			var session = new LessonSession(_curriculum, repository, new Profile());
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Ready));
			Assert.That(session.Submit("hello", _now), Is.False);
			Assert.That(session.Skip(), Is.False);
			Assert.Throws<InvalidOperationException>(() => session.Next(_now));
			Assert.Throws<InvalidOperationException>(() => session.CompleteLesson());
			Assert.That(session.TryExit(), Is.True);

			session.Start(First, _now);
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Presenting));
			Assert.That(session.Submit(" ", _now), Is.False);
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Presenting));
			Assert.That(session.Submit(session.Current.answers[0], _now), Is.True);
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Answered));
			Assert.That(session.Submit(session.Current.answers[0], _now), Is.False);
			Assert.That(session.Profile.attempts, Is.Zero);

			var save = session.PersistAsync().GetAwaiter();
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Persisting));
			Assert.That(session.TryExit(), Is.False);
			repository.CompletePendingWrite();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Answered));
			Assert.That(session.Profile.attempts, Is.EqualTo(1));
			Assert.That(session.TryExit(), Is.True);
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Ready));
			Assert.That(session.Current, Is.Null);

			First.exercises = Array.Empty<Exercise>();
			session.Start(First, _now);
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Empty));
			Assert.That(session.Current, Is.Null);
			Assert.That(session.Submit("answer", _now), Is.False);
			Assert.That(session.TryExit(), Is.True);
		}

		[Test]
		public void SkipDoesNotRecordAnAttemptAndAllowsSafeExit()
		{
			var session = new LessonSession(_curriculum, new MemoryRepository(), new Profile());
			session.Start(First, _now);

			Assert.That(session.Skip(), Is.True);
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Answered));
			Assert.That(session.Skipped, Is.True);
			Assert.That(session.Correct, Is.False);
			Assert.That(session.HasPendingSave, Is.False);
			Assert.That(session.Profile.attempts, Is.Zero);
			Assert.That(session.Submit(session.Current.answers[0], _now), Is.False);
			Assert.That(session.Skip(), Is.False);
			Assert.That(session.TryExit(), Is.True);
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Ready));
			Assert.That(session.Profile.attempts, Is.Zero);
		}

		[UnityTest]
		public IEnumerator SavedLessonCompletionWaitsForExplicitContinue()
		{
			var cards = First.exercises.Where(x => x.lesson == 1).ToArray();
			var profile = new Profile();
			foreach (var card in cards.Take(cards.Length - 1))
				profile = LearningPolicy.Record(profile, First.id, card, true, false, _now, false);

			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);
			session.Start(First, _now);
			Assert.That(session.Current, Is.SameAs(cards[^1]));
			Assert.That(session.Submit(session.Current.answers[0], _now), Is.True);
			Assert.That(session.LessonFinished, Is.True);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			session.CompleteLesson();
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Completed));
			Assert.That(session.Current, Is.SameAs(cards[^1]));
			Assert.Throws<InvalidOperationException>(() => session.CompleteLesson());

			session.Next(_now);
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Presenting));
			Assert.That(session.Current, Is.Not.Null);
		}
	}
}