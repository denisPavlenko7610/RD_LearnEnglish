using System;
using LearnEnglish.Core;
using RD.Audio;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class BundledListeningPlayback : IListeningPlayback, IDisposable
	{
		private readonly Transform _owner;
		private readonly AudioService _audio;
		private readonly AudioManifestIndex _manifest;
		private AudioVoiceHandle _voice;
		private bool _disposed;

		public BundledListeningPlayback(Transform owner, AudioManifestIndex manifest)
		{
			if (!owner)
				throw new ArgumentNullException(nameof(owner));

			_owner = owner;
			_manifest = manifest ?? throw new ArgumentNullException(nameof(manifest));
			_audio = new AudioService(owner);
		}

		public bool IsAvailable => !_disposed && _owner && _owner.gameObject.activeInHierarchy;

		public AudioPlaybackResult Play(string audioId)
		{
			Stop();
			if (!IsAvailable)
				return AudioPlaybackResult.Unavailable;

			var record = _manifest.FindByAudioId(audioId) ?? _manifest.FindByLegacyExerciseId(audioId);
			if (record == null)
				return AudioPlaybackResult.Unavailable;

			var cue = Resources.Load<AudioCue>(record.cueResourcePath);
			if (cue == null)
				return AudioPlaybackResult.Unavailable;

			if (_audio.TryPlay(cue, out _voice, out var result))
				return AudioPlaybackResult.Started;

			return result == AudioPlayResult.NoPlayableClip || result == AudioPlayResult.InvalidCue
				? AudioPlaybackResult.Unavailable
				: AudioPlaybackResult.PlaybackFailed;
		}

		public void Stop()
		{
			_voice.Stop();
			_voice = default;
		}

		public void Dispose()
		{
			if (_disposed)
				return;

			Stop();
			_disposed = true;
			_audio.Dispose();
		}
	}
}
