using System;
using System.Globalization;
using System.Linq;
using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class LessonCheckpointStore
	{
		private readonly IProfileRepository _repository;
		private readonly ISkillProfileRepository _skillRepository;
		private SessionCheckpoint _lastCheckpoint;
		private bool _v1CheckpointUnavailable;
		private bool _skillCheckpointUnavailable;

		public LessonCheckpointStore(
			IProfileRepository repository,
			ISkillProfileRepository skillRepository,
			SessionCheckpoint checkpoint,
			bool checkpointUnavailable,
			bool skillCheckpointUnavailable,
			bool checkpointInSkillProfile,
			bool checkpointConflict
		)
		{
			_repository = repository ?? throw new ArgumentNullException(nameof(repository));
			_skillRepository = skillRepository;
			_lastCheckpoint = checkpoint?.Copy();
			_v1CheckpointUnavailable = checkpointUnavailable;
			_skillCheckpointUnavailable = skillCheckpointUnavailable;
			CheckpointUnavailable = checkpointUnavailable || skillCheckpointUnavailable || checkpointConflict;
			CheckpointInSkillProfile = checkpointInSkillProfile;
		}

		public bool HasSkillRepository => _skillRepository != null;
		public SessionCheckpoint LastCheckpoint => _lastCheckpoint?.Copy();
		public bool CheckpointUnavailable { get; private set; }
		public bool CheckpointInSkillProfile { get; private set; }
		public bool Saving { get; private set; }

		public static (SessionCheckpoint Checkpoint, bool InSkillProfile, bool Conflict) Choose(
			SessionCheckpoint checkpoint,
			SessionCheckpoint skillCheckpoint
		)
		{
			if (skillCheckpoint == null)
				return (checkpoint, false, false);
			if (checkpoint == null)
				return (skillCheckpoint, true, false);
			if (checkpoint.plan.id != skillCheckpoint.plan.id)
			{
				if (!TryParsePlanned(checkpoint, out var planned) ||
					!TryParsePlanned(skillCheckpoint, out var skillPlanned) ||
					planned == skillPlanned)
					return (checkpoint, false, true);

				return skillPlanned > planned ? (skillCheckpoint, true, false) : (checkpoint, false, false);
			}
			if (skillCheckpoint.cursor > checkpoint.cursor)
				return (skillCheckpoint, true, false);

			if (skillCheckpoint.cursor == checkpoint.cursor && HasSameOutcomes(checkpoint, skillCheckpoint) &&
				skillCheckpoint.activeSeconds != checkpoint.activeSeconds)
			{
				return skillCheckpoint.activeSeconds > checkpoint.activeSeconds
					? (skillCheckpoint, true, false)
					: (checkpoint, false, false);
			}

			bool conflict = skillCheckpoint.cursor == checkpoint.cursor &&
				JsonUtility.ToJson(checkpoint) != JsonUtility.ToJson(skillCheckpoint);
			return (checkpoint, false, conflict);
		}

		private static bool HasSameOutcomes(SessionCheckpoint first, SessionCheckpoint second) =>
			first.outcomes.Select(outcome => outcome.attemptId)
				.SequenceEqual(second.outcomes.Select(outcome => outcome.attemptId), StringComparer.Ordinal);

		private static bool TryParsePlanned(SessionCheckpoint checkpoint, out DateTime planned) =>
			DateTime.TryParse(checkpoint.plan.plannedUtc, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out planned);

		public void Remember(SessionCheckpoint checkpoint)
		{
			_lastCheckpoint = checkpoint?.Copy();
		}

		public void ForgetCleared()
		{
			_lastCheckpoint = null;
			CheckpointUnavailable = false;
			CheckpointInSkillProfile = false;
		}

		public async Awaitable SaveSkillProfileAsync(SkillProfile snapshot, SessionCheckpoint checkpoint)
		{
			if (_skillRepository == null)
				throw new InvalidOperationException("A skill profile repository is required.");

			BeginSave();
			try
			{
				snapshot.sessionCheckpoint = checkpoint?.Copy();
				await _skillRepository.SaveAsync(snapshot);
				CheckpointInSkillProfile = checkpoint != null;
				_lastCheckpoint = checkpoint?.Copy();
			}
			finally
			{
				Saving = false;
			}
		}

		public async Awaitable SaveProfileAsync(Profile snapshot, SessionCheckpoint checkpoint)
		{
			BeginSave();
			try
			{
				await _repository.SaveAsync(snapshot, checkpoint);
				CheckpointInSkillProfile = false;
				_lastCheckpoint = checkpoint?.Copy();
			}
			finally
			{
				Saving = false;
			}
		}

		public async Awaitable<SkillProfile> ClearAsync(Profile profile, SkillProfile skillProfile)
		{
			BeginSave();
			try
			{
				var skillSnapshot = skillProfile.Copy();
				skillSnapshot.sessionCheckpoint = null;
				if (_skillRepository == null)
					await _repository.SaveAsync(profile.Copy(), null);
				else if (CheckpointInSkillProfile)
				{
					await _repository.SaveAsync(profile.Copy(), null);
					await _skillRepository.SaveAsync(skillSnapshot);
				}
				else
				{
					await _skillRepository.SaveAsync(skillSnapshot);
					await _repository.SaveAsync(profile.Copy(), null);
				}
				_lastCheckpoint = null;
				return skillSnapshot;
			}
			finally
			{
				Saving = false;
			}
		}

		public async Awaitable<SkillProfile> DiscardUnavailableAsync(Profile profile, SkillProfile skillProfile)
		{
			BeginSave();
			try
			{
				if (_v1CheckpointUnavailable)
					await _repository.DiscardUnavailableCheckpointAsync(profile.Copy());
				else
					await _repository.SaveAsync(profile.Copy(), null);

				var result = skillProfile;
				if (_skillRepository != null)
				{
					var skillSnapshot = skillProfile.Copy();
					skillSnapshot.sessionCheckpoint = null;
					if (_skillCheckpointUnavailable)
					{
						if (_skillRepository is not ISkillProfileCheckpointRepository checkpointRepository)
							throw new InvalidOperationException("Skill checkpoint repository does not support explicit discard.");

						await checkpointRepository.DiscardUnavailableCheckpointAsync(skillSnapshot);
					}
					else
						await _skillRepository.SaveAsync(skillSnapshot);

					result = skillSnapshot;
				}
				_v1CheckpointUnavailable = false;
				_skillCheckpointUnavailable = false;
				CheckpointUnavailable = false;
				CheckpointInSkillProfile = false;
				_lastCheckpoint = null;
				return result;
			}
			finally
			{
				Saving = false;
			}
		}

		private void BeginSave()
		{
			if (Saving)
				throw new InvalidOperationException("A save is already running.");

			Saving = true;
		}
	}
}
