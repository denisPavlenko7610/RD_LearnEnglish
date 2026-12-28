using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using LearnEnglish.Core;
using NUnit.Framework;
using RD.Save;
using UnityEngine;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class SettingsTests
	{
		private static string NewDirectory() =>
			Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));

		[Test]
		public void RepositoryConstructorRejectsNullStore()
		{
			var exception = Assert.Throws<ArgumentNullException>(() => new SettingsRepository(null));

			Assert.That(exception.ParamName, Is.EqualTo("store"));
		}

		[Test]
		public void DefaultThemeIsWarmAndOnlyKnownThemesAreValid()
		{
			var settings = new AppSettings();
			Assert.That(settings.theme, Is.EqualTo(AppThemes.Sunrise));
			Assert.DoesNotThrow(() => settings.Validate());
			Assert.That(AppThemes.All, Has.Length.EqualTo(10));
			Assert.That(AppThemes.ClassName(AppThemes.Ocean), Is.EqualTo("theme-ocean"));
			foreach (string theme in AppThemes.All)
				Assert.DoesNotThrow(() => new AppSettings { theme = theme }.Validate());

			Assert.Throws<ArgumentException>(() => new AppSettings { theme = "neon" }.Validate());
			Assert.Throws<ArgumentException>(() => new AppSettings { theme = null }.Validate());
			Assert.Throws<ArgumentException>(() => new AppSettings { version = 2 }.Validate());
		}

		[TestCase("repository")]
		[TestCase("settings")]
		public void SessionConstructorRejectsNullRequiredArguments(string argumentName)
		{
			ISettingsRepository repository = new MemorySettings();
			AppSettings settings = new();
			switch (argumentName)
			{
				case "repository":
					repository = null;
					break;
				case "settings":
					settings = null;
					break;
			}

			var exception = Assert.Throws<ArgumentNullException>(() => new SettingsSession(repository, settings));

			Assert.That(exception.ParamName, Is.EqualTo(argumentName));
		}

		[Test]
		public void SessionConstructorRejectsInvalidSettings()
		{
			var exception = Assert.Throws<ArgumentException>(() =>
				new SettingsSession(new MemorySettings(), new AppSettings { theme = "invalid" }));

			Assert.That(exception.Message, Is.EqualTo("Unsupported or invalid settings."));
		}

		[Test]
		public void LookDefaultsToCityAndRejectsUnknownValues()
		{
			var legacy = JsonUtility.FromJson<AppSettings>("{\"version\":1,\"theme\":\"ocean\"}");
			Assert.That(legacy.look, Is.EqualTo(AppLooks.City));
			foreach (string look in AppLooks.All)
				Assert.DoesNotThrow(() => new AppSettings { look = look }.Validate());

			Assert.Throws<ArgumentException>(() => new AppSettings { look = "retro" }.Validate());
			Assert.Throws<ArgumentException>(() => new AppSettings { look = null }.Validate());
			var session = new SettingsSession(new MemorySettings(), new AppSettings());
			Assert.That(session.SelectLook(AppLooks.Calm), Is.True);
			Assert.That(session.HasPendingSave, Is.True);
			Assert.That(session.SelectLook(AppLooks.Calm), Is.False);
			Assert.Throws<ArgumentException>(() => session.SelectLook("retro"));
			Assert.That(session.Look, Is.EqualTo(AppLooks.Calm));
		}

		[Test]
		public void TextScaleDefaultsToFullSizeAndRejectsUnknownValues()
		{
			var legacy = JsonUtility.FromJson<AppSettings>("{\"version\":1,\"theme\":\"ocean\"}");
			Assert.That(legacy.textScale, Is.EqualTo(TextScales.Default));
			foreach (int percent in TextScales.All)
				Assert.DoesNotThrow(() => new AppSettings { textScale = percent }.Validate());

			Assert.Throws<ArgumentException>(() => new AppSettings { textScale = 0 }.Validate());
			var session = new SettingsSession(new MemorySettings(), new AppSettings());
			Assert.That(session.SelectTextScale(130), Is.True);
			Assert.That(session.HasPendingSave, Is.True);
			Assert.That(session.SelectTextScale(130), Is.False);
			Assert.Throws<ArgumentOutOfRangeException>(() => session.SelectTextScale(200));
			Assert.That(session.TextScale, Is.EqualTo(130));
		}

		[Test]
		public void WelcomeIsMarkedOnceAndFilesWithoutItStartUnwelcomed()
		{
			Assert.That(new AppSettings().welcomed, Is.False);
			var session = new SettingsSession(new MemorySettings(), new AppSettings());
			Assert.That(session.Welcomed, Is.False);
			Assert.That(session.MarkWelcomed(), Is.True);
			Assert.That(session.Welcomed, Is.True);
			Assert.That(session.HasPendingSave, Is.True);
			Assert.That(session.MarkWelcomed(), Is.False);
			var legacy = JsonUtility.FromJson<AppSettings>("{\"version\":1,\"theme\":\"ocean\"}");
			Assert.That(legacy.welcomed, Is.False);
			Assert.That(legacy.dailyWordReminderEnabled, Is.False);
			Assert.DoesNotThrow(() => legacy.Validate());
			Assert.That(new SettingsSession(new MemorySettings(), legacy).Focus, Is.EqualTo(StudyFocus.General));
		}

		[UnityTest]
		public IEnumerator DailyWordReminderIsOptInAndPersistsAcrossSettingsReload()
		{
			var repository = new MemorySettings();
			var session = new SettingsSession(repository, new AppSettings());
			Assert.That(session.DailyWordReminderEnabled, Is.False);
			Assert.That(session.SelectDailyWordReminder(true), Is.True);
			Assert.That(session.DailyWordReminderEnabled, Is.True);
			Assert.That(session.SelectDailyWordReminder(true), Is.False);

			var save = session.PersistAsync().GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			Assert.That(repository.Snapshot.dailyWordReminderEnabled, Is.True);
			Assert.That(new SettingsSession(repository, repository.Snapshot).DailyWordReminderEnabled, Is.True);
		}

		[Test]
		public void StudyFocusAndLightReturnRemainOptionalAndUseFourteenFullDays()
		{
			var session = new SettingsSession(new MemorySettings(), new AppSettings());
			var lastAttempt = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

			Assert.That(session.Focus, Is.EqualTo(StudyFocus.General));
			Assert.That(session.ShouldOfferLightReturn(lastAttempt), Is.False);
			Assert.That(session.SelectFocus(StudyFocus.Work), Is.True);
			Assert.That(session.Focus, Is.EqualTo(StudyFocus.Work));
			Assert.That(session.SelectFocus(StudyFocus.Work), Is.False);
			Assert.Throws<ArgumentException>(() => session.SelectFocus("unknown"));
			Assert.That(session.RecordLearningActivity(lastAttempt), Is.True);
			Assert.That(session.ShouldOfferLightReturn(lastAttempt.AddDays(14).AddTicks(-1)), Is.False);
			Assert.That(session.ShouldOfferLightReturn(lastAttempt.AddDays(14)), Is.True);
			Assert.That(session.RecordLearningActivity(lastAttempt.AddDays(-1)), Is.False);
			Assert.That(session.ShouldOfferLightReturn(lastAttempt.AddDays(14)), Is.True);
			Assert.That(session.HasPendingSave, Is.True);
			Assert.Throws<ArgumentException>(() => session.ShouldOfferLightReturn(DateTime.Now));
		}

		[TestCase(DateTimeKind.Local)]
		[TestCase(DateTimeKind.Unspecified)]
		public void RecordLearningActivityRejectsNonUtcTime(DateTimeKind kind)
		{
			var session = new SettingsSession(new MemorySettings(), new AppSettings());
			var utcNow = DateTime.SpecifyKind(new DateTime(2026, 12, 14, 12, 0, 0), kind);

			var exception = Assert.Throws<ArgumentException>(() => session.RecordLearningActivity(utcNow));

			Assert.That(exception.ParamName, Is.EqualTo("utcNow"));
			Assert.That(exception.Message, Does.StartWith("Learning activity time must be UTC."));
			Assert.That(session.HasPendingSave, Is.False);
		}

		[Test]
		public void SoundPreferenceChangesOnlyWhenTheValueChanges()
		{
			var session = new SettingsSession(new MemorySettings(), new AppSettings());

			Assert.That(session.SoundsEnabled, Is.True);
			Assert.That(session.SelectSounds(false), Is.True);
			Assert.That(session.SoundsEnabled, Is.False);
			Assert.That(session.SelectSounds(false), Is.False);
			Assert.That(session.SelectSounds(true), Is.True);
			Assert.That(session.SoundsEnabled, Is.True);
			Assert.That(session.HasPendingSave, Is.True);
		}

		[Test]
		public void MotionPreferenceChangesOnlyWhenTheValueChanges()
		{
			var session = new SettingsSession(new MemorySettings(), new AppSettings());

			Assert.That(session.MotionEnabled, Is.True);
			Assert.That(session.SelectMotion(false), Is.True);
			Assert.That(session.MotionEnabled, Is.False);
			Assert.That(session.SelectMotion(false), Is.False);
			Assert.That(session.SelectMotion(true), Is.True);
			Assert.That(session.MotionEnabled, Is.True);
			Assert.That(session.HasPendingSave, Is.True);
		}

		[Test]
		public void WeeklyThemeLessonsCountOnlyWithinTheRecordedWeek()
		{
			var utcNow = new DateTime(2026, 12, 14, 12, 0, 0, DateTimeKind.Utc);
			var settings = new AppSettings();
			settings.weeklyTheme.week = WeeklyTheme.WeekOf(utcNow);
			settings.weeklyTheme.lessons.AddRange(new[] { "lesson.one", "lesson.two" });
			var session = new SettingsSession(new MemorySettings(), settings);

			Assert.That(session.WeeklyThemeLessons(utcNow), Is.EqualTo(2));
			Assert.That(session.WeeklyThemeLessons(utcNow.AddDays(7)), Is.Zero);
		}

		[Test]
		public void RecordWeeklyThemeLessonRequiresCurrentThemeAndUniqueLessonIds()
		{
			var utcNow = new DateTime(2026, 12, 14, 12, 0, 0, DateTimeKind.Utc);
			string theme = WeeklyTheme.ThemeOf(utcNow);
			string otherTheme = theme == Themes.Ids[0] ? Themes.Ids[1] : Themes.Ids[0];
			var session = new SettingsSession(new MemorySettings(), new AppSettings());

			Assert.That(session.RecordWeeklyThemeLesson(otherTheme, "lesson.one", utcNow), Is.False);
			Assert.That(session.HasPendingSave, Is.False);
			Assert.That(session.RecordWeeklyThemeLesson(theme, "lesson.one", utcNow), Is.True);
			Assert.That(session.RecordWeeklyThemeLesson(theme, "lesson.one", utcNow), Is.False);
			Assert.That(session.WeeklyThemeLessons(utcNow), Is.EqualTo(1));
			Assert.That(session.HasPendingSave, Is.True);
		}

		[Test]
		public void RecordWeeklyThemeLessonAwardsOnePostcardAtTheGoalAndCapsWeeklyLessons()
		{
			var utcNow = new DateTime(2026, 12, 14, 12, 0, 0, DateTimeKind.Utc);
			string theme = WeeklyTheme.ThemeOf(utcNow);
			var session = new SettingsSession(new MemorySettings(), new AppSettings());

			for (int i = 0; i < WeeklyTheme.LessonGoal; i++)
				Assert.That(session.RecordWeeklyThemeLesson(theme, $"lesson.{i}", utcNow), Is.True);

			Assert.That(session.Postcards, Is.EqualTo(1));
			Assert.That(session.WeeklyThemeLessons(utcNow), Is.EqualTo(WeeklyTheme.LessonGoal));
			Assert.That(session.RecordWeeklyThemeLesson(theme, "lesson.extra", utcNow), Is.False);
			Assert.That(session.Postcards, Is.EqualTo(1));
		}

		[TestCase(StudyFocus.General, "travel", ExerciseMode.TypedRecall, false, false, 0)]
		[TestCase(StudyFocus.General, "tech", ExerciseMode.TypedRecall, false, false, 1)]
		[TestCase(StudyFocus.Work, "work", ExerciseMode.TypedRecall, false, false, 0)]
		[TestCase(StudyFocus.Work, "travel", ExerciseMode.TypedRecall, false, false, 1)]
		[TestCase(StudyFocus.Reading, "travel", ExerciseMode.Reading, false, false, 0)]
		[TestCase(StudyFocus.Reading, "travel", ExerciseMode.TypedRecall, true, false, 0)]
		[TestCase(StudyFocus.Reading, "travel", ExerciseMode.TypedRecall, false, false, 1)]
		[TestCase(StudyFocus.LegacyListening, "travel", ExerciseMode.TypedRecall, true, false, 0)]
		[TestCase(StudyFocus.Speaking, "travel", ExerciseMode.TypedRecall, false, true, 0)]
		[TestCase(StudyFocus.Speaking, "travel", ExerciseMode.TypedRecall, false, false, 1)]
		[TestCase("unknown", "travel", ExerciseMode.TypedRecall, false, false, 0)]
		[TestCase(null, "travel", ExerciseMode.TypedRecall, false, false, 0)]
		public void StudyFocusPriorityMatchesItsContentRules(
			string focus,
			string theme,
			string mode,
			bool hasTranscript,
			bool hasConversation,
			int expected
		)
		{
			Assert.That(
				StudyFocus.Priority(focus, theme, mode, hasTranscript, hasConversation),
				Is.EqualTo(expected)
			);
		}

		[Test]
		public void WeeklyGoalIsOptionalAndDoesNotChangeWhenItsTargetIsMissed()
		{
			var session = new SettingsSession(new MemorySettings(), new AppSettings());
			Assert.That(session.WeeklyGoalMinutes, Is.Zero);
			Assert.That(session.SelectWeeklyGoalMinutes(30), Is.True);
			Assert.That(session.WeeklyGoalMinutes, Is.EqualTo(30));
			Assert.That(session.SelectWeeklyGoalMinutes(30), Is.False);
			Assert.Throws<ArgumentOutOfRangeException>(() => session.SelectWeeklyGoalMinutes(45));
			Assert.That(session.WeeklyGoalMinutes, Is.EqualTo(30));
			Assert.That(session.HasPendingSave, Is.True);
			Assert.DoesNotThrow(() => new AppSettings { weeklyGoalMinutes = 0 }.Validate());
			Assert.Throws<ArgumentException>(() => new AppSettings { weeklyGoalMinutes = 45 }.Validate());
		}

		private static DifficultyAnswer Answer(string theme, string level, int answer) =>
			new() { theme = theme, level = level, answer = answer };

		[Test]
		public void TwoMatchingDifficultyAnswersSuggestAMoveAndMixedAnswersDoNot()
		{
			var answers = new List<DifficultyAnswer> { Answer("food", "A1", 1), Answer("food", "A1", 1) };
			Assert.That(DifficultyAdvice.For(answers, "food", "A1"), Is.EqualTo(-1));
			Assert.That(DifficultyAdvice.For(answers, "food", "A2"), Is.Zero);
			Assert.That(DifficultyAdvice.For(answers, "city", "A1"), Is.Zero);
			answers.Add(Answer("food", "A1", 0));
			Assert.That(DifficultyAdvice.For(answers, "food", "A1"), Is.Zero);
			answers.Add(Answer("food", "A1", -1));
			Assert.That(DifficultyAdvice.For(answers, "food", "A1"), Is.Zero);
			answers.Add(Answer("food", "A1", -1));
			Assert.That(DifficultyAdvice.For(answers, "food", "A1"), Is.EqualTo(1));
			Assert.That(DifficultyAdvice.For(null, "food", "A1"), Is.Zero);
		}

		[Test]
		public void DifficultyAnswersAreValidatedCappedAndClearable()
		{
			var session = new SettingsSession(new MemorySettings(), new AppSettings());
			Assert.Throws<ArgumentException>(() => session.RecordDifficulty("neon", "A1", 1));
			Assert.Throws<ArgumentException>(() => session.RecordDifficulty("food", "Z9", 1));
			Assert.Throws<ArgumentException>(() => session.RecordDifficulty("food", "A1", 2));
			Assert.That(session.HasPendingSave, Is.False);
			session.RecordDifficulty("food", "A1", DifficultyAnswer.TooHard);
			session.RecordDifficulty("food", "A1", DifficultyAnswer.TooHard);
			Assert.That(session.HasPendingSave, Is.True);
			Assert.That(session.Advice("food", "A1"), Is.EqualTo(-1));
			session.ClearDifficulty("food", "A1");
			Assert.That(session.Advice("food", "A1"), Is.Zero);
			var many = new AppSettings();
			for (int i = 0; i <= AppSettings.MaxDifficultyAnswers; i++)
				many.difficulty.Add(Answer("city", "A2", 0));
			Assert.Throws<ArgumentException>(() => many.Validate());
			var legacy = new AppSettings { difficulty = null };
			Assert.DoesNotThrow(() => legacy.Validate());
			Assert.That(legacy.Copy().difficulty, Is.Empty);
		}

		[UnityTest]
		public IEnumerator SettingsRoundTripThroughTheSettingsFile()
		{
			var repository = new SettingsRepository(new SaveStore(NewDirectory()));
			var settings = new AppSettings
			{
				focus = StudyFocus.LegacyListening,
				weeklyGoalMinutes = 60,
				lastLearningUtc = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc).ToString("O")
			};
			settings.difficulty.Add(Answer("work", "B1", -1));
			var save = repository.SaveAsync(settings).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			var loaded = load.GetResult();
			Assert.That(loaded.focus, Is.EqualTo(StudyFocus.LegacyListening));
			Assert.That(loaded.weeklyGoalMinutes, Is.EqualTo(60));
			Assert.That(loaded.lastLearningUtc, Is.EqualTo(settings.lastLearningUtc));
			Assert.That(loaded.difficulty, Has.Count.EqualTo(1));
			Assert.That(loaded.difficulty[0].theme, Is.EqualTo("work"));
			Assert.That(loaded.difficulty[0].answer, Is.EqualTo(-1));
		}

		[Test]
		public void SessionAppliesThemeAtOnceAndRejectsUnknownIds()
		{
			var session = new SettingsSession(new MemorySettings(), new AppSettings());
			Assert.That(session.SelectTheme(AppThemes.Forest), Is.True);
			Assert.That(session.Theme, Is.EqualTo(AppThemes.Forest));
			Assert.That(session.HasPendingSave, Is.True);
			Assert.That(session.SelectTheme(AppThemes.Forest), Is.False);
			Assert.Throws<ArgumentException>(() => session.SelectTheme("neon"));
			Assert.That(session.Theme, Is.EqualTo(AppThemes.Forest));
		}

		[Test]
		public void SettingsSessionMapsLegacyListeningFocusToReading()
		{
			var session = new SettingsSession(
				new MemorySettings(),
				new AppSettings { focus = StudyFocus.LegacyListening }
			);

			Assert.That(session.Focus, Is.EqualTo(StudyFocus.Reading));
			Assert.That(session.HasPendingSave, Is.True);
		}

		[UnityTest]
		public IEnumerator FailedWriteKeepsThemeAndRetriesPersistenceOnly()
		{
			var repository = new MemorySettings { Fail = true };
			var session = new SettingsSession(repository, new AppSettings());
			session.SelectTheme(AppThemes.Ember);
			var failed = session.PersistAsync().GetAwaiter();
			while (!failed.IsCompleted)
				yield return null;

			Assert.Throws<IOException>(() => failed.GetResult());
			Assert.That(session.Theme, Is.EqualTo(AppThemes.Ember));
			Assert.That(session.HasPendingSave, Is.True);
			Assert.That(repository.Snapshot, Is.Null);

			repository.Fail = false;
			var retry = session.PersistAsync().GetAwaiter();
			while (!retry.IsCompleted)
				yield return null;

			retry.GetResult();
			Assert.That(session.HasPendingSave, Is.False);
			Assert.That(repository.Snapshot.theme, Is.EqualTo(AppThemes.Ember));
			Assert.That(repository.Writes, Is.EqualTo(2));
		}

		[UnityTest]
		public IEnumerator ThemeRoundTripsAndMissingFileStartsWithWarmDefault()
		{
			string directory = NewDirectory();
			var first = new SettingsRepository(new SaveStore(directory));
			var load = first.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			Assert.That(load.GetResult().theme, Is.EqualTo(AppThemes.Sunrise));
			var save = first.SaveAsync(new AppSettings { theme = AppThemes.Daylight }).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			Assert.That(File.Exists(Path.Combine(directory, SettingsRepository.Slot + ".json")), Is.True);
			var restarted = new SettingsRepository(new SaveStore(directory));
			load = restarted.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			Assert.That(load.GetResult().theme, Is.EqualTo(AppThemes.Daylight));
		}

		[UnityTest]
		public IEnumerator UnreadableSettingsFallBackToDefaultsAndStayPreserved()
		{
			string directory = NewDirectory();
			Directory.CreateDirectory(directory);
			string path = Path.Combine(directory, SettingsRepository.Slot + ".json");
			const string unsupported = "{\"version\":1,\"theme\":\"neon\"}";
			File.WriteAllText(path, unsupported);
			LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("English settings were unreadable"));
			var repository = new SettingsRepository(new SaveStore(directory));
			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			Assert.That(load.GetResult().theme, Is.EqualTo(AppThemes.Sunrise));
			var save = repository.SaveAsync(new AppSettings { theme = AppThemes.Ocean }).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			Assert.Throws<InvalidOperationException>(() => save.GetResult());
			Assert.That(File.ReadAllText(path), Is.EqualTo(unsupported));
		}

		[UnityTest]
		public IEnumerator NullStoredSettingsAreRejectedAndOriginalFilePreserved()
		{
			string directory = NewDirectory();
			Directory.CreateDirectory(directory);
			string path = Path.Combine(directory, SettingsRepository.Slot + ".json");
			const string storedNull = "null";
			File.WriteAllText(path, storedNull);
			LogAssert.Expect(
				LogType.Warning,
				new Regex("^English settings were unreadable and are preserved unchanged: ")
			);
			var repository = new SettingsRepository(new SaveStore(directory));
			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			Assert.That(load.GetResult().theme, Is.EqualTo(AppThemes.Sunrise));
			Assert.That(repository.WritesBlocked, Is.True);
			var save = repository.SaveAsync(new AppSettings { theme = AppThemes.Ocean }).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			Assert.Throws<InvalidOperationException>(() => save.GetResult());
			Assert.That(File.ReadAllText(path), Is.EqualTo(storedNull));
		}

		[Test]
		public void MidnightSettingsMoveToTheWarmThemeOnceAndAnExplicitReturnIsKept()
		{
			var stored = new AppSettings { theme = AppThemes.Midnight };
			var session = new SettingsSession(new MemorySettings(), stored);
			Assert.That(session.Theme, Is.EqualTo(AppThemes.Sunrise));

			var chosen = new AppSettings { theme = AppThemes.Midnight, warmThemeOffered = true };
			Assert.That(new SettingsSession(new MemorySettings(), chosen).Theme, Is.EqualTo(AppThemes.Midnight));
			var other = new AppSettings { theme = AppThemes.Ocean };
			Assert.That(new SettingsSession(new MemorySettings(), other).Theme, Is.EqualTo(AppThemes.Ocean));
		}

		[Test]
		public void SettingsWithoutFeelFieldsKeepSoundsAndMotionOn()
		{
			var settings = JsonUtility.FromJson<AppSettings>("{\"version\":1,\"theme\":\"ocean\"}");

			Assert.That(settings.soundsEnabled, Is.True);
			Assert.That(settings.motionEnabled, Is.True);
			Assert.That(settings.Copy().weeklyTheme.postcards, Is.Zero);
		}

		private sealed class MemorySettings : ISettingsRepository
		{
			public bool WritesBlocked => false;
			public bool Fail;
			public int Writes;
			public AppSettings Snapshot;

			public async Awaitable<AppSettings> LoadAsync()
			{
				await Awaitable.MainThreadAsync();
				return Snapshot?.Copy() ?? new AppSettings();
			}

			public async Awaitable SaveAsync(AppSettings snapshot)
			{
				Writes++;
				await Awaitable.MainThreadAsync();
				if (Fail)
					throw new IOException("Simulated unavailable disk.");

				Snapshot = snapshot.Copy();
			}
		}
	}
}
