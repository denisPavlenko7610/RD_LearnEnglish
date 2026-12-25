using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace LearnEnglish.PlayTests
{
#if UNITY_EDITOR
	[PrebuildSetup("LearnEnglish.Editor.PlayFromBootTestScope")]
	[PostBuildCleanup("LearnEnglish.Editor.PlayFromBootTestScope")]
#endif
	public sealed class TouchKeyboardPlayModeTests : BootFlowTestBase
	{
		private const float SimulatedKeyboardShare = 0.4f;

		[UnityTest]
		public IEnumerator AnswerFieldsTurnOffTouchKeyboardAssistance()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen"));

			foreach (string name in new[] { "answerInput", "missionAnswer", "adventureAnswer",
				"placementWritingInput" })
			{
				var field = Root.Q<TextField>(name);
				Assert.That(field.autoCorrection, Is.False, name);
				Assert.That(field.hideMobileInput, Is.True, name);
				Assert.That(field.keyboardType, Is.EqualTo(TouchScreenKeyboardType.ASCIICapable), name);
			}
		}

		[UnityTest]
		public IEnumerator PromptAndCheckStayAboveTheTouchKeyboard()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && Shown("mainNavigation"));
			PreferTyping();
			Press("mainNavPractice");
			Press("vocabularyButton");
			Root.Q<TextField>("vocabularySearch").value = "phase out";
			PressVocabularyExercise();
			yield return WaitFor(() => Shown("answerInput"));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			SetPrivateMember(view, "KeyboardArea", (Func<Rect>)(() =>
				new Rect(0, 0, Screen.width, Screen.height * SimulatedKeyboardShare)));
			Root.Q<TextField>("answerInput").Focus();
			for (int frame = 0; frame < 30; frame++)
				yield return null;

			float inset = Root.resolvedStyle.paddingBottom;
			Assert.That(inset, Is.EqualTo(Root.layout.height * SimulatedKeyboardShare).Within(2));
			float keyboardTop = Root.worldBound.yMax - inset;
			Assert.That(Root.Q("checkButton").worldBound.yMax, Is.LessThanOrEqualTo(keyboardTop + 1), "check");
			Assert.That(Root.Q("prompt").worldBound.yMin,
				Is.GreaterThanOrEqualTo(Root.Q("lessonScreen").worldBound.yMin - 1), "prompt");

			SetPrivateMember(view, "KeyboardArea", (Func<Rect>)(() => default));
			yield return null;
			yield return null;

			Assert.That(Root.resolvedStyle.paddingBottom, Is.LessThan(inset));
		}
	}
}
