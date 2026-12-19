using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine.UIElements;
using LearnEnglish.Core;

namespace LearnEnglish
{
	public sealed partial class EverydayView
	{
		private const int VocabularyPageSize = 8;
		private const string VocabularyRowPrefix = "vocabularyRow";
		private const int PhrasebookScope = 3;
		private const int PictureVocabularyScope = 4;
		private const string PictureNatureTheme = "nature";
		private const string PictureVocabularyResourcePath = "PictureVocabulary";
		private VocabularyRow[] _vocabulary;
		private VocabularyRow[] _visibleVocabulary;
		private VocabularyRow[] _pictureVocabulary;
		private int _vocabularyPage;
		private bool _vocabularyOpen;
		private bool _returnToVocabulary;
		private readonly List<Button> _wordSpeechButtons = new();
		private IWordSpeech _wordSpeech;
		private bool _wordSpeechAvailable;

		[Serializable]
		private sealed class PictureVocabularyCatalog
		{
			public PictureVocabularyEntry[] entries;
		}

		[Serializable]
		private sealed class PictureVocabularyEntry
		{
			public string id;
			public string term;
			public string meaning;
			public string theme;
			public string image;
			public int rank;
		}

		private sealed class VocabularyRow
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

		private void BindVocabulary()
		{
			var catalog = UnityEngine.Resources.Load<UnityEngine.TextAsset>(PictureVocabularyResourcePath + "/Catalog");
			_pictureVocabulary = catalog == null
				? Array.Empty<VocabularyRow>()
				: UnityEngine.JsonUtility.FromJson<PictureVocabularyCatalog>(catalog.text).entries
					.Select(entry => new VocabularyRow(entry))
					.OrderBy(row => row.Rank > 0 ? row.Rank : int.MaxValue)
					.ThenBy(row => row.Term, StringComparer.OrdinalIgnoreCase).ToArray();
			var practice = _curriculum.units.SelectMany(unit => unit.exercises
				.Where(exercise => !string.IsNullOrEmpty(exercise.vocabularyTerm))
				.Select(exercise => new VocabularyRow(unit, exercise))
			);
			var reference = _curriculum.vocabularyReference.entries.Select(entry => new VocabularyRow(entry));
			_vocabulary = practice.Concat(reference)
				.OrderBy(x => x.Level)
				.ThenBy(x => x.Exercise == null)
				.ThenBy(x => x.Rank == 0 ? int.MaxValue : x.Rank)
				.ThenBy(x => x.Term, StringComparer.OrdinalIgnoreCase).ToArray();

			foreach (Ui id in new[]
				{
					Ui.vocabularyButton, Ui.phrasebookButton, Ui.pictureVocabularyButton, Ui.vocabularyBack,
					Ui.vocabularyPrevious, Ui.vocabularyNext
				})
			{
				B(id).text = T(id.ToString());
			}
			foreach (Ui id in new[] { Ui.vocabularyTitle, Ui.vocabularyEmpty, Ui.vocabularySources })
			{
				L(id).text = T(id.ToString());
			}
			B(Ui.vocabularyButton).clicked += () =>
			{
				if (VocabularyFilter(Ui.vocabularyScope).index == PictureVocabularyScope)
					OpenVocabularyScope(0);
				else
					OpenVocabulary();
			};
			B(Ui.phrasebookButton).clicked += () => OpenVocabularyScope(PhrasebookScope);
			B(Ui.pictureVocabularyButton).clicked += () => OpenVocabularyScope(PictureVocabularyScope);
			BindWordSpeech(B(Ui.pictureVocabularySpeak), () => _visibleVocabulary[_vocabularyPage].Term, Ui.vocabularySpeechStatus);
			B(Ui.pictureVocabularySave).text = T("personalVocabularyAdd");
			B(Ui.pictureVocabularySave).clicked += () => OpenPersonalEntryFromVocabulary(_visibleVocabulary[_vocabularyPage]);
			_root.Q<Foldout>(nameof(Ui.pictureAttributionLicense)).text = T("pictureAttributionLicense");
			L(Ui.pictureAttributionText).text = UnityEngine.Resources.Load<UnityEngine.TextAsset>(
				PictureVocabularyResourcePath + "/TablerIconsLicense"
			)?.text;
			B(Ui.vocabularyBack).clicked += ShowHome;
			B(Ui.vocabularyPrevious).clicked += () => MoveVocabularyPage(-1);
			B(Ui.vocabularyNext).clicked += () => MoveVocabularyPage(1);
			var search = _root.Q<TextField>(nameof(Ui.vocabularySearch));
			search.label = T("vocabularySearch");
			search.RegisterValueChangedCallback(_ => RefreshVocabulary());
			BindVocabularyFilter(Ui.vocabularyLevel, T("vocabularyAllLevels"), "A0", "A1", "A2", "B1", "B2", "C1");
			BindVocabularyFilter(
				Ui.vocabularyKind,
				T("vocabularyAllKinds"),
				T("vocabularyKind_words"),
				T("vocabularyKind_expressions"),
				T("vocabularyKind_phrasal")
			);
			BindVocabularyFilter(
				Ui.vocabularyScope,
				T("vocabularyWithPractice"),
				T("vocabularyWholeCatalog"),
				T("vocabularyDue"),
				T("vocabularyPhrasebook"),
				T("vocabularyWithPictures")
			);
			BindVocabularyFilter(
				Ui.vocabularyTheme,
				new[] { T("vocabularyAllThemes") }.Concat(Themes.Ids.Select(x => T("subject_" + x))).ToArray()
			);

			for (int i = 0; i < VocabularyPageSize; i++)
			{
				int index = i;
				var row = _root.Q(VocabularyRowPrefix + i);
				var action = row.Q<Button>();
				action.AddToClassList("vocabulary-practice");
				action.text = T("vocabularyPractice");
				action.clicked += () =>
					OpenVocabularyExercise(_visibleVocabulary[_vocabularyPage * VocabularyPageSize + index]);
				BindWordSpeech(row.Q<Button>(className: "vocabulary-speak"),
					() => _visibleVocabulary[_vocabularyPage * VocabularyPageSize + index].Term, Ui.vocabularySpeechStatus);
				var save = row.Q<Button>(className: "vocabulary-save");
				save.text = T("personalVocabularyAdd");
				save.clicked += () => OpenPersonalEntryFromVocabulary(
					_visibleVocabulary[_vocabularyPage * VocabularyPageSize + index]
				);
			}
			B(Ui.addExerciseToPersonalVocabulary).text = T("personalVocabularyAddFromExercise");
			B(Ui.addExerciseToPersonalVocabulary).clicked += OpenPersonalEntryFromExercise;
			BindPersonalVocabulary();
		}

