using System;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class AdSession
	{
		private readonly IInterstitialAds _ads;
		private readonly SettingsSession _settings;
		private readonly IClock _clock;
		private readonly Action _save;

		public AdSession(IInterstitialAds ads, SettingsSession settings, IClock clock, Action save)
		{
			_ads = ads ?? throw new ArgumentNullException(nameof(ads));
			_settings = settings ?? throw new ArgumentNullException(nameof(settings));
			_clock = clock ?? throw new ArgumentNullException(nameof(clock));
			_save = save ?? throw new ArgumentNullException(nameof(save));
		}

		public void Start()
		{
			if (_settings.AdsStarted)
				Guard(_ads.Prepare);
		}

		public void FinishSession()
		{
			_settings.RecordFinishedSession();
			_save();
			if (!_settings.AdsStarted)
				return;

			Guard(() =>
			{
				if (!_settings.IsAdDue(_clock.UtcNow) || !_ads.TryShow(RecordShown))
					_ads.Prepare();
			});
		}

		private void RecordShown()
		{
			_settings.RecordAd(_clock.UtcNow);
			_save();
		}

		private static void Guard(Action action)
		{
			try
			{
				action();
			}
			catch (Exception error)
			{
				Debug.LogWarning("Ad request failed: " + error);
			}
		}
	}
}
