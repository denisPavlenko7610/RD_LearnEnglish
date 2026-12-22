using System;
using System.Collections;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class PersonalVocabularyTests : LearningTestBase
	{
		private static PersonalEntry CreatePersonalEntry(string id, string term, string meaning) => new()
		{
			id = id,
			term = term,
			meaning = meaning,
			createdUtc = "2026-11-18T12:00:00.0000000Z"
		};

		[Test]
		public void PersonalVocabularyBuildsStableRecallStepsForTodayAndReviewOnly()
		{
			var entry = CreatePersonalEntry("personal-issue", "issue", "a problem");
			entry.example = "There is an issue with the schedule.";
			_curriculum.SetPersonalVocabularyEntries(new[] { entry });
			var unit = _curriculum.PersonalUnitForEntry(entry.id);

			Assert.That(unit.exercises, Has.Length.EqualTo(2));
			Assert.That(unit.exercises.Select(exercise => exercise.id).Distinct().Count(), Is.EqualTo(2));
			Assert.That(unit.exercises.All(exercise => !exercise.IsDialogue && !exercise.transfer), Is.True);
			Assert.That(PersonalVocabularyCurriculumBuilder.Build(new[] { entry })[0].exercises.Select(exercise => exercise.id),
				Is.EqualTo(unit.exercises.Select(exercise => exercise.id)));

			var profile = LearningPolicy.Record(
				new Profile { lastUnit = First.id }, unit.id, unit.exercises[0], true, false,
				_now.AddDays(-3), updateResumeUnit: false
			);
			profile.items.Single(item => item.id == unit.exercises[0].id).dueTicks = _now.AddDays(-1).Ticks;
			var reviewPlan = SessionPlanner.Build(
				new SessionRequest { source = SessionPlanner.ReviewOnlySource, budget = 5, seed = 4 },
				_curriculum,
				profile,
				_now
			);
			var todayPlan = SessionPlanner.Build(
				new SessionRequest { source = SessionPlanner.TodaySource, budget = 5, seed = 4 },
				_curriculum,
				profile,
				_now
			);

			Assert.That(reviewPlan.steps, Has.Length.EqualTo(1));
			Assert.That(reviewPlan.steps[0].source, Is.EqualTo(SessionPlanner.PersonalVocabularySource));
			Assert.That(reviewPlan.steps[0].personalEntryId, Is.EqualTo(entry.id));
			Assert.That(reviewPlan.personalVocabularyVersion, Is.EqualTo(_curriculum.PersonalVocabularyVersion));
			Assert.That(todayPlan.steps.Any(step => step.source == SessionPlanner.PersonalVocabularySource), Is.True);

			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);
			Assert.That(session.PendingCount(_now), Is.EqualTo(1));
			session.UpdatePersonalVocabularyEntries(Array.Empty<PersonalEntry>());
			Assert.That(session.PendingCount(_now), Is.Zero);
			Assert.That(LearningPolicy.SelectReview(_curriculum, profile, _now), Is.Null);
		}

		[UnityTest]
		public IEnumerator PersonalVocabularyManualRecallSelfChecksUnknownAnswersWithoutClaimingMastery()
		{
			var entry = CreatePersonalEntry("personal-coffee", "coffee", "a drink");
			_curriculum.SetPersonalVocabularyEntries(new[] { entry });
			var session = new LessonSession(_curriculum, new MemoryRepository(), new Profile());
			session.StartManualPractice(_curriculum.PersonalUnitForEntry(entry.id), _now);

			Assert.That(session.CurrentIsPersonalVocabulary, Is.True);
			Assert.That(session.Submit("a different unlisted response", _now), Is.True);
			Assert.That(session.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(session.CanDoConfirmed, Is.False);
			var selfCheckSave = session.PersistAsync().GetAwaiter();
			while (!selfCheckSave.IsCompleted)
				yield return null;
			selfCheckSave.GetResult();
			Assert.That(session.Profile.attempts, Is.Zero);
			Assert.That(session.Profile.items, Is.Empty);

			session.Next(_now);
			Assert.That(session.Submit(session.Current.answers[0], _now), Is.True);
			Assert.That(session.Correct, Is.True);
			Assert.That(session.CanDoConfirmed, Is.False);
			var recallSave = session.PersistAsync().GetAwaiter();
			while (!recallSave.IsCompleted)
				yield return null;
			recallSave.GetResult();

			Assert.That(session.Profile.attempts, Is.EqualTo(1));
			Assert.That(session.Profile.items.Single().recalls, Is.EqualTo(1));
			Assert.That(session.Profile.lastUnit, Is.Empty);
			Assert.That(session.SkillProfile.skills, Is.Empty);
		}

		[UnityTest]
		public IEnumerator PersonalVocabularyCheckpointBecomesUnavailableWhenItsContentChanges()
		{
			var entry = CreatePersonalEntry("personal-meeting", "meeting", "an arranged discussion");
			_curriculum.SetPersonalVocabularyEntries(new[] { entry });
			var unit = _curriculum.PersonalUnitForEntry(entry.id);
			var profile = LearningPolicy.Record(
				new Profile { lastUnit = First.id }, unit.id, unit.exercises[0], true, false,
				_now.AddDays(-3), updateResumeUnit: false
			);
			profile.items.Single(item => item.id == unit.exercises[0].id).dueTicks = _now.AddDays(-1).Ticks;
			var repository = new MemoryRepository();
			var session = new LessonSession(_curriculum, repository, profile);
			var plan = SessionPlanner.Build(
				new SessionRequest { source = SessionPlanner.ReviewOnlySource, budget = 5, seed = 9 },
				_curriculum,
				profile,
				_now
			);
			session.StartPlan(plan, _now);
			Assert.That(session.Submit(session.Current.answers[0], _now), Is.True);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;
			save.GetResult();
			var staleCheckpoint = session.LastCheckpoint;
			Assert.That(session.HasPersonalVocabularyCheckpoint, Is.True);

			var unrelated = CreatePersonalEntry("personal-other", "other", "not in the plan");
			session.UpdatePersonalVocabularyEntries(new[] { entry, unrelated });
			Assert.That(session.CheckpointUnavailable, Is.False);
			staleCheckpoint.Validate(_curriculum);

			entry.example = "The meeting starts at nine.";
			session.UpdatePersonalVocabularyEntries(new[] { entry, unrelated });

			Assert.That(session.CheckpointUnavailable, Is.True);
			Assert.That(session.LastCheckpoint, Is.Null);
			Assert.Throws<ArgumentException>(() => staleCheckpoint.Validate(_curriculum));
		}
	}
}