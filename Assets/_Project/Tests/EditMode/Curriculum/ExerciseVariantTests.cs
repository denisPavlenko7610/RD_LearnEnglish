using System;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class ExerciseVariantTests
	{
		[Test]
		public void LegacyAdapterGroupsLessonsAndPreservesDisplayDataWithoutInventingMappings()
		{
			Curriculum curriculum = CreateLegacyCurriculum();
			LessonDefinition[] lessons = LegacyCurriculumAdapter.Adapt(curriculum);

			Assert.That(lessons.Length, Is.EqualTo(2));
			Assert.That(lessons[0].id, Is.EqualTo("legacy.unit.lesson.00"));
			Assert.That(lessons[0].goal, Is.EqualTo("Learn a greeting."));
			Assert.That(lessons[1].id, Is.EqualTo("legacy.unit.lesson.01"));
			Assert.That(lessons[1].goal, Is.EqualTo("I can greet a colleague."));
			Assert.That(lessons[1].variants.Length, Is.EqualTo(2));
			Assert.That(lessons[1].variants[0].mode, Is.EqualTo(ExerciseMode.Recognition));
			Assert.That(lessons[1].variants[0].legacySenseId, Is.EqualTo("legacy.sense.greeting"));
			Assert.That(lessons[1].variants[0].alternateContext, Is.EqualTo("A neighbour says hello."));
			Assert.That(lessons[1].variants[0].alternateHint, Is.EqualTo("Start with hello."));
			Assert.That(lessons[1].variants[0].alternateExplanation, Is.EqualTo("This is a greeting."));
			Assert.That(lessons[1].variants[0].primarySkillId, Is.Null);
			Assert.That(lessons[1].variants[0].contextId, Is.Null);
			Assert.That(lessons[1].variants[0].transcript, Is.Null);
			Assert.That(lessons[1].variants[1].mode, Is.EqualTo(ExerciseMode.Assembly));
			Assert.That(lessons[1].variants[1].legacyTransferIntent, Is.True);
			Assert.That(lessons[1].variants[1].IsNewContext(Array.Empty<string>()), Is.False);
			Assert.That(lessons[1].variants[0].answers, Is.Not.SameAs(curriculum.units[0].exercises[1].answers));
			Assert.DoesNotThrow(() => lessons[1].Validate());
		}

		[Test]
		public void LegacyMatchingPairsRemainUnmappedAndAuthoredPairSkillsRoundTrip()
		{
			Exercise matching = CreateLegacyExercise("legacy.matching", 1, LessonStage.Recognise, "Match work terms.");
			matching.pairs = new[]
			{
				new MatchPair { left = "morning", right = "утро", skillId = "sense:invented" },
				new MatchPair { left = "meeting", right = "встреча", skillId = "sense:invented" },
				new MatchPair { left = "schedule", right = "расписание", skillId = "sense:invented" }
			};
			matching.answers = new[] { "morning" };
			Curriculum legacyCurriculum = CreateLegacyCurriculum();
			legacyCurriculum.units[0].exercises = legacyCurriculum.units[0].exercises.Append(matching).ToArray();

			LessonDefinition legacyLesson = LegacyCurriculumAdapter.Adapt(legacyCurriculum)[1];
			Assert.That(legacyLesson.variants[2].mode, Is.EqualTo(ExerciseMode.Matching));
			Assert.That(Array.TrueForAll(legacyLesson.variants[2].pairs, pair => pair.skillId == null), Is.True);

			LessonDefinition authoredLesson = CreateAuthoredLesson();
			authoredLesson.skillIds = new[]
			{
				"chunk:share_status",
				"intent:ask_clarification",
				"sense:work.meeting"
			};
			authoredLesson.variants[0].mode = ExerciseMode.Matching;
			authoredLesson.variants[0].pairs = new[]
			{
				new MatchPair { left = "status", right = "статус", skillId = "chunk:share_status" },
				new MatchPair { left = "clarify", right = "уточнить", skillId = "intent:ask_clarification" },
				new MatchPair { left = "meeting", right = "встреча", skillId = "sense:work.meeting" }
			};
			LessonDefinition restored = JsonUtility.FromJson<LessonDefinition>(JsonUtility.ToJson(authoredLesson));

			restored.Validate();
			Assert.That(restored.variants[0].pairs[1].skillId, Is.EqualTo("intent:ask_clarification"));
		}

		[Test]
		public void AuthoredLessonAndVariantsRoundTripThroughJson()
		{
			var lesson = CreateAuthoredLesson();
			var restored = JsonUtility.FromJson<LessonDefinition>(JsonUtility.ToJson(lesson));

			restored.Validate();
			Assert.That(restored.variants[0].primarySkillId, Is.EqualTo("chunk:share_status"));
			Assert.That(restored.variants[0].contextId, Is.EqualTo("work.daily_status"));
			Assert.That(restored.variants[0].answers, Is.EqualTo(new[] { "I've fixed the crash." }));
		}

		[Test]
		public void SelfCheckIntentAlternativesRoundTripAndRequireUniqueAuthoredExamples()
		{
			var lesson = CreateAuthoredLesson();
			ExerciseVariant variant = lesson.variants[0];
			variant.mode = ExerciseMode.SelfCheck;
			variant.intentAlternatives = new[]
			{
				"The crash is fixed.",
				"I've resolved the crash."
			};
			var restored = JsonUtility.FromJson<LessonDefinition>(JsonUtility.ToJson(lesson));

			restored.Validate();
			Assert.That(restored.variants[0].intentAlternatives, Is.EqualTo(variant.intentAlternatives));

			variant.mode = ExerciseMode.TypedRecall;
			Assert.Throws<ArgumentException>(() => lesson.Validate());

			variant.mode = ExerciseMode.SelfCheck;
			variant.intentAlternatives = new[] { "I've fixed the crash!" };
			Assert.Throws<ArgumentException>(() => lesson.Validate());
		}

		[Test]
		public void TransferContextMustBeAuthoredAndPreviouslyUnseen()
		{
			var variant = CreateAuthoredLesson().variants[0];

			Assert.That(variant.IsNewContext(null), Is.False);
			Assert.That(variant.IsNewContext(Array.Empty<string>()), Is.False);
			Assert.That(variant.IsNewContext(new[] { "work.daily_status" }), Is.False);
			Assert.That(variant.IsNewContext(new[] { "work.qa_update" }), Is.True);

			variant.contextId = string.Empty;
			Assert.That(variant.IsNewContext(new[] { "work.qa_update" }), Is.False);
		}

		[Test]
		public void AuthoredReadingVariantRequiresTranscriptAndStableSkillContext()
		{
			var variant = CreateAuthoredLesson().variants[0];
			variant.mode = ExerciseMode.Reading;

			Assert.Throws<ArgumentException>(() => variant.Validate());

			variant.transcript = "The team has completed the first test.";
			variant.contextId = string.Empty;
			Assert.Throws<ArgumentException>(() => variant.Validate());
		}

		[TestCase("work.daily_status-2")]
		[TestCase("a")]
		public void IsStableContextIdAcceptsLowercaseIdentifiersWithAllowedSeparators(string value)
		{
			Assert.That(ExerciseVariant.IsStableContextId(value), Is.True);
		}

		[TestCase(null)]
		[TestCase("")]
		[TestCase(".work")]
		[TestCase("work-")]
		[TestCase("Work.daily")]
		[TestCase("work/daily")]
		public void IsStableContextIdRejectsEmptyOrInvalidIdentifiers(string value)
		{
			Assert.That(ExerciseVariant.IsStableContextId(value), Is.False);
		}

		private static Curriculum CreateLegacyCurriculum()
		{
			Exercise introduction = CreateLegacyExercise("legacy.introduction", 0, null, "Read a greeting.");
			Exercise recognition = CreateLegacyExercise("legacy.recognition", 1, LessonStage.Recognise, "A colleague says hello.");
			recognition.options = new[] { "Hello.", "Goodbye." };
			recognition.vocabularyTerm = "hello";
			recognition.vocabularyMeaning = "a greeting";
			recognition.vocabularyKind = "words";
			recognition.senseId = "legacy.sense.greeting";
			recognition.reviewContext = new ReviewContext
			{
				context = "A neighbour says hello.",
				hint = "Start with hello.",
				explanation = "This is a greeting."
			};

			Exercise assembly = CreateLegacyExercise("legacy.assembly", 1, LessonStage.Build, "Reply to a colleague.");
			assembly.answers = new[] { "hello there" };
			assembly.tokens = new[] { "hello", "there" };
			assembly.transfer = true;

			return new Curriculum
			{
				units = new[]
				{
					new Unit
					{
						id = "legacy.unit",
						level = "A1",
						theme = "people",
						title = "Greetings",
						goal = "Learn a greeting.",
						canDo = new[] { "I can greet a colleague." },
						rule = "Use a friendly greeting.",
						modelPhrase = "Hello there.",
						exercises = new[] { introduction, recognition, assembly }
					}
				}
			};
		}

		private static Exercise CreateLegacyExercise(string id, int lesson, string stage, string context)
		{
			return new Exercise
			{
				id = id,
				prompt = "Reply to the greeting.",
				context = context,
				answers = new[] { "hello" },
				options = Array.Empty<string>(),
				hint = "Start with hello.",
				explanation = "Use a greeting.",
				lesson = lesson,
				stage = stage
			};
		}

		private static LessonDefinition CreateAuthoredLesson()
		{
			return new LessonDefinition
			{
				id = "b1.work.status.lesson.01",
				title = "Share a work update",
				goal = "I can report completed work and the next step.",
				introduction = "Use the present perfect for current status.",
				modelPhrase = "I've fixed the crash.",
				skillIds = new[] { "chunk:share_status" },
				level = "B1",
				theme = "work",
				variants = new[]
				{
					new ExerciseVariant
					{
						id = "b1.work.status.recall.v1",
						primarySkillId = "chunk:share_status",
						contextId = "work.daily_status",
						lessonId = "b1.work.status.lesson.01",
						mode = ExerciseMode.TypedRecall,
						difficulty = 2,
						stage = LessonStage.Recall,
						estimatedSeconds = 35,
						answers = new[] { "I've fixed the crash." },
						prompt = "Say what you have fixed.",
						context = "A colleague asks about the current status.",
						hint = "Start with I've fixed...",
						explanation = "The present perfect connects the action with the current status.",
						status = UnitStatus.Reviewed
					}
				}
			};
		}
	}
}