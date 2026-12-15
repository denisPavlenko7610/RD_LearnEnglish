using System;
using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public enum LessonSessionState
	{
		Ready,
		Presenting,
		Answered,
		Persisting,
		Next,
		Completed,
		SaveError,
		Empty
	}

	public sealed class LessonSession
	{
		private const int MaxSessionRepairs = 2;
		private const int HintRungCount = 4;
		private readonly Curriculum _curriculum;
		private readonly IProfileRepository _repository;
		private readonly ISkillProfileRepository _skillRepository;
		private readonly SkillCatalogIndex _skillCatalog;
		private readonly HashSet<string> _mappedExerciseIds;
		private readonly HashSet<string> _sessionFailedExerciseIds = new(StringComparer.Ordinal);
		private readonly Dictionary<string, int> _repairActionByExerciseId = new(StringComparer.Ordinal);
		private Profile _pending;
		private SkillProfile _skillProfile;
		private SkillProfile _pendingSkillProfile;
		private SessionStepOutcome _pendingOutcome;
		private readonly List<SessionStepOutcome> _sessionOutcomes = new();
		private SessionCheckpoint _lastCheckpoint;
		private string _currentAttemptId;
		private bool _checkpointUnavailable;
		private bool _v1CheckpointUnavailable;
		private bool _skillCheckpointUnavailable;
		private bool _checkpointInSkillProfile;
		private bool _saving;
		private bool _listeningPlaybackStarted;
		private bool _listeningTranscriptRevealed;
		private bool _currentIsReview;
		private bool _currentIsRepair;
		private bool _isMainPractice;
		private bool _isManualPractice;
		private bool _isVocabularyPractice;
		private bool _forceTypedRecall;
		private SessionPlan _plan;
		private List<SessionStep> _planSteps;
		private int _planIndex;
		private bool _planCompleted;
		private Exercise[] _manualExercises = Array.Empty<Exercise>();
		private int _manualIndex;
		private int _sessionActions;
		private int _sessionRepairs;
		public Profile Profile { get; private set; }
		public Unit Unit { get; private set; }
		public Unit CurrentExerciseUnit { get; private set; }
		public bool CurrentIsPersonalVocabulary => !string.IsNullOrEmpty(CurrentExerciseUnit?.personalEntryId);
		public Exercise Current { get; private set; }
		public ReviewContext AlternateContext { get; private set; }
		public LessonSessionState State { get; private set; }
		public string Source { get; private set; }
		public SessionCheckpoint LastCheckpoint => _lastCheckpoint?.Copy();
		public bool CheckpointInSkillProfile => _checkpointInSkillProfile;
		public bool CheckpointUnavailable => _checkpointUnavailable;
		public bool IsPlanSession => _plan != null;
		public bool HasPersonalVocabularySteps =>
			_planSteps?.Any(step => step.source == SessionPlanner.PersonalVocabularySource) == true;
		public bool HasPersonalVocabularyCheckpoint =>
			_lastCheckpoint?.plan?.steps?.Any(step => step?.source == SessionPlanner.PersonalVocabularySource) == true;
		public bool PlanCompleted => _planCompleted;
		public int PlanStepNumber => _planSteps == null || _planSteps.Count == 0 ? 0 : _planIndex + 1;
		public int PlanStepCount => _planSteps?.Count ?? 0;
		public IReadOnlyList<string> PlanUnitTitles => _planSteps == null
			? Array.Empty<string>()
			: _planSteps.Select(step => step.unitId)
				.Distinct(StringComparer.Ordinal)
				.Select(unitId => _curriculum.UnitById(unitId).title)
				.ToArray();
		public bool Assisted { get; private set; }
		public bool Answered { get; private set; }
		public bool Skipped { get; private set; }
		public bool Correct { get; private set; }
		public AnswerEvaluation Evaluation { get; private set; }
		public bool LessonFinished { get; private set; }
		public bool CanDoConfirmed { get; private set; }
		public int HintRung { get; private set; }
		public bool IsColdRecall { get; private set; }
		public bool HasPendingSave => _pending != null || _pendingSkillProfile != null || _pendingOutcome != null;
		public SkillProfile SkillProfile => _skillProfile?.Copy() ?? new SkillProfile();
		public bool SelfReportSaved => IsCurrentSkillStep && HasSelfReportedForCurrentAnswer();
		public bool CanSelfReport => State == LessonSessionState.Answered && !HasPendingSave && IsCurrentSkillStep &&
			Evaluation?.Outcome == AnswerOutcome.NeedsSelfCheck && !HasSelfReportedForCurrentAnswer();
		private SessionStep CurrentSkillStep => _planSteps != null && _planIndex >= 0 && _planIndex < _planSteps.Count &&
			_planSteps[_planIndex].isSkillStep ? _planSteps[_planIndex] : null;
		private bool IsCurrentSkillStep => CurrentSkillStep != null;
		private bool IsFirstAttempt => Current != null && (IsCurrentSkillStep
			? !_skillProfile.skills.Any(progress => progress.skillId == CurrentSkillStep.skillId)
			: Profile.items.All(x => x.id != Current.id));
		private bool NeedsScaffolding
		{
			get
			{
				if (Current == null)
					return true;

				if (IsCurrentSkillStep)
				{
					var skillProgress = _skillProfile.skills.SingleOrDefault(progress => progress.skillId == CurrentSkillStep.skillId);
					return skillProgress == null || skillProgress.independentCount == 0;
				}

				var progress = Profile.items.SingleOrDefault(x => x.id == Current.id);
				return progress == null || progress.successes == 0 || progress.failed;
			}
		}
		public bool UsesChoices => !_forceTypedRecall && Current != null && Current.options.Length > 0 &&
			(IsCurrentSkillStep ? CurrentSkillStep.mode == ExerciseMode.Recognition : NeedsScaffolding);
		public bool UsesAssembly => !_forceTypedRecall && Current != null && Current.HasTokens &&
			(IsCurrentSkillStep ? CurrentSkillStep.mode == ExerciseMode.Assembly : NeedsScaffolding);
		public bool UsesPairs => !_forceTypedRecall && Current != null && Current.HasPairs &&
			(IsCurrentSkillStep ? CurrentSkillStep.mode == ExerciseMode.Matching : NeedsScaffolding);
		private string CurrentEvidenceKind
		{
			get
			{
				if (_listeningTranscriptRevealed)
					return EvidenceChannel.Reading;

				return UsesChoices || UsesPairs
					? EvidenceChannel.Choice
					: UsesAssembly
						? EvidenceChannel.Assembly
						: Current != null && Current.HasListeningPrompt && !IsColdRecall
							? EvidenceChannel.Listening
							: EvidenceChannel.Writing;
			}
		}
		private bool ListeningPlaybackUnavailable => Current != null && Current.HasListeningPrompt &&
			!IsColdRecall && !_listeningPlaybackStarted && !_listeningTranscriptRevealed;
		public int PendingCount(DateTime utcNow)
		{
			var availableExerciseIds = new HashSet<string>(_curriculum.Exercises.Select(exercise => exercise.id), StringComparer.Ordinal);
			return Profile.items.Count(item => availableExerciseIds.Contains(item.id) &&
				!_mappedExerciseIds.Contains(item.id) && LearningPolicy.NeedsReview(item, utcNow)) +
				(_skillProfile?.skills?.Count(progress => ReviewPolicy.NeedsReview(progress, utcNow)) ?? 0);
		}

		public bool IsMappedExercise(string exerciseId) =>
			!string.IsNullOrEmpty(exerciseId) && _mappedExerciseIds.Contains(exerciseId);

		public void UpdatePersonalVocabularyEntries(PersonalEntry[] entries)
		{
			string previousVersion = _curriculum.PersonalVocabularyVersion;
			_curriculum.SetPersonalVocabularyEntries(entries);
			if (previousVersion == _curriculum.PersonalVocabularyVersion || !HasPersonalVocabularyCheckpoint)
				return;

			_checkpointUnavailable = true;
			if (_checkpointInSkillProfile)
				_skillCheckpointUnavailable = true;
			else
				_v1CheckpointUnavailable = true;
			_lastCheckpoint = null;
		}

		public SkillProgress SkillProgressForExercise(string exerciseId)
		{
			var skill = _skillCatalog?.FindSkillForExercise(exerciseId);
			return skill == null
				? null
				: _skillProfile.skills.SingleOrDefault(progress => progress.skillId == skill.id)?.Copy();
		}

		public bool HasLearningEvidenceForExercise(string exerciseId)
		{
			if (IsMappedExercise(exerciseId))
				return SkillProgressForExercise(exerciseId)?.history.Any(evidence => evidence.result != AttemptOutcome.SelfReported) == true;

			return Profile.items.Any(item => item.id == exerciseId);
		}

		public LessonSession(
			Curriculum curriculum,
			IProfileRepository repository,
			Profile profile,
			SessionCheckpoint checkpoint = null,
			bool checkpointUnavailable = false,
			ISkillProfileRepository skillRepository = null,
			SkillProfile skillProfile = null,
			SkillCatalogIndex skillCatalog = null,
			bool skillCheckpointUnavailable = false,
			bool checkpointInSkillProfile = false,
			bool checkpointConflict = false
		)
		{
			curriculum.Validate();
			profile.Validate(curriculum);
			if ((checkpointUnavailable || skillCheckpointUnavailable) && checkpoint != null)
				throw new ArgumentException("An unavailable checkpoint cannot be restored.", nameof(checkpoint));
			_curriculum = curriculum;
			_repository = repository ?? throw new ArgumentNullException(nameof(repository));
			_skillRepository = skillRepository;
			_skillCatalog = skillCatalog;
			_mappedExerciseIds = new HashSet<string>(skillCatalog?.LegacyMappedExerciseIds ?? Array.Empty<string>(),
				StringComparer.Ordinal);
			Profile = profile.Copy();
			_skillProfile = skillProfile?.Copy() ?? new SkillProfile();
			_skillProfile.Validate();
			checkpoint?.Validate(curriculum);
			if (checkpoint?.plan?.steps?.Any(step => step != null && step.isSkillStep) == true &&
				(_skillRepository == null || _skillCatalog == null))
				throw new ArgumentException("Skill session checkpoint requires its profile repository and catalog.", nameof(checkpoint));
			_lastCheckpoint = checkpoint?.Copy();
			_v1CheckpointUnavailable = checkpointUnavailable;
			_skillCheckpointUnavailable = skillCheckpointUnavailable;
			_checkpointUnavailable = checkpointUnavailable || skillCheckpointUnavailable || checkpointConflict;
			_checkpointInSkillProfile = checkpointInSkillProfile;
		}

		public void Start(Unit unit, DateTime utcNow)
		{
			ValidateStart(unit, "Unknown unit.");

			Unit = unit;
			Source = SessionPlanner.TodaySource;
			ClearPlan();
			_isMainPractice = true;
			_isManualPractice = false;
			_isVocabularyPractice = false;
			_forceTypedRecall = false;
			IsColdRecall = false;
			_manualExercises = Array.Empty<Exercise>();
			Current = null;
			CurrentExerciseUnit = null;
			_currentIsReview = false;
			ResetRepairState();
			ResetAnswer();
			MoveNext(utcNow);
		}

		public void StartManualPractice(Unit unit, DateTime utcNow)
		{
			ValidateStart(unit, "Unknown manual-practice unit.");

			Unit = unit;
			Source = SessionPlanner.ManualPracticeSource;
			ClearPlan();
			_isMainPractice = false;
			_isManualPractice = true;
			_isVocabularyPractice = false;
			_forceTypedRecall = false;
			IsColdRecall = false;
			Current = null;
			CurrentExerciseUnit = null;
			_currentIsReview = false;
			ResetRepairState();
			ResetAnswer();
			if (unit.exercises == null || unit.exercises.Length == 0)
			{
				_manualExercises = Array.Empty<Exercise>();
				State = LessonSessionState.Empty;
				return;
			}

			var lessons = unit.exercises.GroupBy(x => x.lesson).OrderBy(x => x.Key).ToArray();
			var selectedLesson = lessons.FirstOrDefault(lesson => lesson.Any(exercise =>
				Profile.items.All(progress => progress.id != exercise.id)));
			_manualExercises = selectedLesson == null
				? lessons.First().ToArray()
				: selectedLesson.Where(exercise => Profile.items.All(progress => progress.id != exercise.id)).ToArray();
			_manualIndex = 0;
			SetManualExercise(utcNow);
		}

		public void StartColdRecall(string exerciseId, DateTime utcNow)
		{
			if (State != LessonSessionState.Ready)
				throw new InvalidOperationException("Exit the current session before starting cold recall.");

			ValidateStartState();
			var unit = _curriculum.UnitFor(exerciseId);
			var exercise = unit.exercises.Single(x => x.id == exerciseId);
			if (Profile.items.All(x => x.id != exerciseId))
				throw new ArgumentException("Cold recall requires a previously attempted exercise.", nameof(exerciseId));

			Unit = unit;
			Source = SessionPlanner.ManualPracticeSource;
			ClearPlan();
			_isMainPractice = false;
			_isManualPractice = true;
			_isVocabularyPractice = false;
			_forceTypedRecall = true;
			IsColdRecall = true;
			_manualExercises = new[] { exercise };
			_manualIndex = 0;
			CurrentExerciseUnit = unit;
			Current = exercise;
			ResetRepairState();
			ResetAnswer();
			var evidence = Profile.items.Single(x => x.id == exerciseId);
			_currentIsReview = LearningPolicy.NeedsReview(evidence, utcNow);
			SetReviewContext(evidence);
			State = LessonSessionState.Presenting;
		}

		private void ValidateStart(Unit unit, string unknownUnitMessage)
		{
			ValidateStartState();
			if (!_curriculum.PlanningUnits.Contains(unit))
				throw new ArgumentException(unknownUnitMessage);
		}

		private void ValidateStartState()
		{
			if (_checkpointUnavailable)
				throw new InvalidOperationException("Discard the unavailable checkpoint before starting a session.");
			if (HasPendingSave || _saving)
				throw new InvalidOperationException("Save the pending answer first.");
			if (State != LessonSessionState.Ready && State != LessonSessionState.Presenting)
				throw new InvalidOperationException("Exit the current session before starting another.");
		}

		public void StartPlan(SessionPlan plan, DateTime utcNow)
		{
			var steps = ValidatePlan(plan);
			if (plan.mission != null && steps.Count == 0)
				throw new InvalidOperationException("Start an empty exercise plan through MissionSession.");
			ValidateStartState();

			_plan = CopyPlan(plan);
			_planSteps = steps;
			_plan.steps = steps.Select(CopyStep).ToArray();
			_planIndex = 0;
			_planCompleted = steps.Count == 0;
			Source = plan.source;
			_isMainPractice = plan.source == SessionPlanner.TodaySource;
			_isManualPractice = plan.source == SessionPlanner.ManualPracticeSource;
			_isVocabularyPractice = plan.source == SessionPlanner.VocabularySource;
			_forceTypedRecall = false;
			IsColdRecall = false;
			_manualExercises = Array.Empty<Exercise>();
			Unit = string.IsNullOrEmpty(plan.resumeUnitId)
				? steps.Count > 0 ? _curriculum.UnitFor(steps[0].exerciseId) : null
				: _curriculum.UnitById(plan.resumeUnitId);
			Current = null;
			CurrentExerciseUnit = null;
			_currentIsReview = false;
			ResetRepairState();
			_sessionOutcomes.Clear();
			_pendingOutcome = null;
			ResetAnswer();
			if (steps.Count == 0)
			{
				State = LessonSessionState.Empty;
				return;
			}

			SetPlanExercise(utcNow, false);
		}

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

		private List<SessionStep> ValidatePlan(SessionPlan plan)
		{
			if (plan == null)
				throw new ArgumentNullException(nameof(plan));
			bool hasSkillStep = plan.steps?.Any(step => step != null && step.isSkillStep) == true;
			if (plan.contentVersion != SessionPlanner.ContentVersion && plan.contentVersion != SessionPlanner.SkillContentVersion)
				throw new ArgumentException("Session plan content version is not supported.", nameof(plan));
			if (hasSkillStep != (plan.contentVersion == SessionPlanner.SkillContentVersion))
				throw new ArgumentException("Session plan content version does not match its skill steps.", nameof(plan));
			if (plan.source != SessionPlanner.TodaySource && plan.source != SessionPlanner.ReviewOnlySource &&
				plan.source != SessionPlanner.ManualPracticeSource && plan.source != SessionPlanner.VocabularySource)
				throw new ArgumentException("Session plan source is not supported.", nameof(plan));
			if (plan.budget != 5 && plan.budget != 10 && plan.budget != 15)
				throw new ArgumentException("Session plan budget is invalid.", nameof(plan));
			if (plan.maxRepairs < 0)
				throw new ArgumentException("Session plan repair limit is invalid.", nameof(plan));
			if (plan.steps == null)
				throw new ArgumentException("Session plan steps are required.", nameof(plan));
			bool hasPersonalStep = plan.steps.Any(step => step?.source == SessionPlanner.PersonalVocabularySource);
			if (hasPersonalStep != !string.IsNullOrEmpty(plan.personalVocabularyVersion) ||
				(hasPersonalStep && plan.personalVocabularyVersion != _curriculum.PersonalVocabularyVersion))
				throw new ArgumentException("Session plan personal vocabulary version is unavailable or changed.", nameof(plan));
			plan.mission?.Validate();
			if (plan.mission != null && plan.EstimatedSeconds > plan.budget * 60)
				throw new ArgumentException("Session plan exceeds its estimated time budget.", nameof(plan));
			if (!string.IsNullOrEmpty(plan.resumeUnitId) && !_curriculum.units.Any(x => x.id == plan.resumeUnitId))
				throw new ArgumentException("Session plan resume unit is not in the curriculum.", nameof(plan));

			var exerciseIds = new HashSet<string>(StringComparer.Ordinal);
			var skillIds = new HashSet<string>(StringComparer.Ordinal);
			var steps = new List<SessionStep>(plan.steps.Length);
			foreach (var step in plan.steps)
			{
				if (step == null || string.IsNullOrWhiteSpace(step.unitId) || string.IsNullOrWhiteSpace(step.exerciseId))
					throw new ArgumentException("Session plan contains an incomplete step.", nameof(plan));
				if ((step.source == SessionPlanner.PersonalVocabularySource) != !string.IsNullOrEmpty(step.personalEntryId) ||
					(!string.IsNullOrEmpty(step.source) && step.source != SessionPlanner.PersonalVocabularySource) ||
					(step.isSkillStep && (!string.IsNullOrEmpty(step.source) || !string.IsNullOrEmpty(step.personalEntryId))))
					throw new ArgumentException("Session plan contains invalid personal vocabulary source metadata.", nameof(plan));

				var unit = _curriculum.UnitById(step.unitId);
				var exercise = unit?.exercises?.SingleOrDefault(x => x.id == step.exerciseId);
				if (unit == null || exercise == null)
					throw new ArgumentException("Session plan step is not in the curriculum.", nameof(plan));
				bool isPersonalUnit = !string.IsNullOrEmpty(unit.personalEntryId);
				if (isPersonalUnit != (step.source == SessionPlanner.PersonalVocabularySource) ||
					(isPersonalUnit && unit.personalEntryId != step.personalEntryId))
					throw new ArgumentException("Session plan personal source does not match its entry.", nameof(plan));
				if (!exerciseIds.Add(step.exerciseId))
					throw new ArgumentException("Session plan contains a duplicate exercise.", nameof(plan));
				if (step.isSkillStep)
				{
					if (!skillIds.Add(step.skillId))
						throw new ArgumentException("Session plan contains more than one step for skill " + step.skillId + ".", nameof(plan));

					var skill = _skillCatalog?.FindSkillForExercise(step.exerciseId);
					var variant = _skillCatalog?.FindVariant(step.exerciseId);
					if (_skillRepository == null || skill == null || variant == null ||
						skill.id != step.skillId ||
						_skillCatalog.FindContextIdForExercise(step.exerciseId) != step.contextId ||
						variant.mode != step.mode || plan.source is not (SessionPlanner.TodaySource or SessionPlanner.ReviewOnlySource))
						throw new ArgumentException("Session plan contains an invalid mapped skill step.", nameof(plan));
				}
				else if (hasSkillStep && _mappedExerciseIds.Contains(step.exerciseId))
					throw new ArgumentException("A mapped exercise cannot also be a legacy step in the same plan.", nameof(plan));

				steps.Add(CopyStep(step));
			}

			return steps;
		}

		public void UseHint()
		{
			if (State == LessonSessionState.Presenting)
				Assisted = true;
		}

		public void ReportListeningPlayback(string exerciseId, AudioPlaybackResult result)
		{
			if (State == LessonSessionState.Presenting && Current != null &&
				string.Equals(Current.id, exerciseId, StringComparison.Ordinal) && Current.HasListeningPrompt &&
				!IsColdRecall && result == AudioPlaybackResult.Started)
				_listeningPlaybackStarted = true;
		}

		public void RevealTranscript()
		{
			if (State != LessonSessionState.Presenting || Current == null)
				return;

			Assisted = true;
			Evaluation = null;
			if (Current.HasListeningPrompt && !IsColdRecall)
				_listeningTranscriptRevealed = true;
		}

		public int RevealNextHint()
		{
			if (State != LessonSessionState.Presenting)
				return 0;

			Assisted = true;
			HintRung = Math.Min(HintRung + 1, HintRungCount);
			return HintRung;
		}

		public void StartVocabulary(string exerciseId, DateTime utcNow)
		{
			ValidateStartState();

			var unit = _curriculum.UnitFor(exerciseId);
			var exercise = unit.exercises.Single(x => x.id == exerciseId);
			if (string.IsNullOrEmpty(exercise.vocabularyTerm))
				throw new ArgumentException("Unknown vocabulary exercise.", nameof(exerciseId));

			ResetRepairState();
			ClearPlan();
			Source = SessionPlanner.VocabularySource;
			_isMainPractice = false;
			_isManualPractice = false;
			_isVocabularyPractice = true;
			_forceTypedRecall = false;
			IsColdRecall = false;
			_manualExercises = Array.Empty<Exercise>();
			CurrentExerciseUnit = unit;
			Current = exercise;
			ResetAnswer();
			State = LessonSessionState.Presenting;
			var evidence = Profile.items.SingleOrDefault(x => x.id == exerciseId);
			_currentIsReview = evidence != null && LearningPolicy.NeedsReview(evidence, utcNow);
			SetReviewContext(evidence);
		}

		public bool Submit(string answer, DateTime utcNow)
		{
			if (State != LessonSessionState.Presenting || Current == null || string.IsNullOrWhiteSpace(answer))
				return false;

			if (RejectUnavailableListening())
				return false;

			bool typedRecall = !UsesChoices && !UsesAssembly && !UsesPairs;
			AnswerEvaluation evaluation;
			if (typedRecall && CurrentEvidenceKind == EvidenceChannel.Listening)
				evaluation = ListeningEvaluator.Evaluate(
					answer,
					Current.answers,
					_listeningPlaybackStarted,
					_listeningTranscriptRevealed
				);
			else if (typedRecall && (Current.IsOpenResponse || CurrentIsPersonalVocabulary))
				evaluation = AnswerEvaluator.EvaluateOpenResponse(answer, Current.answers, CurrentEvidenceKind);
			else if (typedRecall && CurrentEvidenceKind == EvidenceChannel.Writing)
				evaluation = AnswerEvaluator.EvaluateTypedRecall(answer, Current.answers, CurrentEvidenceKind);
			else
				evaluation = AnswerEvaluator.Evaluate(answer, Current.answers, CurrentEvidenceKind);
			if (evaluation.Outcome == AnswerOutcome.Unavailable)
			{
				Evaluation = evaluation;
				return false;
			}

			return evaluation.Outcome == AnswerOutcome.NeedsSelfCheck
				? RecordSelfCheck(evaluation)
				: Record(evaluation, utcNow);
		}

		public bool SubmitPairs(bool withoutMistakes, DateTime utcNow)
		{
			if (State != LessonSessionState.Presenting || Current == null || !UsesPairs)
				return false;
			if (RejectUnavailableListening())
				return false;

			return Record(
				new AnswerEvaluation(
					withoutMistakes ? AnswerOutcome.Correct : AnswerOutcome.Incorrect,
					CurrentEvidenceKind
				),
				utcNow
			);
		}

		public bool Skip()
		{
			if (State != LessonSessionState.Presenting || Current == null)
				return false;

			_currentAttemptId = Guid.NewGuid().ToString("N");
			Correct = false;
			Skipped = true;
			Evaluation = new AnswerEvaluation(AnswerOutcome.Skipped, CurrentEvidenceKind);
			Answered = true;
			LessonFinished = false;
			CanDoConfirmed = false;
			_pendingOutcome = CreatePendingOutcome();
			State = LessonSessionState.Answered;
			return true;
		}

		private bool Record(AnswerEvaluation evaluation, DateTime utcNow)
		{
			if (evaluation == null)
				throw new ArgumentNullException(nameof(evaluation));
			if (evaluation.Outcome is not (AnswerOutcome.Correct or AnswerOutcome.MinorTypo or AnswerOutcome.Incorrect))
				throw new ArgumentException("Only scored answers can be recorded as attempts.", nameof(evaluation));

			_currentAttemptId = Guid.NewGuid().ToString("N");
			Evaluation = evaluation;
			Correct = evaluation.Outcome == AnswerOutcome.Correct;
			bool typedRecall = !UsesChoices && !UsesAssembly && !UsesPairs;
			if (IsCurrentSkillStep)
			{
				_pendingSkillProfile = ApplySkillEvidence(
					ToAttemptOutcome(Evaluation.Outcome),
					Evaluation.EvidenceKind,
					CurrentSkillStep.mode,
					Assisted,
					_currentAttemptId,
					utcNow
				);
				LessonFinished = false;
				CanDoConfirmed = false;
			}
			else
			{
				bool completesAuthoredLesson = !CurrentIsPersonalVocabulary && CompletesLesson();
				LessonFinished = !_isVocabularyPractice &&
					(completesAuthoredLesson || (_isManualPractice && _manualIndex == _manualExercises.Length - 1));
				CanDoConfirmed = !_isVocabularyPractice && !CurrentIsPersonalVocabulary &&
					completesAuthoredLesson && Correct && !Assisted && typedRecall;
				_pending = LearningPolicy.Record(
					Profile,
					CurrentExerciseUnit.id,
					Current,
					Correct,
					Assisted,
					utcNow,
					typedRecall,
					_currentIsReview,
					_isMainPractice && !_currentIsReview && (_plan == null || CurrentExerciseUnit == Unit)
				);
				_pending.Validate(_curriculum);
			}
			if (_isMainPractice)
			{
				_sessionActions++;
				if (!Correct && !IsCurrentSkillStep)
				{
					_sessionFailedExerciseIds.Add(Current.id);
					if (!_currentIsRepair)
						_repairActionByExerciseId.TryAdd(Current.id, _sessionActions);
				}
			}
			Skipped = false;
			Answered = true;
			_pendingOutcome = CreatePendingOutcome();
			State = LessonSessionState.Answered;
			return true;
		}

		private static string ToAttemptOutcome(AnswerOutcome outcome) => outcome switch
		{
			AnswerOutcome.Correct => AttemptOutcome.Correct,
			AnswerOutcome.MinorTypo => AttemptOutcome.MinorTypo,
			AnswerOutcome.Incorrect => AttemptOutcome.Incorrect,
			_ => throw new ArgumentOutOfRangeException(nameof(outcome))
		};

		private bool RejectUnavailableListening()
		{
			if (!ListeningPlaybackUnavailable)
				return false;

			Evaluation = ListeningEvaluator.Evaluate(
				string.Empty,
				Current.answers,
				_listeningPlaybackStarted,
				_listeningTranscriptRevealed
			);
			return true;
		}

		private bool RecordSelfCheck(AnswerEvaluation evaluation)
		{
			_currentAttemptId = Guid.NewGuid().ToString("N");
			Evaluation = evaluation;
			Correct = false;
			Skipped = false;
			bool completesAuthoredLesson = CompletesLesson();
			LessonFinished = !_isVocabularyPractice &&
				!IsCurrentSkillStep &&
				(completesAuthoredLesson || (_isManualPractice && _manualIndex == _manualExercises.Length - 1));
			CanDoConfirmed = false;
			_pending = _plan == null ? Profile.Copy() : null;
			_pendingOutcome = CreatePendingOutcome();
			Answered = true;
			State = LessonSessionState.Answered;
			return true;
		}

		public bool ReportSelfCheck(DateTime utcNow)
		{
			if (!CanSelfReport || _skillRepository == null || utcNow.Kind != DateTimeKind.Utc)
				return false;

			_pendingSkillProfile = ApplySkillEvidence(
				AttemptOutcome.SelfReported,
				EvidenceChannel.SelfReported,
				ExerciseMode.SelfCheck,
				false,
				_currentAttemptId + ".self-reported",
				utcNow
			);
			return true;
		}

		private SkillProfile ApplySkillEvidence(
			string result,
			string channel,
			string mode,
			bool assisted,
			string attemptId,
			DateTime utcNow
		)
		{
			var step = CurrentSkillStep ?? throw new InvalidOperationException("Skill evidence requires a mapped plan step.");
			var next = _skillProfile.Copy();
			var progress = next.skills.SingleOrDefault(item => item.skillId == step.skillId);
			var updated = ReviewPolicy.Apply(
				progress,
				new AttemptEvidence
				{
					attemptId = attemptId,
					sessionId = _plan.id,
					variantId = Current.id,
					skillId = step.skillId,
					contextId = step.contextId,
					mode = mode,
					channel = channel,
					result = result,
					assisted = assisted,
					utc = utcNow.ToString("O"),
					isDueReview = step.isDueReview
				}
			);
			if (progress == null)
				next.skills.Add(updated);
			else
				next.skills[next.skills.IndexOf(progress)] = updated;
			next.Validate();
			return next;
		}

		private bool HasSelfReportedForCurrentAnswer()
		{
			if (string.IsNullOrEmpty(_currentAttemptId) || CurrentSkillStep == null)
				return false;

			return _skillProfile.skills
				.Where(progress => progress.skillId == CurrentSkillStep.skillId)
				.SelectMany(progress => progress.history)
				.Any(evidence => evidence.attemptId == _currentAttemptId + ".self-reported");
		}

		private SessionStepOutcome CreatePendingOutcome()
		{
			if (_plan == null)
				return null;

			string canDo = CanDoConfirmed && CurrentExerciseUnit.canDo != null && Current.lesson > 0 &&
				Current.lesson <= CurrentExerciseUnit.canDo.Length
				? CurrentExerciseUnit.canDo[Current.lesson - 1]
				: null;
			return new SessionStepOutcome
			{
				stepIndex = _planIndex,
				exerciseId = Current.id,
				attemptId = _currentAttemptId,
				correct = Correct,
				assisted = Assisted,
				skipped = Skipped,
				answerOutcome = Evaluation?.Outcome.ToString(),
				isRepair = _currentIsRepair,
				isMainPractice = _isMainPractice,
				lessonFinished = LessonFinished,
				canDoConfirmed = CanDoConfirmed,
				canDo = canDo
			};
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

		public void Next(DateTime utcNow)
		{
			if (HasPendingSave || _saving)
				throw new InvalidOperationException("Save the pending answer first.");
			if (State != LessonSessionState.Answered && State != LessonSessionState.Completed)
				throw new InvalidOperationException("An answered or completed session is required to advance.");
			if (State == LessonSessionState.Answered && LessonFinished)
				throw new InvalidOperationException("Complete the lesson before advancing.");
			if (_plan != null)
			{
				AdvancePlan(utcNow);
				return;
			}
			if (_isVocabularyPractice)
				throw new InvalidOperationException("Return to the vocabulary list before starting another exercise.");
			if (_isManualPractice)
			{
				if (Current == null)
					throw new InvalidOperationException("Manual practice is already complete.");
				if (State == LessonSessionState.Completed)
				{
					FinishManualPractice();
					return;
				}

				_manualIndex++;
				if (_manualIndex >= _manualExercises.Length)
				{
					FinishManualPractice();
					return;
				}

				ResetAnswer();
				SetManualExercise(utcNow);
				return;
			}

			MoveNext(utcNow);
		}

		public void CompleteLesson()
		{
			if (State != LessonSessionState.Answered || HasPendingSave || !LessonFinished)
				throw new InvalidOperationException("A saved lesson-ending answer is required to complete the lesson.");

			State = LessonSessionState.Completed;
		}

		public bool TryExit()
		{
			if (_saving || HasPendingSave || State == LessonSessionState.Persisting || State == LessonSessionState.SaveError ||
				State == LessonSessionState.Next)
				return false;

			Current = null;
			CurrentExerciseUnit = null;
			AlternateContext = null;
			Source = null;
			ClearPlan();
			_isMainPractice = false;
			_isVocabularyPractice = false;
			_currentIsReview = false;
			_isManualPractice = false;
			_forceTypedRecall = false;
			IsColdRecall = false;
			_manualExercises = Array.Empty<Exercise>();
			_manualIndex = 0;
			ResetAnswer();
			ResetRepairState();
			State = LessonSessionState.Ready;
			return true;
		}

		public void ConfirmExternalCheckpointCleared()
		{
			if (_saving || HasPendingSave || State == LessonSessionState.Persisting || State == LessonSessionState.SaveError)
				throw new InvalidOperationException("A pending exercise checkpoint cannot be cleared externally.");

			_skillProfile.sessionCheckpoint = null;
			_lastCheckpoint = null;
			_checkpointUnavailable = false;
			_checkpointInSkillProfile = false;
		}

		private void SetManualExercise(DateTime utcNow)
		{
			Current = _manualExercises[_manualIndex];
			CurrentExerciseUnit = Unit;
			var evidence = Profile.items.SingleOrDefault(x => x.id == Current.id);
			_currentIsReview = evidence != null && LearningPolicy.NeedsReview(evidence, utcNow);
			SetReviewContext(evidence);
			State = LessonSessionState.Presenting;
		}

		private void SetPlanExercise(DateTime utcNow, bool isRepair)
		{
			var step = _planSteps[_planIndex];
			CurrentExerciseUnit = _curriculum.UnitById(step.unitId);
			Current = CurrentExerciseUnit.exercises.Single(x => x.id == step.exerciseId);
			var evidence = Profile.items.SingleOrDefault(x => x.id == Current.id);
			_currentIsRepair = isRepair || step.isRepair;
			_currentIsReview = _currentIsRepair || (step.isSkillStep
				? step.isDueReview
				: evidence != null && LearningPolicy.NeedsReview(evidence, utcNow));
			SetReviewContext(step.isSkillStep ? null : evidence);
			State = LessonSessionState.Presenting;
		}

		private void AdvancePlan(DateTime utcNow)
		{
			if (_planCompleted)
				throw new InvalidOperationException("The session plan is already complete.");

			var repair = FindReadyRepair(Profile);
			int nextIndex = _planIndex + 1;
			if (repair != null)
			{
				_repairActionByExerciseId.Remove(repair.id);
				_sessionRepairs++;
				var repairUnit = _curriculum.UnitFor(repair.id);
				_planSteps.Insert(nextIndex, new SessionStep
				{
					unitId = repairUnit.id,
					exerciseId = repair.id,
					source = string.IsNullOrEmpty(repairUnit.personalEntryId)
						? string.Empty
						: SessionPlanner.PersonalVocabularySource,
					personalEntryId = repairUnit.personalEntryId ?? string.Empty,
					isRepair = true
				});
				_plan.steps = _planSteps.Select(CopyStep).ToArray();
			}

			if (nextIndex >= _planSteps.Count)
			{
				_planCompleted = true;
				Current = null;
				CurrentExerciseUnit = null;
				AlternateContext = null;
				ResetAnswer();
				State = LessonSessionState.Completed;
				return;
			}

			_planIndex = nextIndex;
			ResetAnswer();
			SetPlanExercise(utcNow, repair != null);
		}

		private void ClearPlan()
		{
			_plan = null;
			_planSteps = null;
			_planIndex = 0;
			_planCompleted = false;
			_sessionOutcomes.Clear();
			_pendingOutcome = null;
		}

		private void FinishManualPractice()
		{
			Current = null;
			CurrentExerciseUnit = null;
			AlternateContext = null;
			ResetAnswer();
			State = LessonSessionState.Completed;
		}

		private void MoveNext(DateTime utcNow)
		{
			State = LessonSessionState.Next;
			if (Unit == null || Unit.exercises == null || Unit.exercises.Length == 0)
			{
				ResetAnswer();
				Current = null;
				CurrentExerciseUnit = null;
				AlternateContext = null;
				State = LessonSessionState.Empty;
				return;
			}

			if (_isMainPractice && Answered && !_currentIsReview && CurrentExerciseUnit == Unit &&
				Unit.exercises.All(e => Profile.items.Any(p => p.id == e.id && p.recalls > 0)))
			{
				int index = Array.IndexOf(_curriculum.units, Unit);
				if (index + 1 < _curriculum.units.Length &&
					(_curriculum.units[index + 1].level != "C1" || Unit.level == "C1"))
					Unit = _curriculum.units[index + 1];
			}
			string previousId = Current?.id;
			ResetAnswer();
			bool canReview = Profile.recentReviews.Count(x => x) < LearningPolicy.ReviewsPerWindow;
			var repair = canReview ? TakeReadyRepair() : null;
			_currentIsRepair = repair != null;
			if (repair != null)
			{
				_currentIsReview = true;
				Current = repair;
				CurrentExerciseUnit = _curriculum.UnitFor(repair.id);
			}
			else
			{
				var reviewProfile = Profile;
				if (_sessionFailedExerciseIds.Count > 0)
				{
					reviewProfile = Profile.Copy();
					reviewProfile.items.RemoveAll(x => _sessionFailedExerciseIds.Contains(x.id));
				}
				var review = canReview ? LearningPolicy.SelectReview(_curriculum, reviewProfile, utcNow) : null;
				_currentIsReview = review != null;
				if (_currentIsReview)
				{
					Current = review;
					CurrentExerciseUnit = _curriculum.UnitFor(review.id);
				}
				else
				{
					var eligible = Unit.exercises
						.Where(x => !_sessionFailedExerciseIds.Contains(x.id))
						.Where(x =>
						{
							var progress = Profile.items.SingleOrDefault(p => p.id == x.id);
							return progress == null ||
								!progress.failed ||
								Profile.attempts - progress.lastAttempt >= LearningPolicy.MistakeSpacing;
						})
						.ToArray();
					if (eligible.Length == 0)
					{
						eligible = Unit.exercises.Where(x => x.id != previousId).ToArray();
						if (eligible.Length == 0)
							eligible = Unit.exercises;
					}
					Current = eligible.OrderBy(x => x.id == previousId)
						.ThenBy(x => Profile.items.Any(p => p.id == x.id && p.successes > 0))
						.ThenBy(x => Profile.items.SingleOrDefault(p => p.id == x.id)?.lastAttempt ?? 0).First();
					CurrentExerciseUnit = Unit;
				}
			}
			SetReviewContext(Profile.items.SingleOrDefault(p => p.id == Current.id));
			State = LessonSessionState.Presenting;
		}

		private void ResetAnswer()
		{
			_currentAttemptId = null;
			_listeningPlaybackStarted = false;
			_listeningTranscriptRevealed = false;
			Assisted = false;
			Answered = false;
			Skipped = false;
			Correct = false;
			Evaluation = null;
			LessonFinished = false;
			CanDoConfirmed = false;
			HintRung = 0;
		}

		private Exercise TakeReadyRepair()
		{
			var repair = FindReadyRepair(Profile);
			if (repair == null)
				return null;

			_repairActionByExerciseId.Remove(repair.id);
			_sessionRepairs++;
			return repair;
		}

		private Exercise FindReadyRepair(Profile profile)
		{
			if (_isMainPractice && profile.recentReviews.Count(x => x) >= LearningPolicy.ReviewsPerWindow)
				return null;
			int maxRepairs = _plan == null ? MaxSessionRepairs : _plan.maxRepairs;
			if (_sessionRepairs >= maxRepairs)
				return null;

			var repair = _repairActionByExerciseId
				.Where(x => !_mappedExerciseIds.Contains(x.Key))
				.Where(x => _sessionActions - x.Value >= LearningPolicy.MistakeSpacing)
				.OrderBy(x => x.Value)
				.ThenBy(x => x.Key, StringComparer.Ordinal)
				.FirstOrDefault();
			if (repair.Key == null)
				return null;

			return _curriculum.Exercises.Single(x => x.id == repair.Key);
		}

		private static SessionStep CopyStep(SessionStep step) => new()
		{
			unitId = step.unitId,
			exerciseId = step.exerciseId,
			source = step.source,
			personalEntryId = step.personalEntryId,
			estimatedSeconds = step.estimatedSeconds,
			isRepair = step.isRepair,
			isSkillStep = step.isSkillStep,
			skillId = step.skillId,
			contextId = step.contextId,
			mode = step.mode,
			lessonStage = step.lessonStage,
			reviewStage = step.reviewStage,
			isDueReview = step.isDueReview,
			needsIndependentRecall = step.needsIndependentRecall
		};

		private static SessionPlan CopyPlan(SessionPlan plan) => new()
		{
			id = plan.id,
			source = plan.source,
			resumeUnitId = plan.resumeUnitId,
			budget = plan.budget,
			seed = plan.seed,
			steps = plan.steps?.Select(CopyStep).ToArray(),
			mission = plan.mission?.Copy(),
			personalVocabularyVersion = plan.personalVocabularyVersion,
			maxRepairs = plan.maxRepairs,
			plannedUtc = plan.plannedUtc,
			contentVersion = plan.contentVersion
		};

		private void ResetRepairState()
		{
			_sessionFailedExerciseIds.Clear();
			_repairActionByExerciseId.Clear();
			_sessionActions = 0;
			_sessionRepairs = 0;
			_currentIsRepair = false;
		}

		private bool CompletesLesson() =>
			IsFirstAttempt &&
			Current.lesson > 0 &&
			CurrentExerciseUnit.exercises
				.Where(x => x.lesson == Current.lesson && x.id != Current.id)
				.All(x => Profile.items.Any(p => p.id == x.id));

		private void SetReviewContext(ExerciseProgress evidence)
		{
			AlternateContext = _currentIsReview &&
				evidence != null &&
				(evidence.failed
					? !string.IsNullOrEmpty(Current.vocabularyTerm)
					: evidence.stage % 2 == 1)
					? Current.AlternateReview
					: null;
		}
	}

	public sealed class SessionBudget
	{
		public static readonly int[] Options = { 5, 10, 15 };
		private readonly IClock _clock;
		private readonly List<string> _canDo = new();
		private double? _startedMonotonicSeconds;
		private double _activeSeconds;
		private bool _paused;
		public int Minutes { get; private set; }
		public int Lessons { get; private set; }
		public IReadOnlyList<string> CanDo => _canDo;
		public double ActiveSeconds => _activeSeconds + (_startedMonotonicSeconds == null
			? 0d
			: Math.Max(0d, _clock.MonotonicSeconds - _startedMonotonicSeconds.Value));
		public bool IsSet => Minutes > 0;

		public SessionBudget(IClock clock)
		{
			_clock = clock ?? throw new ArgumentNullException(nameof(clock));
		}

		public void Choose(int minutes)
		{
			if (minutes != 0 && Array.IndexOf(Options, minutes) < 0)
				throw new ArgumentOutOfRangeException(nameof(minutes));

			Minutes = minutes;
			ResetElapsedTime();
			Lessons = 0;
			_canDo.Clear();
		}

		public void Restore(int minutes, double activeSeconds, IEnumerable<SessionStepOutcome> outcomes)
		{
			if (double.IsNaN(activeSeconds) || double.IsInfinity(activeSeconds) || activeSeconds < 0d)
				throw new ArgumentOutOfRangeException(nameof(activeSeconds));

			Choose(minutes);
			_activeSeconds = activeSeconds;
			foreach (var outcome in outcomes ?? Enumerable.Empty<SessionStepOutcome>())
			{
				if (outcome.lessonFinished)
					Lessons++;
				if (outcome.canDoConfirmed && !string.IsNullOrWhiteSpace(outcome.canDo) && !_canDo.Contains(outcome.canDo))
					_canDo.Add(outcome.canDo);
			}
		}

		public void Begin()
		{
			if (IsSet && !_paused && _startedMonotonicSeconds == null)
				_startedMonotonicSeconds = _clock.MonotonicSeconds;
		}

		public void Pause()
		{
			if (_startedMonotonicSeconds == null)
				return;

			_activeSeconds += Math.Max(0d, _clock.MonotonicSeconds - _startedMonotonicSeconds.Value);
			_startedMonotonicSeconds = null;
			_paused = true;
		}

		public void Resume()
		{
			if (!_paused)
				return;

			_startedMonotonicSeconds = _clock.MonotonicSeconds;
			_paused = false;
		}

		public bool Reached => IsSet &&
			_activeSeconds + (_startedMonotonicSeconds == null
				? 0d
				: Math.Max(0d, _clock.MonotonicSeconds - _startedMonotonicSeconds.Value)) >= Minutes * 60d;

		public void LessonDone(string canDo)
		{
			Lessons++;
			if (!string.IsNullOrWhiteSpace(canDo) && !_canDo.Contains(canDo))
				_canDo.Add(canDo);
		}

		public void Restart()
		{
			ResetElapsedTime();
			Lessons = 0;
			_canDo.Clear();
		}

		private void ResetElapsedTime()
		{
			_startedMonotonicSeconds = null;
			_activeSeconds = 0d;
			_paused = false;
		}
	}
}
