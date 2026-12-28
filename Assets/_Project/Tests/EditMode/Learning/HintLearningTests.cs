using System.Collections;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class HintLearningTests : LearningTestBase
	{
		protected override bool SharesCurriculum => true;

		[UnityTest]
		public IEnumerator HintLadderMarksResponseAssistedBeforeEveryRungAndStopsAfterModel()
		{
			var session = new LessonSession(_curriculum, new MemoryRepository(), new Profile());
			session.StartManualPractice(First, _now);

			for (int rung = 1; rung <= 4; rung++)
			{
				Assert.That(session.RevealNextHint(), Is.EqualTo(rung));
				Assert.That(session.Assisted, Is.True);
				Assert.That(session.HintRung, Is.EqualTo(rung));
			}

			Assert.That(session.RevealNextHint(), Is.EqualTo(4));
			Assert.That(session.Submit(session.Current.answers[0], _now), Is.True);
			Assert.That(session.Correct, Is.True);
			Assert.That(session.CanDoConfirmed, Is.False);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			var progress = session.Profile.items.Single(x => x.id == session.Current.id);
			Assert.That(progress.successes, Is.Zero);
			Assert.That(progress.recalls, Is.Zero);
			Assert.That(session.RevealNextHint(), Is.Zero);
			Assert.That(session.HintRung, Is.EqualTo(4));
		}
	}
}