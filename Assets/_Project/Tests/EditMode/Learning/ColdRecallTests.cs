using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class ColdRecallTests : LearningTestBase
	{
		protected override bool SharesCurriculum => true;

		[Test]
		public void ColdRecallRequiresAnAttemptedExerciseAndAnExitedSession()
		{
			var candidate = _curriculum.Exercises.First(x =>
				x.options.Length > 0 || x.HasTokens || x.HasPairs
			);
			var session = new LessonSession(_curriculum, new MemoryRepository(), new Profile());
			Assert.Throws<System.ArgumentException>(() => session.StartColdRecall(candidate.id, _now));
			session.StartManualPractice(First, _now);
			Assert.Throws<System.InvalidOperationException>(() => session.StartColdRecall(candidate.id, _now));
			Assert.That(session.Current, Is.Not.Null);
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Presenting));
		}

		[UnityTest]
		public System.Collections.IEnumerator ColdRecallUsesTypedIndependentEvidenceOnlyAfterTheAnswer()
		{
			var candidate = _curriculum.Exercises.First(x =>
				x.options.Length > 0 || x.HasTokens || x.HasPairs
			);
			var unit = _curriculum.UnitFor(candidate.id);
			var profile = LearningPolicy.Record(new Profile(), unit.id, candidate, true, false, _now.AddDays(-2));
			var previous = profile.items.Single(x => x.id == candidate.id).Copy();
			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);

			session.StartColdRecall(candidate.id, _now);

			Assert.That(session.IsColdRecall, Is.True);
			Assert.That(session.UsesChoices || session.UsesAssembly || session.UsesPairs, Is.False);
			Assert.That(session.Assisted, Is.False);
			Assert.That(session.Profile.attempts, Is.EqualTo(profile.attempts));
			Assert.That(session.Submit(candidate.answers[0], _now), Is.True);
			Assert.That(session.CanDoConfirmed, Is.False);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			var result = session.Profile.items.Single(x => x.id == candidate.id);
			Assert.That(result.successes, Is.EqualTo(previous.successes + 1));
			Assert.That(result.recalls, Is.EqualTo(previous.recalls + 1));
			Assert.That(session.Profile.attempts, Is.EqualTo(profile.attempts + 1));
		}
	}
}