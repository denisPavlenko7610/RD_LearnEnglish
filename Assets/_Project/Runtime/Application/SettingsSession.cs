using System;
using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class SettingsSession
	{
		private readonly ISettingsRepository _repository;
		private readonly AppSettings _settings;
		private bool _dirty;
		private bool _saving;

		public string Theme => _settings.theme;
		public bool Welcomed => _settings.welcomed;
		public bool HasPendingSave => _dirty || _saving;

		public SettingsSession(ISettingsRepository repository, AppSettings settings)
		{
			if (settings == null)
				throw new ArgumentNullException(nameof(settings));

			settings.Validate();
			_repository = repository ?? throw new ArgumentNullException(nameof(repository));
			_settings = settings.Copy();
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

		public int Advice(string theme, string level) => DifficultyAdvice.For(_settings.difficulty, theme, level);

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
				while (_dirty)
				{
					_dirty = false;
					try
					{
						await _repository.SaveAsync(_settings.Copy());
					}
					catch
					{
						_dirty = true;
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
