using System;
using System.Collections.Generic;
using System.Linq;

namespace LearnEnglish.Core
{
	public enum MissionRunState
	{
		Running,
		Completed,
		Exited
	}

	[Serializable]
	public sealed class MissionNodeCheckpoint
	{
		public string nodeId;
		public string nextNodeId;
		public string intentId;
		public string responseAlternative;
		public AnswerOutcome outcome;
		public string evidenceKind;
		public bool assisted;
		public string attemptId;

		public MissionNodeCheckpoint Copy() => (MissionNodeCheckpoint)MemberwiseClone();
	}

	[Serializable]
	public sealed class MissionRunCheckpoint
	{
		public string planId;
		public string missionId;
		public string contentVersion;
		public string currentNodeId;
		public MissionRunState state;
		public MissionNodeCheckpoint[] evidence = Array.Empty<MissionNodeCheckpoint>();
		public bool IsEmpty => string.IsNullOrEmpty(planId) && string.IsNullOrEmpty(missionId) &&
			string.IsNullOrEmpty(contentVersion) && string.IsNullOrEmpty(currentNodeId) &&
			state == MissionRunState.Running && (evidence == null || evidence.Length == 0);

		public void Validate(string expectedPlanId, MissionSessionPlan plannedMission)
		{
			if (plannedMission == null || string.IsNullOrWhiteSpace(expectedPlanId) ||
				planId != expectedPlanId || missionId != plannedMission.missionId ||
				contentVersion != plannedMission.contentVersion ||
				string.IsNullOrWhiteSpace(currentNodeId) ||
				!Enum.IsDefined(typeof(MissionRunState), state) ||
				evidence == null || evidence.Length > 5 ||
				(evidence.Length == 0 && state != MissionRunState.Exited))
				throw new ArgumentException("Invalid mission run checkpoint.");

			var attemptIds = new HashSet<string>(StringComparer.Ordinal);
			foreach (var entry in evidence)
			{
				if (entry == null || string.IsNullOrWhiteSpace(entry.nodeId) ||
					string.IsNullOrWhiteSpace(entry.nextNodeId) ||
					!Enum.IsDefined(typeof(AnswerOutcome), entry.outcome) ||
					entry.outcome == AnswerOutcome.Unavailable ||
					(entry.outcome == AnswerOutcome.Correct && string.IsNullOrWhiteSpace(entry.responseAlternative)) ||
					(entry.outcome != AnswerOutcome.Correct && !string.IsNullOrEmpty(entry.responseAlternative)) ||
					string.IsNullOrWhiteSpace(entry.attemptId) || !attemptIds.Add(entry.attemptId))
					throw new ArgumentException("Mission run checkpoint contains invalid or repeated node evidence.");
			}
		}

		public MissionRunCheckpoint Copy() => new()
		{
			planId = planId,
			missionId = missionId,
			contentVersion = contentVersion,
			currentNodeId = currentNodeId,
			state = state,
			evidence = evidence?.Select(entry => entry?.Copy()).ToArray() ?? Array.Empty<MissionNodeCheckpoint>()
		};
	}

	public sealed class MissionNodeEvidence
	{
		internal MissionNodeEvidence(
			string nodeId,
			string nextNodeId,
			string intentId,
			string responseAlternative,
			AnswerOutcome outcome,
			string evidenceKind,
			bool assisted,
			string attemptId
		)
		{
			NodeId = nodeId;
			NextNodeId = nextNodeId;
			IntentId = intentId;
			ResponseAlternative = responseAlternative;
			Outcome = outcome;
			EvidenceKind = evidenceKind;
			Assisted = assisted;
			AttemptId = attemptId;
		}

		public string NodeId { get; }
		public string NextNodeId { get; }
		public string IntentId { get; }
		public string ResponseAlternative { get; }
		public AnswerOutcome Outcome { get; }
		public string EvidenceKind { get; }
		public bool Assisted { get; }
		public string AttemptId { get; }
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

		public MissionRunner(
			MissionDefinition definition,
			SkillCatalog catalog,
			MissionRunCheckpoint checkpoint,
			string expectedPlanId
		) : this(definition, catalog)
		{
			RestoreCheckpoint(checkpoint, expectedPlanId);
		}

