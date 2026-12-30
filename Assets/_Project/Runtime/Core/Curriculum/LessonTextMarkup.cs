using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace LearnEnglish.Core
{
	public readonly struct LessonTextPalette
	{
		public LessonTextPalette(string english, string muted, string mark)
		{
			English = english;
			Muted = muted;
			Mark = mark;
		}

		public string English { get; }
		public string Muted { get; }
		public string Mark { get; }
	}

	public static class LessonTextMarkup
	{
		private const string Word = "[A-Za-z]+(?:['’-][A-Za-z]+)*";
		private const string EmptyGap = "_____";
		private const string Translation = " — ";
		private const string PronunciationLead = "Читаются:";

		private static readonly Regex Token = new(
			@"(?<bracket>\[[^\]\n]*\])|(?<blank>_{2,})|(?<english>" + Word +
			@"(?:(?:[ ,.!?/·+…]|[0-9])+" + Word + @")*[.!?]*)", RegexOptions.CultureInvariant);

		private static readonly Regex Cyrillic = new("[А-Яа-яЁё]", RegexOptions.CultureInvariant);

		private static readonly Regex SentenceWithTranslation = new(
			@"(?<=[.?!»)]) (?=[A-Z][^.?!\n«]*[.?!]? — «)", RegexOptions.CultureInvariant);

		public static string Explanation(string value, LessonTextPalette palette)
		{
			string text = SentenceWithTranslation.Replace(Plain(value), "\n")
				.Replace(" " + PronunciationLead, "\n" + PronunciationLead);
			return Decorate(text, palette, null);
		}

		public static string Mixed(string value, LessonTextPalette palette)
		{
			string text = Plain(value);
			return Cyrillic.IsMatch(text)
				? Decorate(text, palette, null)
				: Token.Replace(text, match => match.Groups["blank"].Success ? Marked(match.Value, palette) : match.Value);
		}

		public static string Pattern(string value, LessonTextPalette palette, string[] focus) =>
			Decorate(Plain(value), palette, focus);

		public static string Examples(string value, LessonTextPalette palette, string[] focus) =>
			string.Join("\n", Plain(value).Split('\n').Select(line => Example(line, palette, focus)));

		public static string Gaps(GappedText text, string[] placed, int active, LessonTextPalette palette) =>
			text.Compose(Plain, index =>
			{
				string gap = "(" + (index + 1) + ") " + (placed[index] == null ? EmptyGap : "<b>" + placed[index] + "</b>");
				return index == active ? Marked(gap, palette) : Colored(gap, palette.English);
			});

		public static string FilledGaps(GappedText text) =>
			text.Compose(Plain, index => "<b>" + text.Words[index] + "</b>");

		public static string Struck(string value) => "<s>" + Plain(value) + "</s>";

		public static string Plain(string value) =>
			(value ?? string.Empty).Replace('<', '\u2039').Replace('>', '\u203A');

		private static string Example(string line, LessonTextPalette palette, string[] focus)
		{
			int split = line.IndexOf(Translation, StringComparison.Ordinal);
			if (split < 0)
				return "<size=115%>" + Decorate(line, palette, focus) + "</size>";

			return "<size=115%>" + Colored("<b>" + Focused(line.Substring(0, split), palette, focus) + "</b>", palette.English) +
				"</size>\n" +
				Colored(line.Substring(split + Translation.Length), palette.Muted);
		}

		private static string Decorate(string value, LessonTextPalette palette, string[] focus) =>
			Token.Replace(value, match =>
			{
				if (match.Groups["blank"].Success)
					return Marked(match.Value, palette);
				if (match.Groups["bracket"].Success)
					return "<size=85%>" + Colored(match.Value, palette.Muted) + "</size>";
				return Colored("<b>" + Focused(match.Value, palette, focus) + "</b>", palette.English);
			});

		private static string Focused(string value, LessonTextPalette palette, string[] focus)
		{
			if (focus == null || focus.Length == 0)
				return value;

			string alternatives = string.Join("|", focus.Where(item => !string.IsNullOrEmpty(item))
				.OrderByDescending(item => item.Length).Select(Regex.Escape));
			return alternatives.Length == 0
				? value
				: Regex.Replace(value, "(?<![A-Za-z])(?:" + alternatives + ")(?![A-Za-z])",
					match => Marked(match.Value, palette), RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
		}

		private static string Colored(string value, string color) =>
			string.IsNullOrEmpty(color) ? value : "<color=" + color + ">" + value + "</color>";

		private static string Marked(string value, LessonTextPalette palette) =>
			string.IsNullOrEmpty(palette.Mark) ? "<u>" + value + "</u>" : "<mark=" + palette.Mark + ">" + value + "</mark>";
	}
}
