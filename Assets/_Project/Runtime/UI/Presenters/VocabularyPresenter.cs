using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine.UIElements;
using LearnEnglish.Core;

namespace LearnEnglish
{
	internal sealed class VocabularyPresenter
	{
		private readonly EverydayView _view;

		internal VocabularyPresenter(EverydayView view)
		{
			_view = view;
		}

		internal const int VocabularyPageSize = 8;
		internal const string VocabularyRowPrefix = "vocabularyRow";
		private const int PhrasebookScope = 3;
		private const int PictureVocabularyScope = 4;
		private const string PictureNatureTheme = PictureVocabularyCatalog.NatureTheme;
		private const string PictureVocabularyResourcePath = "PictureVocabulary";
		private VocabularyRow[] _vocabulary;
		private VocabularyRow[] _visibleVocabulary;
		private VocabularyRow[] _pictureVocabulary;
		private int _vocabularyPage;
		private int _openRow = -1;
		internal bool VocabularyOpen { get; set; }
		internal bool ReturnToVocabulary { get; set; }
		private readonly List<Button> _wordSpeechButtons = new();
		internal IWordSpeech WordSpeech { get; set; }
		private bool _wordSpeechAvailable;

		internal sealed class VocabularyRow
		{
			public string Term { get; }
			public string Meaning { get; }
			public string Level { get; }
			public string Kind { get; }
			public string PartOfSpeech { get; }
			public int Rank { get; }
			public Unit Unit { get; }
			public Exercise Exercise { get; }
			public string Theme { get; }
			public string PictureId { get; }

			public VocabularyRow(Unit unit, Exercise exercise)
			{
				Term = exercise.vocabularyTerm;
				Meaning = exercise.vocabularyMeaning;
				Level = unit.level;
				Kind = exercise.vocabularyKind;
				Unit = unit;
				Exercise = exercise;
				Theme = unit.theme;
			}

			public VocabularyRow(VocabularyReferenceEntry entry)
			{
				Term = entry.term;
				Meaning = entry.meaning;
				Level = entry.level;
				Kind = "words";
				PartOfSpeech = entry.pos;
				Rank = entry.rank;
			}

			public VocabularyRow(PictureVocabularyEntry entry)
			{
				PictureId = string.IsNullOrEmpty(entry.image) ? entry.id : entry.image;
				Rank = entry.rank;
				Term = entry.term;
				Meaning = entry.meaning;
				Theme = entry.theme;
			}
		}

