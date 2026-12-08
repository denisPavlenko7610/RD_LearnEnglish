namespace LearnEnglish
{
	public interface IListeningPlayback
	{
		bool Play(string exerciseId);
		void Stop();
	}
}
