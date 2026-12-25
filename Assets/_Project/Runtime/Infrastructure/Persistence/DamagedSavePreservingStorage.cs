using System;
using System.Collections.Generic;
using System.Threading;
using RD.Save;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class DamagedSavePreservingStorage : IBackupSaveStorage
	{
		private readonly string _directory;
		private readonly FileSaveStorage _files;
		private readonly HashSet<string> _slotsReadFromBackup = new();

		public DamagedSavePreservingStorage(string directory)
		{
			_files = new FileSaveStorage(directory);
			_directory = directory;
		}

		public Awaitable<bool> ExistsAsync(string slotId, CancellationToken cancellationToken = default) =>
			_files.ExistsAsync(slotId, cancellationToken);

		public Awaitable<string> ReadAsync(string slotId, CancellationToken cancellationToken = default)
		{
			_slotsReadFromBackup.Remove(slotId);
			return _files.ReadAsync(slotId, cancellationToken);
		}

		public Awaitable<string> ReadBackupAsync(string slotId, CancellationToken cancellationToken = default)
		{
			_slotsReadFromBackup.Add(slotId);
			return _files.ReadBackupAsync(slotId, cancellationToken);
		}

		public async Awaitable WriteAsync(string slotId, string payload, CancellationToken cancellationToken = default)
		{
			if (_slotsReadFromBackup.Contains(slotId))
			{
				string preserved = DamagedSaveQuarantine.CopyPrimary(_directory, slotId, DateTime.UtcNow);
				_slotsReadFromBackup.Remove(slotId);
				if (preserved != null)
					Debug.LogWarning("Unreadable save was replaced by its backup; the original is kept in " + preserved);
			}

			await _files.WriteAsync(slotId, payload, cancellationToken);
		}

		public Awaitable DeleteAsync(string slotId, CancellationToken cancellationToken = default) =>
			_files.DeleteAsync(slotId, cancellationToken);
	}
}
