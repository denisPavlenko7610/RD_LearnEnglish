using System;
using System.Collections.Generic;

namespace LearnEnglish.Core
{
	public sealed class LegacyProfileMappingIndex
	{
		private readonly Dictionary<string, string> _skillIdsByExerciseId;
		private readonly Dictionary<string, string> _unitIdsByLegacyLastUnit;
		private readonly string _recommendedUnitId;

		private LegacyProfileMappingIndex(
			Dictionary<string, string> skillIdsByExerciseId,
			Dictionary<string, string> unitIdsByLegacyLastUnit,
			string recommendedUnitId
		)
		{
			_skillIdsByExerciseId = skillIdsByExerciseId;
			_unitIdsByLegacyLastUnit = unitIdsByLegacyLastUnit;
			_recommendedUnitId = recommendedUnitId;
		}

		public static LegacyProfileMappingIndex Build(
			SkillCatalog catalog,
			LessonDefinition[] lessons,
			LegacyProfileMappingManifest manifest = null
		)
		{
			var contentIndex = SkillCatalogIndex.Build(catalog, lessons);
			var skillIdsByExerciseId = new Dictionary<string, string>(StringComparer.Ordinal);
			var unitIdsByLegacyLastUnit = new Dictionary<string, string>(StringComparer.Ordinal);
			string recommendedUnitId = string.IsNullOrWhiteSpace(lessons[0].unitId) ? null : lessons[0].unitId;
			if (manifest == null)
				return new LegacyProfileMappingIndex(skillIdsByExerciseId, unitIdsByLegacyLastUnit, recommendedUnitId);

			var currentUnitIds = new HashSet<string>(StringComparer.Ordinal);
			foreach (var lesson in lessons)
			{
				if (!string.IsNullOrEmpty(lesson.unitId))
					currentUnitIds.Add(lesson.unitId);
			}

			if (manifest.exerciseSkills != null)
			{
				foreach (var mapping in manifest.exerciseSkills)
				{
					if (mapping == null ||
						string.IsNullOrWhiteSpace(mapping.exerciseId) ||
						string.IsNullOrWhiteSpace(mapping.skillId) ||
						(!string.IsNullOrEmpty(mapping.contextId) && !ExerciseVariant.IsStableContextId(mapping.contextId)))
						throw new ArgumentException("Legacy profile exercise mapping requires exercise and skill IDs.");

					var variant = contentIndex.FindVariant(mapping.exerciseId);
					if ((variant != null && !variant.isLegacy) || contentIndex.FindSkill(mapping.skillId) == null)
						throw new ArgumentException("Invalid legacy profile mapping for exercise " + mapping.exerciseId +
							" and skill " + mapping.skillId + ".");

					if (!skillIdsByExerciseId.TryAdd(mapping.exerciseId, mapping.skillId))
						throw new ArgumentException("Duplicate legacy profile mapping for exercise ID " + mapping.exerciseId + ".");
				}
			}

			if (manifest.unitAliases != null)
			{
				foreach (var alias in manifest.unitAliases)
				{
					if (alias == null ||
						string.IsNullOrWhiteSpace(alias.legacyUnitId) ||
						string.IsNullOrWhiteSpace(alias.currentUnitId) ||
						!currentUnitIds.Contains(alias.currentUnitId))
						throw new ArgumentException("Legacy lastUnit alias must reference a known current unit.");

					if (!unitIdsByLegacyLastUnit.TryAdd(alias.legacyUnitId, alias.currentUnitId))
						throw new ArgumentException("Duplicate legacy lastUnit alias for unit ID " + alias.legacyUnitId + ".");
				}
			}

			return new LegacyProfileMappingIndex(skillIdsByExerciseId, unitIdsByLegacyLastUnit, recommendedUnitId);
		}

		public string RecommendedUnitId => _recommendedUnitId;

		public string FindSkillIdForExercise(string exerciseId) =>
			!string.IsNullOrEmpty(exerciseId) && _skillIdsByExerciseId.TryGetValue(exerciseId, out var skillId)
				? skillId
				: null;

		public string FindUnitIdForLastUnit(string legacyUnitId) =>
			!string.IsNullOrEmpty(legacyUnitId) && _unitIdsByLegacyLastUnit.TryGetValue(legacyUnitId, out var unitId)
				? unitId
				: null;
	}

	[Serializable]
	public sealed class LegacyProfileMappingManifest
	{
		public LegacyExerciseSkillMapping[] exerciseSkills = Array.Empty<LegacyExerciseSkillMapping>();
		public LegacyUnitAlias[] unitAliases = Array.Empty<LegacyUnitAlias>();
	}

	[Serializable]
	public sealed class LegacyUnitAlias
	{
		public string legacyUnitId;
		public string currentUnitId;
	}
}