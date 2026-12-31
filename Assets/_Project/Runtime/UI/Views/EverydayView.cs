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
	public sealed class EverydayView : MonoBehaviour
	{
		internal const string Hidden = "hidden";
		internal const string Selected = "selected";
		internal const string MainNavigation = "mainNavigation";
		internal const string MainNavToday = "mainNavToday";
		internal const string MainNavPractice = "mainNavPractice";
		internal const string MainNavProgress = "mainNavProgress";
		internal const string CafeUnit = "a1.services";
		private const string TokenPrefix = "token";
		private const string PickedPrefix = "picked";
		internal const string WordTheme = "topic-words";
		internal const string PhrasalTheme = "topic-phrasal";
		internal const string ChoiceCorrect = "choice-correct";
		internal const string ChoiceWrong = "choice-wrong";
		internal const string FeedbackCueClass = "answer-feedback-cue";
		internal const string CorrectFeedbackCue = "✓";
		internal const string IncorrectFeedbackCue = "×";
		internal const string ThemeCardPrefix = "theme";
		private const string SubjectNameClass = "subject-name";
		internal const string SubjectRungClass = "subject-rung";
		internal const string SubjectRangeClass = "subject-range";
		internal const string SubjectEvidenceClass = "subject-evidence";
		private const string LadderRowPrefix = "ladderRow";
		private const int LadderRowCount = 44;
		internal const string LadderLevelClass = "ladder-level";
		internal const string LadderTitleClass = "ladder-title";
		internal const string LadderTagClass = "ladder-tag";
		internal const string LadderEvidenceClass = "ladder-evidence";
		internal CompanionPresenter CompanionPresenter { get; private set; }
		internal EffectsPresenter EffectsPresenter { get; private set; }
		internal ExercisePresenter ExercisePresenter { get; private set; }
		internal MissionPresenter MissionPresenter { get; private set; }
		internal NavigationPresenter NavigationPresenter { get; private set; }
		internal PairsPresenter PairsPresenter { get; private set; }
		internal PersonalVocabularyPresenter PersonalVocabularyPresenter { get; private set; }
		internal PersonalVocabularyTransferPresenter PersonalVocabularyTransferPresenter { get; private set; }
		internal PlacementPresenter PlacementPresenter { get; private set; }
		internal PracticePresenter PracticePresenter { get; private set; }
		internal ProgressPresenter ProgressPresenter { get; private set; }
		internal RehearsalPresenter RehearsalPresenter { get; private set; }
		internal RewardPresenter RewardPresenter { get; private set; }
		internal SettingsPresenter SettingsPresenter { get; private set; }
		internal StoriesPresenter StoriesPresenter { get; private set; }
		internal AdventurePresenter AdventurePresenter { get; private set; }
		internal VocabularyPresenter VocabularyPresenter { get; private set; }
		private const int PlanSteps = 10;
		private const long KeyboardLayoutDelayMilliseconds = 50;
		internal const int ExtraPlanSteps = 5;
		internal Curriculum Curriculum { get; set; }
		internal PictureVocabularyCatalog PictureVocabularyCatalog { get; private set; }
		internal PictureChoiceCatalog PictureChoices { get; private set; }
		internal SkillCatalogIndex SkillCatalog { get; set; }
		private LessonDefinition[] _skillLessons = Array.Empty<LessonDefinition>();
		private LocalizationService _strings;
		private IInterstitialAds _ads;
		private AdSession _adSession;
		internal LessonSession Session { get; set; }
		internal SettingsSession SettingsSession { get; set; }
		internal DailyWordReminderSession DailyWordReminderSession { get; set; }
		internal WeeklyReviewSession WeeklyReviewSession { get; set; }
		internal IClock Clock { get; set; }
		internal bool SettingsOpen { get; set; }
		internal bool BackLeavesApp { get; set; }
		internal Action LeaveApp { get; set; } = Application.Quit;
		internal Func<Rect> KeyboardArea { get; set; } =
			() => TouchScreenKeyboard.visible ? TouchScreenKeyboard.area : default;
		internal string HomeNavigationTarget { get; set; } = MainNavToday;
		private bool _guideShown;
		private bool _lightReturnSuggested;
		internal VisualElement Root { get; set; }
		internal int SelectedUnitIndex { get; set; }
		internal bool LessonOpen { get; set; }
		internal bool LessonExitOpen { get; set; }
		internal bool Busy { get; private set; }
		internal bool IntroOpen { get; set; }
		internal bool LessonDone { get; set; }
		private Unit _doneUnit;
		private Exercise _doneExercise;
		private int _adviceTarget;
		internal string[] Options { get; set; }
		internal string Track { get; set; }
		internal string Subject { get; set; }
		internal Button[] LadderRows { get; set; }
		internal int[] LadderUnits { get; set; } = Array.Empty<int>();
		private Rect _safeArea;
		private Rect _keyboardArea;
		private VisualElement _keyboardFocus;
		private bool _applicationFocused = true;
		private bool _applicationPaused;
		internal bool TopicOpen { get; set; }
		internal SessionTracker Tracker { get; set; }
		internal string PreviewUnitId { get; set; }
		internal bool RulePreviewOpen { get; set; }
		internal string[] Tokens { get; set; }
		internal Button[] TokenButtons { get; set; }
		internal Button[] PickedButtons { get; set; }
		internal List<int> PickedTokens { get; } = new();
		internal Button[] MistakeButtons { get; private set; }
		internal Button[] OrderButtons { get; private set; }
		internal Button[] PlacedOrderButtons { get; private set; }
		internal Button[] GapSlotButtons { get; private set; }
		internal Button[] GapWordButtons { get; private set; }

		private void Awake() => CreatePresenters();

		private void CreatePresenters()
		{
			if (ExercisePresenter != null)
				return;

			CompanionPresenter = new CompanionPresenter(this);
			EffectsPresenter = new EffectsPresenter(this);
			ExercisePresenter = new ExercisePresenter(this);
			MissionPresenter = new MissionPresenter(this);
			NavigationPresenter = new NavigationPresenter(this);
			PairsPresenter = new PairsPresenter(this);
			PersonalVocabularyPresenter = new PersonalVocabularyPresenter(this);
			PersonalVocabularyTransferPresenter = new PersonalVocabularyTransferPresenter(this);
			PlacementPresenter = new PlacementPresenter(this);
			PracticePresenter = new PracticePresenter(this);
			ProgressPresenter = new ProgressPresenter(this);
			RehearsalPresenter = new RehearsalPresenter(this);
			RewardPresenter = new RewardPresenter(this);
			SettingsPresenter = new SettingsPresenter(this);
			StoriesPresenter = new StoriesPresenter(this);
			AdventurePresenter = new AdventurePresenter(this);
			VocabularyPresenter = new VocabularyPresenter(this);
		}

		public void Construct(
			Curriculum curriculum,
			PictureVocabularyCatalog pictureVocabularyCatalog,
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
			IWordSpeech wordSpeech = null,
			IInterstitialAds ads = null,
			ISoundEffects sounds = null,
			AdventureSession adventures = null,
			PictureChoiceCatalog pictureChoices = null
		)
		{
			if (Session != null)
				throw new InvalidOperationException("View already constructed.");

			CreatePresenters();

			BackLeavesApp = Application.platform == RuntimePlatform.Android;
			Curriculum = curriculum;
			PictureVocabularyCatalog = pictureVocabularyCatalog
				?? throw new ArgumentNullException(nameof(pictureVocabularyCatalog));
			PictureChoices = pictureChoices;
			SkillCatalog = skillCatalog;
			_skillLessons = skillLessons ?? Array.Empty<LessonDefinition>();
			_strings = strings;
			SettingsSession = settings ?? throw new ArgumentNullException(nameof(settings));
			DailyWordReminderSession = dailyWordReminder;
			VocabularyPresenter.WordSpeech = wordSpeech;
			WeeklyReviewSession = weeklyReview;
			Clock = clock ?? throw new ArgumentNullException(nameof(clock));
			_lightReturnSuggested = SettingsSession.ShouldOfferLightReturn(Clock.UtcNow);
			MissionPresenter.MissionSessionFactory = missionSessionFactory;
			PersonalVocabularyPresenter.PersonalVocabularySession = personalVocabulary
				?? throw new ArgumentNullException(nameof(personalVocabulary));
			PersonalVocabularyTransferPresenter.PersonalVocabularyTransferService = personalVocabularyTransfer;
			Tracker = new SessionTracker(Clock);
			Session = new LessonSession(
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
			var document = GetComponent<UIDocument>();
			Root = document.rootVisualElement;
			if (Application.isMobilePlatform)
			{
				Root.AddToClassList("touch");
				if (!Application.isEditor)
					document.panelSettings.referenceResolution = DeviceLayout.TouchReferenceResolution;
			}
			foreach (EverydayUi id in new[]
				{
					EverydayUi.brand, EverydayUi.tagline, EverydayUi.eyebrow, EverydayUi.headline, EverydayUi.subtitle,
					EverydayUi.courseLabel, EverydayUi.pilotNotice,
					EverydayUi.progressTitle,
					EverydayUi.settingsTitle, EverydayUi.settingsSubtitle, EverydayUi.pictureAttributionNote,
					EverydayUi.welcomeTitle, EverydayUi.welcomeNote, EverydayUi.welcomeZeroNote,
					EverydayUi.welcomeChooseNote, EverydayUi.checkpointRecoveryTitle, EverydayUi.checkpointRecoveryNote,
					EverydayUi.doneCanDoTitle, EverydayUi.doneCanDoNote, EverydayUi.rateTitle, EverydayUi.rateThanks,
					EverydayUi.coldRecallNote
				})
				L(id).text = T(id.ToString());
			foreach (EverydayUi id in new[]
				{
					EverydayUi.continueButton, EverydayUi.reviewButton, EverydayUi.previousUnit, EverydayUi.nextUnit,
					EverydayUi.startButton,
					EverydayUi.hintButton, EverydayUi.ruleButton, EverydayUi.checkButton, EverydayUi.skipButton,
					EverydayUi.advanceButton, EverydayUi.retryButton,
					EverydayUi.dismissButton,
					EverydayUi.settingsButton, EverydayUi.settingsDone, EverydayUi.doneContinue,
					EverydayUi.welcomeZero, EverydayUi.welcomeChoose,
					EverydayUi.checkpointDiscard, EverydayUi.rateEasy, EverydayUi.rateRight, EverydayUi.rateHard,
					EverydayUi.coldRecallButton, EverydayUi.adviceStay,
					EverydayUi.selfReportButton
				})
				B(id).text = T(id.ToString());
			B(EverydayUi.settingsButton).clicked += SettingsPresenter.ToggleSettings;
			B("settingsBack").text = T("settingsBack");
			B("settingsBack").clicked += SettingsPresenter.CloseSettings;
			B("themeButton").Q<Label>().text = T("themeButton");
			B("themeButton").clicked += SettingsPresenter.OpenThemes;
			B(EverydayUi.settingsDone).clicked += SettingsPresenter.CloseSettings;
			NavigationPresenter.BindMainNavigation();
			B("practiceBack").text = T("practiceBack");
			B("practiceBack").clicked += PracticePresenter.ReturnToCatalog;
			PracticePresenter.BindCatalog();
			L("focusTitle").text = T("focusTitle");
			L("focusNote").text = T("focusNote");
			L("dailyWordReminderTitle").text = T("dailyWordReminderTitle");
			L("dailyWordReminderNote").text = T("dailyWordReminderNote");
			var dailyWordReminderToggle = Root.Q<Toggle>("dailyWordReminderToggle");
			dailyWordReminderToggle.label = T("dailyWordReminderLabel");
			dailyWordReminderToggle.SetValueWithoutNotify(SettingsSession.DailyWordReminderEnabled);
			SettingsPresenter.ShowDailyWordReminder(DailyWordReminderSession?.IsSupported == true);
			dailyWordReminderToggle.RegisterValueChangedCallback(evt =>
				SettingsPresenter.SetDailyWordReminder(evt.newValue));
			SettingsPresenter.BindFeel();
			foreach (string focus in StudyFocus.All)
			{
				string captured = focus;
				var button = B("focus" + char.ToUpperInvariant(focus[0]) + focus.Substring(1));
				button.text = T(button.name);
				button.clicked += () => SettingsPresenter.SelectFocus(captured);
			}
			foreach (string theme in AppThemes.All)
			{
				string captured = theme;
				string card = SettingsPresenter.ThemeCardName(theme);
				L(card + "Name").text = T(card + "Name");
				L(card + "Note").text = T(card + "Note");
				L(card + "Tag").text = T("themeSelected");
				Root.Q<Button>(card).clicked += () => SettingsPresenter.SelectTheme(captured);
			}
			SettingsPresenter.BindLooks();
			SettingsPresenter.BindTextScale();
			Label saveStatus = L(EverydayUi.saveStatus);
			saveStatus.AddToClassList("status-empty");
			saveStatus.RegisterValueChangedCallback(change =>
				saveStatus.EnableInClassList("status-empty", string.IsNullOrEmpty(change.newValue)));
			SettingsPresenter.ApplyTheme();
			SettingsPresenter.ApplyLook();
			SettingsPresenter.ApplyTextScale();
			SettingsPresenter.RenderFocus();
			if (SettingsSession.HasPendingSave)
				SettingsPresenter.SaveSettings(false);
			Input.label = T("answerLabel");
			B(EverydayUi.beginButton).text = T("beginButton");
			B(EverydayUi.beginButton).clicked += BeginPractice;
			L(EverydayUi.modelInstruction).text = T("modelPractice");
			RehearsalPresenter.BindRehearsal();
			B(EverydayUi.continueButton).clicked += Continue;
			B(EverydayUi.checkpointDiscard).clicked += DiscardUnavailableCheckpoint;
			B(EverydayUi.reviewButton).clicked += StartReviewOnly;
			B(EverydayUi.startButton).clicked += StartTopic;
			B(EverydayUi.previousUnit).clicked += () => PracticePresenter.MoveTopic(-1);
			B(EverydayUi.nextUnit).clicked += () => PracticePresenter.MoveTopic(1);
			B(EverydayUi.homeButton).clicked += VocabularyPresenter.BackFromLesson;
			B("lessonExitStay").clicked += CancelLessonExit;
			B("lessonExitConfirm").clicked += ConfirmLessonExit;
			B(EverydayUi.welcomeZero).clicked += () => StartCourseAt("A0");
			foreach (string level in Curriculum.Levels.Skip(1))
			{
				B("courseStart" + level).clicked += () => StartCourseAt(level);
				B("courseStart" + level).text = level;
			}
			B("courseSkipTopic").clicked += SkipCourseTopic;
			B(EverydayUi.welcomeChoose).clicked += ChooseMyself;
			B(EverydayUi.rateEasy).clicked += () => RateLesson(DifficultyAnswer.TooEasy);
			B(EverydayUi.rateRight).clicked += () => RateLesson(DifficultyAnswer.Right);
			B(EverydayUi.rateHard).clicked += () => RateLesson(DifficultyAnswer.TooHard);
			B(EverydayUi.adviceMove).clicked += AcceptAdvice;
			B(EverydayUi.adviceStay).clicked += DismissAdvice;
			B(EverydayUi.doneContinue).clicked += ContinueLesson;
			B(EverydayUi.doneHome).clicked += VocabularyPresenter.BackFromLesson;
			B(EverydayUi.coldRecallButton).clicked += StartColdRecall;
			B(EverydayUi.hintButton).clicked += ExercisePresenter.ShowNextHint;
			B(EverydayUi.ruleButton).clicked += () => ExercisePresenter.ShowReference(true);
			B(EverydayUi.skipButton).clicked += ExercisePresenter.SkipCurrent;
			B(EverydayUi.dismissButton).clicked += () => Show(EverydayUi.reference, false);
			B(EverydayUi.checkButton).clicked += ExercisePresenter.Check;
			B(EverydayUi.advanceButton).clicked += Advance;
			B(EverydayUi.retryButton).clicked += Save;
			B(EverydayUi.selfReportButton).clicked += ExercisePresenter.SaveSelfReport;
			B(EverydayUi.previewRule).clicked += PracticePresenter.ToggleRulePreview;
			B(EverydayUi.filterAll).text = T("filterAll");
			B(EverydayUi.filterWords).text = T("filterWords");
			B(EverydayUi.filterPhrasal).text = T("filterPhrasal");
			B(EverydayUi.filterAll).clicked += () => PracticePresenter.SelectTrack(null);
			B(EverydayUi.filterWords).clicked += () => PracticePresenter.SelectTrack(Unit.WordTrack);
			B(EverydayUi.filterPhrasal).clicked += () => PracticePresenter.SelectTrack(Unit.PhrasalTrack);
			B(EverydayUi.subjectAll).Q<Label>().text = T("subjectAll");
			B(EverydayUi.subjectAll).clicked += () => PracticePresenter.SelectSubject(null);
			foreach (string subject in Themes.Ids)
			{
				string captured = subject;
				var button = Root.Q<Button>(SubjectButtonName(subject));
				button.Q<Label>(className: SubjectNameClass).text = T("subject_" + subject);
				button.clicked += () => PracticePresenter.SelectSubject(captured);
			}
			LadderRows = Enumerable.Range(0, LadderRowCount)
				.Select(i => Root.Q<Button>(LadderRowPrefix + i.ToString("00"))).ToArray();
			for (int i = 0; i < LadderRows.Length; i++)
			{
				int row = i;
				LadderRows[i].clicked += () => PracticePresenter.SelectLadderRow(row);
			}
			B(EverydayUi.assemblyUndo).text = T("assemblyUndo");
			B(EverydayUi.assemblyUndo).clicked += ExercisePresenter.UndoToken;
			TokenButtons = Enumerable.Range(0, Exercise.MaxTiles).Select(i => Root.Q<Button>(TokenPrefix + i))
				.ToArray();
			for (int i = 0; i < TokenButtons.Length; i++)
			{
				int index = i;
				BindBlock(TokenButtons[i], () => ExercisePresenter.PickToken(index),
					position => ExercisePresenter.DropToken(index, position));
			}
			PickedButtons = Enumerable.Range(0, Exercise.MaxTiles).Select(i => Root.Q<Button>(PickedPrefix + i))
				.ToArray();
			for (int i = 0; i < PickedButtons.Length; i++)
			{
				int index = i;
				BindBlock(PickedButtons[i], () => ExercisePresenter.RemovePicked(index),
					position => ExercisePresenter.DropPicked(index, position));
			}
			L("assemblyEmpty").text = T("assemblyEmpty");
			MistakeButtons = Enumerable.Range(0, Exercise.MaxMistakeWords).Select(i => Root.Q<Button>("mistakeWord" + i))
				.ToArray();
			for (int i = 0; i < MistakeButtons.Length; i++)
			{
				int index = i;
				MistakeButtons[i].clicked += () => ExercisePresenter.PickMistake(index);
			}
			OrderButtons = Enumerable.Range(0, ConversationOrder.MaxLines).Select(i => Root.Q<Button>("orderLine" + i))
				.ToArray();
			PlacedOrderButtons = Enumerable.Range(0, ConversationOrder.MaxLines)
				.Select(i => Root.Q<Button>("orderPlaced" + i)).ToArray();
			for (int i = 0; i < ConversationOrder.MaxLines; i++)
			{
				int index = i;
				OrderButtons[i].clicked += () => ExercisePresenter.PlaceLine(index);
				PlacedOrderButtons[i].clicked += () => ExercisePresenter.ReturnLine(index);
			}
			L("orderEmpty").text = T("orderEmpty");
			GapSlotButtons = Enumerable.Range(0, GappedText.MaxGaps).Select(i => Root.Q<Button>("gapSlot" + i)).ToArray();
			for (int i = 0; i < GapSlotButtons.Length; i++)
			{
				int index = i;
				GapSlotButtons[i].clicked += () => ExercisePresenter.SelectGap(index);
			}
			GapWordButtons = Enumerable.Range(0, GappedText.MaxBankWords).Select(i => Root.Q<Button>("gapWord" + i))
				.ToArray();
			for (int i = 0; i < GapWordButtons.Length; i++)
			{
				int index = i;
				GapWordButtons[i].clicked += () => ExercisePresenter.PlaceGapWord(index);
			}
			B("switchInput").clicked += ExercisePresenter.SwitchInput;
			B(EverydayUi.pictureTextButton).clicked += ExercisePresenter.TogglePictureText;
			B(EverydayUi.levelA0).text = T("levelStart");
			foreach (EverydayUi id in new[] { EverydayUi.levelA0, EverydayUi.levelA1, EverydayUi.levelA2,
				EverydayUi.levelB1, EverydayUi.levelB2, EverydayUi.levelC1 })
			{
				EverydayUi captured = id;
				B(id).clicked += () => PracticePresenter.SelectLevel(captured.ToString().Substring(5));
			}
			foreach (EverydayUi id in new[] { EverydayUi.option0, EverydayUi.option1, EverydayUi.option2,
				EverydayUi.option3 })
			{
				int index = (int)id - (int)EverydayUi.option0;
				B(id).clicked += () => ExercisePresenter.Submit(Options[index]);
			}
			Root.RegisterCallback<PointerDownEvent>(OnPracticePointerDown, TrickleDown.TrickleDown);
			Root.RegisterCallback<KeyDownEvent>(OnPracticeKeyDown, TrickleDown.TrickleDown);
			Root.RegisterCallback<WheelEvent>(OnPracticeWheel, TrickleDown.TrickleDown);
			Root.RegisterCallback<ChangeEvent<string>>(OnPracticeTextChanged, TrickleDown.TrickleDown);
			Root.RegisterCallback<KeyDownEvent>(OnKey, TrickleDown.TrickleDown);
			Root.RegisterCallback<GeometryChangedEvent>(OnGeometry);
			SelectedUnitIndex = Math.Max(0, Array.FindIndex(curriculum.units, x => x.id == profile.lastUnit));
			VocabularyPresenter.BindVocabulary();
			PairsPresenter.BindPairs();
			PlacementPresenter.BindPlacement();
			MissionPresenter.BindMissionUi();
			StoriesPresenter.StoryProgressSession = storyProgress;
			StoriesPresenter.BindStoryUi();
			AdventurePresenter.Session = adventures;
			AdventurePresenter.Bind();
			ProgressPresenter.BindProgressUi();
			BindAds(ads);
			EffectsPresenter.Sounds = sounds;
			EffectsPresenter.Bind();
			CompanionPresenter.Bind();
			RewardPresenter.Bind();
			ShowHome();
		}

		private void BindAds(IInterstitialAds ads)
		{
			_ads = ads;
			Show("adsSetting", _ads != null);
			if (_ads == null)
				return;

			L("adsTitle").text = T("adsTitle");
			L("adsNote").text = T("adsNote");
			B("adsPrivacy").text = T("adsPrivacy");
			B("adsPrivacy").clicked += _ads.ShowPrivacyOptions;
			_ads.PrivacyOptionsChanged += RenderAdPrivacy;
			RenderAdPrivacy();
			_adSession = new AdSession(_ads, SettingsSession, Clock, () => SettingsPresenter.SaveSettings(false));
			_adSession.Start();
		}

		private void RenderAdPrivacy() => Show("adsPrivacy", _ads.PrivacyOptionsRequired);

		internal void ShowHomeAfterFinishedSession()
		{
			ShowHome();
			_adSession?.FinishSession();
		}

		internal VisualElement E(EverydayUi id) => Root.Q(id.ToString());
		internal VisualElement E(string name) => Root.Q(name);
		internal Label L(EverydayUi id) => Root.Q<Label>(id.ToString());
		internal Label L(string name) => Root.Q<Label>(name);
		internal Button B(EverydayUi id) => Root.Q<Button>(id.ToString());
		internal Button B(string name) => Root.Q<Button>(name);
		internal TextField Input => Root.Q<TextField>(EverydayUi.answerInput.ToString());
		internal string T(string key, params object[] arguments) => _strings.Get(key, arguments);
		internal void Show(EverydayUi id, bool visible)
		{
			var element = E(id);
			if (!visible && (id == EverydayUi.vocabularyScreen || id == EverydayUi.personalVocabularyScreen ||
				id == EverydayUi.personalVocabularyList)
				&& !element.ClassListContains(Hidden))
				VocabularyPresenter.StopWordSpeech();
			element.EnableInClassList(Hidden, !visible);
			NavigationPresenter.UpdateMainNavigation();
			UpdateLessonDock();
		}

		internal void Show(string name, bool visible)
		{
			E(name).EnableInClassList(Hidden, !visible);
			NavigationPresenter.UpdateMainNavigation();
			UpdateLessonDock();
		}

		internal void UpdateLessonDock()
		{
			bool visible = !E(EverydayUi.lessonScreen).ClassListContains(Hidden) &&
				!E(EverydayUi.exerciseBody).ClassListContains(Hidden) &&
				E("missionPanel").ClassListContains(Hidden);
			E("lessonDock").EnableInClassList(Hidden, !visible);
			UpdateScreenHeader();
			bool lesson = !E(EverydayUi.lessonScreen).ClassListContains(Hidden);
			bool guide = !lesson && GuideNeeded();
			E("lessonCompanion").EnableInClassList(Hidden, !lesson && !guide);
			bool guideOpened = guide && !_guideShown;
			_guideShown = guide;
			if (guideOpened)
				CompanionPresenter.ShowGuide();
		}

		private void UpdateScreenHeader()
		{
			bool practice = IsVisible(nameof(EverydayUi.homeScreen)) && IsVisible("practiceSection") &&
				IsVisible("practiceTopic");
			bool any = ShowHeaderSlot("headerPractice", practice);
			any |= ShowHeaderSlot("headerLesson", IsVisible(nameof(EverydayUi.lessonScreen)));
			any |= ShowHeaderSlot("headerVocabulary", IsVisible(nameof(EverydayUi.vocabularyScreen)));
			any |= ShowHeaderSlot("headerPersonalVocabulary", IsVisible(nameof(EverydayUi.personalVocabularyScreen)));
			any |= ShowHeaderSlot("headerProgress", IsVisible("progressScreen"));
			any |= ShowHeaderSlot("headerAdventure", IsVisible("adventureScreen"));
			any |= ShowHeaderSlot("headerStory", IsVisible("storyScreen"));
			any |= ShowHeaderSlot("headerPlacement", IsVisible(nameof(EverydayUi.placementScreen)));
			any |= ShowHeaderSlot("headerSettings", IsVisible(nameof(EverydayUi.settingsScreen)));
			E("screenHeader").EnableInClassList(Hidden, !any);
		}

		internal bool IsVisible(string name) => !E(name).ClassListContains(Hidden);

		private bool ShowHeaderSlot(string name, bool visible)
		{
			E(name).EnableInClassList(Hidden, !visible);
			return visible;
		}

		private bool GuideNeeded() => E(EverydayUi.settingsScreen).ClassListContains(Hidden) &&
			E("progressScreen").ClassListContains(Hidden) &&
			E(EverydayUi.homeScreen).ClassListContains(Hidden) &&
			(E("adventureScreen").ClassListContains(Hidden) || E("adventureScene").ClassListContains(Hidden));

		internal void FocusAndReveal(VisualElement element)
		{
			var scroll = Root.Q<ScrollView>(EverydayUi.lessonScreen.ToString());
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

			if (scroll.Contains(element))
				scroll.ScrollTo(element);

			element.Focus();
		}

		private void BindBlock(Button button, Action tapped, Action<Vector2> dropped)
		{
			var drag = new WordBlockDrag(E(EverydayUi.assemblyAnswer), dropped);
			button.AddManipulator(drag);
			button.clicked += () =>
			{
				if (!drag.ConsumeClick())
					tapped();
			};
		}

		internal void FocusCurrentResponse()
		{
			if (Session == null)
				return;

			VisualElement target = Input;
			if (Session.UsesChoices)
				target = B(EverydayUi.option0);
			else if (Session.UsesTiles)
				target = TokenButtons.FirstOrDefault(button => !button.ClassListContains(Hidden));
			else if (Session.UsesMistake)
				target = MistakeButtons[0];
			else if (Session.UsesOrder)
				target = OrderButtons.FirstOrDefault(button => !button.ClassListContains(Hidden));
			else if (Session.UsesGaps)
				target = GapWordButtons.FirstOrDefault(button => button.enabledSelf);
			else if (Session.UsesPairs)
				target = PairsPresenter.PairLeftButtons.FirstOrDefault(button => !button.ClassListContains(Hidden));

			if (target != null)
				FocusAndReveal(target);
		}

		private void OnGeometry(GeometryChangedEvent evt)
		{
			Root.EnableInClassList("compact", evt.newRect.width < DeviceLayout.CompactWidth);
			Root.EnableInClassList("short", evt.newRect.height < DeviceLayout.ShortHeight);
			ApplySafeArea();
		}

		private void ApplySafeArea()
		{
			_safeArea = Screen.safeArea;
			Vector4 insets = DeviceLayout.SafeInsets(_safeArea, new Vector2(Screen.width, Screen.height),
				Root.layout.width);
			Root.style.paddingLeft = insets.x;
			Root.style.paddingTop = insets.y;
			Root.style.paddingRight = insets.z;
			Root.style.paddingBottom = Mathf.Max(insets.w, DeviceLayout.KeyboardInset(_keyboardArea,
				new Vector2(Screen.width, Screen.height), Root.layout.width));
		}

		private void TrackKeyboard()
		{
			Rect area = KeyboardArea();
			var focused = Root.panel?.focusController.focusedElement as VisualElement;
			TextField field = focused as TextField ?? focused?.GetFirstAncestorOfType<TextField>();
			if (area == _keyboardArea && field == _keyboardFocus)
				return;

			_keyboardArea = area;
			_keyboardFocus = field;
			Root.EnableInClassList("keyboard-open", area.height > 0);
			ApplySafeArea();
			if (area.height > 0 && field != null)
				RevealAboveKeyboard(field);
		}

		private void RevealAboveKeyboard(TextField field)
		{
			var scroll = field.GetFirstAncestorOfType<ScrollView>();
			if (scroll == null)
				return;

			(string prompt, string action) = field.name switch
			{
				"answerInput" => ("prompt", "checkButton"),
				"missionAnswer" => ("missionPrompt", "missionSubmit"),
				"adventureAnswer" => ("adventurePrompt", "adventureNext"),
				"placementWritingInput" => ("placementWritingPrompt", "placementWritingCheck"),
				_ => (null, null)
			};
			scroll.schedule.Execute(() =>
			{
				Reveal(scroll, prompt == null ? null : Root.Q(prompt));
				Reveal(scroll, field);
				Reveal(scroll, action == null ? null : Root.Q(action));
			}).StartingIn(KeyboardLayoutDelayMilliseconds);
		}

		private void Reveal(ScrollView scroll, VisualElement element)
		{
			if (element != null && CanFocus(element))
				scroll.ScrollTo(element);
		}

		private void RevealFeedback()
		{
			var scroll = Root.Q<ScrollView>(EverydayUi.lessonScreen.ToString());
			scroll.schedule.Execute(() =>
			{
				var feedback = E(EverydayUi.feedback);
				if (CanFocus(feedback))
					scroll.ScrollTo(feedback);
			});
		}

		internal void ShowHome()
		{
			if (Busy || Session.HasPendingSave ||
				PersonalVocabularyPresenter.PersonalVocabularySession.HasPendingSave ||
				StoriesPresenter.StoryProgressSession?.HasPendingSave == true ||
				AdventurePresenter.Session?.HasPendingSave == true)
				return;

			LessonOpen = false;
			LessonDone = false;
			_doneUnit = null;
			_doneExercise = null;
			RehearsalPresenter.ClearRehearsal();
			SettingsOpen = false;
			VocabularyPresenter.VocabularyOpen = false;
			PersonalVocabularyPresenter.PersonalVocabularyOpen = false;
			PersonalVocabularyPresenter.ReturnToPersonalVocabulary = false;
			VocabularyPresenter.ReturnToVocabulary = false;
			PlacementPresenter.PlacementOpen = false;
			ProgressPresenter.ProgressOpen = false;
			StoriesPresenter.CloseReader();
			AdventurePresenter.Close();
			Show(EverydayUi.placementScreen, false);
			Show(EverydayUi.vocabularyScreen, false);
			Show(EverydayUi.personalVocabularyScreen, false);
			Show("storyScreen", false);
			Show("adventureScreen", false);
			Show("progressScreen", false);
			Show(EverydayUi.homeScreen, true);
			Show(EverydayUi.lessonScreen, false);
			Show(EverydayUi.settingsScreen, false);
			B(EverydayUi.settingsButton).EnableInClassList(Selected, false);
			ProgressPresenter.RenderHomeProgress();
			RewardPresenter.RenderHome();
			int pending = Session.PendingCount(Clock.UtcNow);
			L(EverydayUi.reviewCount).text = T("reviewCount", pending);
			Show(EverydayUi.reviewButton, pending > 0);
			Show(EverydayUi.welcomeCard, ShouldWelcome());
			RenderCheckpointRecovery();
			CompanionPresenter.ShowHome(pending, _lightReturnSuggested);
			PracticePresenter.RenderTopic();
			AdventurePresenter.RenderSeasons();
			SettingsPresenter.RefreshDailyWordReminder();
			NavigationPresenter.ShowHomeTarget();
		}

		private void RenderCheckpointRecovery()
		{
			bool unavailable = Session.CheckpointUnavailable;
			Show(EverydayUi.checkpointRecovery, unavailable);
			B(EverydayUi.continueButton).SetEnabled(!unavailable);
			B(EverydayUi.reviewButton).SetEnabled(!unavailable);
			B(EverydayUi.startButton).SetEnabled(!unavailable);
			B(EverydayUi.welcomeZero).SetEnabled(!unavailable);
			B(EverydayUi.welcomeFind).SetEnabled(!unavailable);
			B(EverydayUi.placementButton).SetEnabled(!unavailable);
			B(EverydayUi.vocabularyButton).SetEnabled(!unavailable);
			B(EverydayUi.pictureVocabularyButton).SetEnabled(!unavailable);
			B(EverydayUi.phrasebookButton).SetEnabled(!unavailable);
			E("seasonShelf").SetEnabled(!unavailable);
			B("storiesButton").SetEnabled(!unavailable && StoriesPresenter.StoryProgressSession != null);
			B(EverydayUi.checkpointDiscard).SetEnabled(unavailable && !Busy);
		}

		private bool ShouldWelcome() =>
			!SettingsSession.Welcomed && Session.Profile.attempts == 0 &&
			string.IsNullOrEmpty(Session.Profile.lastUnit) && string.IsNullOrEmpty(Session.Profile.courseStartLevel);

		internal void RememberWelcome()
		{
			if (SettingsSession.MarkWelcomed())
				SettingsPresenter.SaveSettings(false);

			Show(EverydayUi.welcomeCard, false);
		}

		internal Unit CourseTopic => CourseRoute.NextTopic(Curriculum, Session.Profile);

		internal void StartCourseAt(string level)
		{
			var unit = CourseRoute.Available(Curriculum).FirstOrDefault(topic => topic.level == level);
			if (unit != null)
				SaveCoursePosition(unit, level, ContinueCourse);
		}

		private void SkipCourseTopic()
		{
			var current = CourseTopic;
			var next = CourseRoute.Available(Curriculum).SkipWhile(unit => unit != current).Skip(1).FirstOrDefault();
			if (next != null)
				SaveCoursePosition(next, null, () =>
				{
					RenderTodayPreview();
					ProgressPresenter.RenderHomeProgress();
				});
		}

		private async void SaveCoursePosition(Unit unit, string level, Action complete)
		{
			bool saved = false;
			await RunBusyAsync(
				() => Session.SetCoursePositionAsync(unit, level),
				null,
				_ => L(EverydayUi.todayComposition).text = T("saveError"),
				onSuccess: () => saved = true
			);
			if (this && saved)
				complete();
		}

		private void ContinueCourse()
		{
			var unit = CourseTopic;
			if (unit == null || Busy || LessonOpen)
				return;
			if (Session.Profile.courseUnit != unit.id)
			{
				SaveCoursePosition(unit, null, ContinueCourse);
				return;
			}

			Track = null;
			Subject = null;
			SelectedUnitIndex = Array.IndexOf(Curriculum.units, unit);
			StartTopic(SessionPlanner.ManualPracticeSource, 2, courseLesson: true);
		}

		private void ChooseMyself()
		{
			RememberWelcome();
			NavigationPresenter.NavigateToPractice();
		}

		internal static string SubjectButtonName(string subject) =>
			"subject" + char.ToUpperInvariant(subject[0]) + subject.Substring(1);

		internal bool InSubject(Unit unit) => Subject == null || unit.theme == Subject;

		internal void RecordLearningActivity()
		{
			if (!SettingsSession.RecordLearningActivity(Clock.UtcNow))
				return;

			_lightReturnSuggested = false;
			SettingsPresenter.SaveSettings(false);
		}

		internal bool IsCourseLesson { get; private set; }

		private void Continue()
		{
			if (Session.CheckpointUnavailable)
				return;

			var checkpoint = Session.LastCheckpoint;
			if (checkpoint != null)
			{
				ResumeCheckpoint(checkpoint);
				return;
			}

			ContinueCourse();
		}

		internal async Awaitable RunBusyAsync(
			Func<Awaitable> action,
			Action refresh,
			Action<Exception> onFailure,
			Action onStarting = null,
			Action onSuccess = null,
			Action onFinally = null,
			bool trackBusy = true)
		{
			if (trackBusy && Busy)
				return;

			if (trackBusy)
				Busy = true;
			try
			{
				onStarting?.Invoke();
				refresh?.Invoke();
				await action();
				if (this)
					onSuccess?.Invoke();
			}
			catch (Exception error)
			{
				if (this)
				{
					try
					{
						onFailure?.Invoke(error);
					}
					catch (Exception handlerError)
					{
						Debug.LogWarning("UI operation failure handler failed: " + handlerError);
					}
				}
			}
			finally
			{
				if (this)
				{
					if (trackBusy)
						Busy = false;
					try
					{
						refresh?.Invoke();
						onFinally?.Invoke();
					}
					catch (Exception error)
					{
						Debug.LogWarning("UI operation refresh failed: " + error);
					}
				}
				else if (trackBusy)
					Busy = false;
			}
		}

		private async void DiscardUnavailableCheckpoint()
		{
			if (Busy || !Session.CheckpointUnavailable)
				return;

			await RunBusyAsync(
				() => Session.DiscardUnavailableCheckpointAsync(),
				RenderCheckpointRecovery,
				error =>
				{
					Debug.LogWarning("English unavailable checkpoint discard failed: " + error);
					L(EverydayUi.checkpointRecoveryNote).text = T("checkpointDiscardError");
				},
				() =>
				{
					B(EverydayUi.checkpointDiscard).SetEnabled(false);
					L(EverydayUi.checkpointRecoveryNote).text = T("saving");
				},
				() =>
				{
					RenderCheckpointRecovery();
					RememberWelcome();
					Root.schedule.Execute(ContinueCourse);
				}
			);
		}

		private void ResumeCheckpoint(SessionCheckpoint checkpoint)
		{
			RememberWelcome();
			ProgressPresenter.CaptureSessionBaseline();
			if (checkpoint.plan.mission != null &&
				(checkpoint.missionCheckpoint != null || checkpoint.cursor == checkpoint.plan.steps.Length))
			{
				if (checkpoint.missionCheckpoint == null && checkpoint.plan.steps.Length > 0)
					Session.RestorePlan(checkpoint, Clock.UtcNow);

				Tracker.Restore(checkpoint.activeSeconds, checkpoint.outcomes);
				Tracker.Begin();
				LessonOpen = true;
				Show(EverydayUi.homeScreen, false);
				Show(EverydayUi.lessonScreen, true);
				MissionPresenter.StartMission(checkpoint.plan, checkpoint);
				return;
			}

			Session.RestorePlan(checkpoint, Clock.UtcNow);
			Tracker.Restore(checkpoint.activeSeconds, checkpoint.outcomes);
			Tracker.Begin();
			LessonOpen = true;
			Show(EverydayUi.homeScreen, false);
			Show(EverydayUi.lessonScreen, true);
			if (Session.PlanCompleted)
			{
				ShowPlanDone(Session.Unit);
				return;
			}

			ShowCurrent(checkpoint.cursor == 0
				? null
				: Curriculum.UnitFor(checkpoint.outcomes[checkpoint.cursor - 1].exerciseId));
		}

		internal void StartTopic() => StartTopic(SessionPlanner.ManualPracticeSource);
		internal void StartTopic(bool today) => StartTopic(
			today ? SessionPlanner.TodaySource : SessionPlanner.ManualPracticeSource
		);
		private void StartReviewOnly() => StartTopic(SessionPlanner.ReviewOnlySource);

		internal void StartTopic(string source) => StartTopic(source, 2);

		internal void StartTopic(string source, int maxRepairs, int maxPlanSteps = 0, bool includeMission = true,
			bool courseLesson = false)
		{
			if (Session.CheckpointUnavailable)
				return;

			IsCourseLesson = courseLesson;
			PersonalVocabularyPresenter.BeginResultVocabularyCapture();
			RememberWelcome();
			ProgressPresenter.CaptureSessionBaseline();
			Tracker.Restart();
			Tracker.Begin();
			if (source == SessionPlanner.TodaySource || source == SessionPlanner.ReviewOnlySource)
			{
				var request = new SessionRequest
				{
					source = source,
					budget = maxPlanSteps == ExtraPlanSteps ? ExtraPlanSteps : PlanSteps,
					seed = Session.Profile.attempts,
					focus = source == SessionPlanner.TodaySource ? SettingsSession.Focus : null,
					resumeUnitId = source == SessionPlanner.TodaySource
						? Curriculum.units[SelectedUnitIndex].id
						: Session.Profile.lastUnit,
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
					LessonOpen = true;
					Show(EverydayUi.homeScreen, false);
					Show(EverydayUi.lessonScreen, true);
					MissionPresenter.StartMission(plan, null);
					return;
				}

				Session.StartPlan(plan, Clock.UtcNow);
			}
			else if (source == SessionPlanner.ManualPracticeSource)
				Session.StartManualPractice(Curriculum.units[SelectedUnitIndex], Clock.UtcNow);
			else
				throw new ArgumentException("Unknown session source.", nameof(source));

			LessonOpen = true;
			Show(EverydayUi.homeScreen, false);
			Show(EverydayUi.lessonScreen, true);
			if (Session.State == LessonSessionState.Empty)
			{
				ShowEmptySession();
				return;
			}

			ExercisePresenter.RenderExercise();
			ShowIntroduction();
		}

		internal void ShowIntroduction()
		{
			IntroOpen = true;
			L(EverydayUi.introTitle).text = T("ruleTitle");
			var unit = Curriculum.UnitFor(Session.Current.id);
			var card = E(EverydayUi.introRule);
			if (Session.CurrentIsPersonalVocabulary)
				RuleCard.ShowText(card, T("personalVocabularyIntroduction"), key => T(key));
			else
				RuleCard.Show(card, unit, key => T(key));
			bool hasModel = !Session.CurrentIsPersonalVocabulary && !string.IsNullOrEmpty(unit.modelPhrase);
			Show(EverydayUi.modelPractice, hasModel);
			L(EverydayUi.modelPhrase).text = unit.modelPhrase;
			Show(EverydayUi.lessonIntro, true);
			Show(EverydayUi.exerciseBody, false);
			FocusAndReveal(B(EverydayUi.beginButton));
		}

		internal void BeginPractice()
		{
			if (IntroOpen)
			{
				RehearsalPresenter.ClearRehearsal();
			}
			IntroOpen = false;
			Show(EverydayUi.lessonIntro, false);
			Show(EverydayUi.exerciseBody, true);
			EffectsPresenter.Enter(E(EverydayUi.exerciseBody));
			CompanionPresenter.ShowTask();
			FocusCurrentResponse();
		}

		private bool HasPendingLessonSave => Session?.HasPendingSave == true ||
			MissionPresenter.MissionSession?.HasPendingSave == true;

		internal void OpenLessonExitConfirmation()
		{
			if (Busy || LessonExitOpen)
				return;

			bool missionOpen = !E("missionPanel").ClassListContains(Hidden);
			bool pendingSave = HasPendingLessonSave;
			LessonExitOpen = true;
			L("lessonExitTitle").text = T(missionOpen ? "missionExitTitle" : "lessonExitTitle");
			L("lessonExitNote").text = T(pendingSave
				? "lessonExitPendingSave"
				: missionOpen ? "missionExitNote" : "lessonExitNote");
			B("lessonExitStay").text = T("lessonExitStay");
			B("lessonExitConfirm").text = T(missionOpen ? "missionExit" : "lessonExitConfirm");
			B("lessonExitConfirm").SetEnabled(!pendingSave);
			B(EverydayUi.homeButton).SetEnabled(false);
			Show("lessonExitConfirmation", true);
			FocusAndReveal(B("lessonExitStay"));
		}

		internal void CancelLessonExit()
		{
			if (!LessonExitOpen)
				return;

			LessonExitOpen = false;
			Show("lessonExitConfirmation", false);
			B(EverydayUi.homeButton).SetEnabled(!Busy && !HasPendingLessonSave);
			if (Session?.HasPendingSave == true)
				FocusAndReveal(B(EverydayUi.retryButton));
			else if (MissionPresenter.MissionSession?.HasPendingSave == true)
				FocusAndReveal(MissionPresenter.MissionButton("missionRetry"));
			else if (!E("missionPanel").ClassListContains(Hidden))
				FocusAndReveal(MissionPresenter.MissionSession?.State == MissionSessionState.Running
					? MissionPresenter.MissionAnswerField
					: MissionPresenter.MissionButton("missionContinue"));
			else if (Session?.Answered == true)
				FocusAndReveal(B(EverydayUi.advanceButton));
			else if (LessonDone)
				FocusPrimaryDoneAction();
			else if (IntroOpen)
				FocusAndReveal(B(EverydayUi.beginButton));
			else
				FocusCurrentResponse();
		}

		private void ConfirmLessonExit()
		{
			if (!LessonExitOpen || Busy || HasPendingLessonSave)
				return;

			LessonExitOpen = false;
			Show("lessonExitConfirmation", false);
			VocabularyPresenter.BackFromLesson();
		}

		internal async void Save()
		{
			if (Busy)
				return;

			await RunBusyAsync(
				() => Session.PersistAsync(Tracker.ActiveSeconds),
				() => B(EverydayUi.homeButton).SetEnabled(!Busy && !Session.HasPendingSave),
				error =>
				{
					Debug.LogWarning("English profile save failed: " + error);
					L(EverydayUi.saveStatus).text = T("saveError");
					Show(EverydayUi.retryButton, true);
					FocusAndReveal(B(EverydayUi.retryButton));
				},
				() =>
				{
					Show(EverydayUi.retryButton, false);
					L(EverydayUi.saveStatus).text = T("saving");
				},
				() =>
				{
					var outcome = Session.Evaluation?.Outcome;
					if (!Session.Skipped &&
						(outcome is AnswerOutcome.Correct or AnswerOutcome.Incorrect or AnswerOutcome.MinorTypo) &&
						!Session.HasPendingSave)
						RecordLearningActivity();

					if (!Session.HasPendingSave)
						RewardPresenter.AnnounceNewMilestones();

					string saveStatusKey = Session.Skipped
						? "skipNoProgress"
						: Session.SelfReportSaved
							? "selfReportSaved"
							: Session.Evaluation?.Outcome == AnswerOutcome.MinorTypo
								? "minorTypoSaved"
								: Session.Evaluation?.Outcome == AnswerOutcome.NeedsSelfCheck
									? "selfCheckNoProgress"
									: "saved";
					L(EverydayUi.saveStatus).text = T(saveStatusKey);
					Show(EverydayUi.selfReportButton, Session.CanSelfReport);
					Show(EverydayUi.selfReportStatus, Session.SelfReportSaved);
					if (Session.SelfReportSaved)
						L(EverydayUi.selfReportStatus).text = T("selfReportSaved");
					Show(EverydayUi.advanceButton, true);
					FocusAndReveal(B(EverydayUi.advanceButton));
					RevealFeedback();
				}
			);
		}

		private void Advance()
		{
			if (Busy || !Session.Answered || Session.HasPendingSave)
				return;

			if (VocabularyPresenter.ReturnToVocabulary)
			{
				VocabularyPresenter.OpenVocabulary();
				return;
			}

			var previous = Session.Current;
			var previousUnit = Curriculum.UnitFor(previous.id);
			bool finished = Session.LessonFinished;
			bool canDoConfirmed = Session.CanDoConfirmed;
			string completionNote = null;
			if (finished && !Session.CurrentIsPersonalVocabulary)
				RewardPresenter.RecordFinishedLesson(previousUnit, previous.lesson);
			if (finished && Session.Source == SessionPlanner.TodaySource)
			{
				Session.CompleteLesson();
				string canDo = ConfirmedCanDo(previousUnit, previous, canDoConfirmed);
				Tracker.LessonDone(canDo);
				completionNote = T("lessonNoteDone", previous.lesson, previousUnit.LessonCount, previousUnit.title);
				if (canDo != null)
					completionNote += " " + T("lessonNoteCanDo", canDo);
			}
			else if (finished)
			{
				Session.CompleteLesson();
				ShowLessonDone(previousUnit, previous, canDoConfirmed);
				return;
			}

			Session.Next(Clock.UtcNow);
			if (Session.PlanCompleted)
			{
				ShowPlanDone(previousUnit);
				return;
			}

			if (Session.State == LessonSessionState.Empty)
			{
				ShowEmptySession();
				return;
			}
			if (Session.Current == null)
			{
				Session.TryExit();
				ShowHome();
				return;
			}
			ShowCurrent(previousUnit);
			L("lessonNote").text = completionNote ?? string.Empty;
			Show("lessonNote", completionNote != null);
		}

		private static string ConfirmedCanDo(Unit unit, Exercise exercise, bool confirmed) =>
			confirmed && unit.canDo != null && exercise.lesson <= unit.canDo.Length
				? unit.canDo[exercise.lesson - 1]
				: null;

		private void ShowCurrent(Unit previousUnit)
		{
			ExercisePresenter.RenderExercise();
			var nextUnit = Curriculum.UnitFor(Session.Current.id);
			if (previousUnit != nextUnit && !Session.HasLearningEvidenceForExercise(Session.Current.id))
				ShowIntroduction();
		}

		private void ShowLessonDone(Unit unit, Exercise exercise, bool canDoConfirmed)
		{
			LessonDone = true;
			_doneUnit = unit;
			_doneExercise = exercise;
			int lesson = exercise.lesson;
			string canDo = ConfirmedCanDo(unit, exercise, canDoConfirmed);
			if (Session.Source == SessionPlanner.TodaySource)
				Tracker.LessonDone(canDo);
			bool hasCanDo = !string.IsNullOrEmpty(canDo);
			bool canDoPending = !canDoConfirmed && unit.canDo != null && lesson > 0 && lesson <= unit.canDo.Length;
			bool showCanDoFeedback = hasCanDo || canDoPending;
			Show(EverydayUi.doneCanDoTitle, showCanDoFeedback);
			Show(EverydayUi.doneCanDo, hasCanDo);
			Show(EverydayUi.doneCanDoNote, showCanDoFeedback);
			Show(EverydayUi.donePractice, false);
			Show(EverydayUi.doneTip, false);
			L(EverydayUi.doneCanDoTitle).text = T(hasCanDo ? "doneCanDoTitle" : "doneCanDoPendingTitle");
			L(EverydayUi.doneCanDo).text = canDo ?? string.Empty;
			L(EverydayUi.doneCanDoNote).text = T(hasCanDo ? "doneCanDoNote" : "doneCanDoPendingNote");
			ProgressPresenter.RenderSessionProgress(unit);
			PersonalVocabularyPresenter.RenderResultVocabulary();
			bool canRate = !string.IsNullOrEmpty(unit.theme) &&
				Session.Source == SessionPlanner.ManualPracticeSource && !Session.IsColdRecall;
			Show(EverydayUi.rateTitle, canRate);
			Show(EverydayUi.rateRow, canRate);
			Show(EverydayUi.rateThanks, false);
			Show(EverydayUi.coldRecallNote, false);
			Show(EverydayUi.coldRecallButton, false);
			bool last = lesson == unit.LessonCount;
			bool personalPractice = Session.CurrentIsPersonalVocabulary;
			L(EverydayUi.doneTitle).text = personalPractice
				? T("personalVocabularyPracticeDone", unit.title)
				: last ? T("lessonDoneLast", unit.title) : T("lessonDoneTitle", lesson, unit.LessonCount);
			L(EverydayUi.doneNote).text = personalPractice
				? T("personalVocabularyPracticeDoneNote")
				: last ? T("lessonDoneLastNote") : T("lessonDoneNote", unit.LessonSize(lesson));
			B(EverydayUi.doneContinue).text = T("doneContinue");
			B(EverydayUi.doneHome).text = NavigationPresenter.LessonReturnLabel();
			Show(EverydayUi.doneContinue, !personalPractice);
			Show(EverydayUi.doneHome, true);
			B(EverydayUi.doneContinue).EnableInClassList("primary", !personalPractice);
			B(EverydayUi.doneContinue).EnableInClassList("ghost", personalPractice);
			B(EverydayUi.doneContinue).EnableInClassList("grow", !personalPractice);
			B(EverydayUi.doneHome).EnableInClassList("primary", personalPractice);
			B(EverydayUi.doneHome).EnableInClassList("ghost", !personalPractice);
			B(EverydayUi.doneHome).EnableInClassList("grow", personalPractice);
			Show(EverydayUi.lessonDone, true);
			Show(EverydayUi.exerciseBody, false);
			CompanionPresenter.Celebrate();
			FocusPrimaryDoneAction();
		}

		private void FocusPrimaryDoneAction()
		{
			var home = B(EverydayUi.doneHome);
			FocusAndReveal(home.ClassListContains("primary") || E(EverydayUi.doneContinue).ClassListContains(Hidden)
				? home
				: B(EverydayUi.doneContinue));
		}

		private void ShowPlanDone(Unit unit)
		{
			var checkpoint = Session.LastCheckpoint;
			if (MissionPresenter.MissionSessionFactory != null && checkpoint?.plan?.mission != null)
			{
				MissionPresenter.StartMission(checkpoint.plan, checkpoint);
				return;
			}

			LessonDone = true;
			_doneUnit = unit;
			IntroOpen = false;
			string statements = Session.Source == SessionPlanner.TodaySource ? SessionCanDo() : null;
			bool hasCanDo = !string.IsNullOrEmpty(statements);
			Show(EverydayUi.doneCanDoTitle, hasCanDo);
			Show(EverydayUi.doneCanDo, hasCanDo);
			Show(EverydayUi.doneCanDoNote, hasCanDo);
			L(EverydayUi.donePractice).text = T(
				"sessionPlanPractice",
				Session.PlanStepCount,
				string.Join(" · ", Session.PlanUnitTitles)
			);
			Show(EverydayUi.donePractice, true);
			L(EverydayUi.doneTip).text = T("sessionPlanTip");
			Show(EverydayUi.doneTip, true);
			L(EverydayUi.doneCanDoTitle).text = T("doneCanDoTitle");
			L(EverydayUi.doneCanDo).text = statements ?? string.Empty;
			L(EverydayUi.doneCanDoNote).text = T("doneCanDoNote");
			Show(EverydayUi.rateTitle, false);
			Show(EverydayUi.rateRow, false);
			Show(EverydayUi.rateThanks, false);
			Show(EverydayUi.coldRecallNote, false);
			Show(EverydayUi.coldRecallButton, false);
			L(EverydayUi.doneTitle).text = T("sessionPlanDoneTitle");
			L(EverydayUi.doneNote).text = T("sessionPlanDoneNote");
			ProgressPresenter.RenderSessionProgress(null);
			PersonalVocabularyPresenter.RenderResultVocabulary();
			Show(EverydayUi.doneContinue, true);
			B(EverydayUi.doneContinue).text = T("sessionPlanContinue");
			B(EverydayUi.doneContinue).EnableInClassList("primary", false);
			B(EverydayUi.doneContinue).EnableInClassList("ghost", true);
			B(EverydayUi.doneContinue).EnableInClassList("grow", false);
			Show(EverydayUi.doneHome, true);
			B(EverydayUi.doneHome).text = T("sessionPlanFinish");
			B(EverydayUi.doneHome).EnableInClassList("primary", true);
			B(EverydayUi.doneHome).EnableInClassList("ghost", false);
			B(EverydayUi.doneHome).EnableInClassList("grow", true);
			Show(EverydayUi.lessonIntro, false);
			Show(EverydayUi.lessonDone, true);
			Show(EverydayUi.exerciseBody, false);
			CompanionPresenter.Celebrate();
			FocusPrimaryDoneAction();
		}

		private void ShowEmptySession()
		{
			LessonDone = true;
			_doneUnit = null;
			IntroOpen = false;
			Show(EverydayUi.lessonIntro, false);
			Show(EverydayUi.exerciseBody, false);
			Show(EverydayUi.lessonDone, true);
			Show(EverydayUi.doneWords, false);
			Show(EverydayUi.doneCanDoTitle, false);
			Show(EverydayUi.doneCanDo, false);
			Show(EverydayUi.doneCanDoNote, false);
			Show("doneProgress", false);
			Show(EverydayUi.donePractice, false);
			Show(EverydayUi.doneTip, false);
			Show(EverydayUi.rateTitle, false);
			Show(EverydayUi.rateRow, false);
			Show(EverydayUi.rateThanks, false);
			Show(EverydayUi.coldRecallNote, false);
			Show(EverydayUi.coldRecallButton, false);
			Show(EverydayUi.doneContinue, false);
			Show(EverydayUi.doneHome, true);
			L(EverydayUi.doneTitle).text = T("sessionEmptyTitle");
			L(EverydayUi.doneNote).text = T("sessionEmptyNote");
			B(EverydayUi.doneHome).text = NavigationPresenter.LessonReturnLabel();
			FocusAndReveal(B(EverydayUi.doneHome));
		}

		private void RateLesson(int answer)
		{
			if (!LessonDone || _doneUnit == null || Session.Source != SessionPlanner.ManualPracticeSource ||
				string.IsNullOrEmpty(_doneUnit.theme))
				return;

			SettingsSession.RecordDifficulty(_doneUnit.theme, _doneUnit.level, answer);
			SettingsPresenter.SaveSettings(false);
			Show(EverydayUi.rateTitle, false);
			Show(EverydayUi.rateRow, false);
			Show(EverydayUi.rateThanks, true);
			bool offerColdRecall = answer == DifficultyAnswer.TooEasy &&
				Session.Source == SessionPlanner.ManualPracticeSource && _doneExercise != null &&
				Session.Profile.items.Any(item => item.id == _doneExercise.id);
			Show(EverydayUi.coldRecallNote, offerColdRecall);
			Show(EverydayUi.coldRecallButton, offerColdRecall);
		}

		private void StartColdRecall()
		{
			if (Busy || !LessonDone || Session.Source != SessionPlanner.ManualPracticeSource || _doneExercise == null)
				return;

			string exerciseId = _doneExercise.id;
			if (!Session.TryExit())
				return;

			PersonalVocabularyPresenter.BeginResultVocabularyCapture();
			Session.StartColdRecall(exerciseId, Clock.UtcNow);
			LessonDone = false;
			_doneUnit = null;
			IntroOpen = false;
			LessonOpen = true;
			Show(EverydayUi.homeScreen, false);
			Show(EverydayUi.lessonScreen, true);
			ExercisePresenter.RenderExercise();
		}

		internal void RenderAdvice(Unit unit)
		{
			int direction = string.IsNullOrEmpty(unit.theme) ? 0 : SettingsSession.Advice(unit.theme, unit.level);
			int target = direction == 0 ? -1 : Curriculum.AdjacentUnit(unit.theme, unit.level, direction);
			Show(EverydayUi.adviceCard, target >= 0);
			if (target < 0)
				return;

			_adviceTarget = target;
			L(EverydayUi.adviceNote).text = T(
				direction < 0 ? "adviceEasier" : "adviceHarder",
				T("subject_" + unit.theme),
				PracticePresenter.LevelLabel(unit.level)
			);
			B(EverydayUi.adviceMove).text = T("adviceMove",
				PracticePresenter.LevelLabel(Curriculum.units[target].level));
		}

		private void AcceptAdvice()
		{
			var unit = Curriculum.units[SelectedUnitIndex];
			SettingsSession.ClearDifficulty(unit.theme, unit.level);
			SettingsPresenter.SaveSettings(false);
			Track = null;
			Subject = unit.theme;
			SelectedUnitIndex = _adviceTarget;
			PracticePresenter.RenderTopic();
		}

		private void DismissAdvice()
		{
			var unit = Curriculum.units[SelectedUnitIndex];
			SettingsSession.ClearDifficulty(unit.theme, unit.level);
			SettingsPresenter.SaveSettings(false);
			PracticePresenter.RenderTopic();
		}

		internal void RenderTodayPreview()
		{
			if (RenderPausedPlanPreview())
			{
				Show("courseSkipTopic", false);
				Show(EverydayUi.continueButton, true);
				return;
			}

			var topic = CourseTopic;
			var available = CourseRoute.Available(Curriculum);
			foreach (string level in Curriculum.Levels.Skip(1))
				B("courseStart" + level).SetEnabled(available.Any(unit => unit.level == level));
			Show("courseSkipTopic", topic != null && topic != available.LastOrDefault());
			Show(EverydayUi.continueButton, topic != null);
			L(EverydayUi.eyebrow).text = topic == null ? string.Empty : PracticePresenter.LevelLabel(topic.level);
			L(EverydayUi.headline).text = topic?.title ?? T("courseRouteFinished");
			L(EverydayUi.subtitle).text = topic?.goal ?? string.Empty;
			L(EverydayUi.todayGoal).text = T("courseRouteTitle");
			L(EverydayUi.todayComposition).text = topic == null ? string.Empty :
				T("courseRoutePosition", Array.IndexOf(available, topic) + 1, available.Length);
			B(EverydayUi.continueButton).text = T("continueButton");
			B("courseSkipTopic").text = T("skipTopicButton");
			B("courseSkipTopic").SetEnabled(!Session.CheckpointUnavailable && !ShouldWelcome());
		}

		private bool RenderPausedPlanPreview()
		{
			if (Session.CheckpointUnavailable)
				return false;

			var checkpoint = Session.LastCheckpoint;
			var plan = checkpoint?.plan;
			if (plan?.steps == null || checkpoint.cursor < 0 || checkpoint.cursor >= plan.steps.Length)
				return false;

			var step = plan.steps[checkpoint.cursor];
			if (step == null)
				return false;

			var plannedUnit = Curriculum.UnitById(step.unitId);
			if (plannedUnit == null)
				return false;

			L(EverydayUi.eyebrow).text = T("todayEyebrow", PracticePresenter.LevelLabel(plannedUnit.level));
			L(EverydayUi.headline).text = plannedUnit.title;
			L(EverydayUi.subtitle).text = plannedUnit.goal;
			L(EverydayUi.todayGoal).text = T("todayPausedPlanTitle");
			L(EverydayUi.todayComposition).text = T("todayPausedStep", checkpoint.cursor + 1, plan.steps.Length);
			B(EverydayUi.continueButton).text = T("continueButton");
			return true;
		}

		private SessionPlan BuildTodayPlan(SessionRequest request, bool includeMission = true)
		{
			var plan = SkillCatalog == null || _skillLessons.Length == 0
				? SessionPlanner.Build(request, Curriculum, Session.Profile, Clock.UtcNow)
				: SkillTodayPlanBuilder.Build(
				request,
				Curriculum,
				Session.Profile,
				Session.SkillProfile,
				SkillCatalog,
				_skillLessons,
				Clock.UtcNow
			);
			return includeMission ? (MissionPresenter.MissionSessionFactory?.AttachIfFits(plan) ?? plan) : plan;
		}

		internal string SessionCanDo()
		{
			var statements = Tracker.CanDo;
			if (statements.Count == 0)
				return null;

			return statements.Count == 1 ? statements[0] : string.Join("\n", statements.Select(x => "– " + x));
		}

		private async void ContinueLesson()
		{
			if (Busy || !LessonDone || Session.State != LessonSessionState.Completed)
				return;

			if (Session.PlanCompleted)
			{
				await RunBusyAsync(
					async () =>
					{
						if (Session.LastCheckpoint != null)
							await Session.ClearCheckpointAsync();
					},
					() =>
					{
						B(EverydayUi.doneContinue).SetEnabled(!Busy);
						B(EverydayUi.doneHome).SetEnabled(!Busy);
					},
					error =>
					{
						Debug.LogWarning("English checkpoint clear failed: " + error);
						L(EverydayUi.doneNote).text = T("saveError");
					},
					() =>
					{
						B(EverydayUi.doneContinue).SetEnabled(false);
						B(EverydayUi.doneHome).SetEnabled(false);
						L(EverydayUi.doneNote).text = T("saving");
					},
					() =>
					{
						if (!Session.TryExit())
							return;

						RenderTodayPreview();
						Root.schedule.Execute(ContinueCourse);
					}
				);

				return;
			}

			var previousUnit = _doneUnit;
			Session.Next(Clock.UtcNow);
			LessonDone = false;
			if (Session.PlanCompleted)
			{
				ShowPlanDone(previousUnit);
				return;
			}

			if (Session.State == LessonSessionState.Empty)
			{
				ShowEmptySession();
				return;
			}
			if (Session.Current == null)
			{
				bool continueCourse = IsCourseLesson;
				Session.TryExit();
				ShowHome();
				if (continueCourse)
					ContinueCourse();
				return;
			}

			ShowCurrent(previousUnit);
		}

		private void OnKey(KeyDownEvent evt)
		{
			if (evt.keyCode == KeyCode.Escape)
			{
				if (!NavigationPresenter.GoBack() && !NavigationPresenter.LeaveFromHome())
					return;

				evt.StopImmediatePropagation();
				evt.PreventDefault();
				return;
			}
			if (AdventurePresenter.HandleKey(evt))
			{
				evt.StopImmediatePropagation();
				evt.PreventDefault();
				return;
			}
			if (LessonExitOpen || SettingsOpen || !LessonOpen)
				return;

			if (MissionPresenter.MissionSession == null && SubmitChoiceFromKey(evt))
				return;
			if (evt.keyCode != KeyCode.Return && evt.keyCode != KeyCode.KeypadEnter)
				return;
			if (MissionPresenter.MissionSession != null)
			{
				if (evt.target is not Button && MissionPresenter.MissionSession.State == MissionSessionState.Running)
				{
					evt.StopImmediatePropagation();
					evt.PreventDefault();
					MissionPresenter.SubmitMissionResponse();
				}

				return;
			}

			if (evt.target is Button)
			{
				return;
			}
			evt.StopImmediatePropagation();
			evt.PreventDefault();
			if (LessonDone)
			{
				ContinueLesson();
				return;
			}
			if (IntroOpen)
			{
				BeginPractice();
				return;
			}
			if (Session.Answered)
				Advance();
			else if (!Session.UsesChoices && !Session.UsesPairs)
				ExercisePresenter.Check();
		}

		private bool SubmitChoiceFromKey(KeyDownEvent evt)
		{
			if (IntroOpen || LessonDone || Busy || Session == null || Session.Answered || !Session.UsesChoices)
				return false;

			int optionIndex = evt.keyCode switch
			{
				KeyCode.Alpha1 or KeyCode.Keypad1 => 0,
				KeyCode.Alpha2 or KeyCode.Keypad2 => 1,
				KeyCode.Alpha3 or KeyCode.Keypad3 => 2,
				KeyCode.Alpha4 or KeyCode.Keypad4 => 3,
				_ => -1
			};
			if (optionIndex < 0 || Options == null || optionIndex >= Options.Length)
				return false;

			evt.StopImmediatePropagation();
			evt.PreventDefault();
			ExercisePresenter.Submit(Options[optionIndex]);
			return true;
		}

		private void Update()
		{
			if (Root != null && _safeArea != Screen.safeArea)
				ApplySafeArea();

			if (Root != null)
				TrackKeyboard();

			if (VocabularyPresenter.VocabularyOpen || PersonalVocabularyPresenter.PersonalVocabularyOpen)
				VocabularyPresenter.RefreshWordSpeechAvailability();
			if (WeeklyReviewSession == null)
				return;

			try
			{
				WeeklyReviewSession.TrackActivity(ProgressPresenter.CurrentPracticeStrand());
				if (WeeklyReviewSession.HasPendingSave && !ProgressPresenter.WeeklyReviewSaveFailed &&
					!WeeklyReviewSession.WritesBlocked)
					ProgressPresenter.PersistWeeklyReview();
			}
			catch (Exception error)
			{
				Debug.LogWarning("Weekly review tracking failed: " + error);
				ProgressPresenter.WeeklyReviewSaveFailed = true;
			}
		}

		private void OnPracticePointerDown(PointerDownEvent _) => RecordPracticeInteraction();

		private void OnPracticeKeyDown(KeyDownEvent _) => RecordPracticeInteraction();

		private void OnPracticeWheel(WheelEvent _) => RecordPracticeInteraction();

		private void OnPracticeTextChanged(ChangeEvent<string> evt)
		{
			if (evt.target is TextField textField && textField.panel?.focusController.focusedElement == textField)
				RecordPracticeInteraction();
		}

		private void RecordPracticeInteraction()
		{
			if (WeeklyReviewSession == null || !_applicationFocused || _applicationPaused)
				return;

			try
			{
				WeeklyReviewSession.RecordUserInteraction(ProgressPresenter.CurrentPracticeStrand());
			}
			catch (Exception error)
			{
				Debug.LogWarning("Weekly review interaction tracking failed: " + error);
				ProgressPresenter.WeeklyReviewSaveFailed = true;
			}
		}

		private void OnApplicationPause(bool paused)
		{
			_applicationPaused = paused;
			UpdateTrackerClock();
			if (paused)
				SaveToldStories();
			RehearsalPresenter?.HandleApplicationPause(paused);
		}

		private void OnApplicationFocus(bool hasFocus)
		{
			_applicationFocused = hasFocus;
			UpdateTrackerClock();
			if (!hasFocus)
				SaveToldStories();
			RehearsalPresenter?.HandleApplicationFocus(hasFocus);
		}

		private void OnApplicationQuit() => SaveToldStories();

		private void SaveToldStories()
		{
			if (SettingsSession?.HasUnsavedStories == true)
				SettingsPresenter.SaveSettings(false);
		}

		private void UpdateTrackerClock()
		{
			if (_applicationPaused || !_applicationFocused)
				Tracker?.Pause();
			else
				Tracker?.Resume();
		}

		private void OnDestroy()
		{
			VocabularyPresenter.StopWordSpeech();
			RehearsalPresenter.ReleaseRecording();
			if (_ads != null)
				_ads.PrivacyOptionsChanged -= RenderAdPrivacy;
			Root?.UnregisterCallback<PointerDownEvent>(OnPracticePointerDown, TrickleDown.TrickleDown);
			Root?.UnregisterCallback<KeyDownEvent>(OnPracticeKeyDown, TrickleDown.TrickleDown);
			Root?.UnregisterCallback<WheelEvent>(OnPracticeWheel, TrickleDown.TrickleDown);
			Root?.UnregisterCallback<ChangeEvent<string>>(OnPracticeTextChanged, TrickleDown.TrickleDown);
			Root?.UnregisterCallback<KeyDownEvent>(OnKey, TrickleDown.TrickleDown);
			Root?.UnregisterCallback<GeometryChangedEvent>(OnGeometry);
		}
	}
}