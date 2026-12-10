namespace LearnEnglish
{
	public enum AudioPlaybackResult
	{
		Started,
		Unavailable,
		NetworkError,
		PlaybackFailed
	}

	public interface IListeningPlayback
	{
		bool IsAvailable { get; }
		AudioPlaybackResult Play(string audioId);
		void Stop();
	}
}