		private void BindWordSpeech(Button button, Func<string> term, Ui status)
		{
			button.text = T("wordSpeech");
			button.clicked += () => SpeakWord(term(), status);
			_wordSpeechButtons.Add(button);
		}

		private void RefreshWordSpeechAvailability()
		{
			bool available = _wordSpeech?.IsAvailable == true;
			if (_wordSpeechAvailable == available)
				return;

			_wordSpeechAvailable = available;
			foreach (var button in _wordSpeechButtons)
				button.EnableInClassList(Hidden, !available);
		}

		private void SpeakWord(string term, Ui status)
		{
			if (string.IsNullOrWhiteSpace(term))
				return;

			bool started = false;
			try
			{
				started = _wordSpeech?.TrySpeak(term) == true;
			}
			catch (Exception error)
			{
				UnityEngine.Debug.LogWarning("Offline pronunciation failed: " + error.Message);
			}

			var label = L(status);
			label.text = started ? string.Empty : T("wordSpeechFailed");
			label.EnableInClassList(Hidden, started);
		}

		private void StopWordSpeech()
		{
			if (_wordSpeech == null || _root == null)
				return;

			_wordSpeech.Stop();
			L(Ui.vocabularySpeechStatus).AddToClassList(Hidden);
			L(Ui.personalVocabularySpeechStatus).AddToClassList(Hidden);
		}

		private void BindVocabularyFilter(Ui id, params string[] choices)
		{
			var field = VocabularyFilter(id);
			field.label = T(id.ToString());
			field.choices = choices.ToList();
			field.index = 0;
			field.RegisterValueChangedCallback(_ => RefreshVocabulary());
		}

