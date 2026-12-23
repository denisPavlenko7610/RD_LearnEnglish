using System;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class AnswerDifferenceTests
	{
		[Test]
		public void MarksOnlyTheWordsThatDiffer()
		{
			var difference = AnswerDifference.Compare(
				"the kitchen light not working since yesterday",
				new[] { "The kitchen light has not been working since yesterday." }
			);

			Assert.That(difference.Given.Any(word => word.Differs), Is.False);
			Assert.That(difference.Expected.Where(word => word.Differs).Select(word => word.Text),
				Is.EqualTo(new[] { "has", "been" }));
		}

		[Test]
		public void ComparesWithTheClosestAuthoredAnswer()
		{
			var difference = AnswerDifference.Compare(
				"could you sent someone tomorrow",
				new[] { "Can anyone come tomorrow?", "Could you send someone tomorrow?" }
			);

			Assert.That(difference.Expected.First().Text, Is.EqualTo("Could"));
			Assert.That(difference.Given.Single(word => word.Differs).Text, Is.EqualTo("sent"));
			Assert.That(difference.Expected.Single(word => word.Differs).Text, Is.EqualTo("send"));
		}

		[Test]
		public void LeavesUnrelatedAnswersUnmarked()
		{
			var difference = AnswerDifference.Compare("suitcase", new[] { "backpack" });

			Assert.That(difference.Given.Concat(difference.Expected).Any(word => word.Differs), Is.False);
			Assert.Throws<ArgumentException>(() => AnswerDifference.Compare("suitcase", Array.Empty<string>()));
		}
	}
}
