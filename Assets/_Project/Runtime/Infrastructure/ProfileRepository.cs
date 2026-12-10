using System;
using System.Collections.Generic;
using System.IO;
using LearnEnglish.Core;
using RD.Save;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class ProfileRepository : IProfileRepository
	{
		public const string Slot = "adult-english-v1";
		private readonly SaveStore _store;
		private readonly Curriculum _curriculum;
		private bool _checkpointUnavailable;

		public ProfileRepository(SaveStore store, Curriculum curriculum)
		{
			_store = store;
			_curriculum = curriculum;
		}

		public async Awaitable<Profile> LoadAsync()
		{
			return (await LoadStateAsync()).profile;
		}

		public async Awaitable<ProfileSaveState> LoadStateAsync()
		{
			_checkpointUnavailable = false;
			try
			{
				var document = await _store.LoadAsync<ProfileDocument>(
					Slot,
					data =>
					{
						try
						{
							if (data == null)
								throw new ArgumentException("Empty profile.");

							data.ToProfile().Validate(_curriculum);
						}
						catch (ArgumentException error)
						{
							throw new InvalidSaveDataException(
								"Invalid English profile; original files preserved.",
								error
							);
						}
					}
				);
				var checkpoint = document.CheckpointOrNull;
				try
				{
					checkpoint?.Validate(_curriculum);
				}
				catch (ArgumentException)
				{
					_checkpointUnavailable = true;
					return new ProfileSaveState
					{
						profile = document.ToProfile(),
						checkpointUnavailable = true
					};
				}

				return new ProfileSaveState
				{
					profile = document.ToProfile(),
					checkpoint = checkpoint?.Copy()
				};
			}
			catch (FileNotFoundException)
			{
				return new ProfileSaveState();
			}
		}

		public Awaitable SaveAsync(Profile snapshot) => SaveAsync(snapshot, null);

		public async Awaitable SaveAsync(Profile snapshot, SessionCheckpoint checkpoint)
		{
			if (_checkpointUnavailable)
				throw new InvalidOperationException("Unavailable checkpoint must be explicitly discarded before saving.");

			await WriteAsync(snapshot, checkpoint);
		}

		public async Awaitable DiscardUnavailableCheckpointAsync(Profile snapshot)
		{
			if (!_checkpointUnavailable)
				throw new InvalidOperationException("There is no unavailable checkpoint to discard.");

			await WriteAsync(snapshot, null);
			_checkpointUnavailable = false;
		}

		private async Awaitable WriteAsync(Profile snapshot, SessionCheckpoint checkpoint)
		{
			snapshot.Validate(_curriculum);
			checkpoint?.Validate(_curriculum);
			var detached = snapshot.Copy();
			await _store.SaveAsync(
				Slot,
				new ProfileDocument
				{
					version = detached.version, attempts = detached.attempts, lastUnit = detached.lastUnit,
					items = detached.items, recentReviews = detached.recentReviews,
					checkpoint = checkpoint?.Copy()
				}
			);
		}
	}

	[Serializable]
	public sealed class ProfileDocument
	{
		public int version;
		public int attempts;
		public string lastUnit;
		public List<ExerciseProgress> items;
		public List<bool> recentReviews;
		public SessionCheckpoint checkpoint;
		public SessionCheckpoint CheckpointOrNull
		{
			get
			{
				checkpoint?.Normalize();
				return checkpoint == null || checkpoint.IsEmpty ? null : checkpoint;
			}
		}

		public Profile ToProfile() => new()
		{
			version = version, attempts = attempts, lastUnit = lastUnit, items = items, recentReviews = recentReviews
		};

		public ProfileSaveState ToSaveState() => new()
		{
			profile = ToProfile(), checkpoint = CheckpointOrNull?.Copy()
		};
	}
}