# Validation record

8 December 2026 · LE-019 finite session planner: Added a Core-only `SessionPlanner` over the current curriculum/profile snapshot. It validates 5/10/15-minute budgets, emits at most 5/10/15 unique steps, uses a stable seeded shuffle, alternates due reviews and unseen exercises in a mixed Today plan, skips progress for missing catalog items, and returns an empty plan for an empty catalog. The stable plan ID and ordered stable exercise IDs repeat for the same request, snapshot and UTC time. Focused `SessionPlanTests`: **8/8 passed**; full EditMode: **91/92 passed**, with the only failure `AnonymousSaveFixturesLoadFromSeparateCopies` stopping at `File.Copy` because its staged-deleted LE-003 fixture is absent. Full PlayMode: **22/22 passed** using async test mode. Unity `script recompile` completed with `failed: false`, `errors: []`; `python .\Tools\Validate-Content.py` passed. `git diff --check` and `git diff --cached --check` passed; the unstaged check emitted only LF-to-CRLF conversion warnings on modified files. Unity Console is idle with `compilationFailed: false`, one existing error, zero warnings, and no new entries after cursor 1566. No Player build, manual app walkthrough or device check was run. LE-003 fixtures and pre-existing staged changes were left untouched; planner/UI integration remains for LE-025.

8 December 2026 · LE-018 clock and active session time: Added the Application `IClock` port with separate UTC and monotonic-second sources; Infrastructure `SystemClock` reads UTC from `DateTime.UtcNow` and elapsed time from `Stopwatch`. Review calls continue to receive UTC, while `SessionBudget` accumulates only monotonic seconds and `EverydayView.OnApplicationPause` pauses/resumes it. The pre-fix `SessionBudgetDoesNotReachWhenUtcJumpsForward` regression failed as expected (`Expected: False; But was: True`); final `SessionBudget` tests passed **5/5**, including UTC changes, pause/resume, and elapsed-time reset, and `DueReviewUsesUtcCalendarBoundaryAtMidnight` passed **1/1**. Full EditMode passed **85/86**; the sole failure, `AnonymousSaveFixturesLoadFromSeparateCopies`, stops at `File.Copy` because the staged-deleted `docs/LE-003/fixtures/empty/adult-english-v1.json` is absent, before repository loading. Full PlayMode passed **22/22** in Unity Editor `7000.0.0a23`. `unity recompile` completed with no compilation errors; its warnings are from Unity package-cache APIs and serialization analyzers. `python .\Tools\Validate-Content.py` passed. Console ground truth reports compilation idle/not failed, 1 error and 30 warnings; the new Rider `IOException`s report another process holding `RD_LearnEnglish.sln`, and the settings-load warning is the known missing LE-003 slot. No Player build, manual Player walkthrough or device check was run. LE-003 files and existing staged changes were left untouched.

8 December 2026 · LE-017 serializable session DTOs: Added Core-only `SessionRequest`, `SessionPlan` and ordered `SessionStep` DTOs. `SessionRequestAndPlanRoundTripThroughJson` and `LegacyCurriculumWithoutSessionMetadataRemainsValid` passed **2/2** in focused EditMode; the plan round-trip preserves all fields and step order, and legacy curriculum JSON remains valid without session metadata. Full EditMode passed **82/83**; the sole failure, `AnonymousSaveFixturesLoadFromSeparateCopies`, stops at `File.Copy` because the staged-deleted `docs/LE-003/fixtures/empty/adult-english-v1.json` is absent, before repository loading. Full PlayMode passed **22/22**. `script recompile` returned `up_to_date`; Console ground truth reports `compilationFailed: false`. `python .\Tools\Validate-Content.py`, `git diff --check`, and `git diff --cached --check` passed. Four new Console entries after cursor 1274 are Rider `IOException`s because another process holds `RD_LearnEnglish.sln`; no DTO compilation error was reported. No Player build, manual walkthrough or device check was run because this DTO-only change does not alter runtime/UI behavior. LE-003 remains blocked; its files were not restored or altered.

8 December 2026 · LE-016 stabilization checkpoint: The T00–T06 regression suites and ordinary Windows x64 build were run. Full EditMode reported **80 passed / 1 failed / 0 skipped**; the sole failure, `AnonymousSaveFixturesLoadFromSeparateCopies`, stops at `File.Copy` because `docs/LE-003/fixtures/empty/adult-english-v1.json` is absent from the worktree (staged for deletion), before repository loading. LE-003 remains blocked; its files were not restored or altered. Full PlayMode passed **22/22**. `python .\Tools\Validate-Content.py` passed, including content, authored answers, Russian explanations, localization, UXML and build scenes. In Unity Editor `7000.0.0a23`, the non-development `StandaloneWindows64` build succeeded at `Builds/LE-016-stabilization/RDLearnEnglish.exe` (**141,258,099 bytes**, 30.9 s). BuildReport recorded three Rider `IOException`s because another process locked `RD_LearnEnglish.sln`, and one legacy `.sln` warning; Console ground truth reports compilation idle/not failed, 3 errors and 1 warning. No manual Player walkthrough or device/audio hardware verification was run; the Player uses the user's normal persistent-data path. LE-003's missing real settings source and fixtures remain the T00 blocker.

8 December 2026 · LE-015 vocabulary isolation: `LessonSession.StartVocabulary` now leaves the selected course `Unit` and `Profile.lastUnit` intact, vocabulary answers cannot finish a course lesson or confirm its can-do goal, and `Next` rejects a vocabulary session rather than advancing to another course exercise. `EverydayView.Advance` returns to the vocabulary list after the single selected item is saved; opening a vocabulary card no longer changes the selected course topic. The new `VocabularySessionKeepsTheMainUnitAndResumeCursor`, `VocabularyAnswerDoesNotCompleteItsCourseLesson`, and `VocabularyAdvanceReturnsToTheFilteredListAndPreservesCourseTopic` reproductions failed before the fix and pass after it; the related vocabulary EditMode group passed **9/9**, and the focused PlayMode test passed **1/1**. Full PlayMode passed **22/22**. Full EditMode passed **80/81**; the only failure, `AnonymousSaveFixturesLoadFromSeparateCopies`, stops at `File.Copy` because `docs/LE-003/fixtures/empty/adult-english-v1.json` is absent (staged for deletion), before repository loading; LE-003 remains blocked. In Unity Editor `7000.0.0a23`, recompile completed with `compilationFailed: false`; `python .\Tools\Validate-Content.py`, `git diff --check`, and `git diff --cached --check` passed. Three new Rider project-generation `IOException`s since console cursor 1221 report another process locking `RD_LearnEnglish.sln`; Unity ground truth reports one console error, zero warnings and no compilation failure. No standalone Player build, manual Player walkthrough, or device check was run.

8 December 2026 · LE-014 safe answer normalization: `AnswerMatcher` now applies Unicode Form C and invariant case, collapses Unicode whitespace, and maps straight/typographic apostrophe forms to ASCII apostrophe while preserving words, internal punctuation, negation, numbers and inflections. The existing matcher still ignores terminal `.`, `!` and `?`; punctuation-targeted exercises need a separate evaluator. The focused `MatchingNormalizesOnlyPermittedDifferences` reproducer failed before the fix (**11/12**, curly-apostrophe case) and passed after it (**12/12**); the cases distinguish `can`/`can't`, `15`/`50`, `is`/`was`, canonical Unicode composition and non-breaking whitespace. Full PlayMode passed **21/21**. Full EditMode passed **78/79**; the sole failure, `AnonymousSaveFixturesLoadFromSeparateCopies`, stops at `File.Copy` because `docs/LE-003/fixtures/empty/adult-english-v1.json` is absent (the fixture files are staged for deletion in the current index), before repository loading; this is unrelated to answer matching and LE-003 remains blocked. Unity recompile completed with `compilationFailed: false`; `python .\Tools\Validate-Content.py` passed. Console ground truth reports one error and zero warnings; seven new Rider project-generation `IOException`s since cursor 1023 all report another process locking `RD_LearnEnglish.sln`, with no LE-014-specific compilation error. No Player build, manual walkthrough or device test was run.

8 December 2026 · LE-013 listening fallback: `EverydayView` keeps transcript access optional and labels a transcript opened before submission as the separate reading channel; this assisted exposure does not count as independent recall or listening evidence. With the channel label hidden, `BusDriverTranscriptCountsAsHintOnlyBeforeSubmission` failed on the visibility assertion; after restoring the label it passed within the full PlayMode suite. Saved `successes` and `recalls` remained zero for the assisted answer, and can-do stayed unconfirmed. The no-TTS/offline scenario passed with the audio control unavailable, allowed a typed response to save, and reached the lesson completion card without opening the transcript. Full EditMode passed **72/72** and full PlayMode **21/21**. Unity recompile completed with `compilationFailed: false`; `python .\Tools\Validate-Content.py`, `git diff --check`, and `git diff --cached --check` passed; no matching UXML/USS import warnings were found in project logs. Console entries since cursor 872 and the final query since cursor 967 include Rider `IOException`s caused by another process locking `RD_LearnEnglish.sln`; final ground truth reports one console error and one warning, with no compilation failure. No non-development Player build/launch, audible hardware check, visual layout review, or device test was run; v1 progress does not persist a separate listening-evidence channel.

