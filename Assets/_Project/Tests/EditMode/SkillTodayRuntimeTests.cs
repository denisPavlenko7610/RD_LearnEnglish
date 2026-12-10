using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class SkillTodayRuntimeTests
	{
		private static readonly DateTime Now = new(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc);

		[UnityTest]
		public IEnumerator MappedAttemptWritesV2EvidenceAndCheckpointWithoutLegacyMutation()
		{
			var state = CreatePlan(false, mapDialogueOnly: false);
			var legacyRepository = new MemoryRepository();
			var skillRepository = new MemorySkillRepository();
			var session = CreateSession(state, legacyRepository, skillRepository);
			session.StartPlan(state.Plan, Now);

			Assert.That(session.Current.id, Is.EqualTo("test.greetings.01"));
			Assert.That(session.Submit(session.Current.answers[0], Now), Is.True);
			var save = session.PersistAsync(14d).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;
			save.GetResult();

			var progress = skillRepository.Snapshot.skills.Single();
			Assert.That(progress.history, Has.Count.EqualTo(1));
			Assert.That(progress.history[0].channel, Is.EqualTo(EvidenceChannel.Writing));
			Assert.That(progress.independentCount, Is.EqualTo(1));
			Assert.That(legacyRepository.Writes, Is.Zero);
			Assert.That(skillRepository.Snapshot.sessionCheckpoint.cursor, Is.EqualTo(1));
			Assert.That(skillRepository.Snapshot.sessionCheckpoint.plan.steps[0].isSkillStep, Is.True);
		}

		[UnityTest]
		public IEnumerator FailedMappedSaveRetriesTheSameEvidenceAndCheckpoint()
		{
			var state = CreatePlan(false, mapDialogueOnly: false);
			var legacyRepository = new MemoryRepository();
			var skillRepository = new MemorySkillRepository { Fail = true };
			var session = CreateSession(state, legacyRepository, skillRepository);
			session.StartPlan(state.Plan, Now);
			Assert.That(session.Submit(session.Current.answers[0], Now), Is.True);

			var failedSave = session.PersistAsync(14d).GetAwaiter();
			while (!failedSave.IsCompleted)
				yield return null;
			Assert.Throws<IOException>(() => failedSave.GetResult());
			string attemptId = skillRepository.Snapshots[0].skills.Single().history[0].attemptId;

			skillRepository.Fail = false;
			var retry = session.PersistAsync(15d).GetAwaiter();
			while (!retry.IsCompleted)
				yield return null;
			retry.GetResult();

			Assert.That(skillRepository.Writes, Is.EqualTo(2));
			Assert.That(skillRepository.Snapshots[1].skills.Single().history, Has.Count.EqualTo(1));
			Assert.That(skillRepository.Snapshots[1].skills.Single().history[0].attemptId, Is.EqualTo(attemptId));
			Assert.That(skillRepository.Snapshot.sessionCheckpoint.activeSeconds, Is.EqualTo(15d));
			Assert.That(legacyRepository.Writes, Is.Zero);
			Assert.That(session.HasPendingSave, Is.False);
		}

		[UnityTest]
		public IEnumerator SelfReportedSelfCheckPersistsWithoutSchedulingOrAdvancingReview()
		{
			var state = CreatePlan(true, mapDialogueOnly: true);
			var legacyRepository = new MemoryRepository();
			var skillRepository = new MemorySkillRepository();
			var session = CreateSession(state, legacyRepository, skillRepository);
			session.StartPlan(state.Plan, Now);

			Assert.That(session.Current.IsDialogue, Is.True);
			Assert.That(session.Submit("Next week", Now), Is.True);
			Assert.That(session.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			var answerSave = session.PersistAsync().GetAwaiter();
			while (!answerSave.IsCompleted)
				yield return null;
			answerSave.GetResult();

			Assert.That(session.CanSelfReport, Is.True);
			Assert.That(session.ReportSelfCheck(Now.AddSeconds(1)), Is.True);
			var reportSave = session.PersistAsync().GetAwaiter();
			while (!reportSave.IsCompleted)
				yield return null;
			reportSave.GetResult();

			var progress = skillRepository.Snapshot.skills.Single();
			Assert.That(progress.history, Has.Count.EqualTo(1));
			Assert.That(progress.history[0].result, Is.EqualTo(AttemptOutcome.SelfReported));
			Assert.That(progress.history[0].channel, Is.EqualTo(EvidenceChannel.SelfReported));
			Assert.That(progress.history[0].mode, Is.EqualTo(ExerciseMode.SelfCheck));
			Assert.That(progress.recognitionCount, Is.Zero);
			Assert.That(progress.independentCount, Is.Zero);
			Assert.That(progress.stage, Is.Zero);
			Assert.That(progress.dueUtc, Is.Null);
			Assert.That(progress.needsRepair, Is.False);
			Assert.That(session.SelfReportSaved, Is.True);
			Assert.That(legacyRepository.Writes, Is.Zero);
		}

		private static LessonSession CreateSession(
			PlanState state,
			MemoryRepository legacyRepository,
			MemorySkillRepository skillRepository
		) => new(
			state.Curriculum,
			legacyRepository,
			new Profile { items = new List<ExerciseProgress>() },
			skillRepository: skillRepository,
			skillProfile: new SkillProfile(),
			skillCatalog: state.Index
		);

		private static PlanState CreatePlan(bool dialogue, bool mapDialogueOnly)
		{
			var curriculum = TestCurriculum.Create();
			curriculum.units[0].exercises = new[]
			{
				new Exercise
				{
					id = "test.greetings.01",
					prompt = "Type the phrase.",
					context = "A coworker reschedules a meeting.",
					answers = new[] { "reschedule" },
					options = Array.Empty<string>(),
					tokens = Array.Empty<string>(),
					hint = "Recall the phrase.",
					explanation = "Reschedule means to change the planned time.",
					lesson = 1,
					stage = LessonStage.Recall
				},
				new Exercise
				{
					id = "test.greetings.03",
					prompt = "What day was offered?",
					context = "A caller suggests a new appointment time.",
					answers = new[] { "Thursday" },
					options = Array.Empty<string>(),
					tokens = Array.Empty<string>(),
					dialogue = dialogue ? "A: Can you come on Thursday? B: That works for me." : null,
					hint = "Listen for the offered day.",
					explanation = "The appointment is offered for Thursday.",
					lesson = 1,
					stage = LessonStage.Recall
				}
			};
			curriculum.Validate();
			var lessons = LegacyCurriculumAdapter.Adapt(curriculum);
			const string skillId = "sense:work.reschedule";
			var skillCatalog = new SkillCatalog
			{
				skills = new[]
				{
					new SkillItem
					{
						id = skillId,
						kind = SkillKind.Sense,
						level = "A1",
						theme = "people",
						title = "Respond to an appointment time",
						meaning = "Understand or confirm an appointment time."
					}
				}
			};
			var mappings = mapDialogueOnly
				? new[]
				{
					new LegacyExerciseSkillMapping
					{
						exerciseId = "test.greetings.03",
						skillId = skillId,
						contextId = "work.appointment-day"
					}
				}
				: new[]
				{
					new LegacyExerciseSkillMapping
					{
						exerciseId = "test.greetings.01",
						skillId = skillId,
						contextId = "work.meeting-reschedule"
					}
				};
			var index = SkillCatalogIndex.Build(skillCatalog, lessons, mappings);
			var plan = SkillTodayPlanBuilder.Build(
				new SessionRequest
				{
					source = SessionPlanner.TodaySource,
					budget = 5,
					seed = 1,
					resumeUnitId = "test.greetings",
					maxRepairs = 1
				},
				curriculum,
				new Profile { items = new List<ExerciseProgress>() },
				new SkillProfile(),
				index,
				lessons,
				Now
			);
			return new PlanState(curriculum, index, plan);
		}

		private sealed class PlanState
		{
			public PlanState(Curriculum curriculum, SkillCatalogIndex index, SessionPlan plan)
			{
				Curriculum = curriculum;
				Index = index;
				Plan = plan;
			}

			public Curriculum Curriculum { get; }
			public SkillCatalogIndex Index { get; }
			public SessionPlan Plan { get; }
		}

		private sealed class MemorySkillRepository : ISkillProfileRepository
		{
			public bool Fail;
			public int Writes;
			public SkillProfile Snapshot = new();
			public readonly List<SkillProfile> Snapshots = new();

			public async Awaitable<bool> ExistsAsync()
			{
				await Awaitable.MainThreadAsync();
				return true;
			}

			public async Awaitable<SkillProfile> LoadAsync()
			{
				await Awaitable.MainThreadAsync();
				return Snapshot.Copy();
			}

			public async Awaitable SaveAsync(SkillProfile snapshot)
			{
				Writes++;
				Snapshots.Add(snapshot.Copy());
				await Awaitable.MainThreadAsync();
				if (Fail)
					throw new IOException("Simulated unavailable skill-profile storage.");

				Snapshot = snapshot.Copy();
			}
		}
	}
}