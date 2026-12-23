namespace LearnEnglish
{
	public enum SoundEffect
	{
		Tap,
		Correct,
		Wrong,
		Hint,
		LessonDone,
		Reward
	}

	public interface ISoundEffects
	{
		void Play(SoundEffect effect);
	}
}
