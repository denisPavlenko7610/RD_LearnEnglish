using System;
using System.IO;
using LearnEnglish.Core;
using RD.Save;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class PersonalVocabularyImportBackupRepository : IPersonalVocabularyImportBackup
	{
		public const string BackupSlotPrefix = "personal-vocab-import-";
		private readonly SaveStore _store;
		private readonly SkillCatalog _skillCatalog;

		public string LastBackupSlot { get; private set; }

		public PersonalVocabularyImportBackupRepository(SaveStore store, SkillCatalog skillCatalog = null)
		{
			_store = store ?? throw new ArgumentNullException(nameof(store));
			_skillCatalog = skillCatalog;
		}

		public async Awaitable<string> CreateVerifiedBackupAsync(PersonalVocabulary snapshot)
		{
			if (snapshot == null)
				throw new ArgumentNullException(nameof(snapshot));

			var detached = snapshot.Copy();
			detached.Validate(_skillCatalog);
			string slot = BackupSlotPrefix + Guid.NewGuid().ToString("N");
			await _store.SaveAsync(slot, detached.Copy());

			var restored = await _store.LoadAsync<PersonalVocabulary>(slot, ValidateVocabulary);
			if (JsonUtility.ToJson(detached) != JsonUtility.ToJson(restored))
				throw new InvalidSaveDataException("Personal vocabulary import backup verification failed; the current vocabulary was not replaced.");

			LastBackupSlot = slot;
			return slot;
		}

		private void ValidateVocabulary(PersonalVocabulary vocabulary)
		{
			try
			{
				if (vocabulary == null)
					throw new ArgumentException("Empty personal vocabulary.");

				vocabulary.Validate(_skillCatalog);
			}
			catch (ArgumentException error)
			{
				throw new InvalidSaveDataException("Invalid personal vocabulary import backup.", error);
			}
		}
	}
}