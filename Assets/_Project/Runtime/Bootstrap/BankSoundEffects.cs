using System;
using RD.Audio;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class BankSoundEffects : ISoundEffects, IDisposable
	{
		private const int MaxVoices = 6;
		private readonly SoundBank _bank;
		private readonly AudioService _audio;

		public BankSoundEffects(SoundBank bank, Transform owner)
		{
			_bank = bank ? bank : throw new ArgumentNullException(nameof(bank));
			_audio = new AudioService(owner, new AudioServiceOptions(maxVoiceCount: MaxVoices, prewarmVoiceCount: 2));
		}

		public void Play(SoundEffect effect)
		{
			var cue = _bank.CueFor(effect);
			if (cue)
				_audio.TryPlay(cue, out _);
		}

		public void Dispose() => _audio.Dispose();
	}
}