8 December 2026 · LE-012 audio availability: `AudioPlaybackResult` distinguishes playback start, unavailable resources, network errors, and playback failures. `BundledListeningPlayback` maps missing cues/no playable clips to unavailable; `WebWordSpeech` distinguishes connection/protocol errors, bounds requests to seven seconds, and reports playback failures separately. In non-debug builds the Bootstrap already omits optional web TTS; `EverydayView` now reports that state, keeps transcript reveal optional, and allows an independent answer/save without speech. A PlayMode reproducer first exposed `BeginPractice` clearing the prepared offline status; after moving status assignment to the visible practice transition, the release-like no-TTS flow passed and saved independent recall. The loopback offline TTS test returned `NetworkError` in **0.26 s**, and bundled playback covered `Started` and missing-cue `Unavailable`. Full EditMode passed **72/72**; full PlayMode passed **21/21**; Unity recompile completed with `compilationFailed: false`; `python .\Tools\Validate-Content.py`, `git diff --check`, and `git diff --cached --check` passed. Console entries since cursor 672 repeatedly report Rider `IOException` while another process locks `RD_LearnEnglish.sln`; Unity ground truth still reports one console error, zero warnings, and no compilation failure. No non-development Player build/launch, audible hardware check, or device test was run; release behavior is covered by a PlayMode configuration with no TTS service and a local connection refusal.

8 December 2026 · LE-011 answer-save regression: the focused `SaveFailureRetriesSnapshotWithoutReplayingAnswer` test now records repository input copies and confirms that the retry payload is JSON-identical to the failed write. It verifies duplicate submission is rejected before and after the write failure, the pending answer remains while `Profile.attempts` stays at zero, `Next` is blocked, and the successful retry commits exactly one attempt in two repository writes. Focused EditMode passed **1/1**; full EditMode passed **72/72**; PlayMode passed **19/19**; Unity recompile completed with `compilationFailed: false`; `python .\Tools\Validate-Content.py` and `git diff --check` passed. Five new Console `IOException` entries after cursor 625 came from Rider project generation because another process locked `RD_LearnEnglish.sln`; Unity compilation remained successful and idle. No Player build, manual app walkthrough or device check was run.

8 December 2026 · LE-010 assisted attempts and separate repair scheduling: assisted answers leave stage, successes, recalls, delayed recalls and the ordinary due date unchanged; their one-day `repairTicks` is now an independent review trigger. `NeedsReview` and `NextDueTicks` honor an earlier repair even when the ordinary review is later. Failures still reset stage while preserving historical success/recall counts and require two other actions before review when available. The new EditMode tests cover one-day repair timing, unchanged evidence and due date, failure spacing/history, and the 1/3/7/14/30-day intervals with the stage cap. Before the fix, `AssistedRepairIsDueTomorrowWithoutChangingIndependentSchedule` failed because the repair was not reviewable before the ordinary due date; after the fix the full EditMode suite passed **72/72**. Unity recompile completed with no errors; `python .\Tools\Validate-Content.py` passed. `git diff --check` passed. Console ground truth remained at one existing error and 30 warnings, with no new entries after cursor 625. No PlayMode suite, Player build, manual walkthrough or device check was run; this change is confined to the Core learning policy.

8 December 2026 · LE-009 scaffolding after mistakes: `LessonSession.NeedsScaffolding` already based choice/assembly/pairs on saved success and failure evidence rather than first presentation. A failed or not-yet-successful card keeps its scaffold; an unassisted correct guided answer moves its next presentation to recall, while assisted answers do not count. `02_GDD.md` now states this rule explicitly. Existing vocabulary and failed assembly/pairs regressions passed **1/1** each before extending coverage; `FailedAssemblyAndPairsStayGuidedUntilAnUnassistedSuccess` passed **1/1** after recompile. Full EditMode passed **70/70**, `python .\Tools\Validate-Content.py` passed, and `git diff --check` was clean. Recompile completed without compiler errors; Unity logged two Rider project-generation `IOException`s because `RD_LearnEnglish.sln` was locked by another process. No test failures followed; console ground truth reports one error and 30 warnings. No PlayMode suite or Player build was run because Runtime/UI behavior was unchanged.

8 December 2026 · LE-008 implementation and can-do evidence: `LessonSession.CompletesLesson` now means the last new card in a lesson was answered, independent of correctness or assistance; `CanDoConfirmed` separately requires a correct, unassisted typed recall. EditMode coverage checks incorrect, assisted, and guided final answers can complete the lesson without confirming can-do, while an independent typed answer confirms it. `EverydayView` shows a pending-goal status only when that lesson has an authored can-do and the current answer did not confirm it; session summaries still list only confirmed statements. In Unity, the complete EditMode and PlayMode run passed **89/89**; the new incorrect-final-answer UI regression and the bus-transcript case each passed **1/1**. `python .\Tools\Validate-Content.py` and `git diff --check` passed. No new console errors appeared after cursor 477; compilation is idle with zero warnings and one existing console error. No Player build, manual walkthrough, or device check was run.

8 December 2026 · LE-007 resume and course auto-advance: `LessonSession` now distinguishes main practice from vocabulary sessions. Only main practice updates the saved `lastUnit` or auto-advances after a unit is independently recalled; reviews continue to preserve the selected course route. EditMode regressions cover vocabulary isolation and main-practice resume/advancement, while `GlobalReviewPreservesResumeUnitAndSelectedCoursePosition` covers cross-unit review. PlayMode regressions verify `NextUnitStaysWithinTheSelectedTheme` and `BootExplanationAnswerHintPersistenceAndRestart` restores the saved unit. An initial recompile caught test-only `CS0117` because this NUnit version lacks `Assert.Multiple`; the assertion was replaced, and the next recompile succeeded. Full EditMode passed **70/70**, PlayMode passed **18/18**, and `python .\Tools\Validate-Content.py` passed. No new console errors appeared after cursor 367; final ground truth has compilation idle, zero warnings and one existing error. No Player build or separate manual walkthrough/device check was run. PlayMode tests use isolated save directories.

8 December 2026 · LE-006 cross-unit review routing: The existing `LessonSession` keeps the selected course unit separate from `CurrentExerciseUnit`, the owner of the current exercise, and records review answers without changing the saved `lastUnit`. `GlobalReviewPreservesResumeUnitAndSelectedCoursePosition` verified a review owned by unit B while unit A was selected: the review uses B, the saved resume unit is preserved, and advancing leaves the selected route at A. In Unity Editor `7000.0.0a23`, the focused EditMode test passed **1/1** and the full EditMode suite passed **68/68** (5.7 s). The final console query returned no new errors since cursor 230; compilation succeeded and is idle, while the Editor ground truth still reports one existing error and one warning. No PlayMode suite or Player build was run for this application-layer regression.

8 December 2026 · LE-005 test infrastructure: The EditMode and PlayMode test assemblies already existed and were left unchanged. `Assets/_Project/Tests/EditMode/TestSupport.cs` now contains a fixed `TestClock`, a one-unit `TestCurriculum` factory, and the extracted in-memory profile repository; `TestInfrastructureTests` covers successful persistence and failed writes retaining a pending answer. In Unity Editor `7000.0.0a23` (Pipeline `1.0.1`, Test Framework `1.9.0`), the focused tests passed **2/2**, full EditMode passed **68/68** (8.17 s), and PlayMode passed **17/17** (17.57 s). `python .\Tools\Validate-Content.py` passed. Compilation was not failing or in progress; three new console `IOException` entries came from Rider being unable to replace `RD_LearnEnglish.sln` while another process held it, matching the previously observed project-generation issue. No Player build was run.

8 December 2026 · LE-003 data-protection check. `EnglishBootstrap` resolves the active save directory to `Application.persistentDataPath/EnglishEveryday`; on this Windows installation that is `%USERPROFILE%\AppData\LocalLow\DefaultCompany\English Everyday\EnglishEveryday`. `ProfileRepository.Slot` is `adult-english-v1` (`ProfileDocument`, version 1); `SettingsRepository.Slot` is `settings-v1` (`AppSettings`, version 1). Linked `RD.Save` uses `JsonUtility`, slot-name `.json` files, a `.bak` fallback and temporary-file replacement. The live slot held `adult-english-v1.json` and `adult-english-v1.json.bak`; neither settings file existed. Copied both existing profile files to `%USERPROFILE%\AppData\LocalLow\DefaultCompany\English Everyday\Backups\LE-003-20261208`; SHA-256 matched for each copy and the originals remained present. Unity EditMode `AnonymousSaveFixturesLoadFromSeparateCopies` passed, loading both synthetic pairs through the production repositories from separate test directories. A read-only Unity Editor probe also loaded the captured primary copy through `RD.Save` as `ProfileDocument` v1; it wrote no profile data. LE-003 remains blocked until a real settings source can be copied and verified. No personal save contents were added to the repository.

