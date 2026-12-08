using System;
using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;
using RD.Localization;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	[RequireComponent(typeof(UIDocument))]
	public sealed partial class EverydayView : MonoBehaviour
	{
		private const string Hidden = "hidden";
		private const string Selected = "selected";
		private const string CafeUnit = "a1.services";
		private const float CompactWidth = 900;
		private const string TokenPrefix = "token";
		private const string WordTheme = "topic-words";
		private const string PhrasalTheme = "topic-phrasal";
		private const string ChoiceCorrect = "choice-correct";
		private const string ChoiceWrong = "choice-wrong";
		private const string ThemeCardPrefix = "theme";
		private const string SubjectNameClass = "subject-name";
		private const string SubjectRungClass = "subject-rung";
		private const string SubjectRangeClass = "subject-range";
		private const string SubjectEvidenceClass = "subject-evidence";
		private const string LadderRowPrefix = "ladderRow";
		private const int LadderRowCount = 32;
		private const string LadderLevelClass = "ladder-level";
		private const string LadderTitleClass = "ladder-title";
		private const string LadderTagClass = "ladder-tag";
		private const string LadderEvidenceClass = "ladder-evidence";
		private static readonly Ui[] TimeButtons = { Ui.time5, Ui.time10, Ui.time15 };
		private Curriculum _curriculum;
		private LocalizationService _strings;
		private LessonSession _session;
		private SettingsSession _settings;
		private IClock _clock;
		private IListeningPlayback _listeningPlayback;
		private bool _settingsOpen;
		private VisualElement _root;
		private int _selected;
		private bool _lesson;
		private bool _busy;
		private bool _intro;
		private bool _done;
		private Unit _doneUnit;
		private int _adviceTarget;
		private string[] _options;
		private string _track;
		private string _subject;
		private Button[] _ladderRows;
		private int[] _ladderUnits = Array.Empty<int>();
		private bool _closing;
		private SessionBudget _budget;
		private string _previewUnitId;
		private bool _rulePreviewOpen;
		private string[] _tokens;
		private Button[] _tokenButtons;
		private readonly List<int> _pickedTokens = new();

		private enum Ui
		{
			brand,
			tagline,
			eyebrow,
			headline,
			subtitle,
			continueButton,
			courseLabel,
			previousUnit,
			nextUnit,
			startButton,
			homeButton,
			hintButton,
			ruleButton,
			checkButton,
			advanceButton,
			retryButton,
			dismissButton,
			pilotNotice,
			homeScreen,
			lessonScreen,
			statSeen,
			statRecall,
			statDelayed,
			statSeenLabel,
			statRecallLabel,
			statDelayedLabel,
			appRoot,
			settingsButton,
			settingsScreen,
			settingsTitle,
			settingsSubtitle,
			settingsDone,
			settingsStatus,
			reviewCount,
			topicTitle,
			topicGoal,
			topicProgress,
			topicRule,
			unitCounter,
			lessonLevel,
			lessonTopic,
			lessonEvidence,
			lessonStep,
			lessonDone,
			doneTitle,
			doneNote,
			doneContinue,
			doneHome,
			prompt,
			context,
			answerControls,
			choices,
			answerInput,
			assistedStatus,
			reference,
			referenceTitle,
			referenceText,
			feedback,
			feedbackTitle,
			expectedAnswer,
			explanation,
			saveStatus,
			topicImage,
			levelA0,
			levelA1,
			levelA2,
			levelB1,
			levelB2,
			levelC1,
			option0,
			option1,
			option2,
			option3,
			lessonIntro,
			introTitle,
			introRule,
			beginButton,
			exerciseBody,
			progressTitle,
			topicDialogue,
			dialogueText,
			filterAll,
			filterWords,
			filterPhrasal,
			levelTabs,
			subjectTabs,
			doneCanDoTitle,
			doneCanDo,
			doneCanDoNote,
			rateTitle,
			rateRow,
			rateEasy,
			rateRight,
			rateHard,
			rateThanks,
			placementScreen,
			placementTitle,
			placementNote,
			placementStep,
			placementQuestion,
			placementPrompt,
			placementText,
			place0,
			place1,
			place2,
			place3,
			placeUnknown,
			placeLeave,
			placementResult,
			placementResultTitle,
			placementReason,
			placementResultNote,
			placementStart,
			placementManual,
			placementAgain,
			placementButton,
			welcomeFind,
			welcomeFindNote,
			timeCard,
			timeTitle,
			timeRow,
			time5,
			time10,
			time15,
			timeFree,
			timeNote,
			adviceCard,
			adviceNote,
			adviceMove,
			adviceStay,
			welcomeCard,
			welcomeTitle,
			welcomeNote,
			welcomeZero,
			welcomeZeroNote,
			welcomeChoose,
			welcomeChooseNote,
			subjectNote,
			subjectAll,
			ladder,
			ladderTitle,
			assembly,
			assemblyAnswer,
			assemblyUndo,
			pairs,
			topicPreview,
			topicLevel,
			topicMeter,
			previewRule,
			vocabularyButton,
			vocabularyScreen,
			vocabularyBack,
			vocabularyTitle,
			vocabularySearch,
			vocabularyLevel,
			vocabularyKind,
			vocabularyScope,
			vocabularyTheme,
			phrasebookButton,
			vocabularyEmpty,
			vocabularyPrevious,
			vocabularyNext,
			vocabularyPage,
			vocabularySources,
			vocabularySpeechStatus,
			speakAnswer,
			speechAnswerStatus,
			modelPractice,
			modelInstruction,
			modelPhrase,
			speakModel,
			modelStatus,
			sourcePractice,
			speakSource,
			showSource,
			sourceStatus,
			sourceChannelStatus,
			sourceTranscript,
			recordModel,
			playRecording,
			clearRecording,
			recordingStatus
		}

		public void Construct(
			Curriculum curriculum,
			IProfileRepository repository,
			Profile profile,
			LocalizationService strings,
			SettingsSession settings,
			IClock clock
		)
		{
			if (_session != null)
				throw new InvalidOperationException("View already constructed.");

			_curriculum = curriculum;
			_strings = strings;
			_settings = settings ?? throw new ArgumentNullException(nameof(settings));
			_clock = clock ?? throw new ArgumentNullException(nameof(clock));
			_budget = new SessionBudget(_clock);
			_session = new LessonSession(curriculum, repository, profile);
			_root = GetComponent<UIDocument>().rootVisualElement;
			foreach (Ui id in new[]
				{
					Ui.brand, Ui.tagline, Ui.eyebrow, Ui.headline, Ui.subtitle, Ui.courseLabel, Ui.pilotNotice,
					Ui.progressTitle, Ui.topicDialogue, Ui.statSeenLabel, Ui.statRecallLabel, Ui.statDelayedLabel,
					Ui.settingsTitle, Ui.settingsSubtitle, Ui.welcomeTitle, Ui.welcomeNote, Ui.welcomeZeroNote,
					Ui.welcomeChooseNote, Ui.doneCanDoTitle, Ui.doneCanDoNote, Ui.rateTitle, Ui.rateThanks,
					Ui.timeTitle, Ui.timeNote
				})
				L(id).text = T(id.ToString());
			foreach (Ui id in new[]
				{
					Ui.continueButton, Ui.previousUnit, Ui.nextUnit, Ui.startButton, Ui.homeButton,
					Ui.hintButton, Ui.ruleButton, Ui.checkButton, Ui.advanceButton, Ui.retryButton, Ui.dismissButton,
					Ui.settingsButton, Ui.settingsDone, Ui.doneContinue, Ui.doneHome, Ui.welcomeZero, Ui.welcomeChoose,
					Ui.rateEasy, Ui.rateRight, Ui.rateHard, Ui.adviceStay, Ui.timeFree
				})
				B(id).text = T(id.ToString());
			B(Ui.settingsButton).clicked += ToggleSettings;
			B(Ui.settingsDone).clicked += CloseSettings;
			foreach (string theme in AppThemes.All)
			{
				string captured = theme;
				string card = ThemeCardName(theme);
				L(card + "Name").text = T(card + "Name");
				L(card + "Note").text = T(card + "Note");
				L(card + "Tag").text = T("themeSelected");
				_root.Q<Button>(card).clicked += () => SelectTheme(captured);
			}
			ApplyTheme();
			Input.label = T("answerLabel");
			B(Ui.beginButton).text = T("beginButton");
			B(Ui.beginButton).clicked += BeginPractice;
			L(Ui.modelInstruction).text = T("modelPractice");
			B(Ui.speakModel).text = T("speakModel");
			B(Ui.speakModel).clicked += PlayRehearsalModel;
			BindRehearsal();
			B(Ui.speakSource).text = T("speakSource");
			B(Ui.speakSource).clicked += PlaySource;
			B(Ui.showSource).clicked += ToggleSourceTranscript;
			B(Ui.continueButton).clicked += Continue;
			B(Ui.startButton).clicked += StartTopic;
			B(Ui.previousUnit).clicked += () => MoveTopic(-1);
			B(Ui.nextUnit).clicked += () => MoveTopic(1);
			B(Ui.homeButton).clicked += BackFromLesson;
			B(Ui.welcomeZero).clicked += StartFromZero;
			B(Ui.welcomeChoose).clicked += ChooseMyself;
			B(Ui.rateEasy).clicked += () => RateLesson(DifficultyAnswer.TooEasy);
			B(Ui.rateRight).clicked += () => RateLesson(DifficultyAnswer.Right);
			B(Ui.rateHard).clicked += () => RateLesson(DifficultyAnswer.TooHard);
			foreach (Ui id in TimeButtons)
			{
				int minutes = int.Parse(id.ToString().Substring(4));
				B(id).text = T("timeOption", minutes);
				B(id).clicked += () => ChooseTime(minutes);
			}
			B(Ui.timeFree).clicked += () => ChooseTime(0);
			B(Ui.adviceMove).clicked += AcceptAdvice;
			B(Ui.adviceStay).clicked += DismissAdvice;
			B(Ui.doneContinue).clicked += ContinueLesson;
			B(Ui.doneHome).clicked += BackFromLesson;
			B(Ui.hintButton).clicked += () => ShowReference(false);
			B(Ui.ruleButton).clicked += () => ShowReference(true);
			B(Ui.dismissButton).clicked += () => Show(Ui.reference, false);
			B(Ui.checkButton).clicked += Check;
			B(Ui.advanceButton).clicked += Advance;
			B(Ui.retryButton).clicked += Save;
			B(Ui.previewRule).clicked += ToggleRulePreview;
			B(Ui.filterAll).text = T("filterAll");
			B(Ui.filterWords).text = T("filterWords");
			B(Ui.filterPhrasal).text = T("filterPhrasal");
			B(Ui.filterAll).clicked += () => SelectTrack(null);
			B(Ui.filterWords).clicked += () => SelectTrack(Unit.WordTrack);
			B(Ui.filterPhrasal).clicked += () => SelectTrack(Unit.PhrasalTrack);
			B(Ui.subjectAll).text = T("subjectAll");
			B(Ui.subjectAll).clicked += () => SelectSubject(null);
			foreach (string subject in Themes.Ids)
			{
				string captured = subject;
				var button = _root.Q<Button>(SubjectButtonName(subject));
				button.Q<Label>(className: SubjectNameClass).text = T("subject_" + subject);
				button.clicked += () => SelectSubject(captured);
			}
			_ladderRows = Enumerable.Range(0, LadderRowCount)
				.Select(i => _root.Q<Button>(LadderRowPrefix + i.ToString("00"))).ToArray();
			for (int i = 0; i < _ladderRows.Length; i++)
			{
				int row = i;
				_ladderRows[i].clicked += () => SelectLadderRow(row);
			}
			B(Ui.assemblyUndo).text = T("assemblyUndo");
			B(Ui.assemblyUndo).clicked += UndoToken;
			_tokenButtons = Enumerable.Range(0, Exercise.MaxTiles).Select(i => _root.Q<Button>(TokenPrefix + i))
				.ToArray();
			for (int i = 0; i < _tokenButtons.Length; i++)
			{
				int index = i;
				_tokenButtons[i].clicked += () => PickToken(index);
			}
			B(Ui.levelA0).text = T("levelStart");
			foreach (Ui id in new[] { Ui.levelA0, Ui.levelA1, Ui.levelA2, Ui.levelB1, Ui.levelB2, Ui.levelC1 })
			{
				Ui captured = id;
				B(id).clicked += () => SelectLevel(captured.ToString().Substring(5));
			}
			foreach (Ui id in new[] { Ui.option0, Ui.option1, Ui.option2, Ui.option3 })
			{
				int index = (int)id - (int)Ui.option0;
				B(id).clicked += () => Submit(_options[index]);
			}
			_root.RegisterCallback<KeyDownEvent>(OnKey, TrickleDown.TrickleDown);
			_root.RegisterCallback<GeometryChangedEvent>(OnGeometry);
			_selected = Math.Max(0, Array.FindIndex(curriculum.units, x => x.id == profile.lastUnit));
			BindVocabulary();
			BindPairs();
			BindPlacement();
			ShowHome();
		}

		private VisualElement E(Ui id) => _root.Q(id.ToString());
		private Label L(Ui id) => _root.Q<Label>(id.ToString());
		private Label L(string name) => _root.Q<Label>(name);
		private Button B(Ui id) => _root.Q<Button>(id.ToString());
		private TextField Input => _root.Q<TextField>(Ui.answerInput.ToString());
		private string T(string key, params object[] arguments) => _strings.Get(key, arguments);
		private void Show(Ui id, bool visible) => E(id).EnableInClassList(Hidden, !visible);

		private void OnGeometry(GeometryChangedEvent evt) =>
			_root.EnableInClassList("compact", evt.newRect.width < CompactWidth);

		private void ShowHome()
		{
			if (_busy || _session.HasPendingSave)
				return;

			_lesson = false;
			ClearRehearsal();
			StopWordSpeech();
			_settingsOpen = false;
			_vocabularyOpen = false;
			_returnToVocabulary = false;
			_placementOpen = false;
			Show(Ui.placementScreen, false);
			Show(Ui.vocabularyScreen, false);
			Show(Ui.homeScreen, true);
			Show(Ui.lessonScreen, false);
			Show(Ui.settingsScreen, false);
			B(Ui.settingsButton).EnableInClassList(Selected, false);
			var items = _session.Profile.items;
			L(Ui.statSeen).text = items.Count.ToString();
			L(Ui.statRecall).text = items.Count(x => x.recalls > 0).ToString();
			L(Ui.statDelayed).text = items.Count(x => x.delayedRecalls > 0).ToString();
			L(Ui.reviewCount).text = T("reviewCount", _session.PendingCount(_clock.UtcNow));
			Show(Ui.welcomeCard, ShouldWelcome());
			RenderTime();
			RenderTopic();
		}

		private bool ShouldWelcome() =>
			!_settings.Welcomed && _session.Profile.attempts == 0 && string.IsNullOrEmpty(_session.Profile.lastUnit);

		private void RememberWelcome()
		{
			if (_settings.MarkWelcomed())
				SaveSettings(false);

			Show(Ui.welcomeCard, false);
		}

		private void StartFromZero()
		{
			RememberWelcome();
			_track = null;
			_subject = null;
			_selected = Math.Max(0, Array.FindIndex(_curriculum.units, x => x.level == "A0"));
			StartTopic();
		}

		private void ChooseMyself()
		{
			RememberWelcome();
			var scroll = _root.Q<ScrollView>(nameof(Ui.homeScreen));
			scroll.schedule.Execute(() => scroll.ScrollTo(E(Ui.courseLabel)));
		}

		private static string SubjectButtonName(string subject) =>
			"subject" + char.ToUpperInvariant(subject[0]) + subject.Substring(1);

		private bool InSubject(Unit unit) => _subject == null || unit.theme == _subject;

		private static string ThemeCardName(string theme) =>
			ThemeCardPrefix + char.ToUpperInvariant(theme[0]) + theme.Substring(1);

		private void ToggleSettings()
		{
			if (_settingsOpen)
				CloseSettings();
			else
				OpenSettings();
		}

		private void OpenSettings()
		{
			ClearRehearsal();
			StopWordSpeech();
			_settingsOpen = true;
			_placementOpen = false;
			Show(Ui.placementScreen, false);
			Show(Ui.homeScreen, false);
			Show(Ui.lessonScreen, false);
			Show(Ui.settingsScreen, true);
			Show(Ui.vocabularyScreen, false);
			B(Ui.settingsButton).EnableInClassList(Selected, true);
			L(Ui.settingsStatus).text = string.Empty;
			_root.Q<ScrollView>(nameof(Ui.settingsScreen)).scrollOffset = Vector2.zero;
		}

		private void CloseSettings()
		{
			_settingsOpen = false;
			Show(Ui.settingsScreen, false);
			Show(Ui.homeScreen, !_lesson && !_vocabularyOpen);
			Show(Ui.lessonScreen, _lesson);
			Show(Ui.vocabularyScreen, _vocabularyOpen);
			B(Ui.settingsButton).EnableInClassList(Selected, false);
		}

		private void SelectTheme(string theme)
		{
			if (_settings.SelectTheme(theme))
				ApplyTheme();

			SaveSettings();
		}

		private void ApplyTheme()
		{
			foreach (string theme in AppThemes.All)
			{
				bool active = theme == _settings.Theme;
				E(Ui.appRoot).EnableInClassList(AppThemes.ClassName(theme), active);
				string card = ThemeCardName(theme);
				_root.Q<Button>(card).EnableInClassList(Selected, active);
				_root.Q(card + "Tag").EnableInClassList(Hidden, !active);
			}
		}

		private async void SaveSettings(bool announce = true)
		{
			try
			{
				await _settings.PersistAsync();
				if (!this || _settings.HasPendingSave || !announce)
					return;

				L(Ui.settingsStatus).text = T("themeSaved");
			}
			catch (Exception error)
			{
				Debug.LogWarning("English settings save failed: " + error.Message);
				if (!this || !announce)
					return;

				L(Ui.settingsStatus).text = T("themeSaveError");
			}
		}

		private void RenderTopic()
		{
			var unit = _curriculum.units[_selected];
			if (_previewUnitId != unit.id)
			{
				_previewUnitId = unit.id;
				SetRulePreview(false);
			}
			bool wordTopic = unit.track == Unit.WordTrack;
			bool phrasalTopic = unit.track == Unit.PhrasalTrack;
			E(Ui.topicPreview).EnableInClassList(WordTheme, wordTopic);
			E(Ui.topicPreview).EnableInClassList(PhrasalTheme, phrasalTopic);
			L(Ui.topicLevel).text = T(
				wordTopic ? "wordTopicLabel" : phrasalTopic ? "phrasalTopicLabel" : "generalTopicLabel",
				LevelLabel(unit.level)
			);
			L(Ui.topicTitle).text = unit.title;
			L(Ui.topicGoal).text = unit.goal;
			L(Ui.topicRule).text = unit.rule;
			int recalled = unit.exercises.Count(e => _session.Profile.items.Any(p => p.id == e.id && p.recalls > 0));
			var meter = _root.Q<ProgressBar>(nameof(Ui.topicMeter));
			meter.highValue = unit.exercises.Length;
			meter.value = recalled;
			L(Ui.topicProgress).text = T(
				"topicEvidence",
				recalled,
				unit.exercises.Count(e => _session.Profile.items.Any(p => p.id == e.id && p.delayedRecalls > 0)),
				unit.exercises.Length
			);
			var siblings = VisibleTopics();
			string position = T("unitCounter", Array.IndexOf(siblings, unit) + 1, siblings.Length);
			L(Ui.unitCounter).text = _track == null ? position : LevelLabel(unit.level) + " · " + position;
			Show(Ui.levelTabs, _track == null);
			Show(Ui.subjectTabs, _track == null);
			B(Ui.subjectAll).EnableInClassList(Selected, _subject == null);
			foreach (string subject in Themes.Ids)
				_root.Q<Button>(SubjectButtonName(subject)).EnableInClassList(Selected, subject == _subject);
			RenderSubjectCards();
			RenderLadder();
			RenderSubjectNote();
			RenderAdvice(unit);
			B(Ui.filterAll).EnableInClassList(Selected, _track == null);
			B(Ui.filterWords).EnableInClassList(Selected, _track == Unit.WordTrack);
			B(Ui.filterPhrasal).EnableInClassList(Selected, _track == Unit.PhrasalTrack);
			foreach (Ui id in new[] { Ui.levelA0, Ui.levelA1, Ui.levelA2, Ui.levelB1, Ui.levelB2, Ui.levelC1 })
			{
				string level = id.ToString().Substring(5);
				B(id).EnableInClassList(Selected, level == unit.level);
				B(id).EnableInClassList("empty", !_curriculum.units.Any(x => x.level == level && InSubject(x)));
			}
			Show(Ui.topicImage, unit.id == CafeUnit);
			Show(Ui.topicDialogue, unit.exercises.Any(x => x.IsDialogue));
		}

		private void ToggleRulePreview()
		{
			SetRulePreview(!_rulePreviewOpen);
			if (_rulePreviewOpen)
			{
				var scroll = _root.Q<ScrollView>(nameof(Ui.homeScreen));
				scroll.schedule.Execute(() => scroll.ScrollTo(E(Ui.topicRule)));
			}
		}

		private void SetRulePreview(bool open)
		{
			_rulePreviewOpen = open;
			Show(Ui.topicRule, open);
			B(Ui.previewRule).text = T(open ? "closePreviewRule" : "openPreviewRule");
		}

		private void RenderSubjectNote()
		{
			Show(Ui.subjectNote, _subject != null && _track == null);
			if (_subject == null || _track != null)
				return;

			var units = _curriculum.units.Where(x => x.theme == _subject).ToArray();
			var recalled = _session.Profile.items.Where(x => x.recalls > 0).Select(x => x.id).ToHashSet();
			string first = LevelLabel(units.First().level);
			string last = LevelLabel(units.Last().level);
			L(Ui.subjectNote).text = T(
				"subjectNote",
				T("subject_" + _subject),
				units.Length,
				first == last ? first : first + "–" + last,
				units.Sum(x => x.exercises.Count(e => recalled.Contains(e.id))),
				units.Sum(x => x.exercises.Length)
			);
		}

		private HashSet<string> RecalledIds() =>
			_session.Profile.items.Where(x => x.recalls > 0).Select(x => x.id).ToHashSet();

		private void RenderSubjectCards()
		{
			var recalled = RecalledIds();
			foreach (string subject in Themes.Ids)
			{
				var summary = ThemeLadder.Summarize(_curriculum, subject, recalled);
				var card = _root.Q<Button>(SubjectButtonName(subject));
				card.SetEnabled(summary.Units > 0);
				if (summary.Units == 0)
					continue;

				string first = LevelLabel(_curriculum.units[summary.FirstUnit].level);
				string last = LevelLabel(_curriculum.units[summary.LastUnit].level);
				card.Q<Label>(className: SubjectRungClass).text = LevelLabel(_curriculum.units[summary.RungUnit].level);
				card.Q<Label>(className: SubjectRangeClass).text = T(
					"subjectRange",
					summary.Units,
					first == last ? first : first + "–" + last
				);
				card.Q<Label>(className: SubjectEvidenceClass).text = T(
					"subjectEvidence",
					summary.Recalled,
					summary.Total
				);
			}
		}

		private void RenderLadder()
		{
			bool visible = _subject != null && _track == null;
			Show(Ui.ladder, visible);
			if (!visible)
				return;

			var recalled = RecalledIds();
			int rung = ThemeLadder.Summarize(_curriculum, _subject, recalled).RungUnit;
			_ladderUnits = Enumerable.Range(0, _curriculum.units.Length)
				.Where(i => _curriculum.units[i].theme == _subject).Take(_ladderRows.Length).ToArray();
			L(Ui.ladderTitle).text = T("ladderTitle", T("subject_" + _subject));
			string level = null;
			for (int i = 0; i < _ladderRows.Length; i++)
			{
				var row = _ladderRows[i];
				row.EnableInClassList(Hidden, i >= _ladderUnits.Length);
				if (i >= _ladderUnits.Length)
					continue;

				int index = _ladderUnits[i];
				var unit = _curriculum.units[index];
				row.Q<Label>(className: LadderLevelClass).text = unit.level == level ? string.Empty : LevelLabel(unit.level);
				level = unit.level;
				row.Q<Label>(className: LadderTitleClass).text = unit.title;
				var tag = row.Q<Label>(className: LadderTagClass);
				tag.text = T("ladderRung");
				tag.EnableInClassList(Hidden, index != rung);
				row.Q<Label>(className: LadderEvidenceClass).text = T(
					"subjectEvidence",
					unit.exercises.Count(e => recalled.Contains(e.id)),
					unit.exercises.Length
				);
				row.EnableInClassList(Selected, index == _selected);
			}
		}

		private void SelectLadderRow(int row)
		{
			if (row >= _ladderUnits.Length)
				return;

			_selected = _ladderUnits[row];
			RenderTopic();
			var scroll = _root.Q<ScrollView>(nameof(Ui.homeScreen));
			scroll.schedule.Execute(() => scroll.ScrollTo(E(Ui.topicPreview)));
		}

		private void SelectSubject(string subject)
		{
			_subject = subject;
			_track = null;
			if (subject != null)
				_selected = ThemeLadder.Summarize(_curriculum, subject, RecalledIds()).RungUnit;

			RenderTopic();
		}

		private string LevelLabel(string level) => level == "A0" ? T("levelStart") : level;

		private void SelectLevel(string level)
		{
			int index = Array.FindIndex(_curriculum.units, x => x.level == level && InSubject(x));
			_selected = index >= 0 ? index : _curriculum.NearestUnit(level, _subject);
			RenderTopic();
		}

		private Unit[] VisibleTopics()
		{
			string level = _curriculum.units[_selected].level;
			return _curriculum.units.Where(x => _track == null ? x.level == level && InSubject(x) : x.track == _track)
				.ToArray();
		}

		private void SelectTrack(string track)
		{
			if (track != null)
			{
				int first = Array.FindIndex(_curriculum.units, x => x.track == track);
				if (first < 0)
					return;

				if (_curriculum.units[_selected].track != track)
					_selected = first;
			}
			_track = track;
			_subject = null;
			RenderTopic();
		}

		private void MoveTopic(int direction)
		{
			var siblings = VisibleTopics();
			int index = (Array.IndexOf(siblings, _curriculum.units[_selected]) + direction + siblings.Length) %
				siblings.Length;
			_selected = Array.IndexOf(_curriculum.units, siblings[index]);
			RenderTopic();
		}

		private void Continue()
		{
			int saved = Array.FindIndex(_curriculum.units, x => x.id == _session.Profile.lastUnit);
			if (saved >= 0)
			{
				_selected = saved;
				if (_track != _curriculum.units[saved].track)
					_track = null;
				if (!InSubject(_curriculum.units[saved]))
					_subject = null;
			}
			StartTopic();
		}

		private void StartTopic()
		{
			RememberWelcome();
			_budget.Begin();
			_session.Start(_curriculum.units[_selected], _clock.UtcNow);
			_lesson = true;
			Show(Ui.homeScreen, false);
			Show(Ui.lessonScreen, true);
			RenderExercise();
			ShowIntroduction();
		}

		private void ShowIntroduction()
		{
			_intro = true;
			L(Ui.introTitle).text = T("ruleTitle");
			var unit = _curriculum.UnitFor(_session.Current.id);
			L(Ui.introRule).text = unit.rule;
			bool hasModel = !string.IsNullOrEmpty(unit.modelPhrase);
			Show(Ui.modelPractice, hasModel);
			Show(Ui.speakModel, hasModel && _wordSpeech != null);
			L(Ui.modelPhrase).text = unit.modelPhrase;
			Show(Ui.lessonIntro, true);
			Show(Ui.exerciseBody, false);
		}

		private void BeginPractice()
		{
			if (_intro)
			{
				ClearRehearsal();
				StopWordSpeech();
			}
			_intro = false;
			Show(Ui.lessonIntro, false);
			Show(Ui.exerciseBody, true);
			var exercise = _session.Current;
			bool hasSource = !string.IsNullOrEmpty(exercise.speechText);
			bool canPlaySource = exercise.HasRecording ? _listeningPlayback != null : _wordSpeech != null;
			L(Ui.sourceStatus).text = hasSource && !canPlaySource ? T("sourceSpeechUnavailable") : string.Empty;
		}

		private void RenderExercise()
		{
			StopWordSpeech();
			Show(Ui.speakAnswer, false);
			BeginPractice();
			var exercise = _session.Current;
			bool hasSource = !string.IsNullOrEmpty(exercise.speechText);
			bool canPlaySource = exercise.HasRecording ? _listeningPlayback != null : _wordSpeech != null;
			Show(Ui.sourcePractice, hasSource);
			Show(Ui.speakSource, hasSource && canPlaySource);
			Show(Ui.showSource, hasSource);
			L(Ui.sourceTranscript).text = exercise.speechText;
			L(Ui.assistedStatus).text = string.Empty;
			L(Ui.sourceChannelStatus).text = string.Empty;
			Show(Ui.sourceChannelStatus, false);
			SetSourceTranscript(false);
			var unit = _curriculum.UnitFor(exercise.id);
			L(Ui.lessonLevel).text = unit.level == "C1" ? T("levelPreview") : LevelLabel(unit.level);
			L(Ui.lessonTopic).text = unit.title;
			_done = false;
			ReopenAfterClosing();
			Show(Ui.lessonDone, false);
			Show(Ui.lessonStep, exercise.lesson > 0);
			if (exercise.lesson > 0)
				L(Ui.lessonStep).text = T(
					"lessonStep",
					exercise.lesson,
					unit.LessonCount,
					unit.PositionInLesson(exercise),
					unit.LessonSize(exercise.lesson)
				);
			var evidence = _session.Profile.items.SingleOrDefault(x => x.id == exercise.id);
			L(Ui.lessonEvidence).text = T(
				evidence == null ? "evidenceNew" :
				evidence.failed ? "evidenceMistake" :
				evidence.delayedRecalls > 0 ? "evidenceRetained" :
				evidence.recalls > 0 ? "evidenceRecall" : "evidenceSeen"
			);
			L(Ui.prompt).text = _session.AlternateContext != null ? T("contextReviewPrompt") :
				exercise.HasTokens && !_session.UsesAssembly ? T("assemblyRecall") :
				(exercise.options.Length > 0 && !_session.UsesChoices) || (exercise.HasPairs && !_session.UsesPairs)
					? T("recallPrompt") : exercise.prompt;
			L(Ui.context).text = _session.AlternateContext?.context ?? exercise.context;
			Show(Ui.context, !_session.UsesPairs);
			L(Ui.dialogueText).text = exercise.dialogue ?? string.Empty;
			Show(Ui.dialogueText, exercise.IsDialogue);
			Show(Ui.reference, false);
			Show(Ui.feedback, false);
			Show(Ui.retryButton, false);
			Show(Ui.advanceButton, false);
			Show(Ui.choices, _session.UsesChoices);
			Show(Ui.answerInput, !_session.UsesChoices && !_session.UsesAssembly && !_session.UsesPairs);
			Show(Ui.assembly, _session.UsesAssembly);
			Show(Ui.pairs, _session.UsesPairs);
			Show(Ui.checkButton, !_session.UsesChoices && !_session.UsesPairs);
			E(Ui.answerControls).SetEnabled(true);
			Input.SetValueWithoutNotify(string.Empty);
			ConfigureAssembly(exercise);
			ConfigurePairs(exercise);
			L(Ui.saveStatus).text = string.Empty;
			_options = exercise.options.OrderBy(_ => UnityEngine.Random.value).ToArray();
			foreach (Ui id in new[] { Ui.option0, Ui.option1, Ui.option2, Ui.option3 })
			{
				int index = (int)id - (int)Ui.option0;
				Show(id, index < _options.Length);
				B(id).EnableInClassList(ChoiceCorrect, false);
				B(id).EnableInClassList(ChoiceWrong, false);
				if (index < _options.Length)
					B(id).text = _options[index];
			}
			_root.Q<ScrollView>(Ui.lessonScreen.ToString()).scrollOffset = Vector2.zero;
		}

		private void ShowReference(bool rule)
		{
			_session.UseHint();
			L(Ui.referenceTitle).text = T(rule ? "ruleTitle" : "hintTitle");
			L(Ui.referenceText).text =
				rule
					? _curriculum.UnitFor(_session.Current.id).rule
					: _session.AlternateContext?.hint ?? _session.Current.hint;
			L(Ui.assistedStatus).text = _session.Assisted ? T("assisted") : string.Empty;
			Show(Ui.reference, true);
		}

		public void ConfigureListeningPlayback(IListeningPlayback playback)
		{
			_listeningPlayback = playback ?? throw new ArgumentNullException(nameof(playback));
		}

		private void PlaySource()
		{
			var exercise = _session.Current;
			if (!exercise.HasRecording)
			{
				SpeakWord(exercise.speechText, Ui.sourceStatus, "sourceSpeechUnavailable");
				return;
			}

			StopWordSpeech();
			AudioPlaybackResult result;
			try
			{
				result = _listeningPlayback?.Play(exercise.id) ?? AudioPlaybackResult.Unavailable;
			}
			catch (Exception error)
			{
				Debug.LogWarning("Listening playback failed: " + error.Message);
				result = AudioPlaybackResult.PlaybackFailed;
			}
			L(Ui.sourceStatus).text = SpeechStatusText(result, "sourceSpeechUnavailable");
		}

		private void ToggleSourceTranscript() => SetSourceTranscript(E(Ui.sourceTranscript).ClassListContains(Hidden));

		private void SetSourceTranscript(bool visible)
		{
			if (visible && !_session.Answered)
			{
				_session.UseHint();
				L(Ui.assistedStatus).text = T("assisted");
				L(Ui.sourceChannelStatus).text = T("sourceReadingChannel");
				Show(Ui.sourceChannelStatus, true);
			}
			Show(Ui.sourceTranscript, visible);
			B(Ui.showSource).text = T(visible ? "hideSource" : "showSource");
		}

		private void ConfigureAssembly(Exercise exercise)
		{
			_pickedTokens.Clear();
			B(Ui.checkButton).SetEnabled(!_session.UsesAssembly);
			if (!_session.UsesAssembly)
				return;

			_tokens = exercise.tokens.Concat(exercise.distractors ?? Array.Empty<string>())
				.OrderBy(_ => UnityEngine.Random.value).ToArray();
			if (_tokens.SequenceEqual(exercise.tokens))
				Array.Reverse(_tokens);
			for (int i = 0; i < _tokenButtons.Length; i++)
			{
				var button = _tokenButtons[i];
				button.EnableInClassList(Hidden, i >= _tokens.Length);
				button.SetEnabled(true);
				if (i < _tokens.Length)
					button.text = _tokens[i];
			}
			RenderAssembly();
		}

		private string AssembledAnswer => string.Join(" ", _pickedTokens.Select(i => _tokens[i]));

		private void PickToken(int index)
		{
			if (_session.Answered || _pickedTokens.Contains(index) || _pickedTokens.Count >= _session.Current.tokens.Length)
				return;

			_pickedTokens.Add(index);
			RenderAssembly();
		}

		private void UndoToken()
		{
			if (_pickedTokens.Count == 0 || _session.Answered)
				return;

			_pickedTokens.RemoveAt(_pickedTokens.Count - 1);
			RenderAssembly();
		}

		private void RenderAssembly()
		{
			bool full = _pickedTokens.Count == _session.Current.tokens.Length;
			L(Ui.assemblyAnswer).text = _pickedTokens.Count == 0 ? T("assemblyEmpty") : AssembledAnswer;
			B(Ui.assemblyUndo).SetEnabled(_pickedTokens.Count > 0);
			B(Ui.checkButton).SetEnabled(full);
			for (int i = 0; i < _tokens.Length; i++)
				_tokenButtons[i].SetEnabled(!full && !_pickedTokens.Contains(i));
		}

		private void Check()
		{
			if (_session.UsesAssembly && _pickedTokens.Count != _session.Current.tokens.Length)
				return;

			Submit(_session.UsesAssembly ? AssembledAnswer : Input.value);
		}

		private void Submit(string answer)
		{
			if (_busy || _session.Answered)
				return;

			if (!_session.Submit(answer, _clock.UtcNow))
			{
				L(Ui.saveStatus).text = T("emptyAnswer");
				return;
			}
			ShowAnswerFeedback(answer);
		}

		private void ShowAnswerFeedback(string picked)
		{
			MarkChoices(picked);
			E(Ui.answerControls).SetEnabled(false);
			Show(Ui.reference, false);
			Show(Ui.feedback, true);
			E(Ui.feedback).EnableInClassList("incorrect", !_session.Correct);
			L(Ui.feedbackTitle).text = T(_session.Correct ? "correct" : "incorrect");
			L(Ui.expectedAnswer).text = T("expected", _session.Current.answers[0]);
			Show(Ui.expectedAnswer, !_session.UsesPairs);
			if (!string.IsNullOrEmpty(_session.Current.speechText))
			{
				SetSourceTranscript(true);
			}
			Show(Ui.speakAnswer, _wordSpeech != null && !string.IsNullOrEmpty(_session.Current.vocabularyTerm));
			L(Ui.explanation).text = _session.AlternateContext?.explanation ?? _session.Current.explanation;
			Save();
		}

		private void MarkChoices(string picked)
		{
			if (!_session.UsesChoices)
				return;

			foreach (Ui id in new[] { Ui.option0, Ui.option1, Ui.option2, Ui.option3 })
			{
				int index = (int)id - (int)Ui.option0;
				if (index >= _options.Length)
					continue;

				bool correct = AnswerMatcher.Matches(_options[index], _session.Current.answers);
				B(id).EnableInClassList(ChoiceCorrect, correct);
				B(id).EnableInClassList(ChoiceWrong, !correct && _options[index] == picked);
			}
		}

		private async void Save()
		{
			if (_busy)
				return;

			_busy = true;
			B(Ui.homeButton).SetEnabled(false);
			Show(Ui.retryButton, false);
			L(Ui.saveStatus).text = T("saving");
			try
			{
				await _session.PersistAsync();
				if (!this)
					return;

				L(Ui.saveStatus).text = T("saved");
				Show(Ui.advanceButton, true);
				var scroll = _root.Q<ScrollView>(Ui.lessonScreen.ToString());
				scroll.schedule.Execute(() => scroll.ScrollTo(E(Ui.feedback)));
			}
			catch (Exception error)
			{
				Debug.LogWarning("English profile save failed: " + error.Message);
				if (!this)
					return;

				L(Ui.saveStatus).text = T("saveError");
				Show(Ui.retryButton, true);
			}
			finally
			{
				_busy = false;
				if (this)
					B(Ui.homeButton).SetEnabled(!_session.HasPendingSave);
			}
		}

		private void Advance()
		{
			if (_busy || !_session.Answered || _session.HasPendingSave)
				return;

			if (_returnToVocabulary)
			{
				OpenVocabulary();
				return;
			}

			var previous = _session.Current;
			var previousUnit = _curriculum.UnitFor(previous.id);
			bool finished = _session.LessonFinished;
			bool canDoConfirmed = _session.CanDoConfirmed;
			_session.Next(_clock.UtcNow);
			if (finished)
			{
				ShowLessonDone(previousUnit, previous.lesson, canDoConfirmed);
				return;
			}
			ShowCurrent(previousUnit);
		}

		private void ShowCurrent(Unit previousUnit)
		{
			RenderExercise();
			var nextUnit = _curriculum.UnitFor(_session.Current.id);
			if (previousUnit != nextUnit && !_session.Profile.items.Any(x => x.id == _session.Current.id))
				ShowIntroduction();
		}

		private void ShowLessonDone(Unit unit, int lesson, bool canDoConfirmed)
		{
			StopWordSpeech();
			_done = true;
			_doneUnit = unit;
			string canDo = canDoConfirmed && unit.canDo != null && lesson <= unit.canDo.Length
				? unit.canDo[lesson - 1]
				: null;
			_budget.LessonDone(canDo);
			_closing = _budget.Reached;
			string statements = _closing ? SessionCanDo() : canDo;
			bool hasCanDo = !string.IsNullOrEmpty(statements);
			bool canDoPending = !canDoConfirmed && unit.canDo != null && lesson > 0 && lesson <= unit.canDo.Length;
			bool showCanDoFeedback = hasCanDo || canDoPending;
			Show(Ui.doneCanDoTitle, showCanDoFeedback);
			Show(Ui.doneCanDo, hasCanDo);
			Show(Ui.doneCanDoNote, showCanDoFeedback);
			L(Ui.doneCanDoTitle).text = T(hasCanDo ? "doneCanDoTitle" : "doneCanDoPendingTitle");
			L(Ui.doneCanDo).text = statements ?? string.Empty;
			L(Ui.doneCanDoNote).text = T(hasCanDo ? "doneCanDoNote" : "doneCanDoPendingNote");
			Show(Ui.rateTitle, !string.IsNullOrEmpty(unit.theme));
			Show(Ui.rateRow, !string.IsNullOrEmpty(unit.theme));
			Show(Ui.rateThanks, false);
			bool last = lesson == unit.LessonCount;
			L(Ui.doneTitle).text = _closing
				? T("closingTitle")
				: last ? T("lessonDoneLast", unit.title) : T("lessonDoneTitle", lesson, unit.LessonCount);
			L(Ui.doneNote).text = _closing
				? T("closingSaved") + " " + ReviewSummary()
				: last ? T("lessonDoneLastNote") : T("lessonDoneNote", unit.LessonSize(lesson));
			B(Ui.doneContinue).text = T(_closing ? "closingContinue" : "doneContinue");
			B(Ui.doneHome).text = T(_closing ? "closingHome" : "doneHome");
			B(Ui.doneContinue).EnableInClassList("primary", !_closing);
			B(Ui.doneContinue).EnableInClassList("ghost", _closing);
			B(Ui.doneHome).EnableInClassList("primary", _closing);
			B(Ui.doneHome).EnableInClassList("ghost", !_closing);
			Show(Ui.lessonDone, true);
			Show(Ui.exerciseBody, false);
		}

		private void RateLesson(int answer)
		{
			if (!_done || _doneUnit == null || string.IsNullOrEmpty(_doneUnit.theme))
				return;

			_settings.RecordDifficulty(_doneUnit.theme, _doneUnit.level, answer);
			SaveSettings(false);
			Show(Ui.rateTitle, false);
			Show(Ui.rateRow, false);
			Show(Ui.rateThanks, true);
		}

		private void RenderAdvice(Unit unit)
		{
			int direction = string.IsNullOrEmpty(unit.theme) ? 0 : _settings.Advice(unit.theme, unit.level);
			int target = direction == 0 ? -1 : _curriculum.AdjacentUnit(unit.theme, unit.level, direction);
			Show(Ui.adviceCard, target >= 0);
			if (target < 0)
				return;

			_adviceTarget = target;
			L(Ui.adviceNote).text = T(
				direction < 0 ? "adviceEasier" : "adviceHarder",
				T("subject_" + unit.theme),
				LevelLabel(unit.level)
			);
			B(Ui.adviceMove).text = T("adviceMove", LevelLabel(_curriculum.units[target].level));
		}

		private void AcceptAdvice()
		{
			var unit = _curriculum.units[_selected];
			_settings.ClearDifficulty(unit.theme, unit.level);
			SaveSettings(false);
			_track = null;
			_subject = unit.theme;
			_selected = _adviceTarget;
			RenderTopic();
		}

		private void DismissAdvice()
		{
			var unit = _curriculum.units[_selected];
			_settings.ClearDifficulty(unit.theme, unit.level);
			SaveSettings(false);
			RenderTopic();
		}

		private void ChooseTime(int minutes)
		{
			_budget.Choose(minutes);
			_closing = false;
			RenderTime();
		}

		private void RenderTime()
		{
			foreach (Ui id in TimeButtons)
				B(id).EnableInClassList(Selected, _budget.Minutes == int.Parse(id.ToString().Substring(4)));

			B(Ui.timeFree).EnableInClassList(Selected, !_budget.IsSet);
		}

		private void ReopenAfterClosing()
		{
			if (!_closing)
				return;

			_closing = false;
			_budget.Restart();
			_budget.Begin();
		}

		private string SessionCanDo()
		{
			var statements = _budget.CanDo;
			if (statements.Count == 0)
				return null;

			return statements.Count == 1 ? statements[0] : string.Join("\n", statements.Select(x => "– " + x));
		}

		private string ReviewSummary()
		{
			var now = _clock.UtcNow;
			int due = _session.PendingCount(now);
			if (due > 0)
				return T("closingDue", due);

			long next = LearningPolicy.NextDueTicks(_session.Profile, now);
			if (next <= 0)
				return T("closingNone");

			int days = Math.Max(1, (int)Math.Ceiling(TimeSpan.FromTicks(next - now.Ticks).TotalDays));
			return T("closingNext", days);
		}

		private void ContinueLesson()
		{
			if (!_done)
				return;

			_done = false;
			ShowCurrent(_doneUnit);
		}

		private void OnKey(KeyDownEvent evt)
		{
			if (_settingsOpen)
			{
				if (evt.keyCode == KeyCode.Escape)
					CloseSettings();

				return;
			}
			if (_vocabularyOpen && evt.keyCode == KeyCode.Escape)
			{
				ShowHome();
				return;
			}
			if (_placementOpen)
			{
				if (evt.keyCode == KeyCode.Escape)
					LeavePlacement();

				return;
			}
			if (!_lesson)
				return;

			if (evt.keyCode == KeyCode.Escape)
				BackFromLesson();
			if (evt.keyCode != KeyCode.Return && evt.keyCode != KeyCode.KeypadEnter)
				return;

			if (evt.target is Button)
			{
				return;
			}
			evt.StopImmediatePropagation();
			if (_done)
			{
				ContinueLesson();
				return;
			}
			if (_intro)
			{
				BeginPractice();
				return;
			}
			if (_session.Answered)
				Advance();
			else if (!_session.UsesChoices && !_session.UsesPairs)
				Check();
		}

		private void OnDestroy()
		{
			ReleaseRecording();
			_wordSpeech?.Stop();
			_listeningPlayback?.Stop();
			_root?.UnregisterCallback<KeyDownEvent>(OnKey, TrickleDown.TrickleDown);
			_root?.UnregisterCallback<GeometryChangedEvent>(OnGeometry);
		}
	}
}