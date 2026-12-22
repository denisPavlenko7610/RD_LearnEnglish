using System;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class AdPolicyTests
	{
		private static readonly DateTime Morning = new(2026, 12, 22, 8, 0, 0, DateTimeKind.Utc);

		[Test]
		public void FirstAdAppearsOnlyAfterTheEighthFinishedSession()
		{
			var ads = new FakeAds();
			var clock = new FixedClock { UtcNow = Morning };
			var session = CreateSession(ads, clock, new AppSettings());
			session.Start();
			for (int i = 1; i < AdHistory.AdFreeSessions; i++)
				session.FinishSession();

			Assert.That(ads.Prepared, Is.Zero);
			for (int i = 0; i < AdHistory.SessionsPerAd; i++)
				session.FinishSession();

			Assert.That(ads.Prepared, Is.GreaterThan(0));
			Assert.That(ads.Shown, Is.Zero);
			session.FinishSession();
			Assert.That(ads.Shown, Is.EqualTo(1));
		}

		[Test]
		public void ThirtyLessonsInOneDayShowTwoAds()
		{
			var ads = new FakeAds();
			var clock = new FixedClock { UtcNow = Morning };
			var session = CreateSession(ads, clock, new AppSettings());
			for (int i = 0; i < 30; i++)
			{
				session.FinishSession();
				clock.UtcNow = clock.UtcNow.AddMinutes(10);
			}

			Assert.That(ads.Shown, Is.EqualTo(AdHistory.MaxAdsPerDay));
			clock.UtcNow = Morning.AddDays(1);
			session.FinishSession();
			Assert.That(ads.Shown, Is.EqualTo(AdHistory.MaxAdsPerDay + 1));
		}

		[Test]
		public void QuickLessonsRespectTheMinimumInterval()
		{
			var history = StartedHistory();
			history.RecordAd(Morning);
			for (int i = 0; i < AdHistory.SessionsPerAd; i++)
				history.RecordFinishedSession();

			Assert.That(history.IsAdDue(Morning.AddMinutes(19)), Is.False);
			Assert.That(history.IsAdDue(Morning.AddMinutes(20)), Is.True);
		}

		[Test]
		public void MissingAdNeverCountsAndNeverBlocks()
		{
			var ads = new FakeAds { Available = false };
			var settings = new AppSettings { ads = StartedHistory() };
			var session = CreateSession(ads, new FixedClock { UtcNow = Morning }, settings);
			for (int i = 0; i < 4; i++)
				Assert.DoesNotThrow(session.FinishSession);

			Assert.That(ads.Shown, Is.Zero);
			ads.Available = true;
			session.FinishSession();
			Assert.That(ads.Shown, Is.EqualTo(1));
		}

		[Test]
		public void OldSettingsStartAdFreeAndCopiesAreDetached()
		{
			var settings = JsonUtility.FromJson<AppSettings>("{\"version\":1,\"theme\":\"ocean\"}");
			Assert.DoesNotThrow(settings.Validate);
			Assert.That(settings.ads.AdsStarted, Is.False);
			var copy = settings.Copy();
			copy.ads.RecordFinishedSession();
			Assert.That(settings.ads.finishedSessions, Is.Zero);
			Assert.Throws<ArgumentException>(() => new AdHistory { lastAdUtc = "yesterday" }.Validate());
		}

		private static AdHistory StartedHistory() => new() { finishedSessions = AdHistory.AdFreeSessions };

		private static AdSession CreateSession(FakeAds ads, IClock clock, AppSettings settings) =>
			new(ads, new SettingsSession(new StubSettings(), settings), clock, () => { });

		private sealed class FixedClock : IClock
		{
			public DateTime UtcNow { get; set; }
			public double MonotonicSeconds => 0;
		}

		private sealed class StubSettings : ISettingsRepository
		{
			public bool WritesBlocked => false;

			public Awaitable<AppSettings> LoadAsync() => throw new NotSupportedException();

			public Awaitable SaveAsync(AppSettings settings) => throw new NotSupportedException();
		}

		private sealed class FakeAds : IInterstitialAds
		{
			public event Action PrivacyOptionsChanged;
			public bool Available { get; set; } = true;
			public int Prepared { get; private set; }
			public int Shown { get; private set; }
			public bool PrivacyOptionsRequired => false;

			public void Prepare() => Prepared++;

			public bool TryShow(Action onShown)
			{
				if (!Available)
					return false;

				Shown++;
				onShown();
				return true;
			}

			public void ShowPrivacyOptions() => PrivacyOptionsChanged?.Invoke();
		}
	}
}
