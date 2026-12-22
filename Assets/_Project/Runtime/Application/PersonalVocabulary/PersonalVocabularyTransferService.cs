using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public enum PersonalVocabularyImportMode
	{
		Merge,
		Replace
	}

	public sealed class PersonalVocabularyImportPreview
	{
		private readonly object _owner;
		private readonly PersonalVocabulary _current;
		private readonly PersonalVocabulary _merged;
		private readonly PersonalVocabulary _replacement;
		private bool _applied;

		internal PersonalVocabularyImportPreview(
			object owner,
			PersonalVocabulary current,
			PersonalVocabulary merged,
			PersonalVocabulary replacement,
			int incomingEntryCount,
			int duplicateSenseCount,
			int contextConflictCount,
			int mergeEntryIdCollisionCount,
			int replaceEntryIdCollisionCount
		)
		{
			_owner = owner;
			_current = current.Copy();
			_merged = merged.Copy();
			_replacement = replacement.Copy();
			IncomingEntryCount = incomingEntryCount;
			DuplicateSenseCount = duplicateSenseCount;
			ContextConflictCount = contextConflictCount;
			MergeEntryIdCollisionCount = mergeEntryIdCollisionCount;
			ReplaceEntryIdCollisionCount = replaceEntryIdCollisionCount;
		}

		public int CurrentEntryCount => _current.entries.Count;
		public int IncomingEntryCount { get; }
		public int MergeEntryCount => _merged.entries.Count;
		public int MergeAddedCount => _merged.entries.Count - _current.entries.Count;
		public int DuplicateSenseCount { get; }
		public int ContextConflictCount { get; }
		public int MergeEntryIdCollisionCount { get; }
		public int ReplaceEntryIdCollisionCount { get; }
		public int ReplaceEntryCount => _replacement.entries.Count;
		public int ReplaceRemovedCount => _current.entries.Count(entry =>
			_replacement.entries.All(replacement => replacement.id != entry.id));

		internal bool BelongsTo(object owner) => ReferenceEquals(_owner, owner);
		internal bool WasApplied => _applied;
		internal PersonalVocabulary CopyCurrent() => _current.Copy();
		internal PersonalVocabulary CopyFor(PersonalVocabularyImportMode mode) =>
			(mode == PersonalVocabularyImportMode.Merge ? _merged : _replacement).Copy();
		internal void MarkApplied() => _applied = true;
	}

	public sealed class PersonalVocabularyTransferService
	{
		private readonly IPersonalVocabularyRepository _repository;
		private readonly IPersonalVocabularyTransferCodec _codec;
		private readonly IPersonalVocabularyImportBackup _backup;
		private readonly SkillCatalog _skillCatalog;
		private bool _importInProgress;

		public PersonalVocabularyTransferService(
			IPersonalVocabularyRepository repository,
			IPersonalVocabularyTransferCodec codec,
			IPersonalVocabularyImportBackup backup,
			SkillCatalog skillCatalog = null
		)
		{
			_repository = repository ?? throw new ArgumentNullException(nameof(repository));
			_codec = codec ?? throw new ArgumentNullException(nameof(codec));
			_backup = backup ?? throw new ArgumentNullException(nameof(backup));
			_skillCatalog = skillCatalog;
		}

		public async Awaitable<string> ExportAsync()
		{
			var current = await _repository.LoadAsync();
			EnsureWritable();
			current.Validate(_skillCatalog);
			return _codec.Serialize(new PersonalVocabularyExportDocument
			{
				entries = current.entries.Select(entry => entry.Copy()).ToArray()
			});
		}

		public async Awaitable<PersonalVocabularyImportPreview> PreviewImportAsync(string json)
		{
			var document = _codec.Deserialize(json);
			document.Validate(_skillCatalog);
			var current = await _repository.LoadAsync();
			EnsureWritable();
			current.Validate(_skillCatalog);

			var incoming = new PersonalVocabulary
			{
				entries = document.entries.Select(entry => entry.Copy()).ToList()
			};
			incoming.Validate(_skillCatalog);
			var merged = BuildMerge(current, incoming, out int duplicateSenseCount, out int contextConflictCount,
				out int mergeIdCollisions);
			var replacement = BuildReplacement(current, incoming, out int replaceIdCollisions);

			return new PersonalVocabularyImportPreview(
				this,
				current,
				merged,
				replacement,
				incoming.entries.Count,
				duplicateSenseCount,
				contextConflictCount,
				mergeIdCollisions,
				replaceIdCollisions
			);
		}

		public async Awaitable<PersonalVocabulary> ApplyImportAsync(
			PersonalVocabularyImportPreview preview,
			PersonalVocabularyImportMode mode
		)
		{
			if (preview == null)
				throw new ArgumentNullException(nameof(preview));
			if (!preview.BelongsTo(this))
				throw new ArgumentException("Import preview was created by a different transfer service.", nameof(preview));
			if (mode != PersonalVocabularyImportMode.Merge && mode != PersonalVocabularyImportMode.Replace)
				throw new ArgumentOutOfRangeException(nameof(mode));
			if (preview.WasApplied)
				throw new InvalidOperationException("Import preview has already been applied.");
			if (_importInProgress)
				throw new InvalidOperationException("A personal vocabulary import is already in progress.");

			_importInProgress = true;
			try
			{
				var current = await _repository.LoadAsync();
				EnsureWritable();
				current.Validate(_skillCatalog);
				if (!_codec.VocabulariesMatch(preview.CopyCurrent(), current))
					throw new InvalidOperationException("Personal vocabulary changed after import preview; create a new preview before importing.");

				var candidate = preview.CopyFor(mode);
				candidate.Validate(_skillCatalog);
				await _backup.CreateVerifiedBackupAsync(current.Copy());
				await _repository.SaveAsync(candidate.Copy());

				var restored = await _repository.LoadAsync();
				EnsureWritable();
				if (!_codec.VocabulariesMatch(candidate, restored))
					throw new IOException("Imported personal vocabulary failed read-back verification; the previous vocabulary remains in its verified backup.");

				preview.MarkApplied();
				return restored.Copy();
			}
			finally
			{
				_importInProgress = false;
			}
		}

		private void EnsureWritable()
		{
			if (_repository.WritesBlocked)
				throw new InvalidOperationException("Unsupported personal vocabulary data is preserved unchanged.");
		}

		private static PersonalVocabulary BuildMerge(
			PersonalVocabulary current,
			PersonalVocabulary incoming,
			out int duplicateSenseCount,
			out int contextConflictCount,
			out int entryIdCollisionCount
		)
		{
			var merged = current.Copy();
			var ids = new HashSet<string>(merged.entries.Select(entry => entry.id), StringComparer.Ordinal);
			var reservedIds = new HashSet<string>(incoming.entries.Select(entry => entry.id), StringComparer.Ordinal);
			duplicateSenseCount = 0;
			contextConflictCount = 0;
			entryIdCollisionCount = 0;

			foreach (var entry in incoming.entries)
			{
				var senseMatches = merged.entries.Where(existing => SameSense(existing, entry)).ToArray();
				if (senseMatches.Length > 0)
				{
					duplicateSenseCount++;
					var exactContext = senseMatches.FirstOrDefault(existing => SameContext(existing, entry));
					if (exactContext != null)
					{
						exactContext.favorite |= entry.favorite;
						continue;
					}

					contextConflictCount++;
				}

				var copy = entry.Copy();
				if (!ids.Add(copy.id))
				{
					copy.id = NewUniqueId(ids, reservedIds);
					entryIdCollisionCount++;
				}

				merged.entries.Add(copy);
			}

			return merged;
		}

		private static PersonalVocabulary BuildReplacement(
			PersonalVocabulary current,
			PersonalVocabulary incoming,
			out int entryIdCollisionCount
		)
		{
			var currentById = current.entries.ToDictionary(entry => entry.id, entry => entry, StringComparer.Ordinal);
			var ids = new HashSet<string>(StringComparer.Ordinal);
			var reservedIds = new HashSet<string>(incoming.entries.Select(entry => entry.id), StringComparer.Ordinal);
			var replacement = new PersonalVocabulary();
			entryIdCollisionCount = 0;

			foreach (var entry in incoming.entries)
			{
				var copy = entry.Copy();
				if (currentById.TryGetValue(copy.id, out var existing) && !SameSense(existing, copy))
				{
					copy.id = NewUniqueId(ids, reservedIds);
					entryIdCollisionCount++;
				}
				else if (!ids.Add(copy.id))
				{
					throw new ArgumentException("Personal vocabulary import contains duplicate entry ID " + copy.id + ".");
				}

				replacement.entries.Add(copy);
			}

			return replacement;
		}

		private static bool SameSense(PersonalEntry left, PersonalEntry right) =>
			string.Equals(SenseKey(left.term), SenseKey(right.term), StringComparison.Ordinal) &&
			string.Equals(SenseKey(left.meaning), SenseKey(right.meaning), StringComparison.Ordinal);

		private static bool SameContext(PersonalEntry left, PersonalEntry right) =>
			string.Equals(left.example ?? string.Empty, right.example ?? string.Empty, StringComparison.Ordinal) &&
			string.Equals(left.sourceNote ?? string.Empty, right.sourceNote ?? string.Empty, StringComparison.Ordinal) &&
			string.Equals(left.skillId ?? string.Empty, right.skillId ?? string.Empty, StringComparison.Ordinal);

		private static string SenseKey(string value) => string.Join(" ",
			value.Normalize(NormalizationForm.FormC)
				.Split((char[])null, StringSplitOptions.RemoveEmptyEntries))
			.ToUpperInvariant();

		private static string NewUniqueId(HashSet<string> ids, HashSet<string> reservedIds)
		{
			string id;
			do
			{
				id = Guid.NewGuid().ToString("N");
			} while (ids.Contains(id) || reservedIds.Contains(id));

			ids.Add(id);
			return id;
		}
	}
}