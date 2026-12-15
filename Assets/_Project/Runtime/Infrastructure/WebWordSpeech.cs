using System;
using System.Threading;
using UnityEngine;
using UnityEngine.Networking;

namespace LearnEnglish
{
	public sealed class WebWordSpeech : ISlowWordSpeech, IDisposable
	{
		private const string Endpoint = "https://translate.google.com/translate_tts?ie=UTF-8&client=tw-ob&tl=en&q=";
		private const float SlowPlaybackPitch = 0.8f;
		private readonly AudioSource _player;
		private readonly string _endpoint;
		private UnityWebRequest _request;
		private AudioClip _clip;
		private string _term;
		private bool _disposed;

		public WebWordSpeech(Transform owner) : this(owner, Endpoint)
		{
		}

		public WebWordSpeech(Transform owner, string endpoint)
		{
			if (!owner)
				throw new ArgumentNullException(nameof(owner));
			if (string.IsNullOrWhiteSpace(endpoint))
				throw new ArgumentException("An audio endpoint is required.", nameof(endpoint));

			_endpoint = endpoint;
			var host = new GameObject("Vocabulary pronunciation");
			host.transform.SetParent(owner, false);
			_player = host.AddComponent<AudioSource>();
			_player.playOnAwake = false;
		}

		public bool IsAvailable => !_disposed && _player && _player.isActiveAndEnabled && _player.gameObject.activeInHierarchy;
		public bool SupportsSlowPlayback => IsAvailable;

		public Awaitable<AudioPlaybackResult> SpeakAsync(string term, CancellationToken cancellationToken = default) =>
			SpeakAtPitchAsync(term, 1f, cancellationToken);

		public Awaitable<AudioPlaybackResult> SpeakSlowAsync(string term, CancellationToken cancellationToken = default) =>
			SpeakAtPitchAsync(term, SlowPlaybackPitch, cancellationToken);

		private async Awaitable<AudioPlaybackResult> SpeakAtPitchAsync(
			string term,
			float pitch,
			CancellationToken cancellationToken
		)
		{
			Stop();
			if (!IsAvailable || cancellationToken.IsCancellationRequested || string.IsNullOrWhiteSpace(term) || term.Length > 80)
				return AudioPlaybackResult.Unavailable;
			if (_clip && term == _term)
				return Play(_clip, pitch);

			using var request = UnityWebRequestMultimedia.GetAudioClip(_endpoint + Uri.EscapeDataString(term), AudioType.MPEG);
			_request = request;
			request.timeout = 7;
			try
			{
				var operation = request.SendWebRequest();
				while (!operation.isDone && _request == request)
				{
					if (cancellationToken.IsCancellationRequested)
					{
						request.Abort();
						return AudioPlaybackResult.Unavailable;
					}

					await Awaitable.NextFrameAsync();
				}
				if (cancellationToken.IsCancellationRequested || _request != request || !IsAvailable ||
					request.result != UnityWebRequest.Result.Success)
				{
					return cancellationToken.IsCancellationRequested || _request != request || !IsAvailable
						? AudioPlaybackResult.Unavailable
						: request.result == UnityWebRequest.Result.ConnectionError ||
						  request.result == UnityWebRequest.Result.ProtocolError
							? AudioPlaybackResult.NetworkError
							: AudioPlaybackResult.PlaybackFailed;
				}

				var clip = DownloadHandlerAudioClip.GetContent(request);
				if (!clip)
				{
					return AudioPlaybackResult.PlaybackFailed;
				}
				if (_clip)
				{
					UnityEngine.Object.Destroy(_clip);
				}
				_clip = clip;
				_term = term;
				return Play(clip, pitch);
			}
			catch (Exception error)
			{
				Debug.LogWarning("Pronunciation request failed: " + error.Message);
				return AudioPlaybackResult.PlaybackFailed;
			}
			finally
			{
				if (_request == request)
				{
					_request = null;
				}
			}
		}

		private AudioPlaybackResult Play(AudioClip clip, float pitch)
		{
			if (!_player || !clip || !_player.isActiveAndEnabled || clip.length <= 0f)
				return AudioPlaybackResult.PlaybackFailed;

			_player.pitch = pitch;
			_player.PlayOneShot(clip);
			return AudioPlaybackResult.Started;
		}

		public void Stop()
		{
			var request = _request;
			_request = null;
			request?.Abort();
			if (_player)
			{
				_player.Stop();
				_player.pitch = 1f;
			}
		}

		public void Dispose()
		{
			if (_disposed)
				return;

			_disposed = true;
			Stop();
			if (_clip)
			{
				UnityEngine.Object.Destroy(_clip);
				_clip = null;
			}
			if (_player)
			{
				UnityEngine.Object.Destroy(_player.gameObject);
			}
		}
	}
}
