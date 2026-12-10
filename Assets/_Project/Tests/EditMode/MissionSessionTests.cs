using System;
using System.Collections;
using System.IO;
using LearnEnglish;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class MissionSessionTests
	{
		[Test]
		public void MissionPlanPrunesExerciseStepsToFitMissionAndSeparateTransferCost()
		{
			var content = CreateContent();
			var plan = CreatePlan(10);
			plan.steps = new[]
			{
				new SessionStep { unitId = "unit.test", exerciseId = "exercise.one", estimatedSeconds = 240 },
				new SessionStep { unitId = "unit.test", exerciseId = "exercise.two", estimatedSeconds = 240 }
			};

			var attached = MissionSessionPlanBuilder.Attach(
				plan,
				content.Mission,
				content.Catalog,
				content.Index,
				content.TransferVariant.id
			);

			Assert.That(attached.steps, Has.Length.EqualTo(1));
			Assert.That(attached.EstimatedSeconds, Is.EqualTo(375));
			Assert.That(attached.EstimatedSeconds, Is.LessThanOrEqualTo(attached.budget * 60));
			Assert.That(plan.steps, Has.Length.EqualTo(2));
			Assert.That(attached.mission.transfer.contextId, Is.EqualTo("dentist-call"));
		}

		[Test]
		public void MissionPlanRejectsTransferInTheMissionContext()
		{
			var content = CreateContent();
			content.TransferVariant.contextId = content.Mission.contextId;

			Assert.Throws<ArgumentException>(() => MissionSessionPlanBuilder.Attach(
				CreatePlan(10),
				content.Mission,
				content.Catalog,
				content.Index,
				content.TransferVariant.id
			));
		}

		[Test]
		public void MissionPlanCanBeOmittedWhenMissionAndTransferExceedTheBudget()
		{
			var content = CreateContent();
			content.Mission.estimatedSeconds = 200;
			content.TransferVariant.estimatedSeconds = 200;
			var plan = CreatePlan(5);

			Assert.That(MissionSessionPlanBuilder.TryAttach(
				plan,
				content.Mission,
				content.Catalog,
				content.Index,
				content.TransferVariant.id,
				out var attached
			), Is.False);

			Assert.That(attached.mission, Is.Null);
			Assert.That(plan.mission, Is.Null);
		}

		[UnityTest]
		public IEnumerator FailedMissionCheckpointRetriesPersistenceAndRestoresWithoutReplayingNode()
		{
			var content = CreateContent();
			var curriculum = TestCurriculum.Create();
			var repository = new MemoryRepository { Fail = true };
			var profile = new Profile();
			var plan = MissionSessionPlanBuilder.Attach(
				CreatePlan(5),
				content.Mission,
				content.Catalog,
				content.Index,
				content.TransferVariant.id
			);
			var session = new MissionSession(
				curriculum,
				content.Mission,
				content.Catalog,
				content.Index,
				plan,
				repository,
				profile
			);

			var failedSave = session.SubmitResponseAsync(
				null,
				new AnswerEvaluation(AnswerOutcome.Incorrect, EvidenceChannel.Writing),
				false,
				12.5d
			).GetAwaiter();
			while (!failedSave.IsCompleted)
				yield return null;

			Assert.Throws<IOException>(() => failedSave.GetResult());
			Assert.That(session.State, Is.EqualTo(MissionSessionState.SaveError));
			Assert.That(session.CurrentNodeId, Is.EqualTo("node-clarify"));
			Assert.That(repository.Writes, Is.EqualTo(1));
			var failedCheckpoint = repository.SaveStates[0].checkpoint;
			Assert.That(failedCheckpoint.missionCheckpoint.evidence, Has.Length.EqualTo(1));
			Assert.That(failedCheckpoint.activeSeconds, Is.EqualTo(12.5d));

			repository.Fail = false;
			var retry = session.RetrySaveAsync().GetAwaiter();
			while (!retry.IsCompleted)
				yield return null;

			retry.GetResult();
			Assert.That(repository.Writes, Is.EqualTo(2));
			Assert.That(session.HasPendingSave, Is.False);
			Assert.That(
				JsonUtility.ToJson(repository.SaveStates[1].checkpoint),
				Is.EqualTo(JsonUtility.ToJson(failedCheckpoint))
			);
			Assert.That(repository.Snapshot.attempts, Is.Zero);
			Assert.That(profile.attempts, Is.Zero);

			var resumed = new MissionSession(
				curriculum,
				content.Mission,
				content.Catalog,
				content.Index,
				plan,
				repository,
				repository.Snapshot,
				repository.Checkpoint
			);
			Assert.That(resumed.CurrentNodeId, Is.EqualTo("node-clarify"));
			Assert.That(resumed.Evidence, Has.Length.EqualTo(1));
			Assert.That(resumed.Evidence[0].AttemptId,
				Is.EqualTo(failedCheckpoint.missionCheckpoint.evidence[0].attemptId));
			Assert.That(resumed.State, Is.EqualTo(MissionSessionState.Running));
		}

		[UnityTest]
		public IEnumerator SkillMissionCheckpointStaysInTheSkillProfileOwner()
		{
			var content = CreateContent();
			var curriculum = TestCurriculum.Create();
			var legacyRepository = new MemoryRepository();
			var skillRepository = new MemorySkillRepository();
			var plan = CreatePlan(5);
			plan.contentVersion = SessionPlanner.SkillContentVersion;
			plan.steps = new[]
			{
				new SessionStep
				{
					unitId = "test.greetings",
					exerciseId = "test.greetings.01",
					estimatedSeconds = 30,
					isSkillStep = true,
					skillId = "chunk:reschedule",
					contextId = "clinic-call",
					mode = ExerciseMode.TypedRecall,
					needsIndependentRecall = true
				}
			};
			plan = MissionSessionPlanBuilder.Attach(
				plan,
				content.Mission,
				content.Catalog,
				content.Index,
				content.TransferVariant.id
			);
			var checkpoint = new SessionCheckpoint
			{
				plan = plan.Copy(),
				cursor = 1,
				outcomes = new[]
				{
					new SessionStepOutcome
					{
						stepIndex = 0,
						exerciseId = "test.greetings.01",
						attemptId = "exercise-attempt-01",
						correct = true,
						answerOutcome = AnswerOutcome.Correct.ToString(),
						isMainPractice = true
					}
				},
				activeSeconds = 30d,
				contentVersion = SessionPlanner.SkillContentVersion,
				attemptId = "exercise-attempt-01"
			};
			var skillProfile = new SkillProfile { sessionCheckpoint = checkpoint.Copy() };
			var session = new MissionSession(
				curriculum,
				content.Mission,
				content.Catalog,
				content.Index,
				plan,
				legacyRepository,
				new Profile(),
				checkpoint,
				skillRepository,
				skillProfile
			);

			var save = session.SubmitResponseAsync(
				null,
				new AnswerEvaluation(AnswerOutcome.Incorrect, EvidenceChannel.Writing),
				false,
				45d
			).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			Assert.That(legacyRepository.Writes, Is.Zero);
			Assert.That(skillRepository.Writes, Is.EqualTo(1));
			Assert.That(skillRepository.Snapshot.sessionCheckpoint.missionCheckpoint.evidence, Has.Length.EqualTo(1));
			Assert.That(skillRepository.Snapshot.sessionCheckpoint.activeSeconds, Is.EqualTo(45d));
		}

		private static SessionPlan CreatePlan(int budget) => new()
		{
			id = "plan.mission.test",
			source = SessionPlanner.TodaySource,
			budget = budget,
			steps = Array.Empty<SessionStep>(),
			contentVersion = SessionPlanner.ContentVersion,
			plannedUtc = "2026-12-10T12:00:00Z"
		};

		private static MissionContent CreateContent()
		{
			var catalog = new SkillCatalog
			{
				skills = new[]
				{
					Skill("chunk:reschedule", SkillKind.Chunk, "Reschedule an appointment."),
					Skill("intent:request_change", SkillKind.Intent, "Ask to change an arrangement.")
				}
			};
			var lesson = new LessonDefinition
			{
				id = "lesson.reschedule",
				title = "Reschedule an appointment",
				goal = "I can ask to move an appointment.",
				skillIds = new[] { "chunk:reschedule" },
				level = "A2",
				theme = "work",
				variants = new[]
				{
					new ExerciseVariant
					{
						id = "variant.reschedule.transfer",
						primarySkillId = "chunk:reschedule",
						contextId = "dentist-call",
						lessonId = "lesson.reschedule",
						mode = ExerciseMode.TypedRecall,
						difficulty = 2,
						stage = LessonStage.Recall,
						estimatedSeconds = 35,
						answers = new[] { "Could we move the appointment?" },
						prompt = "Ask to move the appointment.",
						context = "You need to call the dentist.",
						hint = "Start with Could we...",
						explanation = "Use a polite request to change the time.",
						status = UnitStatus.Reviewed
					}
				}
			};
			var skillIndex = SkillCatalogIndex.Build(catalog, new[] { lesson });
			var mission = new MissionDefinition
			{
				id = "mission.reschedule.call",
				contentVersion = MissionDefinition.CurrentContentVersion,
				goal = "Ask to reschedule an appointment.",
				role = "A customer calling a clinic.",
				introduction = "The appointment time no longer works.",
				contextId = "clinic-call",
				startNodeId = "node-start",
				finalNodeId = "node-final",
				primarySkillIds = new[] { "chunk:reschedule" },
				estimatedSeconds = 100,
				nodes = new[]
				{
					InteractiveNode("node-start", "node-clarify", "node-final"),
					InteractiveNode("node-clarify", "node-final", "node-final"),
					new MissionNode { id = "node-final", npcLine = "Thanks, that works." }
				}
			};
			return new MissionContent(catalog, skillIndex, mission, lesson.variants[0]);
		}

		private static SkillItem Skill(string id, string kind, string meaning) => new()
		{
			id = id,
			kind = kind,
			level = "A2",
			theme = "work",
			title = id,
			meaning = meaning
		};

		private static MissionNode InteractiveNode(string id, string fallback, string next) => new()
		{
			id = id,
			npcLine = "Would another time work for you?",
			learnerPrompt = "Ask to choose a different time.",
			hint = "Start with a polite request.",
			fallbackNodeId = fallback,
			transitions = new[]
			{
				new MissionTransition { intentId = "intent:request_change", nextNodeId = next }
			}
		};

		private sealed class MissionContent
		{
			public MissionContent(SkillCatalog catalog, SkillCatalogIndex index, MissionDefinition mission, ExerciseVariant transferVariant)
			{
				Catalog = catalog;
				Index = index;
				Mission = mission;
				TransferVariant = transferVariant;
			}

			public SkillCatalog Catalog { get; }
			public SkillCatalogIndex Index { get; }
			public MissionDefinition Mission { get; }
			public ExerciseVariant TransferVariant { get; }
		}

		private sealed class MemorySkillRepository : ISkillProfileRepository
		{
			public int Writes { get; private set; }
			public SkillProfile Snapshot { get; private set; }

			public async Awaitable<bool> ExistsAsync()
			{
				await Awaitable.MainThreadAsync();
				return Snapshot != null;
			}

			public async Awaitable<SkillProfile> LoadAsync()
			{
				await Awaitable.MainThreadAsync();
				return Snapshot?.Copy() ?? new SkillProfile();
			}

			public async Awaitable SaveAsync(SkillProfile snapshot)
			{
				await Awaitable.MainThreadAsync();
				Writes++;
				Snapshot = snapshot.Copy();
			}
		}
	}
}