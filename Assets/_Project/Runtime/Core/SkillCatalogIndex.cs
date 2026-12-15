using System;
using System.Collections.Generic;

namespace LearnEnglish.Core
{
	public sealed class SkillCatalogIndex
	{
		private readonly Dictionary<string, SkillItem> _skillsById;
		private readonly Dictionary<string, LessonDefinition> _lessonsById;
		private readonly Dictionary<string, ExerciseVariant> _variantsById;
		private readonly Dictionary<string, string> _legacySkillIdsByExerciseId;
		private readonly Dictionary<string, string> _legacyContextIdsByExerciseId;

		private SkillCatalogIndex(
			Dictionary<string, SkillItem> skillsById,
			Dictionary<string, LessonDefinition> lessonsById,
			Dictionary<string, ExerciseVariant> variantsById,
			Dictionary<string, string> legacySkillIdsByExerciseId,
			Dictionary<string, string> legacyContextIdsByExerciseId
		)
		{
			_skillsById = skillsById;
			_lessonsById = lessonsById;
			_variantsById = variantsById;
			_legacySkillIdsByExerciseId = legacySkillIdsByExerciseId;
			_legacyContextIdsByExerciseId = legacyContextIdsByExerciseId;
		}

		public static SkillCatalogIndex Build(
			SkillCatalog catalog,
			LessonDefinition[] lessons,
			LegacyExerciseSkillMapping[] legacyMappings = null
		)
		{
			if (catalog == null)
				throw new ArgumentNullException(nameof(catalog));

			catalog.Validate();
			if (lessons == null || lessons.Length == 0)
				throw new ArgumentException("Learning catalog has no lessons.", nameof(lessons));

			var skillsById = new Dictionary<string, SkillItem>(StringComparer.Ordinal);
			foreach (var skill in catalog.skills)
				skillsById.Add(skill.id, skill);

			var lessonsById = new Dictionary<string, LessonDefinition>(StringComparer.Ordinal);
			var variantsById = new Dictionary<string, ExerciseVariant>(StringComparer.Ordinal);
			foreach (var lesson in lessons)
			{
				if (lesson == null)
					throw new ArgumentException("Learning catalog contains a null lesson.", nameof(lessons));

				lesson.Validate();
				if (!lessonsById.TryAdd(lesson.id, lesson))
					throw new ArgumentException("Duplicate lesson ID " + lesson.id + ".");

				ValidateSkillReferences(lesson.skillIds, "lesson " + lesson.id, skillsById);
				foreach (var variant in lesson.variants)
				{
					if (!variantsById.TryAdd(variant.id, variant))
						throw new ArgumentException("Duplicate exercise variant ID " + variant.id + ".");

					if (variant.isLegacy)
					{
						if (!string.IsNullOrEmpty(variant.primarySkillId))
							throw new ArgumentException("Legacy exercise " + variant.id +
								" must use an explicit legacy skill mapping instead of primarySkillId.");
					}
					else
					{
						ValidateSkillReference(variant.primarySkillId, "primary skill", "exercise variant " + variant.id, skillsById);
					}

					ValidateSkillReferences(variant.exposureSkillIds, "exercise variant " + variant.id, skillsById);
				}
			}

			BuildLegacyMappings(legacyMappings, variantsById, skillsById, out var legacySkillIdsByExerciseId,
				out var legacyContextIdsByExerciseId);
			return new SkillCatalogIndex(
				skillsById,
				lessonsById,
				variantsById,
				legacySkillIdsByExerciseId,
				legacyContextIdsByExerciseId
			);
		}

		public SkillItem FindSkill(string skillId) =>
			!string.IsNullOrEmpty(skillId) && _skillsById.TryGetValue(skillId, out var skill) ? skill : null;

		public IReadOnlyCollection<SkillItem> Skills => _skillsById.Values;

		public LessonDefinition FindLesson(string lessonId) =>
			!string.IsNullOrEmpty(lessonId) && _lessonsById.TryGetValue(lessonId, out var lesson) ? lesson : null;

