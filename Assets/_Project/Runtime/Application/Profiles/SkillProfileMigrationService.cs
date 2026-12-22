using System;
using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public enum SkillProfileMigrationOutcome
	{
		NoLegacyProfile,
		Migrated,
		ExistingV2
	}

	public sealed class SkillProfileMigrationService
	{
		private readonly ILegacyProfileMigrationSource _legacySource;
		private readonly ISkillProfileRepository _skillProfiles;
		private readonly LegacyProfileMappingIndex _mappingIndex;

		public SkillProfileMigrationService(
			ILegacyProfileMigrationSource legacySource,
			ISkillProfileRepository skillProfiles,
			LegacyProfileMappingIndex mappingIndex
		)
		{
			_legacySource = legacySource ?? throw new ArgumentNullException(nameof(legacySource));
			_skillProfiles = skillProfiles ?? throw new ArgumentNullException(nameof(skillProfiles));
			_mappingIndex = mappingIndex ?? throw new ArgumentNullException(nameof(mappingIndex));
		}

		public async Awaitable<SkillProfileMigrationOutcome> MigrateAsync()
		{
			if (await _skillProfiles.ExistsAsync())
			{
				await _skillProfiles.LoadAsync();
				return SkillProfileMigrationOutcome.ExistingV2;
			}

			var legacyProfile = await _legacySource.LoadAsync();
			if (legacyProfile == null)
				return SkillProfileMigrationOutcome.NoLegacyProfile;

			var migrated = LegacyProfileMigration.Convert(legacyProfile, _mappingIndex);
			await _legacySource.EnsureBackupAsync();
			await _skillProfiles.SaveAsync(migrated);

			var restored = await _skillProfiles.LoadAsync();
			if (!LegacyProfileMigration.Matches(migrated, restored))
				throw new InvalidOperationException("Migrated skill profile failed read-back verification; the v1 profile remains available.");

			return SkillProfileMigrationOutcome.Migrated;
		}
	}
}