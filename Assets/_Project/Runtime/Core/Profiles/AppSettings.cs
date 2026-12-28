using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LearnEnglish.Core
{
	public static class AppThemes
	{
		public const string Midnight = "midnight";
		public const string Ocean = "ocean";
		public const string Forest = "forest";
		public const string Ember = "ember";
		public const string Daylight = "daylight";
		public const string Sunrise = "sunrise";
		public const string Meadow = "meadow";
		public const string Sky = "sky";
		public const string Lavender = "lavender";
		public const string Dusk = "dusk";
		public const string Default = Sunrise;
		public const string ClassPrefix = "theme-";

		public static string[] All => new[]
		{
			Sunrise, Meadow, Sky, Lavender, Daylight, Dusk, Midnight, Ocean, Forest, Ember
		};

		public static bool IsKnown(string id) => id != null && Array.IndexOf(All, id) >= 0;

		public static string ClassName(string id) => ClassPrefix + id;
	}

	public static class AppLooks
	{
		public const string Calm = "calm";
		public const string City = "city";
		public const string Manga = "manga";
		public const string Neon = "neon";
		public const string Race = "race";
		public const string Default = City;
		public const string ClassPrefix = "look-";
		public const string PosterClass = "look-poster";

		public static string[] All => new[] { Calm, City, Manga, Neon, Race };

		public static bool IsKnown(string id) => id != null && Array.IndexOf(All, id) >= 0;

		public static bool IsPoster(string id) => id != Calm;

		public static string ClassName(string id) => ClassPrefix + id;
	}

	public static class TextScales
	{
		public const int Default = 100;
		public const string ClassPrefix = "text-";

		public static int[] All => new[] { Default, 115, 130 };

		public static bool IsKnown(int percent) => Array.IndexOf(All, percent) >= 0;

		public static string ClassName(int percent) => ClassPrefix + percent;
	}

	[Serializable]
	public sealed class DifficultyAnswer
	{
		public const int TooEasy = -1;
		public const int Right = 0;
		public const int TooHard = 1;
		public string theme;
		public string level;
		public int answer;

		public void Validate()
		{
			if (!Themes.IsKnown(theme) || Array.IndexOf(Curriculum.Levels, level) < 0 || answer < TooEasy || answer > TooHard)
				throw new ArgumentException("Invalid difficulty answer.");
		}

		public DifficultyAnswer Copy() => (DifficultyAnswer)MemberwiseClone();
	}

	public static class DifficultyAdvice
	{
		public static int For(IReadOnlyList<DifficultyAnswer> answers, string theme, string level)
		{
			if (answers == null)
				return 0;

			int last = int.MinValue;
			int found = 0;
			for (int i = answers.Count - 1; i >= 0 && found < 2; i--)
			{
				if (answers[i].theme != theme || answers[i].level != level)
					continue;

				if (found == 1 && answers[i].answer != last)
					return 0;

				last = answers[i].answer;
				found++;
			}
			if (found < 2 || last == DifficultyAnswer.Right)
				return 0;

			return last == DifficultyAnswer.TooHard ? -1 : 1;
		}
	}

	public static class StudyFocus
	{
		public const string General = "general";
		public const string Work = "work";
		public const string Reading = "reading";
		public const string LegacyListening = "listening";
		public const string Speaking = "speaking";
		public static string[] All => new[] { General, Work, Reading, Speaking };

		public static bool IsKnown(string id) => id != null && (Array.IndexOf(All, id) >= 0 || id == LegacyListening);

		public static string Normalize(string id) => id == LegacyListening ? Reading : id;

		public static int Priority(
			string focus,
			string theme,
			string mode,
			bool hasTranscript,
			bool hasConversation
		)
		{
			if (!IsKnown(focus))
				return 0;

			bool isWorkTheme = theme is "work" or "tech";
			bool matches = focus switch
			{
				General => !isWorkTheme,
				Work => isWorkTheme,
				Reading or LegacyListening => mode == ExerciseMode.Reading || hasTranscript,
				Speaking => hasConversation,
				_ => true
			};
			return matches ? 0 : 1;
		}
	}

	[Serializable]
	public sealed class StoryPosition
	{
		public string host;
		public int story;

		public StoryPosition Copy() => (StoryPosition)MemberwiseClone();
	}

	[Serializable]
	public sealed class AppSettings
	{
		public const int CurrentVersion = 1;
		public static int[] WeeklyGoalOptions => new[] { 0, 15, 30, 60, 90, 120 };
		public int version = CurrentVersion;
		public string theme = AppThemes.Default;
		public string look = AppLooks.Default;
		public string focus = StudyFocus.General;
		public string lastLearningUtc = string.Empty;
		public int weeklyGoalMinutes;
		public int textScale = TextScales.Default;
		public const int MaxDifficultyAnswers = 60;
		public bool welcomed;
		public bool dailyWordReminderEnabled;
		public List<DifficultyAnswer> difficulty = new();
		public AdHistory ads = new();
		public bool warmThemeOffered;
		public bool soundsEnabled = true;
		public bool motionEnabled = true;
		public WeeklyThemeProgress weeklyTheme = new();
		public List<StoryPosition> stories = new();

		public void Validate()
		{
			if (version != CurrentVersion || !AppThemes.IsKnown(theme) || !AppLooks.IsKnown(look) || !TextScales.IsKnown(textScale))
				throw new ArgumentException("Unsupported or invalid settings.");

			if (Array.IndexOf(WeeklyGoalOptions, weeklyGoalMinutes) < 0 ||
				(focus != null && !StudyFocus.IsKnown(focus)) ||
				(!string.IsNullOrEmpty(lastLearningUtc) &&
					(!DateTime.TryParse(
						lastLearningUtc,
						CultureInfo.InvariantCulture,
						DateTimeStyles.RoundtripKind,
						out var learningUtc
					) || learningUtc.Kind != DateTimeKind.Utc)))
				throw new ArgumentException("Invalid study settings.");

			ads?.Validate();
			weeklyTheme?.Validate();

			if (difficulty == null)
				return;

			if (difficulty.Count > MaxDifficultyAnswers || difficulty.Any(x => x == null))
				throw new ArgumentException("Unsupported or invalid settings.");

			foreach (var answer in difficulty)
				answer.Validate();
		}

		public AppSettings Copy()
		{
			var copy = (AppSettings)MemberwiseClone();
			copy.difficulty = difficulty == null
				? new List<DifficultyAnswer>()
				: difficulty.Select(x => x.Copy()).ToList();
			copy.ads = ads == null ? new AdHistory() : ads.Copy();
			copy.weeklyTheme = weeklyTheme == null ? new WeeklyThemeProgress() : weeklyTheme.Copy();
			copy.stories = stories == null
				? new List<StoryPosition>()
				: stories.Where(x => x != null).Select(x => x.Copy()).ToList();
			return copy;
		}
	}
}
