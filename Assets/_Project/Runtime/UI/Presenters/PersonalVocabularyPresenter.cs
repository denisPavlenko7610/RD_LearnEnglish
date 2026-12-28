using System;
using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal sealed class PersonalVocabularyPresenter
	{
		private readonly EverydayView _view;

		internal PersonalVocabularyPresenter(EverydayView view)
		{
			_view = view;
		}

		private const int PersonalVocabularyPageSize = 8;
		private const string PersonalVocabularyRowPrefix = "personalVocabularyRow";
		private const int ResultVocabularyRowCount = 10;
		private const string ResultVocabularyRowPrefix = "doneWord";
		internal PersonalVocabularySession PersonalVocabularySession { get; set; }
		private PersonalEntry[] _visiblePersonalEntries = Array.Empty<PersonalEntry>();
		private readonly List<ResultVocabularyWord> _newSessionVocabulary = new();
		private int _personalVocabularyPage;
		private int _pendingResultVocabularyCount;
		internal bool PersonalVocabularyOpen { get; set; }
		internal bool ReturnToPersonalVocabulary { get; set; }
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
			Delete,
			ResultVocabulary
		}

		private sealed class ResultVocabularyWord
		{
			public string Term { get; }
			public string Meaning { get; }

			public ResultVocabularyWord(string term, string meaning)
			{
				Term = term;
				Meaning = meaning;
			}
		}

		internal void BindPersonalVocabulary()
		{
			_view.B(EverydayUi.personalVocabularyButton).clicked += OpenPersonalVocabulary;
			_view.PersonalVocabularyTransferPresenter.BindPersonalVocabularyTransfer();
			_view.B(EverydayUi.personalVocabularyBack).clicked += BackFromPersonalVocabulary;
			_view.B(EverydayUi.personalVocabularyAdd).text = _view.T("personalVocabularyAdd");
			_view.B(EverydayUi.personalVocabularyAdd).clicked += () => OpenPersonalEntryEditor(string.Empty,
				string.Empty);
			_view.B(EverydayUi.personalVocabularyRetry).text = _view.T("personalVocabularyRetry");
			_view.B(EverydayUi.personalVocabularyRetry).clicked += RetryPersonalVocabularySave;
			_view.B(EverydayUi.personalVocabularyPrevious).text = _view.T("vocabularyPrevious");
			_view.B(EverydayUi.personalVocabularyPrevious).clicked += () => MovePersonalVocabularyPage(-1);
			_view.B(EverydayUi.personalVocabularyNext).text = _view.T("vocabularyNext");
			_view.B(EverydayUi.personalVocabularyNext).clicked += () => MovePersonalVocabularyPage(1);
			_view.B(EverydayUi.personalEntrySave).text = _view.T("personalVocabularySave");
			_view.B(EverydayUi.personalEntrySave).clicked += SavePersonalEntry;
			_view.B(EverydayUi.personalEntryCancel).text = _view.T("personalVocabularyCancel");
			_view.B(EverydayUi.personalEntryCancel).clicked += CancelPersonalEntryEdit;
			_view.B(EverydayUi.personalDeleteConfirm).text = _view.T("personalVocabularyDelete");
			_view.B(EverydayUi.personalDeleteConfirm).clicked += ConfirmPersonalEntryDelete;
			_view.B(EverydayUi.personalDeleteCancel).text = _view.T("personalVocabularyCancel");
			_view.B(EverydayUi.personalDeleteCancel).clicked += CancelPersonalEntryDelete;
			_view.L(EverydayUi.doneWordsTitle).text = _view.T("doneWordsTitle");
			_view.L(EverydayUi.doneWordsNote).text = _view.T("doneWordsNote");
			_view.B(EverydayUi.doneWordsAdd).text = _view.T("doneWordsAdd");
			_view.B(EverydayUi.doneWordsAdd).clicked += AddSelectedResultVocabulary;
			_view.B(EverydayUi.doneWordsRetry).text = _view.T("doneWordsRetry");
			_view.B(EverydayUi.doneWordsRetry).clicked += RetryPersonalVocabularySave;
			_view.L(EverydayUi.personalVocabularyTitle).text = _view.T("personalVocabularyTitle");
			_view.L(EverydayUi.personalVocabularyEmpty).text = _view.T("personalVocabularyEmpty");
			_view.L(EverydayUi.personalDeletePrompt).text = _view.T("personalVocabularyDeletePrompt");
			_view.Root.Q<TextField>(nameof(EverydayUi.personalVocabularySearch)).label =
				_view.T("personalVocabularySearch");
			_view.Root.Q<TextField>(nameof(EverydayUi.personalVocabularySearch)).RegisterValueChangedCallback(_ =>
				RefreshPersonalVocabulary());
			_view.Root.Q<TextField>(nameof(EverydayUi.personalEntryTerm)).label = _view.T("personalEntryTermLabel");
			_view.Root.Q<TextField>(nameof(EverydayUi.personalEntryMeaning)).label =
				_view.T("personalEntryMeaningLabel");
			_view.Root.Q<TextField>(nameof(EverydayUi.personalEntryExample)).label =
				_view.T("personalEntryExampleLabel");
			_view.Root.Q<TextField>(nameof(EverydayUi.personalEntrySourceNote)).label =
				_view.T("personalEntrySourceNoteLabel");
			for (int i = 0; i < ResultVocabularyRowCount; i++)
				_view.Root.Q<Toggle>(ResultVocabularyRowPrefix + i).RegisterValueChangedCallback(_ =>
					UpdateResultVocabularyControls());

			for (int i = 0; i < PersonalVocabularyPageSize; i++)
			{
				int index = i;
				var row = _view.Root.Q(PersonalVocabularyRowPrefix + i);
				row.Q<Button>(className: "personal-vocabulary-favorite").clicked += () => TogglePersonalFavorite(index);
				row.Q<Button>(className: "personal-vocabulary-edit").text = _view.T("personalVocabularyEdit");
				row.Q<Button>(className: "personal-vocabulary-edit").clicked += () => EditPersonalEntry(index);
				_view.VocabularyPresenter.BindWordSpeech(row.Q<Button>(className: "personal-vocabulary-speak"),
					() => TryGetPersonalEntry(index, out var entry) ? entry.term : null,
					EverydayUi.personalVocabularySpeechStatus);
				row.Q<Button>(className: "personal-vocabulary-practice").text = _view.T("personalVocabularyPractice");
				row.Q<Button>(className: "personal-vocabulary-practice").clicked += () => PracticePersonalEntry(index);
				row.Q<Button>(className: "personal-vocabulary-delete").text = _view.T("personalVocabularyDelete");
				row.Q<Button>(className: "personal-vocabulary-delete").clicked += () => AskDeletePersonalEntry(index);
			}
		}

		internal void OpenPersonalVocabulary()
		{
			if (_view.Busy || (_view.Session.State != LessonSessionState.Ready && !_view.Session.TryExit()))
				return;

			_view.RehearsalPresenter.ClearRehearsal();
			PersonalVocabularyOpen = true;
			ReturnToPersonalVocabulary = false;
			_view.VocabularyPresenter.VocabularyOpen = false;
			_view.LessonOpen = false;
			_personalEditorReturnToLesson = false;
			_personalEditorReturnToVocabulary = false;
			_view.ProgressPresenter.ProgressOpen = false;
			_view.SettingsOpen = false;
			_view.Show(EverydayUi.homeScreen, false);
			_view.Show(EverydayUi.lessonScreen, false);
			_view.Show(EverydayUi.vocabularyScreen, false);
			_view.Show(EverydayUi.settingsScreen, false);
			_view.Show(EverydayUi.personalVocabularyScreen, true);
			_view.Show(EverydayUi.placementScreen, false);
			_view.Show("progressScreen", false);
			_view.Show("storyScreen", false);
			_view.PersonalVocabularyTransferPresenter.ShowPersonalVocabularyTransferPanel(false);
			_view.Root.Q<TextField>(nameof(EverydayUi.personalVocabularySearch)).value = string.Empty;
			_view.Show(EverydayUi.personalVocabularyList, true);
			_view.Show(EverydayUi.personalEntryForm, false);
			_view.Show(EverydayUi.personalDeleteConfirmation, false);
			_view.L(EverydayUi.personalVocabularyStatus).text = string.Empty;
			RenderPersonalVocabulary();
		}

		internal void OpenPersonalEntryFromVocabulary(VocabularyPresenter.VocabularyRow row) =>
			OpenPersonalEntryEditor(row.Term, row.Meaning, null, false, true);

		internal void BeginResultVocabularyCapture()
		{
			_newSessionVocabulary.Clear();
		}

		internal void CaptureNewSessionVocabulary()
		{
			var session = _view.Session;
			var exercise = session?.Current;
			if (exercise == null || session.CurrentIsPersonalVocabulary ||
				session.Source is not (SessionPlanner.TodaySource or SessionPlanner.ReviewOnlySource or
					SessionPlanner.ManualPracticeSource) ||
				string.IsNullOrWhiteSpace(exercise.vocabularyTerm) ||
				string.IsNullOrWhiteSpace(exercise.vocabularyMeaning) ||
				session.HasLearningEvidenceForExercise(exercise.id) ||
				_newSessionVocabulary.Count >= ResultVocabularyRowCount)
				return;

			string term = exercise.vocabularyTerm.Trim();
			string meaning = exercise.vocabularyMeaning.Trim();
			if (_newSessionVocabulary.Any(word => SameSense(word.Term, word.Meaning, term, meaning)))
				return;

			_newSessionVocabulary.Add(new ResultVocabularyWord(term, meaning));
		}

		internal void RenderResultVocabulary(string status = null)
		{
			bool hasWords = _newSessionVocabulary.Count > 0;
			_view.Show(EverydayUi.doneWords, hasWords);
			if (!hasWords)
				return;

			var entries = PersonalVocabularySession.Entries;
			for (int i = 0; i < ResultVocabularyRowCount; i++)
			{
				var toggle = _view.Root.Q<Toggle>(ResultVocabularyRowPrefix + i);
				bool visible = i < _newSessionVocabulary.Count;
				toggle.EnableInClassList(EverydayView.Hidden, !visible);
				toggle.SetValueWithoutNotify(false);
				if (!visible)
				{
					toggle.SetEnabled(false);
					continue;
				}

				var word = _newSessionVocabulary[i];
				bool alreadySaved = IsAlreadySaved(entries, word);
				toggle.text = alreadySaved
					? _view.T("doneWordAlreadySaved", word.Term, word.Meaning)
					: word.Term + " — " + word.Meaning;
				toggle.SetEnabled(!alreadySaved);
			}

			string message = status;
			if (string.IsNullOrEmpty(message) && PersonalVocabularySession.WritesBlocked)
				message = _view.T("personalVocabularyReadOnly");
			else if (string.IsNullOrEmpty(message) && PersonalVocabularySession.HasPendingSave &&
				_pendingPersonalSaveAction != PersonalSaveAction.ResultVocabulary)
				message = _view.T("personalVocabularySaveError");
			_view.L(EverydayUi.doneWordsStatus).text = message ?? string.Empty;
			_view.Show(EverydayUi.doneWordsStatus, !string.IsNullOrEmpty(message));
			bool canRetry = PersonalVocabularySession.HasPendingSave &&
				_pendingPersonalSaveAction == PersonalSaveAction.ResultVocabulary;
			_view.Show(EverydayUi.doneWordsRetry, canRetry);
			_view.B(EverydayUi.doneWordsRetry).SetEnabled(canRetry && !_view.Busy);
			UpdateResultVocabularyControls();
		}

		private void AddSelectedResultVocabulary()
		{
			if (_view.Busy || !PersonalVocabularySession.CanWrite)
				return;

			var entries = PersonalVocabularySession.Entries;
			var selected = new List<ResultVocabularyWord>();
			for (int i = 0; i < _newSessionVocabulary.Count; i++)
			{
				var toggle = _view.Root.Q<Toggle>(ResultVocabularyRowPrefix + i);
				var word = _newSessionVocabulary[i];
				if (toggle.value && !IsAlreadySaved(entries, word))
					selected.Add(word);
			}

			if (selected.Count == 0)
				return;

			_pendingResultVocabularyCount = selected.Count;
			PersistResultVocabulary(selected.ToArray());
		}

		private async void PersistResultVocabulary(ResultVocabularyWord[] selected)
		{
			await _view.RunBusyAsync(
				async () =>
				{
					int added = await PersonalVocabularySession.AddManyAsync(
						selected.Select(word => (word.Term, word.Meaning)).ToArray());
					RefreshPersonalCurriculum();
					_pendingPersonalSaveAction = PersonalSaveAction.None;
					_pendingResultVocabularyCount = 0;
					RenderResultVocabulary(added > 0
						? _view.T("doneWordsAdded", added)
						: _view.T("doneWordsAlreadyAdded"));
				},
				UpdateResultVocabularyControls,
				error =>
				{
					Debug.LogWarning("Result vocabulary save failed: " + error);
					bool pending = PersonalVocabularySession.HasPendingSave;
					_pendingPersonalSaveAction = pending
						? PersonalSaveAction.ResultVocabulary
						: PersonalSaveAction.None;
					_view.L(EverydayUi.doneWordsStatus).text = _view.T(
						pending ? "personalVocabularySaveError" : "personalVocabularyInvalidEntry");
					_view.Show(EverydayUi.doneWordsStatus, true);
					_view.Show(EverydayUi.doneWordsRetry, pending);
					UpdateResultVocabularyControls();
				}
			);
		}

		private void UpdateResultVocabularyControls()
		{
			bool selected = false;
			var entries = PersonalVocabularySession.Entries;
			for (int i = 0; i < _newSessionVocabulary.Count; i++)
			{
				var toggle = _view.Root.Q<Toggle>(ResultVocabularyRowPrefix + i);
				selected |= toggle.value && !IsAlreadySaved(entries, _newSessionVocabulary[i]);
			}

			_view.B(EverydayUi.doneWordsAdd).SetEnabled(selected && PersonalVocabularySession.CanWrite &&
				!_view.Busy);
			bool canRetry = PersonalVocabularySession.HasPendingSave &&
				_pendingPersonalSaveAction == PersonalSaveAction.ResultVocabulary;
			_view.B(EverydayUi.doneWordsRetry).SetEnabled(canRetry && !_view.Busy);
		}

		private static bool IsAlreadySaved(IEnumerable<PersonalEntry> entries, ResultVocabularyWord word) =>
			entries.Any(entry => SameSense(entry.term, entry.meaning, word.Term, word.Meaning));

		private static bool SameSense(string firstTerm, string firstMeaning, string secondTerm, string secondMeaning) =>
			string.Equals(firstTerm, secondTerm, StringComparison.OrdinalIgnoreCase) &&
			string.Equals(firstMeaning, secondMeaning, StringComparison.Ordinal);

		internal void OpenPersonalEntryFromExercise()
		{
			var exercise = _view.Session.Current;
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
			if (_view.Busy || !PersonalVocabularySession.CanWrite)
				return;

			_editingPersonalEntryId = entry?.id;
			_personalEditorReturnToLesson = returnToLesson;
			_personalEditorReturnToVocabulary = returnToVocabulary;
			PersonalVocabularyOpen = true;
			_view.VocabularyPresenter.VocabularyOpen = false;
			if (returnToLesson)
				_view.LessonOpen = false;

			_view.Show(EverydayUi.homeScreen, false);
			_view.Show(EverydayUi.lessonScreen, false);
			_view.Show(EverydayUi.vocabularyScreen, false);
			_view.Show(EverydayUi.personalVocabularyScreen, true);
			_view.Show(EverydayUi.personalVocabularyList, false);
			_view.Show(EverydayUi.personalEntryForm, true);
			_view.Show(EverydayUi.personalDeleteConfirmation, false);
			_view.L(EverydayUi.personalEntryFormTitle).text = _view.T(entry == null ? "personalVocabularyNewEntry"
				: "personalVocabularyEditEntry");
			_view.Root.Q<TextField>(nameof(EverydayUi.personalEntryTerm)).value = entry?.term ?? term ?? string.Empty;
			_view.Root.Q<TextField>(nameof(EverydayUi.personalEntryMeaning)).value = entry?.meaning ?? meaning
				?? string.Empty;
			_view.Root.Q<TextField>(nameof(EverydayUi.personalEntryExample)).value = entry?.example ?? string.Empty;
			_view.Root.Q<TextField>(nameof(EverydayUi.personalEntrySourceNote)).value = entry?.sourceNote
				?? string.Empty;
			_view.L(EverydayUi.personalVocabularyStatus).text = string.Empty;
			UpdatePersonalVocabularyControls();
		}

		private void SavePersonalEntry()
		{
			if (_view.Busy || !PersonalVocabularySession.CanWrite)
				return;

			PersistPersonalEntry();
		}

		private async void PersistPersonalEntry()
		{
			await _view.RunBusyAsync(
				async () =>
				{
					string term = _view.Root.Q<TextField>(nameof(EverydayUi.personalEntryTerm)).value;
					string meaning = _view.Root.Q<TextField>(nameof(EverydayUi.personalEntryMeaning)).value;
					string example = _view.Root.Q<TextField>(nameof(EverydayUi.personalEntryExample)).value;
					string sourceNote = _view.Root.Q<TextField>(nameof(EverydayUi.personalEntrySourceNote)).value;
					if (string.IsNullOrEmpty(_editingPersonalEntryId))
						await PersonalVocabularySession.AddAsync(term, meaning, example, sourceNote);
					else
						await PersonalVocabularySession.UpdateAsync(_editingPersonalEntryId, term, meaning, example,
							sourceNote);

					RefreshPersonalCurriculum();
					_pendingPersonalSaveAction = PersonalSaveAction.None;
					CompletePersonalEntryFlow();
				},
				UpdatePersonalVocabularyControls,
				error =>
				{
					UnityEngine.Debug.LogWarning("Personal vocabulary save failed: " + error);
					_pendingPersonalSaveAction = PersonalVocabularySession.HasPendingSave
						? PersonalSaveAction.Editor
						: PersonalSaveAction.None;
					_view.L(EverydayUi.personalVocabularyStatus).text = _view.T(
						PersonalVocabularySession.HasPendingSave ? "personalVocabularySaveError"
						: "personalVocabularyInvalidEntry"
					);
				}
			);
		}

		private void CompletePersonalEntryFlow()
		{
			bool returnToLesson = _personalEditorReturnToLesson;
			bool returnToVocabulary = _personalEditorReturnToVocabulary;
			_personalEditorReturnToLesson = false;
			_personalEditorReturnToVocabulary = false;
			_editingPersonalEntryId = null;
			_view.Show(EverydayUi.personalEntryForm, false);
			_view.Show(EverydayUi.personalVocabularyList, true);

			if (returnToLesson)
			{
				PersonalVocabularyOpen = false;
				_view.LessonOpen = true;
				_view.Show(EverydayUi.personalVocabularyScreen, false);
				_view.Show(EverydayUi.lessonScreen, true);
				_view.ExercisePresenter.RenderExercise();
				return;
			}

			if (returnToVocabulary)
			{
				PersonalVocabularyOpen = false;
				_view.VocabularyPresenter.VocabularyOpen = true;
				_view.Show(EverydayUi.personalVocabularyScreen, false);
				_view.Show(EverydayUi.vocabularyScreen, true);
				_view.VocabularyPresenter.RenderVocabulary();
				return;
			}

			PersonalVocabularyOpen = true;
			RenderPersonalVocabulary();
		}

		private void CancelPersonalEntryEdit()
		{
			if (_view.Busy || PersonalVocabularySession.HasPendingSave)
				return;

			_pendingPersonalSaveAction = PersonalSaveAction.None;
			_view.L(EverydayUi.personalVocabularyStatus).text = string.Empty;
			CompletePersonalEntryFlow();
		}

		internal void RenderBack()
		{
			bool editing = !_view.E(EverydayUi.personalEntryForm).ClassListContains(EverydayView.Hidden);
			bool layerOpen = editing ||
				!_view.E(EverydayUi.personalDeleteConfirmation).ClassListContains(EverydayView.Hidden) ||
				_view.PersonalVocabularyTransferPresenter.IsPersonalVocabularyTransferPanelOpen();
			string label = _view.NavigationPresenter.HomeLabel();
			if (editing && _personalEditorReturnToLesson)
				label = _view.T("backToLesson");
			else if (editing && _personalEditorReturnToVocabulary)
				label = _view.T("vocabularyReturn");
			else if (layerOpen)
				label = _view.T("personalVocabularyReturn");

			_view.B(EverydayUi.personalVocabularyBack).text = label;
		}

		internal void BackFromPersonalVocabulary()
		{
			if (_view.Busy || PersonalVocabularySession.HasPendingSave)
				return;

			if (!_view.E(EverydayUi.personalEntryForm).ClassListContains(EverydayView.Hidden))
			{
				CancelPersonalEntryEdit();
				return;
			}
			if (!_view.E(EverydayUi.personalDeleteConfirmation).ClassListContains(EverydayView.Hidden))
			{
				CancelPersonalEntryDelete();
				return;
			}
			if (_view.PersonalVocabularyTransferPresenter.IsPersonalVocabularyTransferPanelOpen())
			{
				_view.PersonalVocabularyTransferPresenter.ClosePersonalVocabularyTransfer();
				return;
			}

			_view.ShowHome();
		}

		private void RefreshPersonalVocabulary()
		{
			_personalVocabularyPage = 0;
			if (PersonalVocabularyOpen &&
				_view.E(EverydayUi.personalEntryForm).ClassListContains(EverydayView.Hidden) &&
				_view.E(EverydayUi.personalDeleteConfirmation).ClassListContains(EverydayView.Hidden))
				RenderPersonalVocabulary();
		}

		private void MovePersonalVocabularyPage(int offset)
		{
			_personalVocabularyPage += offset;
			RenderPersonalVocabulary();
		}

		internal void RenderPersonalVocabulary()
		{
			_view.VocabularyPresenter.StopWordSpeech();
			_view.VocabularyPresenter.RefreshWordSpeechAvailability();
			string query = _view.Root.Q<TextField>(nameof(EverydayUi.personalVocabularySearch)).value?.Trim()
				?? string.Empty;
			var allEntries = PersonalVocabularySession.Entries;
			_visiblePersonalEntries = allEntries
				.Where(entry => query.Length == 0 || VocabularyPresenter.VocabularyMatches(entry.term, query) ||
					VocabularyPresenter.VocabularyMatches(entry.meaning, query) ||
					VocabularyPresenter.VocabularyMatches(entry.example, query) ||
					VocabularyPresenter.VocabularyMatches(entry.sourceNote, query))
				.OrderByDescending(entry => entry.favorite)
				.ThenBy(entry => entry.term, StringComparer.OrdinalIgnoreCase)
				.ThenBy(entry => entry.id, StringComparer.Ordinal)
				.ToArray();

			int pages = Math.Max(1, (_visiblePersonalEntries.Length + PersonalVocabularyPageSize - 1) /
				PersonalVocabularyPageSize);
			_personalVocabularyPage = Math.Clamp(_personalVocabularyPage, 0, pages - 1);
			_view.Show(EverydayUi.personalVocabularyEmpty, _visiblePersonalEntries.Length == 0);
			_view.L(EverydayUi.personalVocabularyEmpty).text = _view.T(allEntries.Length == 0
				? "personalVocabularyEmpty"
				: "personalVocabularyNoMatches");
			_view.Show(EverydayUi.personalVocabularyNotice, PersonalVocabularySession.WritesBlocked);
			_view.L(EverydayUi.personalVocabularyNotice).text = _view.T("personalVocabularyReadOnly");
			_view.Show(EverydayUi.personalVocabularyRetry, PersonalVocabularySession.HasPendingSave);
			_view.B(EverydayUi.personalVocabularyPrevious).SetEnabled(_personalVocabularyPage > 0);
			_view.B(EverydayUi.personalVocabularyNext).SetEnabled(_personalVocabularyPage + 1 < pages);
			_view.L(EverydayUi.personalVocabularyPage).text = _view.T("vocabularyPage", _personalVocabularyPage + 1,
				pages,
				_visiblePersonalEntries.Length);

			for (int i = 0; i < PersonalVocabularyPageSize; i++)
			{
				var row = _view.Root.Q(PersonalVocabularyRowPrefix + i);
				int index = _personalVocabularyPage * PersonalVocabularyPageSize + i;
				bool visible = index < _visiblePersonalEntries.Length;
				row.EnableInClassList(EverydayView.Hidden, !visible);
				if (!visible)
					continue;

				var entry = _visiblePersonalEntries[index];
				row.Q<Label>(className: "personal-vocabulary-term").text = entry.term;
				var details = new[]
					{
						entry.meaning,
						string.IsNullOrWhiteSpace(entry.example) ? null : _view.T("personalVocabularyExample",
						entry.example),
						string.IsNullOrWhiteSpace(entry.sourceNote) ? null : _view.T("personalVocabularySourceNote",
						entry.sourceNote)
					}.Where(value => !string.IsNullOrWhiteSpace(value));
				row.Q<Label>(className: "personal-vocabulary-detail").text = string.Join("\n", details);
				row.Q<Button>(className: "personal-vocabulary-favorite").text =
					_view.T(entry.favorite ? "personalVocabularyUnfavorite" : "personalVocabularyFavorite");
				row.Q<Button>(className: "personal-vocabulary-practice")
					.SetEnabled(!_view.Busy && !_view.Session.CheckpointUnavailable &&
						!PersonalVocabularySession.HasPendingSave);
			}

			_view.Root.Q<ScrollView>(nameof(EverydayUi.personalVocabularyScreen)).scrollOffset = Vector2.zero;
			UpdatePersonalVocabularyControls();
		}

		private void TogglePersonalFavorite(int rowIndex)
		{
			if (!TryGetPersonalEntry(rowIndex, out var entry) || _view.Busy || !PersonalVocabularySession.CanWrite)
				return;

			PersistFavorite(entry);
		}

		private async void PersistFavorite(PersonalEntry entry)
		{
			await _view.RunBusyAsync(
				async () =>
				{
					await PersonalVocabularySession.SetFavoriteAsync(entry.id, !entry.favorite);
					_pendingPersonalSaveAction = PersonalSaveAction.None;
					RenderPersonalVocabulary();
				},
				UpdatePersonalVocabularyControls,
				error =>
				{
					UnityEngine.Debug.LogWarning("Personal vocabulary favorite save failed: " + error);
					_pendingPersonalSaveAction = PersonalVocabularySession.HasPendingSave ? PersonalSaveAction.List
						: PersonalSaveAction.None;
					_view.L(EverydayUi.personalVocabularyStatus).text = _view.T("personalVocabularySaveError");
				}
			);
		}

		private void EditPersonalEntry(int rowIndex)
		{
			if (!TryGetPersonalEntry(rowIndex, out var entry))
				return;

			OpenPersonalEntryEditor(entry.term, entry.meaning, entry);
		}


		private void PracticePersonalEntry(int rowIndex)
		{
			if (!TryGetPersonalEntry(rowIndex, out var entry) || _view.Busy || !PersonalVocabularySession.CanWrite ||
				_view.Session.CheckpointUnavailable || (_view.Session.State != LessonSessionState.Ready &&
				!_view.Session.TryExit()))
				return;

			RefreshPersonalCurriculum();
			if (_view.Session.CheckpointUnavailable)
			{
				UpdatePersonalVocabularyControls();
				return;
			}

			var unit = _view.Curriculum.PersonalUnitForEntry(entry.id);
			if (unit == null)
				return;

			BeginResultVocabularyCapture();
			_view.Session.StartManualPractice(unit, _view.Clock.UtcNow);
			ReturnToPersonalVocabulary = true;
			PersonalVocabularyOpen = false;
			_view.LessonOpen = true;
			_view.Show(EverydayUi.personalVocabularyScreen, false);
			_view.Show(EverydayUi.lessonScreen, true);
			_view.ExercisePresenter.RenderExercise();
			_view.ShowIntroduction();
		}

		private void AskDeletePersonalEntry(int rowIndex)
		{
			if (!TryGetPersonalEntry(rowIndex, out var entry) || !PersonalVocabularySession.CanWrite)
				return;

			_pendingPersonalDeleteId = entry.id;
			_view.L(EverydayUi.personalDeletePrompt).text = _view.T("personalVocabularyDeletePrompt", entry.term);
			_view.Show(EverydayUi.personalVocabularyList, false);
			_view.Show(EverydayUi.personalDeleteConfirmation, true);
			UpdatePersonalVocabularyControls();
		}

		private void CancelPersonalEntryDelete()
		{
			if (_view.Busy || PersonalVocabularySession.HasPendingSave)
				return;

			_pendingPersonalDeleteId = null;
			_view.Show(EverydayUi.personalDeleteConfirmation, false);
			_view.Show(EverydayUi.personalVocabularyList, true);
			RenderPersonalVocabulary();
		}

		private void ConfirmPersonalEntryDelete()
		{
			if (_view.Busy || !PersonalVocabularySession.CanWrite || string.IsNullOrEmpty(_pendingPersonalDeleteId))
				return;

			DeletePersonalEntry(_pendingPersonalDeleteId);
		}

		private async void DeletePersonalEntry(string id)
		{
			await _view.RunBusyAsync(
				async () =>
				{
					await PersonalVocabularySession.DeleteAsync(id);
					RefreshPersonalCurriculum();
					_pendingPersonalDeleteId = null;
					_pendingPersonalSaveAction = PersonalSaveAction.None;
					_view.Show(EverydayUi.personalDeleteConfirmation, false);
					_view.Show(EverydayUi.personalVocabularyList, true);
					RenderPersonalVocabulary();
				},
				UpdatePersonalVocabularyControls,
				error =>
				{
					UnityEngine.Debug.LogWarning("Personal vocabulary delete failed: " + error);
					_pendingPersonalSaveAction = PersonalVocabularySession.HasPendingSave ? PersonalSaveAction.Delete
						: PersonalSaveAction.None;
					_view.L(EverydayUi.personalVocabularyStatus).text = _view.T("personalVocabularySaveError");
				}
			);
		}

		private async void RetryPersonalVocabularySave()
		{
			if (_view.Busy || !PersonalVocabularySession.HasPendingSave)
				return;

			await _view.RunBusyAsync(
				async () =>
				{
					await PersonalVocabularySession.RetryPendingSaveAsync();
					RefreshPersonalCurriculum();
					var action = _pendingPersonalSaveAction;
					_pendingPersonalSaveAction = PersonalSaveAction.None;
					if (action == PersonalSaveAction.Editor)
						CompletePersonalEntryFlow();
					else if (action == PersonalSaveAction.Delete)
					{
						_pendingPersonalDeleteId = null;
						_view.Show(EverydayUi.personalDeleteConfirmation, false);
						_view.Show(EverydayUi.personalVocabularyList, true);
						RenderPersonalVocabulary();
					}
					else if (action == PersonalSaveAction.ResultVocabulary)
					{
						int added = _pendingResultVocabularyCount;
						_pendingResultVocabularyCount = 0;
						if (PersonalVocabularyOpen)
						{
							RenderPersonalVocabulary();
							_view.L(EverydayUi.personalVocabularyStatus).text = _view.T("doneWordsAdded", added);
						}
						else
							RenderResultVocabulary(_view.T("doneWordsAdded", added));
					}
					else
						RenderPersonalVocabulary();
				},
				() =>
				{
					UpdatePersonalVocabularyControls();
					UpdateResultVocabularyControls();
				},
				error =>
				{
					UnityEngine.Debug.LogWarning("Personal vocabulary retry failed: " + error);
					_view.L(EverydayUi.personalVocabularyStatus).text = _view.T("personalVocabularySaveError");
					if (_pendingPersonalSaveAction == PersonalSaveAction.ResultVocabulary)
					{
						_view.L(EverydayUi.doneWordsStatus).text = _view.T("personalVocabularySaveError");
						_view.Show(EverydayUi.doneWordsStatus, true);
						_view.Show(EverydayUi.doneWordsRetry, true);
						UpdateResultVocabularyControls();
					}
				}
			);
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
			bool planStepsDropped = !_view.Session.HasPersonalVocabularySteps &&
				_view.Session.UpdatePersonalVocabularyEntries(PersonalVocabularySession.Entries);
			_view.L(EverydayUi.personalVocabularyStatus).text = _view.Session.CheckpointUnavailable
				? _view.T("personalVocabularyCheckpointUnavailable")
				: planStepsDropped ? _view.T("personalVocabularyPlanStepsDropped") : string.Empty;
		}

		internal void UpdatePersonalVocabularyControls()
		{
			bool writable = PersonalVocabularySession.CanWrite && !_view.Busy;
			_view.Show(EverydayUi.personalVocabularyRetry, PersonalVocabularySession.HasPendingSave);
			_view.B(EverydayUi.personalVocabularyAdd).SetEnabled(writable);
			_view.B(EverydayUi.personalVocabularyBack).SetEnabled(!_view.Busy &&
				!PersonalVocabularySession.HasPendingSave);
			_view.B(EverydayUi.personalVocabularyRetry).SetEnabled(!_view.Busy);
			_view.B(EverydayUi.personalEntrySave).SetEnabled(writable);
			_view.B(EverydayUi.personalEntryCancel).SetEnabled(!_view.Busy &&
				!PersonalVocabularySession.HasPendingSave);
			_view.B(EverydayUi.personalDeleteConfirm).SetEnabled(writable);
			_view.B(EverydayUi.personalDeleteCancel).SetEnabled(!_view.Busy &&
				!PersonalVocabularySession.HasPendingSave);
			_view.B(EverydayUi.personalVocabularyPrevious).SetEnabled(!_view.Busy && _personalVocabularyPage > 0);
			_view.B(EverydayUi.personalVocabularyNext).SetEnabled(!_view.Busy &&
				(_personalVocabularyPage + 1) * PersonalVocabularyPageSize < _visiblePersonalEntries.Length);
			for (int i = 0; i < PersonalVocabularyPageSize; i++)
			{
				var row = _view.Root.Q(PersonalVocabularyRowPrefix + i);
				row.Q<Button>(className: "personal-vocabulary-favorite").SetEnabled(writable);
				row.Q<Button>(className: "personal-vocabulary-edit").SetEnabled(writable);
				row.Q<Button>(className: "personal-vocabulary-delete").SetEnabled(writable);
				row.Q<Button>(className: "personal-vocabulary-speak").SetEnabled(!_view.Busy);
				row.Q<Button>(className: "personal-vocabulary-practice").SetEnabled(writable &&
					!_view.Session.CheckpointUnavailable);
			}
			for (int i = 0; i < VocabularyPresenter.VocabularyPageSize; i++)
				_view.Root.Q(VocabularyPresenter.VocabularyRowPrefix + i).Q<Button>(className: "vocabulary-save")
					.SetEnabled(PersonalVocabularySession.CanWrite && !_view.Busy);
			_view.B(EverydayUi.addExerciseToPersonalVocabulary).SetEnabled(PersonalVocabularySession.CanWrite &&
				!_view.Busy);
			_view.PersonalVocabularyTransferPresenter.UpdatePersonalVocabularyTransferControls();
			_view.NavigationPresenter.UpdateMainNavigation();
		}
	}
}