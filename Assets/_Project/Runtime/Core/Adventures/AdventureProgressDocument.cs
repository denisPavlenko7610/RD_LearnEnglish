using System;
using System.Collections.Generic;
using System.Linq;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class AdventureProgressDocument
	{
		public const int CurrentVersion = 1;
		public int version = CurrentVersion;
		public AdventureProgressEntry[] seasons = Array.Empty<AdventureProgressEntry>();

		public void Validate()
		{
			if (version != CurrentVersion || seasons == null)
				throw new ArgumentException("Adventure progress has an unsupported version or no seasons array.");

			var ids = new HashSet<string>(StringComparer.Ordinal);
			foreach (var season in seasons)
			{
				if (season == null || !StoryDefinition.IsStableId(season.seasonId) || !ids.Add(season.seasonId))
					throw new ArgumentException("Invalid or duplicate adventure progress record.");

				season.Validate();
			}
		}

		public AdventureProgressDocument Copy() => new()
		{
			version = version,
			seasons = seasons?.Select(season => season?.Copy()).ToArray()
		};
	}

	[Serializable]
	public sealed class AdventureProgressEntry
	{
		public string seasonId;
		public string episodeId = string.Empty;
		public string[] path = Array.Empty<string>();
		public string[] flags = Array.Empty<string>();
		public string[] missedNodeIds = Array.Empty<string>();
		public string[] completedEpisodeIds = Array.Empty<string>();

		public void Validate()
		{
			if (episodeId == null || !AreUniqueIds(path) || !AreUniqueIds(flags) || !AreUniqueIds(missedNodeIds) ||
				!AreUniqueIds(completedEpisodeIds) || episodeId.Length == 0 != (path.Length == 0) ||
				(episodeId.Length > 0 && !StoryDefinition.IsStableId(episodeId)))
				throw new ArgumentException("Invalid adventure progress for " + seasonId + ".");
		}

		public AdventureProgressEntry Copy() => new()
		{
			seasonId = seasonId,
			episodeId = episodeId,
			path = path?.ToArray(),
			flags = flags?.ToArray(),
			missedNodeIds = missedNodeIds?.ToArray(),
			completedEpisodeIds = completedEpisodeIds?.ToArray()
		};

		private static bool AreUniqueIds(string[] ids) => ids != null && ids.All(StoryDefinition.IsStableId) &&
			ids.Distinct(StringComparer.Ordinal).Count() == ids.Length;
	}
}
