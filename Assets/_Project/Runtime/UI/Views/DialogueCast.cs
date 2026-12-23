using System;
using System.Collections.Generic;

namespace LearnEnglish
{
	internal static class DialogueCast
	{
		private const string LearnerName = "You";
		private const int LongestSpeakerName = 24;
		private static readonly string[] Women = { "partner-nora", "partner-rin" };
		private static readonly string[] Men = { "partner-jun", "partner-sam", "partner-aravind" };
		private static readonly string[] Everyone =
		{
			"partner-nora", "partner-jun", "partner-rin", "partner-sam", "partner-aravind"
		};
		private static readonly HashSet<string> WomenNames = new(StringComparer.Ordinal)
		{
			"Anna", "Maya", "Kate", "Nina", "Mina", "Lena", "Rina", "Ava", "Nadia", "Mia", "Zoe", "Lina", "Beth",
			"Ellie", "Eva", "Nora", "Leah", "Mila", "Landlady", "Rita", "Iris", "Priya"
		};
		private static readonly HashSet<string> MenNames = new(StringComparer.Ordinal)
		{
			"Tom", "Leo", "Ben", "Eli", "Al", "Rob", "Ivo", "Landlord", "Marek", "Omar"
		};
		private static readonly HashSet<string> ServiceNames = new(StringComparer.Ordinal)
		{
			"Sam", "Waiter", "Shop", "Shop assistant", "Clerk", "Staff"
		};

		internal static IReadOnlyList<string> Portraits => Everyone;

		internal static string PortraitFor(string speaker)
		{
			if (string.IsNullOrEmpty(speaker))
				return null;

			if (ServiceNames.Contains(speaker))
				return "partner-sam";

			string[] group = WomenNames.Contains(speaker) ? Women : MenNames.Contains(speaker) ? Men : Everyone;
			int hash = 0;
			foreach (char letter in speaker)
				hash = hash * 31 + letter & 0x7fff;
			return group[hash % group.Length];
		}

		internal static string PartnerIn(string dialogue)
		{
			if (string.IsNullOrEmpty(dialogue))
				return null;

			foreach (string line in dialogue.Split('\n'))
			{
				int colon = line.IndexOf(':');
				if (colon <= 0 || colon > LongestSpeakerName)
					continue;

				string speaker = line.Substring(0, colon).Trim();
				if (speaker != LearnerName)
					return speaker;
			}

			return null;
		}

		internal static string NameInRole(string role)
		{
			int separator = role?.IndexOf(" · ", StringComparison.Ordinal) ?? -1;
			return separator > 0 ? role.Substring(0, separator) : role;
		}
	}
}
