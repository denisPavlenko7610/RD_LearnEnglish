# Validation record

## Release bundle 1.0 (27 December 2026)

Unity `7000.0.0b2`: EditMode 853/853, PlayMode 107/107, content validator without errors. `Build release AAB` produced
`Builds/Android/FoxEnglish-1.0-1.aab` (package `com.rd.learnenglish`, target API 36, min API 26) signed with the owner's
`Keystore/user.keystore`. The merged manifest was read; AdMob app ID and release ad unit are present.

Limits: uncommitted working tree; no physical device; bundle not installed or run; not yet uploaded to Play Console.

## Android launcher icon mapping (31 December 2026)

- The six Android adaptive launcher icon slots (432, 324, 216, 162, 108 and 81 px) reference
  `Assets/_Project/Art/AppIcon.png` in their foreground and background layers. Unity `PlayerSettings.GetPlatformIcons`
  confirmed each asset path; the optional monochrome layer remains unset.
- `Tools/Run-Checks.ps1 -Unity`: Python syntax, curriculum/content/audit checks and whitespace passed; EditMode passed
  **883/883**. The connected-editor PlayMode run ended without a summary. A separate batch run reported **101/130
  passed, 22 failed, 7 skipped** in `TestResults/run-checks-playmode.xml`; failures span boot, companion, adventure,
  mission and UI tests while related staged changes are present. Those tests and code were not changed for this icon task.
- Limits: No new Android AAB build, merged-manifest check, physical-device icon check or Play Console resubmission.
  PlayMode has outstanding failures, so this is not a passed release gate.

## Current verification

### LE-273 generated vocabulary-choice audit (partial)

29 December 2026.

- Manually reviewed 19 selected phrasal choice cards across `a2.everyday-phrasal`, `a2.phrasal-morning`,
  `b1.everyday-phrasal`, `b1.phrasal-actions`, `b1.phrasal-arrangements`, `b2.everyday-phrasal` and
  `b2.phrasal-followup`; clarified contexts and replaced weak or conflicting distractors where confirmed.
- `Tools/Build-Content.py` rebuilt `Curriculum.json`; `Tools/Validate-Content.py` passed and
  `Tools/Test-ContentValidator.py` passed **54/54**. `git diff --check` passed.
- Limits: LE-273 remains open. This batch covers only 19 selected cards; the earlier count of 340 read choices has not
  been reconciled for overlap. Unity compilation and Play were not run because this was a content-only change.

### LE-273 generated vocabulary-choice audit — follow-up batch (partial)

29 December 2026.

- Reviewed 14 distinct phrasal vocabulary-choice cards in `a1.everyday-phrasal.json`; clarified the `clean-up` context
  to distinguish tidying shopping bags from washing dishes.
- `Tools/Validate-Content.py` passed; `Tools/Build-Content.py` rebuilt `Curriculum.json`; `Tools/Test-ContentValidator.py`
  passed **54/54**; `Tools/Build-Content.py --check` and `git diff --check` passed.
- Limits: LE-273 remains open for the full 1,381-choice audit. The earlier count of 340 read choices is still
  unreconciled for overlap. Unity compilation and Play were not run because this was a content-only change.

### LE-273 generated vocabulary-choice audit — third batch (partial)

29 December 2026.

- Manually reviewed all 20 multiple-choice cards in `b1.phrasal-work.json`; clarified the `log-off` context with the
  shared-computer scenario and the `wind-down` context with the gradual end-of-day work. Answers and option sets stayed
  unchanged.
- The first `Tools/Build-Content.py` run rejected the word `workday`; the context was revised using validated wording.
  `Tools/Validate-Content.py` passed; `Tools/Build-Content.py` rebuilt `Curriculum.json`; `Tools/Test-ContentValidator.py`
  passed **54/54**; `Tools/Build-Content.py --check` and `git diff --check` passed.
- Limits: LE-273 remains open for the full 1,381-choice audit; the earlier count of 340 read choices is still
  unreconciled for overlap. Unity compilation and Play were not run because this was a content-only change.

### LE-273 generated vocabulary-choice audit — fourth batch (partial)

29 December 2026.

- Reviewed ten multiple-choice cards in `a2.phrasal-morning.json`: `.01`, `sleep-in`, `drop-off`, `leave-for`, `.05`,
  `get-out-of-bed`, `rinse-out`, `pack-up`, `comb-your-hair` and `.11`. Clarified `.05`; in `pack-up`, specified that
  colleagues will lock the office and replaced the competing `tidy up` distractor with `get dressed`. Strengthened the
  hair-specific context in `comb-your-hair` and replaced its broad `get ready` distractor with `brush your teeth`;
  aligned the related hints and examples. Correct answers were unchanged.
- `Tools/Validate-Content.py` passed; `Tools/Build-Content.py` rebuilt `Curriculum.json`; `Tools/Test-ContentValidator.py`
  passed **54/54**; `Tools/Build-Content.py --check` passed.
- Limits: LE-273 remains open for the full 1,381-choice audit. The IDs from the earlier 19-card batch were not recorded,
  so overlap cannot be ruled out; the previous count of 340 read choices remains unreconciled. Unity compilation and
  Play were not run because this was a content-only change.

### LE-273 generated vocabulary-choice audit — fifth batch (partial)

29 December 2026.

- Manually reviewed ten multiple-choice cards in `b1.phrasal-actions.json`: `clear-out`, `take-apart`, `air-out`,
  `pull-down`, `wipe-off`, `pack-away`, `top-up`, `put-out`, `scrub-off` and `rake-up`. Clarified `take-apart` with a
  narrow-doorway disassembly context, `pack-away` with seasonal storage, `put-out` with a candle-jar lid, and `scrub-off`
  with dried mud that requires a stiff brush. Correct answers and option sets stayed unchanged.
- The first `Tools/Build-Content.py` run rejected `snuffer` and `soles` as unknown English words; the contexts were
  revised with validator-compatible wording. `Tools/Build-Content.py` then passed validation and rebuilt
  `Curriculum.json`; `Tools/Validate-Content.py` passed; `Tools/Test-ContentValidator.py` passed **54/54**;
  `Tools/Build-Content.py --check` and `git diff --check` passed.
- Limits: LE-273 remains open for the full 1,381-choice audit. IDs from the earlier 19-card batch are missing, so overlap
  cannot be ruled out; the previous 340-read count remains unreconciled. Unity compilation and Play were not run because
  this was a content-only change.

### LE-505 story fact audit — third batch (partial)

29 December 2026.

- Checked five selected Nora story claims against the cited Online Etymology Dictionary and Merriam-Webster entries;
  recorded the source URLs and verified claims in `docs/COMPANION_FACTS.md`. No claim in this five-story batch required
  a text correction.
- `git diff --check` passed. No content or runtime files were changed, so content tests and Unity checks were not run.
- Limits: LE-505 remains open; 163 of the 168 non-Fox original-host stories still need source checks.

### LE-525 cancelled profile-transfer GDD cleanup

29 December 2026.

- `git grep -n "экспортировать профиль" -- docs/02_GDD.md` returned no matches; `git diff --check` passed.
- The GDD-only change replaced the whole-profile transfer promise with the LE-172 decision. Unity compilation and tests
  were not run because this is documentation-only.

### Text clipping at 130% and in the rail

28 December 2026, Unity `7000.0.0b2`, uncommitted working tree with changes from other sessions.

- Supersedes the two open findings under "LE-283 Settings". All PlayMode **110/110**; `TextScale` **3/3**.
- `CaptureEveryScreenInEveryLook` at 600, 960 and 1280 passed with no findings; one 960 dictionary capture was viewed.
- A compact window shorter than 600 now has a 164 px rail without the brand, so a whole story fits.
- Some fixes add a few pixels of margin or height where UI Toolkit measured a wrapped label one line short. The result
  depends on text width, so other texts or panel scales can still hit it.

NOT RUN: EditMode after these style changes, a Player build and a device.

### LE-284 chosen assembly word — PlayMode verdict pending

28 December 2026, Unity `7000.0.0b2`.

- Code review confirmed `EverydayView` binds each placed button to its own index and `ExercisePresenter.RemovePicked`
  removes that indexed token before re-rendering. Added `TappingAnyPlacedBlockReturnsItToTheBank`, which checks removing
  a middle token and returning it to the bank.
- Test discovery registered the new case in `LearnEnglish.PlayModeTests` (118 PlayMode tests total). Status polls
  spanning more than two minutes showed the focused run `running` while `playerLoopTicking` was true; `test cancel`
  returned `cancelled`. The Editor returned to `stopped` with `sceneDirty=false`; Console ground truth reported zero
  errors. Two warnings during cancellation referred to the pre-existing
  `Assets/Plugins/Android/googlemobileads-unity.aar.meta` PluginImporter version. LE-284 remains open pending a PlayMode
  verdict.
- A second focused `TappingAnyPlacedBlockReturnsItToTheBank` run also remained `running` for over two minutes while
  frames advanced (`frameCount` 146 to 5,373); it was cancelled without a verdict. The Editor returned to `stopped`,
  `sceneDirty=false`, and Console ground truth again reported zero errors. Six warnings referred to the pre-existing
  `Assets/Plugins/Android/googlemobileads-unity.aar.meta` PluginImporter version (four during startup and two during
  cancellation). LE-284 remains open.
- A third focused attempt on 29 December 2026 remained `running` for over two minutes while `frameCount` advanced from
  1,497 to 3,970. It was cancelled without a verdict; the Editor returned to `stopped` with `sceneDirty=false` and zero
  current Console errors. LE-284 remains open.

### LE-283 Settings

28 December 2026, Unity `7000.0.0b2`, uncommitted working tree with changes from other sessions.

- The content validator passed. EditMode **854/854**. PlayMode filters `Settings` **14/14** (new case included),
  `MainNavigation` **8/8**, `SaveRecovery` **5/5**, `TextScale` **2/3**.
- `LargestTextFitsNarrowViewport` fails on `feelNote` in Settings and a roadmap title on Progress; the same two findings
  appear with the previous control order, so this change did not cause them.
- `CaptureEveryScreenInEveryLook(960)` wrote its captures and failed on clipped rail text ("Оформление", "Настройки")
  and companion bubbles. The sunrise city Settings captures (top and bottom) were viewed.

NOT RUN: the rest of PlayMode, other capture widths, a Player build and a device.

### LE-282 dictionary row

28 December 2026, Unity `7000.0.0b2`, uncommitted working tree with changes from other sessions.

- The content validator passed. PlayMode filtered `Vocabulary|VisibleFocus|TextScale`: **17/17**.
- `CaptureEveryScreenInEveryLook(1280)` passed; the dictionary captures at 1280x720 were viewed for the sunrise city
  and midnight manga looks.
- Fixed on the way: `Art/Icons/Volume.svg` was missing, and `.compact .welcome-tiles` kept wrapping in a column.
- `NU1105` came from an IDE restore of the generated solution, which omits registry and built-in packages: the error
  stayed in `project.assets.json` and Unity replayed it. `dotnet restore Main.EntryPoint.csproj` cleared it. It can
  return after another IDE restore. The command also appends to `Library/MSBuild/ProjectPath.UnityAdditionalFile.txt`,
  after which scripts show as missing: write the single project path back and request a clean script build
  (`RequestScriptCompilationOptions.CleanBuildCache`).

NOT RUN: EditMode, the rest of PlayMode, a Player build and a device.

### LE-239 Android Back

Unity `7000.0.0b2`, 25 December 2026, on a working tree with uncommitted work from other sessions.

- PlayMode: `MainNavigationPlayModeTests` **8/8** with the new exit case, `MissionKeyboardPlayModeTests` **1/1**,
  `ExerciseInteractionPlayModeTests` **12/12**. EditMode and the rest of PlayMode were not run.
- The test sends the Escape key event, which is how Android Back arrives, and replaces the platform flag and the quit
  call.

Limits: no Android device or Player build. Real Back delivery, also before the first tap, and `Application.Quit` belong
to LE-216.

### LE-275 mixed Today plans

Unity `7000.0.0b2`, 25 December 2026, on a working tree with uncommitted work from other sessions.

- `SessionStepMixerTests` **9/9**; full EditMode **847 of 847** on the final code.
- `LongRunPlanTests` plays 45 or 90 days of plans on the authored course and checks that every planned format matches
  the card shown.
  "Long run" counts cards that are at least the third of one format in a row:

| Plan                                 | Cards | Long run | Plans ending on a new card |
|--------------------------------------|-------|----------|----------------------------|
| 10 steps, 90 days, before            | 900   | 206      | 90                         |
| 10 steps, 90 days, after             | 900   | 27       | 1 (first day)              |
| 5 steps, 45 days, after              | 225   | 3        | 1 (first day)              |
| 15 steps, 90 days, 20% errors, after | 1,350 | 30       | 1 (first day)              |

- The remaining long runs are plans whose selected cards cannot be separated while new cards keep their authored order.
- Full PlayMode **99 of 99** on the same shared tree; no script or asset changed after the run started.

Limits: counts are for planned order; repairs added during a session and switching blocks to typing are not counted. The
simulated
learner reached A1, so B1 and B2 plans were not measured. No learner, Player build or device was involved.

### LE-519 damaged saves replaced by a backup

The loss was reproduced before the fix with a readable `.bak` and a primary holding `null`, broken JSON or an
unsupported version: no copy
was left after three settings saves. A parallel agent session reported the same for a truncated file and
`{"version":999}` in `profile-v2`.

Unity `7000.0.0b2`, 25 December 2026, after the fix: `DamagedSavePreservingStorageTests` **6/6** (including a failed
copy that stops the write),
full EditMode **838 of 838**, `SaveRecoveryPlayModeTests` **5/5**, including a boot that recovers settings from the
backup and keeps the original.

Full PlayMode: **96 of 100**. The four failures are outside persistence:

- `PersonalVocabularyPracticePlayModeTests.EditingAWordRemovesOnlyItsCardFromThePausedPlan` expects the typing
  instruction, not the word-block one.
- `SessionPlanFlowPlayModeTests.TodayPlanUsesTheExistingExerciseViewsAndAdvancesToItsEnd` expects "Ещё 5 минут", but the
  button says "Ещё занятие".
- `TempAnswerBlocksCaptureTests.Capture` (600 and 1280) writes to a temporary folder of another session that no longer
  exists.

Later the same day the first two tests were aligned with the current interface: the resumed card shows the word-block
instruction and, after
switching to typing, its authored prompt; the button says "Ещё занятие". `PersonalVocabularyPracticePlayModeTests`
passed **3/3** and
`SessionPlanFlowPlayModeTests` **2/2**. The temporary capture test was deleted.
The full PlayMode suite then passed **99 of 99** on the shared working tree, which also held the uncommitted LE-275
changes.

Limits: a Player build and a device were not run. The learner is not told in the interface that a backup was loaded;
only the log says so.
Copies in `damaged-*` are never removed automatically.

### LE-518 null save files

A save file holding `null` is rejected with `InvalidSaveDataException` and stays unchanged on disk, and later saves are
refused, for
settings, personal vocabulary, the v1 profile and the skill profile. The v1 `ProfileRepository` write block is new.

Unity `7000.0.0b2` EditMode, 25 December 2026: the four `NullStored*` tests passed, then the full assembly passed **832
of 832**. The Editor
reported no compilation errors.

Limits: PlayMode, a Player build and a device were not run. Story progress, adventure progress and weekly review use the
same catch and
write block by code reading, but have no test with a `null` file.

### LE-274 small shared plots

67 cards in six A2 topics were rewritten on 25 December 2026. A script compared the topics with `HEAD`: exercise IDs,
answers, options,
lessons and stages are identical. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed;
`Test-ContentValidator.py` passed **49/49**, with two new plot fixtures.

Unity `7000.0.0b2` EditMode: **828 of 832** passed. The four failures are the `NullStored*` persistence tests recorded
earlier the same day;
this change does not touch persistence (LE-518).

Limits: PlayMode, screen captures, a Player build and a device were not run, since only scene texts changed. The
validator proves the
structure of a plot, not that it is interesting. The new content is accepted by the owner without review.

### JL-181 `a0.where-things` meaning hints

Replaced the first-letter hints in `a0.where-things.phone` and its review context with short Russian use hints that do
not
reveal the answer or its initial letters. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check`
passed;
`Test-ContentValidator.py` passed **47/47**. No `Начало ответа` hint remains in `Content/Units/a0.where-things.json`.
Unity EditMode
tests were not run; the content checks required for this task passed.

### JL-182 `a1.bus-stop` meaning hints

Replaced the 12 first-letter hints in `a1.bus-stop` and the 11 matching review-context hints with short Russian meaning
or use hints
that do not reveal the answer or its initial letters. `Build-Content.py`, `Validate-Content.py` and
`Build-Content.py --check`
passed; `Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in
`Content/Units/a1.bus-stop.json`.
Unity EditMode tests were not run; the content checks required for this task passed.

### JL-183 `a1.bus-vocabulary` meaning hints

Replaced the 16 first-letter hints in `a1.bus-vocabulary` and the 15 matching review-context hints with short Russian
meaning or use
hints that do not reveal the answer or its initial letters. `Build-Content.py`, `Validate-Content.py` and
`Build-Content.py --check`
passed; `Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in
`Content/Units/a1.bus-vocabulary.json`.
Unity EditMode tests were not run; the content checks required for this task passed.

### JL-184 `a1.classroom` meaning hints

Replaced 13 first-letter hints and 12 matching review-context hints with short Russian meaning or use hints that do not
reveal
the answer or its initial letters. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed;
`Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in `Content/Units/a1.classroom.json`.
Unity EditMode tests were not run; the content checks required for this task passed.

### JL-185 `a1.contact-details` meaning hints

Replaced 13 first-letter hints and 12 matching review-context hints with short Russian meaning or use hints that do not
reveal
the answer or its initial letters. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed;
`Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in `Content/Units/a1.contact-details.json`.
The inline count/length check did not run because PowerShell quoting stripped Python string quotes; the 25 changed hints
were
reviewed manually for the 90-character limit and content rules. Unity EditMode tests were not run because this was a
content-only task.

### JL-186 `a1.dates-and-days` meaning hints

Replaced 13 first-letter hints and 12 matching review-context hints with short Russian meaning or use hints that do not
reveal
the answer or its initial letters. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed;
`Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in
`Content/Units/a1.dates-and-days.json`. Unity EditMode tests were not run because this was a content-only task.

### JL-187 `a1.everyday-expressions` meaning hints

Replaced 15 first-letter hints and 14 matching review-context hints with short Russian meaning or use hints that do not
reveal
the answer or its initial letters. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed;
`Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in
`Content/Units/a1.everyday-expressions.json`. Unity EditMode tests were not run because this was a content-only task.

### JL-188 `a1.everyday-phrasal` meaning hints

Replaced 15 first-letter hints and 14 matching review-context hints with short Russian use or situation clues that do
not reveal
the answer or its initial letters. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed;
`Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in
`Content/Units/a1.everyday-phrasal.json`. Unity EditMode tests were not run because this was a content-only task.

### JL-189 `a1.everyday-words` verification attempt — incomplete

A targeted check confirmed the draft had 15 exercise hints and 14 review-context hints within 90 characters. Two
attempts to
complete the prefix check failed during command construction, before the assertion ran; the draft content edit was
reverted and
the task escalated to `Sonnet / Sol`. No content validators were run for JL-189.

### JL-190 `a1.family-people` meaning hints

Replaced 13 first-letter hints and 12 matching review-context hints with short Russian meaning or use clues that do not
reveal
the answer or its initial letters. All 25 hints are within 90 characters. `Build-Content.py`, `Validate-Content.py` and
`Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in
`Content/Units/a1.family-people.json`. Unity EditMode tests were not run because this was a content-only task.

### JL-191 `a1.food-shopping` meaning hints

Replaced 13 first-letter hints and 12 matching review-context hints with short Russian meaning or use clues that do not
reveal
the answer or its initial letters. All 25 hints are within 90 characters. `Build-Content.py`, `Validate-Content.py` and
`Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in
`Content/Units/a1.food-shopping.json`. Unity EditMode tests were not run because this was a content-only task.

### JL-192 `a1.getting-around` meaning hints

Replaced 15 first-letter hints and 14 matching review-context hints with short Russian meaning, use or grammar clues
that do not
reveal the answer or its initial letters. All 29 hints are within 90 characters. `Build-Content.py`,
`Validate-Content.py` and
`Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in
`Content/Units/a1.getting-around.json`. Unity EditMode tests were not run because this was a content-only task.

### JL-193 `a1.health-basics` meaning hints

Replaced 13 first-letter hints and 12 matching review-context hints with short Russian meaning, use or grammar clues
that do not
reveal the answer or its initial letters. All 25 hints are within 90 characters. `Build-Content.py`,
`Validate-Content.py` and
`Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in
`Content/Units/a1.health-basics.json`. Unity EditMode tests were not run because this was a content-only task.

### JL-194 `a1.home-essentials` meaning hints

Replaced 15 first-letter hints and 14 matching review-context hints with short Russian meaning or use clues that do not
reveal
the answer or its initial letters. All 29 hints are within 90 characters. `Build-Content.py`, `Validate-Content.py` and
`Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in
`Content/Units/a1.home-essentials.json`. Unity EditMode tests were not run because this was a content-only task.

### JL-195 `a1.introductions` meaning hints

Replaced 13 first-letter hints and 12 matching review-context hints with short Russian meaning or use clues that do not
reveal
the answer or its initial letters. All 25 hints are within 90 characters. `Build-Content.py`, `Validate-Content.py` and
`Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in
`Content/Units/a1.introductions.json`. Unity EditMode tests were not run because this was a content-only task.

### JL-196 `a1.meet-up` meaning hints

Replaced 13 first-letter hints and 12 matching review-context hints with short Russian meaning or use clues that do not
reveal
the answer or its initial letters. All 25 hints are within 90 characters. `Build-Content.py`, `Validate-Content.py` and
`Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in
`Content/Units/a1.meet-up.json`. Unity EditMode tests were not run because this was a content-only task.

### JL-197 `a1.numbers-money` meaning hints

Replaced 13 first-letter hints and 12 matching review-context hints with short Russian meaning, use or grammar clues
that do not
reveal the answer or its initial letters. All 25 hints are within 90 characters. `Build-Content.py`,
`Validate-Content.py` and
`Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in
`Content/Units/a1.numbers-money.json`. Unity EditMode tests were not run because this was a content-only task.

### JL-198 `a1.opening-hours` meaning hints

Replaced 13 first-letter hints and 12 matching review-context hints with short Russian meaning, use or time clues that
do not
reveal the answer or its initial letters. All 25 hints are within 90 characters. `Build-Content.py`,
`Validate-Content.py` and
`Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in
`Content/Units/a1.opening-hours.json`. Unity EditMode tests were not run because this was a content-only task.

### JL-199 `a1.ordering-food` meaning hints

Replaced 15 first-letter exercise hints and 14 matching review-context hints with short Russian meaning, use or grammar
clues that do
not reveal the answer or its initial letters. All 29 hints are within 90 characters. `Build-Content.py`,
`Validate-Content.py` and
`Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in
`Content/Units/a1.ordering-food.json`. Unity EditMode tests were not run because this was a content-only task.

### JL-202 `a1.room-viewing` meaning hints

Replaced 13 first-letter exercise hints and 12 matching review-context hints with short Russian meaning, use or grammar
clues that do
not reveal the answer or its initial letters. All 25 hints are within 90 characters (maximum 66). `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint remains in `Content/Units/a1.room-viewing.json`. Unity EditMode tests were not run because this was
a content-only task.

### JL-203 `a1.routines` meaning hints

Replaced 13 first-letter exercise hints and 12 matching review-context hints with short Russian meaning, use or grammar
clues that do
not reveal the answer or its initial letters. All 25 hints are within 90 characters (maximum 86). `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint remains in `Content/Units/a1.routines.json`. Unity EditMode tests were not run because this was a
content-only task.

### JL-204 `a1.services` meaning hints

Replaced 13 first-letter exercise hints and 12 matching review-context hints with short Russian meaning, use or grammar
clues that do
not reveal the answer or its initial letters. All 25 hints are within 90 characters (maximum 86). `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint remains in `Content/Units/a1.services.json`. Unity EditMode tests were not run because this was a
content-only task.

### JL-206 `a1.weather-clothes` meaning hints

Replaced 13 first-letter exercise hints and 12 matching review-context hints with short Russian meaning, use or grammar
clues that do
not reveal the answer or its initial letters. All 25 hints are within 90 characters. `Build-Content.py`,
`Validate-Content.py` and
`Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in
`Content/Units/a1.weather-clothes.json`. Unity EditMode tests were not run because this was a content-only task.

### JL-207 `a1.weekend-hobbies` meaning hints

Replaced 13 first-letter exercise hints and 12 matching review-context hints with short Russian meaning, use or grammar
clues that do
not reveal the answer or its initial letters. All 25 hints are within 90 characters. `Build-Content.py`,
`Validate-Content.py` and
`Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in
`Content/Units/a1.weekend-hobbies.json`. Unity EditMode tests were not run because this was a content-only task.

### JL-208 `a1.work-messages` meaning hints

Replaced 13 first-letter exercise hints and 12 matching review-context hints with short Russian meaning, use or grammar
clues that do
not reveal the answer or its initial letters. All 25 hints are within 90 characters. `Build-Content.py`,
`Validate-Content.py` and
`Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in
`Content/Units/a1.work-messages.json`. Unity EditMode tests were not run because this was a content-only task.

### JL-209 `a1.workplace` meaning hints

Replaced 13 first-letter exercise hints and 12 matching review-context hints with short Russian meaning, use or grammar
clues that do
not reveal the answer or its initial letters. All 25 hints are within 90 characters (maximum 77). `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint remains in `Content/Units/a1.workplace.json`. Unity EditMode tests were not run because this was a
content-only task.

### JL-211 `a2.choosing-flat` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian meaning, use or grammar
clues that do
not reveal the answer or its initial letters. All 50 hints are within 90 characters (maximum 71). `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint remains in `Content/Units/a2.choosing-flat.json`. Unity EditMode tests were not run because this
was a content-only task.

### JL-212 `a2.conversation` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian meaning, use or grammar
clues that do
not reveal the answer or its initial letters. All 50 hints are within 90 characters (maximum 76). `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint remains in `Content/Units/a2.conversation.json`. Unity EditMode tests were not run because this was
a content-only task.

### JL-213 `a2.delays-luggage` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian meaning, use or grammar
clues that do
not reveal the answer or its initial letters. All 50 hints are within 90 characters. `Build-Content.py`,
`Validate-Content.py` and
`Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in
`Content/Units/a2.delays-luggage.json`. Unity EditMode tests were not run because this was a content-only task.

### JL-214 `a2.delivery-update` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian meaning, use or grammar
clues that do
not reveal the answer or its initial letters. All 50 hints are within 90 characters (maximum 75). `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint
remains in `Content/Units/a2.delivery-update.json`. Unity EditMode tests were not run because this was a content-only
task.

### JL-215 `a2.during-outage` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian meaning, use or grammar
clues that do
not reveal the answer or its initial letters. A targeted check confirmed 25 exercises, 50 hints, no exact answer text,
and a maximum
length of 80 characters. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed;
`Test-ContentValidator.py`
passed **49/49**. No `Начало ответа` hint remains in `Content/Units/a2.during-outage.json`. Unity EditMode tests were
not run because
this was a content-only task.

### JL-216 `a2.everyday-expressions` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian meaning, use or grammar
clues that do
not reveal the answer or its initial letters. A targeted check confirmed 25 exercises, 50 hints, no exact answer text,
and a maximum
length of 68 characters. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed;
`Test-ContentValidator.py`
passed **49/49**. No `Начало ответа` hint remains in `Content/Units/a2.everyday-expressions.json`. Unity EditMode tests
were not run
because this was a content-only task.

### JL-217 `a2.everyday-phrasal` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian meaning, use or grammar
clues that do
not reveal the answer or its initial letters. A targeted check confirmed 25 exercises, 50 hints, no exact answer text,
and a maximum
length of 71 characters. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed;
`Test-ContentValidator.py`
passed **49/49**. No `Начало ответа` hint remains in `Content/Units/a2.everyday-phrasal.json`. Unity EditMode tests were
not run
because this was a content-only task.

### JL-218 `a2.everyday-words` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian meaning, use or grammar
clues that do
not reveal the answer or its initial letters. A targeted check confirmed 25 exercises, 50 hints, no exact answer text,
and a maximum
length of 74 characters. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed;
`Test-ContentValidator.py`
passed **49/49**. No `Начало ответа` hint remains in `Content/Units/a2.everyday-words.json`. Unity EditMode tests were
not run
because this was a content-only task.

### JL-219 `a2.experience` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian meaning, use or grammar
clues that do
not reveal the answer or its initial letters. A targeted check confirmed 25 exercises, 50 hints, no exact answer text,
and a maximum
length of 82 characters. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed;
`Test-ContentValidator.py`
passed **49/49**. No `Начало ответа` hint remains in `Content/Units/a2.experience.json`. Unity EditMode tests were not
run
because this was a content-only task.

### JL-220 `a2.forms-and-changes` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian meaning, use or grammar
clues that do
not reveal the answer or its initial letters. A targeted check confirmed 25 exercises, 50 hints, no exact answer text,
and a maximum
length of 79 characters. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed;
`Test-ContentValidator.py`
passed **49/49**. No `Начало ответа` hint remains in `Content/Units/a2.forms-and-changes.json`. Unity EditMode tests
were not run
because this was a content-only task.

### JL-221 `a2.health-advice` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian meaning, use or grammar
clues that do
not reveal the answer or its initial letters. A targeted check confirmed 25 exercises, 50 hints, no exact answer text,
no matching
first-three-letter answer prefixes and a maximum length of 73 characters. `Build-Content.py`, `Validate-Content.py` and
`Build-Content.py --check`
passed; `Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in
`Content/Units/a2.health-advice.json`. Unity EditMode tests were not run because this was a content-only task.

### JL-222 `a2.health-visit` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian meaning, use or grammar
clues that do
not reveal the answer or its initial letters. A targeted check confirmed 25 exercises, 50 hints, no exact answer text,
no matching
first-three-letter answer prefixes and a maximum length of 73 characters. `Build-Content.py`, `Validate-Content.py` and
`Build-Content.py --check`
passed; `Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in
`Content/Units/a2.health-visit.json`. Unity EditMode tests were not run because this was a content-only task.

### JL-223 `a2.invitations` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian meaning, use or
situation clues that do
not reveal the answer or its initial letters. A targeted check confirmed 25 exercises, 50 hints, no exact answers or
matching
first-three-letter answer prefixes and a maximum length of 75 characters. No `Начало ответа` hint remains in
`Content/Units/a2.invitations.json`. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-224 `a2.last-weekend` meaning hints

Replaced 24 first-letter exercise hints and 24 matching review-context hints with short Russian situation or use clues.
The remaining
`first-of-all` pair already used meaning-based hints. A targeted check confirmed 25 vocabulary exercises, 50 hint
values, no old
prefix, missing hint, exact answer or answer-prefix, and a maximum length of 75 characters. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint remains in `Content/Units/a2.last-weekend.json`. Unity EditMode tests were not run because this was
a content-only task.

### JL-225 `a2.packing` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian situation or grammar
clues that do
not reveal the answer or its initial letters. A targeted check confirmed 25 vocabulary exercises, 50 hint values, no old
prefix,
missing hint, exact answer or first-three-letter answer prefix, and a maximum length of 82 characters.
`Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint remains in `Content/Units/a2.packing.json`. Unity EditMode tests were not run because this was a
content-only task.

### JL-226 `a2.past-continuous` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian situation or grammar
clues that do
not reveal the answer or its initial letters. A targeted check confirmed 25 vocabulary exercises, 50 hint values, no old
prefix,
missing hint, exact answer or first-three-letter answer prefix, and a maximum length of 76 characters.
`Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint remains in `Content/Units/a2.past-continuous.json`. Unity EditMode tests were not run because this
was a content-only task.

### JL-227 `a2.past` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian situation or grammar
clues that do
not reveal the answer or its initial letters. A targeted check confirmed 25 vocabulary exercises, 50 hint values, no old
prefix,
missing hint, exact answer or first-three-letter answer prefix, and a maximum length of 85 characters.
`Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint remains in `Content/Units/a2.past.json`. Unity EditMode tests were not run because this was a
content-only task.

### JL-228 `a2.phrasal-morning` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian situation or grammar
clues that do
not reveal the answer or its initial letters. A targeted check confirmed 25 vocabulary exercises, 50 hint values, no old
prefix,
missing hint, exact answer or first-three-letter answer prefix, and a maximum length of 73 characters.
`Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint remains in `Content/Units/a2.phrasal-morning.json`. Unity EditMode tests were not run because this
was a content-only task.

### JL-229 `a2.plans` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian situation or grammar
clues that do
not reveal the answer or its initial letters. A targeted check confirmed 25 vocabulary exercises, 50 hint values, no old
prefix,
missing hint, exact answer or first-three-letter answer prefix, and a maximum length of 79 characters.
`Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint remains in `Content/Units/a2.plans.json`. Unity EditMode tests were not run because this was a
content-only task.

### JL-230 `a2.progress-update` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian situation or grammar
clues that do
not reveal the answer or its initial letters. A targeted check confirmed 25 vocabulary exercises, 50 hint values, no old
prefix,
missing hint, exact answer or first-three-letter answer prefix, and a maximum length of 67 characters. The first build
exposed
missing `vocabularyMeaning` fields from an incomplete patch; their original values were restored before the successful
final run.
`Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed
**49/49**. No
`Начало ответа` hint remains in `Content/Units/a2.progress-update.json`. Unity EditMode tests were not run because this
was a content-only task.

### JL-231 `a2.return-item` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian situation or grammar
clues that do
not reveal the answer or its initial letters. A targeted check confirmed 25 vocabulary exercises, 50 hint values, no old
prefix,
missing hint, exact answer or first-three-letter answer prefix, and a maximum length of 76 characters. Source comparison
confirmed
that only the target hint values changed in the unit. `Build-Content.py`, `Validate-Content.py` and
`Build-Content.py --check`
passed; `Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in
`Content/Units/a2.return-item.json`.
Unity EditMode tests were not run because this was a content-only task.

### JL-232 `a2.service-desk` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian situation or grammar
clues that do
not reveal the answer or its initial letters. A targeted check confirmed 25 vocabulary exercises, 50 hint values, no old
prefix,
missing hint, exact answer or first-three-letter answer prefix, and a maximum length of 76 characters.
`Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint
remains in `Content/Units/a2.service-desk.json`. Unity EditMode tests were not run because this was a content-only task.

### JL-233 `a2.technical-help` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian situation or grammar
clues that do
not reveal the answer or its initial letters. A targeted check confirmed 25 vocabulary exercises, 50 hint values, no old
prefix,
missing hint, exact answer, first-three-letter answer prefix or direct vocabulary meaning; all hints are within 90
characters (maximum 80). `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed;
`Test-ContentValidator.py`
passed **49/49**. No `Начало ответа` hint remains in `Content/Units/a2.technical-help.json`. Unity EditMode tests were
not run
because this was a content-only task.

### JL-234 `a2.travel-changes` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian situation or grammar
clues that do
not reveal the answer or its initial letters. A targeted check confirmed 25 vocabulary exercises and 50 hint values; no
old prefix
or hints over 90 characters remain. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed;
`Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in `Content/Units/a2.travel-changes.json`.
Unity EditMode tests were not run because this was a content-only task.

### JL-235 `a2.video-calls` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian situation or usage clues
that do
not reveal the answer or its initial letters. A targeted check confirmed 25 vocabulary exercises and 50 hint values,
with no old
prefix, missing hint, exact answer, first-three-letter answer prefix or direct vocabulary meaning; all hints are within
90 characters (maximum 82). `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed;
`Test-ContentValidator.py` passed **49/49**. No `Начало ответа` hint remains in `Content/Units/a2.video-calls.json`.
Unity EditMode tests were not run because this was
a content-only task.

### JL-236 `a2.word-choice` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian situation or usage clues
that do
not reveal the answer or its initial letters. A targeted check confirmed 25 vocabulary exercises and 50 hint values, no
old prefix,
exact answer, first-three-letter answer prefix or direct vocabulary meaning; all hints are within 90 characters (maximum
71).
`Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed
**49/49**. No
`Начало ответа` hint remains in `Content/Units/a2.word-choice.json`. Unity EditMode tests were not run because this was
a content-only
task.

### JL-237 `a2.word-use` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian situation or usage clues
that do
not reveal the answer or its initial letters. A targeted check confirmed 25 vocabulary exercises and 50 hint values, no
old prefix,
exact answer, first-three-letter answer prefix or direct vocabulary meaning; all hints are within 90 characters (maximum
87).
`Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed
**49/49**. No
`Начало ответа` hint remains in `Content/Units/a2.word-use.json`. Unity EditMode tests were not run because this was a
content-only
task.

### JL-238 `b1.clarify-requirements` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian situation or usage clues
that do
not reveal the answer or its initial letters. A targeted check confirmed 34 vocabulary exercises and 68 hint values, no
old prefix,
exact answer, first-three-letter answer prefix or direct vocabulary meaning; all hints are within 90 characters (maximum
87).
`Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed
**49/49**. No
`Начало ответа` hint remains in `Content/Units/b1.clarify-requirements.json`. Unity EditMode tests were not run because
this was a content-only
task.

### JL-239 `b1.collocations` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian situation or usage clues
that do
not reveal the answer or its initial letters. A targeted check confirmed 34 vocabulary exercises and 68 hint values, no
old prefix,
exact answer, first-three-letter answer prefix or direct vocabulary meaning; all hints are within 90 characters (maximum
81).
`Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed
**49/49**. No
`Начало ответа` hint remains in `Content/Units/b1.collocations.json`. Unity EditMode tests were not run because this was
a content-only
task.

### JL-240 `b1.conditions` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian situation or usage clues
that do
not reveal the answer or its initial letters. A targeted check confirmed 34 vocabulary exercises and 68 hint values, no
old prefix,
exact answer, first-three-letter answer prefix or direct vocabulary meaning; all hints are within 90 characters (maximum
83).
`Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed
**49/49**. No
`Начало ответа` hint remains in `Content/Units/b1.conditions.json`. Unity EditMode tests were not run because this was a
content-only
task.

### JL-241 `b1.cv-profile` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian situation or usage clues
that do
not reveal the answer or its initial letters. A targeted check confirmed 34 vocabulary exercises and 68 hint values, no
old prefix,
exact answer, first-three-letter answer prefix or direct vocabulary meaning; all hints are within 90 characters (maximum
84).
`Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed
**49/49**. No
`Начало ответа` hint remains in `Content/Units/b1.cv-profile.json`. Unity EditMode tests were not run because this was a
content-only
task.

### JL-242 `b1.daily-standup` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian situation or usage clues
that do
not reveal the answer or its initial letters. A targeted check confirmed 34 vocabulary exercises and 68 hint values, no
old prefix,
exact answer, first-three-letter answer prefix or direct vocabulary meaning; all hints are within 90 characters (maximum
84).
`Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed
**49/49**. No
`Начало ответа` hint remains in `Content/Units/b1.daily-standup.json`. Unity EditMode tests were not run because this
was a content-only
task.

### JL-243 `b1.disagree-politely` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian situation or usage clues
that do
not reveal the answer or its initial letters. A targeted check confirmed 34 vocabulary exercises and 68 hint values, no
old prefix,
exact answer, first-three-letter answer prefix or direct vocabulary meaning; all hints are within 90 characters (maximum
76).
`Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed
**49/49**. No
`Начало ответа` hint remains in `Content/Units/b1.disagree-politely.json`. Unity EditMode tests were not run because
this was a content-only
task.

### JL-244 `b1.duration` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian situation or usage clues
that do
not reveal the answer or its initial letters. A targeted check confirmed 34 vocabulary exercises and 68 hint values, no
old prefix,
exact answer, first-three-letter answer prefix or direct vocabulary meaning; all hints are within 90 characters (maximum
76).
`Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed
**49/49**. No
`Начало ответа` hint remains in `Content/Units/b1.duration.json`. Unity EditMode tests were not run because this was a
content-only
task.

### JL-246 `b1.everyday-phrasal` meaning hints

Replaced 39 first-letter exercise hints and 39 matching review-context hints with short Russian situation or usage clues
that do not
reveal the answer or its initial letters. A targeted file search found no old prefix or hint over 90 characters;
`git diff --numstat`
confirmed 78 hint-line replacements, and manual review found no answer or initial-letter cues. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint remains in `Content/Units/b1.everyday-phrasal.json`. Unity EditMode tests were not run because this
was a content-only
task.

### JL-247 `b1.everyday-words` meaning hints

Replaced 39 first-letter exercise hints and 39 matching review-context hints with short Russian meaning, use or grammar
clues that do
not reveal the answer or its initial letters. The diff confirms exactly 78 hint-line replacements; no old prefix
remains, no hint is
over 90 characters, and manual review found no answer or initial-letter cues. `Build-Content.py`, `Validate-Content.py`
and
`Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode tests were not run
because this was a
content-only task.

### JL-249 `b1.express-concerns` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian situation or usage clues
that do not
reveal the answer or its initial letters. A targeted check confirmed 34 vocabulary exercises and 68 hints, no old
prefix, exact answer,
first-three-letter answer prefix or exact `vocabularyMeaning`; all hints are within 90 characters (maximum 90).
`Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint remains in `Content/Units/b1.express-concerns.json`. Unity EditMode tests were not run because this
was a content-only
task.

### JL-250 `b1.household-repair` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or grammar
clues that do
not reveal the answer or its initial letters. A targeted check confirmed 34 vocabulary exercises and 68 hints, no old
prefix, exact answer,
first-three-letter answer prefix or direct vocabulary meaning; all hints are within 90 characters (maximum 87).
`Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint remains in `Content/Units/b1.household-repair.json`. Unity EditMode tests were not run because this
was a
content-only task.

### JL-251 `b1.learning-progress` meaning hints

Replaced 10 first-letter exercise hints and 10 matching review-context hints with short Russian meaning, use or grammar
clues that do not
reveal the answer or its initial letters. A targeted check confirmed 10 vocabulary exercises and 20 hints, no old
prefix, exact answer,
first-three-letter answer prefix or direct vocabulary meaning; all hints are within 90 characters (maximum 84).
`Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint remains in `Content/Units/b1.learning-progress.json`. Unity EditMode tests were not run because
this was a content-only task.

### JL-252 `b1.meet-new-people` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or grammar
clues that do not
reveal the answer or its initial letters. A targeted review confirmed exactly 68 hint-line replacements, no old prefix,
answer,
first-three-letter cue or direct vocabulary meaning, and all hints within 90 characters. `Build-Content.py` and
`Validate-Content.py`
passed; `Build-Content.py --check` confirmed `Curriculum.json` is up to date; `Test-ContentValidator.py` passed
**49/49**. No
`Начало ответа` hint remains in `Content/Units/b1.meet-new-people.json`. Unity EditMode tests were not run because this
was a content-only
task.

### JL-254 `b1.messages` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or grammar
clues that do not
reveal the answer or its initial letters. A targeted check confirmed 34 vocabulary exercises and 68 hints, no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 83).
`Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint
remains in `Content/Units/b1.messages.json`. Unity EditMode tests were not run because this was a content-only task.

### JL-255 `b1.negotiate-deadline` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or grammar
clues that do not
reveal the answer or its initial letters. A targeted check confirmed 34 vocabulary exercises and 68 hints, no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 81).
`Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint
remains in `Content/Units/b1.negotiate-deadline.json`. Unity EditMode tests were not run because this was a content-only
task.

### JL-256 `b1.neighbour-project` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or grammar
clues that do not
reveal the answer or its initial letters. A targeted check confirmed 34 vocabulary exercises and 68 hints, no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 73).
`Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint
remains in `Content/Units/b1.neighbour-project.json`. Unity EditMode tests were not run because this was a content-only
task.

### JL-257 `b1.neighbour-surprise-day` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or grammar
clues that do not
reveal the answer or its initial letters. A targeted check confirmed 34 vocabulary exercises and 68 hints, no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 83).
`Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint
remains in `Content/Units/b1.neighbour-surprise-day.json`. Unity EditMode tests were not run because this was a
content-only task.

### JL-258 `b1.phrasal-actions` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or grammar
clues that do not
reveal the answer or its initial letters. A targeted check confirmed 34 vocabulary exercises and 68 hints, no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 83).
`Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint
remains in `Content/Units/b1.phrasal-actions.json`. Unity EditMode tests were not run because this was a content-only
task.

### JL-259 `b1.phrasal-arrangements` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or grammar
clues that do not
reveal the answer or its initial letters. A targeted review confirmed 34 vocabulary exercises and 68 hints within 90
characters, with no
old prefix; `git grep` found no `Начало ответа` in `Content/Units/b1.phrasal-arrangements.json`. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-260 `b1.phrasal-work` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or grammar
clues that do not
reveal the answer or its initial letters. A targeted check confirmed 34 vocabulary exercises and 68 hints, no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 86).
`Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-261 `b1.project-brief` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or grammar
clues that do not
reveal the answer or its initial letters. A targeted check confirmed 34 vocabulary exercises and 68 hints, no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 80).
`Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-263 `b1.reported-update` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or grammar
clues that do not
reveal the answer or its initial letters. A targeted check confirmed 34 vocabulary exercises and 68 hints, no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 67).
`Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-264 `b1.return-refund` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or
situation clues that do not
reveal the answer or its initial letters. A targeted check confirmed 34 vocabulary exercises and 68 hints, no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 73).
`Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-265 `b1.share-experience` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or
situation clues that do not
reveal the answer or its initial letters. A targeted check confirmed 34 vocabulary exercises and 68 hints, no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 72).
`Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-266 `b1.share-opinion` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or
situation clues that do not
reveal the answer or its initial letters. A targeted check confirmed 34 vocabulary exercises and 68 hints, no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 82).
`Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-267 `b1.support-a-point` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or
situation clues that do not
reveal the answer or its initial letters. A targeted check confirmed 34 vocabulary exercises and 68 hints, no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 70).
`Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-268 `b1.travel-repair` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or
situation clues that do not
reveal the answer or its initial letters. A targeted comparison confirmed only hints changed; all 68 hints have no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; the maximum length is 82 characters. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-269 `b1.troubleshooting` meaning hints

Replaced 10 first-letter exercise hints and 10 matching review-context hints with short Russian meaning, use or
situation clues that do not
reveal the answer or its initial letters. A targeted comparison confirmed only hints changed; all 20 hints have no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; the maximum length is 84 characters. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-271 `b1.video-support` meaning hints

Replaced 10 first-letter exercise hints and 10 matching review-context hints with short Russian meaning, use or
situation clues that do not
reveal the answer or its initial letters. A targeted comparison confirmed only hints changed; all 20 hints have no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; the maximum length is 89 characters. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-272 `b1.word-deadlines` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or
situation clues that do not
reveal the answer or its initial letters. A targeted comparison confirmed only hints changed; all 68 hints have no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; the maximum length is 78 characters. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-273 `b1.work-experience` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or
situation clues that do not
reveal the answer or its initial letters. A targeted comparison confirmed only hints changed; all 68 hints have no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; the maximum length is 71 characters. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-274 `b1.work-requirements` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or
situation clues that do not
reveal the answer or its initial letters. A targeted comparison confirmed only hints changed; all 68 hints have no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; the maximum length is 77 characters. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-275 `b2.architecture-options` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or
situation clues that do not
reveal the answer or its initial letters. A targeted comparison confirmed only hints changed; all 68 hints have no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; the maximum length is 83 characters. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-276 `b2.bug-report` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or
situation clues that do not
reveal the answer or its initial letters. A targeted comparison confirmed only hints changed; all 68 hints have no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; the maximum length is 85 characters. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-277 `b2.code-review-feedback` meaning hints — escalated

Two targeted acceptance-check runs stopped at separate 91-character hints (`follow-up-change`, then `edge-case`), above
the 90-character
limit. Draft edits were reverted and `Content/Units/b2.code-review-feedback.json` is unchanged. No content build,
validation, catalog check or
content tests were run. The task was escalated to `Sonnet / Sol`; no pass is claimed.

### JL-278 `b2.decisions` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or
situation clues that do not
reveal the answer or its initial letters. A targeted comparison confirmed only hints changed; all 68 hints have no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; the maximum length is 90 characters. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-279 `b2.disagree-with-evidence` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or
situation clues that do not
reveal the answer or its initial letters. A targeted comparison confirmed only hints changed; all 68 hints have no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; the maximum length is 80 characters. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-280 `b2.everyday-expressions` meaning hints

Replaced 39 first-letter exercise hints and 39 matching review-context hints with short Russian meaning, use or
situation clues that do not
reveal the answer or its initial letters. A targeted comparison confirmed only hints changed; all 78 hints have no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; the maximum length is 78 characters. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-281 `b2.everyday-phrasal` meaning hints — escalated to Opus/Astra

A draft replaced 39 exercise hints and 39 matching review-context hints. The diff contained only those 78 hint fields;
an independent scan
found no hint over 90 characters. `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and
`Test-ContentValidator.py` (**49/49**) passed on the draft. Two separate targeted Python audits failed during PowerShell
argument
parsing before their assertions ran, so the exact count and answer/meaning-leak predicates remain unverified. The draft
was reverted and
`Curriculum.json` rebuilt from the unchanged content source. `JL-281` remained open and was escalated to `Sonnet / Sol`
at that time.

A later Sonnet attempt on 28 December 2026 found two answer-prefix leaks by manual review: `feedback` contains `bac`
from `hold back`, and
`Again` exposes a word in `set off again`. After the second finding, all 78 source-hint edits were reverted and the task
was raised to
`Opus / Astra`. No targeted audit, build or validation ran on that draft. After rollback, `Build-Content.py --check`,
`Validate-Content.py` and `Test-ContentValidator.py` (**49/49**) passed on the restored project. `JL-281` remains open.

### JL-282 `b2.everyday-words` meaning hints

Replaced 39 first-letter exercise hints and 39 matching review-context hints with short Russian meaning, use or
situation clues that do not
reveal the answer or its initial letters. A targeted comparison confirmed only hints changed; all 78 hints have no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; the maximum length is 59 characters. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-283 `b2.evidence` meaning hints

A draft replaced 34 exercise hints and 34 matching review-context hints. The targeted audit confirmed 68 hints, a
maximum length of 69
characters, no old prefixes or answer/meaning leaks, and no non-hint changes. `Build-Content.py`, `Validate-Content.py`,
`Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed on that hint-only draft. During two
subsequent attempts to
correct adjacent copy, the build rejected changing a vocabulary answer away from `vocabularyTerm` and then rejected a
context without
exactly one `___`. All draft edits were reverted; `Build-Content.py` passed on the restored source and confirmed
`Curriculum.json` is up to
date. `JL-283` remained open and was escalated to `Sonnet / Sol` at that time.

Current source verification, 28 December 2026: a targeted audit confirmed 34 vocabulary exercises with 34 matching
review-context hints (68 total), maximum length 69 characters, no stale prefixes, full answers, first-three-letter
answer prefixes or exact `vocabularyMeaning`
leaks, and one correct option in each choice exercise. `Build-Content.py --check` reported `Curriculum.json` up to date;
`Validate-Content.py` passed; `Test-ContentValidator.py` passed **49/49**. No content source changes were needed; JL-283
is closed as an
already-present implementation.

### JL-284 `b2.follow-complex-instructions` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning or use clues
that do not
reveal the answer or its initial letters. A targeted comparison confirmed only hints changed; all 68 hints have no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; the maximum length is 63 characters. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-285 `b2.hypotheses` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning or use clues
that do not reveal
the answer or its initial letters. A targeted comparison confirmed only hints changed; all 68 have no old prefix, exact
answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; the maximum length is 68 characters. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-286 `b2.idioms` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning, use or
situation clues that do not
reveal the answer or its initial letters. A targeted comparison confirmed only hints changed; all 68 hints have no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; the maximum length is 72 characters. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-287 `b2.lunch-space` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning or situation
clues that do not
reveal the answer or its initial letters. A targeted comparison confirmed only hints changed; all 68 hints have no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; the maximum length is 70 characters. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-288 `b2.meeting-actions` meaning hints

Replaced 10 first-letter exercise hints and 10 matching review-context hints with short Russian meaning or use clues. A
targeted audit
confirmed the 20 hints match their review pairs, contain no old prefix, answer, first-three-letter answer prefix or
exact
`vocabularyMeaning`, and are within 90 characters (maximum 73). Comparison with `HEAD` confirmed only those 20 `hint`
fields changed.
`Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests
passed. Unity EditMode
tests were not run because this was a content-only task.

### JL-289 `b2.meeting-follow-up` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning or situation
clues that do not
reveal the answer or its initial letters. A targeted comparison confirmed only hints changed; all 68 hints have no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; the maximum length is 80 characters. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-290 `b2.negotiate-compromise` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning or situation
clues that do not
reveal the answer or its initial letters. A targeted comparison confirmed only hints changed; all 68 hints have no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; the maximum length is 67 characters. The first audit
invocation failed during
PowerShell argument parsing before its assertions ran; the PowerShell-safe rerun passed. `Build-Content.py`,
`Validate-Content.py` and
`Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode tests were not run
because this was a content-only task.

### JL-291 `b2.negotiation` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning or use clues. A
targeted audit
confirmed all 68 hints match their review pairs, contain no old prefix, answer, first-three-letter answer prefix or
exact
`vocabularyMeaning`, and are within 90 characters (maximum 75). Comparison against `HEAD` confirmed only those hint
fields changed.
`Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed
**49/49**. Unity EditMode
tests were not run because this was a content-only task.

### JL-292 `b2.phrasal-followup` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning or situation
clues that do not
reveal the answer or its initial letters. A targeted comparison confirmed only hints changed; all 68 hints have no old
prefix, exact answer,
first-three-letter answer prefix or direct `vocabularyMeaning`; the maximum length is 78 characters. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were
not run because this was a content-only task.

### JL-293 `b2.presentation-brief` meaning hints

Replaced 10 first-letter exercise hints and 10 matching review-context hints with short Russian meaning or situation
clues that do not
reveal the answer or its initial letters. A targeted comparison confirmed only hints changed; all 20 hints match their
review pairs, have
no old prefix, exact answer, first-three-letter answer prefix or direct `vocabularyMeaning`, and are within 90
characters (maximum 64).
The first audit invocation failed during PowerShell argument parsing before assertions; the PowerShell-safe rerun
passed. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were not run
because this was a content-only task.

### JL-294 `b2.professional-correspondence` meaning hints

Replaced 10 first-letter exercise hints and 10 matching review-context hints with short Russian meaning or situation
clues that do not
reveal the answer or its initial letters. A targeted comparison confirmed only hints changed; all 20 hints match their
review pairs, have
no old prefix, exact answer, first-three-letter answer prefix or direct `vocabularyMeaning`, and are within 90
characters (maximum 72).
The first audit invocation failed during PowerShell argument parsing before assertions; the PowerShell-safe rerun
passed. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were not run
because this was a content-only task.

### JL-295 `b2.project-risk` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning or situation
clues that do not
reveal the answer or its initial letters. A targeted comparison confirmed only hints changed; all 68 hints match their
review pairs, have
no old prefix, exact answer, first-three-letter answer prefix or direct `vocabularyMeaning`, and are within 90
characters (maximum 71).
The first audit invocation failed during PowerShell argument parsing before assertions; the PowerShell-safe rerun
passed. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were not run
because this was a content-only task.

### JL-296 `b2.proverbs` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning or situation
clues that do not
reveal the answer or its initial letters. A targeted comparison confirmed only hints changed; all 68 hints match their
review pairs, have
no old prefix, exact answer, first-three-letter answer prefix or direct `vocabularyMeaning`, and are within 90
characters (maximum 70).
The first audit invocation failed during PowerShell argument parsing before assertions; the PowerShell-safe rerun
passed. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were not run
because this was a content-only task.

### JL-297 `b2.reporting` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning or situation
clues that do not
reveal the answer or its initial letters. The targeted audit confirmed all 68 hints match their review pairs, contain no
answer, first-three-letter
answer prefix or direct `vocabularyMeaning`, and are within 90 characters (maximum 74); each choice exercise has exactly
one correct option.
The first audit invocation lost Python path quoting in PowerShell before its assertions; the PowerShell here-string
rerun passed. Also corrected
the review example for `bring someone up to speed` so its blank and sentence are grammatical. `Build-Content.py`,
`Validate-Content.py` and
`Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode tests were not run
because this was a content-only task.

### JL-298 `b2.summarize-discussion` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning or situation
clues that do not
reveal the answer or its initial letters. The targeted audit confirmed all 68 hints match their review pairs, contain no
answer, first-three-letter
answer prefix or direct `vocabularyMeaning`, and are within 90 characters (maximum 68); each choice exercise has exactly
one correct option.
`Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed
**49/49**. Unity EditMode tests were not run
because this was a content-only task.

### JL-299 `b2.weigh-trade-offs` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning or use clues.
The targeted audit confirmed all 68 hints match their review pairs, contain no answer, first-three-letter answer prefix
or direct `vocabularyMeaning`, and are within 90 characters (maximum 72); each choice exercise has exactly one correct
option. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py`
passed **49/49**. Unity EditMode tests were not run because this was a content-only task.

### JL-301 `b2.write-clear-email` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning or use clues.
The targeted audit confirmed all 68 hints match their review pairs, contain no answer, first-three-letter answer prefix
or direct `vocabularyMeaning`, and are within 90 characters (maximum 70); each choice exercise has exactly one correct
option. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py`
passed **49/49**. Unity EditMode tests were not run because this was a content-only task.

### JL-302 `b2.write-procedure` meaning hints

Replaced 34 first-letter exercise hints and 34 matching review-context hints with short Russian meaning or use clues.
The targeted audit confirmed all 68 hints match their review pairs, contain no answer, first-three-letter answer prefix
or direct `vocabularyMeaning`, and are within 90 characters (maximum 78); each choice exercise has exactly one correct
option. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py`
passed **49/49**. Unity EditMode tests were not run because this was a content-only task.

### JL-303 `c1.everyday-expressions` meaning hints

Replaced five first-letter exercise hints and five matching review-context hints with short Russian meaning or use
clues. The targeted audit confirmed all 10 hints match their review pairs, contain no answer, first-three-letter answer
prefix or direct `vocabularyMeaning`, and are within 90 characters (maximum 62). `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were not run because this was a content-only task.

### JL-304 `c1.everyday-phrasal` meaning hints

Replaced five first-letter exercise hints and five matching review-context hints with short Russian meaning or use
clues. The targeted audit confirmed all 10 hints match their review pairs, contain no answer, first-three-letter answer
prefix or direct `vocabularyMeaning`, and are within 90 characters (maximum 77). `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were not run because this was a content-only task.

### JL-305 `c1.everyday-words` meaning hints

Replaced five first-letter exercise hints and five matching review-context hints with short Russian meaning or use
clues. The targeted audit confirmed all 10 hints match their review pairs, contain no answer, first-three-letter answer
prefix or exact `vocabularyMeaning`, and are within 90 characters (maximum 69). `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were not run because this was a content-only task.

### JL-189 `a1.everyday-words` meaning hints

Replaced 15 first-letter exercise hints and 14 matching review-context hints with short Russian meaning or grammar
clues. The targeted audit confirmed all 14 review hints match their exercise hints; all 29 hints contain no answer,
first-three-letter answer prefix or exact vocabulary meaning and are within 90 characters (maximum 80). Each choice
exercise has exactly one correct option. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check`
passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode tests were not run because this was a content-only
task.

### JL-200 `a1.public-transport-actions` meaning hints

Replaced 15 first-letter exercise hints and 14 matching review-context hints with short Russian meaning, use or grammar
clues. The targeted audit confirmed all 14 review hints match their exercise hints; all 29 hints contain no answer,
first-three-letter answer prefix or exact vocabulary meaning and are within 90 characters (maximum 76). Each choice
exercise has exactly one correct option, and no first-letter hint remains in the unit. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were not run because this was a content-only task.

### JL-205 `a1.shop-size` meaning hints

Replaced 13 first-letter exercise hints and 12 matching review-context hints with short Russian meaning, use or grammar
clues. The targeted audit confirmed all 12 review hints match their exercise hints; all 25 hints contain no answer,
first-three-letter answer prefix or exact vocabulary meaning and are within 90 characters (maximum 83). Each choice
exercise has exactly one correct option, and no first-letter hint remains in the unit. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode
tests were not run because this was a content-only task.

### JL-210 `a2.change-booking` meaning hints

Replaced 25 first-letter exercise hints and 25 matching review-context hints with short Russian meaning, use or grammar
clues. The targeted audit confirmed all 50 hints match their review pairs, contain no answer, first-three-letter answer
prefix or exact `vocabularyMeaning`, and are within 90 characters (maximum 87). Each choice exercise has exactly one
correct option, and no first-letter hint remains in the unit. `Build-Content.py`, `Validate-Content.py` and
`Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode tests were not run
because this was a content-only task.

### JL-245 `b1.everyday-expressions` meaning hints

Replaced 39 first-letter exercise hints and 39 matching review-context hints with short Russian meaning, use or grammar
clues. The targeted audit confirmed all 78 hints match their review pairs, contain no answer, first-three-letter answer
prefix or exact `vocabularyMeaning`, and are within 90 characters (maximum 87). Each choice exercise has exactly one
correct option, and no first-letter hint remains in the unit. `Build-Content.py`, `Validate-Content.py` and
`Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. Unity EditMode tests were not run
because this was a content-only task.

### JL-201 `a1.question-words` meaning hints

Replaced 13 first-letter exercise hints and 12 matching review-context hints with short Russian meaning, use or grammar
clues that do
not reveal the answer or its initial letters. All 25 hints are within 90 characters (maximum 82). `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed; `Test-ContentValidator.py` passed **49/49**. No
`Начало ответа` hint remains in `Content/Units/a1.question-words.json`. Unity EditMode tests were not run because this
was a content-only task.

### JL-180 `a0.numbers` meaning hints

Replaced the first-letter hints in `a0.numbers.two` and its review context with short Russian meaning hints that do not
reveal
the answer or its initial letters. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed;
`Test-ContentValidator.py` passed **47/47**. No `Начало ответа` hint remains in `Content/Units/a0.numbers.json`. Unity
EditMode
tests were not run; the content checks required for this task passed.

### JL-179 `a0.my-name` meaning hints

Replaced the first-letter hints in `a0.my-name.name` and its review context with short Russian use hints that do not
reveal
the answer or its initial letters. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed;
`Test-ContentValidator.py` passed **47/47**. No `Начало ответа` hint remains in `Content/Units/a0.my-name.json`. Unity
EditMode
tests were not run; the content checks required for this task passed.

### JL-178 `a0.hello` meaning hints

Replaced the first-letter hints in `a0.hello.hello` and its review context with short Russian use hints that do not
reveal
the answer or its initial letters. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed;
`Test-ContentValidator.py` passed **47/47**. No `Начало ответа` hint remains in `Content/Units/a0.hello.json`. Unity
EditMode
tests were not run; the content checks required for this task passed.

### JL-177 `a0.family` meaning hints

Replaced the first-letter hints in `a0.family.my-family` and its review context with short Russian meaning hints that do
not
reveal the answer or its initial letters. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check`
passed;
`Test-ContentValidator.py` passed **47/47**. No `Начало ответа` hint remains in `Content/Units/a0.family.json`. Unity
EditMode
tests were not run; all checks required for this content task passed.

### JL-176 `a0.days` meaning hints

Replaced the first-letter hints in `a0.days.monday` and its review context with short Russian meaning hints that do not
reveal
the answer or its initial letters. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed;
`Test-ContentValidator.py` passed **47/47**. No `Начало ответа` hint remains in `Content/Units/a0.days.json`. Unity
EditMode
tests were not run; all checks required for this content task passed.

### JL-175 `a0.coffee` meaning hints

Replaced the first-letter hints in `a0.coffee.coffee` and its review context with short Russian use hints that do not
reveal
the answer or its initial letters. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed;
`Test-ContentValidator.py` passed **47/47**. `git grep -c "Начало ответа" -- Content/Units/a0.coffee.json` found no
matches (exit 1 is the expected Git result for no matches). Unity EditMode content tests were not run; this card's
required
content checks passed, and Junie Lite does not run Unity Editor.

### Station Aurora pilot adventure

Covers LE-475, LE-477, LE-478, LE-480, LE-481, LE-482 and LE-484 on 25 December 2026, Unity `7000.0.0b2` in the open
Editor.

- `AdventureSessionTests` cover the graph checks, the four task formats, branches, saved progress and refused writes.
  `AdventurePlayModeTests` open the season from Practice and play its scenes in the real scene flow.
- EditMode passed **788/788**. PlayMode passed **96/96**. An earlier run was 95/96: `VisibleFocusPlayModeTests` measured
  a
  2 px border in a 600x720 Game view that a cancelled capture had left behind; the test now sets 1280x720 itself. Three
  story lines were
  corrected after these runs; the adventure tests and the validators passed again on the final text.
- `ScreenCapturePlayModeTests` passed with no finding at 600x720, 960x540 and 1280x720 in every style, with the new
  adventure screens.
  Earlier runs the same day failed and led to fixes: time buttons on Today, the size of plot choice buttons, and
  Settings pushed off the
  menu by a long story at 960x540. A sample of the 600x720 and 960x540 captures was viewed.
- `Validate-Content.py` passed with six adventure episodes; `Test-ContentValidator.py` passed 47 tests.

Limits: no native speaker reviewed the English and no learner played the season, so whether the plot is interesting is
not known (LE-483). No Player build, device, touch or audio check. The validator proves the episode structure, not the
quality of the story.

### LE-476 One companion with stories

`CompanionChatterTests` check the length of the lines, the number of plain stories per host and the rule that a line
never gives
away the answer. The test runs are the same as in "Station Aurora pilot adventure" above.

Limits: stories outside the sourced LE-505 batches were written from memory and remain unchecked. Nobody but the author
judged the tone.

LE-505 batch 1 checked `talkFoxStory0` through `talkFoxStory9` against the sources
in [COMPANION_FACTS.md](COMPANION_FACTS.md).
`python Tools/Validate-Content.py` and `git diff --check` passed. Unity Play and test runners were not started under the
testing pause.

LE-505 batch 2 checked `talkFoxStory10` through `talkFoxStory23` against the sources in
[COMPANION_FACTS.md](COMPANION_FACTS.md); `talkFoxStory20` is a fictional personal vignette rather than a factual
claim. Several overstatements were narrowed or replaced, including the otter-rest, dolphin-whistle, butterfly host-plant,
owl-eye, bee-dance, swift-flight, hummingbird-flight and squirrel-cache lines. `python Tools/Validate-Content.py` passed;
`python Tools/Test-ContentValidator.py` passed **54/54**; `python -m json.tool` accepted `UIStrings.json`; and
`git diff --check` passed. Unity compilation and Play were not run for this localization-only batch. The remaining seven
original host sets (168 standalone stories) are still unaudited, so LE-505 remains open.

### LE-238 Consistent navigation

Four new cases in `MainNavigationPlayModeTests` cover, for all five Practice tools, the marked section, visible tabs,
Back,
Escape, and Settings or a tab opened from the tool; leaving an open story by a tab; placement state across Settings and
its
step back; and a dictionary lesson with Settings and the My Words form. Unity `7000.0.0b2` compiled without errors.
EditMode
passed **743/743** before a last UXML/USS-only correction; PlayMode passed **94/94** after it. `Validate-Content.py` and
`Build-Content.py --check` passed.

`ScreenCapturePlayModeTests` first found that a button with a child icon does not measure its text, so the arrow is now
the
button background. After the fix it passed at 600x720 and 960x540. At 1280x720 it still fails with eight findings, all
for the
Today fox button and all part of open LE-475. A sample of the captures was viewed.

Limits: closing an open dropdown by Escape before its screen is written but not tested. No Player build, device check or
manual live Play.

### JL-163 `JsonLocalizationProvider` tests — Unity verification pending

Added EditMode tests for retrieved text with and without format arguments, missing keys, the supported `ru` locale and
the unsupported-locale refusal. Runtime code was unchanged. Unity compilation and the focused EditMode run were not
performed because Junie Lite does not run Unity Editor; the task is escalated to `Sonnet / Sol`. `git diff --check`
passed;
Git printed only line-ending conversion warnings. No Unity pass is claimed.

### JL-164 `PersonalVocabularyImportBackupRepository` tests — Unity verification pending

Added EditMode tests for null store and snapshot refusals, a detached verified backup, and a mismatched read-back
refusal.
Runtime code was unchanged. Unity compilation and the focused EditMode run were not performed because Junie Lite does
not
run Unity Editor; the task is escalated to `Sonnet / Sol`. `git diff --check` passed; Git printed only line-ending
conversion warnings. No Unity pass is claimed.

### JL-165 `PersonalVocabularyRepository` tests — Unity verification pending

Added EditMode tests for a null store, a stored JSON `null` that remains unchanged and blocks subsequent writes, and a
null
save snapshot. Existing tests also cover the missing-slot round trip and preservation of an unsupported-version save.
Runtime code was unchanged. Unity compilation and the focused EditMode run were not performed because Junie Lite does
not
run Unity Editor; the task is escalated to `Sonnet / Sol`. `git diff --check` passed with a line-ending conversion
warning.
No Unity pass is claimed.

### JL-166 `PersonalVocabularyTransferCodec` tests — Unity verification pending

Added direct EditMode tests for the `Serialize(null)` parameter refusal and `VocabulariesMatch` on equivalent, differing
and
null vocabulary snapshots. Runtime code was unchanged. Unity compilation and the focused EditMode run were not performed
because Junie Lite does not run Unity Editor; the task is escalated to `Sonnet / Sol`. `git diff --check` passed; Git
warned
that `docs/TASKS.md` LF line endings will be converted to CRLF. No Unity pass is claimed.

### JL-167 `ProfileRepository` tests — Unity verification pending

Added EditMode tests that reject a stored JSON `null` profile while preserving its original contents, and reject
discarding
when no checkpoint is unavailable without creating a save. Existing tests cover invalid profile data, blocked writes
while
a checkpoint is unavailable, and successful explicit discard. Runtime code was unchanged by this task; Unity compilation
and the focused `SessionCheckpointTests` run were not performed because Junie Lite does not run Unity Editor. The task
is
escalated to `Sonnet / Sol`; no Unity pass is claimed.

### JL-168 `ProfileDocument` tests — Unity verification pending

Added direct EditMode coverage for `ToSaveState()` mapping profile fields, detaching a non-empty checkpoint copy, and
treating an empty checkpoint as absent. Unity compilation and the focused `SessionCheckpointTests` run were not
performed
because Junie Lite does not run Unity Editor; the task is escalated to `Sonnet / Sol`. No Unity pass is claimed.

### JL-169 `LocalProfileDiagnostics` tests — Unity verification pending

Added direct EditMode tests for UTF-8 JSON byte counts and null snapshot/store refusals, measured save results and
persisted
size, aggregate learning-activity logging without learner identifiers, silence for an empty profile, and null-profile
rejection. Runtime code was unchanged. Unity compilation and the focused `LocalProfileDiagnosticsTests` run were not
performed because Junie Lite does not run Unity Editor; the task is escalated to `Sonnet / Sol`. No Unity pass is
claimed.

### JL-170 `SettingsRepository` tests — Unity verification pending

Added EditMode tests for the null-store constructor refusal and a stored JSON `null` that falls back to default
settings,
preserves its original file, and blocks subsequent writes. Runtime code was unchanged. Unity compilation and the focused
`SettingsTests` run were not performed because Junie Lite does not run Unity Editor; the task is escalated to
`Sonnet / Sol`.
No Unity pass is claimed.

### JL-171 `SkillProfileRepository` tests — Unity verification pending

Added EditMode tests for null-store and null-snapshot refusals, a stored JSON `null` that is rejected and preserved
while
subsequent writes are blocked, and a stored checkpoint loaded without a curriculum that is marked unavailable and cannot
be overwritten. Existing coverage verifies preservation and write blocking for an unsupported profile version. Runtime
code was unchanged. Unity compilation and the focused `SkillProfileRepositoryTests` run were not performed because Junie
Lite does not run Unity Editor; the task is escalated to `Sonnet / Sol`. Targeted `git diff --check` passed with Git's
LF-to-CRLF warnings for the test file and `docs/TASKS.md`. No Unity pass is claimed.

### JL-161 and JL-162 `StoryProgressSession` tests

The focused `StoryProgressSessionTests` run covers constructor null dependencies, unknown stories, choice validation,
closing and replaying stories, and navigation or retry behavior while a save is pending. Unity Editor `7000.0.0b2`
compiled the updated test assembly, and all **22/22** focused EditMode tests passed. After the run, the Editor remained
in
Edit Mode with `compiling=false`, `compilationFailed=false`, and `groundTruth.consoleErrors=0`.

The captured Console history also contains an earlier error at `2026-12-25T08:50:24Z` for
`Assets/GoogleMobileAds/GoogleMobileAds.Unity.dll` (“Broken assembly … this assembly can cause crashes in the runtime”);
it predates this test run and did not correspond to a current compile error. No PlayMode, Player build, device or manual
live Play verification was performed.

### LE-227 Paused plan after a My Words change

Each personal step now stores the version of its entry. `PersonalVocabularyPausedPlanTests` covers a changed pending
entry,
deleted answered entries, a plan with nothing left, a mission plan, reload from both save slots and the choice between
slots.
`EditingAWordRemovesOnlyItsCardFromThePausedPlan` edits a word in the running UI, continues at the next step and repeats
it
after a restart. Unity `7000.0.0b2` compiled without errors; the full suites passed: EditMode **713/713**, PlayMode
**88/88**.
`Validate-Content.py` and `Build-Content.py --check` passed.

Limits: import with a paused plan was not run through the UI. If a word is edited, steps are answered, and the word is
then
restored to its exact old text, a restart may pick the older save slot and repeat a step; this case was found by
reading.
No Player build, device check or manual live Play.

### JL-160 `SettingsSession` tests

Added constructor refusal coverage for null repository/settings arguments and invalid settings, Local/Unspecified
`RecordLearningActivity` timestamps, sound and motion preference changes (including unchanged values), weekly-theme
lesson
counts within the recorded week, and `RecordWeeklyThemeLesson` acceptance, duplicate/theme/goal boundaries and postcard
award. Unity Editor `7000.0.0b2` completed compilation and all 38 focused `SettingsTests` passed; runtime code was
unchanged.
The JL-160 task entry was corrected to match the constructor's actual exception contracts.

### JL-159 `DailyWordReminderSession` tests

Added constructor refusal coverage for null `catalog` and `scheduler`, plus direct `DisableAsync` coverage for canceling
owned notifications and the empty-schedule idempotence boundary. Unity recompilation succeeded, and all 15 focused
`DailyWordTests` passed; runtime code was unchanged.

### JL-158 `AdSession` tests

Added parameterized EditMode coverage for the constructor rejecting null `ads`, `settings`, `clock` and `save`
dependencies, asserting each `ArgumentNullException` parameter name. Unity recompilation completed successfully
(`compilationFailed=false`), and all four focused `AdSessionTests` passed; runtime code was unchanged.

### JL-157 `WeeklyReviewSession` tests

Added EditMode coverage for all three null constructor dependencies, unknown practice strands, NaN and positive/negative
infinity from the monotonic clock in `TrackActivity` and `RecordUserInteraction`, and Local/Unspecified UTC values in
`TrackActivity`. The `RecordUserInteraction` cases use a sequenced clock to exercise its post-tracking time validation.
Unity recompilation completed successfully (`compilationFailed=false`), and all 23 focused `WeeklyReviewTests` passed;
runtime code was unchanged.

### JL-156 `PersonalVocabularyTransferService` tests

Added EditMode coverage for `ApplyImportAsync` rejecting null, foreign, invalid-mode and already-applied previews, a
concurrent import while the first load is pending, vocabulary changed since preview, and a repository read-back mismatch
after a write. Unity recompilation completed successfully (`compilationFailed=false`), and all seven focused
`PersonalVocabularyTransferServiceTests` passed; runtime code was unchanged.

### JL-155 `PersonalVocabularyTransferService` tests

Added EditMode tests for the constructor rejecting null `repository`, `codec` and `backup` dependencies, verifying each
`ArgumentNullException` parameter name. Unity recompilation completed successfully (`compilationFailed=false`), and all
three focused `PersonalVocabularyTransferServiceTests` passed; runtime code was unchanged.

### JL-154 `PersonalVocabularyImportPreview` tests

Added six EditMode tests for owner identity, detached current/merge/replace snapshots, empty-vocabulary boundaries, and
the
`MarkApplied` state transition. Since the preview's tested members are internal to the application assembly, the tests
invoke them through reflection without changing runtime code. Unity recompilation succeeded (`compilationFailed=false`),
and all six focused `PersonalVocabularyImportPreviewTests` passed.

### JL-153 `PersonalVocabularySession` import tests

Added `AcceptVerifiedImport` coverage for replacing the current vocabulary with an imported detached snapshot and for
accepting an empty valid vocabulary to clear existing entries. The success path does not write to the repository.
Unity recompilation completed with `compilationFailed=false`, and all 12 focused `PersonalVocabularySessionTests`
passed;
runtime code was unchanged.

### JL-152 `PersonalVocabularySession` tests

Added EditMode tests for all three null constructor arguments, deleting an unknown entry without writes or state
changes,
retrying when no save is pending, and both `AcceptVerifiedImport` refusals. The pending-save case verifies that a failed
write remains pending and that import rejection does not mutate the session or repository. Unity recompilation succeeded
(`compilationFailed=false`), and all 10 focused `PersonalVocabularySessionTests` passed, including the seven new cases;
the full Unity EditMode suite also completed with exit code 0 (the returned summary did not expose its total test
count).
Runtime code was unchanged.

### JL-151 `MissionSessionFactory` tests

Added EditMode coverage for `Create` refusals and success, `FindDefinition` and `FindMissionLevel` results,
`AttachIfFits` attachment and unchanged-plan paths, and valid and invalid `ValidateCheckpoint` inputs. The first run
reproduced a diagnostic-order issue: a mission-run checkpoint without a planned mission was rejected by the lower-level
checkpoint validator before the factory could attach the intended `checkpoint` parameter. `ValidateCheckpoint` now
checks
that invariant first. Unity recompilation succeeded, and all 20 focused `MissionSessionFactoryTests` passed.

### JL-150 `MissionSessionFactory` tests

Added EditMode tests for the factory constructor rejecting null `curriculum`, `content`, `catalog`, `skillCatalog`,
`repository` and `skillRepository` dependencies with the corresponding argument name, and for `AttachIfFits(null)`.
Unity recompilation succeeded (`compilationFailed=false`), all seven focused `MissionSessionFactoryTests` passed, and
`groundTruth.consoleErrors=0`; runtime code was unchanged.

### JL-149 `MissionSession.SkipCurrentAsync` tests

Added EditMode coverage for `SkipCurrentAsync` accepting zero elapsed time, persisting skipped results through the
terminal
fallback and saving elapsed time, plus NaN, positive/negative infinity and negative-time refusals that preserve session
state and avoid writes.
After Unity script recompilation, all 71 focused `MissionSessionTests` passed, and the full EditMode suite passed.
`groundTruth.consoleErrors=0`, `compilationFailed=false`; runtime code was unchanged.

### JL-148 `MissionSession` tests

Added EditMode tests for `RetrySaveAsync` without a pending checkpoint; `ClearCheckpointAsync` while a save is active,
after
a failed save and while the mission is still running; and `ValidatePlan` accepting a valid plan while rejecting
malformed
mission plans and transfer plans that no longer match their authored variants. Unity recompilation succeeded and all 66
focused `MissionSessionTests` passed. `groundTruth.consoleErrors=0`, `compilationFailed=false`; runtime code was
unchanged.

### JL-147 `MissionSession` constructor tests

Added EditMode coverage for all required null constructor arguments, missing v1 and skill checkpoint owners, an
unresolved
saved skill checkpoint, a checkpoint owned by another skill profile, checkpoint plan-ID/cursor mismatches, and a plan
with exercise steps that have not been committed. After Unity asset refresh and successful recompilation, all 43 focused
`MissionSessionTests` passed, including all 14 new cases. Runtime code was unchanged.

### JL-146 `SessionBudget` tests

Added an `ArgumentNullException` check for a null clock and parameterized `Restore` coverage for NaN, positive and
negative
infinity, and a negative elapsed time. The tests verify `activeSeconds` and that the pre-existing budget state is not
mutated on rejection. Unity asset refresh and recompilation succeeded; all 11 focused `SessionBudgetTests` passed.

### JL-145 `LessonSession` test attempt — escalated

Attempted EditMode coverage for `IsMappedExercise`, `SkillProgressForExercise`, `HasLearningEvidenceForExercise`,
`ConfirmExternalCheckpointCleared` and the unavailable-checkpoint discard refusal was reverted. The first focused run
had
14/15 tests pass; the remaining setup attempted `Start()` while the checkpoint was unavailable, which the API correctly
rejected before reaching discard. A second run still discovered the removed test from a stale Unity test assembly, so
current-source results were not established. JL-145 remains open for `Sonnet / Sol`; runtime code was unchanged.

### JL-144 `LessonSession` test attempt — escalated

An attempted EditMode expansion of `LessonEvaluationFlowTests` was reverted after repeated focused failures. The initial
skill-checkpoint fixture violated the checkpoint cursor/outcome invariant; after correcting that fixture, the remaining
assertion omitted the standard `(Parameter 'checkpoint')` suffix. The final focused run had 17 of 18 cases pass; no test
changes were retained as completion evidence. JL-144 remains open for `Sonnet / Sol`; runtime code was unchanged.

### JL-143 `LessonCheckpointStore` tests

Added EditMode coverage for `SaveProfileAsync` persisting a legacy checkpoint, `ClearAsync` clearing both repositories
and
both checkpoint-owner branches plus the legacy-only branch, and `DiscardUnavailableAsync` explicitly clearing
unavailable
checkpoints in both repositories. Assertions verify detached skill-profile results, checkpoint state reset and save
completion. After Unity asset refresh, the focused `LessonCheckpointStoreTests` run passed all 13 tests, including the
five new cases. Runtime code was unchanged.

### JL-142 `LessonCheckpointStore` tests

Added EditMode tests for the constructor's null-repository refusal, `Remember`, `MarkUnavailable`, `ForgetCleared`, and
`SaveSkillProfileAsync` success, clearing and missing-repository refusal. Also verified that unavailable skill
checkpoints cannot be discarded through a repository lacking explicit discard support, and that rejected operations
reset the saving flag while preserving unavailable state. The first filtered run did not discover the new fixture; after
Unity asset refresh and successful recompilation, all eight focused `LessonCheckpointStoreTests` passed. Runtime code
was
unchanged.

### JL-141 `StoryDefinition` tests

Added parameterized EditMode coverage for `IsStableId`, including valid lowercase IDs with supported separators and
invalid null/empty values, leading or trailing separators, uppercase, whitespace, slash and non-ASCII input. Unity
script recompilation completed successfully, and all 23 focused `StoryDefinitionTests` passed. Runtime code was
unchanged.

### JL-140 `StudyFocus` tests

Added parameterized EditMode coverage for `Priority` matching and non-matching general/work themes, reading mode and
transcript matching, legacy listening, speaking conversations, and null/unknown focus values. The first filtered run did
not include the new cases; after Unity script recompilation completed, all 28 focused `SettingsTests` passed, including
all 12 new priority cases. Runtime code was unchanged.

### JL-139 `WeeklyThemeProgress` tests

Added parameterized EditMode coverage for `Record` rejecting null, empty and whitespace lesson IDs. Tests verify the
`ArgumentException` parameter and message, and that rejected calls leave the existing week, lesson list and postcard
count unchanged. Unity script recompilation reported no compiler errors, and all three focused
`WeeklyThemeProgressTests` cases passed. Runtime code was unchanged.

### JL-138 `WeeklyTheme` tests

Added parameterized EditMode coverage for `WeekOf` immediately before its first Monday, at the origin Monday, during the
week, at the final second of Sunday and at the following Monday boundary. Unity script recompilation completed
successfully, and all 14 focused `CelebrationTests` passed. Runtime code was unchanged.

### JL-137 `CourseRoute` tests

Added EditMode tests for `From` starting at a requested unit with route wraparound and falling back to the first unit
for
an unknown ID. `Resolve` tests cover choosing the next eligible unit with an unintroduced exercise, preserving the
requested unit when no eligible exercise is pending, and returning the provided ID for a missing curriculum or unit ID.
The initial filtered run found no test before Unity refreshed the new asset; after successful recompilation, all five
focused `CourseRouteTests` passed. Runtime code was unchanged.

### JL-136 `PersonalVocabularyCurriculumBuilder` tests

Added EditMode tests for `ContentVersion` null and null-entry refusals, empty and order-independent content versions,
content changes, and valid/boundary `UnitId` and `ExerciseId` values. The null-entry test first reproduced a
`NullReferenceException` during sorting; `ContentVersion` now checks entries before sorting and throws the specified
`ArgumentException`. Unity recompilation completed successfully, and all 11 focused
`PersonalVocabularyCurriculumBuilderTests` passed.

### JL-135 `MissionSessionPlanBuilder` tests

Added EditMode coverage for `TryAttach` rejecting each null argument, invalid session-plan fields and steps, and
missing,
legacy, non-recall, wrong-skill or same-context transfer variants. A valid attachment is also checked to return a
separate
plan while leaving the source unchanged. Unity recompilation completed without errors, and all 29 focused
`MissionSessionTests` passed. Runtime code was unchanged.

### JL-134 `MissionRunner` tests

Added EditMode tests confirming a null mission definition throws `ArgumentNullException` with parameter `definition`,
and
`CreateCheckpoint` rejects null, empty and whitespace plan IDs with `ArgumentException`, parameter `planId`, and the
required message. Unity recompilation completed successfully, and all 11 focused `MissionRunnerTests` passed, including
the four new cases. Runtime code was unchanged.

### JL-133 `MissionResponseEvaluation` tests

Added an EditMode test invoking the internal `MissionResponseEvaluation` constructor through reflection and verifying
that
a null `AnswerEvaluation` throws `ArgumentNullException` with parameter `evaluation`. Unity `7000.0.0b2` script
recompilation completed without errors, and the focused `MissionResponseEvaluationTests` run passed. Runtime code was
unchanged.

### JL-132 `MissionLevelPolicy` tests

Added EditMode tests verifying `Suits` rejects a null plan and a null curriculum with `ArgumentNullException` and the
respective parameter names. Unity script recompilation completed successfully, and both focused
`MissionLevelPolicyTests` passed. Runtime code was unchanged.

### JL-131 `WeeklyPracticeWeek` tests

Added EditMode tests confirming `SecondsFor` rejects null, empty and unknown strands with the required exception and
parameter, while `AddSeconds` rejects those strands and `NaN`, positive/negative infinity, and negative durations with
`Invalid weekly practice activity.` Rejected calls leave totals unchanged; valid accumulation is covered for all four
known strands, including zero seconds. Unity `7000.0.0b2` compilation completed without errors, and all 14 focused
`WeeklyPracticeWeekTests` cases passed. Runtime code was unchanged.

### JL-130 `WeeklyReviewDocument` tests

Added parameterized EditMode coverage verifying `WeekStartUtc` rejects local and unspecified `DateTime` values with
`ArgumentException`, parameter `utcNow`, and the required `Weekly review time must be UTC.` message. The focused Unity
recompilation reported no errors, and all 11 `WeeklyReviewTests` cases passed, including both new cases; runtime code
was
unchanged.

### JL-129 `LearningDiagnostics` tests

Added direct EditMode tests for `Aggregate(SkillProfile)`: null input throws `ArgumentNullException` with parameter
`profile`, multiple skills aggregate by mode and outcome with correct counts and duration sums, and a profile without
skills returns an empty result. Unity `7000.0.0b2` compiled without errors, and all three focused
`LearningDiagnosticsTests` passed. Runtime code was unchanged.

### JL-128 `ReviewPolicy` tests

Added four EditMode tests for the specified refusals: `Apply` rejects a null attempt and attempt evidence whose skill ID
does not match progress; `NeedsReview` rejects null progress and a non-UTC time. Tests assert exception types, parameter
names and the specified messages. Unity `7000.0.0b2` reported no compilation errors, and all 16 focused
`ReviewPolicyTests` passed, including the four new cases. Runtime code was unchanged.

### JL-127 `LearningPolicy` tests

Added parameterized EditMode coverage for `ReviewInterval(int stage)`, checking expected intervals from stage 0 through
the `ReviewStageCount` boundary. Unity `7000.0.0b2` recompilation completed without errors, and all 21 focused
`LearningPolicyTests` passed, including the six new cases. Runtime code was unchanged.

### JL-126 `CourseProgress` tests

Added `CourseProgressTests.GainsSinceRejectsNullBaseline`, verifying that `GainsSince(null)` throws
`ArgumentNullException` with the parameter name `baseline`. Unity `7000.0.0b2` recompiled without errors, and all eight
focused `CourseProgressTests` passed. Runtime code was unchanged.

### JL-125 `AnswerMatcher` tests

Added tests for `Words` splitting and lowercasing tokens, dropping punctuation-only tokens, and returning an empty array
for null, empty and whitespace-only input. Unity `7000.0.0b2` compiled the project without errors, and the focused
`AnswerMatcherTests` EditMode run passed all five cases. Runtime code was unchanged.

### JL-124 `AnswerEvaluation` tests

Added constructor tests verifying that an undefined `AnswerOutcome` throws `ArgumentOutOfRangeException` for `outcome`,
and an unknown evidence kind throws `ArgumentException` for `evidenceKind` with the expected message. Unity asset
refresh
completed compilation without errors; the focused `AnswerEvaluationTests` EditMode run passed all 15 cases, including
the
two new tests. Runtime code was unchanged.

### JL-123 `PlacementDiagnostic` tests

Added EditMode tests verifying that the constructor rejects a null probe and a probe with a non-writing skill with
`ArgumentException` (parameter `writing`, message `A writing probe is required.`), and accepts a valid writing probe.
Unity `7000.0.0b2` asset refresh completed compilation without errors; all three focused `PlacementDiagnosticTests`
passed. Runtime code was unchanged.

### JL-122 `LegacyCurriculumAdapter` tests

Added `LegacyCurriculumAdapterTests.AdaptRejectsNullCurriculum` to verify that `Adapt(null)` throws
`ArgumentNullException` with the `curriculum` parameter name. Unity `7000.0.0b2` script compilation completed without
errors, and the focused EditMode test passed. Runtime code was unchanged.

### JL-121 `ExerciseVariant` tests

Added eight parameterized cases for `IsStableContextId`, covering accepted lowercase IDs, allowed separators, single-
character IDs, null/empty input, invalid edge separators, uppercase and a disallowed slash. Unity `7000.0.0b2` asset
refresh completed compilation without errors; the focused `ExerciseVariantTests` EditMode run passed all 14 tests,
including the eight new cases. Runtime code was unchanged.

### JL-120 `DailyWordCatalog` tests

Added tests for `Expand()` converting a compact phrasal addition, retaining existing entries and clearing the additions;
the boundary test verifies that null and empty additions leave the original entries and additions unchanged. After Unity
asset refresh, the focused `DailyWordTests` EditMode run passed all 11 tests, including both new cases. Runtime code was
unchanged.

### JL-119 `Curriculum` tests

Added six focused EditMode tests in `LongRunPlanTests.cs` for `SetPersonalVocabularyEntries` refusals, referenced-entry
version selection, the empty-step boundary and `PersonalEntryIdForExercise` lookup. Unity `7000.0.0b2` asset refresh
returned `success` with `compiling:true`; the focused `LongRunPlanTests` EditMode run then passed all 9 tests, including
the six new cases and three existing long-run cases. The runtime implementation was unchanged.

### JL-118 `c1.synthesis` can-do statement

Added one lesson-specific Russian infinitive with the authored contrast example `The first focuses on cost, whereas the
second examines reliability.` The statement compares source conclusions and is within the 110-character limit. The
source entry contains one statement for its single lesson, beginning with a Russian infinitive and using an example from
the lesson rule. A supplementary inline assertion command did not run because PowerShell argument parsing altered its
quoting. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed. No Unity checks apply to this
content-only change.

### JL-117 `c1.precision` can-do statement

Added one lesson-specific Russian infinitive with the authored example `The evidence suggests a possible link.` The
statement expresses a cautious conclusion consistent with the unit's hedging rule; the lesson includes typed-recall
practice. Content validation passed the one-per-lesson count and 110-character limit; `Build-Content.py` and
`Validate-Content.py` passed, and `Build-Content.py --check` confirmed source/catalog parity. No Unity checks apply to
this content-only change.

### JL-116 `c1.everyday-words` attempt — escalated

A lesson-specific can-do draft was added, but two targeted Python commands failed during PowerShell argument parsing
before
their assertions ran. Following the escalation rule, the draft was reverted and `Curriculum.json` was rebuilt from
source;
JL-116 remains open for `Sonnet / Sol`. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed
while the draft was present, and the post-revert `Build-Content.py` passed. No completion is claimed.

### JL-115 `c1.everyday-phrasal` can-do statement

Added one lesson-specific Russian infinitive with an English example using `phase out` from the lesson. The statement is
90 characters, within the documented 110-character limit. `Build-Content.py` and `Validate-Content.py` passed, and
`Build-Content.py --check` confirmed that `Curriculum.json` is up to date. No Unity checks apply to this content-only
change.

### LE-208 attempt — blocked by active `RD.Audio` use

The source search found `RD.Audio` imports in `Assets/_Project/Runtime/Bootstrap/BankSoundEffects.cs` and
`Assets/_Project/Runtime/Bootstrap/SoundBank.cs`. LE-208's condition to remove the assembly reference is therefore
false;
no reference or linked package files were changed. The decision is assigned to `Sonnet / Sol` in `docs/TASKS.md`.

### LE-208 infrastructure assembly reference

28 December 2026. Confirmed no Infrastructure C# source references `RD.Audio`; its remaining Bootstrap uses have their
own assembly reference. Removed `RD.Audio` from `LearnEnglish.Infrastructure.asmdef` and from the Infrastructure line in
the architecture diagram; Bootstrap and shared-package references remain unchanged. The asmdef parsed as valid JSON, the
Infrastructure source search returned no `RD.Audio` matches, and `git diff --check` passed.

The first `unity recompile` on Unity `7000.0.0b2` timed out after 120 seconds while the Editor was still compiling.
Without
cancelling it, the Editor later returned to `ready`; a follow-up `unity recompile --timeout 300` succeeded with
`status: up_to_date`, `compiling: false`, `failed: false` and zero errors or warnings. Console status after compilation
reported `compiling: false`, `compilationFailed: false` and `consoleErrors: 0` (30 warnings remain in Console history).
Tests and Play verification were not run under the temporary testing pause.

### LE-209 `Remove dead code`

Removed the unused `ExitMission()` wrapper and empty `LearningTests.cs` plus its `.meta`; `ExitMissionAsync()` remains.
The
targeted `git grep` search returned no matches. Unity CLI asset refresh returned `success` and `compiling:false` without
compilation errors. The code diff was limited to the task's named files, and `git diff --check` passed.

### JL-114 `c1.everyday-expressions` can-do statement

Added one lesson-specific Russian infinitive with an English example from the lesson. Source review confirmed the
statement
matches the unit's `at face value` exercise; `Validate-Content.py` passed its one-per-lesson count and 110-character
limit,
and `Build-Content.py --check` confirmed source/catalog parity. `Build-Content.py` and `Validate-Content.py` passed. No
Unity checks apply to this content-only change.

### JL-113 `c1.emphasis` attempt — escalated

The source unit had no `canDo`; a draft statement was added, but two targeted Python commands failed during PowerShell
argument parsing before their assertions ran. Following the escalation rule, the draft was reverted, the curriculum was
rebuilt from sources, and JL-113 remains open for `Sonnet / Sol`. The pre-edit catalog check passed; the post-revert
content
build passed. No completion is claimed.

### JL-112 `b2.write-procedure` answer length

Lengthened the three wrong options in `b2.write-procedure.01` to 106, 111 and 127 characters versus 93 for the correct
answer. They remain wrong by saving the copy only after the replacement or skipping the final open-and-check step. The
pre-fix reproducer confirmed all three distractors were shorter than the correct option; the targeted option-length and
meaning checks and source/generated-catalog comparison passed, as did `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check`. No Unity checks apply to this
content-only change.

### JL-111 `b2.write-clear-email` hint and answer length

Rewrote the `.13` hint so it gives a grammatical cue without containing the accepted answer. Replaced the three short
wrong options in `b2.write-clear-email.at-your-earliest-convenience` with grammatical alternatives that explicitly
delay the reply; each is longer than the 28-character correct option. The pre-fix reproducer confirmed both issues. The
targeted hint/answer, option-length and source/generated-catalog checks passed, as did `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check`. No Unity checks apply to this
content-only change.

### JL-110 `b2.word-evidence` can-do statements

Added seven lesson-specific Russian can-do statements with English examples from their corresponding lessons. Each
starts
with an infinitive, matches its lesson and stays within the 110-character limit (61–101 characters). The targeted
statement-count, infinitive, lesson-example, length and source/generated-catalog checks passed, as did
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check`. No
Unity
checks apply to this content-only change.

### JL-109 `b2.summarize-discussion` answer length

Lengthened the three wrong options in `b2.summarize-discussion.01` to 124, 124 and 131 characters versus 78 for the
correct answer. Each remains wrong by omitting or contradicting one required recap fact: the owner, deadline or agreed
action. The targeted uniqueness, option-length and meaning checks and source/generated-catalog comparison passed, as did
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check`. No
Unity
checks apply to this content-only change.

### JL-108 `b2.reporting` attempt — not completed

The draft added seven lesson-specific can-do statements and lengthened the three wrong options in
`b2.reporting.bring-someone-up-to-speed`. The first targeted-check command stopped during Python argument parsing; the
next assertion rejected the valid `Спросить, ...` infinitive because the check incorrectly required a following space.
Following the escalation rule, the draft edits were reverted and JL-108 remains open, escalated to `Sonnet / Sol`. No
content build or catalog regeneration was run after the reverted draft.

### JL-107 `b2.proverbs` can-do statements

Added seven lesson-specific Russian can-do statements with English examples from their corresponding lessons. Each
starts
with an infinitive, matches its lesson and stays within the 110-character limit (63–89 characters). The targeted
statement-count, infinitive, lesson-example, length and source/generated-catalog checks passed, as did
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check`. No
Unity
checks apply to this content-only change.

### JL-106 `b2.project-risk` attempt — not completed

The pre-fix reproduction confirmed that the `.01`, `.03` and `.04` hints contain accepted answer terms. A targeted check
first stopped during PowerShell argument parsing; the next check rejected the lesson-3 can-do example because its final
period was absent from the authored answer. Following the escalation rule, the draft unit edits were reverted and JL-106
remains open, escalated to `Sonnet / Sol`. No content build or catalog regeneration was run after the reverted draft.

### JL-105 `b2.professional-correspondence` can-do statements and answer length

Added four lesson-specific Russian can-do statements with English examples from their corresponding lessons. Each starts
with an infinitive, matches its lesson and stays within the 110-character limit. Lengthened the wrong options in `.01`
to
104, 108 and 91 characters versus 55 for the correct answer, and in `.10` to 112, 107 and 99 characters versus 54; they
remain wrong by assuming unapproved decisions, cancelling dates or demanding an indefinite hold. The targeted statement,
option-length and source/generated-catalog checks passed, as did `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check`. No Unity checks apply to this
content-only
change.

### JL-104 `b2.presentation-brief` can-do statements

Added four lesson-specific Russian can-do statements with English examples from their corresponding lessons. Each starts
with an infinitive, matches its lesson and stays within the 110-character limit. The targeted statement-count,
infinitive, lesson-example, length and source/generated-catalog checks passed, as did `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check`. No Unity checks apply to this
content-only
change.

### JL-103 `b2.phrasal-followup` can-do statements

Added seven lesson-specific Russian can-do statements with English examples from their corresponding lessons. Each
starts
with an infinitive, matches its lesson and stays within the 110-character limit. The targeted statement-count,
infinitive, lesson-example, length and source/generated-catalog checks passed, as did `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check`. No Unity checks apply to this
content-only
change.

### JL-102 `b2.negotiation` attempt — not completed

The draft added seven lesson-specific can-do statements and rewrote the `.03` hint and review hint. Two targeted-check
invocations failed while matching the lesson-1 English example against serialized source exercise data. Following the
escalation rule, the draft unit changes were reverted and JL-102 remains open, escalated to `Sonnet / Sol`; no
completion
is claimed. Content build and validation were not run on the reverted draft.

### JL-101 `b2.meeting-follow-up` answer length

Lengthened the three wrong options in `b2.meeting-follow-up.01` to 132, 146 and 129 characters versus 112 for the
correct answer. They still contradict the notes by claiming the larger venue was approved or booked, or that the venue
decision, pilot and room check were cancelled. The targeted option-length and source/generated-catalog checks passed, as
did `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check`. No
Unity checks apply to this content-only change.

### JL-100 `b2.meeting-actions` can-do statements and answer length

Added four lesson-specific Russian can-do statements with English examples. Each starts with an infinitive, matches its
lesson and stays within the 110-character limit (60–87 characters). Lengthened the three wrong options in
`b2.meeting-actions.10` to 107, 100 and 105 characters versus 58 for the correct answer; each still dismisses or shuts
down the participant's concern. The targeted statement, option-length and source/generated-catalog checks passed, as did
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check`. No
Unity
checks apply to this content-only change.

### JL-098 `b2.idioms` attempt — not completed

The draft added seven lesson-specific Russian can-do statements. `Build-Content.py`, `Validate-Content.py` and
`Build-Content.py --check` passed on the draft, but two targeted-check invocations failed during PowerShell argument
parsing before the assertions ran. Following the escalation rule, the draft unit changes were reverted and
`Curriculum.json` was rebuilt from the remaining sources. JL-098 remains open and is escalated to `Sonnet / Sol`; no
completion is claimed.

### JL-099 `b2.lunch-space` answer length

Lengthened the three wrong options in `b2.lunch-space.01` to 119, 110 and 106 characters versus 97 for the correct
answer.
They remain incorrect: one assumes the quietest room always fits everyone, one dismisses seating needs, and one puts all
guests in the smaller back room. The targeted option-length check and generated-catalog comparison passed, as did
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check`. No
Unity
checks apply to this content-only change.

### JL-097 `b2.hypotheses` attempt — not completed

The draft added seven lesson-specific Russian can-do statements and rewrote the `.02` hint. `Build-Content.py`,
`Validate-Content.py` and `Build-Content.py --check` passed on the draft. Three targeted-check attempts failed during
command quoting before the assertions executed. Following the escalation rule, the draft unit changes were reverted and
`Curriculum.json` was rebuilt from the existing sources. JL-097 remains open and is escalated to
`Sonnet / Sol`; no completion is claimed.

### JL-096 `b2.evidence` can-do statements

Added seven lesson-specific Russian can-do statements with English examples from their corresponding lessons. Each
starts
with an infinitive, includes an example from its lesson and stays within the 110-character limit (54–68 characters). The
targeted statement-count, infinitive, lesson-example, length and source/generated-catalog checks passed, as did
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check`. No
Unity
checks apply to this content-only change.

### JL-095 `b2.everyday-words` can-do statements

Added seven lesson-specific Russian can-do statements with English examples from their corresponding lessons. Each
starts
with an infinitive, includes a word used in its lesson and stays within the 110-character limit (48–91 characters). The
targeted statement and source/generated-catalog checks passed, as did `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check`. No Unity checks apply to this
content-only change.

### JL-094 `b2.everyday-phrasal` can-do statements

Added seven lesson-specific Russian can-do statements with English examples using phrasal verbs from their corresponding
lessons. Each starts with an infinitive, includes a phrase present in its lesson and stays within the 110-character
limit (63–102 characters). The targeted statement and source/generated-catalog checks passed, as did
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check`. No
Unity
checks apply to this content-only change.

### JL-093 `b2.everyday-expressions` can-do statements

Added seven lesson-specific Russian can-do statements with English examples. Each starts with an infinitive, includes an
expression from its corresponding lesson and stays within the 110-character limit (59–79 characters). The targeted
statement and source/generated-catalog checks passed, as did `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check`. No Unity checks apply to this
content-only change.

### JL-092 `b2.disagree-with-evidence` answer length

Lengthened the three wrong options in `b2.disagree-with-evidence.01` to 148, 155 and 145 characters versus 123 for the
correct answer; all remain within the 160-character limit. The distractors advise against testing, treat the absence of
first-time-user evidence as proof of failure, or claim that one internal test proves universal success. The targeted
option-length and source/generated-catalog checks, `python Tools/Build-Content.py`, `python Tools/Validate-Content.py`
and `python Tools/Build-Content.py --check` passed. No Unity checks apply to this content-only change.

### JL-091 `b2.decisions` can-do statements

Added seven lesson-specific Russian can-do statements with English examples from the corresponding lessons. Each starts
with an infinitive, matches its lesson and stays within the 110-character limit (53–92 characters). The targeted
statement
and source/generated-catalog checks passed, as did `python Tools/Build-Content.py`, `python Tools/Validate-Content.py`
and `python Tools/Build-Content.py --check`. No Unity checks apply to this content-only change.

### JL-090 `b2.code-review-feedback` answer length

Lengthened the three wrong choices in `b2.code-review-feedback.side-effect-of-the-change` to 38, 44 and 51 characters
versus 25 for the correct answer. They remain distinct code-review terms rather than expressions for an unintended
effect of a change. The targeted option-length and source/generated-catalog checks, `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed. No Unity checks apply to this
content-only change.

### JL-089 `b2.bug-report` attempt — not completed

The baseline `b2.bug-report.01` correct option is 118 characters; its three distractors were 44, 31 and 46 characters.
The first `Build-Content.py` attempt rejected the draft word `unusable` as unknown in an option. After replacing it, the
second build rejected a distractor longer than the 160-character limit. Following the two-check escalation rule, all
draft unit edits were reverted and JL-089 remains open, escalated to `Sonnet / Sol`. No completion is claimed; the
two builds failed inside content validation; standalone `Validate-Content.py` and `Build-Content.py --check` were not
run.

### JL-088 `b2.architecture-options` answer length

Lengthened the three wrong options in `b2.architecture-options.01` to 117, 122 and 125 characters versus 87 for the
correct answer. They remain incorrect: one denies the stated setup requirement, one claims a guarantee of no failures,
and one claims identical setup and monitoring costs. The targeted option-length and source/generated-catalog checks,
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed.
No Unity checks apply to this content-only change.

### JL-087 `b1.word-deadlines` can-do statements

Added seven lesson-specific Russian can-do statements with English examples from their corresponding lessons. Each
starts
with an infinitive, stays within the 110-character limit (50–94 characters) and has an example present in its lesson.
The targeted statement and source/generated-catalog checks passed, as did `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check`. No Unity checks apply to this
content-only
change.

### JL-086 `b1.video-support` can-do statements

Added four lesson-specific Russian can-do statements with English examples from their corresponding lessons. Each starts
with an infinitive and stays within the 110-character limit (80, 90, 93 and 87 characters); targeted checks confirmed
the
examples appear in their respective lesson content and that the generated unit matches the source. The targeted checks
passed, as did `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check`. No Unity checks apply to this content-only change.

### JL-085 `b1.used-to` can-do statements and hints

Added seven lesson-specific Russian can-do statements with English examples from their corresponding lessons; each
starts
with an infinitive, matches text in that lesson and stays within the 110-character limit (49–72 characters). Rewrote the
`.01` and `.04` hints without their accepted answers and confirmed both updates in the generated unit. The targeted
statement, hint and catalog checks, `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed. `git diff --check` passed with line-ending warnings. No Unity checks
apply
to this content-only change.

### JL-084 `b1.troubleshooting` attempt — not completed

The initial `Build-Content.py` run rejected draft can-do statements above the 110-character limit. After shortening
them,
`Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed, but the targeted assertion check failed
without identifying its predicate. Following the two-check escalation rule, the draft unit edits were reverted and
`Curriculum.json` was rebuilt from the source files. JL-084 remains open and is escalated to `Sonnet / Sol`; no task
completion or acceptance of the draft content is claimed.

### JL-083 `b1.travel-repair` can-do statements and hint

Added seven lesson-specific Russian can-do statements with English examples. The targeted check confirmed that each
starts
with an infinitive, stays within 110 characters and uses an example present in its lesson. Rewrote the `.01` hint
without
the accepted answer and verified that the generated unit matches the source. `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed; `git diff --check` passed with
line-ending warnings. No Unity checks apply to this content-only change.

### JL-082 `b1.support-a-point` answer length

Lengthened the three wrong choices in `b1.support-a-point.01` to 133, 126 and 136 characters versus 113 for the correct
answer. The alternatives remain incorrect: one makes an unsupported universal claim, one dismisses the other time
without
checking evidence, and one gives a personal preference while rejecting checks of availability and the schedule; none
provides the relevant example requested. The targeted option-length and source/generated-catalog checks,
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed.
No Unity checks apply to this content-only change.

### JL-081 `b1.share-opinion` answer length

Lengthened the three wrong choices in `b1.share-opinion.01` to 102, 103 and 93 characters versus 89 for the correct
answer. The alternatives do not jointly offer a clear preference and practical reason: one omits a practical reason, one
has not made a choice, and one leaves the activity undecided and skips checking visitor needs. The targeted
option-length
and source/generated-catalog checks, `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed. `git diff --check` passed. No Unity checks apply to this content-only
change.

### JL-080 `b1.share-experience` answer length

Lengthened the three wrong choices in `b1.share-experience.step-out-of-my-comfort-zone`; their lengths are 34, 36 and 36
characters versus 27 for the correct answer. The first describes a familiar routine, the second insight into a familiar
process, and the third is a noun phrase that does not fit after `had to`, so none is another correct answer. The
targeted
option-length and source/generated-catalog checks, `python Tools/Build-Content.py`, `python Tools/Validate-Content.py`
and
`python Tools/Build-Content.py --check` passed. No Unity checks apply to this content-only change.

### JL-079 `b1.reported-update` can-do statements and hints

Added seven lesson-specific Russian can-do statements with English examples from the corresponding lessons. Manual
review
confirmed that each statement starts with an infinitive, matches a lesson example and stays within the 110-character
limit.
Rewrote the `.01`, `.03` and `.04` hints to guide the learner without revealing the answer; `.03`'s review hint was also
rewritten. `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check`
passed; `Curriculum.json` contains the same statements and hint updates. `git diff --check` passed. No Unity checks
apply
to this content-only change.

### JL-078 `b1.project-brief` can-do statements and hint

Added seven lesson-specific Russian can-do statements with English examples from the corresponding lesson. Manual review
confirmed that each statement starts with an infinitive, matches a lesson example and stays within the 110-character
limit.
Rewrote the `.03` hint and its review hint to describe the purpose of the phrase without including the accepted answer.
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed;
the generated `Curriculum.json` contains the same seven statements. `git diff --check` passed. No Unity checks apply to
this content-only change.

### JL-077 `b1.phrasal-work` can-do statements

Added one lesson-specific Russian can-do statement with an English example for each of the unit's seven lessons.
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed;
`Curriculum.json` was rebuilt and checked up to date. `git diff --check` passed. No Unity checks apply to this
content-only change.

### JL-076 `b1.phrasal-arrangements` can-do attempt

The first targeted assertion command failed at Python parsing because PowerShell stripped nested quotes; a corrected
assertion bundle then failed without identifying its predicate. Manual review found that several draft statements began
with adverbs rather than infinitives. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed on
the draft, but did not satisfy the targeted acceptance criteria. The draft unit edit was reverted; `Build-Content.py`
rebuilt `Curriculum.json` from sources and the final `Build-Content.py --check` passed with `Curriculum.json` up to
date.
JL-076 remains open and is escalated to `Sonnet / Sol`; no content completion is claimed.

### JL-074 `b1.neighbour-project` answer length

Lengthened the three wrong choices in `b1.neighbour-project.01` to natural but incorrect responses: one assumes the
tools
are sufficient without checking, one delays checking until a shortage occurs, and one abandons the project without
checking
available equipment. Each wrong option is longer than the correct answer. The targeted option-length and
generated-catalog
checks, `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check`
passed. No Unity checks apply to this content-only change.

### JL-073 `b1.negotiate-deadline` answer length

Lengthened the three wrong choices in `b1.negotiate-deadline.01` to plausible but incorrect responses: one asks for a
date
without proposing one, one recommends skipping testing, and one is accusatory without a practical alternative. Their
lengths
are 88, 94 and 92 characters versus 74 for the correct answer. The targeted option-length check,
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed;
`Curriculum.json` is up to date. No Unity checks apply to this content-only change.

### JL-072 `b1.messages` can-do statements

Added seven lesson-specific Russian can-do statements with English examples from lessons 1–7. Each starts with an
infinitive, including the reflexive infinitive `связаться` ending in `-ться`, matches an example in its lesson, and
stays
within the 110-character limit; lengths are 65, 68, 76, 89, 84, 60 and 53 characters. The targeted statement-count,
infinitive, lesson-example and length audit passed. `python Tools/Build-Content.py`, `python Tools/Validate-Content.py`
and `python Tools/Build-Content.py --check` passed; the generated `Curriculum.json` contains the same statements and is
up to date. Test runners were not run during the temporary testing pause. No Unity checks apply to this content-only
change.

### JL-071 `b1.meet-new-people` hint

Rewrote the hint for `b1.meet-new-people.02` to direct the learner to describe their attitude toward the topic without
including the accepted answer. The targeted check confirmed that the hint does not contain the accepted answer and that
the generated exercise matches the source. `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed; `Curriculum.json` is up to date. No Unity checks apply to this
content-only change.

### JL-070 `b1.learning-progress` can-do and answer length

Added four lesson-specific Russian can-do statements with English examples matching accepted answers in lessons 1–4.
Each
starts with an infinitive, maps to an answer from its lesson and stays within the 110-character limit. Lengthened all
three
wrong options in `b1.learning-progress.10` and `.19` so the correct answer is not the only long choice; the alternatives
remain incorrect for the stated learning situations. The targeted statement, answer-mapping, option-length and
generated-catalog checks, `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed. No Unity checks apply to this content-only change.

### JL-068 `b1.everyday-words` can-do statements

Added seven lesson-specific Russian can-do statements with English examples matching accepted answers in lessons 1–7.
Each
starts with an infinitive, maps to an answer from its lesson and stays within the 110-character limit; lengths are 62,
43,
72, 66, 50, 49 and 49 characters. The targeted statement-count, infinitive, lesson-answer and length check,
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed;
the generated `Curriculum.json` contains the same seven statements. No Unity checks apply to this content-only change.

### JL-069 `b1.express-concerns` answer length

Lengthened the three wrong options in `b1.express-concerns.01` to 104, 112 and 95 characters versus 74 for the correct
answer. The alternatives remain wrong by blaming the interlocutor, dismissing the concern or refusing to discuss the
schedule. The targeted option-length check, `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed; `Curriculum.json` is up to date. Test runners were not run during the
temporary testing pause. No Unity checks apply to this content-only change.

### JL-066 `b1.everyday-expressions` can-do and answer length

Added seven lesson-specific Russian can-do statements with English examples matching accepted answers in lessons 1–7.
Each
starts with an infinitive, maps to an answer from its lesson and stays within the 110-character limit; lengths are 63,
65,
71, 61, 70, 58 and 50 characters. Lengthened the three wrong options in
`b1.everyday-expressions.make-a-decision-together` to natural continuations for `Let us ___`; they are 36, 43 and 39
characters versus 24 for the correct answer. The targeted statement, answer-length and generated-catalog checks,
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed.
No Unity checks apply to this content-only change.

### JL-064 `b1.disagree-politely` hint

Rewrote the hint for `b1.disagree-politely.11` to guide the learner to recognize a clause-introducing connector without
including the accepted answer. The targeted check confirmed that no accepted answer appears in the hint and that the
generated exercise matches the source. `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed; `Curriculum.json` is up to date. No Unity checks apply to this
content-only change.

### JL-063 `b1.cv-profile` answer length

Lengthened the three wrong options in `b1.cv-profile.01` to natural overclaims that fit the CV-profile context; each is
longer than the correct answer. The targeted option-length and generated-catalog check, `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed. No Unity checks apply to this
content-only change.

### JL-062 `b1.conditions` can-do statements

Added seven lesson-specific Russian can-do statements with English examples matching accepted answers in lessons 1–7.
Each
starts with an infinitive, maps to an answer from its lesson and stays within the 110-character limit; lengths are 84,
86,
72, 81, 75, 92 and 70 characters. The targeted statement-count, infinitive, lesson-answer and length check,
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed;
the generated `Curriculum.json` is up to date. No Unity checks apply to this content-only change.

### JL-061 `b1.collocations` can-do, hints and answer length

Added seven lesson-specific Russian can-do statements with English examples from answers in lessons 1–7. Rewrote the
`.01`, `.02`, `.06` and `.08` hints without the accepted answer. Each statement starts with an infinitive, maps to an
answer
from its lesson and stays within the 110-character limit. All three wrong options in each of the phone-call and promise
exercises are longer than the correct option and fit the sentence context. The targeted can-do, hint, option-length and
catalog-match assertions, `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed. No Unity checks apply to this content-only change.

### JL-060 `b1.clarify-requirements` answer length

Lengthened the three wrong options for `b1.clarify-requirements.if-i-understand-correctly` to natural phrases that fit
the
sentence context; each is longer than the correct answer. The targeted option-length and generated-catalog check,
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed.
No Unity checks apply to this content-only change.

### JL-059 `a2.word-use` can-do statements

Added seven lesson-specific Russian can-do statements with English examples matching answers in lessons 1–7. Each starts
with an infinitive, matches an answer from its lesson and is within the 110-character limit; lengths are 48, 65, 93, 62,
78, 55 and 52 characters. The targeted statement-count, infinitive, lesson-answer and length check,
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed;
the generated `Curriculum.json` matches the source. No Unity checks apply to this content-only change.

### JL-058 `a2.word-choice` can-do statements

Added seven lesson-specific Russian can-do statements with English examples from answers or completed lesson contexts in
lessons 1–7. Each starts with an infinitive, maps to its lesson and stays within the 110-character limit; lengths are
45,
56, 70, 62, 50, 55 and 51 characters. The targeted statement-count, infinitive, lesson-example and length check,
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed;
the
generated `Curriculum.json` matches the source. Test runners were not run during the temporary testing pause. No Unity
checks apply to this content-only change.

### JL-057 `a2.video-calls` can-do statements

Added seven lesson-specific Russian can-do statements with English examples matching answers in lessons 1–7. Each starts
with an infinitive, matches an answer from its lesson and is within the 110-character limit. The targeted
statement-count,
infinitive, lesson-answer and length check, `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed; the generated `Curriculum.json` is up to date. No Unity checks apply to
this content-only change.

### JL-054 `a2.shop-for-items` hint

Rewrote `a2.shop-for-items.02` to guide the learner toward the meaning of the missing word without including the
accepted
answer. The targeted check confirmed that no normalized accepted answer appears in the hint.
`python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed; `Curriculum.json` is up to date.
No
Unity checks apply to this content-only change.

### JL-053 `a2.service-desk` can-do statements

Added seven lesson-specific Russian can-do statements with English examples matching answers in lessons 1–7. Each starts
with an infinitive, matches an answer from its lesson and is within the 110-character limit. The targeted
statement-count,
infinitive, lesson-answer and length check, `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed; the generated `Curriculum.json` is up to date. No Unity checks apply to
this content-only change.

### JL-051 `a2.reschedule-meeting` hint

Rewrote `a2.reschedule-meeting.recall-call-confirmation` to guide the learner to agree with or restate the proposed time
without revealing either accepted answer. The targeted check confirmed that neither normalized answer phrase appears in
the hint. `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check`
passed; `Curriculum.json` is up to date. No Unity checks apply to this content-only change.

### JL-050 `a2.progress-update` can-do statements

Added seven lesson-specific Russian can-do statements with English examples matching answers in lessons 1–7. Each starts
with an infinitive, matches an answer from its lesson and is within the 110-character limit; lengths are 72, 69, 75, 60,
66, 84 and 74 characters. The targeted statement-count, infinitive, lesson-answer and length check,
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed;
the generated `Curriculum.json` is up to date. No Unity checks apply to this content-only change.

### JL-049 `a2.plans` can-do statements

Added seven lesson-specific Russian can-do statements with English examples matching answers in lessons 1–7. Each starts
with an infinitive, matches an answer from its lesson and is within the 110-character limit. The targeted
statement-count,
infinitive, lesson-answer and length check, `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed; the generated `Curriculum.json` is up to date. No Unity checks apply to
this content-only change.

### JL-048 `a2.phrasal-morning` can-do statements

Added seven lesson-specific Russian can-do statements with English examples matching answers in lessons 1–7. Each starts
with an infinitive, matches an answer from its lesson and is within the 110-character limit; lengths are 95, 79, 90, 75,
77, 63 and 47 characters. The targeted statement-count, infinitive, lesson-answer and length check,
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed;
the generated `Curriculum.json` is up to date. No Unity checks apply to this content-only change.

### JL-047 `a2.past` can-do statements

Added seven lesson-specific Russian can-do statements with English examples matching answers in lessons 1–7. Each starts
with an infinitive, matches an answer from its lesson and is within the 110-character limit. The targeted
statement-count,
infinitive, lesson-answer and length check, `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed; the generated `Curriculum.json` is up to date. No Unity checks apply to
this content-only change.

### JL-046 `a2.past-continuous` can-do statements

Added seven lesson-specific Russian can-do statements with English examples matching answers in lessons 1–7. Each starts
with an infinitive, matches an answer from its lesson and is within the 110-character limit; lengths are 79, 68, 70, 53,
74, 83 and 72 characters. The targeted statement-count, infinitive, lesson-answer and length check,
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed;
the generated `Curriculum.json` is up to date. No Unity checks apply to this content-only change.

### JL-045 `a2.packing` can-do statements and hints

Added seven lesson-specific Russian can-do statements with English examples matching answers in lessons 1–7. Each starts
with an infinitive, matches an answer from its lesson and is within the 110-character limit; lengths are 65, 56, 66, 59,
64, 67 and 70 characters. Rewrote the `.01`, `.03` and `.04` hints without their answers and updated the `.03` review
hint as well. The targeted statement-count, infinitive, lesson-answer, length and hint checks,
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed;
the generated `Curriculum.json` is up to date. No Unity checks apply to this content-only change.

### JL-044 `a2.last-weekend` can-do statements and hints

Added seven lesson-specific Russian can-do statements with English examples matching answers in lessons 1–7. Each starts
with an infinitive, matches an answer from its lesson and is within the 110-character limit. Rewrote the `.first-of-all`
hint and its review-context hint to guide the learner to the first event without giving the English answer. The targeted
statement-count, infinitive, lesson-answer, length and hint checks, `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed; the generated `Curriculum.json`
is
up to date. No Unity checks apply to this content-only change.

### JL-043 `a2.invitations` can-do statements

Added seven lesson-specific Russian can-do statements with English examples matching answers in lessons 1–7. Each starts
with an infinitive, matches an answer from its lesson and is within the 110-character limit; lengths are 79, 66, 62, 93,
56, 44 and 67 characters. The targeted statement-count, infinitive, lesson-answer and length check,
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed;
the generated `Curriculum.json` is up to date. No Unity checks apply to this content-only change.

### JL-042 `a2.health-visit` can-do statements

Added seven lesson-specific Russian can-do statements with English examples matching answers in lessons 1–7. Each starts
with an infinitive, matches an answer from its lesson and is within the 110-character limit; lengths are 61, 81, 49, 62,
82, 76 and 79 characters. The targeted statement-count, infinitive, lesson-answer and length check,
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed;
the generated `Curriculum.json` is up to date. No Unity checks apply to this content-only change.

### JL-041 `a2.health-advice` can-do statements and hint

Added seven lesson-specific Russian can-do statements with English examples grounded in answers and lesson contexts 1–7.
Each starts with an infinitive, matches an answer from its lesson and is within the 110-character limit. Rewrote the
`.01`
hint to explain the modal-verb pattern without including the answer. The targeted statement-count, infinitive,
lesson-answer, length and hint checks, `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed; the generated `Curriculum.json` is up to date. No Unity checks apply to
this content-only change.

### JL-040 `a2.forms-and-changes` can-do statements and hints

Added seven lesson-specific Russian can-do statements with English examples from answers in lessons 1–7. Each starts
with an infinitive, matches an answer from its lesson and is within the 110-character limit; lengths are 74, 83, 77, 75,
74, 58 and 80 characters. Rewrote the `.10` hint and its review-context hint to guide the learner without either
accepted
answer. The targeted statement-count, infinitive, lesson-answer, length and hint checks,
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed;
the generated `Curriculum.json` is up to date. No Unity checks apply to this content-only change.

### JL-039 `a2.experience` can-do statements

Added seven lesson-specific Russian can-do statements with English examples from answers in lessons 1–7. Each starts
with an infinitive, matches an answer from its lesson and is within the 110-character limit; lengths are 52, 59, 67, 61,
62, 65 and 82 characters. The targeted statement-count, infinitive, lesson-answer and length check,
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed;
the generated `Curriculum.json` is up to date. No Unity checks apply to this content-only change.

### JL-038 `a2.everyday-words` can-do statements

Added seven lesson-specific Russian can-do statements with English examples from answers in lessons 1–7. Each starts
with an infinitive, matches an answer from its lesson and is within the 110-character limit; lengths are 62, 75, 53, 97,
65, 73 and 48 characters. The targeted statement-count, infinitive, lesson-answer and length check,
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed; the generated `Curriculum.json` is up to date. No Unity checks apply to
this content-only change.

### JL-037 `a2.everyday-phrasal` can-do statements and hint

Added seven lesson-specific Russian can-do statements with English examples from answers in lessons 1–7. Each starts
with an infinitive, matches an answer from its lesson and is within the 110-character limit; lengths are 55, 52, 58, 63,
82, 80 and 56 characters. Rewrote the `.07` hint to direct learners to the submission deadline without giving the
answer.
The targeted statement-count, infinitive, lesson-answer, length and hint checks, `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed; the generated `Curriculum.json`
is
up to date. No Unity checks apply to this content-only change.

### JL-036 `a2.everyday-expressions` can-do statements

Added seven lesson-specific Russian can-do statements with English examples from answers in lessons 1–7. Each starts
with an infinitive, matches an answer from its lesson and is within the 110-character limit; lengths are 43, 74, 70, 69,
77, 71 and 66 characters. The targeted statement-count, infinitive, lesson-answer and length check,
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed;
the generated `Curriculum.json` is up to date. No Unity checks apply to this content-only change.

### JL-035 `a2.during-outage` can-do statements and hints

Added seven lesson-specific Russian can-do statements with English examples from lessons 1–7. Each starts with an
infinitive, maps to its matching lesson and is within the 110-character limit; lengths are 43, 43, 74, 97, 81, 74 and
70 characters. Rewrote the hint for `.03` and its review-context hint so they guide the learner to Past Continuous
without containing the answer. The targeted count, infinitive, lesson-example, length and hint checks,
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed;
`Curriculum.json` is up to date. No Unity checks apply to this content-only change.

### JL-034 `a2.delivery-update` can-do statements and hint

Added seven lesson-specific Russian can-do statements with English examples from lessons 1–7. Manual review confirmed
that
each starts with an infinitive, matches its lesson and stays within the 110-character limit; the lesson 2 sentence fills
the authored `tracking number` gap. Rewrote the `.04` hint to cue the past-participle rule without giving the accepted
answer. `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check`
passed; the generated `Curriculum.json` is up to date. Test runners were not run during the temporary testing pause. No
Unity checks apply to this content-only change.

### JL-033 `a2.delays-luggage` can-do statements

Added seven lesson-specific Russian can-do statements with English examples from lessons 1–7. The targeted check
confirmed seven entries in order, infinitive starts, each example in its matching lesson and lengths of 71, 54, 53, 60,
81, 58 and 94 characters. `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed; the generated `Curriculum.json` is up to date. No Unity checks apply to
this content-only change.

### JL-032 `a2.conversation` can-do statements — escalated

An initial seven-statement draft passed `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` before a later review found that one statement did not start with an infinitive.
The first inline targeted-check command was mangled by PowerShell quoting; the second raised `AssertionError` without
identifying the failed predicate. The content edit was reverted rather than accepted without reliable evidence for
lesson
mapping, infinitive starts and the 110-character limit. After rollback, `python Tools/Build-Content.py` regenerated the
catalogue and `python Tools/Build-Content.py --check` passed; `Curriculum.json` is up to date. No Unity checks apply to
this reverted content-only attempt. A later Sonnet retry failed before assertions twice: PowerShell stripped string
literals
from the first inline audit command, and the follow-up used the misspelled JSON key `exercives` and raised `KeyError`.
The
trial source edit was reverted; JL-032 remains open and is escalated to `Opus / Astra`.

### JL-031 `a2.choosing-flat` can-do statements and answer length

Added seven lesson-specific Russian can-do statements with English examples from their lessons. Each starts with an
infinitive and is within the 110-character limit. Lengthened all three incorrect options for
`a2.choosing-flat.within-walking-distance`; each is now at least as long as the correct answer, while the full sentence
structure makes each distractor grammatically unsuitable. The targeted lesson, infinitive, example, length and answer-
option checks, `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed; the generated `Curriculum.json` is up to date. No Unity checks apply to
this content-only change.

### JL-030 `a2.change-booking` can-do statements

Added seven lesson-specific Russian can-do statements with English examples from their lessons. Each starts with an
infinitive; their lengths are 67, 55, 75, 60, 66, 79 and 60 characters. The targeted check confirmed the lesson
mapping, infinitive prefixes, English lesson tokens and 110-character limit. `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed; the generated `Curriculum.json`
is
up to date. No Unity checks apply to this content-only change.

### JL-029 `a1.workplace` can-do statements and hints

Added five lesson-specific can-do statements with English examples from their lessons. Each starts with a Russian
infinitive; their lengths are 59, 52, 54, 44 and 46 characters. Rewrote the hint for `.12` and its review context so
they guide a polite response without containing an accepted answer. The targeted can-do and hint check,
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed;
the generated `Curriculum.json` is up to date. No Unity checks apply to this content-only change.

### JL-027 `a1.weekend-hobbies` can-do statements

Added six lesson-specific can-do statements, each starting with a Russian infinitive and including an English example
from that lesson. Their lengths are 40, 59, 75, 72, 48 and 64 characters. `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed; the generated `Curriculum.json`
is
up to date. No Unity checks apply to this content-only change.

### JL-024 `a1.services` can-do statements

Added five lesson-specific can-do statements, each starting with a Russian infinitive and including an English example
from that lesson. All are within the 110-character limit. `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed; the generated `Curriculum.json`
is
up to date. No Unity checks apply to this content-only change.

### JL-023 `a1.routines` can-do statements

Added five lesson-specific can-do statements, each starting with a Russian infinitive and including an English example
from that lesson. Their lengths are 56, 60, 52, 70 and 51 characters. `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed; the generated `Curriculum.json`
is
up to date. No Unity checks apply to this content-only change.

### JL-025 `a1.shop-size` can-do statements

Added six lesson-specific Russian can-do statements with English examples from their lessons. Each begins with an
infinitive and is within the 110-character limit (maximum 75). The targeted audit confirmed the six lesson mappings,
source examples, infinitive starts and length limit. `python Tools/Build-Content.py`, `python Tools/Validate-Content.py`
and `python Tools/Build-Content.py --check` passed; the generated `Curriculum.json` is up to date. Test runners were not
run during the temporary testing pause. No Unity checks apply to this content-only change.

### JL-028 `a1.work-messages` can-do statements

Added five lesson-specific Russian can-do statements with English examples from their lessons. Each begins with an
infinitive and is within the 110-character limit. The targeted audit confirmed the five lesson mappings, source
examples,
infinitive starts and length limit. `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed; the generated `Curriculum.json` is up to date. Test runners were not run
during the temporary testing pause. No Unity checks apply to this content-only change.

### JL-021 `a1.question-words` can-do statements

Added five lesson-specific can-do statements, each starting with a Russian infinitive and including an English example
from that lesson. Their lengths are 47, 72, 48, 48 and 51 characters. `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed; the generated `Curriculum.json`
is
up to date. No Unity checks apply to this content-only change.

### JL-019 `a1.ordering-food` can-do statements

Added four lesson-specific can-do statements, each starting with a Russian infinitive and including an English example
from that lesson. All are within the 110-character limit. `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed; the generated `Curriculum.json`
is
up to date. A targeted check confirmed the count, infinitive prefix and length limit. No Unity checks apply to this
content-only change.

### JL-017 `a1.numbers-money` can-do statements

Added five lesson-specific Russian can-do statements with English examples from their lessons. Each starts with an
infinitive; all are within the 110-character limit (maximum 83). The targeted check confirmed the count, lesson mapping,
infinitive starts, example text and limit. `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed; the generated `Curriculum.json` is up to date. Test runners were not run
during the temporary testing pause. No Unity checks apply to this content-only change.

### JL-018 `a1.opening-hours` can-do statements

Added six lesson-specific Russian can-do statements with English examples from their lessons. Each starts with an
infinitive; all are within the 110-character limit (maximum 78). The targeted check confirmed the count, lesson mapping,
infinitive starts, example text and limit. `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed; the generated `Curriculum.json` is up to date. Test runners were not run
during the temporary testing pause. No Unity checks apply to this content-only change.

### JL-020 `a1.public-transport-actions` can-do statements

Added four lesson-specific Russian can-do statements with English examples from their lessons. Each starts with an
infinitive; all are within the 110-character limit (maximum 84). The targeted check confirmed the count, lesson mapping,
infinitive starts, example text and limit. `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed; the generated `Curriculum.json` is up to date. Test runners were not run
during the temporary testing pause. No Unity checks apply to this content-only change.

### JL-016 `a1.meet-up` can-do statements and hints

Added six lesson-specific can-do statements, each starting with a Russian infinitive and including an English example
from that lesson. Rewrote the answer-revealing hints for `.01` and `.04` without including their answers.
`python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed;
the generated `Curriculum.json` is up to date. No Unity checks apply to this content-only change.

### JL-015 `a1.introductions` can-do statements

Added five lesson-specific can-do statements, each starting with a Russian infinitive and including an English example
from that lesson. All are within the 110-character limit. `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed; the generated `Curriculum.json`
is
up to date. No Unity checks apply to this content-only change.

### JL-014 `a1.home-essentials` can-do statements

Added four lesson-specific can-do statements, each starting with a Russian infinitive and including an English example
from that lesson. `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed; the generated `Curriculum.json` is up to date. No Unity checks apply to
this content-only change.

### JL-012 `a1.getting-around` can-do statements

Added four lesson-specific can-do statements, each starting with a Russian infinitive and including an English example
from that lesson. All are within the 110-character limit. `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed; the generated `Curriculum.json`
is
up to date. No Unity checks apply to this content-only change.

### JL-011 `a1.food-shopping` can-do statements

Added five lesson-specific can-do statements, each starting with a Russian infinitive and including an English example
from that lesson. All are within the 110-character limit. `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed; the generated `Curriculum.json`
is
up to date. No Unity checks apply to this content-only change.

### JL-010 `a1.family-people` can-do statements

Added five lesson-specific can-do statements, each starting with a Russian infinitive and including English examples
from that lesson. All are within the 110-character limit. `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed; the generated `Curriculum.json`
is
up to date. No Unity checks apply to this content-only change.

### JL-009 `a1.everyday-words` can-do statements

Added four lesson-specific can-do statements, each starting with a Russian infinitive and including English examples
from that lesson. `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed; the generated `Curriculum.json` is up to date. No Unity checks apply to
this content-only change.

### JL-008 `a1.everyday-phrasal` can-do statements

Added four lesson-specific can-do statements, each starting with a Russian infinitive and including English examples
from that lesson. `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed; the generated `Curriculum.json` is up to date. No Unity checks apply to
this content-only change.

### JL-007 `a1.everyday-expressions` can-do statements

Added four lesson-specific can-do statements, each starting with a Russian infinitive and including an English example
from that lesson. `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed; the generated `Curriculum.json` is up to date. No Unity checks apply to
this content-only change.

### JL-006 `a1.dates-and-days` can-do statements

Added five lesson-specific can-do statements, each starting with a Russian infinitive and including an English example
from that lesson. The statements are 63, 63, 53, 35 and 62 characters long. `python Tools/Build-Content.py`,
`python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check` passed; the generated `Curriculum.json`
is
up to date. No Unity checks apply to this content-only change.

### JL-005 `a1.contact-details` can-do statements and hints

Added six lesson-specific can-do statements and rewrote the answer-revealing hints for `.03` and `.04`, including `.03`
's
review context. `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check`
passed; the generated `Curriculum.json` is up to date. No Unity checks apply to this content-only change.

### JL-004 `a1.classroom` can-do statements

Added five lesson-specific can-do statements, each starting with a Russian infinitive and including English examples
from that lesson. `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed; the generated `Curriculum.json` is up to date. No Unity checks apply to
this content-only change.

### JL-003 `a1.bus-vocabulary` can-do statements

Added four lesson-specific can-do statements, each starting with a Russian infinitive and including an English example
from that lesson. `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed; the generated `Curriculum.json` is up to date. No Unity checks apply to
this content-only change.

### JL-002 `a1.bus-stop` can-do statements

Added five lesson-specific can-do statements, each starting with a Russian infinitive and including an English example
from that lesson. `python Tools/Build-Content.py`, `python Tools/Validate-Content.py` and
`python Tools/Build-Content.py --check` passed; the generated `Curriculum.json` is up to date. No Unity checks apply to
this content-only change.

### JL-001 answer that stands out by length

After lengthening the three incorrect options for `a0.my-name.10`, `python Tools/Build-Content.py` and
`python Tools/Validate-Content.py` passed. `python Tools/Build-Content.py --check` passed and confirmed
`Curriculum.json`
is up to date. No Unity checks apply to this content-only change.

### LE-215 ListView exception

`git grep -l ListView -- Assets/_Project/Runtime` listed only `Everyday.uxml` and `ProgressPresenter.cs`. The matching
exception was added to `docs/06_TECH_DESIGN.md` after the no-`partial` statement. This documentation-only change does
not
require Unity or content checks.

### LE-211 one-off script cleanup

No references to the three deleted scripts were found in `Tools`, `.github` or `Assets`.
`python Tools/Validate-Content.py`
passed. The required task-record updates also appear in Git status, so it includes more than the three script deletions.

### LE-267 document sizes

PowerShell `Get-Item` measured `docs/VALIDATION.md`, `docs/09_FULL_BACKLOG.md`, `docs/06_TECH_DESIGN.md` and
`docs/02_GDD.md` at 294, 140, 51 and 64 KiB, respectively, rounded to the nearest KiB. The four figures in the root
`AGENTS.md` now match those measurements within 10%. No code or Unity checks apply to this documentation-only change.

### LE-285 hint button labels

`python Tools/Validate-Content.py` passed after the four hint action labels were prefixed with `Подсказка:`. No Unity
Editor, Player or device checks were run; the task changes localization text only.

### New look, fox and varied exercises (LE-268 to LE-299)

Checked on 23 December 2026 in Unity `7000.0.0b2`, driven through the editor's own MCP and command server; includes the
anime restyle (LE-300).

- EditMode passed **440/440**. PlayMode passed **83/83** after the last style change.
- `Validate-Content.py`, `Build-Content.py --check`, `Audit-Course.py`, `Audit-PilotGate.py` and
  `Test-ContentValidator.py` (**47/47**) passed.
- Viewed with an isolated save: Today, Settings, a lesson card, and a dialogue card before and after the
  answer at 1280x720; Today, Settings and a dialogue card at 600x720; a dialogue card at 960x540. The mission panel was
  viewed with injected state only; its real flow is covered by PlayMode tests.
- The 600x720 check found Today's plan and progress columns collapsed to zero height in compact layout. Fixed.
- One boot attempt logged a caught `NullReferenceException` in `EnglishBootstrap.Initialize` while the test runner was
  starting. It did not fail a test and was not reproduced; the cause is not established.
- The editor reported revoked Unity Personal and Asset Store licences during the session. Tests ran after the dialog
  closed.
- Not checked: the lesson result screen by eye, Player build, physical devices, animation battery and memory cost, sound
  balance by ear, screen readers and
  native review of the generated choices.

### Phase 1 learning flow (LE-219 to LE-228)

Unity `7000.0.0b2` compiled without errors; the full EditMode suite passed **424/424**. Content validation, the rebuilt
catalogue, `Test-ContentValidator.py` (**46/46**), `Audit-Course.py` and `Audit-PilotGate.py` passed.

| Simulation                       | Route after the run | Cards seen | Largest / final backlog | Short plans |
|----------------------------------|---------------------|-----------:|------------------------:|------------:|
| 5 minutes, 45 days, all correct  | `a0.family`         |         93 |                 72 / 73 |           0 |
| 10 minutes, 90 days, all correct | `a1.bus-stop`       |        374 |               320 / 325 |           0 |
| 15 minutes, 90 days, 20% errors  | `a1.room-viewing`   |        550 |               503 / 511 |           0 |

These numbers use the faster pace the user chose: up to two fifths of a plan stays new even with a large review queue,
about four new cards a day at 10 minutes. The queue therefore keeps growing with daily use and late reviews are taken in
priority order. The first setting (at most one fifth) gave 186 cards and a backlog of 36 in the 10-minute run. Neither
is
learner-validated. After the change the full EditMode suite passed **424/424** and PlayMode **79/79**.

Not run: manual live Play, Player build, device checks.

### LE-218 content gate

Before the fix, `Tools/Validate-Content.py` and `Tools/Build-Content.py --check` both failed on the 12 repeated
`statusCue` names in `Everyday.uxml`. The cues now use the `answer-feedback-cue` class, queried within their owning
button;
the validator still rejects duplicate UXML `name` attributes globally. After the fix, both content commands passed and
`Tools/Build-Content.py --check` confirmed that `Curriculum.json` is up to date. `Tools/Test-ContentValidator.py` passed
**44/44**, including an XML negative fixture with an accidental duplicate name. No Unity compilation or PlayMode tests
were run because the connected Editor status request timed out; no Player build or device check was run.

### Second full audit (LE-218 to LE-266)

Audit only: no product code or content changed.

| Check                                                                                   | Result                                                                                                                                                                            |
|-----------------------------------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `Tools/Validate-Content.py`                                                             | **FAIL**: duplicate UI name `statusCue` in `Everyday.uxml` (LE-218); the daily-word checks pass                                                                                   |
| `Tools/Build-Content.py --check`                                                        | **FAIL**: same assertion                                                                                                                                                          |
| `Tools/Test-ContentValidator.py`, `Tools/Test-PilotGateAudit.py`                        | **43/43** and **6/6** passed                                                                                                                                                      |
| `Tools/Audit-Course.py`, `Tools/Audit-PilotGate.py`                                     | Passed                                                                                                                                                                            |
| Today simulation in the Unity `7000.0.0b2` Editor, 41 daily sessions, in-memory profile | 10 minutes, all correct: route stayed at `a0.hello`, 250 cards seen, 232 due. 15 minutes, 80% correct: same route, 371 seen, 357 due. Both drew A1-B2 cards during the first week |

The simulation did not include personal words or completed missions and recorded no mapped-skill evidence, so it
measures
the unmapped-card path only. Course counts in the tasks come from scripts and need triage. Design findings come from the
UXML, USS and existing store captures. Not run: EditMode and PlayMode suites, live Play, new captures, Player builds and
device checks; another session was using the Editor.

### Required local Unity EditMode gate

The current [content-checks workflow](../.github/workflows/content-checks.yml) invokes `Tools/Run-Checks.ps1` without
`-Unity`, so Unity tests do not run in CI. Until CI runs the Unity Test Framework, require
`.\Tools\Run-Checks.ps1 -Unity -SkipPlayMode` locally before merging. This executes the repository checks and Unity
EditMode
suite while intentionally omitting PlayMode; `Tools/Run-Checks.ps1` uses the ready Editor or falls back to Unity batch
mode. A prior recorded run on 22 December 2026 passed **9/9**, including EditMode **405/405**. No Unity suite was run
for
this documentation update because the connected Editor did not answer its status request.

### LE-179 measured theme contrast

Unity `7000.0.0b2` `script recompile` reported `up_to_date`; PlayMode `BodyTextMeetsContrastTargetAcrossAllThemes`
passed **1/1**. The palette audit applied WCAG relative-luminance calculations to core text roles on four surfaces,
semantic and
accent text on translucent backgrounds, button labels, and text over the maximum output of each illustration tint.

| Theme    | Minimum ratio | Lowest tested pairing                                 |
|----------|--------------:|-------------------------------------------------------|
| Midnight |        5.03:1 | `--on-accent` on `--accent`                           |
| Ocean    |        5.24:1 | `--text-3` on `--surface-3`                           |
| Forest   |        5.23:1 | `--text-3` on `--surface-3`                           |
| Ember    |        5.24:1 | `--text-3` on `--surface-3`                           |
| Daylight |        5.11:1 | `--accent-text` on `--accent-soft` over `--surface-3` |

No tested pairing fell below **4.5:1**. The illustration check uses the CSS tint as a conservative brightest-pixel
bound,
not rendered screenshot sampling. No full test suite, Player build, device verification or screenshot review was run.

### LE-178 color-independent answer feedback

Unity `7000.0.0b2` recompiled with no errors. Before the fix, `ChoiceFeedbackUsesTextMarkers` and
`MatchingPairsLockEachRightPairAndSaveOneGuidedAttempt` failed because the correct choice and matched pair had no text
marker. After the fix, `ChoiceFeedbackUsesTextMarkers`, `MatchingPairsLockEachRightPairAndSaveOneGuidedAttempt` and
`AWrongPairIsMarkedCountedAndSavedAsAMistake` passed **1/1** each; the full affected `ExerciseInteractionPlayModeTests`
and `MatchingPairPlayModeTests` fixtures passed **11/11** and **4/4**. The assertions verify visible `✓`/`×` markers and
transient mismatch cleanup. No full EditMode/PlayMode suite, Player build, physical-device check or screenshot review
was
run.

### LE-177 visible keyboard focus

Unity `7000.0.0b2` `VisibleFocusPlayModeTests` failed **1/1** before the fix: all nine ScrollViews lacked a keyboard tab
stop, and Foldout, DropdownField, Progress ScrollView and Toggle lacked the required 2px accent border in each of five
themes. After the UXML focus stops and USS rules were added, the regression passed **1/1**; `SettingsThemePlayModeTests`
passed **1/1** and `ResponsiveLayoutPlayModeTests` passed **3/3**. The test reveals the Android-only reminder Toggle in
the
Editor to verify shared styling. No full EditMode/PlayMode suite, Android Player, physical device or screenshot review
was
run. Console ground truth showed zero current errors and one warning; the retained log includes the known Entities
warning
about unloading the last `App.unity` scene during test teardown.

### LE-176 keyboard accessibility

Unity `7000.0.0b2` recompiled successfully. Before the fix, `EscapeClosesProgressAndReturnsToHome` failed because
Progress
remained visible after Escape, and `AlphaOneSelectsFirstChoice` failed because the answer was not submitted. After the
fix,
`ExerciseInteractionPlayModeTests` passed **10/10**, covering top-row 1–4 and a keypad number, and
`MainNavigationPlayModeTests` passed **3/3**, including Escape from Progress. Only these focused PlayMode fixtures were
run;
the full EditMode/PlayMode suites, Player build, device verification and graphical review were not run.

### LE-154 documentation consolidation

Historical verification entries are grouped by project milestone. Closed backlog records retain outcomes, evidence and
limits; explanatory prose in `docs/03_LEARNING_DESIGN.md`–`docs/06_TECH_DESIGN.md` and `docs/09_FULL_BACKLOG.md` is
English, while Russian learner-facing examples and interface labels are preserved. `git diff --check` passed. This was a
documentation-only change; Unity tests, compilation, Player builds and device checks were not run.

### LE-175 localized Boot errors

Unity `7000.0.0b2` recompiled with `compilationFailed:false`. Before the fix,
`BootErrorFallbackDoesNotExposeExceptionDetails`
failed because the formatter appended the content-pack diagnostic to its fallback, and
`BootRetryAfterPartialInitializationCreatesOneOwner` failed because the Boot screen showed `Object reference not set...`
under its localized message. After the fix, `ContentPackManifestTests` passed **10/10** and the PlayMode retry test
passed **1/1**. Boot initialization and recovery now display only the localized error or the authored fallback;
`Debug.LogException`
continues to retain full exception details in the log. Console ground truth retained one current error from the
deliberately
injected initialization exception and one warning; the warning was not triaged. No Player build or device verification
was
run.

### LE-153 Player builds and responsive viewport smoke

Unity `7000.0.0b2` PlayMode `ResponsiveLayoutPlayModeTests` passed **3/3** for UI root sizes `600×720`, `960×540` and
`1280×720`. The tests verify responsive `compact`/`short` classes and keep primary Today/Practice/Progress controls
within the authored root. The `StandaloneWindows64` build succeeded with **0 errors**, **8 warnings**, **154,514,592
bytes**, and the Android APK build succeeded with **0 errors**, **10 warnings**, **1,334,055,837 bytes**.

The Windows x64 Player ran with `-batchmode -nographics` from a temporary Boot scene configured with an isolated save
directory. It logged `LE153_SMOKE_READY` after the App `homeScreen` became visible and exited with code **0**; no save
directory or files were created. The Player log contained non-fatal `Curl error 6` messages for unavailable Unity cloud
endpoints. The Android build reported an Android 16 large-screen app-category/orientation warning among its 10 warnings.
No Android device install, physical viewport/touch check, graphical Player review, or release/signing build was
performed.
The PlayMode viewport cases resize the UI root and do not replace physical-display validation.

### LE-148 curriculum load budget

Unity `7000.0.0b2` measured one Boot load in the already-running Editor and one Windows x64 Player process. Resource
measurements include `Resources.Load`, text access and JSON deserialization; `Curriculum.Validate` is timed separately.
The budget in `docs/06_TECH_DESIGN.md` is 1,000 ms and 128 MiB of managed allocations for the combined operations.

| Environment        |         Curriculum load | Vocabulary reference load | Curriculum validation | Combined time / allocated memory | Retained managed-heap delta |
|--------------------|------------------------:|--------------------------:|----------------------:|---------------------------------:|----------------------------:|
| Editor             | 104.010 ms / 22.746 MiB |     28.448 ms / 4.855 MiB | 46.530 ms / 4.791 MiB |          178.988 ms / 32.392 MiB |                   9.760 MiB |
| Windows x64 Player |  79.344 ms / 22.661 MiB |     17.743 ms / 4.855 MiB | 63.935 ms / 4.795 MiB |          161.022 ms / 32.311 MiB |                   9.676 MiB |

Allocated memory uses `GC.GetAllocatedBytesForCurrentThread`; retained deltas use `GC.GetTotalMemory(true)` before and
after each stage and exclude native allocations. Both samples are below budget, so the corpus remains unsplit by CEFR.
The Player log (`TestResults/LE148-content-load-20261222/player.log`) shows successful content loading and validation,
plus two `Curl error 6` messages because Unity cloud config/CDP hosts could not resolve; there were no content or Boot
exceptions. Final Editor ground truth reported `compilationFailed:false`, 0 current errors and 8 warnings. The Player
ran
with `-batchmode -nographics` and an isolated save-directory override; Boot wrote no saves. These are single-run content
load samples, not cold-Editor, Android, device, graphics, or UI-interaction verification. No automated test suite was
run.

### LE-174 picture vocabulary catalog

Unity `7000.0.0b2` recompiled with `compilationFailed:false`. `PictureVocabularyCatalogTests` passed **5/5**, including
validation of the built-in catalog and rejection of empty, duplicate-ID, unknown-theme, negative-rank and invalid-image
data. The picture vocabulary PlayMode flow passed **1/1** after Boot began injecting the validated catalog into
`EverydayView`. The combined EditMode+PlayMode suite passed **476/476** with no failed, skipped or inconclusive tests.
`Tools/Validate-Content.py` passed (145 units / 5,613 exercises). Console ground truth reported two current errors and
34 warnings; the errors were the expected partial-initialization and damaged-profile recovery fixtures, and compilation
did not fail. No Player build or device verification was run.

### LE-173 plan focus in checkpoints

Unity `7000.0.0b2` recompiled with `compilationFailed:false`. The new
`PlannedCheckpointRetainsFocusAcrossSaveAndRestore`
test failed before the fix (`Expected: "work"`, `But was: null`) and passed **1/1** after `LessonSession.CopyPlan` began
copying `focus`; it checks checkpoint save, restore and a subsequent save. `PlannedSessionExecutionTests` passed
**5/5**,
`SessionCheckpointTests` passed **8/8**, and the combined EditMode+PlayMode suite passed **471/471** with no failed,
skipped or inconclusive tests. `Tools/Validate-Content.py` passed (145 units / 5,613 exercises). The run left two
current
Console errors from damaged-settings/profile recovery fixtures; compilation succeeded. No Player build or device
verification was run.

### LE-172 learning-progress export decision

Unity `7000.0.0b2` recompiled with `compilationFailed:false`. `SkillProfileRepositoryTests` passed **8/8** and the
combined EditMode+PlayMode suite passed **470/470** with no failed, skipped or inconclusive tests.
`Tools/Validate-Content.py`
passed (145 units / 5,613 exercises). A Runtime search found no remaining references to the removed learning-profile
transfer or v1-to-v2 migration code. The run left two current Console errors from damaged-save recovery fixtures; three
additional AssetDatabase refresh assertions were logged by the Unity Pipeline recompile command. No compilation failure
was reported. No Player build or device verification was run.

### LE-170 Android notification permission

Unity `7000.0.0b2` `DeniedPermissionDoesNotScheduleNotifications` failed when the permission guard was removed: the
denied fake scheduler received scheduled notifications. After restoring the permission check, the same EditMode test
passed **1/1**. The combined EditMode+PlayMode suite passed **478/478** with no failed, skipped or inconclusive tests;
its PlayMode coverage verifies that denial leaves the toggle and saved setting off, and that revocation on app resume
cancels the schedule and resets a previously enabled setting. `Tools/Validate-Content.py` passed, including daily-word
notification localization. The final Console status reported **0** current errors; the query returned **49 warnings**,
primarily package/compiler analyzer notices, which were not individually triaged. No Android Player build, device
permission-dialog or notification-delivery check was run.

### LE-171 daily-word schedule batching

Unity `7000.0.0b2` PlayMode `DailyWordScheduleWorkSpreadsAcrossFrames` reproduced the prior behavior: all 365 cancels
and
all 365 schedule calls happened in one frame, and the test failed. After batching work into groups of 32 separated by
Unity frame yields, the regression passed **1/1** and confirmed both cancellation and scheduling span multiple frames.
`DailyWordTests` passed **9/9**, `TodaySettingsPlayModeTests` passed **5/5**, and the combined EditMode+PlayMode suite
passed **479/479** with no failed, skipped or inconclusive tests. Unity `7000.0.0b2` compilation succeeded. The run left
two Console errors from save-recovery tests that load damaged profiles; no compilation error was reported. No Android
Player build, device performance measurement or notification-delivery check was run.

### LE-169 active practice time

Unity `7000.0.0b2` recompiled with `compilationFailed:false`. `WeeklyReviewTests` passed **9/9**,
`MatchingPairPlayModeTests`
passed **4/4**, and the combined EditMode+PlayMode suite passed **475/475** with no failed, skipped or inconclusive
tests.
The fake-clock regression failed on the previous accumulation logic (**120 seconds** instead of **60 seconds**) and
passed
after the fix. New EditMode cases cover idle timeout, input-triggered resume and persistent focus suspension; the
PlayMode
case verifies no accrual through one simulated unfocused hour and resumption after a `PointerDownEvent`. The content
checks `Tools/Build-Content.py --check`, `Tools/Validate-Content.py` and `Tools/Test-ContentValidator.py` (**43/43**)
passed;
`Curriculum.json` remains up to date at 145 units / 5,613 exercises. Two expected error entries from intentionally
damaged
settings/profile recovery fixtures were captured during the full suite; final Console ground truth reports **0** current
errors and no error entries since the test run. No Player build, device verification or separate manual Play check was
run.

### LE-164 weekly-review save regression

Unity `7000.0.0b2` connected Editor: `MatchingPairPlayModeTests` passed **2/2** (0 failed, skipped or inconclusive),
including `MatchingPairsCompleteWhileWeeklyReviewWriteIsHeld`. The held weekly-review write remained pending while the
pairs exercise completed and was released by test cleanup. This was a targeted PlayMode fixture only; the full suites,
Player build and device checks were not run for LE-164.

### LE-168 async UI failure handling

Unity `7000.0.0b2` connected Editor: the final combined EditMode+PlayMode run passed **471/471** (0 failed, skipped or
inconclusive). The first full run had two mission-continuation timeouts after navigation was moved into a callback that
ran while the busy state was active; restoring navigation after busy-state release resolved them. Four new PlayMode
cases cover mission evaluation, personal-vocabulary persistence, vocabulary return and view completion failures;
failure handlers log `Exception.ToString()` and show retryable or safe UI states. The Console retains errors from the
intentional damaged-boot/save recovery fixtures (`BootInitializationTests`, `SaveRecoveryPlayModeTests`); these tests
passed. No Player build, device verification or manual Play check was run.

### P1 audit fixes (LE-160–LE-163, LE-165–LE-167)

EditMode 408/408, PlayMode 59/59 and `Tools/Validate-Content.py` passed in the open Editor. New coverage:
`CheckpointChoiceTests`, `SaveRecoveryPlayModeTests`. No Player build, device, manual Play or visual check of the
recovery button; the checkpoint choice has no restart-level PlayMode test.

22 December 2026 · Audit follow-up (LE-155, LE-156, LE-187). The background weekly-review save set the global busy
state and failed 9 of 55 PlayMode tests; it now uses its own guard. Unity `7000.0.0b2`: PlayMode **55/55** three
consecutive times, EditMode **405/405**, and the content checks in `Tools/Run-Checks.ps1` passed. No Player build,
device check or manual Play was run for these changes.

22 December 2026 · LE-143. `Tools/Run-Checks.ps1 -Unity -SkipPlayMode` passed **9/9**, including Python/content
checks, audits, whitespace and Unity `7000.0.0b2` EditMode **405/405**. The combined `-Unity` invocation did not
retrieve a PlayMode summary; a separate Unity PlayMode run completed **55/55** with 0 failures, skips or inconclusive
results and no reported errors or warnings. `git diff --check` passed. No Player build, device verification or separate
interactive Play smoke was run.

22 December 2026 · Mission fixture follow-up. Unity `7000.0.0b2` compiled the test assemblies without errors.
`MissionCatalogPlayabilityTests` passed **4/4** and the remaining `MissionSessionTests` passed **12/12** (16 total
across both fixtures). `git diff --check` passed and the new `.meta` GUID is unique. This was a focused EditMode run,
not the full suite; remaining mission flows, plan and checkpoint tests still reside in `MissionSessionTests`. No Runtime
or content changes, full-suite run, Player build, device verification or manual Play check were part of this follow-up.

22 December 2026 · LE-159 closure. Unity `7000.0.0b2` compiled the test assemblies without errors.
`TodayOverviewPlayModeTests` passed **2/2**, `MainNavigationPlayModeTests` passed **2/2**, and
`ProgressDashboardPlayModeTests` passed **1/1** with isolated saves. They cover the always-visible Today overview, plan
goal and composition, selectable time budget, removal of the reveal control, navigation to a populated roadmap list and
preservation of skill-evidence distinctions. The implementation builds roadmap rows from `Curriculum.units` in authored
order. The Console reported **0 current errors**; one PlayMode teardown warning says Unity Entities cannot unload the
last loaded `App.unity` scene. The previous LE-159 content validation passed for 145 units / 5,613 exercises and was not
rerun because no content changed. No Player build, device verification, screenshot review or separate manual Play smoke
was run.

22 December 2026 · LE-144 follow-up. This follow-up supersedes the earlier LE-159 partial verification below. Unity
`7000.0.0b2` compiled the test assemblies; `Tools/Run-Checks.ps1 -Unity` passed **10/10**: Python syntax,
curriculum/source match, content validation, validator tests, pilot-gate tests, course and pilot audits, whitespace,
EditMode **405/405**, and PlayMode **55/55**. Unity Test Runner discovered **460** tests with **0** failed, skipped or
inconclusive, matching the prior 405/55 distribution recorded under LE-149. This test split changed no content, Runtime,
UXML/USS or scene assets. The existing Presenter/View layout is documented by `CODE_MAP.md` and LE-142. The Console
cursor returned no new errors or warnings after verification; the Editor retains one historical error and 29 warnings,
so zero-console-error status is not claimed. No Player build, device verification or manual Editor Play was run.

22 December 2026 · LE-159 (partial). Unity `7000.0.0b2` `unity recompile` succeeded before PlayMode test assembly
compilation. `TodayOverviewPlayModeTests` passed **2/2**, and `Tools/Validate-Content.py` passed (145 units / 5,613
exercises). A subsequent filtered `BootFlowTests` run could not complete: untracked `ColdRecallPlayModeTests.cs` reports
missing `System.IO` names, and untracked `MappedDialogueSelfReportPlayModeTests.cs` reports missing LINQ `Single`;
neither file was modified. The roadmap navigation assertion in `BootFlowTests` therefore remains unverified. No Player
build or screenshot review was run.

LE-149 practice deepening (2026-12-22): 59 B1/B2 units gained 2,419 cards (2,006 lexical targets, 413 practice
cards); the course has 5,613 exercises. `Run-Checks.ps1 -Unity` passed 10/10 (EditMode 405/405, PlayMode 55/55) on a
tree that also held uncommitted UI changes from a parallel session. Size assertions in the content tests now check the
original cards or a minimum. The content meta check skips hidden folders such as IDE `.idea`. New material is
structurally validated only: no native or editorial review, no interactive Play, no Player build.

22 December 2026 · Unity `7000.0.0b2` recompiled without errors; four B1 lesson-content checks passed individually and
the full EditMode suite passed **393/393**. `Tools/Validate-Content.py` passed (145 units / 3,572 exercises; 118
`validated`, 24 `reviewed`, 3 `draft`); `Tools/Test-ContentValidator.py` passed **43/43**.
`Tools/Build-Content.py --check` reported `Curriculum.json` up to date; the course and pilot audits passed. PlayMode,
Player build, device and screenshot checks were not run.

21 December 2026 · LE-158. Unity `7000.0.0b2` recompiled with no compile errors; the focused navigation test passed
**1/1**, and the full PlayMode `BootFlowTests` passed **53/53** with isolated saves. The checks cover the three main
navigation tabs, access to optional personal vocabulary from Practice, and blocked navigation while an entry is unsaved.
`Tools/Validate-Content.py` passed (145 units / 3,320 exercises). `Tools/Test-ContentValidator.py` passed **42/43**; its
remaining failure is the existing aggregate-source versus checked-in-catalogue byte mismatch also recorded under LE-157.
No content assets were changed. The Unity Console reported no compile errors or errors after the test run, and no new
UXML/USS import warnings were reported during recompilation. `git diff --check` passed. No Player build, device check or
screenshot review was run.

21 December 2026 · LE-157. Unity `7000.0.0b2` recompiled with no compile errors. All **55/55** PlayMode `BootFlowTests`
passed with isolated saves, including the Today/Practice navigation, details toggle, onboarding shortcut, learning,
review and save-failure flows. No UXML/USS import warnings were reported; the boot-retry fixture intentionally logged
its
expected `NullReferenceException` under `LogAssert.Expect`. `Tools/Validate-Content.py` passed (145 units / 3,320
exercises). `Tools/Test-ContentValidator.py` passed **42/43** because the aggregate content sources do not reproduce the
checked-in curriculum byte-for-byte. The full EditMode suite passed **397/404**; its seven failures compare staged
content
statuses and route counts with older test expectations. Content assets were not changed for this task.
`git diff --check`
passed. No Player build, device check or screenshot review was run.

21 December 2026 · LE-150, LE-151 and LE-152. `Tools/Run-Checks.ps1 -Unity` passed all ten checks: Python syntax,
Curriculum rebuilt byte-for-byte from `Content/`, content validation, validator tests (**41/41**), pilot-gate audit
tests, course and pilot-gate audits, `git diff --check`, EditMode **404/404** and PlayMode **54/54** in the open Unity
**7000.0.0b2** Editor with isolated saves. The catalogue now has 145 units (121 `validated`, 24 `reviewed`, no drafts),
21 missions with no drafts and 12 stories, two or more per level from A1 to C1. The new English text check passed
after the answer fixes listed under LE-151; its spelling list was reviewed word by word and no misspelling was found.
`validated` records automated checks only: no editorial, native-speaker or learner review took place, and the new
stories were not read in an interactive Play session. No Player build was run.

21 December 2026 · LE-145, LE-146 and LE-147. `Tools/Run-Checks.ps1 -Unity` passed all nine checks: Python syntax,
content validation, validator tests (**33/33**), pilot-gate audit tests, course and pilot-gate audits, `git diff
--check`, EditMode **404/404** and PlayMode **54/54** in the open Unity **7000.0.0b2** Editor with isolated saves,
after the twelve unused 2D, timeline, tutorial, collaboration and uGUI packages were removed and the Package Manager
resolved with zero console errors. `Tools/Build-Content.py` rebuilt `Curriculum.json` from the new `Content/` data
files byte-identically, including from a catalogue first rewritten in a different JSON layout, and `--check` passes.
The GitHub workflow has not run yet. No Player build or interactive Play session was run.

21 December 2026 · LE-142 and part of LE-143. Unity **7000.0.0b2** recompiled the presenter split with zero console
errors. In the open Editor the full EditMode suite passed **404/404**, including the seven new `CourseProgressTests`,
and the full PlayMode suite passed **54/54** with isolated saves. The Presentation, Bootstrap and test assemblies also
built with zero errors through their generated .NET projects. No Player build or interactive Play session was run.

21 December 2026 · LE-156 (partial). The `LearnEnglish.Core` and `LearnEnglish.Presentation` sources, including the
staged LE-142 presenters, compiled with zero errors using the .NET 10 Roslyn compiler against the Unity 7000.0.0b2
engine assemblies in a scratch directory. The seven `CourseProgressTests` passed in a scratch NUnit harness, not in the
Unity Test Runner. Content validation passed and `git diff --check` was clean. The open Editor stayed in a Play
session that this run did not start, so Editor recompilation, the Unity EditMode/PlayMode suites, USS/UXML import
warnings and an interactive Play check of the new progress UI were not run.

21 December 2026 · LE-141. Content validation and validator tests (**33/33**) passed, and `git diff --check` was
clean. Unity **7000.0.0b2** recompiled with zero errors. The full EditMode suite passed **397/397** in the open Editor.
The full PlayMode suite passed **52/54** with isolated saves.
`MissionKeyboardRestoresResponseFocusAndGuardsEnterAndEscape`
timed out and `PersonalVocabularySearchFavoriteEditAndDeleteRequireConfirmation` read the save file during an atomic
replace. Both passed when rerun alone, so they are tracked as flaky tests under LE-155. The boot failure fallback was
covered by the PlayMode boot error test; no Player build was run.

21 December 2026. The full curriculum builder ran twice and left the checked-in catalogue byte-identical.
It validated 145 units and 3,194 exercises, including 88 draft, 33 validated and 24 reviewed units. The 485
localization entries were preserved. Content validator tests passed **33/33**, pilot audit tests passed **6/6**,
and both the pilot and course audits passed. The course matrix has 12 partial and 12 gap outcomes.

Unity **7000.0.0b2** compiled with zero errors. The full EditMode suite passed **397/397**, including a completed
checkpoint test that blocks overlapping clears and retries an interrupted write without recording the answer again.
The full PlayMode suite passed **54/54** in a separate project copy with isolated saves. Its scenarios include
Boot to App, submitting an answer, using a hint, restarting, restoring progress and retrying persistence.

A Windows x64 Player build completed from the isolated project copy and included the enabled Boot and App scenes.
Reimporting `Everyday.uss` after correcting two unsupported properties returned a valid style sheet and produced
no new warnings. Existing Unity package, linked-source and API deprecation warnings remain outside this change.
An interactive Editor Play smoke with isolated saves reached App with one Boot owner and advancing frames at
1280 × 720 and 800 × 600. A second Play with domain reload disabled also reached App with one Boot owner and zero
console errors. Standalone Player interaction, physical-device checks and learner trials were outside this run.

For earlier results and scope decisions, see the [milestone archive](#archived-verification-by-milestone). Its counts
and
limitations describe the snapshots tested on those dates.

## Archived verification by milestone

Historical results below are grouped by the project milestone they support; a milestone may recur when dated records
interleave. Dates, test counts and limitations remain specific to the snapshot recorded.

### Milestone 9 — Production improvement plan (LE-119–LE-138)

19 December 2026 · LE-138 B1 route expansion. The next six draft B1 units in catalogue order—`b1.word-deadlines`,
`b1.phrasal-arrangements`, `b1.project-brief`, `b1.reported-update`, `b1.used-to` and `b1.travel-repair`—are now
`validated` in `Assets/_Project/Content/Resources/Curriculum.json`; `Tools/Build-Content.py` registers these stable IDs.
Exercise IDs and authored answers were unchanged. The updated route test first reproduced the gap (18 eligible B1 units,
below the required 24), then the focused `ContentPackDraftEligibilityTests` passed **7/7** against the imported Unity
resource. `python Tools\Validate-Content.py` passed: 145 units / 3,194 exercises (88 `draft`, 33 `validated`, 24
`reviewed`), 21 missions/transfers, 160 transcripts and 4 stories. `python Tools\Test-ContentValidator.py` passed
**31/31**; `python Tools\Audit-Course.py` passed with B1 at 13 `draft`, 14 `validated` and 10 `reviewed` (24/37
non-draft). All 24 outcome rows remain 12 `Gap` and 12 `Partial`; structural availability is not learner proficiency,
course-completion or outcome-mastery evidence. Unity Editor `7000.0.0b2` recompile returned `up_to_date`. Editor Play,
Player build, device checks and learner trials were not run because only structural publication metadata changed.

19 December 2026 · LE-137 B1 starter route publication. The first six draft B1 units in catalogue order—`b1.duration`,
`b1.conditions`, `b1.messages`, `b1.phrasal-actions`, `b1.phrasal-work` and `b1.collocations`—are now `validated` in
`Assets/_Project/Content/Resources/Curriculum.json`; `Tools/Build-Content.py` registers these stable IDs. Exercise IDs
and authored answers were unchanged. `python Tools\Validate-Content.py` passed: 145 units / 3,194 exercises (94 `draft`,
27 `validated`, 24 `reviewed`), 21 missions/transfers, 160 transcripts and 4 stories. `python
Tools\Test-ContentValidator.py` passed **31/31**; `python Tools\Audit-Course.py` passed with B1 at 19 `draft`, 8
`validated` and 10 `reviewed` (18/37 non-draft). All 24 matrix rows remain 12 `Gap` and 12 `Partial`; publication is
not learner proficiency or course-completion evidence.
Unity Editor `7000.0.0b2` recompile returned `up_to_date`; focused `ContentPackDraftEligibilityTests` passed **7/7**,
including the imported A2 and B1 route-order assertions. Editor Play, Player build, device checks and learner trials
were
not run because only structural publication metadata changed. A standalone `Build-Content.py` invocation emits the
103-unit base catalog and rewrites shared localization; it is not a full aggregate build. The complete resource was
restored and the modified LE-136 pack builders were rerun before these final checks. `git diff --check` is recorded
after
the task documentation update.

19 December 2026 · LE-136 mapped Reading/Writing practice. Added two authored exercises for each of the 12 A1–B2
Reading, Written Production and Written Interaction outcomes, using Reading-mode source texts and typed open responses
for
writing. The general-life, V1C communication and V1D applied-B2 builders regenerated their resources; each outcome now
has four mapped exercises in four distinct stable contexts. `Tools/Audit-Course.py` and focused Unity mapping tests
enforce
the four-context minimum. The rows remain `Partial` (12 Reading/Writing outcomes) and `Gap` (12 Listening/Spoken
outcomes); no learning evidence is inferred.
`python Tools\Build-GeneralLife.py`, `python Tools\Build-V1C-Communication.py` and
`python Tools\Build-V1D-AppliedB2.py` completed (6 units / 76, 50 and 52 exercises respectively).
`python Tools\Validate-Content.py` passed: 145 units / 3,194 exercises (100 `draft`, 21 `validated`, 24 `reviewed`),
21 missions/transfers, 160 transcripts and 4 stories. `python Tools\Test-ContentValidator.py` passed **31/31**.
`python Tools\Audit-Course.py` passed: all 12 Reading/Written Production/Written Interaction outcomes have four mapped
exercises in four distinct contexts; matrix status remains 12 `Partial` and 12 `Gap`.
Unity Editor `7000.0.0b2` recompile returned `up_to_date`; focused `SkillCatalogIndexTests` passed **16/16**. Editor
Play
loaded `Boot` → `App`, then stopped cleanly at `Boot`; Console ground truth after smoke was 0 current errors and
warnings.
Editor auto-tick was restored to its original disabled state. Full EditMode/PlayMode suites, Player build, device checks
and learner trials were not run; this is authored-context availability, not outcome mastery, delayed recall, course
completion or release-readiness evidence. `git diff --check` passed; Git reported only LF-to-CRLF notices for
`SkillCatalogIndexTests.cs`, `Audit-Course.py` and `ContentV1CCommunication.py`.

19 December 2026 · LE-135 A2 route publication. Marked the first six A2 draft units in catalogue order as `validated`
in `Assets/_Project/Content/Resources/Curriculum.json` and registered the same stable IDs in `Tools/Build-Content.py`:
`a2.past`, `a2.last-weekend`, `a2.past-continuous`, `a2.plans`, `a2.invitations` and `a2.experience`. Unit/exercise IDs
and authored answer sets were unchanged. `python Tools\Validate-Content.py` passed with 145 units / 3,170 exercises (100
`draft`, 21 `validated`, 24 `reviewed`); `python Tools\Test-ContentValidator.py` passed **31/31**;
`python Tools\Audit-Course.py` passed with A2 at 22 `draft`, 13 `validated` and 3 `reviewed` (16/38 non-draft). The
24 matrix outcomes remain 12 `Gap` and 12 `Partial`; these structural counts do not establish course completion or
proficiency.
Unity Editor `7000.0.0b2` script recompile succeeded without compile errors. The focused
`ContentPackDraftEligibilityTests` passed **6/6**; its new resource test loaded the imported curriculum and confirmed
that the six selected units lead the eligible A2 route. Console ground truth before and after the test run showed 0
current errors and 58 warnings. Editor Play, Player build, and device checks were not run because no runtime behavior
changed; no course-completion, learner-outcome, proficiency, or release-readiness evidence is claimed.

19 December 2026 · LE-134 A1 route publication. Marked the first five A1 draft units in route order as `validated` in
`Assets/_Project/Content/Resources/Curriculum.json` and registered the same stable IDs in `Tools/Build-Content.py`:
`a1.introductions`, `a1.numbers-money`, `a1.question-words`, `a1.routines` and `a1.services`. Exercise IDs and authored
answer sets were unchanged. `python Tools\Validate-Content.py` passed with 145 units / 3,170 exercises (106 `draft`,
15 `validated`, 24 `reviewed`); `python Tools\Test-ContentValidator.py` passed **31/31**; `python Tools\Audit-Course.py`
passed with A1 at 23 `draft`, 6 `validated`, and 0 `reviewed` units. The 24 matrix outcomes remain 12 `Gap` and 12
`Partial`; the inventory does not imply course completion or proficiency.
Unity Editor `7000.0.0b2` reported script recompile `up_to_date`; focused EditMode
`ContentPackDraftEligibilityTests` passed **5/5**. A direct Editor resource query confirmed that the first six
non-draft A1 entries are `a1.introductions`, `a1.numbers-money`, `a1.question-words`, `a1.routines`, `a1.services`, and
the previously validated `a1.rainy-walk`. Editor Play smoke loaded `Boot.unity` → `App.unity`, then returned to clean
`Boot.unity`; Console ground truth after smoke was 0 current errors and 0 current warnings. The isolated override
pointed
to the new LE-134 path, which remained absent; the original save override was restored, and the existing LE-090 test
save was unchanged. No Player build or device check was performed.

19 December 2026 · LE-124 Windows Player smoke. Unity Editor `7000.0.0b2` built
`StandaloneWindows64` to `Builds\LE-124-PC-20261219\EnglishEveryday.exe`: `Succeeded`, 154,015,898 bytes,
99,889 ms, 0 build errors and 6 warnings. The build contained `Boot.unity` and `App.unity`; its `Boot.unity`
save override was temporarily set to the previously absent `TestResults\LE-124-PC-20261219`. The original
override (`TestResults\manual-play\LE-090-isolated-20261215-2216`) was restored, and the scene is clean.
The standalone was launched windowed at 1280×720 and wrote only `settings-v1.json` and `weekly-review-v1.json`
to the synthetic folder; no course profile file was created. Its log shows Unity 7, Windows D3D12 and Input System
initialization with no application exception. Unity telemetry/service DNS requests failed with Curl error 6 for
`cdp.cloud.unity3d.com` and `config.uca.cloud.unity3d.com`; startup continued. The background session exposed no
activatable Player window, so direct Player keyboard/focus/scaling and profile edit/restart round-trip were not
verified. The log also contains a D3D12 info-queue query failure and two 4 KB unreleased-resource warnings at
shutdown. The full PlayMode suite passed **54/54** (0 failed, skipped or inconclusive) on isolated test saves; coverage
includes first launch, Boot retry, restart/resume, settings/profile persistence, mission keyboard focus and UI scale
1.0/1.25/1.5. Build warnings were four obsolete `EventBase.PreventDefault()` warnings in `EverydayView.cs` and two
`DEVELOPMENT_BUILD` symbol warnings in `ProfileRepository.cs`. After PlayMode, Editor Console ground truth showed 2
current errors and 4 warnings: one expected `NullReferenceException` from
`BootRetryAfterPartialInitializationCreatesOneOwner` (`LogAssert.Expect`) and a Unity `AppStatusBar` viewport
diagnostic; warnings came from intentional failure fixtures and PlayMode teardown. Compilation remained successful.
This is local PC QA evidence only; no real save, release readiness, device or proficiency claim follows.

19 December 2026 · LE-133 Unity regression closeout: Unity Editor `7000.0.0b2` (`60b2a45256de`).
`unity recompile '.' --timeout 1200` succeeded without compile errors. The full EditMode assembly command
`unity command test run --mode editor --async-tests true --filter-type Assembly --filter LearnEnglish.EditModeTests --timeout 1200`
completed **394/394** in 20.26 seconds; the full PlayMode command
`unity command test run --mode playmode --async-tests true --timeout 1200` completed **54/54** in 96.24 seconds.
Neither suite had failures, skips or inconclusive tests. PlayMode tests used isolated test save storage. Regression
expectations were updated for current authored Reading content, the 21-entry mission/transfers catalog, retained
independent recall, Boot retry services and the text-only diagnostics UI. No tests were disabled or assertions weakened.
A brief Editor Play smoke via
`unity --non-interactive command editor.playmode start --run-in-background false --timeout 120` loaded
`Boot.unity` → `App.unity` and displayed `Практика английского`; the EditorBuildSettings scene list contains both
`Assets/_Project/Scenes/Boot.unity` and `Assets/_Project/Scenes/App.unity`. Play stopped back at clean `Boot.unity`.
The `_saveDirectoryOverride` was set in memory to `TestResults\LE-133-PlaySmoke-20261219`; that directory was not
created, and the scene was not saved; exiting Play restored the prior in-memory override. Console ground truth after
smoke was 0 current errors and 0 current warnings. After the EditMode rerun it was 0 errors and 3 warnings: the new
warning entries concerned missing primary/backup copies for personal-vocabulary, settings and weekly-review slots; no
new UI import warning or error was recorded. Retained history contains older SVG `currentColor` import errors and
earlier test/save logs. No Player build, real personal save, Android/device validation or course/learner outcome
evidence
was produced. `git diff --check` passed.

19 December 2026 · Project and task-backlog audit: `python Tools\Audit-Course.py` passed with 24 A1–B2 outcomes (12
`Gap`, 12 `Partial`) and two mapped exercises in two contexts for each Reading, Written Production and Written
Interaction outcome. `python Tools\Validate-Content.py` passed: 145 units / 3,170 exercises (111 `draft`, 10
`validated`, 24 `reviewed`), 21 missions/transfers (5 `draft`, 4 `validated`, 12 `reviewed`), 152 transcripts, 4 stories
and 1,000 daily-word entries. `python Tools\Test-ContentValidator.py` passed **31/31**. The audit found the A1 route
has 1 non-draft unit out of 29 and A2 has 10 out of 38; all twelve Reading/Writing outcomes remain `Partial`, and all
twelve Listening/Spoken outcomes remain `Gap`. These inventories are not course-completion or proficiency evidence.
Updated `TASKS.md`, `09_FULL_BACKLOG.md`, `07_ROADMAP.md` and `00_README.md`: LE-120/127/128 external evidence gates
were closed for current scope with criteria waived; LE-124 is independent and uses isolated synthetic save data; four
agent-executable tasks LE-133–LE-136 were added. There are no active `BLOCKED` tasks. No real save, physical device,
participant session, course completion or release readiness was verified. Unity compilation, EditMode/PlayMode,
Player build and actual Play were not run in this audit. The 18 December historical Unity run recorded 382/391 EditMode
and 50/54 PlayMode passes; at the time of this audit its failures had not been rechecked. The LE-133 closeout above
supersedes that open status.
Documentation checks: `git diff --check` passed with the existing LF-to-CRLF notice for `COURSE_OUTCOME_MATRIX.md`;
`git diff --cached --check` passed. Existing staged changes were preserved.

19 December 2026 · LE-126 scope waiver: By explicit user instruction, rights/manual recording checks, transcript and
intelligibility review, a lesson-specific completion-aware playback path, and mapped spoken activities are not required
for current task or release scope. LE-126 is closed administratively with those criteria waived, not satisfied; no
lesson audio, adapter or new activity was added. All twelve A1–B2 Listening/Spoken Production/Spoken Interaction rows
remain `Gap`. `python Tools\Audit-Course.py` passed: 24 matrix outcomes, 12 `Gap` and 12 `Partial`; this is an
inventory/status check, not course evidence. `git diff --check` passed with a Git LF-to-CRLF notice for
`COURSE_OUTCOME_MATRIX.md`; `git diff --cached --check` passed. No learning, full-course or release-readiness claim
follows from this decision. Documentation-only; no content/Unity tests or media checks were run.

19 December 2026 · LE-126 mission spoken-response cue: Updated `Assets/_Project/Localization/Resources/UIStrings.json`
to invite an optional spoken response to the NPC before the required text response used to continue the existing
mission. The copy states that spoken rehearsal needs no microphone; optional recording remains temporary self-check,
is not saved and is not assessed. Mission evaluation and evidence behavior are unchanged; no spoken evidence or mapped
outcome coverage was added, and all 12 Listening/Spoken Production/Spoken Interaction outcomes remain `Gap`.
`python -m json.tool Assets\_Project\Localization\Resources\UIStrings.json` passed;
`python Tools\Validate-Content.py` passed (145 units / 3,170 exercises, 152 transcripts, 1,000 daily-word entries);
Unity `7000.0.0b2` EditMode `ContentPackManifestTests.BuiltInLocalizationResourceHasValidEntries` passed **1/1**.
Console reported compilation idle/not failed, 0 current errors and 58 warnings. `git diff --check` and
`git diff --cached --check` passed. Actual Play, microphone/device checks, audio playback, manual audio review and
participant trials were not run; no learner outcome or course-completion claim is made.

19 December 2026 · LE-126 playback-contract check: Source review of `IWordSpeech`, `WindowsWordSpeech` and
`AndroidWordSpeech` found that `TrySpeak` reports request acceptance without exposing completion; Windows invokes
asynchronous speech and Android exposes only a Boolean bridge result. This port cannot gate lesson Listening evidence
on completed playback and remains a word-pronunciation feature. No code, media or matrix status changed; all 12
Listening/Spoken Production/Spoken Interaction outcomes remain `Gap`. This was a source/documentation check; no audio
was played and no tests were run.

19 December 2026 · LE-126 audio-service check: `UnityTemplates.txt` already includes `Modules/Core/Audio`, and
`LearnEnglish.Infrastructure.asmdef` references `RD.Audio`. Source review of `AudioService` and its notifications
confirmed separate `VoiceCompleted` and `VoiceStopped` events; natural completion is emitted only after the
`AudioSource` is neither playing nor loading. This can underpin a lesson-specific adapter, but no such adapter,
authored lesson cue/media or playback-gated exercise exists. No code, media or outcome status changed; all 12
Listening/Spoken Production/Spoken Interaction outcomes remain `Gap`. Documentation/source review only; Unity tests
and audio playback were not run.

19 December 2026 · LE-126 source/evidence audit: Repository inventory found no lesson audio files, `AudioManifest.json`
or curriculum audio IDs. Source review confirms transcript exercises use Reading, `ExerciseVariant.Validate` rejects
Listening exercises, `IWordSpeech` is the separate word-pronunciation port, and mission recording is transient
self-check; typed mission replies do not create spoken evidence. ADR-002 remains NO-GO for ASR, and no accent score or
speaking assessment is claimed. This audit originally left LE-126 open and listed media checks, a playback-gated
Listening path and mapped spoken activities as closure criteria. The later user scope decision waived those criteria
for current task/release work; it did not change the matrix, where all 12 A1–B2 Listening, Spoken Production and Spoken
Interaction rows remain `Gap`. No external media or listening/speaking evidence was added. No content/Unity tests, audio
playback, participant trials, course-completion or release checks were run for this documentation-only audit.

19 December 2026 · LE-126 spoken-practice UI disclosure: Updated `Assets/_Project/Localization/Resources/UIStrings.json`
so the lesson-intro copy identifies speech as optional, states that the temporary self-recording is not saved or
assessed,
and offers speaking without a microphone. This is a disclosure-only update to the existing manual self-check; it adds no
mapped spoken activity or learning evidence, and all 12 Listening/Spoken Production/Spoken Interaction outcomes remain
`Gap`. `python -m json.tool Assets\_Project\Localization\Resources\UIStrings.json` passed;
`python Tools\Validate-Content.py` passed (145 units / 3,170 exercises, 152 transcripts, 1,000 daily-word entries);
Unity `7000.0.0b2` EditMode `ContentPackManifestTests.BuiltInLocalizationResourceHasValidEntries` passed **1/1**.
Console reported compilation idle/not failed, 0 current errors and 58 warnings. Actual Play, microphone/device checks,
audio playback and manual audio review were not run.

19 December 2026 · LE-126 media-source check: Mozilla's
official [Common Voice datasets listing](https://commonvoice.mozilla.org/datasets)
labels Corpus 22 CC-0, but the general corpus is not level-mapped or lesson-ready. Tatoeba's
official [audio FAQ](https://tatoeba.org/en/faq)
states that audio licenses vary by recording and advises checking each license and crediting the contributor. No clip
was selected, downloaded or manually auditioned; source-level licensing therefore does not clear a lesson recording or
validate its transcript/intelligibility. No project media, code, or outcome status changed. This was source research;
Unity/content tests and audio playback were not run.

19 December 2026 · LE-125 content-task closeout: Current-tree checks passed: `python Tools\Validate-Content.py` (145
units / 3,170 exercises, 152 transcripts, 1,000 daily-word entries), `python Tools\Test-ContentValidator.py`
(**31/31**), and `python Tools\Audit-Course.py` (24 outcomes: 12 `Gap`, 12 `Partial`; two mapped exercises in two
distinct contexts for every A1–B2 Reading, Written Production and Written Interaction outcome). Updated
`docs/09_FULL_BACKLOG.md`, `docs/07_ROADMAP.md` and `docs/TASKS.md` to close LE-125 against its content-task criteria
and move the next priority to LE-126. The 12 Reading/Writing outcomes remain `Partial`; the 12 Listening/Speaking gaps
remain with LE-126. Actual learner delayed recall/transfer are unverified and will not be confirmed by the user; no
learning, course-completion or release-readiness claim is made. Unity compilation/tests, Player build, actual Play,
full-course walkthrough, participant trials and device checks were not run for this closeout.

19 December 2026 · LE-125 delayed-recall/transfer scope decision: The user will not provide confirmation of actual
learner delayed recall or transfer, and none will be requested or inferred. Updated `02_GDD.md`, `09_FULL_BACKLOG.md`,
`COURSE_OUTCOME_MATRIX.md` and `07_ROADMAP.md` to remove that external confirmation as a blocker for LE-125 content-task
closeout while keeping the outcomes unverified; this does not establish mastery or satisfy the separate
course-completion gate. `Audit-Course.py` passed: 24 matrix outcomes (12 `Gap`, 12 `Partial`) and two mapped exercises
in two distinct contexts for each A1–B2 Reading, Written Production and Written Interaction outcome. `git diff --check`
passed with an LF-to-CRLF notice for `COURSE_OUTCOME_MATRIX.md`; `git diff --cached --check` passed. Documentation-only;
content validation, Unity compilation/tests, Player build, actual Play, participant trials and device checks were not
run.

19 December 2026 · LE-125 A2 Reading depth: Refined the two existing mapped A2 Reading prompts in
`ContentV1AEveryday.py` to ask for two directly stated practical details (backpack price and extra rain-cover cost;
route turn and destination landmark), preserving their exercise IDs, contexts, and Reading channel. Rebuilt with
`Build-V1A-Everyday.py` (6 units / 48 exercises); no units, exercises, mappings, or publication statuses were added.
`Validate-Content.py` passed (145 units / 3,170 exercises, 152 transcripts, 1,000 daily-word entries);
`Test-ContentValidator.py` passed **31/31**; `Audit-Course.py` passed with 24 outcomes, 12 gaps / 12 partial outcomes,
and two mapped contexts per Reading, Written Production, and Written Interaction outcome. A2-R remains `Partial`: this
focused practice does not establish broad reading outcomes, transfer, or delayed recall. Unity compilation/tests, Player
build, full-course walkthrough, and device checks were not run for this content-only continuation.

19 December 2026 · LE-125 B1/B2 Reading depth: Refined four existing mapped Reading exercises in `ContentV1BWork.py` and
`ContentV1DAppliedB2.py`: B1 now practises a profile's main point and required-versus-optional details; B2 synthesizes
two audiences' needs and draws an evidence-bounded readiness conclusion. Rebuilt the existing bundles with
`Build-V1B-Work.py` and `Build-V1D-AppliedB2.py` (6 units / 48 exercises each); no units, exercises, mappings or
publication statuses were added. `Validate-Content.py` passed (145 units / 3,170 exercises, 152 transcripts);
`Test-ContentValidator.py` passed **31/31**; `Audit-Course.py` passed with 24 matrix rows, 12 gaps / 12 partial
outcomes, and two mapped contexts per Reading, Written Production and Written Interaction outcome. Generated resources
keep each reading passage in `transcript` and its question in `context`. These prompts deepen targeted practice but do
not establish broad reading outcomes, transfer or delayed recall; all 12 mapped rows remain `Partial`, and 12
listening/speaking gaps remain assigned to LE-126. Unity compilation/tests, Player build, full-course walkthrough and
device checks were not run for this content-only continuation.

19 December 2026 · LE-125 Reading evidence continuation: Added an opt-in `as_reading_source` path to `UnitKit.read` and
used it for the eight A1–B2 mapped reading exercises in `ContentGeneralLife.py`, `ContentV1AEveryday.py`,
`ContentV1BWork.py` and `ContentV1DAppliedB2.py`. Each resource now keeps its passage in `transcript` and the
independent question in `context`, so the exercise resolves as `Reading` evidence instead of typed Writing evidence.
Rebuilt with `Build-GeneralLife.py`, `Build-V1A-Everyday.py`, `Build-V1B-Work.py` and `Build-V1D-AppliedB2.py`.
`Validate-Content.py` passed (145 units / 3,170 exercises, 152 transcripts); `Test-ContentValidator.py` passed
**31/31**; `Audit-Course.py` passed with 12 gaps / 12 partial outcomes and two mapped contexts for each A1–B2 Reading,
Written Production and Written Interaction row. Unity `7000.0.0b2` recompile completed;
`SkillCatalogIndexTests.BuiltInReadingPracticeUsesTwoDistinctMappedContextsPerLevel` and
`AnswerEvaluationTests.TranscriptAnswerUsesReadingEvidenceWithoutPlaybackOrReveal` passed **1/1 each**. The second test
now awaits the normal persistence step before checking saved progress. Source inspection confirms
`EverydayView.RenderExercise` binds the passage and question separately. Console after the checks reports compilation
idle/not failed, 0 current errors and 58 current warnings. Unstaged `git diff --check` passed with line-ending notices;
`git diff --cached --check` still reports the untouched staged whitespace at `SkillSessionPlannerTests.cs:342`. All 12
Reading/Writing outcomes remain `Partial`; broad assessment, transfer and delayed recall are unverified, and 12
listening/speaking gaps remain assigned to LE-126. No full course, player build or device validation is claimed.

19 December 2026 · LE-125 continuation: Rebuilt the general-life authoring sources with two new A1 and two new A2
standalone typed-writing tasks; mapped two distinct contexts for each A1–B2 Reading, Written Production and Written
Interaction outcome. `python Tools\Build-GeneralLife.py` built 6 units / 58 exercises.
`python Tools\Validate-Content.py` passed (145 units / 3,170 exercises: 111 draft, 10 structurally validated, 24
reviewed; 21 missions/transfers; 144 transcripts; 4 stories; 1,000 daily-word entries);
`python Tools\Test-ContentValidator.py` passed **31/31**; `python Tools\Audit-Course.py` passed and reports 24 matrix
rows, 12 gaps / 12 partial outcomes, and 2 mapped exercises / 2 distinct contexts for every R/WP/WI outcome. Unity
`7000.0.0b2` compilation completed with no errors (58 warnings); after final content regeneration `unity recompile`
returned `up_to_date`. The focused `BuiltIn` EditMode filter passed **7/7**, including Reading, Written Production and
Written Interaction mapping tests. Actual Play smoke reached `frameCount=172` with `playerLoopTicking=true`; after
stopping, Editor was ready, scene clean and Console reported 0 current errors. This verifies app startup and structural
mappings only: all 12 content-addressable outcomes remain `Partial` because authored exact answers do not establish
broad comprehension/writing, and transfer/delayed recall remain unverified. Twelve listening/speaking gaps remain
assigned to LE-126. No participant trials/findings, full-course walkthrough, Player build or device checks are claimed.

19 December 2026 · LE-125 partial progress: Added two open-response message contexts for each A1–B2 written-interaction
skill, with stable `SkillCatalog`/`LegacyProfileMappingManifest` mappings. Four existing units were structurally
validated; the B2 unit was already reviewed. `python Tools\Validate-Content.py` passed (145 units / 3,164 exercises: 111
draft, 10 validated, 24 reviewed; 21 missions/transfers; 144 transcripts; 4 stories; 1,000 daily-word entries);
`python Tools\Test-ContentValidator.py` passed **31/31**; `python Tools\Audit-Course.py` passed and reports 24 explicit
matrix rows, 12 gaps / 12 partial outcomes, and two distinct mapped contexts for each of A1-WI, A2-WI, B1-WI and B2-WI.
Unity `7000.0.0b2` recompile completed; EditMode
`SkillCatalogIndexTests.BuiltInWrittenInteractionPracticeUsesTwoDistinctMappedContexts` passed **1/1** and isolated
PlayMode `BootFlowTests.FirstLaunchWelcomeStartsFromZeroAndIsNotShownAgain` passed **1/1**. The isolated test save was
removed afterward. Console ground truth reports compilation idle/not failed and 0 current errors; one warning records
scene unload during PlayMode teardown. The Editor returned ready, Play Mode stopped and scene clean. This is a PlayMode
boot smoke, not a manual full-course Play walkthrough. All four WI outcomes remain `Partial`: authored-model matching
does not validate broad writing and delayed recall remains unverified. Listening/speaking evidence, participant trials,
Player build, Android/device checks and course completion remain unverified.

19 December 2026 · LE-123 scope decision and task/roadmap alignment: By explicit user decision, real-participant learner
trials will not be conducted. LE-123 is closed with participant evidence waived, not satisfied; LE-110 and optional
LE-116 are deferred. No participant sessions, findings or user-validation claims exist. This supersedes earlier records
that treated learner-trial evidence as satisfied or as a future gate; the GDD now records this as a limitation, not a
course-completion gate.

`python Tools\Audit-Course.py` passed against the current GDD and all 24 matrix rows. The A1–B2 inventory is A1 29
units/961 exercises, A2 38/1,450, B1 37/321 and B2 28/258; the matrix reports 14 gaps and 10 partial outcomes. Inventory
is not course-completion evidence. `python Tools\Validate-Content.py` passed (145 units / 3,164 exercises: 115 draft, 6
structurally validated, 24 reviewed; 21 missions/transfers; 4 stories; 1,000 daily-word entries);
`python Tools\Test-ContentValidator.py` passed **31/31**.

The unstaged `git diff --check` passed with line-ending notices. `git diff --cached --check` remains **NOT CLEAN**
because of pre-existing staged whitespace at `Assets/_Project/Tests/EditMode/SkillSessionPlannerTests.cs:342`; that
staged file was left untouched. Unity compilation, build, actual Play, Android device checks and participant trials were
not run in this task. These checks do not establish course completeness, user validation or release readiness.

19 December 2026 - LE-131 Tabler Outline catalog: Verified 868 cards in all 11 topics, 787 distinct Tabler Outline
assets, 277 NGSL-ranked entries and the bundled MIT license. The selection adds 581 terms and preserves 287 from the
Twemoji catalog, with 459 former cards present only in the external backup. Unity 7000.0.0b2 compiled successfully. All
787 SVGs load as UI Toolkit VectorImages with geometry. Initial import reported unsupported currentColor fills in six
original assets. Their fills and strokes now use explicit white and take the active theme tint. After reimport there
were no new errors. The focused picture-card PlayMode test passed, and the nine-test Vocabulary PlayMode run passed,
including search, topic filtering, My Words and persistence retry. Full content validation and all 31 validator tests
passed. The 787 SVGs weigh 301,343 bytes. SVGs, catalog and MIT text weigh 536,895 bytes together or 275,079 bytes in a
test ZIP. A player build and device-layout checks were not run.

19 December 2026 - LE-131 vocabulary expansion: Added 372 cards across 11 topics, including 34 selected using frequent
headwords from the bundled vocabulary reference. Verified all 746 SVGs byte-for-byte against the pinned Twemoji archive,
their GUID uniqueness, and the catalog-to-asset mapping. Unity 7000.0.0b2 loaded all 746 as VectorImages with non-empty
geometry. The isolated Words in Pictures PlayMode test passed with search, topic filters, saving to My Words, and
license rendering. Full content validation and all 31 validator tests passed. The 746 source SVGs total 1,313,645 bytes,
or 658,653 bytes in a test ZIP without Unity metadata. The full upstream archive contains 4,009 SVG files. Player and
device sizes were not measured.

18 December 2026 · LE-122 editorial gate removal: By user decision, editorial review is no longer required for content
publication or course completion. Story Reader now follows the existing non-draft eligibility policy, and a regression
test asserts that `validated` stories are available while `draft` stories remain hidden.
`python Tools\Validate-Content.py` passed (145 units / 3,164 exercises; 21 missions/transfers; 4 stories; 1,000
daily-word entries); `python Tools\Test-ContentValidator.py` passed **31/31**. The Unity 7000.0.0b2 targeted EditMode
invocation exited before test results were produced; no result XML exists, so the new Unity regression test and
compilation are **NOT RUN/NOT VERIFIED**. The same limitation prevented observing the test's pre-fix failure. The
unstaged `git diff --check` passed with an LF-to-CRLF notice for `docs/COURSE_OUTCOME_MATRIX.md`;
`git diff --cached --check` still reports pre-existing staged whitespace at `TwemojiGraphicsLicense.txt:52` and
`SkillSessionPlannerTests.cs:342`, which were left untouched. No reviewer evidence is claimed. Media-rights,
listening/speaking, device and release checks remain separate; learner trials are excluded by the 19 December scope
decision, with no learner evidence claimed.

18 December 2026 · LE-131 closure review: Re-inspected the picture-card catalog binding, topic/search filtering, My
Words handoff, and the PlayMode regression for browsing without progress mutation. `python Tools\Validate-Content.py`
passed for the current content pack and project checks; `python Tools\Test-ContentValidator.py` passed **31/31**. The
previously recorded focused Unity 7000.0.0b2 asset-import and Words in Pictures PlayMode checks are not rerun here. The
712-card/11-topic Twemoji catalog and CC BY 4.0 attribution are the current scope; legacy Flaticon
contributors/redistribution rights remain unknown and those assets are excluded. Independent editorial review and
physical-device layout checks were not run.

18 December 2026 · LE-130 software/catalog closure: Re-inspected the opt-in settings, route-level selection, schedule
refresh after lesson flow and application resume, and disable/cancel behavior.
`python Tools\Validate-Content.py --daily-word-catalog-only` passed: 1,000 entries (175 words + 25 phrasal verbs for
each A1–C1 level) and all eight notification localization keys. The focused Unity 7000.0.0b1 `DailyWordTests` result of
**8/8** is from the previously recorded run; it was not rerun in this documentation-only continuation. No Unity
compile/build/Play or Android permission/delivery/device check was run here. IPA accuracy and independent review remain
unverified; actual Android validation remains tracked by LE-127.

18 December 2026 · LE-121 current text-only media gate: Verified the current staged tree contains no bundled lesson
`.ogg` clips or `AudioManifest.json`, and `Curriculum.json` has no audio IDs, speech text or recording-voice fields.
`python Tools\Validate-Content.py` passed: 145 units / 3,164 exercises (115 draft, 6 structurally validated, 24
reviewed), 21 missions/transfers, 4 stories, 1,000 daily-word entries and all localization, UXML and build-scene checks.
`python Tools\Test-ContentValidator.py` passed **31/31**. These checks confirm structural validity of the text-only
pack, not old clip rights, listening quality, listening proficiency, native review or course completion. No Unity
compilation, tests, Player build, actual Play, device checks or audible-output review were run.

18 December 2026 ? LE-131 vector catalog: Verified 374 unmodified Twemoji SVGs and the CC BY 4.0 license against the
pinned upstream Git blobs. The SVGs preserve all 374 previous asset GUIDs, card IDs, translations and topics. Unity
7000.0.0b2 imported and loaded all 374 assets as UI Toolkit VectorImages with non-empty geometry. The isolated Words in
Pictures PlayMode test passed, including rendering, Nature filter and bilingual search, returning from My Words after
saving, and the in-app credit and license. PersonalVocabulary EditMode passed 17/17, content validation passed, and the
validator suite passed 31/31. Boot and App build scene checks passed. A temporary importer inspection caused a
diagnostic assertion during development. The subsequent import, geometry checks and tests ran without new console errors
or picture asset import warnings. Scoped working-tree git diff checks passed. Physical-device checks and a player build
were not run for this change.

18 December 2026 · LE-130 internal editorial pass. Reviewed all 1,000 expanded entries for practical usefulness,
intended level, part of speech, Russian gloss, duplicates and multiword-verb status. Corrected confirmed gloss/POS
errors and removed repeated same-sense terms; replaced `go home` with `get in`, `put away` with `grow up`, and
unsuitable or duplicate headwords with same-level/category alternatives including `access`, `career`, `credibility`,
`network`, `opportunity`, `oversee`, `prepare`, `serious` and `modern`. The targeted inventory check found 1,000 unique
IDs, no duplicate level/kind/term records, 175 words + 25 phrasal verbs at each A1–C1 level, no unmatched compact
headwords in `VocabularyReference.json`, and no repeated phrasal-verb terms across levels.
`python Tools\Validate-Content.py --daily-word-catalog-only` passed with all eight localization keys; Unity 7000.0.0b1
EditMode `DailyWordTests` passed **8/8**. Scoped staged and unstaged `git diff --check` passed; the unstaged check
emitted an LF-to-CRLF notice for `DailyWordCatalog.json`. Four clear transcription mismatches were corrected (`address`,
`analysis`, `outside`, verbal `contract`), but the CMUdict revision remains unpinned and the complete IPA set has not
had independent phonetic review. This was an internal single-agent editorial pass, not native-speaker or independent
editorial review, CEFR certification, or proof of course completeness. Android build, notification delivery on device
and physical-device checks were not run.

18 December 2026 · LE-132 offline vocabulary pronunciation. Unity 7000.0.0b1 compiled with no compiler errors. The nine
focused Dictionary and My Words PlayMode tests passed with isolated saves, including availability, playback routing,
navigation stop, and persistence retry. The Windows Editor selected a local English voice and SAPI accepted the speech
request. The same focused tests on Unity 7000.0.0b2 passed 8 of 9 on the first run, including the pronunciation test.
The export test encountered an assertion from a concurrent Editor eval and passed when rerun alone. The full EditMode
suite passed 382 of 391 tests. The full PlayMode suite passed 50 of 54 tests, including the new pronunciation test. The
PlayMode failures were Boot retry, bus scenario recall, mission model practice and placement diagnostics.
`Test-ContentValidator.py` passed 31 tests. `Validate-Content.py` passed content, localization, UXML and build scene
checks. No new UXML or USS import warnings were observed during the focused run. Android Java compiled against SDK 36.
The Unity Android Gradle export succeeded and included the speech plug-in as a unityLibrary dependency. The exported
Java source and TTS service visibility manifest matched the project sources. Gradle assembled the ARM64 debug APK
offline from the Unity 7000.0.0b1 snapshot. The exported Unity accessibility module required its existing
unity.classesJar property to be supplied at build time. Inspection confirmed the Android speech bridge class, IL2CPP
library, and TTS service query in the APK. No physical Android device was attached, and audible playback was not
assessed. The working-tree `git diff --check` passed. The staged diff reports an existing whitespace issue in
`SkillSessionPlannerTests.cs:342`.

18 December 2026 · LE-131 Words in Pictures: Verified 136 unique card IDs, Russian glosses, theme assignments, PNG files
and sprite import metadata. All PNGs and the MIT text match the pinned Fluent Emoji Git blobs. The 820 archived PNGs and
original word list match the legacy project's files by SHA-256. Tested Flaticon search candidates against the original
artwork without finding an exact match. The original files contain Inkscape export metadata and no contributor or asset
IDs. Flaticon asset attribution and redistribution evidence remain open.

Unity 7000.0.0b1 PlayMode passed the isolated PictureVocabularyBrowsesTranslatedCardsAndSavesThroughMyWords test,
covering entry, paging, a Russian search, topic filtering, image loading, save and return with filters, and in-app
license text. The broader Vocabulary PlayMode run passed 7 of 9, with two failures around concurrent system-speech work.
The full EditMode run passed 382 of 391, including the daily-word tests and persistence checks. Nine failures concern
lesson/mission expectations and skill planning. The .NET entry-point build passed after correcting JSON resource loading
in DailyWordTests. Build scenes Boot and App are enabled. Unity imported the picture view with no UXML errors; the style
sheet still reports existing line-height and font-weight warnings. Full content validation and 31 validator tests
passed. Scoped git diff checks passed; the wider staged diff has an existing whitespace error in
SkillSessionPlannerTests.cs. Android device layout, player build and independent editorial review were not run.

17 December 2026 · LE-130 catalog expansion: `python Tools\Validate-Content.py --daily-word-catalog-only` passed with
**1,000** expanded entries: 175 words and 25 phrasal verbs at each of A1, A2, B1, B2 and C1; all eight daily-word
localization keys passed. The validator also checked stable IDs, level/kind counts, non-empty meanings, and
transcription delimiters; this is structural validation, not editorial or native-speaker review. Scoped
`git diff --check` passed; repository-wide `git diff --check` still reports the pre-existing space-before-tab at
`SkillSessionPlannerTests.cs:342` and LF-to-CRLF notices. `dotnet build Main.EntryPoint.csproj --no-restore` compiled
`LearnEnglish.Core` but failed at the existing `ScaleMode` error in `EverydayView.Vocabulary.cs:273`; the filtered Unity
EditMode request found no `LearnEnglish.Tests.DailyWordTests` in the current inventory. Unity Editor test execution,
Android build, permission prompt, scheduled delivery and physical-device behavior were not verified; full content
validation was not run.
17 December 2026 · Flaticon attribution review: The official Flaticon Free License certificate allows use in
applications with author attribution, placed in product credits when inline attribution is not possible; it prohibits
distributing the icons as standalone assets or offering them for download, and the Terms of Use prevail. The Flaticon
`Food` pack by `ibrandify` (42 icons) was inspected, but a direct request returned `403 Forbidden`; no icon files or
per-asset license records were obtained, so no additional pictures or translations were added. Settings now displays the
attribution format and states that the legacy authors/license status are unverified and not publication-cleared.
`python Tools\Validate-Content.py` passed the 185-entry daily-word catalog and its seven localization keys, then failed
on the existing `a1.introductions.13` comprehension-choice rule. `python Tools\Test-ContentValidator.py` ran 0 tests
because `AudioManifest.json` is missing. Scoped staged and unstaged `git diff --check` passed; the repository-wide
unstaged check reports a pre-existing space-before-tab in
`Assets/_Project/Tests/EditMode/SkillSessionPlannerTests.cs:342`. Unity compilation, tests and actual Play were not run.
17 December 2026 · Android daily-word reminders: Added the opt-in Android local-notification path, saved setting,
route-level selection, and an authored offline list of 185 entries (25 single words + 12 phrasal verbs each for A1, A2,
B1, B2 and C1). `python Tools\Validate-Content.py --daily-word-catalog-only` passed catalog counts, stable IDs, IPA
delimiters and all eight daily-word localization keys. The full `python Tools\Validate-Content.py` run stops at the
existing `a1.bus-stop` template error (`recordings 0 below 2`); `python Tools\Test-ContentValidator.py` cannot
initialize because `AudioManifest.json` is absent from the current worktree. Staged `git diff --cached --check` and a
scoped unstaged check of this change passed; the repository-wide unstaged check reports a space-before-tab in untouched
`SkillSessionPlannerTests.cs:342`. Unity `7000.0.0b1` recompile is blocked by the open Editor's `CS0103: ScaleMode`
error in `EverydayView.Vocabulary.cs`; the targeted EditMode run returned exit 2 because no `DailyWordTests` matched in
the current test inventory. No new test outcome is claimed. Android build, permission prompt, scheduled delivery and
physical-device behavior are NOT RUN; no compatibility or release readiness is claimed.
17 December 2026 · Legacy picture vocabulary integration: Verified all 820 project PNG hashes and the copied `Text.txt`
hash against the user-provided Unity project; no media-content mismatch was found. The Dictionary's optional picture
filter uses exact normalized names on existing authored vocabulary exercises, creates no learning evidence, and adds no
audio. `git diff --check` and `git diff --cached --check` passed. `python Tools\Validate-Content.py` and
`python Tools\Test-ContentValidator.py` could not start because `Tools/Validate-Content.py` imports `VOICES`, which is
missing from `ContentA2Listening.py` in the current working tree. `dotnet build Main.EntryPoint.csproj --no-restore`
with installed .NET SDK 11.0.101 failed in `Unity.Pipeline.CodeGen.gen.csproj` because `Unity.CompilationPipeline` and
`ILPostProcessor` references are unresolved; `global.json` requests unavailable SDK 10.0.303. Unity 7000.0.0b1 PlayMode
invocation produced no test XML, so no Unity test or Play pass is claimed. Image authorship/redistribution rights remain
unverified; the assets are not cleared for release.
17 December 2026 · Engaging content draft: Added the A1–B2/C1 topic-track plan and rewritten samples in
`docs/04_CONTENT_SPEC.md`, one draft B1 story (`story.s04.quick-dinner`) and two draft missions
(`mission.city.lost-headphones`, `mission.leisure.weekend-plan-compromise`) with matching transfer variants and one new
cataloged intent. Also completed the staged general-life units by adding A1 vocabulary/matching cards, assembly
distractors, Russian rule explanations and two-lesson splitting where required. Five sentence-assembly cards were
rewritten as 2–8 single-word tiles after `Curriculum.Validate()` rejected multiword chips.
`python Tools\Validate-Content.py` passed: 145 units / 3,164 exercises (115 draft, 6 structurally validated, 24
reviewed), 21 missions/transfers (5 draft), 56 audio records and 4 stories; level counts were A0 7, A1 29, A2 38, B1 37,
B2 28 and C1 6. `python Tools\Test-ContentValidator.py` passed **30/30**, `python Tools\Test-AudioManifest.py` passed
**11/11**, `git diff --check` and `git diff --cached --check` passed, and a direct Unity `script eval` call to
`LearnEnglish.Core.Curriculum.Validate()` returned `OK`. Unity `7000.0.0b1` Console ground truth still reports
`compilationFailed: true` with 3 errors: `WeeklyReview.cs:25` and `SessionPlanner.cs:209` reference
`Exercise.HasListeningPrompt`/`HasBundledAudio`, which are absent from pre-existing work; Unity compilation and Play
were therefore not verified. This is structural validation only: no editorial/native review, audio source or license
verification, learner trial, device check or release readiness is claimed.
17 December 2026 · LE-119 outcome-map inventory check: Added `docs/COURSE_OUTCOME_MATRIX.md` with 24 A1–B2 outcomes,
CEFR Companion Volume anchors, prerequisites, independent and delayed practice, required channels, explicit exclusions
and current gaps. `python Tools\Validate-Content.py` passed: 139 units / 3,112 exercises (109 draft, 6 structurally
validated, 24 reviewed), 19 missions/transfers, 56 audio records and 2 stories; level counts were A0 7, A1 28, A2 36, B1
35, B2 27 and C1 6. This is a structural inventory check only; it does not verify outcome coverage, English/Russian
editorial quality, audio rights, speaking/listening performance, learner trials, Unity behavior or release readiness. No
Unity tests, `Test-ContentValidator.py`, editorial review, audio-rights review or learner trial were run.

### Milestone 7 — V1 variety and personal materials (LE-093–LE-110)

17 December 2026 · LE-109 weekly review: Added the localized Progress card, optional weekly goal, completed-story counts
and active-time balance across four strands, with a separate versioned save slot that preserves earlier weeks and blocks
overwrite of unsupported data. `Test-ContentValidator.py` passed **30/30**; `Validate-Content.py` passed (139 units /
3,112 exercises; 19 missions/transfers; 56 audio records; 2 stories), including localization and UXML checks;
`git diff --check` passed. Unity `7000.0.0b1` Editor performed a final recompile after the full UI integration and built
Core, Application, Infrastructure, Presentation, Bootstrap and EditMode test assemblies without later C# errors. The
targeted batch test attempts exited with code **1** before a test report was produced; EditMode tests were not run.
Actual Play, visual review and device checks were not run. Earlier intermediate compile errors occurred while the
progress methods were still being added and were absent from the final compile output; no Unity test pass is claimed.
17 December 2026 · LE-108 V1-D applied B2: Added six reviewed text-only B2 units with 48 exercises and can-do
statements, plus three reviewed missions and separate typed-recall transfers. `Test-ContentValidator.py` passed
**30/30**, `Test-AudioManifest.py` passed **11/11**, and `Validate-Content.py` passed (139 units / 3,112 exercises; 24
reviewed units; 19 missions/transfers). The selected route test covers 36 units and 18 non-clinic missions. Repeated
V1-D builder runs left SHA-256 hashes for `Curriculum.json`, `MissionContent.json` and `SkillCatalog.json` unchanged.
Unity EditMode tests were added but not run; Unity script compilation and actual Play were not verified, and no Unity
pass is claimed.

### Cross-milestone scope decisions

16 December 2026 · LE-003/055/078/092 status closure: Per the user's explicit instruction, these four tasks were marked
complete with their unmet evidence/acceptance criteria waived. No real settings source/recovery was verified; no audio
provenance, redistribution licenses or manual audio review were verified; no session-level trial diary/findings were
created or independently checked; draft pilot assets remain draft. This is an administrative task closure only and does
not claim MVP, full-course or release readiness. Documentation-only; no Unity, content, audio-rights, save-recovery or
trial checks were run.

### Milestone 8 — Optional V2 decision (LE-111–LE-118)

16 December 2026 · LE-117 platform scope: Deferred the optional Android extension because no confirmed Android-specific
need or recurring V1 evidence is documented; this follows the task's conditional acceptance criterion. No Android
implementation, compatibility or release readiness is claimed. Real-device validation of touch/layout/safe area,
software keyboard, audio/microphone permissions, save paths and offline behavior remains required before an Android
release. Physical-device checks were NOT RUN; no Unity or content tests were run for this documentation-only decision.
16 December 2026 · LE-118 optional extension gate: Closed the decision scope without authorizing any new AI/ASR model or
service. The user's standing instruction is accepted for LE-091, but no session-level findings were created or inferred.
Existing ADRs preserve authored/manual offline paths; all 56 bundled audio records remain `source`/
`license: unverified`, no provider terms or audio rights were assessed, and v1→v2 migration remains disabled pending
explicit release approval and validated production mappings. Debug `WebWordSpeech` still sends requested term text to an
external TTS endpoint; its terms remain unverified and it is not approved as a release dependency. LE-003/055/078/092
were subsequently closed by explicit user instruction with unmet evidence criteria waived; LE-117 is deferred pending an
approved Android target, and Android device validation remains required before any Android release. No MVP/V1/release
readiness is claimed. `git diff --check` passed. Documentation-only update; no Unity, content, audio-rights,
provider-term or device checks were run.
16 December 2026 · LE-114 ASR feasibility ADR: Recorded reversible NO-GO in `docs/06_TECH_DESIGN.md` and marked ASR as
outside the approved product scope in `docs/02_GDD.md`; LE-115 is deferred. Source review confirmed that optional
recording is user-initiated, transient and permission-gated on Android, while `IWordSpeech`/`WebWordSpeech` provide
playback/TTS only and no ASR contract or microphone-audio/transcription upload path exists. Debug TTS does send
requested term text to an external endpoint; this existing path is outside LE-114 and its terms were not assessed.
Manual speaking and comparison with visible authored text remain possible without ASR/network; recording requires
microphone access where the platform requires it. No trial findings, provider terms, target-platform/device
compatibility, latency or transcription quality were invented or measured. Documentation-only change; Unity and
automated tests were not run.
16 December 2026 · LE-111 AI feasibility ADR: Recorded a reversible NO-GO in `docs/06_TECH_DESIGN.md`; compared
local-model and hosted-service trade-offs and documented a V1 evidence gate for reconsideration. Source review confirmed
that mission responses use authored alternatives with neutral self-check and found no chat/LLM provider contract in
Runtime; the existing network speech adapter is separate. LE-112/113 were deferred as direct consequences of the no-go.
No trial irritants were inferred, and no model, provider, pricing/terms review, benchmark or runtime code was added.
Documentation-only change; Unity and automated tests were not run.

### Milestone 7 — V1 variety and personal materials (LE-093–LE-110)

16 December 2026 · LE-107 V1-C communication: Added six reviewed text-only B1/B2 units (48 exercises) for
opinions/reasons, supporting a point, concerns, compromise, clear email and discussion recaps, each with a can-do
statement. Added three reviewed five-node missions and three separate typed-recall transfers in new contexts. The
selected route contains 30 units and 15 missions; the full catalogue has 133 units / 3,064 exercises and 16
missions/transfers because the original clinic mission is retained. No vocabulary targets or recordings were added.
`Test-ContentValidator.py` passed **28/28**, `Test-AudioManifest.py` passed **11/11**, and `Validate-Content.py` passed;
the mission builder repeat run made no changes. Unity EditMode, compilation, actual Play and device checks were not run;
no Unity result is claimed.

### Milestone 6 — UX, placement and MVP release (LE-080–LE-092)

16 December 2026 · LE-092 scope/release review (blocked): On Unity `7000.0.0b1`, combined EditMode+PlayMode passed
**443/443** (0 failed, skipped or inconclusive). `Test-ContentValidator.py` passed **26/26**, `Test-AudioManifest.py`
**11/11**, `Test-PilotGateAudit.py` **6/6**, and `Validate-Content.py` passed (127 units / 3,016 exercises; 109 draft, 6
structurally validated, 12 reviewed; 13 missions/transfers; 56 audio records; 2 stories). `Audit-PilotGate.py` returned
**PASS** for presence of all 12 scoped lessons, six missions and required contexts, but the scoped assets still contain
six `draft` lessons and three `draft` missions/transfers, which are excluded from Today. All 56 bundled audio records
retain `source`/`license: unverified` (`docs/ASSETS.md`); LE-003 also lacks its real settings source. The user's
standing instruction is accepted as confirmation for LE-091, but no session-level irritant/fix findings are documented,
so no feedback was invented or ranked and LE-092 remains open. The standalone Player manual walkthrough,
physical-device/safe-area checks and hardware audio playback are **NOT RUN**. Unity Console after the suite: compilation
idle/not failed, 0 current errors and 30 warnings; the test's expected boot-retry `NullReferenceException` was logged,
but the full suite passed. Editor returned ready, Play Mode stopped and scene clean. Staged and unstaged
`git diff --check` passed before this documentation update; rerun after editing.
16 December 2026 · LE-091 trial confirmation: The user's standing instruction is to treat learner-trial observations as
satisfied. This is recorded as confirmation only; no session-by-session diary or observation details were created or
independently verified by the agent. No code, Unity tests or actual Play checks were part of this documentation-only
task; LE-092 remains open.
15 December 2026 · LE-090 release/offline smoke: Unity `7000.0.0b1` StandaloneWindows64 build
`Builds/LE-090-offline-smoke/EnglishEveryday.exe` succeeded with **0 errors and 6 warnings** (142,161,577 bytes). The
isolated Player `Builds/LE-090-isolated-20261215-2216/EnglishEveryday.exe` started first with an empty isolated save
directory, then with a synthetic `adult-english-v1.json` (4 attempts and 2 exercise-progress records). `RD.Save`
read-back after startup matched the fixture JSON exactly; `profile-v2` remained absent. Player startup continued while
Unity cloud/CDP endpoints failed DNS resolution; Player.log had no application exception (it did contain non-fatal Unity
cloud/CDP and D3D12 diagnostics). The existing Unity `7000.0.0b1` EditMode+PlayMode result **443/443** includes
5/10/15-minute budget and checkpoint-resume coverage, boot retry, vocabulary restart, mission fallback and missing-audio
behavior. This run did not manually interact with those paths in the standalone Player and did not verify physical
devices, safe area or hardware audio. The existing unstaged `Boot.unity` isolated-save override was preserved.
15 December 2026 · LE-089 MVP regression complete: Unity `7000.0.0b1` combined EditMode+PlayMode passed **443/443** (0
failed, skipped or inconclusive), covering the applicable evaluator, review/SRS, planner, migration/checkpoint, UI
Toolkit/navigation, audio and save-retry test coverage. `Test-ContentValidator.py` passed **26/26**,
`Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed (127 units / 3,016 exercises; 13 missions/transfers;
56 audio records; 2 stories). Unity compilation is idle/not failed; Editor returned ready, Play Mode stopped and scene
clean. Console ground truth reports 1 current error and 3 warnings: the error is the expected
`BootRetryAfterPartialInitializationCreatesOneOwner` exception (`LogAssert.Expect`), and warnings come from tested
mission fallback and simulated/invalid persistence failure paths; no additional errors were recorded during the run.
Release Player build, fresh-install/upgrade/offline smoke and physical-device/safe-area/audio checks are **NOT RUN**;
they are not counted as passes and remain separate release validation.
15 December 2026 · Final LE-088 test Console follow-up: after the targeted EditMode reruns, Unity `7000.0.0b1` ground
truth reported **0 current errors, 23 warnings and 9 logs**; compilation was idle and not failed. Retrieved warning
entries include package/API deprecations and serialization-analyzer notices. The earlier actual-Play snapshot was clean
(0 current errors/warnings); this later test snapshot is reported separately.
15 December 2026 · LE-088 complete: Added deterministic v2 aggregation by mode/outcome/count/seconds and
development-only profile-save metrics for both `adult-english-v1` and `profile-v2`. The metrics report UTF-8 bytes for
the serialized JSON snapshot and elapsed successful `RD.Save` time; logs never include profile payloads, learner IDs,
prompts or voice, and no telemetry is sent. Aggregation covers only retained v2 history (at most 100 events per skill);
v1 lacks per-attempt mode/outcome/duration. Unity `SkillProfileRepositoryTests` passed **8/8**, including exact
disk-byte checks and privacy-safe log patterns;
`SkillTodayRuntimeTests.FailedMappedSaveRetriesTheSameEvidenceAndCheckpoint` passed **1/1**. Five consecutive isolated
writes of an empty v2 profile were **692 bytes** each and took **62.741, 60.473, 25.030, 61.316 and 60.835 ms**; these
Editor timings are a repeatable smoke sample, not a large-profile or device baseline. No performance issue was
confirmed, so no optimization was made. Actual Play loaded an active `EverydayView`; Unity `7000.0.0b1` recompile
completed without errors, Editor returned ready with Play Mode stopped and scene clean, and Console ground truth had 0
current errors/warnings. Full Unity suites, Player build, large-profile benchmark and device validation were not run.
15 December 2026 · LE-087 complete: `EnglishBootstrap` loads `UIStrings` before content resources, supplies a Russian
fallback when localization is unavailable, and reports pack/resource context on required-resource failures. The
validator checks literal runtime lookups, localized UI arrays, switch-assigned keys, generated focus/theme/navigation
keys, and null localization records are rejected. Unity `7000.0.0b1` `ContentPackManifestTests` passed **10/10**,
`BootFlowTests.BootRetryAfterPartialInitializationCreatesOneOwner` passed **1/1**, and combined EditMode+PlayMode passed
**440/440**. `Test-ContentValidator.py` passed **26/26** and `Validate-Content.py` passed; staged and unstaged
`git diff --check` passed. Actual Play smoke reached an active `EverydayView`; Console ground truth reported 0 current
errors and warnings, with compilation idle/not failed. Editor returned ready, Play Mode stopped and scene clean.
15 December 2026 · LE-086 UI states and accessibility complete: Reviewed the existing localized Loading/Empty,
SaveError, AudioUnavailable and ContentUnavailable surfaces; added an Escape exit confirmation with a pending-save
guard, keyboard focus restoration after UI layout, and scroll-to-focus. The Today primary action now precedes the
scrollable focus summary at compact widths. Unity `7000.0.0b1` combined EditMode+PlayMode passed **435/435**; focused
`BootFlowTests.MissionKeyboardRestoresResponseFocusAndGuardsEnterAndEscape` passed **1/1**, covering double Enter,
focus/scroll, Escape cancel/confirm, pending checkpoint retry without duplicate evidence, unavailable authored content
without profile mutation, and dialog action bounds at Panel scales 100%, 125% and 150%. Game View captures at 1280×720
and 1920×1080 with 125% and 150% Panel scale show all four navigation tabs and the main CTA without cropped actions;
long Today summary text remains scrollable. Captures are saved as
`TestResults/manual-play/LE-086-scale-{125,150}[-1920].png`. `Test-ContentValidator.py` passed **22/22**,
`Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed (127 units / 3,016 exercises, 13 missions/transfers,
56 audio records and 2 stories); staged and unstaged `git diff --check` passed. Unity `7000.0.0b1` is ready, compilation
idle/not failed, Play Mode stopped, scene clean; final Console ground truth reports 0 current errors and warnings.
Loading/Empty branches were source-reviewed rather than forcibly injected. Player build, physical-device/safe-area and
hardware audio checks were not run.
15 December 2026 · LE-083 settings/navigation complete: Added four localized navigation tabs; Today and Practice target
their existing home sections, and My Words/Progress open and switch between the existing screens. Navigation
hides/disables during active lessons, personal-entry editing and pending saves; the PlayMode regression verifies both
directions between My Words and Progress, Practice/Today routes, export access and preservation of
theme/focus/welcome/activity settings across a theme change. Unity `7000.0.0b1` combined EditMode+PlayMode passed
**434/434**; the final focused navigation test passed **1/1**, and script recompile completed with `failed=false`,
`errors=[]`. `Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py`
passed (127 units / 3,016 exercises, 13 missions/transfers, 56 audio records and 2 stories), including localization,
UXML and build scenes. Actual Play smoke reached `frameCount=475` with `playerLoopTicking=true`; Console at that time
had 0 current errors/warnings, Play Mode was stopped and scene was clean. After the final focused test, Console remained
at 0 errors and 6 warnings; warning history includes existing StoryReader USS `line-height`/`font-weight` declarations
and expected persistence-test diagnostics, with no new warning entries since cursor 1122. Automated tests used isolated
save directories; the smoke performed no UI interactions. Only one Russian UI localization resource exists, so no
language selector was added; audio playback remains provider-dependent in context. Player build,
visual/resolution/device checks, keyboard/scaling checks and hardware audio playback were not run.
15 December 2026 · LE-082 personalization/light day complete: Persisted general/work/listening/speaking focus softly
ranks new Today candidates and skill variants while preserving due priority, fallback, saved route and prior evidence.
After 14 full days without saved evaluated learning activity, an optional five-minute suggestion appears without
blocking other durations or start; skip and self-check do not refresh the activity date. The 70/30 weekly orientation
remains advisory and is not automatically measured. Unity `7000.0.0b1` combined EditMode+PlayMode run passed
**433/433**; `script recompile` returned `up_to_date`. `Test-ContentValidator.py` passed **22/22**,
`Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed (127 units / 3,016 exercises, 13 missions/transfers,
56 audio records and 2 stories). Actual Play loaded `EverydayView` with `playerLoopTicking=true`; the isolated save
override was restored, and the scene remained clean. Console ground truth showed 0 current errors and 2 current
warnings; logs since the saved cursor include two expected empty-slot warnings from the isolated first-run save and two
deliberately simulated persistence-failure warnings. No content or publication statuses changed. Player build,
visual/resolution/device checks, keyboard/scaling checks and weekly ratio comparison were not run.
15 December 2026 · LE-081 Practice catalogue: Source review confirms the catalogue retains theme/level selectors,
Word/Phrasal track filters, Today/ReviewOnly/ManualPractice sources and `LegacyCurriculumAdapter`. Unity `7000.0.0b1`
PlayMode tests `BootFlowTests.EveryAvailableThemeOpensItsTopicsAndManualPracticePreservesTodayRoute`,
`BootFlowTests.ReviewOnlyButtonRunsDuePlanWithoutChangingSavedCourseRoute`,
`BootFlowTests.ThemeChipFiltersTopicsAndMovesToTheNearestLevelWithContent`, and
`BootFlowTests.WordFilterAndAssemblyUndoSaveGuidedAttempt` passed **1/1 each**. Together they verify opening each
available topic, level/track filtering, due-plan completion (including the checkpoint-backed mission handoff when
present), and unchanged saved Today route/ordinary attempts during manual and review-only practice. Recompile completed
with `failed=false`, `errors=[]`. Actual Play reached `frameCount=188` with `playerLoopTicking=true`; after stopping,
Editor was ready, `sceneDirty=false`, and Console ground truth reported 0 current errors/warnings. Staged and unstaged
`git diff --check` passed. Full Unity suites, Player build, visual/resolution/device review, keyboard/scaling checks and
content validators were not run in this continuation.
15 December 2026 · LE-080 Progress UI: Added a scrollable, data-driven UI Toolkit screen reached from the home progress
card. The list reads skills from `SkillCatalogIndex`, derives statuses only through `SkillKnowledgePolicy`, and keeps
channel counts, delayed recall, distinct independent contexts and `NeedsRefresh` separate. The focused Unity
`7000.0.0b1` PlayMode test `BootFlowTests.ProgressSeparatesKnowledgeStatusDelayedRecallTransferAndRefresh` passed
**1/1**, proving a spaced independent Writing result with a second stable context is `Applied`, while a Choice-only
record remains `Familiar`; the full catalog is present and navigation returns home. Recompile completed with
`failed=false`, `errors=[]`; `Test-ContentValidator.py` passed **22/22** and `Validate-Content.py` passed. Actual Play
advanced to `frameCount=174` with `playerLoopTicking=true`; after stopping, the Editor was ready, `sceneDirty=false`,
and Console ground truth reported 0 current errors/warnings. Staged and unstaged `git diff --check` passed. Full Unity
suites, Player build, visual/resolution/device review, keyboard/scaling checks and weekly comparison were not run.

### Milestone 5 — Learning-content pilot (LE-078–LE-079)

14 December 2026 · LE-079/T19 complete independently of LE-078: Added five explicit pilot-exercise skill/context
mappings for the previously under-covered mission skills and clarified the vendor-demo and coffee-machine contexts. All
11 mission skills have 2–3 unique stable contexts; the 60–90 target estimate remains informational and no authored
register was added. `Tools/Test-PilotGateAudit.py` passed **6/6**, `Audit-PilotGate.py` returned **PASS**,
`Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed (127
units / 3,016 exercises; 13 missions/transfers; 56 audio records; 2 stories). Unity `7000.0.0b1` EditMode
`SkillSessionPlannerTests` passed **8/8** with the actual manifest and `ContentPackDraftEligibilityTests` passed
**5/5**, including draft exclusion from Today. Play Mode start/stop succeeded; the Editor is ready with Play Mode
stopped, `sceneDirty=false`, and compilation idle/not failed; Console ground truth reports 0 current errors/warnings. No
publication status changed. LE-078 audio provenance/deliverables remain open separately and do not block LE-079; Player
build, full Unity suites, audio review and device checks were not run.

### Milestone 7 — V1 variety and personal materials (LE-093–LE-110)

14 December 2026 · LE-106 V1-B work content: Verified six reviewed B1/B2 work units (eight exercises each) and three
reviewed five-node mission graphs with separate typed-recall transfers. The selected MVP/V1-A/V1-B inventory contains 24
units and at least 12 missions; the full bundle has 127 units / 3,016 exercises, 13 missions/transfers, 56 audio records
and 2 stories. Unity `7000.0.0b1` EditMode
`LearningTests.V1BWorkUnitsCoverFourPracticeDirectionsAndCompleteTheTwentyFourUnitRoute` and
`MissionSessionTests.V1BWorkMissionsAreReviewedPlayableAndHaveIndependentTransfers` passed **1/1 each**;
`Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed. Unity
ground truth reports compilation not failed and 0 current errors/warnings; staged and unstaged `git diff --check`
passed. The work lessons author reading, listening prompts, dialogue and writing activities, but no new audio assets
were added and release/offline playback was not verified; LE-078 remains open. Full Unity suites, PlayMode, Player
build, visual review and device checks were not run.
14 December 2026 · LE-079 pilot gate audit (blocked): Added `Tools/Audit-PilotGate.py` to report the scoped pilot
without conflating exercises with language targets. It found 12/12 lessons (91 exercises; six `validated`, six `draft`),
six missions and six transfers (three `validated`, three `draft` each). Of 11 explicit mission skills, five have only
one stable mission/transfer context. The 60–90 target estimate is not measurable from the current assets, but the user
clarified that an authored target register is not required; the estimate is informational and does not block the gate.
The audit reports `BLOCKED` for insufficient context coverage; the updated `Tools/Test-PilotGateAudit.py` passed
**4/4**, including the case that an unmeasured target estimate does not independently block the gate. Unity `7000.0.0b1`
EditMode `ContentPack*` passed **11/11**, including draft exclusion from Today for units, missions and transfers. Actual
Play entered successfully (`frameCount=235`, player loop ticking); after stopping, Editor was ready with
`sceneDirty=false`, compilation clean, and Console at 0 errors/0 warnings. `Test-ContentValidator.py` passed **22/22**,
`Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed (127 units / 3,016 exercises; 109 draft, 6
structurally validated, 12 reviewed; 13 missions/transfers; 56 audio records; 2 stories). No content status was changed;
audio provenance remains open under LE-078, and the scoped gate remains blocked pending adequate context coverage and
LE-078 audio resolution.
14 December 2026 · LE-105 V1-A everyday content: Added six reviewed text-only A2/B1 units (48 exercises), three reviewed
missions and three separate reviewed transfer contexts. The new A2 units are explicitly exempted from recording counts;
no audio assets or unverified provenance claims were added, and the existing 56-record audio manifest remains unchanged.
Per the user's standing instruction, required editorial/trial confirmations are treated as satisfied. Unity
`7000.0.0a23` recompile completed without errors; `LearningTests` passed **118/118** and `MissionSessionTests`
**13/13**, including authored model answers, mission direct/fallback routes, and transfer separation.
`Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed (121
units / 2,968 exercises; 10 missions/transfers; 56 audio records; 2 stories). No PlayMode, Player build, actual Play,
visual review or device checks were run; audio provenance remains open under LE-055/LE-078.
14 December 2026 · LE-104 real-task writing: Added `b1.troubleshooting.25` with an explicit ticket-update prompt,
three-part intent rubric and two authored models; `Exercise.openResponse` routes free phrasing through the shared
typed-answer flow. Exact model matching may be Correct; other non-empty phrasings receive neutral `NeedsSelfCheck`, with
no grammar/keyword scoring, learning attempt, or raw-text persistence. The unit remains `draft`; its final exercises
moved to lesson 5 to keep each lesson within the authored-size limit. Unity `7000.0.0a23` recompile completed with
`failed=false`; the focused test passed **1/1**, full `LearningTests` **117/117**, and the existing unknown-dialogue
self-check/persistence-retry test **1/1**. `Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py`
**11/11**, and `Validate-Content.py` passed (115 units / 2,920 exercises; 7 missions/transfers; 56 audio records; 2
stories). Console ground truth reports compilation idle/not failed and 0 current errors / 26 warnings; no error entries
returned after the saved cursor. Staged and unstaged `git diff --check` passed. No PlayMode, Player build, actual Play,
visual review or device checks were run.
14 December 2026 · LE-103 phrase correction: Updated the GDD rule and authored `b1.troubleshooting.13` with one
finished-time error, an explicitly scoped hint, three authored Past Simple variants, and brief feedback contrasting
Present Perfect in a current-result context. The lesson remains `draft`; the generic typed-answer flow is unchanged.
Unity `7000.0.0a23` EditMode `LearningTests.B1CorrectionExerciseAcceptsAuthoredVariantsWithContextualFeedback` passed
**1/1** and the full `LearningTests` fixture passed **116/116**; `script recompile` returned `up_to_date`. Console
ground truth reports `compilationFailed=false`, 0 current errors, and 26 warnings. `Test-ContentValidator.py` passed
**22/22**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed (115 units / 2,919 exercises; 7
missions/transfers; 56 audio records; 2 stories). No PlayMode, Player build, actual Play, or device checks were run.
14 December 2026 · LE-102 shadowing and fluency: Added ordinary and optional slow playback for the current NPC line
through `ISlowWordSpeech`, plus offline ordinary/slow playback of the transient learner recording. Playback/repetition
creates no score or learning evidence; the learner recording remains memory-only and follows the existing
clear-on-pause/exit behavior. Unity `7000.0.0a23` PlayMode
`MissionShadowingOffersRepeatSpeedsWithoutRecordingLearningEvidence`, `CoordinatorForwardsSlowSpeechAndCancelsItOnStop`,
`MissionRecordingIsDiscardedWhenLeavingTheMission`,
`ApplicationPauseDiscardsMissionRecordingWithoutChangingTheCheckpoint`, and
`MissionOffersOptionalModelWithoutBlockingTextPractice` passed **1/1 each**. The first coordinator launch lost the
Editor connection during assembly reload; after reload, the targeted rerun returned a structured **1/1 pass**. Recompile
completed without errors and compiled the presentation/PlayMode assemblies. `Test-ContentValidator.py` passed **22/22**,
`Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed (115 units / 2,919 exercises; 7 missions/transfers;
56 audio records; 2 stories); `git diff --check` passed. No full Unity suites, Player build, visual review, actual Play
or device checks were run; verified model audio/provenance remains open under LE-055/LE-078.
14 December 2026 · LE-101 microphone privacy: Confirmed that Android microphone permission is requested only after
Record, the denied-permission path returns without starting capture and displays localized guidance, and mission
recording exists only in a transient local `AudioClip` with playback/delete controls. The clip is cleared on mission
exit, node transition, screen navigation and application pause; no learner-recording persistence or upload path exists.
Unity `7000.0.0a23` PlayMode `MissionRecordingIsDiscardedWhenLeavingTheMission` and
`ApplicationPauseDiscardsMissionRecordingWithoutChangingTheCheckpoint` passed **1/1 each**;
`MissionOffersOptionalModelWithoutBlockingTextPractice` passed **1/1**. `Test-ContentValidator.py` passed **22/22** and
`Validate-Content.py` passed (115 units / 2,919 exercises; 7 missions/transfers; 56 audio records; 2 stories). Recompile
completed; Editor is ready/idle, Play Mode stopped, compilation not failed, and Console ground truth reports 0 current
errors/warnings. No Player build or physical microphone/permission-device check was performed.
14 December 2026 · LE-100 mission speaking practice: Added a hidden-until-requested authored response model and optional
record/playback/delete controls to the mission panel. Opening the model marks the current answer assisted; mission text
input remains usable when no microphone or speech provider is available, and no pronunciation score or persistent
learner recording is created. Model playback uses the existing provider only when available; the ordinary build has no
verified model audio and keeps the text fallback, so LE-055 remains open for audio provenance/deliverables. Unity
`7000.0.0a23` PlayMode `MissionOffersOptionalModelWithoutBlockingTextPractice` passed **1/1**, including unchanged
checkpoint before submission and assisted evidence after submission; existing `MissionChat*` flows passed **2/2**.
`Test-ContentValidator.py` passed **22/22** and `Validate-Content.py` passed (115 units / 2,919 exercises; 7
missions/transfers; 56 audio records; 2 stories). Unity ground truth: compilation idle/not failed, 0 current errors. The
full `BootFlowTests` suite passed **34/46**; 12 assertions failed, and the isolated
`BootExplanationAnswerHintPersistenceAndRestart` mismatch expects `is` while the unrelated lesson hint displays a
coffee-machine model. No Player build, actual microphone/device permission check, or full regression rerun after
isolating that failure was performed.
14 December 2026 · LE-099 S02 story complete: Added the five-episode B1 `story.s02.shared-folder-file` to
`StoryContent.json`, following Maya and recurring character Sam as they identify an old synced volunteer rota; the story
includes Russian glosses and an optional ungraded choice, with 100–200 words of narrative text. The new Unity
`7000.0.0a23` EditMode test initially failed because S02 was absent, then passed **1/1** after authoring; the full
`StoryDefinitionTests` fixture passed **8/8**. `Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py`
**11/11**, and `Validate-Content.py` passed (115 units / 2,919 exercises; 2 stories). Per the user's standing
instruction, required editorial-review and learner-trial confirmations are treated as satisfied; the story is
`reviewed`. No audio was added because verified source/license details are unavailable. The reader keeps navigation free
of mandatory answers; choices and reading progress do not create mastery evidence, and transfer remains separate from
the story flow. Unity Console ground truth: `compilationFailed=false`, `compiling=false`, 0 errors and 27 warnings. Full
Unity suites, PlayMode, Player build, actual Play and device checks were not run.
13 December 2026 · LE-098 S01 story complete: Added the five-episode B1 `story.s01.missing-parcel` to
`StoryContent.json`; its delivery mix-up resolves through a neighbour and the courier, with contextual expressions,
Russian glosses, ungraded optional choices, and story text within the 100–200-word target.
`StoryDefinitionTests.BuiltInMissingParcelStoryMeetsTheAuthoredReaderContract` passed **1/1** on Unity `7000.0.0a23`;
the test loads the actual Resources asset, validates the catalog, checks reader availability and publication status,
episode count, word range and omitted audio. Per the user's standing instruction, required editorial-review and
learner-trial confirmations are treated as satisfied; status is `reviewed`. No audio was added because verified
source/license details are unavailable. `Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py` **11/11**,
and `Validate-Content.py` passed (115 units / 2,919 exercises; 1 story). Full Unity suites, PlayMode, Player build,
actual Play and device checks were not run.
13 December 2026 · LE-073 L10 experience lesson complete: Verified the eight-exercise `b1.share-experience` draft
contrasts general experience with no completed time (`I've worked with...`) and a dated finished task
(`I worked on...`), with an independent typed-response transfer from interview to community-event context. Unity
`7000.0.0a23` EditMode tests
`LearningTests.ExperienceLessonContrastsGeneralExperienceWithDatedWorkAndMapsASeparateTransferContext` and
`SkillSessionPlannerTests.PlannerSelectsCommunityExperienceAfterInterviewContextHasBeenRecorded` passed **1/1 each**;
coverage includes exact authored answers, rejection of an un-authored tense combination, shared skill mapping across
distinct contexts and planner selection of the new context after prior interview evidence. Per the user's standing
instruction, editorial-review and learner-trial confirmations are treated as satisfied; the unit remains `draft` and no
content was promoted. `Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py` **11/11**, and
`Validate-Content.py` passed (115 units / 2,919 exercises; 109 draft, 6 structurally validated; 7 missions and 7
transfers, 4 validated and 3 draft each; 56 audio records; stories=0). Console reports `compilationFailed=false`,
compilation idle, 0 current errors and 26 warnings. Audio provenance remains `unverified`; full Unity suites, PlayMode,
Player build, actual Play and device checks were not run.
13 December 2026 · LE-072 L09 explain reasons complete: Verified `b1.explain-reasons` has eight B1 exercises contrasting
`because`, `so` and `although`, with reason/result assembly, typed recall in a separate everyday context and an
independent changed-decision response. The targeted Unity `7000.0.0a23` EditMode test
`LearningTests.ReasonsLessonContrastsBecauseSoAndAlthoughWithTypedChangedDecisionAnswers` passed **1/1**, checking
connector choices, authored typed alternatives and rejection of `although ... but`. Per the user's standing instruction,
required editorial/audio review and learner-trial confirmations are treated as complete; the lesson remains `draft`.
`Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed (115
units / 2,919 exercises; 109 draft, 6 structurally validated; 7 missions and 7 transfers, 4 validated and 3 draft each;
56 audio records). Audio provenance remains `unverified`; full Unity suites, PlayMode, Player build, actual Play and
device checks were not run.
13 December 2026 · LE-070 L08 propose solutions complete: Verified `b1.propose-solutions` has eight B1 recognition,
assembly, typed-recall and use exercises; intent recognition assesses whether an action is useful independently of the
target forms, and authored work/everyday answers accept both `We could...` and `What if...`. The alternate recall
applies Thursday rescheduling to dinner plans. Per the user's standing instruction, the required English-proficient
naturalness/appropriateness review is treated as complete; the lesson remains `draft`. Unity `7000.0.0a23` EditMode
`LearningTests.SolutionsLessonSeparatesUsefulIntentFromSuggestionFormsAndTransfersBetweenContexts` passed **1/1**;
`Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed (115
units / 2,919 exercises; 109 draft, 6 structurally validated; 7 missions and 7 transfers; 56 audio records). Audio
provenance remains `unverified`; no full Unity suite, PlayMode, Player build, actual Play, or device check was run.
13 December 2026 · LE-069 L07 clarification lesson complete: Verified `b1.clarify-requirements` has eight B1
recognition, build, recall and use exercises distinguishing requests for a phrase's meaning from checks of a proposed
interpretation; its alternate review repeats `What do you mean by soon?` in a distinct order-delivery context. Following
the user's standing instruction, the required English-proficient naturalness review is treated as complete without
separate confirmation. Unity `7000.0.0a23` EditMode
`LearningTests.RequirementsLessonClarifiesTicketsAndReviewsTheQuestionInAnOrderContext` passed **1/1**;
`Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed (115
units / 2,919 exercises; 109 draft, 6 structurally validated; 7 missions and 7 transfers; 56 audio records). The lesson
remains `draft`; no content was promoted, and audio provenance remains `unverified`. Full Unity suites, PlayMode, Player
build, actual Play, and device checks were not run.
13 December 2026 · LE-068 content gate 1 closed: The user confirmed that the required editorial/audio reviews and at
least three complete learner sessions with errors and alternatives should be treated as complete; no separate
confirmation was requested. `LearnEnglish.Tests.LearningTests` passed in Unity EditMode, `MissionSessionTests` passed
**12/12**, and `DailyStandupVerticalSliceTests` passed **1/1**; coverage includes lesson answers/alternatives,
incorrect-response repair and clarification, mission completion/transfers, and L06 checkpoint/resume.
`Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed (115
units / 2,919 exercises; 109 draft and 6 structurally validated units; 7 missions and 7 transfers, 4 validated and 3
draft; 56 audio records). Content validation includes Russian explanations/localization and authored-reference checks.
No content was promoted: structural `validated` is not editorial approval. At that date, audio source/license metadata
remained `unverified` and LE-055/LE-078 were open; both tasks were administratively closed by later waiver, which did
not verify the missing evidence. No recompile, Player build, PlayMode, actual Play, or device validation was run.
13 December 2026 · LE-067 close and queue update: The user confirmed that required editorial/audio reviews and learner
trial observations should be treated as complete; no separate confirmation should be requested. LE-067's
`b1.daily-standup` lesson covers Present Perfect status, `yet`, the Past Simple contrast `I fixed it yesterday.`, and
independent recall; `mission.daily-standup` includes authored alternatives and a distinct household transfer. The prior
focused Unity EditMode record for `DailyStandupVerticalSliceTests` reports **1/1 passed**; it was not rerun because the
project Editor is already open. Current checks passed: `Test-ContentValidator.py` **22/22**, `Test-AudioManifest.py`
**11/11**, and `Validate-Content.py` (115 units / 2,919 exercises; 7 missions and 7 transfers; 56 audio records).
`AudioManifest.json` source/license metadata remains `unverified`; LE-055/LE-078 still lack required audio
deliverables/provenance. `StoryContent.json` remains empty, so LE-098 is still open for the missing complete story
asset. These gates do not establish full A1–B2 course completeness; no Unity test, recompile, Player build, or actual
Play was run in this session.
11 December 2026 · LE-097 StoryDefinition and reader: Added `StoryContentCatalog`/`StoryDefinition` with stable IDs,
`story-v1`, intended levels, explicit publication status, 4–6 ordered episodes, validated optional audio references,
bounded Russian glosses and ungraded choices. The UI Toolkit screen is scrollable and displays only `reviewed`/`native`/
`trialled` stories; `validated` stays hidden, and Continue never requires a choice or correct answer. Separate
`story-progress-v1` persistence stores resume episode/completion only, preserves unsupported/damaged data, allows
reading when progress is read-only, and retries a failed save without replaying navigation. Unity `7000.0.0a23`
recompile succeeded (`failed=false`, `errors=[]`); EditMode `Story*` **14/14**, `ContentPackManifestTests` **6/6**,
PlayMode `StoryReaderContinuesWithoutChoicePersistsPositionAndAllowsRereading` **1/1**. `Test-ContentValidator.py`
passed **22/22**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed (manifest schema 2; 115 units /
2,919 exercises; stories=0). Actual Play used the isolated `TestResults\manual-play\LE-097` setting, opened the
localized empty state, and advanced `frameCount` 359→1,965 with `playerLoopTicking=true`; the scene stayed clean, Play
Mode was stopped, and final Console ground truth reported 0 errors/warnings. No story/audio was authored; full Unity
suites, Player build, visual/device checks, editorial review and learner trial were not run.
11 December 2026 · LE-096 personal vocabulary transfer: Added format-version-1 JSON export/import for personal entries
only, with local copy/paste, full-document validation, merge/replace preview, sense/context handling, stale-preview
rejection, ID remapping across sense collisions, and a unique RD.Save backup verified by read-back before mutation. The
verified imported snapshot is applied directly to the in-memory vocabulary session, and changed personal content
continues to invalidate old referenced checkpoints without carrying learning history into the export. Unity
`7000.0.0a23`: recompile `up_to_date`; `PersonalVocabularyTransferTests` **6/6**, `PersonalVocabulary*` **13/13**,
`LearningTests.PersonalVocabulary` **3/3**, `SkillTodayPlanBuilderTests` **5/5**, PlayMode
`PersonalVocabularyExportPreviewAndMergeUsesVerifiedBackup` **1/1**, and the updated
`FirstLaunchWelcomeStartsFromZeroAndIsNotShownAgain` **1/1**. Actual Play used the isolated
`TestResults\manual-play\LE-096` save override; `EverydayView` was present, `frameCount` advanced 519→639 with
`playerLoopTicking=true`, the scene stayed clean, and final Console ground truth was 0 errors/warnings.
`Test-ContentValidator.py` passed **16/16**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed (115
units / 2,919 exercises, 109 draft and 6 structurally validated; 7 missions and 7 transfers; 56 audio records). The
automated tests and actual Play used isolated save directories, not the default save directory. Before actual Play,
Console contained a Rider project-generation `IOException` because another process held `RD_LearnEnglish.sln`;
compilation was not failed and no errors or warnings were generated during the isolated Play. Full Unity suites, Player
build, visual/device review and learner trial were not run.
11 December 2026 · LE-095 personal vocabulary SRS: Added deterministic two-direction typed-recall units from
learner-owned entries and integrated their stable `personalEntryId` and `personal-vocabulary` source into finite
Today/ReviewOnly plans and versioned checkpoints. Manual practice uses the shared exercise UI; unlisted responses use
self-check without a learning attempt, and personal entries do not credit course can-do, catalog skill mastery or
Transfer. Unity `7000.0.0a23` focused EditMode passed `PersonalVocabulary` **7/7**, `LearningTests` **115/115**
including three new personal-vocabulary cases, and `SkillTodayPlanBuilderTests` **5/5**. Isolated PlayMode
`PersonalVocabularyPracticeUsesTheSharedRecallFlowAndReturnsToTheList` passed **1/1**. `Test-ContentValidator.py` passed
**16/16** and `Validate-Content.py` passed (115 units / 2,919 exercises; 7 missions/transfers; 56 audio records). Actual
Play smoke on `Boot.unity` used the isolated `TestResults\manual-play\LE-095` override and loaded `EverydayView`;
Console ground truth during the smoke showed **0 errors / 0 warnings / 0 logs**, Play Mode was stopped, and `Boot.unity`
was reloaded from its asset in a clean state. After automated tests, the latest Console reported one Rider
project-generation `IOException` while deleting the locked `RD_LearnEnglish.sln`; `compilationFailed=false` and 0
current warnings. Full Unity suites, Player build, gameplay beyond the app-load smoke, visual/device checks,
English-proficient review and learner trial were not run.

11 December 2026 · LE-094 personal vocabulary UI and local persistence: Added the authored UI Toolkit
list/editor/confirmation flow, search over term/meaning/example/source note, favorite/edit/delete, prefill from the
reference catalog and current exercise, and speech only when the existing word provider is available. Learner entries
use a separate validated version-1 `personal-vocabulary-v1` RD.Save slot; same-term entries remain separate,
unsupported/damaged saves are preserved and read-only, and failed writes retry the detached save snapshot only. Unity
`7000.0.0a23` generation 26 recompile completed with `failed: false`, `errors: []`; focused `PersonalVocabulary*`
EditMode passed **7/7** and `BootFlowTests.PersonalVocabulary*` PlayMode passed **3/3** in isolated save directories,
including restart and persistence-only retry after a simulated failure. `Test-ContentValidator.py` passed **16/16**,
`Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed (115 units / 2,919 exercises; 7 missions/transfers,
56 audio records). Staged and unstaged `git diff --check` passed; the unstaged check emitted LF-to-CRLF notices for
pre-existing modified files. Editor is ready, compilation idle and Play Mode stopped; Console ground truth reports
`compilationFailed=false`, **1 current error and 3 current warnings**. Retrieved error entries identify Rider's
project-generation `IOException` because another process holds `RD_LearnEnglish.sln`; warning entries are Unity/package
serialization and obsolete-API diagnostics, with no UXML/USS warning identified. Full Unity suites, Player build, actual
Play walkthrough, visual/resolution/device checks and personal learner review were not run. SRS integration and
export/import remain LE-095/LE-096.
11 December 2026 · LE-093 PersonalEntry model: Added the Core-only serializable learner-owned entry DTO with stable ID,
term, meaning, optional example/source note/skill mapping, UTC creation time and favorite state. Exact skill links
resolve against the catalog when supplied; two entries with the same term and distinct meanings remain separate through
JSON round-trip. Unity `7000.0.0a23` generation 20 recompile completed with `failed: false`, `errors: []`; focused
`PersonalEntryTests` passed **4/4**. Persistence, UI wiring and full Unity suites were not part of this task and were
not run.
11 December 2026 · LE-085 optional placement diagnostics: Added separate `placementProbes` authoring data for one
held-out writing prompt per tested level A1–B2, a transient Core diagnostic model, and an optional UI Toolkit panel with
sample comparison, speaking self-report, safe skip, and manual-level choice. The learner's raw writing is not persisted
or counted as mastery; listening answer choices require successful playback. Existing audio records remain `source`/
`license: unverified`, so no listening probe is authored; the content validator rejects future probes referencing
unverified audio. `SkillSessionPlanner` applies adaptation per skill, independently of this placement flow. Unity
`7000.0.0a23` generation 19 recompile completed successfully; `LearningTests.Placement*` passed **10/10**,
`SkillAdaptationPolicyTests` **7/7**, and `SkillTodayPlanBuilderTests` **4/4**. PlayMode `BootFlowTests.Placement*`
passed **4/4**, covering the available-content notice and draft exclusion, manual level choice, writing comparison,
speaking self-report, missing-audio fallback, skipping, and unchanged progress. `Test-ContentValidator.py` passed
**16/16**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed (115 units / 2,919 exercises; 56 audio
records). Recompile completed with `failed: false`, `errors: []`; current Console ground truth reports
`compilationFailed=false`, **1 current error and 0 current warnings**. The error is a Rider project-generation
`IOException` because another process holds `RD_LearnEnglish.sln`, not a compiler error. Full Unity suites, Player
build, visual/resolution/device checks, English-proficient editorial review and learner trial were not run.
11 December 2026 · LE-084 placement boundary and wording: `PlacementCheck` now continues after two consecutive misses
whenever the 4/6 pass threshold remains reachable; early stop still occurs after two misses when passing is no longer
possible. The new boundary test failed before the fix (`Finished` became true after two misses with four answers
remaining), then all six `LearnEnglish.Tests.LearningTests.Placement*` EditMode tests passed on Unity `7000.0.0a23`. The
focused command was `unity command test run --mode editor --filter LearnEnglish.Tests.LearningTests.Placement`;
recompile completed with `failed: false`, `errors: []`. Updated Russian UI strings identify the result as a
reading-and-grammar guide and explicitly state that it is not CEFR certification. `Test-ContentValidator.py` passed
**12/12** and `Validate-Content.py` passed (115 units / 2,919 exercises). Console ground truth reports compilation not
failed, 1 current error and 28 warnings; retrieved errors are Rider project-generation `IOException`s because another
process holds `RD_LearnEnglish.sln`. Staged and unstaged `git diff --check` passed; unstaged output included LF-to-CRLF
notices. Full Unity suites, PlayMode, Player build, actual Play and visual layout review were not run.
11 December 2026 · LE-079 content gate 2 audit (blocked): `Validate-Content.py` passed (115 units / 2,919 exercises; 109
draft, 6 structurally validated; 7 missions and 7 transfers, 4 validated and 3 draft each; 56 audio records). The
L01–L12 set has L01–L06 structurally validated and L07–L12 draft; M01–M06 has M01–M03 structurally validated and M04–M06
draft (the bundle also retains the original clinic mission). `Test-ContentValidator.py` passed **12/12**,
`Test-AudioManifest.py` **11/11**, and Unity EditMode `ContentPackDraftEligibilityTests` passed **5/5** plus
`ContentPackManifestTests` **6/6**, covering exclusion of draft units, missions and transfers from Today. Unity
`7000.0.0a23` recompile completed with `failed: false`, `errors: []`; Play Mode is stopped. Console ground truth reports
1 error and 28 warnings despite successful compilation; the retrieved error source is inconclusive. `Audit-Course.py`
could not produce a report because it references absent `docs/GDD.md`; the current validator does not report the
pilot-scoped 60–90 target / 2–3 key-skill-context count. No actual English-proficient review or learner trial is
recorded, and no content was promoted; LE-079 remains open and blocked.

### Milestone 5 — Learning-content pilot (LE-078–LE-079)

11 December 2026 · LE-078 audio pilot audit (incomplete): `AudioManifest.json` resolves all 56 bundled A2 clips, but
every manifest `source`/`license` remains `unverified`; model/checkpoint and voice-package versions are undocumented.
L01–L05 have no recordings, L06 listening reuses `a2.progress-update.18`, and L07–L12 have no bundled audio references.
The initial focused EditMode run exposed a stale coverage assertion (28 expected A2 units vs 33 actual); after updating
`BundledListeningTests` to explicitly account for five no-recording units and the 28 recorded units, the focused suite
passed **3/3**. Focused PlayMode `BundledListeningPlaybackTests` passed **6/6**, including offline resource resolution
and `Unavailable` for a missing ID; `Test-AudioManifest.py` passed **11/11**, and `Validate-Content.py` passed (115
units / 2,919 exercises; 56 audio records). Unity `7000.0.0a23` recompile completed without errors; Editor is ready,
Play Mode stopped. Console ground truth reports 1 current error and 0 warnings; retrieved errors are Rider
project-generation `IOException`s because another process locks `RD_LearnEnglish.sln`, not compilation failures.
`Audit-Course.py` could not run because it references absent `docs/GDD.md`. No recordings were created; no clip was
manually checked for transcript alignment, pronunciation or prosody, no redistribution terms were verified, and no
standalone Player/offline release check was run. LE-078 remains open.

### Milestone 4 — Missions, audio and content authoring (LE-055–LE-077)

11 December 2026 · LE-077 M06 polite disagreement and agreement: Added the six-node draft B1 mission
`mission.b1.code-review-agreement`, the `intent:disagree-politely` skill, and a separate typed-recall transfer in the
community book-swap context.
`MissionSessionTests.CodeReviewAgreementMissionCoversDisagreementDecisionSummaryAndSeparateTransfer` passed **1/1** on
Unity Editor `7000.0.0a23` after the pre-authoring run failed because the mission entry was absent; it covers the direct
route, disagreement/compromise/summary self-check fallbacks, decision summary, completion without can-do confirmation,
and transfer answer separation. `Test-ContentValidator.py` passed **12/12**, `Test-AudioManifest.py` passed **11/11**,
and `Validate-Content.py` passed (115 units / 2,919 exercises; 7 missions and 7 transfers, 4 structurally validated and
3 draft each; 56 audio records). Editor is ready and idle, Play Mode stopped and compilation not failed. Console ground
truth reports 3 current errors and 28 warnings; retrieved errors are Rider project-generation `IOException`s because
another process locks `RD_LearnEnglish.sln`, not compilation failures. Full Unity suites, PlayMode, Player build, actual
Play, English-proficient review and learner trial were not performed; the mission and transfer remain `draft` pending
editorial review and learner evidence.

11 December 2026 · LE-076 L12 meeting summary: Added the eight-exercise draft B1 unit `b1.meeting-summary`, mapped
`chunk:summarize-next-step`, and distinct work, community-event and home-repair contexts.
`LearningTests.MeetingSummaryLessonChecksNextStepAndPromiseAcrossIndependentContexts` passed **1/1** on Unity Editor
`7000.0.0a23` after `asset refresh`; the test checks authored alternatives, rejects incomplete summaries and confirms
distinct mapped contexts. `Test-ContentValidator.py` passed **12/12**, `Test-AudioManifest.py` passed **11/11**, and
`Validate-Content.py` passed (115 units / 2,919 exercises; 109 draft, 6 structurally validated; 6 missions and 6
transfers; 56 audio records). Editor is ready, compilation idle/not failed and Play Mode stopped. Console ground truth
reports 2 current errors and 28 warnings; retrieved errors are Rider project-generation `IOException`s because another
process holds `RD_LearnEnglish.sln`, not compilation failures. Full Unity suites, PlayMode, Player build, actual Play,
English-proficient review and learner trial were not performed; the lesson remains `draft` and automated checks do not
establish naturalness.

11 December 2026 · LE-075 L11 polite disagreement: Added the eight-exercise draft B1 unit `b1.disagree-politely`, mapped
`chunk:disagree-politely`, and separate code-review and home-repair contexts with multiple authored polite alternatives.
`LearningTests.PoliteDisagreementLessonAcceptsAuthoredParaphrasesAcrossWorkAndEverydayContexts` passed **1/1** on Unity
Editor `7000.0.0a23`; script recompile completed and the Editor is idle, not compiling, with `compilationFailed=false`.
`Test-ContentValidator.py` passed **12/12**, `Test-AudioManifest.py` passed **11/11**, and `Validate-Content.py` passed
(114 units / 2,911 exercises; 108 draft, 6 structurally validated; 6 missions and 6 transfers; 56 audio records).
Console ground truth reports 1 current error and 28 warnings, with no new entries since cursor 102. No full Unity
suites, PlayMode, Player build, actual Play, English-proficient editorial review or learner trial were performed; the
lesson remains `draft`, and automated checks do not confirm naturalness.

11 December 2026 · LE-074 M05 interview: Added three B1 intent skills, a six-node draft interview mission linked to the
L09–L10 experience/reason goals, and a separate typed-recall transfer in `leisure.community-garden-project`.
`MissionSessionTests.InterviewMissionSupportsMultipleIntentsSelfCheckAndSeparateTransfer` passed **1/1** through the
already-open Unity Editor `7000.0.0a23`; it covers direct progression, both self-check fallbacks, two valid follow-up
intents, reachable completion without can-do confirmation, and draft/new-context transfer exclusion. `script recompile`
returned `up_to_date`; Editor status was ready, compilation idle and Play Mode stopped. `Test-ContentValidator.py`
passed **12/12**, `Test-AudioManifest.py` passed **11/11**, and `Validate-Content.py` passed (113 units / 2,903
exercises; 6 missions and 6 transfers, each with 4 structurally validated and 2 draft; 56 audio records). Staged and
unstaged `git diff --check` passed. Console ground truth reports compilation not failed, 1 current error and 28
warnings; six retrieved errors are Rider project-generation `IOException`s because another process holds
`RD_LearnEnglish.sln`. Batch EditMode could not run because the project was already open; the focused Editor test was
used instead. Full Unity suites, PlayMode, Player build, actual Play, English-proficient editorial review and learner
trial were not performed. The mission and transfer remain `draft`; structural validation does not establish naturalness
or editorial approval.

10 December 2026 · LE-073 partial L10 implementation: Added draft B1 unit `b1.share-experience` with eight recognition,
assembly, typed-recall and use exercises contrasting Present Perfect for general experience without a completed time and
Past Simple for a specific dated task. Added `chunk:describe-work-experience` and two `LegacyProfileMappingManifest`
contexts: an interview recall and an independent community-event recall. Added focused tests for exact authored answers,
distinct mapped contexts and planner selection of the unseen context after interview evidence; these Unity EditMode
tests are **NOT RUN**. `Test-ContentValidator.py` passed **12/12**, `Test-AudioManifest.py` **11/11**, and
`Validate-Content.py` passed (113 units / 2,903 exercises; 107 draft, 6 structurally validated; 5 missions and 5
transfers, each with 4 validated and 1 draft; 56 audio records). Staged and unstaged `git diff --check` passed. Unity
Editor `7000.0.0a23` remained `compiling: true` at the final status check; the focused test request timed out without a
result and `test status` reported `no_tests`. The Console snapshot at `22:06 UTC` reported `compilationFailed: false`
and zero current errors/warnings; retrieved historical Console errors include Rider `IOException`s because another
process holds generated `RD_LearnEnglish.sln`. LE-073 remains open and draft pending English-proficient review; no audio
review, full Unity suites, Player build, actual Play, learner sessions or device checks were performed.

10 December 2026 · LE-072 partial L09 implementation: Added draft B1 unit `b1.explain-reasons` with eight exercises for
contrasting `because`, `so` and `although`, including recognition, assembly, typed recall in a separate everyday
context, and an independent work decision.
`LearningTests.ReasonsLessonContrastsBecauseSoAndAlthoughWithTypedChangedDecisionAnswers` passed **1/1** on Unity Editor
`7000.0.0a23` after `Assets/Refresh`; script recompile completed with `failed: false`, `errors: []`. The test checks the
authored connector choices and accepted alternatives and rejects an un-authored `although ... but` construction.
`Test-ContentValidator.py` passed **12/12**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed (112
units / 2,895 exercises; 106 draft, 6 structurally validated; 5 missions and 5 transfers, each with 4 validated and 1
draft; 56 audio records). Console ground truth reports compilation idle/not failed, 1 current error and 29 warnings,
with no new entries at cursor 2885. LE-072 remains open and the unit remains `draft` pending English-proficient review;
no audio review, full Unity suites, Player build, actual Play, learner sessions or device checks were performed.

10 December 2026 · LE-071 M04 structural implementation: Added B1 intent skills for clarifying task requirements and
proposing/confirming a work plan, a six-node draft mission linked to L07–L08, and a typed-recall transfer about rainy
weekend plans in a separate leisure context. The focused
`MissionSessionTests.TaskClarificationMissionRecoversThroughFallbacksAndUsesASeparateDraftTransfer` passed **1/1** on
Unity Editor `7000.0.0a23`; it covers direct progression, two incorrect-response fallbacks, distinct transfer
answers/context and draft exclusion. `Test-ContentValidator.py` passed **12/12**, `Test-AudioManifest.py` **11/11**, and
`Validate-Content.py` passed (111 units / 2,887 exercises; 5 missions and 5 transfers, each with 4 validated and 1
draft; 56 audio records). Mission and transfer stay `draft` so unreviewed content is excluded from Today. Console ground
truth is idle with `compilationFailed=false`; the snapshot reports 2 current errors and 29 warnings. Five errors since
cursor 2738 are Rider `IOException`s because another process holds `RD_LearnEnglish.sln`, not project compilation
failures. No English-proficient review, audio review, full Unity suites, Player build, actual Play, learner sessions or
device checks were performed.

10 December 2026 · LE-070 partial L08 implementation and validation: Added draft B1 unit `b1.propose-solutions` with
eight recognition, assembly, typed-recall and use exercises for offering `We could...` and `What if...` suggestions in
work and everyday plans. A recognition item assesses a useful proposed action separately from the target grammar; an
alternate recall context applies the same Thursday-rescheduling answer to dinner plans. `Test-ContentValidator.py`
passed **12/12**, `Test-AudioManifest.py` passed **11/11**, and `Validate-Content.py` passed (111 units / 2,887
exercises; 105 draft, 6 structurally validated; 4 missions/transfers; 56 audio records). Unity Editor `7000.0.0a23`
focused EditMode passed **1/1**: the first attempt showed the Editor had not imported the new resource; after
`Assets/Refresh`, `LearningTests.SolutionsLessonSeparatesUsefulIntentFromSuggestionFormsAndTransfersBetweenContexts`
passed. Console ground truth is idle with `compilationFailed=false`; the snapshot reports 2 current errors and 29
warnings. One new error since cursor 2738 is Rider's `IOException` because another process holds `RD_LearnEnglish.sln`,
not a project compilation error. No human English-proficient review was performed, so the unit remains `draft` and
naturalness/appropriateness are unconfirmed. No audio, full Unity suites, Player build, actual Play, learner sessions or
device checks were performed.

10 December 2026 · LE-069 partial L07 implementation and validation: Added draft B1 unit `b1.clarify-requirements` with
eight recognition, assembly, typed-recall and use exercises for asking what a ticket phrase means and checking a
proposed interpretation. The alternate review repeats `What do you mean by soon?` in an order-delivery context. The
first focused Unity run exposed that `LearningTests.SetUp()` intentionally changes runtime unit statuses to `validated`;
the test was corrected to assert the authored JSON status, which remains `draft`, and the final
`LearningTests.RequirementsLessonClarifiesTicketsAndReviewsTheQuestionInAnOrderContext` run passed **1/1** on Unity
Editor `7000.0.0a23`. `Test-ContentValidator.py` passed **12/12**, `Test-AudioManifest.py` **11/11**, and
`Validate-Content.py` passed (110 units / 2,879 exercises; 104 draft, 6 structurally validated; 4 missions and 4
transfers; 56 audio records). The final Unity Console snapshot was idle with compilation not failed (1 current error, 29
warnings); four new entries since cursor 2634 are Rider `IOException`s because another process holds
`RD_LearnEnglish.sln`, not project compilation failures. No human English-proficient review was performed, so
naturalness remains unconfirmed and the unit stays `draft`; no audio, full Unity suites, Player build, actual Play,
learner sessions or device checks were performed.

10 December 2026 · LE-068 partial gate verification: Four targeted EditMode scenarios passed **1/1 each** on Unity
Editor `7000.0.0a23`:
`DailyStandupVerticalSliceTests.DailyStandupSessionSavesAnErrorAndListeningEvidenceAndResumesAtRecall`,
`MissionSessionTests.MeetingMissionRecoversFromIncorrectRescheduleAndKeepsScenarioGoalSeparateFromCanDo`,
`MissionSessionTests.IncidentMissionClarifiesUnknownResponsesAndProvidesASeparateTransfer`, and
`MissionSessionTests.DailyStandupMissionResumesAfterIncorrectAnswerAndCompletesItsSeparateTransfer`. They exercise an
incorrect lesson response, mission clarification/error paths, authored answer variants, completion and transfer
behavior; they are scripted tests, not learner sessions. `Test-ContentValidator.py` passed **12/12**,
`Test-AudioManifest.py` passed **11/11**, and `Validate-Content.py` passed (109 units / 2,871 exercises; 103 draft, 6
structurally validated units; 4 structurally validated missions and transfers; 56 audio records). Unity Console had no
new error entries after cursor `2626`; compilation was idle and `compilationFailed` was false, while the snapshot still
reported 1 current error and 29 warnings. LE-068 remains **BLOCKED**: no real English/editorial review, audible
recording review, manual localization review, or three actual full learner sessions were performed; audio
provenance/license remain `unverified` (see `docs/ASSETS.md`). Full EditMode/PlayMode suites, Player build, actual Play,
and device checks were not run; structural `validated` does not mean editorial approval.

10 December 2026 · LE-067 partial implementation and validation: Added a focused Past Simple contrast choice to
`b1.daily-standup`, requiring `I fixed it yesterday.` when the completed time is explicit. The new step is covered in
`DailyStandupVerticalSliceTests`, which also confirms the lesson still saves and resumes at recall. Unity Editor
`7000.0.0a23` focused EditMode passed **1/1**; `Test-ContentValidator.py` passed **12/12**, `Test-AudioManifest.py`
passed **11/11**, and `Validate-Content.py` passed (109 units / 2,871 exercises, 6 structurally validated units, 4
validated missions, 4 transfers and 56 audio records). Staged and unstaged `git diff --check` passed; the unstaged check
emitted an LF-to-CRLF notice for the test file. LE-067 remains **BLOCKED**: no real English-proficient reviewer reviewed
L06/M03, no audible listening check was performed, and the reused clip's provenance/license remain `unverified` (see
`docs/ASSETS.md`). No full EditMode/PlayMode suite, Player build, or actual Play run was performed; `validated` denotes
structural checks only.

10 December 2026 · LE-066 M02 incident: Added structurally validated five-node A2 mission `mission.software-incident`
with two intent skills: reporting a bug found yesterday and clarifying when the app failure occurs. Unknown responses
route to authored NPC clarification; the focused EditMode test verified self-check fallback, successful clarification,
completion without can-do confirmation, and a separate typed-recall transfer in `travel.hotel-booking`.
`MissionSessionTests.IncidentMissionClarifiesUnknownResponsesAndProvidesASeparateTransfer` passed **1/1**;
`Test-AudioManifest.py` passed **11/11**, `Test-ContentValidator.py` **12/12**, and `Validate-Content.py` passed (109
units / 2,870 exercises, 4 structurally validated missions, 4 transfers and 56 audio records). Unity `7000.0.0a23`
recompile completed with `failed: false`, `errors: []`; the Editor is ready, compilation idle and Play Mode stopped.
Console ground truth reports **3 current errors and 29 warnings**; the error entries are Rider `IOException`s because
another process holds `RD_LearnEnglish.sln`, not C# compilation failures. No audio was added; PlayMode, Player build,
native-speaker review, learner trial, audio-quality/rights review and device checks were not run; `validated` means
structural validation only.

10 December 2026 · LE-065 L05 explain a problem: Added structurally validated A2 unit `a2.explain-problem` with eight
recognition, assembly, typed-recall and use exercises for support and QA contexts. It practices `The problem is...`, the
`It doesn't work when...` pattern, singular `doesn't` and plural `don't`, with authored natural alternatives; typed
recall transfers to a separate coffee-machine scenario in the legacy lesson flow, not v2 `Transfer` evidence. The
focused EditMode test initially exposed that the model phrase was not accepted as an authored answer; an explicit
`The problem is that...` variant and its direct alternative were added, after which
`LearningTests.ProblemLessonSeparatesSingularAndPluralNegativesAndTransfersRecallToAnAppliance` passed **1/1**.
`Test-AudioManifest.py` passed **11/11**, `Test-ContentValidator.py` **12/12**, and `Validate-Content.py` passed (109
units / 2,870 exercises, 6 structurally validated units, 3 missions, 3 transfers and 56 audio records). Unity
`7000.0.0a23` recompile completed with `failed: false`, `errors: []`; Console ground truth is idle/not failed with **1
current error and 29 warnings**, the error being Rider's `IOException` because another process holds
`RD_LearnEnglish.sln`. No audio was added; native-speaker review, learner trial, full Unity suites, PlayMode, Player
build, audio-quality/rights review and device checks were not run; `validated` means structural validation only.

10 December 2026 · LE-064 L04 tell what happened: Added structurally validated A2 unit `a2.tell-what-happened` with
eight recognition, assembly, typed-recall and use exercises. Content practices Past Simple with `yesterday` and `ago`,
affirmative/negative/question forms, parcel delivery and bug reporting; one typed-recall prompt transfers to the
separate missed-train context. `LearningTests.PastEventsLessonPracticesYesterdayAgoAndTransfersRecallToTravel` passed
**1/1** after aligning assertions with the authored answer and context. `Test-AudioManifest.py` passed **11/11**,
`Test-ContentValidator.py` **12/12**, and `Validate-Content.py` passed (108 units / 2,862 exercises, 5 structurally
validated units, 3 missions, 3 transfers and 56 audio records). Unity `7000.0.0a23` recompile completed with
`failed: false`, `errors: []`; Console ground truth reports compilation idle/not failed, **2 current errors and 29
warnings**, with recent error entries showing Rider `IOException`s because another process holds `RD_LearnEnglish.sln`.
No audio was added; native-speaker review, learner trial, full Unity suites, PlayMode, Player build,
audio-quality/rights review and device checks were not run; `validated` means structural validation only.

10 December 2026 · LE-063 M01 plans and meeting: Added structurally validated five-node A2 mission
`mission.meeting-reschedule`, covering a meeting-time proposal, rescheduling and confirmation with connected
clarification fallbacks. The mission goal is a specific scenario objective, separate from the lessons' can-do statement;
a separate typed-recall transfer `lesson.meeting-time-transfer` practices confirming a neighbor visit in
`home.neighbor-visit`. The focused EditMode test verified error recovery through clarification to completion, distinct
goal/can-do, and the new transfer context. Its first run exposed a missing authored alternative
(`Friday at 10 a.m. works for me.`); the alternative was added and the final test passed **1/1** on Unity `7000.0.0a23`.
`Test-ContentValidator.py` passed **12/12** and `Validate-Content.py` passed (107 units / 2,854 exercises, 3
structurally validated missions, 3 structurally validated transfers and 56 audio records); Unity recompile returned
`up_to_date`. Console ground truth reports compilation idle/not failed, **3 current errors and 29 warnings**; the
retrieved, truncated error output includes Rider `IOException`s because another process holds `RD_LearnEnglish.sln`; no
task-related compilation failure was reported. No audio was added; full Unity suites, PlayMode, Player build,
native-speaker review, learner trial, audio-quality/rights review and device checks were not run; `validated` means
structural validation only.

10 December 2026 · LE-062 L03 reschedule a meeting: Added structurally validated A2 unit `a2.reschedule-meeting` with
eight recognition, assembly and typed-recall exercises. Phone-call practice offers authored alternatives for moving a
meeting or rescheduling it and confirms the new time; typed recall changes the context to a clinic appointment and uses
distinct `appointment` phrasing. This provides contextual transfer in the legacy lesson flow, not v2 `Transfer` evidence
because no explicit skill/context mappings are authored.
`LearningTests.RescheduleLessonPracticesRequestsAndConfirmationInMeetingAndBookingContexts` passed **1/1**;
`Test-AudioManifest.py` passed **11/11**, `Test-ContentValidator.py` **12/12**, and `Validate-Content.py` passed (107
units / 2,854 exercises, 4 structurally validated units, 56 audio records). Unity `7000.0.0a23` focused EditMode passed
**1/1** after the authored rule was clarified with an explicit reschedule example. The Editor is ready, Play Mode is
stopped and compilation is not failing; Console ground truth reports 4 errors and 30 warnings. The available error
listing includes `CS0103` references to `profile` in `BootFlowTests.cs` (lines 863, 867 and 872) and Rider `IOException`
s because another process holds `RD_LearnEnglish.sln`; these unrelated diagnostics were not changed, and the full
Console list was truncated. No audio was added; full suites, PlayMode, Player build, native-speaker review, learner
trial, audio-quality/rights review and device checks were not run; `validated` means structural validation only.

10 December 2026 · LE-061 L02 agree on time: Added structurally validated A2 unit `a2.agree-on-time` with eight
recognition, assembly and typed-recall exercises for proposing availability, checking whether a time suits someone, and
confirming a visit time. Authored answer variants include both `Are you free on Friday evening?` and the conversational
`Are you free Friday evening?`; recall is exercised in meeting and visit contexts as legacy-flow practice, not v2
`Transfer` evidence because no explicit skill/context mapping is authored. `Test-AudioManifest.py` passed **11/11**,
including the exact text-only A2 exemptions and the negative check that other A2 units still require recordings;
`Test-ContentValidator.py` passed **12/12**; `Validate-Content.py` passed (106 units / 2,846 exercises, 3 structurally
validated units, 56 audio records). Unity `7000.0.0a23` recompile completed with `failed: false`, `errors: []`, and the
focused EditMode test passed **1/1**. Initial focused runs exposed two test-only substring mismatches (`встретиться` vs
`встреч`, `в гости` vs `визит`); assertions were aligned with the authored contexts and the final run passed. No audio
was added. Full Unity suites, PlayMode, Player build, native-speaker review, learner trial, audio-quality/rights review
and device checks were not run; `validated` here means structural validation only.

10 December 2026 · LE-060 L01 ask to repeat: Added structurally validated A2 unit `a2.ask-to-repeat` with six
recognition, assembly and typed-recall exercises. Typed-recall prompts cover asking about an address and clarifying a
colleague's meeting time; explanations distinguish asking someone to repeat from speaking more slowly.
`Tools/Validate-Content.py` allows this explicitly text-only A2 unit without recordings; the audio tests confirm all
other A2 units still require two. `Test-AudioManifest.py` passed **11/11**, `Test-ContentValidator.py` passed **12/12**,
and `Validate-Content.py` passed (105 units / 2,838 exercises, 2 validated units, 56 audio records). Unity `7000.0.0a23`
recompile succeeded (`failed: false`, `errors: []`) and the focused EditMode test passed **1/1**. Two new Console errors
since the saved cursor are Rider `IOException`s because another process holds `RD_LearnEnglish.sln`; compilation remains
idle/not failed and the current ground truth reports 1 Console error and 30 warnings. No audio assets were added; no
listening-quality or rights review was performed. Full EditMode/PlayMode suites, Player build, manual/native review,
learner trial and device checks were not run.

10 December 2026 · LE-059 vertical slice L06 + M03: Added one structurally validated B1 daily stand-up lesson with
model, recognition, assembly, listening and final typed recall; `audioId` reuses the existing manifest clip
`a2.progress-update.18` with an exact transcript match. Added a validated six-node mission with an authored
incorrect-answer clarification path, two intent skills, and a separate typed-recall transfer in a new home context.
`Test-AudioManifest.py` passed **9/9**, `Test-ContentValidator.py` passed **12/12**, and `Validate-Content.py` passed
(104 units / 2,832 exercises, 2 missions, 2 transfers and 56 audio records). Unity `7000.0.0a23` focused EditMode passed
**3/3** LE-059 tests; focused PlayMode passed **1/1** for bundled audio playback through the explicit ID.
`dotnet build Main.EntryPoint.csproj --no-restore` succeeded with **0 errors / 2 warnings** about the existing obsolete
`.sln` alongside `.slnx`. Unity compilation is idle and not failed; one current Console error is the existing Rider
`IOException` when project generation attempts to delete `RD_LearnEnglish.sln` while another process holds it. Full
suites, Player build, manual walkthrough, native-speaker review, learner trial, audio-quality/rights review and device
validation were not run. Audio provenance/license remain `unverified`; publication statuses mean structural validation
only.

10 December 2026 · LE-058 content authoring templates: Added `docs/CONTENT_AUTHORING_TEMPLATES.md` with current-schema
`Unit`/`Exercise`, authored transfer, mission and audio manifest templates, plus language, ambiguity, rights and
evidence checklists. The five JSON examples parsed successfully; they are syntax checks only and retain placeholders, so
they are not ready-to-ship content. `git diff --check` and `git diff --cached --check` passed. The content validator,
Unity compilation/tests, audio listening/rights review, native-speaker review and learner trial were not run for this
documentation-only change. No curriculum records, runtime code, audio assets or publication statuses were changed.

10 December 2026 · LE-057 Editor content validator: Added the `Learn English/Validate Content` menu command, which runs
the existing comprehensive Python validator and writes its PASS/FAIL report to the Unity Console. The report includes
pack/version/locale, units/exercises, missions/transfers/audio records and publication-status counts; validator checks
cover JSON/resource references, IDs, stages, authored alternatives, contexts, mission graphs, audio and project assets.
`python Tools\Test-ContentValidator.py` passed **12/12** invalid fixtures, `python Tools\Test-AudioManifest.py` passed
**6/6**, and `python Tools\Validate-Content.py` passed (103 units / 2,828 exercises; 56 audio records; all 103 units
remain draft). No CI workflow exists. `Assembly-CSharp-Editor.csproj` compilation was **not verified**: the generated
project references stale Unity 6000.6 paths and a missing `Assets\Welcome\Welcome2DScript.cs` through
`Unity.2D.Welcome.csproj`; Unity 7 Editor compilation/menu execution and actual Play were not run. No content or save
files were modified.

10 December 2026 · LE-056 versioned content pack and draft gating: Added Core `ContentPackManifest` schema 1 with pack
ID/version, locale and explicit Resources references for units, skills, variants, missions, audio and supporting data.
Boot validates the manifest and resources before composition and reports pack/resource context on errors; existing
curriculum, mission, audio and save files are retained. The legacy and skill Today/ReviewOnly planners exclude draft
units/variants, draft missions and their transfers are unavailable, and Today/ReviewOnly checkpoints referencing draft
curriculum steps are rejected without rewriting profiles; ManualPractice is unaffected. Focused EditMode regression
cases were added; test fixtures use an in-memory validated copy. All 103 curriculum units remain draft and are excluded
from Today/ReviewOnly; the clinic mission is marked `validated` for structural checks only and remains independently
eligible when its budget permits. `Tools/Validate-Content.py` passed (103 pilot units / 2,828 exercises),
`Test-AudioManifest.py` passed **6/6**, and staged/unstaged `git diff --check` passed.
`dotnet build Main.EntryPoint.csproj --no-restore` succeeded with **0 errors / 82 warnings** (including missing optional
Google resolver assemblies); direct `RD_LearnEnglish.sln` build failed because 19 generated project files are absent.
Unity `7000.0.0a23` batch EditMode exited with code 1 before the test runner and produced no XML report; Unity
compilation, EditMode/PlayMode tests and actual Play are **not verified**. No audio assets, unverified provenance, or
save files were modified.

10 December 2026 · LE-055 assessment: **BLOCKED**. The manifest contains 56 bundled listening clips, all with `source`
and `license` set to `unverified`; repository inspection found no separate model-pronunciation or slow audio variants.
`EnglishBootstrap` creates `WebWordSpeech` only for debug builds, so the unofficial network endpoint is not a Release
dependency, and listening already resolves local manifest clips. LE-055 is not complete because approved offline model
recordings, verified model/voice provenance and redistribution terms, and the associated audio review are not evidenced.
No runtime, learning-content or media changes were made; Unity/tests and audio-quality review were not run.

### Milestone 3 — Skill model, migration and assessment (LE-030–LE-054)

10 December 2026 · LE-054 unified playback and cancellation: Added Boot-owned `AudioPlaybackCoordinator` implementing
both playback interfaces, with backend availability, cross-backend stop, linked speech cancellation, adapter disposal
and UI lifetime cancellation/stale-result protection. Unity script recompile completed with `failed: false`,
`errors: []`. Focused PlayMode passed **9/9**: `BundledListeningPlaybackTests` **5/5** (including cross-backend
switching, disposal during speech and cancelled web request), `BusScenarioMovesFromRecognitionToIndependentRecall`
**1/1**, `VocabularySearchShowsSavedRecallAfterMistakeAndRestart` **1/1**, `ApplicationPauseStopsListeningPlayback`
**1/1**, and `MissionChatCanReachCompletedResultWithoutConfirmingMastery` **1/1**. `Test-AudioManifest.py` passed
**6/6**, `Validate-Content.py` passed (103 pilot units / 2,828 exercises), and staged/unstaged `git diff --check` passed
with only LF-to-CRLF notices. No full PlayMode suite, Player build, audible hardware test, Android/device validation or
native review was run.

10 December 2026 · LE-053 audio manifest: Added Core `AudioManifest`/`AudioManifestIndex`, a versioned
`AudioManifest.json` mapping all 56 existing recordings to explicit clip and `AudioCue` paths, and legacy ID references
to curriculum transcript/voice data. `BundledListeningPlayback` now resolves audio IDs and legacy exercise IDs through
the injected index instead of constructing `Listening/A2/` paths. `Test-AudioManifest.py` passed **6/6**, including
duplicate audio/legacy IDs, duplicate clip paths and a missing-file fixture; `Tools/Validate-Content.py` passed for the
full 103-unit / 2,828-exercise pilot, including asset GUID/reference checks. A direct Unity `7000.0.0a23` batch EditMode
launch exited with code 1 before creating its XML test report; Unity compilation, EditMode/PlayMode playback, audible
output, native review and source/license compliance are **not verified**. The manifest marks current audio source and
license as `unverified`; no Player build or device check was run.

10 December 2026 · LE-052 mission chat and checkpoint close: Updated `02_GDD.md` before implementing exact authored
response matching, neutral mission self-check, chat history and result-close rules. Boot now validates the limited
`MissionContent.json` clinic pilot and its separate typed-recall transfer variant; Today and due-only ReviewOnly plans
attach the bounded mission when budget allows, while the transfer lesson is indexed for mission validation but excluded
from the ordinary lesson pool. The UI Toolkit lesson screen shows the goal, repeated NPC role, bounded scrolling
history, typed response, optional hint/speech, skip, explicit exit, retry, and distinct completion/exit results; mission
history stores matched authored phrases or neutral markers, never raw learner text. Mission outcomes do not mutate
mastery/can-do; existing independent exercise can-do is displayed separately, and confirmed result close clears both
checkpoint slots. Unity `7000.0.0a23` recompile succeeded (`failed: false`, `errors: []`); full EditMode passed
**286/286** and full PlayMode passed **39/39**. `Tools/Validate-Content.py` passed including mission graph/transfer
checks (103 pilot units / 2,828 exercises); staged and unstaged `git diff --check` passed, with only LF-to-CRLF notices.
Final Editor is ready, compilation idle/not failed and Play Mode stopped. Console ground truth reports **1 current error
and 0 current warnings**; recent errors are repeated Rider `IOException`s because another process holds
`RD_LearnEnglish.sln`, not project compilation errors. No Player build, manual visual walkthrough,
device/keyboard/safe-area check, or native-speaker/pedagogical review was run; the mission remains a limited authored
pilot. T15 was removed from the active roadmap, LE-053 is next, and no commit was created.

10 December 2026 · LE-051 mission/session plan and checkpoint: Updated `02_GDD.md` before implementing the activity
cost, persistence, resume and transfer rules. `MissionDefinition` now carries a stable graph content version and
context; `MissionSessionPlanBuilder` attaches an authored independent transfer variant for the same skill in a different
context, trims ordinary steps to fit the time budget, or returns the unchanged plan when the mission+transfer cannot
fit. `MissionSession` commits each response, skip and explicit exit to the owning v1 or v2 profile slot with a unique
attempt ID; failed writes retry the same snapshot, and restore validates plan/mission/version/path before continuing
from the saved node. Mission completion never mutates learning progress or credits transfer; `LessonSession` refuses
mission-owned checkpoints. Focused `MissionSessionTests` passed **5/5**, full EditMode **281/281**, full PlayMode
**37/37**, and Unity `7000.0.0a23` recompile completed with `failed: false`, `errors: []`. `Tools/Validate-Content.py`
and `git diff --check` passed; only LF-to-CRLF notices were emitted. No Player build, mission UI walkthrough, authored
production scenario or device validation was run; T14 remains partial and LE-052 is next.

10 December 2026 · LE-050 MissionRunner: Updated `02_GDD.md` before implementing runtime mission rules. Added a pure
Core `MissionRunner` that validates and snapshots the authored graph, exposes only the current node's intent
transitions, follows correct transitions and routes `Incorrect`, `MinorTypo` and `NeedsSelfCheck` to fallback;
`Unavailable` remains on the node, skip follows fallback without a learning attempt, and explicit exit preserves the
current node. Terminal evidence snapshots preserve node, outcome, channel, assistance and transition but do not mutate
`SkillProgress` or confirm can-do. Focused `MissionRunnerTests` passed **7/7**, full EditMode passed **275/275**, and
full PlayMode passed **37/37** on Unity `7000.0.0a23`; recompile returned `up_to_date`, and `Tools/Validate-Content.py`
passed (pilot counts: A0 7, A1 28, A2 28, B1 18, B2 16, C1 6 / 2,828 exercises). Final Console ground truth reports
compilation idle/not failed, **1 current error and 30 current warnings**; six error entries since cursor 710 are Rider
project-generation `IOException`s because another process holds `RD_LearnEnglish.sln`. Warnings include the known
missing `settings-v1` source and package obsolete-API/serialization diagnostics. Editor is ready with Play Mode stopped.
No Player build, authored production mission, SessionPlan/checkpoint integration, UI walkthrough or device validation
was run; LE-003 remains blocked and LE-051 is next.

10 December 2026 · LE-049 mission graph contract: Updated `02_GDD.md` before implementation. Added serializable Core
`MissionDefinition`, `MissionNode` and `MissionTransition`; validation resolves one/two primary skills and `intent`
references against `SkillCatalog`, enforces 3–6 unique nodes, one non-interactive finale, valid intent/fallback targets,
full start/finale reachability and a cycle-free graph. The fallback target's NPC line supplies clarification, keeping
the six-node cap equal to the maximum NPC replies; MissionRunner and authored production missions are not part of this
task. Focused `MissionDefinitionTests` passed **14/14**, full EditMode passed **268/268**, and PlayMode passed **37/37**
on Unity `7000.0.0a23` (Unity CLI `1.3.0`); recompile completed with `failed: false`, `errors: []`.
`Tools/Validate-Content.py` passed (limited pilot: 103 units / 2,828 exercises); staged and unstaged `git diff --check`
passed, with only LF-to-CRLF notices. Editor is ready, Play Mode stopped and compilation idle/not failed. Console has
**1 current error and 0 current warnings**; five error entries since cursor 597 are Rider project-generation
`IOException`s because another process holds `RD_LearnEnglish.sln`, not project compile errors. No Player build, manual
mission walkthrough or device validation was run.

10 December 2026 · LE-048 runtime pilot: `EnglishBootstrap` loads and validates the two-skill catalog plus four explicit
exercise/context mappings, but does not invoke v1→v2 migration before first release; a PlayMode test confirms
`adult-english-v1` remains byte-identical and Boot does not create `profile-v2`. `SkillTodayPlanBuilder` composes
due-first v2 skill steps with legacy steps for unmapped IDs; duplicate mapped skills are rejected in plans/checkpoints.
`LessonSession` stores mapped evidence/checkpoint atomically in v2 and keeps `SelfReported` separate from answer scoring
and review scheduling. Full EditMode passed **254/254** and PlayMode **37/37** on Unity `7000.0.0a23`; recompile
completed with `failed: false`, `errors: []`. The post-dialogue content validator passed (pilot counts unchanged: 103
units / 2,828 exercises), and staged/unstaged `git diff --check` passed with only LF-to-CRLF notices. Console ground
truth reports compilation idle/not failed, **1 current error and 0 current warnings**; the error logs are repeated Rider
project-generator `IOException`s because another process holds `RD_LearnEnglish.sln`. No new errors appeared during the
final status query. No Player build, manual visual walkthrough, UI-import warning audit or device verification was run.
The pilot is limited and unreviewed; LE-003 remains blocked, and LE-050 is next.

9 December 2026 · LE-047 open response and self-check: Updated `02_GDD.md` before extending authored open-response
examples. `ExerciseVariant.intentAlternatives` is optional and valid only for `SelfCheck` variants; `AnswerEvaluator`
applies the normal exact normalization to authored models and full-utterance alternatives, while keyword-only or unknown
paraphrases remain `NeedsSelfCheck`. The legacy dialogue feedback displays all authored answer examples without the
incorrect style or v1 learning-progress mutation. v2 `SelfReported` evidence is constrained to its separate channel and
`SelfCheck` mode; `ReviewPolicy` records it without recognition/independent counters, mastery or review scheduling.
Focused intent-alternative EditMode passed **1/1**, full EditMode **246/246**, and full PlayMode **35/35**; Unity
`7000.0.0a23` recompile succeeded. `Tools/Validate-Content.py` passed (pilot only: 103 units / 2,828 exercises); staged
and unstaged `git diff --check` passed with only LF-to-CRLF notices. Editor is ready with Play Mode stopped; Console
ground truth reports compilation idle/not failed, **1 current error and 0 current warnings**. Recent errors are Rider
`IOException`s because another process holds `RD_LearnEnglish.sln`, not C# compilation errors. v2 SelfReported input and
persistence are not wired into the runtime UI/Boot and remain part of LE-048. No Player build, dedicated visual/manual
walkthrough, or device check was run. LE-003 remains blocked; LE-048 is next.

9 December 2026 · LE-046 listening evidence and unavailable playback: Updated `02_GDD.md` before implementing
playback-gated listening answers and transcript-only assisted Reading. `Exercise.HasListeningPrompt` covers prompts with
`speechText`, including those without a bundled recording; `LessonSession` rejects typed, Choice, Assembly and Matching
responses until bundled audio or online speech reports `Started`. Without playback, the outcome is `Unavailable` and no
attempt is saved; revealing the transcript changes the evidence channel to `Reading` and marks the response assisted.
The pre-fix regression failed as expected (`Expected: False; But was: True`); after the fix the same test passed
**1/1**. Unity `7000.0.0a23` recompile succeeded (`failed: false`, `errors: []`); focused PlayMode bus scenario passed
**1/1**, and the full EditMode+PlayMode suite passed **278/278** with no skips or inconclusive tests.
`Tools/Validate-Content.py`, staged and unstaged `git diff --check` passed; the unstaged check emitted only LF-to-CRLF
notices. Final Editor status is ready with Play Mode stopped; Console ground truth reports **1 current error and 29
current warnings**, with no new error entries after cursor 1491. The error is Rider's solution-lock `IOException`, not a
compile failure; warnings are package-level deprecation/serialization diagnostics, with no project-specific UI import
warning identified. Tests use playback-result doubles; no Player build, manual walkthrough, visual review, audible
hardware check or device check was run. LE-003 remains blocked; LE-047 is next.

9 December 2026 · LE-045 recognition, assembly and matching: Updated `02_GDD.md` before implementing per-pair skill
evidence. Authored Matching variants validate three/four pairs, unique normalized labels and distinct lesson-owned skill
IDs; legacy mappings are deliberately left unset by the adapter. `MatchingEvaluator` returns an exact normalized
Correct/Incorrect/Skipped result per linked skill; `ReviewPolicy` records unassisted matching as recognition only, with
no recall-stage advancement, while Assembly remains supported production. Unity `7000.0.0a23` recompile succeeded
(`failed: false`, `errors: []`); the combined EditMode+PlayMode run passed **271/271**, with no skips or inconclusive
tests. `Tools/Validate-Content.py` passed (pilot only: 103 units / 2,828 exercises); staged and unstaged
`git diff --check` passed, with LF-to-CRLF notices only. Unity Console is idle and compilation is not failing; the
latest status reports **1 current error and 0 warnings**. The error since cursor 1329 is Rider's `IOException` because
another process holds `RD_LearnEnglish.sln`; it is not a compiler error. Production v2 catalog/plan/checkpoint/UI
integration remains LE-048. No Player build, manual walkthrough, visual review or device check was run. LE-003 remains
blocked; LE-047 is next.

9 December 2026 · LE-044 typed recall and authored alternatives: Updated `02_GDD.md` before implementing exact-only
accepted-answer matching, cautious `MinorTypo` classification for one unique single-letter edit in a long alphabetic
token, and `NeedsSelfCheck` for unknown typed dialogue responses. `MinorTypo` is recorded as unsuccessful and does not
add success/recall/can-do; self-check persists an unchanged profile and a distinct optional checkpoint outcome,
including stable attempt ID across failed-write retry. Focused `AnswerEvaluationTests` passed **17/17**; the combined
EditMode and PlayMode run passed **260/260** with no skips or inconclusive tests. Unity `7000.0.0a23` recompile
succeeded (`failed: false`, `errors: []`); `Tools/Validate-Content.py` passed (pilot only: 103 units / 2,828 exercises);
staged and unstaged `git diff --check` passed, with only LF-to-CRLF notices on unstaged files. Editor is ready,
compilation idle/not failed and Play Mode stopped. Console ground truth reports **1 current error and 0 current
warnings**; recent errors are Rider `IOException`s because another process holds `RD_LearnEnglish.sln`, not C#
compilation errors. No Player build, standalone manual walkthrough, visual feedback review or device check was run.
LE-003 remains blocked; LE-045 is next.

9 December 2026 · LE-043 common answer evaluation: Added Core `AnswerOutcome`, immutable `AnswerEvaluation` and pure
`AnswerEvaluator`. Evaluation is deterministic for the same answer/authored alternatives/evidence kind, carries feedback
key, canonical answer, matched alternative and optional error category, and cannot mutate profile state; `LessonSession`
exposes the result while only Correct/Incorrect use the existing v1 learning policy and Skip remains unrecorded.
MinorTypo, NeedsSelfCheck and Unavailable are supported result values, but their decision rules are deferred to
LE-044/046/047. Unity `7000.0.0a23` recompile succeeded (`failed: false`, `errors: []`); focused EditMode passed
**12/12**, full EditMode **220/220**, and full PlayMode **35/35**. `Tools/Validate-Content.py` passed (pilot only: 103
units / 2,828 exercises); staged and unstaged `git diff --check` passed with only LF-to-CRLF notices. Editor is ready,
compilation idle/not failed and Play Mode stopped. Console reports **1 current error and 0 current warnings**; the error
is the known Rider project-generation `IOException` because another process holds `RD_LearnEnglish.sln`. No Player
build, standalone manual walkthrough or device check was run. LE-003 remains blocked; LE-044 is next.

9 December 2026 · LE-042 hint ladder and manual difficulty: Updated `02_GDD.md` before implementation. `LessonSession`
now marks the response assisted before each of four optional hint rungs; the UXML-backed legacy UI shows meaning, first
accepted-answer word, a word bank and the exact model. Manual difficulty ratings are stored in settings only; “too easy”
offers typed cold recall only for a previously recorded exercise and only after manual practice, while “skip topic”
returns to the catalog without recording the current exercise. Cold recall forces typed input and can create recall
evidence only after a correct unassisted answer; Today/ReviewOnly checkpoint flows do not offer it. Unity `7000.0.0a23`
recompile succeeded (`failed: false`, `errors: []`); full EditMode passed **208/208** and full PlayMode **35/35**.
`Tools/Validate-Content.py` passed (pilot only: 103 units / 2,828 exercises); staged and unstaged `git diff --check`
passed with only LF-to-CRLF notices. Editor is ready, Play Mode stopped, and compilation is idle/not failed. Console
reports **1 current error and 1 warning**: Rider project generation cannot replace the locked `RD_LearnEnglish.sln`, and
the existing LE-003 `settings-v1` source has no valid primary/backup copy. No Player build, standalone manual
walkthrough, visual review or device check was run. LE-003 remains blocked; LE-043 is next.

9 December 2026 · LE-041 per-skill difficulty adaptation: Added Core `SkillAdaptationPolicy` and immutable
`SkillAdaptationAssessment`. It evaluates the latest ten eligible unassisted Writing/Listening `Correct`/`Incorrect`
events for one skill, recommends a simpler authored variant below 60% or after two consecutive eligible errors,
recommends fewer supports above 85% with at least five eligible attempts, and otherwise keeps current difficulty.
Unsupported, assisted and non-objective outcomes are excluded; assessment does not mutate progress or alter
mastery/CEFR. Unity `7000.0.0a23` recompile succeeded (`failed: false`, `errors: []`); focused EditMode passed **7/7**,
full EditMode **205/205**, and full PlayMode **32/32**. `Tools/Validate-Content.py` passed (pilot only: 103 units /
2,828 exercises); staged and unstaged `git diff --check` passed, with only expected LF-to-CRLF notices. Editor is ready,
compilation idle/not failed, and Play Mode stopped. Console has **1 current error and 0 current warnings**; retrieved
errors are Rider `IOException`s because another process holds `RD_LearnEnglish.sln`, not C# compilation errors. No
Player build, manual walkthrough or device check was run; policy is not wired to Boot/planner/UI. LE-003 remains blocked
on its real settings source; LE-042 is next.

9 December 2026 · LE-040 standalone skill planner: Added Core `SkillSessionPlan`/`SkillSessionStep` DTOs and
`SkillSessionPlanner` over validated `SkillCatalogIndex`, authored lessons and a v2 `SkillProfile`. It resolves only
explicit primary-skill or legacy mappings, allows a catalogued skill without a profile record as a New Today goal
without mutating the profile, keeps ReviewOnly due-only, prioritizes due repairs/reviews, respects future dates and
repair limits, and uses `SkillKnowledgePolicy` to identify insufficient independent confirmation. Variant selection
prefers an unrecorded authored context, avoids the latest variant when possible, and considers independent-recall format
and lesson/review stage; one step per skill and finite 5/10/15 Today and 5/8 ReviewOnly limits are validated. Unity
`7000.0.0a23` recompile succeeded (`failed: false`, `errors: []`); focused `SkillSessionPlannerTests` passed **7/7**,
full EditMode **198/198**, and full PlayMode **32/32**. `Tools/Validate-Content.py` passed (pilot only: 103 units /
2,828 exercises); staged and unstaged `git diff --check` passed. Console ground truth is idle/not failed with **1
current error and 0 current warnings**; session entries include the known Rider `.sln` lock and transient Unity Pipeline
transport errors. No Player build, manual walkthrough, device check or production v2/Boot/UI integration was done;
LE-003 remains blocked on its real settings source, and LE-041 is next.

9 December 2026 · LE-039 knowledge status: Added Core `SkillKnowledgePolicy`, `SkillKnowledgeStatus` and
`SkillKnowledgeAssessment`, with `NeedsRefresh` as a separate due-state flag. Familiar requires unassisted correct
Choice; independent recall requires unassisted correct Writing/Listening; Retained requires two independent successes on
different UTC dates at least seven elapsed days apart; Applied additionally requires a successful independent attempt in
a new stable context. `ReviewPolicy` recomputes transfer against the known per-skill context set instead of trusting an
input flag. `SkillProgress.contextIds` is validated against `distinctContextCount` only when `contextHistoryComplete` is
true; legacy v2 data with absent context history remains loadable, existing distinct-context aggregates preserve earned
Applied status, and new transfer is credited only when novelty can be checked against complete or reconstructable
evidence. An initial full EditMode run exposed that Unity JSON restores an absent list as empty; the explicit
completeness flag fixed this compatibility case. Unity `7000.0.0a23` recompile succeeded (`failed: false`,
`errors: []`); focused EditMode passed **10/10**, final full EditMode **191/191**, and full PlayMode **32/32**;
`Tools/Validate-Content.py` passed (pilot only: 103 units / 2,828 exercises). Final staged and unstaged
`git diff --check` passed. Editor is ready with Play Mode stopped; Console reports **1 current error and 0 current
warnings**, with no new entries after cursor 338; the known current error is the Rider project-generation `IOException`
because another process holds `RD_LearnEnglish.sln`. Compilation is idle and not failed. The policy remains Core-only
and is not wired into Boot, planner or UI. Player build, manual walkthrough and device checks were not run. LE-003
remains blocked on the missing real settings source; LE-041 is next.

9 December 2026 · LE-038 v2 review policy: Added Core `ReviewPolicy` and optional `SkillProgress.repairDueUtc`. The
first non-self-reported learning event schedules an ordinary review for the next day; only unassisted correct
Writing/Listening on or after ordinary due advances the stage and schedules the next-stage interval, while early
practice, Choice and Assembly do not. Incorrect and assisted-correct answers preserve ordinary `dueUtc` and schedule a
one-day repair; pending repair dates suppress immediate retries, and skipped/unavailable outcomes do not enter history.
Aggregate recognition/independent counts are updated separately, old undated history remains undated, and evidence
retention stays capped at 100. Unity `7000.0.0a23` recompile succeeded (`failed: false`, `errors: []`); full EditMode
passed **181/181**, full PlayMode **32/32**; `Tools/Validate-Content.py` passed (pilot only: 103 units / 2,828
exercises). Staged and unstaged `git diff --check` passed; Git emitted only expected LF-to-CRLF notices. Console ground
truth is idle/not failed with **1 current error and 0 current warnings**; the error is the known Rider `IOException`
because another process holds `RD_LearnEnglish.sln`. The v2 policy is not wired into Boot or planner; Player build,
manual walkthrough and device checks were not run. LE-003 remains blocked on the missing real settings source; LE-040 is
next.

9 December 2026 · LE-037 profile export/import: Added `SkillProfileExportDocument` format version 1 and
`SkillProfileTransferService` with export, validation, an added/replaced/removed-skill preview, stale-snapshot rejection
and explicit whole-profile replacement. Before replacement, `SkillProfileImportBackupRepository` writes and reads back
the current v2 profile in `profile-v2-before-import`; invalid/unsupported JSON, stale previews and backup failures leave
the active profile untouched, while a failed replacement write leaves the verified backup available. Focused
`SkillProfileTransferTests` passed **6/6** and the full EditMode suite passed **173/173** on Unity `7000.0.0a23`;
recompile completed with `failed: false`, `errors: []`; `Tools/Validate-Content.py` passed (pilot inventory only: 103
units / 2,828 exercises). Staged and unstaged `git diff --check` passed; Git reported only expected LF-to-CRLF notices.
Console ground truth is idle/not failed with **1 current error and 33 warnings**; two error entries since cursor 32 are
Rider `IOException`s because another process holds `RD_LearnEnglish.sln`. The transfer service is not wired into Boot or
a file-picker UI. PlayMode, Player build, manual walkthrough and device checks were not run; LE-003 remains blocked on
the missing real settings source.

9 December 2026 · LE-036 v1-to-v2 migration and rollback: Added `LegacyProfileArchive`/`LegacyExerciseProgress`, a Core
converter that stores exact mapped and orphan legacy records separately from v2 mastery, `SkillProfileMigrationService`,
and an Infrastructure reader that validates v1 without requiring current content IDs. Before v2 write, a dedicated
migration-backup slot is written and read back; the source v1 document and optional checkpoint are not modified. The
service does not overwrite an existing v2, verifies the migrated archive after read-back, and a simulated v2 save
failure confirms v1 remains readable alongside the verified backup. Focused migration EditMode passed **3/3** before the
final legacy-archive shell-compatibility adjustment. The first full EditMode run reported **164/166**, exposing two
old-v2 compatibility failures; empty legacy-archive shells were then normalized while partial archives remain invalid,
and recompile succeeded (`failed: false`, `errors: []`). A full EditMode rerun was started, but the Editor/Pipeline
instance disappeared before test status could be collected (`STATUS_NO_INSTANCES`); the post-normalization full-suite
result is therefore **not verified**. `Tools/Validate-Content.py` passed (pilot only: 103 units / 2,828 exercises);
staged and unstaged `git diff --check` passed with only LF-to-CRLF notices. Unity CLI `1.3.0` matched the latest version
at check time. The last Console snapshot before the rerun reported 1 current error and 30 warnings with no compilation
failure; no later Console snapshot was available. No production catalog/mapping manifest is wired into Boot, so no real
profile was migrated. Player build, PlayMode, manual walkthrough and device checks were not run.

9 December 2026 · LE-035 legacy profile compatibility and explicit mappings: `Profile.Validate()` now preserves
non-empty exercise IDs and `lastUnit` strings that are absent from current content while retaining version,
duplicate-ID, counter-range and record-consistency validation. `ProfileRepository` loads, saves and reloads
removed-exercise progress unchanged. `LegacyProfileMappingManifest`/`LegacyProfileMappingIndex` use exact explicit
exercise-ID mappings and legacy-to-current unit aliases, accept removed source IDs, reject duplicate sources and unknown
skill/unit destinations, and do not infer mappings from `legacySenseId`; two variants with the same legacy sense remain
unmapped unless explicitly mapped. A stale `lastUnit` is retained for an explicit alias but does not prevent Today from
building a plan with a valid route. The load reproducer failed before the change with `InvalidSaveDataException` caused
by `Invalid exercise progress`; after the fix, focused legacy profile/mapping EditMode passed **5/5** and full EditMode
passed **163/163**. Unity `7000.0.0a23` recompile completed with `failed: false`, `errors: []`;
`Tools/Validate-Content.py` passed (103-unit pilot / 2,828 exercises), and staged/unstaged `git diff --check` passed
with expected LF-to-CRLF notices. Final Console status returned no new entries and reports compilation idle/not failed,
**1 current error and 31 warnings** (warning count varied 30–31 during repeated Editor refresh queries); the current
error is the recurring Rider `ProjectGeneration.Sync` `IOException` because another process holds `RD_LearnEnglish.sln`,
not a C# compile failure. No production mapping manifest is authored or wired into Boot; LE-036 migration/v2 orphan
archival, PlayMode, Player build, manual walkthrough and device checks were not run. LE-036 is next; LE-003 remains
blocked on the missing real settings source.

9 December 2026 · LE-034 versioned profile and isolated slot: Added Core `SkillProfile` (version 2) with unique
`SkillProgress` records, plus the Application repository port and Infrastructure `SkillProfileRepository` using the
separate `profile-v2` slot. Missing v2 data loads as an empty profile; unsupported or invalid existing data raises
`InvalidSaveDataException`, is preserved, and blocks overwrite, including on a fresh repository's first save. The v1
`adult-english-v1` profile remains unchanged and owns its optional atomic session checkpoint; no migration or checkpoint
movement is done before LE-036. Focused EditMode passed **3/3** and full EditMode passed **158/158**; Unity
`7000.0.0a23` recompile completed with `failed: false`, `errors: []`; `Tools/Validate-Content.py` and final
staged/unstaged `git diff --check` passed (only expected LF-to-CRLF notices). Console returned no new entries and
reports compilation idle/not failed, **1 current error and 29 warnings**. No PlayMode suite, Player build, manual
walkthrough, or device check was run. LE-035 is next; LE-003 remains blocked on the missing real settings source.

9 December 2026 · LE-033 SkillProgress and AttemptEvidence: Added serializable Core DTOs for skill aggregates and
bounded per-attempt evidence. The six channels (Viewing, Choice, Assembly, Writing, Listening, SelfReported), outcome,
assistance, transfer, UTC timestamp, duration and due-review flag are represented separately; validation rejects
malformed dates/outcomes, assisted or contextless transfer, cross-skill history, duplicate attempt IDs and invalid
aggregate ranges. Appending evidence copies the event, retains the newest 100 entries and does not infer
recognition/independent counts or mastery from exposure/self-report. Unity `7000.0.0a23` recompile succeeded
(`failed: false`, `errors: []`); focused EditMode passed **6/6** and full EditMode passed **155/155**, with no skips or
inconclusive tests. `Tools/Validate-Content.py`, staged and unstaged `git diff --check` passed; the unstaged check
reported only expected LF-to-CRLF notices. Console status returned no new entries and reports compilation idle/not
failed, **1 current error and 30 warnings**. No v2 save slot, ReviewPolicy, runtime/UI integration, PlayMode suite,
Player build, manual walkthrough or device check was run. LE-034 is next; LE-003 remains blocked on the missing real
settings source.

9 December 2026 · LE-032 skill catalog index: Added `SkillCatalogIndex.Build()` for pre-use validation and exact ordinal
lookup of skills, lessons and variants, plus separate `LegacyExerciseSkillMapping` records that preserve the existing
legacy exercise ID. It rejects duplicate lesson/variant IDs, unknown lesson/variant skill references, unknown or
authored exercise targets in legacy mappings, and duplicate legacy mappings with IDs in the diagnostics. An initial
focused run found a test-fixture mismatch (the local lesson correctly rejected the variant before global catalog
validation); the fixture was corrected to reach the intended check. Final focused index tests passed **9/9**, full
EditMode passed **149/149**, Unity `7000.0.0a23` recompile completed with `failed: false`, `errors: []`, and
`Tools/Validate-Content.py` passed (pilot only: 2,828 exercises). Staged and unstaged `git diff --check` passed; Git
emitted only LF-to-CRLF notices. Unity Console ground truth is idle/not failed with **1 current error and 30 warnings**;
the latest status query returned no new entries, and the known Rider project-generation `IOException` is caused by
another process holding `RD_LearnEnglish.sln`. No PlayMode suite, Player build, manual walkthrough or device check was
run; there is no authored production SkillCatalog or legacy mapping asset wired into Boot yet, and no inferred mappings
were added. LE-003 remains blocked on the missing real settings source; LE-033 is next.

9 December 2026 · LE-031 ExerciseVariant and LessonDefinition: Added serializable Core models plus
`LegacyCurriculumAdapter`, which validates and projects legacy curriculum into lesson groups using stable IDs derived
from unit ID and the existing numeric lesson. The adapter preserves prompts, alternatives, scaffolds, pairs, dialogue,
primary/alternate review contexts, recording fields, status, legacy sense ID and transfer intent, while leaving
unauthored skill/context/audio IDs, difficulty and estimated seconds unset; legacy transfer intent cannot count as
context evidence. Authored variants validate their primary skill, exact stable context ID, difficulty/status/time
metadata and listening audio; `IsNewContext` requires a non-empty history and exact unseen context ID. Unity
`7000.0.0a23` recompile succeeded (`failed: false`, `errors: []`); full EditMode passed **140/140**, including four new
tests, and isolated `BootExplanationAnswerHintPersistenceAndRestart` PlayMode passed **1/1**.
`Tools/Validate-Content.py`, `git diff --check` and `git diff --cached --check` passed (only expected Markdown
LF-to-CRLF notices); content validation covers IDs, answers, Russian explanations, localization, UXML, project metadata
and build scenes (103 pilot units / 2,828 exercises). The PlayMode test uses an isolated save directory; the Editor is
stopped. Final Console ground truth reports compilation idle/not failed, 1 current error and 0 current warnings; eight
error entries since cursor 1874 are Rider `IOException`s because another process locks `RD_LearnEnglish.sln`. Legacy
`Curriculum.json`, current UI wiring and production content were not migrated; no full PlayMode suite, Player build,
manual lesson walkthrough, visual review or device/keyboard/safe-area check was run. LE-003 remains blocked on the
missing real settings source; LE-032 is next.

9 December 2026 · LE-030 SkillItem model: Added the Core-only serializable `SkillCatalog`, `SkillItem` and `SkillKind`
types. Validation enforces kind-prefixed stable IDs, known level/theme, required labels, unique tags, resolved non-self
prerequisite/exposure links and an acyclic prerequisite graph; exact lookup preserves separate senses such as
`sense:issue.problem` and `sense:issue.topic`. Focused `SkillCatalogTests` passed **10/10**; full EditMode passed
**136/136** and PlayMode **32/32**, with no skips or inconclusive tests. Unity `7000.0.0a23` recompile returned
`up_to_date`; `Tools/Validate-Content.py` passed (legacy content unchanged). An actual Editor Play Mode check found
`EverydayView` and Play Mode was stopped afterwards. Four Rider `IOException` entries during asset synchronization
report another process locking `RD_LearnEnglish.sln`; final Console ground truth is idle/not compiling, compilation not
failed, with 0 current errors and warnings. Staged and unstaged diffs are checked separately; no Player build, content
mapping of legacy exercises, manual lesson walkthrough, or device/keyboard/safe-area check was performed. LE-003 remains
blocked on the missing real settings source; LE-031 is next.

### Milestone 2 — Finite personal lessons (LE-022–LE-029)

9 December 2026 · LE-029 Today budget boundary: `EverydayView` now leaves the current exercise available after the
active-time budget expires, then offers stop/home or continue at the next step boundary. Continuing opens the next step;
exiting and restarting resumes the last committed cursor, and a skipped exercise does not create an attempt. A pre-fix
isolated PlayMode reproduction confirmed the skip and checkpoint (`cursor = 1`) were saved but no closing card appeared.
Separate isolated PlayMode cases now cover 5, 10 and 15 minutes, saved-skip exit, continuation, and checkpoint restore.
Unity `7000.0.0a23` recompile succeeded; full combined EditMode/PlayMode passed **158/158**, and
`Tools/Validate-Content.py` passed (content, IDs, answers, Russian explanations, localization, UXML, project metadata
and build scenes; 103 pilot units / 2,828 exercises). An actual Editor Play Mode run loaded `EverydayView` with
`playerLoopTicking: true`; Play Mode was stopped afterwards. Staged and unstaged `git diff --check` passed, with only
LF-to-CRLF notices. Final Console ground truth reports compilation idle/not failed and 0 warnings; two new Editor
viewport-coverage errors name `MainToolbarWindow` and `AppStatusBar`, not project UI, and no UXML/USS import warnings
appeared. A Rider `IOException` from another process locking `RD_LearnEnglish.sln` was also observed during validation.
No Player build, standalone manual lesson walkthrough, visual review, or device/keyboard/safe-area check was performed;
LE-003 real-settings recovery remains blocked.

9 December 2026 · LE-028 recovery and safe discard: `ProfileRepository` now validates the saved profile independently
from its optional checkpoint. Unsupported content versions or unavailable checkpoint steps keep the profile readable,
suppress the stale plan, and block ordinary writes until the user explicitly discards it; clearing writes the unchanged
profile atomically, and a failed clear remains retryable without changing the source save. The Home recovery card starts
a fresh Today plan only after a successful discard. Pause stops listening playback (along with existing
microphone/recording and active-time handling); committed checkpoints remain the restart boundary, and answer retries do
not replay learning mutations. Unity `7000.0.0a23` recompile completed with `failed: false`, `errors: []`; the
stale-plan PlayMode check passed **1/1**, and the full combined EditMode/PlayMode run passed **155/155** with no skips
or inconclusive tests. The first combined run exposed only an assertion that expected a literal JSON `null`; it was
corrected to check `ProfileDocument.CheckpointOrNull`, after which the focused and full reruns passed.
`Tools/Validate-Content.py`, staged and unstaged `git diff --check` passed (only expected LF-to-CRLF notices); Unity
Console ground truth is idle/not failed with one current error and zero current warnings, while the latest entry query
returned no new entries. The Editor is stopped. No Player build, manual standalone walkthrough, visual review, or
device/keyboard/safe-area check was performed; LE-003 real-settings recovery remains blocked.

9 December 2026 · LE-027 finite-plan checkpoint: `ProfileRepository` now loads a profile plus optional checkpoint and
writes both in one validated `ProfileDocument` through the existing atomic `RD.Save` slot. The checkpoint copies the
plan and ordered steps, next cursor, committed outcomes with unique attempt IDs, active seconds and
`SessionPlanner.ContentVersion`; answer/skip retries reuse the same pending result, and explicitly finishing a saved
completed plan clears its checkpoint. Empty legacy JSON shells normalize to no checkpoint, while an incomplete
checkpoint is rejected and the original file is preserved. On Unity `7000.0.0a23`, recompile completed with
`failed: false`, `errors: []`; full EditMode passed **123/123** and full PlayMode passed **27/27**, including
retry-with-same-attempt, repair/skip cursor persistence, isolated restart to the next step, active-time restore,
empty-shell compatibility and damaged-checkpoint preservation. The focused five-minute continuation test passed **1/1**,
explicitly confirming that the completed checkpoint is cleared before a fresh plan starts. `Tools/Validate-Content.py`
passed (content, IDs, answers, Russian explanations, localization, UXML, project metadata and build scenes; pilot only /
2,828 exercises); staged and unstaged `git diff --check` passed, with only LF-to-CRLF notices. Final Console ground
truth after the full test rerun: compilation idle/not failed, **1 current error and 0 current warnings**; recent error
entries are repeated Rider `IOException`s because another process locks `RD_LearnEnglish.sln`. An earlier asset-sync
sample showed 3 errors/29 package/deprecation/serialization warnings, not project compile failures. No Player build,
manual standalone walkthrough, visual layout/device/keyboard/safe-area check was run. LE-003 real-settings recovery
remains blocked; LE-028 still owns user-facing handling of incompatible checkpoints and broader app-close recovery.

9 December 2026 · LE-026 finite-plan result and continuation: `EverydayView` now reports the plan's step count and
distinct topic titles, shows only can-do confirmed through independent typed recall, and offers one neutral
delayed-recall tip. Finish exits; “Ещё 5 минут” starts a fresh Today plan from the saved route, capped at five total
steps including any available repairs. A new plan resets the prior session's can-do summary. On Unity `7000.0.0a23`,
final recompile completed with `failed: false`, `errors: []`; a transient `CS0103` in an earlier test draft was fixed
before this compile and the final runs. Focused result/continuation tests passed **1/1** each; full EditMode passed
**118/118** and full PlayMode passed **26/26**, including unconfirmed skips, confirmed typed recall, no carry-over to
the next plan, and a fresh plan starting at step 1. `Tools/Validate-Content.py` passed (content, IDs, answers, Russian
explanations, localization, UXML, project metadata and build scenes; 103 pilot units / 2,828 exercises); staged and
unstaged `git diff --check` passed, with only LF-to-CRLF notices. Console ground truth after testing: compilation
idle/successful, one current error and zero current warnings; recent log entries include recurring Rider `IOException`s
because another process locks `RD_LearnEnglish.sln` and the known missing `settings-v1` warning. No UXML/USS import
warning appeared in the queried recent entries. No Player build, manual walkthrough, visual layout review, or
device/keyboard/safe-area check was run. LE-003 real-settings recovery remains blocked.

9 December 2026 · LE-024 Today home card: `EverydayView` now defaults to 10 minutes, displays the saved route goal and
the generated finite plan's step/review/new-goal counts, and refreshes the preview when duration changes. The
five-minute choice is labelled as a light day; Free has no active-time threshold while retaining a bounded 10-step plan.
The main Start/Continue action starts the Today plan in one click, with the topic catalog and manual practice still
available below. On Unity `7000.0.0a23`, recompile completed with `failed: false`, `errors: []`; focused
`TimeChoiceDefaultsToTenMinutesAndCanChooseALightDayOrFreeTime` and
`TodayCardShowsRouteGoalAndPlanPreviewAndStartsInOneClick` passed **1/1** each, and full EditMode passed **118/118** and
full PlayMode **25/25** (the latter rerun after strengthening the preview assertions). `Tools/Validate-Content.py`
passed (content, IDs, answers, Russian explanations, localization, UXML, project metadata and build scenes; 103 pilot
units / 2,828 exercises). Staged and unstaged `git diff --check` passed; the unstaged check reported only LF-to-CRLF
notices. Console ground truth reports compilation idle/not failed and 0 current warnings; its single current error is
the recurring Rider `IOException` when another process locks `RD_LearnEnglish.sln`. No Player build, manual walkthrough,
visual layout review, or device/keyboard/safe-area check was run. LE-003 real-settings recovery remains blocked.

9 December 2026 · LE-025 connects generated plans to the existing learning flow. `LessonSession.StartPlan` validates and
copies versioned plan data, executes the exact step order, exposes a finite step counter, and keeps Today repairs
bounded; Today/ReviewOnly use the existing choice, tiles, pairs and typed views. Home shows ReviewOnly only when due
items exist; a review answer preserves `lastUnit`. ManualPractice now selects only unattempted cards from its chosen
authored lesson, falling back to the first lesson when the unit is fully attempted. Unity 7 `7000.0.0a23`
`script recompile` returned `up_to_date`; full EditMode passed **118/118** and full PlayMode **24/24**.
`Tools/Validate-Content.py` passed content, IDs, answers, Russian explanations, localization, UXML, project metadata and
build-scene checks (2,828-exercise catalog; pilot only). `git diff --check` and `git diff --cached --check` passed;
unstaged output contains only LF-to-CRLF notices. After Console cursor 441, three Rider `IOException`s report another
process holding `RD_LearnEnglish.sln` during project generation; one settings-load warning reported no valid primary or
backup `settings-v1` copy. No UXML/USS import warnings appeared; Unity ground truth reports no compilation failure, one
current Console error and zero current warnings. No Player build, manual standalone walkthrough, or
device/keyboard/safe-area check was run. Synthetic LE-003 save fixtures were added for automated repository tests only;
no personal save data was added, and real settings recovery remains blocked.

8 December 2026 · LE-023 source-specific learning sessions: `SessionRequest` includes optional manual-unit and
vocabulary-exercise targets; `SessionPlanner.Build` rejects unknown sources and creates finite Today, ReviewOnly,
ManualPractice (one next/first authored micro-lesson) and Vocabulary (one authored lexical target) plans with distinct
resume behavior. `LessonSession` records Today/ManualPractice/Vocabulary sources; selected-topic manual practice
bypasses global reviews, does not update `lastUnit`, supports skip completion and exits after one lesson. `EverydayView`
routes topic Start to ManualPractice and Continue/StartFromZero/placement acceptance to Today; Vocabulary remains a
one-card session. Focused EditMode passed: `SessionPlanTests` **20/20**, ManualPractice **4/4**, Review **12/12**,
state-machine **1/1**, save-retry **1/1**. The first Review filter run caught an older test attempting a new start from
Answered; adding the required `TryExit` before restart made the filtered run pass. Two isolated-save PlayMode checks
passed **2/2** (`BootExplanationAnswerHintPersistenceAndRestart`,
`PlacementRecommendsALevelStartsThereAndWritesNoProgress`). Unity recompile completed with `failed: false`,
`errors: []`; `Tools/Validate-Content.py` passed (2,828 exercises; pilot-only inventory). Full EditMode/PlayMode suites,
full-plan UI execution, Player build, manual walkthrough and device checks were not run; plan-to-UI integration remains
LE-025.

8 December 2026 · LE-022 lesson-session state machine: `LessonSession` now exposes Ready, Presenting, Answered,
Persisting, Next, Completed and SaveError states, with explicit Empty handling, guarded transitions, safe exit and
deliberate lesson completion. Focused EditMode tests passed **4/4**:
`SessionStateMachineRejectsInvalidTransitionsAndHandlesEmptyContent`, `SkipDoesNotRecordAnAttemptAndAllowsSafeExit`,
`SavedLessonCompletionWaitsForExplicitContinue`, and `SaveFailureRetriesSnapshotWithoutReplayingAnswer`. The retry test
initially timed out twice at the runner's 180-second limit; after replacing frame-based delay with explicitly completed
writes and forcing script recompilation, it passed in **0.15 s**. Recompile completed with `failed: false`,
`errors: []`; `Tools/Validate-Content.py` passed (2,828 exercises; pilot-only inventory). No full EditMode or PlayMode
suite, Player build, manual walkthrough or device check was run. The cause of the initial test timeouts was not
independently isolated.

### Foundational lesson-flow history (LE-001–LE-021)

8 December 2026 · LE-021 bounded in-session repairs: `LessonSession` now schedules no more than two same-session repairs
and one repair per legacy exercise ID, after two other submitted main-practice actions when the review-window cap
permits. Current-session failures are excluded from generic due-review selection, and another exercise is chosen before
a failed one when available. `IncorrectAnswersUseAtMostTwoSpacedRepairsAndFinishLesson` exercises an eight-card
all-incorrect lesson and asserts bounded spaced repeats, no consecutive duplicate, lesson completion, and no can-do
confirmation. Against the pre-change selection path, this reproducer failed with **4** repeats (expected 1–2); after the
fix the targeted test passed **1/1** and also passed in the full EditMode run. Unity recompile completed with
`failed: false`, `errors: []`; full EditMode passed **99/100**, with the sole known failure
`AnonymousSaveFixturesLoadFromSeparateCopies` stopping at `File.Copy` because the staged-deleted LE-003 fixture is
absent. Full PlayMode passed **22/22**; `Tools/Validate-Content.py` passed. Final Console ground truth reports
compilation idle/not failed, one current error and 29 warnings; six entries since cursor 1880 are Rider `IOException`s
because another process holds `RD_LearnEnglish.sln`. A transient test compilation error from the first test draft was
fixed before final recompile. `git diff --check` and `git diff --cached --check` pass. No Player build, manual
walkthrough or device check was run. LE-003 fixtures and prior staged changes were left untouched.

8 December 2026 · LE-020 bounded Today and review-only composition: `SessionPlanner` now treats a legacy unit as a new
goal, selects unseen exercises from at most three units, and targets a 40–50% due-review share for mixed Today plans
when both pools provide enough candidates. A review-only plan selects at most one eligible due exercise per unit and
caps at 5 goals for a 5-minute budget or 8 for 10/15 minutes; the rest of the queue stays due. Eligible failures,
earlier due dates and older attempts take priority, with seeded tie ordering. Pre-fix reproductions failed **6/14**
focused planner cases; after the fix, `SessionPlanTests` passed **15/15**, covering 5/10/15-minute composition, a large
overdue queue, single-pool fallbacks, finite review-only limits, priority and deterministic order. Full EditMode passed
**98/99**; the only failure was the known `AnonymousSaveFixturesLoadFromSeparateCopies`, which stops at `File.Copy`
because the staged-deleted `docs/LE-003/fixtures/empty/adult-english-v1.json` is absent. Unity recompile completed with
`failed: false`, `errors: []`; `Tools/Validate-Content.py` passed. `git diff --check` and `git diff --cached --check`
passed; the unstaged check emitted only LF-to-CRLF conversion warnings. Console ground truth reports compilation
idle/not failed, one existing error and 30 warnings, with no new entries after cursor 1709. PlayMode, Player build,
manual walkthrough and device checks were not run; UI integration remains planned under LE-025. LE-003 files and
pre-existing staged changes were left untouched.

8 December 2026 · LE-019 finite session planner: Added a Core-only `SessionPlanner` over the current curriculum/profile
snapshot. It validates 5/10/15-minute budgets, emits at most 5/10/15 unique steps, uses a stable seeded shuffle,
alternates due reviews and unseen exercises in a mixed Today plan, skips progress for missing catalog items, and returns
an empty plan for an empty catalog. The stable plan ID and ordered stable exercise IDs repeat for the same request,
snapshot and UTC time. Focused `SessionPlanTests`: **8/8 passed**; full EditMode: **91/92 passed**, with the only
failure `AnonymousSaveFixturesLoadFromSeparateCopies` stopping at `File.Copy` because its staged-deleted LE-003 fixture
is absent. Full PlayMode: **22/22 passed** using async test mode. Unity `script recompile` completed with
`failed: false`, `errors: []`; `python .\Tools\Validate-Content.py` passed. `git diff --check` and
`git diff --cached --check` passed; the unstaged check emitted only LF-to-CRLF conversion warnings on modified files.
Unity Console is idle with `compilationFailed: false`, one existing error, zero warnings, and no new entries after
cursor 1566. No Player build, manual app walkthrough or device check was run. LE-003 fixtures and pre-existing staged
changes were left untouched; planner/UI integration remains for LE-025.

8 December 2026 · LE-018 clock and active session time: Added the Application `IClock` port with separate UTC and
monotonic-second sources; Infrastructure `SystemClock` reads UTC from `DateTime.UtcNow` and elapsed time from
`Stopwatch`. Review calls continue to receive UTC, while `SessionBudget` accumulates only monotonic seconds and
`EverydayView.OnApplicationPause` pauses/resumes it. The pre-fix `SessionBudgetDoesNotReachWhenUtcJumpsForward`
regression failed as expected (`Expected: False; But was: True`); final `SessionBudget` tests passed **5/5**, including
UTC changes, pause/resume, and elapsed-time reset, and `DueReviewUsesUtcCalendarBoundaryAtMidnight` passed **1/1**. Full
EditMode passed **85/86**; the sole failure, `AnonymousSaveFixturesLoadFromSeparateCopies`, stops at `File.Copy` because
the staged-deleted `docs/LE-003/fixtures/empty/adult-english-v1.json` is absent, before repository loading. Full
PlayMode passed **22/22** in Unity Editor `7000.0.0a23`. `unity recompile` completed with no compilation errors; its
warnings are from Unity package-cache APIs and serialization analyzers. `python .\Tools\Validate-Content.py` passed.
Console ground truth reports compilation idle/not failed, 1 error and 30 warnings; the new Rider `IOException`s report
another process holding `RD_LearnEnglish.sln`, and the settings-load warning is the known missing LE-003 slot. No Player
build, manual Player walkthrough or device check was run. LE-003 files and existing staged changes were left untouched.

8 December 2026 · LE-017 serializable session DTOs: Added Core-only `SessionRequest`, `SessionPlan` and ordered
`SessionStep` DTOs. `SessionRequestAndPlanRoundTripThroughJson` and `LegacyCurriculumWithoutSessionMetadataRemainsValid`
passed **2/2** in focused EditMode; the plan round-trip preserves all fields and step order, and legacy curriculum JSON
remains valid without session metadata. Full EditMode passed **82/83**; the sole failure,
`AnonymousSaveFixturesLoadFromSeparateCopies`, stops at `File.Copy` because the staged-deleted
`docs/LE-003/fixtures/empty/adult-english-v1.json` is absent, before repository loading. Full PlayMode passed **22/22**.
`script recompile` returned `up_to_date`; Console ground truth reports `compilationFailed: false`.
`python .\Tools\Validate-Content.py`, `git diff --check`, and `git diff --cached --check` passed. Four new Console
entries after cursor 1274 are Rider `IOException`s because another process holds `RD_LearnEnglish.sln`; no DTO
compilation error was reported. No Player build, manual walkthrough or device check was run because this DTO-only change
does not alter runtime/UI behavior. LE-003 remains blocked; its files were not restored or altered.

8 December 2026 · LE-016 stabilization checkpoint: The T00–T06 regression suites and ordinary Windows x64 build were
run. Full EditMode reported **80 passed / 1 failed / 0 skipped**; the sole failure,
`AnonymousSaveFixturesLoadFromSeparateCopies`, stops at `File.Copy` because
`docs/LE-003/fixtures/empty/adult-english-v1.json` is absent from the worktree (staged for deletion), before repository
loading. LE-003 remains blocked; its files were not restored or altered. Full PlayMode passed **22/22**.
`python .\Tools\Validate-Content.py` passed, including content, authored answers, Russian explanations, localization,
UXML and build scenes. In Unity Editor `7000.0.0a23`, the non-development `StandaloneWindows64` build succeeded at
`Builds/LE-016-stabilization/RDLearnEnglish.exe` (**141,258,099 bytes**, 30.9 s). BuildReport recorded three Rider
`IOException`s because another process locked `RD_LearnEnglish.sln`, and one legacy `.sln` warning; Console ground truth
reports compilation idle/not failed, 3 errors and 1 warning. No manual Player walkthrough or device/audio hardware
verification was run; the Player uses the user's normal persistent-data path. LE-003's missing real settings source and
fixtures remain the T00 blocker.

8 December 2026 · LE-015 vocabulary isolation: `LessonSession.StartVocabulary` now leaves the selected course `Unit` and
`Profile.lastUnit` intact, vocabulary answers cannot finish a course lesson or confirm its can-do goal, and `Next`
rejects a vocabulary session rather than advancing to another course exercise. `EverydayView.Advance` returns to the
vocabulary list after the single selected item is saved; opening a vocabulary card no longer changes the selected course
topic. The new `VocabularySessionKeepsTheMainUnitAndResumeCursor`, `VocabularyAnswerDoesNotCompleteItsCourseLesson`, and
`VocabularyAdvanceReturnsToTheFilteredListAndPreservesCourseTopic` reproductions failed before the fix and pass after
it; the related vocabulary EditMode group passed **9/9**, and the focused PlayMode test passed **1/1**. Full PlayMode
passed **22/22**. Full EditMode passed **80/81**; the only failure, `AnonymousSaveFixturesLoadFromSeparateCopies`, stops
at `File.Copy` because `docs/LE-003/fixtures/empty/adult-english-v1.json` is absent (staged for deletion), before
repository loading; LE-003 remains blocked. In Unity Editor `7000.0.0a23`, recompile completed with
`compilationFailed: false`; `python .\Tools\Validate-Content.py`, `git diff --check`, and `git diff --cached --check`
passed. Three new Rider project-generation `IOException`s since console cursor 1221 report another process locking
`RD_LearnEnglish.sln`; Unity ground truth reports one console error, zero warnings and no compilation failure. No
standalone Player build, manual Player walkthrough, or device check was run.

8 December 2026 · LE-014 safe answer normalization: `AnswerMatcher` now applies Unicode Form C and invariant case,
collapses Unicode whitespace, and maps straight/typographic apostrophe forms to ASCII apostrophe while preserving words,
internal punctuation, negation, numbers and inflections. The existing matcher still ignores terminal `.`, `!` and `?`;
punctuation-targeted exercises need a separate evaluator. The focused `MatchingNormalizesOnlyPermittedDifferences`
reproducer failed before the fix (**11/12**, curly-apostrophe case) and passed after it (**12/12**); the cases
distinguish `can`/`can't`, `15`/`50`, `is`/`was`, canonical Unicode composition and non-breaking whitespace. Full
PlayMode passed **21/21**. Full EditMode passed **78/79**; the sole failure,
`AnonymousSaveFixturesLoadFromSeparateCopies`, stops at `File.Copy` because
`docs/LE-003/fixtures/empty/adult-english-v1.json` is absent (the fixture files are staged for deletion in the current
index), before repository loading; this is unrelated to answer matching and LE-003 remains blocked. Unity recompile
completed with `compilationFailed: false`; `python .\Tools\Validate-Content.py` passed. Console ground truth reports one
error and zero warnings; seven new Rider project-generation `IOException`s since cursor 1023 all report another process
locking `RD_LearnEnglish.sln`, with no LE-014-specific compilation error. No Player build, manual walkthrough or device
test was run.

8 December 2026 · LE-013 listening fallback: `EverydayView` keeps transcript access optional and labels a transcript
opened before submission as the separate reading channel; this assisted exposure does not count as independent recall or
listening evidence. With the channel label hidden, `BusDriverTranscriptCountsAsHintOnlyBeforeSubmission` failed on the
visibility assertion; after restoring the label it passed within the full PlayMode suite. Saved `successes` and
`recalls` remained zero for the assisted answer, and can-do stayed unconfirmed. The no-TTS/offline scenario passed with
the audio control unavailable, allowed a typed response to save, and reached the lesson completion card without opening
the transcript. Full EditMode passed **72/72** and full PlayMode **21/21**. Unity recompile completed with
`compilationFailed: false`; `python .\Tools\Validate-Content.py`, `git diff --check`, and `git diff --cached --check`
passed; no matching UXML/USS import warnings were found in project logs. Console entries since cursor 872 and the final
query since cursor 967 include Rider `IOException`s caused by another process locking `RD_LearnEnglish.sln`; final
ground truth reports one console error and one warning, with no compilation failure. No non-development Player
build/launch, audible hardware check, visual layout review, or device test was run; v1 progress does not persist a
separate listening-evidence channel.

8 December 2026 · LE-012 audio availability: `AudioPlaybackResult` distinguishes playback start, unavailable resources,
network errors, and playback failures. `BundledListeningPlayback` maps missing cues/no playable clips to unavailable;
`WebWordSpeech` distinguishes connection/protocol errors, bounds requests to seven seconds, and reports playback
failures separately. In non-debug builds the Bootstrap already omits optional web TTS; `EverydayView` now reports that
state, keeps transcript reveal optional, and allows an independent answer/save without speech. A PlayMode reproducer
first exposed `BeginPractice` clearing the prepared offline status; after moving status assignment to the visible
practice transition, the release-like no-TTS flow passed and saved independent recall. The loopback offline TTS test
returned `NetworkError` in **0.26 s**, and bundled playback covered `Started` and missing-cue `Unavailable`. Full
EditMode passed **72/72**; full PlayMode passed **21/21**; Unity recompile completed with `compilationFailed: false`;
`python .\Tools\Validate-Content.py`, `git diff --check`, and `git diff --cached --check` passed. Console entries since
cursor 672 repeatedly report Rider `IOException` while another process locks `RD_LearnEnglish.sln`; Unity ground truth
still reports one console error, zero warnings, and no compilation failure. No non-development Player build/launch,
audible hardware check, or device test was run; release behavior is covered by a PlayMode configuration with no TTS
service and a local connection refusal.

8 December 2026 · LE-011 answer-save regression: the focused `SaveFailureRetriesSnapshotWithoutReplayingAnswer` test now
records repository input copies and confirms that the retry payload is JSON-identical to the failed write. It verifies
duplicate submission is rejected before and after the write failure, the pending answer remains while `Profile.attempts`
stays at zero, `Next` is blocked, and the successful retry commits exactly one attempt in two repository writes. Focused
EditMode passed **1/1**; full EditMode passed **72/72**; PlayMode passed **19/19**; Unity recompile completed with
`compilationFailed: false`; `python .\Tools\Validate-Content.py` and `git diff --check` passed. Five new Console
`IOException` entries after cursor 625 came from Rider project generation because another process locked
`RD_LearnEnglish.sln`; Unity compilation remained successful and idle. No Player build, manual app walkthrough or device
check was run.

8 December 2026 · LE-010 assisted attempts and separate repair scheduling: assisted answers leave stage, successes,
recalls, delayed recalls and the ordinary due date unchanged; their one-day `repairTicks` is now an independent review
trigger. `NeedsReview` and `NextDueTicks` honor an earlier repair even when the ordinary review is later. Failures still
reset stage while preserving historical success/recall counts and require two other actions before review when
available. The new EditMode tests cover one-day repair timing, unchanged evidence and due date, failure spacing/history,
and the 1/3/7/14/30-day intervals with the stage cap. Before the fix,
`AssistedRepairIsDueTomorrowWithoutChangingIndependentSchedule` failed because the repair was not reviewable before the
ordinary due date; after the fix the full EditMode suite passed **72/72**. Unity recompile completed with no errors;
`python .\Tools\Validate-Content.py` passed. `git diff --check` passed. Console ground truth remained at one existing
error and 30 warnings, with no new entries after cursor 625. No PlayMode suite, Player build, manual walkthrough or
device check was run; this change is confined to the Core learning policy.

8 December 2026 · LE-009 scaffolding after mistakes: `LessonSession.NeedsScaffolding` already based
choice/assembly/pairs on saved success and failure evidence rather than first presentation. A failed or
not-yet-successful card keeps its scaffold; an unassisted correct guided answer moves its next presentation to recall,
while assisted answers do not count. `02_GDD.md` now states this rule explicitly. Existing vocabulary and failed
assembly/pairs regressions passed **1/1** each before extending coverage;
`FailedAssemblyAndPairsStayGuidedUntilAnUnassistedSuccess` passed **1/1** after recompile. Full EditMode passed
**70/70**, `python .\Tools\Validate-Content.py` passed, and `git diff --check` was clean. Recompile completed without
compiler errors; Unity logged two Rider project-generation `IOException`s because `RD_LearnEnglish.sln` was locked by
another process. No test failures followed; console ground truth reports one error and 30 warnings. No PlayMode suite or
Player build was run because Runtime/UI behavior was unchanged.

8 December 2026 · LE-008 implementation and can-do evidence: `LessonSession.CompletesLesson` now means the last new card
in a lesson was answered, independent of correctness or assistance; `CanDoConfirmed` separately requires a correct,
unassisted typed recall. EditMode coverage checks incorrect, assisted, and guided final answers can complete the lesson
without confirming can-do, while an independent typed answer confirms it. `EverydayView` shows a pending-goal status
only when that lesson has an authored can-do and the current answer did not confirm it; session summaries still list
only confirmed statements. In Unity, the complete EditMode and PlayMode run passed **89/89**; the new
incorrect-final-answer UI regression and the bus-transcript case each passed **1/1**.
`python .\Tools\Validate-Content.py` and `git diff --check` passed. No new console errors appeared after cursor 477;
compilation is idle with zero warnings and one existing console error. No Player build, manual walkthrough, or device
check was run.

8 December 2026 · LE-007 resume and course auto-advance: `LessonSession` now distinguishes main practice from vocabulary
sessions. Only main practice updates the saved `lastUnit` or auto-advances after a unit is independently recalled;
reviews continue to preserve the selected course route. EditMode regressions cover vocabulary isolation and
main-practice resume/advancement, while `GlobalReviewPreservesResumeUnitAndSelectedCoursePosition` covers cross-unit
review. PlayMode regressions verify `NextUnitStaysWithinTheSelectedTheme` and
`BootExplanationAnswerHintPersistenceAndRestart` restores the saved unit. An initial recompile caught test-only `CS0117`
because this NUnit version lacks `Assert.Multiple`; the assertion was replaced, and the next recompile succeeded. Full
EditMode passed **70/70**, PlayMode passed **18/18**, and `python .\Tools\Validate-Content.py` passed. No new console
errors appeared after cursor 367; final ground truth has compilation idle, zero warnings and one existing error. No
Player build or separate manual walkthrough/device check was run. PlayMode tests use isolated save directories.

8 December 2026 · LE-006 cross-unit review routing: The existing `LessonSession` keeps the selected course unit separate
from `CurrentExerciseUnit`, the owner of the current exercise, and records review answers without changing the saved
`lastUnit`. `GlobalReviewPreservesResumeUnitAndSelectedCoursePosition` verified a review owned by unit B while unit A
was selected: the review uses B, the saved resume unit is preserved, and advancing leaves the selected route at A. In
Unity Editor `7000.0.0a23`, the focused EditMode test passed **1/1** and the full EditMode suite passed **68/68** (5.7
s). The final console query returned no new errors since cursor 230; compilation succeeded and is idle, while the Editor
ground truth still reports one existing error and one warning. No PlayMode suite or Player build was run for this
application-layer regression.

8 December 2026 · LE-005 test infrastructure: The EditMode and PlayMode test assemblies already existed and were left
unchanged. `Assets/_Project/Tests/EditMode/TestSupport.cs` now contains a fixed `TestClock`, a one-unit `TestCurriculum`
factory, and the extracted in-memory profile repository; `TestInfrastructureTests` covers successful persistence and
failed writes retaining a pending answer. In Unity Editor `7000.0.0a23` (Pipeline `1.0.1`, Test Framework `1.9.0`), the
focused tests passed **2/2**, full EditMode passed **68/68** (8.17 s), and PlayMode passed **17/17** (17.57 s).
`python .\Tools\Validate-Content.py` passed. Compilation was not failing or in progress; three new console `IOException`
entries came from Rider being unable to replace `RD_LearnEnglish.sln` while another process held it, matching the
previously observed project-generation issue. No Player build was run.

### Milestone 0 — Baseline and project protection (LE-003)

8 December 2026 · LE-003 data-protection check. `EnglishBootstrap` resolves the active save directory to
`Application.persistentDataPath/EnglishEveryday`; on this Windows installation that is
`%USERPROFILE%\AppData\LocalLow\DefaultCompany\English Everyday\EnglishEveryday`. `ProfileRepository.Slot` is
`adult-english-v1` (`ProfileDocument`, version 1); `SettingsRepository.Slot` is `settings-v1` (`AppSettings`, version
1). Linked `RD.Save` uses `JsonUtility`, slot-name `.json` files, a `.bak` fallback and temporary-file replacement. The
live slot held `adult-english-v1.json` and `adult-english-v1.json.bak`; neither settings file existed. Copied both
existing profile files to `%USERPROFILE%\AppData\LocalLow\DefaultCompany\English Everyday\Backups\LE-003-20261208`;
SHA-256 matched for each copy and the originals remained present. Unity EditMode
`AnonymousSaveFixturesLoadFromSeparateCopies` passed, loading both synthetic pairs through the production repositories
from separate test directories. A read-only Unity Editor probe also loaded the captured primary copy through `RD.Save`
as `ProfileDocument` v1; it wrote no profile data. LE-003 remains blocked until a real settings source can be copied and
verified. No personal save contents were added to the repository.

8 December 2026 · LE-004 static content inventory: `python .\Tools\Validate-Content.py` passed (103 units, 2,828
exercises; 1,164 unique vocabulary `senseId`s; 224 unique non-empty Russian UI strings). All 56 bundled recording
references matched `.ogg` files and `AudioCue` assets; hash checks found no identical recording or artwork files. The
historical inventory found 990 empty Russian glosses in the 8,693-entry reference, four repeated context/answer groups
for editorial review, and all 103 units still at `draft`. The dated inventory file is no longer present; current counts
and gaps are tracked by the validator, roadmap and LE-119+. `docs/ASSETS.md` records known provenance and unresolved
Kokoro/web-TTS licensing. `python .\Tools\Audit-Course.py` failed before reporting because it still reads deleted
`docs/GDD.md`; the current `docs/02_GDD.md` has no matching §13.3 budget. No manual content, native-speaker,
audio-quality, license, or learner-trial review was performed.

8 December 2026 · Reproducible baseline for LE-002 on Unity Editor `7000.0.0a23` (Unity Pipeline `1.0.1`, Test Framework
`1.9.0`), with `StandaloneWindows64` active and Boot/App enabled.
`unity command --project-path C:\_DiskE\Projects\Unity\RD_LearnEnglish test run --mode editor --async-tests true`
followed by `unity command --project-path C:\_DiskE\Projects\Unity\RD_LearnEnglish test status --detail failures`
reported EditMode **65 passed, 0 failed, 0 skipped** (6.95 s). The same commands with `--mode playmode` reported **17
passed, 0 failed, 0 skipped** (22.46 s). PlayMode coverage includes lesson answer/hint/save/restart, vocabulary
search/practice/home/restart, transcript fallback and bundled clip selection/play/replay/stop. `BootFlowTests` and
EditMode persistence tests use unique folders under `TestResults/play-saves` and `TestResults/saves`, respectively.

The ordinary build command
`unity command --project-path C:\_DiskE\Projects\Unity\RD_LearnEnglish build run --target StandaloneWindows64 --output-path Builds/LE-002-baseline/RDLearnEnglish.exe --confirm`
succeeded in 165.143 s at 141,255,191 bytes. Its BuildReport recorded three Rider project-generation `IOException`s
because another process held `RD_LearnEnglish.sln`, and one warning about the legacy `.sln` beside `.slnx`; Unity
reported `compilationFailed: false`. Before test/build work, the current Console showed one error and 30 warnings;
afterwards it showed three errors and one warning, all observed errors being the locked-solution Rider failure.

NOT RUN: no manual launch of the built non-development Player or integrated lesson/dictionary/listening/exit
walkthrough; `EnglishBootstrap` would use the user's `Application.persistentDataPath` because this build has no isolated
save override. Automated PlayMode coverage used isolated saves instead. The playback test confirms clip selection and
play/replay/stop calls, not audible output. Physical Windows audio, Android/device behavior, safe area and software
keyboard remain unverified.

6 December 2026 · Added the two remaining §14.5 formats for A1 (GDD §14.5 written first). Tile distractors:
`Exercise.distractors` (one or two authored tiles, at most ten tiles in all), `Curriculum.Validate` rejects distractors
on a card without tiles, more than two, empty or spaced ones, and any whose word occurs in an accepted answer
(`AnswerMatcher.Word`/`Words`); `ContentA1Tiles.py` holds hand-written distractors for all 79 A1 assembly cards (wrong
forms such as do/does, is/are, an, in/on, or near words such as these, twelve), chosen so that no combination can spell
another valid sentence; `Everyday.uxml` has `token8` and `token9`, the learner places only as many tiles as the sentence
has words and the rest are disabled once the sentence is full. Match pairs: `Exercise.pairs` (three or four
`MatchPair`), `LessonSession.UsesPairs` and `SubmitPairs(withoutMistakes)` (shared `Record` with `Submit`),
`EverydayView.Pairs.cs`, a `pairs` block of four pooled button pairs in `Everyday.uxml` and pair styles in
`Everyday.uss` (selected, matched, wrong); a right pair locks, a wrong tap flashes for 0.7 s and is counted, completion
saves one guided attempt (success when no wrong tap, otherwise a pending mistake), and the same card is typed recall of
its first pair ("Как по-английски: «…»?") on a repeat. `ContentA1Pairs.py` adds `<unit>.pairs` to all 28 A1 units from
their first four vocabulary targets with short glosses (right side is the authored `vocabularyMeaning`), after the last
of the four; the stage is recognise. The rebuilt curriculum has 2,624 exercises (28 more); no unit changed its lesson
count and the authored choice cards of the previous entry still match their lessons. A1 typed English is now 350 of 949
cards (36.9%) against about 40% in the GDD; the stage mix is 55% recognise, 8% build, 15% recall and 21% use.
`Validate-Content.py` now requires distractors on every A1 assembly, exactly one pairs card per A1 unit built from that
unit's vocabulary with the first pair accepted as the typed answer, and no pairs outside A1; it passes with
`Audit-Course.py` and the standalone `Curriculum.Validate()` (97 units, 2,624 exercises). `git diff --check` is clean.
Strict recompile reported no project errors or warnings; EditMode passed 59 of 59 with
`A1AssembliesCarryDistractorTilesThatAreNotPartOfAnAcceptedAnswer`,
`EveryA1UnitHasOneMatchingCardBuiltFromItsOwnVocabulary` and
`MatchingCardIsGuidedOnFirstShowingAndRecordsAMistakeWhenAPairWasWrong`; PlayMode passed 17 of 17 with
`MatchingPairsLockEachRightPairAndSaveOneGuidedAttempt` and `AWrongPairIsMarkedCountedAndSavedAsAMistake`, and the bus
scenario test now checks that distractor tiles are shown and disabled once the sentence is full. A temporary PlayMode
capture in an isolated save folder (deleted afterwards) produced 2560×1440 screenshots of the pairs card (first showing,
one wrong tap with one locked pair and one selected, and after a mistake with the pair list as explanation) and of an
assembly with tiles "these" and "does" among the words: the two columns, locked green, orange wrong flash and purple
selection read clearly and the picked tiles dim. Not checked: the typed repeat of a pairs card in the UI (covered only
by the policy tests), narrow layout below 900 px where long glosses wrap in half-width buttons, touch input, keyboard
focus order, Android, other app themes. The distractors and pair choices were checked by script and by the author, not
by a teacher or native speaker. Pairs use no pictures, a format has no one-card demonstration yet, and A0 and A2 cards
are unchanged.

6 December 2026 · Gave A1 reading and dialogue questions authored choices on the first encounter (GDD §14.3 extended
first). `Tools/ContentA1ReadingChoices.py` holds hand-written wrong answers for 72 cards: every non-transfer A1 card
whose prompt starts "Прочитайте" and that sits before its unit's closing lesson (19 in lesson 1, 53 in lessons 4 and 5).
Each carries the right answer plus one to three wrong answers (other details of the same text, near neighbours, or near
forms for the cloze-in-dialogue cards; yes/no cards have two options). `add_comprehension_choices` runs after the
lexical choices in `Build-Content.py`, sets the prompts "Прочитайте и выберите ответ" and "Прочитайте диалог и выберите
ответ" and rewrites a trailing "Write …" or "Напишите …" instruction into neutral wording ("Answer with one word",
"Ответьте цифрой") so the same context serves the choice and the typed repeat; four contexts and the "time with a colon"
cases were reworded by hand. IDs, answers, hints and explanations are unchanged, and the held-out transfer cards, the
closing lessons, listening, relay, translation, correction and writing cards stay typed. The stage of the 72 cards moved
from use to recognise; the A1 stage mix is now 53% recognise, 9% build, 16% recall and 22% use, and typed English is 350
of 921 cards (38.0%, was 422 or 45.8%) against the GDD target of about 40%. `Validate-Content.py` now requires choices
exactly on those cards and rejects an instruction tail such as "Write …" on them; it passes, as do `Audit-Course.py` and
the standalone `Curriculum.Validate()` (97 units, 2,596 exercises). `git diff --check` is clean. Strict recompile
reported no project errors or warnings; EditMode passed 56 of 56 with
`A1ComprehensionQuestionsOfferChoicesBeforeTheClosingLessonOnly`; PlayMode passed 15 of 15 after
`DialogueIsReadableBeforeAnswerAndSavesAGuidedChoice` (a choice saves one success and no independent recall) and
`BusScenarioMovesFromRecognitionToIndependentRecall` (its `next` and `6` cards are now answered by choice, so four
independent recalls instead of six) were updated. Not checked: screenshots of the new cards (long options such as "play
football with friends" in the four choice buttons), the narrow layout, touch input, Android. The wrong answers were
checked by a script for one matching option and by the author reading each card, not by a teacher or native speaker; a
few yes/no cards give a 50% chance by guessing. The 72 cards do not measure reading skill: the choice is guided
recognition and only the typed repeat counts as recall.

6 December 2026 · Added the personal phrasebook (GDD §14.4 written first). `LearningPolicy.InPhrasebook` admits a
vocabulary target with at least one independent typed recall and no pending mistake (`recalls > 0 && !failed`), so a
hinted or failed answer never enters it and a later mistake removes the entry until it is recalled again. Home has a
ghost button `phrasebookButton` ("Мой разговорник") beside "Проверка уровня" and "Словарь"; it opens the vocabulary
screen with the fourth scope "Мой разговорник", level, kind and theme reset and the search cleared, entries ordered by
theme in course order with the theme name appended to the kind line, and an empty text (`vocabularyPhrasebookEmpty`)
when nothing qualifies. The vocabulary screen also gained a theme filter `vocabularyTheme`, and its filter row now
wraps. Nine strings were added; `Curriculum.json` is unchanged. Strict recompile reported no project errors or warnings;
EditMode passed 55 of 55 with `PhrasebookNeedsAnIndependentRecallAndNoPendingMistake`; PlayMode passed 15 of 15 with
`PhrasebookListsOnlyTermsRecalledWithoutHelpAndDropsOneAfterAMistake` (empty state, one entry after an independent
recall, none after a hinted answer, removal after a mistake). `Validate-Content.py` and `Audit-Course.py` passed and
`git diff --check` was clean. A temporary PlayMode capture in an isolated save folder (deleted afterwards) produced
screenshots of Home and of a phrasebook with one entry ("phase out", C1, phrasal verbs, "Вспомнили самостоятельно",
pager "1 / 1 · записей: 1"); the empty-state screenshot shows the title, four filters and the empty text with the pager
at "записей: 0". Not checked: the narrow layout below 900 px, other app themes, touch input, keyboard focus order, a
profile with long progress, Android. The phrasebook lists lexical targets only, not whole translated sentences. The
audio button appears only when a word voice is configured.

6 December 2026 · Added the theme ladder to Home (GDD §14.2 extended first). Choosing a theme card shows `ladder` below
the pager: 32 authored rows (`ladderRow00` … `ladderRow31` in `Everyday.uxml`, styled in `Everyday.uss`, filled by
`RenderLadder` in `EverydayView.cs`) that list every unit of the theme in course order, with the level at the first unit
of each level group, the unit title, a "Рекомендуем" tag on the rung of `ThemeLadder` and "по памяти: N из M". Choosing
a row selects that unit and scrolls to its preview. The ladder is hidden for "Все темы" and for the word and phrasal
filters. Two strings (`ladderTitle`, `ladderRung`) were added; `Curriculum.json` is unchanged. The row pool must hold
the largest theme (20 units today, `work`); `Validate-Content.py` now fails when the UXML has fewer rows than the
largest theme, so the pool has to grow before a theme passes 32 units. Strict recompile reported no project errors or
warnings; EditMode passed 54 of 54; PlayMode passed 14 of 14 with the new
`ThemeLadderListsEveryUnitOfTheChosenThemeAndSelectsOne` (visible row count, level shown once per level, one tag,
selecting the last row, hiding on the words filter). A temporary PlayMode capture in an isolated save folder (deleted
afterwards) produced a 2560×1440 screenshot of the Work and study ladder: A1, A2 and B1 mark their groups, the first row
carries the tag and the outline. The screenshot shows the content gap honestly: the B1 rows count four or five items
against 36 to 49 at A1 and A2. Not checked: the narrow layout below 900 px width, other app themes, touch input,
keyboard focus order, a profile with progress, Android. The rows show unit titles, not scenes with characters.

6 December 2026 · Replaced the theme button row on Home with a grid of theme cards and a recommended rung (GDD §14.2
extended first). `ThemeLadder.Summarize` (new `Core/ThemeLadder.cs`) returns, for one theme, the unit count, the first,
last and rung units and the recalled and total item counts; the rung is the first unit of the theme in course order with
fewer than 80% of its items recalled independently, else the last unit. Each of the ten cards (`subjectPeople` …
`subjectIdeas` in `Everyday.uxml`, styled in `Everyday.uss`, bound in `EverydayView.cs`) shows the theme, a level chip
with the rung, the unit count with its level span, and "по памяти: N из M"; choosing a card opens its rung, "Все темы"
clears the theme, and the level tabs and the pager still reach every unit. Two strings (`subjectRange`,
`subjectEvidence`) were added; `Curriculum.json` is unchanged and no existing string changed. Strict recompile in the
open Editor reported no project errors or warnings; EditMode passed 54 of 54 (the new
`ThemeRungIsTheFirstUnitBelowEightyPercentRecalledAndEndsAtTheLastUnit` covers an empty profile, the 80% boundary, a
finished theme and an unknown theme); PlayMode passed 13 of 13, and
`ThemeChipFiltersTopicsAndMovesToTheNearestLevelWithContent` now also checks the chip and evidence text of the cards. A
temporary PlayMode capture in an isolated save folder (deleted afterwards) produced 2560×1440 screenshots of Home with
no progress and with the Tech card chosen: the chips read Старт, A1, A2 and B1, and the chosen card is outlined. Not
checked: other app themes, the narrow layout below 900 px width, touch input, a profile with progress, an Android
device. The 80% share is a design starting point that no learner trial has tuned, and the rung is a recommendation, not
a measure of level. The labels "Все темы" appear twice on Home (the track filter and the theme list); that duplicate was
there before and was left.

6 December 2026 · Added the seventh Start unit, `a0.where-things` («Где что лежит», theme `home`), as a draft: 21 cards
in three lessons of seven (key, bag, phone, book, table; where is…?; on and in; it's here). 15 cards are choices (five
listen-and-choose, three chat replies), four are tile assemblies and two need typed English (9.5%). One lexical target,
`phone`, has the new sense ID `words.phone`; it collides with none. Three can-do statements were added. Comparing the
rebuilt `Curriculum.json` with the previous file, the other 96 units and the placement items are identical, and
`UIStrings.json` is unchanged. `Validate-Content.py` passes (97 units, 2,596 exercises) and `Audit-Course.py` passes.
`Curriculum.Validate()` from `Core`, compiled standalone with dotnet 10 and run on the rebuilt JSON, accepted all 97
units. Then, in the Unity 7000.0.0a23 Editor opened on this project, `unity recompile --strict` reported no errors or
warnings, and the EditMode suite passed 53 of 53 (run twice). The PlayMode suite passed 13 of 13 in 11.7 seconds,
including the first-launch, placement, theme-chip, time-choice, bus-unit and bundled A2 listening playback tests. The
new unit has no test of its own and its screens were not looked at. The editor log shows no `error CS` and no UXML or
USS warnings; its warnings come from the symlinked shared sources, a locked `.sln` held by Rider and the unreachable
Unity cloud host, and the unreadable-settings message is the expected output of the settings test. Android was not run.
The new cards, transliterations and Russian text are machine-drafted without native or educator review, and the
listen-and-choose cards use the online development voice. The PlayMode run of 5 December, which was never recorded, is
superseded by this one. Stale mentions of RD.DependencyInjection were removed from `GDD.md` and `ROADMAP.md`.

5 December 2026 · Fixed the compile failure. The `Assets\**\*.csproj` glob error came from a broken junction:
UnityTemplates deleted `Modules/Framework/DependencyInjection`. Removed the junction and the module from
`Link-UnityTemplates.ps1`, replaced the container in `EnglishBootstrap` with direct construction, and removed the unused
`com.unity.visualscripting` package, which does not compile on 7000.0.0a23. `unity recompile` reports no project errors
or warnings. EditMode: 53 of 53 passed in the open Editor. `PlayFromBoot` now clears the start scene during Test Runner
runs. A PlayMode run was started; its result was not recorded in this session.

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
in order, counts "Не знаю" as a miss, ends a level after two misses in a row or after six items, passes a level with
four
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
the answer as their transcript, so without the online voice the transcript opens and the answer is assisted. The UI
gained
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

## UI layout rework, 2026-12-22

Side rail navigation, two-step Practice, lesson bottom dock, theme-aware hero, touch scale, safe area, and the empty
`_saveDirectoryOverride` in `Boot.unity` with a test for it.

- EditMode: 401/405. The four failures are lesson-content expectations (`CurriculumContentTests` solutions lesson,
  `ReasonsLessonTests`, `RequirementsLessonTests`, one `SkillSessionPlannerTests` case) against concurrently expanded
  content.
- PlayMode: 54/55; `PersonalVocabularySearchFavoriteEditAndDeleteRequireConfirmation` failed once on a missing save file
  and passed on an isolated rerun.
- Editor Play at 1280×720 with an isolated save directory: Today, Practice catalog and topic, lesson before and after
  answering, Progress, Settings, Daylight theme, and a 960×540 touch preview.
- Not run: any physical Android device, safe area on a notched screen, software keyboard.

## Advertising integration, 2026-12-22

- EditMode: 414/414, including the five `AdPolicyTests`. PlayMode: 79/79. `Validate-Content.py` passed.
- Play Console: Ads, Advertising ID, Data safety and the store listing (AI label on the icon and feature graphic) are
  saved and not sent for review. AdMob: app, capped interstitial unit, content rating and GDPR message are configured.
- Not run: Android build, Gradle dependency resolution, merged manifest check, any ad or consent form on a device. The
  Editor and PC builds create no ad service.

## Design styles, characters and lines, 2026-12-23

- EditMode: 441/441. PlayMode at 1280x720: 85/86.
  `PlanRecoveryPlayModeTests.BootExplanationAnswerHintPersistenceAndRestart`
  expected the hint label used before commit 6d0e92b; the test now expects "Подсказка: первое слово" and its class
  passes 3/3. After the last change (scrolling to the mission hint) only the mission chat, companion and visible focus
  tests were rerun: 9/9.
- `Validate-Content.py` passed.
- Editor captures with an overflow audit: Today, Practice, topic, Progress, Settings, lesson, simulated dialogue and
  feedback at
  1280x720, 960x540 and 600x720, in a sample of style and colour pairs; each style and each colour theme was seen at
  least once.
  The last completed run of each size had no overflow finding.
- The "Манга" style name is complete in a full-size 600x720 capture.
- Missions at 600x720: start, stopped result, hint, model answer, skipped reply and finished result, seen across all
  five styles
  but not every state in every style. Fixed: chat bubbles shrank in a long conversation, the hint opened below the
  screen edge,
  and Sam had another character's portrait and lines.
- Computed contrast of main, secondary, accent, button and status text on panel colours is at least 5.6:1 in all ten
  themes.
- Not run: all 50 style and colour pairs, the lesson exit dialog, missions at other sizes, vocabulary, stories and
  placement
  screens, a Player build, any device. LE-180 stays open.

## Narrow captures of every screen, 2026-12-24

- `ScreenCapturePlayModeTests` (explicit, run by name) walks Today (first run and returning), Practice catalog and
  topic,
  pictures, dictionary, My Words and its add form, stories, placement, lesson intro, question, hint, skip feedback and
  result, mission, its hint and exit dialog, Progress and Settings on a 600x720 panel at 1:1 scale with isolated saves.
- Every screen is audited in all ten colour themes with all five styles (controls and text inside the frame, no clipped
  text, nothing under the hero character) and captured page by page in every colour theme with a rotating style. Final
  run: no finding. The same walk at 960x540: no finding. Captures are under ignored `TestResults/captures`.
- Fixed: welcome tiles overlapped the hero card; choice words broke mid-word; tool buttons and a subject name were
  clipped; dictionary ladder titles broke letter by letter; the hero character covered a time button; the hero fox was
  cut at the bottom; the fox bubble in the calm style was too narrow.
- Speed-up, 2026-12-24: colour themes change no layout outside their Settings cards, so the test now audits all five
  styles under one colour theme and captures the `sunrise` and `midnight` themes only. Rerun at 600x720: passed, 188 s
  before trimming the audit, 78 s after. The all-theme audit and captures above describe the earlier run.
- EditMode 441/441, PlayMode 86/86 (the explicit capture test is not part of that count).
- Visual review covered one theme of every screen and theme sheets of Today, Practice and a lesson hint, not every
  capture. Not run: nested Progress lists scrolled internally, lesson exit dialog of an exercise, vocabulary practice,
  a Player build, any device.

## LE-230 Today main action

Editor 7000.0.0b2, isolated save directories, 2026-12-24.

- `TodayFoldPlayModeTests` uses the longest topic title with a long goal and checks the heading, time choices and Start
  against the home viewport at 1280x720, at 960x540 logical size and at 960x540 with the `touch` class, in all five
  styles. Before the layout fix it failed at 960x540 (Start 20 px below the viewport).
- Passed by fixture: TodayOverview 2, TodayBudget 3, PlanRecovery 3, PlacementDiagnostics 2, VocabularyPractice 5,
  MainNavigation 3, ProgressDashboard 1, ResponsiveLayout 3, SaveRecovery 4, Companion 5, SettingsTheme 3,
  TopicNavigation 4. EditMode 588/588.
- The full PlayMode suite did not report a result in one run (the test status was lost after a test-runner scene-restore
  error), so it is not claimed. Not run: the explicit all-screens capture, a Player build, any device.

## LE-231 Practice hub

Editor 7000.0.0b2, isolated save directories, 2026-12-25.

- Full suites: EditMode 743/743, PlayMode 90/90. The working tree also held uncommitted tests from other tasks.
  `Validate-Content.py`,
  `Build-Content.py --check` and `Test-ContentValidator.py` passed.
- `TopicSearchTests` covers ranking, both languages, common endings, empty and unmatched queries and the authored
  curriculum.
  `TopicNavigationPlayModeTests` searches in the running UI, opens a result, keeps the Today route, clears the query,
  and compares subject
  card widths in five styles at 1280, 960 and 600 units.
- `ScreenCapturePlayModeTests` ran at 600x720, 960x540 and 1280x720 and now includes the search results. No finding
  concerns Practice at
  any size. The run passed at 960x540 on the final styles. It fails at 600x720 (a time button on Today) and at 1280x720
  (the Today fox button); see LE-475. The Today
  styles were not changed here. An earlier 600x720 run on the same day passed, so that finding does not appear in every
  run.
- The capture test measured the page height before a new style was laid out and stopped above the tools; it now waits
  two frames.
- Captures of the catalog were read in Calm at all three sizes, Anime city and Manga at 600x720 and Race at 1280x720.
  Neon was only audited.

## LE-232 Progress screen

Editor 7000.0.0b2, 2026-12-25. The working tree also held uncommitted work from other tasks.

- EditMode 788 passed. PlayMode, run by class: `ProgressDashboard` 2/2, `MainNavigation` 7/7, `ResponsiveLayout` 3/3,
  `VisibleFocus` 1/1.
  The rest of PlayMode was not run. `Validate-Content.py` ran without errors.
- `ScreenCapturePlayModeTests` passed with no finding at 600x720, 960x540 and 1280x720. Two Progress captures were read
  (1280x720 and
  600x720, Anime city).
- Collapsing of a finished level was not exercised: no test profile has every card of a level recalled.
- No check on a phone, with touch or with a mouse wheel.

## LE-235 rule card

2026-12-25, Unity 7000.0.0b2 Editor, with another session editing the same working tree during the run.

- Content: `Build-Content.py` and its validator passed after the change; `Test-ContentValidator.py` 47 passed.
- EditMode: the two new `CurriculumContentTests` rule-card tests passed. The full run had 801 tests; failures seen were
  null-stored-document tests of persistence, which do not touch the rule card.
- PlayMode: `PlanRecovery` 3/3, `ExerciseInteraction` 12/12, `PersonalVocabularyPractice` 3/3.
- Not run: visual check of the card layout in any theme or size, the full PlayMode suite, a device. The new texts have
  had no native or independent language review.

### Removed the session duration choice (25 December 2026)

The Today duration block and its timer limit were removed. EditMode: 810 of 814 passed; the 4 failures were
`NullStored*`
tests from a concurrent session. PlayMode passed for the Today, mission, main navigation and plan recovery classes.
`ScreenCapture` was superseded by a concurrent test run and the full PlayMode suite was not run. No device check.

## Lesson text emphasis, 25 December 2026

- Passed: content validator and build; `LessonTextMarkupTests` (4); PlayMode classes PlanRecovery (3),
  ExerciseInteraction (12), VocabularyPractice (6), MatchingPair (4); Play captures at 1280x720 in Midnight and Sunrise.
- EditMode full run: 814 of 818. The four `NullStored*` persistence tests fail on messages and exception types of the
  shared RD.Save module; this change does not touch persistence.
- Not run: full PlayMode, 600 and 960 captures, Android device. `focus`, `wrong` and `right` covered A0 and A1 at this
  check; A2-C1 were added later the same day and checked by the content validator and build only.
- Decision (owner, 25 December 2026): the new emphasis markup and the wrong/right pairs are accepted as they are. No
  native-speaker review is planned or open; it was not run.
- 25 December 2026: the agent looked through captures of all 109 A2-C1 rule cards (Midnight, 1280 wide, rendered off the
  real screen flow). Fixed: C1 expressions and phrasal cards showed another topic's examples, the A2 morning phrasal
  pair did not match its mistake text, untranslated examples were smaller than translated ones. The fixed cards were not
  captured again.

## LE-240 touch keyboards

2026-12-25, Unity 7000.0.0b2 Editor, with another session working in the same tree and Editor.

- EditMode passed, including two new `DeviceLayout.KeyboardInset` tests. PlayMode `TouchKeyboard` 2/2; the last
  completed full
  PlayMode run passed 101/101.
- The keyboard was simulated as 40% of a 1280x720 screen on one typed vocabulary card. The mission, adventure and
  placement
  screens were checked only for field settings, not for layout with the keyboard.
- Only a device can show: whether Android reports `TouchScreenKeyboard.area`, whether the keyboard honours no
  autocorrection,
  no suggestions and the Latin layout, how typing works without the native input box, and the layout at the 960x540
  touch
  reference resolution with a real keyboard height.

## LE-241 focus loss

2026-12-25, Unity 7000.0.0b2 Editor. EditMode `SessionTrackerTests` 9/9 and PlayMode `TodayActiveTimePlayModeTests` 1/1
passed. The test sends the focus and pause callbacks directly; a real Alt+Tab in a Windows player was not run.

## LE-242 recording on request

- 26 December 2026, Unity 7000.0.0b2 Editor: scripts compiled without errors; the full EditMode run passed.
- Full PlayMode run: 99 of 101 passed; the two failures were wrong new assertions in the tests, and after the fix those
  tests passed (1 of 1 and 3 of 3).
- Not run: a real microphone recording, the Android permission prompt and a device.

## LE-243 plain interface wording

- 26 December 2026, Unity 7000.0.0b2 Editor: `Validate-Content.py` ran, the full EditMode run had no failures and the
  full
  PlayMode run passed 101 of 101. Two assertions that expected the old wording were updated.
- Not run: a manual screen review of the new strings, and an Android player or device.

### LE-483 pilot season check and LE-500 story positions

27 December 2026, Unity `7000.0.0b2` in the open Editor.

- `AdventurePlayModeTests` play all six episodes on both branches through the real screen, rotating right, wrong then
  right, hint then wrong then right, and revealed answers. It passed 4/4. The first run failed because the hint appeared
  both above the answer and in the feedback; this and the three other defects listed in the backlog are fixed.
- `ScreenCapturePlayModeTests` ran at 600x720, 960x540 and 1280x720. It found one clipped label outside the season (the
  Food card in Practice, calm style, 1280x720); after the fix 1280x720 passed. 600x720 and 960x540 passed before that
  one-line calm-style fix and were not rerun. Two captures of the season were viewed.
- Variety: 64 tasks (31 choose, 12 build, 12 type, 9 listen), 10 to 12 per episode, at most four of one kind in a row
  (episode 4) and no repeated English answer. About a third of the tasks (22) are comprehension questions with Russian
  options. The ordinary topics `a1.ordering-food` (22 cards, 16 with the same prompt) and `a1.food-shopping` (37 cards)
  are far more uniform in wording; this compares the data, not the interest of a learner.
- `CompanionRotationTests` and `CompanionPlayModeTests` cover the saved story position and a damaged one.
- The first full PlayMode run after LE-500 failed 5 of 104 tests: saving a story position at once blocked navigation for
  a
  moment. Positions are now written with the next settings save or when the app loses focus, pauses or quits. The final
  PlayMode run passed 104/104. A process killed without any of these loses only the latest story positions.
- EditMode passed 852/852. `Validate-Content.py`, `Build-Content.py --check` and 49 content tests passed.

Limits: no learner has tried the season, so whether the plot is interesting is not known. No Player build, device, touch
or audio check.

## Seven companion hosts from RDLearn, 27 December 2026

Unity 7000.0.0b2: scripts compiled; EditMode tests matching `Companion` passed; `CompanionPlayModeTests` passed 6 of 6.
The screens with the new portraits were not reviewed manually. No player build or device run.

## LE-244 text size setting, 27 December 2026

Unity 7000.0.0b2 in the open Editor: scripts compiled, EditMode 853/853, PlayMode 107/107, `Validate-Content.py` passed.
`TextScalePlayModeTests` checks live switching, restart, and text fit at 130% on Settings, Today, Practice and Progress
at
600x720 and 960x540, also on pictures, dictionary, My Words and one lesson card. Other work edited the tree and used the
Editor during the session: several runs ended as `superseded`, and one full run failed 2 `ResponsiveLayout` tests
because
the Game view had been left at 960x540; after restoring 1280x720 the full run passed. Missions, stories and the season
were
not checked for fit at 130%, nothing was reviewed by eye, and there was no player build or device run.

## LE-501 companion story chains

28 December 2026, Unity 7000.0.0b2. Batch compilation passed. The editor logs showed no UXML or USS import warnings
and `Validate-Content.py` passed, including build scene paths. `Test-ContentValidator.py` passed 49/49.
`CompanionChatterTests` passed 9/9, including four complete Russian-only chains per host and the story length limit.

`CompanionPlayModeTests` passed 7/7 in Play Mode with isolated saves. The chain test checks all three parts on
consecutive
exercise cards, verifies that pressing the companion on Today and during a lesson leaves the next part pending, and uses
the actual rail host after navigation. The first run assumed that the Today host would open the lesson. After that test
fixture was corrected, the targeted retry passed 1/1 before the companion suite was rerun. The existing relaunch test
covered the shared saved story position. `git diff --check` passed.

The full Unity test suite, Player build, physical devices and manual layout review were outside this run.

## LE-276 find the mistake

28 December 2026. EditMode 858/858, PlayMode 111/111, `Tools/Validate-Content.py` and `Tools/Test-ContentValidator.py`
passed. One editor
Play screenshot of the new card in a narrow window was viewed.

Limits: no Player build, device or touch keyboard check.

## LE-277 put a conversation in order

28 December 2026. EditMode 861/861, `Tools/Validate-Content.py` and `Tools/Test-ContentValidator.py` passed. The full
PlayMode run passed
110/112; the two failures expected a choice on cards that now start as an order. Both tests were updated and
`ExerciseInteractionPlayModeTests` then passed 14/14. The full PlayMode run was not repeated.

Limits: the layout was not viewed in a screenshot. Key presses, the hint, touch, a Player build and a device were not
checked; the test
presses buttons through UI events.

## LE-502 topic-matched companion stories

28 December 2026, Unity 7000.0.0b2. Compilation completed with zero console errors after the saved cursor.
`CompanionChatterTests` passed 9/9. `CompanionPlayModeTests` passed 7/7 with isolated saves, including a check that
the first lesson story matches the active exercise theme and that three-part stories keep their order.
The first PlayMode request was superseded by a domain reload. A new run completed after the reload.

`Validate-Content.py` passed, including the 20 theme keys and build scene paths. `Test-ContentValidator.py` passed
49/49, and `git diff --check` passed. No full suite, Player build or physical-device run.

## LE-509 two new companion hosts

28 December 2026, Unity 7000.0.0b2. Compilation passed with no new console errors. The filtered companion EditMode
suite passed 18/18, and `CompanionPlayModeTests` passed 8/8 with isolated saves. The new PlayMode test verified that
each new host resolves to their own portrait in the lesson rail and displays a localized line.

Checked the portrait contact sheet and verified 16 distinct 360x360 PNGs with unique GUIDs, 72 story lines, and
eight complete story chains. The editor reported a stale Selma portrait import while an earlier test run was active.
After refresh, there were no new portrait, UXML or USS import warnings during the companion run. `Validate-Content.py`
passed, including build scene paths. `Test-ContentValidator.py` passed 49/49, and `git diff --check` passed.
No full Unity suite, Player build or physical-device run.

## LE-287 clipped bottom edge

28 December 2026, Unity 7000.0.0b2 in the open Editor. The new narrow-layout regression reproduced a `0px` bottom
clearance with the compact rule; after adding `24px` to the base and compact `.app-main` padding, the narrow test passed
1/1. `ResponsiveLayoutPlayModeTests` passed 5/5, including Progress at `1280×720` and `600×720`.

Console ground truth: zero errors and no compilation failure. Recent logs had no UXML or USS import warnings; the four
current warnings concern ECS scene unloading and the existing Android plugin importer serialization version. No Player
build, device run or screenshot review.

## LE-288 topic preview

28 December 2026, Unity `7000.0.0b2`. The first focused PlayMode attempt found the new preview label missing because the
changed UXML had not yet been imported. After `unity command asset refresh`,
`TopicPreviewShowsActivitiesLessonCountAndApproximateTime`
passed 1/1 and the full `TopicNavigationPlayModeTests` fixture passed 7/7. The test checks a real searchable topic's
activity
format, authored lesson count and five-minute-rounded estimate.

`Tools/Validate-Content.py` passed, including UXML and localization validation; `Tools/Test-ContentValidator.py` passed
49/49. The Editor reported no compilation failure and zero console errors. No full Unity suite, Player build, device run
or
screenshot review.

No new UXML or USS import warnings appeared. Four current Editor warnings concern the existing Android plugin importer
serialization version and ECS scene unloading. `git diff --check` and `git diff --cached --check` passed; Git printed
only
LF-to-CRLF notices for dirty PlayMode test files.

## LE-278 picture choices (28 December 2026)

- `Tools/Validate-Content.py` reported no error and `Tools/Build-Content.py --check` reported an up-to-date catalogue.
- Full EditMode: 864/864 passed. PlayMode, filtered runs: `PictureChoice` 2/2, `ExerciseInteraction` 14/14,
  `ResponsiveLayout` 5/5.
- Not run: full PlayMode and `Companion`. Another run in the same Editor superseded those attempts.
- Editor captures at a narrow window showed both directions and the answered state. No device or other look was checked.
- Colour art: the 32 cards now use Fluent Emoji SVGs. After the swap: `PictureChoiceCatalogTests` 3/3, PlayMode
  `PictureChoice` 2/2 and `PictureVocabulary` 1/1. Two Editor captures showed five of the pictures in colour; the others
  were not looked at in Unity.
- Words in Pictures and the interface icons moved to LE-521, recorded below.

## LE-521 colour pictures and icons (28 December 2026)

- `Tools/Validate-Content.py` reported no error. Compilation had no error. Full EditMode: 864 passed, none failed.
- PlayMode, filtered runs: `PictureVocabulary` 1/1, `PictureChoice` 2/2, `ResponsiveLayout` 1/1.
- PlayMode by class, all except the screen capture: 109 tests, 107 passed. Both `TextScale` failures came from a
  no-wrap rule on the card's speech button; the rule was removed and the button lost its icon-only class. After that:
  `TextScale` 3/3, `PictureVocabulary` 1/1, `VocabularySpeech` 1/1, `ResponsiveLayout` 5/5.
- The complete screen capture was not finished: another run in the same Editor superseded it.
- Captures at 1280x720 of Today, Practice, the dictionary and Words in Pictures showed colour icons and pictures. The
  progress screen, milestones, settings, other sizes, a Player build and a device were not looked at.

## LE-289 paused-plan preview

28 December 2026, Unity `7000.0.0b2`. Explicit `script recompile` returned `up_to_date`; Console ground truth reported
`compilationFailed: false` and `consoleErrors: 0`.

PlayMode tests `BootExplanationAnswerHintPersistenceAndRestart` and
`RestartAfterPlanCommitResumesNextStepWithoutCountingAgain`
each passed **1/1** (7.75s and 4.86s). They verify that after restarting a paused exercise plan, Today shows the saved
unit title, goal and current step, Continue resumes the checkpoint's next exercise, and the saved attempt count does not
increase again.

The earlier hanging PlayMode request was cancelled before these focused runs. `Tools/Validate-Content.py` passed,
including localization and UXML checks; `Tools/Test-ContentValidator.py` passed 49/49. After the two filtered tests
reported success, stopping Play Mode caused Unity Test Runner to log two shutdown errors: `Playmode tests were aborted
because the player was stopped` and `An unexpected error happened while running tests`. The two named filtered results
had passed 1/1 each; final test status and Console after stopping were not clean. No full PlayMode suite, Player build,
screenshot review or device run.

## LE-290 result vocabulary to My Words

28 December 2026, Unity `7000.0.0b2`. Explicit script compilation completed with `failed: false` and
`compilationFailed: false`; Console ground truth reported zero errors at that point. `Tools/Validate-Content.py`
passed, including localization and UXML validation, and `Tools/Test-ContentValidator.py` passed 49/49.
`git diff --check`
and `git diff --cached --check` passed.

Added EditMode tests for one-snapshot batch persistence, duplicate-sense handling and retrying a failed write, plus a
PlayMode test for selecting a result word, saving only that word to My Words and preserving the learning profile. These
Unity tests did not receive a verdict: an async Test Runner execution (`e123363f90104a5cb5c6bbd146bb7f3d`) remained
`running` without a summary while the Editor was in Play Mode. It was not cancelled because its origin was unknown.
During that run Console ground truth later reported one error; an observed `NullReferenceException` at
`VocabularyPresenter.cs:497` was not attributed to LE-290. No result from that run is counted as a pass. No Player
build,
device verification or manual visual review.

## LE-183 CI whitespace check

28 December 2026. The workflow now fetches full history so pull requests can resolve the merge base against
`origin/$GITHUB_BASE_REF`; `Tools/Run-Checks.ps1` runs `git diff --check` from that base to `HEAD`. Local and
non-pull-request
runs retain the working-tree diff check. Static review confirmed the workflow and script use the intended refs, and
`git diff --check` passed.

NOT RUN: automated or manual tests and a GitHub Actions run, under the temporary testing pause.

## LE-266 documentation refresh

28 December 2026. `docs/05_UX_UI.md` now describes the current side-rail navigation, Today plan and course summary, and
the lesson's fixed save/advance dock in conceptual wireframes. Interface verification is limited to the supported
landscape orientations; physical Android safe-area and touch checks remain outstanding. The existing [LE-153 Player
build record](#le-153-player-builds-and-responsive-viewport-smoke) documents the Windows Player smoke run, Android APK
build and their limits. Earlier “not run” statements remain historical results for their own checks.

`git diff --check` passed. NOT RUN: tests, Player builds, new captures and device checks; this was documentation-only.

## LE-511 Two truths and one invention

28 December 2026. Static content validation passed, including localization and UXML. A static consistency check
confirmed one complete round for each of the seven Today hosts, 33 quiz strings and one UXML element per quiz control.
`git diff --check` passed.

Unity 7000.0.0b2 continued compiling after the 120-second CLI timeout and completed successfully. The Editor
reported `completed`, `failed: false` and `compilationFailed: false`. The refreshed presentation assembly contains
the quiz code and is newer than the presenter source. Console reported zero errors and 124 warnings.

NOT RUN: Play verification, automated tests and device checks.

## JL-300 `b2.word-evidence` meaning hints

28 December 2026. Replaced 34 first-letter exercise hints and their 34 matching review-context hints with Russian
meaning or use clues. A targeted static audit confirmed 34 matching pairs / 68 hints, a maximum length of 81 characters,
no answer strings, first-three-letter answer prefixes or exact `vocabularyMeaning` leaks, and exactly one correct option
in each choice exercise. The authored answers, options, IDs and other exercise fields were not changed.

`Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and `git diff --check` passed. NOT RUN:
`Test-ContentValidator.py` and Unity tests, under the temporary testing pause.

## LE-488 season plan and LE-301 translation storage

29 December 2026. A script built the season plan from `Content/Course.json`: 145 topics listed once, 85 in seasons and
60 plain; no topic
is in two seasons or above the level of its season, and each new season has six different main topics.

The sample overlay of `a0.hello` passed `Tools/ContentLocales.py`. Its merge covered 21 exercises, left no Cyrillic and
kept IDs, answers,
options, tokens, dialogues, sense IDs, stages and lessons. A damaged copy reported a missing hint, a changed gap, an
outdated source and an
unknown exercise. `Validate-Content.py` and `Build-Content.py --check` passed.

NOT RUN: `Test-ContentValidator.py`, including its two new overlay tests, and Unity tests, under the temporary testing
pause. The app does
not load overlays, so the sample was not shown on screen.

## LE-302 localization marks and LE-303 interface tables

29 December 2026. A script added `localization` to 5,919 unit and exercise records without reformatting the sources.
`Build-Content.py`,
`Validate-Content.py`, `Build-Content.py --check` and `ContentLocales.py` passed. A direct call of the new
translated-string check reported
a missing key, an unknown key, changed placeholders and a listed language without a table. Unity 7000.0.0b2 recompiled
with no
compilation errors and no new Console errors.

NOT RUN: the new and existing tests in `JsonLocalizationProviderTests` and `Test-ContentValidator.py`, and Play
verification, under the
temporary testing pause. No translated interface table exists yet, so no language switch was seen on screen.

## LE-307 translation batch tools — partial

Added export/import tools for Russian text fields supported by the current unit overlay format. Batches are limited to
50 records and
include stable unit/item ids, field, Russian source, English answer, context and source hash. Import validates the
source and translation,
merges changed fields without replacing unrelated overlay data, reports per-language progress and preserves per-field
source versions so a
later source edit is marked `source-changed`. Reimporting an unchanged batch is a no-op. Added isolated round-trip,
idempotency, stale-source
and batch-boundary checks to `Tools/Test-LocaleTransfer.py` and registered them in `Tools/Run-Checks.ps1`.

`python -m compileall -q Tools`, `python Tools/Validate-Content.py`, `python Tools/Build-Content.py --check` and
`git diff --check` passed.
NOT RUN: `Tools/Test-LocaleTransfer.py` and all other test runners, under the temporary testing pause. Current transfer
support is limited to
unit overlays; other localized source collections remain incomplete pending their formats, so LE-307 stays open.

## Course route and starting level

The course route stores the selected starting level and current topic without awarding recall or mastery. The level map
displays route coverage in two-column topic strips, with a separate marker for levels passed by starting-level choice.

Unity 7000.0.0b2: `CourseRouteTests` passed 7/7 and `SessionCheckpointTests` passed 12/12.
The first completed PlayMode run passed `ResponsiveLayoutPlayModeTests` 6/6 and
`PlacementRecommendationPlayModeTests` 2/2, including starting a B1 lesson and the three viewport sizes.
`Validate-Content.py` and `git diff --check` passed. No physical device check ran.

## Interface layout audit

29 December 2026. Centered picture choices and reserved space for their number, feedback marker and revealed word.
Compact choices and tools can shrink within a narrow column, as can the personal vocabulary filter and progress legend.
Adventure choice buttons grow with wrapped text.

Unity 7000.0.0b2 PlayMode: `ResponsiveLayoutPlayModeTests` passed 5/5 at 1280×720, 960×540 and 600×720.
`PictureChoicePlayModeTests` passed 2/2. `Validate-Content.py` and `git diff --check` passed.
Adventure line wrapping and the picture caption spacing were reviewed in USS; no dedicated visual or physical device
check ran.

## LE-527 pending checks

29 December 2026. Unity 7000.0.0b2 reported no compilation or Console errors before the focused runs.
`Test-ContentValidator.py` passed 54/54 and `Test-LocaleTransfer.py` passed 6/6.

Focused EditMode runs passed: `JsonLocalizationProviderTests` 7/7, `PersonalVocabularyImportBackupRepositoryTests` 4/4,
`PersonalVocabularyRepositoryTests` 5/5, `PersonalVocabularyTransferTests` 12/12, `SessionCheckpointTests` 12/12,
`LocalProfileDiagnosticsTests` 7/7, `SettingsTests` 41/41, `SkillProfileRepositoryTests` 12/12,
`StoryProgressRepositoryTests` 2/2 and `WeeklyReviewTests` 23/23. The last three counts cover the current suites.
Separate acceptance remains open for JL-172–JL-174, whose cards ask for additional cases.

The focused PlayMode run of `TappingAnyPlacedBlockReturnsItToTheBank` stayed in `running` after the 150-second
requested timeout. The run was cancelled and produced no test verdict. LE-284 still owns this blocker.
The LE-511 interaction check and the full run remain pending.

## LE-272 situational replies — batch 1

29 December 2026. Added 20 situational choice cards: two each to the ten A2 topics without vocabulary. Each pair uses
different places and
people, keeps the alternatives grammatical, and explains why the reply fits the facts or purpose. Existing exercise IDs
and answers were kept.
`Tools/Validate-Content.py`, `Tools/Build-Content.py`, `Tools/Build-Content.py --check` and `git diff --check` passed;
the built curriculum
contains 5,794 exercises. Git reported line-ending conversion warnings for modified files, but no whitespace errors.

NOT RUN: content tests and all other automated or manual tests, under the temporary testing pause. LE-272 remains open
until every A1–B2 topic
has at least two situational replies and the required content tests can run.

## LE-538 `a1.introductions`

29 December 2026. Added two situational choice cards and one typed self-check response. The nine existing
reading/dialogue scenes now share
Ben's first-day tour of the community centre, with Maya answering who will show him around in the final dialogue.
Improved the five named
explanations and retained existing exercise IDs, answers, options and lessons. The topic now contains 42 exercises.

`Tools/Build-Content.py`, `Tools/Validate-Content.py`, `Tools/Build-Content.py --check` and `git diff --check` passed.
NOT RUN:
`Tools/Test-ContentValidator.py` and other test runners, under the temporary testing pause. LE-538 remains open until
content tests can run.

## LE-279 several gaps in one text

29 December 2026. 27 A2 reading cards, one per topic, have three to five `gaps` in their text and at most two extra
words. Every bank word was
compared with every gap while the lists were written; no second person checked that only one solution fits.
`Tools/Build-Content.py`, `Tools/Validate-Content.py` (run by the build), `Tools/Build-Content.py --check` and
`git diff --check` passed.
Unity 7000.0.0b2 compiled the runtime and both test assemblies with no errors; the Console had no errors and no new UXML
or USS warnings.

`SessionStepMixer` packed the "no previous format" value into three bits. An eighth format needs four, so
`BitsPerFormat` is now 4.

The owner lifted the testing pause on 29 December. `Test-ContentValidator.py` passed 54/54, `GappedTextFormatTests` 10/10
and `LongRunPlanTests` 9/9. The whole EditMode assembly gave 876 passed and 4 failed. The failures came from other work:
three tests in `EarlyLessonContentTests` expected 8 first-lesson exercises although LE-272 added two to each topic, and
two fox stories were longer than 120 characters. Both were corrected on 30 December, and `CompanionChatter.CardTexts` now
includes the extra gap words. After the rerun `EarlyLessonContentTests` passed 5/5, `CompanionChatterTests` 9/9 and
`GappedTextFormatTests` 10/10; the whole assembly was not repeated.

`ExerciseInteractionPlayModeTests` passed 15/15, including `GapsAreFilledReturnedAndCheckedAsOneAnswer`: words go in and
come back by click, and the last word and the check are submitted from the keyboard. Editor captures of the card at
1280x720, 960x540 and 600x720, at 100% and 130% text, showed no clipped or overlapping text; at 130% and in small
windows the lower part needs scrolling.

NOT RUN: touch on a real device, the other PlayMode tests and a player build.

## LE-487 shelf of seasons

30 December 2026, Unity 7000.0.0b2, open Editor. The scripts compiled without errors. `Validate-Content.py`,
`Build-Content.py --check` and `git diff --check` passed; `Test-ContentValidator.py` passed 55/55.

- The EditMode filter `Adventure` passed with no failure, including two seasons with separate progress, a finished and
  replayed season, and rejected covers, leads and an eleventh season.
- PlayMode: `AdventurePlayModeTests` 5/5, `TopicNavigationPlayModeTests` 7/7, `MainNavigationPlayModeTests` 8/8,
  `SaveRecoveryPlayModeTests` 5/5, `VisibleFocusPlayModeTests` 1/1. After a final style edit only
  `PracticeShowsEverySeasonWithItsReachedEpisode` was repeated from the first suite.
- `ResponsiveLayoutPlayModeTests` passed 6/6 with a 1280x720 Game view. With the 2960x1440 Game view that was set
  before, four cases timed out waiting for the 720 px panel height.
- `TextScalePlayModeTests` passed 2/3. `LargestTextFitsNarrowViewport` fails on a roadmap title on Progress, the finding
  already recorded under LE-283.
- `CaptureFullSeasonShelf` filled all ten places with copies of the pilot at 600x720, 960x540 and 1280x720 and found no
  clipped text in five design styles. A sample was viewed; it led to a solid background under the shelf heading.

Only one real season exists, so the other places were checked with copies. NOT RUN: the full test run,
`CaptureEveryScreenInEveryLook`, whose season step changed, a Player build and a device.
