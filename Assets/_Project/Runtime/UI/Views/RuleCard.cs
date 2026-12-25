using System;
using LearnEnglish.Core;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal static class RuleCard
	{
		internal static void Show(VisualElement card, Unit unit, Func<string, string> text)
		{
			Show(card, unit.Explanation, unit.pattern, unit.Examples, unit.mistake, text);
		}

		internal static void ShowText(VisualElement card, string explanation, Func<string, string> text)
		{
			Show(card, explanation, string.Empty, string.Empty, string.Empty, text);
		}

		private static void Show(VisualElement card, string explanation, string pattern, string examples,
			string mistake, Func<string, string> text)
		{
			card.Q<Label>("ruleExplanation").text = explanation;
			SetPart(card, "rulePattern", pattern, text("rulePatternTitle"));
			SetPart(card, "ruleExamples", examples, text("ruleExamplesTitle"));
			SetPart(card, "ruleMistake", mistake, text("ruleMistakeTitle"));
		}

		private static void SetPart(VisualElement card, string name, string value, string title)
		{
			card.Q<Label>(name).text = value ?? string.Empty;
			card.Q<Label>(name + "Title").text = title;
			card.Q(name + "Part").EnableInClassList(EverydayView.Hidden, string.IsNullOrEmpty(value));
		}
	}
}
