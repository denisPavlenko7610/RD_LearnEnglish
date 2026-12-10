using System;
using System.Collections.Generic;
using System.Linq;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class MissionContentCatalog
	{
		public MissionContentEntry[] entries = Array.Empty<MissionContentEntry>();
		public LessonDefinition[] transferLessons = Array.Empty<LessonDefinition>();

		public void Validate(SkillCatalog catalog)
		{
			if (catalog == null)
				throw new ArgumentNullException(nameof(catalog));
			catalog.Validate();
			if (entries == null || entries.Length == 0 || transferLessons == null || transferLessons.Length == 0)
				throw new ArgumentException("Mission content requires missions and separate transfer lessons.");

			var missionIds = new HashSet<string>(StringComparer.Ordinal);
			foreach (var entry in entries)
			{
				if (entry?.mission == null || string.IsNullOrWhiteSpace(entry.transferVariantId))
					throw new ArgumentException("Mission content contains a missing entry or duplicate mission ID.");
				if (!UnitStatus.IsKnown(entry.status))
					throw new ArgumentException("Mission " + entry.mission.id + " has an unknown content status.");
				if (!missionIds.Add(entry.mission.id))
					throw new ArgumentException("Mission content contains a duplicate mission ID " + entry.mission.id + ".");

				entry.mission.Validate(catalog);
			}

			var lessonsById = new HashSet<string>(StringComparer.Ordinal);
			foreach (var lesson in transferLessons)
			{
				if (lesson == null || lesson.isLegacy || !lessonsById.Add(lesson.id))
					throw new ArgumentException("Mission transfer lessons must be unique authored lessons.");
				lesson.Validate();
			}

			var variantsById = transferLessons
				.SelectMany(lesson => lesson.variants)
				.ToDictionary(variant => variant.id, StringComparer.Ordinal);
			foreach (var entry in entries)
			{
				if (!variantsById.TryGetValue(entry.transferVariantId, out var transfer) || transfer.isLegacy ||
					!entry.mission.primarySkillIds.Contains(transfer.primarySkillId, StringComparer.Ordinal) ||
					transfer.contextId == entry.mission.contextId ||
					(transfer.mode != ExerciseMode.TypedRecall && transfer.mode != ExerciseMode.Listening))
					throw new ArgumentException("Mission transfer must be an authored independent variant for a primary skill in a new context.");
			}
		}

		public LessonDefinition[] EligibleTransferLessons
		{
			get
			{
				if (entries == null || transferLessons == null)
					return Array.Empty<LessonDefinition>();

				var eligibleVariantIds = new HashSet<string>(entries
					.Where(IsEligibleForToday)
					.Select(entry => entry.transferVariantId), StringComparer.Ordinal);
				return transferLessons
					.Where(lesson => lesson?.variants?.Any(variant => variant != null &&
						UnitStatus.IsEligibleForToday(variant.status) && eligibleVariantIds.Contains(variant.id)) == true)
					.ToArray();
			}
		}

		public bool IsEligibleForToday(MissionContentEntry entry)
		{
			if (entry == null || !UnitStatus.IsEligibleForToday(entry.status) || transferLessons == null)
				return false;

			return transferLessons.Any(lesson => lesson?.variants?.Any(variant => variant != null &&
				variant.id == entry.transferVariantId && UnitStatus.IsEligibleForToday(variant.status)) == true);
		}

		public MissionContentEntry FindEntry(string missionId) =>
			Array.Find(entries, entry => entry?.mission?.id == missionId && IsEligibleForToday(entry));
	}

	[Serializable]
	public sealed class MissionContentEntry
	{
		public MissionDefinition mission;
		public string transferVariantId;
		public string status = UnitStatus.Draft;
	}
}