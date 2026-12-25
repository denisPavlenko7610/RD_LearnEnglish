using System;
using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal static class LessonText
	{
		private static readonly CustomStyleProperty<Color> English = new("--lesson-english");
		private static readonly CustomStyleProperty<Color> Muted = new("--lesson-muted");
		private static readonly CustomStyleProperty<Color> Mark = new("--lesson-mark");

		private const string StyleClass = "lesson-text";
		private const float MarkOpacity = 0.28f;

		internal static void Set(Label label, Func<LessonTextPalette, string> format)
		{
			label.userData = format;
			label.AddToClassList(StyleClass);
			label.RegisterCallback<CustomStyleResolvedEvent>(Refresh);
			Apply(label);
		}

		private static void Refresh(CustomStyleResolvedEvent styles) => Apply((Label)styles.currentTarget);

		private static void Apply(Label label)
		{
			if (label.userData is Func<LessonTextPalette, string> format)
				label.text = format(new LessonTextPalette(Hex(label, English, 1f), Hex(label, Muted, 1f),
					Hex(label, Mark, MarkOpacity)));
		}

		private static string Hex(VisualElement element, CustomStyleProperty<Color> property, float opacity)
		{
			if (!element.customStyle.TryGetValue(property, out var color))
				return string.Empty;

			color.a *= opacity;
			return "#" + ColorUtility.ToHtmlStringRGBA(color);
		}
	}
}
