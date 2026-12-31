using System;
using System.Collections.Generic;
using System.Linq;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class AdventureCatalog
	{
		public const int MaximumSeasons = 10;

		public AdventureSeason[] seasons = Array.Empty<AdventureSeason>();

		public void Validate()
		{
			if (seasons == null)
				throw new ArgumentException("Adventure catalog has no seasons array.");

			if (seasons.Length > MaximumSeasons)
				throw new ArgumentException("Adventure catalog has more seasons than the shelf can show.");

			var ids = new HashSet<string>(StringComparer.Ordinal);
			foreach (var season in seasons)
			{
				if (season == null || !ids.Add(season.id))
					throw new ArgumentException("Adventure catalog contains a null season or duplicate season ID.");

				season.Validate();
			}
		}
	}

	[Serializable]
	public sealed class AdventureSeason
	{
		public const string CurrentContentVersion = "adventure-v1";
		public const int EpisodeCount = 6;
		private static readonly string[] Covers =
		{
			"daylight", "dusk", "ember", "forest", "lavender", "meadow", "midnight", "ocean", "sky", "sunrise"
		};

		public string contentVersion;
		public string id;
		public string title;
		public string question;
		public string level;
		public string lead;
		public string cover;
		public string status = UnitStatus.Draft;
		public AdventureEpisode[] episodes = Array.Empty<AdventureEpisode>();

		public void Validate()
		{
			if (contentVersion != CurrentContentVersion || !StoryDefinition.IsStableId(id) ||
				string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(question) ||
				string.IsNullOrWhiteSpace(level) || !AdventureNode.IsCharacter(lead) || Array.IndexOf(Covers, cover) < 0 ||
				!UnitStatus.IsKnown(status) || episodes?.Length != EpisodeCount)
				throw new ArgumentException("Invalid adventure season " + (id ?? "<missing>") + ".");

			var episodeIds = new HashSet<string>(StringComparer.Ordinal);
			var flags = new HashSet<string>(StringComparer.Ordinal);
			foreach (var episode in episodes)
			{
				if (episode == null || !episodeIds.Add(episode.id))
					throw new ArgumentException("Adventure " + id + " contains a null or duplicate episode.");

				episode.Validate(flags);
				flags.UnionWith(episode.Flags);
			}
		}
	}

	[Serializable]
	public sealed class AdventureEpisode
	{
		public string id;
		public string title;
		public string teaser;
		public string practiceUnitId;
		public string startNodeId;
		public AdventureNode[] nodes = Array.Empty<AdventureNode>();

		public IEnumerable<string> Flags => nodes.SelectMany(node => node.choices ?? Array.Empty<AdventureChoice>())
			.Select(choice => choice.flag);

		public AdventureNode Find(string nodeId) => nodes?.FirstOrDefault(node => node.id == nodeId);

		public void Validate(ISet<string> earlierFlags)
		{
			if (!StoryDefinition.IsStableId(id) || string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(teaser) ||
				!StoryDefinition.IsStableId(practiceUnitId) || nodes == null || nodes.Length == 0)
				throw new ArgumentException("Invalid adventure episode " + (id ?? "<missing>") + ".");

			var positions = new Dictionary<string, int>(StringComparer.Ordinal);
			for (int index = 0; index < nodes.Length; index++)
				if (nodes[index] == null || !StoryDefinition.IsStableId(nodes[index].id) ||
					!positions.TryAdd(nodes[index].id, index))
					throw new ArgumentException("Adventure episode " + id + " contains an invalid or duplicate node.");

			if (startNodeId != nodes[0].id)
				throw new ArgumentException("Adventure episode " + id + " must start with its first node.");

			var knownFlags = new HashSet<string>(earlierFlags, StringComparer.Ordinal);
			var ownFlags = new HashSet<string>(StringComparer.Ordinal);
			var reached = new HashSet<string>(StringComparer.Ordinal) { startNodeId };
			for (int index = 0; index < nodes.Length; index++)
			{
				var node = nodes[index];
				if (!reached.Contains(node.id))
					throw new ArgumentException("Adventure node " + id + "/" + node.id + " cannot be reached.");

				node.Validate(id, knownFlags);
				foreach (var choice in node.choices)
				{
					if (knownFlags.Contains(choice.flag) || !ownFlags.Add(choice.flag))
						throw new ArgumentException("Adventure flag is set twice: " + choice.flag + ".");
				}

				knownFlags.UnionWith(node.choices.Select(choice => choice.flag));
				foreach (string target in node.Targets)
				{
					if (!positions.TryGetValue(target, out int position) || position <= index)
						throw new ArgumentException("Adventure node " + id + "/" + node.id +
							" must lead forward to a known node, not to " + target + ".");

					reached.Add(target);
				}
			}

			if (nodes.Count(node => node.IsEnd) != 1)
				throw new ArgumentException("Adventure episode " + id + " must have one ending node.");
		}
	}

	[Serializable]
	public sealed class AdventureNode
	{
		public const string Narrator = "Fox";
		public const string Radio = "Radio";
		public const string Recording = "Recording";
		public const string Learner = "You";
		private static readonly string[] Speakers = { Narrator, Radio, Recording, "Nora", "Jun", "Sam", "Aravind" };

		public string id;
		public string speaker;
		public string text;
		public string meaning;
		public string next;
		public AdventureVariant[] variants = Array.Empty<AdventureVariant>();
		public AdventureTask task;
		public AdventureChoice[] choices = Array.Empty<AdventureChoice>();

		public static bool IsCharacter(string speaker) => speaker is not (Narrator or Radio or Recording) &&
			Array.IndexOf(Speakers, speaker) >= 0;

		public bool HasTask => !string.IsNullOrEmpty(task?.kind);
		public bool IsEnd => string.IsNullOrEmpty(next) && choices.Length == 0;
		public IEnumerable<string> Targets => choices.Length > 0
			? choices.Select(choice => choice.next)
			: IsEnd ? Array.Empty<string>() : new[] { next };

		public (string Text, string Meaning) LineFor(ICollection<string> flags)
		{
			var variant = variants.FirstOrDefault(candidate => flags.Contains(candidate.flag));
			return variant == null ? (text, meaning) : (variant.text, variant.meaning);
		}

		public void Validate(string episodeId, ISet<string> knownFlags)
		{
			string path = episodeId + "/" + id;
			if (Array.IndexOf(Speakers, speaker) < 0 || !IsLine(text, meaning) || variants == null || choices == null)
				throw new ArgumentException("Invalid adventure line " + path + ".");

			if (variants.Any(variant => variant == null || !knownFlags.Contains(variant.flag) ||
				!IsLine(variant.text, variant.meaning)))
				throw new ArgumentException("Adventure line " + path + " has a variant without a known earlier choice.");

			if (choices.Length == 1 || choices.Length > 3 || (choices.Length > 0 && !string.IsNullOrEmpty(next)) ||
				choices.Any(choice => choice == null || string.IsNullOrWhiteSpace(choice.text) ||
					string.IsNullOrWhiteSpace(choice.meaning) || !StoryDefinition.IsStableId(choice.flag)))
				throw new ArgumentException("Adventure node " + path + " has invalid choices.");

			if (!HasTask)
				return;

			if (choices.Length > 0)
				throw new ArgumentException("Adventure node " + path + " cannot mix a task with a plot choice.");

			task.Validate(path);
		}

		private bool IsLine(string line, string translation) => !string.IsNullOrWhiteSpace(line) &&
			speaker == Narrator == string.IsNullOrEmpty(translation);
	}

	[Serializable]
	public sealed class AdventureVariant
	{
		public string flag;
		public string text;
		public string meaning;
	}

	[Serializable]
	public sealed class AdventureChoice
	{
		public string text;
		public string meaning;
		public string next;
		public string flag;
	}

	[Serializable]
	public sealed class AdventureTask
	{
		public const string Choose = "choose";
		public const string Listen = "listen";
		public const string Build = "build";
		public const string Type = "type";
		public const int MaximumOptions = 4;
		public const int MaximumTiles = 9;

		public string kind;
		public string prompt;
		public string[] options = Array.Empty<string>();
		public string[] answers = Array.Empty<string>();
		public string hint;
		public string explanation;
		public string spoken;

		public bool UsesOptions => kind is Choose or Listen;

		public bool Accepts(string answer) => UsesOptions
			? answer == answers[0]
			: AnswerMatcher.Matches(answer, answers);

		public void Validate(string path)
		{
			if (kind is not (Choose or Listen or Build or Type) || string.IsNullOrWhiteSpace(prompt) ||
				string.IsNullOrWhiteSpace(hint) || string.IsNullOrWhiteSpace(explanation) ||
				answers == null || answers.Length == 0 || answers.Any(string.IsNullOrWhiteSpace) || options == null)
				throw new ArgumentException("Invalid adventure task " + path + ".");

			if (UsesOptions && (options.Length < 3 || options.Length > MaximumOptions || answers.Length != 1 ||
				options.Distinct(StringComparer.Ordinal).Count() != options.Length ||
				options.Count(option => option == answers[0]) != 1))
				throw new ArgumentException("Adventure task " + path + " needs one correct option.");

			if (kind == Type && options.Length > 0)
				throw new ArgumentException("Typed adventure task " + path + " cannot show options.");

			if (kind == Build && (options.Length < 3 || options.Length > MaximumTiles || answers.Any(answer =>
				!Sorted(AnswerMatcher.Words(answer)).SequenceEqual(Sorted(AnswerMatcher.Words(string.Join(" ", options)))))))
				throw new ArgumentException("Adventure tiles do not make the answer in " + path + ".");
		}

		private static IEnumerable<string> Sorted(IEnumerable<string> words) => words.OrderBy(word => word, StringComparer.Ordinal);
	}
}
