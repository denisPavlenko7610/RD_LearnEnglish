using System;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class PlacementDiagnosticTests
	{
		[Test]
		public void ConstructorRejectsNullWritingProbe()
		{
			var exception = Assert.Throws<ArgumentException>(() => new PlacementDiagnostic(null));

			Assert.That(exception.ParamName, Is.EqualTo("writing"));
			Assert.That(exception.Message, Does.StartWith("A writing probe is required."));
		}

		[Test]
		public void ConstructorRejectsProbeWithNonWritingSkill()
		{
			var probe = new PlacementProbeItem { skill = PlacementSkills.Vocabulary };
			var exception = Assert.Throws<ArgumentException>(() => new PlacementDiagnostic(probe));

			Assert.That(exception.ParamName, Is.EqualTo("writing"));
			Assert.That(exception.Message, Does.StartWith("A writing probe is required."));
		}

		[Test]
		public void ConstructorAcceptsValidWritingProbe()
		{
			var probe = new PlacementProbeItem
			{
				id = "placement.writing.a1",
				level = "A1",
				skill = PlacementSkills.Writing,
				prompt = "Write a short introduction.",
				samples = new[] { "I work in a café." }
			};

			Assert.DoesNotThrow(() => new PlacementDiagnostic(probe));
		}
	}
}