#if UNITY_ANDROID || UNITY_EDITOR
using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using GoogleMobileAds.Ump.Api;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class AdMobInterstitialAds : IInterstitialAds, IDisposable
	{
		private const string TestUnitId = "ca-app-pub-3940256099942544/1033173712";
		private const string ReleaseUnitId = "ca-app-pub-7173647303121367/6424204742";
		private const float MaximumAdAgeSeconds = 3300f;
		private InterstitialAd _ad;
		private Action _onShown;
		private float _loadedAt;
		private bool _started;
		private bool _ready;
		private bool _loading;
		private bool _disposed;

		public event Action PrivacyOptionsChanged;

		public bool PrivacyOptionsRequired => _started &&
			ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;

		private static string UnitId => Debug.isDebugBuild ? TestUnitId : ReleaseUnitId;

		private bool HasFreshAd => _ad != null && _ad.CanShowAd() &&
			Time.realtimeSinceStartup - _loadedAt < MaximumAdAgeSeconds;

		public void Prepare()
		{
			if (_disposed)
				return;

			if (_ready)
			{
				Load();
				return;
			}
			if (_started)
				return;

			_started = true;
			MobileAdsEventExecutor.Initialize();
			ConsentInformation.Update(new ConsentRequestParameters(), error => Run(() => RequestConsent(error)));
		}

		public bool TryShow(Action onShown)
		{
			if (_disposed || _onShown != null || !HasFreshAd || !ConsentInformation.CanRequestAds())
				return false;

			_onShown = onShown ?? throw new ArgumentNullException(nameof(onShown));
			_ad.Show();
			return true;
		}

		public void ShowPrivacyOptions()
		{
			if (!PrivacyOptionsRequired)
				return;

			ConsentForm.ShowPrivacyOptionsForm(error => Run(() =>
			{
				LogConsentError(error);
				DestroyAd();
				PrivacyOptionsChanged?.Invoke();
				StartSdk();
			}));
		}

		public void Dispose()
		{
			_disposed = true;
			DestroyAd();
		}

		private void RequestConsent(FormError updateError)
		{
			LogConsentError(updateError);
			ConsentForm.LoadAndShowConsentFormIfRequired(error => Run(() =>
			{
				LogConsentError(error);
				PrivacyOptionsChanged?.Invoke();
				StartSdk();
			}));
		}

		private void StartSdk()
		{
			if (!ConsentInformation.CanRequestAds())
			{
				_started = _ready;
				return;
			}
			if (_ready)
			{
				Load();
				return;
			}

			MobileAds.SetRequestConfiguration(new RequestConfiguration { MaxAdContentRating = MaxAdContentRating.T });
			MobileAds.Initialize(_ => Run(() =>
			{
				_ready = true;
				MobileAds.SetApplicationMuted(true);
				Load();
			}));
		}

		private void Load()
		{
			if (_loading || _onShown != null || HasFreshAd || string.IsNullOrEmpty(UnitId) ||
				!ConsentInformation.CanRequestAds())
				return;

			DestroyAd();
			_loading = true;
			InterstitialAd.Load(UnitId, new AdRequest(), (ad, error) => Run(() => AcceptAd(ad, error)));
		}

		private void AcceptAd(InterstitialAd ad, LoadAdError error)
		{
			_loading = false;
			if (error != null || ad == null)
			{
				Debug.LogWarning("Interstitial ad was not loaded: " + error?.GetMessage());
				return;
			}
			if (_disposed)
			{
				ad.Destroy();
				return;
			}

			_ad = ad;
			_loadedAt = Time.realtimeSinceStartup;
			ad.OnAdFullScreenContentOpened += () => Run(() => _onShown?.Invoke());
			ad.OnAdFullScreenContentClosed += () => Run(FinishAd);
			ad.OnAdFullScreenContentFailed += _ => Run(FinishAd);
		}

		private void FinishAd()
		{
			_onShown = null;
			DestroyAd();
		}

		private void DestroyAd()
		{
			_ad?.Destroy();
			_ad = null;
		}

		private static void LogConsentError(FormError error)
		{
			if (error != null)
				Debug.LogWarning("Ad consent request failed: " + error.Message);
		}

		private static void Run(Action action) => MobileAdsEventExecutor.ExecuteInUpdate(action);
	}
}
#endif
