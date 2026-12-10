using System;
using System.Collections.Generic;
using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public enum MissionSessionState
	{
		Running,
		Persisting,
		Completed,
		Exited,
		SaveError
	}

	public sealed class MissionSession
	{
		private readonly IProfileRepository _repository;
		private readonly ISkillProfileRepository _skillRepository;
		private readonly Profile _profile;
		private SkillProfile _skillProfile;
		private readonly SessionPlan _plan;
		private readonly MissionRunner _runner;
		private readonly bool _checkpointInSkillProfile;
		private SessionCheckpoint _checkpoint;
		private SessionCheckpoint _pendingCheckpoint;
		private bool _saving;

		public MissionSession(
			Curriculum curriculum,
			MissionDefinition definition,
			SkillCatalog catalog,
			SkillCatalogIndex skillCatalog,
			SessionPlan plan,
			IProfileRepository repository,
			Profile profile,
			SessionCheckpoint checkpoint = null,
			ISkillProfileRepository skillRepository = null,
			SkillProfile skillProfile = null,
			bool? checkpointInSkillProfile = null
		)
		{
			if (curriculum == null)
				throw new ArgumentNullException(nameof(curriculum));
			if (definition == null)
				throw new ArgumentNullException(nameof(definition));
			if (catalog == null)
				throw new ArgumentNullException(nameof(catalog));
			if (skillCatalog == null)
				throw new ArgumentNullException(nameof(skillCatalog));
			if (plan == null)
				throw new ArgumentNullException(nameof(plan));
			_repository = repository;
			_skillRepository = skillRepository;
			_profile = profile?.Copy();
			_skillProfile = skillProfile?.Copy() ?? new SkillProfile();

			curriculum.Validate();
			_profile?.Validate(curriculum);
			definition.Validate(catalog);
			ValidatePlan(plan, definition, skillCatalog);
			_checkpointInSkillProfile = checkpointInSkillProfile ??
				plan.contentVersion == SessionPlanner.SkillContentVersion;
			if (_checkpointInSkillProfile && _skillRepository == null)
				throw new ArgumentException("A skill-version mission plan requires its skill profile repository.", nameof(skillRepository));
			if (_checkpointInSkillProfile && skillProfile == null)
				throw new ArgumentException("A skill-version mission plan requires its loaded skill profile.", nameof(skillProfile));
			if (!_checkpointInSkillProfile && _repository == null)
				throw new ArgumentException("A legacy mission plan requires its v1 profile repository.", nameof(repository));
			if (!_checkpointInSkillProfile && _profile == null)
				throw new ArgumentException("A legacy mission plan requires its v1 profile.", nameof(profile));
			_skillProfile.Validate();
			if (_checkpointInSkillProfile && _skillProfile.sessionCheckpoint != null && checkpoint == null)
				throw new ArgumentException("A saved skill mission checkpoint must be resumed or explicitly resolved.", nameof(skillProfile));
			if (_checkpointInSkillProfile && checkpoint != null &&
				JsonUtility.ToJson(_skillProfile.sessionCheckpoint) != JsonUtility.ToJson(checkpoint))
				throw new ArgumentException("Mission checkpoint does not match the skill profile checkpoint owner.", nameof(checkpoint));
			_plan = plan.Copy();
			if (checkpoint != null)
			{
				checkpoint.Validate(curriculum);
				if (checkpoint.plan.id != _plan.id || checkpoint.cursor != _plan.steps.Length)
					throw new ArgumentException("Mission session must resume from the completed exercise portion of its plan.", nameof(checkpoint));

				_checkpoint = checkpoint.Copy();
			}
			else if (_plan.steps.Length != 0)
				throw new ArgumentException("A mission cannot start before the planned exercise steps are committed.", nameof(checkpoint));

			_runner = _checkpoint?.missionCheckpoint == null
				? new MissionRunner(definition, catalog)
				: new MissionRunner(definition, catalog, _checkpoint.missionCheckpoint, _plan.id);
		}

		public MissionSessionState State => _saving
			? MissionSessionState.Persisting
			: _pendingCheckpoint != null
				? MissionSessionState.SaveError
				: _runner.State switch
			{
				MissionRunState.Completed => MissionSessionState.Completed,
				MissionRunState.Exited => MissionSessionState.Exited,
				_ => MissionSessionState.Running
			};
		public string CurrentNodeId => _runner.CurrentNodeId;
		public string CurrentNpcLine => _runner.CurrentNpcLine;
		public string CurrentLearnerPrompt => _runner.CurrentLearnerPrompt;
		public string CurrentHint => _runner.CurrentHint;
		public string[] AvailableIntentIds => _runner.AvailableIntentIds;
		public MissionNodeEvidence[] Evidence => _runner.Evidence;
		public bool HasPendingSave => _pendingCheckpoint != null;
		public SessionCheckpoint LastCheckpoint => _checkpoint?.Copy();
		public SessionPlan Plan => _plan.Copy();

		public async Awaitable<bool> SubmitResponseAsync(
			string intentId,
			AnswerEvaluation evaluation,
			bool assisted,
			double activeSeconds
		)
		{
			EnsureCanCommit(activeSeconds);
			if (!_runner.SubmitResponse(intentId, evaluation, assisted, CreateAttemptId()))
				return false;

			_pendingCheckpoint = CreateCheckpoint(activeSeconds);
			await PersistPendingAsync();
			return true;
		}

		public async Awaitable<bool> SkipCurrentAsync(double activeSeconds)
		{
			EnsureCanCommit(activeSeconds);
			if (!_runner.SkipCurrent(CreateAttemptId()))
				return false;

			_pendingCheckpoint = CreateCheckpoint(activeSeconds);
			await PersistPendingAsync();
			return true;
		}

		public async Awaitable<bool> ExitAsync(double activeSeconds)
		{
			EnsureCanCommit(activeSeconds);
			if (!_runner.Exit())
				return false;

			_pendingCheckpoint = CreateCheckpoint(activeSeconds);
			await PersistPendingAsync();
			return true;
		}

		public async Awaitable RetrySaveAsync()
		{
			if (_pendingCheckpoint == null)
				throw new InvalidOperationException("There is no failed mission checkpoint to retry.");

			await PersistPendingAsync();
		}

		public async Awaitable ClearCheckpointAsync()
		{
			if (_saving || _pendingCheckpoint != null)
				throw new InvalidOperationException("Save the current mission checkpoint before closing the result.");
			if (_runner.State == MissionRunState.Running)
				throw new InvalidOperationException("A running mission cannot clear its checkpoint.");
			if (_checkpoint == null)
				return;

			_saving = true;
			try
			{
				var skillSnapshot = _skillProfile.Copy();
				skillSnapshot.sessionCheckpoint = null;
				if (_skillRepository == null)
					await _repository.SaveAsync(_profile.Copy(), null);
				else if (_checkpointInSkillProfile)
				{
					await _repository.SaveAsync(_profile.Copy(), null);
					await _skillRepository.SaveAsync(skillSnapshot);
				}
				else
				{
					await _skillRepository.SaveAsync(skillSnapshot);
					await _repository.SaveAsync(_profile.Copy(), null);
				}

				_skillProfile = skillSnapshot;
				_checkpoint = null;
			}
			finally
			{
				_saving = false;
			}
		}

		public MissionRunResult GetResult()
		{
			if (_saving || _pendingCheckpoint != null)
				throw new InvalidOperationException("Save the current mission checkpoint before reading its result.");

			return _runner.GetResult();
		}

		private void EnsureCanCommit(double activeSeconds)
		{
			if (_saving || _pendingCheckpoint != null)
				throw new InvalidOperationException("A mission checkpoint save must finish or be retried before another action.");
			if (double.IsNaN(activeSeconds) || double.IsInfinity(activeSeconds) || activeSeconds < 0d)
				throw new ArgumentOutOfRangeException(nameof(activeSeconds));
			if (_runner.State != MissionRunState.Running)
				throw new InvalidOperationException("Mission is no longer active.");
		}

		private SessionCheckpoint CreateCheckpoint(double activeSeconds)
		{
			var missionCheckpoint = _runner.CreateCheckpoint(_plan.id);
			var previous = _checkpoint;
			return new SessionCheckpoint
			{
				plan = _plan.Copy(),
				cursor = previous?.cursor ?? 0,
				outcomes = previous?.outcomes == null
					? Array.Empty<SessionStepOutcome>()
					: Array.ConvertAll(previous.outcomes, outcome => outcome?.Copy()),
				missionCheckpoint = missionCheckpoint,
				activeSeconds = activeSeconds,
				contentVersion = _plan.contentVersion,
				attemptId = missionCheckpoint.evidence.Length == 0
					? CreateAttemptId()
					: missionCheckpoint.evidence[missionCheckpoint.evidence.Length - 1].attemptId
			};
		}

		private string CreateAttemptId()
		{
			var existingAttemptIds = new HashSet<string>(StringComparer.Ordinal);
			if (_checkpoint?.outcomes != null)
			{
				foreach (var outcome in _checkpoint.outcomes)
				{
					if (outcome != null)
						existingAttemptIds.Add(outcome.attemptId);
				}
			}

			foreach (var evidence in _runner.Evidence)
				existingAttemptIds.Add(evidence.AttemptId);

			string attemptId;
			do
				attemptId = Guid.NewGuid().ToString("N");
			while (!existingAttemptIds.Add(attemptId));

			return attemptId;
		}

		private async Awaitable PersistPendingAsync()
		{
			if (_saving)
				throw new InvalidOperationException("A mission checkpoint save is already running.");

			_saving = true;
			try
			{
				var snapshot = _pendingCheckpoint.Copy();
				if (_checkpointInSkillProfile)
				{
					var skillSnapshot = _skillProfile.Copy();
					skillSnapshot.sessionCheckpoint = snapshot.Copy();
					await _skillRepository.SaveAsync(skillSnapshot);
					_skillProfile = skillSnapshot;
				}
				else
					await _repository.SaveAsync(_profile.Copy(), snapshot);

				_checkpoint = snapshot;
				_pendingCheckpoint = null;
			}
			finally
			{
				_saving = false;
			}
		}

		internal static void ValidatePlan(SessionPlan plan, MissionDefinition definition, SkillCatalogIndex skillCatalog)
		{
			if (string.IsNullOrWhiteSpace(plan.id) || plan.mission == null || plan.steps == null ||
				plan.mission.missionId != definition.id || plan.mission.missionContextId != definition.contextId ||
				plan.mission.estimatedSeconds != definition.estimatedSeconds ||
				(plan.contentVersion != SessionPlanner.ContentVersion && plan.contentVersion != SessionPlanner.SkillContentVersion) ||
				(plan.source != SessionPlanner.TodaySource && plan.source != SessionPlanner.ReviewOnlySource) ||
				(plan.budget != 5 && plan.budget != 10 && plan.budget != 15))
				throw new ArgumentException("Mission session plan does not match the authored mission.", nameof(plan));

			plan.mission.Validate();
			var transferVariant = skillCatalog.FindVariant(plan.mission.transfer.variantId);
			if (transferVariant == null || transferVariant.isLegacy ||
				transferVariant.primarySkillId != plan.mission.transfer.skillId ||
				transferVariant.contextId != plan.mission.transfer.contextId ||
				transferVariant.estimatedSeconds != plan.mission.transfer.estimatedSeconds ||
				!Array.Exists(definition.primarySkillIds, skillId => skillId == transferVariant.primarySkillId) ||
				(transferVariant.mode != ExerciseMode.TypedRecall && transferVariant.mode != ExerciseMode.Listening) ||
				plan.EstimatedSeconds > plan.budget * 60)
				throw new ArgumentException("Mission transfer plan no longer matches an authored independent variant.", nameof(plan));

			transferVariant.Validate();
		}
	}
}