using System;

namespace LearnEnglish
{
	public interface IInterstitialAds
	{
		event Action PrivacyOptionsChanged;
		bool PrivacyOptionsRequired { get; }
		void Prepare();
		bool TryShow(Action onShown);
		void ShowPrivacyOptions();
	}
}
