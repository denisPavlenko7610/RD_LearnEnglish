using System;
using System.Collections.Generic;

namespace LearnEnglish.Core
{
	public enum SkillKnowledgeStatus
	{
		New,
		Familiar,
		Recalled,
		Retained,
		Applied
	}

	public readonly struct SkillKnowledgeAssessment
	{
		public SkillKnowledgeAssessment(SkillKnowledgeStatus status, bool needsRefresh)
		{
			Status = status;
			NeedsRefresh = needsRefresh;
		}

		public SkillKnowledgeStatus Status { get; }
		public bool NeedsRefresh { get; }
	}

	public static class SkillKnowledgePolicy
	{
		private static readonly TimeSpan RetentionInterval = TimeSpan.FromDays(7);

		public static SkillKnowledgeAssessment Assess(SkillProgress progress, DateTime utcNow)
		{
			if (progress == null)
				throw new ArgumentNullException(nameof(progress));
			if (utcNow.Kind != DateTimeKind.Utc)
				throw new ArgumentException("Assessment time must be UTC.", nameof(utcNow));

			progress.Validate();
			SkillKnowledgeStatus status = GetStatus(progress);
			return new SkillKnowledgeAssessment(status, ReviewPolicy.NeedsReview(progress, utcNow));
		}

		private static SkillKnowledgeStatus GetStatus(SkillProgress progress)
		{
			if (progress.independentCount > 0)
			{
				if (!IsRetained(progress))
					return SkillKnowledgeStatus.Recalled;

				return HasAppliedEvidence(progress)
					? SkillKnowledgeStatus.Applied
					: SkillKnowledgeStatus.Retained;
			}

			return progress.recognitionCount > 0
				? SkillKnowledgeStatus.Familiar
				: SkillKnowledgeStatus.New;
		}

		private static bool IsRetained(SkillProgress progress)
		{
			if (progress.independentCount < 2 ||
				!UtcTimestamp.TryParse(progress.firstIndependentUtc, out var first) ||
				!UtcTimestamp.TryParse(progress.lastIndependentUtc, out var last))
				return false;

			return first.Date != last.Date && last - first >= RetentionInterval;
		}

		private static bool HasAppliedEvidence(SkillProgress progress)
		{
			if (progress.distinctContextCount > 1)
				return true;

			if (progress.contextHistoryComplete)
				return false;

			if (progress.history.Count >= SkillProgress.MaximumHistoryEntries)
				return false;

			var contextIds = new HashSet<string>(StringComparer.Ordinal);
			foreach (var evidence in progress.history)
			{
				if (evidence.result == AttemptOutcome.Correct &&
					!evidence.assisted &&
					evidence.channel is EvidenceChannel.Writing or EvidenceChannel.Listening &&
					ExerciseVariant.IsStableContextId(evidence.contextId))
					contextIds.Add(evidence.contextId);
			}

			if (ExerciseVariant.IsStableContextId(progress.lastContextId))
				contextIds.Add(progress.lastContextId);

			return contextIds.Count > 1;
		}
	}
}