8 December 2026 · LE-004 static content inventory: `python .\Tools\Validate-Content.py` passed (103 units, 2,828 exercises; 1,164 unique vocabulary `senseId`s; 224 unique non-empty Russian UI strings). All 56 bundled recording references matched `.ogg` files and `AudioCue` assets; hash checks found no identical recording or artwork files. The inventory found 990 empty Russian glosses in the 8,693-entry reference, four repeated context/answer groups for editorial review, and all 103 units still at `draft`. `docs/LE-004_CONTENT_INVENTORY.md` records counts, gaps, and a shortlist; `docs/ASSETS.md` records known provenance and unresolved Kokoro/web-TTS licensing. `python .\Tools\Audit-Course.py` failed before reporting because it still reads deleted `docs/GDD.md`; the current `docs/02_GDD.md` has no matching §13.3 budget. No manual content, native-speaker, audio-quality, license, or learner-trial review was performed.

8 December 2026 · Reproducible baseline for LE-002 on Unity Editor `7000.0.0a23` (Unity Pipeline `1.0.1`, Test Framework `1.9.0`), with `StandaloneWindows64` active and Boot/App enabled. `unity command --project-path C:\_DiskE\Projects\Unity\RD_LearnEnglish test run --mode editor --async-tests true` followed by `unity command --project-path C:\_DiskE\Projects\Unity\RD_LearnEnglish test status --detail failures` reported EditMode **65 passed, 0 failed, 0 skipped** (6.95 s). The same commands with `--mode playmode` reported **17 passed, 0 failed, 0 skipped** (22.46 s). PlayMode coverage includes lesson answer/hint/save/restart, vocabulary search/practice/home/restart, transcript fallback and bundled clip selection/play/replay/stop. `BootFlowTests` and EditMode persistence tests use unique folders under `TestResults/play-saves` and `TestResults/saves`, respectively.

The ordinary build command `unity command --project-path C:\_DiskE\Projects\Unity\RD_LearnEnglish build run --target StandaloneWindows64 --output-path Builds/LE-002-baseline/RDLearnEnglish.exe --confirm` succeeded in 165.143 s at 141,255,191 bytes. Its BuildReport recorded three Rider project-generation `IOException`s because another process held `RD_LearnEnglish.sln`, and one warning about the legacy `.sln` beside `.slnx`; Unity reported `compilationFailed: false`. Before test/build work, the current Console showed one error and 30 warnings; afterwards it showed three errors and one warning, all observed errors being the locked-solution Rider failure.

NOT RUN: no manual launch of the built non-development Player or integrated lesson/dictionary/listening/exit walkthrough; `EnglishBootstrap` would use the user's `Application.persistentDataPath` because this build has no isolated save override. Automated PlayMode coverage used isolated saves instead. The playback test confirms clip selection and play/replay/stop calls, not audible output. Physical Windows audio, Android/device behavior, safe area and software keyboard remain unverified.

6 December 2026 · Added the two remaining §14.5 formats for A1 (GDD §14.5 written first). Tile distractors: `Exercise.distractors` (one or two authored tiles, at most ten tiles in all), `Curriculum.Validate` rejects distractors on a card without tiles, more than two, empty or spaced ones, and any whose word occurs in an accepted answer (`AnswerMatcher.Word`/`Words`); `ContentA1Tiles.py` holds hand-written distractors for all 79 A1 assembly cards (wrong forms such as do/does, is/are, an, in/on, or near words such as these, twelve), chosen so that no combination can spell another valid sentence; `Everyday.uxml` has `token8` and `token9`, the learner places only as many tiles as the sentence has words and the rest are disabled once the sentence is full. Match pairs: `Exercise.pairs` (three or four `MatchPair`), `LessonSession.UsesPairs` and `SubmitPairs(withoutMistakes)` (shared `Record` with `Submit`), `EverydayView.Pairs.cs`, a `pairs` block of four pooled button pairs in `Everyday.uxml` and pair styles in `Everyday.uss` (selected, matched, wrong); a right pair locks, a wrong tap flashes for 0.7 s and is counted, completion saves one guided attempt (success when no wrong tap, otherwise a pending mistake), and the same card is typed recall of its first pair ("Как по-английски: «…»?") on a repeat. `ContentA1Pairs.py` adds `<unit>.pairs` to all 28 A1 units from their first four vocabulary targets with short glosses (right side is the authored `vocabularyMeaning`), after the last of the four; the stage is recognise. The rebuilt curriculum has 2,624 exercises (28 more); no unit changed its lesson count and the authored choice cards of the previous entry still match their lessons. A1 typed English is now 350 of 949 cards (36.9%) against about 40% in the GDD; the stage mix is 55% recognise, 8% build, 15% recall and 21% use. `Validate-Content.py` now requires distractors on every A1 assembly, exactly one pairs card per A1 unit built from that unit's vocabulary with the first pair accepted as the typed answer, and no pairs outside A1; it passes with `Audit-Course.py` and the standalone `Curriculum.Validate()` (97 units, 2,624 exercises). `git diff --check` is clean. Strict recompile reported no project errors or warnings; EditMode passed 59 of 59 with `A1AssembliesCarryDistractorTilesThatAreNotPartOfAnAcceptedAnswer`, `EveryA1UnitHasOneMatchingCardBuiltFromItsOwnVocabulary` and `MatchingCardIsGuidedOnFirstShowingAndRecordsAMistakeWhenAPairWasWrong`; PlayMode passed 17 of 17 with `MatchingPairsLockEachRightPairAndSaveOneGuidedAttempt` and `AWrongPairIsMarkedCountedAndSavedAsAMistake`, and the bus scenario test now checks that distractor tiles are shown and disabled once the sentence is full. A temporary PlayMode capture in an isolated save folder (deleted afterwards) produced 2560×1440 screenshots of the pairs card (first showing, one wrong tap with one locked pair and one selected, and after a mistake with the pair list as explanation) and of an assembly with tiles "these" and "does" among the words: the two columns, locked green, orange wrong flash and purple selection read clearly and the picked tiles dim. Not checked: the typed repeat of a pairs card in the UI (covered only by the policy tests), narrow layout below 900 px where long glosses wrap in half-width buttons, touch input, keyboard focus order, Android, other app themes. The distractors and pair choices were checked by script and by the author, not by a teacher or native speaker. Pairs use no pictures, a format has no one-card demonstration yet, and A0 and A2 cards are unchanged.

6 December 2026 · Gave A1 reading and dialogue questions authored choices on the first encounter (GDD §14.3 extended first). `Tools/ContentA1ReadingChoices.py` holds hand-written wrong answers for 72 cards: every non-transfer A1 card whose prompt starts "Прочитайте" and that sits before its unit's closing lesson (19 in lesson 1, 53 in lessons 4 and 5). Each carries the right answer plus one to three wrong answers (other details of the same text, near neighbours, or near forms for the cloze-in-dialogue cards; yes/no cards have two options). `add_comprehension_choices` runs after the lexical choices in `Build-Content.py`, sets the prompts "Прочитайте и выберите ответ" and "Прочитайте диалог и выберите ответ" and rewrites a trailing "Write …" or "Напишите …" instruction into neutral wording ("Answer with one word", "Ответьте цифрой") so the same context serves the choice and the typed repeat; four contexts and the "time with a colon" cases were reworded by hand. IDs, answers, hints and explanations are unchanged, and the held-out transfer cards, the closing lessons, listening, relay, translation, correction and writing cards stay typed. The stage of the 72 cards moved from use to recognise; the A1 stage mix is now 53% recognise, 9% build, 16% recall and 22% use, and typed English is 350 of 921 cards (38.0%, was 422 or 45.8%) against the GDD target of about 40%. `Validate-Content.py` now requires choices exactly on those cards and rejects an instruction tail such as "Write …" on them; it passes, as do `Audit-Course.py` and the standalone `Curriculum.Validate()` (97 units, 2,596 exercises). `git diff --check` is clean. Strict recompile reported no project errors or warnings; EditMode passed 56 of 56 with `A1ComprehensionQuestionsOfferChoicesBeforeTheClosingLessonOnly`; PlayMode passed 15 of 15 after `DialogueIsReadableBeforeAnswerAndSavesAGuidedChoice` (a choice saves one success and no independent recall) and `BusScenarioMovesFromRecognitionToIndependentRecall` (its `next` and `6` cards are now answered by choice, so four independent recalls instead of six) were updated. Not checked: screenshots of the new cards (long options such as "play football with friends" in the four choice buttons), the narrow layout, touch input, Android. The wrong answers were checked by a script for one matching option and by the author reading each card, not by a teacher or native speaker; a few yes/no cards give a 50% chance by guessing. The 72 cards do not measure reading skill: the choice is guided recognition and only the typed repeat counts as recall.

