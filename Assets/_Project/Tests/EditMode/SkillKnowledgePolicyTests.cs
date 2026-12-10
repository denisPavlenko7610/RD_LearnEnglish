using System;
using System.Globalization;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class SkillKnowledgePolicyTests
	{
		private const string SkillId = "sense:issue.problem";
		private static readonly DateTime StartUtc = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

		[Test]
		public void ExposureAndIncorrectAnswersStayNewUntilAnUnassistedChoiceIsCorrect()
		{
			var progress = ReviewPolicy.Apply(
				null,
				CreateAttempt("exposed", AttemptOutcome.Exposed, EvidenceChannel.Viewing, StartUtc, "work.status")
			);
			Assert.That(Assess(progress, StartUtc).Status, Is.EqualTo(SkillKnowledgeStatus.New));

			progress = ReviewPolicy.Apply(
				progress,
				CreateAttempt("incorrect", AttemptOutcome.Incorrect, EvidenceChannel.Writing, StartUtc, "work.status")
			);
			Assert.That(Assess(progress, StartUtc).Status, Is.EqualTo(SkillKnowledgeStatus.New));

			progress = ReviewPolicy.Apply(
				progress,
				CreateAttempt("choice", AttemptOutcome.Correct, EvidenceChannel.Choice, StartUtc, "work.status")
			);
			Assert.That(Assess(progress, StartUtc).Status, Is.EqualTo(SkillKnowledgeStatus.Familiar));
			Assert.That(progress.independentCount, Is.Zero);
		}

		[Test]
		public void MatchingCanEstablishFamiliarButNotIndependentRecall()
		{
			var attempt = CreateAttempt("matching", AttemptOutcome.Correct, EvidenceChannel.Matching, StartUtc, "work.status");
			attempt.mode = ExerciseMode.Matching;
			var progress = ReviewPolicy.Apply(null, attempt);

			Assert.That(Assess(progress, StartUtc).Status, Is.EqualTo(SkillKnowledgeStatus.Familiar));
			Assert.That(progress.recognitionCount, Is.EqualTo(1));
			Assert.That(progress.independentCount, Is.Zero);
			Assert.That(progress.stage, Is.Zero);
		}

		[Test]
		public void AssemblyAssistedRecallAndSelfReportDoNotEstablishIndependentRecall()
		{
			var progress = ReviewPolicy.Apply(
				null,
				CreateAttempt("assembly", AttemptOutcome.Correct, EvidenceChannel.Assembly, StartUtc, "work.status")
			);
			Assert.That(Assess(progress, StartUtc).Status, Is.EqualTo(SkillKnowledgeStatus.New));

			progress = ReviewPolicy.Apply(
				progress,
				CreateAttempt("assisted", AttemptOutcome.Correct, EvidenceChannel.Writing, StartUtc.AddDays(1), "work.status", assisted: true)
			);
			Assert.That(Assess(progress, StartUtc.AddDays(1)).Status, Is.EqualTo(SkillKnowledgeStatus.New));

			var selfReport = CreateAttempt(
				"self-reported",
				AttemptOutcome.SelfReported,
				EvidenceChannel.SelfReported,
				StartUtc.AddDays(2),
				"work.status"
			);
			selfReport.mode = ExerciseMode.SelfCheck;
			progress = ReviewPolicy.Apply(progress, selfReport);
			Assert.That(Assess(progress, StartUtc.AddDays(2)).Status, Is.EqualTo(SkillKnowledgeStatus.New));
			Assert.That(progress.independentCount, Is.Zero);
		}

		[Test]
		public void UnassistedWritingAndListeningAreTheOnlyIndependentRecallChannels()
		{
			var writing = ReviewPolicy.Apply(
				null,
				CreateAttempt("writing", AttemptOutcome.Correct, EvidenceChannel.Writing, StartUtc, "work.status")
			);
			var listening = ReviewPolicy.Apply(
				null,
				CreateAttempt("listening", AttemptOutcome.Correct, EvidenceChannel.Listening, StartUtc, "travel.booking")
			);

			Assert.That(Assess(writing, StartUtc).Status, Is.EqualTo(SkillKnowledgeStatus.Recalled));
			Assert.That(Assess(listening, StartUtc).Status, Is.EqualTo(SkillKnowledgeStatus.Recalled));
		}

		[Test]
		public void RetainedRequiresTwoDifferentUtcDatesAndAtLeastSevenElapsedDays()
		{
			var progress = ApplyWriting(null, "first", StartUtc, "work.status");
			progress = ApplyWriting(progress, "same-day", StartUtc.AddHours(8), "work.status");
			Assert.That(Assess(progress, StartUtc.AddHours(8)).Status, Is.EqualTo(SkillKnowledgeStatus.Recalled));

			progress = ApplyWriting(progress, "before-seven-days", StartUtc.AddDays(6).AddHours(23), "work.status");
			Assert.That(Assess(progress, StartUtc.AddDays(6).AddHours(23)).Status, Is.EqualTo(SkillKnowledgeStatus.Recalled));

			progress = ApplyWriting(progress, "seven-days", StartUtc.AddDays(7), "work.status");
			Assert.That(Assess(progress, StartUtc.AddDays(7)).Status, Is.EqualTo(SkillKnowledgeStatus.Retained));
		}

		[Test]
		public void AppliedRequiresRetainedEvidenceAndAnIndependentNewContext()
		{
			var progress = ApplyWriting(null, "first", StartUtc, "work.status");
			Assert.That(Assess(progress, StartUtc).Status, Is.EqualTo(SkillKnowledgeStatus.Recalled));

			progress = ApplyWriting(progress, "delayed-transfer", StartUtc.AddDays(7), "travel.booking");
			Assert.That(progress.history[^1].isTransfer, Is.True);
			Assert.That(progress.distinctContextCount, Is.EqualTo(2));
			Assert.That(progress.contextHistoryComplete, Is.True);
			Assert.That(progress.contextIds, Is.EquivalentTo(new[] { "work.status", "travel.booking" }));
			Assert.That(Assess(progress, StartUtc.AddDays(7)).Status, Is.EqualTo(SkillKnowledgeStatus.Applied));

			var restored = JsonUtility.FromJson<SkillProgress>(JsonUtility.ToJson(progress));
			restored.Validate();
			Assert.That(restored.contextIds, Is.EquivalentTo(progress.contextIds));
			Assert.That(Assess(restored, StartUtc.AddDays(7)).Status, Is.EqualTo(SkillKnowledgeStatus.Applied));
		}

		[Test]
		public void RepeatingAPreviouslyUsedContextDoesNotCountAsTransfer()
		{
			var progress = ApplyWriting(null, "first", StartUtc, "work.status");
			var repeatedAttempt = CreateAttempt(
				"same-context-later",
				AttemptOutcome.Correct,
				EvidenceChannel.Writing,
				StartUtc.AddDays(7),
				"work.status"
			);
			repeatedAttempt.isTransfer = true;
			progress = ReviewPolicy.Apply(progress, repeatedAttempt);

			Assert.That(progress.history[^1].isTransfer, Is.False);
			Assert.That(progress.distinctContextCount, Is.EqualTo(1));
			Assert.That(Assess(progress, StartUtc.AddDays(7)).Status, Is.EqualTo(SkillKnowledgeStatus.Retained));
		}

		[Test]
		public void PreviouslyTrackedDistinctContextAggregateSupportsAppliedWithoutFullContextList()
		{
			var legacyProgress = new SkillProgress
			{
				skillId = SkillId,
				independentCount = 2,
				firstIndependentUtc = FormatUtc(StartUtc),
				lastIndependentUtc = FormatUtc(StartUtc.AddDays(7)),
				lastContextId = "travel.booking",
				distinctContextCount = 2
			};

			Assert.That(legacyProgress.contextHistoryComplete, Is.False);
			Assert.That(Assess(legacyProgress, StartUtc.AddDays(8)).Status, Is.EqualTo(SkillKnowledgeStatus.Applied));
		}

		[Test]
		public void ChoiceInANewContextDoesNotCreateTransferOrAppliedStatus()
		{
			var progress = ApplyWriting(null, "first", StartUtc, "work.status");
			progress = ReviewPolicy.Apply(
				progress,
				CreateAttempt("choice-new-context", AttemptOutcome.Correct, EvidenceChannel.Choice, StartUtc.AddDays(8), "travel.booking")
			);

			Assert.That(progress.history[^1].isTransfer, Is.False);
			Assert.That(progress.distinctContextCount, Is.EqualTo(1));
			Assert.That(Assess(progress, StartUtc.AddDays(8)).Status, Is.EqualTo(SkillKnowledgeStatus.Recalled));
		}

		[Test]
		public void NeedsRefreshIsSeparateAndDoesNotEraseKnowledgeStatusOrEvidence()
		{
			var progress = ApplyWriting(null, "first", StartUtc, "work.status");
			progress = ApplyWriting(progress, "delayed", StartUtc.AddDays(7), "travel.booking");
			var historyCount = progress.history.Count;
			var assessment = Assess(progress, StartUtc.AddDays(10));

			Assert.That(assessment.Status, Is.EqualTo(SkillKnowledgeStatus.Applied));
			Assert.That(assessment.NeedsRefresh, Is.True);
			Assert.That(progress.history.Count, Is.EqualTo(historyCount));
			Assert.That(progress.independentCount, Is.EqualTo(2));
		}

		[Test]
		public void AssessmentRejectsNullProgressAndNonUtcTime()
		{
			Assert.Throws<ArgumentNullException>(() => SkillKnowledgePolicy.Assess(null, StartUtc));
			Assert.Throws<ArgumentException>(() => SkillKnowledgePolicy.Assess(
				new SkillProgress { skillId = SkillId },
				DateTime.SpecifyKind(StartUtc, DateTimeKind.Local)
			));
		}

		private static SkillKnowledgeAssessment Assess(SkillProgress progress, DateTime utcNow) =>
			SkillKnowledgePolicy.Assess(progress, utcNow);

		private static SkillProgress ApplyWriting(SkillProgress progress, string attemptId, DateTime utc, string contextId) =>
			ReviewPolicy.Apply(progress, CreateAttempt(attemptId, AttemptOutcome.Correct, EvidenceChannel.Writing, utc, contextId));

		private static AttemptEvidence CreateAttempt(
			string attemptId,
			string result,
			string channel,
			DateTime utc,
			string contextId,
			bool assisted = false
		) => new()
		{
			attemptId = attemptId,
			sessionId = "session-001",
			variantId = "b1.work.status.recall.v1",
			skillId = SkillId,
			contextId = contextId,
			mode = ExerciseMode.TypedRecall,
			channel = channel,
			result = result,
			assisted = assisted,
			utc = utc.ToString("O", CultureInfo.InvariantCulture),
			durationSeconds = 12
		};

		private static string FormatUtc(DateTime utc) => utc.ToString("O", CultureInfo.InvariantCulture);
	}
}