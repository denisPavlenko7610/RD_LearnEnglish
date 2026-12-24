using System;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class LearningDiagnosticsTests
	{
		private const string SkillId = "sense:issue.problem";
		private const string OtherSkillId = "intent:ask_clarification";
		private const string Utc = "2026-12-09T12:00:00.0000000Z";

		[Test]
		public void AggregateRejectsNullProfile()
		{
			var exception = Assert.Throws<ArgumentNullException>(() => LearningDiagnostics.Aggregate(null));

			Assert.That(exception.ParamName, Is.EqualTo("profile"));
		}

		[Test]
		public void AggregateGroupsHistoryByModeAndOutcomeAndSumsCountsAndSeconds()
		{
			var profile = new SkillProfile
			{
				skills =
				{
					new SkillProgress
					{
						skillId = SkillId,
						history =
						{
							CreateEvidence("attempt-001", SkillId, ExerciseMode.Recognition, AttemptOutcome.Correct, 4),
							CreateEvidence("attempt-002", SkillId, ExerciseMode.TypedRecall, AttemptOutcome.Incorrect, 5),
							CreateEvidence("attempt-003", SkillId, ExerciseMode.Recognition, AttemptOutcome.Correct, 7)
						},
						lastOutcome = AttemptOutcome.Correct
					},
					new SkillProgress
					{
						skillId = OtherSkillId,
						history =
						{
							CreateEvidence("attempt-004", OtherSkillId, ExerciseMode.TypedRecall, AttemptOutcome.Incorrect, 2)
						},
						lastOutcome = AttemptOutcome.Incorrect
					}
				}
			};

			LearningActivityAggregate[] aggregates = LearningDiagnostics.Aggregate(profile);

			Assert.That(aggregates, Has.Length.EqualTo(2));
			Assert.That(aggregates[0].Mode, Is.EqualTo(ExerciseMode.Recognition));
			Assert.That(aggregates[0].Outcome, Is.EqualTo(AttemptOutcome.Correct));
			Assert.That(aggregates[0].Count, Is.EqualTo(2));
			Assert.That(aggregates[0].TotalSeconds, Is.EqualTo(11));
			Assert.That(aggregates[1].Mode, Is.EqualTo(ExerciseMode.TypedRecall));
			Assert.That(aggregates[1].Outcome, Is.EqualTo(AttemptOutcome.Incorrect));
			Assert.That(aggregates[1].Count, Is.EqualTo(2));
			Assert.That(aggregates[1].TotalSeconds, Is.EqualTo(7));
		}

		[Test]
		public void AggregateReturnsEmptyForProfileWithoutSkills()
		{
			Assert.That(LearningDiagnostics.Aggregate(new SkillProfile()), Is.Empty);
		}

		private static AttemptEvidence CreateEvidence(
			string attemptId,
			string skillId,
			string mode,
			string outcome,
			int durationSeconds
		)
		{
			return new AttemptEvidence
			{
				attemptId = attemptId,
				sessionId = "session-" + attemptId,
				variantId = "variant-" + attemptId,
				skillId = skillId,
				mode = mode,
				channel = mode == ExerciseMode.Recognition ? EvidenceChannel.Choice : EvidenceChannel.Writing,
				result = outcome,
				utc = Utc,
				durationSeconds = durationSeconds
			};
		}
	}
}