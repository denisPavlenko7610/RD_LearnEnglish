using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using LearnEnglish.Core;
using RD.Save;
using UnityEngine;
using Stopwatch = System.Diagnostics.Stopwatch;

namespace LearnEnglish
{
	public sealed class ProfileRepository : IProfileRepository
	{
		public const string Slot = "adult-english-v1";
		private readonly SaveStore _store;
		private readonly Curriculum _curriculum;
		private bool _preserveStoredFile;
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
			_preserveStoredFile = false;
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
					checkpoint = checkpoint?.WithoutChangedPersonalEntries(_curriculum);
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
			catch (InvalidSaveDataException)
			{
				_preserveStoredFile = true;
				throw;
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
			if (_preserveStoredFile)
				throw new InvalidOperationException("Unsupported English profile data is preserved unchanged.");

			snapshot.Validate(_curriculum);
			checkpoint?.Validate(_curriculum);
			var detached = snapshot.Copy();
			var document = new ProfileDocument
			{
				version = detached.version, attempts = detached.attempts, lastUnit = detached.lastUnit,
				courseStartLevel = detached.courseStartLevel, courseUnit = detached.courseUnit,
				items = detached.items, recentReviews = detached.recentReviews,
				confirmedLessons = detached.confirmedLessons,
				checkpoint = checkpoint?.Copy()
			};
			await LocalProfileDiagnostics.SaveAsync(
				_store,
				Slot,
				document
			);
		}
	}

	[Serializable]
	public sealed class ProfileDocument
	{
		public int version;
		public int attempts;
		public string lastUnit;
		public string courseStartLevel;
		public string courseUnit;
		public List<ExerciseProgress> items;
		public List<bool> recentReviews;
		public List<string> confirmedLessons;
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
			version = version, attempts = attempts, lastUnit = lastUnit, items = items, recentReviews = recentReviews,
			courseStartLevel = courseStartLevel ?? "", courseUnit = courseUnit ?? "",
			confirmedLessons = confirmedLessons ?? new List<string>()
		};

		public ProfileSaveState ToSaveState() => new()
		{
			profile = ToProfile(), checkpoint = CheckpointOrNull?.Copy()
		};
	}

	public readonly struct ProfileSaveMetrics
	{
		public int JsonUtf8Bytes { get; }
		public double ElapsedMilliseconds { get; }
		public bool IsMeasured { get; }

		public ProfileSaveMetrics(int jsonUtf8Bytes, double elapsedMilliseconds, bool isMeasured)
		{
			JsonUtf8Bytes = jsonUtf8Bytes;
			ElapsedMilliseconds = elapsedMilliseconds;
			IsMeasured = isMeasured;
		}
	}

	public static class LocalProfileDiagnostics
	{
		public static int GetJsonUtf8ByteCount<T>(T snapshot)
		{
			if (ReferenceEquals(snapshot, null))
				throw new ArgumentNullException(nameof(snapshot));

			return Encoding.UTF8.GetByteCount(JsonUtility.ToJson(snapshot));
		}

		public static async Awaitable<ProfileSaveMetrics> SaveAsync<T>(SaveStore store, string slot, T snapshot)
		{
			if (store == null)
				throw new ArgumentNullException(nameof(store));

#if UNITY_EDITOR || DEVELOPMENT_BUILD
			int jsonUtf8Bytes = GetJsonUtf8ByteCount(snapshot);
			long startTimestamp = Stopwatch.GetTimestamp();
			await store.SaveAsync(slot, snapshot);
			double elapsedMilliseconds = (Stopwatch.GetTimestamp() - startTimestamp) * 1000d / Stopwatch.Frequency;
			Debug.Log("Local profile save: slot=" + slot + "; jsonUtf8Bytes=" + jsonUtf8Bytes + "; elapsedMs=" +
				elapsedMilliseconds.ToString("F3", CultureInfo.InvariantCulture));
			return new ProfileSaveMetrics(jsonUtf8Bytes, elapsedMilliseconds, true);
#else
			await store.SaveAsync(slot, snapshot);
			return new ProfileSaveMetrics(0, 0d, false);
#endif
		}

		public static void LogLearningActivity(SkillProfile profile)
		{
#if UNITY_EDITOR || DEVELOPMENT_BUILD
			string aggregate = LearningDiagnostics.Format(profile);
			if (aggregate != "none")
				Debug.Log("Local learning aggregates (mode/outcome/count/seconds): " + aggregate);
#endif
		}
	}
}