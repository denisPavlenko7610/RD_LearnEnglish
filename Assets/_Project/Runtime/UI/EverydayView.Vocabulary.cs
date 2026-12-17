using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using UnityEngine.UIElements;
using LearnEnglish.Core;

namespace LearnEnglish
{
	public sealed partial class EverydayView
	{
		private const int VocabularyPageSize = 8;
		private const string VocabularyRowPrefix = "vocabularyRow";
		private const int PhrasebookScope = 3;
		private VocabularyRow[] _vocabulary;
		private VocabularyRow[] _visibleVocabulary;
		private int _vocabularyPage;
		private bool _vocabularyOpen;
		private bool _returnToVocabulary;
		private IWordSpeech _wordSpeech;
		private CancellationTokenSource _speechCancellation;
		private int _speechRevision;

		public void ConfigureWordSpeech(IWordSpeech speech)
		{
			_wordSpeech = speech ?? throw new ArgumentNullException(nameof(speech));
			UpdateRecordingControls();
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

			public VocabularyRow(Unit unit, Exercise exercise)
			{
				Term = exercise.vocabularyTerm;
				Meaning = exercise.vocabularyMeaning;
				Level = unit.level;
				Kind = exercise.vocabularyKind;
				Unit = unit;
				Exercise = exercise;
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
		}

		private void BindVocabulary()
		{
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
				{ Ui.vocabularyButton, Ui.phrasebookButton, Ui.vocabularyBack, Ui.vocabularyPrevious, Ui.vocabularyNext })
			{
				B(id).text = T(id.ToString());
			}
			foreach (Ui id in new[] { Ui.vocabularyTitle, Ui.vocabularyEmpty, Ui.vocabularySources })
			{
				L(id).text = T(id.ToString());
			}
			B(Ui.vocabularyButton).clicked += OpenVocabulary;
			B(Ui.phrasebookButton).clicked += OpenPhrasebook;
			B(Ui.vocabularyBack).clicked += ShowHome;
			B(Ui.vocabularyPrevious).clicked += () => MoveVocabularyPage(-1);
			B(Ui.vocabularyNext).clicked += () => MoveVocabularyPage(1);
			B(Ui.speakAnswer).text = T("wordSpeech");
			B(Ui.speakAnswer).clicked += () => SpeakWord(_session.Current.vocabularyTerm, Ui.speechAnswerStatus);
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
				T("vocabularyPhrasebook")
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
				var save = row.Q<Button>(className: "vocabulary-save");
				save.text = T("personalVocabularyAdd");
				save.clicked += () => OpenPersonalEntryFromVocabulary(
					_visibleVocabulary[_vocabularyPage * VocabularyPageSize + index]
				);
				var speaker = row.Q<Button>(className: "vocabulary-speak");
				speaker.text = T("wordSpeech");
				speaker.clicked += () => SpeakWord(
					_visibleVocabulary[_vocabularyPage * VocabularyPageSize + index].Term,
					Ui.vocabularySpeechStatus
				);
			}
			B(Ui.addExerciseToPersonalVocabulary).text = T("personalVocabularyAddFromExercise");
			B(Ui.addExerciseToPersonalVocabulary).clicked += OpenPersonalEntryFromExercise;
			BindPersonalVocabulary();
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

