using System;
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
	public sealed class PictureVocabularyPlayModeTests : BootFlowTestBase
	{
		[UnityTest]
		public IEnumerator PictureVocabularyBrowsesTranslatedCardsAndSavesThroughMyWords()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Press("pictureVocabularyButton");
			Assert.That(Shown("pictureVocabularyCard"), Is.True);
			Assert.That(Shown("vocabularyRow0"), Is.False);
			string firstTerm = Root.Q<Label>("pictureVocabularyTerm").text;
			Press("vocabularyNext");
			Assert.That(Root.Q<Label>("pictureVocabularyTerm").text, Is.Not.EqualTo(firstTerm));
			Press("vocabularyPrevious");
			Assert.That(Root.Q<Label>("pictureVocabularyTerm").text, Is.EqualTo(firstTerm));

			var search = Root.Q<TextField>("vocabularySearch");
			var themes = Root.Q<DropdownField>("vocabularyTheme");
			themes.value = "Природа";
			search.value = "собака";
			Assert.That(Root.Q<Label>("pictureVocabularyTerm").text, Is.EqualTo("dog"));
			var image = Root.Q<UnityEngine.UIElements.Image>("pictureVocabularyImage");
			Assert.That(image.vectorImage, Is.Not.Null);
			Assert.That(image.vectorImage.name, Is.EqualTo("dog"));
			themes.index = 0;
			search.value = "насекомое";
			Assert.That(Root.Q<Label>("pictureVocabularyTerm").text, Is.EqualTo("insect"));
			Assert.That(image.vectorImage.name, Is.EqualTo("bug"));
			search.value = "яблоко";
			Assert.That(Root.Q<Label>("pictureVocabularyTerm").text, Is.EqualTo("apple"));
			Assert.That(image.vectorImage.name, Is.EqualTo("apple"));
			Root.Q<DropdownField>("vocabularyTheme").index = Array.IndexOf(Themes.Ids, "tech") + 1;
			Assert.That(Shown("vocabularyEmpty"), Is.True);
			Assert.That(Shown("pictureVocabularyCard"), Is.False);
			Root.Q<DropdownField>("vocabularyTheme").index = Array.IndexOf(Themes.Ids, "food") + 1;
			Assert.That(Shown("pictureVocabularyCard"), Is.True);
			Assert.That(File.Exists(Path.Combine(_directory, PersonalVocabularyRepository.Slot + ".json")), Is.False);

			Press("pictureVocabularySave");
			Assert.That(Root.Q<TextField>("personalEntryTerm").value, Is.EqualTo("apple"));
			Assert.That(Root.Q<TextField>("personalEntryMeaning").value, Is.EqualTo("яблоко"));
			Press("personalEntrySave");
			yield return WaitFor(() => Shown("pictureVocabularyCard"));
			Assert.That(Root.Q<TextField>("vocabularySearch").value, Is.EqualTo("яблоко"));
			Assert.That(Root.Q<DropdownField>("vocabularyTheme").index, Is.EqualTo(Array.IndexOf(Themes.Ids, "food") + 1));

			string path = Path.Combine(_directory, PersonalVocabularyRepository.Slot + ".json");
			Assert.That(JsonUtility.FromJson<PersonalVocabulary>(ReadSave(path)).entries[0].term, Is.EqualTo("apple"));
			Press("vocabularyBack");
			Press("settingsButton");
			Assert.That(Root.Q<Label>("pictureAttributionNote").text, Does.Contain("Tabler Icons Outline"));
			Assert.That(Root.Q<Foldout>("pictureAttributionLicense").text, Does.Contain("MIT"));
			Assert.That(Root.Q<Label>("pictureAttributionText").text, Does.Contain("MIT License"));
		}
	}
}