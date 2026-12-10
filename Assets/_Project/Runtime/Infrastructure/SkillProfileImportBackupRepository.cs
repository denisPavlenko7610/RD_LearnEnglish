using System;
using LearnEnglish.Core;
using RD.Save;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class SkillProfileImportBackupRepository : ISkillProfileImportBackup
	{
		public const string BackupSlot = "profile-v2-before-import";

		private readonly SaveStore _store;

		public SkillProfileImportBackupRepository(SaveStore store)
		{
			_store = store ?? throw new ArgumentNullException(nameof(store));
		}

		public async Awaitable CreateVerifiedBackupAsync(SkillProfile profile)
		{
			if (profile == null)
				throw new ArgumentNullException(nameof(profile));

			var snapshot = profile.Copy();
			snapshot.Normalize();
			snapshot.Validate();
			await _store.SaveAsync(BackupSlot, snapshot);

			var restored = await _store.LoadAsync<SkillProfile>(BackupSlot, ValidateProfile);
			if (JsonUtility.ToJson(snapshot) != JsonUtility.ToJson(restored))
				throw new InvalidSaveDataException("Profile import backup verification failed; the current profile was not replaced.");
		}

		private static void ValidateProfile(SkillProfile profile)
		{
			try
			{
				if (profile == null)
					throw new ArgumentException("Empty skill profile.");

				profile.Normalize();
				profile.Validate();
			}
			catch (ArgumentException error)
			{
				throw new InvalidSaveDataException("Invalid profile import backup.", error);
			}
		}
	}
}