6 December 2026 · Added the personal phrasebook (GDD §14.4 written first). `LearningPolicy.InPhrasebook` admits a vocabulary target with at least one independent typed recall and no pending mistake (`recalls > 0 && !failed`), so a hinted or failed answer never enters it and a later mistake removes the entry until it is recalled again. Home has a ghost button `phrasebookButton` ("Мой разговорник") beside "Проверка уровня" and "Словарь"; it opens the vocabulary screen with the fourth scope "Мой разговорник", level, kind and theme reset and the search cleared, entries ordered by theme in course order with the theme name appended to the kind line, and an empty text (`vocabularyPhrasebookEmpty`) when nothing qualifies. The vocabulary screen also gained a theme filter `vocabularyTheme`, and its filter row now wraps. Nine strings were added; `Curriculum.json` is unchanged. Strict recompile reported no project errors or warnings; EditMode passed 55 of 55 with `PhrasebookNeedsAnIndependentRecallAndNoPendingMistake`; PlayMode passed 15 of 15 with `PhrasebookListsOnlyTermsRecalledWithoutHelpAndDropsOneAfterAMistake` (empty state, one entry after an independent recall, none after a hinted answer, removal after a mistake). `Validate-Content.py` and `Audit-Course.py` passed and `git diff --check` was clean. A temporary PlayMode capture in an isolated save folder (deleted afterwards) produced screenshots of Home and of a phrasebook with one entry ("phase out", C1, phrasal verbs, "Вспомнили самостоятельно", pager "1 / 1 · записей: 1"); the empty-state screenshot shows the title, four filters and the empty text with the pager at "записей: 0". Not checked: the narrow layout below 900 px, other app themes, touch input, keyboard focus order, a profile with long progress, Android. The phrasebook lists lexical targets only, not whole translated sentences. The audio button appears only when a word voice is configured.

6 December 2026 · Added the theme ladder to Home (GDD §14.2 extended first). Choosing a theme card shows `ladder` below the pager: 32 authored rows (`ladderRow00` … `ladderRow31` in `Everyday.uxml`, styled in `Everyday.uss`, filled by `RenderLadder` in `EverydayView.cs`) that list every unit of the theme in course order, with the level at the first unit of each level group, the unit title, a "Рекомендуем" tag on the rung of `ThemeLadder` and "по памяти: N из M". Choosing a row selects that unit and scrolls to its preview. The ladder is hidden for "Все темы" and for the word and phrasal filters. Two strings (`ladderTitle`, `ladderRung`) were added; `Curriculum.json` is unchanged. The row pool must hold the largest theme (20 units today, `work`); `Validate-Content.py` now fails when the UXML has fewer rows than the largest theme, so the pool has to grow before a theme passes 32 units. Strict recompile reported no project errors or warnings; EditMode passed 54 of 54; PlayMode passed 14 of 14 with the new `ThemeLadderListsEveryUnitOfTheChosenThemeAndSelectsOne` (visible row count, level shown once per level, one tag, selecting the last row, hiding on the words filter). A temporary PlayMode capture in an isolated save folder (deleted afterwards) produced a 2560×1440 screenshot of the Work and study ladder: A1, A2 and B1 mark their groups, the first row carries the tag and the outline. The screenshot shows the content gap honestly: the B1 rows count four or five items against 36 to 49 at A1 and A2. Not checked: the narrow layout below 900 px width, other app themes, touch input, keyboard focus order, a profile with progress, Android. The rows show unit titles, not scenes with characters.

6 December 2026 · Replaced the theme button row on Home with a grid of theme cards and a recommended rung (GDD §14.2 extended first). `ThemeLadder.Summarize` (new `Core/ThemeLadder.cs`) returns, for one theme, the unit count, the first, last and rung units and the recalled and total item counts; the rung is the first unit of the theme in course order with fewer than 80% of its items recalled independently, else the last unit. Each of the ten cards (`subjectPeople` … `subjectIdeas` in `Everyday.uxml`, styled in `Everyday.uss`, bound in `EverydayView.cs`) shows the theme, a level chip with the rung, the unit count with its level span, and "по памяти: N из M"; choosing a card opens its rung, "Все темы" clears the theme, and the level tabs and the pager still reach every unit. Two strings (`subjectRange`, `subjectEvidence`) were added; `Curriculum.json` is unchanged and no existing string changed. Strict recompile in the open Editor reported no project errors or warnings; EditMode passed 54 of 54 (the new `ThemeRungIsTheFirstUnitBelowEightyPercentRecalledAndEndsAtTheLastUnit` covers an empty profile, the 80% boundary, a finished theme and an unknown theme); PlayMode passed 13 of 13, and `ThemeChipFiltersTopicsAndMovesToTheNearestLevelWithContent` now also checks the chip and evidence text of the cards. A temporary PlayMode capture in an isolated save folder (deleted afterwards) produced 2560×1440 screenshots of Home with no progress and with the Tech card chosen: the chips read Старт, A1, A2 and B1, and the chosen card is outlined. Not checked: other app themes, the narrow layout below 900 px width, touch input, a profile with progress, an Android device. The 80% share is a design starting point that no learner trial has tuned, and the rung is a recommendation, not a measure of level. The labels "Все темы" appear twice on Home (the track filter and the theme list); that duplicate was there before and was left.

6 December 2026 · Added the seventh Start unit, `a0.where-things` («Где что лежит», theme `home`), as a draft: 21 cards in three lessons of seven (key, bag, phone, book, table; where is…?; on and in; it's here). 15 cards are choices (five listen-and-choose, three chat replies), four are tile assemblies and two need typed English (9.5%). One lexical target, `phone`, has the new sense ID `words.phone`; it collides with none. Three can-do statements were added. Comparing the rebuilt `Curriculum.json` with the previous file, the other 96 units and the placement items are identical, and `UIStrings.json` is unchanged. `Validate-Content.py` passes (97 units, 2,596 exercises) and `Audit-Course.py` passes. `Curriculum.Validate()` from `Core`, compiled standalone with dotnet 10 and run on the rebuilt JSON, accepted all 97 units. Then, in the Unity 7000.0.0a23 Editor opened on this project, `unity recompile --strict` reported no errors or warnings, and the EditMode suite passed 53 of 53 (run twice). The PlayMode suite passed 13 of 13 in 11.7 seconds, including the first-launch, placement, theme-chip, time-choice, bus-unit and bundled A2 listening playback tests. The new unit has no test of its own and its screens were not looked at. The editor log shows no `error CS` and no UXML or USS warnings; its warnings come from the symlinked shared sources, a locked `.sln` held by Rider and the unreachable Unity cloud host, and the unreadable-settings message is the expected output of the settings test. Android was not run. The new cards, transliterations and Russian text are machine-drafted without native or educator review, and the listen-and-choose cards use the online development voice. The PlayMode run of 5 December, which was never recorded, is superseded by this one. Stale mentions of RD.DependencyInjection were removed from `GDD.md` and `ROADMAP.md`.

5 December 2026 · Fixed the compile failure. The `Assets\**\*.csproj` glob error came from a broken junction: UnityTemplates deleted `Modules/Framework/DependencyInjection`. Removed the junction and the module from `Link-UnityTemplates.ps1`, replaced the container in `EnglishBootstrap` with direct construction, and removed the unused `com.unity.visualscripting` package, which does not compile on 7000.0.0a23. `unity recompile` reports no project errors or warnings. EditMode: 53 of 53 passed in the open Editor. `PlayFromBoot` now clears the start scene during Test Runner runs. A PlayMode run was started; its result was not recorded in this session.

5 December 2026 · Read the Unity Editor logs (`Logs/Editor.log` from this morning and `Logs/Editor-prev.log` from 4
December) to see whether the new C# compiled. It did not. In both sessions the build service fails with "The project
file could not be loaded ... 'Assets\**\*.csproj'" (an unexpanded glob in the new project system), at startup today
at 09:59 and 10:00 and in the previous session at 18:41, within a second of Unity rewriting
`LearnEnglish.Bootstrap.gen.csproj`. The previous session's last "Scripting: successfully reloaded assembly" came before
the imports of `Curriculum.cs`, `LessonSession.cs`, `AppSettings.cs`, `SettingsSession.cs`, `LearningPolicy.cs`,
`EverydayView.cs` and the three test files, and no reload followed them. So none of the C# written since then has been
compiled by Unity, and the absence of `error CS` lines in the logs says nothing about it. The cause of the glob failure
is not known. Deleting the one empty `.git/stale-index-lock` file I had left was the only deletion made.

4 December 2026 · Added the optional placement check (GDD §14.1 rewritten first). `Tools/ContentPlacement.py` holds 24
machine-drafted multiple-choice items, six each at A1, A2, B1 and B2 (two vocabulary, two grammar, two reading), and
`Build-Content.py` writes them to `Curriculum.json` as `placement`. `PlacementCheck` (new `Core/Placement.cs`) asks them
in order, counts "Не знаю" as a miss, ends a level after two misses in a row or after six items, passes a level with four
right, and stops at the first level not passed; its result is the last level passed, or Start when A1 is not. A new
`placementScreen` shows one question at a time and then the result with the reason, "Начать с уровня", "Выбрать
самому" and "Пройти ещё раз". It opens from a third button on the first-launch card or from `placementButton` beside
the course list, and Escape leaves it. It writes nothing to the progress record and the result is not stored.
`Curriculum.Validate()` rejects a bad item or a level without six items, and `Validate-Content.py` also checks the
skill mix, option rules and that no item's sentence or passage appears in any exercise context or answer; two A1
grammar items failed that check and were replaced. `Validate-Content.py` (with the known `.gen.csproj` exception) and
`Audit-Course.py` pass, a script confirmed every `Ui` enum name exists in the UXML and every literal string key exists,
and a bracket and quote check of the changed C# files found nothing. New tests: five EditMode tests (item counts and
held-out IDs, a full climb, stopping after two misses, pass mark and Start, rejection of bad items) and two PlayMode
tests (a perfect run that starts at B2, and a run with no answers that recommends Start and leaves the welcome card).
None was run, nothing was compiled in Unity and the screen has not been seen. The items are unreviewed and uncalibrated,
the check has no listening or production items, and it is not evidence of any learner's level.