		public MissionRunState State { get; private set; }
		public string CurrentNodeId => _currentNodeId;
		public string CurrentNpcLine => GetCurrentNode().NpcLine;
		public string CurrentLearnerPrompt => GetCurrentNode().LearnerPrompt;
		public string CurrentHint => GetCurrentNode().Hint;
		public string[] AvailableIntentIds => GetCurrentNode().CopyIntentIds();
		public MissionNodeEvidence[] Evidence => _evidence.ToArray();

		public bool SubmitResponse(string intentId, AnswerEvaluation evaluation, bool assisted)
			=> SubmitResponse(intentId, evaluation, assisted, NewAttemptId());

		public bool SubmitResponse(string intentId, AnswerEvaluation evaluation, bool assisted, string attemptId)
		{
			if (evaluation == null)
				throw new ArgumentNullException(nameof(evaluation));

			EnsureRunning();
			if (evaluation.Outcome == AnswerOutcome.Unavailable)
				return false;
			if (evaluation.Outcome == AnswerOutcome.Skipped)
				throw new ArgumentException("Use SkipCurrent to skip a mission node.", nameof(evaluation));
			ValidateAttemptId(attemptId);

			var currentNode = GetCurrentNode();
			string nextNodeId;
			string recordedIntentId = string.Empty;
			string responseAlternative = string.Empty;
			switch (evaluation.Outcome)
			{
				case AnswerOutcome.Correct:
					if (string.IsNullOrWhiteSpace(intentId) ||
						!currentNode.TryGetNextNode(intentId, out nextNodeId) ||
						!currentNode.ContainsResponseAlternative(intentId, evaluation.MatchedAlternative))
						throw new ArgumentException("A correct mission response must select an authored intent for node " + currentNode.Id + ".", nameof(intentId));

					recordedIntentId = intentId;
					responseAlternative = evaluation.MatchedAlternative;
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
				responseAlternative,
				evaluation.Outcome,
				evaluation.EvidenceKind,
				assisted,
				attemptId
			);
			return true;
		}

		public bool SkipCurrent()
			=> SkipCurrent(NewAttemptId());

