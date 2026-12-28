using System;
using System.Collections;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class LearningPolicyTests : LearningTestBase
	{
		protected override bool SharesCurriculum => true;

		[TestCase(0, 1)]
		[TestCase(1, 3)]
		[TestCase(2, 7)]
		[TestCase(3, 14)]
		[TestCase(4, 30)]
		[TestCase(LearningPolicy.ReviewStageCount, 30)]
		public void ReviewIntervalUsesExpectedDaysForEveryStage(int stage, int expectedDays)
		{
			Assert.That(LearningPolicy.ReviewInterval(stage), Is.EqualTo(expectedDays));
		}

		[Test]
		public void PhrasebookNeedsAnIndependentRecallAndNoPendingMistake()
		{
			Assert.That(LearningPolicy.InPhrasebook(null), Is.False);
			Assert.That(LearningPolicy.InPhrasebook(new ExerciseProgress { successes = 3, recalls = 0 }), Is.False);
			Assert.That(LearningPolicy.InPhrasebook(new ExerciseProgress { recalls = 1 }), Is.True);
			Assert.That(LearningPolicy.InPhrasebook(new ExerciseProgress { recalls = 2, failed = true }), Is.False);
		}

		[Test]
		public void DueReviewUsesUtcCalendarBoundaryAtMidnight()
		{
			var dueUtc = new DateTime(2026, 12, 5, 0, 0, 0, DateTimeKind.Utc);
			var item = new ExerciseProgress { id = "due.midnight", dueTicks = dueUtc.Ticks };

			Assert.That(LearningPolicy.NeedsReview(item, dueUtc.AddTicks(-1)), Is.False);
			Assert.That(LearningPolicy.NeedsReview(item, dueUtc), Is.True);
		}

		[Test]
		public void NextDueTicksReturnsTheEarliestFutureDateAndIgnoresFailedAndOverdueItems()
		{
			var profile = new Profile();
			Assert.That(LearningPolicy.NextDueTicks(profile, _now), Is.Zero);

			profile.items.Add(new ExerciseProgress { id = "a", dueTicks = _now.AddDays(-1).Ticks });
			profile.items.Add(new ExerciseProgress { id = "b", dueTicks = _now.AddDays(1).Ticks, failed = true });
			Assert.That(LearningPolicy.NextDueTicks(profile, _now), Is.Zero);

			profile.items.Add(new ExerciseProgress { id = "c", dueTicks = _now.AddDays(7).Ticks });
			profile.items.Add(new ExerciseProgress { id = "d", dueTicks = _now.AddDays(3).Ticks });
			Assert.That(LearningPolicy.NextDueTicks(profile, _now), Is.EqualTo(_now.AddDays(3).Ticks));
		}

		[Test]
		public void AnswerMutationIsDetachedAndAssistanceDoesNotEstablishMastery()
		{
			var original = new Profile();
			var assisted = LearningPolicy.Record(original, First.id, Card, true, true, _now);
			Assert.That(original.attempts, Is.Zero);
			Assert.That(original.items, Is.Empty);
			Assert.That(assisted.attempts, Is.EqualTo(1));
			Assert.That(assisted.items[0].successes, Is.Zero);
			Assert.That(assisted.items[0].recalls, Is.Zero);
		}

		[Test]
		public void AssistedRepairIsDueTomorrowWithoutChangingIndependentSchedule()
		{
			var profile = LearningPolicy.Record(new Profile(), First.id, Card, true, false, _now);
			profile = LearningPolicy.Record(profile, First.id, Card, true, false, _now.AddDays(1));
			var before = profile.items.Single();
			DateTime assistedAt = _now.AddDays(1).AddHours(1);
			profile = LearningPolicy.Record(profile, First.id, Card, true, true, assistedAt);
			var assisted = profile.items.Single();
			DateTime repairAt = assistedAt.AddDays(1);

			Assert.That(assisted.stage, Is.EqualTo(before.stage));
			Assert.That(assisted.successes, Is.EqualTo(before.successes));
			Assert.That(assisted.recalls, Is.EqualTo(before.recalls));
			Assert.That(assisted.delayedRecalls, Is.EqualTo(before.delayedRecalls));
			Assert.That(assisted.dueTicks, Is.EqualTo(before.dueTicks));
			Assert.That(assisted.repairTicks, Is.EqualTo(repairAt.Ticks));
			Assert.That(LearningPolicy.NeedsReview(assisted, assistedAt), Is.False);
			Assert.That(LearningPolicy.NeedsReview(assisted, repairAt), Is.True);
			Assert.That(LearningPolicy.SelectReview(_curriculum, profile, repairAt).id, Is.EqualTo(Card.id));
			Assert.That(LearningPolicy.NextDueTicks(profile, assistedAt), Is.EqualTo(repairAt.Ticks));
		}

		[Test]
		public void ChoiceRecognitionCannotCountAsRecallOrRetention()
		{
			var profile = LearningPolicy.Record(new Profile(), First.id, Card, true, false, _now, false);
			profile = LearningPolicy.Record(profile, First.id, Card, true, false, _now.AddDays(1), false);
			Assert.That(profile.items[0].successes, Is.EqualTo(2));
			Assert.That(profile.items[0].recalls, Is.Zero);
			Assert.That(profile.items[0].delayedRecalls, Is.Zero);
		}

		[Test]
		public void DelayedTypedRecallRequiresADueDayAndIndependentAnswer()
		{
			var profile = LearningPolicy.Record(new Profile(), First.id, Card, true, false, _now);
			long originalDue = profile.items[0].dueTicks;
			profile = LearningPolicy.Record(profile, First.id, Card, true, false, _now.AddHours(1));
			Assert.That(profile.items[0].dueTicks, Is.EqualTo(originalDue));
			Assert.That(profile.items[0].stage, Is.EqualTo(1));
			Assert.That(profile.items[0].delayedRecalls, Is.Zero);
			profile = LearningPolicy.Record(profile, First.id, Card, true, true, _now.AddDays(1));
			Assert.That(profile.items[0].delayedRecalls, Is.Zero);
			profile = LearningPolicy.Record(profile, First.id, Card, true, false, _now.AddDays(1));
			Assert.That(profile.items[0].delayedRecalls, Is.EqualTo(1));
			Assert.That(profile.items[0].dueTicks, Is.EqualTo(_now.AddDays(4).Ticks));
			Assert.That(profile.items[0].repairTicks, Is.Zero);
		}

		[Test]
		public void DueIndependentSuccessUsesOneThreeSevenFourteenAndThirtyDayIntervals()
		{
			var profile = new Profile();
			DateTime reviewAt = _now;
			int[] intervals = { 1, 3, 7, 14, 30, 30 };

			for (int index = 0; index < intervals.Length; index++)
			{
				profile = LearningPolicy.Record(profile, First.id, Card, true, false, reviewAt);
				var progress = profile.items.Single();
				Assert.That(progress.stage, Is.EqualTo(Math.Min(index + 1, LearningPolicy.ReviewStageCount)));
				Assert.That(progress.dueTicks, Is.EqualTo(reviewAt.AddDays(intervals[index]).Ticks));
				reviewAt = new DateTime(progress.dueTicks, DateTimeKind.Utc);
			}
		}

		[Test]
		public void MistakeWaitsForTwoOtherAttemptsAndSurvivesCopies()
		{
			var profile = LearningPolicy.Record(new Profile(), First.id, Card, true, false, _now.AddDays(-1));
			profile = LearningPolicy.Record(profile, First.id, Card, false, false, _now);
			var failed = profile.items.Single(x => x.id == Card.id);
			Assert.That(failed.failed, Is.True);
			Assert.That(failed.stage, Is.Zero);
			Assert.That(failed.successes, Is.EqualTo(1));
			Assert.That(failed.recalls, Is.EqualTo(1));
			Assert.That(failed.dueTicks, Is.EqualTo(_now.Ticks));
			Assert.That(failed.repairTicks, Is.Zero);
			Assert.That(LearningPolicy.SelectReview(_curriculum, profile.Copy(), _now), Is.Null);
			profile = LearningPolicy.Record(profile, First.id, First.exercises[1], true, false, _now);
			Assert.That(LearningPolicy.SelectReview(_curriculum, profile, _now), Is.Null);
			profile = LearningPolicy.Record(profile, First.id, First.exercises[2], true, false, _now);
			Assert.That(LearningPolicy.SelectReview(_curriculum, profile, _now).id, Is.EqualTo(Card.id));
			profile = LearningPolicy.Record(profile, First.id, Card, true, true, _now);
			var assisted = profile.items.Single(x => x.id == Card.id);
			Assert.That(assisted.failed, Is.True);
			Assert.That(assisted.successes, Is.EqualTo(1));
			Assert.That(assisted.recalls, Is.EqualTo(1));
			Assert.That(assisted.repairTicks, Is.EqualTo(_now.AddDays(1).Ticks));
			Assert.That(LearningPolicy.NeedsReview(assisted, _now), Is.False);
			Assert.That(LearningPolicy.NextDueTicks(profile, _now), Is.EqualTo(assisted.repairTicks));
		}

		[Test]
		public void UnsupportedVersionsAndInvalidEvidenceAreRejected()
		{
			var profile = LearningPolicy.Record(new Profile(), First.id, Card, true, false, _now);
			profile.version++;
			Assert.Throws<ArgumentException>(() => profile.Validate(_curriculum));
			profile.version = Profile.CurrentVersion;
			profile.items[0].recalls = 100;
			Assert.Throws<ArgumentException>(() => profile.Validate(_curriculum));
			profile.items[0].recalls = 1;
			profile.items[0].repairTicks = DateTime.MaxValue.Ticks + 1;
			Assert.Throws<ArgumentException>(() => profile.Validate(_curriculum));
			profile.items[0].repairTicks = 0;
			profile.items[0].id = " ";
			Assert.Throws<ArgumentException>(() => profile.Validate(_curriculum));
		}

		[Test]
		public void AssistedNewExerciseIsScheduledInsteadOfImmediatelyDue()
		{
			var assisted = LearningPolicy.Record(new Profile(), First.id, Card, true, true, _now);
			var item = assisted.items.Single(x => x.id == Card.id);
			Assert.That(item.successes, Is.Zero);
			Assert.That(item.recalls, Is.Zero);
			Assert.That(item.dueTicks, Is.Zero);
			Assert.That(item.repairTicks, Is.EqualTo(_now.AddDays(1).Ticks));
			Assert.That(LearningPolicy.NeedsReview(item, _now), Is.False);
			Assert.That(LearningPolicy.NextDueTicks(assisted, _now), Is.EqualTo(item.repairTicks));
			Assert.That(LearningPolicy.SelectReview(_curriculum, assisted, _now), Is.Null);
			Assert.That(LearningPolicy.SelectReview(_curriculum, assisted, _now.AddDays(1)), Is.SameAs(Card));
		}

		[UnityTest]
		public IEnumerator ReviewCapPersistsAcrossSessionRestarts()
		{
			var profile = new Profile();
			foreach (var exercise in First.exercises)
				profile = LearningPolicy.Record(profile, First.id, exercise, true, false, _now);
			profile.recentReviews = new() { true, false, true, false };
			var repository = new MemoryRepository();
			var session = new LessonSession(_curriculum, repository, profile);
			session.Start(Second, _now.AddDays(2));
			Assert.That(Second.exercises.Contains(session.Current), Is.True);
			session.Submit(session.Current.answers[0], _now.AddDays(2));
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			var restarted = new LessonSession(_curriculum, repository, repository.Snapshot);
			Assert.That(restarted.Profile.recentReviews.Count, Is.EqualTo(4));
			Assert.That(restarted.Profile.lastUnit, Is.EqualTo(Second.id));
		}

		[UnityTest]
		public IEnumerator TopicPracticeRespectsMistakeSpacingWhenReviewsAreCapped()
		{
			var profile = new Profile();
			foreach (var card in First.exercises.Skip(1))
				profile = LearningPolicy.Record(profile, First.id, card, true, false, _now);
			profile = LearningPolicy.Record(profile, First.id, Card, false, false, _now);
			profile.recentReviews = new() { true, false, true, false };
			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);
			session.Start(First, _now);
			Assert.That(session.Current.id, Is.Not.EqualTo(Card.id));
			session.Submit(session.Current.answers[0], _now);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			session.Next(_now);
			Assert.That(session.Current.id, Is.Not.EqualTo(Card.id));
			session.Submit(session.Current.answers[0], _now);
			save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			session.Next(_now);
			Assert.That(session.Current.id, Is.EqualTo(Card.id));
		}

		[UnityTest]
		public IEnumerator DueReviewUsesNewContextAndRecordsRecallUnderOriginalId()
		{
			var unit = _curriculum.units.Single(x => x.id == "b1.phrasal-actions");
			var card = unit.exercises[0];
			var repository = new MemoryRepository();
			var fresh = new LessonSession(_curriculum, repository, new Profile());
			fresh.Start(unit, _now);
			Assert.That(fresh.UsesChoices, Is.True);
			Assert.That(fresh.AlternateContext, Is.Null);
			var recognized = LearningPolicy.Record(new Profile(), unit.id, card, true, false, _now, false);
			var session = new LessonSession(_curriculum, repository, recognized);
			session.Start(unit, _now);
			Assert.That(session.AlternateContext, Is.Null);
			var due = _now.AddDays(1);
			session.Start(unit, due);
			Assert.That(session.AlternateContext.context, Does.Contain("radio"));
			Assert.That(session.UsesChoices, Is.False);
			Assert.That(session.Submit("turn it off", due), Is.True);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			var saved = repository.Snapshot.items.Single();
			Assert.That(saved.id, Is.EqualTo(card.id));
			Assert.That(saved.delayedRecalls, Is.EqualTo(1));
			Assert.That(session.TryExit(), Is.True);
			session.Start(unit, due.AddDays(3));
			Assert.That(session.Current.id, Is.EqualTo(card.id));
			Assert.That(session.AlternateContext, Is.Null);
		}

		[UnityTest]
		public IEnumerator GlobalReviewPreservesResumeUnitAndSelectedCoursePosition()
		{
			var selected = First;
			var owner = _curriculum.units.Single(x => x.id == "b1.phrasal-actions");
			var reviewCard = owner.exercises[0];
			var profile = LearningPolicy.Record(new Profile(), owner.id, reviewCard, true, false, _now.AddDays(-10));
			foreach (var exercise in selected.exercises)
				profile = LearningPolicy.Record(profile, selected.id, exercise, true, false, _now.AddDays(-10));

			string resumeUnit = _curriculum.units[0].id;
			profile.lastUnit = resumeUnit;
			var repository = new MemoryRepository();
			var session = new LessonSession(_curriculum, repository, profile);
			session.Start(selected, _now);
			Assert.That(session.Current, Is.SameAs(reviewCard));
			Assert.That(_curriculum.UnitFor(session.Current.id), Is.SameAs(owner));
			Assert.That(session.CurrentExerciseUnit, Is.SameAs(owner));
			Assert.That(session.Unit, Is.SameAs(selected));
			Assert.That(session.LessonFinished, Is.False);
			Assert.That(session.Submit(reviewCard.answers[0], _now), Is.True);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			Assert.That(session.Profile.items.Single(x => x.id == reviewCard.id).recalls, Is.EqualTo(2));
			Assert.That(session.Profile.lastUnit, Is.EqualTo(resumeUnit));
			session.Next(_now);
			Assert.That(session.Unit, Is.SameAs(selected));
		}
	}
}