using System;
using System.Collections.Generic;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class AudioManifest
	{
		public const int CurrentSchemaVersion = 1;
		public int schemaVersion;
		public AudioManifestRecord[] records = Array.Empty<AudioManifestRecord>();

		public void Validate()
		{
			if (schemaVersion != CurrentSchemaVersion || records == null || records.Length == 0)
				throw new ArgumentException("Audio manifest has an unsupported version or no records.");

			var audioIds = new HashSet<string>(StringComparer.Ordinal);
			var legacyExerciseIds = new HashSet<string>(StringComparer.Ordinal);
			foreach (var record in records)
			{
				if (record == null)
					throw new ArgumentException("Audio manifest contains a null record.");

				record.Validate();
				if (!audioIds.Add(record.audioId))
					throw new ArgumentException("Duplicate audio ID " + record.audioId + ".");
				if (!string.IsNullOrEmpty(record.legacyExerciseId) &&
					!legacyExerciseIds.Add(record.legacyExerciseId))
					throw new ArgumentException("Duplicate legacy audio exercise ID " + record.legacyExerciseId + ".");
			}
		}
	}

	[Serializable]
	public sealed class AudioManifestRecord
	{
		public string audioId;
		public string legacyExerciseId;
		public string clipPath;
		public string cueResourcePath;
		public string transcript;
		public string transcriptExerciseId;
		public string voice;
		public string voiceExerciseId;
		public string source;
		public string license;

		public void Validate()
		{
			if (string.IsNullOrWhiteSpace(audioId) || audioId != audioId.Trim() ||
				!IsSafePath(clipPath, true) || !IsSafePath(cueResourcePath, false) ||
				!HasExactlyOneValue(transcript, transcriptExerciseId) ||
				!HasExactlyOneValue(voice, voiceExerciseId) ||
				string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(license) ||
				(!string.IsNullOrEmpty(legacyExerciseId) && legacyExerciseId != legacyExerciseId.Trim()))
				throw new ArgumentException("Invalid audio manifest record " + (audioId ?? "<missing>") + ".");
		}

		private static bool HasExactlyOneValue(string value, string reference) =>
			string.IsNullOrWhiteSpace(value) != string.IsNullOrWhiteSpace(reference);

		private static bool IsSafePath(string path, bool requireAssetPath)
		{
			if (string.IsNullOrWhiteSpace(path) || path.StartsWith("/", StringComparison.Ordinal) ||
				path.Contains('\\') || path.Contains(':') ||
				(requireAssetPath && !path.StartsWith("Assets/", StringComparison.Ordinal)))
				return false;

			string[] segments = path.Split('/');
			foreach (string segment in segments)
				if (string.IsNullOrWhiteSpace(segment) || segment == "." || segment == "..")
					return false;

			return true;
		}
	}

	public sealed class AudioManifestIndex
	{
		private readonly Dictionary<string, AudioManifestRecord> _recordsByAudioId;
		private readonly Dictionary<string, AudioManifestRecord> _recordsByLegacyExerciseId;

		private AudioManifestIndex(
			Dictionary<string, AudioManifestRecord> recordsByAudioId,
			Dictionary<string, AudioManifestRecord> recordsByLegacyExerciseId
		)
		{
			_recordsByAudioId = recordsByAudioId;
			_recordsByLegacyExerciseId = recordsByLegacyExerciseId;
		}

		public static AudioManifestIndex Build(AudioManifest manifest)
		{
			if (manifest == null)
				throw new ArgumentNullException(nameof(manifest));

			manifest.Validate();
			var recordsByAudioId = new Dictionary<string, AudioManifestRecord>(StringComparer.Ordinal);
			var recordsByLegacyExerciseId = new Dictionary<string, AudioManifestRecord>(StringComparer.Ordinal);
			foreach (var record in manifest.records)
			{
				recordsByAudioId.Add(record.audioId, record);
				if (!string.IsNullOrEmpty(record.legacyExerciseId))
					recordsByLegacyExerciseId.Add(record.legacyExerciseId, record);
			}

			foreach (var pair in recordsByLegacyExerciseId)
				if (recordsByAudioId.TryGetValue(pair.Key, out var record) && !ReferenceEquals(record, pair.Value))
					throw new ArgumentException("Legacy audio exercise ID conflicts with audio ID " + pair.Key + ".");

			return new AudioManifestIndex(recordsByAudioId, recordsByLegacyExerciseId);
		}

		public AudioManifestRecord FindByAudioId(string audioId) =>
			!string.IsNullOrEmpty(audioId) && _recordsByAudioId.TryGetValue(audioId, out var record) ? record : null;

		public AudioManifestRecord FindByLegacyExerciseId(string exerciseId) =>
			!string.IsNullOrEmpty(exerciseId) && _recordsByLegacyExerciseId.TryGetValue(exerciseId, out var record)
				? record
				: null;
	}
}