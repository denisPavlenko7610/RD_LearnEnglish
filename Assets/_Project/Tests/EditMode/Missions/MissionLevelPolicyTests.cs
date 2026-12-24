using System;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class MissionLevelPolicyTests
	{
		[Test]
		public void SuitsRejectsNullPlan()
		{
			var exception = Assert.Throws<ArgumentNullException>(() =>
				MissionLevelPolicy.Suits(null, "A1", new Curriculum()));

			Assert.That(exception.ParamName, Is.EqualTo("plan"));
		}

		[Test]
		public void SuitsRejectsNullCurriculum()
		{
			var exception = Assert.Throws<ArgumentNullException>(() =>
				MissionLevelPolicy.Suits(new SessionPlan(), "A1", null));

			Assert.That(exception.ParamName, Is.EqualTo("curriculum"));
		}
	}
}