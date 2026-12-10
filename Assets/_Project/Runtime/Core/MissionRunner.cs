using System;
using System.Collections.Generic;

namespace LearnEnglish.Core
{
	public enum MissionRunState
	{
		Running,
		Completed,
		Exited
	}

	public sealed class MissionNodeEvidence
	{
		internal MissionNodeEvidence(
			string nodeId,
			string nextNodeId,
			string intentId,
			AnswerOutcome outcome,
			string evidenceKind,
			bool assisted
		)
		{
			NodeId = nodeId;
			NextNodeId = nextNodeId;
			IntentId = intentId;
			Outcome = outcome;
			EvidenceKind = evidenceKind;
			Assisted = assisted;
		}

		public string NodeId { get; }
		public string NextNodeId { get; }
		public string IntentId { get; }
		public AnswerOutcome Outcome { get; }
		public string EvidenceKind { get; }
		public bool Assisted { get; }
	}

	public sealed class MissionRunResult
	{
		private readonly MissionNodeEvidence[] _evidence;

		internal MissionRunResult(
			string missionId,
			MissionRunState state,
			string currentNodeId,
			MissionNodeEvidence[] evidence
		)
		{
			MissionId = missionId;
			State = state;
			CurrentNodeId = currentNodeId;
			_evidence = (MissionNodeEvidence[])evidence.Clone();
		}

		public string MissionId { get; }
		public MissionRunState State { get; }
		public string CurrentNodeId { get; }
		public MissionNodeEvidence[] Evidence => (MissionNodeEvidence[])_evidence.Clone();
		public bool CanDoConfirmed => false;
	}

	public sealed class MissionRunner
	{
		private readonly string _missionId;
		private readonly string _finalNodeId;
		private readonly Dictionary<string, MissionNodeSnapshot> _nodesById = new(StringComparer.Ordinal);
		private readonly HashSet<string> _visitedNodeIds = new(StringComparer.Ordinal);
		private readonly List<MissionNodeEvidence> _evidence = new();
		private string _currentNodeId;

		public MissionRunner(MissionDefinition definition, SkillCatalog catalog)
		{
			if (definition == null)
				throw new ArgumentNullException(nameof(definition));

			definition.Validate(catalog);
			_missionId = definition.id;
			_finalNodeId = definition.finalNodeId;
			foreach (var node in definition.nodes)
				_nodesById.Add(node.id, new MissionNodeSnapshot(node));

			_currentNodeId = definition.startNodeId;
			_visitedNodeIds.Add(_currentNodeId);
			State = MissionRunState.Running;
		}

		public MissionRunState State { get; private set; }
		public string CurrentNodeId => _currentNodeId;
		public string CurrentNpcLine => GetCurrentNode().NpcLine;
		public string CurrentLearnerPrompt => GetCurrentNode().LearnerPrompt;
		public string CurrentHint => GetCurrentNode().Hint;
		public string[] AvailableIntentIds => GetCurrentNode().CopyIntentIds();
		public MissionNodeEvidence[] Evidence => _evidence.ToArray();

		public bool SubmitResponse(string intentId, AnswerEvaluation evaluation, bool assisted)
		{
			if (evaluation == null)
				throw new ArgumentNullException(nameof(evaluation));

			EnsureRunning();
			if (evaluation.Outcome == AnswerOutcome.Unavailable)
				return false;
			if (evaluation.Outcome == AnswerOutcome.Skipped)
				throw new ArgumentException("Use SkipCurrent to skip a mission node.", nameof(evaluation));

			var currentNode = GetCurrentNode();
			string nextNodeId;
			string recordedIntentId = string.Empty;
			switch (evaluation.Outcome)
			{
				case AnswerOutcome.Correct:
					if (string.IsNullOrWhiteSpace(intentId) || !currentNode.TryGetNextNode(intentId, out nextNodeId))
						throw new ArgumentException("A correct mission response must select an authored intent for node " + currentNode.Id + ".", nameof(intentId));

					recordedIntentId = intentId;
					break;
				case AnswerOutcome.MinorTypo:
				case AnswerOutcome.Incorrect:
				case AnswerOutcome.NeedsSelfCheck:
					if (!string.IsNullOrEmpty(intentId))
						throw new ArgumentException("An unsuccessful mission response cannot select a successful intent.", nameof(intentId));

					nextNodeId = currentNode.FallbackNodeId;
					break;
				default:
					throw new ArgumentOutOfRangeException(nameof(evaluation));
			}

			Advance(
				nextNodeId,
				recordedIntentId,
				evaluation.Outcome,
				evaluation.EvidenceKind,
				assisted
			);
			return true;
		}

		public bool SkipCurrent()
		{
			EnsureRunning();
			Advance(
				GetCurrentNode().FallbackNodeId,
				string.Empty,
				AnswerOutcome.Skipped,
				string.Empty,
				false
			);
			return true;
		}

		public bool Exit()
		{
			if (State != MissionRunState.Running)
				return false;

			State = MissionRunState.Exited;
			return true;
		}

		public MissionRunResult GetResult()
		{
			if (State == MissionRunState.Running)
				throw new InvalidOperationException("A mission result is available only after completion or exit.");

			return new MissionRunResult(_missionId, State, _currentNodeId, _evidence.ToArray());
		}

		private MissionNodeSnapshot GetCurrentNode() => _nodesById[_currentNodeId];

		private void Advance(
			string nextNodeId,
			string intentId,
			AnswerOutcome outcome,
			string evidenceKind,
			bool assisted
		)
		{
			if (!_nodesById.ContainsKey(nextNodeId) ||
				_visitedNodeIds.Contains(nextNodeId) ||
				_visitedNodeIds.Count >= _nodesById.Count)
				throw new InvalidOperationException("Mission graph attempted to revisit or exceed its validated node limit.");

			_evidence.Add(new MissionNodeEvidence(
				_currentNodeId,
				nextNodeId,
				intentId,
				outcome,
				evidenceKind,
				assisted
			));
			_visitedNodeIds.Add(nextNodeId);
			_currentNodeId = nextNodeId;
			if (_currentNodeId == _finalNodeId)
				State = MissionRunState.Completed;
		}

		private void EnsureRunning()
		{
			if (State != MissionRunState.Running)
				throw new InvalidOperationException("Mission is no longer active.");
		}

		private sealed class MissionNodeSnapshot
		{
			private readonly Dictionary<string, string> _nextNodeByIntent = new(StringComparer.Ordinal);
			private readonly string[] _intentIds;

			public MissionNodeSnapshot(MissionNode node)
			{
				Id = node.id;
				NpcLine = node.npcLine;
				LearnerPrompt = node.learnerPrompt;
				Hint = node.hint;
				FallbackNodeId = node.fallbackNodeId;
				_intentIds = new string[node.transitions?.Length ?? 0];
				for (int index = 0; index < _intentIds.Length; index++)
				{
					var transition = node.transitions[index];
					_intentIds[index] = transition.intentId;
					_nextNodeByIntent.Add(transition.intentId, transition.nextNodeId);
				}
			}

			public string Id { get; }
			public string NpcLine { get; }
			public string LearnerPrompt { get; }
			public string Hint { get; }
			public string FallbackNodeId { get; }

			public bool TryGetNextNode(string intentId, out string nextNodeId) => _nextNodeByIntent.TryGetValue(intentId, out nextNodeId);

			public string[] CopyIntentIds() => (string[])_intentIds.Clone();
		}
	}
}