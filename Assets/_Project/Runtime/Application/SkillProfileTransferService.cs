using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class SkillProfileImportPreview
	{
		private readonly object _owner;
		private readonly SkillProfile _currentProfile;
		private readonly SkillProfile _incomingProfile;

		internal SkillProfileImportPreview(
			object owner,
			SkillProfile currentProfile,
			SkillProfile incomingProfile,
			IList<string> addedSkillIds,
			IList<string> replacedSkillIds,
			IList<string> removedSkillIds
		)
		{
			_owner = owner;
			_currentProfile = currentProfile.Copy();
			_incomingProfile = incomingProfile.Copy();
			AddedSkillIds = new ReadOnlyCollection<string>(new List<string>(addedSkillIds));
			ReplacedSkillIds = new ReadOnlyCollection<string>(new List<string>(replacedSkillIds));
			RemovedSkillIds = new ReadOnlyCollection<string>(new List<string>(removedSkillIds));
		}

		public int CurrentSkillCount => _currentProfile.skills.Count;
		public int IncomingSkillCount => _incomingProfile.skills.Count;
		public IReadOnlyList<string> AddedSkillIds { get; }
		public IReadOnlyList<string> ReplacedSkillIds { get; }
		public IReadOnlyList<string> RemovedSkillIds { get; }
		public bool CurrentLegacyArchiveWillBeReplaced => _currentProfile.legacyArchive != null;
		public bool IncomingContainsLegacyArchive => _incomingProfile.legacyArchive != null;

		internal bool BelongsTo(object owner) => ReferenceEquals(_owner, owner);
		internal SkillProfile CopyCurrentProfile() => _currentProfile.Copy();
		internal SkillProfile CopyIncomingProfile() => _incomingProfile.Copy();
	}

	public sealed class SkillProfileTransferService
	{
		private readonly ISkillProfileRepository _profiles;
		private readonly ISkillProfileTransferCodec _codec;
		private readonly ISkillProfileImportBackup _backup;
		private bool _importInProgress;

		public SkillProfileTransferService(
			ISkillProfileRepository profiles,
			ISkillProfileTransferCodec codec,
			ISkillProfileImportBackup backup
		)
		{
			_profiles = profiles ?? throw new ArgumentNullException(nameof(profiles));
			_codec = codec ?? throw new ArgumentNullException(nameof(codec));
			_backup = backup ?? throw new ArgumentNullException(nameof(backup));
		}

		public async Awaitable<string> ExportAsync()
		{
			var profile = await _profiles.LoadAsync();
			profile.sessionCheckpoint = null;
			profile.Validate();
			return _codec.Serialize(new SkillProfileExportDocument { profile = profile });
		}

		public async Awaitable<SkillProfileImportPreview> PreviewImportAsync(string json)
		{
			var document = _codec.Deserialize(json);
			document.Normalize();
			document.Validate();

			var current = await _profiles.LoadAsync();
			current.Normalize();
			current.Validate();

			var incoming = document.profile.Copy();
			var currentSkillIds = new HashSet<string>(StringComparer.Ordinal);
			foreach (var progress in current.skills)
				currentSkillIds.Add(progress.skillId);

			var incomingSkillIds = new HashSet<string>(StringComparer.Ordinal);
			var addedSkillIds = new List<string>();
			var replacedSkillIds = new List<string>();
			foreach (var progress in incoming.skills)
			{
				incomingSkillIds.Add(progress.skillId);
				if (currentSkillIds.Contains(progress.skillId))
					replacedSkillIds.Add(progress.skillId);
				else
					addedSkillIds.Add(progress.skillId);
			}

			var removedSkillIds = new List<string>();
			foreach (var progress in current.skills)
			{
				if (!incomingSkillIds.Contains(progress.skillId))
					removedSkillIds.Add(progress.skillId);
			}

			return new SkillProfileImportPreview(
				this,
				current,
				incoming,
				addedSkillIds,
				replacedSkillIds,
				removedSkillIds
			);
		}

		public async Awaitable ApplyImportAsync(SkillProfileImportPreview preview)
		{
			if (preview == null)
				throw new ArgumentNullException(nameof(preview));
			if (!preview.BelongsTo(this))
				throw new ArgumentException("Import preview was created by a different transfer service.", nameof(preview));
			if (_importInProgress)
				throw new InvalidOperationException("A profile import is already in progress.");

			_importInProgress = true;
			try
			{
				var current = await _profiles.LoadAsync();
				current.Normalize();
				current.Validate();
				var expectedCurrent = preview.CopyCurrentProfile();
				if (!_codec.ProfilesMatch(expectedCurrent, current))
					throw new InvalidOperationException("The profile changed after import preview; create a new preview before importing.");

				var incoming = preview.CopyIncomingProfile();
				incoming.Normalize();
				incoming.Validate();
				var backupProfile = current.Copy();
				backupProfile.sessionCheckpoint = null;
				await _backup.CreateVerifiedBackupAsync(backupProfile);
				await _profiles.SaveAsync(incoming.Copy());

				var restored = await _profiles.LoadAsync();
				if (!_codec.ProfilesMatch(incoming, restored))
					throw new InvalidOperationException("Imported profile failed read-back verification; the previous profile remains in its verified backup.");
			}
			finally
			{
				_importInProgress = false;
			}
		}
	}
}