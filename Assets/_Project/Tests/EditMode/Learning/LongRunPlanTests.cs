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

				session.StartPlan(plan, now);
				for (int guard = 0; !session.PlanCompleted && guard < 60; guard++)
				{
					bool wrong = random.NextDouble() < errorRate;
					if (session.UsesPairs)
						session.SubmitPairs(!wrong, now);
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
				$"shortPlans={shortPlans} canDo={confirmed}");
			Assert.That(routeIndex, Is.GreaterThan(0));
			Assert.That(shortPlans, Is.Zero);
			Assert.That(confirmed, Is.GreaterThan(0));
			Assert.That(repository.Profile.items.Count, Is.GreaterThanOrEqualTo(days * (minutes * 2 / 5) * 9 / 10));
		}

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
