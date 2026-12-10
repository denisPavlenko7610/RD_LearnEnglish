using System;
using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class SkillTodayPlanBuilderTests
	{
		private static readonly DateTime Now = new(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc);

		[Test]
		public void TodayPlanUsesExplicitSkillMappingAndExcludesMappedIdsFromLegacyPlan()
		{
			var curriculum = CreateCurriculum();
			var lessons = LegacyCurriculumAdapter.Adapt(curriculum);
			var skillId = "sense:work.reschedule";
			var catalog = CreateCatalog(skillId);
			var mappings = new[]
			{
				new LegacyExerciseSkillMapping
				{
					exerciseId = "test.greetings.01",
					skillId = skillId,
					contextId = "work.meeting-reschedule"
				},
				new LegacyExerciseSkillMapping
				{
					exerciseId = "test.greetings.02",
					skillId = skillId,
					contextId = "work.meeting-reschedule"
				}
			};
			var index = SkillCatalogIndex.Build(catalog, lessons, mappings);

			var plan = SkillTodayPlanBuilder.Build(
				new SessionRequest
				{
					source = SessionPlanner.TodaySource,
					budget = 5,
					seed = 19,
					resumeUnitId = "test.greetings",
					maxRepairs = 2
				},
				curriculum,
				new Profile { items = new List<ExerciseProgress>() },
				new SkillProfile(),
				index,
				lessons,
				Now
			);

			Assert.That(plan.contentVersion, Is.EqualTo(SessionPlanner.SkillContentVersion));
			Assert.That(plan.steps, Has.Length.EqualTo(2));
			Assert.That(plan.steps.Select(step => step.exerciseId).Distinct().Count(), Is.EqualTo(2));
			Assert.That(plan.steps.Count(step => step.isSkillStep), Is.EqualTo(1));
			Assert.That(plan.steps.Single(step => step.isSkillStep).exerciseId, Is.EqualTo("test.greetings.01"));
			Assert.That(plan.steps.Single(step => step.isSkillStep).skillId, Is.EqualTo(skillId));
			Assert.That(plan.steps.Single(step => step.isSkillStep).contextId, Is.EqualTo("work.meeting-reschedule"));
			Assert.That(plan.steps.Single(step => !step.isSkillStep).exerciseId, Is.EqualTo("test.greetings.03"));
		}

		[Test]
		public void CheckpointRejectsTwoMappedStepsForTheSameSkill()
		{
			var curriculum = CreateCurriculum();
			const string skillId = "sense:work.reschedule";
			var plan = new SessionPlan
			{
				id = "duplicate-skill-plan",
				source = SessionPlanner.TodaySource,
				resumeUnitId = "test.greetings",
				budget = 5,
				steps = new[]
				{
					new SessionStep
					{
						unitId = "test.greetings",
						exerciseId = "test.greetings.01",
						isSkillStep = true,
						skillId = skillId,
						contextId = "work.meeting-reschedule",
						mode = ExerciseMode.TypedRecall,
						lessonStage = LessonStage.Recall
					},
					new SessionStep
					{
						unitId = "test.greetings",
						exerciseId = "test.greetings.02",
						isSkillStep = true,
						skillId = skillId,
						contextId = "work.meeting-reschedule",
						mode = ExerciseMode.Assembly,
						lessonStage = LessonStage.Build
					}
				},
				plannedUtc = Now.ToString("O"),
				contentVersion = SessionPlanner.SkillContentVersion
			};
			var checkpoint = new SessionCheckpoint
			{
				plan = plan,
				cursor = 1,
				outcomes = new[]
				{
					new SessionStepOutcome
					{
						stepIndex = 0,
						exerciseId = "test.greetings.01",
						attemptId = "duplicate-skill-attempt",
						isMainPractice = true
					}
				},
				activeSeconds = 1d,
				contentVersion = SessionPlanner.SkillContentVersion,
				attemptId = "duplicate-skill-attempt"
			};

			Assert.Throws<ArgumentException>(() => checkpoint.Validate(curriculum));
		}

		[Test]
		public void SkillPlannerUsesAdaptationRecommendationToChooseAnAuthoredSimplerFormat()
		{
			var curriculum = CreateCurriculum();
			var lessons = LegacyCurriculumAdapter.Adapt(curriculum);
			const string skillId = "sense:work.reschedule";
			var index = SkillCatalogIndex.Build(
				CreateCatalog(skillId),
				lessons,
				new[]
				{
					new LegacyExerciseSkillMapping
					{
						exerciseId = "test.greetings.01",
						skillId = skillId,
						contextId = "work.meeting-reschedule"
					},
					new LegacyExerciseSkillMapping
					{
						exerciseId = "test.greetings.02",
						skillId = skillId,
						contextId = "work.meeting-reschedule"
					}
				}
			);
			var progress = new SkillProgress { skillId = skillId };
			for (int indexAttempt = 0; indexAttempt < 5; indexAttempt++)
			{
				DateTime attemptedUtc = Now.AddDays(indexAttempt - 7);
				progress = ReviewPolicy.Apply(
					progress,
					new AttemptEvidence
					{
						attemptId = "attempt." + indexAttempt,
						sessionId = "session.previous",
						variantId = indexAttempt % 2 == 0 ? "test.greetings.01" : "test.greetings.02",
						skillId = skillId,
						contextId = "work.meeting-reschedule",
						mode = ExerciseMode.TypedRecall,
						channel = EvidenceChannel.Writing,
						result = indexAttempt < 2 ? AttemptOutcome.Correct : AttemptOutcome.Incorrect,
						utc = attemptedUtc.ToString("O"),
						durationSeconds = 12
					}
				);
			}

			var plan = SkillSessionPlanner.Build(
				new SessionRequest { source = SessionPlanner.TodaySource, budget = 5, seed = 4, maxRepairs = 2 },
				index,
				lessons,
				new SkillProfile { skills = new List<SkillProgress> { progress } },
				Now
			);

			Assert.That(SkillAdaptationPolicy.Assess(progress).Recommendation,
				Is.EqualTo(SkillDifficultyRecommendation.ChooseSimplerVariant));
			Assert.That(plan.steps, Has.Length.EqualTo(1));
			Assert.That(plan.steps[0].variantId, Is.EqualTo("test.greetings.02"));
			Assert.That(plan.steps[0].format, Is.EqualTo(ExerciseMode.Assembly));
		}

		[Test]
		public void DueLegacyReviewPrecedesANewSkillGoalInTheComposedTodayPlan()
		{
			var curriculum = CreateCurriculum();
			var lessons = LegacyCurriculumAdapter.Adapt(curriculum);
			const string skillId = "sense:work.reschedule";
			var index = SkillCatalogIndex.Build(
				CreateCatalog(skillId),
				lessons,
				new[]
				{
					new LegacyExerciseSkillMapping
					{
						exerciseId = "test.greetings.01",
						skillId = skillId,
						contextId = "work.meeting-reschedule"
					},
					new LegacyExerciseSkillMapping
					{
						exerciseId = "test.greetings.02",
						skillId = skillId,
						contextId = "work.meeting-reschedule"
					}
				}
			);
			var legacyProfile = new Profile
			{
				attempts = 4,
				items = new List<ExerciseProgress>
				{
					new()
					{
						id = "test.greetings.03",
						failed = true,
						dueTicks = Now.Ticks,
						lastAttempt = 1
					}
				}
			};

			var plan = SkillTodayPlanBuilder.Build(
				new SessionRequest
				{
					source = SessionPlanner.TodaySource,
					budget = 5,
					seed = 3,
					resumeUnitId = "test.greetings",
					maxRepairs = 2
				},
				curriculum,
				legacyProfile,
				new SkillProfile(),
				index,
				lessons,
				Now
			);

			Assert.That(plan.steps[0].exerciseId, Is.EqualTo("test.greetings.03"));
			Assert.That(plan.steps[0].isSkillStep, Is.False);
			Assert.That(plan.steps.Any(step => step.isSkillStep), Is.True);
		}

		private static Curriculum CreateCurriculum()
		{
			var curriculum = TestCurriculum.Create();
			curriculum.units[0].exercises = new[]
			{
				Exercise("test.greetings.01", "Type the phrase.", "A coworker reschedules a meeting.", LessonStage.Recall),
				Exercise("test.greetings.02", "Build the phrase.", "A coworker reschedules a meeting.", LessonStage.Build, "Could", "we", "reschedule?"),
				Exercise("test.greetings.03", "Reply to a greeting.", "A coworker says hello.", LessonStage.Recall)
			};
			curriculum.Validate();
			return curriculum;
		}

		private static Exercise Exercise(string id, string prompt, string context, string stage, params string[] tokens) => new()
		{
			id = id,
			prompt = prompt,
			context = context,
			answers = tokens.Length > 0
				? new[] { string.Join(" ", tokens) }
				: new[] { id.EndsWith(".03", StringComparison.Ordinal) ? "hello" : "reschedule" },
			options = Array.Empty<string>(),
			tokens = tokens,
			hint = "Recall the phrase.",
			explanation = "Reschedule means to change the planned time.",
			lesson = 1,
			stage = stage
		};

		private static SkillCatalog CreateCatalog(string skillId) => new()
		{
			skills = new[]
			{
				new SkillItem
				{
					id = skillId,
					kind = SkillKind.Sense,
					level = "A1",
					theme = "people",
					title = "Reschedule a meeting",
					meaning = "Change the time of a planned meeting."
				}
			}
		};
	}
}