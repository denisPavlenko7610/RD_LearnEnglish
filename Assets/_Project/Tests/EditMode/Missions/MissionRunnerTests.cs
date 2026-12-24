using System;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class MissionRunnerTests
	{
		[Test]
		public void ConstructorRejectsNullDefinition()
		{
			var exception = Assert.Throws<ArgumentNullException>(() => new MissionRunner(null, CreateCatalog()));

			Assert.That(exception.ParamName, Is.EqualTo("definition"));
		}

		[TestCase(null)]
		[TestCase("")]
		[TestCase(" ")]
		public void CreateCheckpointRejectsMissingPlanId(string planId)
		{
			var runner = new MissionRunner(CreateMission(), CreateCatalog());

			var exception = Assert.Throws<ArgumentException>(() => runner.CreateCheckpoint(planId));

			Assert.That(exception.ParamName, Is.EqualTo("planId"));
			Assert.That(exception.Message, Does.StartWith("Mission checkpoint plan ID is required."));
		}

		[Test]
		public void AuthoredIntentBranchesReachTheFinaleAndKeepInteractionEvidenceWithoutCanDo()
		{
			var runner = new MissionRunner(CreateMission(), CreateCatalog());

			Assert.That(runner.CurrentNodeId, Is.EqualTo("node-start"));
			Assert.That(runner.AvailableIntentIds, Is.EqualTo(new[] { "intent:request_change", "intent:confirm_time" }));
			Assert.That(runner.SubmitResponse("intent:request_change", Evaluate(AnswerOutcome.Correct, "Could we change the time?"), false), Is.True);
			Assert.That(runner.CurrentNodeId, Is.EqualTo("node-followup"));
			Assert.That(runner.SubmitResponse("intent:confirm_time", Evaluate(AnswerOutcome.Correct, "That time works for me."), false), Is.True);
			Assert.That(runner.CurrentNodeId, Is.EqualTo("node-confirm"));
			Assert.That(runner.SubmitResponse("intent:confirm_time", Evaluate(AnswerOutcome.Correct, "That time works for me."), false), Is.True);

			Assert.That(runner.State, Is.EqualTo(MissionRunState.Completed));
			Assert.That(runner.CurrentNodeId, Is.EqualTo("node-final"));
			var result = runner.GetResult();
			Assert.That(result.Evidence, Has.Length.EqualTo(3));
			Assert.That(result.Evidence[0].NextNodeId, Is.EqualTo("node-followup"));
			Assert.That(result.CanDoConfirmed, Is.False);
		}

		[Test]
		public void IncorrectUncertainAndMinorTypoResponsesUseFallbackAndRemainDistinctInEvidence()
		{
			var runner = new MissionRunner(CreateMission(), CreateCatalog());

			Assert.That(runner.SubmitResponse(null, Evaluate(AnswerOutcome.Incorrect), false), Is.True);
			Assert.That(runner.CurrentNodeId, Is.EqualTo("node-retry"));
			Assert.That(runner.SubmitResponse(null, Evaluate(AnswerOutcome.NeedsSelfCheck), false), Is.True);
			Assert.That(runner.CurrentNodeId, Is.EqualTo("node-confirm"));
			Assert.That(runner.SubmitResponse(null, Evaluate(AnswerOutcome.MinorTypo), true), Is.True);

			var result = runner.GetResult();
			Assert.That(result.State, Is.EqualTo(MissionRunState.Completed));
			Assert.That(result.Evidence[0].Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
			Assert.That(result.Evidence[1].Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(result.Evidence[2].Outcome, Is.EqualTo(AnswerOutcome.MinorTypo));
			Assert.That(result.Evidence[0].NextNodeId, Is.EqualTo("node-retry"));
			Assert.That(result.Evidence[1].NextNodeId, Is.EqualTo("node-confirm"));
			Assert.That(result.Evidence[2].NextNodeId, Is.EqualTo("node-final"));
			Assert.That(result.Evidence[2].Assisted, Is.True);
			Assert.That(result.CanDoConfirmed, Is.False);
		}

		[Test]
		public void SkipFollowsFallbackWithoutCreatingAnswerEvidence()
		{
			var runner = new MissionRunner(CreateMission(), CreateCatalog());

			Assert.That(runner.SkipCurrent(), Is.True);

			Assert.That(runner.CurrentNodeId, Is.EqualTo("node-retry"));
			Assert.That(runner.Evidence, Has.Length.EqualTo(1));
			Assert.That(runner.Evidence[0].Outcome, Is.EqualTo(AnswerOutcome.Skipped));
			Assert.That(runner.Evidence[0].EvidenceKind, Is.Empty);
		}

		[Test]
		public void UnavailableResponseLeavesNodeAndEvidenceUnchanged()
		{
			var runner = new MissionRunner(CreateMission(), CreateCatalog());

			Assert.That(runner.SubmitResponse(null, Evaluate(AnswerOutcome.Unavailable), false), Is.False);
			Assert.That(runner.CurrentNodeId, Is.EqualTo("node-start"));
			Assert.That(runner.Evidence, Is.Empty);
		}

		[Test]
		public void ExplicitExitIsTerminalAndDoesNotInventFinalEvidence()
		{
			var runner = new MissionRunner(CreateMission(), CreateCatalog());
			runner.SubmitResponse("intent:request_change", Evaluate(AnswerOutcome.Correct, "Could we change the time?"), false);

			Assert.That(runner.Exit(), Is.True);
			Assert.That(runner.State, Is.EqualTo(MissionRunState.Exited));
			Assert.That(runner.GetResult().Evidence, Has.Length.EqualTo(1));
			Assert.That(runner.GetResult().CurrentNodeId, Is.EqualTo("node-followup"));
			Assert.Throws<InvalidOperationException>(() => runner.SkipCurrent());
		}

		[Test]
		public void CorrectResponseMustChooseAnAuthoredIntentWithoutMutatingOnFailure()
		{
			var runner = new MissionRunner(CreateMission(), CreateCatalog());

			Assert.Throws<ArgumentException>(() => runner.SubmitResponse(
				"intent:unknown",
				Evaluate(AnswerOutcome.Correct, "Could we change the time?"),
				false
			));

			Assert.That(runner.CurrentNodeId, Is.EqualTo("node-start"));
			Assert.That(runner.Evidence, Is.Empty);
		}

		[Test]
		public void RunnerUsesValidatedSnapshotAndRejectsActionsAfterCompletion()
		{
			var mission = CreateMission();
			var runner = new MissionRunner(mission, CreateCatalog());
			mission.nodes[0].transitions[0].intentId = "intent:confirm_time";

			Assert.That(runner.AvailableIntentIds, Is.EqualTo(new[] { "intent:request_change", "intent:confirm_time" }));
			runner.SubmitResponse("intent:request_change", Evaluate(AnswerOutcome.Correct, "Could we change the time?"), false);
			runner.SubmitResponse("intent:confirm_time", Evaluate(AnswerOutcome.Correct, "That time works for me."), false);
			runner.SubmitResponse("intent:confirm_time", Evaluate(AnswerOutcome.Correct, "That time works for me."), false);

			Assert.Throws<InvalidOperationException>(() => runner.SubmitResponse(
				"intent:confirm_time",
				Evaluate(AnswerOutcome.Correct),
				false
			));
		}

		private static MissionDefinition CreateMission() => new()
		{
			id = "mission.test.reschedule",
			contentVersion = MissionDefinition.CurrentContentVersion,
			goal = "Ask to move an appointment.",
			role = "A customer calling a clinic.",
			introduction = "The appointment time no longer works.",
			contextId = "clinic-appointment",
			startNodeId = "node-start",
			finalNodeId = "node-final",
			primarySkillIds = new[] { "chunk:reschedule" },
			estimatedSeconds = 120,
			nodes = new[]
			{
				InteractiveNode(
					"node-start",
					"node-retry",
					Transition("intent:request_change", "node-followup"),
					Transition("intent:confirm_time", "node-confirm")
				),
				InteractiveNode(
					"node-retry",
					"node-confirm",
					Transition("intent:request_change", "node-confirm")
				),
				InteractiveNode(
					"node-followup",
					"node-confirm",
					Transition("intent:confirm_time", "node-confirm")
				),
				InteractiveNode(
					"node-confirm",
					"node-final",
					Transition("intent:confirm_time", "node-final")
				),
				new MissionNode { id = "node-final", npcLine = "Thanks, that works." }
			}
		};

		private static MissionNode InteractiveNode(string id, string fallbackNodeId, params MissionTransition[] transitions) => new()
		{
			id = id,
			npcLine = "Would another time work for you?",
			learnerPrompt = "Ask to choose a different time.",
			hint = "Start with a polite request.",
			fallbackNodeId = fallbackNodeId,
			transitions = transitions
		};

		private static MissionTransition Transition(string intentId, string nextNodeId) => new()
		{
			intentId = intentId,
			nextNodeId = nextNodeId,
			responseAlternatives = new[]
			{
				intentId == "intent:confirm_time"
					? "That time works for me."
					: "Could we change the time?"
			}
		};

		private static SkillCatalog CreateCatalog() => new()
		{
			skills = new[]
			{
				new SkillItem
				{
					id = "chunk:reschedule",
					kind = SkillKind.Chunk,
					level = "A2",
					theme = "work",
					title = "Reschedule an appointment",
					meaning = "Ask to move an appointment."
				},
				new SkillItem
				{
					id = "intent:request_change",
					kind = SkillKind.Intent,
					level = "A2",
					theme = "work",
					title = "Request a change",
					meaning = "Ask to change an arrangement."
				},
				new SkillItem
				{
					id = "intent:confirm_time",
					kind = SkillKind.Intent,
					level = "A2",
					theme = "work",
					title = "Confirm a time",
					meaning = "Confirm an agreed time."
				}
			}
		};

		private static AnswerEvaluation Evaluate(AnswerOutcome outcome, string responseAlternative = null) =>
			new(outcome, EvidenceChannel.Writing, matchedAlternative: responseAlternative);
	}
}