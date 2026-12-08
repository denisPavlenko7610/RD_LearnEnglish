using System;
using System.Collections;
using System.IO;
using System.Linq;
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
	public sealed class BootFlowTests
	{
		private string _directory;
		private VisualElement Root => UnityEngine.Object.FindAnyObjectByType<EverydayView>()
			?.GetComponent<UIDocument>().rootVisualElement;

		[SetUp]
		public void SetUp()
		{
			Assert.That(
				UnityEngine.Object.FindAnyObjectByType<EnglishBootstrap>(),
				Is.Null,
				"Disable Play-from-Boot for test execution; refusing to touch an existing profile."
			);
			_directory = Path.GetFullPath(Path.Combine("TestResults", "play-saves", Guid.NewGuid().ToString("N")));
			SceneManager.sceneLoaded += IsolateSave;
		}

		private void IsolateSave(Scene scene, LoadSceneMode mode)
		{
			if (scene.name != "Boot")
				return;

			var boot = UnityEngine.Object.FindAnyObjectByType<EnglishBootstrap>();
			Assert.That(boot, Is.Not.Null);
			JsonUtility.FromJsonOverwrite(
				JsonUtility.ToJson(new SaveOverride { _saveDirectoryOverride = _directory }),
				boot
			);
		}

		[UnityTearDown]
		public IEnumerator TearDown()
		{
			SceneManager.sceneLoaded -= IsolateSave;
			yield return DestroyOwners();
		}

		private static IEnumerator WaitFor(Func<bool> condition)
		{
			float deadline = Time.realtimeSinceStartup + 25;
			while (!condition())
			{
				Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline), "Boot/UI operation timed out.");
				yield return null;
			}
		}

		private static IEnumerator DestroyOwners()
		{
			foreach (var view in UnityEngine.Object.FindObjectsByType<EverydayView>())
				UnityEngine.Object.Destroy(view.gameObject);
			yield return null;

			foreach (var boot in UnityEngine.Object.FindObjectsByType<EnglishBootstrap>())
				UnityEngine.Object.Destroy(boot.gameObject);
			yield return null;
		}

		private bool Shown(string name) => Root?.Q(name) != null && !Root.Q(name).ClassListContains("hidden");

		private void Press(string name)
		{
			var button = Root.Q<Button>(name);
			Assert.That(button, Is.Not.Null);
			Assert.That(button.enabledInHierarchy, Is.True);
			using var submit = NavigationSubmitEvent.GetPooled();
			submit.target = button;
			button.SendEvent(submit);
		}

		[UnityTest]
		public IEnumerator FirstLaunchWelcomeStartsFromZeroAndIsNotShownAgain()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Assert.That(Shown("welcomeCard"), Is.True);
			Press("welcomeZero");
			Assert.That(Shown("lessonScreen"), Is.True);
			Assert.That(Root.Q<Label>("lessonLevel").text, Is.EqualTo("Старт"));
			yield return WaitFor(() => File.Exists(Path.Combine(_directory, "settings-v1.json")));
			yield return DestroyOwners();

			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Assert.That(Shown("welcomeCard"), Is.False);
		}

		[UnityTest]
		public IEnumerator ThemeChipFiltersTopicsAndMovesToTheNearestLevelWithContent()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Assert.That(Shown("subjectNote"), Is.False);
			var techCard = Root.Q<Button>("subjectTech");
			Assert.That(techCard.Q<Label>(className: "subject-name").text, Is.Not.Empty);
			Assert.That(techCard.Q<Label>(className: "subject-rung").text, Is.EqualTo("A2"));
			Assert.That(techCard.Q<Label>(className: "subject-evidence").text, Does.Contain(" 0 "));
			Assert.That(Root.Q<Button>("subjectPeople").Q<Label>(className: "subject-rung").text, Is.EqualTo("Старт"));
			Press("subjectTech");
			var tech = curriculum.units.First(x => x.theme == "tech");
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(tech.title));
			Assert.That(Shown("subjectNote"), Is.True);
			Assert.That(Root.Q<Button>("levelA1").ClassListContains("empty"), Is.True);
			Assert.That(Root.Q<Button>("levelA2").ClassListContains("empty"), Is.False);
			Press("levelA1");
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(tech.title));
			Press("subjectAll");
			Assert.That(Shown("subjectNote"), Is.False);
			Assert.That(Root.Q<Button>("levelA1").ClassListContains("empty"), Is.False);
			Assert.That(Shown("ladder"), Is.False);
		}

		[UnityTest]
		public IEnumerator NextUnitStaysWithinTheSelectedTheme()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var siblings = curriculum.units
				.GroupBy(x => new { x.theme, x.level })
				.First(x => x.Count() > 1)
				.ToArray();
			string subject = char.ToUpperInvariant(siblings[0].theme[0]) + siblings[0].theme.Substring(1);
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Press("subject" + subject);
			Press("level" + siblings[0].level);
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(siblings[0].title));
			Press("nextUnit");
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(siblings[1].title));
			Assert.That(Shown("subjectNote"), Is.True);
		}

		[UnityTest]
		public IEnumerator ThemeLadderListsEveryUnitOfTheChosenThemeAndSelectsOne()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Assert.That(Shown("ladder"), Is.False);
			Press("subjectWork");
			Assert.That(Shown("ladder"), Is.True);
			var units = curriculum.units.Where(x => x.theme == "work").ToArray();
			var rows = Enumerable.Range(0, 32).Select(i => Root.Q<Button>("ladderRow" + i.ToString("00"))).ToArray();
			var listed = rows.Take(units.Length).ToArray();
			Assert.That(rows.Count(x => !x.ClassListContains("hidden")), Is.EqualTo(units.Length));
			Assert.That(listed[0].Q<Label>(className: "ladder-title").text, Is.EqualTo(units[0].title));
			Assert.That(listed[0].Q<Label>(className: "ladder-level").text, Is.EqualTo(units[0].level));
			Assert.That(listed[0].ClassListContains("selected"), Is.True);
			Assert.That(listed.Count(x => !x.Q<Label>(className: "ladder-tag").ClassListContains("hidden")), Is.EqualTo(1));
			Assert.That(listed[0].Q<Label>(className: "ladder-tag").ClassListContains("hidden"), Is.False);
			Assert.That(
				listed.Count(x => x.Q<Label>(className: "ladder-level").text != string.Empty),
				Is.EqualTo(units.Select(x => x.level).Distinct().Count())
			);

			int last = units.Length - 1;
			Press("ladderRow" + last.ToString("00"));
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(units[last].title));
			Assert.That(listed[last].ClassListContains("selected"), Is.True);
			Assert.That(listed[0].ClassListContains("selected"), Is.False);
			Press("filterWords");
			Assert.That(Shown("ladder"), Is.False);
		}

		[UnityTest]
		public IEnumerator PlacementRecommendsALevelStartsThereAndWritesNoProgress()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Assert.That(Shown("welcomeFind"), Is.True);
			Press("welcomeFind");
			Assert.That(Shown("placementScreen"), Is.True);
			Assert.That(Shown("homeScreen"), Is.False);
			foreach (var item in curriculum.placement)
			{
				Assert.That(Shown("placementQuestion"), Is.True);
				Assert.That(Root.Q<Label>("placementText").text, Is.EqualTo(item.text));
				Press(Enumerable.Range(0, 4).Select(x => "place" + x).First(x => Root.Q<Button>(x).text == item.answer));
			}
			Assert.That(Shown("placementResult"), Is.True);
			Assert.That(Shown("placementQuestion"), Is.False);
			Press("placementStart");
			Assert.That(Shown("lessonScreen"), Is.True);
			Assert.That(Root.Q<Label>("lessonLevel").text, Is.EqualTo("B2"));
		}

		[UnityTest]
		public IEnumerator PlacementWithNoAnswersRecommendsStartAndLeavingKeepsTheWelcome()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Press("welcomeFind");
			Press("placeUnknown");
			Press("placeUnknown");
			Assert.That(Shown("placementResult"), Is.True);
			StringAssert.Contains("Старт", Root.Q<Label>("placementResultTitle").text);
			Press("placementAgain");
			Assert.That(Shown("placementQuestion"), Is.True);
			Press("placeLeave");
			Assert.That(Shown("homeScreen"), Is.True);
			Assert.That(Shown("placementScreen"), Is.False);
			Assert.That(Shown("welcomeCard"), Is.True);
		}

		[UnityTest]
		public IEnumerator TimeChoiceIsMarkedAndJustContinueIsTheDefault()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Assert.That(Root.Q<Button>("timeFree").ClassListContains("selected"), Is.True);
			Press("time10");
			Assert.That(Root.Q<Button>("time10").ClassListContains("selected"), Is.True);
			Assert.That(Root.Q<Button>("timeFree").ClassListContains("selected"), Is.False);
			Press("timeFree");
			Assert.That(Root.Q<Button>("time10").ClassListContains("selected"), Is.False);
			Assert.That(Root.Q<Button>("timeFree").ClassListContains("selected"), Is.True);
		}

		[UnityTest]
		public IEnumerator BootExplanationAnswerHintPersistenceAndRestart()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var resumeUnit = curriculum.units.First(x => x.level == "A1");
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Assert.That(Root.Q<Label>("topicRule").text.Length, Is.GreaterThan(50));
			Press("levelA1");
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(resumeUnit.title));
			Press("startButton");
			Assert.That(Shown("lessonIntro"), Is.True);
			Assert.That(Shown("exerciseBody"), Is.False);
			Press("beginButton");
			Assert.That(Shown("choices"), Is.True);
			var wrong = Enumerable.Range(0, 4).Select(i => Root.Q<Button>("option" + i)).First(x => x.text != "am");
			Press(wrong.name);
			yield return WaitFor(() => Shown("advanceButton"));

			Assert.That(Root.Q("answerControls").enabledSelf, Is.False);
			Assert.That(Root.Q<Label>("explanation").text.Length, Is.GreaterThan(10));
			Assert.That(File.Exists(Path.Combine(_directory, "adult-english-v1.json")), Is.True);
			Press("advanceButton");
			Press("hintButton");
			Assert.That(Shown("reference"), Is.True);
			Assert.That(Root.Q<Label>("assistedStatus").text, Is.Not.Empty);
			Root.Q<TextField>("answerInput").value = "is";
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			var saved = JsonUtility.FromJson<Profile>(
				File.ReadAllText(Path.Combine(_directory, "adult-english-v1.json"))
			);
			Assert.That(saved.attempts, Is.EqualTo(2));
			Assert.That(saved.lastUnit, Is.EqualTo(resumeUnit.id));
			Assert.That(saved.items.Single(x => x.id.EndsWith(".01")).failed, Is.True);
			Assert.That(saved.items.Single(x => x.id.EndsWith(".02")).successes, Is.Zero);
			yield return DestroyOwners();

			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && Root.Q<Label>("statSeen").text == "2");

			Assert.That(
				UnityEngine.Object.FindObjectsByType<EnglishBootstrap>().Length,
				Is.EqualTo(1)
			);
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(resumeUnit.title));
			Press("continueButton");
			Assert.That(Shown("lessonIntro"), Is.True);
			Assert.That(Root.Q<Label>("introRule").text, Is.EqualTo(resumeUnit.rule));
		}

		[UnityTest]
		public IEnumerator DialogueIsReadableBeforeAnswerAndSavesAGuidedChoice()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var unit = curriculum.units.Single(x => x.id == "a1.introductions");
			var profile = new Profile();
			foreach (var card in unit.exercises.Where(x => !x.IsDialogue))
			{
				profile = LearningPolicy.Record(profile, unit.id, card, true, false, DateTime.UtcNow);
			}
			Directory.CreateDirectory(_directory);
			string path = Path.Combine(_directory, "adult-english-v1.json");
			File.WriteAllText(path, JsonUtility.ToJson(profile));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Press("startButton");
			Press("beginButton");
			Assert.That(Shown("dialogueText"), Is.True);
			Assert.That(Root.Q<Label>("dialogueText").text, Does.Contain("Maya:"));
			Assert.That(Shown("feedback"), Is.False);
			Assert.That(Shown("choices"), Is.True);
			Assert.That(Shown("answerInput"), Is.False);
			var support = Enumerable.Range(0, 4).Select(i => Root.Q<Button>("option" + i)).Single(x => x.text == "support");
			Press(support.name);
			yield return WaitFor(() => Shown("advanceButton"));

			Assert.That(Root.Q<Label>("explanation").text, Does.Contain("службе поддержки"));
			var saved = JsonUtility.FromJson<Profile>(File.ReadAllText(path));
			var dialogue = saved.items.Single(x => x.id.Contains(".dialogue."));
			Assert.That(dialogue.successes, Is.EqualTo(1));
			Assert.That(dialogue.recalls, Is.Zero);
		}

		private Exercise PrepareMatchingCard()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var unit = curriculum.units.Single(x => x.id == "a1.introductions");
			var matching = unit.exercises.Single(x => x.HasPairs);
			var profile = new Profile();
			foreach (var card in unit.exercises.Where(x => x != matching))
			{
				profile = LearningPolicy.Record(profile, unit.id, card, true, false, DateTime.UtcNow);
			}
			Directory.CreateDirectory(_directory);
			File.WriteAllText(Path.Combine(_directory, "adult-english-v1.json"), JsonUtility.ToJson(profile));
			return matching;
		}

		private Button PairLeft(int index) => Root.Q<Button>("pairLeft" + index);

		private Button PairRight(Exercise matching, string meaning) =>
			Enumerable.Range(0, matching.pairs.Length).Select(i => Root.Q<Button>("pairRight" + i))
				.Single(x => x.text == meaning);

		[UnityTest]
		public IEnumerator MatchingPairsLockEachRightPairAndSaveOneGuidedAttempt()
		{
			var matching = PrepareMatchingCard();
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Press("startButton");
			Press("beginButton");
			Assert.That(Shown("pairs"), Is.True);
			Assert.That(Shown("choices"), Is.False);
			Assert.That(Shown("answerInput"), Is.False);
			Assert.That(Shown("checkButton"), Is.False);
			Assert.That(Shown("context"), Is.False);
			Assert.That(PairLeft(0).text, Is.EqualTo(matching.pairs[0].left));
			for (int i = 0; i < matching.pairs.Length; i++)
			{
				Press(PairLeft(i).name);
				Assert.That(PairLeft(i).ClassListContains("selected"), Is.True);
				Press(PairRight(matching, matching.pairs[i].right).name);
				Assert.That(PairLeft(i).enabledSelf, Is.False);
				Assert.That(PairLeft(i).ClassListContains("pair-matched"), Is.True);
			}
			yield return WaitFor(() => Shown("advanceButton"));

			Assert.That(Root.Q("feedback").ClassListContains("incorrect"), Is.False);
			Assert.That(Shown("expectedAnswer"), Is.False);
			var saved = JsonUtility.FromJson<Profile>(File.ReadAllText(Path.Combine(_directory, "adult-english-v1.json")))
				.items.Single(x => x.id == matching.id);
			Assert.That(saved.successes, Is.EqualTo(1));
			Assert.That(saved.recalls, Is.Zero);
		}

		[UnityTest]
		public IEnumerator AWrongPairIsMarkedCountedAndSavedAsAMistake()
		{
			var matching = PrepareMatchingCard();
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Press("startButton");
			Press("beginButton");
			Press(PairLeft(0).name);
			Press(PairRight(matching, matching.pairs[1].right).name);
			Assert.That(PairLeft(0).ClassListContains("pair-wrong"), Is.True);
			Assert.That(PairLeft(0).enabledSelf, Is.True);
			Assert.That(PairLeft(0).ClassListContains("selected"), Is.False);
			Assert.That(Shown("advanceButton"), Is.False);
			for (int i = 0; i < matching.pairs.Length; i++)
			{
				Press(PairLeft(i).name);
				Press(PairRight(matching, matching.pairs[i].right).name);
			}
			yield return WaitFor(() => Shown("advanceButton"));

			Assert.That(Root.Q("feedback").ClassListContains("incorrect"), Is.True);
			var saved = JsonUtility.FromJson<Profile>(File.ReadAllText(Path.Combine(_directory, "adult-english-v1.json")))
				.items.Single(x => x.id == matching.id);
			Assert.That(saved.failed, Is.True);
			Assert.That(saved.successes, Is.Zero);
		}

		[UnityTest]
		public IEnumerator WordFilterAndAssemblyUndoSaveGuidedAttempt()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var unit = curriculum.units.Single(x => x.id == "a2.word-choice");
			var cardToAssemble = unit.exercises.Single(x => x.id == "a2.word-choice.04");
			var profile = new Profile();
			foreach (var card in unit.exercises.Where(x => !x.HasTokens))
			{
				profile = LearningPolicy.Record(profile, unit.id, card, true, false, DateTime.UtcNow);
			}
			Directory.CreateDirectory(_directory);
			string path = Path.Combine(_directory, "adult-english-v1.json");
			File.WriteAllText(path, JsonUtility.ToJson(profile));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Press("filterPhrasal");
			Assert.That(
				Root.Q<Label>("topicTitle").text,
				Is.EqualTo(curriculum.units.First(x => x.track == Unit.PhrasalTrack).title)
			);
			Assert.That(Shown("levelTabs"), Is.False);
			Assert.That(Root.Q("topicPreview").ClassListContains("topic-phrasal"), Is.True);
			Assert.That(Shown("topicRule"), Is.False);
			Press("previewRule");
			Assert.That(Shown("topicRule"), Is.True);
			Press("filterWords");
			int wordIndex = Array.IndexOf(curriculum.units.Where(x => x.track == Unit.WordTrack).ToArray(), unit);
			for (int i = 0; i < wordIndex; i++)
			{
				Press("nextUnit");
			}
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(unit.title));
			Assert.That(Root.Q("topicPreview").ClassListContains("topic-words"), Is.True);
			Assert.That(Shown("topicRule"), Is.False);
			Assert.That(Root.Q<ProgressBar>("topicMeter").value, Is.EqualTo(profile.items.Count));
			Press("startButton");
			Press("beginButton");
			Assert.That(Shown("assembly"), Is.True);
			Assert.That(Shown("answerInput"), Is.False);
			Assert.That(Root.Q<Button>("checkButton").enabledSelf, Is.False);
			Button Word(string value) => Enumerable.Range(0, cardToAssemble.tokens.Length)
				.Select(i => Root.Q<Button>("token" + i)).Single(x => x.text == value);

			Press(Word("trying").name);
			Assert.That(Word("trying").enabledSelf, Is.False);
			Press("assemblyUndo");
			Assert.That(Word("trying").enabledSelf, Is.True);
			foreach (string token in cardToAssemble.tokens)
			{
				Press(Word(token).name);
			}
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			var saved = JsonUtility.FromJson<Profile>(File.ReadAllText(path)).items
				.Single(x => x.id == cardToAssemble.id);
			Assert.That(saved.successes, Is.EqualTo(1));
			Assert.That(saved.recalls, Is.Zero);
		}

		[UnityTest]
		public IEnumerator BusScenarioMovesFromRecognitionToIndependentRecall()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var unit = curriculum.units.Single(x => x.id == "a1.bus-stop");
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Press("levelA1");
			int topicIndex = Array.IndexOf(curriculum.units.Where(x => x.level == unit.level).ToArray(), unit);
			for (int i = 0; i < topicIndex; i++)
				Press("nextUnit");
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(unit.title));
			var speaker = new UnavailableWordSpeech();
			UnityEngine.Object.FindAnyObjectByType<EverydayView>().ConfigureWordSpeech(speaker);
			Press("startButton");
			Assert.That(Root.Q<Label>("introRule").text, Does.Contain("Get off"));
			Assert.That(Shown("modelPractice"), Is.True);
			Assert.That(Root.Q<Button>("playRecording").enabledSelf, Is.False);
			Press("speakModel");
			Assert.That(speaker.Term, Is.EqualTo(unit.modelPhrase));
			Press("beginButton");

			Assert.That(Shown("choices"), Is.True);
			var option = Enumerable.Range(0, 4).Select(i => Root.Q<Button>("option" + i)).Single(x => x.text == "go");
			Press(option.name);
			yield return WaitFor(() => Shown("advanceButton"));

			Press("advanceButton");

			Assert.That(Shown("assembly"), Is.True);
			var assembly = unit.exercises.First(x => x.HasTokens);
			Assert.That(assembly.HasDistractors, Is.True);
			Button[] buttons = Enumerable.Range(0, assembly.tokens.Length + assembly.distractors.Length)
				.Select(i => Root.Q<Button>("token" + i)).ToArray();
			Assert.That(buttons.Select(x => x.text), Is.SupersetOf(assembly.distractors));
			foreach (string token in assembly.tokens)
				Press(buttons.Single(x => x.text == token).name);
			Assert.That(buttons.Where(x => assembly.distractors.Contains(x.text)).All(x => !x.enabledSelf), Is.True);
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			Press("advanceButton");

			foreach (string answer in new[]
				{ "off", "next", "6", "I will get off at the next stop.", "8", "I'll take bus 7" })
			{
				bool choice = answer is "next" or "6";
				Assert.That(Shown("choices"), Is.EqualTo(choice));
				Assert.That(Shown("answerInput"), Is.EqualTo(!choice));
				Assert.That(Shown("dialogueText"), Is.EqualTo(answer == "next"));
				if (answer == "8")
				{
					Assert.That(Shown("sourceTranscript"), Is.False);
					Assert.That(Root.Q<Button>("speakSource").text, Is.EqualTo("Послушать онлайн"));
					Press("speakSource");
					yield return WaitFor(() => Root.Q<Label>("sourceStatus").text.Contains("подключения"));

					Assert.That(speaker.Term, Is.EqualTo(unit.exercises[6].speechText));
					Assert.That(Root.Q<Button>("speakSource").enabledSelf, Is.True);
					Assert.That(Shown("sourceTranscript"), Is.False);
				}
				if (choice)
					Press(Enumerable.Range(0, 4).Select(i => Root.Q<Button>("option" + i)).Single(x => x.text == answer).name);
				else
				{
					Root.Q<TextField>("answerInput").value = answer;
					Press("checkButton");
				}
				yield return WaitFor(() => Shown("advanceButton"));

				Press("advanceButton");
			}

			string path = Path.Combine(_directory, "adult-english-v1.json");
			var saved = JsonUtility.FromJson<Profile>(File.ReadAllText(path));
			Assert.That(saved.items.Count(x => x.successes == 1), Is.EqualTo(8));
			Assert.That(saved.items.Count(x => x.recalls == 1), Is.EqualTo(4));
			Assert.That(saved.items.Single(x => x.id == "a1.bus-stop.06").recalls, Is.EqualTo(1));
			Assert.That(Shown("choices"), Is.False);
			Assert.That(Shown("assembly"), Is.False);
			Assert.That(Shown("answerInput"), Is.True);
		}

		[UnityTest]
		public IEnumerator OfflineBuildWithoutWordSpeechReportsUnavailableWithoutBlockingRecall()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			const string exerciseId = "a1.bus-stop.25";
			var unit = curriculum.UnitFor(exerciseId);
			var exercise = unit.exercises.Single(card => card.id == exerciseId);
			Assert.That(exercise.HasRecording, Is.False);
			var profile = new Profile();
			DateTime now = DateTime.UtcNow;
			foreach (var card in unit.exercises.Where(card => card.id != exerciseId))
				profile = LearningPolicy.Record(profile, unit.id, card, true, false, now);

			Directory.CreateDirectory(_directory);
			string path = Path.Combine(_directory, "adult-english-v1.json");
			File.WriteAllText(path, JsonUtility.ToJson(profile));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			typeof(EverydayView).GetField(
				"_wordSpeech",
				System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic
			).SetValue(view, null);
			Press("continueButton");
			Press("beginButton");

			Assert.That(Shown("sourcePractice"), Is.True);
			Assert.That(Shown("speakSource"), Is.False);
			Assert.That(Shown("showSource"), Is.True);
			Assert.That(Shown("sourceTranscript"), Is.False);
			Assert.That(Root.Q<Label>("sourceStatus").text, Does.Contain("недоступна"));
			Assert.That(Root.Q<Label>("assistedStatus").text, Is.Empty);

			Root.Q<TextField>("answerInput").value = "River Road";
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			var saved = JsonUtility.FromJson<Profile>(File.ReadAllText(path));
			var progress = saved.items.Single(item => item.id == exerciseId);
			Assert.That(progress.successes, Is.EqualTo(1));
			Assert.That(progress.recalls, Is.EqualTo(1));
			Press("advanceButton");
			Assert.That(Shown("lessonDone"), Is.True);
		}

		[UnityTest]
		public IEnumerator BusDriverTranscriptCountsAsHintOnlyBeforeSubmission()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			const string exerciseId = "a1.bus-stop.25";
			var unit = curriculum.UnitFor(exerciseId);
			var exercise = unit.exercises.Single(card => card.id == exerciseId);
			var profile = new Profile();
			var now = DateTime.UtcNow;
			foreach (var card in unit.exercises.Where(card => card.id != exerciseId))
			{
				profile = LearningPolicy.Record(profile, unit.id, card, true, false, now);
			}
			Directory.CreateDirectory(_directory);
			string path = Path.Combine(_directory, "adult-english-v1.json");
			File.WriteAllText(path, JsonUtility.ToJson(profile));

			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			var speaker = new UnavailableWordSpeech();
			UnityEngine.Object.FindAnyObjectByType<EverydayView>().ConfigureWordSpeech(speaker);
			Press("continueButton");
			Press("beginButton");
			Assert.That(Root.Q<Label>("context").text, Is.EqualTo(exercise.context));
			Assert.That(Shown("sourceTranscript"), Is.False);
			Assert.That(Shown("sourceChannelStatus"), Is.False);
			Press("speakSource");
			Assert.That(speaker.Term, Is.EqualTo(exercise.speechText));
			Assert.That(Root.Q<Label>("assistedStatus").text, Is.Empty);
			Press("showSource");
			Assert.That(Shown("sourceTranscript"), Is.True);
			Assert.That(Shown("sourceChannelStatus"), Is.True);
			Assert.That(Root.Q<Label>("sourceChannelStatus").text, Does.Contain("Канал чтения"));
			Press("showSource");
			Assert.That(Shown("sourceTranscript"), Is.False);
			Assert.That(Root.Q<Label>("assistedStatus").text, Is.Not.Empty);
			Root.Q<TextField>("answerInput").value = "River Road";
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			var assisted = JsonUtility.FromJson<Profile>(File.ReadAllText(path)).items.Single(x => x.id == exerciseId);
			Assert.That(assisted.failed, Is.False);
			Assert.That(assisted.successes, Is.Zero);
			Assert.That(assisted.recalls, Is.Zero);
			Press("advanceButton");
			Assert.That(Shown("lessonDone"), Is.True);
			Assert.That(Shown("doneCanDoTitle"), Is.False);
			Press("doneHome");
			Press("continueButton");
			Press("beginButton");
			Assert.That(Root.Q<Label>("context").text, Is.EqualTo(exercise.context));
			Assert.That(Shown("sourceTranscript"), Is.False);
			Assert.That(Shown("sourceChannelStatus"), Is.False);
			Assert.That(Root.Q<Label>("assistedStatus").text, Is.Empty);
			Root.Q<TextField>("answerInput").value = "River Road";
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			Assert.That(Shown("sourceTranscript"), Is.True);
			Assert.That(Root.Q<Label>("assistedStatus").text, Is.Empty);
			var independent = JsonUtility.FromJson<Profile>(File.ReadAllText(path)).items
				.Single(x => x.id == exerciseId);
			Assert.That(independent.successes, Is.EqualTo(1));
			Assert.That(independent.recalls, Is.EqualTo(1));
		}

		[UnityTest]
		public IEnumerator IncorrectFinalAttemptCompletesLessonWithoutClaimingCanDo()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			const string exerciseId = "a0.hello.20";
			var unit = curriculum.UnitFor(exerciseId);
			var exercise = unit.exercises.Single(card => card.id == exerciseId);
			var profile = new Profile();
			var now = DateTime.UtcNow;
			foreach (var card in unit.exercises.Where(card => card.id != exerciseId))
				profile = LearningPolicy.Record(profile, unit.id, card, true, false, now);

			Directory.CreateDirectory(_directory);
			string path = Path.Combine(_directory, "adult-english-v1.json");
			File.WriteAllText(path, JsonUtility.ToJson(profile));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Press("continueButton");
			if (Shown("lessonIntro"))
				Press("beginButton");
			Assert.That(Shown("choices"), Is.True);
			var wrong = Enumerable.Range(0, 4)
				.Select(index => Root.Q<Button>("option" + index))
				.First(option => !AnswerMatcher.Matches(option.text, exercise.answers));
			Press(wrong.name);
			yield return WaitFor(() => Shown("advanceButton"));

			var saved = JsonUtility.FromJson<Profile>(File.ReadAllText(path)).items.Single(x => x.id == exerciseId);
			Assert.That(saved.failed, Is.True);
			Press("advanceButton");
			Assert.That(Shown("lessonDone"), Is.True);
			Assert.That(Root.Q<Label>("doneTitle").text, Does.Contain("завершён"));
			Assert.That(Shown("doneCanDoTitle"), Is.True);
			Assert.That(Root.Q<Label>("doneCanDoTitle").text, Is.EqualTo("Цель пока не подтверждена"));
			Assert.That(Shown("doneCanDo"), Is.False);
			Assert.That(Root.Q<Label>("doneCanDoNote").text, Does.Contain("Практика завершена"));
		}

		[UnityTest]
		public IEnumerator VocabularySearchShowsSavedRecallAfterMistakeAndRestart()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			var speaker = new UnavailableWordSpeech();
			UnityEngine.Object.FindAnyObjectByType<EverydayView>().ConfigureWordSpeech(speaker);
			Press("vocabularyButton");
			Assert.That(Shown("vocabularyScreen"), Is.True);
			Root.Q<DropdownField>("vocabularyScope").index = 1;
			var search = Root.Q<TextField>("vocabularySearch");
			search.value = "oak";
			Assert.That(Root.Q("vocabularyRow0").Q<Label>(className: "vocabulary-term").text, Does.StartWith("oak"));
			Assert.That(Root.Q("vocabularyRow0").Q<Button>().ClassListContains("hidden"), Is.True);
			var pronunciation = Root.Q("vocabularyRow0").Q<Button>(className: "vocabulary-speak");
			Assert.That(pronunciation.ClassListContains("hidden"), Is.False);
			using (var submit = NavigationSubmitEvent.GetPooled())
			{
				submit.target = pronunciation;
				pronunciation.SendEvent(submit);
			}
			yield return WaitFor(() => Root.Q<Label>("vocabularySpeechStatus").text.Contains("недоступна"));

			Assert.That(speaker.Term, Is.EqualTo("oak"));

			Root.Q<DropdownField>("vocabularyScope").index = 0;
			Root.Q<DropdownField>("vocabularyLevel").value = "C1";
			Root.Q<DropdownField>("vocabularyKind").index = 3;
			search.value = "вывести";
			Assert.That(
				Root.Q("vocabularyRow0").Q<Label>(className: "vocabulary-term").text,
				Does.StartWith("phase out")
			);
			PressVocabularyExercise();
			Assert.That(Root.Q<Label>("context").text, Does.Contain("old system"));
			Root.Q<TextField>("answerInput").value = "phase in";
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			Press("homeButton");
			Root.Q<DropdownField>("vocabularyScope").index = 2;
			Assert.That(VocabularyEntryStatus(), Does.Contain("Нужно повторить"));
			PressVocabularyExercise();
			Assert.That(Root.Q<Label>("context").text, Does.Contain("printed invoices"));
			Root.Q<TextField>("answerInput").value = "phase out";
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			Press("homeButton");
			Assert.That(Shown("vocabularyEmpty"), Is.True);

			yield return DestroyOwners();

			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && Root.Q<Label>("statSeen").text == "1");

			Press("vocabularyButton");
			Root.Q<TextField>("vocabularySearch").value = "phase out";
			Assert.That(VocabularyEntryStatus(), Does.Contain("Вспомнили самостоятельно"));
		}

		[UnityTest]
		public IEnumerator VocabularyAdvanceReturnsToTheFilteredListAndPreservesCourseTopic()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			string courseTopic = Root.Q<Label>("topicTitle").text;
			Press("vocabularyButton");
			Root.Q<DropdownField>("vocabularyLevel").value = "C1";
			Root.Q<DropdownField>("vocabularyKind").index = 3;
			Root.Q<TextField>("vocabularySearch").value = "вывести";
			Assert.That(
				Root.Q("vocabularyRow0").Q<Label>(className: "vocabulary-term").text,
				Does.StartWith("phase out")
			);

			PressVocabularyExercise();
			Root.Q<TextField>("answerInput").value = "phase out";
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));
			Press("advanceButton");

			Assert.That(Shown("vocabularyScreen"), Is.True);
			Assert.That(Shown("lessonScreen"), Is.False);
			Assert.That(Root.Q<DropdownField>("vocabularyLevel").value, Is.EqualTo("C1"));
			Assert.That(Root.Q<DropdownField>("vocabularyKind").index, Is.EqualTo(3));
			Assert.That(Root.Q<TextField>("vocabularySearch").value, Is.EqualTo("вывести"));
			Assert.That(
				Root.Q("vocabularyRow0").Q<Label>(className: "vocabulary-term").text,
				Does.StartWith("phase out")
			);

			string profilePath = Path.Combine(_directory, "adult-english-v1.json");
			yield return WaitFor(() => File.Exists(profilePath));
			Assert.That(JsonUtility.FromJson<Profile>(File.ReadAllText(profilePath)).lastUnit, Is.Empty);
			Press("vocabularyBack");
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(courseTopic));
		}

		[UnityTest]
		public IEnumerator DarkThemeIsDefaultSwitchesLiveAndSurvivesRestart()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			var app = Root.Q("appRoot");
			Assert.That(app.ClassListContains("theme-midnight"), Is.True);
			Press("settingsButton");
			Assert.That(Shown("settingsScreen"), Is.True);
			Assert.That(Shown("homeScreen"), Is.False);
			Assert.That(Root.Q<Button>("themeMidnight").ClassListContains("selected"), Is.True);
			Press("themeDaylight");
			Assert.That(app.ClassListContains("theme-daylight"), Is.True);
			Assert.That(app.ClassListContains("theme-midnight"), Is.False);
			Assert.That(Root.Q<Button>("themeDaylight").ClassListContains("selected"), Is.True);
			Assert.That(Root.Q<Button>("themeMidnight").ClassListContains("selected"), Is.False);
			yield return WaitFor(() => !string.IsNullOrEmpty(Root.Q<Label>("settingsStatus").text));

			string path = Path.Combine(_directory, "settings-v1.json");
			Assert.That(File.ReadAllText(path), Does.Contain("daylight"));
			Press("settingsDone");
			Assert.That(Shown("homeScreen"), Is.True);
			Assert.That(Shown("settingsScreen"), Is.False);
			yield return DestroyOwners();

			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Assert.That(Root.Q("appRoot").ClassListContains("theme-daylight"), Is.True);
			Assert.That(Root.Q<Button>("themeDaylight").ClassListContains("selected"), Is.True);
		}

		private string VocabularyEntryStatus() =>
			Root.Q("vocabularyRow0").Q<Label>(className: "vocabulary-meaning").text;

		[UnityTest]
		public IEnumerator PhrasebookListsOnlyTermsRecalledWithoutHelpAndDropsOneAfterAMistake()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var unit = curriculum.units.First(x => x.exercises.Any(e => e.vocabularyTerm == "phase out"));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Press("phrasebookButton");
			Assert.That(Shown("vocabularyScreen"), Is.True);
			Assert.That(Root.Q<DropdownField>("vocabularyScope").index, Is.EqualTo(3));
			Assert.That(Shown("vocabularyEmpty"), Is.True);
			Assert.That(Root.Q<Label>("vocabularyEmpty").text, Does.Contain("разговорнике"));
			Assert.That(Root.Q<Label>("vocabularyTitle").text, Is.EqualTo("Мой разговорник"));

			Root.Q<DropdownField>("vocabularyScope").index = 0;
			Root.Q<DropdownField>("vocabularyLevel").value = "C1";
			Root.Q<DropdownField>("vocabularyKind").index = 3;
			Root.Q<TextField>("vocabularySearch").value = "вывести";
			PressVocabularyExercise();
			Root.Q<TextField>("answerInput").value = "phase out";
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			Press("homeButton");
			Root.Q<DropdownField>("vocabularyLevel").index = 0;
			Root.Q<DropdownField>("vocabularyKind").index = 0;
			Root.Q<TextField>("vocabularySearch").value = string.Empty;
			Root.Q<DropdownField>("vocabularyScope").index = 3;
			Assert.That(Shown("vocabularyEmpty"), Is.False);
			Assert.That(Root.Q("vocabularyRow0").Q<Label>(className: "vocabulary-term").text, Does.StartWith("phase out"));
			Assert.That(Root.Q("vocabularyRow1").ClassListContains("hidden"), Is.True);

			int theme = Array.IndexOf(Themes.Ids, unit.theme) + 1;
			Root.Q<DropdownField>("vocabularyTheme").index = theme % Themes.Ids.Length + 1;
			Assert.That(Shown("vocabularyEmpty"), Is.True);
			Root.Q<DropdownField>("vocabularyTheme").index = theme;
			Assert.That(Shown("vocabularyEmpty"), Is.False);

			PressVocabularyExercise();
			Root.Q<TextField>("answerInput").value = "phase in";
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			Press("homeButton");
			Assert.That(Shown("vocabularyEmpty"), Is.True);
		}

		private void PressVocabularyExercise()
		{
			var button = Root.Q("vocabularyRow0").Q<Button>();
			Assert.That(button.ClassListContains("hidden"), Is.False);
			using var submit = NavigationSubmitEvent.GetPooled();
			submit.target = button;
			button.SendEvent(submit);
		}

		private sealed class UnavailableWordSpeech : IWordSpeech
		{
			public string Term { get; private set; }

			public async Awaitable<AudioPlaybackResult> SpeakAsync(string term)
			{
				Term = term;
				await Awaitable.MainThreadAsync();
				return AudioPlaybackResult.NetworkError;
			}

			public void Stop() { }
		}

		[Serializable]
		private sealed class SaveOverride
		{
			public string _saveDirectoryOverride;
		}
	}
}