		public bool SkipCurrent(string attemptId)
		{
			EnsureRunning();
			ValidateAttemptId(attemptId);
			Advance(
				GetCurrentNode().FallbackNodeId,
				string.Empty,
				string.Empty,
				AnswerOutcome.Skipped,
				string.Empty,
				false,
				attemptId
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

		public MissionRunCheckpoint CreateCheckpoint(string planId) => new()
		{
			planId = string.IsNullOrWhiteSpace(planId)
				? throw new ArgumentException("Mission checkpoint plan ID is required.", nameof(planId))
				: planId,
			missionId = _missionId,
			contentVersion = MissionDefinition.CurrentContentVersion,
			currentNodeId = _currentNodeId,
			state = State,
			evidence = _evidence.ConvertAll(entry => new MissionNodeCheckpoint
			{
				nodeId = entry.NodeId,
				nextNodeId = entry.NextNodeId,
				intentId = entry.IntentId,
				responseAlternative = entry.ResponseAlternative,
				outcome = entry.Outcome,
				evidenceKind = entry.EvidenceKind,
				assisted = entry.Assisted,
				attemptId = entry.AttemptId
			}).ToArray()
		};

		private void RestoreCheckpoint(MissionRunCheckpoint checkpoint, string expectedPlanId)
		{
			if (checkpoint == null)
				throw new ArgumentNullException(nameof(checkpoint));
			checkpoint.Validate(expectedPlanId, new MissionSessionPlan
			{
				missionId = _missionId,
				contentVersion = MissionDefinition.CurrentContentVersion
			});

			foreach (var entry in checkpoint.evidence)
			{
				if (entry.nodeId != _currentNodeId)
					throw new ArgumentException("Mission checkpoint evidence is not a continuous node path.", nameof(checkpoint));

				string destination;
				if (entry.outcome == AnswerOutcome.Correct)
				{
					if (string.IsNullOrWhiteSpace(entry.intentId) ||
						!GetCurrentNode().TryGetNextNode(entry.intentId, out destination) ||
						!GetCurrentNode().ContainsResponseAlternative(entry.intentId, entry.responseAlternative))
						throw new ArgumentException("Mission checkpoint selects an unauthored intent transition.", nameof(checkpoint));
				}
				else if (entry.outcome is AnswerOutcome.Incorrect or AnswerOutcome.MinorTypo or AnswerOutcome.NeedsSelfCheck or AnswerOutcome.Skipped)
				{
					if (!string.IsNullOrEmpty(entry.intentId) || !string.IsNullOrEmpty(entry.responseAlternative) ||
						(entry.outcome == AnswerOutcome.Skipped && (entry.assisted || !string.IsNullOrEmpty(entry.evidenceKind))))
						throw new ArgumentException("Mission checkpoint has invalid fallback evidence.", nameof(checkpoint));
					destination = GetCurrentNode().FallbackNodeId;
				}
				else
					throw new ArgumentException("Mission checkpoint has an unsupported outcome.", nameof(checkpoint));

				if (entry.nextNodeId != destination)
					throw new ArgumentException("Mission checkpoint transition does not match the authored graph.", nameof(checkpoint));

				Advance(destination, entry.intentId ?? string.Empty, entry.responseAlternative ?? string.Empty,
					entry.outcome, entry.evidenceKind ?? string.Empty, entry.assisted, entry.attemptId);
			}

			if (_currentNodeId != checkpoint.currentNodeId ||
				(checkpoint.state == MissionRunState.Exited && State != MissionRunState.Running) ||
				(checkpoint.state == MissionRunState.Completed && State != MissionRunState.Completed) ||
				(checkpoint.state == MissionRunState.Running && State != MissionRunState.Running))
				throw new ArgumentException("Mission checkpoint state does not match its node evidence.", nameof(checkpoint));

			State = checkpoint.state;
		}

		private MissionNodeSnapshot GetCurrentNode() => _nodesById[_currentNodeId];

		private void Advance(
			string nextNodeId,
			string intentId,
			string responseAlternative,
			AnswerOutcome outcome,
			string evidenceKind,
			bool assisted,
			string attemptId
		)
		{
			if (!_nodesById.ContainsKey(nextNodeId) ||
				_visitedNodeIds.Contains(nextNodeId) ||
				_visitedNodeIds.Count >= _nodesById.Count ||
				_evidence.Exists(entry => entry.AttemptId == attemptId))
				throw new InvalidOperationException("Mission graph attempted to revisit or exceed its validated node limit.");

			_evidence.Add(new MissionNodeEvidence(
				_currentNodeId,
				nextNodeId,
				intentId,
				responseAlternative,
				outcome,
				evidenceKind,
				assisted,
				attemptId
			));
			_visitedNodeIds.Add(nextNodeId);
			_currentNodeId = nextNodeId;
			if (_currentNodeId == _finalNodeId)
				State = MissionRunState.Completed;
		}

		private void ValidateAttemptId(string attemptId)
		{
			if (string.IsNullOrWhiteSpace(attemptId) || _evidence.Exists(entry => entry.AttemptId == attemptId))
				throw new ArgumentException("Mission attempt ID must be non-empty and unique.", nameof(attemptId));
		}

		private static string NewAttemptId() => Guid.NewGuid().ToString("N");

		private void EnsureRunning()
		{
			if (State != MissionRunState.Running)
				throw new InvalidOperationException("Mission is no longer active.");
		}

		private sealed class MissionNodeSnapshot
		{
			private readonly Dictionary<string, string> _nextNodeByIntent = new(StringComparer.Ordinal);
			private readonly Dictionary<string, string[]> _responseAlternativesByIntent = new(StringComparer.Ordinal);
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
					_responseAlternativesByIntent.Add(transition.intentId, (string[])transition.responseAlternatives.Clone());
				}
			}

			public string Id { get; }
			public string NpcLine { get; }
			public string LearnerPrompt { get; }
			public string Hint { get; }
			public string FallbackNodeId { get; }

			public bool TryGetNextNode(string intentId, out string nextNodeId) => _nextNodeByIntent.TryGetValue(intentId, out nextNodeId);
			public bool ContainsResponseAlternative(string intentId, string responseAlternative) =>
				_responseAlternativesByIntent.TryGetValue(intentId, out var alternatives) &&
				Array.Exists(alternatives, alternative => alternative == responseAlternative);

			public string[] CopyIntentIds() => (string[])_intentIds.Clone();
		}
	}
}