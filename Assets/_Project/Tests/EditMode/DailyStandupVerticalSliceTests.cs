using System;
using System.Collections;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class DailyStandupVerticalSliceTests
	{
		[UnityTest]
		public IEnumerator DailyStandupSessionSavesReadingEvidenceAndResumesAtRecall()
		{
			var curriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var unit = curriculum.units.Single(item => item.id == "b1.daily-standup");
			var repository = new MemoryRepository();
			var session = new LessonSession(curriculum, repository, new Profile());
			var now = new DateTime(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);
			session.StartPlan(CreatePlan(unit, now), now);

			Assert.That(session.Current.id, Is.EqualTo("b1.daily-standup.choice"));
			Assert.That(session.Submit("Tested the build", now), Is.True);
			Assert.That(session.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Incorrect));
			yield return Persist(session);
			session.Next(now);

			Assert.That(session.Current.id, Is.EqualTo("b1.daily-standup.assembly"));
			Assert.That(session.Submit("I haven't tested the build yet.", now), Is.True);
			Assert.That(session.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			yield return Persist(session);
			session.Next(now);

			Assert.That(session.Current.id, Is.EqualTo("b1.daily-standup.past-simple-choice"));
			Assert.That(session.Submit("I fixed it yesterday.", now), Is.True);
			Assert.That(session.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			yield return Persist(session);
			session.Next(now);

			var reading = session.Current;
			Assert.That(reading.id, Is.EqualTo("b1.daily-standup.listening"));
			Assert.That(reading.HasTranscript, Is.True);
			Assert.That(session.Submit("sent it", now), Is.True);
			Assert.That(session.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(session.Evaluation.EvidenceKind, Is.EqualTo(EvidenceChannel.Reading));
			yield return Persist(session);
			session.Next(now);

			var checkpoint = repository.Checkpoint.Copy();
			Assert.That(checkpoint.cursor, Is.EqualTo(4));
			Assert.That(checkpoint.outcomes, Has.Length.EqualTo(4));
			var resumed = new LessonSession(curriculum, repository, repository.Snapshot, checkpoint)
			{
				PrefersTyping = true
			};
			resumed.RestorePlan(checkpoint, now);

			Assert.That(resumed.Current.id, Is.EqualTo("b1.daily-standup.recall"));
			Assert.That(resumed.Submit("I've fixed the problem, but I haven't tested the build yet.", now), Is.True);
			Assert.That(resumed.CanDoConfirmed, Is.True);
			yield return Persist(resumed);
			resumed.CompleteLesson();
			Assert.That(resumed.State, Is.EqualTo(LessonSessionState.Completed));
		}

		private static SessionPlan CreatePlan(Unit unit, DateTime now)
		{
			return new SessionPlan
			{
				id = "plan.daily-standup.vertical-slice",
				source = SessionPlanner.TodaySource,
				resumeUnitId = unit.id,
				budget = 5,
				seed = 59,
				steps = unit.exercises.Select(exercise => new SessionStep
				{
					unitId = unit.id,
					exerciseId = exercise.id,
					estimatedSeconds = 30
				}).ToArray(),
				maxRepairs = 0,
				plannedUtc = now.ToString("O"),
				contentVersion = SessionPlanner.ContentVersion
			};
		}

		private static IEnumerator Persist(LessonSession session)
		{
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
		}
	}
}