using System;
using UnityEngine;

namespace LearnEnglish
{
	public static class SystemWordSpeech
	{
		public static IWordSpeech Create()
		{
			try
			{
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
				return new WindowsWordSpeech();
#elif UNITY_ANDROID && !UNITY_EDITOR
				return new AndroidWordSpeech();
#else
				return null;
#endif
			}
			catch (Exception error)
			{
				Debug.LogWarning("Offline speech initialization failed: " + error.Message);
				return null;
			}
		}
	}
}