		private void OpenPhrasebook()
		{
			foreach (Ui id in new[] { Ui.vocabularyLevel, Ui.vocabularyKind, Ui.vocabularyTheme })
				VocabularyFilter(id).index = 0;

			VocabularyFilter(Ui.vocabularyScope).index = PhrasebookScope;
			_root.Q<TextField>(nameof(Ui.vocabularySearch)).value = string.Empty;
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
			int themeIndex = VocabularyFilter(Ui.vocabularyTheme).index;
			string theme = themeIndex > 0 ? Themes.Ids[themeIndex - 1] : null;
			string query = _root.Q<TextField>(nameof(Ui.vocabularySearch)).value?.Trim() ?? string.Empty;
			_visibleVocabulary = _vocabulary.Where(row =>
					(level.index == 0 || row.Level == level.value) &&
					(kind == null || row.Kind == kind) &&
					(theme == null || row.Unit?.theme == theme) &&
					(scope == 1 || row.Exercise != null) &&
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

			int pages = Math.Max(1, (_visibleVocabulary.Length + VocabularyPageSize - 1) / VocabularyPageSize);
			_vocabularyPage = Math.Clamp(_vocabularyPage, 0, pages - 1);
			Show(Ui.vocabularyEmpty, _visibleVocabulary.Length == 0);
			L(Ui.vocabularyEmpty).text = T(scope == PhrasebookScope ? "vocabularyPhrasebookEmpty" : "vocabularyEmpty");
			L(Ui.vocabularyTitle).text = T(scope == PhrasebookScope ? "vocabularyPhrasebook" : "vocabularyTitle");
			Show(Ui.vocabularySources, scope == 1);
			B(Ui.vocabularyPrevious).SetEnabled(_vocabularyPage > 0);
			B(Ui.vocabularyNext).SetEnabled(_vocabularyPage + 1 < pages);
			L(Ui.vocabularyPage).text = T("vocabularyPage", _vocabularyPage + 1, pages, _visibleVocabulary.Length);

			for (int i = 0; i < VocabularyPageSize; i++)
			{
				var element = _root.Q(VocabularyRowPrefix + i);
				int index = _vocabularyPage * VocabularyPageSize + i;
				element.EnableInClassList(Hidden, index >= _visibleVocabulary.Length);
				if (index >= _visibleVocabulary.Length)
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
				element.Q<Button>(className: "vocabulary-speak")
					.EnableInClassList(Hidden, _wordSpeech?.IsAvailable != true);
			}
			_root.Q<ScrollView>(nameof(Ui.vocabularyScreen)).scrollOffset = UnityEngine.Vector2.zero;
		}

		private async void SpeakWord(
			string term,
			Ui status,
			string unavailableKey = "wordSpeechUnavailable",
			Action<AudioPlaybackResult> playbackResult = null,
			bool slow = false
		)
		{
			StopWordSpeech();
			int revision = ++_speechRevision;
			var slowSpeech = _wordSpeech as ISlowWordSpeech;
			if (_wordSpeech == null || !_wordSpeech.IsAvailable ||
				(slow && (slowSpeech == null || !slowSpeech.SupportsSlowPlayback)))
			{
				L(status).text = T(unavailableKey);
				playbackResult?.Invoke(AudioPlaybackResult.Unavailable);
				return;
			}
			L(status).text = T("wordSpeechLoading");
			AudioPlaybackResult result = AudioPlaybackResult.PlaybackFailed;
			bool cancelled = false;
			var cancellation = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
			_speechCancellation = cancellation;
			try
			{
				result = slow
					? await slowSpeech.SpeakSlowAsync(term, cancellation.Token)
					: await _wordSpeech.SpeakAsync(term, cancellation.Token);
			}
			catch (Exception error)
			{
				UnityEngine.Debug.LogWarning("Pronunciation playback failed: " + error.Message);
			}
			finally
			{
				cancelled = cancellation.IsCancellationRequested;
				if (ReferenceEquals(_speechCancellation, cancellation))
					_speechCancellation = null;

				cancellation.Dispose();
			}

			if (this && revision == _speechRevision && !cancelled)
			{
				playbackResult?.Invoke(result);
				L(status).text = SpeechStatusText(result, unavailableKey);
			}
		}

		private string SpeechStatusText(AudioPlaybackResult result, string unavailableKey)
		{
			return result switch
			{
				AudioPlaybackResult.Started => string.Empty,
				AudioPlaybackResult.Unavailable => T(unavailableKey),
				AudioPlaybackResult.NetworkError => T("audioNetworkUnavailable"),
				_ => T("audioPlaybackFailed")
			};
		}

		private void StopWordSpeech()
		{
			_speechRevision++;
			var cancellation = _speechCancellation;
			_speechCancellation = null;
			cancellation?.Cancel();
			cancellation?.Dispose();
			_wordSpeech?.Stop();
			if (!ReferenceEquals(_wordSpeech, _listeningPlayback))
				_listeningPlayback?.Stop();
			L(Ui.vocabularySpeechStatus).text = string.Empty;
			L(Ui.speechAnswerStatus).text = string.Empty;
			L(Ui.modelStatus).text = string.Empty;
			L(Ui.missionModelStatus).text = string.Empty;
			L(Ui.sourceStatus).text = string.Empty;
			L(Ui.personalVocabularySpeechStatus).text = string.Empty;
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