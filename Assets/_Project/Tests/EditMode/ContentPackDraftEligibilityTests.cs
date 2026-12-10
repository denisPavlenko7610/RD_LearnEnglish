using System;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class ContentPackDraftEligibilityTests
	{
		private static readonly DateTime Now = new(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);

		[Test]
		public void LegacyTodayDoesNotScheduleDraftUnits()
		{
			var curriculum = new Curriculum
			{
				units = new[]
				{
					new Unit
					{
						id = "unit.draft",
						status = UnitStatus.Draft,
						exercises = new[] { new Exercise { id = "exercise.draft" } }
					}
				}
			};

			var plan = SessionPlanner.Build(new SessionRequest
			{
				source = SessionPlanner.TodaySource,
				budget = 5,
				seed = 1,
				maxRepairs = 0
			}, curriculum, new Profile(), Now);

			Assert.That(plan.steps, Is.Empty);
		}

		[Test]
		public void ValidatedUnitCanBeScheduled()
		{
			var curriculum = new Curriculum
			{
				units = new[]
				{
					new Unit
					{
						id = "unit.validated",
						status = UnitStatus.Validated,
						exercises = new[] { new Exercise { id = "exercise.validated" } }
					}
				}
			};

			var plan = SessionPlanner.Build(new SessionRequest
			{
				source = SessionPlanner.TodaySource,
				budget = 5,
				seed = 1,
				maxRepairs = 0
			}, curriculum, new Profile(), Now);

			Assert.That(plan.steps, Has.Length.EqualTo(1));
			Assert.That(plan.steps[0].exerciseId, Is.EqualTo("exercise.validated"));
		}

		[Test]
		public void DraftCheckpointCannotResumeAgainstTheCurrentCurriculum()
		{
			var curriculum = TestCurriculum.Create();
			curriculum.units[0].status = UnitStatus.Validated;
			var plan = SessionPlanner.Build(new SessionRequest
			{
				source = SessionPlanner.TodaySource,
				budget = 5,
				seed = 1,
				resumeUnitId = curriculum.units[0].id,
				maxRepairs = 0
			}, curriculum, new Profile(), Now);
			var step = plan.steps[0];
			var checkpoint = new SessionCheckpoint
			{
				plan = plan,
				cursor = 1,
				outcomes = new[]
				{
					new SessionStepOutcome
					{
						stepIndex = 0,
						exerciseId = step.exerciseId,
						attemptId = "draft-checkpoint-attempt",
						isMainPractice = true
					}
				},
				contentVersion = plan.contentVersion,
				attemptId = "draft-checkpoint-attempt"
			};
			curriculum.units[0].status = UnitStatus.Draft;

			var exception = Assert.Throws<ArgumentException>(() => checkpoint.Validate(curriculum));
			StringAssert.Contains(step.exerciseId, exception.Message);
		}

		[Test]
		public void ManualPracticeCheckpointCanResumeDraftContent()
		{
			var curriculum = TestCurriculum.Create();
			curriculum.units[0].status = UnitStatus.Draft;
			var plan = SessionPlanner.Build(new SessionRequest
			{
				source = SessionPlanner.ManualPracticeSource,
				budget = 5,
				seed = 1,
				unitId = curriculum.units[0].id,
				maxRepairs = 0
			}, curriculum, new Profile(), Now);
			var step = plan.steps[0];
			var checkpoint = new SessionCheckpoint
			{
				plan = plan,
				cursor = 1,
				outcomes = new[]
				{
					new SessionStepOutcome
					{
						stepIndex = 0,
						exerciseId = step.exerciseId,
						attemptId = "manual-draft-attempt"
					}
				},
				contentVersion = plan.contentVersion,
				attemptId = "manual-draft-attempt"
			};

			Assert.DoesNotThrow(() => checkpoint.Validate(curriculum));
		}

		[Test]
		public void SkillTodayDoesNotScheduleDraftVariants()
		{
			const string skillId = "sense:content.pack";
			var variant = new ExerciseVariant
			{
				id = "variant.content.pack",
				primarySkillId = skillId,
				contextId = "context.content.pack",
				lessonId = "lesson.content.pack",
				mode = ExerciseMode.TypedRecall,
				difficulty = 2,
				stage = LessonStage.Recall,
				estimatedSeconds = 30,
				answers = new[] { "An answer" },
				prompt = "Write an answer",
				context = "A practical situation",
				hint = "Think about the context",
				explanation = "This answer fits the situation",
				status = UnitStatus.Draft
			};
			var lesson = new LessonDefinition
			{
				id = "lesson.content.pack",
				title = "Practice",
				goal = "Use a practical phrase",
				level = "A2",
				theme = "work",
				skillIds = new[] { skillId },
				variants = new[] { variant }
			};
			var catalog = new SkillCatalog
			{
				skills = new[]
				{
					new SkillItem
					{
						id = skillId,
						kind = SkillKind.Sense,
						level = "A2",
						theme = "work",
						title = "Practice",
						meaning = "Use a practical phrase"
					}
				}
			};
			var index = SkillCatalogIndex.Build(catalog, new[] { lesson });

			var plan = SkillSessionPlanner.Build(new SessionRequest
			{
				source = SessionPlanner.TodaySource,
				budget = 5,
				seed = 1,
				maxRepairs = 0
			}, index, new[] { lesson }, new SkillProfile(), Now);

			Assert.That(plan.steps, Is.Empty);
		}
	}
}