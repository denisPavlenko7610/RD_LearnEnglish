using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using RD.Localization;
using UnityEngine;

namespace LearnEnglish
{
	[Serializable] public sealed class LocalizedEntry { public string key; public string text; }
	[Serializable] public sealed class LocalizedTable { public LocalizedEntry[] entries; }

	public sealed class JsonLocalizationProvider : ILocalizationProvider
	{
		public const string SourceLocale = "ru";

		private readonly Dictionary<string, Func<LocalizedTable>> _tables = new(StringComparer.Ordinal);
		private Dictionary<string, string> _entries;

		public static IReadOnlyList<string> Languages { get; } = Array.AsReadOnly(new[] { SourceLocale });

		public string CurrentLocale { get; private set; } = SourceLocale;
		public IReadOnlyCollection<string> AvailableLocales { get; }
		public event Action<LocaleChanged> LocaleChanged;

		public JsonLocalizationProvider(LocalizedTable source,
			IReadOnlyDictionary<string, Func<LocalizedTable>> translations = null)
		{
			_entries = Read(source);
			_tables.Add(SourceLocale, () => source);
			if (translations != null)
			{
				foreach (var translation in translations)
					_tables.Add(translation.Key, translation.Value);
			}

			AvailableLocales = Array.AsReadOnly(_tables.Keys.ToArray());
		}

		public bool TryGet(string key, object[] arguments, out string text)
		{
			if (!_entries.TryGetValue(key, out text)) return false;
			if (arguments.Length > 0) text = string.Format(CultureInfo.InvariantCulture, text, arguments);
			return true;
		}

		public async Awaitable SetLocaleAsync(string locale, CancellationToken cancellationToken = default)
		{
			cancellationToken.ThrowIfCancellationRequested();
			if (locale == null || !_tables.TryGetValue(locale, out var load))
				throw new ArgumentException("Unsupported locale.");

			await Awaitable.MainThreadAsync();
			cancellationToken.ThrowIfCancellationRequested();
			if (locale == CurrentLocale)
				return;

			var entries = Read(load());
			string previous = CurrentLocale;
			_entries = entries;
			CurrentLocale = locale;
			LocaleChanged?.Invoke(new LocaleChanged(previous, locale));
		}

		private static Dictionary<string, string> Read(LocalizedTable table)
		{
			if (table?.entries == null || table.entries.Any(x => x == null || string.IsNullOrWhiteSpace(x.key) || string.IsNullOrWhiteSpace(x.text)))
				throw new ArgumentException("Invalid localization table.");

			return table.entries.ToDictionary(x => x.key, x => x.text);
		}
	}
}
