using System.Collections;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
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
	public sealed class PersonalVocabularyManagementPlayModeTests : BootFlowTestBase
	{
		private sealed class FailOncePersonalVocabularyRepository : IPersonalVocabularyRepository
		{
			public PersonalVocabulary Stored = new();
			public bool WritesBlocked => false;
			public int SaveCalls { get; private set; }

			public async Awaitable<PersonalVocabulary> LoadAsync()
			{
				await Awaitable.MainThreadAsync();
				return Stored.Copy();
			}

			public async Awaitable SaveAsync(PersonalVocabulary snapshot)
			{
				SaveCalls++;
				await Awaitable.MainThreadAsync();
				if (SaveCalls == 1)
					throw new IOException("Simulated personal vocabulary save failure.");

				Stored = snapshot.Copy();
			}
		}

		[UnityTest]
		public IEnumerator PersonalVocabularySearchFavoriteEditAndDeleteRequireConfirmation()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Press("personalVocabularyButton");
			Assert.That(Shown("personalVocabularyScreen"), Is.True);
			Assert.That(Shown("personalVocabularyEmpty"), Is.True);
			Press("personalVocabularyAdd");
			Press("personalEntrySave");
			yield return WaitFor(() => Root.Q<Label>("personalVocabularyStatus").text.Contains("Укажите английское слово"));
			Assert.That(Shown("personalVocabularyStatus"), Is.True);
			Assert.That(Shown("personalEntryForm"), Is.True);
			Root.Q<TextField>("personalEntryTerm").value = "issue";
			Root.Q<TextField>("personalEntryMeaning").value = "a problem";
			Root.Q<TextField>("personalEntryExample").value = "I have an issue.";
			Root.Q<TextField>("personalEntrySourceNote").value = "Работа";
			Press("personalEntrySave");
			yield return WaitFor(() => Shown("personalVocabularyRow0"));

			string path = Path.Combine(_directory, PersonalVocabularyRepository.Slot + ".json");
			var saved = JsonUtility.FromJson<PersonalVocabulary>(ReadSave(path));
			Assert.That(saved.entries, Has.Count.EqualTo(1));
			Assert.That(saved.entries[0].term, Is.EqualTo("issue"));
			Assert.That(saved.entries[0].meaning, Is.EqualTo("a problem"));

			Root.Q<TextField>("personalVocabularySearch").value = "Работа";
			Assert.That(Shown("personalVocabularyRow0"), Is.True);
			var row = Root.Q("personalVocabularyRow0");
			Press(row.Q<Button>(className: "personal-vocabulary-favorite"));
			yield return WaitFor(() => row.Q<Button>(className: "personal-vocabulary-favorite").text == "Убрать из избранного");
			Assert.That(JsonUtility.FromJson<PersonalVocabulary>(ReadSave(path)).entries[0].favorite, Is.True);

			Press(row.Q<Button>(className: "personal-vocabulary-edit"));
			Root.Q<TextField>("personalEntryMeaning").value = "a concern";
			Press("personalEntrySave");
			yield return WaitFor(() => row.Q<Label>(className: "personal-vocabulary-detail").text.Contains("a concern"));
			Assert.That(JsonUtility.FromJson<PersonalVocabulary>(ReadSave(path)).entries[0].meaning, Is.EqualTo("a concern"));

			Press(row.Q<Button>(className: "personal-vocabulary-delete"));
			Assert.That(Shown("personalDeleteConfirmation"), Is.True);
			Assert.That(JsonUtility.FromJson<PersonalVocabulary>(ReadSave(path)).entries, Has.Count.EqualTo(1));
			Press("personalDeleteCancel");
			Assert.That(Shown("personalVocabularyRow0"), Is.True);
			Press(row.Q<Button>(className: "personal-vocabulary-delete"));
			Press("personalDeleteConfirm");
			yield return WaitFor(() => JsonUtility.FromJson<PersonalVocabulary>(ReadSave(path)).entries.Count == 0 &&
				Shown("personalVocabularyEmpty"));
			Assert.That(Shown("personalVocabularyEmpty"), Is.True);
			Assert.That(File.Exists(Path.Combine(_directory, ProfileRepository.Slot + ".json")), Is.False);
		}

		[UnityTest]
		public IEnumerator PersonalVocabularyExportPreviewAndMergeUsesVerifiedBackup()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Press("personalVocabularyButton");
			Press("personalVocabularyAdd");
			Root.Q<TextField>("personalEntryTerm").value = "issue";
			Root.Q<TextField>("personalEntryMeaning").value = "a problem";
			Root.Q<TextField>("personalEntryExample").value = "I have an issue.";
			Root.Q<TextField>("personalEntrySourceNote").value = "Work";
			Press("personalEntrySave");
			yield return WaitFor(() => Shown("personalVocabularyRow0"), "Personal vocabulary export fixture");

			Press("personalVocabularyExport");
			yield return WaitFor(() => Shown("personalVocabularyTransferPanel"), "Personal vocabulary export panel");
			string exportedJson = Root.Q<TextField>("personalVocabularyTransferJson").value;
			var exported = new PersonalVocabularyTransferCodec().Deserialize(exportedJson);
			Assert.That(exported.entries, Has.Length.EqualTo(1));
			Press("personalVocabularyTransferCopy");
			Assert.That(GUIUtility.systemCopyBuffer, Is.EqualTo(exportedJson));
			Press("personalVocabularyTransferClose");

			var incoming = new PersonalVocabularyExportDocument
			{
				entries = new[]
				{
					new PersonalEntry
					{
						id = "copied-issue",
						term = "issue",
						meaning = "a problem",
						example = "I have an issue.",
						sourceNote = "Work",
						createdUtc = "2026-12-11T09:00:00.0000000Z"
					},
					new PersonalEntry
					{
						id = "issue-topic",
						term = "issue",
						meaning = "a subject being discussed",
						createdUtc = "2026-12-11T09:00:00.0000000Z"
					}
				}
			};
			string importJson = new PersonalVocabularyTransferCodec().Serialize(incoming);
			Press("personalVocabularyImport");
			Root.Q<TextField>("personalVocabularyTransferJson").value = importJson;
			Press("personalVocabularyTransferPreview");
			yield return WaitFor(() => Shown("personalVocabularyTransferActions"), "Personal vocabulary import preview");
			Assert.That(Root.Q<Label>("personalVocabularyTransferStatus").text, Does.Contain("совпадений по смыслу: 1"));
			Assert.That(Root.Q<Button>("personalVocabularyTransferMerge").text, Does.Contain("2"));

			Press("personalVocabularyTransferMerge");
			string path = Path.Combine(_directory, PersonalVocabularyRepository.Slot + ".json");
			yield return WaitFor(() =>
				!Shown("personalVocabularyTransferPanel") && JsonUtility.FromJson<PersonalVocabulary>(ReadSave(path)).entries.Count == 2,
				"Personal vocabulary import commit"
			);
			var saved = JsonUtility.FromJson<PersonalVocabulary>(ReadSave(path));
			Assert.That(saved.entries.Any(entry => entry.meaning == "a subject being discussed"), Is.True);
			var backupFiles = Directory.GetFiles(_directory, PersonalVocabularyImportBackupRepository.BackupSlotPrefix + "*.json");
			Assert.That(backupFiles, Has.Length.EqualTo(1));
			var backup = JsonUtility.FromJson<PersonalVocabulary>(ReadSave(backupFiles[0]));
			Assert.That(backup.entries, Has.Count.EqualTo(1));
			Assert.That(backup.entries[0].meaning, Is.EqualTo("a problem"));
			Assert.That(Root.Q<Label>("personalVocabularyStatus").text, Does.Contain("объединены"));
		}

		[UnityTest]
		public IEnumerator PersonalVocabularyAsyncFailureLogsFullExceptionAndLeavesRetryVisible()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var repository = new FailOncePersonalVocabularyRepository();
			var vocabulary = new PersonalVocabularySession(repository, new PersonalVocabulary(), new SystemClock());
			SetPrivateMember(UnityEngine.Object.FindAnyObjectByType<EverydayView>(), "PersonalVocabularyPresenter.PersonalVocabularySession", vocabulary);
			Press("personalVocabularyButton");
			Press("personalVocabularyAdd");
			Root.Q<TextField>("personalEntryTerm").value = "coffee";
			Root.Q<TextField>("personalEntryMeaning").value = "a drink";
			LogAssert.Expect(LogType.Warning, new Regex(
				@"Personal vocabulary save failed: System\.IO\.IOException: Simulated personal vocabulary save failure\."
			));
			Press("personalEntrySave");
			yield return WaitFor(() => Shown("personalVocabularyRetry"));

			Assert.That(Shown("personalEntryForm"), Is.True);
			Assert.That(Root.Q<Label>("personalVocabularyStatus").text, Does.Contain("Не удалось сохранить"));
			Assert.That(vocabulary.Entries, Is.Empty);
			Press("personalVocabularyRetry");
			yield return WaitFor(() => Shown("personalVocabularyRow0") && !Shown("personalEntryForm"));

			Assert.That(repository.SaveCalls, Is.EqualTo(2));
			Assert.That(repository.Stored.entries, Has.Count.EqualTo(1));
			Assert.That(vocabulary.Entries, Has.Length.EqualTo(1));
		}

		[UnityTest]
		public IEnumerator VocabularyReturnAsyncFailureLogsFullExceptionAndShowsRecoverableState()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Press("startButton");
			Press("beginButton");
			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			var session = GetPrivateMember<LessonSession>(view, "Session");
			SetPrivateMember(view, "Session", null);
			LogAssert.Expect(LogType.Warning, new Regex(
				@"English lesson return failed: System\.NullReferenceException: Object reference not set to an instance of an object\."
			));
			InvokePrivate(view, "VocabularyPresenter.BackFromLesson");
			SetPrivateMember(view, "Session", session);
			yield return WaitFor(() => Root.Q<Label>("saveStatus").text.Contains("Не удалось сохранить"));

			Assert.That(Shown("saveStatus"), Is.True);
		}
	}
}