		internal void BindVocabulary()
		{
			_pictureVocabulary = _view.PictureVocabularyCatalog.entries
				.Select(entry => new VocabularyRow(entry))
				.OrderBy(row => row.Rank > 0 ? row.Rank : int.MaxValue)
				.ThenBy(row => row.Term, StringComparer.OrdinalIgnoreCase).ToArray();
			var practice = _view.Curriculum.units.SelectMany(unit => unit.exercises
				.Where(exercise => !string.IsNullOrEmpty(exercise.vocabularyTerm))
				.Select(exercise => new VocabularyRow(unit, exercise))
			);
			var reference = _view.Curriculum.vocabularyReference.entries.Select(entry => new VocabularyRow(entry));
			_vocabulary = practice.Concat(reference)
				.OrderBy(x => x.Level)
				.ThenBy(x => x.Exercise == null)
				.ThenBy(x => x.Rank == 0 ? int.MaxValue : x.Rank)
				.ThenBy(x => x.Term, StringComparer.OrdinalIgnoreCase).ToArray();

			foreach (EverydayUi id in new[]
				{
					EverydayUi.vocabularyPrevious, EverydayUi.vocabularyNext
				})
			{
				_view.B(id).text = _view.T(id.ToString());
			}
			foreach (EverydayUi id in new[] { EverydayUi.vocabularyTitle, EverydayUi.vocabularyEmpty,
				EverydayUi.vocabularySources })
			{
				_view.L(id).text = _view.T(id.ToString());
			}
			_view.B(EverydayUi.vocabularyButton).clicked += () =>
			{
				if (VocabularyFilter(EverydayUi.vocabularyScope).index == PictureVocabularyScope)
					OpenVocabularyScope(0);
				else
					OpenVocabulary();
			};
			_view.B(EverydayUi.phrasebookButton).clicked += () => OpenVocabularyScope(PhrasebookScope);
			_view.B(EverydayUi.pictureVocabularyButton).clicked += () => OpenVocabularyScope(PictureVocabularyScope);
			BindWordSpeech(_view.B(EverydayUi.pictureVocabularySpeak), () => _visibleVocabulary[_vocabularyPage].Term,
				EverydayUi.vocabularySpeechStatus);
			_view.B(EverydayUi.pictureVocabularySave).text = _view.T("personalVocabularyAdd");
			_view.B(EverydayUi.pictureVocabularySave).clicked += () =>
				_view.PersonalVocabularyPresenter.OpenPersonalEntryFromVocabulary(_visibleVocabulary[_vocabularyPage]);
			_view.Root.Q<Foldout>(nameof(EverydayUi.pictureAttributionLicense)).text =
				_view.T("pictureAttributionLicense");
			_view.L(EverydayUi.pictureAttributionText).text = UnityEngine.Resources.Load<UnityEngine.TextAsset>(
				PictureVocabularyResourcePath + "/TablerIconsLicense"
			)?.text;
			_view.B(EverydayUi.vocabularyBack).clicked += _view.ShowHome;
			_view.B(EverydayUi.vocabularyPrevious).clicked += () => MoveVocabularyPage(-1);
			_view.B(EverydayUi.vocabularyNext).clicked += () => MoveVocabularyPage(1);
			var search = _view.Root.Q<TextField>(nameof(EverydayUi.vocabularySearch));
			search.label = _view.T("vocabularySearch");
			search.RegisterValueChangedCallback(_ => RefreshVocabulary());
			BindVocabularyFilter(EverydayUi.vocabularyLevel, _view.T("vocabularyAllLevels"), "A0", "A1", "A2", "B1",
				"B2", "C1");
			BindVocabularyFilter(
				EverydayUi.vocabularyKind,
				_view.T("vocabularyAllKinds"),
				_view.T("vocabularyKind_words"),
				_view.T("vocabularyKind_expressions"),
				_view.T("vocabularyKind_phrasal")
			);
			BindVocabularyFilter(
				EverydayUi.vocabularyScope,
				_view.T("vocabularyWithPractice"),
				_view.T("vocabularyWholeCatalog"),
				_view.T("vocabularyDue"),
				_view.T("vocabularyPhrasebook"),
				_view.T("vocabularyWithPictures")
			);
			BindVocabularyFilter(
				EverydayUi.vocabularyTheme,
				new[] { _view.T("vocabularyAllThemes") }.Concat(Themes.Ids.Select(x => _view.T("subject_" +
				x))).ToArray()
			);

			for (int i = 0; i < VocabularyPageSize; i++)
			{
				int index = i;
				var row = _view.Root.Q(VocabularyRowPrefix + i);
				row.Q<Button>(className: "vocabulary-entry").clicked += () => ToggleVocabularyRow(index);
				var action = row.Q<Button>(className: "vocabulary-practice");
				action.text = _view.T("vocabularyPractice");
				action.clicked += () =>
					OpenVocabularyExercise(_visibleVocabulary[_vocabularyPage * VocabularyPageSize + index]);
				var speak = row.Q<Button>(className: "vocabulary-speak");
				BindWordSpeech(speak,
					() => _visibleVocabulary[_vocabularyPage * VocabularyPageSize + index].Term,
					EverydayUi.vocabularySpeechStatus);
				speak.text = string.Empty;
				speak.tooltip = _view.T("wordSpeech");
				var save = row.Q<Button>(className: "vocabulary-save");
				save.text = _view.T("personalVocabularyAdd");
				save.clicked += () => _view.PersonalVocabularyPresenter.OpenPersonalEntryFromVocabulary(
					_visibleVocabulary[_vocabularyPage * VocabularyPageSize + index]
				);
			}
			_view.B(EverydayUi.addExerciseToPersonalVocabulary).text = _view.T("personalVocabularyAddFromExercise");
			_view.B(EverydayUi.addExerciseToPersonalVocabulary).clicked +=
				_view.PersonalVocabularyPresenter.OpenPersonalEntryFromExercise;
			_view.PersonalVocabularyPresenter.BindPersonalVocabulary();
		}

