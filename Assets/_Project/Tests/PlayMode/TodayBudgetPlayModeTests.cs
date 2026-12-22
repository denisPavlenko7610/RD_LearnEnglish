using System.Collections;
using System.IO;
using LearnEnglish.Core;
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
	public sealed class TodayBudgetPlayModeTests : BootFlowTestBase
	{
		[UnityTest]
		public IEnumerator FiveMinuteTodayBudgetAllowsCurrentStepThenOffersExitAfterSaving()
		{
			yield return VerifyTodayBudgetAllowsCurrentStepThenOffersExitAfterSaving(5);
		}

		[UnityTest]
		public IEnumerator TenMinuteTodayBudgetAllowsCurrentStepThenOffersExitAfterSaving()
		{
			yield return VerifyTodayBudgetAllowsCurrentStepThenOffersExitAfterSaving(10);
		}

		[UnityTest]
		public IEnumerator FifteenMinuteTodayBudgetAllowsCurrentStepThenOffersExitAfterSaving()
		{
			yield return VerifyTodayBudgetAllowsCurrentStepThenOffersExitAfterSaving(15);
		}

		private IEnumerator VerifyTodayBudgetAllowsCurrentStepThenOffersExitAfterSaving(int budgetMinutes)
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			var clock = new FakeClock();
			SetPrivateMember(view, "Clock", clock);
			SetPrivateMember(view, "Budget", new SessionBudget(clock));
			Press("welcomeChoose");
			Press("levelA0");
			Press("time" + budgetMinutes);
			Press("continueButton");
			if (Shown("lessonIntro"))
				Press("beginButton");

			clock.MonotonicSeconds = budgetMinutes * 60d + 1d;
			Assert.That(Shown("exerciseBody"), Is.True);
			Assert.That(Shown("skipButton"), Is.True);
			Press("skipButton");
			yield return WaitFor(() => Shown("advanceButton"));

			string savePath = Path.Combine(_directory, ProfileRepository.Slot + ".json");
			var saved = JsonUtility.FromJson<ProfileDocument>(File.ReadAllText(savePath));
			Assert.That(saved.attempts, Is.Zero);
			Assert.That(saved.checkpoint, Is.Not.Null);
			Assert.That(saved.checkpoint.plan.steps.Length, Is.GreaterThan(1));
			Assert.That(saved.checkpoint.cursor, Is.EqualTo(1));
			Assert.That(saved.checkpoint.outcomes[0].skipped, Is.True);

			Press("advanceButton");
			Assert.That(Shown("lessonDone"), Is.True);
			Assert.That(Root.Q<Label>("doneTitle").text, Is.EqualTo("Здесь можно остановиться"));
			Assert.That(Root.Q<Label>("doneNote").text, Does.Contain("Прогресс сохранён."));
			Assert.That(Root.Q<Button>("doneContinue").text, Is.EqualTo("Продолжить занятие"));
			Assert.That(Root.Q<Button>("doneHome").text, Is.EqualTo("На главную"));

			Press("doneContinue");
			Assert.That(Root.Q<Label>("lessonStep").text, Does.StartWith("Шаг 2 из "));
			Press("homeButton");
			Assert.That(Shown("homeScreen"), Is.True);
			yield return DestroyOwners();

			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));
			Press("continueButton");
			Assert.That(Shown("lessonScreen"), Is.True);
			Assert.That(Root.Q<Label>("lessonStep").text, Does.StartWith("Шаг 2 из "));
			Press("homeButton");
		}
	}
}