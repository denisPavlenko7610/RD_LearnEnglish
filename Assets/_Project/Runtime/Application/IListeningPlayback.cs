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
		AudioPlaybackResult Play(string exerciseId);
		void Stop();
	}
}
