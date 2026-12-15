using System.Threading;
using UnityEngine;

namespace LearnEnglish
{
	public interface IWordSpeech
	{
		bool IsAvailable { get; }
		Awaitable<AudioPlaybackResult> SpeakAsync(string term, CancellationToken cancellationToken = default);
		void Stop();
	}

	public interface ISlowWordSpeech : IWordSpeech
	{
		bool SupportsSlowPlayback { get; }
		Awaitable<AudioPlaybackResult> SpeakSlowAsync(string term, CancellationToken cancellationToken = default);
	}
}
