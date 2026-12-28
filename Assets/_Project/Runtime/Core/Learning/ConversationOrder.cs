using System;
using System.Collections.Generic;
using System.Linq;

namespace LearnEnglish.Core
{
	public sealed class ConversationOrder
	{
		public const int MinLines = 3;
		public const int MaxLines = 5;

		private ConversationOrder(string[] lines)
		{
			Lines = lines;
		}

		public string[] Lines { get; }

		public static ConversationOrder For(Exercise exercise)
		{
			if (exercise == null || !exercise.arrange || !exercise.IsDialogue)
				return null;

			string[] lines = exercise.dialogue.Replace("\r", string.Empty)
				.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)
				.Select(line => line.Trim())
				.Where(line => line.Length > 0)
				.ToArray();
			if (lines.Length < MinLines || lines.Length > MaxLines ||
				lines.Distinct(StringComparer.Ordinal).Count() != lines.Length)
				return null;

			return new ConversationOrder(lines);
		}

		public bool IsCorrect(IReadOnlyList<int> order) =>
			order != null && order.Count == Lines.Length && order.Select(index => Lines[index]).SequenceEqual(Lines);

		public bool IsComplete(IReadOnlyList<int> order) =>
			order != null && order.Count == Lines.Length && order.Distinct().Count() == Lines.Length &&
			order.All(index => index >= 0 && index < Lines.Length);
	}
}