4 December 2026 · Added the session-length choice and closing card (GDD §14.6 rewritten first). `SessionBudget` (in
`LessonSession.cs`) holds the chosen minutes (5, 10, 15 or none), starts its clock on the first lesson started after the
choice, collects each can-do statement once and reports when the time has passed; `LearningPolicy.NextDueTicks` gives
the earliest future review date, ignoring failed and overdue items. Home has `timeCard` with `time5`, `time10`,
`time15` and `timeFree` (selected by default). When the time has passed, the next lesson-complete card becomes a closing
card with the session's can-do statements, "Прогресс сохранён." and either the number of cards due now or the days to
the next review; "Продолжить занятие" restarts the clock and "На главную" leaves it. The choice is not saved, nothing
interrupts a card and no timer is drawn. Eleven strings were added to `UIStrings.json`. `Validate-Content.py` (with the
known `.gen.csproj` exception) passes, a script confirmed every `Ui` enum name exists in the UXML and every literal
string key exists, and a bracket and string-quote check of the changed C# files found nothing. New tests: four EditMode
tests (`SessionBudget` timing, can-do collection, invalid lengths, `NextDueTicks`) and a PlayMode test for the chips.
None was run, nothing was compiled in Unity, the layout has not been seen, and the closing text is machine-drafted
without native review.

4 December 2026 · Added the lesson-complete card's can-do statement and difficulty answer. `Tools/ContentStartCanDo.py`
gives each of the 18 Start lessons a one-line statement (`canDo` on the unit, one per lesson); `Validate-Content.py`
and `Curriculum.Validate()` require the count to match the lessons. The card shows the statement with a note that the
phrases were chosen or built, plus three optional buttons (`rateEasy`, `rateRight`, `rateHard`). Answers are stored in
`AppSettings.difficulty` (at most 60, validated, absent in old files), and `DifficultyAdvice.For` returns a move down
or up after two equal answers for the same theme and level; Home then shows `adviceCard` with "Перейти на …" and
"Остаться", using `Curriculum.AdjacentUnit`. Eleven strings were added to `UIStrings.json`. `Validate-Content.py` and
`Audit-Course.py` pass with the known `.gen.csproj` exception, and a script confirmed that every `Ui` enum name
exists in the UXML. New EditMode tests cover the advice rule, answer validation and the cap, the settings round trip
and the can-do and adjacent-unit rules. None was run, nothing was compiled in Unity and the card layout has not been
seen. The can-do wording is machine-drafted and has had no educator or native review.

4 December 2026 · Added the first-launch card on Home (`welcomeCard` in `Everyday.uxml`, six new strings generated by
`Build-Content.py`): "Начать с нуля" starts the first Start lesson and "Выбрать уровень самому" scrolls to the topic
list. The card shows only when `AppSettings.welcomed` is false and the profile has no answers and no last unit, so
existing learners with progress never see it; starting any topic also marks it. `AppSettings` gained the `welcomed`
flag (an old settings file without it reads as false and still validates), `SettingsSession` gained `Welcomed` and
`MarkWelcomed`, and the settings save can run without announcing a theme change. `Validate-Content.py` and
`Audit-Course.py` pass with the known `.gen.csproj` exception, and a script confirmed every `Ui` enum name and the six
strings exist. New tests: EditMode `WelcomeIsMarkedOnceAndFilesWithoutItStartUnwelcomed` and PlayMode
`FirstLaunchWelcomeStartsFromZeroAndIsNotShownAgain`, which assumes the settings file is `settings-v1.json`. Neither
was run, nothing was compiled in Unity, and the card has not been seen on screen. The "find my level" choice is not
offered because the placement check does not exist.

4 December 2026 · Added theme browsing to Home: a row of ten theme buttons plus "Все темы" (`subjectTabs` in
`Everyday.uxml`, `subject_*` strings generated from `ContentThemes.THEMES`), a note with unit count, level span and
independently recalled items for the chosen theme, dimmed level tabs with no unit in the theme, and
`Curriculum.NearestUnit(level, theme)`, which picks the closest level and the easier one on a tie. `Curriculum.Levels`
replaces an inline level list. `Validate-Content.py` and `Audit-Course.py` pass with the known `.gen.csproj` exception;
a script confirmed that every `Ui` enum name, every theme button and every `subject_*` string exists. New tests: an
EditMode test for `NearestUnit` and a PlayMode test that presses a theme, a level and "Все темы". Neither was run,
and the layout of the two tab rows has not been seen on screen. Nothing was compiled in Unity.

4 December 2026 · The 352 A1 vocabulary targets (226 words, 97 expressions, 29 phrasal verbs) now carry four options on
their first encounter: the term plus three terms from the same unit, chosen by `Tools/ContentA1Choices.py` (same kind
and length first, no shared Russian meaning stem, not present in the sentence, not a word-level overlap with an
accepted answer). Their prompt is the choice prompt; the context, answers, hints, second situation, sense ID and
exercise ID are unchanged, and a repeat or due review is typed recall as before. Comparing the rebuilt
`Curriculum.json` with the previous one, only `options`, `prompt` and `stage` differ on those 352 cards. The card
stage mix for A1 moved from 7% recognise and 83% typed (recall plus use) to 45% recognise, 8% build, 15% recall and
29% use, so about 44% of A1 cards need typed English against the GDD 14.3 target of about 40%.
`Validate-Content.py` now allows lexical options only at A1 and requires at least three, and it passes except for the
ignored `.gen.csproj` metadata file; the generic rule that exactly one option matches the answers also passes.
`Audit-Course.py` passes. `Curriculum.Validate()` no longer rejects options on vocabulary exercises, and
`LearningTests.cs` gained a test that A1 targets offer choices once and then typing. None of this was compiled or
run in Unity. The distractors were checked by a script and by reading a sample of 26 cards, not by a teacher or a
native speaker; some gap sentences admit more than one grammatical option and rely on the Russian gloss.

4 December 2026 · Added `a0.family` and `a0.days` to the Start band (42 cards, 21 each in three lessons of seven) and
the lesson-complete card. Each new unit has 15 or 16 choices, 3 or 4 tile assemblies and two typed answers; the Start
band is now 126 cards with 72% recognise, 18% build and 9% recall (typed English under the 10% target).
`LessonSession.LessonFinished` is true only when the first answer to the last unseen card of a lesson completes it;
`Unit` gained `LessonCount`, `LessonSize` and `PositionInLesson`; the lesson screen shows the lesson position and a
lesson-complete panel (`lessonDone` in `Everyday.uxml`, seven new UI strings generated by `Build-Content.py`).
The existing 90 units are unchanged: removing the A0 units from the rebuilt `Curriculum.json` gives the previous
file. `Validate-Content.py` passes except for the ignored `.gen.csproj` metadata file, and `Audit-Course.py` passes.
Every `Ui` enum name exists in the UXML. A new EditMode test covers the lesson-finished rule. Nothing was compiled or
run in Unity, no PlayMode test was run, and the new cards, transliterations and strings have no native or educator
review.

4 December 2026 · Added the Start band (level `A0`) as a draft pilot: `a0.hello`, `a0.my-name`, `a0.coffee` and
`a0.numbers` (`Tools/ContentStart.py`), 84 cards. Each unit has 21 cards in three lessons of seven: 15 choices (five
listen-and-choose cards that use the online voice and three chat replies), four tile assemblies and two typed answers,
so typed English is 9.5% of the first pass against the GDD 14.3 target of 10%. Four lexical targets (`hello`, `name`,
`coffee`, `two`) have sense IDs that do not collide with existing ones. The existing 90 units are unchanged: comparing
the rebuilt `Curriculum.json` without the A0 units gives the previous file. `Validate-Content.py` passes apart from the
ignored `.gen.csproj` metadata file noted above; its dialogue rule now accepts one-turn chat cards when they have
choices. `Audit-Course.py` passes and lists A0 in the theme and stage tables. The transliterations, Russian
explanations and all English lines are machine-drafted with no native or educator review. Listen-and-choose cards have
the answer as their transcript, so without the online voice the transcript opens and the answer is assisted. The UI gained
an A0 tab labelled «Старт», `Curriculum.cs` accepts level `A0`, and EditMode and PlayMode tests that assumed the first
unit is `a1.introductions` now select it by id or press the A1 tab. None of this was compiled or run in Unity.

