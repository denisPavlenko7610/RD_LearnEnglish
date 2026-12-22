using System;
using System.Collections.Generic;
using System.Globalization;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class SkillSessionPlan
	{
		public const string ContentVersion = "skill-catalog-v2";

		public string id;
		public string source;
		public int budget;
		public int seed;
		public SkillSessionStep[] steps = Array.Empty<SkillSessionStep>();
		public string plannedUtc;
		public string contentVersion;

		public void Validate()
		{
			if (string.IsNullOrWhiteSpace(id) ||
				(source != SessionPlanner.TodaySource && source != SessionPlanner.ReviewOnlySource) ||
				(budget != 5 && budget != 10 && budget != 15) ||
				steps == null ||
				!UtcTimestamp.TryParse(plannedUtc, out _) ||
				contentVersion != ContentVersion)
				throw new ArgumentException("Invalid skill session plan.");

			int stepLimit = source == SessionPlanner.ReviewOnlySource
				? Math.Min(budget, budget == 5 ? 5 : 8)
				: budget;
			if (steps.Length > stepLimit)
				throw new ArgumentException("Skill session plan exceeds its step limit.");

			var skillIds = new HashSet<string>(StringComparer.Ordinal);
			var variantIds = new HashSet<string>(StringComparer.Ordinal);
			int repairCount = 0;
			foreach (var step in steps)
			{
				if (step == null ||
					string.IsNullOrWhiteSpace(step.skillId) ||
					string.IsNullOrWhiteSpace(step.lessonId) ||
					string.IsNullOrWhiteSpace(step.variantId) ||
					!ExerciseMode.IsKnown(step.format) ||
					(!string.IsNullOrEmpty(step.contextId) && !ExerciseVariant.IsStableContextId(step.contextId)) ||
					(!string.IsNullOrEmpty(step.lessonStage) && !LessonStage.IsKnown(step.lessonStage)) ||
					step.reviewStage < 0 || step.reviewStage > ReviewPolicy.ReviewStageCount ||
					(step.isRepair && !step.isDueReview) ||
					!skillIds.Add(step.skillId) ||
					!variantIds.Add(step.variantId))
					throw new ArgumentException("Skill session plan contains an invalid or repeated step.");

				if (source == SessionPlanner.TodaySource && step.isRepair && ++repairCount > 2)
					throw new ArgumentException("Skill session plan exceeds its repair limit.");
			}
		}
	}

	[Serializable]
	public sealed class SkillSessionStep
	{
		public string skillId;
		public string lessonId;
		public string variantId;
		public string contextId;
		public string format;
		public string lessonStage;
		public int reviewStage;
		public bool isDueReview;
		public bool isRepair;
		public bool needsIndependentRecall;
	}
}