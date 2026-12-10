using System;
using System.Collections.Generic;
using System.Linq;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class SessionRequest
	{
		public string source;
		public int budget;
		public int seed;
		public string resumeUnitId;
		public string unitId;
		public string exerciseId;
		public int maxRepairs;
		public string[] excludedExerciseIds = Array.Empty<string>();
	}

	[Serializable]
	public sealed class SessionPlan
	{
		public string id;
		public string source;
		public string resumeUnitId;
		public int budget;
		public int seed;
		public SessionStep[] steps = Array.Empty<SessionStep>();
		public int maxRepairs;
		public string plannedUtc;
		public string contentVersion;
		public bool IsEmpty => string.IsNullOrEmpty(id) && string.IsNullOrEmpty(source) &&
			string.IsNullOrEmpty(resumeUnitId) && budget == 0 && seed == 0 && (steps == null || steps.Length == 0) &&
			maxRepairs == 0 && string.IsNullOrEmpty(plannedUtc) && string.IsNullOrEmpty(contentVersion);
	}

	[Serializable]
	public sealed class SessionStep
	{
		public string unitId;
		public string exerciseId;
		public bool isRepair;
		public bool isSkillStep;
		public string skillId;
		public string contextId;
		public string mode;
		public string lessonStage;
		public int reviewStage;
		public bool isDueReview;
		public bool needsIndependentRecall;
	}

	[Serializable]
	public sealed class SessionCheckpoint
	{
		public SessionPlan plan;
		public int cursor;
		public SessionStepOutcome[] outcomes = Array.Empty<SessionStepOutcome>();
		public double activeSeconds;
		public string contentVersion;
		public string attemptId;
		public bool IsEmpty => (plan == null || plan.IsEmpty) && cursor == 0 &&
			(outcomes == null || outcomes.Length == 0) &&
			activeSeconds == 0d &&
			string.IsNullOrEmpty(contentVersion) && string.IsNullOrEmpty(attemptId);

		public void Validate(Curriculum curriculum)
		{
			if (plan == null || plan.steps == null || outcomes == null)
				throw new ArgumentException("Session checkpoint is missing plan steps or outcomes.");
			if (plan.contentVersion != SessionPlanner.ContentVersion &&
				plan.contentVersion != SessionPlanner.SkillContentVersion)
				throw new ArgumentException($"Session checkpoint plan content version '{plan.contentVersion}' is unsupported.");
			if (contentVersion != plan.contentVersion)
				throw new ArgumentException($"Session checkpoint content version '{contentVersion}' does not match its plan.");
			if (string.IsNullOrWhiteSpace(plan.id))
				throw new ArgumentException("Session checkpoint plan ID is missing.");
			if (!string.IsNullOrEmpty(plan.resumeUnitId) && !curriculum.units.Any(x => x.id == plan.resumeUnitId))
				throw new ArgumentException("Session checkpoint resume unit is unsupported.");
			if (plan.source != SessionPlanner.TodaySource && plan.source != SessionPlanner.ReviewOnlySource &&
				plan.source != SessionPlanner.ManualPracticeSource && plan.source != SessionPlanner.VocabularySource)
				throw new ArgumentException("Session checkpoint source is unsupported.");
			if ((plan.budget != 5 && plan.budget != 10 && plan.budget != 15) || plan.maxRepairs < 0)
				throw new ArgumentException("Session checkpoint budget or repair limit is invalid.");
			if (cursor < 1 || cursor > plan.steps.Length || outcomes.Length != cursor)
				throw new ArgumentException($"Session checkpoint cursor {cursor} does not match {outcomes.Length} outcomes.");
			if (double.IsNaN(activeSeconds) || double.IsInfinity(activeSeconds) || activeSeconds < 0d)
				throw new ArgumentException("Session checkpoint active time is invalid.");
			if (string.IsNullOrWhiteSpace(attemptId))
				throw new ArgumentException("Session checkpoint attempt ID is missing.");

			var stepIds = new HashSet<string>(StringComparer.Ordinal);
			var repairIds = new HashSet<string>(StringComparer.Ordinal);
			var attemptIds = new HashSet<string>(StringComparer.Ordinal);
			var skillIds = new HashSet<string>(StringComparer.Ordinal);
			int repairs = 0;
			bool hasSkillStep = false;
			for (int index = 0; index < plan.steps.Length; index++)
			{
				var step = plan.steps[index];
				if (step == null || string.IsNullOrWhiteSpace(step.unitId) || string.IsNullOrWhiteSpace(step.exerciseId))
					throw new ArgumentException("Session checkpoint contains an incomplete step.");
				if (step.isSkillStep)
				{
					hasSkillStep = true;
					if (!skillIds.Add(step.skillId))
						throw new ArgumentException("Session checkpoint contains more than one step for skill " + step.skillId + ".");
					if (string.IsNullOrWhiteSpace(step.skillId) ||
						!ExerciseVariant.IsStableContextId(step.contextId) ||
						!ExerciseMode.IsKnown(step.mode) ||
						(!string.IsNullOrEmpty(step.lessonStage) && !LessonStage.IsKnown(step.lessonStage)) ||
						step.reviewStage < 0 || step.reviewStage > ReviewPolicy.ReviewStageCount)
						throw new ArgumentException("Session checkpoint contains invalid skill-step metadata.");
				}
				else if (!string.IsNullOrEmpty(step.skillId) || !string.IsNullOrEmpty(step.contextId) ||
					!string.IsNullOrEmpty(step.mode) || !string.IsNullOrEmpty(step.lessonStage) ||
					step.reviewStage != 0 || step.isDueReview || step.needsIndependentRecall)
					throw new ArgumentException("Legacy session step contains skill metadata.");

				var unit = curriculum.units.SingleOrDefault(x => x.id == step.unitId);
				var exercise = unit?.exercises?.SingleOrDefault(x => x.id == step.exerciseId);
				if (unit == null || exercise == null ||
					(!step.isRepair && !stepIds.Add(step.exerciseId)))
					throw new ArgumentException("Session checkpoint contains an unsupported step.");

				if (step.isRepair)
				{
					repairs++;
					if (plan.source != SessionPlanner.TodaySource || repairs > plan.maxRepairs ||
						!repairIds.Add(step.exerciseId))
						throw new ArgumentException("Session checkpoint contains an unsupported repair.");
				}

				if (index >= cursor)
					continue;

				var outcome = outcomes[index];
				if (outcome == null || outcome.stepIndex != index || outcome.exerciseId != step.exerciseId ||
					string.IsNullOrWhiteSpace(outcome.attemptId) || !attemptIds.Add(outcome.attemptId) ||
					(outcome.isMainPractice != (plan.source == SessionPlanner.TodaySource)) ||
					(outcome.skipped && (outcome.correct || outcome.canDoConfirmed || outcome.lessonFinished)) ||
					(outcome.canDoConfirmed && (!outcome.correct || outcome.assisted)) ||
					(outcome.isRepair != step.isRepair))
					throw new ArgumentException("Session checkpoint contains an invalid outcome.");

				if (!string.IsNullOrEmpty(outcome.answerOutcome))
				{
					if (!Enum.TryParse(outcome.answerOutcome, false, out AnswerOutcome answerOutcome) ||
						!Enum.IsDefined(typeof(AnswerOutcome), answerOutcome) ||
						answerOutcome == AnswerOutcome.Unavailable ||
						outcome.correct != (answerOutcome == AnswerOutcome.Correct) ||
						outcome.skipped != (answerOutcome == AnswerOutcome.Skipped) ||
						(answerOutcome == AnswerOutcome.NeedsSelfCheck && outcome.canDoConfirmed) ||
						(step.isSkillStep && outcome.canDoConfirmed))
						throw new ArgumentException("Session checkpoint contains an invalid answer outcome.");
				}

				if (outcome.canDoConfirmed)
				{
					string canDo = unit.canDo != null && exercise.lesson > 0 && exercise.lesson <= unit.canDo.Length
						? unit.canDo[exercise.lesson - 1]
						: null;
					if (!outcome.lessonFinished || exercise.options.Length > 0 || exercise.HasTokens || exercise.HasPairs ||
						outcome.canDo != canDo)
						throw new ArgumentException("Session checkpoint contains unsupported can-do evidence.");
				}
				else if (!string.IsNullOrEmpty(outcome.canDo))
					throw new ArgumentException("Session checkpoint contains an unconfirmed can-do statement.");
			}

			if (outcomes[cursor - 1] == null || outcomes[cursor - 1].attemptId != attemptId)
				throw new ArgumentException("Session checkpoint attempt ID is inconsistent.");
			if (hasSkillStep != (plan.contentVersion == SessionPlanner.SkillContentVersion))
				throw new ArgumentException("Session checkpoint plan content version does not match its skill steps.");
		}

		public SessionCheckpoint Copy() => new()
		{
			plan = CopyPlan(plan),
			cursor = cursor,
			outcomes = outcomes?.Select(outcome => outcome?.Copy()).ToArray() ?? Array.Empty<SessionStepOutcome>(),
			activeSeconds = activeSeconds,
			contentVersion = contentVersion,
			attemptId = attemptId
		};

		private static SessionPlan CopyPlan(SessionPlan source) => source == null ? null : new SessionPlan
		{
			id = source.id,
			source = source.source,
			resumeUnitId = source.resumeUnitId,
			budget = source.budget,
			seed = source.seed,
			steps = source.steps?.Select(step => step == null ? null : new SessionStep
				{
					unitId = step.unitId,
					exerciseId = step.exerciseId,
					isRepair = step.isRepair,
					isSkillStep = step.isSkillStep,
					skillId = step.skillId,
					contextId = step.contextId,
					mode = step.mode,
					lessonStage = step.lessonStage,
					reviewStage = step.reviewStage,
					isDueReview = step.isDueReview,
					needsIndependentRecall = step.needsIndependentRecall
				}).ToArray(),
			maxRepairs = source.maxRepairs,
			plannedUtc = source.plannedUtc,
			contentVersion = source.contentVersion
		};
	}

	[Serializable]
	public sealed class SessionStepOutcome
	{
		public int stepIndex;
		public string exerciseId;
		public string attemptId;
		public bool correct;
		public bool assisted;
		public bool skipped;
		public string answerOutcome;
		public bool isRepair;
		public bool isMainPractice;
		public bool lessonFinished;
		public bool canDoConfirmed;
		public string canDo;

		public SessionStepOutcome Copy() => (SessionStepOutcome)MemberwiseClone();
	}
}