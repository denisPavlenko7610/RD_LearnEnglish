using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class AnswerMatcherTests
	{
		[Test]
		public void WordsSplitsAndNormalizesTokens()
		{
			string[] words = AnswerMatcher.Words("  Hello, brave new world!  ");

			Assert.That(words, Is.EqualTo(new[] { "hello", "brave", "new", "world" }));
		}

		[Test]
		public void WordsSkipsTokensWithoutLettersOrDigits()
		{
			string[] words = AnswerMatcher.Words("!!! hello ... world???");

			Assert.That(words, Is.EqualTo(new[] { "hello", "world" }));
		}

		[TestCase(null)]
		[TestCase("")]
		[TestCase("   ")]
		public void WordsReturnsEmptyForNullOrWhitespace(string value)
		{
			Assert.That(AnswerMatcher.Words(value), Is.Empty);
		}
	}
}