using System;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class MissionSessionFactoryTests : MissionTestBase
	{
		[TestCase("curriculum")]
		[TestCase("content")]
		[TestCase("catalog")]
		[TestCase("skillCatalog")]
		[TestCase("repository")]
		[TestCase("skillRepository")]
		public void ConstructorRejectsNullRequiredArguments(string argumentName)
		{
			var content = CreateContent();
			var curriculum = TestCurriculum.Create();
			var missionContent = CreateMissionContentCatalog(content);
			var catalog = content.Catalog;
			var skillCatalog = content.Index;
			IProfileRepository repository = new MemoryRepository();
			ISkillProfileRepository skillRepository = new MemorySkillRepository();
			switch (argumentName)
			{
				case "curriculum":
					curriculum = null;
					break;
				case "content":
					missionContent = null;
					break;
				case "catalog":
					catalog = null;
					break;
				case "skillCatalog":
					skillCatalog = null;
					break;
				case "repository":
					repository = null;
					break;
				case "skillRepository":
					skillRepository = null;
					break;
			}

			var exception = Assert.Throws<ArgumentNullException>(() => new MissionSessionFactory(
				curriculum,
				missionContent,
				catalog,
				skillCatalog,
				repository,
				skillRepository
			));

			Assert.That(exception.ParamName, Is.EqualTo(argumentName));
		}

		[Test]
		public void AttachIfFitsRejectsNullPlan()
		{
			var exception = Assert.Throws<ArgumentNullException>(() => CreateFactory().AttachIfFits(null));

			Assert.That(exception.ParamName, Is.EqualTo("plan"));
		}

		[Test]
		public void FindDefinitionReturnsAuthoredMissionAndNullForUnknownId()
		{
			var content = CreateContent();
			var factory = CreateFactory(content);

			Assert.That(factory.FindDefinition(content.Mission.id), Is.SameAs(content.Mission));
			Assert.That(factory.FindDefinition("mission.unknown"), Is.Null);
		}

		[Test]
		public void FindMissionLevelReturnsAuthoredLevelAndNullForUnknownId()
		{
			var content = CreateContent();
			var factory = CreateFactory(content);

			Assert.That(factory.FindMissionLevel(content.Mission.id), Is.EqualTo("A2"));
			Assert.That(factory.FindMissionLevel("mission.unknown"), Is.Null);
		}

		[Test]
		public void AttachIfFitsAddsAuthoredMissionWithoutChangingSourcePlan()
		{
			var content = CreateContent();
			var plan = CreatePlan(10);

			var attached = CreateFactory(content).AttachIfFits(plan);

			Assert.That(attached, Is.Not.SameAs(plan));
			Assert.That(attached.mission.missionId, Is.EqualTo(content.Mission.id));
			Assert.That(plan.mission, Is.Null);
			Assert.That(attached.EstimatedSeconds, Is.LessThanOrEqualTo(attached.budget * 60));
		}

		[Test]
		public void AttachIfFitsLeavesNonTodayPlanUnchanged()
		{
			var plan = CreatePlan(10);
			plan.source = SessionPlanner.ManualPracticeSource;

			var attached = CreateFactory().AttachIfFits(plan);

			Assert.That(attached, Is.SameAs(plan));
			Assert.That(attached.mission, Is.Null);
		}

		[TestCase(false)]
		[TestCase(true)]
		public void CreateRejectsPlanWithoutMission(bool useNullPlan)
		{
			SessionPlan plan = useNullPlan ? null : new SessionPlan();
			var exception = Assert.Throws<ArgumentException>(() => CreateFactory().Create(plan, new Profile(), null));

			Assert.That(exception.ParamName, Is.EqualTo("plan"));
			Assert.That(exception.Message, Does.StartWith("A mission session requires a planned mission."));
		}

		[Test]
		public void CreateRejectsMissionMissingFromAuthoredContent()
		{
			var content = CreateContent();
			var plan = CreateMissionPlan(content, 10);
			plan.mission.missionId = "mission.unknown";

			var exception = Assert.Throws<ArgumentException>(() =>
				CreateFactory(content).Create(plan, new Profile(), null));

			Assert.That(exception.ParamName, Is.EqualTo("plan"));
			Assert.That(exception.Message, Does.StartWith(
				"Session plan references unavailable authored mission mission.unknown."));
		}

		[Test]
		public void CreateBuildsSessionForAuthoredMission()
		{
			var content = CreateContent();
			var plan = CreateMissionPlan(content, 10);

			var session = CreateFactory(content).Create(plan, new Profile(), null);

			Assert.That(session.State, Is.EqualTo(MissionSessionState.Running));
			Assert.That(session.CurrentNodeId, Is.EqualTo(content.Mission.startNodeId));
		}

		[Test]
		public void ValidateCheckpointRejectsNullCheckpoint()
		{
			var exception = Assert.Throws<ArgumentNullException>(() => CreateFactory().ValidateCheckpoint(null));

			Assert.That(exception.ParamName, Is.EqualTo("checkpoint"));
		}

		[Test]
		public void ValidateCheckpointRejectsMissionRunWithoutPlannedMission()
		{
			var checkpoint = new SessionCheckpoint
			{
				plan = CreatePlan(5),
				missionCheckpoint = new MissionRunCheckpoint()
			};

			var exception = Assert.Throws<ArgumentException>(() => CreateFactory().ValidateCheckpoint(checkpoint));

			Assert.That(exception.ParamName, Is.EqualTo("checkpoint"));
			Assert.That(exception.Message, Does.StartWith("Mission checkpoint has no planned mission."));
		}

		[Test]
		public void ValidateCheckpointRejectsMissionMissingFromAuthoredContent()
		{
			var content = CreateContent();
			var plan = CreateMissionPlan(content, 10);
			plan.mission.missionId = "mission.unknown";
			var checkpoint = CreateMissionCheckpoint(plan);

			var exception = Assert.Throws<ArgumentException>(() =>
				CreateFactory(content).ValidateCheckpoint(checkpoint));

			Assert.That(exception.ParamName, Is.EqualTo("checkpoint"));
			Assert.That(exception.Message, Does.StartWith(
				"Mission checkpoint references unavailable content mission.unknown."));
		}

		[Test]
		public void ValidateCheckpointAcceptsValidAuthoredMissionPlan()
		{
			var content = CreateContent();
			var checkpoint = CreateMissionCheckpoint(CreateMissionPlan(content, 10));

			Assert.DoesNotThrow(() => CreateFactory(content).ValidateCheckpoint(checkpoint));
		}

		[Test]
		public void ValidateCheckpointAcceptsValidAuthoredMissionRunCheckpoint()
		{
			var content = CreateContent();
			var plan = CreateMissionPlan(content, 10);
			var runner = new MissionRunner(content.Mission, content.Catalog);
			runner.Exit();
			var checkpoint = CreateMissionCheckpoint(plan);
			checkpoint.missionCheckpoint = runner.CreateCheckpoint(plan.id);

			Assert.DoesNotThrow(() => CreateFactory(content).ValidateCheckpoint(checkpoint));
		}

		private static SessionCheckpoint CreateMissionCheckpoint(SessionPlan plan)
		{
			return new SessionCheckpoint
			{
				plan = plan.Copy(),
				cursor = 0,
				outcomes = Array.Empty<SessionStepOutcome>(),
				contentVersion = plan.contentVersion,
				attemptId = "mission-attempt-01"
			};
		}

		private static MissionSessionFactory CreateFactory()
		{
			return CreateFactory(CreateContent());
		}

		private static MissionSessionFactory CreateFactory(MissionContent content)
		{
			return new MissionSessionFactory(
				TestCurriculum.Create(),
				CreateMissionContentCatalog(content),
				content.Catalog,
				content.Index,
				new MemoryRepository(),
				new MemorySkillRepository()
			);
		}

		private static MissionContentCatalog CreateMissionContentCatalog(MissionContent content)
		{
			return new MissionContentCatalog
			{
				entries = new[]
				{
					new MissionContentEntry
					{
						mission = content.Mission,
						transferVariantId = content.TransferVariant.id,
						status = UnitStatus.Reviewed
					}
				},
				transferLessons = new[]
				{
					new LessonDefinition
					{
						id = "lesson.reschedule",
						title = "Reschedule an appointment",
						goal = "I can ask to move an appointment.",
						skillIds = new[] { "chunk:reschedule" },
						level = "A2",
						theme = "work",
						variants = new[] { content.TransferVariant }
					}
				}
			};
		}
	}
}