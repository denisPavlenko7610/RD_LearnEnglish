using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LearnEnglish.Core
{
	public static class PracticeStrand
	{
		private static readonly string[] Values = { Input, Output, LanguageFocus, Fluency };
		public const string Input = "input";
		public const string Output = "output";
		public const string LanguageFocus = "language-focus";
		public const string Fluency = "fluency";

		public static string[] All => (string[])Values.Clone();

		public static bool IsKnown(string id) => id != null && Array.IndexOf(Values, id) >= 0;

		public static string ForExercise(Exercise exercise)
		{
			if (exercise == null)
				return null;

			if (exercise.HasListeningPrompt)
				return Input;
			if (exercise.IsOpenResponse)
				return Output;
			if (exercise.HasPairs || exercise.HasTokens)
				return LanguageFocus;
			if (exercise.options is { Length: > 0 })
				return Input;

			return Output;
		}
	}

	[Serializable]
	public sealed class WeeklyReviewDocument
	{
		public const int CurrentVersion = 1;
		public const double MaximumWeekSeconds = 604800d;
		public int version = CurrentVersion;
		public WeeklyPracticeWeek[] weeks = Array.Empty<WeeklyPracticeWeek>();

		public void Validate()
		{
			if (version != CurrentVersion || weeks == null)
				throw new ArgumentException("Weekly review has an unsupported version or no weeks array.");

			var starts = new HashSet<string>(StringComparer.Ordinal);
			foreach (var week in weeks)
			{
				if (week == null || !IsUtcMonday(week.weekStartUtc) || !starts.Add(week.weekStartUtc) ||
					!IsValidSeconds(week.inputSeconds) || !IsValidSeconds(week.outputSeconds) ||
					!IsValidSeconds(week.languageFocusSeconds) || !IsValidSeconds(week.fluencySeconds) ||
					week.TotalSeconds > MaximumWeekSeconds)
					throw new ArgumentException("Invalid or duplicate weekly review record.");
			}
		}

		public WeeklyReviewDocument Copy() => new()
		{
			version = version,
			weeks = weeks?.Select(week => week?.Copy()).ToArray()
		};

		public static DateTime WeekStartUtc(DateTime utcNow)
		{
			if (utcNow.Kind != DateTimeKind.Utc)
				throw new ArgumentException("Weekly review time must be UTC.", nameof(utcNow));

			int daysSinceMonday = ((int)utcNow.DayOfWeek + 6) % 7;
			return utcNow.Date.AddDays(-daysSinceMonday);
		}

		private static bool IsUtcMonday(string value) =>
			DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var start) &&
			start.Kind == DateTimeKind.Utc &&
			start.DayOfWeek == DayOfWeek.Monday &&
			start.TimeOfDay == TimeSpan.Zero &&
			start.ToString("O", CultureInfo.InvariantCulture) == value;

		private static bool IsValidSeconds(double value) =>
			!double.IsNaN(value) && !double.IsInfinity(value) && value >= 0d;
	}

	[Serializable]
	public sealed class WeeklyPracticeWeek
	{
		public string weekStartUtc;
		public double inputSeconds;
		public double outputSeconds;
		public double languageFocusSeconds;
		public double fluencySeconds;

		public double TotalSeconds => inputSeconds + outputSeconds + languageFocusSeconds + fluencySeconds;

		public WeeklyPracticeWeek Copy() => (WeeklyPracticeWeek)MemberwiseClone();

		public double SecondsFor(string strand) => strand switch
		{
			PracticeStrand.Input => inputSeconds,
			PracticeStrand.Output => outputSeconds,
			PracticeStrand.LanguageFocus => languageFocusSeconds,
			PracticeStrand.Fluency => fluencySeconds,
			_ => throw new ArgumentException("Unknown practice strand.", nameof(strand))
		};

		public void AddSeconds(string strand, double seconds)
		{
			if (!PracticeStrand.IsKnown(strand) || double.IsNaN(seconds) || double.IsInfinity(seconds) || seconds < 0d)
				throw new ArgumentException("Invalid weekly practice activity.");

			switch (strand)
			{
				case PracticeStrand.Input:
					inputSeconds += seconds;
					break;
				case PracticeStrand.Output:
					outputSeconds += seconds;
					break;
				case PracticeStrand.LanguageFocus:
					languageFocusSeconds += seconds;
					break;
				case PracticeStrand.Fluency:
					fluencySeconds += seconds;
					break;
			}
		}
	}
}