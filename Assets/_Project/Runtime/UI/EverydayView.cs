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
		private const string MainNavigation = "mainNavigation";
		private const string MainNavToday = "mainNavToday";
		private const string MainNavPractice = "mainNavPractice";
		private const string MainNavWords = "mainNavWords";
		private const string MainNavProgress = "mainNavProgress";
		private const string CafeUnit = "a1.services";
		private const float CompactWidth = 1100;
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
		private const int LadderRowCount = 44;
		private const string LadderLevelClass = "ladder-level";
		private const string LadderTitleClass = "ladder-title";
		private const string LadderTagClass = "ladder-tag";
		private const string LadderEvidenceClass = "ladder-evidence";
		private static readonly Ui[] TimeButtons = { Ui.time5, Ui.time10, Ui.time15 };
		private Curriculum _curriculum;
		private SkillCatalogIndex _skillCatalog;
		private LessonDefinition[] _skillLessons = Array.Empty<LessonDefinition>();
		private LocalizationService _strings;
		private LessonSession _session;
		private SettingsSession _settings;
		private DailyWordReminderSession _dailyWordReminder;
		private WeeklyReviewSession _weeklyReview;
		private IClock _clock;
		private bool _settingsOpen;
		private string _homeNavigationTarget = MainNavToday;
		private string _selectedNavigationTarget = MainNavToday;
		private bool _lightReturnSuggested;
		private VisualElement _root;
		private int _selected;
		private bool _lesson;
		private bool _lessonExitOpen;
		private bool _busy;
		private bool _intro;
		private bool _done;
		private Unit _doneUnit;
		private Exercise _doneExercise;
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
			reviewButton,
			checkpointRecovery,
			checkpointRecoveryTitle,
			checkpointRecoveryNote,
			checkpointDiscard,
			courseLabel,
			previousUnit,
			nextUnit,
			startButton,
			homeButton,
			hintButton,
			ruleButton,
			checkButton,
			skipButton,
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
			pictureAttributionNote,
			pictureAttributionLicense,
			pictureAttributionText,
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
			selfReportButton,
			selfReportStatus,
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
			donePractice,
			doneTip,
			rateTitle,
			rateRow,
			rateEasy,
			rateRight,
			rateHard,
			rateThanks,
			coldRecallNote,
			coldRecallButton,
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
			placementDiagnosticsButton,
			placementDiagnostics,
			placementProbeTitle,
			placementProbeNote,
			placementWritingTitle,
			placementWritingPrompt,
			placementWritingInput,
			placementWritingCheck,
			placementWritingStatus,
			placementWritingSamples,
			placementSpeakingTitle,
			placementSpeakingPrompt,
			placementSpeakingNeedSupport,
			placementSpeakingFamiliar,
			placementSpeakingDetailed,
			placementSpeakingStatus,
			placementProbeSkip,
			placementProbeManual,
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
			todayGoal,
			todayComposition,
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
			pictureVocabularyButton,
			pictureVocabularyCard,
			pictureVocabularyImage,
			pictureVocabularyTerm,
			pictureVocabularyMeaning,
			pictureVocabularySave,
			pictureVocabularySpeak,
			vocabularySpeechStatus,
			personalVocabularySpeechStatus,
			personalVocabularyButton,
			vocabularyScreen,
			personalVocabularyScreen,
			personalVocabularyList,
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
			personalVocabularyBack,
			personalVocabularyTitle,
			personalVocabularySearch,
			personalVocabularyAdd,
			personalVocabularyEmpty,
			personalVocabularyNotice,
			personalVocabularyStatus,
			personalVocabularyRetry,
			personalVocabularyPrevious,
			personalVocabularyNext,
			personalVocabularyPage,
			personalEntryForm,
			personalEntryFormTitle,
			personalEntryTerm,
			personalEntryMeaning,
			personalEntryExample,
			personalEntrySourceNote,
			personalEntrySave,
			personalEntryCancel,
			personalDeleteConfirmation,
			personalDeletePrompt,
			personalDeleteConfirm,
			personalDeleteCancel,
			addExerciseToPersonalVocabulary,
			modelPractice,
			modelInstruction,
			modelPhrase,
			sourcePractice,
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
			IClock clock,
			PersonalVocabularySession personalVocabulary,
			SessionCheckpoint checkpoint = null,
			bool checkpointUnavailable = false,
			ISkillProfileRepository skillRepository = null,
			SkillProfile skillProfile = null,
			SkillCatalogIndex skillCatalog = null,
			LessonDefinition[] skillLessons = null,
			bool skillCheckpointUnavailable = false,
			bool checkpointInSkillProfile = false,
			bool checkpointConflict = false,
			MissionSessionFactory missionSessionFactory = null,
			PersonalVocabularyTransferService personalVocabularyTransfer = null,
			StoryProgressSession storyProgress = null,
			WeeklyReviewSession weeklyReview = null,
			DailyWordReminderSession dailyWordReminder = null,
			IWordSpeech wordSpeech = null
		)
		{
			if (_session != null)
				throw new InvalidOperationException("View already constructed.");

			_curriculum = curriculum;
			_skillCatalog = skillCatalog;
			_skillLessons = skillLessons ?? Array.Empty<LessonDefinition>();
			_strings = strings;
			_settings = settings ?? throw new ArgumentNullException(nameof(settings));
			_dailyWordReminder = dailyWordReminder;
			_wordSpeech = wordSpeech;
			_weeklyReview = weeklyReview;
			_clock = clock ?? throw new ArgumentNullException(nameof(clock));
			_lightReturnSuggested = _settings.ShouldOfferLightReturn(_clock.UtcNow);
			_missionSessionFactory = missionSessionFactory;
			_personalVocabulary = personalVocabulary ?? throw new ArgumentNullException(nameof(personalVocabulary));
			_personalVocabularyTransfer = personalVocabularyTransfer;
			_budget = new SessionBudget(_clock);
			_budget.Choose(_lightReturnSuggested ? 5 : 10);
			_session = new LessonSession(
				curriculum,
				repository,
				profile,
				checkpoint,
				checkpointUnavailable,
				skillRepository,
				skillProfile,
				skillCatalog,
				skillCheckpointUnavailable,
				checkpointInSkillProfile,
				checkpointConflict
			);
			_root = GetComponent<UIDocument>().rootVisualElement;
			foreach (Ui id in new[]
				{
					Ui.brand, Ui.tagline, Ui.eyebrow, Ui.headline, Ui.subtitle, Ui.courseLabel, Ui.pilotNotice,
					Ui.progressTitle, Ui.topicDialogue, Ui.statSeenLabel, Ui.statRecallLabel, Ui.statDelayedLabel,
					Ui.settingsTitle, Ui.settingsSubtitle, Ui.pictureAttributionNote,
					Ui.welcomeTitle, Ui.welcomeNote, Ui.welcomeZeroNote,
					Ui.welcomeChooseNote, Ui.checkpointRecoveryTitle, Ui.checkpointRecoveryNote,
					Ui.doneCanDoTitle, Ui.doneCanDoNote, Ui.rateTitle, Ui.rateThanks, Ui.coldRecallNote,
					Ui.timeTitle, Ui.timeNote
				})
				L(id).text = T(id.ToString());
			foreach (Ui id in new[]
				{
					Ui.continueButton, Ui.reviewButton, Ui.previousUnit, Ui.nextUnit, Ui.startButton, Ui.homeButton,
					Ui.hintButton, Ui.ruleButton, Ui.checkButton, Ui.skipButton, Ui.advanceButton, Ui.retryButton,
					Ui.dismissButton,
					Ui.settingsButton, Ui.settingsDone, Ui.doneContinue, Ui.doneHome, Ui.welcomeZero, Ui.welcomeChoose,
					Ui.checkpointDiscard, Ui.rateEasy, Ui.rateRight, Ui.rateHard, Ui.coldRecallButton, Ui.adviceStay,
					Ui.timeFree, Ui.selfReportButton
				})
				B(id).text = T(id.ToString());
			B(Ui.settingsButton).clicked += ToggleSettings;
			B(Ui.settingsDone).clicked += CloseSettings;
			BindMainNavigation();
			L("focusTitle").text = T("focusTitle");
			L("focusNote").text = T("focusNote");
			L("dailyWordReminderTitle").text = T("dailyWordReminderTitle");
			L("dailyWordReminderNote").text = T("dailyWordReminderNote");
			var dailyWordReminderToggle = _root.Q<Toggle>("dailyWordReminderToggle");
			dailyWordReminderToggle.label = T("dailyWordReminderLabel");
			dailyWordReminderToggle.SetValueWithoutNotify(_settings.DailyWordReminderEnabled);
			ShowDailyWordReminder(_dailyWordReminder?.IsSupported == true);
			dailyWordReminderToggle.RegisterValueChangedCallback(evt => SetDailyWordReminder(evt.newValue));
			foreach (string focus in StudyFocus.All)
			{
				string captured = focus;
				var button = B("focus" + char.ToUpperInvariant(focus[0]) + focus.Substring(1));
				button.text = T(button.name);
				button.clicked += () => SelectFocus(captured);
			}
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
			RenderFocus();
			Input.label = T("answerLabel");
			B(Ui.beginButton).text = T("beginButton");
			B(Ui.beginButton).clicked += BeginPractice;
			L(Ui.modelInstruction).text = T("modelPractice");
			BindRehearsal();
			B(Ui.continueButton).clicked += Continue;
			B(Ui.checkpointDiscard).clicked += DiscardUnavailableCheckpoint;
			B(Ui.reviewButton).clicked += StartReviewOnly;
			B(Ui.startButton).clicked += StartTopic;
			B(Ui.previousUnit).clicked += () => MoveTopic(-1);
			B(Ui.nextUnit).clicked += () => MoveTopic(1);
			B(Ui.homeButton).clicked += BackFromLesson;
			B("lessonExitStay").clicked += CancelLessonExit;
			B("lessonExitConfirm").clicked += ConfirmLessonExit;
			B(Ui.welcomeZero).clicked += StartFromZero;
			B(Ui.welcomeChoose).clicked += ChooseMyself;
			B(Ui.rateEasy).clicked += () => RateLesson(DifficultyAnswer.TooEasy);
			B(Ui.rateRight).clicked += () => RateLesson(DifficultyAnswer.Right);
			B(Ui.rateHard).clicked += () => RateLesson(DifficultyAnswer.TooHard);
			foreach (Ui id in TimeButtons)
			{
				int minutes = int.Parse(id.ToString().Substring(4));
				B(id).text = id == Ui.time5 ? T("timeLightOption") : T("timeOption", minutes);
				B(id).clicked += () => ChooseTime(minutes);
			}
			B(Ui.timeFree).clicked += () => ChooseTime(0);
			B(Ui.adviceMove).clicked += AcceptAdvice;
			B(Ui.adviceStay).clicked += DismissAdvice;
			B(Ui.doneContinue).clicked += ContinueLesson;
			B(Ui.doneHome).clicked += BackFromLesson;
			B(Ui.coldRecallButton).clicked += StartColdRecall;
			B(Ui.hintButton).clicked += ShowNextHint;
			B(Ui.ruleButton).clicked += () => ShowReference(true);
			B(Ui.skipButton).clicked += SkipCurrent;
			B(Ui.dismissButton).clicked += () => Show(Ui.reference, false);
			B(Ui.checkButton).clicked += Check;
			B(Ui.advanceButton).clicked += Advance;
			B(Ui.retryButton).clicked += Save;
			B(Ui.selfReportButton).clicked += SaveSelfReport;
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
			BindMissionUi();
			_storyProgress = storyProgress;
			BindStoryUi();
			BindProgressUi();
			ShowHome();
		}

		private VisualElement E(Ui id) => _root.Q(id.ToString());
		private VisualElement E(string name) => _root.Q(name);
		private Label L(Ui id) => _root.Q<Label>(id.ToString());
		private Label L(string name) => _root.Q<Label>(name);
		private Button B(Ui id) => _root.Q<Button>(id.ToString());
		private Button B(string name) => _root.Q<Button>(name);
		private TextField Input => _root.Q<TextField>(Ui.answerInput.ToString());
		private string T(string key, params object[] arguments) => _strings.Get(key, arguments);
		private void Show(Ui id, bool visible)
		{
			var element = E(id);
			if (!visible && (id == Ui.vocabularyScreen || id == Ui.personalVocabularyScreen || id == Ui.personalVocabularyList)
				&& !element.ClassListContains(Hidden))
				StopWordSpeech();
			element.EnableInClassList(Hidden, !visible);
			UpdateMainNavigation();
		}

		private void Show(string name, bool visible)
		{
			E(name).EnableInClassList(Hidden, !visible);
			UpdateMainNavigation();
		}

		private void FocusAndReveal(VisualElement element)
		{
			var scroll = _root.Q<ScrollView>(Ui.lessonScreen.ToString());
			if (!CanFocus(element))
				return;

			EventCallback<GeometryChangedEvent> focusAfterLayout = null;
			focusAfterLayout = _ =>
			{
				element.UnregisterCallback(focusAfterLayout);
				RevealAndFocus(scroll, element);
			};
			element.RegisterCallback(focusAfterLayout);
			RevealAndFocus(scroll, element);
		}

		private bool CanFocus(VisualElement element)
		{
			if (!this || element == null || element.panel == null || !element.enabledInHierarchy)
				return false;

			for (var ancestor = element; ancestor != null; ancestor = ancestor.parent)
				if (ancestor.ClassListContains(Hidden))
					return false;

			return true;
		}

		private void RevealAndFocus(ScrollView scroll, VisualElement element)
		{
			if (!CanFocus(element))
				return;

			scroll.ScrollTo(element);
			element.Focus();
		}

		private void FocusCurrentResponse()
		{
			if (_session == null)
				return;

			VisualElement target = Input;
			if (_session.UsesChoices)
				target = B(Ui.option0);
			else if (_session.UsesAssembly)
				target = _tokenButtons.FirstOrDefault(button => !button.ClassListContains(Hidden));
			else if (_session.UsesPairs)
				target = _pairLeftButtons.FirstOrDefault(button => !button.ClassListContains(Hidden));

			if (target != null)
				FocusAndReveal(target);
		}

		private void OnGeometry(GeometryChangedEvent evt) =>
			_root.EnableInClassList("compact", evt.newRect.width < CompactWidth);

		private void ShowHome()
		{
			if (_busy || _session.HasPendingSave || _personalVocabulary.HasPendingSave || _storyProgress?.HasPendingSave == true)
				return;

			_lesson = false;
			_done = false;
			_doneUnit = null;
			_doneExercise = null;
			ClearRehearsal();
			_settingsOpen = false;
			_vocabularyOpen = false;
			_personalVocabularyOpen = false;
			_returnToPersonalVocabulary = false;
			_returnToVocabulary = false;
			_placementOpen = false;
			_progressOpen = false;
			Show(Ui.placementScreen, false);
			Show(Ui.vocabularyScreen, false);
			Show(Ui.personalVocabularyScreen, false);
			Show("storyScreen", false);
			Show("progressScreen", false);
			Show(Ui.homeScreen, true);
			Show(Ui.lessonScreen, false);
			Show(Ui.settingsScreen, false);
			B(Ui.settingsButton).EnableInClassList(Selected, false);
			var mappedExerciseIds = new HashSet<string>(_skillCatalog?.LegacyMappedExerciseIds ?? Array.Empty<string>(),
				StringComparer.Ordinal);
			var items = _session.Profile.items.Where(item => !mappedExerciseIds.Contains(item.id)).ToArray();
			var skillProgress = _session.SkillProfile.skills;
			L(Ui.statSeen).text = (items.Length + skillProgress.Count(progress =>
				progress.history.Any(evidence => evidence.result != AttemptOutcome.SelfReported))).ToString();
			L(Ui.statRecall).text = (items.Count(item => item.recalls > 0) +
				skillProgress.Count(progress => progress.independentCount > 0)).ToString();
			L(Ui.statDelayed).text = (items.Count(item => item.delayedRecalls > 0) +
				skillProgress.Count(progress => !string.IsNullOrEmpty(progress.lastDelayedRecallUtc))).ToString();
			int pending = _session.PendingCount(_clock.UtcNow);
			L(Ui.reviewCount).text = T("reviewCount", pending);
			Show(Ui.reviewButton, pending > 0);
			Show(Ui.welcomeCard, ShouldWelcome());
			RenderCheckpointRecovery();
			RenderTime();
			RenderTopic();
			RefreshDailyWordReminder();
			SetMainNavigationSelection(_homeNavigationTarget);
		}

		private void RenderCheckpointRecovery()
		{
			bool unavailable = _session.CheckpointUnavailable;
			Show(Ui.checkpointRecovery, unavailable);
			B(Ui.continueButton).SetEnabled(!unavailable);
			B(Ui.reviewButton).SetEnabled(!unavailable);
			B(Ui.startButton).SetEnabled(!unavailable);
			B(Ui.welcomeZero).SetEnabled(!unavailable);
			B(Ui.welcomeFind).SetEnabled(!unavailable);
			B(Ui.placementButton).SetEnabled(!unavailable);
			B(Ui.vocabularyButton).SetEnabled(!unavailable);
			B(Ui.pictureVocabularyButton).SetEnabled(!unavailable);
			B(Ui.phrasebookButton).SetEnabled(!unavailable);
			B("storiesButton").SetEnabled(!unavailable && _storyProgress != null);
			B(Ui.checkpointDiscard).SetEnabled(unavailable && !_busy);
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
			StartTopic(true);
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

		private void RecordLearningActivity()
		{
			if (!_settings.RecordLearningActivity(_clock.UtcNow))
				return;

			_lightReturnSuggested = false;
			SaveSettings(false);
		}

		private void Continue()
		{
			if (_session.CheckpointUnavailable)
				return;

			var checkpoint = _session.LastCheckpoint;
			if (checkpoint != null)
			{
				ResumeCheckpoint(checkpoint);
				return;
			}

			ContinueToday(2);
		}

		private async void DiscardUnavailableCheckpoint()
		{
			if (_busy || !_session.CheckpointUnavailable)
				return;

			_busy = true;
			B(Ui.checkpointDiscard).SetEnabled(false);
			L(Ui.checkpointRecoveryNote).text = T("saving");
			try
			{
				await _session.DiscardUnavailableCheckpointAsync();
				if (!this)
					return;

				RenderCheckpointRecovery();
				RememberWelcome();
				ContinueToday(2);
			}
			catch (Exception error)
			{
				Debug.LogWarning("English unavailable checkpoint discard failed: " + error.Message);
				if (this)
					L(Ui.checkpointRecoveryNote).text = T("checkpointDiscardError");
			}
			finally
			{
				if (this)
				{
					_busy = false;
					RenderCheckpointRecovery();
				}
			}
		}

		private void ResumeCheckpoint(SessionCheckpoint checkpoint)
		{
			RememberWelcome();
			if (checkpoint.plan.mission != null &&
				(checkpoint.missionCheckpoint != null || checkpoint.cursor == checkpoint.plan.steps.Length))
			{
				if (checkpoint.missionCheckpoint == null && checkpoint.plan.steps.Length > 0)
					_session.RestorePlan(checkpoint, _clock.UtcNow);

				_budget.Restore(checkpoint.plan.budget, checkpoint.activeSeconds, checkpoint.outcomes);
				_budget.Begin();
				_lesson = true;
				Show(Ui.homeScreen, false);
				Show(Ui.lessonScreen, true);
				StartMission(checkpoint.plan, checkpoint);
				return;
			}

			_session.RestorePlan(checkpoint, _clock.UtcNow);
			_budget.Restore(checkpoint.plan.budget, checkpoint.activeSeconds, checkpoint.outcomes);
			_budget.Begin();
			_lesson = true;
			Show(Ui.homeScreen, false);
			Show(Ui.lessonScreen, true);
			if (_session.PlanCompleted)
			{
				ShowPlanDone(_session.Unit);
				return;
			}

			var previousOutcome = checkpoint.outcomes[checkpoint.cursor - 1];
			ShowCurrent(_curriculum.UnitFor(previousOutcome.exerciseId));
		}

		private void ContinueToday(int maxRepairs, int maxPlanSteps = 0)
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
			StartTopic(SessionPlanner.TodaySource, maxRepairs, maxPlanSteps);
		}

		private void StartTopic() => StartTopic(SessionPlanner.ManualPracticeSource);
		private void StartTopic(bool today) => StartTopic(
			today ? SessionPlanner.TodaySource : SessionPlanner.ManualPracticeSource
		);
		private void StartReviewOnly() => StartTopic(SessionPlanner.ReviewOnlySource);

		private void StartTopic(string source) => StartTopic(source, 2);

		private void StartTopic(string source, int maxRepairs, int maxPlanSteps = 0, bool includeMission = true)
		{
			if (_session.CheckpointUnavailable)
				return;

			RememberWelcome();
			_budget.Choose(_budget.Minutes);
			_budget.Begin();
			if (source == SessionPlanner.TodaySource || source == SessionPlanner.ReviewOnlySource)
			{
				var request = new SessionRequest
				{
					source = source,
					budget = _budget.Minutes == 0 ? 10 : _budget.Minutes,
					seed = _session.Profile.attempts,
					focus = source == SessionPlanner.TodaySource ? _settings.Focus : null,
					resumeUnitId = source == SessionPlanner.TodaySource
						? _curriculum.units[_selected].id
						: _session.Profile.lastUnit,
					maxRepairs = source == SessionPlanner.TodaySource ? maxRepairs : 0
				};
				var plan = BuildTodayPlan(request, includeMission);
				if (source == SessionPlanner.TodaySource && maxPlanSteps > 0)
				{
					request.maxRepairs = Math.Min(
						request.maxRepairs,
						Math.Max(0, maxPlanSteps - plan.steps.Length)
					);
					if (request.maxRepairs != plan.maxRepairs)
						plan = BuildTodayPlan(request, includeMission);
				}
				if (plan.mission != null && plan.steps.Length == 0)
				{
					_lesson = true;
					Show(Ui.homeScreen, false);
					Show(Ui.lessonScreen, true);
					StartMission(plan, null);
					return;
				}

				_session.StartPlan(plan, _clock.UtcNow);
			}
			else if (source == SessionPlanner.ManualPracticeSource)
				_session.StartManualPractice(_curriculum.units[_selected], _clock.UtcNow);
			else
				throw new ArgumentException("Unknown session source.", nameof(source));

			_lesson = true;
			Show(Ui.homeScreen, false);
			Show(Ui.lessonScreen, true);
			if (_session.State == LessonSessionState.Empty)
			{
				ShowEmptySession();
				return;
			}

			RenderExercise();
			ShowIntroduction();
		}

		private void ShowIntroduction()
		{
			_intro = true;
			L(Ui.introTitle).text = T("ruleTitle");
			var unit = _curriculum.UnitFor(_session.Current.id);
			L(Ui.introRule).text = _session.CurrentIsPersonalVocabulary
				? T("personalVocabularyIntroduction")
				: unit.rule;
			bool hasModel = !_session.CurrentIsPersonalVocabulary && !string.IsNullOrEmpty(unit.modelPhrase);
			Show(Ui.modelPractice, hasModel);
			L(Ui.modelPhrase).text = unit.modelPhrase;
			Show(Ui.lessonIntro, true);
			Show(Ui.exerciseBody, false);
			FocusAndReveal(B(Ui.beginButton));
		}

		private void BeginPractice()
		{
			if (_intro)
			{
				ClearRehearsal();
			}
			_intro = false;
			Show(Ui.lessonIntro, false);
			Show(Ui.exerciseBody, true);
			var exercise = _session.Current;
			FocusCurrentResponse();
		}

		private bool HasPendingLessonSave => _session?.HasPendingSave == true || _missionSession?.HasPendingSave == true;

		private void OpenLessonExitConfirmation()
		{
			if (_busy || _lessonExitOpen)
				return;

			bool missionOpen = !E("missionPanel").ClassListContains(Hidden);
			bool pendingSave = HasPendingLessonSave;
			_lessonExitOpen = true;
			L("lessonExitTitle").text = T(missionOpen ? "missionExitTitle" : "lessonExitTitle");
			L("lessonExitNote").text = T(pendingSave
				? "lessonExitPendingSave"
				: missionOpen ? "missionExitNote" : "lessonExitNote");
			B("lessonExitStay").text = T("lessonExitStay");
			B("lessonExitConfirm").text = T(missionOpen ? "missionExit" : "lessonExitConfirm");
			B("lessonExitConfirm").SetEnabled(!pendingSave);
			B(Ui.homeButton).SetEnabled(false);
			Show("lessonExitConfirmation", true);
			FocusAndReveal(B("lessonExitStay"));
		}

		private void CancelLessonExit()
		{
			if (!_lessonExitOpen)
				return;

			_lessonExitOpen = false;
			Show("lessonExitConfirmation", false);
			B(Ui.homeButton).SetEnabled(!_busy && !HasPendingLessonSave);
			if (_session?.HasPendingSave == true)
				FocusAndReveal(B(Ui.retryButton));
			else if (_missionSession?.HasPendingSave == true)
				FocusAndReveal(MissionButton("missionRetry"));
			else if (!E("missionPanel").ClassListContains(Hidden))
				FocusAndReveal(_missionSession?.State == MissionSessionState.Running
					? _missionAnswerField
					: MissionButton("missionContinue"));
			else if (_session?.Answered == true)
				FocusAndReveal(B(Ui.advanceButton));
			else if (_done)
				FocusAndReveal(E(Ui.doneContinue).ClassListContains(Hidden) ? B(Ui.doneHome) : B(Ui.doneContinue));
			else if (_intro)
				FocusAndReveal(B(Ui.beginButton));
			else
				FocusCurrentResponse();
		}

		private void ConfirmLessonExit()
		{
			if (!_lessonExitOpen || _busy || HasPendingLessonSave)
				return;

			_lessonExitOpen = false;
			Show("lessonExitConfirmation", false);
			BackFromLesson();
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
				await _session.PersistAsync(_budget.ActiveSeconds);
				if (!this)
					return;

				var outcome = _session.Evaluation?.Outcome;
				if (!_session.Skipped &&
					(outcome is AnswerOutcome.Correct or AnswerOutcome.Incorrect or AnswerOutcome.MinorTypo) &&
					!_session.HasPendingSave)
					RecordLearningActivity();

				string saveStatusKey = _session.Skipped
					? "skipNoProgress"
					: _session.SelfReportSaved
						? "selfReportSaved"
						: _session.Evaluation?.Outcome == AnswerOutcome.MinorTypo
							? "minorTypoSaved"
							: _session.Evaluation?.Outcome == AnswerOutcome.NeedsSelfCheck
								? "selfCheckNoProgress"
								: "saved";
				L(Ui.saveStatus).text = T(saveStatusKey);
				Show(Ui.selfReportButton, _session.CanSelfReport);
				Show(Ui.selfReportStatus, _session.SelfReportSaved);
				if (_session.SelfReportSaved)
					L(Ui.selfReportStatus).text = T("selfReportSaved");
				Show(Ui.advanceButton, true);
				FocusAndReveal(B(Ui.advanceButton));
			}
			catch (Exception error)
			{
				Debug.LogWarning("English profile save failed: " + error.Message);
				if (!this)
					return;

				L(Ui.saveStatus).text = T("saveError");
				Show(Ui.retryButton, true);
				FocusAndReveal(B(Ui.retryButton));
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
			if (finished)
			{
				_session.CompleteLesson();
				ShowLessonDone(previousUnit, previous, canDoConfirmed);
				return;
			}

			_session.Next(_clock.UtcNow);
			if (_session.PlanCompleted)
			{
				ShowPlanDone(previousUnit);
				return;
			}

			if (_session.State == LessonSessionState.Empty)
			{
				ShowEmptySession();
				return;
			}
			if (_session.Current == null)
			{
				_session.TryExit();
				ShowHome();
				return;
			}
			if (_session.Source == SessionPlanner.TodaySource && _budget.Reached)
			{
				ShowBudgetReached(previousUnit);
				return;
			}

			ShowCurrent(previousUnit);
		}

		private void ShowCurrent(Unit previousUnit)
		{
			RenderExercise();
			var nextUnit = _curriculum.UnitFor(_session.Current.id);
			if (previousUnit != nextUnit && !_session.HasLearningEvidenceForExercise(_session.Current.id))
				ShowIntroduction();
		}

		private void ShowLessonDone(Unit unit, Exercise exercise, bool canDoConfirmed)
		{
			_done = true;
			_doneUnit = unit;
			_doneExercise = exercise;
			int lesson = exercise.lesson;
			string canDo = canDoConfirmed && unit.canDo != null && lesson <= unit.canDo.Length
				? unit.canDo[lesson - 1]
				: null;
			if (_session.Source == SessionPlanner.TodaySource)
				_budget.LessonDone(canDo);
			_closing = _session.Source == SessionPlanner.TodaySource && _budget.Reached;
			string statements = _closing ? SessionCanDo() : canDo;
			bool hasCanDo = !string.IsNullOrEmpty(statements);
			bool canDoPending = !canDoConfirmed && unit.canDo != null && lesson > 0 && lesson <= unit.canDo.Length;
			bool showCanDoFeedback = hasCanDo || canDoPending;
			Show(Ui.doneCanDoTitle, showCanDoFeedback);
			Show(Ui.doneCanDo, hasCanDo);
			Show(Ui.doneCanDoNote, showCanDoFeedback);
			Show(Ui.donePractice, false);
			Show(Ui.doneTip, false);
			L(Ui.doneCanDoTitle).text = T(hasCanDo ? "doneCanDoTitle" : "doneCanDoPendingTitle");
			L(Ui.doneCanDo).text = statements ?? string.Empty;
			L(Ui.doneCanDoNote).text = T(hasCanDo ? "doneCanDoNote" : "doneCanDoPendingNote");
			bool canRate = !string.IsNullOrEmpty(unit.theme) &&
				_session.Source == SessionPlanner.ManualPracticeSource && !_session.IsColdRecall;
			Show(Ui.rateTitle, canRate);
			Show(Ui.rateRow, canRate);
			Show(Ui.rateThanks, false);
			Show(Ui.coldRecallNote, false);
			Show(Ui.coldRecallButton, false);
			bool last = lesson == unit.LessonCount;
			bool personalPractice = _session.CurrentIsPersonalVocabulary;
			L(Ui.doneTitle).text = personalPractice
				? T("personalVocabularyPracticeDone", unit.title)
				: _closing
				? T("closingTitle")
				: last ? T("lessonDoneLast", unit.title) : T("lessonDoneTitle", lesson, unit.LessonCount);
			L(Ui.doneNote).text = personalPractice
				? T("personalVocabularyPracticeDoneNote")
				: _closing
				? T("closingSaved") + " " + ReviewSummary()
				: last ? T("lessonDoneLastNote") : T("lessonDoneNote", unit.LessonSize(lesson));
			B(Ui.doneContinue).text = T(_closing ? "closingContinue" : "doneContinue");
			B(Ui.doneHome).text = T(personalPractice ? "personalVocabularyReturn" : _closing ? "closingHome" : "doneHome");
			Show(Ui.doneContinue, !personalPractice);
			Show(Ui.doneHome, true);
			B(Ui.doneContinue).EnableInClassList("primary", !_closing && !personalPractice);
			B(Ui.doneContinue).EnableInClassList("ghost", _closing || personalPractice);
			B(Ui.doneContinue).EnableInClassList("grow", !_closing && !personalPractice);
			B(Ui.doneHome).EnableInClassList("primary", _closing || personalPractice);
			B(Ui.doneHome).EnableInClassList("ghost", !_closing && !personalPractice);
			B(Ui.doneHome).EnableInClassList("grow", _closing || personalPractice);
			Show(Ui.lessonDone, true);
			Show(Ui.exerciseBody, false);
			FocusAndReveal(B(personalPractice ? Ui.doneHome : Ui.doneContinue));
		}

		private void ShowBudgetReached(Unit unit)
		{
			_done = true;
			_doneUnit = unit;
			_closing = true;
			_intro = false;
			Show(Ui.doneCanDoTitle, false);
			Show(Ui.doneCanDo, false);
			Show(Ui.doneCanDoNote, false);
			Show(Ui.donePractice, false);
			Show(Ui.doneTip, false);
			Show(Ui.rateTitle, false);
			Show(Ui.rateRow, false);
			Show(Ui.rateThanks, false);
			Show(Ui.coldRecallNote, false);
			Show(Ui.coldRecallButton, false);
			L(Ui.doneTitle).text = T("closingTitle");
			L(Ui.doneNote).text = T("closingSaved") + " " + ReviewSummary();
			B(Ui.doneContinue).text = T("closingContinue");
			B(Ui.doneHome).text = T("closingHome");
			Show(Ui.doneContinue, true);
			Show(Ui.doneHome, true);
			B(Ui.doneContinue).EnableInClassList("primary", false);
			B(Ui.doneContinue).EnableInClassList("ghost", true);
			B(Ui.doneContinue).EnableInClassList("grow", false);
			B(Ui.doneHome).EnableInClassList("primary", true);
			B(Ui.doneHome).EnableInClassList("ghost", false);
			B(Ui.doneHome).EnableInClassList("grow", true);
			Show(Ui.lessonIntro, false);
			Show(Ui.lessonDone, true);
			Show(Ui.exerciseBody, false);
			FocusAndReveal(B(Ui.doneContinue));
		}

		private void ShowPlanDone(Unit unit)
		{
			var checkpoint = _session.LastCheckpoint;
			if (_missionSessionFactory != null && checkpoint?.plan?.mission != null)
			{
				StartMission(checkpoint.plan, checkpoint);
				return;
			}

			_done = true;
			_doneUnit = unit;
			_closing = false;
			_intro = false;
			string statements = _session.Source == SessionPlanner.TodaySource ? SessionCanDo() : null;
			bool hasCanDo = !string.IsNullOrEmpty(statements);
			Show(Ui.doneCanDoTitle, hasCanDo);
			Show(Ui.doneCanDo, hasCanDo);
			Show(Ui.doneCanDoNote, hasCanDo);
			L(Ui.donePractice).text = T(
				"sessionPlanPractice",
				_session.PlanStepCount,
				string.Join(" · ", _session.PlanUnitTitles)
			);
			Show(Ui.donePractice, true);
			L(Ui.doneTip).text = T("sessionPlanTip");
			Show(Ui.doneTip, true);
			L(Ui.doneCanDoTitle).text = T("doneCanDoTitle");
			L(Ui.doneCanDo).text = statements ?? string.Empty;
			L(Ui.doneCanDoNote).text = T("doneCanDoNote");
			Show(Ui.rateTitle, false);
			Show(Ui.rateRow, false);
			Show(Ui.rateThanks, false);
			Show(Ui.coldRecallNote, false);
			Show(Ui.coldRecallButton, false);
			L(Ui.doneTitle).text = T("sessionPlanDoneTitle");
			L(Ui.doneNote).text = T("sessionPlanDoneNote");
			Show(Ui.doneContinue, true);
			B(Ui.doneContinue).text = T("sessionPlanContinue");
			B(Ui.doneContinue).EnableInClassList("primary", false);
			B(Ui.doneContinue).EnableInClassList("ghost", true);
			B(Ui.doneContinue).EnableInClassList("grow", false);
			Show(Ui.doneHome, true);
			B(Ui.doneHome).text = T("sessionPlanFinish");
			B(Ui.doneHome).EnableInClassList("primary", true);
			B(Ui.doneHome).EnableInClassList("ghost", false);
			B(Ui.doneHome).EnableInClassList("grow", true);
			Show(Ui.lessonIntro, false);
			Show(Ui.lessonDone, true);
			Show(Ui.exerciseBody, false);
			FocusAndReveal(B(Ui.doneContinue));
		}

		private void ShowEmptySession()
		{
			_done = true;
			_doneUnit = null;
			_closing = false;
			_intro = false;
			Show(Ui.lessonIntro, false);
			Show(Ui.exerciseBody, false);
			Show(Ui.lessonDone, true);
			Show(Ui.doneCanDoTitle, false);
			Show(Ui.doneCanDo, false);
			Show(Ui.doneCanDoNote, false);
			Show(Ui.donePractice, false);
			Show(Ui.doneTip, false);
			Show(Ui.rateTitle, false);
			Show(Ui.rateRow, false);
			Show(Ui.rateThanks, false);
			Show(Ui.coldRecallNote, false);
			Show(Ui.coldRecallButton, false);
			Show(Ui.doneContinue, false);
			Show(Ui.doneHome, true);
			L(Ui.doneTitle).text = T("sessionEmptyTitle");
			L(Ui.doneNote).text = T("sessionEmptyNote");
			B(Ui.doneHome).text = T("doneHome");
			FocusAndReveal(B(Ui.doneHome));
		}

		private void RateLesson(int answer)
		{
			if (!_done || _doneUnit == null || _session.Source != SessionPlanner.ManualPracticeSource ||
				string.IsNullOrEmpty(_doneUnit.theme))
				return;

			_settings.RecordDifficulty(_doneUnit.theme, _doneUnit.level, answer);
			SaveSettings(false);
			Show(Ui.rateTitle, false);
			Show(Ui.rateRow, false);
			Show(Ui.rateThanks, true);
			bool offerColdRecall = answer == DifficultyAnswer.TooEasy &&
				_session.Source == SessionPlanner.ManualPracticeSource && _doneExercise != null &&
				_session.Profile.items.Any(item => item.id == _doneExercise.id);
			Show(Ui.coldRecallNote, offerColdRecall);
			Show(Ui.coldRecallButton, offerColdRecall);
		}

		private void StartColdRecall()
		{
			if (_busy || !_done || _session.Source != SessionPlanner.ManualPracticeSource || _doneExercise == null)
				return;

			string exerciseId = _doneExercise.id;
			if (!_session.TryExit())
				return;

			_session.StartColdRecall(exerciseId, _clock.UtcNow);
			_done = false;
			_doneUnit = null;
			_intro = false;
			_closing = false;
			_lesson = true;
			Show(Ui.homeScreen, false);
			Show(Ui.lessonScreen, true);
			RenderExercise();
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
			RenderTodayPreview();
		}

		private void RenderTime()
		{
			foreach (Ui id in TimeButtons)
				B(id).EnableInClassList(Selected, _budget.Minutes == int.Parse(id.ToString().Substring(4)));

			B(Ui.timeFree).EnableInClassList(Selected, !_budget.IsSet);
			L(Ui.timeNote).text = T(
				_budget.Minutes == 5
					? _lightReturnSuggested ? "returnLightNote" : "timeLightNote"
					: _budget.IsSet ? "timeNote" : "timeFreeNote"
			);
		}

		private void RenderTodayPreview()
		{
			var profile = _session.Profile;
			var skillProfile = _session.SkillProfile;
			int routeIndex = Array.FindIndex(_curriculum.units, unit => unit.id == profile.lastUnit);
			var routeUnit = routeIndex >= 0 ? _curriculum.units[routeIndex] : _curriculum.units[_selected];
			var plan = BuildTodayPlan(new SessionRequest
			{
				source = SessionPlanner.TodaySource,
				budget = _budget.Minutes == 0 ? 10 : _budget.Minutes,
				seed = profile.attempts,
				focus = _settings.Focus,
				resumeUnitId = routeUnit.id,
				maxRepairs = 2
			});
			var knownExerciseIds = profile.items.Select(item => item.id).ToHashSet(StringComparer.Ordinal);
			var knownSkillIds = skillProfile.skills
				.Where(progress => progress.recognitionCount > 0 || progress.independentCount > 0)
				.Select(progress => progress.skillId)
				.ToHashSet(StringComparer.Ordinal);
			int reviewCount = plan.steps.Count(step => step.isSkillStep
				? step.isDueReview || step.isRepair
				: knownExerciseIds.Contains(step.exerciseId));
			int newGoalCount = plan.steps
				.Where(step => step.isSkillStep
					? !knownSkillIds.Contains(step.skillId)
					: !knownExerciseIds.Contains(step.exerciseId))
				.Select(step => step.unitId)
				.Distinct(StringComparer.Ordinal)
				.Count();

			L(Ui.todayGoal).text = T("todayGoal", routeUnit.title, routeUnit.goal);
			string composition = T(
				"todayComposition",
				plan.steps.Length,
				reviewCount,
				newGoalCount
			);
			L(Ui.todayComposition).text = plan.mission == null
				? composition
				: composition + " · " + T("todayMissionIncluded");
			B(Ui.continueButton).text = T(routeIndex >= 0 ? "continueButton" : "todayStartButton");
		}

		private SessionPlan BuildTodayPlan(SessionRequest request, bool includeMission = true)
		{
			var plan = _skillCatalog == null || _skillLessons.Length == 0
				? SessionPlanner.Build(request, _curriculum, _session.Profile, _clock.UtcNow)
				: SkillTodayPlanBuilder.Build(
				request,
				_curriculum,
				_session.Profile,
				_session.SkillProfile,
				_skillCatalog,
				_skillLessons,
				_clock.UtcNow
			);
			return includeMission ? (_missionSessionFactory?.AttachIfFits(plan) ?? plan) : plan;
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

		private async void ContinueLesson()
		{
			bool budgetedPlanReady = _closing && _session.IsPlanSession &&
				_session.State == LessonSessionState.Presenting;
			if (_busy || !_done || (!budgetedPlanReady && _session.State != LessonSessionState.Completed))
				return;
			if (budgetedPlanReady)
			{
				_done = false;
				ShowCurrent(_doneUnit);
				return;
			}

			if (_session.PlanCompleted)
			{
				_busy = true;
				B(Ui.doneContinue).SetEnabled(false);
				B(Ui.doneHome).SetEnabled(false);
				try
				{
					if (_session.LastCheckpoint != null)
						await _session.ClearCheckpointAsync();
					if (!this || !_session.TryExit())
						return;

					_budget.Choose(5);
					RenderTime();
					RenderTodayPreview();
					ContinueToday(2, 5);
				}
				catch (Exception error)
				{
					Debug.LogWarning("English checkpoint clear failed: " + error.Message);
					if (this)
						L(Ui.doneNote).text = T("saveError");
				}
				finally
				{
					if (this)
					{
						_busy = false;
						B(Ui.doneContinue).SetEnabled(true);
						B(Ui.doneHome).SetEnabled(true);
					}
				}

				return;
			}

			var previousUnit = _doneUnit;
			_session.Next(_clock.UtcNow);
			_done = false;
			if (_session.PlanCompleted)
			{
				ShowPlanDone(previousUnit);
				return;
			}

			if (_session.State == LessonSessionState.Empty)
			{
				ShowEmptySession();
				return;
			}
			if (_session.Current == null)
			{
				_session.TryExit();
				ShowHome();
				return;
			}

			ShowCurrent(previousUnit);
		}

		private void OnKey(KeyDownEvent evt)
		{
			if (_lessonExitOpen)
			{
				if (evt.keyCode == KeyCode.Escape)
				{
					evt.StopImmediatePropagation();
					evt.PreventDefault();
					CancelLessonExit();
				}

				return;
			}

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
			if (_personalVocabularyOpen)
			{
				if (evt.keyCode == KeyCode.Escape)
					BackFromPersonalVocabulary();

				return;
			}
			if (!E("storyScreen").ClassListContains(Hidden))
			{
				if (evt.keyCode == KeyCode.Escape)
					BackFromStoryScreen();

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
			{
				evt.StopImmediatePropagation();
				evt.PreventDefault();
				OpenLessonExitConfirmation();
				return;
			}
			if (evt.keyCode != KeyCode.Return && evt.keyCode != KeyCode.KeypadEnter)
				return;
			if (_missionSession != null)
			{
				if (evt.target is not Button && _missionSession.State == MissionSessionState.Running)
				{
					evt.StopImmediatePropagation();
					evt.PreventDefault();
					SubmitMissionResponse();
				}

				return;
			}

			if (evt.target is Button)
			{
				return;
			}
			evt.StopImmediatePropagation();
			evt.PreventDefault();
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

		private void Update()
		{
			if (_vocabularyOpen || _personalVocabularyOpen)
				RefreshWordSpeechAvailability();
			if (_weeklyReview == null)
				return;

			try
			{
				_weeklyReview.TrackActivity(CurrentPracticeStrand());
				if (_weeklyReview.HasPendingSave && !_weeklyReviewSaveFailed && !_weeklyReview.WritesBlocked)
					PersistWeeklyReview();
			}
			catch (Exception error)
			{
				Debug.LogWarning("Weekly review tracking failed: " + error.Message);
				_weeklyReviewSaveFailed = true;
			}
		}

		private void OnDestroy()
		{
			StopWordSpeech();
			ReleaseRecording();
			_root?.UnregisterCallback<KeyDownEvent>(OnKey, TrickleDown.TrickleDown);
			_root?.UnregisterCallback<GeometryChangedEvent>(OnGeometry);
		}
	}
}