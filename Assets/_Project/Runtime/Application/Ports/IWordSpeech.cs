namespace LearnEnglish
{
	public interface IWordSpeech
	{
		bool IsAvailable { get; }
		bool TrySpeak(string term);
		void Stop();
	}
}
