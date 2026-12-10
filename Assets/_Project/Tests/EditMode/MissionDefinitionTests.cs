using System;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class MissionDefinitionTests
	{
		[TestCase(3)]
		[TestCase(6)]
		public void ValidMissionGraphAcceptsThreeToSixNodesAndRoundTrips(int nodeCount)
		{
			var mission = CreateLinearMission(nodeCount);

			mission.Validate(CreateCatalog());

			var restored = JsonUtility.FromJson<MissionDefinition>(JsonUtility.ToJson(mission));
			restored.Validate(CreateCatalog());
			Assert.That(restored.nodes, Has.Length.EqualTo(nodeCount));
			Assert.That(restored.finalNodeId, Is.EqualTo(mission.finalNodeId));
		}

		[Test]
		public void IntentBranchesCanConvergeAtSharedDialogueNodes()
		{
			var mission = CreateLinearMission(4);
			mission.nodes[0].transitions = new[]
			{
				Transition("intent:request_change", "node-1"),
				Transition("intent:confirm_time", "node-2")
			};
			mission.nodes[1].transitions[0].nextNodeId = "node-2";
			mission.nodes[1].fallbackNodeId = "node-2";

			Assert.DoesNotThrow(() => mission.Validate(CreateCatalog()));
		}

		[TestCase(2)]
		[TestCase(7)]
		public void MissionNodeCountOutsideThreeToSixIsRejected(int nodeCount)
		{
			var mission = CreateLinearMission(nodeCount);

			var error = Assert.Throws<ArgumentException>(() => mission.Validate(CreateCatalog()));

			StringAssert.Contains("3 to 6", error.Message);
		}

		[Test]
		public void UnknownPrimarySkillAndNonIntentTransitionAreRejected()
		{
			var mission = CreateLinearMission(3);
			mission.primarySkillIds[0] = "chunk:unknown";
			var primarySkillError = Assert.Throws<ArgumentException>(() => mission.Validate(CreateCatalog()));
			StringAssert.Contains("chunk:unknown", primarySkillError.Message);

			mission = CreateLinearMission(3);
			mission.nodes[0].transitions[0].intentId = "chunk:reschedule";
			var intentError = Assert.Throws<ArgumentException>(() => mission.Validate(CreateCatalog()));
			StringAssert.Contains("non-intent", intentError.Message);

			mission = CreateLinearMission(3);
			mission.nodes[0].transitions[0].intentId = "intent:missing";
			var unknownIntentError = Assert.Throws<ArgumentException>(() => mission.Validate(CreateCatalog()));
			StringAssert.Contains("intent:missing", unknownIntentError.Message);
		}

		[Test]
		public void PrimarySkillsAreUniqueAndLimitedToTwo()
		{
			var mission = CreateLinearMission(3);
			mission.primarySkillIds = new[] { "chunk:reschedule", "chunk:reschedule" };
			Assert.Throws<ArgumentException>(() => mission.Validate(CreateCatalog()));

			mission.primarySkillIds = new[]
			{
				"chunk:reschedule",
				"intent:request_change",
				"intent:confirm_time"
			};
			var error = Assert.Throws<ArgumentException>(() => mission.Validate(CreateCatalog()));
			StringAssert.Contains("Invalid mission definition", error.Message);
		}

		[Test]
		public void UnknownStartFinalTransitionAndFallbackNodesAreRejected()
		{
			var mission = CreateLinearMission(3);
			mission.startNodeId = "node:missing";
			var startError = Assert.Throws<ArgumentException>(() => mission.Validate(CreateCatalog()));
			StringAssert.Contains("start node", startError.Message);

			mission = CreateLinearMission(3);
			mission.finalNodeId = "node:missing";
			var finalError = Assert.Throws<ArgumentException>(() => mission.Validate(CreateCatalog()));
			StringAssert.Contains("final node", finalError.Message);

			mission = CreateLinearMission(3);
			mission.nodes[0].transitions[0].nextNodeId = "node:missing";
			var transitionError = Assert.Throws<ArgumentException>(() => mission.Validate(CreateCatalog()));
			StringAssert.Contains("transition node", transitionError.Message);

			mission = CreateLinearMission(3);
			mission.nodes[0].fallbackNodeId = "node:missing";
			var fallbackError = Assert.Throws<ArgumentException>(() => mission.Validate(CreateCatalog()));
			StringAssert.Contains("fallback node", fallbackError.Message);
		}

		[Test]
		public void DuplicateNodeAndIntentIdsAreRejected()
		{
			var mission = CreateLinearMission(3);
			mission.nodes[1].id = mission.nodes[0].id;
			Assert.Throws<ArgumentException>(() => mission.Validate(CreateCatalog()));

			mission = CreateLinearMission(3);
			mission.nodes[0].transitions = new[]
			{
				Transition("intent:request_change", "node-1"),
				Transition("intent:request_change", "node-1")
			};
			var intentError = Assert.Throws<ArgumentException>(() => mission.Validate(CreateCatalog()));
			StringAssert.Contains("repeated intent", intentError.Message);
		}

		[Test]
		public void IntentBranchesCannotExceedThree()
		{
			var mission = CreateLinearMission(3);
			mission.nodes[0].transitions = new[]
			{
				Transition("intent:request_change", "node-1"),
				Transition("intent:confirm_time", "node-1"),
				Transition("intent:clarify", "node-1"),
				Transition("intent:request_change", "node-1")
			};

			var error = Assert.Throws<ArgumentException>(() => mission.Validate(CreateCatalog()));

			StringAssert.Contains("1 to 3 intent transitions", error.Message);
		}

		[Test]
		public void CyclesInFallbackLinksAreRejected()
		{
			var mission = CreateLinearMission(3);
			mission.nodes[1].fallbackNodeId = mission.startNodeId;

			var error = Assert.Throws<ArgumentException>(() => mission.Validate(CreateCatalog()));

			StringAssert.Contains("cycle", error.Message);
		}

		[Test]
		public void EveryNodeMustBeReachableFromTheStart()
		{
			var mission = CreateLinearMission(4);
			mission.nodes[0].transitions[0].nextNodeId = "node-2";
			mission.nodes[0].fallbackNodeId = "node-2";

			var error = Assert.Throws<ArgumentException>(() => mission.Validate(CreateCatalog()));

			StringAssert.Contains("unreachable from the start", error.Message);
		}

		[Test]
		public void FinalNodeCannotContainInteractiveContentOrLinks()
		{
			var mission = CreateLinearMission(3);
			mission.nodes[2].transitions = new[] { Transition("intent:request_change", "node-1") };

			var error = Assert.Throws<ArgumentException>(() => mission.Validate(CreateCatalog()));

			StringAssert.Contains("Final mission node", error.Message);
		}

		[Test]
		public void InteractiveNodeRequiresHintAndFallback()
		{
			var mission = CreateLinearMission(3);
			mission.nodes[0].hint = " ";

			var error = Assert.Throws<ArgumentException>(() => mission.Validate(CreateCatalog()));

			StringAssert.Contains("prompt, hint and fallback node", error.Message);
		}

		[Test]
		public void InteractiveTransitionsRequireUniqueAuthoredResponseAlternatives()
		{
			var mission = CreateLinearMission(3);
			mission.nodes[0].transitions[0].responseAlternatives = new[] { "Could we move it?", " could we move it! " };

			var error = Assert.Throws<ArgumentException>(() => mission.Validate(CreateCatalog()));

			StringAssert.Contains("ambiguous response alternative", error.Message);
		}

		private static MissionDefinition CreateLinearMission(int nodeCount)
		{
			var nodes = new MissionNode[nodeCount];
			for (int index = 0; index < nodeCount - 1; index++)
			{
				string nextNodeId = "node-" + (index + 1);
				nodes[index] = CreateNode("node-" + index, nextNodeId, "intent:request_change");
			}

			nodes[nodeCount - 1] = new MissionNode { id = "node-" + (nodeCount - 1), npcLine = "Thanks, that works." };
			return new MissionDefinition
			{
				id = "mission.test.reschedule",
				contentVersion = MissionDefinition.CurrentContentVersion,
				goal = "Ask to move an appointment.",
				role = "A customer calling a clinic.",
				introduction = "The appointment time no longer works.",
				contextId = "clinic-appointment",
				startNodeId = "node-0",
				finalNodeId = "node-" + (nodeCount - 1),
				primarySkillIds = new[] { "chunk:reschedule" },
				estimatedSeconds = 90,
				nodes = nodes
			};
		}

		private static MissionNode CreateNode(string id, string nextNodeId, string intentId) => new()
		{
			id = id,
			npcLine = "Would another time work for you?",
			learnerPrompt = "Ask to choose a different time.",
			hint = "Start with a polite request.",
			fallbackNodeId = nextNodeId,
			transitions = new[] { Transition(intentId, nextNodeId) }
		};

		private static MissionTransition Transition(string intentId, string nextNodeId) => new()
		{
			intentId = intentId,
			nextNodeId = nextNodeId,
			responseAlternatives = new[]
			{
				intentId == "intent:confirm_time"
					? "That time works for me."
					: intentId == "intent:clarify"
						? "Could you repeat that, please?"
						: "Could we change the time?"
			}
		};

		private static SkillCatalog CreateCatalog() => new()
		{
			skills = new[]
			{
				Skill("chunk:reschedule", SkillKind.Chunk),
				Skill("intent:request_change", SkillKind.Intent),
				Skill("intent:confirm_time", SkillKind.Intent),
				Skill("intent:clarify", SkillKind.Intent)
			}
		};

		private static SkillItem Skill(string id, string kind) => new()
		{
			id = id,
			kind = kind,
			level = "A2",
			theme = "work",
			title = id,
			meaning = "Authored test skill."
		};
	}
}