using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace LearnEnglish.Core
{
	public static class AnswerMatcher
	{
		public static string Normalize(string value) => Regex.Replace(
			NormalizeApostrophes((value ?? string.Empty).Normalize(NormalizationForm.FormC)).Trim(), @"\s+", " ")
			.TrimEnd('.', '!', '?').TrimEnd().ToLowerInvariant();

		private static string NormalizeApostrophes(string value) => value
			.Replace('\u2018', '\'')
			.Replace('\u2019', '\'')
			.Replace('\u02BC', '\'')
			.Replace('\uFF07', '\'');

		public static string Word(string value) => Regex.Replace(
			NormalizeApostrophes(value ?? string.Empty), @"^[^\p{L}\p{N}']+|[^\p{L}\p{N}']+$", string.Empty)
			.ToLowerInvariant();

		public static string[] Words(string value) => (value ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries)
			.Select(Word).Where(x => x.Length > 0).ToArray();

		public static bool Matches(string value, string[] answers) =>
			!string.IsNullOrWhiteSpace(value) && answers.Any(x => Normalize(x) == Normalize(value));
	}
}
