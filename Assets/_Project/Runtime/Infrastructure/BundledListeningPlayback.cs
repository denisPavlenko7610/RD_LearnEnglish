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

		public bool Play(string exerciseId)
		{
			Stop();
			var cue = Resources.Load<AudioCue>("Listening/A2/" + exerciseId);
			return cue != null && _audio.TryPlay(cue, out _voice);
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