		internal void BindWordSpeech(Button button, Func<string> term, EverydayUi status)
		{
			button.text = _view.T("wordSpeech");
			button.clicked += () => SpeakWord(term(), status);
			_wordSpeechButtons.Add(button);
		}

		internal void RefreshWordSpeechAvailability()
		{
			bool available = WordSpeech?.IsAvailable == true;
			if (_wordSpeechAvailable == available)
				return;

			_wordSpeechAvailable = available;
			foreach (var button in _wordSpeechButtons)
				button.EnableInClassList(EverydayView.Hidden, !available);
		}

		private void SpeakWord(string term, EverydayUi status)
		{
			if (string.IsNullOrWhiteSpace(term))
				return;

			bool started = false;
			try
			{
				started = WordSpeech?.TrySpeak(term) == true;
			}
			catch (Exception error)
			{
				UnityEngine.Debug.LogWarning("Offline pronunciation failed: " + error);
			}

			var label = _view.L(status);
			label.text = started ? string.Empty : _view.T("wordSpeechFailed");
			label.EnableInClassList(EverydayView.Hidden, started);
		}

		internal void StopWordSpeech()
		{
			if (WordSpeech == null || _view.Root == null)
				return;

			WordSpeech.Stop();
			_view.L(EverydayUi.vocabularySpeechStatus).AddToClassList(EverydayView.Hidden);
			_view.L(EverydayUi.personalVocabularySpeechStatus).AddToClassList(EverydayView.Hidden);
		}

		private void BindVocabularyFilter(EverydayUi id, params string[] choices)
		{
			var field = VocabularyFilter(id);
			field.label = _view.T(id.ToString());
			field.choices = choices.ToList();
			field.index = 0;
			field.RegisterValueChangedCallback(_ => RefreshVocabulary());
		}

		private DropdownField VocabularyFilter(EverydayUi id) => _view.Root.Q<DropdownField>(id.ToString());

		private void OpenVocabularyScope(int scope)
		{
			foreach (EverydayUi id in new[] { EverydayUi.vocabularyLevel, EverydayUi.vocabularyKind,
			EverydayUi.vocabularyTheme })
				VocabularyFilter(id).index = 0;

			VocabularyFilter(EverydayUi.vocabularyScope).index = scope;
			_view.Root.Q<TextField>(nameof(EverydayUi.vocabularySearch)).value = string.Empty;
			_vocabularyPage = 0;
			OpenVocabulary();
		}

		internal void OpenVocabulary()
		{
			if (_view.PersonalVocabularyPresenter.PersonalVocabularySession.HasPendingSave)
				return;
			if (_view.Session.State != LessonSessionState.Ready && !_view.Session.TryExit())
				return;

			_view.RehearsalPresenter.ClearRehearsal();
			VocabularyOpen = true;
			_view.PersonalVocabularyPresenter.PersonalVocabularyOpen = false;
			_view.LessonOpen = false;
			ReturnToVocabulary = false;
			_view.Show(EverydayUi.homeScreen, false);
			_view.Show(EverydayUi.lessonScreen, false);
			_view.Show(EverydayUi.vocabularyScreen, true);
			_view.Show(EverydayUi.personalVocabularyScreen, false);
			_view.B(EverydayUi.vocabularyBack).text = _view.NavigationPresenter.HomeLabel();
			RenderVocabulary();
		}

