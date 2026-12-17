using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class SkillProgress
	{
		public const int MaximumHistoryEntries = 100;

		public string skillId;
		public int recognitionCount;
		public int independentCount;
		public string firstIndependentUtc;
		public string lastIndependentUtc;
		public string lastContextId;
		public int distinctContextCount;
		public List<string> contextIds;
		public bool contextHistoryComplete;
		public string lastDelayedRecallUtc;
		public int stage;
		public string dueUtc;
		public bool needsRepair;
		public string repairDueUtc;
		public string lastOutcome;
		public List<AttemptEvidence> history = new();

		public void Validate()
		{
			if (string.IsNullOrWhiteSpace(skillId) ||
				recognitionCount < 0 ||
				independentCount < 0 ||
				distinctContextCount < 0 ||
				distinctContextCount > independentCount ||
				stage < 0 ||
				stage > ReviewPolicy.ReviewStageCount ||
				(!needsRepair && !string.IsNullOrEmpty(repairDueUtc)) ||
				history == null ||
				history.Count > MaximumHistoryEntries ||
				(!string.IsNullOrEmpty(lastOutcome) && !AttemptOutcome.IsKnown(lastOutcome)))
				throw new ArgumentException("Invalid skill progress for " + (skillId ?? "<missing>") + ".");

			ValidateIndependentDates();
			ValidateOptionalUtc(dueUtc, "due date");
			ValidateOptionalUtc(repairDueUtc, "repair due date");
			ValidateHistory();
			ValidateContextIds();
		}

		public void AppendEvidence(AttemptEvidence evidence)
		{
			Validate();
			if (evidence == null)
				throw new ArgumentNullException(nameof(evidence));

			evidence.Validate();
			if (!string.Equals(evidence.skillId, skillId, StringComparison.Ordinal))
				throw new ArgumentException("Attempt evidence skill ID " + evidence.skillId +
					" does not match progress skill ID " + skillId + ".", nameof(evidence));

			if (history.Any(item => string.Equals(item.attemptId, evidence.attemptId, StringComparison.Ordinal)))
				throw new ArgumentException("Duplicate attempt ID " + evidence.attemptId + " in skill history.", nameof(evidence));

			var snapshot = evidence.Copy();
			history.Add(snapshot);
			if (history.Count > MaximumHistoryEntries)
				history.RemoveRange(0, history.Count - MaximumHistoryEntries);
			lastOutcome = snapshot.result;
		}

		public SkillProgress Copy() => new()
		{
			skillId = skillId,
			recognitionCount = recognitionCount,
			independentCount = independentCount,
			firstIndependentUtc = firstIndependentUtc,
			lastIndependentUtc = lastIndependentUtc,
			lastContextId = lastContextId,
			distinctContextCount = distinctContextCount,
			contextIds = contextIds?.ToList(),
			contextHistoryComplete = contextHistoryComplete,
			lastDelayedRecallUtc = lastDelayedRecallUtc,
			stage = stage,
			dueUtc = dueUtc,
			needsRepair = needsRepair,
			repairDueUtc = repairDueUtc,
			lastOutcome = lastOutcome,
			history = history?.Select(item => item?.Copy()).ToList()
		};

		private void ValidateIndependentDates()
		{
			bool hasFirst = !string.IsNullOrEmpty(firstIndependentUtc);
			bool hasLast = !string.IsNullOrEmpty(lastIndependentUtc);
			if (hasFirst != hasLast || (independentCount == 0 && hasFirst))
				throw new ArgumentException("Independent recall dates are inconsistent for skill " + skillId + ".");

			if (hasFirst &&
				(!UtcTimestamp.TryParse(firstIndependentUtc, out var first) ||
					!UtcTimestamp.TryParse(lastIndependentUtc, out var last) ||
					last < first))
				throw new ArgumentException("Independent recall dates are invalid for skill " + skillId + ".");

			if ((distinctContextCount == 0 && !string.IsNullOrEmpty(lastContextId)) ||
				(distinctContextCount > 0 && string.IsNullOrWhiteSpace(lastContextId)))
				throw new ArgumentException("Distinct context data is inconsistent for skill " + skillId + ".");

			if (!string.IsNullOrEmpty(lastDelayedRecallUtc))
			{
				if (independentCount == 0 || !hasFirst ||
					!UtcTimestamp.TryParse(lastDelayedRecallUtc, out var delayed) ||
					!UtcTimestamp.TryParse(firstIndependentUtc, out var firstIndependent) ||
					!UtcTimestamp.TryParse(lastIndependentUtc, out var lastIndependent) ||
					delayed < firstIndependent || delayed > lastIndependent)
					throw new ArgumentException("Delayed recall date is invalid for skill " + skillId + ".");
			}
		}

		private void ValidateHistory()
		{
			var attemptIds = new HashSet<string>(StringComparer.Ordinal);
			foreach (var evidence in history)
			{
				if (evidence == null)
					throw new ArgumentException("Skill history contains a null attempt for " + skillId + ".");

				evidence.Validate();
				if (!string.Equals(evidence.skillId, skillId, StringComparison.Ordinal) || !attemptIds.Add(evidence.attemptId))
					throw new ArgumentException("Skill history contains mismatched or duplicate evidence for " + skillId + ".");
			}

			if ((history.Count == 0 && !string.IsNullOrEmpty(lastOutcome)) ||
				(history.Count > 0 && !string.Equals(lastOutcome, history[history.Count - 1].result, StringComparison.Ordinal)))
				throw new ArgumentException("Last outcome does not match skill history for " + skillId + ".");
		}

		private static void ValidateOptionalUtc(string value, string fieldName)
		{
			if (!string.IsNullOrEmpty(value) && !UtcTimestamp.TryParse(value, out _))
				throw new ArgumentException("Invalid " + fieldName + " timestamp.");
		}

		private void ValidateContextIds()
		{
			if (!contextHistoryComplete)
				return;

			if (contextIds == null || contextIds.Count != distinctContextCount)
				throw new ArgumentException("Context IDs do not match the distinct context count for skill " + skillId + ".");

			var uniqueIds = new HashSet<string>(StringComparer.Ordinal);
			foreach (string contextId in contextIds)
			{
				if (!ExerciseVariant.IsStableContextId(contextId) || !uniqueIds.Add(contextId))
					throw new ArgumentException("Skill context IDs are invalid or duplicated for " + skillId + ".");
			}

			if (contextIds.Count > 0 && !uniqueIds.Contains(lastContextId))
				throw new ArgumentException("Last context is missing from the tracked context IDs for " + skillId + ".");
		}
	}

	[Serializable]
	public sealed class AttemptEvidence
	{
		public string attemptId;
		public string sessionId;
		public string variantId;
		public string skillId;
		public string contextId;
		public string mode;
		public string channel;
		public string result;
		public bool assisted;
		public string utc;
		public int durationSeconds;
		public bool isTransfer;
		public bool isDueReview;

		public void Validate()
		{
			if (string.IsNullOrWhiteSpace(attemptId) ||
				string.IsNullOrWhiteSpace(sessionId) ||
				string.IsNullOrWhiteSpace(variantId) ||
				string.IsNullOrWhiteSpace(skillId) ||
				!ExerciseMode.IsKnown(mode) ||
				!EvidenceChannel.IsKnown(channel) ||
				!AttemptOutcome.IsKnown(result) ||
				!UtcTimestamp.TryParse(utc, out _) ||
				durationSeconds < 0 ||
				(result == AttemptOutcome.Exposed && channel != EvidenceChannel.Viewing) ||
				(result == AttemptOutcome.SelfReported &&
					(channel != EvidenceChannel.SelfReported || mode != ExerciseMode.SelfCheck)) ||
				(channel == EvidenceChannel.Matching && mode != ExerciseMode.Matching) ||
				(isTransfer && (result != AttemptOutcome.Correct || assisted || channel == EvidenceChannel.SelfReported ||
					string.IsNullOrWhiteSpace(contextId))))
				throw new ArgumentException("Invalid attempt evidence " + (attemptId ?? "<missing>") + ".");
		}

		public AttemptEvidence Copy() => (AttemptEvidence)MemberwiseClone();
	}

	public static class EvidenceChannel
	{
		public const string Viewing = "Viewing";
		public const string Choice = "Choice";
		public const string Matching = "Matching";
		public const string Assembly = "Assembly";
		public const string Writing = "Writing";
		public const string Reading = "Reading";
		public const string Listening = "Listening";
		public const string SelfReported = "SelfReported";

		public static bool IsKnown(string channel) =>
			channel is Viewing or Choice or Matching or Assembly or Writing or Reading or Listening or SelfReported;
	}

	public static class AttemptOutcome
	{
		public const string Exposed = "Exposed";
		public const string Correct = "Correct";
		public const string MinorTypo = "MinorTypo";
		public const string Incorrect = "Incorrect";
		public const string NeedsSelfCheck = "NeedsSelfCheck";
		public const string Skipped = "Skipped";
		public const string Unavailable = "Unavailable";
		public const string SelfReported = "SelfReported";

		public static bool IsKnown(string outcome) => outcome is Exposed or Correct or MinorTypo or Incorrect or
			NeedsSelfCheck or Skipped or Unavailable or SelfReported;
	}

	internal static class UtcTimestamp
	{
		public static bool TryParse(string value, out DateTime timestamp)
		{
			timestamp = default;
			return !string.IsNullOrEmpty(value) &&
				value.EndsWith("Z", StringComparison.Ordinal) &&
				DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out timestamp) &&
				timestamp.Kind == DateTimeKind.Utc;
		}
	}

	public sealed class LearningActivityAggregate
	{
		public string Mode { get; }
		public string Outcome { get; }
		public int Count { get; }
		public long TotalSeconds { get; }

		internal LearningActivityAggregate(string mode, string outcome, int count, long totalSeconds)
		{
			Mode = mode;
			Outcome = outcome;
			Count = count;
			TotalSeconds = totalSeconds;
		}
	}

	public static class LearningDiagnostics
	{
		public static LearningActivityAggregate[] Aggregate(SkillProfile profile)
		{
			if (profile == null)
				throw new ArgumentNullException(nameof(profile));

			profile.Validate();
			var totals = new Dictionary<(string mode, string outcome), (int count, long seconds)>();
			foreach (var progress in profile.skills)
			{
				foreach (var evidence in progress.history)
				{
					var key = (mode: evidence.mode, outcome: evidence.result);
					if (totals.TryGetValue(key, out var total))
						totals[key] = (total.count + 1, total.seconds + evidence.durationSeconds);
					else
						totals.Add(key, (1, evidence.durationSeconds));
				}
			}

			return totals
				.Select(item => new LearningActivityAggregate(
					item.Key.mode,
					item.Key.outcome,
					item.Value.count,
					item.Value.seconds
				))
				.OrderBy(item => item.Mode, StringComparer.Ordinal)
				.ThenBy(item => item.Outcome, StringComparer.Ordinal)
				.ToArray();
		}

		public static string Format(SkillProfile profile)
		{
			var aggregates = Aggregate(profile);
			if (aggregates.Length == 0)
				return "none";

			return string.Join("; ", aggregates.Select(item =>
				$"{item.Mode}/{item.Outcome}:count={item.Count},seconds={item.TotalSeconds}"));
		}
	}
}