using System;
using System.Threading;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class AudioPlaybackCoordinator : IListeningPlayback, IWordSpeech, IDisposable
	{
		private readonly IListeningPlayback _listening;
		private readonly IWordSpeech _speech;
		private CancellationTokenSource _speechCancellation;
		private bool _disposed;

		public AudioPlaybackCoordinator(IListeningPlayback listening, IWordSpeech speech)
		{
			_listening = listening ?? throw new ArgumentNullException(nameof(listening));
			_speech = speech;
		}

		bool IListeningPlayback.IsAvailable => !_disposed && _listening.IsAvailable;
		bool IWordSpeech.IsAvailable => !_disposed && _speech != null && _speech.IsAvailable;

		public AudioPlaybackResult Play(string audioId)
		{
			Stop();
			return !_disposed && _listening.IsAvailable
				? _listening.Play(audioId)
				: AudioPlaybackResult.Unavailable;
		}

		public async Awaitable<AudioPlaybackResult> SpeakAsync(
			string term,
			CancellationToken cancellationToken = default
		)
		{
			Stop();
			if (_disposed || _speech == null || !_speech.IsAvailable || cancellationToken.IsCancellationRequested)
				return AudioPlaybackResult.Unavailable;

			var speechCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
			_speechCancellation = speechCancellation;
			try
			{
				AudioPlaybackResult result = await _speech.SpeakAsync(term, speechCancellation.Token);
				return speechCancellation.IsCancellationRequested ? AudioPlaybackResult.Unavailable : result;
			}
			finally
			{
				if (ReferenceEquals(_speechCancellation, speechCancellation))
					_speechCancellation = null;

				speechCancellation.Dispose();
			}
		}

		public void Stop()
		{
			var speechCancellation = _speechCancellation;
			_speechCancellation = null;
			speechCancellation?.Cancel();
			_speech?.Stop();
			_listening.Stop();
			speechCancellation?.Dispose();
		}

		public void Dispose()
		{
			if (_disposed)
				return;

			_disposed = true;
			Stop();
			(_speech as IDisposable)?.Dispose();
			if (!ReferenceEquals(_speech, _listening))
				(_listening as IDisposable)?.Dispose();
		}
	}
}