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
}
