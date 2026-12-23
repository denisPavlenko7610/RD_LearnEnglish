using RD.Audio;
using UnityEngine;

namespace LearnEnglish
{
	[CreateAssetMenu(fileName = "SoundBank", menuName = "Learn English/Sound Bank")]
	public sealed class SoundBank : ScriptableObject
	{
		[SerializeField] private AudioCue _tap;
		[SerializeField] private AudioCue _correct;
		[SerializeField] private AudioCue _wrong;
		[SerializeField] private AudioCue _hint;
		[SerializeField] private AudioCue _lessonDone;
		[SerializeField] private AudioCue _reward;

		public AudioCue CueFor(SoundEffect effect) => effect switch
		{
			SoundEffect.Tap => _tap,
			SoundEffect.Correct => _correct,
			SoundEffect.Wrong => _wrong,
			SoundEffect.Hint => _hint,
			SoundEffect.LessonDone => _lessonDone,
			SoundEffect.Reward => _reward,
			_ => null
		};
	}
}