		private DropdownField VocabularyFilter(Ui id) => _root.Q<DropdownField>(id.ToString());

		private void OpenVocabularyScope(int scope)
		{
			foreach (Ui id in new[] { Ui.vocabularyLevel, Ui.vocabularyKind, Ui.vocabularyTheme })
				VocabularyFilter(id).index = 0;

			VocabularyFilter(Ui.vocabularyScope).index = scope;
			_root.Q<TextField>(nameof(Ui.vocabularySearch)).value = string.Empty;
			_vocabularyPage = 0;
			OpenVocabulary();
		}

		private void OpenVocabulary()
		{
			if (_personalVocabulary.HasPendingSave)
				return;
			if (_session.State != LessonSessionState.Ready && !_session.TryExit())
				return;

			ClearRehearsal();
			_vocabularyOpen = true;
			_personalVocabularyOpen = false;
			_lesson = false;
			_returnToVocabulary = false;
			Show(Ui.homeScreen, false);
			Show(Ui.lessonScreen, false);
			Show(Ui.vocabularyScreen, true);
			Show(Ui.personalVocabularyScreen, false);
			B(Ui.homeButton).text = T("homeButton");
			RenderVocabulary();
		}

		private void RefreshVocabulary()
		{
			_vocabularyPage = 0;
			if (_vocabularyOpen)
			{
				RenderVocabulary();
			}
		}

		private void MoveVocabularyPage(int offset)
		{
			_vocabularyPage += offset;
			RenderVocabulary();
		}

		private void RenderVocabulary()
		{
			StopWordSpeech();
			RefreshWordSpeechAvailability();
			var evidence = _session.Profile.items.ToDictionary(x => x.id);
			var now = _clock.UtcNow;
			var level = VocabularyFilter(Ui.vocabularyLevel);
			string kind = VocabularyFilter(Ui.vocabularyKind).index switch
			{
				1 => "words",
				2 => "expressions",
				3 => "phrasal",
				_ => null
			};
			int scope = VocabularyFilter(Ui.vocabularyScope).index;
			bool pictures = scope == PictureVocabularyScope;
			string theme = VocabularyTheme(pictures);
			string query = _root.Q<TextField>(nameof(Ui.vocabularySearch)).value?.Trim() ?? string.Empty;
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
			Show(Ui.vocabularyEmpty, _visibleVocabulary.Length == 0);
			L(Ui.vocabularyEmpty).text = T(scope == PhrasebookScope
				? "vocabularyPhrasebookEmpty"
				: pictures ? "vocabularyPictureEmpty" : "vocabularyEmpty");
			L(Ui.vocabularyTitle).text = T(scope == PhrasebookScope
				? "vocabularyPhrasebook"
				: pictures ? nameof(Ui.pictureVocabularyButton) : "vocabularyTitle");
			Show(Ui.vocabularyLevel, !pictures);
			Show(Ui.vocabularyKind, !pictures);
			RenderPictureVocabulary(pictures && _visibleVocabulary.Length > 0);
			Show(Ui.vocabularySources, scope == 1);
			B(Ui.vocabularyPrevious).SetEnabled(_vocabularyPage > 0);
			B(Ui.vocabularyNext).SetEnabled(_vocabularyPage + 1 < pages);
			L(Ui.vocabularyPage).text = pictures
				? T("pictureVocabularyPosition", _visibleVocabulary.Length == 0 ? 0 : _vocabularyPage + 1, _visibleVocabulary.Length)
				: T("vocabularyPage", _vocabularyPage + 1, pages, _visibleVocabulary.Length);

			for (int i = 0; i < VocabularyPageSize; i++)
			{
				var element = _root.Q(VocabularyRowPrefix + i);
				int index = _vocabularyPage * VocabularyPageSize + i;
				bool visible = !pictures && index < _visibleVocabulary.Length;
				element.EnableInClassList(Hidden, !visible);
				if (!visible)
				{
					continue;
				}
				var row = _visibleVocabulary[index];
				var progress = row.Exercise != null && evidence.TryGetValue(row.Exercise.id, out var saved)
					? saved
					: null;
				string type = T(
					row.Exercise != null ? "vocabularyKind_" + row.Kind : "vocabularyPos_" + row.PartOfSpeech
				);
				if (scope == PhrasebookScope)
					type += " · " + T("subject_" + row.Unit.theme);

				element.Q<Label>(className: "vocabulary-term").text = T("vocabularyEntry", row.Term, LevelLabel(row.Level), type);
				string meaning = string.IsNullOrWhiteSpace(row.Meaning) ? T("vocabularyNoGloss") : row.Meaning;
				element.Q<Label>(className: "vocabulary-meaning").text =
					T("vocabularyEntryDetail", meaning, VocabularyStatus(row, progress, now));
				element.Q<Button>().EnableInClassList(Hidden, row.Exercise == null);
				element.Q<Button>(className: "vocabulary-save").SetEnabled(_personalVocabulary.CanWrite);
			}
			_root.Q<ScrollView>(nameof(Ui.vocabularyScreen)).scrollOffset = UnityEngine.Vector2.zero;
		}

