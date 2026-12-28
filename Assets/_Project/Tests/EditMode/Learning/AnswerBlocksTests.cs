using System.Collections;
using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class AnswerBlocksTests : LearningTestBase
	{
		protected override bool SharesCurriculum => true;

		private static bool IsTyped(Exercise card) => card.options.Length == 0 && !card.HasTokens && !card.HasPairs;

		private Exercise GapCard(string level) => _curriculum.units.Where(unit => unit.level == level)
			.SelectMany(unit => unit.exercises)
			.First(card => IsTyped(card) && !card.IsOpenResponse && !card.HasTranscript &&
				AnswerBlocks.For(_curriculum, _curriculum.UnitFor(card.id), card) != null);

		private LessonSession Open(Exercise card, Profile profile)
		{
			var plan = new SessionPlan
			{
				source = SessionPlanner.TodaySource,
				contentVersion = SessionPlanner.ContentVersion,
				budget = 5,
				steps = new[] { new SessionStep { unitId = _curriculum.UnitFor(card.id).id, exerciseId = card.id } }
			};
			var session = new LessonSession(_curriculum, new MemoryRepository(), profile);
			session.StartPlan(plan, _now);
			return session;
		}

		private Profile Practised(Exercise card, int successes, bool wholeTopic)
		{
			var unit = _curriculum.UnitFor(card.id);
			var profile = new Profile();
			foreach (var other in unit.exercises.Where(other => wholeTopic && other != card))
				profile = LearningPolicy.Record(profile, unit.id, other, true, false, _now);
			for (int index = 0; index < successes; index++)
				profile = LearningPolicy.Record(profile, unit.id, card, true, false, _now, false);
			return profile;
		}

		[Test]
		public void EveryBlockSetBuildsAnAcceptedAnswerAndHasNoCorrectDistractor()
		{
			var problems = new List<string>();
			foreach (var unit in _curriculum.units)
			{
				foreach (var card in unit.exercises)
				{
					var blocks = AnswerBlocks.For(_curriculum, unit, card);
					if (blocks == null)
						continue;

					var accepted = card.answers.SelectMany(AnswerMatcher.Words).ToHashSet();
					if (!AnswerMatcher.Matches(string.Join(" ", blocks.Words), card.answers) ||
						blocks.All.Length > Exercise.MaxTiles || blocks.All.Any(string.IsNullOrWhiteSpace) ||
						(blocks.Words.Length == 1 && blocks.Distractors.Length == 0) ||
						blocks.Distractors.Any(word => accepted.Contains(AnswerMatcher.Word(word))) ||
						blocks.Distractors.Select(AnswerMatcher.Word).Distinct().Count() != blocks.Distractors.Length)
						problems.Add(card.id + ": " + string.Join(" | ", blocks.All));
				}
			}

			Assert.That(problems, Is.Empty);
		}

		[Test]
		public void BasicLevelsRarelyLackBlocks()
		{
			var cards = _curriculum.units.Where(unit => AnswerInputPolicy.IsBasicLevel(unit.level))
				.SelectMany(unit => unit.exercises.Where(IsTyped).Select(card => (unit, card))).ToArray();
			string[] missing = cards.Where(entry => AnswerBlocks.For(_curriculum, entry.unit, entry.card) == null)
				.Select(entry => entry.card.id).ToArray();
			Assert.That(missing.Length, Is.LessThanOrEqualTo(cards.Length / 50), string.Join(", ", missing));
		}

		[TestCase("A1", 0, false, true)]
		[TestCase("A1", 2, false, true)]
		[TestCase("A2", 1, true, true)]
		[TestCase("A2", 2, true, false)]
		[TestCase("A2", 3, true, true)]
		[TestCase("B1", 0, false, true)]
		[TestCase("B1", 1, false, false)]
		[TestCase("B2", 1, false, false)]
		public void LevelAndPracticeDecideBetweenBlocksAndTyping(string level, int successes, bool wholeTopic, bool blocks)
		{
			var card = GapCard(level);
			var session = Open(card, Practised(card, successes, wholeTopic));
			Assert.That(session.UsesBlocks, Is.EqualTo(blocks));
			Assert.That(session.CanSwitchInput, Is.True);
		}

		[Test]
		public void MistakeBringsBlocksBackAboveBasicLevels()
		{
			var card = GapCard("B1");
			var unit = _curriculum.UnitFor(card.id);
			var profile = LearningPolicy.Record(Practised(card, 2, false), unit.id, card, false, false, _now);
			Assert.That(Open(card, profile).UsesBlocks, Is.True);
		}

		[Test]
		public void OpenWritingAboveBasicLevelsStartsWithTyping()
		{
			var card = _curriculum.units.Where(unit => unit.level == "B1").SelectMany(unit => unit.exercises)
				.First(exercise => exercise.openResponse);
			var session = Open(card, new Profile());
			Assert.That(session.UsesBlocks, Is.False);
			Assert.That(session.SwitchInput(), Is.True);
			Assert.That(session.UsesBlocks, Is.True);
		}

		[UnityTest]
		public IEnumerator BlocksRecordSupportedPracticeAndNotRecall()
		{
			var card = GapCard("A1");
			var session = Open(card, new Profile());
			Assert.That(session.Submit(string.Join(" ", session.Blocks.Words), _now), Is.True);
			Assert.That(session.Correct, Is.True);
			Assert.That(session.Evaluation.EvidenceKind, Is.EqualTo(EvidenceChannel.Assembly));
			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			var progress = session.Profile.items.Single(item => item.id == card.id);
			Assert.That(progress.successes, Is.EqualTo(1));
			Assert.That(progress.recalls, Is.Zero);
		}

		[Test]
		public void TypingAfterSeeingBlocksIsNotRecallButThePreferenceIs()
		{
			var card = GapCard("A1");
			var seen = Open(card, new Profile());
			Assert.That(seen.SwitchInput(), Is.True);
			Assert.That(seen.PrefersTyping, Is.True);
			Assert.That(seen.Submit(card.answers[0], _now), Is.True);
			Assert.That(seen.Evaluation.EvidenceKind, Is.EqualTo(EvidenceChannel.Assembly));
			Assert.That(seen.SwitchInput(), Is.False);

			var plan = new LessonSession(_curriculum, new MemoryRepository(), new Profile()) { PrefersTyping = true };
			plan.StartManualPractice(_curriculum.UnitFor(card.id), _now);
			Assert.That(plan.UsesBlocks, Is.False);
		}
	}
}
