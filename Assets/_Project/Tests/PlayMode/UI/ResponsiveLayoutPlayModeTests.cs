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
	public sealed class ResponsiveLayoutPlayModeTests : BootFlowTestBase
	{
		[UnityTest]
		public IEnumerator NarrowViewportKeepsCoreScreensWithinBounds() => VerifyViewport(600, 720, true, false);

		[UnityTest]
		public IEnumerator ShortLandscapeKeepsCoreScreensWithinBounds() => VerifyViewport(960, 540, true, true);

		[UnityTest]
		public IEnumerator DesktopLandscapeKeepsCoreScreensWithinBounds() => VerifyViewport(1280, 720, false, false);

		[UnityTest]
		public IEnumerator ProgressScreenLeavesBottomClearanceAtDesktopResolution() => VerifyProgressBottomClearance(1280, 720, false, false);

		[UnityTest]
		public IEnumerator ProgressScreenLeavesBottomClearanceAtNarrowResolution() => VerifyProgressBottomClearance(600, 720, true, false);

		[UnityTest]
		public IEnumerator ChoosingStartingLevelOpensTheCourseLesson()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("welcomeCard"));

			Press("courseStartB1");
			yield return WaitFor(() => Shown("lessonIntro") && Shown("lessonScreen"));
			Assert.That(Shown("welcomeCard"), Is.False);
		}

		private IEnumerator VerifyProgressBottomClearance(int width, int height, bool compact, bool shortLayout)
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen"));
			Root.style.width = width;
			Root.style.height = height;
			yield return WaitFor(
				() => Mathf.Abs(Root.layout.width - width) < 1 && Mathf.Abs(Root.layout.height - height) < 1 &&
					Root.ClassListContains("compact") == compact && Root.ClassListContains("short") == shortLayout
			);
			Press("mainNavProgress");
			yield return WaitFor(() => Shown("progressScreen"));

			var app = Root.Q<VisualElement>("appRoot");
			var progress = Root.Q<ScrollView>("progressScreen");
			Assert.That(app.worldBound.yMax - progress.worldBound.yMax, Is.GreaterThanOrEqualTo(24), $"{width}x{height} should leave 24px below the progress screen.");
		}

		private IEnumerator VerifyViewport(int width, int height, bool compact, bool shortLayout)
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen"));

			Root.style.width = width;
			Root.style.height = height;
			yield return WaitFor(
				() => Mathf.Abs(Root.layout.width - width) < 1 && Mathf.Abs(Root.layout.height - height) < 1 &&
					Root.ClassListContains("compact") == compact && Root.ClassListContains("short") == shortLayout,
				$"{width}x{height} viewport initializes the expected responsive layout"
			);

			var appRoot = Root.Q<VisualElement>("appRoot");
			AssertWithinRoot(appRoot, "mainNavToday");
			AssertWithinRoot(appRoot, "mainNavPractice");
			AssertWithinRoot(appRoot, "mainNavProgress");
			AssertWithinRoot(appRoot, "settingsButton");
			AssertWithinRoot(appRoot, "welcomeZero");

			Press("mainNavPractice");
			yield return WaitFor(() => Root.Q<VisualElement>("subjectTabs").worldBound.width > 0);
			AssertWithinRoot(appRoot, "subjectAll");

			Press("mainNavProgress");
			yield return WaitFor(() => Shown("progressScreen") && Root.Q<ListView>("courseRoadmapListA0").worldBound.width > 0);
			AssertWithinRoot(appRoot, "courseRoadmapListA0");
		}

		private static void AssertWithinRoot(VisualElement appRoot, string name)
		{
			var element = appRoot.Q<VisualElement>(name);
			Assert.That(element, Is.Not.Null, $"{name} exists in the authored UI.");
			Assert.That(element.worldBound.width, Is.GreaterThan(0), $"{name} has a visible layout.");
			Assert.That(element.worldBound.xMin, Is.GreaterThanOrEqualTo(appRoot.worldBound.xMin - 1), $"{name} stays inside the left edge.");
			Assert.That(element.worldBound.xMax, Is.LessThanOrEqualTo(appRoot.worldBound.xMax + 1), $"{name} stays inside the right edge.");
		}
	}
}