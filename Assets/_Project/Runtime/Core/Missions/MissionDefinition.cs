using System;
using System.Collections.Generic;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class MissionDefinition
	{
		public const string CurrentContentVersion = "mission-graph-v1";
		private const int MinimumNodeCount = 3;
		private const int MaximumNodeCount = 6;
		private const int MaximumIntentTransitions = 3;
		private const int MaximumResponseAlternatives = 6;
		private const int MaximumPrimarySkills = 2;

		public string id;
		public string contentVersion;
		public string goal;
		public string role;
		public string introduction;
		public string contextId;
		public string startNodeId;
		public string finalNodeId;
		public string[] primarySkillIds;
		public int estimatedSeconds;
		public MissionNode[] nodes;

		public void Validate(SkillCatalog catalog)
		{
			if (catalog == null)
				throw new ArgumentNullException(nameof(catalog));

			catalog.Validate();
			if (contentVersion != CurrentContentVersion ||
				string.IsNullOrWhiteSpace(id) ||
				string.IsNullOrWhiteSpace(goal) ||
				string.IsNullOrWhiteSpace(role) ||
				string.IsNullOrWhiteSpace(introduction) ||
				!ExerciseVariant.IsStableContextId(contextId) ||
				estimatedSeconds <= 0 ||
				primarySkillIds == null ||
				primarySkillIds.Length == 0 ||
				primarySkillIds.Length > MaximumPrimarySkills)
				throw new ArgumentException("Invalid mission definition " + (id ?? "<missing>") + ".");

			ValidatePrimarySkills(catalog);
			var nodesById = BuildNodeLookup();
			if (string.IsNullOrWhiteSpace(startNodeId) || !nodesById.ContainsKey(startNodeId))
				throw new ArgumentException("Mission " + id + " references unknown start node " + (startNodeId ?? "<missing>") + ".");
			if (string.IsNullOrWhiteSpace(finalNodeId) || !nodesById.ContainsKey(finalNodeId))
				throw new ArgumentException("Mission " + id + " references unknown final node " + (finalNodeId ?? "<missing>") + ".");
			if (startNodeId == finalNodeId)
				throw new ArgumentException("Mission " + id + " must have distinct start and final nodes.");

			var outgoing = new Dictionary<string, List<string>>(StringComparer.Ordinal);
			var incoming = new Dictionary<string, List<string>>(StringComparer.Ordinal);
			foreach (string nodeId in nodesById.Keys)
			{
				outgoing.Add(nodeId, new List<string>());
				incoming.Add(nodeId, new List<string>());
			}

			foreach (var node in nodes)
				ValidateNode(catalog, node, nodesById, outgoing, incoming);

			ValidateAcyclicGraph(nodesById, outgoing, incoming);
			ValidateReachability(nodesById, outgoing, startNodeId, "unreachable from the start");
			ValidateReachability(nodesById, incoming, finalNodeId, "cannot reach the finale");
		}

		private void ValidatePrimarySkills(SkillCatalog catalog)
		{
			var uniqueIds = new HashSet<string>(StringComparer.Ordinal);
			foreach (string skillId in primarySkillIds)
			{
				if (string.IsNullOrWhiteSpace(skillId) || !uniqueIds.Add(skillId))
					throw new ArgumentException("Mission " + id + " contains an empty or repeated primary skill ID.");

				if (catalog.Find(skillId) == null)
					throw new ArgumentException("Mission " + id + " references unknown primary skill ID " + skillId + ".");
			}
		}

		private Dictionary<string, MissionNode> BuildNodeLookup()
		{
			if (nodes == null || nodes.Length < MinimumNodeCount || nodes.Length > MaximumNodeCount)
				throw new ArgumentException("Mission " + id + " must contain 3 to 6 dialogue nodes.");

			var nodesById = new Dictionary<string, MissionNode>(StringComparer.Ordinal);
			foreach (var node in nodes)
			{
				if (node == null || string.IsNullOrWhiteSpace(node.id) || !nodesById.TryAdd(node.id, node))
					throw new ArgumentException("Mission " + id + " contains a null node, empty node ID, or duplicate node ID " +
						(node?.id ?? "<missing>") + ".");
			}

			return nodesById;
		}

		private void ValidateNode(
			SkillCatalog catalog,
			MissionNode node,
			Dictionary<string, MissionNode> nodesById,
			Dictionary<string, List<string>> outgoing,
			Dictionary<string, List<string>> incoming
		)
		{
			if (string.IsNullOrWhiteSpace(node.npcLine))
				throw new ArgumentException("Mission node " + node.id + " requires an NPC line.");

			if (node.id == finalNodeId)
			{
				if (!string.IsNullOrWhiteSpace(node.learnerPrompt) ||
					!string.IsNullOrWhiteSpace(node.hint) ||
					!string.IsNullOrWhiteSpace(node.fallbackNodeId) ||
					(node.transitions != null && node.transitions.Length > 0))
					throw new ArgumentException("Final mission node " + node.id + " cannot accept an answer or define outgoing links.");

				return;
			}

			if (string.IsNullOrWhiteSpace(node.learnerPrompt) ||
				string.IsNullOrWhiteSpace(node.hint) ||
				string.IsNullOrWhiteSpace(node.fallbackNodeId))
				throw new ArgumentException("Interactive mission node " + node.id + " requires a prompt, hint and fallback node.");

			if (node.transitions == null || node.transitions.Length == 0 || node.transitions.Length > MaximumIntentTransitions)
				throw new ArgumentException("Mission node " + node.id + " must define 1 to 3 intent transitions.");

			if (!nodesById.ContainsKey(node.fallbackNodeId))
				throw new ArgumentException("Mission node " + node.id + " references unknown fallback node " + node.fallbackNodeId + ".");

			AddEdge(node.id, node.fallbackNodeId, outgoing, incoming);
			var intentIds = new HashSet<string>(StringComparer.Ordinal);
			var normalizedResponses = new HashSet<string>(StringComparer.Ordinal);
			foreach (var transition in node.transitions)
			{
				if (transition == null ||
					string.IsNullOrWhiteSpace(transition.intentId) ||
					string.IsNullOrWhiteSpace(transition.nextNodeId) ||
					!intentIds.Add(transition.intentId) ||
					transition.responseAlternatives == null ||
					transition.responseAlternatives.Length == 0 ||
					transition.responseAlternatives.Length > MaximumResponseAlternatives)
					throw new ArgumentException("Mission node " + node.id + " contains an empty or repeated intent transition.");

				foreach (string response in transition.responseAlternatives)
				{
					string normalizedResponse = AnswerMatcher.Normalize(response);
					if (string.IsNullOrWhiteSpace(response) || string.IsNullOrEmpty(normalizedResponse) ||
						!normalizedResponses.Add(normalizedResponse))
						throw new ArgumentException("Mission node " + node.id + " contains an empty or ambiguous response alternative.");
				}

				var intent = catalog.Find(transition.intentId);
				if (intent == null || intent.kind != SkillKind.Intent)
					throw new ArgumentException("Mission node " + node.id + " references an unknown or non-intent skill ID " + transition.intentId + ".");

				if (!nodesById.ContainsKey(transition.nextNodeId))
					throw new ArgumentException("Mission node " + node.id + " references unknown transition node " + transition.nextNodeId + ".");

				AddEdge(node.id, transition.nextNodeId, outgoing, incoming);
			}
		}

		private static void AddEdge(
			string sourceNodeId,
			string targetNodeId,
			Dictionary<string, List<string>> outgoing,
			Dictionary<string, List<string>> incoming
		)
		{
			outgoing[sourceNodeId].Add(targetNodeId);
			incoming[targetNodeId].Add(sourceNodeId);
		}

		private void ValidateAcyclicGraph(
			Dictionary<string, MissionNode> nodesById,
			Dictionary<string, List<string>> outgoing,
			Dictionary<string, List<string>> incoming
		)
		{
			var pendingIncoming = new Dictionary<string, int>(StringComparer.Ordinal);
			var ready = new Queue<string>();
			foreach (string nodeId in nodesById.Keys)
			{
				int count = incoming[nodeId].Count;
				pendingIncoming.Add(nodeId, count);
				if (count == 0)
					ready.Enqueue(nodeId);
			}

			int visited = 0;
			while (ready.Count > 0)
			{
				string nodeId = ready.Dequeue();
				visited++;
				foreach (string targetNodeId in outgoing[nodeId])
				{
					pendingIncoming[targetNodeId]--;
					if (pendingIncoming[targetNodeId] == 0)
						ready.Enqueue(targetNodeId);
				}
			}

			if (visited != nodesById.Count)
				throw new ArgumentException("Mission " + id + " graph contains a cycle.");
		}

		private void ValidateReachability(
			Dictionary<string, MissionNode> nodesById,
			Dictionary<string, List<string>> edges,
			string originNodeId,
			string failure
		)
		{
			var visited = new HashSet<string>(StringComparer.Ordinal);
			var pending = new Queue<string>();
			visited.Add(originNodeId);
			pending.Enqueue(originNodeId);
			while (pending.Count > 0)
			{
				string nodeId = pending.Dequeue();
				foreach (string nextNodeId in edges[nodeId])
				{
					if (visited.Add(nextNodeId))
						pending.Enqueue(nextNodeId);
				}
			}

			if (visited.Count != nodesById.Count)
				throw new ArgumentException("Mission " + id + " contains nodes " + failure + ".");
		}
	}

	[Serializable]
	public sealed class MissionNode
	{
		public string id;
		public string npcLine;
		public string learnerPrompt;
		public string hint;
		public string fallbackNodeId;
		public MissionTransition[] transitions;
	}

	[Serializable]
	public sealed class MissionTransition
	{
		public string intentId;
		public string nextNodeId;
		public string[] responseAlternatives;
	}
}