4 December 2026 · Added a `theme` to all 90 units and a `lesson` number and `stage` to all 2,449 exercises
(`Tools/ContentThemes.py`, `Tools/LessonPlan.py`, wired into `Build-Content.py`). Lessons are cut in the existing card
order at eight cards or at the new-target cap of GDD section 14.3, so exercise IDs and order are unchanged. Removing
the three new fields from the rebuilt `Curriculum.json` gives a file equal to the previous one, and `UIStrings.json` is
unchanged. Lessons hold 3 to 10 cards; no lesson exceeds its cap. A1 units split into 4 to 6 lessons and A2 units into
7; B1 to C1 units have four or five cards and stay one lesson. `Audit-Course.py` passes and now reports theme by
level and the card stage mix. It shows what the redesign still has to fix: A1 is 7% recognition and 8% assembly, with
no meet stage. `Validate-Content.py` passes the new theme and lesson checks. Its project-metadata check stops on
`LearnEnglish.Editor.gen.csproj`, an ignored IDE-generated file without a `.meta`; the run above skipped that one file.
`Curriculum.cs` gained the theme, lesson and stage fields with validation, and `LearningTests.cs` three tests. Neither
has been compiled or run: Unity EditMode and PlayMode suites and Android were not run. Lessons and stages are not used
by the lesson session or the UI yet.

22 November 2026 · Added 162 draft skill and grammar exercises to the ten A2 vocabulary lessons: 52 grammar and
language-use exercises, 50 reading tasks, 40 short writing tasks, ten dialogue replies and ten mediation tasks.
Each lesson gained four tasks in new situations marked for transfer and one cloze with a second review context.
Each of the 28 A2 units now has 24 skill and grammar exercises and 25 lexical targets, for 672 and 700 respectively.
The generated curriculum has 2,449 exercises. Comparison with the pre-change JSON confirmed that the 2,287
existing exercise records, unit metadata and unit order were preserved. `Validate-Content.py`, `Audit-Course.py`
standalone Core validation and `git diff --check` passed. Unity 7000.0.0a16 compiled the isolated project and passed
31 EditMode tests. PlayMode loaded Boot and App and timed out after 110 seconds without a test report. The logs showed
no UXML or USS import warnings. Android was not tested. The new material uses short, constrained text answers and
remains a draft pending language and educator review.

22 November 2026 · Added 344 draft A2 lexical targets across the existing 28 units: 184 words and terms, 130
expressions and 30 phrasal verbs. Each A2 unit has 25 targets, for 700 in total. Each new target has a stable sense
ID, two English gap contexts, a Russian meaning and feedback that shows the answer in the current context.
Spelling and regional alternatives share an exercise ID. A comparison against the pre-change curriculum verified
that all 1,943 existing exercises and the unit order were preserved, that all new target terms are distinct from
existing terms and one another, and that only A2 units changed. The curriculum has 2,287 exercises.
`Validate-Content.py` and `Audit-Course.py` passed. The new material remains a draft pending language and educator
review.

21 November 2026 · Expanded three A2 vocabulary lessons as drafts: `a2.health-visit`, `a2.service-desk` and
`a2.travel-changes`. Each has 14 lexical targets with a second situation, seven other exercises, a Russian
explanation with examples and two A2 descriptor links. The generated curriculum has 90 units and 1,820 exercises.
A comparison with the pre-change curriculum confirmed that all existing exercise records and unit order were
preserved and that only the three selected units changed. `Validate-Content.py`, `Audit-Course.py` and
`git diff --check` passed. A2 has 278 of 700 lexical targets and seven vocabulary lessons still need the lexical
template. The new content has no native or educator review. No Android device was connected.

21 November 2026 · Added the six remaining A2 situation units as drafts: `a2.invitations` (plans and arrangements),
`a2.delays-luggage` (travel problems), `a2.choosing-flat` (home and housing, comparatives and superlatives),
`a2.progress-update` (work updates, Present Perfect), `a2.health-advice` (health, should) and `a2.video-calls`
(technology
help). Each has 24 skill and grammar exercises, 12 lexical targets with a second situation, a spoken model phrase, six
A2
descriptor links, two online-speech exercises, three dialogues and four transfer tasks. A2 has 28 units, matching the
GDD
estimate, and every A2 cluster has its planned unit count. The new units sit in the A2 route after related topics. The
curriculum has 90 units and 1,772 exercises; no existing unit changed. `Validate-Content.py` enforces the template for
thirty-eight units and passes. A scan of the new English text found only names, place names, comparatives and the
intentionally wrong distractors `expensiver` and `expensivest`. Core `Validate()` compiled standalone with dotnet and
run on
the rebuilt JSON passed 377 checks. Unity EditMode and PlayMode suites and Android were not run. The ten A2 vocabulary
lessons still have the pilot content. All new answers, hints and explanations are machine-drafted without native or
educator review, and the recordings use the online development voice.

21 November 2026 · Brought the seven remaining existing A2 situation topics to the course template as drafts:
`a2.conversation`, `a2.delivery-update`, `a2.change-booking`, `a2.return-item`, `a2.during-outage`, `a2.packing` and
`a2.technical-help`. Each gained 19 skill and grammar exercises and 12 lexical targets with a second situation, a
spoken model phrase, six A2 descriptor links, two online-speech exercises, three dialogues and four transfer tasks.
Two A2 descriptors for services and information exchange were added to the registry. The original exercises of the seven
topics are unchanged and stay in place. The curriculum has 84 units and 1,556 exercises, and twelve A2 situation topics
meet the template. `Validate-Content.py` enforces the template for thirty-two units and passes. A scan of the new
English
text found only names and irregular forms. Core `Validate()` compiled standalone with dotnet and run on the rebuilt JSON
passed 329 checks. Unity EditMode and PlayMode suites and Android were not run. All new answers, hints and explanations
are machine-drafted without native or educator review, and the recordings use the online development voice.

20 November 2026 · Started A2. `a2.past`, `a2.plans` and `a2.experience` were brought to the course template, and
`a2.last-weekend` and `a2.past-continuous` were added, all as drafts. The three existing topics gained 20, 19 and 20
skill and grammar exercises and 12 lexical targets each; the two new units have 24 skill and grammar exercises and 12
lexical targets each. Every unit has a spoken model phrase, six A2 descriptor links, two online-speech exercises, three
dialogues and four transfer tasks. Descriptor entries for A2 were added to the registry. The original exercises of the
three topics are unchanged and stay in place. A second sense of `first` clashed with the A1 ordinal, so the A2 target
is `first of all`. The seven A2 vocabulary-lesson clusters were assigned. The curriculum has 84 units and 1,339
exercises. `Validate-Content.py` enforces the template for twenty-five units and passes. A scan of the new English text
found only names, place names and irregular forms. Core `Validate()` compiled standalone with dotnet and run on the
rebuilt JSON passed 273 checks. Unity EditMode and PlayMode suites and Android were not run. The online speech limit of
80 characters in `WebWordSpeech` keeps A2 listening clips short. All new answers, hints and explanations are
machine-drafted without native or educator review.

20 November 2026 · Added four foundational A1 units after a coverage audit of the first A1 draft: `a1.numbers-money`,
`a1.family-people`, `a1.weather-clothes` and `a1.question-words`. The GDD estimate for A1 rose from 24 to 28 units
(sections 5, 13.3, 13.5 and 13.8) and `Tools/CoursePlan.py` was updated to match; `Audit-Course.py` confirmed the
budget table still agrees with the GDD. Each new unit has 24 skill and grammar exercises, 12 lexical targets with a
second situation, a spoken model phrase, six descriptor links, two online-speech exercises, two or more dialogues and
four transfer tasks. A1 has 28 units, every A1 cluster matches its planned count, and the curriculum has 82 units and
1,172 exercises. No other unit changed. `Validate-Content.py` enforces the template for twenty units and passes. A scan
of the new English text found only names and place names. Core `Validate()` compiled standalone with dotnet and run on
the rebuilt JSON passed 233 checks. Unity EditMode and PlayMode suites and Android were not run. All new answers, hints
and explanations are machine-drafted without native or educator review, and the recordings use the online development
voice.

20 November 2026 · Added the six remaining A1 units as drafts: `a1.workplace`, `a1.work-messages`, `a1.classroom`
(Work and study), `a1.dates-and-days`, `a1.food-shopping` and `a1.health-basics`. Each has 24 skill and grammar
exercises, 12 lexical targets with a second situation, a spoken model phrase, six descriptor links, two online-speech
exercises, two or more dialogues and four transfer tasks. A1 now has 24 units, matching the GDD estimate, and every
A1 situation cluster has its planned unit count. The curriculum has 78 units and 1,028 exercises. The new units sit in
the A1 route after related topics. The original 72 units are unchanged, and the three generic word lessons were
assigned to clusters. `Validate-Content.py` enforces the template for sixteen units and the lexical lesson template for
eight, and passes. A scan of the new English text found only names, ordinals and valid words. Core `Validate()`
compiled standalone with dotnet and run on the rebuilt JSON passed 201 checks. Unity EditMode and PlayMode suites and
Android were not run; no existing test references the new units, and the first units keep their order. All new
answers, hints and explanations are machine-drafted without native or educator review, and the recordings use the online
development voice.