		private void RefreshVocabulary()
		{
			_vocabularyPage = 0;
			if (VocabularyOpen)
			{
				RenderVocabulary();
			}
		}

		private void MoveVocabularyPage(int offset)
		{
			_vocabularyPage += offset;
			RenderVocabulary();
		}

		private void ToggleVocabularyRow(int index)
		{
			_openRow = _openRow == index ? -1 : index;
			ShowOpenVocabularyRow();
		}

		private void ShowOpenVocabularyRow()
		{
			for (int i = 0; i < VocabularyPageSize; i++)
				_view.Root.Q(VocabularyRowPrefix + i).Q(className: "vocabulary-actions")
					.EnableInClassList(EverydayView.Hidden, i != _openRow);
		}

		internal void RenderVocabulary()
		{
			StopWordSpeech();
			_openRow = -1;
			ShowOpenVocabularyRow();
			RefreshWordSpeechAvailability();
			var evidence = _view.Session.Profile.items.ToDictionary(x => x.id);
			var now = _view.Clock.UtcNow;
			var level = VocabularyFilter(EverydayUi.vocabularyLevel);
			string kind = VocabularyFilter(EverydayUi.vocabularyKind).index switch
			{
				1 => "words",
				2 => "expressions",
				3 => "phrasal",
				_ => null
			};
			int scope = VocabularyFilter(EverydayUi.vocabularyScope).index;
			bool pictures = scope == PictureVocabularyScope;
			string theme = VocabularyTheme(pictures);
			string query = _view.Root.Q<TextField>(nameof(EverydayUi.vocabularySearch)).value?.Trim() ?? string.Empty;
			var rows = pictures ? _pictureVocabulary : _vocabulary;
			_visibleVocabulary = rows.Where(row =>
					(pictures || level.index == 0 || row.Level == level.value) &&
					(pictures || kind == null || row.Kind == kind) &&
					(theme == null || row.Theme == theme) &&
					(pictures || scope == 1 || row.Exercise != null) &&
					(scope != PhrasebookScope ||
						(evidence.TryGetValue(row.Exercise.id, out var recalledProgress) &&
							LearningPolicy.InPhrasebook(recalledProgress))) &&
					(scope != 2 ||
						(evidence.TryGetValue(row.Exercise.id, out var progress) &&
							LearningPolicy.NeedsReview(progress, now))) &&
					(query.Length == 0 || VocabularyMatches(row.Term, query) || VocabularyMatches(row.Meaning, query))
				)
				.OrderByDescending(row => string.Equals(row.Term, query, StringComparison.OrdinalIgnoreCase))
				.ThenBy(row => scope == PhrasebookScope ? Array.IndexOf(Themes.Ids, row.Unit.theme) : 0)
				.ToArray();

			int pageSize = pictures ? 1 : VocabularyPageSize;
			int pages = Math.Max(1, (_visibleVocabulary.Length + pageSize - 1) / pageSize);
			_vocabularyPage = Math.Clamp(_vocabularyPage, 0, pages - 1);
			_view.Show(EverydayUi.vocabularyEmpty, _visibleVocabulary.Length == 0);
			_view.L(EverydayUi.vocabularyEmpty).text = _view.T(scope == PhrasebookScope
				? "vocabularyPhrasebookEmpty"
				: pictures ? "vocabularyPictureEmpty" : "vocabularyEmpty");
			_view.L(EverydayUi.vocabularyTitle).text = _view.T(scope == PhrasebookScope
				? "vocabularyPhrasebook"
				: pictures ? nameof(EverydayUi.pictureVocabularyButton) : "vocabularyTitle");
			_view.Show(EverydayUi.vocabularyLevel, !pictures);
			_view.Show(EverydayUi.vocabularyKind, !pictures);
			RenderPictureVocabulary(pictures && _visibleVocabulary.Length > 0);
			_view.Show(EverydayUi.vocabularySources, scope == 1);
			_view.B(EverydayUi.vocabularyPrevious).SetEnabled(_vocabularyPage > 0);
			_view.B(EverydayUi.vocabularyNext).SetEnabled(_vocabularyPage + 1 < pages);
			_view.L(EverydayUi.vocabularyPage).text = pictures
				? _view.T("pictureVocabularyPosition", _visibleVocabulary.Length == 0 ? 0 : _vocabularyPage + 1,
					_visibleVocabulary.Length)
				: _view.T("vocabularyPage", _vocabularyPage + 1, pages, _visibleVocabulary.Length);

			for (int i = 0; i < VocabularyPageSize; i++)
			{
				var element = _view.Root.Q(VocabularyRowPrefix + i);
				int index = _vocabularyPage * VocabularyPageSize + i;
				bool visible = !pictures && index < _visibleVocabulary.Length;
				element.EnableInClassList(EverydayView.Hidden, !visible);
				if (!visible)
				{
					continue;
				}
				var row = _visibleVocabulary[index];
				var progress = row.Exercise != null && evidence.TryGetValue(row.Exercise.id, out var saved)
					? saved
					: null;
				string type = _view.T(
					row.Exercise != null ? "vocabularyKind_" + row.Kind : "vocabularyPos_" + row.PartOfSpeech
				);
				if (scope == PhrasebookScope)
					type += " · " + _view.T("subject_" + row.Unit.theme);

				element.Q<Label>(className: "vocabulary-term").text = _view.T("vocabularyEntry", row.Term,
					_view.PracticePresenter.LevelLabel(row.Level), type);
				string meaning = string.IsNullOrWhiteSpace(row.Meaning) ? _view.T("vocabularyNoGloss") : row.Meaning;
				string status = VocabularyStatus(row, progress, now);
				element.Q<Label>(className: "vocabulary-meaning").text =
					status == null ? meaning : _view.T("vocabularyEntryDetail", meaning, status);
				element.Q<Button>(className: "vocabulary-practice")
					.EnableInClassList(EverydayView.Hidden, row.Exercise == null);
				element.Q<Button>(className: "vocabulary-save")
					.SetEnabled(_view.PersonalVocabularyPresenter.PersonalVocabularySession.CanWrite);
			}
			_view.Root.Q<ScrollView>(nameof(EverydayUi.vocabularyScreen)).scrollOffset = UnityEngine.Vector2.zero;
		}

