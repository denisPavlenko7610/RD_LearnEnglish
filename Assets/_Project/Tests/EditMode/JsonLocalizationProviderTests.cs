using System;
using System.Collections;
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

		private static JsonLocalizationProvider CreateProvider() => new(new LocalizedTable
		{
			entries = new[]
			{
				new LocalizedEntry { key = "ui.welcome", text = "Добро пожаловать." },
				new LocalizedEntry { key = "ui.greeting", text = "Привет, {0}!" }
			}
		});
	}
}