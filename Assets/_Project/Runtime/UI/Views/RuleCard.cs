using System;
using LearnEnglish.Core;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal static class RuleCard
	{
		internal static void Show(VisualElement card, Unit unit, Func<string, string> text)
		{
			Show(card, unit.Explanation, unit.pattern, unit.Examples, unit.mistake, unit.focus, unit.wrong,
				unit.right, text);
		}

		internal static void ShowText(VisualElement card, string explanation, Func<string, string> text)
		{
			Show(card, explanation, string.Empty, string.Empty, string.Empty, null, string.Empty, string.Empty, text);
		}

		private static void Show(VisualElement card, string explanation, string pattern, string examples,
			string mistake, string[] focus, string wrong, string right, Func<string, string> text)
		{
			LessonText.Set(card.Q<Label>("ruleExplanation"),
				palette => LessonTextMarkup.Explanation(explanation, palette));
			SetPart(card, "rulePattern", pattern, text("rulePatternTitle"));
			LessonText.Set(card.Q<Label>("rulePattern"),
				palette => LessonTextMarkup.Pattern(pattern, palette, focus));
			SetPart(card, "ruleExamples", examples, text("ruleExamplesTitle"));
			LessonText.Set(card.Q<Label>("ruleExamples"),
				palette => LessonTextMarkup.Examples(examples, palette, focus));
			SetPart(card, "ruleMistake", mistake, text("ruleMistakeTitle"));
			LessonText.Set(card.Q<Label>("ruleMistake"), palette => LessonTextMarkup.Mixed(mistake, palette));
			SetPair(card, "ruleWrong", wrong, text("ruleWrong"), LessonTextMarkup.Struck(wrong));
			SetPair(card, "ruleRight", right, text("ruleRight"), LessonTextMarkup.Plain(right));
		}

		private static void SetPart(VisualElement card, string name, string value, string title)
		{
			card.Q<Label>(name + "Title").text = title;
			card.Q(name + "Part").EnableInClassList(EverydayView.Hidden, string.IsNullOrEmpty(value));
		}

		private static void SetPair(VisualElement card, string name, string value, string title, string markup)
		{
			var label = card.Q<Label>(name);
			label.text = string.IsNullOrEmpty(value) ? string.Empty : title + " " + markup;
			label.EnableInClassList(EverydayView.Hidden, string.IsNullOrEmpty(value));
		}
	}
}
