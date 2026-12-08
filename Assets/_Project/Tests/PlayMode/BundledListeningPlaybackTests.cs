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
				Assert.That(playback.Play("a2.past.18"), Is.True);
				var sources = owner.GetComponentsInChildren<AudioSource>(true);
				Assert.That(sources.Count(source => source.clip != null), Is.EqualTo(1));
				Assert.That(playback.Play("a2.past.18"), Is.True);
				Assert.That(sources.Count(source => source.clip != null), Is.EqualTo(1));
				playback.Stop();
				Assert.That(sources.Any(source => source.clip != null), Is.False);
				Assert.That(playback.Play("a2.missing"), Is.False);
			}
			finally
			{
				Object.Destroy(owner);
			}
			yield return null;
		}
	}
}
