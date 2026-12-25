using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class LessonTextMarkupTests
	{
		private static readonly LessonTextPalette Palette = new("#111111FF", "#222222FF", "#33333344");

		[Test]
		public void ExplanationPutsEachTranslatedPhraseOnItsOwnLineAndDimsTranscription()
		{
			string result = LessonTextMarkup.Explanation("Hello — «привет». Bye — «пока». Читаются: bye [бай].", Palette);

			Assert.That(result.Split('\n'), Has.Length.EqualTo(3));
			Assert.That(result, Does.Contain("<color=#111111FF><b>Hello</b></color>"));
			Assert.That(result, Does.Contain("<color=#222222FF>[бай]</color>"));
		}

		[Test]
		public void ExampleSeparatesTranslationAndMarksOnlyWholeFocusWords()
		{
			string result = LessonTextMarkup.Examples("I am from Spam. — Я из Spam.", Palette, new[] { "am" });

			Assert.That(result, Does.Contain("<mark=#33333344>am</mark>"));
			Assert.That(result, Does.Not.Contain("Sp<mark"));
			Assert.That(result, Does.Contain("\n<color=#222222FF>Я из Spam.</color>"));
		}

		[Test]
		public void EnglishOnlyTextKeepsItsColorAndMarksTheBlank()
		{
			Assert.That(LessonTextMarkup.Mixed("They were ___.", Palette),
				Is.EqualTo("They were <mark=#33333344>___</mark>."));
		}

		[Test]
		public void AuthoredAngleBracketsCannotBecomeTags()
		{
			Assert.That(LessonTextMarkup.Mixed("<b>", Palette), Does.Not.Contain("<b>"));
		}
	}
}
