using System;
using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class LongRunPlanTests
	{
		private static readonly DateTime Start = new(2027, 1, 4, 9, 0, 0, DateTimeKind.Utc);

		[Test]
		public void SetPersonalVocabularyEntriesRejectsNull()
		{
			var curriculum = EmptyCurriculum();
			var exception = Assert.Throws<ArgumentNullException>(() => curriculum.SetPersonalVocabularyEntries(null));
			Assert.That(exception.ParamName, Is.EqualTo("entries"));
		}

		[Test]
		public void SetPersonalVocabularyEntriesRejectsUnitIdConflicts()
		{
			var entry = CreatePersonalEntry("unit-conflict", "issue", "a problem");
			var curriculum = new Curriculum
			{
				units = new[]
				{
					new Unit
					{
						id = PersonalVocabularyCurriculumBuilder.UnitId(entry.id),
						exercises = Array.Empty<Exercise>()
					}
				}
			};

			var exception = Assert.Throws<ArgumentException>(() => curriculum.SetPersonalVocabularyEntries(new[] { entry }));
			Assert.That(exception.Message, Does.Contain("Personal vocabulary unit ID conflicts with the curriculum."));
		}

		[Test]
		public void SetPersonalVocabularyEntriesRejectsExerciseIdConflicts()
		{
			var entry = CreatePersonalEntry("exercise-conflict", "issue", "a problem");
			var curriculum = new Curriculum
			{
				units = new[]
				{
					new Unit
					{
						id = "existing-unit",
						exercises = new[]
						{
							new Exercise { id = PersonalVocabularyCurriculumBuilder.ExerciseId(entry.id, true) }
						}
					}
				}
			};

			var exception = Assert.Throws<ArgumentException>(() => curriculum.SetPersonalVocabularyEntries(new[] { entry }));
			Assert.That(exception.Message, Does.Contain("Personal vocabulary exercise ID conflicts with the curriculum."));
		}

		[Test]
		public void PersonalEntryVersionDependsOnlyOnThatEntry()
		{
			var entries = new[]
			{
				CreatePersonalEntry("first-entry", "issue", "a problem"),
				CreatePersonalEntry("second-entry", "schedule", "a plan of times")
			};
			var curriculum = EmptyCurriculum();
			curriculum.SetPersonalVocabularyEntries(entries);

			string version = curriculum.PersonalEntryVersion(entries[0].id);

			Assert.That(version, Is.EqualTo(PersonalVocabularyCurriculumBuilder.ContentVersion(new[] { entries[0] })));
		}

		[Test]
		public void PersonalEntryVersionIsEmptyForAnUnknownOrMissingEntry()
		{
			var curriculum = EmptyCurriculum();
			curriculum.SetPersonalVocabularyEntries(new[] { CreatePersonalEntry("entry", "issue", "a problem") });

			Assert.That(curriculum.PersonalEntryVersion("unknown-entry"), Is.Empty);
			Assert.That(curriculum.PersonalEntryVersion(null), Is.Empty);
		}

		[Test]
		public void PersonalEntryIdForExerciseFindsPersonalEntryAndReturnsEmptyForUnknownExercise()
		{
			var entry = CreatePersonalEntry("entry", "issue", "a problem");
			var curriculum = EmptyCurriculum();
			curriculum.SetPersonalVocabularyEntries(new[] { entry });
			var unit = curriculum.PersonalUnitForEntry(entry.id);

			Assert.That(curriculum.PersonalEntryIdForExercise(unit.exercises[0].id), Is.EqualTo(entry.id));
			Assert.That(curriculum.PersonalEntryIdForExercise("unknown-exercise"), Is.Empty);
		}

		[TestCase(5, 0d, 45)]
		[TestCase(10, 0d, 90)]
		[TestCase(15, 0.2d, 90)]
		public void DailySessionsAdvanceTheRouteAtTheCoursePace(int minutes, double errorRate, int days)
		{
			var content = Content.Load();
			var repository = new ImmediateRepository();
			var skillRepository = new ImmediateSkillRepository();
			var random = new System.Random(7);
			var order = CourseRoute.Ordered(content.Curriculum);
			string route = order[0].id;
			var now = Start;
			int maximumDue = 0;
			int shortPlans = 0;
			int confirmed = 0;
			int cards = 0;
			int longRuns = 0;
			int longNewRuns = 0;
			int newEndings = 0;
			for (int day = 0; day < days; day++)
			{
				var session = new LessonSession(content.Curriculum, repository, repository.Profile, null, false,
					skillRepository, skillRepository.Profile, content.Catalog);
				if (!string.IsNullOrEmpty(repository.Profile.lastUnit))
					route = repository.Profile.lastUnit;
				var plan = SkillTodayPlanBuilder.Build(
					new SessionRequest
					{
						source = SessionPlanner.TodaySource,
						budget = minutes,
						seed = repository.Profile.attempts,
						resumeUnitId = route,
						maxRepairs = 2
					},
					content.Curriculum, repository.Profile, skillRepository.Profile, content.Catalog, content.Lessons, now);
				maximumDue = Math.Max(maximumDue, session.PendingCount(now));
				if (plan.steps.Length < minutes)
					shortPlans++;
				int routeLevel = Level(content.Curriculum, plan.resumeUnitId);
				var known = new HashSet<string>(repository.Profile.items.Select(item => item.id));
				foreach (var step in plan.steps.Where(step => !step.isSkillStep && !known.Contains(step.exerciseId)))
					Assert.That(Level(content.Curriculum, step.unitId), Is.LessThanOrEqualTo(routeLevel + 1), step.exerciseId);

				var formats = plan.steps
					.Select(step => CardFormatPolicy.Resolve(step, content.Curriculum, repository.Profile, skillRepository.Profile))
					.ToArray();
				var isNew = plan.steps.Select(step => step.isSkillStep
					? !step.isDueReview && !step.isRepair
					: !known.Contains(step.exerciseId)).ToArray();
				for (int index = 2; index < formats.Length; index++)
				{
					if (formats[index] != formats[index - 1] || formats[index] != formats[index - 2])
						continue;
					longRuns++;
					if (isNew[index] && isNew[index - 1] && isNew[index - 2])
						longNewRuns++;
				}
				if (isNew[^1])
					newEndings++;
				cards += formats.Length;
				var formatById = plan.steps.Zip(formats, (step, format) => (step.exerciseId, format))
					.ToDictionary(pair => pair.exerciseId, pair => pair.format);

				session.StartPlan(plan, now);
				var shown = new HashSet<string>();
				for (int guard = 0; !session.PlanCompleted && guard < 60; guard++)
				{
					if (shown.Add(session.Current.id))
						Assert.That(ShownFormat(session), Is.EqualTo(formatById[session.Current.id]), session.Current.id);
					bool wrong = random.NextDouble() < errorRate;
					if (session.UsesPairs)
						session.SubmitPairs(!wrong, now);
					else if (session.UsesMistake)
						session.SubmitMistake(session.Mistake.Index, wrong ? "zzz" : session.Mistake.Fix, now);
					else if (session.UsesOrder)
						session.SubmitOrder(OrderFor(session, wrong), now);
					else if (session.UsesGaps)
						session.SubmitGaps(wrong ? session.Gaps.Words.Reverse().ToArray() : session.Gaps.Words, now);
					else
						session.Submit(wrong ? "zzz qqq" : session.Current.answers[0], now);
					if (session.CanDoConfirmed)
						confirmed++;
					_ = session.PersistAsync();
					Assert.That(session.HasPendingSave, Is.False);
					if (session.LessonFinished)
						session.CompleteLesson();
					session.Next(now);
				}

				now = now.AddDays(1);
			}

			var final = new LessonSession(content.Curriculum, repository, repository.Profile, null, false,
				skillRepository, skillRepository.Profile, content.Catalog);
			int routeIndex = Array.FindIndex(order, unit => unit.id == repository.Profile.lastUnit);
			Debug.Log($"minutes={minutes} errors={errorRate} days={days} route={repository.Profile.lastUnit} index={routeIndex} " +
				$"known={repository.Profile.items.Count} due={final.PendingCount(now)} maxDue={maximumDue} " +
				$"shortPlans={shortPlans} canDo={confirmed} " +
				$"cards={cards} longRuns={longRuns} longNewRuns={longNewRuns} newEndings={newEndings}");
			Assert.That(routeIndex, Is.GreaterThan(0));
			Assert.That(shortPlans, Is.Zero);
			Assert.That(newEndings, Is.EqualTo(1));
			Assert.That(longRuns * 20, Is.LessThan(cards));
			Assert.That(confirmed, Is.GreaterThan(0));
			Assert.That(repository.Profile.items.Count, Is.GreaterThanOrEqualTo(days * (minutes * 2 / 5) * 9 / 10));
		}

		private static int[] OrderFor(LessonSession session, bool wrong)
		{
			var order = Enumerable.Range(0, session.Order.Lines.Length);
			return (wrong ? order.Reverse() : order).ToArray();
		}

		private static CardFormat ShownFormat(LessonSession session)
		{
			if (session.UsesOrder)
				return CardFormat.Order;
			if (session.UsesGaps)
				return CardFormat.Gaps;
			if (session.Current.HasTranscript || session.Current.IsDialogue)
				return CardFormat.Text;
			if (session.UsesChoices)
				return CardFormat.Choice;
			if (session.UsesPairs)
				return CardFormat.Pairs;
			if (session.UsesMistake)
				return CardFormat.Mistake;
			return session.UsesTiles ? CardFormat.Blocks : CardFormat.Typing;
		}

		private static Curriculum EmptyCurriculum() => new() { units = Array.Empty<Unit>() };

		private static PersonalEntry CreatePersonalEntry(string id, string term, string meaning) => new()
		{
			id = id,
			term = term,
			meaning = meaning,
			createdUtc = "2026-11-18T12:00:00.0000000Z"
		};

		private static int Level(Curriculum curriculum, string unitId) =>
			Array.IndexOf(Curriculum.Levels, curriculum.UnitById(unitId).level);

		private sealed class Content
		{
			public Curriculum Curriculum;
			public SkillCatalogIndex Catalog;
			public LessonDefinition[] Lessons;

			public static Content Load()
			{
				var curriculum = Read<Curriculum>("Curriculum");
				curriculum.vocabularyReference = Read<VocabularyReference>("VocabularyReference");
				var missions = Read<MissionContentCatalog>("MissionContent");
				var lessons = LegacyCurriculumAdapter.Adapt(curriculum);
				var catalog = SkillCatalogIndex.Build(
					Read<SkillCatalog>("SkillCatalog"),
					lessons.Concat(missions.EligibleTransferLessons).ToArray(),
					Read<LegacyProfileMappingManifest>("LegacyProfileMappingManifest").exerciseSkills);
				return new Content { Curriculum = curriculum, Catalog = catalog, Lessons = lessons };
			}

			private static T Read<T>(string name) => JsonUtility.FromJson<T>(Resources.Load<TextAsset>(name).text);
		}

		private static Awaitable Completed()
		{
			var source = new AwaitableCompletionSource();
			source.SetResult();
			return source.Awaitable;
		}

		private static Awaitable<T> Completed<T>(T value)
		{
			var source = new AwaitableCompletionSource<T>();
			source.SetResult(value);
			return source.Awaitable;
		}

		private sealed class ImmediateRepository : IProfileRepository
		{
			public Profile Profile = new();

			public Awaitable<Profile> LoadAsync() => Completed(Profile);

			public Awaitable<ProfileSaveState> LoadStateAsync() => Completed(new ProfileSaveState { profile = Profile });

			public Awaitable SaveAsync(Profile snapshot) => SaveAsync(snapshot, null);

			public Awaitable SaveAsync(Profile snapshot, SessionCheckpoint checkpoint)
			{
				Profile = snapshot;
				return Completed();
			}

			public Awaitable DiscardUnavailableCheckpointAsync(Profile snapshot) => SaveAsync(snapshot);
		}

		private sealed class ImmediateSkillRepository : ISkillProfileRepository
		{
			public SkillProfile Profile = new();

			public Awaitable<SkillProfile> LoadAsync() => Completed(Profile);

			public Awaitable SaveAsync(SkillProfile snapshot)
			{
				Profile = snapshot;
				return Completed();
			}
		}
	}
}
