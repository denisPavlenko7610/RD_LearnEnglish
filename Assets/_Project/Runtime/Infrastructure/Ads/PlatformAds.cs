namespace LearnEnglish
{
	public static class PlatformAds
	{
		public static IInterstitialAds Create()
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			return new AdMobInterstitialAds();
#else
			return null;
#endif
		}
	}
}
