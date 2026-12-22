using System;
using System.Collections.Generic;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class SkillCatalog
	{
		public SkillItem[] skills;

		public void Validate()
		{
			if (skills == null || skills.Length == 0)
				throw new ArgumentException("Skill catalog has no skills.");

			var skillsById = new Dictionary<string, SkillItem>(StringComparer.Ordinal);
			foreach (var skill in skills)
			{
				if (skill == null)
					throw new ArgumentException("Skill catalog contains a null skill item.");

				if (!SkillKind.IsKnown(skill.kind) ||
					!HasStableId(skill.id, skill.kind) ||
					Array.IndexOf(Curriculum.Levels, skill.level) < 0 ||
					!Themes.IsKnown(skill.theme) ||
					string.IsNullOrWhiteSpace(skill.title) ||
					string.IsNullOrWhiteSpace(skill.meaning) ||
					!AreUniqueNonEmpty(skill.tags))
					throw new ArgumentException("Invalid skill item ID " + (skill.id ?? "<missing>") + ".");

				if (!skillsById.TryAdd(skill.id, skill))
					throw new ArgumentException("Duplicate skill ID " + skill.id + ".");
			}

			foreach (var skill in skills)
			{
				ValidateLinks(skill, skill.prerequisites, "prerequisite", skillsById);
				ValidateLinks(skill, skill.exposureSkillIds, "exposure", skillsById);
			}

			ValidatePrerequisiteGraph();
		}

		public SkillItem Find(string id)
		{
			if (string.IsNullOrEmpty(id) || skills == null)
				return null;

			foreach (var skill in skills)
			{
				if (skill != null && skill.id == id)
					return skill;
			}

			return null;
		}

		private void ValidatePrerequisiteGraph()
		{
			var dependents = new Dictionary<string, List<string>>(StringComparer.Ordinal);
			var pendingPrerequisites = new Dictionary<string, int>(StringComparer.Ordinal);
			foreach (var skill in skills)
			{
				dependents.Add(skill.id, new List<string>());
				pendingPrerequisites.Add(skill.id, skill.prerequisites?.Length ?? 0);
			}

			foreach (var skill in skills)
			{
				if (skill.prerequisites == null)
					continue;

				foreach (var prerequisiteId in skill.prerequisites)
					dependents[prerequisiteId].Add(skill.id);
			}

			var ready = new Queue<string>();
			foreach (var skill in skills)
			{
				if (pendingPrerequisites[skill.id] == 0)
					ready.Enqueue(skill.id);
			}

			int visited = 0;
			while (ready.Count > 0)
			{
				string prerequisiteId = ready.Dequeue();
				visited++;
				foreach (var dependentId in dependents[prerequisiteId])
				{
					pendingPrerequisites[dependentId]--;
					if (pendingPrerequisites[dependentId] == 0)
						ready.Enqueue(dependentId);
				}
			}

			if (visited != skills.Length)
				throw new ArgumentException("Skill prerequisites contain a cycle.");
		}

		private static void ValidateLinks(
			SkillItem skill,
			string[] links,
			string linkKind,
			Dictionary<string, SkillItem> skillsById
		)
		{
			if (links == null)
				return;

			var uniqueIds = new HashSet<string>(StringComparer.Ordinal);
			foreach (var link in links)
			{
				if (string.IsNullOrWhiteSpace(link) ||
					link == skill.id ||
					!uniqueIds.Add(link) ||
					!skillsById.ContainsKey(link))
					throw new ArgumentException("Invalid " + linkKind + " link " + (link ?? "<missing>") +
						" for skill " + skill.id + ".");
			}
		}

		private static bool HasStableId(string id, string kind)
		{
			if (string.IsNullOrEmpty(id) || !id.StartsWith(kind + ":", StringComparison.Ordinal))
				return false;

			int separator = id.IndexOf(':');
			if (separator != kind.Length || id.LastIndexOf(':') != separator || separator == id.Length - 1)
				return false;

			for (int index = separator + 1; index < id.Length; index++)
			{
				char character = id[index];
				if (!IsLowercaseLetterOrDigit(character) && character != '.' && character != '_' && character != '-')
					return false;
			}

			return IsLowercaseLetterOrDigit(id[separator + 1]) && IsLowercaseLetterOrDigit(id[id.Length - 1]);
		}

		private static bool AreUniqueNonEmpty(string[] values)
		{
			if (values == null)
				return true;

			var uniqueValues = new HashSet<string>(StringComparer.Ordinal);
			foreach (var value in values)
			{
				if (string.IsNullOrWhiteSpace(value) || !uniqueValues.Add(value))
					return false;
			}

			return true;
		}

		private static bool IsLowercaseLetterOrDigit(char character) =>
			character is >= 'a' and <= 'z' or >= '0' and <= '9';
	}

	[Serializable]
	public sealed class SkillItem
	{
		public string id;
		public string kind;
		public string level;
		public string theme;
		public string title;
		public string meaning;
		public string[] tags;
		public string[] prerequisites;
		public string[] exposureSkillIds;
	}

	public static class SkillKind
	{
		public const string Sense = "sense";
		public const string Chunk = "chunk";
		public const string Grammar = "grammar";
		public const string Intent = "intent";

		public static bool IsKnown(string kind) => kind is Sense or Chunk or Grammar or Intent;
	}
}