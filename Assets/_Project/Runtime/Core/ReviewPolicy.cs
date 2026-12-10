using System;
using System.Collections.Generic;
using System.Globalization;

namespace LearnEnglish.Core
{
	public static class ReviewPolicy
	{
		public const int ReviewStageCount = 5;
		public const int InitialReviewIntervalDays = 1;
		private const int RepairIntervalDays = 1;

		public static int ReviewIntervalDays(int stage) => stage switch
		{
			0 => 1,
			1 => 3,
			2 => 7,
			3 => 14,
			4 => 30,
			5 => 30,
			_ => throw new ArgumentOutOfRangeException(nameof(stage))
		};

		public static SkillProgress Apply(SkillProgress current, AttemptEvidence attempt)
		{
			if (attempt == null)
				throw new ArgumentNullException(nameof(attempt));

			attempt.Validate();
			current ??= new SkillProgress { skillId = attempt.skillId };
			current.Validate();
			if (!string.Equals(current.skillId, attempt.skillId, StringComparison.Ordinal))
				throw new ArgumentException("Attempt evidence skill ID does not match progress.", nameof(attempt));

			var next = current.Copy();
			if (attempt.result is AttemptOutcome.Skipped or AttemptOutcome.Unavailable)
				return next;

			DateTime attemptUtc = ParseUtc(attempt.utc);
			bool ordinaryDue = IsDateDue(current.dueUtc, attemptUtc);
			var recordedAttempt = attempt.Copy();
			recordedAttempt.isDueReview = ordinaryDue;
			recordedAttempt.isTransfer = false;

			if (string.IsNullOrEmpty(next.dueUtc) && attempt.channel != EvidenceChannel.SelfReported)
				next.dueUtc = FormatUtc(attemptUtc.AddDays(InitialReviewIntervalDays));

			if ((attempt.channel is EvidenceChannel.Choice or EvidenceChannel.Matching) &&
				attempt.result == AttemptOutcome.Correct &&
				!attempt.assisted)
				next.recognitionCount++;

			if (attempt.result == AttemptOutcome.Incorrect)
			{
				next.stage = 0;
				ScheduleRepair(next, attemptUtc);
			}
			else if (attempt.result == AttemptOutcome.Correct && attempt.assisted)
			{
				ScheduleRepair(next, attemptUtc);
			}
			else if (IsIndependentSuccess(attempt))
			{
				recordedAttempt.isTransfer = RecordIndependentContext(next, attempt.contextId);
				RecordIndependentSuccess(next, attempt.utc, attemptUtc);
				if (ordinaryDue)
				{
					next.stage = Math.Min(next.stage + 1, ReviewStageCount);
					next.dueUtc = FormatUtc(attemptUtc.AddDays(ReviewIntervalDays(next.stage)));
					if (!string.IsNullOrEmpty(next.firstIndependentUtc))
						next.lastDelayedRecallUtc = LatestUtc(next.lastDelayedRecallUtc, attemptUtc);
				}

				next.needsRepair = false;
				next.repairDueUtc = null;
			}

			next.AppendEvidence(recordedAttempt);
			next.Validate();
			return next;
		}

		public static bool NeedsReview(SkillProgress progress, DateTime utcNow)
		{
			if (progress == null)
				throw new ArgumentNullException(nameof(progress));
			if (utcNow.Kind != DateTimeKind.Utc)
				throw new ArgumentException("Review time must be UTC.", nameof(utcNow));

			progress.Validate();
			if (progress.needsRepair && !string.IsNullOrEmpty(progress.repairDueUtc))
				return IsDateDue(progress.repairDueUtc, utcNow);

			return IsDateDue(progress.dueUtc, utcNow);
		}

		private static bool IsIndependentSuccess(AttemptEvidence attempt) =>
			attempt.result == AttemptOutcome.Correct &&
			!attempt.assisted &&
			attempt.channel is EvidenceChannel.Writing or EvidenceChannel.Listening;

