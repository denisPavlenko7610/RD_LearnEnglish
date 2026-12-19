using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class SkillSessionPlannerTests
	{
		private static readonly DateTime Now = new(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc);

		[Test]
		public void PlannerPrefersAnUnseenContextAndARecallVariantWhenConfirmationIsInsufficient()
		{
			const string skillId = "sense:work.status";
			var fixtures = CatalogWith(
				Variant("work.office.recall", skillId, "work.office", ExerciseMode.TypedRecall, LessonStage.Recall),
				Variant("work.travel.choice", skillId, "travel.booking", ExerciseMode.Recognition, LessonStage.Use),
				Variant("work.travel.reading", skillId, "travel.booking", ExerciseMode.Reading, LessonStage.Recall)
			);
			var profile = ProfileWith(ProgressWithWriting(skillId, Now.AddDays(-2), "work.office", "work.office.recall"));

			var plan = SkillSessionPlanner.Build(Request(5, 17), fixtures.Index, fixtures.Lessons, profile, Now);

			Assert.That(plan.steps, Has.Length.EqualTo(1));
			Assert.That(plan.steps[0].skillId, Is.EqualTo(skillId));
			Assert.That(plan.steps[0].variantId, Is.EqualTo("work.travel.reading"));
			Assert.That(plan.steps[0].contextId, Is.EqualTo("travel.booking"));
			Assert.That(plan.steps[0].format, Is.EqualTo(ExerciseMode.Reading));
			Assert.That(plan.steps[0].lessonStage, Is.EqualTo(LessonStage.Recall));
			Assert.That(plan.steps[0].reviewStage, Is.Zero);
			Assert.That(plan.steps[0].needsIndependentRecall, Is.True);
			Assert.That(plan.steps[0].isDueReview, Is.True);
			Assert.That(profile.skills[0].contextIds, Is.EquivalentTo(new[] { "work.office" }));
			Assert.That(profile.skills[0].independentCount, Is.EqualTo(1));
		}

		[Test]
		public void PlannerSelectsCommunityExperienceAfterInterviewContextHasBeenRecorded()
		{
			const string unitId = "b1.share-experience";
			const string skillId = "chunk:describe-work-experience";
			const string interviewExerciseId = "b1.share-experience.recall-interview";
			const string transferExerciseId = "b1.share-experience.use-community-event";
			var curriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			curriculum.units.Single(unit => unit.id == unitId).status = UnitStatus.Validated;
			var lessons = LegacyCurriculumAdapter.Adapt(curriculum);
			var skillCatalog = JsonUtility.FromJson<SkillCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource).text
			);
			var skillMapping = JsonUtility.FromJson<LegacyProfileMappingManifest>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillMappingResource).text
			);
			var index = SkillCatalogIndex.Build(skillCatalog, lessons, skillMapping.exerciseSkills);
			var interviewContext = index.FindContextIdForExercise(interviewExerciseId);
			var transferContext = index.FindContextIdForExercise(transferExerciseId);
			var profile = ProfileWith(ProgressWithWriting(
				skillId,
				Now.AddDays(-2),
				interviewContext,
				interviewExerciseId
			));

			var plan = SkillSessionPlanner.Build(
				Request(5, 23),
				index,
				new[] { lessons.Single(lesson => lesson.unitId == unitId) },
				profile,
				Now
			);

			Assert.That(transferContext, Is.Not.EqualTo(interviewContext));
			Assert.That(plan.steps, Has.Length.EqualTo(1));
			Assert.That(plan.steps[0].skillId, Is.EqualTo(skillId));
			Assert.That(plan.steps[0].variantId, Is.EqualTo(transferExerciseId));
			Assert.That(plan.steps[0].contextId, Is.EqualTo(transferContext));
			Assert.That(plan.steps[0].format, Is.EqualTo(ExerciseMode.TypedRecall));
		}

		[Test]
		public void NewSkillWithoutProgressCanBePlannedTodayButNotAsReview()
		{
			const string skillId = "sense:home.storage";
			var fixtures = CatalogWith(
				Variant("storage.choice", skillId, "home.storage", ExerciseMode.Recognition, LessonStage.Recognise),
				Variant("storage.recall", skillId, "home.storage", ExerciseMode.TypedRecall, LessonStage.Recall)
			);
			var profile = new SkillProfile();

			var today = SkillSessionPlanner.Build(Request(5, 6), fixtures.Index, fixtures.Lessons, profile, Now);
			var review = SkillSessionPlanner.Build(
				Request(5, 6, SessionPlanner.ReviewOnlySource),
				fixtures.Index,
				fixtures.Lessons,
				profile,
				Now
			);

			Assert.That(today.steps, Has.Length.EqualTo(1));
			Assert.That(today.steps[0].skillId, Is.EqualTo(skillId));
			Assert.That(today.steps[0].variantId, Is.EqualTo("storage.recall"));
			Assert.That(today.steps[0].needsIndependentRecall, Is.True);
			Assert.That(today.steps[0].isDueReview, Is.False);
			Assert.That(review.steps, Is.Empty);
			Assert.That(profile.skills, Is.Empty);
		}

		[Test]
		public void ReadingFocusRanksReadingNewSkillVariantsBeforeOtherFormats()
		{
			var variants = Enumerable.Range(0, 6)
				.Select(index => Variant(
					"focus.variant." + index,
					"sense:focus." + index,
					"focus.context." + index,
					index < 3 ? ExerciseMode.Reading : ExerciseMode.TypedRecall,
					LessonStage.Recall
				))
				.ToArray();
			var fixtures = CatalogWith(variants);
			var profile = new SkillProfile();
			var request = Request(5, 33);
			request.focus = StudyFocus.Reading;

			var plan = SkillSessionPlanner.Build(request, fixtures.Index, fixtures.Lessons, profile, Now);

			Assert.That(plan.steps, Has.Length.EqualTo(5));
			Assert.That(plan.steps.Take(3).All(step => step.format == ExerciseMode.Reading), Is.True);
			Assert.That(profile.skills, Is.Empty);
		}

		[Test]
		public void ReadingFocusSelectsAReadingVariantWithinThePreferredSkill()
		{
			const string skillId = "sense:focus.reading";
			var fixtures = CatalogWith(
				Variant("focus.typed", skillId, "focus.context", ExerciseMode.TypedRecall, LessonStage.Recall),
				Variant("focus.reading", skillId, "focus.context", ExerciseMode.Reading, LessonStage.Recall)
			);
			var progress = ReviewPolicy.Apply(
				null,
				Attempt("focus-first-recall", skillId, "focus.typed", AttemptOutcome.Correct,
					EvidenceChannel.Writing, ExerciseMode.TypedRecall, "focus.context", Now.AddDays(-9))
			);
			progress = ReviewPolicy.Apply(
				progress,
				Attempt("focus-delayed-recall", skillId, "focus.typed", AttemptOutcome.Correct,
					EvidenceChannel.Writing, ExerciseMode.TypedRecall, "focus.context", Now.AddDays(-2))
			);
			progress.dueUtc = Now.AddMinutes(-1).ToString("O", CultureInfo.InvariantCulture);
			var request = Request(5, 37);
			request.focus = StudyFocus.Reading;

			var plan = SkillSessionPlanner.Build(request, fixtures.Index, fixtures.Lessons, ProfileWith(progress), Now);

			Assert.That(plan.steps, Has.Length.EqualTo(1));
			Assert.That(plan.steps[0].variantId, Is.EqualTo("focus.reading"));
			Assert.That(plan.steps[0].format, Is.EqualTo(ExerciseMode.Reading));
			Assert.That(plan.steps[0].needsIndependentRecall, Is.False);
			Assert.That(plan.steps[0].isDueReview, Is.True);
		}

		[Test]
		public void PlannerAvoidsTheLastVariantAndVariesFormatWhenNoOtherContextExists()
		{
			const string skillId = "sense:work.status";
			var fixtures = CatalogWith(
				Variant("work.office.recall", skillId, "work.office", ExerciseMode.TypedRecall, LessonStage.Recall),
				Variant("work.office.reading", skillId, "work.office", ExerciseMode.Reading, LessonStage.Recall)
			);
			var progress = ProgressWithWriting(skillId, Now.AddDays(-2), "work.office", "work.office.recall");
			progress = ReviewPolicy.Apply(
				progress,
				Attempt("same-day-second", skillId, "work.office.recall", AttemptOutcome.Correct, EvidenceChannel.Writing,
					ExerciseMode.TypedRecall, "work.office", Now.AddDays(-2).AddHours(1))
			);
			var profile = ProfileWith(progress);

			var plan = SkillSessionPlanner.Build(Request(5, 2), fixtures.Index, fixtures.Lessons, profile, Now);

			Assert.That(plan.steps[0].variantId, Is.EqualTo("work.office.reading"));
			Assert.That(plan.steps[0].format, Is.EqualTo(ExerciseMode.Reading));
			Assert.That(plan.steps[0].needsIndependentRecall, Is.True);
		}

		[Test]
		public void PlannerPrioritizesDueRepairsAndReportsReviewStateWithoutApplyingEvidence()
		{
			const string repairSkillId = "sense:work.deadline";
			const string dueSkillId = "sense:travel.booking";
			var fixtures = CatalogWith(
				Variant("deadline.recall", repairSkillId, "work.deadline", ExerciseMode.TypedRecall, LessonStage.Recall),
				Variant("booking.recall", dueSkillId, "travel.booking", ExerciseMode.TypedRecall, LessonStage.Recall)
			);
			var repair = ReviewPolicy.Apply(
				null,
				Attempt("repair-error", repairSkillId, "deadline.last", AttemptOutcome.Incorrect, EvidenceChannel.Writing,
					ExerciseMode.TypedRecall, "work.deadline", Now.AddDays(-2))
			);
			var ordinaryDue = ProgressWithWriting(dueSkillId, Now.AddDays(-4), "travel.booking", "booking.last");
			var profile = ProfileWith(repair, ordinaryDue);

			var plan = SkillSessionPlanner.Build(Request(5, 3), fixtures.Index, fixtures.Lessons, profile, Now);

			Assert.That(plan.steps, Has.Length.EqualTo(2));
			Assert.That(plan.steps[0].skillId, Is.EqualTo(repairSkillId));
			Assert.That(plan.steps[0].isRepair, Is.True);
			Assert.That(plan.steps[0].isDueReview, Is.True);
			Assert.That(plan.steps[1].skillId, Is.EqualTo(dueSkillId));
			Assert.That(plan.steps[1].isRepair, Is.False);
			Assert.That(repair.needsRepair, Is.True);
			Assert.That(repair.history, Has.Count.EqualTo(1));
		}

		[Test]
		public void PlannerUsesIndependentRecallForInsufficientEvidenceButDoesNotRepeatBeforeFutureDue()
		{
			const string futureSkillId = "sense:home.storage";
			const string unscheduledSkillId = "sense:work.update";
			var fixtures = CatalogWith(
				Variant("storage.choice", futureSkillId, "home.storage", ExerciseMode.Recognition, LessonStage.Recognise),
				Variant("storage.recall", futureSkillId, "home.storage", ExerciseMode.TypedRecall, LessonStage.Recall),
				Variant("update.choice", unscheduledSkillId, "work.update", ExerciseMode.Recognition, LessonStage.Recognise),
				Variant("update.recall", unscheduledSkillId, "work.update", ExerciseMode.TypedRecall, LessonStage.Recall)
			);
			var futureDue = ReviewPolicy.Apply(
				null,
				Attempt("future-choice", futureSkillId, "storage.choice", AttemptOutcome.Correct, EvidenceChannel.Choice,
					ExerciseMode.Recognition, "home.storage", Now.AddHours(-12))
			);
			var unscheduled = ReviewPolicy.Apply(
				null,
				Attempt("self-check", unscheduledSkillId, "update.self-check", AttemptOutcome.SelfReported,
					EvidenceChannel.SelfReported, ExerciseMode.SelfCheck, "work.update", Now.AddDays(-2))
			);
			var profile = ProfileWith(futureDue, unscheduled);

			var plan = SkillSessionPlanner.Build(Request(5, 9), fixtures.Index, fixtures.Lessons, profile, Now);

			Assert.That(plan.steps, Has.Length.EqualTo(1));
			Assert.That(plan.steps[0].skillId, Is.EqualTo(unscheduledSkillId));
			Assert.That(plan.steps[0].variantId, Is.EqualTo("update.recall"));
			Assert.That(plan.steps[0].needsIndependentRecall, Is.True);
			Assert.That(plan.steps[0].isDueReview, Is.False);
			Assert.That(futureDue.dueUtc, Is.Not.Empty);
		}

		[Test]
		public void TodayHonorsRepairCapAndFillsRemainingBudgetWithOtherDueSkills()
		{
			var variants = new List<ExerciseVariant>();
			var progress = new List<SkillProgress>();
			for (int index = 0; index < 3; index++)
			{
				string skillId = "sense:repair.skill" + index;
				variants.Add(Variant("repair." + index, skillId, "work.repair" + index, ExerciseMode.TypedRecall, LessonStage.Recall));
				progress.Add(ReviewPolicy.Apply(null, Attempt("error." + index, skillId, "repair." + index,
					AttemptOutcome.Incorrect, EvidenceChannel.Writing, ExerciseMode.TypedRecall, "work.repair" + index, Now.AddDays(-2))));
			}
			for (int index = 0; index < 2; index++)
			{
				string skillId = "sense:due.skill" + index;
				variants.Add(Variant("due." + index, skillId, "work.due" + index, ExerciseMode.TypedRecall, LessonStage.Recall));
				progress.Add(ProgressWithWriting(skillId, Now.AddDays(-3), "work.due" + index, "due.last." + index));
			}
			var fixtures = CatalogWith(variants.ToArray());

			var plan = SkillSessionPlanner.Build(Request(5, 12, maxRepairs: 1), fixtures.Index, fixtures.Lessons, ProfileWith(progress.ToArray()), Now);

			Assert.That(plan.steps, Has.Length.EqualTo(3));
			Assert.That(plan.steps.Count(step => step.isRepair), Is.EqualTo(1));
			Assert.That(plan.steps.Count(step => !step.isRepair), Is.EqualTo(2));
		}

		[Test]
		public void PlannerPreservesTodayAndReviewOnlySessionLimitsAndSeededOrder()
		{
			var variants = new List<ExerciseVariant>();
			var progress = new List<SkillProgress>();
			for (int index = 0; index < 20; index++)
			{
				string skillId = "sense:limit.skill" + index;
				string variantId = "limit.variant" + index;
				variants.Add(Variant(variantId, skillId, "work.limit" + index, ExerciseMode.TypedRecall, LessonStage.Recall));
				progress.Add(ProgressWithWriting(skillId, Now.AddDays(-3), "work.limit" + index, "last." + index));
			}
			var fixtures = CatalogWith(variants.ToArray());
			var profile = ProfileWith(progress.ToArray());

			foreach (int budget in new[] { 5, 10, 15 })
			{
				var todayRequest = Request(budget, 24);
				var todayPlan = SkillSessionPlanner.Build(todayRequest, fixtures.Index, fixtures.Lessons, profile, Now);
				var repeatedToday = SkillSessionPlanner.Build(todayRequest, fixtures.Index, fixtures.Lessons, profile, Now);
				Assert.That(todayPlan.steps, Has.Length.EqualTo(budget));
				Assert.That(todayPlan.steps.Select(step => step.skillId).Distinct().Count(), Is.EqualTo(budget));
				Assert.That(todayPlan.steps.Select(step => step.variantId), Is.EqualTo(repeatedToday.steps.Select(step => step.variantId)));

				var reviewRequest = Request(budget, 24, SessionPlanner.ReviewOnlySource);
				var reviewPlan = SkillSessionPlanner.Build(reviewRequest, fixtures.Index, fixtures.Lessons, profile, Now);
				Assert.That(reviewPlan.steps, Has.Length.EqualTo(budget == 5 ? 5 : 8));
				Assert.That(reviewPlan.steps.All(step => step.isDueReview), Is.True);
			}
		}

		private static SkillSessionPlanRequestFixture CatalogWith(params ExerciseVariant[] variants)
		{
			var skillIds = variants.Where(variant => !variant.isLegacy)
				.Select(variant => variant.primarySkillId)
				.Distinct(StringComparer.Ordinal)
				.ToArray();
			var catalog = new SkillCatalog
			{
				skills = skillIds.Select(skillId => new SkillItem
				{
					id = skillId,
					kind = SkillKind.Sense,
					level = "A2",
					theme = "work",
					title = skillId,
					meaning = skillId
				}).ToArray()
			};
			var lessons = new[]
			{
				new LessonDefinition
				{
					id = "lesson.main",
					title = "Practice",
					goal = "Use a practical phrase",
					level = "A2",
					theme = "work",
					skillIds = skillIds,
					variants = variants
				}
			};
			return new SkillSessionPlanRequestFixture(lessons, SkillCatalogIndex.Build(catalog, lessons));
		}

		private static ExerciseVariant Variant(string id, string skillId, string contextId, string format, string stage) => new()
		{
			id = id,
			primarySkillId = skillId,
			contextId = contextId,
			lessonId = "lesson.main",
			mode = format,
			difficulty = 2,
			stage = stage,
			estimatedSeconds = 20,
 		transcript = format == ExerciseMode.Reading ? "A short source text." : null,
			answers = new[] { "an answer" },
			prompt = "Choose an answer",
			context = "At work",
			hint = "Think about the situation",
			explanation = "This answer fits the situation",
			status = UnitStatus.Reviewed
		};

		private static SkillProgress ProgressWithWriting(string skillId, DateTime attemptedUtc, string contextId, string variantId) =>
			ReviewPolicy.Apply(null, Attempt("success." + skillId, skillId, variantId, AttemptOutcome.Correct,
				EvidenceChannel.Writing, ExerciseMode.TypedRecall, contextId, attemptedUtc));

		private static AttemptEvidence Attempt(
			string attemptId,
			string skillId,
			string variantId,
			string result,
			string channel,
			string mode,
			string contextId,
			DateTime utc
		) => new()
		{
			attemptId = attemptId,
			sessionId = "session.previous",
			variantId = variantId,
			skillId = skillId,
			contextId = contextId,
			mode = mode,
			channel = channel,
			result = result,
			utc = utc.ToString("O", CultureInfo.InvariantCulture),
			durationSeconds = 12
		};

		private static SkillProfile ProfileWith(params SkillProgress[] progress) => new()
		{
			skills = progress.ToList()
		};

		private static SessionRequest Request(
			int budget,
			int seed,
			string source = SessionPlanner.TodaySource,
			int maxRepairs = 2
		) => new()
		{
			source = source,
			budget = budget,
			seed = seed,
			maxRepairs = maxRepairs
		};

		private sealed class SkillSessionPlanRequestFixture
		{
			public SkillSessionPlanRequestFixture(LessonDefinition[] lessons, SkillCatalogIndex index)
			{
				Lessons = lessons;
				Index = index;
			}

			public LessonDefinition[] Lessons { get; }
			public SkillCatalogIndex Index { get; }
		}
	}
}