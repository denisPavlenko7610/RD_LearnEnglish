using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class StoryProgressDocument
	{
		public const int CurrentVersion = 1;
		public int version = CurrentVersion;
		public StoryProgressEntry[] stories = Array.Empty<StoryProgressEntry>();

		public void Validate()
		{
			if (version != CurrentVersion || stories == null)
				throw new ArgumentException("Story progress has an unsupported version or no stories array.");

			var ids = new HashSet<string>(StringComparer.Ordinal);
			foreach (var story in stories)
			{
				if (story == null || !StoryDefinition.IsStableId(story.storyId) || !ids.Add(story.storyId) ||
					!StoryDefinition.IsStableId(story.resumeEpisodeId) || !IsUtc(story.lastReadUtc) ||
					(story.completed ? !IsUtc(story.completedUtc) : !string.IsNullOrEmpty(story.completedUtc)))
					throw new ArgumentException("Invalid or duplicate story progress record.");
			}
		}

		public StoryProgressDocument Copy() => new()
		{
			version = version,
			stories = stories?.Select(story => story?.Copy()).ToArray()
		};

		private static bool IsUtc(string value) =>
			DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var timestamp) &&
			timestamp.Kind == DateTimeKind.Utc;
	}

	[Serializable]
	public sealed class StoryProgressEntry
	{
		public string storyId;
		public string resumeEpisodeId;
		public bool completed;
		public string lastReadUtc;
		public string completedUtc;

		public StoryProgressEntry Copy() => new()
		{
			storyId = storyId,
			resumeEpisodeId = resumeEpisodeId,
			completed = completed,
			lastReadUtc = lastReadUtc,
			completedUtc = completedUtc
		};
	}
}