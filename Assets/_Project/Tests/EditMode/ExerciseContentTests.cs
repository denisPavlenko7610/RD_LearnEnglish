using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class ExerciseContentTests : LearningTestBase
	{
		[Test]
		public void BusReferenceUnitHasEveryPartOfTheUnitTemplate()
		{
			var unit = _curriculum.units.Single(x => x.id == "a1.bus-stop");
			var cards = unit.exercises;
			Assert.That(unit.descriptors, Is.Not.Empty);
			Assert.That(unit.modelPhrase, Is.Not.Empty);
			Assert.That(cards.Count(x => !string.IsNullOrEmpty(x.transcript)), Is.GreaterThanOrEqualTo(2));
			Assert.That(cards.Count(x => x.transfer), Is.GreaterThanOrEqualTo(4));
			Assert.That(cards.Count(x => x.IsDialogue), Is.GreaterThanOrEqualTo(3));
			Assert.That(cards.Count(x => x.HasTokens), Is.GreaterThanOrEqualTo(2));
			Assert.That(cards.Count(x => !string.IsNullOrEmpty(x.vocabularyTerm)), Is.GreaterThanOrEqualTo(11));
			Assert.That(cards.Count(x => string.IsNullOrEmpty(x.vocabularyTerm)), Is.GreaterThanOrEqualTo(24));
			Assert.That(
				cards.Take(8).Select(x => x.id),
				Is.EqualTo(Enumerable.Range(1, 8).Select(i => $"a1.bus-stop.{i:00}"))
			);
		}

		[Test]
		public void A1AssembliesCarryDistractorTilesThatAreNotPartOfAnAcceptedAnswer()
		{
			_curriculum.Validate();
			var assemblies = _curriculum.units.Where(x => x.level == "A1").SelectMany(x => x.exercises)
				.Where(x => x.HasTokens).ToArray();
			Assert.That(assemblies.Length, Is.GreaterThanOrEqualTo(70));
			Assert.That(assemblies.All(x => x.HasDistractors && x.tokens.Length + x.distractors.Length <= Exercise.MaxTiles),
				Is.True);
			var card = assemblies[0];
			string[] authored = card.distractors;
			card.distractors = new[] { card.tokens[0] };
			Assert.Throws<System.ArgumentException>(() => _curriculum.Validate());
			card.distractors = new[] { "xa", "xb", "xc" };
			Assert.Throws<System.ArgumentException>(() => _curriculum.Validate());
			card.distractors = authored;
			Card.distractors = new[] { "xa" };
			Assert.Throws<System.ArgumentException>(() => _curriculum.Validate());
		}

		[Test]
		public void EveryA1UnitHasOneMatchingCardBuiltFromItsOwnVocabulary()
		{
			_curriculum.Validate();
			foreach (var unit in _curriculum.units.Where(x => x.level == "A1"))
			{
				var matching = unit.exercises.Single(x => x.HasPairs);
				Assert.That(matching.stage, Is.EqualTo(LessonStage.Recognise), unit.id);
				foreach (var pair in matching.pairs)
					Assert.That(unit.exercises.Any(x => x.vocabularyTerm == pair.left && x.vocabularyMeaning == pair.right),
						Is.True, matching.id);
			}
			var first = First.exercises.Single(x => x.HasPairs);
			var misplaced = new[] { new MatchPair { left = "a", right = "б" }, first.pairs[1], first.pairs[2] };
			var kept = first.pairs;
			first.pairs = misplaced;
			Assert.Throws<System.ArgumentException>(() => _curriculum.Validate());
			first.pairs = kept.Take(2).ToArray();
			Assert.Throws<System.ArgumentException>(() => _curriculum.Validate());
			first.pairs = kept;
			_curriculum.Validate();
		}

		[Test]
		public void MatchingCardIsGuidedOnFirstShowingAndRecordsAMistakeWhenAPairWasWrong()
		{
			var matching = First.exercises.Single(x => x.HasPairs);
			var profile = new Profile();
			foreach (var card in First.exercises.Where(x => x != matching))
				profile = LearningPolicy.Record(profile, First.id, card, true, false, _now, false);
			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);
			session.Start(First, _now);
			Assert.That(session.Current, Is.SameAs(matching));
			Assert.That(session.UsesPairs, Is.True);
			Assert.That(session.UsesChoices, Is.False);
			Assert.That(session.SubmitPairs(false, _now), Is.True);
			Assert.That(session.Correct, Is.False);
			Assert.That(session.SubmitPairs(true, _now), Is.False);
			var clean = new LessonSession(_curriculum, new MemoryRepository(), profile);
			clean.Start(First, _now);
			Assert.That(clean.SubmitPairs(true, _now), Is.True);
			Assert.That(clean.Correct, Is.True);
			var seen = LearningPolicy.Record(profile, First.id, matching, true, false, _now, false);
			Assert.That(seen.items.Single(x => x.id == matching.id).recalls, Is.Zero);
		}
	}
}