		private string VocabularyTheme(bool pictures)
		{
			var filter = VocabularyFilter(Ui.vocabularyTheme);
			int natureIndex = Themes.Ids.Length + 1;
			int themeIndex = filter.index;
			if (pictures && filter.choices.Count == natureIndex)
			{
				filter.choices = filter.choices.Append(T("pictureVocabularyNature")).ToList();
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
			Show(Ui.pictureVocabularyCard, visible);
			if (!visible)
				return;

			var row = _visibleVocabulary[_vocabularyPage];
			var picture = _root.Q<Image>(nameof(Ui.pictureVocabularyImage));
			picture.vectorImage = UnityEngine.Resources.Load<VectorImage>(
				PictureVocabularyResourcePath + "/" + row.PictureId
			);
			picture.scaleMode = UnityEngine.ScaleMode.ScaleToFit;
			L(Ui.pictureVocabularyTerm).text = row.Term;
			L(Ui.pictureVocabularyMeaning).text = row.Meaning;
			B(Ui.pictureVocabularySave).SetEnabled(_personalVocabulary.CanWrite);
		}

		private static bool VocabularyMatches(string text, string query) =>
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
				return T("vocabularyReferenceOnly");
			}
			if (progress == null)
			{
				return T("vocabularyNew");
			}
			if (progress.failed)
			{
				return T("vocabularyNeedsPractice");
			}
			if (progress.recalls == 0)
			{
				return T("vocabularyAssisted");
			}
			string evidence = T(progress.delayedRecalls > 0 ? "vocabularyRetained" : "vocabularyRecalled");
			return LearningPolicy.NeedsReview(progress, now) ? T("vocabularyReviewDue", evidence) : evidence;
		}

		private void OpenVocabularyExercise(VocabularyRow row)
		{
			if (_session.CheckpointUnavailable)
				return;

			_session.StartVocabulary(row.Exercise.id, _clock.UtcNow);
			_returnToVocabulary = true;
			_vocabularyOpen = false;
			_personalVocabularyOpen = false;
			_lesson = true;
			Show(Ui.vocabularyScreen, false);
			Show(Ui.personalVocabularyScreen, false);
			Show(Ui.lessonScreen, true);
			B(Ui.homeButton).text = T("vocabularyReturn");
			RenderExercise();
		}

		private async void BackFromLesson()
		{
			if (_busy)
				return;
			if (_missionSession != null)
			{
				await ExitMissionAsync();
				return;
			}

			if (_session.PlanCompleted && _session.LastCheckpoint != null)
			{
				_busy = true;
				B(Ui.doneHome).SetEnabled(false);
				try
				{
					await _session.ClearCheckpointAsync();
					if (!this)
						return;
				}
				catch (Exception error)
				{
					UnityEngine.Debug.LogWarning("English checkpoint clear failed: " + error.Message);
					if (this)
						L(Ui.doneNote).text = T("saveError");
					return;
				}
				finally
				{
					if (this)
					{
						_busy = false;
						B(Ui.doneHome).SetEnabled(true);
					}
				}
			}

			if (!_session.TryExit())
				return;

			if (_returnToVocabulary)
			{
				OpenVocabulary();
			}
			else if (_returnToPersonalVocabulary)
			{
				_returnToPersonalVocabulary = false;
				OpenPersonalVocabulary();
			}
			else
			{
				ShowHome();
			}
		}
	}
}