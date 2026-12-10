using System;
using System.Collections.Generic;
using System.Linq;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class SkillProfile
	{
		public const int CurrentVersion = 2;
		public int version = CurrentVersion;
		public List<SkillProgress> skills = new();
		public LegacyProfileArchive legacyArchive;
		public SessionCheckpoint sessionCheckpoint;

		public void Validate()
		{
			if (version != CurrentVersion || skills == null)
				throw new ArgumentException("Unsupported or invalid skill profile version " + version + ".");

			var skillIds = new HashSet<string>(StringComparer.Ordinal);
			foreach (var progress in skills)
			{
				if (progress == null)
					throw new ArgumentException("Skill profile contains a null progress record.");

				progress.Validate();
				if (!skillIds.Add(progress.skillId))
					throw new ArgumentException("Skill profile contains duplicate progress for " + progress.skillId + ".");
			}

			if (legacyArchive != null && !legacyArchive.IsEmpty)
				legacyArchive.Validate();
		}

		public void Normalize()
		{
			sessionCheckpoint?.Normalize();
			if (sessionCheckpoint?.IsEmpty == true)
				sessionCheckpoint = null;

			if (legacyArchive?.IsEmpty == true)
				legacyArchive = null;
		}

		public SkillProfile Copy() => new()
		{
			version = version,
			skills = skills?.Select(progress => progress?.Copy()).ToList(),
			legacyArchive = legacyArchive?.Copy(),
			sessionCheckpoint = sessionCheckpoint?.Copy()
		};
	}
}