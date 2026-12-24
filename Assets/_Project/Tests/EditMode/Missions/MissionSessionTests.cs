using System;
using System.Collections;
using System.IO;
using System.Linq;
using LearnEnglish;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public class MissionTestBase
	{
		protected static void CompleteMissionWithAuthoredResponses(
			MissionRunner runner,
			MissionDefinition mission,
			string attemptPrefix
		)
		{
			var step = 0;
			while (runner.State != MissionRunState.Completed)
			{
				Assert.That(step, Is.LessThan(mission.nodes.Length));
				var node = mission.nodes.Single(item => item.id == runner.CurrentNodeId);
				Assert.That(node.transitions, Is.Not.Null);
				var transition = node.transitions[0];
				var response = MissionResponseEvaluator.Evaluate(node, transition.responseAlternatives[0]);
				Assert.That(response.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct), node.id);
				Assert.That(runner.SubmitResponse(
					response.IntentId,
					response.Evaluation,
					false,
					attemptPrefix + "-" + step
				), Is.True);
				step++;
			}

			Assert.That(runner.GetResult().CanDoConfirmed, Is.False);
		}

		protected static ExerciseVariant AssertReviewedTransfer(
			MissionContentCatalog content,
			MissionContentEntry entry,
			string lessonId,
			string expectedContextId
		)
		{
			var transfer = content.EligibleTransferLessons.Single(lesson => lesson.id == lessonId).variants.Single();
			Assert.That(transfer.status, Is.EqualTo(UnitStatus.Reviewed));
			Assert.That(transfer.contextId, Is.EqualTo(expectedContextId));
			Assert.That(transfer.contextId, Is.Not.EqualTo(entry.mission.contextId));
			Assert.That(entry.mission.primarySkillIds, Does.Contain(transfer.primarySkillId));
			var missionResponses = entry.mission.nodes
				.Where(node => node.transitions != null)
				.SelectMany(node => node.transitions)
				.SelectMany(transition => transition.responseAlternatives)
				.ToArray();
			Assert.That(transfer.answers.Intersect(missionResponses), Is.Empty);
			foreach (string answer in transfer.answers)
			{
				Assert.That(
					AnswerEvaluator.EvaluateTypedRecall(answer, transfer.answers, EvidenceChannel.Writing).Outcome,
					Is.EqualTo(AnswerOutcome.Correct)
				);
			}

			return transfer;
		}

		protected static void SubmitUnclearResponse(
			MissionRunner runner,
			MissionDefinition mission,
			string nodeId,
			string fallbackNodeId,
			string attemptId
		)
		{
			Assert.That(runner.CurrentNodeId, Is.EqualTo(nodeId));
			var node = mission.nodes.Single(item => item.id == nodeId);
			var response = MissionResponseEvaluator.Evaluate(node, "Nice weather today.");
			Assert.That(response.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(runner.SubmitResponse(response.IntentId, response.Evaluation, false, attemptId), Is.True);
			Assert.That(runner.CurrentNodeId, Is.EqualTo(fallbackNodeId));
		}

		protected static void SubmitAuthoredResponse(
			MissionRunner runner,
			MissionDefinition mission,
			string nodeId,
			string expectedNextNodeId,
			string attemptId
		)
		{
			Assert.That(runner.CurrentNodeId, Is.EqualTo(nodeId));
			var node = mission.nodes.Single(item => item.id == nodeId);
			var response = MissionResponseEvaluator.Evaluate(node, node.transitions[0].responseAlternatives[0]);
			Assert.That(response.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(runner.SubmitResponse(response.IntentId, response.Evaluation, false, attemptId), Is.True);
			Assert.That(runner.CurrentNodeId, Is.EqualTo(expectedNextNodeId));
		}

		protected static SessionPlan CreatePlan(int budget) => new()
		{
			id = "plan.mission.test",
			source = SessionPlanner.TodaySource,
			budget = budget,
			steps = Array.Empty<SessionStep>(),
			contentVersion = SessionPlanner.ContentVersion,
			plannedUtc = "2026-12-10T12:00:00Z"
		};

		protected static SessionPlan CreateMissionPlan(MissionContent content, int budget, bool includeSkillStep = false)
		{
			var plan = CreatePlan(budget);
			if (includeSkillStep)
			{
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
			}

			return MissionSessionPlanBuilder.Attach(
				plan,
				content.Mission,
				content.Catalog,
				content.Index,
				content.TransferVariant.id
			);
		}

		protected static SessionCheckpoint CreateSkillCheckpoint(SessionPlan plan, int cursor = 1)
		{
			return new SessionCheckpoint
			{
				plan = plan.Copy(),
				cursor = cursor,
				outcomes = cursor == 0
					? Array.Empty<SessionStepOutcome>()
					: new[]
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
				contentVersion = plan.contentVersion,
				attemptId = cursor == 0 ? "mission-attempt-01" : "exercise-attempt-01"
			};
		}

		protected static MissionContent CreateContent()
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
				new MissionTransition
				{
					intentId = "intent:request_change",
					nextNodeId = next,
					responseAlternatives = new[] { "Could we move the appointment?" }
				}
			}
		};

		protected sealed class MissionContent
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

		protected sealed class MemorySkillRepository : ISkillProfileRepository
		{
			public int Writes { get; private set; }
			public SkillProfile Snapshot { get; private set; }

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

	public sealed class MissionSessionTests
		: MissionTestBase
	{
		[TestCase("curriculum")]
		[TestCase("definition")]
		[TestCase("catalog")]
		[TestCase("skillCatalog")]
		[TestCase("plan")]
		public void MissionSessionRejectsNullRequiredArguments(string argumentName)
		{
			var content = CreateContent();
			var curriculum = TestCurriculum.Create();
			var definition = content.Mission;
			var catalog = content.Catalog;
			var skillCatalog = content.Index;
			var plan = CreateMissionPlan(content, 10);
			switch (argumentName)
			{
				case "curriculum":
					curriculum = null;
					break;
				case "definition":
					definition = null;
					break;
				case "catalog":
					catalog = null;
					break;
				case "skillCatalog":
					skillCatalog = null;
					break;
				case "plan":
					plan = null;
					break;
			}

			var exception = Assert.Throws<ArgumentNullException>(() => new MissionSession(
				curriculum,
				definition,
				catalog,
				skillCatalog,
				plan,
				new MemoryRepository(),
				new Profile(),
				checkpointInSkillProfile: false
			));

			Assert.That(exception.ParamName, Is.EqualTo(argumentName));
		}

		[TestCase("skillRepository", "A skill-version mission plan requires its skill profile repository.")]
		[TestCase("skillProfile", "A skill-version mission plan requires its loaded skill profile.")]
		[TestCase("repository", "A legacy mission plan requires its v1 profile repository.")]
		[TestCase("profile", "A legacy mission plan requires its v1 profile.")]
		public void MissionSessionRejectsMissingCheckpointOwner(string argumentName, string message)
		{
			var content = CreateContent();
			bool skillVersion = argumentName == "skillRepository" || argumentName == "skillProfile";
			var plan = CreateMissionPlan(content, 10, skillVersion);
			IProfileRepository repository = new MemoryRepository();
			Profile profile = new();
			ISkillProfileRepository skillRepository = new MemorySkillRepository();
			SkillProfile skillProfile = new();
			switch (argumentName)
			{
				case "skillRepository":
					skillRepository = null;
					break;
				case "skillProfile":
					skillProfile = null;
					break;
				case "repository":
					repository = null;
					break;
				case "profile":
					profile = null;
					break;
			}

			var exception = Assert.Throws<ArgumentException>(() => new MissionSession(
				TestCurriculum.Create(),
				content.Mission,
				content.Catalog,
				content.Index,
				plan,
				repository,
				profile,
				skillRepository: skillRepository,
				skillProfile: skillProfile,
				checkpointInSkillProfile: skillVersion
			));

			Assert.That(exception.ParamName, Is.EqualTo(argumentName));
			Assert.That(exception.Message, Does.StartWith(message));
		}

		[Test]
		public void MissionSessionRequiresSavedSkillCheckpointToBeResumedOrResolved()
		{
			var content = CreateContent();
			var plan = CreateMissionPlan(content, 10, true);
			var skillProfile = new SkillProfile { sessionCheckpoint = CreateSkillCheckpoint(plan) };

			var exception = Assert.Throws<ArgumentException>(() => new MissionSession(
				TestCurriculum.Create(),
				content.Mission,
				content.Catalog,
				content.Index,
				plan,
				new MemoryRepository(),
				new Profile(),
				skillRepository: new MemorySkillRepository(),
				skillProfile: skillProfile
			));

			Assert.That(exception.ParamName, Is.EqualTo("skillProfile"));
			Assert.That(exception.Message, Does.StartWith("A saved skill mission checkpoint must be resumed or explicitly resolved."));
		}

		[Test]
		public void MissionSessionRejectsCheckpointOwnedByAnotherSkillProfile()
		{
			var content = CreateContent();
			var plan = CreateMissionPlan(content, 10, true);
			var checkpoint = CreateSkillCheckpoint(plan);
			var skillProfile = new SkillProfile { sessionCheckpoint = checkpoint.Copy() };
			checkpoint.activeSeconds += 1d;

			var exception = Assert.Throws<ArgumentException>(() => new MissionSession(
				TestCurriculum.Create(),
				content.Mission,
				content.Catalog,
				content.Index,
				plan,
				new MemoryRepository(),
				new Profile(),
				checkpoint,
				new MemorySkillRepository(),
				skillProfile
			));

			Assert.That(exception.ParamName, Is.EqualTo("checkpoint"));
			Assert.That(exception.Message, Does.StartWith("Mission checkpoint does not match the skill profile checkpoint owner."));
		}

		[TestCase("planId")]
		[TestCase("cursor")]
		public void MissionSessionRejectsCheckpointThatDoesNotFinishPlannedExercises(string mismatch)
		{
			var content = CreateContent();
			var plan = CreateMissionPlan(content, 10, true);
			var checkpoint = CreateSkillCheckpoint(plan);
			if (mismatch == "planId")
				checkpoint.plan.id = "plan.mission.other";
			else
			{
				checkpoint.cursor = 0;
				checkpoint.outcomes = Array.Empty<SessionStepOutcome>();
				checkpoint.attemptId = "mission-attempt-01";
			}
			var skillProfile = new SkillProfile { sessionCheckpoint = checkpoint.Copy() };

			var exception = Assert.Throws<ArgumentException>(() => new MissionSession(
				TestCurriculum.Create(),
				content.Mission,
				content.Catalog,
				content.Index,
				plan,
				new MemoryRepository(),
				new Profile(),
				checkpoint,
				new MemorySkillRepository(),
				skillProfile
			));

			Assert.That(exception.ParamName, Is.EqualTo("checkpoint"));
			Assert.That(exception.Message, Does.StartWith("Mission session must resume from the completed exercise portion of its plan."));
		}

		[Test]
		public void MissionSessionRejectsPlanWithUncommittedExerciseSteps()
		{
			var content = CreateContent();
			var plan = CreateMissionPlan(content, 10, true);

			var exception = Assert.Throws<ArgumentException>(() => new MissionSession(
				TestCurriculum.Create(),
				content.Mission,
				content.Catalog,
				content.Index,
				plan,
				new MemoryRepository(),
				new Profile(),
				skillRepository: new MemorySkillRepository(),
				skillProfile: new SkillProfile()
			));

			Assert.That(exception.ParamName, Is.EqualTo("checkpoint"));
			Assert.That(exception.Message, Does.StartWith("A mission cannot start before the planned exercise steps are committed."));
		}

		[TestCase("missing-id")]
		[TestCase("missing-mission")]
		[TestCase("missing-steps")]
		[TestCase("mission-id")]
		[TestCase("mission-context")]
		[TestCase("mission-duration")]
		[TestCase("content-version")]
		[TestCase("source")]
		[TestCase("budget")]
		public void MissionSessionRejectsPlanThatDoesNotMatchAuthoredMission(string mismatch)
		{
			var content = CreateContent();
			var plan = CreateMissionPlan(content, 10);
			switch (mismatch)
			{
				case "missing-id":
					plan.id = " ";
					break;
				case "missing-mission":
					plan.mission = null;
					break;
				case "missing-steps":
					plan.steps = null;
					break;
				case "mission-id":
					plan.mission.missionId = "mission.other";
					break;
				case "mission-context":
					plan.mission.missionContextId = "other.context";
					break;
				case "mission-duration":
					plan.mission.estimatedSeconds++;
					break;
				case "content-version":
					plan.contentVersion = "unsupported";
					break;
				case "source":
					plan.source = SessionPlanner.ManualPracticeSource;
					break;
				case "budget":
					plan.budget = 1;
					break;
			}

			var exception = Assert.Throws<ArgumentException>(() => new MissionSession(
				TestCurriculum.Create(),
				content.Mission,
				content.Catalog,
				content.Index,
				plan,
				new MemoryRepository(),
				new Profile(),
				checkpointInSkillProfile: false
			));

			Assert.That(exception.ParamName, Is.EqualTo("plan"));
			Assert.That(exception.Message, Does.StartWith("Mission session plan does not match the authored mission."));
		}

		[TestCase("missing-variant")]
		[TestCase("legacy-variant")]
		[TestCase("skill-id")]
		[TestCase("context")]
		[TestCase("duration")]
		[TestCase("variant-primary-skill")]
		[TestCase("non-recall-mode")]
		[TestCase("over-budget")]
		public void MissionSessionRejectsTransferPlanThatNoLongerMatchesAuthoredVariant(string mismatch)
		{
			var content = CreateContent();
			var plan = CreateMissionPlan(content, 5);
			switch (mismatch)
			{
				case "missing-variant":
					plan.mission.transfer.variantId = "missing.variant";
					break;
				case "legacy-variant":
					content.TransferVariant.isLegacy = true;
					break;
				case "skill-id":
					plan.mission.transfer.skillId = "intent:request_change";
					break;
				case "context":
					plan.mission.transfer.contextId = "home.office";
					break;
				case "duration":
					plan.mission.transfer.estimatedSeconds++;
					break;
				case "variant-primary-skill":
					content.TransferVariant.primarySkillId = "intent:request_change";
					break;
				case "non-recall-mode":
					content.TransferVariant.mode = ExerciseMode.Listening;
					break;
				case "over-budget":
					plan.steps = new[] { new SessionStep { estimatedSeconds = 200 } };
					break;
			}

			var exception = Assert.Throws<ArgumentException>(() => new MissionSession(
				TestCurriculum.Create(),
				content.Mission,
				content.Catalog,
				content.Index,
				plan,
				new MemoryRepository(),
				new Profile(),
				checkpointInSkillProfile: false
			));

			Assert.That(exception.ParamName, Is.EqualTo("plan"));
			Assert.That(exception.Message, Does.StartWith("Mission transfer plan no longer matches an authored independent variant."));
		}

		[Test]
		public void MissionSessionAcceptsPlanThatMatchesAuthoredMissionAndTransfer()
		{
			var content = CreateContent();
			var plan = CreateMissionPlan(content, 10);

			Assert.DoesNotThrow(() => new MissionSession(
				TestCurriculum.Create(),
				content.Mission,
				content.Catalog,
				content.Index,
				plan,
				new MemoryRepository(),
				new Profile(),
				checkpointInSkillProfile: false
			));
		}

		[Test]
		public void MeetingMissionRecoversFromIncorrectRescheduleAndKeepsScenarioGoalSeparateFromCanDo()
		{
			var catalog = JsonUtility.FromJson<SkillCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource).text
			);
			var content = JsonUtility.FromJson<MissionContentCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.MissionContentResource).text
			);
			content.Validate(catalog);
			var entry = content.FindEntry("mission.meeting-reschedule");

			Assert.That(entry, Is.Not.Null);
			Assert.That(entry.mission.nodes, Has.Length.EqualTo(5));

			var curriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var lessonCanDos = curriculum.units
				.Where(unit => unit.id == "a2.agree-on-time" || unit.id == "a2.reschedule-meeting")
				.SelectMany(unit => unit.canDo);
			Assert.That(lessonCanDos, Does.Not.Contain(entry.mission.goal));

			var runner = new MissionRunner(entry.mission, catalog);
			Assert.That(runner.SubmitResponse(
				null,
				new AnswerEvaluation(AnswerOutcome.Incorrect, EvidenceChannel.Writing),
				false,
				"meeting-reschedule-incorrect"
			), Is.True);
			Assert.That(runner.CurrentNodeId, Is.EqualTo("meeting-reschedule-clarify"));

			var retryNode = entry.mission.nodes.Single(node => node.id == runner.CurrentNodeId);
			var request = MissionResponseEvaluator.Evaluate(retryNode, "Could we move the meeting to Friday morning?");
			Assert.That(request.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(runner.SubmitResponse(request.IntentId, request.Evaluation, false, "meeting-reschedule-request"), Is.True);
			Assert.That(runner.CurrentNodeId, Is.EqualTo("meeting-time-offer"));

			var offerNode = entry.mission.nodes.Single(node => node.id == runner.CurrentNodeId);
			var confirmation = MissionResponseEvaluator.Evaluate(offerNode, "Friday at 10 a.m. works for me.");
			Assert.That(confirmation.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(runner.SubmitResponse(
				confirmation.IntentId,
				confirmation.Evaluation,
				false,
				"meeting-time-confirmation"
			), Is.True);

			Assert.That(runner.State, Is.EqualTo(MissionRunState.Completed));
			Assert.That(runner.GetResult().CanDoConfirmed, Is.False);
			var transfer = content.EligibleTransferLessons.Single(lesson => lesson.id == "lesson.meeting-time-transfer")
				.variants.Single();
			Assert.That(transfer.contextId, Is.EqualTo("home.neighbor-visit"));
			Assert.That(transfer.contextId, Is.Not.EqualTo(entry.mission.contextId));
		}

		[Test]
		public void DailyStandupMissionResumesAfterIncorrectAnswerAndCompletesItsSeparateTransfer()
		{
			var catalog = JsonUtility.FromJson<SkillCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource).text
			);
			var content = JsonUtility.FromJson<MissionContentCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.MissionContentResource).text
			);
			content.Validate(catalog);
			var entry = content.FindEntry("mission.daily-standup");
			var runner = new MissionRunner(entry.mission, catalog);

			Assert.That(runner.SubmitResponse(
				string.Empty,
				new AnswerEvaluation(AnswerOutcome.Incorrect, EvidenceChannel.Writing),
				false,
				"daily-standup-incorrect"
			), Is.True);
			Assert.That(runner.CurrentNodeId, Is.EqualTo("status-clarify"));

			var resumed = new MissionRunner(
				entry.mission,
				catalog,
				runner.CreateCheckpoint("plan.daily-standup"),
				"plan.daily-standup"
			);
			Assert.That(resumed.CurrentNodeId, Is.EqualTo("status-clarify"));
			Assert.That(resumed.Evidence, Has.Length.EqualTo(1));

			Assert.That(resumed.SubmitResponse(
				"intent:report-work-status",
				new AnswerEvaluation(
					AnswerOutcome.Correct,
					EvidenceChannel.Writing,
					matchedAlternative: "Yes, the crash is fixed."
				),
				false,
				"daily-standup-status"
			), Is.True);
			Assert.That(resumed.CurrentNodeId, Is.EqualTo("testing-status"));

			Assert.That(resumed.SubmitResponse(
				"intent:report-work-status",
				new AnswerEvaluation(
					AnswerOutcome.Correct,
					EvidenceChannel.Writing,
					matchedAlternative: "Not yet. I'll test it this morning."
				),
				false,
				"daily-standup-testing"
			), Is.True);
			Assert.That(resumed.CurrentNodeId, Is.EqualTo("next-step"));

			Assert.That(resumed.SubmitResponse(
				"intent:commit-next-step",
				new AnswerEvaluation(
					AnswerOutcome.Correct,
					EvidenceChannel.Writing,
					matchedAlternative: "Sure, I'll let you know."
				),
				false,
				"daily-standup-follow-up"
			), Is.True);
			Assert.That(resumed.State, Is.EqualTo(MissionRunState.Completed));
			Assert.That(content.EligibleTransferLessons.Single(lesson => lesson.id == "lesson.daily-standup-home-transfer")
				.variants.Single().contextId, Is.EqualTo("home.weekend-housework"));
		}

		[Test]
		public void TaskClarificationMissionRecoversThroughFallbacksAndUsesASeparateTransfer()
		{
			var catalog = JsonUtility.FromJson<SkillCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource).text
			);
			var content = JsonUtility.FromJson<MissionContentCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.MissionContentResource).text
			);
			content.Validate(catalog);
			var entry = content.entries.Single(item => item.mission.id == "mission.task-clarification-solution");
			var transfer = content.transferLessons.Single(lesson => lesson.id == "lesson.task-planning-weekend-transfer")
				.variants.Single();

			Assert.That(entry.status, Is.EqualTo(UnitStatus.Validated));
			Assert.That(entry.mission.nodes, Has.Length.EqualTo(6));
			Assert.That(entry.mission.primarySkillIds, Does.Contain("intent:clarify-task-requirement"));
			Assert.That(entry.mission.primarySkillIds, Does.Contain("intent:propose-work-solution"));
			Assert.That(content.FindEntry(entry.mission.id), Is.SameAs(entry));
			Assert.That(transfer.status, Is.EqualTo(UnitStatus.Validated));
			Assert.That(transfer.contextId, Is.EqualTo("leisure.rainy-weekend-plans"));
			Assert.That(transfer.contextId, Is.Not.EqualTo(entry.mission.contextId));
			Assert.That(content.EligibleTransferLessons.Any(lesson => lesson.id == "lesson.task-planning-weekend-transfer"), Is.True);

			var missionResponses = entry.mission.nodes
				.Where(node => node.transitions != null)
				.SelectMany(node => node.transitions)
				.SelectMany(transition => transition.responseAlternatives)
				.ToArray();
			Assert.That(transfer.answers.Intersect(missionResponses), Is.Empty);

			var fallbackRunner = new MissionRunner(entry.mission, catalog);
			var unclear = MissionResponseEvaluator.Evaluate(
				entry.mission.nodes.Single(node => node.id == fallbackRunner.CurrentNodeId),
				"I have finished the update already."
			);
			Assert.That(unclear.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(fallbackRunner.SubmitResponse(
				unclear.IntentId,
				unclear.Evaluation,
				false,
				"m04-clarify-fallback"
			), Is.True);
			Assert.That(fallbackRunner.CurrentNodeId, Is.EqualTo("clarify-requirement-retry"));
			SubmitAuthoredResponse(fallbackRunner, entry.mission, "clarify-requirement-retry", "confirm-requirement", "m04-clarify-retry");
			SubmitAuthoredResponse(fallbackRunner, entry.mission, "confirm-requirement", "propose-next-step", "m04-confirm-requirement");

			var unclearProposal = MissionResponseEvaluator.Evaluate(
				entry.mission.nodes.Single(node => node.id == fallbackRunner.CurrentNodeId),
				"I will handle it."
			);
			Assert.That(unclearProposal.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(fallbackRunner.SubmitResponse(
				unclearProposal.IntentId,
				unclearProposal.Evaluation,
				false,
				"m04-proposal-fallback"
			), Is.True);
			Assert.That(fallbackRunner.CurrentNodeId, Is.EqualTo("confirm-plan"));
			SubmitAuthoredResponse(fallbackRunner, entry.mission, "confirm-plan", "plan-confirmed", "m04-confirm-plan");
			Assert.That(fallbackRunner.State, Is.EqualTo(MissionRunState.Completed));

			var directRunner = new MissionRunner(entry.mission, catalog);
			SubmitAuthoredResponse(directRunner, entry.mission, "clarify-requirement", "confirm-requirement", "m04-direct-clarify");
			SubmitAuthoredResponse(directRunner, entry.mission, "confirm-requirement", "propose-next-step", "m04-direct-confirm-requirement");
			SubmitAuthoredResponse(directRunner, entry.mission, "propose-next-step", "confirm-plan", "m04-direct-propose");
			SubmitAuthoredResponse(directRunner, entry.mission, "confirm-plan", "plan-confirmed", "m04-direct-confirm-plan");
			Assert.That(directRunner.State, Is.EqualTo(MissionRunState.Completed));
		}

		[Test]
		public void InterviewMissionSupportsMultipleIntentsSelfCheckAndSeparateTransfer()
		{
			var catalog = JsonUtility.FromJson<SkillCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource).text
			);
			var content = JsonUtility.FromJson<MissionContentCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.MissionContentResource).text
			);
			content.Validate(catalog);
			var entry = content.entries.Single(item => item.mission.id == "mission.b1.work-interview");
			var transfer = content.transferLessons
				.Single(lesson => lesson.id == "lesson.interview-community-project-transfer")
				.variants.Single();

			Assert.That(entry.status, Is.EqualTo(UnitStatus.Validated));
			Assert.That(entry.mission.nodes, Has.Length.EqualTo(6));
			Assert.That(entry.mission.primarySkillIds, Does.Contain("intent:describe-work-experience"));
			Assert.That(entry.mission.primarySkillIds, Does.Contain("intent:explain-work-choice"));
			Assert.That(content.FindEntry(entry.mission.id), Is.SameAs(entry));
			Assert.That(transfer.status, Is.EqualTo(UnitStatus.Validated));
			Assert.That(transfer.contextId, Is.EqualTo("leisure.community-garden-project"));
			Assert.That(transfer.contextId, Is.Not.EqualTo(entry.mission.contextId));
			Assert.That(content.EligibleTransferLessons.Any(lesson => lesson.id == "lesson.interview-community-project-transfer"), Is.True);

			var followUp = entry.mission.nodes.Single(node => node.id == "short-follow-up");
			Assert.That(followUp.transitions.Select(transition => transition.intentId), Is.EquivalentTo(new[]
			{
				"intent:describe-work-experience",
				"intent:share-project-outcome"
			}));

			var directRunner = new MissionRunner(entry.mission, catalog);
			SubmitAuthoredResponse(directRunner, entry.mission, "share-experience", "reason-for-choice", "m05-direct-experience");
			SubmitAuthoredResponse(directRunner, entry.mission, "reason-for-choice", "short-follow-up", "m05-direct-reason");
			var outcomeResponse = MissionResponseEvaluator.Evaluate(
				followUp,
				"In one release, the tests caught a sign-in issue before launch."
			);
			Assert.That(outcomeResponse.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(outcomeResponse.IntentId, Is.EqualTo("intent:share-project-outcome"));
			Assert.That(directRunner.SubmitResponse(
				outcomeResponse.IntentId,
				outcomeResponse.Evaluation,
				false,
				"m05-direct-follow-up"
			), Is.True);
			Assert.That(directRunner.State, Is.EqualTo(MissionRunState.Completed));
			Assert.That(directRunner.GetResult().CanDoConfirmed, Is.False);

			var fallbackRunner = new MissionRunner(entry.mission, catalog);
			var unclearExperience = MissionResponseEvaluator.Evaluate(
				entry.mission.nodes.Single(node => node.id == fallbackRunner.CurrentNodeId),
				"I did things with a computer."
			);
			Assert.That(unclearExperience.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(fallbackRunner.SubmitResponse(
				unclearExperience.IntentId,
				unclearExperience.Evaluation,
				false,
				"m05-experience-self-check"
			), Is.True);
			Assert.That(fallbackRunner.CurrentNodeId, Is.EqualTo("experience-clarify"));
			SubmitAuthoredResponse(fallbackRunner, entry.mission, "experience-clarify", "reason-for-choice", "m05-experience-retry");

			var unclearReason = MissionResponseEvaluator.Evaluate(
				entry.mission.nodes.Single(node => node.id == fallbackRunner.CurrentNodeId),
				"It was a useful tool."
			);
			Assert.That(unclearReason.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(fallbackRunner.SubmitResponse(
				unclearReason.IntentId,
				unclearReason.Evaluation,
				false,
				"m05-reason-self-check"
			), Is.True);
			Assert.That(fallbackRunner.CurrentNodeId, Is.EqualTo("choice-clarify"));
			SubmitAuthoredResponse(fallbackRunner, entry.mission, "choice-clarify", "short-follow-up", "m05-reason-retry");

			var experienceResponse = MissionResponseEvaluator.Evaluate(
				followUp,
				"I added automated checks to the sign-in flow on a project last year."
			);
			Assert.That(experienceResponse.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(experienceResponse.IntentId, Is.EqualTo("intent:describe-work-experience"));
			Assert.That(fallbackRunner.SubmitResponse(
				experienceResponse.IntentId,
				experienceResponse.Evaluation,
				false,
				"m05-fallback-follow-up"
			), Is.True);
			Assert.That(fallbackRunner.State, Is.EqualTo(MissionRunState.Completed));
			Assert.That(fallbackRunner.GetResult().CanDoConfirmed, Is.False);

			var missionResponses = entry.mission.nodes
				.Where(node => node.transitions != null)
				.SelectMany(node => node.transitions)
				.SelectMany(transition => transition.responseAlternatives)
				.ToArray();
			Assert.That(transfer.answers.Intersect(missionResponses), Is.Empty);
		}

		[Test]
		public void CodeReviewAgreementMissionCoversDisagreementDecisionSummaryAndSeparateTransfer()
		{
			var catalog = JsonUtility.FromJson<SkillCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource).text
			);
			var content = JsonUtility.FromJson<MissionContentCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.MissionContentResource).text
			);
			content.Validate(catalog);
			var entry = content.entries.Single(item => item.mission.id == "mission.b1.code-review-agreement");
			var transfer = content.transferLessons
				.Single(lesson => lesson.id == "lesson.code-review-community-event-transfer")
				.variants.Single();

			Assert.That(entry.status, Is.EqualTo(UnitStatus.Validated));
			Assert.That(entry.mission.nodes, Has.Length.EqualTo(6));
			Assert.That(entry.mission.primarySkillIds, Does.Contain("intent:disagree-politely"));
			Assert.That(entry.mission.primarySkillIds, Does.Contain("intent:commit-next-step"));
			Assert.That(content.FindEntry(entry.mission.id), Is.SameAs(entry));
			Assert.That(transfer.status, Is.EqualTo(UnitStatus.Validated));
			Assert.That(transfer.contextId, Is.EqualTo("community.book-swap.organizing"));
			Assert.That(transfer.contextId, Is.Not.EqualTo(entry.mission.contextId));
			Assert.That(content.EligibleTransferLessons.Any(lesson => lesson.id == "lesson.code-review-community-event-transfer"), Is.True);

			var disagreement = entry.mission.nodes.Single(node => node.id == "review-proposal");
			Assert.That(disagreement.transitions.Single().intentId, Is.EqualTo("intent:disagree-politely"));
			var compromise = entry.mission.nodes.Single(node => node.id == "suggest-compromise");
			Assert.That(compromise.transitions.Single().intentId, Is.EqualTo("intent:commit-next-step"));
			var summary = entry.mission.nodes.Single(node => node.id == "decision-summary");
			Assert.That(summary.transitions.Single().intentId, Is.EqualTo("intent:commit-next-step"));

			var directRunner = new MissionRunner(entry.mission, catalog);
			SubmitAuthoredResponse(directRunner, entry.mission, "review-proposal", "suggest-compromise", "m06-direct-disagreement");
			SubmitAuthoredResponse(directRunner, entry.mission, "suggest-compromise", "decision-summary", "m06-direct-compromise");
			SubmitAuthoredResponse(directRunner, entry.mission, "decision-summary", "agreement-finished", "m06-direct-summary");
			Assert.That(directRunner.State, Is.EqualTo(MissionRunState.Completed));
			Assert.That(directRunner.GetResult().CanDoConfirmed, Is.False);

			var fallbackRunner = new MissionRunner(entry.mission, catalog);
			var unclearDisagreement = MissionResponseEvaluator.Evaluate(disagreement, "That's fine.");
			Assert.That(unclearDisagreement.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(fallbackRunner.SubmitResponse(
				unclearDisagreement.IntentId,
				unclearDisagreement.Evaluation,
				false,
				"m06-disagreement-self-check"
			), Is.True);
			Assert.That(fallbackRunner.CurrentNodeId, Is.EqualTo("disagreement-clarify"));
			SubmitAuthoredResponse(fallbackRunner, entry.mission, "disagreement-clarify", "suggest-compromise", "m06-disagreement-retry");

			var unclearCompromise = MissionResponseEvaluator.Evaluate(compromise, "Maybe another time.");
			Assert.That(unclearCompromise.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(fallbackRunner.SubmitResponse(
				unclearCompromise.IntentId,
				unclearCompromise.Evaluation,
				false,
				"m06-compromise-self-check"
			), Is.True);
			Assert.That(fallbackRunner.CurrentNodeId, Is.EqualTo("decision-summary"));

			var unclearSummary = MissionResponseEvaluator.Evaluate(summary, "Sounds good.");
			Assert.That(unclearSummary.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(fallbackRunner.SubmitResponse(
				unclearSummary.IntentId,
				unclearSummary.Evaluation,
				false,
				"m06-summary-self-check"
			), Is.True);
			Assert.That(fallbackRunner.CurrentNodeId, Is.EqualTo("summary-clarify"));
			SubmitAuthoredResponse(fallbackRunner, entry.mission, "summary-clarify", "agreement-finished", "m06-summary-retry");
			Assert.That(fallbackRunner.State, Is.EqualTo(MissionRunState.Completed));
			Assert.That(fallbackRunner.GetResult().CanDoConfirmed, Is.False);

			var missionResponses = entry.mission.nodes
				.Where(node => node.transitions != null)
				.SelectMany(node => node.transitions)
				.SelectMany(transition => transition.responseAlternatives)
				.ToArray();
			Assert.That(transfer.answers.Intersect(missionResponses), Is.Empty);
			foreach (string answer in transfer.answers)
			{
				Assert.That(
					AnswerEvaluator.EvaluateTypedRecall(answer, transfer.answers, EvidenceChannel.Writing).Outcome,
					Is.EqualTo(AnswerOutcome.Correct)
				);
			}
			Assert.That(
				AnswerEvaluator.EvaluateTypedRecall("We should keep the smoke tests.", transfer.answers, EvidenceChannel.Writing).Outcome,
				Is.EqualTo(AnswerOutcome.Incorrect)
			);
		}

		[Test]
		public void IncidentMissionClarifiesUnknownResponsesAndProvidesASeparateTransfer()
		{
			var catalog = JsonUtility.FromJson<SkillCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource).text
			);
			var content = JsonUtility.FromJson<MissionContentCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.MissionContentResource).text
			);
			content.Validate(catalog);
			var entry = content.FindEntry("mission.software-incident");

			Assert.That(entry, Is.Not.Null);
			Assert.That(entry.mission.nodes, Has.Length.EqualTo(5));

			var curriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var lessonCanDos = curriculum.units
				.Where(unit => unit.id == "a2.tell-what-happened" || unit.id == "a2.explain-problem")
				.SelectMany(unit => unit.canDo);
			Assert.That(lessonCanDos, Does.Not.Contain(entry.mission.goal));

			var runner = new MissionRunner(entry.mission, catalog);
			var reportNode = entry.mission.nodes.Single(node => node.id == runner.CurrentNodeId);
			var unknown = MissionResponseEvaluator.Evaluate(reportNode, "Everything worked fine.");
			Assert.That(unknown.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(runner.SubmitResponse(
				unknown.IntentId,
				unknown.Evaluation,
				false,
				"software-incident-unknown"
			), Is.True);
			Assert.That(runner.CurrentNodeId, Is.EqualTo("incident-report-clarify"));

			var clarificationNode = entry.mission.nodes.Single(node => node.id == runner.CurrentNodeId);
			var report = MissionResponseEvaluator.Evaluate(
				clarificationNode,
				"I found a bug yesterday. The app doesn't open when I tap the icon."
			);
			Assert.That(report.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(runner.SubmitResponse(
				report.IntentId,
				report.Evaluation,
				false,
				"software-incident-report"
			), Is.True);
			Assert.That(runner.CurrentNodeId, Is.EqualTo("incident-details"));

			var detailsNode = entry.mission.nodes.Single(node => node.id == runner.CurrentNodeId);
			var details = MissionResponseEvaluator.Evaluate(detailsNode, "It happens every time I tap the icon.");
			Assert.That(details.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(runner.SubmitResponse(
				details.IntentId,
				details.Evaluation,
				false,
				"software-incident-details"
			), Is.True);

			Assert.That(runner.State, Is.EqualTo(MissionRunState.Completed));
			Assert.That(runner.GetResult().CanDoConfirmed, Is.False);
			var transfer = content.EligibleTransferLessons.Single(lesson => lesson.id == "lesson.software-incident-transfer")
				.variants.Single();
			Assert.That(transfer.primarySkillId, Is.EqualTo("intent:report-software-incident"));
			Assert.That(transfer.contextId, Is.EqualTo("travel.hotel-booking"));
			Assert.That(transfer.contextId, Is.Not.EqualTo(entry.mission.contextId));
		}

		[Test]
		public void MissionPlanPrunesExerciseStepsToFitMissionAndSeparateTransferCost()
		{
			var content = CreateContent();
			var plan = CreatePlan(10);
			plan.contentVersion = SessionPlanner.SkillContentVersion;
			plan.steps = new[]
			{
				new SessionStep { unitId = "unit.test", exerciseId = "exercise.one", estimatedSeconds = 240 },
				new SessionStep { unitId = "unit.test", exerciseId = "exercise.two", estimatedSeconds = 240, isSkillStep = true }
			};

			var attached = MissionSessionPlanBuilder.Attach(
				plan,
				content.Mission,
				content.Catalog,
				content.Index,
				content.TransferVariant.id
			);

			Assert.That(attached.steps, Has.Length.EqualTo(1));
			Assert.That(attached.contentVersion, Is.EqualTo(SessionPlanner.ContentVersion));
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

		[TestCase("plan")]
		[TestCase("mission")]
		[TestCase("catalog")]
		[TestCase("skillCatalog")]
		public void MissionPlanTryAttachRejectsNullRequiredArguments(string argumentName)
		{
			var content = CreateContent();
			var plan = CreatePlan(10);
			var mission = content.Mission;
			var catalog = content.Catalog;
			var skillCatalog = content.Index;
			switch (argumentName)
			{
				case "plan":
					plan = null;
					break;
				case "mission":
					mission = null;
					break;
				case "catalog":
					catalog = null;
					break;
				case "skillCatalog":
					skillCatalog = null;
					break;
			}

			var exception = Assert.Throws<ArgumentNullException>(() => MissionSessionPlanBuilder.TryAttach(
				plan,
				mission,
				catalog,
				skillCatalog,
				content.TransferVariant.id,
				out _
			));

			Assert.That(exception.ParamName, Is.EqualTo(argumentName));
		}

		[TestCase("missing-id")]
		[TestCase("unsupported-source")]
		[TestCase("unsupported-budget")]
		[TestCase("missing-steps")]
		[TestCase("null-step")]
		[TestCase("negative-step-duration")]
		[TestCase("existing-mission")]
		[TestCase("unsupported-content-version")]
		public void MissionPlanTryAttachRejectsInvalidSessionPlan(string invalidCase)
		{
			var content = CreateContent();
			var plan = CreatePlan(10);
			switch (invalidCase)
			{
				case "missing-id":
					plan.id = " ";
					break;
				case "unsupported-source":
					plan.source = SessionPlanner.ManualPracticeSource;
					break;
				case "unsupported-budget":
					plan.budget = 1;
					break;
				case "missing-steps":
					plan.steps = null;
					break;
				case "null-step":
					plan.steps = new SessionStep[] { null };
					break;
				case "negative-step-duration":
					plan.steps = new[] { new SessionStep { estimatedSeconds = -1 } };
					break;
				case "existing-mission":
					plan.mission = new MissionSessionPlan();
					break;
				case "unsupported-content-version":
					plan.contentVersion = "unsupported";
					break;
			}

			var exception = Assert.Throws<ArgumentException>(() => MissionSessionPlanBuilder.TryAttach(
				plan,
				content.Mission,
				content.Catalog,
				content.Index,
				content.TransferVariant.id,
				out _
			));

			Assert.That(exception.ParamName, Is.EqualTo("plan"));
			Assert.That(exception.Message, Does.StartWith("Mission requires a valid Today or ReviewOnly plan without another mission."));
		}

		[TestCase("missing-variant")]
		[TestCase("legacy-variant")]
		[TestCase("non-recall-mode")]
		[TestCase("different-primary-skill")]
		[TestCase("same-context")]
		public void MissionPlanTryAttachRejectsInvalidTransferVariant(string invalidCase)
		{
			var content = CreateContent();
			var transferVariantId = content.TransferVariant.id;
			switch (invalidCase)
			{
				case "missing-variant":
					transferVariantId = "missing.variant";
					break;
				case "legacy-variant":
					content.TransferVariant.isLegacy = true;
					break;
				case "non-recall-mode":
					content.TransferVariant.mode = ExerciseMode.Listening;
					break;
				case "different-primary-skill":
					content.TransferVariant.primarySkillId = "chunk:other";
					break;
				case "same-context":
					content.TransferVariant.contextId = content.Mission.contextId;
					break;
			}

			var exception = Assert.Throws<ArgumentException>(() => MissionSessionPlanBuilder.TryAttach(
				CreatePlan(10),
				content.Mission,
				content.Catalog,
				content.Index,
				transferVariantId,
				out _
			));

			Assert.That(exception.ParamName, Is.EqualTo("transferVariantId"));
			Assert.That(exception.Message, Does.StartWith("Mission transfer must use an authored independent variant for a primary skill in a new context."));
		}

		[Test]
		public void MissionPlanTryAttachReturnsAttachedCopyForValidMissionAndTransfer()
		{
			var content = CreateContent();
			var plan = CreatePlan(10);

			Assert.That(MissionSessionPlanBuilder.TryAttach(
				plan,
				content.Mission,
				content.Catalog,
				content.Index,
				content.TransferVariant.id,
				out var attached
			), Is.True);

			Assert.That(attached, Is.Not.SameAs(plan));
			Assert.That(attached.mission.missionId, Is.EqualTo(content.Mission.id));
			Assert.That(attached.mission.transfer.variantId, Is.EqualTo(content.TransferVariant.id));
			Assert.That(plan.mission, Is.Null);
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

		[TestCase(double.NaN)]
		[TestCase(double.PositiveInfinity)]
		[TestCase(double.NegativeInfinity)]
		[TestCase(-0.1d)]
		public void MissionSessionSkipCurrentRejectsInvalidElapsedTimeWithoutChangingSession(double activeSeconds)
		{
			var content = CreateContent();
			var repository = new MemoryRepository();
			var session = new MissionSession(
				TestCurriculum.Create(),
				content.Mission,
				content.Catalog,
				content.Index,
				CreateMissionPlan(content, 10),
				repository,
				new Profile(),
				checkpointInSkillProfile: false
			);

			var skip = session.SkipCurrentAsync(activeSeconds).GetAwaiter();
			var exception = Assert.Throws<ArgumentOutOfRangeException>(() => skip.GetResult());

			Assert.That(exception.ParamName, Is.EqualTo("activeSeconds"));
			Assert.That(session.State, Is.EqualTo(MissionSessionState.Running));
			Assert.That(session.CurrentNodeId, Is.EqualTo("node-start"));
			Assert.That(session.Evidence, Is.Empty);
			Assert.That(session.LastCheckpoint, Is.Null);
			Assert.That(repository.Writes, Is.Zero);
		}

		[UnityTest]
		public IEnumerator MissionSessionSkipCurrentSavesSkippedEvidenceAndCompletesThroughFallback()
		{
			var content = CreateContent();
			var repository = new MemoryRepository();
			var session = new MissionSession(
				TestCurriculum.Create(),
				content.Mission,
				content.Catalog,
				content.Index,
				CreateMissionPlan(content, 10),
				repository,
				new Profile(),
				checkpointInSkillProfile: false
			);

			var skip = session.SkipCurrentAsync(0d).GetAwaiter();
			while (!skip.IsCompleted)
				yield return null;

			Assert.That(skip.GetResult(), Is.True);
			Assert.That(session.State, Is.EqualTo(MissionSessionState.Running));
			Assert.That(session.CurrentNodeId, Is.EqualTo("node-clarify"));
			Assert.That(session.Evidence, Has.Length.EqualTo(1));
			Assert.That(session.Evidence[0].Outcome, Is.EqualTo(AnswerOutcome.Skipped));
			Assert.That(session.Evidence[0].EvidenceKind, Is.Empty);
			Assert.That(session.Evidence[0].AttemptId, Is.Not.Empty);
			Assert.That(repository.Writes, Is.EqualTo(1));
			Assert.That(repository.Checkpoint.activeSeconds, Is.Zero);
			Assert.That(repository.Checkpoint.missionCheckpoint.evidence, Has.Length.EqualTo(1));
			Assert.That(repository.Checkpoint.missionCheckpoint.evidence[0].outcome, Is.EqualTo(AnswerOutcome.Skipped));

			var finish = session.SkipCurrentAsync(12.5d).GetAwaiter();
			while (!finish.IsCompleted)
				yield return null;

			Assert.That(finish.GetResult(), Is.True);
			Assert.That(session.State, Is.EqualTo(MissionSessionState.Completed));
			Assert.That(session.CurrentNodeId, Is.EqualTo("node-final"));
			Assert.That(session.Evidence, Has.Length.EqualTo(2));
			Assert.That(session.Evidence[1].Outcome, Is.EqualTo(AnswerOutcome.Skipped));
			Assert.That(session.Evidence[1].EvidenceKind, Is.Empty);
			Assert.That(repository.Writes, Is.EqualTo(2));
			Assert.That(repository.Checkpoint.activeSeconds, Is.EqualTo(12.5d));
			Assert.That(repository.Checkpoint.missionCheckpoint.state, Is.EqualTo(MissionRunState.Completed));
			Assert.That(repository.Checkpoint.missionCheckpoint.evidence, Has.Length.EqualTo(2));
		}

		[Test]
		public void RetrySaveRejectsSessionWithoutPendingCheckpoint()
		{
			var content = CreateContent();
			var session = new MissionSession(
				TestCurriculum.Create(),
				content.Mission,
				content.Catalog,
				content.Index,
				CreateMissionPlan(content, 10),
				new MemoryRepository(),
				new Profile(),
				checkpointInSkillProfile: false
			);

			var retry = session.RetrySaveAsync().GetAwaiter();
			var exception = Assert.Throws<InvalidOperationException>(() => retry.GetResult());

			Assert.That(exception.Message, Is.EqualTo("There is no failed mission checkpoint to retry."));
		}

		[Test]
		public void ClearCheckpointRejectsRunningMission()
		{
			var content = CreateContent();
			var session = new MissionSession(
				TestCurriculum.Create(),
				content.Mission,
				content.Catalog,
				content.Index,
				CreateMissionPlan(content, 10),
				new MemoryRepository(),
				new Profile(),
				checkpointInSkillProfile: false
			);

			var clear = session.ClearCheckpointAsync().GetAwaiter();
			var exception = Assert.Throws<InvalidOperationException>(() => clear.GetResult());

			Assert.That(exception.Message, Is.EqualTo("A running mission cannot clear its checkpoint."));
		}

		[UnityTest]
		public IEnumerator ClearCheckpointRejectsCheckpointWithPendingFailedSave()
		{
			var content = CreateContent();
			var repository = new MemoryRepository { Fail = true };
			var session = new MissionSession(
				TestCurriculum.Create(),
				content.Mission,
				content.Catalog,
				content.Index,
				CreateMissionPlan(content, 10),
				repository,
				new Profile(),
				checkpointInSkillProfile: false
			);
			var save = session.SubmitResponseAsync(
				null,
				new AnswerEvaluation(AnswerOutcome.Incorrect, EvidenceChannel.Writing),
				false,
				12.5d
			).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			Assert.Throws<IOException>(() => save.GetResult());
			var clear = session.ClearCheckpointAsync().GetAwaiter();
			var exception = Assert.Throws<InvalidOperationException>(() => clear.GetResult());

			Assert.That(exception.Message, Is.EqualTo("Save the current mission checkpoint before closing the result."));
			Assert.That(session.HasPendingSave, Is.True);
		}

		[UnityTest]
		public IEnumerator ClearCheckpointRejectsSaveThatIsStillRunning()
		{
			var content = CreateContent();
			var repository = new MemoryRepository { HoldWrites = true };
			var session = new MissionSession(
				TestCurriculum.Create(),
				content.Mission,
				content.Catalog,
				content.Index,
				CreateMissionPlan(content, 10),
				repository,
				new Profile(),
				checkpointInSkillProfile: false
			);
			var save = session.SubmitResponseAsync(
				null,
				new AnswerEvaluation(AnswerOutcome.Incorrect, EvidenceChannel.Writing),
				false,
				12.5d
			).GetAwaiter();
			Assert.That(save.IsCompleted, Is.False);

			var clear = session.ClearCheckpointAsync().GetAwaiter();
			var exception = Assert.Throws<InvalidOperationException>(() => clear.GetResult());
			Assert.That(exception.Message, Is.EqualTo("Save the current mission checkpoint before closing the result."));

			repository.CompletePendingWrite();
			while (!save.IsCompleted)
				yield return null;
			save.GetResult();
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
		public IEnumerator ExitBeforeFirstResponseSavesTerminalCheckpointAndRetriesExplicitClear()
		{
			var content = CreateContent();
			var curriculum = TestCurriculum.Create();
			var repository = new MemoryRepository();
			var profile = new Profile { attempts = 4 };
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

			var exit = session.ExitAsync(8d).GetAwaiter();
			while (!exit.IsCompleted)
				yield return null;
			exit.GetResult();

			var terminalCheckpoint = repository.Checkpoint;
			Assert.That(terminalCheckpoint.missionCheckpoint.state, Is.EqualTo(MissionRunState.Exited));
			Assert.That(terminalCheckpoint.missionCheckpoint.evidence, Is.Empty);
			Assert.That(terminalCheckpoint.attemptId, Is.Not.Empty);
			Assert.DoesNotThrow(() => terminalCheckpoint.Validate(curriculum));

			repository.Fail = true;
			var failedClose = session.ClearCheckpointAsync().GetAwaiter();
			while (!failedClose.IsCompleted)
				yield return null;
			Assert.Throws<IOException>(() => failedClose.GetResult());
			Assert.That(session.LastCheckpoint, Is.Not.Null);
			Assert.That(repository.Checkpoint, Is.Not.Null);

			repository.Fail = false;
			var close = session.ClearCheckpointAsync().GetAwaiter();
			while (!close.IsCompleted)
				yield return null;
			close.GetResult();

			Assert.That(repository.Checkpoint, Is.Null);
			Assert.That(session.LastCheckpoint, Is.Null);
			Assert.That(repository.Snapshot.attempts, Is.EqualTo(4));
			Assert.That(repository.Snapshot.items, Is.Empty);
			Assert.That(repository.Writes, Is.EqualTo(3));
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

			var exit = session.ExitAsync(46d).GetAwaiter();
			while (!exit.IsCompleted)
				yield return null;
			exit.GetResult();
			var close = session.ClearCheckpointAsync().GetAwaiter();
			while (!close.IsCompleted)
				yield return null;
			close.GetResult();

			Assert.That(legacyRepository.Writes, Is.EqualTo(1));
			Assert.That(skillRepository.Writes, Is.EqualTo(3));
			Assert.That(skillRepository.Snapshot.sessionCheckpoint, Is.Null);
		}

	}
}
