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
	public sealed class ExerciseInteractionPlayModeTests : BootFlowTestBase
	{
		private IEnumerator SelectChoiceWithKey(KeyCode keyCode, int optionIndex)
		{
			var curriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var unit = curriculum.units.Single(x => x.id == "a1.bus-stop");
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Press("levelA1");
			int topicIndex = Array.IndexOf(curriculum.units.Where(x => x.level == unit.level).ToArray(), unit);
			for (int index = 0; index < topicIndex; index++)
				Press("nextUnit");
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(unit.title));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			Press("startButton");
			view.SendMessage("ShowIntroduction");
			Press("beginButton");
			yield return WaitFor(() => Shown("choices"));

			var expectedChoice = Root.Q<Button>("option" + optionIndex);
			Assert.That(expectedChoice.ClassListContains("hidden"), Is.False);
			var session = GetPrivateMember<LessonSession>(view, "Session");
			Assert.That(session.Current.id, Is.EqualTo("a1.bus-stop.01"));
			SendKey(expectedChoice, keyCode);
			Assert.That(session.Answered, Is.True);
			if (AnswerMatcher.Matches(expectedChoice.text, session.Current.answers))
				Assert.That(session.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			else
				Assert.That(expectedChoice.ClassListContains("choice-wrong"), Is.True);

			yield return WaitFor(() => !GetPrivateMember<bool>(view, "Busy"));
		}

		[UnityTest]
		public IEnumerator AlphaOneSelectsFirstChoice()
		{
			yield return SelectChoiceWithKey(KeyCode.Alpha1, 0);
		}

		[UnityTest]
		public IEnumerator AlphaTwoSelectsSecondChoice()
		{
			yield return SelectChoiceWithKey(KeyCode.Alpha2, 1);
		}

		[UnityTest]
		public IEnumerator AlphaThreeSelectsThirdChoice()
		{
			yield return SelectChoiceWithKey(KeyCode.Alpha3, 2);
		}

		[UnityTest]
		public IEnumerator AlphaFourSelectsFourthChoice()
		{
			yield return SelectChoiceWithKey(KeyCode.Alpha4, 3);
		}

		[UnityTest]
		public IEnumerator KeypadNumberSelectsMatchingChoice()
		{
			yield return SelectChoiceWithKey(KeyCode.Keypad2, 1);
		}

		[UnityTest]
		public IEnumerator TappedWordAndTypedFixAreCheckedAsOneAnswer()
		{
			var curriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var unit = curriculum.units.Single(x => x.id == "a2.word-choice");
			var card = unit.exercises.Single(x => x.id == "a2.word-choice.03");
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			SetPrivateMember(view, "SelectedUnitIndex", Array.FindIndex(curriculum.units, x => x.id == unit.id));
			Press("startButton");
			if (Shown("lessonIntro"))
				Press("beginButton");
			var session = GetPrivateMember<LessonSession>(view, "Session");
			for (int step = 0; session.Current.id != card.id && step < unit.exercises.Length; step++)
			{
				Press("skipButton");
				yield return WaitFor(() => Shown("advanceButton"));
				Press("advanceButton");
			}
			Assert.That(session.Current.id, Is.EqualTo(card.id));
			Assert.That(Shown("mistake"), Is.True);
			Assert.That(Shown("answerInput"), Is.False);
			Assert.That(Root.Q<Button>("checkButton").enabledSelf, Is.False);
			Assert.That(Root.Q<Label>("context").text, Does.Not.Contain("worth"));

			var mistake = session.Mistake;
			Press("mistakeWord0");
			Press("mistakeWord" + mistake.Index);
			Assert.That(Root.Q("mistakeWord0").ClassListContains("mistake-picked"), Is.False);
			Assert.That(Root.Q("mistakeWord" + mistake.Index).ClassListContains("mistake-picked"), Is.True);
			Assert.That(session.Answered, Is.False);
			Root.Q<TextField>("answerInput").value = mistake.Fix;
			Press("checkButton");

			Assert.That(session.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(Shown("givenAnswer"), Is.False);
			yield return WaitFor(() => !GetPrivateMember<bool>(view, "Busy"));
		}

		private void PlaceLinesInOrder(Exercise exercise)
		{
			foreach (string line in ConversationOrder.For(exercise).Lines)
				Press(Enumerable.Range(0, ConversationOrder.MaxLines).Select(i => "orderLine" + i)
					.Single(name => Shown(name) && Root.Q<Button>(name).text == line));
			Press("checkButton");
		}

		[UnityTest]
		public IEnumerator ConversationLinesArePlacedReturnedAndCheckedAsOneAnswer()
		{
			var curriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var unit = curriculum.units.Single(x => x.id == "a1.bus-stop");
			var card = unit.exercises.Single(x => x.arrange);
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			SetPrivateMember(view, "SelectedUnitIndex", Array.FindIndex(curriculum.units, x => x.id == unit.id));
			Press("startButton");
			if (Shown("lessonIntro"))
				Press("beginButton");
			var session = GetPrivateMember<LessonSession>(view, "Session");
			for (int step = 0; session.Current.id != card.id && step < unit.exercises.Length; step++)
			{
				Press("skipButton");
				yield return WaitFor(() => Shown("advanceButton"));
				Press("advanceButton");
			}
			Assert.That(session.Current.id, Is.EqualTo(card.id));
			Assert.That(Shown("order"), Is.True);
			Assert.That(Shown("dialogueText"), Is.False);
			Assert.That(Shown("context"), Is.False);
			Assert.That(Shown("answerInput"), Is.False);
			var check = Root.Q<Button>("checkButton");
			Assert.That(check.enabledSelf, Is.False);

			var lines = session.Order.Lines;
			Press("orderLine0");
			Assert.That(Shown("orderLine0"), Is.False);
			Press("orderPlaced0");
			Assert.That(Shown("orderLine0"), Is.True);
			foreach (string line in lines)
				Press(Enumerable.Range(0, lines.Length).Select(i => "orderLine" + i)
					.Single(name => Shown(name) && Root.Q<Button>(name).text == line));
			Assert.That(check.enabledSelf, Is.True);
			Press("checkButton");

			Assert.That(session.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(Root.Q<Label>("expectedAnswer").text, Does.Contain(lines[0]));
			Assert.That(Shown("explanation"), Is.False);
			yield return WaitFor(() => !GetPrivateMember<bool>(view, "Busy"));
		}

		private Button GapWord(string word) =>
			Enumerable.Range(0, GappedText.MaxBankWords).Select(i => Root.Q<Button>("gapWord" + i))
				.Single(button => Shown(button.name) && button.text == word);

		private void PressGapWord(string word) => Press(GapWord(word).name);

		private static IEnumerator PressWithKeyboard(Button button)
		{
			for (int frame = 0; frame < 5; frame++)
				yield return null;
			button.Focus();
			yield return null;
			Assert.That(button.focusController.focusedElement, Is.SameAs(button));
			using var submit = NavigationSubmitEvent.GetPooled();
			submit.target = button;
			button.SendEvent(submit);
		}

		[UnityTest]
		public IEnumerator GapsAreFilledReturnedAndCheckedAsOneAnswer()
		{
			var curriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var unit = curriculum.units.Single(x => x.id == "a2.word-use");
			var card = unit.exercises.Single(x => x.HasGaps);
			var profile = new Profile();
			foreach (var other in unit.exercises.Where(x => x != card))
				profile = LearningPolicy.Record(profile, unit.id, other, true, false, DateTime.UtcNow);
			Directory.CreateDirectory(_directory);
			File.WriteAllText(Path.Combine(_directory, "adult-english-v1.json"), JsonUtility.ToJson(profile));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			SetPrivateMember(view, "SelectedUnitIndex", Array.FindIndex(curriculum.units, x => x.id == unit.id));
			Press("startButton");
			if (Shown("lessonIntro"))
				Press("beginButton");
			var session = GetPrivateMember<LessonSession>(view, "Session");
			Assert.That(session.Current.id, Is.EqualTo(card.id));
			Assert.That(Shown("gaps"), Is.True);
			Assert.That(Shown("sourcePractice"), Is.False);
			Assert.That(Shown("context"), Is.False);
			Assert.That(Shown("answerInput"), Is.False);
			var check = Root.Q<Button>("checkButton");
			Assert.That(check.enabledSelf, Is.False);
			Assert.That(Root.Q("gapSlot0").ClassListContains("gap-active"), Is.True);

			string[] words = session.Gaps.Words;
			PressGapWord(words[1]);
			Assert.That(Root.Q("gapSlot1").ClassListContains("gap-active"), Is.True);
			Press("gapSlot0");
			Assert.That(Root.Q<Button>("gapSlot0").text, Does.Not.Contain(words[1]));
			foreach (string word in words.SkipLast(1))
				PressGapWord(word);
			Assert.That(check.enabledSelf, Is.False);
			yield return PressWithKeyboard(GapWord(words[^1]));
			yield return WaitFor(() => check.enabledSelf);
			yield return PressWithKeyboard(check);
			yield return WaitFor(() => session.Answered);

			Assert.That(session.Evaluation.Outcome, Is.EqualTo(AnswerOutcome.Correct));
			Assert.That(Root.Q<Label>("expectedAnswer").text, Does.Contain(words[0]));
			Assert.That(Shown("givenAnswer"), Is.False);
			Assert.That(Shown("explanation"), Is.False);
			yield return WaitFor(() => !GetPrivateMember<bool>(view, "Busy"));
		}

		[UnityTest]
		public IEnumerator WrongTypedAnswerIsShownBesideTheAuthoredOneWithMarkedDifferences()
		{
			var curriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var unit = curriculum.units.Single(x => x.id == "a2.word-use");
			var translation = unit.exercises.Single(x => x.id == "a2.word-use.03");
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));
			PreferTyping();

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			SetPrivateMember(view, "SelectedUnitIndex", Array.FindIndex(curriculum.units, x => x.id == unit.id));
			Press("startButton");
			if (Shown("lessonIntro"))
				Press("beginButton");
			var session = GetPrivateMember<LessonSession>(view, "Session");
			for (int step = 0; session.Current.id != translation.id && step < unit.exercises.Length; step++)
			{
				Press("skipButton");
				yield return WaitFor(() => Shown("advanceButton"));
				Press("advanceButton");
			}
			Assert.That(session.Current.id, Is.EqualTo(translation.id));
			string[] words = translation.answers[0].Split(' ');
			string wrong = "<i>wrong</i>";
			Root.Q<TextField>("answerInput").value = string.Join(" ", words.Take(words.Length - 1).Append(wrong));
			Press("checkButton");

			Assert.That(Shown("givenAnswer"), Is.True);
			string given = Root.Q<Label>("givenAnswer").text;
			Assert.That(given, Does.Contain("<b><u>"));
			Assert.That(given, Does.Not.Contain(wrong));
			Assert.That(Root.Q<Label>("expectedAnswer").text, Does.Contain("<b><u>" + words[^1] + "</u></b>"));
			yield return WaitFor(() => !GetPrivateMember<bool>(view, "Busy"));
		}

		[UnityTest]
		public IEnumerator ChoiceFeedbackUsesTextMarkers()
		{
			var curriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var unit = curriculum.units.Single(x => x.id == "a1.bus-stop");
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Press("levelA1");
			int topicIndex = Array.IndexOf(curriculum.units.Where(x => x.level == unit.level).ToArray(), unit);
			for (int index = 0; index < topicIndex; index++)
				Press("nextUnit");
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(unit.title));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			Press("startButton");
			view.SendMessage("ShowIntroduction");
			Press("beginButton");
			yield return WaitFor(() => Shown("choices"));

			var session = GetPrivateMember<LessonSession>(view, "Session");
			var options = GetPrivateMember<string[]>(view, "Options");
			int correctIndex = Array.FindIndex(options,
				option => AnswerMatcher.Matches(option, session.Current.answers));
			int wrongIndex = Array.FindIndex(options,
				option => !AnswerMatcher.Matches(option, session.Current.answers));
			Assert.That(correctIndex, Is.GreaterThanOrEqualTo(0));
			Assert.That(wrongIndex, Is.GreaterThanOrEqualTo(0));
			var correctChoice = Root.Q<Button>("option" + correctIndex);
			var wrongChoice = Root.Q<Button>("option" + wrongIndex);
			Press(wrongChoice.name);

			var correctCue = correctChoice.Q<Label>(className: "answer-feedback-cue");
			var wrongCue = wrongChoice.Q<Label>(className: "answer-feedback-cue");
			Assert.That(correctCue, Is.Not.Null, "The correct choice must expose a text marker.");
			Assert.That(wrongCue, Is.Not.Null, "The selected incorrect choice must expose a text marker.");
			Assert.That(correctCue.text, Is.EqualTo("✓"));
			Assert.That(wrongCue.text, Is.EqualTo("×"));
			Assert.That(correctCue.ClassListContains("hidden"), Is.False);
			Assert.That(wrongCue.ClassListContains("hidden"), Is.False);
			yield return WaitFor(() => !GetPrivateMember<bool>(view, "Busy"));
		}

		private void AssertTranscriptVisible(Exercise exercise)
		{
			Assert.That(Shown("sourcePractice"), Is.EqualTo(exercise.HasTranscript));
			Assert.That(Root.Q<Button>("speakSource"), Is.Null);
			if (exercise.HasTranscript)
			{
				Assert.That(Shown("sourceTranscript"), Is.True);
				Assert.That(Root.Q<Label>("sourceTranscript").text, Is.EqualTo(exercise.transcript));
			}
		}

		[UnityTest]
		public IEnumerator DialogueIsReadableBeforeAnswerAndSavesAGuidedChoice()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var unit = curriculum.units.Single(x => x.id == "a1.introductions");
			var profile = new Profile();
			foreach (var card in unit.exercises.Where(x => x.id != "a1.introductions.16"))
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
			Assert.That(Root.Q<Label>("dialogueText").text, Does.Contain("Anna:"));
			Assert.That(Shown("feedback"), Is.False);
			Assert.That(Shown("choices"), Is.True);
			Assert.That(Shown("answerInput"), Is.False);
			var support = Enumerable.Range(0, 4).Select(i => Root.Q<Button>("option" + i)).Single(x => x.text == "designer");
			Press(support.name);
			yield return WaitFor(() => Shown("advanceButton"));

			Assert.That(Root.Q<Label>("explanation").text, Does.Contain("Are you the new designer"));
			var saved = JsonUtility.FromJson<Profile>(ReadSave(path));
			var dialogue = saved.items.Single(x => x.id == "a1.introductions.16");
			Assert.That(dialogue.successes, Is.EqualTo(1));
			Assert.That(dialogue.recalls, Is.Zero);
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
			PreferTyping();

			Press("levelA1");
			int topicIndex = Array.IndexOf(curriculum.units.Where(x => x.level == unit.level).ToArray(), unit);
			for (int index = 0; index < topicIndex; index++)
				Press("nextUnit");
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(unit.title));
			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			Press("startButton");
			view.SendMessage("ShowIntroduction");
			Assert.That(Root.Q("introRule").Q<Label>("ruleExplanation").text, Does.Contain("Get off"));
			Assert.That(Shown("modelPractice"), Is.True);
			Assert.That(Shown("recorder"), Is.False);
			Press("recorderOpen");
			Assert.That(Shown("recorder"), Is.True);
			Assert.That(Shown("playRecording"), Is.False);
			Assert.That(Shown("clearRecording"), Is.False);
			Press("beginButton");
			AssertTranscriptVisible(unit.exercises[0]);

			Assert.That(Shown("choices"), Is.True);
			var option = Enumerable.Range(0, 4).Select(index => Root.Q<Button>("option" + index)).Single(x => x.text == "go");
			Press(option.name);
			yield return WaitFor(() => Shown("advanceButton"));

			Press("advanceButton");

			Assert.That(Shown("assembly"), Is.True);
			var assembly = unit.exercises.First(x => x.HasTokens);
			AssertTranscriptVisible(assembly);
			Assert.That(assembly.HasDistractors, Is.True);
			Button[] buttons = Enumerable.Range(0, assembly.tokens.Length + assembly.distractors.Length)
				.Select(index => Root.Q<Button>("token" + index)).ToArray();
			Assert.That(buttons.Select(x => x.text), Is.SupersetOf(assembly.distractors));
			foreach (string token in assembly.tokens)
				Press(buttons.Single(x => x.text == token).name);
			Assert.That(buttons.Where(x => assembly.distractors.Contains(x.text)).All(x => !x.enabledSelf), Is.True);
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			Press("advanceButton");

			int exerciseIndex = 2;
			foreach (string answer in new[] { "off", "next", "6", "I will get off at the next stop.", "8", "I'll take bus 7" })
			{
				Exercise currentExercise = unit.exercises[exerciseIndex++];
				AssertTranscriptVisible(currentExercise);
				bool choice = answer == "6";
				bool arranged = currentExercise.arrange;
				Assert.That(arranged, Is.EqualTo(answer == "next"));
				Assert.That(Shown("order"), Is.EqualTo(arranged));
				Assert.That(Shown("choices"), Is.EqualTo(choice));
				Assert.That(Shown("answerInput"), Is.EqualTo(!choice && !arranged));
				Assert.That(Shown("dialogueText"), Is.False);
				if (arranged)
					PlaceLinesInOrder(currentExercise);
				else if (choice)
					Press(Enumerable.Range(0, 4).Select(index => Root.Q<Button>("option" + index)).Single(x => x.text == answer).name);
				else
				{
					Root.Q<TextField>("answerInput").value = answer;
					Press("checkButton");
				}
				yield return WaitFor(() => Shown("advanceButton"));

				Press("advanceButton");
			}

			string path = Path.Combine(_directory, "adult-english-v1.json");
			var saved = JsonUtility.FromJson<Profile>(ReadSave(path));
			Assert.That(saved.items.Count(x => x.successes == 1), Is.EqualTo(8));
			var expectedRecallIds = unit.exercises.Take(exerciseIndex)
				.Where(exercise => exercise.options.Length == 0 && !exercise.HasTokens && !exercise.HasPairs &&
					!exercise.HasTranscript)
				.Select(exercise => exercise.id);
			Assert.That(saved.items.Where(item => item.recalls == 1).Select(item => item.id),
				Is.EquivalentTo(expectedRecallIds));
			Assert.That(saved.items.Single(x => x.id == "a1.bus-stop.06").recalls, Is.EqualTo(1));
			Assert.That(Shown("choices"), Is.False);
			Assert.That(Shown("assembly"), Is.False);
			Assert.That(Shown("answerInput"), Is.True);
		}

		[UnityTest]
		public IEnumerator TranscriptCardIsVisibleWithoutPlaybackAndDoesNotAwardRecall()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			const string exerciseId = "a1.bus-stop.25";
			var unit = curriculum.UnitFor(exerciseId);
			var exercise = unit.exercises.Single(card => card.id == exerciseId);
			Assert.That(exercise.HasTranscript, Is.True);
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
			PreferTyping();

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			SetPrivateMember(view, "SelectedUnitIndex", Array.IndexOf(curriculum.units, unit));
			InvokePrivate(view, "PracticePresenter.RenderTopic");
			Press("startButton");
			Press("beginButton");

			AssertTranscriptVisible(exercise);
			Assert.That(Root.Q<Label>("assistedStatus").text, Is.Empty);

			Root.Q<TextField>("answerInput").value = "River Road";
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			var saved = JsonUtility.FromJson<Profile>(ReadSave(path));
			var progress = saved.items.Single(item => item.id == exerciseId);
			Assert.That(saved.attempts, Is.EqualTo(profile.attempts + 1));
			Assert.That(progress.successes, Is.EqualTo(1));
			Assert.That(progress.recalls, Is.Zero);
			Assert.That(GetPrivateMember<LessonSession>(view, "Session").Evaluation.EvidenceKind,
				Is.EqualTo(EvidenceChannel.Reading));
			Assert.That(Root.Q<Label>("assistedStatus").text, Is.Empty);
			Press("advanceButton");
			Assert.That(Shown("lessonDone"), Is.True);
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
				profile = LearningPolicy.Record(profile, unit.id, card, true, false, DateTime.UtcNow);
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
			for (int index = 0; index < wordIndex; index++)
				Press("nextUnit");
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
				.Select(index => Root.Q<Button>("token" + index)).Single(x => x.text == value);

			Press(Word("trying").name);
			Assert.That(Word("trying").enabledSelf, Is.False);
			Press("assemblyUndo");
			Assert.That(Word("trying").enabledSelf, Is.True);
			foreach (string token in cardToAssemble.tokens)
				Press(Word(token).name);
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			var saved = JsonUtility.FromJson<Profile>(ReadSave(path)).items
				.Single(item => item.id == cardToAssemble.id);
			Assert.That(saved.successes, Is.EqualTo(1));
			Assert.That(saved.recalls, Is.Zero);
		}

		[UnityTest]
		public IEnumerator ViewAsyncFailureReturnsToRecoveryAndReleasesBusyState()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			var continuationError = new InvalidOperationException("Simulated view completion failure.");
			bool failureReceived = false;
			var runBusy = typeof(EverydayView).GetMethod("RunBusyAsync", PrivateMemberFlags);
			Assert.That(runBusy, Is.Not.Null);
			runBusy.Invoke(view, new object[]
			{
				(Func<Awaitable>)(async () => await Awaitable.MainThreadAsync()),
				null,
				(Action<Exception>)(error =>
				{
					failureReceived = ReferenceEquals(error, continuationError);
					Root.Q<Label>("saveStatus").text = "recoverable";
				}),
				null,
				(Action)(() => throw continuationError),
				null,
				true
			});
			yield return WaitFor(() => !GetPrivateMember<bool>(view, "Busy"), "busy state after completion failure");

			Assert.That(failureReceived, Is.True);
			Assert.That(Root.Q<Label>("saveStatus").text, Is.EqualTo("recoverable"));
		}
	}
}