20 November 2026 · Brought the eight A1 vocabulary lessons (`a1.bus-vocabulary`, `a1.public-transport-actions`,
`a1.everyday-words`, `a1.everyday-expressions`, `a1.everyday-phrasal`, `a1.home-essentials`, `a1.ordering-food`,
`a1.getting-around`) to the lexical lesson template added to the GDD. Each lesson gained a real Russian explanation
with examples and a Russian-speaker note in place of the generic placeholder, 8 or 9 new lexical targets with a second
situation (14 or 15 in total) and 7 new exercises: two contextual choices, an error correction, a translation, two
assemblies and a short reading. The curriculum now has 812 exercises. The original exercises are unchanged and stay in
place, and no other unit differs from the commit. `Validate-Content.py` enforces `lexical_template_problems` for the
eight lessons and passes. A scan of the new English text found only names, hint prefixes and valid words. Core
`Validate()` compiled standalone with dotnet and run on the rebuilt JSON passed 153 checks. The PlayMode vocabulary test
searches `oak` and `phase out`; neither was authored, but the Unity suites were not run, so the catalogue links to the
new targets are unchecked in the app. Android was not run. All new answers, hints and explanations are machine-drafted
without native or educator review.

20 November 2026 · Brought `a1.opening-hours`, `a1.contact-details` and `a1.meet-up` to the course template as drafts:
23
new skill and grammar exercises and 12 lexical targets each, a spoken model phrase, six descriptor links, two
online-speech exercises and four transfer tasks per unit. A1 now has ten template units and the curriculum 684
exercises. The original exercises of the three units are unchanged and stay in place before the new ones, and no other
unit differs from the commit. `Validate-Content.py` enforces the template for all ten units and passes. A scan of the
new English text against the catalogue found only names, abbreviations and the British spelling theatre. Core
`Validate()` compiled standalone with dotnet and run on the rebuilt JSON passed 96 checks. No Unity test references
these
three units. Unity EditMode and PlayMode suites and Android were not run. All new answers, hints and explanations are
machine-drafted without native or educator review, and the recordings use the online development voice.

20 November 2026 · Brought `a1.room-viewing`, `a1.shop-size` and `a1.weekend-hobbies` to the course template as drafts:
23 new skill and grammar exercises and 12 lexical targets each, a spoken model phrase, six descriptor links, two
online-speech exercises and four transfer tasks per unit. A1 now has seven template units and the curriculum 579
exercises. The original exercises of the three units are unchanged and stay in place before the new ones, and no other
unit differs from the commit. `Validate-Content.py` enforces the template for all seven units and passes. A scan of the
new English text against the catalogue found only names, contractions and comparatives. Core `Validate()` compiled
standalone with dotnet and run on the rebuilt JSON passed 72 checks. No Unity test references these three units. Unity
EditMode and PlayMode suites and Android were not run. All new answers, hints and explanations are machine-drafted
without native or educator review, and the recordings use the online development voice.

20 November 2026 · Brought `a1.introductions`, `a1.routines` and `a1.services` to the course template as drafts: 21, 23
and 22 new skill and grammar exercises and 12 lexical targets each, a spoken model phrase, six descriptor links, two
online-speech exercises and four transfer tasks per unit. The curriculum now has 474 exercises. The original exercises
of the three units are unchanged and stay in place before the new ones; no other unit differs from the commit.
`Validate-Content.py` now enforces `UnitTemplate.py` for the four template units and passes, as does the unique sense ID
check. A scan of the new English text against the 8,693-entry catalogue found only names, contractions and valid
words. Core `Validate()` compiled standalone with dotnet and run on the rebuilt JSON passed 48 checks. The generic
`modelPractice` string replaced the bus-specific wording. Unity EditMode and PlayMode suites and Android were not run;
the tests that use the first unit were read and should hold because the original cards keep their order and IDs. All new
answers, hints and explanations are machine-drafted without native or educator review, and the recordings use the
online development voice.

20 November 2026 · Added `a1.bus-stop.25`, an online driver message asking the learner to identify the museum stop.
The content audit passed for 72 topics and 372 exercises. A request for the new line returned HTTP 200 and MP3 data.
Unity 7000.0.0a16 compiled the isolated project and passed 31 EditMode and seven PlayMode tests. The bus test
verified that opening and hiding the transcript before submission keeps the attempt assisted, and that showing it
after an independent answer leaves the saved recall intact. The tests used isolated profiles and a substitute speech
provider. The primary Editor was blocked at startup because linked sources were missing in the sibling workspace.
The isolated run linked a separate checkout of UnityTemplates `0eb92753`; the initial import reported upstream
lifecycle warnings and no UXML or USS warnings. The Android APK was not rebuilt or tested for this change.

20 November 2026 · Rebuilt the A1 bus topic `a1.bus-stop` as the reference unit for the course template, still
`draft`. It gained 16 skill and grammar exercises, 11 lexical targets, six descriptor links, four transfer tasks, a
second online-voice announcement, a longer explanation and a wider goal. The first eight exercises are byte-identical
to the committed ones and no other unit changed; the curriculum now has 371 exercises. `Validate-Content.py` passes,
including the descriptor registry and unique sense IDs. `Audit-Course.py` reports the unit as the only one with every
measurable part: 24 skill and grammar exercises, 11 lexical targets and two online-voice items. The Core `Validate()`
method, compiled standalone with dotnet and run on the rebuilt JSON, accepted it and passed the bus-unit checks.
PlayMode `BusScenarioMovesFromRecognitionToIndependentRecall` was edited to find the first assembly card; the next card
after the original eight is a typed lexical item, which the final assertions expect, but this was reasoned from the
session selection code and not executed. Unity EditMode and PlayMode suites and Android were not run. The answers, hints
and explanations are machine-drafted and have had no native or educator review, and the announcements use the online
development voice, not reviewed audio.

19 November 2026 · Extended the unit data model: `cluster`, `status` and `descriptors` on units, `senseId` and
`transfer` on exercises, with Core validation. Regenerated `Curriculum.json`; after dropping the new fields it is
identical to the committed file, and the UI strings are unchanged. `Validate-Content.py` now checks preservation of the
pilot IDs frozen in `Tools/PilotBaseline.json` instead of exact counts, and passes. A Rider build of the edited files
succeeded with no errors and no problems in them; its 32 warnings came from shared linked sources and the SDK. The Core
`Validate()` method, compiled standalone with dotnet 10 and run on the real JSON, passed 13 checks, including rejection
of a shared sense ID, an orphan sense ID, a missing sense ID, an unknown status, a blank descriptor and a blank cluster.
Rider could not execute the Unity EditMode run and reported all 25 tests as not run. The five new and the changed
EditMode tests, the PlayMode suite and Android were therefore not run on Unity for this change.

19 November 2026 · Added `Tools/CoursePlan.py` and `Tools/Audit-Course.py` for the GDD section 13 budget. The audit ran
on the unchanged pilot and reported 72 of 144 units, 344 of 7,956 exercises and no licensed recordings. A tampered
budget was detected against the GDD table, and the clean run reported no mismatch. `Validate-Content.py` still passes
and `git diff --check` is clean. No runtime, content or test files changed, so Unity compilation, EditMode, PlayMode
and Android checks were not run for this change.

19 November 2026 · Updated the bus announcement for online-first playback. Unity 7000.0.0a16 compiled with zero
errors and warnings. All 25 EditMode and 6 PlayMode tests passed with isolated saves. The bus test checked the
online playback label, retry availability and transcript access after a simulated provider failure. Forced UXML
reimport emitted no warnings. Content validation passed for 72 topics and 344 exercises. A separate request for the
authored driver message returned HTTP 200 and an MP3 response. The PlayMode suite used a substitute speech provider.
Built the updated ARM64 development APK at `TestResults/Android/EnglishEveryday-Pilot-Online.apk`. Verified its
signature, Internet permission and embedded curriculum and UI strings. ADB listed no phone. Device playback,
microphone use and installation are still pending.

19 November 2026 · Added eight A1–A2 vocabulary lessons and the bus announcement and route-transfer exercises.
Content validation passed for 72 topics, 344 exercises and 121 practice vocabulary entries. Unity 7000.0.0a16
compiled the update and passed 25 EditMode and 6 PlayMode tests with isolated saves. The bus test completed
all eight cards, checked the spoken model request and transcript fallback, and verified the saved written
answers. The vocabulary tests checked automatic mistake spacing, the alternate sentence on review, and saved
recall after restart. No UXML or USS import warnings were found in the checked editor log. The tests used a
substitute speech provider. Actual microphone capture, playback and the latest content on Android remain
untested, and the previous development APK was not rebuilt for this content batch.

