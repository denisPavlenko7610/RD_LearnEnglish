using System;
using System.IO;
using LearnEnglish.Core;
using RD.Save;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class LegacyProfileMigrationSource : ILegacyProfileMigrationSource
	{
		public const string BackupSlot = "adult-english-v1-migration-backup";

		private readonly SaveStore _store;
		private readonly Curriculum _curriculum;
		private ProfileDocument _sourceDocument;

		public LegacyProfileMigrationSource(SaveStore store, Curriculum curriculum)
		{
			_store = store ?? throw new ArgumentNullException(nameof(store));
			_curriculum = curriculum ?? throw new ArgumentNullException(nameof(curriculum));
		}

		public async Awaitable<Profile> LoadAsync()
		{
			_sourceDocument = null;
			try
			{
				_sourceDocument = await _store.LoadAsync<ProfileDocument>(ProfileRepository.Slot, ValidateDocument);
				return _sourceDocument.ToProfile();
			}
			catch (FileNotFoundException)
			{
				return null;
			}
		}

		public async Awaitable EnsureBackupAsync()
		{
			if (_sourceDocument == null)
				throw new InvalidOperationException("A legacy profile must be loaded before creating its migration backup.");

			if (await _store.ExistsAsync(BackupSlot))
			{
				var existingBackup = await _store.LoadAsync<ProfileDocument>(BackupSlot, ValidateDocument);
				if (!DocumentsMatch(_sourceDocument, existingBackup))
					throw new InvalidOperationException("An existing migration backup does not match the v1 profile; it was preserved.");

				return;
			}

			await _store.SaveAsync(BackupSlot, _sourceDocument);
			var backup = await _store.LoadAsync<ProfileDocument>(BackupSlot, ValidateDocument);
			if (!DocumentsMatch(_sourceDocument, backup))
				throw new InvalidSaveDataException("Profile migration backup verification failed; the v1 profile remains unchanged.");
		}

		private void ValidateDocument(ProfileDocument document)
		{
			try
			{
				if (document == null)
					throw new ArgumentException("Empty profile.");

				document.ToProfile().Validate(_curriculum);
			}
			catch (ArgumentException error)
			{
				throw new InvalidSaveDataException("Invalid v1 migration source; original files preserved.", error);
			}
		}

		private static bool DocumentsMatch(ProfileDocument expected, ProfileDocument actual) =>
			expected != null && actual != null && JsonUtility.ToJson(expected) == JsonUtility.ToJson(actual);
	}
}