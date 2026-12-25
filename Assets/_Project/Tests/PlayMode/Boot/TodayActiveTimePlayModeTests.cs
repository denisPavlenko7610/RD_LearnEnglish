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
	public sealed class TodayActiveTimePlayModeTests : BootFlowTestBase
	{
		[UnityTest]
		public IEnumerator ActiveTimeStopsWhileTheWindowIsUnfocusedOrPaused()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			var clock = new FakeClock();
			var tracker = new SessionTracker(clock);
			SetPrivateMember(view, "Clock", clock);
			SetPrivateMember(view, "Tracker", tracker);
			Press("welcomeChoose");
			Press("levelA0");
			Press("continueButton");
			if (Shown("lessonIntro"))
				Press("beginButton");

			clock.MonotonicSeconds = 30d;
			view.SendMessage("OnApplicationFocus", false);
			clock.MonotonicSeconds += 3600d;
			Assert.That(tracker.ActiveSeconds, Is.EqualTo(30d));

			view.SendMessage("OnApplicationPause", true);
			view.SendMessage("OnApplicationFocus", true);
			clock.MonotonicSeconds += 3600d;
			Assert.That(tracker.ActiveSeconds, Is.EqualTo(30d));

			view.SendMessage("OnApplicationPause", false);
			clock.MonotonicSeconds += 10d;
			Assert.That(tracker.ActiveSeconds, Is.EqualTo(40d));
			Press("homeButton");
		}
	}
}