using System.Collections;
using System.IO;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class TestInfrastructureTests
	{
		[UnityTest]
		public IEnumerator MinimalCurriculumPersistsSuccessfulAnswer()
		{
			var curriculum = TestCurriculum.Create();
			var repository = new MemoryRepository();
			var session = new LessonSession(curriculum, repository, new Profile());
			var unit = curriculum.units[0];
			session.Start(unit, TestClock.UtcNow);

			Assert.That(session.Submit("hello", TestClock.UtcNow), Is.True);
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			Assert.That(session.Profile.attempts, Is.EqualTo(1));
			Assert.That(repository.Snapshot.items, Has.Count.EqualTo(1));
			Assert.That(repository.Writes, Is.EqualTo(1));
		}

		[UnityTest]
		public IEnumerator MinimalCurriculumRetainsPendingAnswerWhenRepositoryFails()
		{
			var curriculum = TestCurriculum.Create();
			var repository = new MemoryRepository { Fail = true };
			var session = new LessonSession(curriculum, repository, new Profile());
			session.Start(curriculum.units[0], TestClock.UtcNow);

			Assert.That(session.Submit("hello", TestClock.UtcNow), Is.True);
			var failed = session.PersistAsync().GetAwaiter();
			while (!failed.IsCompleted)
				yield return null;

			Assert.Throws<IOException>(() => failed.GetResult());
			Assert.That(session.HasPendingSave, Is.True);
			Assert.That(session.Profile.attempts, Is.Zero);
			Assert.That(repository.Snapshot, Is.Null);
		}
	}
}