using System.Collections;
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
	public sealed class VocabularySpeechPlayModeTests : BootFlowTestBase
	{
		private sealed class TestWordSpeech : IWordSpeech
		{
			public bool IsAvailable { get; set; }
			public string CurrentTerm { get; private set; }

			public bool TrySpeak(string term)
			{
				CurrentTerm = term;
				return true;
			}

			public void Stop() => CurrentTerm = null;
		}

		[UnityTest]
		public IEnumerator VocabularySpeechReadsCurrentTermAndStopsOnNavigation()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var speech = new TestWordSpeech();
			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			SetPrivateMember(view, "VocabularyPresenter.WordSpeech", speech);

			Press("vocabularyButton");
			var dictionaryRow = Root.Q("vocabularyRow0");
			var dictionarySpeak = dictionaryRow.Q<Button>(className: "vocabulary-speak");
			Assert.That(dictionarySpeak.ClassListContains("hidden"), Is.True);
			speech.IsAvailable = true;
			yield return WaitFor(() => !dictionarySpeak.ClassListContains("hidden"));

			Press(dictionarySpeak);
			Assert.That(speech.CurrentTerm, Is.Not.Null.And.Not.Empty);
			Assert.That(
				dictionaryRow.Q<Label>(className: "vocabulary-term").text,
				Does.StartWith(speech.CurrentTerm + " · ")
			);

			Press("vocabularyBack");
			Assert.That(speech.CurrentTerm, Is.Null);
			Press("pictureVocabularyButton");
			Root.Q<TextField>("vocabularySearch").value = "apple";
			Press("pictureVocabularySpeak");
			Assert.That(speech.CurrentTerm, Is.EqualTo("apple"));

			Press("pictureVocabularySave");
			Assert.That(speech.CurrentTerm, Is.Null);
			Press("personalEntrySave");
			yield return WaitFor(() => Shown("vocabularyScreen") && !Shown("personalVocabularyScreen"));

			Press("vocabularyBack");
			Press("personalVocabularyButton");
			var personalSpeak = Root.Q("personalVocabularyRow0").Q<Button>(className: "personal-vocabulary-speak");
			Assert.That(personalSpeak.ClassListContains("hidden"), Is.False);
			Press(personalSpeak);
			Assert.That(speech.CurrentTerm, Is.EqualTo("apple"));
			Press("personalVocabularyBack");
			Assert.That(speech.CurrentTerm, Is.Null);
		}
	}
}