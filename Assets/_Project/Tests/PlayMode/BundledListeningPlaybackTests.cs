using System.Collections;
using System.Linq;
using System.Threading;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LearnEnglish.PlayTests
{
#if UNITY_EDITOR
	[PrebuildSetup("LearnEnglish.Editor.PlayFromBootTestScope")]
	[PostBuildCleanup("LearnEnglish.Editor.PlayFromBootTestScope")]
#endif
	public sealed class BundledListeningPlaybackTests
	{
		private sealed class PendingWordSpeech : ISlowWordSpeech
		{
			public bool IsAvailable => true;
			public bool SupportsSlowPlayback => true;
			public bool Started { get; private set; }
			public bool SlowStarted { get; private set; }
			public bool IsPlaying { get; private set; }
			public bool WasCancelled { get; private set; }

			public async Awaitable<AudioPlaybackResult> SpeakAsync(
				string term,
				CancellationToken cancellationToken = default
			)
			{
				Started = true;
				IsPlaying = true;
				while (!cancellationToken.IsCancellationRequested)
					await Awaitable.NextFrameAsync();

				WasCancelled = true;
				IsPlaying = false;
				return AudioPlaybackResult.Unavailable;
			}

			public async Awaitable<AudioPlaybackResult> SpeakSlowAsync(
				string term,
				CancellationToken cancellationToken = default
			)
			{
				SlowStarted = true;
				return await SpeakAsync(term, cancellationToken);
			}

			public void Stop() => IsPlaying = false;
		}

		[UnityTest]
		public IEnumerator DailyStandupAudioIdResolvesToTheBundledOfflineClip()
		{
			var owner = new GameObject(nameof(DailyStandupAudioIdResolvesToTheBundledOfflineClip));
			try
			{
				var curriculum = JsonUtility.FromJson<Curriculum>(
					Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
				);
				var exercise = curriculum.units.Single(unit => unit.id == "b1.daily-standup")
					.exercises.Single(card => card.id == "b1.daily-standup.listening");
				var manifest = JsonUtility.FromJson<AudioManifest>(
					Resources.Load<TextAsset>(EnglishBootstrap.AudioManifestResource).text
				);
				using var playback = new BundledListeningPlayback(owner.transform, AudioManifestIndex.Build(manifest));

				Assert.That(playback.Play(exercise.AudioPlaybackId), Is.EqualTo(AudioPlaybackResult.Started));
				var source = owner.GetComponentsInChildren<AudioSource>(true).Single(item => item.clip != null);
				Assert.That(source.clip.length, Is.GreaterThan(0f));
				playback.Stop();
			}
			finally
			{
				Object.Destroy(owner);
			}
			yield return null;
		}

		[UnityTest]
		public IEnumerator BundledListeningCanPlayReplayAndStop()
		{
			var owner = new GameObject(nameof(BundledListeningPlaybackTests));
			try
			{
				var manifest = JsonUtility.FromJson<AudioManifest>(
					Resources.Load<TextAsset>(EnglishBootstrap.AudioManifestResource).text
				);
				using var playback = new BundledListeningPlayback(owner.transform, AudioManifestIndex.Build(manifest));
				Assert.That(playback.Play("a2.past.18"), Is.EqualTo(AudioPlaybackResult.Started));
				var sources = owner.GetComponentsInChildren<AudioSource>(true);
				Assert.That(sources.Count(source => source.clip != null), Is.EqualTo(1));
				Assert.That(playback.Play("a2.past.18"), Is.EqualTo(AudioPlaybackResult.Started));
				Assert.That(sources.Count(source => source.clip != null), Is.EqualTo(1));
				playback.Stop();
				Assert.That(sources.Any(source => source.clip != null), Is.False);
				Assert.That(playback.Play("a2.missing"), Is.EqualTo(AudioPlaybackResult.Unavailable));
			}
			finally
			{
				Object.Destroy(owner);
			}
			yield return null;
		}

		[UnityTest]
		public IEnumerator SwitchingBetweenListeningAndSpeechStopsThePreviousPlayback()
		{
			var owner = new GameObject(nameof(SwitchingBetweenListeningAndSpeechStopsThePreviousPlayback));
			AudioPlaybackCoordinator playback = null;
			var speech = new PendingWordSpeech();
			try
			{
				var manifest = JsonUtility.FromJson<AudioManifest>(
					Resources.Load<TextAsset>(EnglishBootstrap.AudioManifestResource).text
				);
				playback = new AudioPlaybackCoordinator(
					new BundledListeningPlayback(owner.transform, AudioManifestIndex.Build(manifest)),
					speech
				);

				Assert.That(((IListeningPlayback)playback).IsAvailable, Is.True);
				Assert.That(((IWordSpeech)playback).IsAvailable, Is.True);
				Assert.That(playback.Play("a2.past.18"), Is.EqualTo(AudioPlaybackResult.Started));
				var sources = owner.GetComponentsInChildren<AudioSource>(true);
				Assert.That(sources.Count(source => source.clip != null), Is.EqualTo(1));

				var speechRequest = playback.SpeakAsync("test").GetAwaiter();
				yield return null;
				Assert.That(speech.Started, Is.True);
				Assert.That(speech.IsPlaying, Is.True);
				Assert.That(sources.Any(source => source.clip != null), Is.False);

				Assert.That(playback.Play("a2.past.18"), Is.EqualTo(AudioPlaybackResult.Started));
				Assert.That(speech.IsPlaying, Is.False);
				Assert.That(sources.Count(source => source.clip != null), Is.EqualTo(1));
				for (int frame = 0; frame < 5 && !speechRequest.IsCompleted; frame++)
					yield return null;

				Assert.That(speechRequest.IsCompleted, Is.True);
				Assert.That(speechRequest.GetResult(), Is.EqualTo(AudioPlaybackResult.Unavailable));
				Assert.That(speech.WasCancelled, Is.True);

				playback.Stop();
				Assert.That(sources.Any(source => source.clip != null), Is.False);
			}
			finally
			{
				playback?.Dispose();
				Object.Destroy(owner);
			}
			yield return null;
		}

		[UnityTest]
		public IEnumerator DisposingCoordinatorCancelsPendingSpeechAndDisablesPlayback()
		{
			var owner = new GameObject(nameof(DisposingCoordinatorCancelsPendingSpeechAndDisablesPlayback));
			AudioPlaybackCoordinator playback = null;
			var speech = new PendingWordSpeech();
			try
			{
				var manifest = JsonUtility.FromJson<AudioManifest>(
					Resources.Load<TextAsset>(EnglishBootstrap.AudioManifestResource).text
				);
				playback = new AudioPlaybackCoordinator(
					new BundledListeningPlayback(owner.transform, AudioManifestIndex.Build(manifest)),
					speech
				);
				var request = playback.SpeakAsync("dispose probe").GetAwaiter();
				yield return null;
				Assert.That(speech.IsPlaying, Is.True);

				playback.Dispose();
				for (int frame = 0; frame < 5 && !request.IsCompleted; frame++)
					yield return null;

				Assert.That(request.IsCompleted, Is.True);
				Assert.That(request.GetResult(), Is.EqualTo(AudioPlaybackResult.Unavailable));
				Assert.That(speech.WasCancelled, Is.True);
				Assert.That(((IListeningPlayback)playback).IsAvailable, Is.False);
				Assert.That(((IWordSpeech)playback).IsAvailable, Is.False);
				Assert.That(playback.Play("a2.past.18"), Is.EqualTo(AudioPlaybackResult.Unavailable));
			}
			finally
			{
				playback?.Dispose();
				Object.Destroy(owner);
			}
			yield return null;
		}

		[UnityTest]
		public IEnumerator CoordinatorForwardsSlowSpeechAndCancelsItOnStop()
		{
			var owner = new GameObject(nameof(CoordinatorForwardsSlowSpeechAndCancelsItOnStop));
			AudioPlaybackCoordinator playback = null;
			var speech = new PendingWordSpeech();
			try
			{
				var manifest = JsonUtility.FromJson<AudioManifest>(
					Resources.Load<TextAsset>(EnglishBootstrap.AudioManifestResource).text
				);
				playback = new AudioPlaybackCoordinator(
					new BundledListeningPlayback(owner.transform, AudioManifestIndex.Build(manifest)),
					speech
				);

				Assert.That(playback.SupportsSlowPlayback, Is.True);
				var request = playback.SpeakSlowAsync("slow sample").GetAwaiter();
				yield return null;
				Assert.That(speech.SlowStarted, Is.True);
				Assert.That(speech.IsPlaying, Is.True);

				playback.Stop();
				for (int frame = 0; frame < 5 && !request.IsCompleted; frame++)
					yield return null;

				Assert.That(request.IsCompleted, Is.True);
				Assert.That(request.GetResult(), Is.EqualTo(AudioPlaybackResult.Unavailable));
				Assert.That(speech.WasCancelled, Is.True);
			}
			finally
			{
				playback?.Dispose();
				Object.Destroy(owner);
			}
			yield return null;
		}

		[UnityTest]
		public IEnumerator CancellingWebSpeechAbortsItsPendingRequest()
		{
			var owner = new GameObject(nameof(CancellingWebSpeechAbortsItsPendingRequest));
			var speech = new WebWordSpeech(owner.transform, "http://127.0.0.1:1/?q=");
			using var cancellation = new CancellationTokenSource();
			try
			{
				var request = speech.SpeakAsync("cancel probe", cancellation.Token).GetAwaiter();
				cancellation.Cancel();
				for (int frame = 0; frame < 10 && !request.IsCompleted; frame++)
					yield return null;

				Assert.That(request.IsCompleted, Is.True);
				Assert.That(request.GetResult(), Is.EqualTo(AudioPlaybackResult.Unavailable));
				Assert.That(speech.IsAvailable, Is.True);
			}
			finally
			{
				speech.Dispose();
				Object.Destroy(owner);
			}
			yield return null;
		}

		[UnityTest]
		public IEnumerator OfflineWebSpeechReturnsNetworkErrorWithinRequestTimeout()
		{
			var owner = new GameObject(nameof(OfflineWebSpeechReturnsNetworkErrorWithinRequestTimeout));
			var speech = new WebWordSpeech(owner.transform, "http://127.0.0.1:1/?q=");
			try
			{
				var request = speech.SpeakAsync("offline probe").GetAwaiter();
				float deadline = Time.realtimeSinceStartup + 9f;
				while (!request.IsCompleted && Time.realtimeSinceStartup < deadline)
					yield return null;

				Assert.That(request.IsCompleted, Is.True, "Offline TTS exceeded its bounded request timeout.");
				Assert.That(request.GetResult(), Is.EqualTo(AudioPlaybackResult.NetworkError));
			}
			finally
			{
				speech.Dispose();
				Object.Destroy(owner);
			}
			yield return null;
		}
	}
}
