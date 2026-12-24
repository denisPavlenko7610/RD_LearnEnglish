using System;
using System.Linq;
using LearnEnglish.Core;

namespace LearnEnglish
{
	public sealed class MissionSessionFactory
	{
		private readonly Curriculum _curriculum;
		private readonly MissionContentCatalog _content;
		private readonly SkillCatalog _catalog;
		private readonly SkillCatalogIndex _skillCatalog;
		private readonly IProfileRepository _repository;
		private readonly ISkillProfileRepository _skillRepository;

		public MissionSessionFactory(
			Curriculum curriculum,
			MissionContentCatalog content,
			SkillCatalog catalog,
			SkillCatalogIndex skillCatalog,
			IProfileRepository repository,
			ISkillProfileRepository skillRepository
		)
		{
			_curriculum = curriculum ?? throw new ArgumentNullException(nameof(curriculum));
			_content = content ?? throw new ArgumentNullException(nameof(content));
			_catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
			_skillCatalog = skillCatalog ?? throw new ArgumentNullException(nameof(skillCatalog));
			_repository = repository ?? throw new ArgumentNullException(nameof(repository));
			_skillRepository = skillRepository ?? throw new ArgumentNullException(nameof(skillRepository));
			_content.Validate(_catalog);
		}

		public LessonDefinition[] TransferLessons => _content.EligibleTransferLessons;
		public MissionDefinition FindDefinition(string missionId) => _content.FindEntry(missionId)?.mission;

		public string FindMissionLevel(string missionId)
		{
			var entry = _content.FindEntry(missionId);
			var transfer = entry == null ? null : _skillCatalog.FindVariant(entry.transferVariantId);
			return transfer == null ? null : _skillCatalog.FindLesson(transfer.lessonId)?.level;
		}

		public SessionPlan AttachIfFits(SessionPlan plan)
		{
			if (plan == null)
				throw new ArgumentNullException(nameof(plan));
			if (plan.mission != null || (plan.source != SessionPlanner.TodaySource && plan.source != SessionPlanner.ReviewOnlySource))
				return plan;
			if (plan.source == SessionPlanner.ReviewOnlySource &&
				!plan.steps.Any(step => !step.isSkillStep || step.isDueReview || step.isRepair))
				return plan;

			int firstEntry = Math.Abs(plan.seed % _content.entries.Length);
			for (int offset = 0; offset < _content.entries.Length; offset++)
			{
				var entry = _content.entries[(firstEntry + offset) % _content.entries.Length];
				if (!_content.IsEligibleForToday(entry) ||
					!MissionLevelPolicy.Suits(plan, FindMissionLevel(entry.mission.id), _curriculum))
					continue;

				if (MissionSessionPlanBuilder.TryAttach(
					plan,
					entry.mission,
					_catalog,
					_skillCatalog,
					entry.transferVariantId,
					out var attached
				) && (plan.source != SessionPlanner.ReviewOnlySource || attached.steps.Length > 0))
					return attached;
			}

			return plan;
		}

		public MissionSession Create(
			SessionPlan plan,
			Profile profile,
			SkillProfile skillProfile,
			SessionCheckpoint checkpoint = null,
			bool? checkpointInSkillProfile = null
		)
		{
			if (plan?.mission == null)
				throw new ArgumentException("A mission session requires a planned mission.", nameof(plan));

			var entry = _content.FindEntry(plan.mission.missionId);
			if (entry == null)
				throw new ArgumentException("Session plan references unavailable authored mission " +
					plan.mission.missionId + ".", nameof(plan));

			return new MissionSession(
				_curriculum,
				entry.mission,
				_catalog,
				_skillCatalog,
				plan,
				_repository,
				profile,
				checkpoint,
				_skillRepository,
				skillProfile,
				checkpointInSkillProfile
			);
		}

		public void ValidateCheckpoint(SessionCheckpoint checkpoint)
		{
			if (checkpoint == null)
				throw new ArgumentNullException(nameof(checkpoint));
			if (checkpoint.missionCheckpoint != null && checkpoint.plan?.mission == null)
				throw new ArgumentException("Mission checkpoint has no planned mission.", nameof(checkpoint));

			checkpoint.Validate(_curriculum);
			if (checkpoint.missionCheckpoint == null && checkpoint.plan.mission == null)
				return;

			var entry = _content.FindEntry(checkpoint.plan.mission.missionId);
			if (entry == null)
				throw new ArgumentException("Mission checkpoint references unavailable content " +
					checkpoint.plan.mission.missionId + ".", nameof(checkpoint));
			MissionSession.ValidatePlan(checkpoint.plan, entry.mission, _skillCatalog);
			if (checkpoint.missionCheckpoint != null)
				_ = new MissionRunner(entry.mission, _catalog, checkpoint.missionCheckpoint, checkpoint.plan.id);
		}
	}
}
