using System;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class LegacyCurriculumAdapterTests
	{
		[Test]
		public void AdaptRejectsNullCurriculum()
		{
			var exception = Assert.Throws<ArgumentNullException>(() => LegacyCurriculumAdapter.Adapt(null));
			Assert.That(exception.ParamName, Is.EqualTo("curriculum"));
		}
	}
}