		private static void ScheduleRepair(SkillProgress progress, DateTime attemptUtc)
		{
			progress.needsRepair = true;
			progress.repairDueUtc = FormatUtc(attemptUtc.AddDays(RepairIntervalDays));
		}

		private static void RecordIndependentSuccess(SkillProgress progress, string timestamp, DateTime attemptUtc)
		{
			int previousCount = progress.independentCount;
			progress.independentCount++;
			if (previousCount == 0)
			{
				progress.firstIndependentUtc = timestamp;
				progress.lastIndependentUtc = timestamp;
				return;
			}

			if (!UtcTimestamp.TryParse(progress.firstIndependentUtc, out var first) ||
				!UtcTimestamp.TryParse(progress.lastIndependentUtc, out var last))
			{
				progress.firstIndependentUtc = timestamp;
				progress.lastIndependentUtc = timestamp;
				return;
			}

			if (attemptUtc < first)
				progress.firstIndependentUtc = timestamp;
			if (attemptUtc > last)
				progress.lastIndependentUtc = timestamp;
		}

		private static bool RecordIndependentContext(SkillProgress progress, string contextId)
		{
			if (!ExerciseVariant.IsStableContextId(contextId) || !TryGetKnownContextIds(progress, out var contextIds))
				return false;

			bool hasPriorContext = contextIds.Count > 0;
			bool isNewContext = !contextIds.Contains(contextId);
			if (isNewContext)
			{
				contextIds.Add(contextId);
				progress.distinctContextCount = contextIds.Count;
			}

			progress.contextIds = contextIds;
			progress.lastContextId = contextId;
			return isNewContext && hasPriorContext;
		}

		private static bool TryGetKnownContextIds(SkillProgress progress, out List<string> contextIds)
		{
			if (progress.contextHistoryComplete)
			{
				contextIds = new List<string>(progress.contextIds);
				return true;
			}

			contextIds = new List<string>();
			foreach (var evidence in progress.history)
			{
				if (IsIndependentSuccess(evidence) &&
					ExerciseVariant.IsStableContextId(evidence.contextId) &&
					!contextIds.Contains(evidence.contextId))
					contextIds.Add(evidence.contextId);
			}

			if (ExerciseVariant.IsStableContextId(progress.lastContextId) && !contextIds.Contains(progress.lastContextId))
				contextIds.Add(progress.lastContextId);

			bool historyIsComplete = progress.history.Count < SkillProgress.MaximumHistoryEntries;
			bool noPriorIndependentAttempts = progress.independentCount == 0 && progress.distinctContextCount == 0;
			bool trackedCountMatches = progress.distinctContextCount > 0 && contextIds.Count == progress.distinctContextCount;
			if (!historyIsComplete && !noPriorIndependentAttempts && !trackedCountMatches)
				return false;

			if (progress.distinctContextCount > 0 && contextIds.Count != progress.distinctContextCount)
				return false;

			if (progress.distinctContextCount == 0)
				progress.distinctContextCount = contextIds.Count;

			progress.contextIds = new List<string>(contextIds);
			progress.contextHistoryComplete = true;
			return true;
		}

		private static bool IsDateDue(string dueUtc, DateTime attemptUtc) =>
			UtcTimestamp.TryParse(dueUtc, out var due) && due <= attemptUtc;

		private static DateTime ParseUtc(string timestamp)
		{
			if (!UtcTimestamp.TryParse(timestamp, out var parsed))
				throw new ArgumentException("Invalid UTC timestamp.", nameof(timestamp));

			return parsed;
		}

		private static string LatestUtc(string currentUtc, DateTime candidate)
		{
			if (!UtcTimestamp.TryParse(currentUtc, out var current) || candidate > current)
				return FormatUtc(candidate);

			return currentUtc;
		}

		private static string FormatUtc(DateTime timestamp) => timestamp.ToString("O", CultureInfo.InvariantCulture);
	}
}