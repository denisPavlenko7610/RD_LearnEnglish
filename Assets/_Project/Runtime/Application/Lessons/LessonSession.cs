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
		private readonly LessonCheckpointStore _checkpoints;
		private readonly SkillCatalogIndex _skillCatalog;
		private readonly HashSet<string> _mappedExerciseIds;
		private readonly HashSet<string> _sessionFailedExerciseIds = new(StringComparer.Ordinal);
		private readonly Dictionary<string, int> _repairActionByExerciseId = new(StringComparer.Ordinal);
		private Profile _pending;
		private SkillProfile _skillProfile;
		private SkillProfile _pendingSkillProfile;
		private SessionStepOutcome _pendingOutcome;
		private readonly List<SessionStepOutcome> _sessionOutcomes = new();
		private string _currentAttemptId;
		private bool _currentIsReview;
		private bool _currentIsRepair;
		private bool _isMainPractice;
		private bool _isManualPractice;
		private bool _isVocabularyPractice;
		private bool _forceTypedRecall;
		private bool _blocksSeen;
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
		public SessionCheckpoint LastCheckpoint => _checkpoints.LastCheckpoint;
		public bool CheckpointInSkillProfile => _checkpoints.CheckpointInSkillProfile;
		public bool CheckpointUnavailable => _checkpoints.CheckpointUnavailable;
		public bool IsPlanSession => _plan != null;
		public bool HasPersonalVocabularySteps =>
			_planSteps?.Any(step => step.source == SessionPlanner.PersonalVocabularySource) == true;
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
		private SkillProgress CurrentSkillProgress =>
			_skillProfile.skills.SingleOrDefault(progress => progress.skillId == CurrentSkillStep.skillId);
		private bool IsFirstAttempt => Current != null && (IsCurrentSkillStep
			? !_skillProfile.skills.Any(progress => progress.skillId == CurrentSkillStep.skillId)
			: Profile.items.All(x => x.id != Current.id));
		private bool NeedsScaffolding
		{
			get
			{
				if (Current == null)
					return true;

				return IsCurrentSkillStep
					? CardFormatPolicy.NeedsScaffolding(CurrentSkillProgress)
					: CardFormatPolicy.NeedsScaffolding(Profile.items.SingleOrDefault(x => x.id == Current.id));
			}
		}
		public bool UsesOrder => !_forceTypedRecall &&
			Current != null &&
			CardFormatPolicy.UsesOrder(Current, CurrentSkillStep?.mode, NeedsScaffolding);
		public ConversationOrder Order => UsesOrder ? ConversationOrder.For(Current) : null;
		public bool UsesGaps => !_forceTypedRecall &&
			Current != null &&
			CardFormatPolicy.UsesGaps(Current, CurrentSkillStep?.mode, NeedsScaffolding);
		public GappedText Gaps => UsesGaps ? GappedText.For(Current) : null;
		public bool UsesChoices => !_forceTypedRecall &&
			Current != null &&
			!UsesOrder &&
			!UsesGaps &&
			CardFormatPolicy.UsesChoices(Current, CurrentSkillStep?.mode, NeedsScaffolding);
		public bool UsesAssembly => !_forceTypedRecall &&
			Current != null &&
			CardFormatPolicy.UsesAssembly(Current, CurrentSkillStep?.mode, NeedsScaffolding);
		public bool UsesPairs => !_forceTypedRecall &&
			Current != null &&
			CardFormatPolicy.UsesPairs(Current, CurrentSkillStep?.mode, NeedsScaffolding);
		public bool UsesMistake => !_forceTypedRecall &&
			Current != null &&
			CardFormatPolicy.UsesMistake(Current, CurrentSkillStep?.mode, NeedsScaffolding);
		public SentenceMistake Mistake => UsesMistake ? SentenceMistake.For(Current) : null;
		public AnswerBlocks Blocks { get; private set; }
		public bool UsesBlocks { get; private set; }
		public bool UsesTiles => UsesAssembly || UsesBlocks;
		public bool CanSwitchInput => Blocks != null && State == LessonSessionState.Presenting;
		public bool PrefersTyping { get; set; }
		private bool TypesAnswer => !UsesChoices &&
			!UsesTiles &&
			!UsesPairs &&
			!UsesMistake &&
			!UsesOrder &&
			!UsesGaps;
		private string CurrentEvidenceKind
		{
			get
			{
				if (Current != null && Current.HasTranscript && !IsColdRecall && !UsesGaps)
					return EvidenceChannel.Reading;

				return UsesChoices || UsesPairs || UsesMistake || UsesOrder || UsesGaps
					? EvidenceChannel.Choice
					: UsesTiles || _blocksSeen
						? EvidenceChannel.Assembly
						: EvidenceChannel.Writing;
			}
		}

		public int PendingCount(DateTime utcNow)
		{
			var availableExerciseIds = new HashSet<string>(
				_curriculum.Exercises.Select(exercise => exercise.id),
				StringComparer.Ordinal
			);
			return Profile.items.Count(item => availableExerciseIds.Contains(item.id) &&
					!_mappedExerciseIds.Contains(item.id) &&
					LearningPolicy.NeedsReview(item, utcNow)
				) +
				(_skillProfile?.skills?.Count(progress => ReviewPolicy.NeedsReview(progress, utcNow)) ?? 0);
		}

		public bool IsMappedExercise(string exerciseId) =>
			!string.IsNullOrEmpty(exerciseId) && _mappedExerciseIds.Contains(exerciseId);

		public bool UpdatePersonalVocabularyEntries(PersonalEntry[] entries)
		{
			_curriculum.SetPersonalVocabularyEntries(entries);
			var checkpoint = _checkpoints.LastCheckpoint;
			if (checkpoint == null)
				return false;

			var remaining = checkpoint.WithoutChangedPersonalEntries(_curriculum);
			if (remaining?.plan.steps.Length == checkpoint.plan.steps.Length)
				return false;

			if (_checkpoints.CheckpointInSkillProfile)
				_skillProfile.sessionCheckpoint = remaining?.Copy();
			if (remaining == null)
				_checkpoints.ForgetCleared();
			else
				_checkpoints.Remember(remaining);
			return true;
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
			_skillCatalog = skillCatalog;
			_mappedExerciseIds = new HashSet<string>(skillCatalog?.LegacyMappedExerciseIds ?? Array.Empty<string>(),
				StringComparer.Ordinal);
			Profile = profile.Copy();
			_skillProfile = skillProfile?.Copy() ?? new SkillProfile();
			_skillProfile.Validate();
			checkpoint?.Validate(curriculum);
			if (checkpoint?.plan?.steps?.Any(step => step != null && step.isSkillStep) == true &&
				(skillRepository == null || _skillCatalog == null))
				throw new ArgumentException("Skill session checkpoint requires its profile repository and catalog.", nameof(checkpoint));
			_checkpoints = new LessonCheckpointStore(
				repository,
				skillRepository,
				checkpoint,
				checkpointUnavailable,
				skillCheckpointUnavailable,
				checkpointInSkillProfile,
				checkpointConflict
			);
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
			PrepareCurrent(evidence);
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
			if (_checkpoints.CheckpointUnavailable)
				throw new InvalidOperationException("Discard the unavailable checkpoint before starting a session.");
			if (HasPendingSave || _checkpoints.Saving)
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
			_plan.steps = steps.Select(step => step.Copy()).ToArray();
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
			if (plan.steps.Any(step => step != null && !_curriculum.HasCurrentPersonalEntry(step)))
				throw new ArgumentException("Session plan personal vocabulary entry is unavailable or changed.", nameof(plan));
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
					if (!_checkpoints.HasSkillRepository || skill == null || variant == null ||
						skill.id != step.skillId ||
						_skillCatalog.FindContextIdForExercise(step.exerciseId) != step.contextId ||
						variant.mode != step.mode || plan.source is not (SessionPlanner.TodaySource or SessionPlanner.ReviewOnlySource))
						throw new ArgumentException("Session plan contains an invalid mapped skill step.", nameof(plan));
				}
				else if (hasSkillStep && _mappedExerciseIds.Contains(step.exerciseId))
					throw new ArgumentException("A mapped exercise cannot also be a legacy step in the same plan.", nameof(plan));

				steps.Add(step.Copy());
			}

			return steps;
		}

		public void UseHint()
		{
			if (State == LessonSessionState.Presenting)
				Assisted = true;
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
			PrepareCurrent(evidence);
		}

		public bool Submit(string answer, DateTime utcNow)
		{
			if (State != LessonSessionState.Presenting ||
				Current == null ||
				string.IsNullOrWhiteSpace(answer) ||
				UsesMistake ||
				UsesOrder ||
				UsesGaps)
				return false;

			bool writesAnswer = CurrentEvidenceKind != EvidenceChannel.Reading && (TypesAnswer || UsesBlocks);
			AnswerEvaluation evaluation;
			if (writesAnswer &&
				(Current.openResponse ||
					(TypesAnswer && (Current.IsOpenResponse || CurrentIsPersonalVocabulary))))
				evaluation = AnswerEvaluator.EvaluateOpenResponse(answer, Current.answers, CurrentEvidenceKind);
			else if (writesAnswer && TypesAnswer)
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
			return Record(
				new AnswerEvaluation(
					withoutMistakes ? AnswerOutcome.Correct : AnswerOutcome.Incorrect,
					CurrentEvidenceKind
				),
				utcNow
			);
		}

		public bool SubmitMistake(int wordIndex, string fix, DateTime utcNow)
		{
			if (State != LessonSessionState.Presenting || Current == null || !UsesMistake ||
				string.IsNullOrWhiteSpace(fix))
				return false;

			var mistake = Mistake;
			if (wordIndex < 0 || wordIndex >= mistake.Words.Length)
				return false;

			return Record(
				new AnswerEvaluation(
					mistake.IsFixedBy(wordIndex, fix) ? AnswerOutcome.Correct : AnswerOutcome.Incorrect,
					CurrentEvidenceKind
				),
				utcNow
			);
		}

		public bool SubmitOrder(IReadOnlyList<int> order, DateTime utcNow)
		{
			if (State != LessonSessionState.Presenting || Current == null || !UsesOrder || !Order.IsComplete(order))
				return false;

			return Record(
				new AnswerEvaluation(
					Order.IsCorrect(order) ? AnswerOutcome.Correct : AnswerOutcome.Incorrect,
					CurrentEvidenceKind
				),
				utcNow
			);
		}

		public bool SubmitGaps(IReadOnlyList<string> words, DateTime utcNow)
		{
			if (State != LessonSessionState.Presenting || Current == null || !UsesGaps || !Gaps.IsComplete(words))
				return false;

			return Record(
				new AnswerEvaluation(
					Gaps.IsCorrect(words) ? AnswerOutcome.Correct : AnswerOutcome.Incorrect,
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
			bool typedRecall = TypesAnswer && CurrentEvidenceKind == EvidenceChannel.Writing;
			if (IsCurrentSkillStep)
			{
				_pendingSkillProfile = ApplySkillEvidence(
					ToAttemptOutcome(Evaluation.Outcome),
					Evaluation.EvidenceKind,
					Evaluation.EvidenceKind == EvidenceChannel.Assembly ? ExerciseMode.Assembly : CurrentSkillStep.mode,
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
				string lessonKey = !_isVocabularyPractice && !CurrentIsPersonalVocabulary && Correct && !Assisted &&
					typedRecall ? ConfirmableLessonKey() : null;
				CanDoConfirmed = lessonKey != null;
				_pending = LearningPolicy.Record(
					Profile,
					CurrentExerciseUnit.id,
					Current,
					Correct,
					Assisted,
					utcNow,
					typedRecall,
					_currentIsReview,
					_isMainPractice && !_currentIsReview && (_plan == null || CurrentExerciseUnit == Unit),
					evaluation.Outcome == AnswerOutcome.MinorTypo
				);
				if (lessonKey != null)
					_pending.confirmedLessons.Add(lessonKey);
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
			if (!CanSelfReport || !_checkpoints.HasSkillRepository || utcNow.Kind != DateTimeKind.Utc)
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

		public void Next(DateTime utcNow)
		{
			if (HasPendingSave || _checkpoints.Saving)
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
			if (_checkpoints.Saving || HasPendingSave || State == LessonSessionState.Persisting || State == LessonSessionState.SaveError ||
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
			if (_checkpoints.Saving || HasPendingSave || State == LessonSessionState.Persisting || State == LessonSessionState.SaveError)
				throw new InvalidOperationException("A pending exercise checkpoint cannot be cleared externally.");

			_skillProfile.sessionCheckpoint = null;
			_checkpoints.ForgetCleared();
		}

		private void SetManualExercise(DateTime utcNow)
		{
			Current = _manualExercises[_manualIndex];
			CurrentExerciseUnit = Unit;
			var evidence = Profile.items.SingleOrDefault(x => x.id == Current.id);
			_currentIsReview = evidence != null && LearningPolicy.NeedsReview(evidence, utcNow);
			PrepareCurrent(evidence);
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
			PrepareCurrent(step.isSkillStep ? null : evidence);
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
				_planSteps.Insert(nextIndex, CreateRepairStep(repair));
				_plan.steps = _planSteps.Select(step => step.Copy()).ToArray();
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
			PrepareCurrent(Profile.items.SingleOrDefault(p => p.id == Current.id));
			State = LessonSessionState.Presenting;
		}

		private void PrepareCurrent(ExerciseProgress evidence)
		{
			SetReviewContext(evidence);
			Blocks = _forceTypedRecall || !TypesAnswer
				? null
				: AnswerBlocks.For(_curriculum, CurrentExerciseUnit, Current);
			UsesBlocks = Blocks != null && !PrefersTyping && !StartsWithTyping();
			_blocksSeen = UsesBlocks;
		}

		private bool StartsWithTyping() => IsCurrentSkillStep
			? CardFormatPolicy.StartsWithTyping(CurrentSkillProgress)
			: CardFormatPolicy.StartsWithTyping(CurrentExerciseUnit, Current, Profile);

		public bool SwitchInput()
		{
			if (!CanSwitchInput)
				return false;

			UsesBlocks = !UsesBlocks;
			_blocksSeen |= UsesBlocks;
			PrefersTyping = !UsesBlocks;
			return true;
		}

		private void ResetAnswer()
		{
			Blocks = null;
			UsesBlocks = false;
			_blocksSeen = false;
			_currentAttemptId = null;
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
			_checkpoints.Remember(checkpoint);
			_planSteps = _plan.steps.Select(step => step.Copy()).ToList();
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

		public async Awaitable SetCoursePositionAsync(Unit unit, string startLevel = null)
		{
			if (State != LessonSessionState.Ready ||
				CheckpointUnavailable ||
				LastCheckpoint != null ||
				_checkpoints.Saving)
				throw new InvalidOperationException("The course position cannot change during a session.");

			var snapshot = Profile.Copy();
			snapshot.courseUnit = unit.id;
			if (startLevel != null)
				snapshot.courseStartLevel = startLevel;
			await _checkpoints.SaveProfileAsync(snapshot, null);
			Profile = snapshot;
		}

		public async Awaitable PersistAsync(double activeSeconds = 0d)
		{
			if (_checkpoints.Saving)
				throw new InvalidOperationException("A save is already running.");
			if ((_pending == null && _pendingSkillProfile == null && _pendingOutcome == null) ||
				(State != LessonSessionState.Answered && State != LessonSessionState.SaveError))
				throw new InvalidOperationException("There is no answered result to save.");

			State = LessonSessionState.Persisting;
			try
			{
				var checkpoint = _pendingOutcome == null || _plan == null
					? _checkpoints.LastCheckpoint
					: CreateCheckpoint(Profile, activeSeconds);
				if (IsCurrentSkillStep && _checkpoints.HasSkillRepository)
				{
					var skillSnapshot = _pendingSkillProfile?.Copy() ?? _skillProfile.Copy();
					await _checkpoints.SaveSkillProfileAsync(skillSnapshot, checkpoint);
					_skillProfile = skillSnapshot;
				}
				else
				{
					var profileSnapshot = _pending?.Copy() ?? Profile.Copy();
					await _checkpoints.SaveProfileAsync(profileSnapshot, checkpoint);
					Profile = profileSnapshot;
				}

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
		}

		public async Awaitable ClearCheckpointAsync()
		{
			if (_checkpoints.Saving || HasPendingSave || State != LessonSessionState.Completed || !_planCompleted)
				throw new InvalidOperationException("Only a saved completed plan checkpoint can be cleared.");

			_skillProfile = await _checkpoints.ClearAsync(Profile, _skillProfile);
		}

		public async Awaitable DiscardUnavailableCheckpointAsync()
		{
			if (!_checkpoints.CheckpointUnavailable || _checkpoints.Saving || HasPendingSave ||
				State != LessonSessionState.Ready)
				throw new InvalidOperationException("Only an unavailable checkpoint can be discarded from the ready state.");

			_skillProfile = await _checkpoints.DiscardUnavailableAsync(Profile, _skillProfile);
		}

		private SessionCheckpoint CreateCheckpoint(Profile profile, double activeSeconds)
		{
			if (_pendingOutcome == null)
				throw new InvalidOperationException("A plan answer outcome is required for its checkpoint.");

			var steps = _planSteps.Select(step => step.Copy()).ToList();
			int cursor = _planIndex + 1;
			var repair = FindReadyRepair(profile);
			if (repair != null)
				steps.Insert(cursor, CreateRepairStep(repair));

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

		private SessionStep CreateRepairStep(Exercise repair)
		{
			var unit = _curriculum.UnitFor(repair.id);
			string personalEntryId = unit.personalEntryId ?? string.Empty;
			return new SessionStep
			{
				unitId = unit.id,
				exerciseId = repair.id,
				source = personalEntryId.Length == 0 ? string.Empty : SessionPlanner.PersonalVocabularySource,
				personalEntryId = personalEntryId,
				personalEntryVersion = _curriculum.PersonalEntryVersion(personalEntryId),
				isRepair = true
			};
		}

		private static SessionPlan CopyPlan(SessionPlan plan) => new()
		{
			id = plan.id,
			source = plan.source,
			focus = plan.focus,
			resumeUnitId = plan.resumeUnitId,
			budget = plan.budget,
			seed = plan.seed,
			steps = plan.steps?.Select(step => step.Copy()).ToArray(),
			mission = plan.mission?.Copy(),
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

		private string ConfirmableLessonKey()
		{
			if (Current.lesson <= 0)
				return null;

			string key = CurrentExerciseUnit.id + "/" + Current.lesson;
			bool allAttempted = CurrentExerciseUnit.exercises
				.Where(x => x.lesson == Current.lesson && x.id != Current.id)
				.All(x => Profile.items.Any(p => p.id == x.id));
			return allAttempted && !Profile.confirmedLessons.Contains(key) ? key : null;
		}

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
}
