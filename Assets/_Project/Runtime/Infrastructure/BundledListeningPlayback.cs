using System;
using RD.Audio;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class BundledListeningPlayback : IListeningPlayback, IDisposable
	{
		private readonly AudioService _audio;
		private AudioVoiceHandle _voice;

		public BundledListeningPlayback(Transform owner)
		{
			_audio = new AudioService(owner);
		}

		public AudioPlaybackResult Play(string exerciseId)
		{
			Stop();
			var cue = Resources.Load<AudioCue>("Listening/A2/" + exerciseId);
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
			Stop();
			_audio.Dispose();
		}
	}
}
