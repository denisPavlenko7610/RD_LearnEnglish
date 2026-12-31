using System;
using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class AdventureSession
	{
		private readonly AdventureCatalog _catalog;
		private readonly IAdventureProgressRepository _repository;
		private AdventureProgressDocument _progress;
		private AdventureProgressDocument _pendingSave;
		private bool _pendingFinished;
		private AdventureProgressEntry _entry;

		public AdventureSession(
			AdventureCatalog catalog,
			IAdventureProgressRepository repository,
			AdventureProgressDocument progress
		)
		{
			_catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
			_repository = repository ?? throw new ArgumentNullException(nameof(repository));
			_progress = progress?.Copy() ?? throw new ArgumentNullException(nameof(progress));
			_progress.Validate();
		}

		public AdventureSeason[] Seasons => _catalog.seasons
			.Where(season => UnitStatus.IsEligibleForToday(season.status)).ToArray();
		public AdventureSeason Season { get; private set; }
		public AdventureEpisode Episode { get; private set; }
		public AdventureNode Node { get; private set; }
		public bool Finished { get; private set; }
		public bool Solved { get; private set; }
		public bool Assisted { get; private set; }
		public bool Mistaken { get; private set; }
		public bool HasPendingSave => _pendingSave != null;
		public bool WritesBlocked => _repository.WritesBlocked;
		public string Text => Node.LineFor(_entry.flags).Text;
		public string Meaning => Node.LineFor(_entry.flags).Meaning;
		public bool CanContinue => !Finished && !HasPendingSave && Node.choices.Length == 0 && (!Node.HasTask || Solved);
		public float Completion => Finished ? 1f : (float)Array.IndexOf(Episode.nodes, Node) / Episode.nodes.Length;

		public IReadOnlyList<AdventureNode> Missed => Episode.nodes
			.Where(node => _entry.missedNodeIds.Contains(node.id)).ToArray();

		public bool IsCompleted(AdventureSeason season, int index) =>
			EntryFor(season.id)?.completedEpisodeIds.Contains(season.episodes[index].id) == true;

		public bool IsOpen(AdventureSeason season, int index) => index == 0 || IsCompleted(season, index) ||
			IsCompleted(season, index - 1);

		public bool IsStarted(AdventureSeason season, int index) =>
			EntryFor(season.id)?.episodeId == season.episodes[index].id;

		public int CompletedEpisodes(AdventureSeason season) =>
			Enumerable.Range(0, season.episodes.Length).Count(index => IsCompleted(season, index));

		public int ReachedEpisode(AdventureSeason season)
		{
			int started = Array.FindIndex(season.episodes, episode => episode.id == EntryFor(season.id)?.episodeId);
			return started >= 0
				? started
				: Array.FindIndex(season.episodes, episode => EntryFor(season.id)?.completedEpisodeIds.Contains(episode.id) != true);
		}

		public void Open(AdventureSeason season, int index)
		{
			EnsureNoPendingSave();
			if (!IsOpen(season, index))
				throw new InvalidOperationException("Finish the previous episode first.");

			Season = season;
			Episode = season.episodes[index];
			Finished = false;
			_entry = EntryFor(season.id)?.Copy() ?? new AdventureProgressEntry { seasonId = season.id };
			if (!CanResume())
			{
				_entry.episodeId = Episode.id;
				_entry.path = new[] { Episode.startNodeId };
				_entry.missedNodeIds = Array.Empty<string>();
				_entry.flags = _entry.flags.Except(Episode.Flags).ToArray();
			}

			Enter(Episode.Find(_entry.path[^1]));
		}

		public void Close()
		{
			EnsureNoPendingSave();
			Season = null;
			Episode = null;
			Node = null;
			_entry = null;
			Finished = false;
		}

		public IReadOnlyList<(string Speaker, string Text)> History()
		{
			var lines = new List<(string, string)>();
			foreach (string nodeId in _entry.path)
			{
				var node = Episode.Find(nodeId);
				if (node == Node)
					break;

				lines.Add((node.speaker, node.LineFor(_entry.flags).Text));
				string reply = node.HasTask
					? node.task.spoken
					: node.choices.FirstOrDefault(choice => _entry.flags.Contains(choice.flag))?.text;
				if (!string.IsNullOrEmpty(reply))
					lines.Add((AdventureNode.Learner, reply));
			}

			return lines;
		}

		public void UseHint()
		{
			if (Node.HasTask && !Solved)
				Assisted = true;
		}

		public bool Submit(string answer)
		{
			if (!Node.HasTask || Solved || string.IsNullOrWhiteSpace(answer))
				return false;

			if (!Node.task.Accepts(answer))
			{
				Mistaken = true;
				return false;
			}

			Solve();
			return true;
		}

		public void Reveal()
		{
			if (!Node.HasTask || Solved)
				return;

			Assisted = true;
			Solve();
		}

		public async Awaitable ContinueAsync()
		{
			if (!CanContinue)
				throw new InvalidOperationException("Answer the current scene first.");

			if (Node.IsEnd)
			{
				_entry.completedEpisodeIds = _entry.completedEpisodeIds.Union(new[] { Episode.id }).ToArray();
				var closed = _entry.Copy();
				closed.episodeId = string.Empty;
				closed.path = Array.Empty<string>();
				closed.missedNodeIds = Array.Empty<string>();
				await SaveAsync(closed, true);
				return;
			}

			await MoveToAsync(Node.next);
		}

		public async Awaitable ChooseAsync(int index)
		{
			EnsureNoPendingSave();
			var choice = Node.choices[index];
			_entry.flags = _entry.flags.Append(choice.flag).ToArray();
			await MoveToAsync(choice.next);
		}

		public async Awaitable RetryPendingSaveAsync()
		{
			if (_pendingSave == null)
				throw new InvalidOperationException("There is no adventure progress save to retry.");

			await _repository.SaveAsync(_pendingSave.Copy());
			Commit();
		}

		private async Awaitable MoveToAsync(string nodeId)
		{
			_entry.path = _entry.path.Append(nodeId).ToArray();
			await SaveAsync(_entry, false);
		}

		private async Awaitable SaveAsync(AdventureProgressEntry entry, bool finished)
		{
			var candidate = _progress.Copy();
			candidate.seasons = candidate.seasons.Where(season => season.seasonId != entry.seasonId)
				.Append(entry.Copy()).ToArray();
			candidate.Validate();
			_pendingSave = candidate;
			_pendingFinished = finished;
			if (!_repository.WritesBlocked)
				await _repository.SaveAsync(candidate.Copy());
			Commit();
		}

		private void Commit()
		{
			_progress = _pendingSave;
			_pendingSave = null;
			if (_pendingFinished)
				Finished = true;
			else
				Enter(Episode.Find(_entry.path[^1]));
		}

		private void Enter(AdventureNode node)
		{
			Node = node;
			Solved = false;
			Assisted = false;
			Mistaken = false;
		}

		private void Solve()
		{
			Solved = true;
			if (Assisted || Mistaken)
				_entry.missedNodeIds = _entry.missedNodeIds.Union(new[] { Node.id }).ToArray();
		}

		private bool CanResume()
		{
			if (_entry.episodeId != Episode.id || _entry.path[0] != Episode.startNodeId)
				return false;

			for (int index = 0; index < _entry.path.Length; index++)
			{
				var node = Episode.Find(_entry.path[index]);
				if (node == null || (index + 1 < _entry.path.Length && !node.Targets.Contains(_entry.path[index + 1])))
					return false;
			}

			return _entry.missedNodeIds.All(id => Episode.Find(id) != null);
		}

		private AdventureProgressEntry EntryFor(string seasonId) =>
			_progress.seasons.FirstOrDefault(season => season.seasonId == seasonId);

		private void EnsureNoPendingSave()
		{
			if (HasPendingSave)
				throw new InvalidOperationException("Retry the pending adventure progress save first.");
		}
	}
}
