using System;
using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class AdventureSessionTests
	{
		private sealed class MemoryRepository : IAdventureProgressRepository
		{
			public AdventureProgressDocument Stored = new();
			public bool Fail;
			public bool WritesBlocked { get; set; }

			public async Awaitable<AdventureProgressDocument> LoadAsync()
			{
				await Awaitable.MainThreadAsync();
				return Stored.Copy();
			}

			public async Awaitable SaveAsync(AdventureProgressDocument snapshot)
			{
				if (Fail)
					throw new InvalidOperationException("disk");

				Stored = snapshot.Copy();
				await Awaitable.MainThreadAsync();
			}
		}

		private AdventureCatalog _catalog;
		private MemoryRepository _repository;
		private AdventureSession _session;

		private AdventureSeason Season => _catalog.seasons[0];

		[SetUp]
		public void CreateSession()
		{
			_catalog = JsonUtility.FromJson<AdventureCatalog>(Resources.Load<TextAsset>("AdventureContent").text);
			_repository = new MemoryRepository();
			Restart();
		}

		[Test]
		public void AuthoredSeasonIsValidAndLinksToRealTopics()
		{
			Assert.DoesNotThrow(_catalog.Validate);
			var units = JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>("Curriculum").text).units
				.Select(unit => unit.id).ToHashSet();

			Assert.That(Season.episodes.Select(episode => episode.practiceUnitId).Distinct(), Is.SubsetOf(units));
		}

		[TestCase(0)]
		[TestCase(1)]
		public void EveryEpisodeCanBeFinishedOnEitherPath(int choice)
		{
			for (int index = 0; index < Season.episodes.Length; index++)
			{
				_session.Open(Season, index);
				int answered = Play(choice, _ => true);

				Assert.That(answered, Is.InRange(8, 12), Season.episodes[index].id);
				Assert.That(_session.Missed, Is.Empty);
				Assert.That(_session.IsCompleted(Season, index), Is.True);
				_session.Close();
			}
		}

		[Test]
		public void NextEpisodeWaitsForThePreviousOne()
		{
			Assert.That(_session.IsOpen(Season, 0), Is.True);
			Assert.That(_session.IsOpen(Season, 1), Is.False);
			Assert.Throws<InvalidOperationException>(() => _session.Open(Season, 1));

			_session.Open(Season, 0);
			Play(0, _ => true);

			Assert.That(_session.IsOpen(Season, 1), Is.True);
		}

		[Test]
		public void ShelfShowsTheEpisodeReachedInEachSeason()
		{
			AddSecondSeason();
			Restart();
			var other = _catalog.seasons[1];
			Assert.That(_session.Seasons, Is.EqualTo(new[] { Season, other }));

			_session.Open(Season, 0);
			Play(0, _ => true);
			_session.Close();
			_session.Open(other, 0);
			Step(0);
			_session.Close();

			Assert.That(_session.ReachedEpisode(Season), Is.EqualTo(1));
			Assert.That(_session.CompletedEpisodes(Season), Is.EqualTo(1));
			Assert.That(_session.ReachedEpisode(other), Is.EqualTo(0));
			Assert.That(_session.CompletedEpisodes(other), Is.EqualTo(0));
			Assert.That(_session.IsOpen(other, 1), Is.False);
		}

		[Test]
		public void FinishedSeasonHasNoReachedEpisodeUntilItIsReplayed()
		{
			for (int index = 0; index < Season.episodes.Length; index++)
			{
				_session.Open(Season, index);
				Play(0, _ => true);
				_session.Close();
			}

			Assert.That(_session.ReachedEpisode(Season), Is.EqualTo(-1));

			_session.Open(Season, 2);
			Step(0);
			_session.Close();

			Assert.That(_session.ReachedEpisode(Season), Is.EqualTo(2));
			Assert.That(_session.CompletedEpisodes(Season), Is.EqualTo(Season.episodes.Length));
		}

		[Test]
		public void AnEarlierChoiceChangesALaterLine()
		{
			string withLight = SeenIn(4, 0);
			CreateSession();
			string withWarmth = SeenIn(4, 1);

			Assert.That(withLight, Does.Contain("I can see a light!"));
			Assert.That(withWarmth, Does.Contain("I can smell smoke!"));
		}

		[Test]
		public void MistakeKeepsTheTaskOpenAndIsListedAtTheEnd()
		{
			_session.Open(Season, 0);
			AdvanceToTask();
			string missed = _session.Node.id;

			Assert.That(_session.Submit("wrong"), Is.False);
			Assert.That(_session.CanContinue, Is.False);
			Assert.That(_session.Submit(_session.Node.task.answers[0]), Is.True);
			Play(0, _ => true);

			Assert.That(_session.Missed.Select(node => node.id), Is.EqualTo(new[] { missed }));
		}

		[Test]
		public void HintAndRevealedAnswersAreNotCountedAsKnown()
		{
			_session.Open(Season, 0);
			int hints = 0;
			Play(0, task =>
			{
				if (hints++ == 0)
					_session.UseHint();
				else if (hints == 2)
					_session.Reveal();
				return true;
			});

			Assert.That(_session.Missed.Count, Is.EqualTo(2));
		}

		[Test]
		public void RestartContinuesFromTheSameSceneWithTheSameChoices()
		{
			_session.Open(Season, 0);
			while (_session.Node.choices.Length == 0)
				Step(1);
			Step(1);
			string node = _session.Node.id;
			var history = _session.History();

			Restart();
			_session.Open(Season, 0);

			Assert.That(_session.Node.id, Is.EqualTo(node));
			Assert.That(_session.History(), Is.EqualTo(history));
			Assert.That(history.Last(), Is.EqualTo(("You", "Where is everybody?")));
		}

		[Test]
		public void ChangedContentRestartsOnlyTheEpisode()
		{
			_session.Open(Season, 0);
			Play(0, _ => true);
			_session.Close();
			_session.Open(Season, 1);
			Step(0);
			_repository.Stored.seasons[0].path = new[] { "s01", "removed-scene" };

			Restart();
			_session.Open(Season, 1);

			Assert.That(_session.Node.id, Is.EqualTo(Season.episodes[1].startNodeId));
			Assert.That(_session.IsCompleted(Season, 0), Is.True);
		}

		[Test]
		public void ReplayForgetsOnlyTheChoicesOfThatEpisode()
		{
			_session.Open(Season, 0);
			Play(0, _ => true);
			_session.Close();
			_session.Open(Season, 1);
			Play(0, _ => true);
			_session.Close();
			_session.Open(Season, 1);
			Play(1, _ => true);

			Assert.That(_repository.Stored.seasons[0].flags, Is.EquivalentTo(new[] { "asked-who", "warm-kitchen" }));
		}

		[Test]
		public void FailedSaveKeepsTheSceneAndRetriesOnlyTheWrite()
		{
			_session.Open(Season, 0);
			string first = _session.Node.id;
			_repository.Fail = true;

			Assert.Throws<InvalidOperationException>(() => _session.ContinueAsync().GetAwaiter().GetResult());
			Assert.That(_session.HasPendingSave, Is.True);
			Assert.That(_session.Node.id, Is.EqualTo(first));

			_repository.Fail = false;
			_session.RetryPendingSaveAsync().GetAwaiter().GetResult();

			Assert.That(_session.HasPendingSave, Is.False);
			Assert.That(_session.Node.id, Is.EqualTo(Season.episodes[0].nodes[1].id));
			Assert.That(_repository.Stored.seasons[0].path.Length, Is.EqualTo(2));
		}

		[Test]
		public void BlockedStorageStillLetsTheStoryGoOn()
		{
			_repository.WritesBlocked = true;
			_session.Open(Season, 0);
			Play(0, _ => true);

			Assert.That(_session.Finished, Is.True);
			Assert.That(_repository.Stored.seasons, Is.Empty);
		}

		[Test]
		public void ValidationRejectsBrokenScenes()
		{
			Assert.Throws<ArgumentException>(() => Broken(season => season.episodes[0].nodes[0].next = "nowhere"));
			Assert.Throws<ArgumentException>(() => Broken(season => season.episodes[0].nodes[2].speaker = "Stranger"));
			Assert.Throws<ArgumentException>(() => Broken(season => season.episodes[0].nodes[2].task.answers = new[] { "absent" }));
			Assert.Throws<ArgumentException>(() => Broken(season => season.episodes[0].nodes[0].variants =
				new[] { new AdventureVariant { flag = "short-path", text = "Рано" } }));
		}

		[Test]
		public void ValidationRejectsASeasonTheShelfCannotShow()
		{
			Assert.Throws<ArgumentException>(() => Broken(season => season.cover = "unknown"));
			Assert.Throws<ArgumentException>(() => Broken(season => season.lead = AdventureNode.Narrator));

			while (_catalog.seasons.Length <= AdventureCatalog.MaximumSeasons)
				AddSecondSeason();
			Assert.Throws<ArgumentException>(_catalog.Validate);
		}

		private void AddSecondSeason()
		{
			var copy = JsonUtility.FromJson<AdventureSeason>(JsonUtility.ToJson(Season));
			copy.id = "adventure.copy-" + _catalog.seasons.Length;
			_catalog.seasons = _catalog.seasons.Append(copy).ToArray();
		}

		private void Broken(Action<AdventureSeason> damage)
		{
			var catalog = JsonUtility.FromJson<AdventureCatalog>(Resources.Load<TextAsset>("AdventureContent").text);
			damage(catalog.seasons[0]);
			catalog.Validate();
		}

		private void Restart() => _session = new AdventureSession(_catalog, _repository, _repository.Stored);

		private string SeenIn(int episode, int choice)
		{
			for (int index = 0; index < episode; index++)
			{
				_session.Open(Season, index);
				Play(choice, _ => true);
				_session.Close();
			}

			_session.Open(Season, episode);
			var lines = new List<string>();
			while (!_session.Finished)
			{
				lines.Add(_session.Text);
				Step(choice);
			}

			return string.Join("\n", lines);
		}

		private void AdvanceToTask()
		{
			while (!_session.Node.HasTask)
				Step(0);
		}

		private int Play(int choice, Func<AdventureTask, bool> beforeAnswer)
		{
			int answered = 0;
			while (!_session.Finished)
			{
				if (_session.Node.HasTask && !_session.Solved)
				{
					answered++;
					beforeAnswer(_session.Node.task);
				}

				Step(choice);
			}

			return answered;
		}

		private void Step(int choice)
		{
			if (_session.Node.choices.Length > 0)
			{
				_session.ChooseAsync(choice).GetAwaiter().GetResult();
				return;
			}

			if (_session.Node.HasTask && !_session.Solved)
				Assert.That(_session.Submit(_session.Node.task.answers[0]), Is.True);
			_session.ContinueAsync().GetAwaiter().GetResult();
		}
	}
}
