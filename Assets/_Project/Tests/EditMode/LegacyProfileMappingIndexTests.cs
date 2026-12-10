using System;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class LegacyProfileMappingIndexTests
	{
		[Test]
		public void DeletedExerciseCanBeMappedExplicitlyWithoutBeingInTheCurrentCatalog()
		{
			var manifest = new LegacyProfileMappingManifest
			{
				exerciseSkills = new[]
				{
					new LegacyExerciseSkillMapping
					{
						exerciseId = "exercise.removed",
						skillId = "sense:issue.problem"
					}
				}
			};
			var index = LegacyProfileMappingIndex.Build(CreateCatalog(), new[] { CreateLegacyLesson() }, manifest);

			Assert.That(index.FindSkillIdForExercise("exercise.removed"), Is.EqualTo("sense:issue.problem"));
			Assert.That(index.FindSkillIdForExercise("exercise.unmapped"), Is.Null);

			manifest.exerciseSkills = new[] { manifest.exerciseSkills[0], manifest.exerciseSkills[0] };
			var duplicate = Assert.Throws<ArgumentException>(() =>
				LegacyProfileMappingIndex.Build(CreateCatalog(), new[] { CreateLegacyLesson() }, manifest));
			StringAssert.Contains("exercise.removed", duplicate.Message);

			manifest.exerciseSkills = new[]
			{
				new LegacyExerciseSkillMapping
				{
					exerciseId = "exercise.removed",
					skillId = "sense:missing"
				}
			};
			Assert.Throws<ArgumentException>(() =>
				LegacyProfileMappingIndex.Build(CreateCatalog(), new[] { CreateLegacyLesson() }, manifest));
		}

		[Test]
		public void AmbiguousLegacySenseIsNotInferredOrMergedWithoutExplicitMappings()
		{
			var lesson = CreateLegacyLesson();
			var unmapped = LegacyProfileMappingIndex.Build(CreateCatalog(), new[] { lesson });

			Assert.That(unmapped.FindSkillIdForExercise("legacy.issue.problem"), Is.Null);
			Assert.That(unmapped.FindSkillIdForExercise("legacy.issue.topic"), Is.Null);

			var explicitMappings = LegacyProfileMappingIndex.Build(
				CreateCatalog(),
				new[] { lesson },
				new LegacyProfileMappingManifest
				{
					exerciseSkills = new[]
					{
						new LegacyExerciseSkillMapping
						{
							exerciseId = "legacy.issue.problem",
							skillId = "sense:issue.problem"
						}
					}
				}
			);

			Assert.That(explicitMappings.FindSkillIdForExercise("legacy.issue.problem"), Is.EqualTo("sense:issue.problem"));
			Assert.That(explicitMappings.FindSkillIdForExercise("legacy.issue.topic"), Is.Null);
		}

		[Test]
		public void LastUnitAliasResolvesOnlyToKnownUnitsAndRejectsDuplicateSources()
		{
			var manifest = new LegacyProfileMappingManifest
			{
				unitAliases = new[]
				{
					new LegacyUnitAlias { legacyUnitId = "unit.removed", currentUnitId = "unit.current" }
				}
			};
			var index = LegacyProfileMappingIndex.Build(CreateCatalog(), new[] { CreateLegacyLesson() }, manifest);

			Assert.That(index.FindUnitIdForLastUnit("unit.removed"), Is.EqualTo("unit.current"));
			Assert.That(index.FindUnitIdForLastUnit("unit.unmapped"), Is.Null);

			manifest.unitAliases = new[]
			{
				new LegacyUnitAlias { legacyUnitId = "unit.removed", currentUnitId = "unit.current" },
				new LegacyUnitAlias { legacyUnitId = "unit.removed", currentUnitId = "unit.current" }
			};
			var duplicate = Assert.Throws<ArgumentException>(() =>
				LegacyProfileMappingIndex.Build(CreateCatalog(), new[] { CreateLegacyLesson() }, manifest));
			StringAssert.Contains("unit.removed", duplicate.Message);

			manifest.unitAliases = new[]
			{
				new LegacyUnitAlias { legacyUnitId = "unit.removed", currentUnitId = "unit.unknown" }
			};
			Assert.Throws<ArgumentException>(() =>
				LegacyProfileMappingIndex.Build(CreateCatalog(), new[] { CreateLegacyLesson() }, manifest));
		}

		private static SkillCatalog CreateCatalog() => new()
		{
			skills = new[]
			{
				new SkillItem
				{
					id = "sense:issue.problem",
					kind = SkillKind.Sense,
					level = "A1",
					theme = "work",
					title = "issue (problem)",
					meaning = "a problem that needs attention"
				},
				new SkillItem
				{
					id = "sense:issue.topic",
					kind = SkillKind.Sense,
					level = "A1",
					theme = "work",
					title = "issue (topic)",
					meaning = "a subject for discussion"
				}
			}
		};

		private static LessonDefinition CreateLegacyLesson() => new()
		{
			id = "lesson.issue",
			unitId = "unit.current",
			title = "Legacy issue lesson",
			goal = "Use issue in context.",
			level = "A1",
			theme = "work",
			skillIds = Array.Empty<string>(),
			isLegacy = true,
			variants = new[]
			{
				CreateLegacyVariant("legacy.issue.problem"),
				CreateLegacyVariant("legacy.issue.topic")
			}
		};

		private static ExerciseVariant CreateLegacyVariant(string id) => new()
		{
			id = id,
			lessonId = "lesson.issue",
			mode = ExerciseMode.TypedRecall,
			answers = new[] { "issue" },
			prompt = "What is the issue?",
			context = "A colleague explains a work issue.",
			hint = "It can mean a problem or topic.",
			explanation = "The meaning depends on context.",
			legacySenseId = "sense:issue",
			isLegacy = true
		};
	}
}