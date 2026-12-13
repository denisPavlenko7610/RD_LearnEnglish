using System;
using System.Collections.Generic;
using System.Linq;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class StoryContentCatalog
	{
		public StoryDefinition[] stories = Array.Empty<StoryDefinition>();
		public StoryDefinition[] AvailableStories => stories?.Where(story =>
			story != null && story.IsAvailableToRead).ToArray() ?? Array.Empty<StoryDefinition>();

		public void Validate(AudioManifestIndex audioManifest = null)
		{
			if (stories == null)
				throw new ArgumentException("Story content catalog has no stories array.");

			var ids = new HashSet<string>(StringComparer.Ordinal);
			foreach (var story in stories)
			{
				if (story == null || !ids.Add(story.id))
					throw new ArgumentException("Story content catalog contains a null story or duplicate story ID.");

				story.Validate(audioManifest);
			}
		}

		public StoryDefinition FindStory(string storyId) =>
			stories?.SingleOrDefault(story => story?.id == storyId && story.IsAvailableToRead);
	}

	[Serializable]
	public sealed class StoryDefinition
	{
		public const string CurrentContentVersion = "story-v1";
		public const int MinimumEpisodeCount = 4;
		public const int MaximumEpisodeCount = 6;
		public const int MaximumGlossCount = 8;
		public const int MaximumChoiceCount = 3;
		private static readonly string[] SupportedLevels = { "A1", "A2", "B1", "B2", "C1" };

		public string contentVersion;
		public string id;
		public string title;
		public string level;
		public string status = UnitStatus.Draft;
		public StoryEpisodeDefinition[] episodes = Array.Empty<StoryEpisodeDefinition>();
		public bool IsAvailableToRead => status == UnitStatus.Reviewed || status == UnitStatus.Native ||
			status == UnitStatus.Trialled;

		public void Validate(AudioManifestIndex audioManifest = null)
		{
			if (contentVersion != CurrentContentVersion || !IsStableId(id) ||
				string.IsNullOrWhiteSpace(title) || title != title.Trim() ||
				!SupportedLevels.Contains(level, StringComparer.Ordinal) ||
				!UnitStatus.IsKnown(status) ||
				episodes == null || episodes.Length < MinimumEpisodeCount || episodes.Length > MaximumEpisodeCount)
				throw new ArgumentException("Invalid story definition " + (id ?? "<missing>") + ".");

			var episodeIds = new HashSet<string>(StringComparer.Ordinal);
			foreach (var episode in episodes)
			{
				if (episode == null || !episodeIds.Add(episode.id))
					throw new ArgumentException("Story " + id + " contains a null episode or duplicate episode ID.");

				episode.Validate(audioManifest);
			}
		}

		public StoryDefinition Copy() => new()
		{
			contentVersion = contentVersion,
			id = id,
			title = title,
			level = level,
			status = status,
			episodes = episodes?.Select(episode => episode?.Copy()).ToArray()
		};

		public static bool IsStableId(string value)
		{
			if (string.IsNullOrEmpty(value) || !IsLowercaseLetterOrDigit(value[0]) ||
				!IsLowercaseLetterOrDigit(value[value.Length - 1]))
				return false;

			foreach (char character in value)
				if (!IsLowercaseLetterOrDigit(character) && character != '.' && character != '_' && character != '-')
					return false;

			return true;
		}

		private static bool IsLowercaseLetterOrDigit(char character) =>
			character is >= 'a' and <= 'z' or >= '0' and <= '9';
	}

	[Serializable]
	public sealed class StoryEpisodeDefinition
	{
		public string id;
		public string text;
		public string audioId;
		public StoryGlossDefinition[] glosses = Array.Empty<StoryGlossDefinition>();
		public StoryChoiceDefinition[] choices = Array.Empty<StoryChoiceDefinition>();

		public void Validate(AudioManifestIndex audioManifest = null)
		{
			var audioRecord = string.IsNullOrEmpty(audioId) ? null : audioManifest?.FindByAudioId(audioId);
			if (!StoryDefinition.IsStableId(id) || string.IsNullOrWhiteSpace(text) || text != text.Trim() ||
				(!string.IsNullOrEmpty(audioId) &&
					(audioId != audioId.Trim() || audioRecord == null || !IsVerified(audioRecord.source) ||
						!IsVerified(audioRecord.license))) ||
				glosses == null || glosses.Length > StoryDefinition.MaximumGlossCount ||
				choices == null || choices.Length > StoryDefinition.MaximumChoiceCount)
				throw new ArgumentException("Invalid story episode " + (id ?? "<missing>") + ".");

			var terms = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (var gloss in glosses)
			{
				if (gloss == null || string.IsNullOrWhiteSpace(gloss.term) || gloss.term != gloss.term.Trim() ||
					string.IsNullOrWhiteSpace(gloss.meaning) || gloss.meaning != gloss.meaning.Trim() ||
					!terms.Add(gloss.term))
					throw new ArgumentException("Story episode " + id + " contains an invalid or duplicate glossary term.");
			}

			var choiceIds = new HashSet<string>(StringComparer.Ordinal);
			foreach (var choice in choices)
			{
				if (choice == null || !StoryDefinition.IsStableId(choice.id) || !choiceIds.Add(choice.id) ||
					string.IsNullOrWhiteSpace(choice.text) || choice.text != choice.text.Trim())
					throw new ArgumentException("Story episode " + id + " contains an invalid or duplicate choice.");
			}
		}

		public StoryEpisodeDefinition Copy() => new()
		{
			id = id,
			text = text,
			audioId = audioId,
			glosses = glosses?.Select(gloss => gloss?.Copy()).ToArray(),
			choices = choices?.Select(choice => choice?.Copy()).ToArray()
		};

		private static bool IsVerified(string value) =>
			!string.IsNullOrWhiteSpace(value) &&
			!new[] { "unverified", "unknown", "pending", "tbd" }.Contains(value.Trim(), StringComparer.OrdinalIgnoreCase);
	}

	[Serializable]
	public sealed class StoryGlossDefinition
	{
		public string term;
		public string meaning;

		public StoryGlossDefinition Copy() => new()
		{
			term = term,
			meaning = meaning
		};
	}

	[Serializable]
	public sealed class StoryChoiceDefinition
	{
		public string id;
		public string text;

		public StoryChoiceDefinition Copy() => new()
		{
			id = id,
			text = text
		};
	}
}