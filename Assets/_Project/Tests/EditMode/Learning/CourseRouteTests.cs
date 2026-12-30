using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class CourseRouteTests
	{
		private static Curriculum CreateCurriculum() => new()
		{
			units = new[]
			{
				CreateUnit("b1", "B1", UnitStatus.Validated, "b1.first"),
				CreateUnit("a0", "A0", UnitStatus.Validated, "a0.first"),
				CreateUnit("a1", "A1", UnitStatus.Draft, "a1.first")
			}
		};

		private static Unit CreateUnit(string id, string level, string status, params string[] exerciseIds) => new()
		{
			id = id,
			level = level,
			status = status,
			exercises = exerciseIds.Select(exerciseId => new Exercise { id = exerciseId }).ToArray()
		};

		[Test]
		public void ChosenLevelPassesEarlierTopicsWithoutAddingLearningEvidence()
		{
			var curriculum = CreateCurriculum();
			var profile = new Profile { courseStartLevel = "B1", courseUnit = "b1" };

			Assert.That(CourseRoute.NextTopic(curriculum, profile).id, Is.EqualTo("b1"));
			Assert.That(CourseRoute.PassedByPlacement(profile, curriculum.UnitById("a0")), Is.True);
			Assert.That(profile.items, Is.Empty);

			profile.items.Add(new ExerciseProgress { id = "b1.first" });
			Assert.That(CourseRoute.NextTopic(curriculum, profile), Is.Null);
		}

		[Test]
		public void SavedCoursePositionMovesPastUnattemptedTopicsWithoutWrapping()
		{
			var profile = new Profile { lastUnit = "a0", courseUnit = "b1" };

			Assert.That(CourseRoute.NextTopic(CreateCurriculum(), profile).id, Is.EqualTo("b1"));
			Assert.That(profile.items, Is.Empty);
		}

		[Test]
		public void FromStartsAtRequestedUnitAndWrapsAround()
		{
			var route = CourseRoute.From(CreateCurriculum(), "a1").Select(unit => unit.id).ToArray();

			Assert.That(route, Is.EqualTo(new[] { "a1", "b1", "a0" }));
		}

		[Test]
		public void FromStartsAtFirstUnitWhenRequestedUnitIsUnknown()
		{
			var route = CourseRoute.From(CreateCurriculum(), "unknown").Select(unit => unit.id).ToArray();

			Assert.That(route, Is.EqualTo(new[] { "a0", "a1", "b1" }));
		}

		[Test]
		public void ResolveSelectsNextEligibleUnitWithAnUnintroducedExercise()
		{
			var curriculum = CreateCurriculum();
			var introducedExerciseIds = new HashSet<string> { "a0.first" };

			string resolvedUnitId = CourseRoute.Resolve(curriculum, introducedExerciseIds, "a0");

			Assert.That(resolvedUnitId, Is.EqualTo("b1"));
		}

		[Test]
		public void ResolveKeepsRequestedUnitWhenNoEligibleExerciseIsPending()
		{
			var curriculum = CreateCurriculum();
			var introducedExerciseIds = new HashSet<string> { "a0.first", "a1.first", "b1.first" };

			string resolvedUnitId = CourseRoute.Resolve(curriculum, introducedExerciseIds, "a0");

			Assert.That(resolvedUnitId, Is.EqualTo("a0"));
		}

		[Test]
		public void ResolveReturnsUnitIdWhenCurriculumOrUnitIdIsMissing()
		{
			var introducedExerciseIds = new HashSet<string>();

			Assert.That(CourseRoute.Resolve(null, introducedExerciseIds, "resume-unit"), Is.EqualTo("resume-unit"));
			Assert.That(CourseRoute.Resolve(CreateCurriculum(), introducedExerciseIds, string.Empty), Is.Empty);
		}
	}
}