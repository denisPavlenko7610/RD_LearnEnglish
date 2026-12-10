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
	public sealed class AnswerEvaluationTests
	{
		[TestCase(AnswerOutcome.Correct, "answer.correct")]
		[TestCase(AnswerOutcome.MinorTypo, "answer.minor_typo")]
		[TestCase(AnswerOutcome.Incorrect, "answer.incorrect")]
		[TestCase(AnswerOutcome.NeedsSelfCheck, "answer.needs_self_check")]
		[TestCase(AnswerOutcome.Skipped, "answer.skipped")]
		[TestCase(AnswerOutcome.Unavailable, "answer.unavailable")]
		public void EveryOutcomeHasStableFeedbackAndEvidenceMetadata(AnswerOutcome outcome, string feedbackKey)
		{
			string errorCategory = outcome == AnswerOutcome.MinorTypo ? "spelling" : string.Empty;
			var evaluation = new AnswerEvaluation(
				outcome,
				EvidenceChannel.Writing,
				errorCategory: errorCategory
			);

			Assert.That(evaluation.Outcome, Is.EqualTo(outcome));
			Assert.That(evaluation.FeedbackKey, Is.EqualTo(feedbackKey));
			Assert.That(evaluation.ErrorCategory, Is.EqualTo(errorCategory));
			Assert.That(evaluation.EvidenceKind, Is.EqualTo(EvidenceChannel.Writing));
		}

		[Test]
		public void ExactEvaluationIsDeterministicAndDoesNotMutateAcceptedAnswers()
		{
			string[] acceptedAnswers = { "I'm ready.", "I am ready" };
			string[] snapshot = (string[])acceptedAnswers.Clone();

			var first = AnswerEvaluator.Evaluate(" I am ready! ", acceptedAnswers, EvidenceChannel.Writing);
			var second = AnswerEvaluator.Evaluate(" I am ready! ", acceptedAnswers, EvidenceChannel.Writing);

			Assert.That(first.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(first.FeedbackKey, Is.EqualTo(second.FeedbackKey));
			Assert.That(first.Outcome, Is.EqualTo(second.Outcome));
			Assert.That(first.CanonicalAnswer, Is.EqualTo("I'm ready."));
			Assert.That(first.MatchedAlternative, Is.EqualTo("I am ready"));
			Assert.That(first.ErrorCategory, Is.EqualTo(second.ErrorCategory));
			Assert.That(first.EvidenceKind, Is.EqualTo(second.EvidenceKind));
			Assert.That(acceptedAnswers, Is.EqualTo(snapshot));
		}

		[Test]
		public void UnlistedAnswerRemainsIncorrectInsteadOfUsingFuzzyMatching()
		{
			var evaluation = AnswerEvaluator.Evaluate("I am ready", new[] { "I'm ready" }, EvidenceChannel.Writing);
			var typedEvaluation = AnswerEvaluator.EvaluateTypedRecall("I am ready", new[] { "I'm ready" }, EvidenceChannel.Writing);

			Assert.That(evaluation.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
			Assert.That(typedEvaluation.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
			Assert.That(evaluation.MatchedAlternative, Is.Empty);
			Assert.That(evaluation.ErrorCategory, Is.Empty);
		}

		[Test]
		public void ExplicitContractionsAndAlternativePhrasesAreAcceptedWithoutExpansion()
		{
			var authoredContraction = AnswerEvaluator.Evaluate(
				"I'm Anna",
				new[] { "I'm Anna.", "My name is Anna.", "I am Anna." },
				EvidenceChannel.Writing
			);
			var authoredParaphrase = AnswerEvaluator.Evaluate(
				"My name is Anna",
				new[] { "I'm Anna.", "My name is Anna.", "I am Anna." },
				EvidenceChannel.Writing
			);
			var unlistedContraction = AnswerEvaluator.Evaluate(
				"I'm Anna",
				new[] { "I am Anna." },
				EvidenceChannel.Writing
			);

			Assert.That(authoredContraction.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(authoredContraction.MatchedAlternative, Is.EqualTo("I'm Anna."));
			Assert.That(authoredParaphrase.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(authoredParaphrase.MatchedAlternative, Is.EqualTo("My name is Anna."));
			Assert.That(unlistedContraction.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
		}

		[Test]
		public void TypedRecallFlagsOnlyOneUnambiguousLongWordEditAsMinorTypo()
		{
			var typo = AnswerEvaluator.EvaluateTypedRecall(
				"The meeting is tomorow",
				new[] { "The meeting is tomorrow" },
				EvidenceChannel.Writing
			);
			var ambiguous = AnswerEvaluator.EvaluateTypedRecall(
				"The tails are long",
				new[] { "The mails are long", "The nails are long" },
				EvidenceChannel.Writing
			);
			var contraction = AnswerEvaluator.EvaluateTypedRecall(
				"We were ready",
				new[] { "We're ready" },
				EvidenceChannel.Writing
			);
			var transposition = AnswerEvaluator.EvaluateTypedRecall(
				"We need the tomororw report",
				new[] { "We need the tomorrow report" },
				EvidenceChannel.Writing
			);
			var substitutionAndInsertion = AnswerEvaluator.EvaluateTypedRecall(
				"We need the tomorruwx report",
				new[] { "We need the tomorrow report" },
				EvidenceChannel.Writing
			);
			var shortWord = AnswerEvaluator.EvaluateTypedRecall(
				"The form is ready",
				new[] { "The firm is ready" },
				EvidenceChannel.Writing
			);
			var numeric = AnswerEvaluator.EvaluateTypedRecall(
				"We need 15 boxes tomorrow",
				new[] { "We need 50 boxes tomorrow" },
				EvidenceChannel.Writing
			);
			var internalPunctuation = AnswerEvaluator.EvaluateTypedRecall(
				"We need re-enter tomorrow",
				new[] { "We need reenter tomorrow" },
				EvidenceChannel.Writing
			);

			Assert.That(typo.Outcome, Is.EqualTo(AnswerOutcome.MinorTypo));
			Assert.That(typo.ErrorCategory, Is.EqualTo("spelling"));
			Assert.That(typo.MatchedAlternative, Is.Empty);
			Assert.That(ambiguous.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
			Assert.That(contraction.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
			Assert.That(transposition.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
			Assert.That(substitutionAndInsertion.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
			Assert.That(shortWord.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
			Assert.That(numeric.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
			Assert.That(internalPunctuation.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
		}

		[Test]
		public void UnknownOpenResponseRequestsSelfCheckInsteadOfIncorrect()
		{
			var evaluation = AnswerEvaluator.EvaluateOpenResponse(
				"That works for me",
				new[] { "Could we move it to the afternoon?" },
				EvidenceChannel.Writing
			);

			Assert.That(evaluation.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(evaluation.FeedbackKey, Is.EqualTo("answer.needs_self_check"));
		}

		[Test]
		public void OpenResponseAcceptsExactAuthoredIntentAlternativeButDoesNotScoreKeywords()
		{
			string[] answerModels = { "Could we move it to the afternoon?" };
			string[] intentAlternatives = { "Can we reschedule for this afternoon?" };
			var authoredAlternative = AnswerEvaluator.EvaluateOpenResponse(
				" can we reschedule for this afternoon! ",
				answerModels,
				intentAlternatives,
				EvidenceChannel.Writing
			);
			var keywordOnly = AnswerEvaluator.EvaluateOpenResponse(
				"afternoon",
				answerModels,
				intentAlternatives,
				EvidenceChannel.Writing
			);

			Assert.That(authoredAlternative.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(authoredAlternative.CanonicalAnswer, Is.EqualTo(answerModels[0]));
			Assert.That(authoredAlternative.MatchedAlternative, Is.EqualTo(intentAlternatives[0]));
			Assert.That(keywordOnly.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			Assert.That(keywordOnly.MatchedAlternative, Is.Empty);
			Assert.Throws<ArgumentException>(() => AnswerEvaluator.EvaluateOpenResponse(
				"answer",
				answerModels,
				new[] { " " },
				EvidenceChannel.Writing
			));
		}

		[Test]
		public void InvalidInputsAndEvidenceKindsAreRejected()
		{
			Assert.Throws<ArgumentException>(() =>
				AnswerEvaluator.Evaluate("hello", null, EvidenceChannel.Writing)
			);
			Assert.Throws<ArgumentException>(() =>
				AnswerEvaluator.Evaluate(" ", new[] { "hello" }, EvidenceChannel.Writing)
			);
			Assert.Throws<ArgumentException>(() =>
				AnswerEvaluator.Evaluate("hello", new[] { "hello" }, "Unknown")
			);
			Assert.Throws<ArgumentException>(() =>
				AnswerEvaluator.Evaluate("hello", new[] { "hello" }, string.Empty)
			);
		}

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

		[Test]
		public void ListeningAnswerWithoutPlayedAudioIsUnavailableAndDoesNotMutateProfile()
		{
			var curriculum = TestCurriculum.Create();
			var exercise = curriculum.units[0].exercises[0];
			exercise.speechText = "Hello";
			var session = new LessonSession(curriculum, new MemoryRepository(), new Profile());
			var now = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);
			session.Start(curriculum.units[0], now);

			Assert.That(session.Submit("hello", now), Is.False);
			Assert.That(session.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Unavailable));
			Assert.That(session.Profile.attempts, Is.Zero);

			session.RevealTranscript();
			Assert.That(session.Submit("hello", now), Is.True);
			Assert.That(session.Evaluation.EvidenceKind, Is.EqualTo(EvidenceChannel.Reading));
			Assert.That(session.Assisted, Is.True);
		}

		[Test]
		public void StartedListeningPlaybackUsesListeningEvidenceInsteadOfWriting()
		{
			var curriculum = TestCurriculum.Create();
			var exercise = curriculum.units[0].exercises[0];
			exercise.speechText = "Hello";
			var session = new LessonSession(curriculum, new MemoryRepository(), new Profile());
			var now = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);
			session.Start(curriculum.units[0], now);
			session.ReportListeningPlayback(exercise.id, AudioPlaybackResult.Started);

			Assert.That(session.Submit("hello", now), Is.True);
			Assert.That(session.Evaluation.EvidenceKind, Is.EqualTo(EvidenceChannel.Listening));
			Assert.That(session.Assisted, Is.False);
		}

		[Test]
		public void MatchingPromptWithoutPlaybackCannotRecordPairResult()
		{
			var curriculum = TestCurriculum.Create();
			var exercise = curriculum.units[0].exercises[0];
			exercise.speechText = "Hello";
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
			Assert.That(session.SubmitPairs(true, now), Is.False);
			Assert.That(session.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Unavailable));
			Assert.That(session.Profile.attempts, Is.Zero);
		}

		[Test]
		public void ColdRecallUsesTypedWritingEvidenceForARecordedListeningExercise()
		{
			var curriculum = TestCurriculum.Create();
			var unit = curriculum.units[0];
			var exercise = unit.exercises[0];
			exercise.recordingVoice = "en-test";
			exercise.speechText = "Hello";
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
			Assert.That(progress.failed, Is.True);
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