		public ExerciseVariant FindVariant(string exerciseId) =>
			!string.IsNullOrEmpty(exerciseId) && _variantsById.TryGetValue(exerciseId, out var variant) ? variant : null;

		public string FindContextIdForExercise(string exerciseId)
		{
			if (string.IsNullOrEmpty(exerciseId) || !_variantsById.TryGetValue(exerciseId, out var variant))
				return null;

			if (!variant.isLegacy)
				return variant.contextId;

			return _legacyContextIdsByExerciseId.TryGetValue(exerciseId, out var contextId) ? contextId : null;
		}

		public IReadOnlyCollection<string> LegacyMappedExerciseIds => _legacySkillIdsByExerciseId.Keys;

		public SkillItem FindSkillForExercise(string exerciseId)
		{
			if (string.IsNullOrEmpty(exerciseId) || !_variantsById.TryGetValue(exerciseId, out var variant))
				return null;

			string skillId = variant.primarySkillId;
			if (variant.isLegacy && !_legacySkillIdsByExerciseId.TryGetValue(exerciseId, out skillId))
				return null;

			return !string.IsNullOrEmpty(skillId) && _skillsById.TryGetValue(skillId, out var skill) ? skill : null;
		}

		private static void BuildLegacyMappings(
			LegacyExerciseSkillMapping[] mappings,
			Dictionary<string, ExerciseVariant> variantsById,
			Dictionary<string, SkillItem> skillsById,
			out Dictionary<string, string> skillIdsByExerciseId,
			out Dictionary<string, string> contextIdsByExerciseId
		)
		{
			skillIdsByExerciseId = new Dictionary<string, string>(StringComparer.Ordinal);
			contextIdsByExerciseId = new Dictionary<string, string>(StringComparer.Ordinal);
			if (mappings == null)
				return;

			foreach (var mapping in mappings)
			{
				if (mapping == null || string.IsNullOrWhiteSpace(mapping.exerciseId) || string.IsNullOrWhiteSpace(mapping.skillId))
					throw new ArgumentException("Legacy exercise-to-skill mapping requires exercise and skill IDs.");

				if (!variantsById.TryGetValue(mapping.exerciseId, out var variant))
					throw new ArgumentException("Legacy mapping references unknown exercise ID " + mapping.exerciseId + ".");

				if (!variant.isLegacy)
					throw new ArgumentException("Legacy mapping exercise ID " + mapping.exerciseId + " is not a legacy exercise.");

				if (!skillsById.ContainsKey(mapping.skillId))
					throw new ArgumentException("Legacy mapping for exercise " + mapping.exerciseId +
						" references unknown skill ID " + mapping.skillId + ".");
				if (!string.IsNullOrEmpty(mapping.contextId) && !ExerciseVariant.IsStableContextId(mapping.contextId))
					throw new ArgumentException("Legacy mapping for exercise " + mapping.exerciseId +
						" has an invalid context ID " + mapping.contextId + ".");

				if (!skillIdsByExerciseId.TryAdd(mapping.exerciseId, mapping.skillId))
					throw new ArgumentException("Duplicate legacy mapping for exercise ID " + mapping.exerciseId + ".");

				if (!string.IsNullOrEmpty(mapping.contextId))
					contextIdsByExerciseId.Add(mapping.exerciseId, mapping.contextId);
			}
		}

		private static void ValidateSkillReferences(
			string[] skillIds,
			string owner,
			Dictionary<string, SkillItem> skillsById
		)
		{
			if (skillIds == null)
				return;

			foreach (var skillId in skillIds)
				ValidateSkillReference(skillId, "skill", owner, skillsById);
		}

		private static void ValidateSkillReference(
			string skillId,
			string referenceKind,
			string owner,
			Dictionary<string, SkillItem> skillsById
		)
		{
			if (string.IsNullOrWhiteSpace(skillId) || !skillsById.ContainsKey(skillId))
				throw new ArgumentException("Unknown " + referenceKind + " ID " + (skillId ?? "<missing>") + " in " + owner + ".");
		}
	}

	[Serializable]
	public sealed class LegacyExerciseSkillMapping
	{
		public string exerciseId;
		public string skillId;
		public string contextId;
	}
}