		private string VocabularyTheme(bool pictures)
		{
			var filter = VocabularyFilter(EverydayUi.vocabularyTheme);
			int natureIndex = Themes.Ids.Length + 1;
			int themeIndex = filter.index;
			if (pictures && filter.choices.Count == natureIndex)
			{
				filter.choices = filter.choices.Append(_view.T("pictureVocabularyNature")).ToList();
			}
			else if (!pictures && filter.choices.Count > natureIndex)
			{
				filter.choices = filter.choices.Take(natureIndex).ToList();
				if (themeIndex == natureIndex)
				{
					filter.SetValueWithoutNotify(filter.choices[0]);
					themeIndex = 0;
				}
			}

			if (themeIndex == natureIndex)
				return PictureNatureTheme;

			return themeIndex > 0 ? Themes.Ids[themeIndex - 1] : null;
		}

		private void RenderPictureVocabulary(bool visible)
		{
			_view.Show(EverydayUi.pictureVocabularyCard, visible);
			if (!visible)
				return;

			var row = _visibleVocabulary[_vocabularyPage];
			var picture = _view.Root.Q<Image>(nameof(EverydayUi.pictureVocabularyImage));
			picture.vectorImage = UnityEngine.Resources.Load<VectorImage>(
				PictureVocabularyResourcePath + "/" + row.PictureId
			);
			picture.scaleMode = UnityEngine.ScaleMode.ScaleToFit;
			_view.L(EverydayUi.pictureVocabularyTerm).text = row.Term;
			_view.L(EverydayUi.pictureVocabularyMeaning).text = row.Meaning;
			_view.B(EverydayUi.pictureVocabularySave)
				.SetEnabled(_view.PersonalVocabularyPresenter.PersonalVocabularySession.CanWrite);
		}

