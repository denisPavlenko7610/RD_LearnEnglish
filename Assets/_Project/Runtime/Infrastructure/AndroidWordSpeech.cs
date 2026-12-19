#if UNITY_ANDROID && !UNITY_EDITOR
using System;
using UnityEngine;

namespace LearnEnglish
{
	internal sealed class AndroidWordSpeech : IWordSpeech, IDisposable
	{
		private readonly AndroidJavaObject _engine;
		private bool _disposed;
		private int _availability;

		public AndroidWordSpeech()
		{
			using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			using var context = player.GetStatic<AndroidJavaObject>("currentActivity");
			_engine = new AndroidJavaObject("com.rdragon.learnenglish.speech.OfflineWordSpeech", context);
		}

		public bool IsAvailable
		{
			get
			{
				if (_disposed)
					return false;
				if (_availability == 0)
				{
					try
					{
						_availability = _engine.Call<int>("getAvailability");
					}
					catch (AndroidJavaException error)
					{
						_availability = -1;
						Debug.LogWarning("Offline Android speech is unavailable: " + error.Message);
					}
				}
				return _availability > 0;
			}
		}

		public bool TrySpeak(string term) =>
			IsAvailable && !string.IsNullOrWhiteSpace(term) && _engine.Call<bool>("speak", term);

		public void Stop()
		{
			if (_disposed || _availability <= 0)
				return;
			try
			{
				_engine.Call("stop");
			}
			catch (AndroidJavaException error)
			{
				Debug.LogWarning("Could not stop offline Android speech: " + error.Message);
			}
		}

		public void Dispose()
		{
			if (_disposed)
				return;
			_disposed = true;

			try
			{
				_engine.Call("shutdown");
			}
			catch (AndroidJavaException error)
			{
				Debug.LogWarning("Could not release offline Android speech: " + error.Message);
			}
			finally
			{
				_engine.Dispose();
			}
		}
	}
}
#endif