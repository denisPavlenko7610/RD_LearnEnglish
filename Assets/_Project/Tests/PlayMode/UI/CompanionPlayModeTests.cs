using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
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
	public sealed class CompanionPlayModeTests : BootFlowTestBase
	{
		[UnityTest]
		public IEnumerator FoxGreetsGuidesReactsAndMarksTheFirstMilestoneOnce()
		{
			yield return OpenHome();
			Assert.That(Root.Q<Label>("homeFoxSay").text, Is.Not.Empty);
			Assert.That(Shown("lessonCompanion"), Is.False);
			Assert.That(Root.Q("milestoneFirstStep").ClassListContains("milestone-earned"), Is.False);

			Press("continueButton");
			if (Shown("lessonIntro"))
				Press("beginButton");
			Assert.That(Shown("lessonCompanion"), Is.True);
			string tip = Root.Q<Label>("lessonFoxSay").text;
			Assert.That(tip, Is.Not.Empty);
			Press("lessonFoxButton");
			Assert.That(Root.Q<Label>("lessonFoxSay").text, Is.Not.EqualTo(tip));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			var session = GetPrivateMember<LessonSession>(view, "Session");
			Assert.That(session.Assisted, Is.True);
			PressAnswer(session.Current.answers[0]);
			yield return WaitFor(() => Shown("advanceButton"), "assisted answer feedback");
			Assert.That(Root.Q("lessonFox").Q(className: "fox").ClassListContains("fox-mood-happy"), Is.True);
			Assert.That(Root.Q("rewardToast").ClassListContains("reward-toast-away"), Is.True);

			Press("advanceButton");
			yield return WaitFor(() => !session.Answered && session.UsesChoices, "second choice card");
			PressAnswer(session.Current.answers[0]);
			yield return WaitFor(
				() => !Root.Q("rewardToast").ClassListContains("reward-toast-away"),
				"first milestone toast"
			);
			Assert.That(Root.Q<Label>("rewardText").text, Is.EqualTo("Первый верный ответ"));
		}

		[UnityTest]
		public IEnumerator DialogueCardShowsItsPartnerAndReactsToTheAnswer()
		{
			yield return OpenHome();
			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			var presenter = GetPrivateMember<object>(view, "PartnerPresenter");
			var portrait = Root.Q("dialoguePortrait");

			Call(presenter, "ShowDialogue", "You: Hello!\n\nTom: Hi!");
			Assert.That(Root.Q<Label>("dialoguePartnerName").text, Is.EqualTo("Tom"));
			Assert.That(Root.Q("dialoguePartner").ClassListContains("hidden"), Is.False);
			string tom = Portrait(portrait);
			Assert.That(new[] { "partner-jun", "partner-sam", "partner-aravind", "partner-kai" }, Does.Contain(tom));
			Call(presenter, "React", "dialoguePortrait", AnswerOutcome.Correct);
			Assert.That(portrait.ClassListContains("partner-happy"), Is.True);
			Assert.That(Root.Q("feedbackPartnerSay").ClassListContains("hidden"), Is.False);
			Assert.That(Root.Q<Label>("feedbackPartnerSay").text, Does.StartWith("Tom: "));
			Call(presenter, "ShowDialogue", "Anna: Good morning!");
			Assert.That(new[] { "partner-nora", "partner-rin", "partner-lilia" }, Does.Contain(Portrait(portrait)));
			Assert.That(portrait.ClassListContains("partner-happy"), Is.False);
			Call(presenter, "ShowDialogue", new object[] { null });
			Assert.That(Root.Q("dialoguePartner").ClassListContains("hidden"), Is.True);
			Call(presenter, "React", "dialoguePortrait", AnswerOutcome.Correct);
			Assert.That(Root.Q("feedbackPartnerSay").ClassListContains("hidden"), Is.True);

			Call(presenter, "ShowMission", "Robin · интервьюер");
			Assert.That(Root.Q<Label>("missionPartnerName").text, Is.EqualTo("Robin"));
			Assert.That(Root.Q<Label>("missionPartnerSay").text, Does.StartWith("Robin: "));
			Call(presenter, "ShowMission", "Sam · администратор клиники");
			Assert.That(Portrait(Root.Q("missionPortrait")), Is.EqualTo("partner-sam"));
			Call(presenter, "ShowMission", "A new member at a community garden");
			string caption = Root.Q<Label>("missionPartnerName").text;
			Assert.That(Portrait(Root.Q("missionPortrait")), Is.EqualTo("partner-" + caption.ToLowerInvariant()));
		}

		[UnityTest]
		public IEnumerator HomeCharacterSaysAnotherLineOnEachPress()
		{
			yield return OpenHome();
			var said = new System.Collections.Generic.HashSet<string>();
			for (int press = 0; press < 6; press++)
			{
				Press("homeTalkButton");
				said.Add(Root.Q<Label>("homeTalkText").text);
			}

			Assert.That(said, Has.Count.EqualTo(6));
			Assert.That(said, Has.None.StartsWith("talk"));
			Assert.That(Root.Q<Label>("homeTalkName").text, Is.Not.Empty);
		}

		[UnityTest]
		public IEnumerator EveryCharacterHasEveryAuthoredLine()
		{
			yield return OpenHome();
			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			var strings = JsonUtility.FromJson<StringTable>(Resources.Load<TextAsset>("UIStrings").text);
			var keys = strings.entries.Select(entry => entry.key).ToHashSet();
			var lines = view.GetType().Assembly.GetType("LearnEnglish.CharacterLines");
			var keyOf = lines.GetMethod("Key", BindingFlags.Static | BindingFlags.NonPublic);
			var countOf = lines.GetMethod("Count", BindingFlags.Static | BindingFlags.NonPublic);
			string[] everywhere = { "Correct", "Wrong", "Typo", "Mission" };
			string[] home = { "Home", "Review", "Return", "Morning", "Evening" };
			foreach (string character in new[] { "Nora", "Rin", "Lilia", "Jun", "Sam", "Aravind", "Kai" })
			foreach (string moment in character == "Rin" ? everywhere : everywhere.Concat(home))
			for (int turn = 0; turn < (int)countOf.Invoke(null, new object[] { moment }); turn++)
				Assert.That(keys, Does.Contain((string)keyOf.Invoke(null, new object[] { character, moment, turn })));
		}

		[UnityTest]
		public IEnumerator SoundAndMotionChoicesAreSavedAndMotionOffKeepsTheFoxStill()
		{
			yield return OpenHome();
			Press("settingsButton");
			Root.Q<Toggle>("soundsToggle").value = false;
			yield return WaitFor(() => Saved("\"soundsEnabled\":false"), "sounds choice saved");
			Root.Q<Toggle>("motionToggle").value = false;
			yield return WaitFor(() => Saved("\"motionEnabled\":false"), "motion choice saved");

			var tail = Root.Q("homeFox").Q(className: "fox-tail");
			Press("settingsDone");
			var before = tail.resolvedStyle.rotate;
			for (int frame = 0; frame < 20; frame++)
				yield return null;
			Assert.That(tail.resolvedStyle.rotate, Is.EqualTo(before));
		}

		private static void Call(object target, string method, params object[] arguments) => target.GetType()
			.GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, arguments);

		private static string Portrait(VisualElement element) => element.GetClasses().Single(name =>
			name.StartsWith("partner-") && name is not ("partner-portrait" or "partner-away" or "partner-happy"));

		private void PressAnswer(string answer) => Press(Root.Query<Button>().Where(button =>
			button.name != null && button.name.StartsWith("option") && button.text == answer).First().name);

		[System.Serializable]
		private sealed class StringTable
		{
			public StringEntry[] entries;
		}

		[System.Serializable]
		private sealed class StringEntry
		{
			public string key;
		}

		private IEnumerator OpenHome()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));
		}

		private bool Saved(string fragment)
		{
			string path = Path.Combine(_directory, "settings-v1.json");
			return File.Exists(path) && ReadSave(path).Replace(" ", string.Empty).Contains(fragment);
		}
	}
}
