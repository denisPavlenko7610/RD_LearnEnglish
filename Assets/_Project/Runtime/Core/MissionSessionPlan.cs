using System;
using System.Linq;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class MissionSessionPlan
	{
		public const string CurrentContentVersion = MissionDefinition.CurrentContentVersion;

		public string contentVersion;
		public string missionId;
		public string missionContextId;
		public int estimatedSeconds;
		public MissionTransferPlan transfer;
		public int EstimatedSeconds => estimatedSeconds + (transfer?.estimatedSeconds ?? 0);
		public bool IsEmpty => string.IsNullOrEmpty(contentVersion) && string.IsNullOrEmpty(missionId) &&
			string.IsNullOrEmpty(missionContextId) && estimatedSeconds == 0 && (transfer == null || transfer.IsEmpty);

		public void Validate()
		{
			if (contentVersion != CurrentContentVersion ||
				string.IsNullOrWhiteSpace(missionId) ||
				!ExerciseVariant.IsStableContextId(missionContextId) ||
				estimatedSeconds <= 0 ||
				transfer == null ||
				string.IsNullOrWhiteSpace(transfer.skillId) ||
				string.IsNullOrWhiteSpace(transfer.variantId) ||
				!ExerciseVariant.IsStableContextId(transfer.contextId) ||
				transfer.contextId == missionContextId ||
				transfer.estimatedSeconds <= 0)
				throw new ArgumentException("Invalid mission session plan.");
		}

		public MissionSessionPlan Copy() => new()
		{
			contentVersion = contentVersion,
			missionId = missionId,
			missionContextId = missionContextId,
			estimatedSeconds = estimatedSeconds,
			transfer = transfer?.Copy()
		};
	}

	[Serializable]
	public sealed class MissionTransferPlan
	{
		public string skillId;
		public string variantId;
		public string contextId;
		public int estimatedSeconds;
		public bool IsEmpty => string.IsNullOrEmpty(skillId) && string.IsNullOrEmpty(variantId) &&
			string.IsNullOrEmpty(contextId) && estimatedSeconds == 0;

		public MissionTransferPlan Copy() => (MissionTransferPlan)MemberwiseClone();
	}

	public static class MissionSessionPlanBuilder
	{
		private const int SecondsPerUnestimatedStep = 60;

		public static SessionPlan Attach(
			SessionPlan plan,
			MissionDefinition mission,
			SkillCatalog catalog,
			SkillCatalogIndex skillCatalog,
			string transferVariantId
		)
		{
			if (!TryAttach(plan, mission, catalog, skillCatalog, transferVariantId, out var attached))
				throw new ArgumentException("Mission and its separate transfer do not fit the selected session budget.", nameof(mission));

			return attached;
		}

		public static bool TryAttach(
			SessionPlan plan,
			MissionDefinition mission,
			SkillCatalog catalog,
			SkillCatalogIndex skillCatalog,
			string transferVariantId,
			out SessionPlan attached
		)
		{
			attached = null;
			if (plan == null)
				throw new ArgumentNullException(nameof(plan));
			if (mission == null)
				throw new ArgumentNullException(nameof(mission));
			if (catalog == null)
				throw new ArgumentNullException(nameof(catalog));
			if (skillCatalog == null)
				throw new ArgumentNullException(nameof(skillCatalog));

			mission.Validate(catalog);
			if (string.IsNullOrWhiteSpace(plan.id) ||
				(plan.source != SessionPlanner.TodaySource && plan.source != SessionPlanner.ReviewOnlySource) ||
				(plan.budget != 5 && plan.budget != 10 && plan.budget != 15) ||
				plan.steps == null ||
				plan.mission != null ||
				(plan.contentVersion != SessionPlanner.ContentVersion && plan.contentVersion != SessionPlanner.SkillContentVersion) ||
				plan.steps.Any(step => step == null || step.estimatedSeconds < 0))
				throw new ArgumentException("Mission requires a valid Today or ReviewOnly plan without another mission.", nameof(plan));

			var transferVariant = skillCatalog.FindVariant(transferVariantId);
			if (transferVariant == null || transferVariant.isLegacy ||
				(transferVariant.mode != ExerciseMode.TypedRecall && transferVariant.mode != ExerciseMode.Listening) ||
				!mission.primarySkillIds.Contains(transferVariant.primarySkillId, StringComparer.Ordinal) ||
				transferVariant.contextId == mission.contextId)
				throw new ArgumentException("Mission transfer must use an authored independent variant for a primary skill in a new context.", nameof(transferVariantId));

			transferVariant.Validate();
			attached = plan.Copy();
			attached.mission = new MissionSessionPlan
			{
				contentVersion = MissionSessionPlan.CurrentContentVersion,
				missionId = mission.id,
				missionContextId = mission.contextId,
				estimatedSeconds = mission.estimatedSeconds,
				transfer = new MissionTransferPlan
				{
					skillId = transferVariant.primarySkillId,
					variantId = transferVariant.id,
					contextId = transferVariant.contextId,
					estimatedSeconds = transferVariant.estimatedSeconds
				}
			};

			while (attached.EstimatedSeconds > attached.budget * SecondsPerUnestimatedStep && attached.steps.Length > 0)
				attached.steps = attached.steps.Take(attached.steps.Length - 1).ToArray();

			if (attached.EstimatedSeconds > attached.budget * SecondsPerUnestimatedStep)
			{
				attached = plan.Copy();
				return false;
			}

			if (attached.steps.Length > 0 && !attached.steps.Any(step => step.isSkillStep))
				attached.contentVersion = SessionPlanner.ContentVersion;

			return true;
		}
	}
}
