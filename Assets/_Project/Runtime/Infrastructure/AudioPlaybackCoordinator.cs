using System;
using System.Threading;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class AudioPlaybackCoordinator : IListeningPlayback, ISlowWordSpeech, IDisposable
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
		public bool SupportsSlowPlayback => !_disposed && (_speech as ISlowWordSpeech)?.SupportsSlowPlayback == true;

		public AudioPlaybackResult Play(string audioId)
		{
			Stop();
			return !_disposed && _listening.IsAvailable
				? _listening.Play(audioId)
				: AudioPlaybackResult.Unavailable;
		}

		public Awaitable<AudioPlaybackResult> SpeakAsync(
			string term,
			CancellationToken cancellationToken = default
		) => SpeakWithSpeedAsync(term, false, cancellationToken);

		public Awaitable<AudioPlaybackResult> SpeakSlowAsync(
			string term,
			CancellationToken cancellationToken = default
		) => SpeakWithSpeedAsync(term, true, cancellationToken);

		private async Awaitable<AudioPlaybackResult> SpeakWithSpeedAsync(
			string term,
			bool slow,
			CancellationToken cancellationToken
		)
		{
			Stop();
			var slowSpeech = _speech as ISlowWordSpeech;
			if (_disposed || _speech == null || !_speech.IsAvailable || cancellationToken.IsCancellationRequested ||
				(slow && (slowSpeech == null || !slowSpeech.SupportsSlowPlayback)))
				return AudioPlaybackResult.Unavailable;

			var speechCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
			_speechCancellation = speechCancellation;
			try
			{
				AudioPlaybackResult result = slow
					? await slowSpeech.SpeakSlowAsync(term, speechCancellation.Token)
					: await _speech.SpeakAsync(term, speechCancellation.Token);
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