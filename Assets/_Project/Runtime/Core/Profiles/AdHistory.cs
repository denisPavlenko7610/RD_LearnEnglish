using System;
using System.Globalization;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class AdHistory
	{
		public const int AdFreeSessions = 5;
		public const int SessionsPerAd = 3;
		public const int MaxAdsPerDay = 2;
		public static readonly TimeSpan MinimumInterval = TimeSpan.FromMinutes(20);
		public int finishedSessions;
		public int sessionsSinceAd;
		public int adsOnLastDay;
		public string lastAdUtc = string.Empty;

		public bool AdsStarted => finishedSessions >= AdFreeSessions;

		public void Validate()
		{
			if (finishedSessions < 0 || sessionsSinceAd < 0 || adsOnLastDay < 0 ||
				(!string.IsNullOrEmpty(lastAdUtc) && !TryGetLastAd(out _)))
				throw new ArgumentException("Invalid ad history.");
		}

		public void RecordFinishedSession()
		{
			if (AdsStarted)
				sessionsSinceAd = Math.Min(sessionsSinceAd + 1, SessionsPerAd);
			else
				finishedSessions++;
		}

		public bool IsAdDue(DateTime utcNow)
		{
			if (!AdsStarted || sessionsSinceAd < SessionsPerAd)
				return false;

			if (!TryGetLastAd(out var lastAd) || lastAd > utcNow)
				return true;

			return utcNow - lastAd >= MinimumInterval &&
				(lastAd.Date != utcNow.Date || adsOnLastDay < MaxAdsPerDay);
		}

		public void RecordAd(DateTime utcNow)
		{
			bool sameDay = TryGetLastAd(out var lastAd) && lastAd.Date == utcNow.Date;
			adsOnLastDay = sameDay ? adsOnLastDay + 1 : 1;
			sessionsSinceAd = 0;
			lastAdUtc = utcNow.ToString("O", CultureInfo.InvariantCulture);
		}

		public AdHistory Copy() => (AdHistory)MemberwiseClone();

		private bool TryGetLastAd(out DateTime timestamp) => DateTime.TryParse(
			lastAdUtc,
			CultureInfo.InvariantCulture,
			DateTimeStyles.RoundtripKind,
			out timestamp
		) && timestamp.Kind == DateTimeKind.Utc;
	}
}
