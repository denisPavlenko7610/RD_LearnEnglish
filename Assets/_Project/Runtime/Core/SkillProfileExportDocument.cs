using System;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class SkillProfileExportDocument
	{
		public const int CurrentFormatVersion = 1;
		public int formatVersion = CurrentFormatVersion;
		public SkillProfile profile;

		public void Normalize()
		{
			profile?.Normalize();
		}

		public void Validate()
		{
			if (formatVersion != CurrentFormatVersion)
				throw new ArgumentException("Unsupported profile export format version " + formatVersion + ".");

			if (profile == null)
				throw new ArgumentException("Profile export document has no profile.");
			profile.Normalize();
			if (profile.sessionCheckpoint != null)
				throw new ArgumentException("Profile export must not contain a session checkpoint.");

			profile.Validate();
		}

		public SkillProfileExportDocument Copy() => new()
		{
			formatVersion = formatVersion,
			profile = profile?.Copy()
		};
	}
}