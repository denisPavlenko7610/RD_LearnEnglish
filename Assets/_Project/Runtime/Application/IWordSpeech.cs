using UnityEngine;

namespace LearnEnglish
{
	public interface IWordSpeech
	{
		Awaitable<AudioPlaybackResult> SpeakAsync(string term);
		void Stop();
	}
}
