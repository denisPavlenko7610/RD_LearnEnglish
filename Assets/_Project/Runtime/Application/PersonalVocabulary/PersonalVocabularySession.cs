using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class PersonalVocabularySession
	{
		private readonly IPersonalVocabularyRepository _repository;
		private readonly IClock _clock;
		private PersonalVocabulary _vocabulary;
		private PersonalVocabulary _pendingSave;

		public bool WritesBlocked => _repository.WritesBlocked;
		public bool HasPendingSave => _pendingSave != null;
		public bool CanWrite => !WritesBlocked && !HasPendingSave;
		public PersonalEntry[] Entries => _vocabulary.entries.Select(entry => entry.Copy()).ToArray();

		public PersonalVocabularySession(
			IPersonalVocabularyRepository repository,
			PersonalVocabulary vocabulary,
			IClock clock
		)
		{
			_repository = repository ?? throw new ArgumentNullException(nameof(repository));
			_clock = clock ?? throw new ArgumentNullException(nameof(clock));
			if (vocabulary == null)
				throw new ArgumentNullException(nameof(vocabulary));

			vocabulary.Validate();
			_vocabulary = vocabulary.Copy();
		}

		public async Awaitable<string> AddAsync(string term, string meaning, string example, string sourceNote)
		{
			EnsureCanMutate();
			var entry = new PersonalEntry
			{
				id = Guid.NewGuid().ToString("N"),
				term = NormalizeRequired(term),
				meaning = NormalizeRequired(meaning),
				example = NormalizeOptional(example),
				sourceNote = NormalizeOptional(sourceNote),
				createdUtc = _clock.UtcNow.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture)
			};
			entry.Validate();

			var candidate = _vocabulary.Copy();
			candidate.entries.Add(entry.Copy());
			await PersistMutationAsync(candidate);
			return entry.id;
		}

		public async Awaitable<int> AddManyAsync(IReadOnlyList<(string term, string meaning)> entries)
		{
			if (entries == null)
				throw new ArgumentNullException(nameof(entries));

			EnsureCanMutate();
			var candidate = _vocabulary.Copy();
			string createdUtc = _clock.UtcNow.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture);
			int added = 0;
			foreach (var value in entries)
			{
				var entry = new PersonalEntry
				{
					id = Guid.NewGuid().ToString("N"),
					term = NormalizeRequired(value.term),
					meaning = NormalizeRequired(value.meaning),
					example = string.Empty,
					sourceNote = string.Empty,
					createdUtc = createdUtc
				};
				entry.Validate();
				if (candidate.entries.Any(existing => SameSense(existing, entry)))
					continue;

				candidate.entries.Add(entry);
				added++;
			}

			if (added > 0)
				await PersistMutationAsync(candidate);

			return added;
		}

		public async Awaitable UpdateAsync(string id, string term, string meaning, string example, string sourceNote)
		{
			EnsureCanMutate();
			var candidate = _vocabulary.Copy();
			var entry = Find(candidate, id);
			entry.term = NormalizeRequired(term);
			entry.meaning = NormalizeRequired(meaning);
			entry.example = NormalizeOptional(example);
			entry.sourceNote = NormalizeOptional(sourceNote);
			entry.Validate();
			await PersistMutationAsync(candidate);
		}

		public async Awaitable SetFavoriteAsync(string id, bool favorite)
		{
			EnsureCanMutate();
			var candidate = _vocabulary.Copy();
			var entry = Find(candidate, id);
			if (entry.favorite == favorite)
				return;

			entry.favorite = favorite;
			await PersistMutationAsync(candidate);
		}

		public async Awaitable DeleteAsync(string id)
		{
			EnsureCanMutate();
			var candidate = _vocabulary.Copy();
			if (candidate.entries.RemoveAll(entry => entry.id == id) != 1)
				throw new InvalidOperationException("Personal entry does not exist.");

			await PersistMutationAsync(candidate);
		}

		public async Awaitable RetryPendingSaveAsync()
		{
			if (_pendingSave == null)
				throw new InvalidOperationException("There is no personal vocabulary save to retry.");

			var snapshot = _pendingSave.Copy();
			await _repository.SaveAsync(snapshot);
			_vocabulary = snapshot;
			_pendingSave = null;
		}

		public void AcceptVerifiedImport(PersonalVocabulary snapshot)
		{
			if (snapshot == null)
				throw new ArgumentNullException(nameof(snapshot));
			if (_pendingSave != null)
				throw new InvalidOperationException("Retry the pending personal vocabulary save first.");

			snapshot.Validate();
			_vocabulary = snapshot.Copy();
		}

		private async Awaitable PersistMutationAsync(PersonalVocabulary candidate)
		{
			candidate.Validate();
			_pendingSave = candidate.Copy();
			await RetryPendingSaveAsync();
		}

		private void EnsureCanMutate()
		{
			if (WritesBlocked)
				throw new InvalidOperationException("Unsupported personal vocabulary data is preserved unchanged.");
			if (HasPendingSave)
				throw new InvalidOperationException("Retry the pending personal vocabulary save first.");
		}

		private static PersonalEntry Find(PersonalVocabulary vocabulary, string id)
		{
			if (string.IsNullOrEmpty(id))
				throw new ArgumentException("Personal entry ID is required.", nameof(id));

			return vocabulary.entries.SingleOrDefault(entry => entry.id == id) ??
				throw new InvalidOperationException("Personal entry does not exist.");
		}

		private static string NormalizeRequired(string value) => value?.Trim();

		private static string NormalizeOptional(string value) =>
			string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim();

		private static bool SameSense(PersonalEntry first, PersonalEntry second) =>
			string.Equals(first.term, second.term, StringComparison.OrdinalIgnoreCase) &&
			string.Equals(first.meaning, second.meaning, StringComparison.Ordinal);
	}
}