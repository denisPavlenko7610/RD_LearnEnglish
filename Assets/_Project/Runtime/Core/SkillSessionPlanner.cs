using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LearnEnglish.Core
{
	public static class SkillSessionPlanner
	{
		private const int StepsPerMinute = 1;
		private const int MaxReviewOnlySteps = 8;
		private const int MaxTodayRepairs = 2;
		private const ulong FnvOffset = 14695981039346656037UL;
		private const ulong FnvPrime = 1099511628211UL;

		public static SkillSessionPlan Build(
			SessionRequest request,
			SkillCatalogIndex catalog,
			LessonDefinition[] lessons,
			SkillProfile profile,
			DateTime utcNow
		)
		{
			if (request == null)
				throw new ArgumentNullException(nameof(request));
			if (catalog == null)
				throw new ArgumentNullException(nameof(catalog));
			if (lessons == null)
				throw new ArgumentNullException(nameof(lessons));
			if (request.budget != 5 && request.budget != 10 && request.budget != 15)
				throw new ArgumentOutOfRangeException(nameof(request.budget), "Session budget must be 5, 10, or 15 minutes.");
			if (request.maxRepairs < 0)
				throw new ArgumentOutOfRangeException(nameof(request.maxRepairs));
			if (request.source != SessionPlanner.TodaySource && request.source != SessionPlanner.ReviewOnlySource)
				throw new ArgumentException("Skill session source must be Today or ReviewOnly.", nameof(request.source));
			if (!string.IsNullOrEmpty(request.focus) && !StudyFocus.IsKnown(request.focus))
				throw new ArgumentException("Unknown study focus.", nameof(request.focus));
			if (utcNow.Kind != DateTimeKind.Utc)
				throw new ArgumentException("Planning time must be UTC.", nameof(utcNow));

			profile ??= new SkillProfile();
			profile.Validate();
			var progressBySkill = profile.skills.ToDictionary(progress => progress.skillId, StringComparer.Ordinal);
			var candidatesBySkill = new Dictionary<string, List<VariantCandidate>>(StringComparer.Ordinal);
			foreach (var lesson in lessons)
			{
				if (lesson == null)
					throw new ArgumentException("Learning catalog contains a null lesson.", nameof(lessons));

				lesson.Validate();
				foreach (var listedVariant in lesson.variants)
				{
					var variant = catalog.FindVariant(listedVariant.id);
					if (variant == null || variant.lessonId != lesson.id)
						throw new ArgumentException("Skill planner input does not match the validated catalog for variant " + listedVariant.id + ".");

					var skill = catalog.FindSkillForExercise(variant.id);
					string contextId = catalog.FindContextIdForExercise(variant.id);
					if (!UnitStatus.IsEligibleForToday(variant.status) || skill == null ||
						!ExerciseVariant.IsStableContextId(contextId))
						continue;
					if (!progressBySkill.ContainsKey(skill.id))
						progressBySkill.Add(skill.id, new SkillProgress { skillId = skill.id });

					if (!candidatesBySkill.TryGetValue(skill.id, out var variants))
					{
						variants = new List<VariantCandidate>();
						candidatesBySkill.Add(skill.id, variants);
					}
					if (variants.All(candidate => candidate.Variant.id != variant.id))
						variants.Add(new VariantCandidate(variant, contextId));
				}
			}

			var candidates = new List<SkillCandidate>();
			foreach (var pair in candidatesBySkill)
			{
				var progress = progressBySkill[pair.Key];
				bool due = ReviewPolicy.NeedsReview(progress, utcNow);
				bool repairDue = progress.needsRepair && due;
				if (progress.needsRepair && !due)
					continue;
				if (request.source == SessionPlanner.ReviewOnlySource && !due)
					continue;

				SkillKnowledgeStatus status = SkillKnowledgePolicy.Assess(progress, utcNow).Status;
				bool needsIndependentRecall = status != SkillKnowledgeStatus.Retained && status != SkillKnowledgeStatus.Applied;
				bool hasScheduledDate = !string.IsNullOrEmpty(progress.dueUtc) || !string.IsNullOrEmpty(progress.repairDueUtc);
				if (!due && (!needsIndependentRecall || hasScheduledDate))
					continue;

				var lastAttempt = progress.history.Count == 0 ? null : progress.history[progress.history.Count - 1];
				var knownContexts = KnownContexts(progress);
				var adaptation = SkillAdaptationPolicy.Assess(progress).Recommendation;
				string preferredStage = progress.stage >= 2 && !needsIndependentRecall
					? LessonStage.Use
					: LessonStage.Recall;
				VariantCandidate selectedVariant = SelectVariant(
					pair.Value,
					knownContexts,
					lastAttempt,
					preferredStage,
					needsIndependentRecall,
					adaptation,
					request.source == SessionPlanner.TodaySource ? request.focus : null,
					catalog,
					request.seed
				);
				int priority = Priority(progress, due, repairDue);
				DateTime dueAt = DueAt(progress, repairDue);
				candidates.Add(new SkillCandidate(
					pair.Key,
					selectedVariant,
					progress,
					due,
					repairDue,
					needsIndependentRecall,
					priority,
					dueAt,
					StableKey(request.seed, pair.Key)
				));
			}

			candidates = candidates
				.OrderBy(candidate => candidate.Priority)
				.ThenBy(candidate => candidate.DueAt)
				.ThenBy(candidate => request.source == SessionPlanner.TodaySource
					? FocusPriority(request.focus, catalog, candidate)
					: 0)
				.ThenBy(candidate => candidate.TieKey)
				.ThenBy(candidate => candidate.SkillId, StringComparer.Ordinal)
				.ToList();

			int stepLimit = request.source == SessionPlanner.ReviewOnlySource
				? Math.Min(request.budget * StepsPerMinute, request.budget == 5 ? 5 : MaxReviewOnlySteps)
				: request.budget * StepsPerMinute;
			int repairLimit = request.source == SessionPlanner.TodaySource
				? Math.Min(request.maxRepairs, MaxTodayRepairs)
				: stepLimit;
			int repairs = 0;
			var steps = new List<SkillSessionStep>(stepLimit);
			foreach (var candidate in candidates)
			{
				if (steps.Count >= stepLimit)
					break;
				if (candidate.IsRepair && repairs >= repairLimit)
					continue;

				steps.Add(new SkillSessionStep
				{
					skillId = candidate.SkillId,
					lessonId = candidate.Variant.Variant.lessonId,
					variantId = candidate.Variant.Variant.id,
					contextId = candidate.Variant.ContextId,
					format = candidate.Variant.Variant.mode,
					lessonStage = candidate.Variant.Variant.stage,
					reviewStage = candidate.Progress.stage,
					isDueReview = candidate.IsDue,
					isRepair = candidate.IsRepair,
					needsIndependentRecall = candidate.NeedsIndependentRecall
				});
				if (candidate.IsRepair)
					repairs++;
			}

			var plan = new SkillSessionPlan
			{
				source = request.source,
				budget = request.budget,
				seed = request.seed,
				steps = steps.ToArray(),
				plannedUtc = utcNow.ToString("O", CultureInfo.InvariantCulture),
				contentVersion = SkillSessionPlan.ContentVersion
			};
			plan.id = PlanId(plan);
			plan.Validate();
			return plan;
		}

		private static VariantCandidate SelectVariant(
			IEnumerable<VariantCandidate> variants,
			HashSet<string> knownContexts,
			AttemptEvidence lastAttempt,
			string preferredStage,
			bool needsIndependentRecall,
			SkillDifficultyRecommendation adaptation,
			string focus,
			SkillCatalogIndex catalog,
			int seed
		) => variants
			.OrderBy(variant => IsKnownContext(variant.ContextId, knownContexts) ? 1 : 0)
			.ThenBy(variant => AdaptationPriority(variant.Variant.mode, adaptation))
			.ThenBy(variant => lastAttempt != null && lastAttempt.variantId == variant.Variant.id ? 1 : 0)
			.ThenBy(variant => needsIndependentRecall && !CanEstablishIndependentRecall(variant.Variant.mode) ? 1 : 0)
			.ThenBy(variant => variant.Variant.stage == preferredStage ? 0 : 1)
			.ThenBy(variant => lastAttempt != null && lastAttempt.mode == variant.Variant.mode ? 1 : 0)
			.ThenBy(variant => FocusPriority(focus, catalog, variant.Variant))
			.ThenBy(variant => StableKey(seed, variant.Variant.id))
			.ThenBy(variant => variant.Variant.id, StringComparer.Ordinal)
			.First();

		private static int FocusPriority(string focus, SkillCatalogIndex catalog, SkillCandidate candidate)
			=> FocusPriority(focus, catalog, candidate.Variant.Variant);

		private static int FocusPriority(string focus, SkillCatalogIndex catalog, ExerciseVariant variant)
		{
			var lesson = catalog.FindLesson(variant.lessonId);
			bool hasConversation = !string.IsNullOrEmpty(variant.dialogue) ||
				variant.intentAlternatives is { Length: > 0 } || !string.IsNullOrEmpty(lesson?.missionId);
			return StudyFocus.Priority(
				focus,
				lesson?.theme,
				variant.mode,
				variant.mode == ExerciseMode.Listening,
				hasConversation
			);
		}

		private static int AdaptationPriority(string mode, SkillDifficultyRecommendation recommendation)
		{
			int supportLevel = mode switch
			{
				ExerciseMode.Recognition or ExerciseMode.Matching => 0,
				ExerciseMode.Assembly => 1,
				ExerciseMode.Listening or ExerciseMode.TypedRecall or ExerciseMode.SelfCheck => 2,
				_ => 0
			};

			return recommendation switch
			{
				SkillDifficultyRecommendation.ChooseSimplerVariant => supportLevel,
				SkillDifficultyRecommendation.ReduceSupports => -supportLevel,
				_ => 0
			};
		}

		private static HashSet<string> KnownContexts(SkillProgress progress)
		{
			var contexts = new HashSet<string>(StringComparer.Ordinal);
			if (progress.contextHistoryComplete && progress.contextIds != null)
				contexts.UnionWith(progress.contextIds);
			else
			{
				foreach (var evidence in progress.history)
				{
					if (IsIndependentSuccess(evidence) && ExerciseVariant.IsStableContextId(evidence.contextId))
						contexts.Add(evidence.contextId);
				}
			}

			if (ExerciseVariant.IsStableContextId(progress.lastContextId))
				contexts.Add(progress.lastContextId);
			return contexts;
		}

		private static bool IsKnownContext(string contextId, HashSet<string> knownContexts) =>
			!ExerciseVariant.IsStableContextId(contextId) || knownContexts.Contains(contextId);

		private static bool CanEstablishIndependentRecall(string mode) =>
			mode is ExerciseMode.TypedRecall or ExerciseMode.Listening;

		private static bool IsIndependentSuccess(AttemptEvidence evidence) =>
			evidence.result == AttemptOutcome.Correct &&
			!evidence.assisted &&
			evidence.channel is EvidenceChannel.Writing or EvidenceChannel.Listening;

		private static int Priority(SkillProgress progress, bool due, bool repairDue)
		{
			if (repairDue)
				return 0;
			if (due && progress.lastOutcome is AttemptOutcome.Incorrect or AttemptOutcome.NeedsSelfCheck)
				return 1;
			if (due)
				return 2;
			if (progress.lastOutcome is AttemptOutcome.Incorrect or AttemptOutcome.NeedsSelfCheck)
				return 3;
			return 4;
		}

		private static DateTime DueAt(SkillProgress progress, bool repairDue)
		{
			string dueUtc = repairDue ? progress.repairDueUtc : progress.dueUtc;
			return UtcTimestamp.TryParse(dueUtc, out var due) ? due : DateTime.MaxValue;
		}

		private static string PlanId(SkillSessionPlan plan)
		{
			var parts = new List<string>
			{
				plan.source,
				plan.budget.ToString(CultureInfo.InvariantCulture),
				plan.seed.ToString(CultureInfo.InvariantCulture),
				plan.plannedUtc
			};
			parts.AddRange(plan.steps.Select(step => step.skillId + ":" + step.variantId));
			return "skill-plan-" + StableKey(0, string.Join("|", parts)).ToString("x16", CultureInfo.InvariantCulture);
		}

		private static ulong StableKey(int seed, string value)
		{
			ulong hash = FnvOffset;
			string text = seed.ToString(CultureInfo.InvariantCulture) + ":" + value;
			foreach (char character in text)
			{
				hash ^= character;
				hash *= FnvPrime;
			}
			return hash;
		}

		private sealed class SkillCandidate
		{
			public SkillCandidate(
				string skillId,
				VariantCandidate variant,
				SkillProgress progress,
				bool isDue,
				bool isRepair,
				bool needsIndependentRecall,
				int priority,
				DateTime dueAt,
				ulong tieKey
			)
			{
				SkillId = skillId;
				Variant = variant;
				Progress = progress;
				IsDue = isDue;
				IsRepair = isRepair;
				NeedsIndependentRecall = needsIndependentRecall;
				Priority = priority;
				DueAt = dueAt;
				TieKey = tieKey;
			}

			public string SkillId { get; }
			public VariantCandidate Variant { get; }
			public SkillProgress Progress { get; }
			public bool IsDue { get; }
			public bool IsRepair { get; }
			public bool NeedsIndependentRecall { get; }
			public int Priority { get; }
			public DateTime DueAt { get; }
			public ulong TieKey { get; }
		}

		private sealed class VariantCandidate
		{
			public VariantCandidate(ExerciseVariant variant, string contextId)
			{
				Variant = variant;
				ContextId = contextId;
			}

			public ExerciseVariant Variant { get; }
			public string ContextId { get; }
		}
	}
}