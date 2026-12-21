using System;
using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public sealed partial class LessonSession
	{
		public void RestorePlan(SessionCheckpoint checkpoint, DateTime utcNow)
		{
			if (checkpoint == null)
				throw new ArgumentNullException(nameof(checkpoint));
			checkpoint.Validate(_curriculum);
			if (checkpoint.missionCheckpoint != null)
				throw new ArgumentException("Resume a mission checkpoint through MissionSession.", nameof(checkpoint));
			if (checkpoint.plan.mission != null && checkpoint.plan.steps.Length == 0)
				throw new ArgumentException("Resume an empty exercise plan through MissionSession.", nameof(checkpoint));
			ValidateStartState();

			_plan = CopyPlan(checkpoint.plan);
			_lastCheckpoint = checkpoint.Copy();
			_planSteps = _plan.steps.Select(CopyStep).ToList();
			_planIndex = checkpoint.cursor;
			_planCompleted = _planIndex == _planSteps.Count;
			Source = _plan.source;
			_isMainPractice = Source == SessionPlanner.TodaySource;
			_isManualPractice = Source == SessionPlanner.ManualPracticeSource;
			_isVocabularyPractice = Source == SessionPlanner.VocabularySource;
			_forceTypedRecall = false;
			IsColdRecall = false;
			_manualExercises = Array.Empty<Exercise>();
			Unit = string.IsNullOrEmpty(_plan.resumeUnitId)
				? _curriculum.UnitFor(_planSteps[Math.Min(_planIndex, _planSteps.Count - 1)].exerciseId)
				: _curriculum.UnitById(_plan.resumeUnitId);
			Current = null;
			CurrentExerciseUnit = null;
			_currentIsReview = false;
			ResetRepairState();
			_sessionOutcomes.Clear();
			_sessionOutcomes.AddRange(checkpoint.outcomes.Select(outcome => outcome.Copy()));
			_pendingOutcome = null;
			_currentAttemptId = null;
			foreach (var outcome in _sessionOutcomes)
			{
				if (!outcome.isMainPractice || outcome.skipped || outcome.answerOutcome == nameof(AnswerOutcome.NeedsSelfCheck))
					continue;

				_sessionActions++;
				if (outcome.correct)
					continue;

				_sessionFailedExerciseIds.Add(outcome.exerciseId);
				if (!outcome.isRepair)
					_repairActionByExerciseId.TryAdd(outcome.exerciseId, _sessionActions);
			}

			for (int index = 0; index <= _planIndex && index < _planSteps.Count; index++)
			{
				if (!_planSteps[index].isRepair)
					continue;

				_repairActionByExerciseId.Remove(_planSteps[index].exerciseId);
				_sessionRepairs++;
			}

			ResetAnswer();
			if (_planCompleted)
			{
				State = LessonSessionState.Completed;
				return;
			}

			SetPlanExercise(utcNow, _planSteps[_planIndex].isRepair);
		}

		public async Awaitable PersistAsync(double activeSeconds = 0d)
		{
			if (_saving)
				throw new InvalidOperationException("A save is already running.");
			if ((_pending == null && _pendingSkillProfile == null && _pendingOutcome == null) ||
				(State != LessonSessionState.Answered && State != LessonSessionState.SaveError))
				throw new InvalidOperationException("There is no answered result to save.");

			_saving = true;
			State = LessonSessionState.Persisting;
			try
			{
				var checkpoint = _pendingOutcome == null
					? _lastCheckpoint?.Copy()
					: _plan == null ? _lastCheckpoint?.Copy() : CreateCheckpoint(Profile, activeSeconds);
				if (IsCurrentSkillStep && _skillRepository != null)
				{
					var skillSnapshot = _pendingSkillProfile?.Copy() ?? _skillProfile.Copy();
					skillSnapshot.sessionCheckpoint = checkpoint?.Copy();
					await _skillRepository.SaveAsync(skillSnapshot);
					_skillProfile = skillSnapshot;
					_checkpointInSkillProfile = checkpoint != null;
				}
				else
				{
					var profileSnapshot = _pending?.Copy() ?? Profile.Copy();
					await _repository.SaveAsync(profileSnapshot, checkpoint);
					Profile = profileSnapshot;
					_checkpointInSkillProfile = false;
				}

				_lastCheckpoint = checkpoint?.Copy();
				_pending = null;
				_pendingSkillProfile = null;
				if (_pendingOutcome != null)
				{
					_sessionOutcomes.Add(_pendingOutcome.Copy());
					_pendingOutcome = null;
				}
				State = LessonSessionState.Answered;
			}
			catch
			{
				State = LessonSessionState.SaveError;
				throw;
			}
			finally
			{
				_saving = false;
			}
		}

		public async Awaitable ClearCheckpointAsync()
		{
			if (_saving || HasPendingSave || State != LessonSessionState.Completed || !_planCompleted)
				throw new InvalidOperationException("Only a saved completed plan checkpoint can be cleared.");

			_saving = true;
			try
			{
				var skillSnapshot = _skillProfile.Copy();
				skillSnapshot.sessionCheckpoint = null;
				if (_skillRepository == null)
					await _repository.SaveAsync(Profile.Copy(), null);
				else if (_checkpointInSkillProfile)
				{
					await _repository.SaveAsync(Profile.Copy(), null);
					await _skillRepository.SaveAsync(skillSnapshot);
				}
				else
				{
					await _skillRepository.SaveAsync(skillSnapshot);
					await _repository.SaveAsync(Profile.Copy(), null);
				}
				_skillProfile = skillSnapshot;
				_lastCheckpoint = null;
			}
			finally
			{
				_saving = false;
			}
		}

		public async Awaitable DiscardUnavailableCheckpointAsync()
		{
			if (!_checkpointUnavailable || _saving || HasPendingSave || State != LessonSessionState.Ready)
				throw new InvalidOperationException("Only an unavailable checkpoint can be discarded from the ready state.");

			_saving = true;
			try
			{
				if (_v1CheckpointUnavailable)
					await _repository.DiscardUnavailableCheckpointAsync(Profile.Copy());
				else
					await _repository.SaveAsync(Profile.Copy(), null);

				if (_skillRepository != null)
				{
					var skillSnapshot = _skillProfile.Copy();
					skillSnapshot.sessionCheckpoint = null;
					if (_skillCheckpointUnavailable)
					{
						if (_skillRepository is not ISkillProfileCheckpointRepository checkpointRepository)
							throw new InvalidOperationException("Skill checkpoint repository does not support explicit discard.");

						await checkpointRepository.DiscardUnavailableCheckpointAsync(skillSnapshot);
					}
					else
						await _skillRepository.SaveAsync(skillSnapshot);

					_skillProfile = skillSnapshot;
				}
				_v1CheckpointUnavailable = false;
				_skillCheckpointUnavailable = false;
				_checkpointUnavailable = false;
				_checkpointInSkillProfile = false;
				_lastCheckpoint = null;
			}
			finally
			{
				_saving = false;
			}
		}

		private SessionCheckpoint CreateCheckpoint(Profile profile, double activeSeconds)
		{
			if (_pendingOutcome == null)
				throw new InvalidOperationException("A plan answer outcome is required for its checkpoint.");

			var steps = _planSteps.Select(CopyStep).ToList();
			int cursor = _planIndex + 1;
			var repair = FindReadyRepair(profile);
			if (repair != null)
			{
				var repairUnit = _curriculum.UnitFor(repair.id);
				steps.Insert(cursor, new SessionStep
				{
					unitId = repairUnit.id,
					exerciseId = repair.id,
					source = string.IsNullOrEmpty(repairUnit.personalEntryId)
						? string.Empty
						: SessionPlanner.PersonalVocabularySource,
					personalEntryId = repairUnit.personalEntryId ?? string.Empty,
					isRepair = true
				});
			}

			var plan = CopyPlan(_plan);
			plan.steps = steps.ToArray();
			var outcomes = _sessionOutcomes.Select(outcome => outcome.Copy()).ToList();
			outcomes.Add(_pendingOutcome.Copy());
			return new SessionCheckpoint
			{
				plan = plan,
				cursor = cursor,
				outcomes = outcomes.ToArray(),
				activeSeconds = activeSeconds,
				contentVersion = plan.contentVersion,
				attemptId = _pendingOutcome.attemptId
			};
		}
	}
}
