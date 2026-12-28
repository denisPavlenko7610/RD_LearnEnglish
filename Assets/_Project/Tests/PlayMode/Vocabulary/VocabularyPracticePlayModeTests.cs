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
	public sealed class VocabularyPracticePlayModeTests : BootFlowTestBase
	{
		private string VocabularyEntryStatus() =>
			Root.Q("vocabularyRow0").Q<Label>(className: "vocabulary-meaning").text;

		[UnityTest]
		public IEnumerator VocabularyRowOpensItsActionsOneAtATime()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Press("vocabularyButton");
			var first = Root.Q("vocabularyRow0");
			var second = Root.Q("vocabularyRow1");
			var firstActions = first.Q(className: "vocabulary-actions");
			var secondActions = second.Q(className: "vocabulary-actions");
			Assert.That(firstActions.ClassListContains("hidden"), Is.True);
			Assert.That(VocabularyEntryStatus(), Does.Not.Contain("\n"));
			Assert.That(first.Q<Button>(className: "vocabulary-speak").text, Is.Empty);

			Press(first.Q<Button>(className: "vocabulary-entry"));
			Assert.That(firstActions.ClassListContains("hidden"), Is.False);
			Press(second.Q<Button>(className: "vocabulary-entry"));
			Assert.That(firstActions.ClassListContains("hidden"), Is.True);
			Assert.That(secondActions.ClassListContains("hidden"), Is.False);
			Press(second.Q<Button>(className: "vocabulary-entry"));
			Assert.That(secondActions.ClassListContains("hidden"), Is.True);

			Press(first.Q<Button>(className: "vocabulary-entry"));
			Press("vocabularyNext");
			Assert.That(firstActions.ClassListContains("hidden"), Is.True);
		}

		[UnityTest]
		public IEnumerator VocabularySearchShowsSavedRecallAfterMistakeAndRestart()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);
			PreferTyping();

			Press("vocabularyButton");
			Assert.That(Shown("vocabularyScreen"), Is.True);
			Root.Q<DropdownField>("vocabularyScope").index = 1;
			var search = Root.Q<TextField>("vocabularySearch");
			search.value = "oak";
			Assert.That(Root.Q("vocabularyRow0").Q<Label>(className: "vocabulary-term").text, Does.StartWith("oak"));
			Assert.That(
				Root.Q("vocabularyRow0").Q<Button>(className: "vocabulary-practice").ClassListContains("hidden"),
				Is.True
			);
			Assert.That(Root.Q<Label>("vocabularySpeechStatus").ClassListContains("hidden"), Is.True);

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
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));
			StringAssert.Contains("встречалось: 1", CourseSummary());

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
			PreferTyping();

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

			string profilePath = Path.Combine(_directory, ProfileRepository.Slot + ".json");
			yield return WaitFor(() => File.Exists(profilePath));
			Assert.That(JsonUtility.FromJson<Profile>(ReadSave(profilePath)).lastUnit, Is.Empty);
			Press("vocabularyBack");
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(courseTopic));
		}

		[UnityTest]
		public IEnumerator PhrasebookListsOnlyTermsRecalledWithoutHelpAndDropsOneAfterAMistake()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var unit = curriculum.units.First(x => x.exercises.Any(e => e.vocabularyTerm == "phase out"));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);
			PreferTyping();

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
	}
}