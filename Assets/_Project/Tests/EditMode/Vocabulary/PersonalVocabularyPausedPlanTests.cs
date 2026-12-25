using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using RD.Save;
using UnityEngine;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class PersonalVocabularyPausedPlanTests : LearningTestBase
	{
		private PersonalEntry _meeting;
		private PersonalEntry _issue;
		private MemoryRepository _repository;
		private LessonSession _session;

		[SetUp]
		public void SetUpEntries()
		{
			_meeting = Entry("personal-meeting", "meeting", "an arranged discussion");
			_issue = Entry("personal-issue", "issue", "a problem");
			_curriculum.SetPersonalVocabularyEntries(new[] { _meeting, _issue });
			_repository = new MemoryRepository();
			_session = new LessonSession(_curriculum, _repository, new Profile());
		}

		[UnityTest]
		public IEnumerator UnrelatedEntryKeepsThePausedPlan()
		{
			yield return PausePlan(1, PersonalStep(_meeting), CourseStep(0));

			bool dropped = _session.UpdatePersonalVocabularyEntries(
				new[] { _meeting, _issue, Entry("personal-other", "other", "not in the plan") }
			);

			Assert.That(dropped, Is.False);
			Assert.That(_session.LastCheckpoint.plan.steps, Has.Length.EqualTo(2));
		}

		[UnityTest]
		public IEnumerator ChangedPendingEntryLeavesTheOtherSteps()
		{
			yield return PausePlan(1, CourseStep(0), PersonalStep(_meeting), PersonalStep(_issue), CourseStep(1));

			_meeting.example = "The meeting starts at nine.";
			bool dropped = _session.UpdatePersonalVocabularyEntries(new[] { _meeting, _issue });

			Assert.That(dropped, Is.True);
			Assert.That(_session.CheckpointUnavailable, Is.False);
			var checkpoint = _session.LastCheckpoint;
			checkpoint.Validate(_curriculum);
			Assert.That(checkpoint.cursor, Is.EqualTo(1));
			Assert.That(checkpoint.plan.steps.Select(step => step.exerciseId), Is.EqualTo(new[]
			{
				First.exercises[0].id, PersonalStep(_issue).exerciseId, First.exercises[1].id
			}));
			_session.RestorePlan(checkpoint, _now);
			Assert.That(_session.Current.id, Is.EqualTo(PersonalStep(_issue).exerciseId));
			yield return SkipStep();
			Assert.That(_session.Current.id, Is.EqualTo(First.exercises[1].id));
			yield return SkipStep();
			Assert.That(_session.PlanCompleted, Is.True);
			_repository.Checkpoint.Validate(_curriculum);
		}

		[UnityTest]
		public IEnumerator DeletedAnsweredEntryKeepsTheNextStepAndEarlierOutcomes()
		{
			yield return PausePlan(3, CourseStep(0), PersonalStep(_meeting), CourseStep(1), CourseStep(2));
			var before = _session.LastCheckpoint;

			_session.UpdatePersonalVocabularyEntries(new[] { _issue });

			var checkpoint = _session.LastCheckpoint;
			checkpoint.Validate(_curriculum);
			Assert.That(checkpoint.cursor, Is.EqualTo(2));
			Assert.That(checkpoint.outcomes.Select(outcome => outcome.attemptId),
				Is.EqualTo(new[] { before.outcomes[0].attemptId, before.outcomes[2].attemptId }));
			Assert.That(checkpoint.outcomes.Select(outcome => outcome.stepIndex), Is.EqualTo(new[] { 0, 1 }));
			Assert.That(checkpoint.activeSeconds, Is.EqualTo(before.activeSeconds));
			_session.RestorePlan(checkpoint, _now);
			Assert.That(_session.Current.id, Is.EqualTo(First.exercises[2].id));
		}

		[UnityTest]
		public IEnumerator DeletedLastAnswerUsesTheEarlierAttemptId()
		{
			yield return PausePlan(2, CourseStep(0), PersonalStep(_meeting), CourseStep(1));

			_session.UpdatePersonalVocabularyEntries(new[] { _issue });

			var checkpoint = _session.LastCheckpoint;
			checkpoint.Validate(_curriculum);
			Assert.That(checkpoint.attemptId, Is.EqualTo(checkpoint.outcomes.Single().attemptId));
		}

		[UnityTest]
		public IEnumerator DeletedOnlyAnswerResumesAtTheFirstRemainingStep()
		{
			yield return PausePlan(1, PersonalStep(_meeting), CourseStep(0));

			_session.UpdatePersonalVocabularyEntries(new[] { _issue });

			var checkpoint = _session.LastCheckpoint;
			checkpoint.Validate(_curriculum);
			Assert.That(checkpoint.cursor, Is.Zero);
			_session.RestorePlan(checkpoint, _now);
			Assert.That(_session.Current.id, Is.EqualTo(First.exercises[0].id));
			Assert.That(_session.PlanStepNumber, Is.EqualTo(1));
			Assert.That(_session.PlanStepCount, Is.EqualTo(1));
		}

		[UnityTest]
		public IEnumerator PlanWithoutRemainingStepsIsForgottenAndANewPlanCanStart()
		{
			yield return PausePlan(1, PersonalStep(_meeting), PersonalStep(_meeting, 1));

			bool dropped = _session.UpdatePersonalVocabularyEntries(new[] { _issue });

			Assert.That(dropped, Is.True);
			Assert.That(_session.LastCheckpoint, Is.Null);
			Assert.That(_session.CheckpointUnavailable, Is.False);
			Assert.DoesNotThrow(() => _session.StartPlan(Plan(CourseStep(0)), _now));
		}

		[UnityTest]
		public IEnumerator RestartDropsTheChangedStepFromTheStoredPlan()
		{
			string directory = Path.GetFullPath(Path.Combine("TestResults", "paused-plan", Guid.NewGuid().ToString("N")));
			var store = new SaveStore(directory);
			yield return PausePlan(1, CourseStep(0), PersonalStep(_meeting), CourseStep(1));
			var save = new ProfileRepository(store, _curriculum)
				.SaveAsync(_session.Profile, _session.LastCheckpoint).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;
			save.GetResult();
			var skillSave = new SkillProfileRepository(store, _curriculum)
				.SaveAsync(new SkillProfile { sessionCheckpoint = _session.LastCheckpoint }).GetAwaiter();
			while (!skillSave.IsCompleted)
				yield return null;
			skillSave.GetResult();

			_meeting.meaning = "a planned talk";
			_curriculum.SetPersonalVocabularyEntries(new[] { _meeting, _issue });
			var load = new ProfileRepository(store, _curriculum).LoadStateAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;
			var state = load.GetResult();
			var skillRepository = new SkillProfileRepository(store, _curriculum);
			var skillLoad = skillRepository.LoadAsync().GetAwaiter();
			while (!skillLoad.IsCompleted)
				yield return null;
			var skillProfile = skillLoad.GetResult();

			Assert.That(state.checkpointUnavailable, Is.False);
			Assert.That(state.checkpoint.plan.steps.Select(step => step.exerciseId),
				Is.EqualTo(new[] { First.exercises[0].id, First.exercises[1].id }));
			Assert.That(skillRepository.CheckpointUnavailable, Is.False);
			Assert.That(JsonUtility.ToJson(skillProfile.sessionCheckpoint), Is.EqualTo(JsonUtility.ToJson(state.checkpoint)));
		}

		[UnityTest]
		public IEnumerator SaveSlotsThatDifferOnlyByADroppedStepDoNotConflict()
		{
			yield return PausePlan(1, CourseStep(0), PersonalStep(_meeting), CourseStep(1));
			var earlier = _session.LastCheckpoint;
			yield return SkipStep();
			var later = _session.LastCheckpoint;
			later.activeSeconds = earlier.activeSeconds + 5d;
			_curriculum.SetPersonalVocabularyEntries(new[] { _issue });

			var choice = LessonCheckpointStore.Choose(
				later.WithoutChangedPersonalEntries(_curriculum),
				earlier.WithoutChangedPersonalEntries(_curriculum)
			);

			Assert.That(choice.Conflict, Is.False);
			Assert.That(choice.InSkillProfile, Is.False);
			Assert.That(choice.Checkpoint.activeSeconds, Is.EqualTo(later.activeSeconds));
		}

		[Test]
		public void MissionProgressSurvivesWhenEveryPersonalStepIsDropped()
		{
			var plan = Plan(PersonalStep(_meeting));
			plan.mission = new MissionSessionPlan { missionId = "mission.reschedule" };
			var checkpoint = new SessionCheckpoint
			{
				plan = plan,
				cursor = 1,
				outcomes = new[]
				{
					new SessionStepOutcome { exerciseId = plan.steps[0].exerciseId, attemptId = "exercise-attempt" }
				},
				missionCheckpoint = new MissionRunCheckpoint(),
				contentVersion = plan.contentVersion,
				attemptId = "mission-attempt"
			};
			_curriculum.SetPersonalVocabularyEntries(new[] { _issue });

			var remaining = checkpoint.WithoutChangedPersonalEntries(_curriculum);

			Assert.That(remaining.plan.steps, Is.Empty);
			Assert.That(remaining.outcomes, Is.Empty);
			Assert.That(remaining.cursor, Is.Zero);
			Assert.That(remaining.plan.mission, Is.Not.Null);
			Assert.That(remaining.missionCheckpoint, Is.Not.Null);
			Assert.That(remaining.attemptId, Is.EqualTo("mission-attempt"));
			Assert.That(checkpoint.plan.steps, Has.Length.EqualTo(1));
		}

		private IEnumerator PausePlan(int answered, params SessionStep[] steps)
		{
			_session.StartPlan(Plan(steps), _now);
			for (int index = 0; index < answered; index++)
				yield return SkipStep();
			Assert.That(_session.TryExit(), Is.True);
			_session.LastCheckpoint.Validate(_curriculum);
		}

		private IEnumerator SkipStep()
		{
			if (_session.State == LessonSessionState.Ready)
				_session.RestorePlan(_session.LastCheckpoint, _now);
			Assert.That(_session.Skip(), Is.True);
			var save = _session.PersistAsync(4d).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;
			save.GetResult();
			_session.Next(_now);
		}

		private SessionPlan Plan(params SessionStep[] steps) => new()
		{
			id = "plan.paused-personal",
			source = SessionPlanner.TodaySource,
			resumeUnitId = First.id,
			budget = 5,
			steps = steps,
			maxRepairs = 2,
			plannedUtc = _now.ToString("O", CultureInfo.InvariantCulture),
			contentVersion = SessionPlanner.ContentVersion
		};

		private SessionStep CourseStep(int index) => new()
		{
			unitId = First.id,
			exerciseId = First.exercises[index].id
		};

		private SessionStep PersonalStep(PersonalEntry entry, int direction = 0) => new()
		{
			unitId = PersonalVocabularyCurriculumBuilder.UnitId(entry.id),
			exerciseId = PersonalVocabularyCurriculumBuilder.ExerciseId(entry.id, direction == 0),
			source = SessionPlanner.PersonalVocabularySource,
			personalEntryId = entry.id,
			personalEntryVersion = _curriculum.PersonalEntryVersion(entry.id)
		};

		private static PersonalEntry Entry(string id, string term, string meaning) => new()
		{
			id = id,
			term = term,
			meaning = meaning,
			createdUtc = "2026-11-18T12:00:00.0000000Z"
		};
	}
}
