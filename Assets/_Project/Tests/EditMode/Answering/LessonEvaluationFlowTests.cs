using System;
using System.Collections;
using System.IO;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	[TestFixture]
	public sealed class LessonEvaluationFlowTests
	{
		[Test]
		public void LessonSessionKeepsEvaluationSeparateFromProfileMutation()
		{
			var curriculum = TestCurriculum.Create();
			var profile = new Profile();
			var now = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);
			var session = new LessonSession(curriculum, new MemoryRepository(), profile);

			session.Start(curriculum.units[0], now);

			Assert.That(session.Submit("hello", now), Is.True);
			Assert.That(session.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(session.Evaluation.EvidenceKind, Is.EqualTo(EvidenceChannel.Writing));
			Assert.That(profile.attempts, Is.Zero);
			Assert.That(session.Profile.attempts, Is.Zero);
		}

		[Test]
		public void SkipUsesSharedEvaluationWithoutRecordingAnAttempt()
		{
			var curriculum = TestCurriculum.Create();
			var session = new LessonSession(curriculum, new MemoryRepository(), new Profile());
			var now = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

			session.Start(curriculum.units[0], now);

			Assert.That(session.Skip(), Is.True);
			Assert.That(session.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Skipped));
			Assert.That(session.Profile.attempts, Is.Zero);
		}

		[UnityTest]
		public IEnumerator TranscriptAnswerUsesReadingEvidenceWithoutPlaybackOrReveal()
		{
			var curriculum = TestCurriculum.Create();
			var exercise = curriculum.units[0].exercises[0];
			exercise.transcript = "Hello";
			var session = new LessonSession(curriculum, new MemoryRepository(), new Profile());
			var now = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);
			session.Start(curriculum.units[0], now);

			Assert.That(session.Submit("hello", now), Is.True);
			Assert.That(session.Evaluation.EvidenceKind, Is.EqualTo(EvidenceChannel.Reading));
			Assert.That(session.Assisted, Is.False);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			Assert.That(session.Profile.items.Single().successes, Is.EqualTo(1));
			Assert.That(session.Profile.items.Single().recalls, Is.Zero);
		}

		[Test]
		public void TranscriptDoesNotRequireListeningPlayback()
		{
			var curriculum = TestCurriculum.Create();
			var exercise = curriculum.units[0].exercises[0];
			exercise.transcript = "Hello";
			var session = new LessonSession(curriculum, new MemoryRepository(), new Profile());
			var now = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);
			session.Start(curriculum.units[0], now);

			Assert.That(session.Submit("hello", now), Is.True);
			Assert.That(session.Evaluation.EvidenceKind, Is.EqualTo(EvidenceChannel.Reading));
			Assert.That(session.Assisted, Is.False);
		}

		[Test]
		public void TranscriptMatchingUsesReadingEvidenceWithoutPlayback()
		{
			var curriculum = TestCurriculum.Create();
			var exercise = curriculum.units[0].exercises[0];
			exercise.transcript = "Hello";
			exercise.pairs = new[]
			{
				new MatchPair { left = "hello", right = "привет" },
				new MatchPair { left = "goodbye", right = "до свидания" },
				new MatchPair { left = "please", right = "пожалуйста" }
			};
			var session = new LessonSession(curriculum, new MemoryRepository(), new Profile());
			var now = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);
			session.Start(curriculum.units[0], now);

			Assert.That(session.UsesPairs, Is.True);
			Assert.That(session.SubmitPairs(true, now), Is.True);
			Assert.That(session.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(session.Evaluation.EvidenceKind, Is.EqualTo(EvidenceChannel.Reading));
		}

		[Test]
		public void ColdRecallUsesTypedWritingEvidenceForATranscriptExercise()
		{
			var curriculum = TestCurriculum.Create();
			var unit = curriculum.units[0];
			var exercise = unit.exercises[0];
			exercise.transcript = "Hello";
			var now = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);
			var profile = LearningPolicy.Record(new Profile(), unit.id, exercise, true, false, now.AddDays(-1));
			var session = new LessonSession(curriculum, new MemoryRepository(), profile);

			session.StartColdRecall(exercise.id, now);

			Assert.That(session.Submit("hello", now), Is.True);
			Assert.That(session.Evaluation.EvidenceKind, Is.EqualTo(EvidenceChannel.Writing));
		}

		[UnityTest]
		public IEnumerator MinorTypoDoesNotAwardRecallOrSuccess()
		{
			var curriculum = TestCurriculum.Create();
			var repository = new MemoryRepository();
			var session = new LessonSession(curriculum, repository, new Profile());
			var now = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);
			session.Start(curriculum.units[0], now);

			Assert.That(session.Submit("helllo", now), Is.True);
			Assert.That(session.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.MinorTypo));
			Assert.That(session.Correct, Is.False);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			var progress = session.Profile.items.Single();
			Assert.That(session.Profile.attempts, Is.EqualTo(1));
			Assert.That(progress.failed, Is.False);
			Assert.That(progress.stage, Is.Zero);
			Assert.That(progress.dueTicks, Is.GreaterThan(0));
			Assert.That(progress.successes, Is.Zero);
			Assert.That(progress.recalls, Is.Zero);
		}

		[UnityTest]
		public IEnumerator UnknownDialogueResponseSelfChecksWithoutChangingProfileOrPlanOutcome()
		{
			var curriculum = TestCurriculum.Create();
			curriculum.units[0].exercises[0].dialogue = "Colleague: Could we reschedule?";
			var repository = new MemoryRepository { Fail = true };
			var profile = new Profile();
			var plan = SessionPlanner.Build(new SessionRequest
			{
				source = SessionPlanner.TodaySource,
				budget = 5,
				seed = 1,
				resumeUnitId = curriculum.units[0].id,
				maxRepairs = 0
			}, curriculum, profile, new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc));
			var session = new LessonSession(curriculum, repository, profile);
			var now = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);
			session.StartPlan(plan, now);

			Assert.That(session.Submit("That works for me", now), Is.True);
			Assert.That(session.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(session.Skipped, Is.False);
			Assert.That(session.CanDoConfirmed, Is.False);
			Assert.That(session.Profile.attempts, Is.Zero);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			Assert.Throws<IOException>(() => save.GetResult());
			Assert.That(session.State, Is.EqualTo(LessonSessionState.SaveError));
			Assert.That(session.Profile.attempts, Is.Zero);
			string attemptId = repository.SaveStates[0].checkpoint.attemptId;
			repository.Fail = false;
			var retry = session.PersistAsync().GetAwaiter();
			while (!retry.IsCompleted)
				yield return null;

			retry.GetResult();
			Assert.That(repository.Writes, Is.EqualTo(2));
			Assert.That(repository.Checkpoint.attemptId, Is.EqualTo(attemptId));
			repository.Checkpoint.Validate(curriculum);
			var inconsistentCheckpoint = repository.Checkpoint.Copy();
			inconsistentCheckpoint.outcomes[0].answerOutcome = nameof(AnswerOutcome.Correct);
			Assert.Throws<ArgumentException>(() => inconsistentCheckpoint.Validate(curriculum));
			var legacyCheckpoint = repository.Checkpoint.Copy();
			legacyCheckpoint.outcomes[0].answerOutcome = null;
			Assert.DoesNotThrow(() => legacyCheckpoint.Validate(curriculum));
			Assert.That(repository.Snapshot.attempts, Is.Zero);
			Assert.That(repository.Checkpoint.outcomes[0].correct, Is.False);
			Assert.That(repository.Checkpoint.outcomes[0].skipped, Is.False);
			Assert.That(repository.Checkpoint.outcomes[0].answerOutcome, Is.EqualTo(nameof(AnswerOutcome.NeedsSelfCheck)));
			Assert.That(repository.Checkpoint.plan.steps, Has.Length.EqualTo(1));
			var resumed = new LessonSession(curriculum, repository, repository.Snapshot);
			resumed.RestorePlan(repository.Checkpoint, now);
			Assert.That(resumed.PlanCompleted, Is.True);
			Assert.That(resumed.Profile.attempts, Is.Zero);

			var manualRepository = new MemoryRepository();
			var manualSession = new LessonSession(curriculum, manualRepository, new Profile());
			manualSession.Start(curriculum.units[0], now);
			Assert.That(manualSession.Submit("That works for me", now), Is.True);
			Assert.That(manualSession.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			var manualSave = manualSession.PersistAsync().GetAwaiter();
			while (!manualSave.IsCompleted)
				yield return null;

			manualSave.GetResult();
			Assert.That(manualRepository.Snapshot.attempts, Is.Zero);
		}
	}
}