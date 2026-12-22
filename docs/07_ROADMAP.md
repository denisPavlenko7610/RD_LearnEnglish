# Roadmap

[Tasks](TASKS.md) is the work entry point. The [backlog](09_FULL_BACKLOG.md) records individual tasks and
scope decisions. [Validation](VALIDATION.md) records executed checks and current limits.

## Implemented scope

- The offline PC app offers Today sessions with optional plan and progress details, a separate Practice catalog, review,
  manual practice, optional placement, missions, stories, progress and weekly review. Personal vocabulary remains an
  optional Practice utility, not a primary navigation section.
- The dictionary and optional personal vocabulary integrate system pronunciation where available. Android also has
  opt-in local daily-word reminders. Audio output and physical Android device behavior have separate verification limits.
- The current text course includes an A0 starting route, published and draft A1-B2 units, and a C1 preview.
  [The course outcome matrix](COURSE_OUTCOME_MATRIX.md) records the remaining gaps.

## Planned scope

- The [GDD course gate](02_GDD.md#full-a1b2-course-completion-gate) defines the full A1-B2 course.
  The current catalogue has partial written and reading coverage and gaps in listening and speaking.
- Listening and assessed speech remain outside current task and release scope under LE-126.
  Optional AI conversation and automatic speech recognition remain deferred under the technical design decisions.
- Editorial review is optional. Participant trials and physical-device checks are outside the current work queue.
  [Validation](VALIDATION.md) records which checks have actually run.

## Technical acceptance

Compile on the target Unity version, run the affected content and Unity tests, and verify the applicable Player build
and offline flows. Use isolated saves and preserve the handling of failed writes and unsupported files. Record check
results and any limits in [Validation](VALIDATION.md).

## Milestone history

<details>
<summary>Earlier milestones, scope decisions and task evidence</summary>

## Recent completed work and scope decisions

21 December 2026 · LE-158 removes My Words from primary navigation. It remains an optional utility in Practice; Today and
the bundled Practice course require no manual entries or import. The existing screen, transfer tools and saved entries
are preserved. See the backlog and `VALIDATION.md` for implementation evidence.

19 December 2026 · LE-138 B1 route expansion: the next six draft B1 units in catalogue order—`b1.word-deadlines`,
`b1.phrasal-arrangements`, `b1.project-brief`, `b1.reported-update`, `b1.used-to` and `b1.travel-repair`—are now
structurally `validated` in `Curriculum.json` and registered in `Build-Content.py`. Content validation passed at 145
units / 3,194 exercises (88 draft, 33 validated, 24 reviewed); validator tests passed **31/31**, and the audit reports
B1 at 13 draft, 14 validated and 10 reviewed (24/37 non-draft). Unity `7000.0.0b2` recompiled `up_to_date`; focused
route eligibility tests passed **7/7**, confirming the first 12 eligible B1 IDs in catalogue order. This is structural
route availability only, not B1/course completion or proficiency evidence. Editor Play, Player build, device checks and
learner trials were not run; see `VALIDATION.md`.

19 December 2026 · LE-137 B1 route publication: the first six draft B1 units in catalogue order—`b1.duration`,
`b1.conditions`, `b1.messages`, `b1.phrasal-actions`, `b1.phrasal-work` and `b1.collocations`—are now structurally
`validated` in `Curriculum.json` and registered in `Build-Content.py`. Content validation passed at 145 units / 3,194
exercises (94 draft, 27 validated, 24 reviewed); validator tests passed **31/31**, and the course audit reports B1 at
19 draft, 8 validated and 10 reviewed (18/37 non-draft). Unity `7000.0.0b2` recompiled `up_to_date`; focused route
eligibility tests passed **7/7** against the imported resource. This is structural route availability only, not B1/course
completion or proficiency evidence. No Player build, Editor Play, device check or learner trial was run; see
`VALIDATION.md`.

19 December 2026 · LE-136 mapped Reading/Writing practice: added two authored exercises for each of the 12 A1–B2
Reading, Written Production and Written Interaction outcomes, bringing each to four mapped exercises in four distinct
stable contexts. Reading stays in the Reading channel; writing uses typed open responses. The regenerated curriculum and
mapping manifest passed content validation (145 units / 3,194 exercises, 100 draft, 21 validated, 24 reviewed),
`Test-ContentValidator.py` passed **31/31**, and the audit reported four contexts for all 12 outcomes. Unity
`7000.0.0b2` recompiled `up_to_date`; focused `SkillCatalogIndexTests` passed **16/16**. Editor Play loaded
`Boot` → `App` and returned to clean `Boot`; Console ground truth was 0 current errors and warnings. The 12 rows remain
`Partial`, the 12 Listening/Spoken outcomes remain `Gap`, and this is not learner, proficiency, course-completion or
release-readiness evidence. No Player build or device check was run; see `VALIDATION.md`.

19 December 2026 · LE-135 A2 route expansion: the first six draft A2 units in catalogue order—`a2.past`,
`a2.last-weekend`, `a2.past-continuous`, `a2.plans`, `a2.invitations` and `a2.experience`—are now structurally
`validated` in `Curriculum.json` and the `Build-Content.py` authoring source. Their IDs and authored answers were left
unchanged. Content validation passed at 145 units / 3,170 exercises (100 draft, 21 validated, 24 reviewed), validator
tests passed **31/31**, and the A2 course audit reports 22 draft, 13 validated and 3 reviewed (16/38 non-draft). Unity
`7000.0.0b2` recompiled without errors; focused route-eligibility tests passed **6/6** and read the imported resource.
Console ground truth showed 0 current errors and 58 warnings before and after the test run. Editor Play, Player build,
and device checks were not run; see `VALIDATION.md`. This is structural route availability only, not A2/course
completion, proficiency evidence or release readiness. LE-136 was the next priority at this closeout.

19 December 2026 · LE-134 A1 starter publication: the five first draft units in route order are now `validated` in both
`Curriculum.json` and the `Build-Content.py` authoring source. Content validation passed at 145 units / 3,170 exercises
(106 draft, 15 validated, 24 reviewed), the validator tests passed **31/31**, and the A1 course audit reports 6/29
non-draft. Unity `7000.0.0b2` confirmed the six eligible A1 units in route order; focused eligibility tests passed
**5/5**. Editor Play smoke reached `App.unity` and returned to clean `Boot.unity` without creating save data. This is
structural route availability only; no course-completion, proficiency, device or release-readiness evidence is claimed.
LE-135 is now the next priority.

19 December 2026 · LE-124 local PC QA closeout: Unity `7000.0.0b2` built `StandaloneWindows64` successfully
(154,015,898 bytes, 0 errors, 6 warnings). The first isolated Player launch wrote synthetic settings and weekly-review
slots; the full PlayMode suite passed **54/54** for the relevant UI and persistence paths. The original Boot save
override was restored. The Player window was not accessible from the background session, so direct Player interaction
and release/device readiness are not claimed; see `VALIDATION.md`. LE-134 is now the next priority.

19 December 2026 · LE-133 Unity regression closeout: Unity `7000.0.0b2` recompile succeeded; the full EditMode suite
passed **394/394** and all 54 PlayMode tests passed. A brief Editor Play smoke reached `App.unity` from
`Boot.unity`, displayed the home headline and returned to a clean Boot scene without creating a save directory. LE-124
is now the next priority. No Player build, real personal save or device verification was performed; see
`VALIDATION.md` for limits.

19 December 2026 · LE-123 is closed by explicit decision not to conduct real-participant trials. No participant sessions,
findings or user-validation claims exist; LE-110 and LE-116 were later cancelled for current scope. The outdated `Audit-Course.py` dependency on
`docs/GDD.md` and obsolete volume/audio budget was replaced with a current matrix inventory; its current report is not a
course-completion verdict.

19 December 2026 · LE-125 content-task scope was closed with two mapped exercises in two distinct contexts for each
A1–B2 Reading, Written Production and Written Interaction outcome; LE-136 later expanded each to four contexts. Mapped reading
tasks keep the source passage separate from the question and use Reading evidence. A2 prompts combine two practical
details (price plus extra charge; route turn plus landmark); B1 prompts include main-point synthesis and
required-versus-optional details; B2 prompts synthesize two audiences' needs and draw a conclusion bounded by the stated
evidence. All 12 Reading/Writing matrix rows remain `Partial`; broad outcomes, actual learner transfer and delayed recall
remain unverified. The user will not confirm actual learner delayed recall or transfer; no confirmation was requested
or inferred, and this does not establish learning evidence or course completion. Twelve listening/speaking gaps remain
in the matrix; LE-126 is now closed by scope waiver and is no longer their active task.

19 December 2026 · LE-126 scope decision: By explicit user instruction, lesson recordings, manual audio checks, a
lesson-specific completion gate and mapped spoken activities are waived as current task/release requirements. LE-126
is closed administratively, with no implementation or evidence added; all twelve Listening/Spoken Production/Spoken
Interaction outcomes remain `Gap`. This is not a course-completion or skill claim.

19 December 2026 · Backlog audit and scope cleanup: LE-120, LE-127 and LE-128 are closed with external evidence criteria
waived; no real profile, Android device, course-completion or release-readiness evidence is claimed. LE-124 has no
dependency on real settings data and uses isolated synthetic fixtures. Four agent-executable tasks were added: LE-133
re-baselines historical Unity regressions, LE-134/135 improve the structurally validated A1/A2 route inventory, and
LE-136 expands mapped Reading/Writing contexts. All 12 Listening/Spoken outcomes remain `Gap`, all 12 Reading/Writing
outcomes remain `Partial`, and the A1–B2 course gate remains unmet. No active task is blocked.

19 December 2026 · LE-126 source and evidence audit (historical snapshot before the scope decision): No lesson recordings, `AudioManifest.json` or curriculum audio IDs
are present; transcript exercises remain Reading, and the Listening exercise mode is rejected by current schema
validation. Dictionary word pronunciation is not lesson listening. Mission speech recording is transient self-check,
while typed mission responses provide no spoken production or interaction evidence; no ASR or accent scoring is
authorized. All 12 Listening/Spoken Production/Spoken Interaction outcomes remain `Gap`. These were factual findings,
not criteria that must now be satisfied; the later user scope decision closes LE-126 without requiring those checks.
No learner trials, learner outcomes or course completion are claimed.

19 December 2026 · LE-126 media-source check (historical; not a current-scope requirement): Mozilla's official dataset listing labels Common Voice Corpus 22 CC-0,
but it is a general corpus rather than level-mapped lesson media. Tatoeba's official FAQ specifies per-record audio
licenses and contributor attribution. No clip was selected or auditioned, so neither source resolves transcript,
intelligibility or playback validation; no media or Listening outcomes were added.

19 December 2026 · LE-126 spoken-practice disclosure: The lesson-intro UI now explains that optional speaking and
temporary self-recording are not assessed or saved, with speaking without a microphone as the fallback. This improves
transparency for the existing manual self-check; it does not add level-mapped oral activities or close any outcome gap.

19 December 2026 · LE-126 mission rehearsal cue: The mission UI now invites an optional spoken response to the NPC
before the required text response that continues the dialogue. Speaking needs no microphone; optional recording stays
temporary self-check, not assessment. This aligns the copy with the existing mission design but adds no spoken evidence
or mapped outcome coverage; all 12 Listening/Spoken Production/Spoken Interaction outcomes remain `Gap`.

19 December 2026 · LE-126 playback-contract check: `IWordSpeech.TrySpeak` reports request acceptance but has no
completion signal; the Windows adapter is asynchronous and the Android adapter exposes only a Boolean result. The
existing word-pronunciation path therefore cannot gate lesson Listening evidence on completed playback. No lesson
playback, media or outcome status changed; all 12 outcomes remain `Gap`.

19 December 2026 · LE-126 audio-service check: UnityTemplates Core Audio is already linked and referenced by the
infrastructure assembly. `AudioService` distinguishes natural `VoiceCompleted` from `VoiceStopped` and checks that
the `AudioSource` is no longer playing or loading, so it can underpin a lesson-specific playback adapter. The project
still has no lesson adapter, authored lesson cues/media or playback-gated Listening exercise; no media or outcome
status changed.

18 December 2026 · LE-132 adds optional offline pronunciation in the Dictionary and My Words on Windows and Android. The
controls use installed English system voices. At the time, Android device verification was tracked in the backlog; the
later LE-127 scope waiver removed it as a current task without verifying device behavior.

18 December 2026 · LE-121 closes the current media risk by removing the 56 unverified lesson clips, their manifest and
curriculum audio references. The removed assets' source/license status remains unknown; the current text-only package
has no lesson-listening evidence, and no listening proficiency or audio rights are claimed. `Validate-Content.py` and
`Test-ContentValidator.py` pass for the 145-unit, 3,164-exercise content set; Unity and device checks were not run for
this documentation update.

Historical implementation/status snapshot (17 December 2026; later scope decisions supersede its open/blocked labels):
LE-067–LE-073, LE-098–LE-109 are complete
under their recorded scope and closure decisions; those statuses do not assert that additional editorial or
learner-trial evidence was produced. LE-098 and LE-099 add five-episode S01 and S02 stories to `StoryContent.json`.
LE-100 adds optional model-response and temporary recording practice to the mission with a text fallback and no
pronunciation scoring; LE-101 keeps microphone capture permission-gated, transient and cleared on pause/exit. LE-102
adds optional normal/slow playback of the current NPC line when supported and offline normal/slow playback of the
transient self-recording; neither creates pronunciation scoring or learning evidence. Model playback remains conditional
on the configured provider. LE-109 adds a non-punitive weekly active-time review with an optional goal, independent
story completion marks and a descriptive four-strand balance; this is not mastery or assessed speaking. LE-055/078 were
administratively closed by waiver; the former verified-model-audio and redistribution scope was resolved for current
scope by removing lesson audio, without verifying the removed assets' rights. The older status snapshot below reflects
prior task policy and is superseded: editorial review is not required for publication or course completion, and its
participant-trial requirements are superseded by the user's 19 December decision not to conduct learner trials.

At that historical point, LE-003's real settings source was missing and LE-120 tracked the external input; LE-120 is
now closed by scope waiver, not by recovery. LE-067–LE-071 were then described as waiting for human/editorial/trial
checks; editorial review and participant trials are no longer current requirements, and their active statuses are
maintained in `09_FULL_BACKLOG.md`. T16/T17/T12/T14 and T18 were then partial pending broader authored scope. T04 was
then open pending Player/offline/device checks; current local PC smoke remains LE-124, while physical-device and audio
checks are waived. T10's broader authored-context criteria are now represented by the outcome/content tasks. T14 remains
partial pending broader authored production scenarios and validation; mission planning, checkpoint/resume and the limited
UI pilot are implemented. T18 remains partial: LE-059 supplies one
structurally validated L06/M03 slice, LE-060 one structurally validated L01, LE-061 one structurally validated L02,
LE-062 one structurally validated L03, LE-063 one structurally validated M01 mission/transfer, LE-064 one structurally
validated L04, LE-065 one structurally validated L05, and LE-066 one structurally validated M02 mission/transfer. The
former hand-review and three-session requirements are superseded by later scope decisions; no participant evidence is
claimed. Audio rights for removed legacy clips remain unresolved.

LE-103 completes the existing B1 phrase-correction mechanic with one explicitly time-bounded Past Simple error, three
authored valid variants, and feedback that distinguishes finished time from a current-result Present Perfect. The
exercise remains `draft`; this closes only the mechanic criteria and does not establish full-course completion.

LE-104 adds a B1 ticket-update writing task to the existing shared exercise flow, with an explicit three-part intent
rubric and two authored models. Exact model matching may follow ordinary answer handling; other free phrasing receives
neutral self-check, without grammar scoring or raw-text persistence. The unit remains `draft`; this closes only the
mechanic criteria and does not establish full-course completion.

LE-105 adds six reviewed text-only A2/B1 everyday units, three reviewed mission graphs, and three separate reviewed
transfer contexts. All new units remain in the existing curriculum flow; new A2 units are explicitly exempted from the
recording-count requirement. Content, mission graph and audio-manifest validation pass; no new audio or provenance
claims were introduced, and unresolved media evidence is tracked by LE-121.

LE-106 adds six reviewed B1/B2 work units (CV, experience, requirements, deadline negotiation, bug reporting and
architecture options) and three reviewed five-node missions with distinct typed-recall transfer contexts. The authored
inventory reaches 24 units and at least 12 missions across MVP, V1-A and V1-B, with reading, listening prompts, dialogue
and writing activities in the work pack. No new recordings or offline listening claims were added; LE-078 was later
closed by scope waiver/removal, without verifying rights or creating listening evidence.

LE-107 adds six reviewed text-only B1/B2 communication units (opinion and reasons, supporting a point, concerns,
compromise, clear email and discussion recap) with six can-do statements, plus three reviewed five-node missions and
separate typed-recall transfers. The selected V1 route now contains 30 units and 15 missions; the wider catalogue
contains 16 missions because the original clinic mission is retained. The new units add no vocabulary targets or
recordings. Unity EditMode, compilation and actual Play were not run for this update; see `VALIDATION.md` for checks and
limits.

LE-108 adds six reviewed text-only B2 units (trade-offs, code review, procedures, complex instructions, meeting
follow-up and evidence-based disagreement) with six can-do statements, plus three reviewed missions and separate
typed-recall transfers. The selected everyday/work/communication route now contains 36 units and 18 non-clinic missions;
the full catalogue contains 19 missions including the original clinic mission. No vocabulary targets or recordings were
added. Unity EditMode, compilation and actual Play were not run for this update; see `VALIDATION.md` for checks and
limits.

LE-109 adds an optional weekly minute target (off by default), UTC Monday-start active-practice totals, completed-story
counts and a neutral activity balance for input, output, language focus and fluency. The separate versioned save slot
preserves earlier weeks and unsupported data; missing a week does not reset progress or add streaks, XP, stores,
rankings or penalties. Unity's final Editor recompile built the changed assemblies, including EditMode tests, without
later C# errors; the batch test attempt produced no result XML, and actual Play was not run. See `VALIDATION.md` for
exact checks and limits.

T19 status (14 December 2026): LE-079/T19 is complete against its scoped content criteria. The audit passes context
coverage for all 11 mission skills using mission, transfer and explicit pilot-lesson mappings; the 60–90 target estimate
is informational and needs no authored target register. LE-079 has no dependency on LE-078; audio provenance and
deliverables remain open separately under LE-078.

T20 status (15 December 2026; LE-109 update 17 December): LE-080 implements a catalog-driven, scrollable skill-progress
screen with derived knowledge status, recorded channels, delayed recall, distinct independent contexts and a separate
`NeedsRefresh` flag. LE-081 verifies the practice catalogue's theme/level and Word/Phrasal track selectors, due-only
ReviewOnly and ManualPractice route preservation. LE-082 completes persisted general/work/listening/speaking focus
choices and an optional five-minute default after 14 days; focus only ranks new Today candidates/skill variants,
preserving due items, fallback content, saved route and prior evidence. Activity timestamps update only after saved
evaluated lesson/mission responses, not on skip or self-check. LE-083 adds localized Today/Practice/My Words/Progress
navigation, preserving settings and guarding active or unsaved work; language selection remains absent because no
alternate UI resource is available. The weekly 70/30 orientation remains advisory and is not automatically measured;
LE-109 separately tracks active screen time by practice strand without making a proficiency claim. LE-080–LE-083 are
implemented and verified; LE-109's content checks and final compilation passed, but EditMode execution, actual Play,
release build and device validation were not verified.

T22 status (15 December 2026): LE-086 verifies the localized Loading/Empty and error/fallback surfaces, guarded Escape
exit, Enter de-duplication, focus restoration and scroll-to-focus. Unity `7000.0.0b1` combined EditMode+PlayMode passed
**435/435**, including the focused keyboard/save/content-unavailable regression. Game View captures at 1280×720 and
1920×1080 with Panel scale 125% and 150% show the navigation and primary CTA fully available; long Today summary content
remains scrollable. `Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py` **11/11**, and
`Validate-Content.py` passed. Player build, physical-device/safe-area and hardware audio checks remain outside this
task.

LE-087 is complete: Boot loads `UIStrings` before content resources, reports pack/resource context, and has a Russian
fallback when localization is unavailable. Localization checks cover literal lookups, UI arrays, switch-assigned keys,
and generated focus/theme/navigation keys; null localization entries are rejected. Unity `7000.0.0b1` combined
EditMode+PlayMode passed **440/440**, the focused boot retry test passed **1/1**, `Test-ContentValidator.py` passed
**26/26**, and `Validate-Content.py` passed. Actual Play reached an active `EverydayView`; Console ground truth had 0
current errors and warnings, and Editor returned ready with Play Mode stopped and scene clean.

LE-088 is complete: Editor/development diagnostics aggregate validated v2 attempts by mode/outcome/count/seconds and
measure UTF-8 JSON profile bytes plus elapsed `RD.Save` duration for both profile slots, without logging learner content
or transmitting data. `SkillProfileRepositoryTests` passed **8/8** and the persistence-only retry regression passed
**1/1**. Five isolated empty-v2 writes measured **692 bytes** and **62.741, 60.473, 25.030, 61.316, 60.835 ms**. This is
a local empty-profile sample, not a production or device baseline; no confirmed performance problem justified
optimization. See `docs/VALIDATION.md`.

LE-089 is complete: Unity `7000.0.0b1` combined EditMode+PlayMode passed **443/443**, covering the applicable MVP
evaluator, SRS/planner, migration/checkpoint, UI Toolkit/navigation, audio and save-retry regressions.
`Test-ContentValidator.py` passed **26/26**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed. The
Editor returned ready with Play Mode stopped and compilation idle/not failed. The current Console error and three
warnings are from expected exception/failure-path tests. Release Player build, fresh-install/upgrade/offline smoke and
device checks are **NOT RUN** and remain separate release validation; see `docs/VALIDATION.md`.

LE-090 completes T22's offline Player smoke: the Unity `7000.0.0b1` StandaloneWindows64 build succeeded with 0 errors
and 6 warnings, and the isolated Player started both with an empty save directory and a synthetic v1 profile while Unity
cloud/CDP endpoints were unreachable. The v1 JSON was unchanged after startup and no v2 slot was created. The existing
**443/443** regression suite covers the 5/10/15-minute budget, checkpoint resume, boot retry, vocabulary restart,
mission fallback and missing-audio behavior. Manual standalone-Player interaction, device/safe-area and hardware audio
checks remain **NOT RUN**; see `docs/VALIDATION.md`.

T23 trial confirmation and LE-092 review (16 December 2026; trial status superseded 19 December): An earlier user
instruction administratively marked LE-091 satisfied, but no participant sessions, diary or findings were conducted or
verified. On 19 December the user explicitly decided learner trials will not be conducted; LE-123 is waived-closed and
LE-110/116 were then deferred and are now closed for current scope. The historical Unity EditMode+PlayMode suite passed **443/443**, and content/audio validation
passed. LE-092 was later closed by user waiver; six of 12 pilot lessons and three of six pilot missions/transfers remain
`draft`, and the former audio provenance/license is unverified. These waivers do not establish MVP/release readiness or
learner findings. Manual standalone-Player interaction, device/safe-area and hardware audio checks remain **NOT RUN**;
see `docs/VALIDATION.md`.

T28 AI conversation decision (16 December 2026): LE-111 is complete with a reversible **NO-GO** for implementation or
provider selection until completed V1 use identifies a specific recurring need. LE-112 and LE-113 were deferred under
this decision; LE-112 is now closed for current scope. Existing authored missions and self-check remain the supported option; no learner demand or absence of
irritants is inferred from the missing session-level records. Local-model packaging/performance and hosted-provider
cost/terms/latency/quality have not been measured; any future proposal must preserve the offline core and meet the ADR
criteria in `06_TECH_DESIGN.md`.

T28 ASR decision (16 December 2026): LE-114 is complete with a reversible **NO-GO** for ASR implementation or provider
selection; LE-115 was deferred and is now closed for current scope. Optional speaking remains manual: learners can speak and compare against visible authored
text without ASR or network, while recording remains permission-gated and transient. No target-device ASR compatibility,
transcription quality/latency or provider privacy terms were measured; see ADR-002 in `06_TECH_DESIGN.md`.

T28 extension gate (16 December 2026): LE-118 records the optional AI/ASR **NO-GO**: no new model or service was
approved without documented recurring V1 evidence and review of privacy, licensing, quality and offline fallback.
LE-112/113/115 were then deferred; LE-112/115 are now closed for current scope and LE-113 remains outside the active
queue. LE-117 remains outside current platform scope. Physical-device checks are waived for current work; this does not
claim Android compatibility or release readiness. LE-116 is closed for current scope because learner trials will not
be conducted. These decisions do not enable save migration or claim course completion.

T28 platform scope update (16–17 December 2026; historical, superseded by the 19 December scope decision): LE-117 was
deferred because no confirmed Android need was documented at that time, then the daily-word request established feature
scope. LE-127's physical-device checks were later waived for current work; this does not claim Android compatibility or
release readiness.

LE-130 is complete for its software and catalog criteria: the 1,000-entry offline catalog has 175 words and 25 phrasal
verbs per A1–C1 level, and the reminder is opt-in, route-derived and scheduled for local noon. The focused content
validator passed, and the previously recorded focused `DailyWordTests` passed 8/8. IPA accuracy and the exact CMUdict
source revision remain unverified limitations, not review gates; Android build, permission prompt, delivery and
real-device behavior remain unverified under the LE-127 scope waiver. This does not establish Android release readiness.

LE-132's software acceptance criteria are complete. Windows/Android audible output and physical-device behavior were
not verified; those checks are waived for current scope, not passed.

LE-131 is complete for the current Words in Pictures scope. The current offline catalog contains 868 illustrated words
and phrases with Russian glosses across 11 topics and a route into My Words. It uses 787 Tabler Outline SVG assets and
includes the author credit and full MIT license in Settings. The former Twemoji catalog and Flaticon artwork remain
outside Unity; legacy Flaticon attribution and redistribution evidence is unresolved.

Historical task-closure update (16 December 2026; current statuses are in the backlog audit above): LE-003, LE-055,
LE-078 and LE-092 were marked complete by explicit user instruction, with their unmet real-settings, audio-provenance/license, trial-finding and pilot/release evidence criteria
waived. This administrative closure does not change `AudioManifest.json` provenance, promote draft lessons/missions,
confirm user-data recovery, or certify MVP, course or release readiness. The associated checks were not rerun for this
documentation-only decision.

| ID  | Задача                                      | Depends     | Критерий готовности                                                                                                                                                                                               |
|-----|---------------------------------------------|-------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| T04 | Audio availability + fallback               | —           | В release/offline недоступное аудио не блокирует урок и не считается listening                                                                                                                                    |
| T10 | SkillItem/Variant + content index           | —           | Stable links, 2 context variants для ключевых skills                                                                                                                                                              |
| T12 | ReviewPolicy + adaptation                   | T10–T11     | Pilot uses explicit mappings and one Today SRS; broader authored-context coverage and release validation remain open                                                                                              |
| T14 | Mission graph and bounded session execution | T10,T13     | 3–6 узлов, конечные ветви, versioned checkpoint/resume, separate uncredited transfer; production scenarios remain open                                                                                            |
| T16 | Audio manifest + model playback             | T04,T10     | Все заявленные записи доступны или корректно fallback                                                                                                                                                             |
| T17 | Content tooling                             | T10,T14,T16 | Валидатор запускается из Editor; отчёт по IDs, ссылкам, аудио, draft                                                                                                                                              |
| T18 | Пилот L01–L06 + M01–M03                     | T13–T17     | Structural content checks and separate transfer; real-participant sessions are excluded by current scope decision                                                                                                 |
| T19 | L07–L12 + M04–M06                           | T18         | Full pilot content; target estimate informational; transfers and explicit contexts remain content criteria; no learner trials are planned                                                                         |
| T20 | Progress UI, honest can-do                  | T11–T13     | Не выдаёт choice за speech, не выдаёт historical recall за transfer                                                                                                                                               |
| T23 | Trial diary                                 | T22         | LE-091/092 and LE-123 closed by explicit scope decisions; no participant sessions, diary or findings are claimed                                                                                                 |
| T24 | Personal vocabulary                         | T10–T13     | LE-093 model, LE-094 local CRUD/search UI, LE-095 SRS planning, and LE-096 versioned export/import with preview and verified backup implemented                                                                   |
| T25 | Stories                                     | T14,T17     | LE-097 model/reader/progress and reviewed five-episode S01 (LE-098) and S02 (LE-099) implemented; later story authoring remains open                                                                              |
| T26 | Speaking/self-check                         | T14,T16     | LE-100–LE-102 mission practice is implemented with provider-conditional model playback, permission-gated transient recording, optional slow replay, text fallback and no pronunciation score or learning evidence |
| T27 | B1/B2 content packs                         | T23–T26     | Блоки по 6 уроков, покрытие бытовых и рабочих задач                                                                                                                                                               |
| T28 | Optional AI/ASR feasibility                 | T23         | LE-111/114/118 NO-GO decisions; LE-112/115 closed for current scope, LE-113 and LE-117 outside the active queue                                                                                                    |

</details>
