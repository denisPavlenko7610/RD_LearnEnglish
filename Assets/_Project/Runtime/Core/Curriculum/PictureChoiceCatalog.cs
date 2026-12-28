using System;
using System.Collections.Generic;
using System.Linq;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class PictureChoiceCatalog
	{
		public const int DistractorCount = 3;
		private static readonly string[] Levels = { "A0", "A1", "A2" };
		public PictureChoiceItem[] items;
		[NonSerialized] private Dictionary<string, PictureChoice> _choices;

		public void Validate(Curriculum curriculum)
		{
			if (curriculum == null)
				throw new ArgumentNullException(nameof(curriculum));
			if (items == null || items.Length == 0)
				throw new ArgumentException("Picture choice catalog has no items.");

			var exercises = curriculum.units
				.Where(unit => Levels.Contains(unit.level))
				.SelectMany(unit => unit.exercises)
				.ToDictionary(exercise => exercise.id, StringComparer.Ordinal);
			var choices = new Dictionary<string, PictureChoice>(StringComparer.Ordinal);
			foreach (var item in items)
			{
				if (item == null ||
					string.IsNullOrWhiteSpace(item.picture) ||
					string.IsNullOrWhiteSpace(item.exerciseId) ||
					choices.ContainsKey(item.exerciseId) ||
					!exercises.TryGetValue(item.exerciseId, out var exercise) ||
					exercise.options is not { Length: > 0 } ||
					exercise.HasTranscript ||
					exercise.IsDialogue)
				{
					throw new ArgumentException("Invalid or duplicate picture choice " +
						(item?.exerciseId ?? "<missing>") + ".");
				}

				choices.Add(item.exerciseId, new PictureChoice(item, exercise.answers[0]));
			}

			foreach (var choice in choices.Values)
				if (choice.AskPicture && Candidates(choices.Values, choice).Count() < DistractorCount)
					throw new ArgumentException("Picture choice " + choice.ExerciseId + " has too few distractors.");

			_choices = choices;
		}

		public PictureChoice Find(string exerciseId) =>
			_choices != null && exerciseId != null && _choices.TryGetValue(exerciseId, out var choice) ? choice : null;

		public PictureChoice[] Distractors(PictureChoice target, Func<int, int> nextIndex)
		{
			if (target == null)
				throw new ArgumentNullException(nameof(target));
			if (nextIndex == null)
				throw new ArgumentNullException(nameof(nextIndex));

			var pool = Candidates(_choices.Values, target).ToList();
			var picked = new PictureChoice[DistractorCount];
			for (int i = 0; i < picked.Length; i++)
			{
				int index = nextIndex(pool.Count);
				picked[i] = pool[index];
				pool.RemoveAt(index);
			}
			return picked;
		}

		private static IEnumerable<PictureChoice> Candidates(IEnumerable<PictureChoice> choices, PictureChoice target) =>
			choices
				.Where(choice => choice.Group != target.Group && choice.Picture != target.Picture &&
					!AnswerMatcher.Matches(choice.Term, new[] { target.Term }))
				.GroupBy(choice => choice.Group)
				.Select(group => group.First());
	}

	[Serializable]
	public sealed class PictureChoiceItem
	{
		public string exerciseId;
		public string picture;
		public string group;
		public bool askPicture;
	}

	public sealed class PictureChoice
	{
		internal PictureChoice(PictureChoiceItem item, string term)
		{
			ExerciseId = item.exerciseId;
			Picture = item.picture;
			Group = string.IsNullOrEmpty(item.group) ? item.picture : item.group;
			AskPicture = item.askPicture;
			Term = term;
		}

		public string ExerciseId { get; }
		public string Picture { get; }
		public string Group { get; }
		public bool AskPicture { get; }
		public string Term { get; }
	}
}