		internal static bool VocabularyMatches(string text, string query) =>
			CultureInfo.InvariantCulture.CompareInfo.IndexOf(
				text ?? string.Empty,
				query,
				CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace
			) >=
			0;

		private string VocabularyStatus(VocabularyRow row, ExerciseProgress progress, DateTime now)
		{
			if (row.Exercise == null)
			{
				return _view.T("vocabularyReferenceOnly");
			}
			if (progress == null)
			{
				return null;
			}
			if (progress.failed)
			{
				return _view.T("vocabularyNeedsPractice");
			}
			if (progress.recalls == 0)
			{
				return _view.T("vocabularyAssisted");
			}
			string evidence = _view.T(progress.delayedRecalls > 0 ? "vocabularyRetained" : "vocabularyRecalled");
			return LearningPolicy.NeedsReview(progress, now) ? _view.T("vocabularyReviewDue", evidence) : evidence;
		}

		private void OpenVocabularyExercise(VocabularyRow row)
		{
			if (_view.Session.CheckpointUnavailable)
				return;

			_view.Session.StartVocabulary(row.Exercise.id, _view.Clock.UtcNow);
			ReturnToVocabulary = true;
			VocabularyOpen = false;
			_view.PersonalVocabularyPresenter.PersonalVocabularyOpen = false;
			_view.LessonOpen = true;
			_view.Show(EverydayUi.vocabularyScreen, false);
			_view.Show(EverydayUi.personalVocabularyScreen, false);
			_view.Show(EverydayUi.lessonScreen, true);
			_view.ExercisePresenter.RenderExercise();
		}

		internal async void BackFromLesson()
		{
			try
			{
				if (_view.Busy)
					return;
				if (_view.MissionPresenter.MissionSession != null)
				{
					await _view.MissionPresenter.ExitMissionAsync();
					return;
				}

				bool finished = _view.LessonDone && _view.Session.State != LessonSessionState.Empty;
				if (_view.Session.PlanCompleted && _view.Session.LastCheckpoint != null)
				{
					bool checkpointCleared = false;
					await _view.RunBusyAsync(
						() => _view.Session.ClearCheckpointAsync(),
						() => _view.B(EverydayUi.doneHome).SetEnabled(!_view.Busy),
						error =>
						{
							UnityEngine.Debug.LogWarning("English checkpoint clear failed: " + error);
							_view.L(EverydayUi.doneNote).text = _view.T("saveError");
						},
						() => _view.B(EverydayUi.doneHome).SetEnabled(false),
						() => checkpointCleared = true
					);
					if (!checkpointCleared || !_view)
						return;
				}

				if (!_view.Session.TryExit())
					return;

				if (ReturnToVocabulary)
				{
					OpenVocabulary();
				}
				else if (_view.PersonalVocabularyPresenter.ReturnToPersonalVocabulary)
				{
					_view.PersonalVocabularyPresenter.ReturnToPersonalVocabulary = false;
					_view.PersonalVocabularyPresenter.OpenPersonalVocabulary();
				}
				else if (finished)
					_view.ShowHomeAfterFinishedSession();
				else
					_view.ShowHome();
			}
			catch (Exception error)
			{
				UnityEngine.Debug.LogWarning("English lesson return failed: " + error);
				if (!_view)
					return;

				try
				{
					if (_view.LessonOpen)
					{
						_view.L(EverydayUi.saveStatus).text = _view.T("saveError");
						_view.Show(EverydayUi.saveStatus, true);
					}
					else
						_view.ShowHome();
				}
				catch (Exception recoveryError)
				{
					UnityEngine.Debug.LogWarning("English lesson return recovery failed: " + recoveryError);
				}
			}
		}
	}
}