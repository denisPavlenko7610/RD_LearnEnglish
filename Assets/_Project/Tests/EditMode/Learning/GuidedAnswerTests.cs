using System.Collections;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class GuidedAnswerTests : LearningTestBase
	{
		protected override bool SharesCurriculum => true;

		[Test]
		public void FailedOrAssistedVocabularyKeepsChoicesUntilAnUnassistedSuccess()
		{
			var unit = First;
			var card = unit.exercises.First(x => !string.IsNullOrEmpty(x.vocabularyTerm));
			var failed = LearningPolicy.Record(new Profile(), unit.id, card, false, false, _now, false);
			var retry = new LessonSession(_curriculum, new MemoryRepository(), failed);
			retry.StartVocabulary(card.id, _now);
			Assert.That(retry.UsesChoices, Is.True);

			var assisted = LearningPolicy.Record(failed, unit.id, card, true, true, _now);
			var assistedRetry = new LessonSession(_curriculum, new MemoryRepository(), assisted);
			assistedRetry.StartVocabulary(card.id, _now);
			Assert.That(assistedRetry.UsesChoices, Is.True);

			var recognized = LearningPolicy.Record(failed, unit.id, card, true, false, _now, false);
			var recall = new LessonSession(_curriculum, new MemoryRepository(), recognized);
			recall.StartVocabulary(card.id, _now);
			Assert.That(recall.UsesChoices, Is.False);
		}

		[UnityTest]
		public IEnumerator FailedAssemblyAndPairsStayGuidedUntilAnUnassistedSuccess()
		{
			var unit = First;
			var guidedCards = new[]
			{
				unit.exercises.First(x => x.HasTokens),
				unit.exercises.First(x => x.HasPairs)
			};
			foreach (var card in guidedCards)
			{
				var failed = LearningPolicy.Record(new Profile(), unit.id, card, false, false, _now, false);
				foreach (var other in unit.exercises.Where(x => x != card).Take(LearningPolicy.MistakeSpacing))
					failed = LearningPolicy.Record(failed, unit.id, other, true, false, _now, false);

				var session = new LessonSession(_curriculum, new MemoryRepository(), failed);
				session.Start(unit, _now);
				Assert.That(session.Current, Is.SameAs(card));
				Assert.That(session.UsesAssembly, Is.EqualTo(card.HasTokens));
				Assert.That(session.UsesPairs, Is.EqualTo(card.HasPairs));
				bool submitted = card.HasPairs
					? session.SubmitPairs(true, _now)
					: session.Submit(card.answers[0], _now);
				Assert.That(submitted, Is.True);

				var save = session.PersistAsync().GetAwaiter();
				while (!save.IsCompleted)
					yield return null;
				save.GetResult();

				var recovered = session.Profile;
				foreach (var other in unit.exercises.Where(x => x != card))
					recovered = LearningPolicy.Record(recovered, unit.id, other, true, false, _now, false);

				var recall = new LessonSession(_curriculum, new MemoryRepository(), recovered);
				recall.Start(unit, _now);
				Assert.That(recall.Current, Is.SameAs(card));
				Assert.That(recall.UsesAssembly, Is.False);
				Assert.That(recall.UsesPairs, Is.False);
			}
		}
	}
}