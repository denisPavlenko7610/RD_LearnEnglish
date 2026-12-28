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
		public IEnumerator OneCompanionStaysThroughTheLessonAndMarksTheFirstMilestoneOnce()
		{
			yield return OpenHome();
			Assert.That(Root.Q<Label>("homeTalkText").text, Is.Not.Empty);
			Assert.That(Shown("homeFoxButton"), Is.Not.EqualTo(Shown("homeCharacter")));
			Assert.That(Shown("lessonCompanion"), Is.False);
			Assert.That(Root.Q("milestoneFirstStep").ClassListContains("milestone-earned"), Is.False);

			Press("continueButton");
			if (Shown("lessonIntro"))
				Press("beginButton");
			Assert.That(Shown("lessonCompanion"), Is.True);
			AssertOneCompanion();
			string story = Root.Q<Label>("companionSay").text;
			Assert.That(story, Is.Not.Empty);
			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			var session = GetPrivateMember<LessonSession>(view, "Session");
			var curriculum = GetPrivateMember<Curriculum>(view, "Curriculum");
			string theme = curriculum.UnitFor(session.Current.id).theme;
			var strings = JsonUtility.FromJson<StringTable>(Resources.Load<TextAsset>("UIStrings").text);
			var themedLines = strings.entries.Where(entry => entry.key.StartsWith($"talkTopic_{theme}_"))
				.Select(entry => entry.text);
			Assert.That(themedLines, Does.Contain(story));

			Press("companionButton");
			Assert.That(Root.Q<Label>("companionSay").text, Is.Not.EqualTo(story));
			Assert.That(session.Assisted, Is.False);
			Press("hintButton");
			Assert.That(session.Assisted, Is.True);
			PressAnswer(session.Current.answers[0]);
			yield return WaitFor(() => Shown("advanceButton"), "assisted answer feedback");
			Assert.That(Root.Q("companionFox").Q(className: "fox").ClassListContains("fox-mood-happy"), Is.True);
			Assert.That(Root.Q("companionPortrait").ClassListContains("partner-happy"), Is.True);
			AssertOneCompanion();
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
		public IEnumerator TheNextLaunchContinuesTheStoriesOfTheHost()
		{
			yield return OpenHome();
			Press("homeTalkButton");
			string first = Root.Q<Label>("homeTalkText").text;
			var settings = GetPrivateMember<SettingsSession>(
				UnityEngine.Object.FindAnyObjectByType<EverydayView>(), "SettingsSession");
			string host = Root.Q<Label>("homeTalkName").text;
			int? told = settings.ToldStory(host);
			Assert.That(told, Is.Not.Null);
			Call(UnityEngine.Object.FindAnyObjectByType<EverydayView>(), "OnApplicationFocus", false);
			yield return WaitFor(() => !settings.HasUnsavedStories && !settings.HasPendingSave, "story position saved");

			yield return DestroyOwners();
			yield return OpenHome();

			var restarted = GetPrivateMember<SettingsSession>(
				UnityEngine.Object.FindAnyObjectByType<EverydayView>(), "SettingsSession");
			Press("homeTalkButton");
			Assert.That(Root.Q<Label>("homeTalkText").text, Is.Not.EqualTo(first));
			Assert.That(restarted.ToldStory(host), Is.Not.EqualTo(told));
		}

		[UnityTest]
		public IEnumerator StoryChainAdvancesOnLaterCardsAndManualPressesLeaveItPending()
		{
			yield return OpenHome();
			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			var settings = GetPrivateMember<SettingsSession>(view, "SettingsSession");
			var session = GetPrivateMember<LessonSession>(view, "Session");
			var strings = JsonUtility.FromJson<StringTable>(Resources.Load<TextAsset>("UIStrings").text);
			foreach (string character in CompanionRotation.Hosts)
				settings.RecordToldStory(character, 23);
			Press("homeTalkButton");
			string homeHost = Root.Q<Label>("homeTalkName").text;
			Assert.That(settings.ToldStory(homeHost), Is.EqualTo(23));

			Press("continueButton");
			if (Shown("lessonIntro"))
				Press("beginButton");
			string host = Root.Q<Label>("companionName").text;
			for (int part = 24; part <= 26; part++)
			{
				string expected = strings.entries.Single(entry => entry.key == "talk" + host + "Story" + part).text;
				Assert.That(Root.Q<Label>("companionSay").text, Is.EqualTo(expected));
				Assert.That(settings.ToldStory(host), Is.EqualTo(part));
				if (part == 26)
					break;

				Press("companionButton");
				Assert.That(settings.ToldStory(host), Is.EqualTo(part));
				PressAnswer(session.Current.answers[0]);
				yield return WaitFor(() => Shown("advanceButton"), "answer feedback");
				Press("advanceButton");
				yield return WaitFor(() => !session.Answered, "next card");
			}
		}

		[UnityTest]
		public IEnumerator DialoguePartnerBecomesTheOnlyCompanion()
		{
			yield return OpenHome();
			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			var presenter = GetPrivateMember<object>(view, "CompanionPresenter");
			var session = GetPrivateMember<LessonSession>(view, "Session");
			var portrait = Root.Q("companionPortrait");
			Press("continueButton");
			if (Shown("lessonIntro"))
				Press("beginButton");

			string dialogue = session.Current.dialogue;
			string id = session.Current.id;
			try
			{
				session.Current.dialogue = "You: Hello!\n\nTom: Hi!";
				session.Current.id = "test.dialogue";
				Call(presenter, "ShowTask");
			}
			finally
			{
				session.Current.dialogue = dialogue;
				session.Current.id = id;
			}
			Assert.That(Root.Q<Label>("companionName").text, Is.EqualTo("Tom"));
			Assert.That(new[] { "partner-jun", "partner-sam", "partner-aravind", "partner-kai", "partner-timur", "partner-mark", "partner-arsen" }, Does.Contain(Portrait(portrait)));
			AssertOneCompanion();
			Call(presenter, "ReactInMission", AnswerOutcome.Correct);
			Assert.That(portrait.ClassListContains("partner-happy"), Is.True);

			Call(presenter, "ShowMission", "Robin · интервьюер");
			Assert.That(Root.Q<Label>("companionName").text, Is.EqualTo("Robin"));
			Assert.That(portrait.ClassListContains("partner-happy"), Is.False);
			Call(presenter, "ShowMission", "Sam · администратор клиники");
			Assert.That(Portrait(portrait), Is.EqualTo("partner-sam"));
			Call(presenter, "ShowMission", "A new member at a community garden");
			string caption = Root.Q<Label>("companionName").text;
			Assert.That(Portrait(portrait), Is.EqualTo("partner-" + caption.ToLowerInvariant()));
		}

		[UnityTest]
		public IEnumerator NewHostsLoadTheirOwnPortraitsAndLines()
		{
			yield return OpenHome();
			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			var presenter = GetPrivateMember<object>(view, "CompanionPresenter");
			Press("continueButton");
			if (Shown("lessonIntro"))
				Press("beginButton");
			foreach (string host in new[] { "Selma", "Hugo" })
			{
				Call(presenter, "ShowMission", host);
				yield return null;
				var portrait = Root.Q("companionPortrait");
				var art = portrait.resolvedStyle.backgroundImage;
				Assert.That(Portrait(portrait), Is.EqualTo("partner-" + host.ToLowerInvariant()));
				Assert.That(art.texture != null || art.sprite != null, Is.True, host);
				Assert.That(Root.Q<Label>("companionSay").text, Is.Not.Empty.And.Not.StartWith("talk"));
			}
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
			string[] everywhere = { "Story", "Correct", "Helped", "Wrong", "Typo", "SelfCheck", "Skip", "Hint", "Done" };
			string[] home = { "Review", "Return", "Morning", "Evening" };
			foreach (string character in CompanionRotation.Hosts)
			foreach (string moment in everywhere
				.Concat(CompanionRotation.HomeHosts.Contains(character) ? home : new string[0])
				.Concat(character == CompanionRotation.Fox ? new string[0] : new[] { "Mission" }))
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
			name.StartsWith("partner-") && !name.StartsWith("partner-mood-") &&
			name is not ("partner-portrait" or "partner-away" or "partner-happy" or "partner-worried"));

		private void AssertOneCompanion()
		{
			Assert.That(Shown("lessonCompanion"), Is.True);
			Assert.That(Shown("companionFox"), Is.Not.EqualTo(Shown("companionPortrait")));
			Assert.That(Root.Q<Label>("companionName").text, Is.Not.Empty);
		}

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
			public string text;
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
