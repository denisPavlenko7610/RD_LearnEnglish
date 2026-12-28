using System;
using System.Collections.Generic;
using System.Globalization;
using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class SettingsSession
	{
		private readonly ISettingsRepository _repository;
		private readonly AppSettings _settings;
		private bool _dirty;
		private bool _storiesDirty;
		private bool _saving;

		public string Theme => _settings.theme;
		public string Look => _settings.look;
		public int TextScale => _settings.textScale;
		public string Focus => StudyFocus.IsKnown(_settings.focus)
			? StudyFocus.Normalize(_settings.focus)
			: StudyFocus.General;
		public int WeeklyGoalMinutes => _settings.weeklyGoalMinutes;
		public bool Welcomed => _settings.welcomed;
		public bool DailyWordReminderEnabled => _settings.dailyWordReminderEnabled;
		public bool SoundsEnabled => _settings.soundsEnabled;
		public bool MotionEnabled => _settings.motionEnabled;
		public int Postcards => _settings.weeklyTheme.postcards;
		public bool AdsStarted => _settings.ads.AdsStarted;
		public bool HasPendingSave => _dirty || _saving;
		public bool IsReadOnly => _repository.WritesBlocked;
		public bool HasUnsavedStories => _storiesDirty;

		public SettingsSession(ISettingsRepository repository, AppSettings settings)
		{
			if (settings == null)
				throw new ArgumentNullException(nameof(settings));

			settings.Validate();
			_repository = repository ?? throw new ArgumentNullException(nameof(repository));
			_settings = settings.Copy();
			if (_settings.focus == StudyFocus.LegacyListening)
			{
				_settings.focus = StudyFocus.Reading;
				_dirty = true;
			}
			if (!_settings.warmThemeOffered)
			{
				_settings.warmThemeOffered = true;
				if (_settings.theme == AppThemes.Midnight)
				{
					_settings.theme = AppThemes.Sunrise;
					_dirty = true;
				}
			}
		}

		public bool SelectTheme(string theme)
		{
			if (!AppThemes.IsKnown(theme))
				throw new ArgumentException("Unknown theme.", nameof(theme));

			if (_settings.theme == theme)
				return false;

			_settings.theme = theme;
			_dirty = true;
			return true;
		}

		public bool SelectLook(string look)
		{
			if (!AppLooks.IsKnown(look))
				throw new ArgumentException("Unknown look.", nameof(look));

			if (_settings.look == look)
				return false;

			_settings.look = look;
			_dirty = true;
			return true;
		}

		public bool SelectTextScale(int percent)
		{
			if (!TextScales.IsKnown(percent))
				throw new ArgumentOutOfRangeException(nameof(percent));

			if (_settings.textScale == percent)
				return false;

			_settings.textScale = percent;
			_dirty = true;
			return true;
		}

		public bool SelectFocus(string focus)
		{
			if (!StudyFocus.IsKnown(focus))
				throw new ArgumentException("Unknown study focus.", nameof(focus));

			if (Focus == focus)
				return false;

			_settings.focus = focus;
			_dirty = true;
			return true;
		}

		public bool SelectWeeklyGoalMinutes(int minutes)
		{
			if (Array.IndexOf(AppSettings.WeeklyGoalOptions, minutes) < 0)
				throw new ArgumentOutOfRangeException(nameof(minutes));

			if (_settings.weeklyGoalMinutes == minutes)
				return false;

			_settings.weeklyGoalMinutes = minutes;
			_dirty = true;
			return true;
		}

		public bool SelectDailyWordReminder(bool enabled)
		{
			if (_settings.dailyWordReminderEnabled == enabled)
				return false;

			_settings.dailyWordReminderEnabled = enabled;
			_dirty = true;
			return true;
		}

		public bool SelectSounds(bool enabled)
		{
			if (_settings.soundsEnabled == enabled)
				return false;

			_settings.soundsEnabled = enabled;
			_dirty = true;
			return true;
		}

		public bool SelectMotion(bool enabled)
		{
			if (_settings.motionEnabled == enabled)
				return false;

			_settings.motionEnabled = enabled;
			_dirty = true;
			return true;
		}

		public int? ToldStory(string host)
		{
			var position = _settings.stories?.Find(x => x?.host == host);
			return position is { story: >= 0 } ? position.story : null;
		}

		public bool RecordToldStory(string host, int story)
		{
			if (string.IsNullOrEmpty(host))
				throw new ArgumentException("Story host is required.", nameof(host));
			if (story < 0)
				throw new ArgumentOutOfRangeException(nameof(story));
			if (ToldStory(host) == story)
				return false;

			_settings.stories ??= new List<StoryPosition>();
			_settings.stories.RemoveAll(x => x == null || x.host == host);
			_settings.stories.Add(new StoryPosition { host = host, story = story });
			_storiesDirty = true;
			return true;
		}

		public int WeeklyThemeLessons(DateTime utcNow) => _settings.weeklyTheme.LessonsIn(utcNow);

		public bool RecordWeeklyThemeLesson(string theme, string lessonId, DateTime utcNow)
		{
			if (!_settings.weeklyTheme.Record(theme, lessonId, utcNow))
				return false;

			_dirty = true;
			return true;
		}

		public bool ShouldOfferLightReturn(DateTime utcNow)
		{
			if (utcNow.Kind != DateTimeKind.Utc)
				throw new ArgumentException("Learning activity time must be UTC.", nameof(utcNow));

			return TryGetLastLearningUtc(out var lastLearningUtc) && utcNow - lastLearningUtc >= TimeSpan.FromDays(14);
		}

		public bool RecordLearningActivity(DateTime utcNow)
		{
			if (utcNow.Kind != DateTimeKind.Utc)
				throw new ArgumentException("Learning activity time must be UTC.", nameof(utcNow));

			if (TryGetLastLearningUtc(out var lastLearningUtc) && utcNow <= lastLearningUtc)
				return false;

			_settings.lastLearningUtc = utcNow.ToString("O", CultureInfo.InvariantCulture);
			_dirty = true;
			return true;
		}

		public int Advice(string theme, string level) => DifficultyAdvice.For(_settings.difficulty, theme, level);

		private bool TryGetLastLearningUtc(out DateTime timestamp)
		{
			timestamp = default;
			return !string.IsNullOrEmpty(_settings.lastLearningUtc) &&
				DateTime.TryParse(
					_settings.lastLearningUtc,
					CultureInfo.InvariantCulture,
					DateTimeStyles.RoundtripKind,
					out timestamp
				) && timestamp.Kind == DateTimeKind.Utc;
		}

		public void RecordDifficulty(string theme, string level, int answer)
		{
			var entry = new DifficultyAnswer { theme = theme, level = level, answer = answer };
			entry.Validate();
			_settings.difficulty.Add(entry);
			if (_settings.difficulty.Count > AppSettings.MaxDifficultyAnswers)
				_settings.difficulty.RemoveAt(0);

			_dirty = true;
		}

		public void ClearDifficulty(string theme, string level)
		{
			if (_settings.difficulty.RemoveAll(x => x.theme == theme && x.level == level) > 0)
				_dirty = true;
		}

		public bool IsAdDue(DateTime utcNow) => _settings.ads.IsAdDue(utcNow);

		public void RecordFinishedSession()
		{
			_settings.ads.RecordFinishedSession();
			_dirty = true;
		}

		public void RecordAd(DateTime utcNow)
		{
			_settings.ads.RecordAd(utcNow);
			_dirty = true;
		}

		public bool MarkWelcomed()
		{
			if (_settings.welcomed)
				return false;

			_settings.welcomed = true;
			_dirty = true;
			return true;
		}

		public async Awaitable PersistAsync()
		{
			if (_saving)
				return;

			_saving = true;
			try
			{
				while (_dirty || _storiesDirty)
				{
					bool required = _dirty;
					_dirty = false;
					_storiesDirty = false;
					try
					{
						await _repository.SaveAsync(_settings.Copy());
					}
					catch
					{
						_dirty = required;
						_storiesDirty = true;
						throw;
					}
				}
			}
			finally
			{
				_saving = false;
			}
		}
	}
}
