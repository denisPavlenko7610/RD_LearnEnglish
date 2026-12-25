using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LearnEnglish.Core
{
	public static class SkillTodayPlanBuilder
	{
		private const int StepsPerMinute = 1;
		private const int MaxReviewOnlySteps = 8;

		public static SessionPlan Build(
			SessionRequest request,
			Curriculum curriculum,
			Profile legacyProfile,
			SkillProfile skillProfile,
			SkillCatalogIndex catalog,
			LessonDefinition[] lessons,
			DateTime utcNow
		)
		{
			if (request == null)
				throw new ArgumentNullException(nameof(request));
			if (request.source != SessionPlanner.TodaySource && request.source != SessionPlanner.ReviewOnlySource)
				throw new ArgumentException("Skill Today plan source must be Today or ReviewOnly.", nameof(request));

			var introducedMapped = IntroducedMappedExerciseIds(catalog, lessons, skillProfile);
			if (request.source == SessionPlanner.TodaySource && !string.IsNullOrEmpty(request.resumeUnitId))
			{
				var introduced = new HashSet<string>(introducedMapped, StringComparer.Ordinal);
				introduced.UnionWith(legacyProfile?.items?.Select(item => item.id) ?? Enumerable.Empty<string>());
				request = CopyRequest(request);
				request.resumeUnitId = CourseRoute.Resolve(curriculum, introduced, request.resumeUnitId);
			}

			LessonDefinition[] eligibleSkillLessons = request.source == SessionPlanner.TodaySource &&
				!string.IsNullOrEmpty(request.resumeUnitId)
				? lessons.Where(lesson => lesson.unitId == request.resumeUnitId).ToArray()
				: lessons;
			var skillPlan = SkillSessionPlanner.Build(request, catalog, eligibleSkillLessons, skillProfile, utcNow);
			int limit = request.source == SessionPlanner.ReviewOnlySource
				? Math.Min(request.budget * StepsPerMinute, request.budget == 5 ? 5 : MaxReviewOnlySteps)
				: request.budget * StepsPerMinute;
			int skillRepairs = skillPlan.steps.Count(step => step.isRepair);
			var legacyRequest = CopyRequest(request);
			legacyRequest.excludedExerciseIds = catalog.LegacyMappedExerciseIds
				.Concat(request.excludedExerciseIds ?? Array.Empty<string>())
				.Distinct(StringComparer.Ordinal)
				.ToArray();
			legacyRequest.introducedExerciseIds = introducedMapped;
			legacyRequest.maxRepairs = Math.Max(0, request.maxRepairs - skillRepairs);
			var legacyPlan = SessionPlanner.BuildInPriorityOrder(legacyRequest, curriculum, legacyProfile, utcNow);

			var orderedSteps = new List<PlannedStep>(skillPlan.steps.Length + legacyPlan.steps.Length);
			for (int index = 0; index < skillPlan.steps.Length; index++)
			{
				var skillStep = skillPlan.steps[index];
				var lesson = catalog.FindLesson(skillStep.lessonId);
				if (lesson == null)
					throw new ArgumentException("Skill plan references an unknown lesson ID " + skillStep.lessonId + ".");

				var step = new SessionStep
				{
					unitId = lesson.unitId,
					exerciseId = skillStep.variantId,
					isRepair = skillStep.isRepair,
					isSkillStep = true,
					skillId = skillStep.skillId,
					contextId = skillStep.contextId,
					mode = skillStep.format,
					lessonStage = skillStep.lessonStage,
					reviewStage = skillStep.reviewStage,
					isDueReview = skillStep.isDueReview,
					needsIndependentRecall = skillStep.needsIndependentRecall
				};
				orderedSteps.Add(new PlannedStep(step, skillStep.isRepair ? 0 : skillStep.isDueReview ? 1 : 2, index));
			}

			for (int index = 0; index < legacyPlan.steps.Length; index++)
			{
				var step = CopyStep(legacyPlan.steps[index]);
				int priority = LegacyPriority(step, legacyProfile, utcNow);
				orderedSteps.Add(new PlannedStep(step, priority, index + skillPlan.steps.Length));
			}

			var steps = orderedSteps
				.OrderBy(candidate => candidate.Priority)
				.ThenBy(candidate => candidate.Order)
				.Take(limit)
				.Select(candidate => candidate.Step)
				.ToList();
			if (steps.Count == 0)
				return legacyPlan;
			if (request.source == SessionPlanner.TodaySource)
				steps = SessionStepMixer.Arrange(steps, curriculum, legacyProfile, skillProfile).ToList();

			var plan = new SessionPlan
			{
				id = CombinedPlanId(skillPlan.id, legacyPlan.id),
				source = request.source,
				focus = request.focus,
				resumeUnitId = string.IsNullOrEmpty(legacyPlan.resumeUnitId)
					? request.resumeUnitId ?? steps[0].unitId
					: legacyPlan.resumeUnitId,
				budget = request.budget,
				seed = request.seed,
				steps = steps.ToArray(),
				maxRepairs = request.source == SessionPlanner.TodaySource ? request.maxRepairs : 0,
				plannedUtc = utcNow.ToString("O", CultureInfo.InvariantCulture),
				contentVersion = steps.Any(step => step.isSkillStep)
					? SessionPlanner.SkillContentVersion
					: SessionPlanner.ContentVersion
			};
			return plan;
		}

		private static string[] IntroducedMappedExerciseIds(
			SkillCatalogIndex catalog,
			LessonDefinition[] lessons,
			SkillProfile skillProfile
		)
		{
			var known = new HashSet<string>(
				skillProfile?.skills?.Select(progress => progress.skillId) ?? Enumerable.Empty<string>(),
				StringComparer.Ordinal);
			return catalog.LegacyMappedExerciseIds
				.Where(id => known.Contains(catalog.FindSkillForExercise(id)?.id ?? ""))
				.ToArray();
		}

		private static SessionRequest CopyRequest(SessionRequest request) => new()
		{
			source = request.source,
			budget = request.budget,
			seed = request.seed,
			focus = request.focus,
			resumeUnitId = request.resumeUnitId,
			unitId = request.unitId,
			exerciseId = request.exerciseId,
			maxRepairs = request.maxRepairs,
			excludedExerciseIds = request.excludedExerciseIds == null
				? Array.Empty<string>()
				: (string[])request.excludedExerciseIds.Clone()
		};

		private static SessionStep CopyStep(SessionStep step) => new()
		{
			unitId = step.unitId,
			exerciseId = step.exerciseId,
			source = step.source,
			personalEntryId = step.personalEntryId,
			personalEntryVersion = step.personalEntryVersion,
			isRepair = step.isRepair
		};

		private static int LegacyPriority(SessionStep step, Profile profile, DateTime utcNow)
		{
			if (step.isRepair)
				return 0;

			var progress = profile?.items?.SingleOrDefault(item => item.id == step.exerciseId);
			if (progress == null || !LearningPolicy.NeedsReview(progress, utcNow))
				return 2;

			return progress.failed ? 0 : 1;
		}

		private static string CombinedPlanId(string skillPlanId, string legacyPlanId)
		{
			string material = skillPlanId + "|" + legacyPlanId;
			ulong hash = 14695981039346656037UL;
			unchecked
			{
				foreach (char character in material)
				{
					hash ^= character;
					hash *= 1099511628211UL;
				}
			}

			return "session-skill-" + hash.ToString("x16", CultureInfo.InvariantCulture);
		}

		private sealed class PlannedStep
		{
			public PlannedStep(SessionStep step, int priority, int order)
			{
				Step = step;
				Priority = priority;
				Order = order;
			}

			public SessionStep Step { get; }
			public int Priority { get; }
			public int Order { get; }
		}
	}
}