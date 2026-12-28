using System.Collections;
using System.Collections.Generic;
using System.IO;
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
	public sealed class TextScalePlayModeTests : BootFlowTestBase
	{
		[UnityTest]
		public IEnumerator TextScaleSwitchesLiveAndSurvivesRestart()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen"));
			var app = Root.Q("appRoot");
			Assert.That(app.ClassListContains("text-100"), Is.True);
			Press("settingsButton");
			var title = Root.Q<Label>("textScaleTitle");
			yield return WaitFor(() => title.resolvedStyle.fontSize > 0);
			float normal = title.resolvedStyle.fontSize;
			Press("textScale130");
			yield return WaitFor(() => title.resolvedStyle.fontSize > normal * 1.2f, "text grows");
			Assert.That(app.ClassListContains("text-100"), Is.False);
			Assert.That(Root.Q<Button>("textScale130").ClassListContains("selected"), Is.True);
			string path = Path.Combine(_directory, "settings-v1.json");
			yield return WaitFor(() => File.Exists(path) && ReadSave(path).Contains("130"));
			yield return DestroyOwners();

			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen"));
			Assert.That(Root.Q("appRoot").ClassListContains("text-130"), Is.True);
		}

		[UnityTest]
		public IEnumerator LargestTextFitsNarrowViewport() => VerifyFit(600, 720);

		[UnityTest]
		public IEnumerator LargestTextFitsShortViewport() => VerifyFit(960, 540);

		private IEnumerator VerifyFit(int width, int height)
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen"));
			Root.style.width = width;
			Root.style.height = height;
			Press("settingsButton");
			Press("textScale130");
			var failures = new List<string>();
			yield return Collect("settingsScreen", failures);
			Press("settingsDone");
			yield return Collect("homeScreen", failures);
			Press("mainNavPractice");
			yield return Collect("practice", failures);
			Press("mainNavProgress");
			yield return Collect("progressScreen", failures);
			Press("mainNavPractice");
			Press("pictureVocabularyButton");
			yield return Collect("pictures", failures);
			Press("vocabularyBack");
			Press("vocabularyButton");
			yield return Collect("dictionary", failures);
			Press("vocabularyBack");
			Press("personalVocabularyButton");
			yield return Collect("myWords", failures);
			Press("personalVocabularyBack");
			Press("mainNavToday");
			Press("continueButton");
			yield return WaitFor(() => Shown("lessonScreen"));
			yield return Collect("lesson", failures);
			Assert.That(failures, Is.Empty, string.Join("\n", failures));
		}

		private IEnumerator Collect(string screen, List<string> failures)
		{
			for (int frame = 0; frame < 20; frame++)
				yield return null;

			var bounds = Root.Q("appRoot").worldBound;
			Root.Q("appRoot").Query<TextElement>().ForEach(element =>
			{
				if (string.IsNullOrWhiteSpace(element.text) || !Visible(element))
					return;

				var box = element.worldBound;
				var content = element.contentRect;
				bool wraps = element.resolvedStyle.whiteSpace == WhiteSpace.Normal;
				Vector2 size = element.MeasureTextSize(element.text, wraps ? content.width : 0,
					wraps ? VisualElement.MeasureMode.Exactly : VisualElement.MeasureMode.Undefined, 0,
					VisualElement.MeasureMode.Undefined);
				if (box.xMin < bounds.xMin - 1 || box.xMax > bounds.xMax + 1 || size.x > element.layout.width + 1 ||
					size.y > element.layout.height + 1)
					failures.Add(screen + " " + element.name + " \"" + element.text + "\" text " + size + " box " +
						element.layout.size + " x " + box.xMin + ".." + box.xMax);
			});
		}

		private static bool Visible(VisualElement element)
		{
			for (var current = element; current != null; current = current.parent)
			{
				if (current.resolvedStyle.display == DisplayStyle.None ||
					current.resolvedStyle.visibility == Visibility.Hidden)
					return false;
			}

			return element.layout.width > 0;
		}
	}
}
