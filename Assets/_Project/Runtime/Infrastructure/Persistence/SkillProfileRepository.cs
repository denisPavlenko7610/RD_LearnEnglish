using System;
using System.IO;
using LearnEnglish.Core;
using RD.Save;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class SkillProfileRepository : ISkillProfileCheckpointRepository
	{
		public const string Slot = "profile-v2";
		private readonly SaveStore _store;
		private readonly Curriculum _curriculum;
		private bool _loaded;
		private bool _preserveStoredFile;
		private bool _checkpointUnavailable;
		public bool CheckpointUnavailable => _checkpointUnavailable;

		public SkillProfileRepository(SaveStore store, Curriculum curriculum = null)
		{
			_store = store ?? throw new ArgumentNullException(nameof(store));
			_curriculum = curriculum;
		}

		public async Awaitable<SkillProfile> LoadAsync()
		{
			_loaded = false;
			_preserveStoredFile = false;
			_checkpointUnavailable = false;
			try
			{
				var stored = await _store.LoadAsync<SkillProfile>(
					Slot,
					data =>
					{
						try
						{
							if (data == null)
								throw new ArgumentException("Empty skill profile.");

							data.Normalize();
							data.Validate();
							if (data.sessionCheckpoint != null)
							{
								try
								{
									if (_curriculum == null)
										throw new ArgumentException("Skill session checkpoint validation requires the current curriculum.");

									data.sessionCheckpoint =
										data.sessionCheckpoint.WithoutChangedPersonalEntries(_curriculum);
									data.sessionCheckpoint?.Validate(_curriculum);
								}
								catch (ArgumentException)
								{
									_checkpointUnavailable = true;
								}
							}
						}
						catch (ArgumentException error)
						{
							throw new InvalidSaveDataException(
								"Invalid skill profile; original files preserved.",
								error
							);
						}
					}
				);
				_loaded = true;
				var profile = stored.Copy();
				if (_checkpointUnavailable)
					profile.sessionCheckpoint = null;

				return profile;
			}
				catch (FileNotFoundException)
				{
					_loaded = true;
					return new SkillProfile();
			}
			catch (InvalidSaveDataException)
			{
				_preserveStoredFile = true;
				throw;
			}
		}

		public async Awaitable SaveAsync(SkillProfile snapshot)
		{
			if (_checkpointUnavailable)
				throw new InvalidOperationException("Unavailable skill checkpoint must be explicitly discarded before saving.");

			if (_preserveStoredFile)
				throw new InvalidOperationException("Unsupported skill profile data is preserved unchanged.");

			if (!_loaded)
				await LoadAsync();

			if (_checkpointUnavailable)
				throw new InvalidOperationException("Unavailable skill checkpoint must be explicitly discarded before saving.");

			if (_preserveStoredFile)
				throw new InvalidOperationException("Unsupported skill profile data is preserved unchanged.");

			if (snapshot == null)
				throw new ArgumentNullException(nameof(snapshot));

			snapshot.Validate();
			ValidateCheckpoint(snapshot.sessionCheckpoint);
			var detached = snapshot.Copy();
			detached.Normalize();
			await LocalProfileDiagnostics.SaveAsync(_store, Slot, detached);
		}

		public async Awaitable DiscardUnavailableCheckpointAsync(SkillProfile snapshot)
		{
			if (!_checkpointUnavailable)
				throw new InvalidOperationException("There is no unavailable skill checkpoint to discard.");
			if (_preserveStoredFile)
				throw new InvalidOperationException("Unsupported skill profile data is preserved unchanged.");
			if (snapshot == null)
				throw new ArgumentNullException(nameof(snapshot));

			var detached = snapshot.Copy();
			detached.sessionCheckpoint = null;
			detached.Validate();
			await LocalProfileDiagnostics.SaveAsync(_store, Slot, detached);
			_checkpointUnavailable = false;
		}

		private void ValidateCheckpoint(SessionCheckpoint checkpoint)
		{
			if (checkpoint == null)
				return;
			if (_curriculum == null)
				throw new ArgumentException("Skill session checkpoint validation requires the current curriculum.");

			checkpoint.Validate(_curriculum);
		}
	}
}