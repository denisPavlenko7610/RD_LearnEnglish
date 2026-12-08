using System.Collections;
using System.Linq;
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
		[UnityTest]
		public IEnumerator BundledListeningCanPlayReplayAndStop()
		{
			var owner = new GameObject(nameof(BundledListeningPlaybackTests));
			try
			{
				using var playback = new BundledListeningPlayback(owner.transform);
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
