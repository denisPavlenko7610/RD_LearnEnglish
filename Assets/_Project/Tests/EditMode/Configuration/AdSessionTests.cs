using System;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class AdSessionTests
	{
		[TestCase("ads")]
		[TestCase("settings")]
		[TestCase("clock")]
		[TestCase("save")]
		public void ConstructorRejectsNullRequiredDependencies(string argumentName)
		{
			IInterstitialAds ads = new FakeAds();
			SettingsSession settings = new(new StubSettings(), new AppSettings());
			IClock clock = new SystemClock();
			Action save = () => { };
			switch (argumentName)
			{
				case "ads":
					ads = null;
					break;
				case "settings":
					settings = null;
					break;
				case "clock":
					clock = null;
					break;
				case "save":
					save = null;
					break;
			}

			var exception = Assert.Throws<ArgumentNullException>(() => new AdSession(ads, settings, clock, save));

			Assert.That(exception.ParamName, Is.EqualTo(argumentName));
		}

		private sealed class StubSettings : ISettingsRepository
		{
			public bool WritesBlocked => false;

			public Awaitable<AppSettings> LoadAsync() => throw new NotSupportedException();

			public Awaitable SaveAsync(AppSettings snapshot) => throw new NotSupportedException();
		}

		private sealed class FakeAds : IInterstitialAds
		{
			public event Action PrivacyOptionsChanged
			{
				add { }
				remove { }
			}

			public bool PrivacyOptionsRequired => false;

			public void Prepare() { }

			public bool TryShow(Action onShown) => false;

			public void ShowPrivacyOptions() { }
		}
	}
}