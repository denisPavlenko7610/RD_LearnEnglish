using System;
using System.Linq;
using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	public sealed partial class EverydayView
	{
		private const int PersonalVocabularyPageSize = 8;
		private const string PersonalVocabularyRowPrefix = "personalVocabularyRow";
		private PersonalVocabularySession _personalVocabulary;
		private PersonalEntry[] _visiblePersonalEntries = Array.Empty<PersonalEntry>();
		private int _personalVocabularyPage;
		private bool _personalVocabularyOpen;
		private bool _returnToPersonalVocabulary;
		private bool _personalEditorReturnToLesson;
		private bool _personalEditorReturnToVocabulary;
		private string _editingPersonalEntryId;
		private string _pendingPersonalDeleteId;
		private PersonalSaveAction _pendingPersonalSaveAction;

		private enum PersonalSaveAction
		{
			None,
			Editor,
			List,
			Delete
		}

		private void BindPersonalVocabulary()
		{
			B(Ui.personalVocabularyButton).text = T("personalVocabularyButton");
			B(Ui.personalVocabularyButton).clicked += OpenPersonalVocabulary;
			BindPersonalVocabularyTransfer();
			B(Ui.personalVocabularyBack).text = T("personalVocabularyBack");
			B(Ui.personalVocabularyBack).clicked += BackFromPersonalVocabulary;
			B(Ui.personalVocabularyAdd).text = T("personalVocabularyAdd");
			B(Ui.personalVocabularyAdd).clicked += () => OpenPersonalEntryEditor(string.Empty, string.Empty);
			B(Ui.personalVocabularyRetry).text = T("personalVocabularyRetry");
			B(Ui.personalVocabularyRetry).clicked += RetryPersonalVocabularySave;
			B(Ui.personalVocabularyPrevious).text = T("vocabularyPrevious");
			B(Ui.personalVocabularyPrevious).clicked += () => MovePersonalVocabularyPage(-1);
			B(Ui.personalVocabularyNext).text = T("vocabularyNext");
			B(Ui.personalVocabularyNext).clicked += () => MovePersonalVocabularyPage(1);
			B(Ui.personalEntrySave).text = T("personalVocabularySave");
			B(Ui.personalEntrySave).clicked += SavePersonalEntry;
			B(Ui.personalEntryCancel).text = T("personalVocabularyCancel");
			B(Ui.personalEntryCancel).clicked += CancelPersonalEntryEdit;
			B(Ui.personalDeleteConfirm).text = T("personalVocabularyDelete");
			B(Ui.personalDeleteConfirm).clicked += ConfirmPersonalEntryDelete;
			B(Ui.personalDeleteCancel).text = T("personalVocabularyCancel");
			B(Ui.personalDeleteCancel).clicked += CancelPersonalEntryDelete;
			L(Ui.personalVocabularyTitle).text = T("personalVocabularyTitle");
			L(Ui.personalVocabularyEmpty).text = T("personalVocabularyEmpty");
			L(Ui.personalDeletePrompt).text = T("personalVocabularyDeletePrompt");
			_root.Q<TextField>(nameof(Ui.personalVocabularySearch)).label = T("personalVocabularySearch");
			_root.Q<TextField>(nameof(Ui.personalVocabularySearch)).RegisterValueChangedCallback(_ => RefreshPersonalVocabulary());
			_root.Q<TextField>(nameof(Ui.personalEntryTerm)).label = T("personalEntryTermLabel");
			_root.Q<TextField>(nameof(Ui.personalEntryMeaning)).label = T("personalEntryMeaningLabel");
			_root.Q<TextField>(nameof(Ui.personalEntryExample)).label = T("personalEntryExampleLabel");
			_root.Q<TextField>(nameof(Ui.personalEntrySourceNote)).label = T("personalEntrySourceNoteLabel");

			for (int i = 0; i < PersonalVocabularyPageSize; i++)
			{
				int index = i;
				var row = _root.Q(PersonalVocabularyRowPrefix + i);
				row.Q<Button>(className: "personal-vocabulary-favorite").clicked += () => TogglePersonalFavorite(index);
				row.Q<Button>(className: "personal-vocabulary-edit").text = T("personalVocabularyEdit");
				row.Q<Button>(className: "personal-vocabulary-edit").clicked += () => EditPersonalEntry(index);
				row.Q<Button>(className: "personal-vocabulary-speak").text = T("wordSpeech");
				row.Q<Button>(className: "personal-vocabulary-speak").clicked += () => SpeakPersonalEntry(index);
				row.Q<Button>(className: "personal-vocabulary-practice").text = T("personalVocabularyPractice");
				row.Q<Button>(className: "personal-vocabulary-practice").clicked += () => PracticePersonalEntry(index);
				row.Q<Button>(className: "personal-vocabulary-delete").text = T("personalVocabularyDelete");
				row.Q<Button>(className: "personal-vocabulary-delete").clicked += () => AskDeletePersonalEntry(index);
			}
		}

		private void OpenPersonalVocabulary()
		{
			if (_busy || _personalVocabulary.HasPendingSave ||
				(_session.State != LessonSessionState.Ready && !_session.TryExit()))
				return;

			ClearRehearsal();
			StopWordSpeech();
			_personalVocabularyOpen = true;
			_returnToPersonalVocabulary = false;
			_vocabularyOpen = false;
			_lesson = false;
			_personalEditorReturnToLesson = false;
			_personalEditorReturnToVocabulary = false;
			_progressOpen = false;
			_settingsOpen = false;
			Show(Ui.homeScreen, false);
			Show(Ui.lessonScreen, false);
			Show(Ui.vocabularyScreen, false);
			Show(Ui.settingsScreen, false);
			Show(Ui.personalVocabularyScreen, true);
			Show(Ui.placementScreen, false);
			Show("progressScreen", false);
			Show("storyScreen", false);
			ShowPersonalVocabularyTransferPanel(false);
			_root.Q<TextField>(nameof(Ui.personalVocabularySearch)).value = string.Empty;
			Show(Ui.personalVocabularyList, true);
			Show(Ui.personalEntryForm, false);
			Show(Ui.personalDeleteConfirmation, false);
			L(Ui.personalVocabularyStatus).text = string.Empty;
			RenderPersonalVocabulary();
			SetMainNavigationSelection(MainNavWords);
		}

		private void OpenPersonalEntryFromVocabulary(VocabularyRow row) =>
			OpenPersonalEntryEditor(row.Term, row.Meaning, null, false, true);

		private void OpenPersonalEntryFromExercise()
		{
			var exercise = _session.Current;
			if (exercise == null || string.IsNullOrWhiteSpace(exercise.vocabularyTerm))
				return;

			OpenPersonalEntryEditor(exercise.vocabularyTerm, exercise.vocabularyMeaning, null, true);
		}

		private void OpenPersonalEntryEditor(
			string term,
			string meaning,
			PersonalEntry entry = null,
			bool returnToLesson = false,
			bool returnToVocabulary = false
		)
		{
			if (_busy || !_personalVocabulary.CanWrite)
				return;

			StopWordSpeech();
			_editingPersonalEntryId = entry?.id;
			_personalEditorReturnToLesson = returnToLesson;
			_personalEditorReturnToVocabulary = returnToVocabulary;
			_personalVocabularyOpen = true;
			_vocabularyOpen = false;
			if (returnToLesson)
				_lesson = false;

			Show(Ui.homeScreen, false);
			Show(Ui.lessonScreen, false);
			Show(Ui.vocabularyScreen, false);
			Show(Ui.personalVocabularyScreen, true);
			Show(Ui.personalVocabularyList, false);
			Show(Ui.personalEntryForm, true);
			Show(Ui.personalDeleteConfirmation, false);
			L(Ui.personalEntryFormTitle).text = T(entry == null ? "personalVocabularyNewEntry" : "personalVocabularyEditEntry");
			_root.Q<TextField>(nameof(Ui.personalEntryTerm)).value = entry?.term ?? term ?? string.Empty;
			_root.Q<TextField>(nameof(Ui.personalEntryMeaning)).value = entry?.meaning ?? meaning ?? string.Empty;
			_root.Q<TextField>(nameof(Ui.personalEntryExample)).value = entry?.example ?? string.Empty;
			_root.Q<TextField>(nameof(Ui.personalEntrySourceNote)).value = entry?.sourceNote ?? string.Empty;
			L(Ui.personalVocabularyStatus).text = string.Empty;
			UpdatePersonalVocabularyControls();
		}

		private void SavePersonalEntry()
		{
			if (_busy || !_personalVocabulary.CanWrite)
				return;

			PersistPersonalEntry();
		}

		private async void PersistPersonalEntry()
		{
			_busy = true;
			UpdatePersonalVocabularyControls();
			try
			{
				string term = _root.Q<TextField>(nameof(Ui.personalEntryTerm)).value;
				string meaning = _root.Q<TextField>(nameof(Ui.personalEntryMeaning)).value;
				string example = _root.Q<TextField>(nameof(Ui.personalEntryExample)).value;
				string sourceNote = _root.Q<TextField>(nameof(Ui.personalEntrySourceNote)).value;
				if (string.IsNullOrEmpty(_editingPersonalEntryId))
					await _personalVocabulary.AddAsync(term, meaning, example, sourceNote);
				else
					await _personalVocabulary.UpdateAsync(_editingPersonalEntryId, term, meaning, example, sourceNote);

				RefreshPersonalCurriculum();
				_pendingPersonalSaveAction = PersonalSaveAction.None;
				CompletePersonalEntryFlow();
			}
			catch (Exception error)
			{
				UnityEngine.Debug.LogWarning("Personal vocabulary save failed: " + error.Message);
				_pendingPersonalSaveAction = _personalVocabulary.HasPendingSave
					? PersonalSaveAction.Editor
					: PersonalSaveAction.None;
				L(Ui.personalVocabularyStatus).text = T(
					_personalVocabulary.HasPendingSave ? "personalVocabularySaveError" : "personalVocabularyInvalidEntry"
				);
			}
			finally
			{
				if (this)
				{
					_busy = false;
					UpdatePersonalVocabularyControls();
				}
			}
		}

		private void CompletePersonalEntryFlow()
		{
			bool returnToLesson = _personalEditorReturnToLesson;
			bool returnToVocabulary = _personalEditorReturnToVocabulary;
			_personalEditorReturnToLesson = false;
			_personalEditorReturnToVocabulary = false;
			_editingPersonalEntryId = null;
			Show(Ui.personalEntryForm, false);
			Show(Ui.personalVocabularyList, true);

			if (returnToLesson)
			{
				_personalVocabularyOpen = false;
				_lesson = true;
				Show(Ui.personalVocabularyScreen, false);
				Show(Ui.lessonScreen, true);
				B(Ui.homeButton).text = T(_returnToVocabulary ? "vocabularyReturn" : "homeButton");
				RenderExercise();
				return;
			}

			if (returnToVocabulary)
			{
				_personalVocabularyOpen = false;
				_vocabularyOpen = true;
				Show(Ui.personalVocabularyScreen, false);
				Show(Ui.vocabularyScreen, true);
				RenderVocabulary();
				return;
			}

			_personalVocabularyOpen = true;
			RenderPersonalVocabulary();
		}

		private void CancelPersonalEntryEdit()
		{
			if (_busy || _personalVocabulary.HasPendingSave)
				return;

			_pendingPersonalSaveAction = PersonalSaveAction.None;
			L(Ui.personalVocabularyStatus).text = string.Empty;
			CompletePersonalEntryFlow();
		}

		private void BackFromPersonalVocabulary()
		{
			if (_busy || _personalVocabulary.HasPendingSave)
				return;

			if (!E(Ui.personalEntryForm).ClassListContains(Hidden))
			{
				CancelPersonalEntryEdit();
				return;
			}
			if (!E(Ui.personalDeleteConfirmation).ClassListContains(Hidden))
			{
				CancelPersonalEntryDelete();
				return;
			}
			if (IsPersonalVocabularyTransferPanelOpen())
			{
				ClosePersonalVocabularyTransfer();
				return;
			}

			ShowHome();
		}

		private void RefreshPersonalVocabulary()
		{
			_personalVocabularyPage = 0;
			if (_personalVocabularyOpen && E(Ui.personalEntryForm).ClassListContains(Hidden) &&
				E(Ui.personalDeleteConfirmation).ClassListContains(Hidden))
				RenderPersonalVocabulary();
		}

		private void MovePersonalVocabularyPage(int offset)
		{
			_personalVocabularyPage += offset;
			RenderPersonalVocabulary();
		}

		private void RenderPersonalVocabulary()
		{
			StopWordSpeech();
			string query = _root.Q<TextField>(nameof(Ui.personalVocabularySearch)).value?.Trim() ?? string.Empty;
			var allEntries = _personalVocabulary.Entries;
			_visiblePersonalEntries = allEntries
				.Where(entry => query.Length == 0 || VocabularyMatches(entry.term, query) ||
					VocabularyMatches(entry.meaning, query) || VocabularyMatches(entry.example, query) ||
					VocabularyMatches(entry.sourceNote, query))
				.OrderByDescending(entry => entry.favorite)
				.ThenBy(entry => entry.term, StringComparer.OrdinalIgnoreCase)
				.ThenBy(entry => entry.id, StringComparer.Ordinal)
				.ToArray();

			int pages = Math.Max(1, (_visiblePersonalEntries.Length + PersonalVocabularyPageSize - 1) /
				PersonalVocabularyPageSize);
			_personalVocabularyPage = Math.Clamp(_personalVocabularyPage, 0, pages - 1);
			Show(Ui.personalVocabularyEmpty, _visiblePersonalEntries.Length == 0);
			L(Ui.personalVocabularyEmpty).text = T(allEntries.Length == 0
				? "personalVocabularyEmpty"
				: "personalVocabularyNoMatches");
			Show(Ui.personalVocabularyNotice, _personalVocabulary.WritesBlocked);
			L(Ui.personalVocabularyNotice).text = T("personalVocabularyReadOnly");
			Show(Ui.personalVocabularyRetry, _personalVocabulary.HasPendingSave);
			B(Ui.personalVocabularyPrevious).SetEnabled(_personalVocabularyPage > 0);
			B(Ui.personalVocabularyNext).SetEnabled(_personalVocabularyPage + 1 < pages);
			L(Ui.personalVocabularyPage).text = T("vocabularyPage", _personalVocabularyPage + 1, pages,
				_visiblePersonalEntries.Length);

			for (int i = 0; i < PersonalVocabularyPageSize; i++)
			{
				var row = _root.Q(PersonalVocabularyRowPrefix + i);
				int index = _personalVocabularyPage * PersonalVocabularyPageSize + i;
				bool visible = index < _visiblePersonalEntries.Length;
				row.EnableInClassList(Hidden, !visible);
				if (!visible)
					continue;

				var entry = _visiblePersonalEntries[index];
				row.Q<Label>(className: "personal-vocabulary-term").text = entry.term;
				var details = new[]
					{
						entry.meaning,
						string.IsNullOrWhiteSpace(entry.example) ? null : T("personalVocabularyExample", entry.example),
						string.IsNullOrWhiteSpace(entry.sourceNote) ? null : T("personalVocabularySourceNote", entry.sourceNote)
					}.Where(value => !string.IsNullOrWhiteSpace(value));
				row.Q<Label>(className: "personal-vocabulary-detail").text = string.Join("\n", details);
				row.Q<Button>(className: "personal-vocabulary-favorite").text =
					T(entry.favorite ? "personalVocabularyUnfavorite" : "personalVocabularyFavorite");
				row.Q<Button>(className: "personal-vocabulary-speak")
					.EnableInClassList(Hidden, _wordSpeech?.IsAvailable != true);
				row.Q<Button>(className: "personal-vocabulary-practice")
					.SetEnabled(!_busy && !_session.CheckpointUnavailable && !_personalVocabulary.HasPendingSave);
			}

			_root.Q<ScrollView>(nameof(Ui.personalVocabularyScreen)).scrollOffset = Vector2.zero;
			UpdatePersonalVocabularyControls();
		}

		private void TogglePersonalFavorite(int rowIndex)
		{
			if (!TryGetPersonalEntry(rowIndex, out var entry) || _busy || !_personalVocabulary.CanWrite)
				return;

			PersistFavorite(entry);
		}

		private async void PersistFavorite(PersonalEntry entry)
		{
			_busy = true;
			UpdatePersonalVocabularyControls();
			try
			{
				await _personalVocabulary.SetFavoriteAsync(entry.id, !entry.favorite);
				_pendingPersonalSaveAction = PersonalSaveAction.None;
				RenderPersonalVocabulary();
			}
			catch (Exception error)
			{
				UnityEngine.Debug.LogWarning("Personal vocabulary favorite save failed: " + error.Message);
				_pendingPersonalSaveAction = _personalVocabulary.HasPendingSave ? PersonalSaveAction.List : PersonalSaveAction.None;
				L(Ui.personalVocabularyStatus).text = T("personalVocabularySaveError");
			}
			finally
			{
				if (this)
				{
					_busy = false;
					UpdatePersonalVocabularyControls();
				}
			}
		}

		private void EditPersonalEntry(int rowIndex)
		{
			if (!TryGetPersonalEntry(rowIndex, out var entry))
				return;

			OpenPersonalEntryEditor(entry.term, entry.meaning, entry);
		}

		private void SpeakPersonalEntry(int rowIndex)
		{
			if (TryGetPersonalEntry(rowIndex, out var entry))
				SpeakWord(entry.term, Ui.personalVocabularySpeechStatus);
		}

		private void PracticePersonalEntry(int rowIndex)
		{
			if (!TryGetPersonalEntry(rowIndex, out var entry) || _busy || !_personalVocabulary.CanWrite ||
				_session.CheckpointUnavailable || (_session.State != LessonSessionState.Ready && !_session.TryExit()))
				return;

			RefreshPersonalCurriculum();
			if (_session.CheckpointUnavailable)
			{
				UpdatePersonalVocabularyControls();
				return;
			}

			var unit = _curriculum.PersonalUnitForEntry(entry.id);
			if (unit == null)
				return;

			_session.StartManualPractice(unit, _clock.UtcNow);
			_returnToPersonalVocabulary = true;
			_personalVocabularyOpen = false;
			_lesson = true;
			Show(Ui.personalVocabularyScreen, false);
			Show(Ui.lessonScreen, true);
			RenderExercise();
			ShowIntroduction();
		}

		private void AskDeletePersonalEntry(int rowIndex)
		{
			if (!TryGetPersonalEntry(rowIndex, out var entry) || !_personalVocabulary.CanWrite)
				return;

			_pendingPersonalDeleteId = entry.id;
			L(Ui.personalDeletePrompt).text = T("personalVocabularyDeletePrompt", entry.term);
			Show(Ui.personalVocabularyList, false);
			Show(Ui.personalDeleteConfirmation, true);
			UpdatePersonalVocabularyControls();
		}

		private void CancelPersonalEntryDelete()
		{
			if (_busy || _personalVocabulary.HasPendingSave)
				return;

			_pendingPersonalDeleteId = null;
			Show(Ui.personalDeleteConfirmation, false);
			Show(Ui.personalVocabularyList, true);
			RenderPersonalVocabulary();
		}

		private void ConfirmPersonalEntryDelete()
		{
			if (_busy || !_personalVocabulary.CanWrite || string.IsNullOrEmpty(_pendingPersonalDeleteId))
				return;

			DeletePersonalEntry(_pendingPersonalDeleteId);
		}

		private async void DeletePersonalEntry(string id)
		{
			_busy = true;
			UpdatePersonalVocabularyControls();
			try
			{
				await _personalVocabulary.DeleteAsync(id);
				RefreshPersonalCurriculum();
				_pendingPersonalDeleteId = null;
				_pendingPersonalSaveAction = PersonalSaveAction.None;
				Show(Ui.personalDeleteConfirmation, false);
				Show(Ui.personalVocabularyList, true);
				RenderPersonalVocabulary();
			}
			catch (Exception error)
			{
				UnityEngine.Debug.LogWarning("Personal vocabulary delete failed: " + error.Message);
				_pendingPersonalSaveAction = _personalVocabulary.HasPendingSave ? PersonalSaveAction.Delete : PersonalSaveAction.None;
				L(Ui.personalVocabularyStatus).text = T("personalVocabularySaveError");
			}
			finally
			{
				if (this)
				{
					_busy = false;
					UpdatePersonalVocabularyControls();
				}
			}
		}

		private async void RetryPersonalVocabularySave()
		{
			if (_busy || !_personalVocabulary.HasPendingSave)
				return;

			_busy = true;
			UpdatePersonalVocabularyControls();
			try
			{
				await _personalVocabulary.RetryPendingSaveAsync();
				RefreshPersonalCurriculum();
				var action = _pendingPersonalSaveAction;
				_pendingPersonalSaveAction = PersonalSaveAction.None;
				L(Ui.personalVocabularyStatus).text = string.Empty;
				if (action == PersonalSaveAction.Editor)
					CompletePersonalEntryFlow();
				else if (action == PersonalSaveAction.Delete)
				{
					_pendingPersonalDeleteId = null;
					Show(Ui.personalDeleteConfirmation, false);
					Show(Ui.personalVocabularyList, true);
					RenderPersonalVocabulary();
				}
				else
					RenderPersonalVocabulary();
			}
			catch (Exception error)
			{
				UnityEngine.Debug.LogWarning("Personal vocabulary retry failed: " + error.Message);
				L(Ui.personalVocabularyStatus).text = T("personalVocabularySaveError");
			}
			finally
			{
				if (this)
				{
					_busy = false;
					UpdatePersonalVocabularyControls();
				}
			}
		}

		private bool TryGetPersonalEntry(int rowIndex, out PersonalEntry entry)
		{
			int index = _personalVocabularyPage * PersonalVocabularyPageSize + rowIndex;
			if (index < 0 || index >= _visiblePersonalEntries.Length)
			{
				entry = null;
				return false;
			}

			entry = _visiblePersonalEntries[index];
			return true;
		}

		private void RefreshPersonalCurriculum()
		{
			if (!_session.HasPersonalVocabularySteps)
				_session.UpdatePersonalVocabularyEntries(_personalVocabulary.Entries);
			if (_session.CheckpointUnavailable)
				L(Ui.personalVocabularyStatus).text = T("personalVocabularyCheckpointUnavailable");
		}

		private void UpdatePersonalVocabularyControls()
		{
			bool writable = _personalVocabulary.CanWrite && !_busy;
			Show(Ui.personalVocabularyRetry, _personalVocabulary.HasPendingSave);
			B(Ui.personalVocabularyAdd).SetEnabled(writable);
			B(Ui.personalVocabularyBack).SetEnabled(!_busy && !_personalVocabulary.HasPendingSave);
			B(Ui.personalVocabularyRetry).SetEnabled(!_busy);
			B(Ui.personalEntrySave).SetEnabled(writable);
			B(Ui.personalEntryCancel).SetEnabled(!_busy && !_personalVocabulary.HasPendingSave);
			B(Ui.personalDeleteConfirm).SetEnabled(writable);
			B(Ui.personalDeleteCancel).SetEnabled(!_busy && !_personalVocabulary.HasPendingSave);
			B(Ui.personalVocabularyPrevious).SetEnabled(!_busy && _personalVocabularyPage > 0);
			B(Ui.personalVocabularyNext).SetEnabled(!_busy &&
				(_personalVocabularyPage + 1) * PersonalVocabularyPageSize < _visiblePersonalEntries.Length);
			for (int i = 0; i < PersonalVocabularyPageSize; i++)
			{
				var row = _root.Q(PersonalVocabularyRowPrefix + i);
				row.Q<Button>(className: "personal-vocabulary-favorite").SetEnabled(writable);
				row.Q<Button>(className: "personal-vocabulary-edit").SetEnabled(writable);
				row.Q<Button>(className: "personal-vocabulary-delete").SetEnabled(writable);
				row.Q<Button>(className: "personal-vocabulary-speak").SetEnabled(!_busy);
				row.Q<Button>(className: "personal-vocabulary-practice").SetEnabled(writable && !_session.CheckpointUnavailable);
			}
			for (int i = 0; i < VocabularyPageSize; i++)
				_root.Q(VocabularyRowPrefix + i).Q<Button>(className: "vocabulary-save")
					.SetEnabled(_personalVocabulary.CanWrite && !_busy);
			B(Ui.addExerciseToPersonalVocabulary).SetEnabled(_personalVocabulary.CanWrite && !_busy);
			UpdatePersonalVocabularyTransferControls();
			UpdateMainNavigation();
		}
	}
}