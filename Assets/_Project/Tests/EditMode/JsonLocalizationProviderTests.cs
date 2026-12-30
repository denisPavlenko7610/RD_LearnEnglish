using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class JsonLocalizationProviderTests
	{
		[Test]
		public void TryGetReturnsAuthoredTextWithoutArguments()
		{
			var provider = CreateProvider();

			var found = provider.TryGet("ui.welcome", Array.Empty<object>(), out var text);

			Assert.That(found, Is.True);
			Assert.That(text, Is.EqualTo("Добро пожаловать."));
		}

		[Test]
		public void TryGetFormatsAuthoredTextWithArguments()
		{
			var provider = CreateProvider();

			var found = provider.TryGet("ui.greeting", new object[] { "Анна" }, out var text);

			Assert.That(found, Is.True);
			Assert.That(text, Is.EqualTo("Привет, Анна!"));
		}

		[Test]
		public void TryGetReturnsFalseForUnknownKey()
		{
			var provider = CreateProvider();

			var found = provider.TryGet("ui.missing", Array.Empty<object>(), out var text);

			Assert.That(found, Is.False);
			Assert.That(text, Is.Null);
		}

		[UnityTest]
		public IEnumerator SetLocaleAsyncAcceptsCurrentLocale()
		{
			var provider = CreateProvider();
			var change = provider.SetLocaleAsync("ru").GetAwaiter();
			while (!change.IsCompleted)
				yield return null;

			change.GetResult();
			Assert.That(provider.CurrentLocale, Is.EqualTo("ru"));
		}

		[UnityTest]
		public IEnumerator SetLocaleAsyncRejectsUnsupportedLocale()
		{
			var provider = CreateProvider();
			var change = provider.SetLocaleAsync("en").GetAwaiter();
			while (!change.IsCompleted)
				yield return null;

			var exception = Assert.Throws<ArgumentException>(() => change.GetResult());

			Assert.That(exception.Message, Is.EqualTo("Unsupported locale."));
			Assert.That(provider.CurrentLocale, Is.EqualTo("ru"));
		}

		[UnityTest]
		public IEnumerator SetLocaleAsyncSwitchesToTranslationAndBack()
		{
			var provider = CreateProvider(() => Table("ui.welcome", "欢迎。"));
			var changes = 0;
			provider.LocaleChanged += _ => changes++;

			var change = provider.SetLocaleAsync("zh-Hans").GetAwaiter();
			while (!change.IsCompleted)
				yield return null;

			change.GetResult();
			provider.TryGet("ui.welcome", Array.Empty<object>(), out var translated);
			Assert.That(provider.CurrentLocale, Is.EqualTo("zh-Hans"));
			Assert.That(translated, Is.EqualTo("欢迎。"));
			Assert.That(provider.TryGet("ui.greeting", Array.Empty<object>(), out _), Is.False);

			change = provider.SetLocaleAsync("ru").GetAwaiter();
			while (!change.IsCompleted)
				yield return null;

			change.GetResult();
			provider.TryGet("ui.welcome", Array.Empty<object>(), out var source);
			Assert.That(source, Is.EqualTo("Добро пожаловать."));
			Assert.That(changes, Is.EqualTo(2));
		}

		[UnityTest]
		public IEnumerator SetLocaleAsyncKeepsCurrentLocaleForDamagedTable()
		{
			var provider = CreateProvider(() => Table("ui.welcome", " "));
			var change = provider.SetLocaleAsync("zh-Hans").GetAwaiter();
			while (!change.IsCompleted)
				yield return null;

			var exception = Assert.Throws<ArgumentException>(() => change.GetResult());

			provider.TryGet("ui.welcome", Array.Empty<object>(), out var text);
			Assert.That(exception.Message, Is.EqualTo("Invalid localization table."));
			Assert.That(provider.CurrentLocale, Is.EqualTo("ru"));
			Assert.That(text, Is.EqualTo("Добро пожаловать."));
		}

		private static LocalizedTable Table(string key, string text) => new()
		{
			entries = new[] { new LocalizedEntry { key = key, text = text } }
		};

		private static JsonLocalizationProvider CreateProvider(Func<LocalizedTable> chinese) => new(
			SourceTable(),
			new Dictionary<string, Func<LocalizedTable>> { { "zh-Hans", chinese } });

		private static JsonLocalizationProvider CreateProvider() => new(SourceTable());

		private static LocalizedTable SourceTable() => new()
		{
			entries = new[]
			{
				new LocalizedEntry { key = "ui.welcome", text = "Добро пожаловать." },
				new LocalizedEntry { key = "ui.greeting", text = "Привет, {0}!" }
			}
		};
	}
}