19 November 2026 · Added a short written reply and alternate review context to the A1 bus scenario. The content audit
passed for 64 topics and 302 exercises. A comparison against the staged curriculum verified that all existing topics
and exercises kept their content and IDs. Unity 7000.0.0a16 compiled without errors or warnings in the live Editor,
and all 24 EditMode and 6 PlayMode tests passed. The bus PlayMode test accepted the full form of the reply and
verified independent recall under its new exercise ID in an isolated save. Replaced an unsupported selector in
`Everyday.uss` and verified that forced reimport emitted no new warnings.

Unity 7000.0.0a16 built the Android development APK from an isolated project copy. Android build tools verified the
APK signature, `com.rd.learnenglish.pilot` application ID, ARM64 architecture and minimum API 26. The packaged
curriculum matched the workspace JSON, including the new exercise. The clean Android build emitted upstream Unity
package warnings, including Burst direct-call warnings. ADB listed no phone, so installation, device launch and
interaction are pending.

19 November 2026 · The A1 bus vocabulary lesson added six practice entries with alternate review contexts. The
content audit passed for 64 topics, 301 exercises and 81 vocabulary practice entries. Unity 7000.0.0a16 passed
24 EditMode and 6 PlayMode tests. The vocabulary UI test verified that the pronunciation action sends the
selected term and reports provider failure while practice and save/restart remain available. A separate request
to the HelpReader web voice for `bus stop` returned HTTP 200 and a decodable MP3. This confirms the source
response and the UI integration separately. An isolated Unity Android build produced the signed ARM64 development
APK at `TestResults/Android/EnglishEveryday-Pilot.apk`. APK inspection confirmed minimum API 26, target API 36,
the landscape orientation setting and Internet permission. ADB found no connected phone. The available Pixel 9a
emulator configuration has no installed system image, so Android installation and playback remain untested.

19 November 2026 · Dark-first redesign with five switchable themes, validated in the live Unity 7000.0.0a16 Editor.
Strict compilation returned zero errors and warnings. All 24 EditMode tests passed, including five new settings
tests (theme validation, retry of a failed write without losing the choice, file round trip, and an unreadable
settings file that falls back to Midnight and is never overwritten). All 6 PlayMode tests passed, including a new
one that opens Appearance, switches to Daylight, checks the saved `settings-v1.json` and restores the theme after a
Boot restart. PlayMode ran with the automatic Boot start scene temporarily disabled and restored afterwards. Content
validation passed. Actual Play captures at 1280×720 covered home in all five themes, the Appearance screen, lesson
intro, typed recall, correct and incorrect feedback, and marked choice options. A real 600×720 Game View covered the
stacked home and Appearance layouts. Runs used isolated save folders under TestResults. A root-height defect that
exposed the default background below short screens was found and fixed during these captures. Light-theme lesson
captures were checked at 1280×720 only; the narrow layout was not captured in every theme. Physical Android devices,
touch input, safe areas, a contrast audit with measurement tools and review by users with low vision remain pending.

19 November 2026 · Vocabulary import produced 8,693 A1–C1 reference entries, including 7,703 with Russian glosses.
The content audit passed for 63 topics, 295 exercises and 75 vocabulary practice entries linked to alternate contexts.
Unity 7000.0.0a16 compiled the update in an isolated project copy. All 19 EditMode and 5 PlayMode tests passed.
The vocabulary PlayMode test searched the reference catalog, filtered C1 phrasal verbs, found an authored entry by
its Russian gloss, submitted a mistake, found it in due review, answered correctly, and verified the saved recall
status after restarting Boot. No UXML or USS import warnings were found in the run log. The PlayMode run used
isolated profiles and the temporary copy's test configuration. Visual layout on physical devices and editorial
review of the imported glosses remain pending.

19 November 2026 · The 20 scenario lessons expanded the catalog to 48 topics and 220 exercises. The content audit
passed, including localization, UXML, metadata and build scene paths. Compared the generated catalog with the prior
28 topics and verified that their content and IDs were identical. Unity 7000.0.0a16 compiled the scenario update in an
isolated project copy. All 19 EditMode and 4 PlayMode tests passed. The PlayMode run used isolated profiles, disabled
the editor's automatic Boot scene and enabled background playback in the temporary copy. The bus scenario test
completed all five activities, verified that three typed answers counted as recall and checked that the first choice
returned as typed practice. No UXML or USS import warnings were found in the run log. This check covered the
course update before the concurrent appearance settings work. Visual layout, Android and learning outcomes over
multiple study sessions were not evaluated for the new scenarios.

19 November 2026 · Tested the illustrated home screen and topic preview in Unity 7000.0.0a16. PlayMode tests cover
category accents, opening the rule and resetting it on topic change, and the meter value from saved typed recall.
Visually checked the illustrated dashboard at 1280×720 and an open rule preview at an actual 600×720 Game View size.

19 November 2026 · The vocabulary update passed all 19 EditMode and 3 PlayMode tests on Unity 7000.0.0a16.
The added PlayMode case verifies the vocabulary filters, token ordering, undo, the submission gate and saved guided
success without typed recall. Inspected Play Mode at 1280×720. Content validation passed for 28 topics and 120
exercises,
including six sentence assemblies and nineteen alternate review contexts. Compilation produced no errors. The strict
run reported static-lifecycle warnings in the linked RD.Save sources from UnityTemplates.

19 November 2026 · Validated the redesigned dashboard and written dialogues in Unity 7000.0.0a16. All 19 EditMode
tests and both PlayMode tests passed. The additional PlayMode test checks that the dialogue is visible before an answer,
the Russian explanation appears after submission, and the English answer is saved. Inspected 1280×720 dashboard and
dialogue captures and the feedback at an actual 600×720 Game View size. The content audit passed for 96 exercises.

19 November 2026 · Added 13 alternate review situations. Strict Unity compilation returned zero errors and warnings.
All 19 EditMode tests and the Boot-to-App PlayMode test passed. The new test checks original presentation, due typed
recall in a new situation, evidence under the original exercise ID and the next scheduled return to the original
context. After the passing PlayMode run, the current Editor console reported zero errors and warnings.

18 November 2026 · Unity 7000.0.0a16 on Windows. This is a playable pilot, not release approval.

## Executed

- Strict incremental Unity compilation after runtime/editor/test changes: zero errors and zero warnings in the affected
  compilation. The initial shared-source import reported upstream UAL0010/UAL0013 static-lifecycle analyzer warnings;
  shared files were left unchanged. New application-owned static state was removed.
- 18 EditMode tests passed: full 88-card corpus, ambiguous choices, normalization, detached mutations, assisted
  evidence,
  choice versus recall, due-day retention, early-practice scheduling, mistake spacing, schema/ID validation, disk-write
  failure and snapshot-only retry, actual file round-trip, restart, damaged/missing-schema file preservation and rolling
  review limits. Results queried from Unity Pipeline test status.
- One PlayMode integration test passed: real Boot composition → App → topic explanation → incorrect choice → persisted
  feedback → next exercise → hint → assisted typed answer → destroy owners → restart Boot → restored evidence.
  The test verifies only one persistent Boot owner. Scene-load callbacks route saves into unique TestResults folders.
- Tools/Validate-Content.py passed: unique content IDs, accepted answers and one valid choice, concise Russian
  explanations,
  all five level labels, localization keys, UXML structure, project GUID/meta integrity and existing build scene paths.
- Actual Play visual inspection of home, explanation, choice exercise and cafe-topic illustration. Game View was
  explicitly
  switched to 1280×720, 800×600, 1920×1080 and a narrow 600×720 window; Screen.width/height were inspected. Earlier
  resized output captures alone were not treated as evidence of viewport responsiveness.
- Narrow-window tab/title compression was fixed with natural content height and vertical scrolling. Illustration uses
  scale-to-fit so the cafe scene is not cropped into an unreadable strip. Header and explanations wrap.
- Post-fix runtime console reported no current errors/warnings. Screenshots and isolated test saves are under ignored
  TestResults. The application's real progress directory was not written by automated or visual checks.
- git diff --check and git diff --cached --check passed. Unity YAML's expected empty-value whitespace is covered by
  .gitattributes; existing staged scaffold files were preserved. No commit was created.

## Limits and remaining checks

- No standalone player build or physical Android test yet. Safe areas, both landscape rotations, touch keyboard, device
  font size and accessibility still need verification. 16:10, wide-phone and 4:3 coverage is not complete acceptance.
- English material has not received native/pedagogical review. Open-text alternatives are deliberately authored and can
  still reject an equally natural phrasing. C1 topics are short previews; no full A1–B2 or C1 corpus is claimed.
- The bus activity pilots an optional spoken model, local recording, transcript fallback and a new route task.
  Validated listening and pronunciation assessments, extended writing/dialogue and broader transfer across the
  curriculum remain planned. Current recall evidence concerns authored exercises.
- The review schedule is an explicit heuristic. No longitudinal retention or comparative effectiveness trial of this
  application has been run.
- A clean-clone standalone validation and upstream shared-module lifecycle-warning review remain release work.