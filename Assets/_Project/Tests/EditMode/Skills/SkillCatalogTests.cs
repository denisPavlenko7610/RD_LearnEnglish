using System;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class SkillCatalogTests
	{
		[Test]
		public void ValidatesSupportedKindsAndKeepsDifferentSensesDistinct()
		{
			var catalog = CreateCatalog();

			Assert.DoesNotThrow(() => catalog.Validate());
			Assert.That(catalog.Find("sense:issue.problem"), Is.SameAs(catalog.skills[0]));
			Assert.That(catalog.Find("sense:issue.topic"), Is.SameAs(catalog.skills[1]));
			Assert.That(catalog.Find("sense:issue"), Is.Null);
			Assert.That(catalog.Find("sense:ISSUE.PROBLEM"), Is.Null);
			Assert.That(catalog.Find("chunk:could_we_move").kind, Is.EqualTo(SkillKind.Chunk));
			Assert.That(catalog.Find("grammar:present_perfect_experience").kind, Is.EqualTo(SkillKind.Grammar));
			Assert.That(catalog.Find("intent:ask_clarification").kind, Is.EqualTo(SkillKind.Intent));
		}

		[Test]
		public void SkillItemsRoundTripThroughJson()
		{
			var catalog = CreateCatalog();
			var restored = JsonUtility.FromJson<SkillCatalog>(JsonUtility.ToJson(catalog));

			restored.Validate();
			Assert.That(restored.Find("sense:issue.problem").meaning, Is.EqualTo("a problem that needs attention"));
			Assert.That(restored.Find("intent:ask_clarification").prerequisites, Is.EqualTo(new[] { "grammar:present_perfect_experience" }));
			Assert.That(restored.Find("sense:issue.problem").exposureSkillIds, Is.EqualTo(new[] { "intent:ask_clarification" }));
		}

		[Test]
		public void DuplicateSkillIdIsRejected()
		{
			var catalog = CreateCatalog();
			catalog.skills[1].id = catalog.skills[0].id;

			Assert.Throws<ArgumentException>(() => catalog.Validate());
		}

		[TestCase("Sense", SkillKind.Sense)]
		[TestCase("sense:Issue.problem", SkillKind.Sense)]
		[TestCase("sense:issue:problem", SkillKind.Sense)]
		[TestCase("chunk:phrase", SkillKind.Sense)]
		public void InvalidOrMismatchedSkillIdIsRejected(string id, string kind)
		{
			var catalog = CreateCatalog();
			catalog.skills[0].id = id;
			catalog.skills[0].kind = kind;

			Assert.Throws<ArgumentException>(() => catalog.Validate());
		}

		[Test]
		public void UnknownLevelAndThemeAreRejected()
		{
			var catalog = CreateCatalog();
			catalog.skills[0].level = "C2";
			Assert.Throws<ArgumentException>(() => catalog.Validate());

			catalog = CreateCatalog();
			catalog.skills[0].theme = "unknown";
			Assert.Throws<ArgumentException>(() => catalog.Validate());
		}

		[Test]
		public void MissingPrerequisiteAndExposureTargetsAreRejected()
		{
			var catalog = CreateCatalog();
			catalog.skills[0].prerequisites = new[] { "sense:missing" };
			var prerequisiteException = Assert.Throws<ArgumentException>(() => catalog.Validate());
			StringAssert.Contains("sense:missing", prerequisiteException.Message);
			StringAssert.Contains("sense:issue.problem", prerequisiteException.Message);

			catalog = CreateCatalog();
			catalog.skills[0].exposureSkillIds = new[] { "sense:missing" };
			var exposureException = Assert.Throws<ArgumentException>(() => catalog.Validate());
			StringAssert.Contains("sense:missing", exposureException.Message);
			StringAssert.Contains("sense:issue.problem", exposureException.Message);
		}

		[Test]
		public void PrerequisitesCannotContainCycles()
		{
			var catalog = CreateCatalog();
			catalog.skills[3].prerequisites = new[] { "intent:ask_clarification" };

			Assert.Throws<ArgumentException>(() => catalog.Validate());
		}

		private static SkillCatalog CreateCatalog()
		{
			return new SkillCatalog
			{
				skills = new[]
				{
					new SkillItem
					{
						id = "sense:issue.problem",
						kind = SkillKind.Sense,
						level = "A2",
						theme = "work",
						title = "issue: problem",
						meaning = "a problem that needs attention",
						tags = new[] { "work", "problem" },
						exposureSkillIds = new[] { "intent:ask_clarification" }
					},
					new SkillItem
					{
						id = "sense:issue.topic",
						kind = SkillKind.Sense,
						level = "A2",
						theme = "work",
						title = "issue: topic",
						meaning = "a subject being discussed"
					},
					new SkillItem
					{
						id = "chunk:could_we_move",
						kind = SkillKind.Chunk,
						level = "A2",
						theme = "work",
						title = "Could we move ...?",
						meaning = "a polite request to reschedule"
					},
					new SkillItem
					{
						id = "grammar:present_perfect_experience",
						kind = SkillKind.Grammar,
						level = "B1",
						theme = "work",
						title = "Present perfect for experience",
						meaning = "describe experience without specifying a finished time"
					},
					new SkillItem
					{
						id = "intent:ask_clarification",
						kind = SkillKind.Intent,
						level = "A2",
						theme = "work",
						title = "Ask for clarification",
						meaning = "request more precise information",
						prerequisites = new[] { "grammar:present_perfect_experience" }
					}
				}
			};
		}
	}
}