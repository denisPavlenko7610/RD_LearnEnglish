using System;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class SkillCatalogIndexTests
	{
		[Test]
		public void BuildsExactDictionaryLookupsForSkillsLessonsAndVariants()
		{
			var catalog = CreateCatalog();
			var lesson = CreateAuthoredLesson();
			var index = SkillCatalogIndex.Build(catalog, new[] { lesson });

			Assert.That(index.FindSkill("sense:daily.routine"), Is.SameAs(catalog.skills[0]));
			Assert.That(index.FindLesson("lesson.daily"), Is.SameAs(lesson));
			Assert.That(index.FindVariant("exercise.recall"), Is.SameAs(lesson.variants[0]));
			Assert.That(index.FindSkillForExercise("exercise.recall"), Is.SameAs(catalog.skills[0]));
			Assert.That(index.FindSkill("sense:DAILY.ROUTINE"), Is.Null);
			Assert.That(index.FindLesson("lesson.missing"), Is.Null);
			Assert.That(index.FindVariant("exercise.missing"), Is.Null);
			Assert.That(index.FindSkillForExercise("exercise.missing"), Is.Null);
		}

		[Test]
		public void BuiltInWrittenInteractionPracticeUsesTwoDistinctMappedContexts()
		{
			var curriculumResource = Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource);
			var skillResource = Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource);
			var mappingResource = Resources.Load<TextAsset>(EnglishBootstrap.SkillMappingResource);
			Assert.That(curriculumResource, Is.Not.Null);
			Assert.That(skillResource, Is.Not.Null);
			Assert.That(mappingResource, Is.Not.Null);

			var curriculum = JsonUtility.FromJson<Curriculum>(curriculumResource.text);
			var skills = JsonUtility.FromJson<SkillCatalog>(skillResource.text);
			var mappings = JsonUtility.FromJson<LegacyProfileMappingManifest>(mappingResource.text);
			var index = SkillCatalogIndex.Build(skills, LegacyCurriculumAdapter.Adapt(curriculum), mappings.exerciseSkills);

			AssertMappedContext(index, "a1.rainy-walk.06", "chunk:write-a1-short-message",
				"leisure.park-meetup.saturday-confirmation");
			AssertMappedContext(index, "a1.rainy-walk.08", "chunk:write-a1-short-message",
				"leisure.rainy-walk.sunday-arrangement");
			AssertMappedContext(index, "a2.missing-keys.08", "chunk:write-a2-practical-message",
				"home.lost-keys.help-reply");
			AssertMappedContext(index, "a2.neighbourhood-picnic.08", "chunk:write-a2-practical-message",
				"leisure.picnic.weather-plan-reply");
			AssertMappedContext(index, "b1.neighbour-project.06", "chunk:write-b1-message-reply",
				"community.garden-project.tool-check-reply");
			AssertMappedContext(index, "b1.neighbour-project.08", "chunk:write-b1-message-reply",
				"community.book-swap.room-capacity-reply");
			AssertMappedContext(index, "b2.write-clear-email.06", "chunk:write-b2-exchange-reply",
				"work.event-thread.attendee-deadline-reply");
			AssertMappedContext(index, "b2.write-clear-email.08", "chunk:write-b2-exchange-reply",
				"work.vendor-plan.installation-question");
		}

		[Test]
		public void BuiltInReadingPracticeUsesTwoDistinctMappedContextsPerLevel()
		{
			var curriculumResource = Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource);
			var skillResource = Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource);
			var mappingResource = Resources.Load<TextAsset>(EnglishBootstrap.SkillMappingResource);
			Assert.That(curriculumResource, Is.Not.Null);
			Assert.That(skillResource, Is.Not.Null);
			Assert.That(mappingResource, Is.Not.Null);

			var curriculum = JsonUtility.FromJson<Curriculum>(curriculumResource.text);
			var skills = JsonUtility.FromJson<SkillCatalog>(skillResource.text);
			var mappings = JsonUtility.FromJson<LegacyProfileMappingManifest>(mappingResource.text);
			var index = SkillCatalogIndex.Build(skills, LegacyCurriculumAdapter.Adapt(curriculum), mappings.exerciseSkills);

			AssertMappedContext(index, "a1.rainy-walk.09", "chunk:read-a1-simple-notices",
				"leisure.park-walk.notice-meeting-point", ExerciseMode.Reading);
			AssertMappedContext(index, "a1.rainy-walk.10", "chunk:read-a1-simple-notices",
				"leisure.park-walk.message-item", ExerciseMode.Reading);
			AssertMappedContext(index, "a2.shop-for-items.04", "chunk:read-a2-practical-texts",
				"shopping.shop.notice-backpack-price", ExerciseMode.Reading);
			AssertMappedContext(index, "a2.ask-directions.04", "chunk:read-a2-practical-texts",
				"city.library-route.bridge-turn", ExerciseMode.Reading);
			AssertMappedContext(index, "b1.cv-profile.04", "chunk:read-b1-factual-work-texts",
				"work.cv-profile.tool-detail", ExerciseMode.Reading);
			AssertMappedContext(index, "b1.work-requirements.04", "chunk:read-b1-factual-work-texts",
				"work.project-brief.required-format", ExerciseMode.Reading);
			AssertMappedContext(index, "b2.weigh-trade-offs.04", "chunk:read-b2-detailed-work-texts",
				"work.reporting-options.csv-purpose", ExerciseMode.Reading);
			AssertMappedContext(index, "b2.disagree-with-evidence.04", "chunk:read-b2-detailed-work-texts",
				"work.readiness-check.evidence-limit", ExerciseMode.Reading);
		}

		[Test]
		public void BuiltInWrittenProductionPracticeUsesTwoDistinctMappedContextsPerLevel()
		{
			var curriculumResource = Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource);
			var skillResource = Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource);
			var mappingResource = Resources.Load<TextAsset>(EnglishBootstrap.SkillMappingResource);
			Assert.That(curriculumResource, Is.Not.Null);
			Assert.That(skillResource, Is.Not.Null);
			Assert.That(mappingResource, Is.Not.Null);

			var curriculum = JsonUtility.FromJson<Curriculum>(curriculumResource.text);
			var skills = JsonUtility.FromJson<SkillCatalog>(skillResource.text);
			var mappings = JsonUtility.FromJson<LegacyProfileMappingManifest>(mappingResource.text);
			var index = SkillCatalogIndex.Build(skills, LegacyCurriculumAdapter.Adapt(curriculum), mappings.exerciseSkills);

			AssertMappedContext(index, "a1.rainy-walk.11", "chunk:write-a1-simple-description",
				"leisure.rainy-walk.cool-weather-clothing");
			AssertMappedContext(index, "a1.rainy-walk.12", "chunk:write-a1-simple-description",
				"leisure.rainy-walk.wet-path-safety");
			AssertMappedContext(index, "a2.missing-keys.09", "chunk:write-a2-familiar-account",
				"home.key-search.search-plan-note");
			AssertMappedContext(index, "a2.neighbourhood-picnic.09", "chunk:write-a2-familiar-account",
				"leisure.picnic.weather-fallback-note");
			AssertMappedContext(index, "b1.cv-profile.08", "chunk:write-b1-connected-text",
				"work.cv.weekly-reports-profile");
			AssertMappedContext(index, "b1.work-experience.08", "chunk:write-b1-connected-text",
				"work.experience.booking-service-project");
			AssertMappedContext(index, "b2.weigh-trade-offs.06", "chunk:write-b2-practical-recommendation",
				"work.reporting.printed-schedule-recommendation");
			AssertMappedContext(index, "b2.weigh-trade-offs.08", "chunk:write-b2-practical-recommendation",
				"work.reporting.pdf-csv-recommendation");
		}

		[Test]
		public void UnknownLessonSkillReferenceReportsBothIds()
		{
			var lesson = CreateAuthoredLesson();
			lesson.skillIds = new[] { "sense:missing" };
			lesson.variants[0].primarySkillId = "sense:missing";

			var exception = Assert.Throws<ArgumentException>(() => SkillCatalogIndex.Build(CreateCatalog(), new[] { lesson }));

			StringAssert.Contains("sense:missing", exception.Message);
			StringAssert.Contains("lesson lesson.daily", exception.Message);
		}

		[Test]
		public void VariantPrimarySkillOutsideLessonReportsVariantAndSkillIds()
		{
			var lesson = CreateAuthoredLesson();
			lesson.variants[0].primarySkillId = "sense:missing";

			var exception = Assert.Throws<ArgumentException>(() => SkillCatalogIndex.Build(CreateCatalog(), new[] { lesson }));

			StringAssert.Contains("exercise.recall", exception.Message);
			StringAssert.Contains("sense:missing", exception.Message);
		}

		[Test]
		public void UnknownExposureSkillReferenceReportsVariantAndSkillIds()
		{
			var lesson = CreateAuthoredLesson();
			lesson.variants[0].exposureSkillIds = new[] { "sense:missing" };

			var exception = Assert.Throws<ArgumentException>(() => SkillCatalogIndex.Build(CreateCatalog(), new[] { lesson }));

			StringAssert.Contains("exercise.recall", exception.Message);
			StringAssert.Contains("sense:missing", exception.Message);
		}

		[Test]
		public void AuthoredMatchingVariantsRequireSkillIdsForEveryPair()
		{
			var lesson = CreateAuthoredLesson();
			lesson.variants[0].mode = ExerciseMode.Matching;
			lesson.variants[0].pairs = new[]
			{
				new MatchPair { left = "morning", right = "утро" },
				new MatchPair { left = "evening", right = "вечер" },
				new MatchPair { left = "night", right = "ночь" }
			};

			Assert.Throws<ArgumentException>(() => SkillCatalogIndex.Build(CreateCatalog(), new[] { lesson }));
		}

		[Test]
		public void AuthoredMatchingPairsRequireDistinctSkillsThatBelongToTheirLesson()
		{
			var lesson = CreateMatchingLesson();
			var catalog = CreateMatchingCatalog();
			Assert.DoesNotThrow(() => SkillCatalogIndex.Build(catalog, new[] { lesson }));

			lesson.variants[0].pairs[1].skillId = "sense:missing";
			var exception = Assert.Throws<ArgumentException>(() => SkillCatalogIndex.Build(catalog, new[] { lesson }));

			StringAssert.Contains("exercise.recall", exception.Message);
			StringAssert.Contains("sense:missing", exception.Message);
		}

		[Test]
		public void AuthoredMatchingPairsCannotReuseASkillOrOmitThePrimarySkill()
		{
			var lesson = CreateMatchingLesson();
			lesson.variants[0].pairs[2].skillId = lesson.variants[0].pairs[1].skillId;
			Assert.Throws<ArgumentException>(() => SkillCatalogIndex.Build(CreateMatchingCatalog(), new[] { lesson }));

			lesson = CreateMatchingLesson();
			lesson.variants[0].primarySkillId = "sense:work.status_update";
			Assert.Throws<ArgumentException>(() => SkillCatalogIndex.Build(CreateMatchingCatalog(), new[] { lesson }));
		}

		[Test]
		public void AuthoredMatchingPairsRejectAmbiguousNormalizedLabels()
		{
			var lesson = CreateMatchingLesson();
			lesson.variants[0].pairs[2].left = " MEETING! ";

			Assert.Throws<ArgumentException>(() => SkillCatalogIndex.Build(CreateMatchingCatalog(), new[] { lesson }));
		}

		[Test]
		public void DuplicateLessonIdsAreRejectedWithTheStableId()
		{
			var first = CreateAuthoredLesson("lesson.duplicate", "exercise.one");
			var second = CreateAuthoredLesson("lesson.duplicate", "exercise.two");

			var exception = Assert.Throws<ArgumentException>(() =>
				SkillCatalogIndex.Build(CreateCatalog(), new[] { first, second }));

			StringAssert.Contains("lesson.duplicate", exception.Message);
		}

		[Test]
		public void DuplicateVariantIdsAcrossLessonsAreRejectedWithTheStableId()
		{
			var first = CreateAuthoredLesson("lesson.one", "exercise.duplicate");
			var second = CreateAuthoredLesson("lesson.two", "exercise.duplicate");

			var exception = Assert.Throws<ArgumentException>(() =>
				SkillCatalogIndex.Build(CreateCatalog(), new[] { first, second }));

			StringAssert.Contains("exercise.duplicate", exception.Message);
		}

		[Test]
		public void LegacyMappingResolvesSkillWithoutChangingTheLegacyExerciseId()
		{
			var catalog = CreateCatalog();
			var lesson = CreateLegacyLesson("lesson.legacy", "legacy.exercise.01");
			var index = SkillCatalogIndex.Build(
				catalog,
				new[] { lesson },
				new[] { new LegacyExerciseSkillMapping { exerciseId = "legacy.exercise.01", skillId = "sense:daily.routine" } });

			Assert.That(index.FindSkillForExercise("legacy.exercise.01"), Is.SameAs(catalog.skills[0]));
			Assert.That(index.FindVariant("legacy.exercise.01"), Is.SameAs(lesson.variants[0]));
			Assert.That(lesson.variants[0].id, Is.EqualTo("legacy.exercise.01"));
			Assert.That(lesson.variants[0].primarySkillId, Is.Null);
			Assert.That(SkillCatalogIndex.Build(catalog, new[] { lesson }).FindSkillForExercise("legacy.exercise.01"), Is.Null);
		}

		[Test]
		public void LegacyMappingRejectsUnknownExerciseAndSkillIds()
		{
			var lesson = CreateLegacyLesson("lesson.legacy", "legacy.exercise.01");
			var unknownExercise = Assert.Throws<ArgumentException>(() => SkillCatalogIndex.Build(
				CreateCatalog(),
				new[] { lesson },
				new[] { new LegacyExerciseSkillMapping { exerciseId = "legacy.missing", skillId = "sense:daily.routine" } }));
			StringAssert.Contains("legacy.missing", unknownExercise.Message);

			var unknownSkill = Assert.Throws<ArgumentException>(() => SkillCatalogIndex.Build(
				CreateCatalog(),
				new[] { lesson },
				new[] { new LegacyExerciseSkillMapping { exerciseId = "legacy.exercise.01", skillId = "sense:missing" } }));
			StringAssert.Contains("legacy.exercise.01", unknownSkill.Message);
			StringAssert.Contains("sense:missing", unknownSkill.Message);

			var authoredLesson = CreateAuthoredLesson();
			var authoredTarget = Assert.Throws<ArgumentException>(() => SkillCatalogIndex.Build(
				CreateCatalog(),
				new[] { authoredLesson },
				new[] { new LegacyExerciseSkillMapping { exerciseId = "exercise.recall", skillId = "sense:daily.routine" } }));
			StringAssert.Contains("exercise.recall", authoredTarget.Message);
		}

		[Test]
		public void DuplicateLegacyMappingsAreRejectedWithTheExerciseId()
		{
			var lesson = CreateLegacyLesson("lesson.legacy", "legacy.exercise.01");
			var mappings = new[]
			{
				new LegacyExerciseSkillMapping { exerciseId = "legacy.exercise.01", skillId = "sense:daily.routine" },
				new LegacyExerciseSkillMapping { exerciseId = "legacy.exercise.01", skillId = "sense:daily.routine" }
			};

			var exception = Assert.Throws<ArgumentException>(() => SkillCatalogIndex.Build(CreateCatalog(), new[] { lesson }, mappings));

			StringAssert.Contains("legacy.exercise.01", exception.Message);
		}

		private static SkillCatalog CreateCatalog()
		{
			return new SkillCatalog
			{
				skills = new[]
				{
					new SkillItem
					{
						id = "sense:daily.routine",
						kind = SkillKind.Sense,
						level = "A1",
						theme = "work",
						title = "daily routine",
						meaning = "an activity done regularly"
					}
				}
			};
		}

		private static SkillCatalog CreateMatchingCatalog()
		{
			SkillCatalog catalog = CreateCatalog();
			catalog.skills = new[]
			{
				catalog.skills[0],
				new SkillItem
				{
					id = "sense:work.meeting",
					kind = SkillKind.Sense,
					level = "A1",
					theme = "work",
					title = "meeting",
					meaning = "a planned conversation"
				},
				new SkillItem
				{
					id = "sense:work.schedule",
					kind = SkillKind.Sense,
					level = "A1",
					theme = "work",
					title = "schedule",
					meaning = "a plan of activities"
				},
				new SkillItem
				{
					id = "sense:work.status_update",
					kind = SkillKind.Sense,
					level = "A1",
					theme = "work",
					title = "status update",
					meaning = "a report about current work"
				}
			};
			return catalog;
		}

		private static LessonDefinition CreateMatchingLesson()
		{
			LessonDefinition lesson = CreateAuthoredLesson();
			lesson.skillIds = new[]
			{
				"sense:daily.routine",
				"sense:work.meeting",
				"sense:work.schedule",
				"sense:work.status_update"
			};
			ExerciseVariant variant = lesson.variants[0];
			variant.mode = ExerciseMode.Matching;
			variant.pairs = new[]
			{
				new MatchPair { left = "routine", right = "распорядок", skillId = "sense:daily.routine" },
				new MatchPair { left = "meeting", right = "встреча", skillId = "sense:work.meeting" },
				new MatchPair { left = "schedule", right = "расписание", skillId = "sense:work.schedule" }
			};
			return lesson;
		}

		private static void AssertMappedContext(
			SkillCatalogIndex index,
			string exerciseId,
			string skillId,
			string contextId,
			string mode = ExerciseMode.TypedRecall
		)
		{
			Assert.That(index.FindSkillForExercise(exerciseId)?.id, Is.EqualTo(skillId));
			Assert.That(index.FindContextIdForExercise(exerciseId), Is.EqualTo(contextId));
			var variant = index.FindVariant(exerciseId);
			Assert.That(variant?.mode, Is.EqualTo(mode));
			if (mode == ExerciseMode.Reading)
			{
				Assert.That(variant?.transcript, Is.Not.Empty);
				Assert.That(variant?.transcript, Does.Not.Contain(variant?.context));
			}
		}

		private static LessonDefinition CreateAuthoredLesson(string lessonId = "lesson.daily", string exerciseId = "exercise.recall")
		{
			return new LessonDefinition
			{
				id = lessonId,
				title = "Daily routine",
				goal = "Talk about a daily routine.",
				level = "A1",
				theme = "work",
				skillIds = new[] { "sense:daily.routine" },
				variants = new[]
				{
					new ExerciseVariant
					{
						id = exerciseId,
						lessonId = lessonId,
						primarySkillId = "sense:daily.routine",
						contextId = "work.daily_routine",
						mode = ExerciseMode.TypedRecall,
						difficulty = 1,
						estimatedSeconds = 20,
						status = "draft",
						answers = new[] { "I start work at nine." },
						prompt = "What time do you start work?",
						context = "A colleague asks about your schedule.",
						hint = "Start with I start ...",
						explanation = "Use the present simple for a routine."
					}
				}
			};
		}

		private static LessonDefinition CreateLegacyLesson(string lessonId, string exerciseId)
		{
			return new LessonDefinition
			{
				id = lessonId,
				unitId = "legacy.unit",
				title = "Legacy lesson",
				goal = "Practice the legacy item.",
				level = "A1",
				theme = "work",
				skillIds = Array.Empty<string>(),
				isLegacy = true,
				variants = new[]
				{
					new ExerciseVariant
					{
						id = exerciseId,
						lessonId = lessonId,
						mode = ExerciseMode.TypedRecall,
						answers = new[] { "I start work at nine." },
						prompt = "What time do you start work?",
						context = "A colleague asks about your schedule.",
						hint = "Start with I start ...",
						explanation = "Use the present simple for a routine.",
						isLegacy = true
					}
				}
			};
		}
	}
}