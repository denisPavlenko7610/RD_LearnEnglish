using System;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class AnswerMatchingTests : LearningTestBase
	{
		[TestCase("  WE   ARE ready!  ", "We are ready", true)]
		[TestCase("We\u00A0are ready", "we are ready", true)]
		[TestCase("cafe\u0301", "café", true)]
		[TestCase("I can’t go", "I can't go", true)]
		[TestCase("were ready", "we're ready", false)]
		[TestCase("can", "can't", false)]
		[TestCase("I have not arrived", "I haven't arrived", false)]
		[TestCase("15", "50", false)]
		[TestCase("is", "was", false)]
		[TestCase("I work yesterday", "I worked yesterday", false)]
		[TestCase("turn off it", "turn it off", false)]
		[TestCase("", "am", false)]
		public void MatchingNormalizesOnlyPermittedDifferences(string answer, string expected, bool matches)
		{
			Assert.That(AnswerMatcher.Matches(answer, new[] { expected }), Is.EqualTo(matches));
		}

		[Test]
		public void DuplicateCorrectChoicesAreRejected()
		{
			Card.options = new[] { Card.answers[0], Card.answers[0] + "." };
			Assert.Throws<ArgumentException>(() => _curriculum.Validate());
		}
	}
}