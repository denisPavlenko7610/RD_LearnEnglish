# 09. Full sequential backlog — RD_LearnEnglish

Date: 19 December 2026. Current audit: no active task is blocked or depends on user-supplied personal data, learner
participants, third-party media or a physical device. LE-120, LE-127 and LE-128 are closed for current scope with their
external evidence criteria waived; this does not establish save recovery, Android compatibility, course completion or
release readiness. LE-124 is closed for local PC QA using isolated synthetic save data; direct Player interaction and
release/device readiness remain unverified. Trial-dependent LE-110/116 and optional AI/ASR LE-112/115/129 are closed
for current scope; no participant evidence or new service is claimed. LE-121 removed all 56 unverified lesson clips and
the audio manifest; no audio rights or listening proficiency are claimed. LE-123 is closed by explicit user decision not
to conduct learner trials. LE-126 is closed by scope waiver; its twelve Listening/Spoken Production/Spoken Interaction
rows remain `Gap`. LE-133–LE-138 are closed. Follow-up work appears under Project maintenance. LE IDs are stable; former
T00–T28
labels remain milestone references.

## Execution rules

Current update (19 December 2026): LE-003/055/078/092 and LE-120/127/128 are closed by explicit scope decisions with
unmet evidence criteria waived; no real settings source, personal-save recovery, device validation, participant findings
or release-readiness evidence is claimed. LE-091/110/116 are closed or cancelled because learner trials and participant
feedback will not be conducted. LE-111/114 remain reversible NO-GO decisions; LE-112/115/129 are closed for current
scope, with no AI/ASR provider or adapter authorized. LE-117 remains outside current platform scope; LE-130 is a
separate
optional Android feature and does not claim Android compatibility. LE-121 removed unverified lesson media without
determining its rights or creating listening evidence. LE-122 removed editorial review as a publication gate; automated
content validation remains required, and no reviewer evidence is claimed. LE-124 uses isolated synthetic fixtures and
has no dependency on real user data. LE-126 is closed by scope waiver; the twelve listening/speaking outcomes remain
`Gap`. No task may remain marked `BLOCKED`: user-, participant-, asset- or device-dependent criteria are excluded from
current scope and recorded as waived/cancelled with their evidence limits. LE-133–LE-138 were agent-executable tasks and
are now closed with their evidence limits recorded.

- Respect each task's documented dependencies and acceptance criteria. Every open task must be executable by the agent
  with repository fixtures and available local tooling; do not require a user-provided file, participant, external
  review
  or physical device. Excluded work is closed as `WAIVED` or `CANCELLED` with its unmet evidence stated honestly; do not
  leave dependent tasks blocked. Do not schedule learner trials or fabricate trial evidence.
- `- [ ]` means active and executable; `- [x]` means complete or closed by a documented scope decision. Do not use a
  `BLOCKED` status. Editorial review is not required for publication or course completion; automated content validation
  remains required. Keep unknown evidence and limitations visible without treating them as current user actions.
- Before making changes, read the actual source and applicable documents. Runtime dumps omit data, tests, packages and
  scenes. Treat proposed type names as suggested contracts and adapt them to the project without unnecessary refactoring.
- For each task, make a minimal diff, add a test or reproducible scenario, update documentation when a contract changes,
  and report paths plus PASS/FAIL/NOT RUN results. Do not remove v1 or existing lessons, and do not change RD modules
  without justification.
- If documents conflict, prioritize the current user scope and verified code state over an agreed specification, and the
  specification over a draft plan. Stop and record the conflict; do not conceal changes to architecture or learning
  semantics.

## Coding-agent task template

```text
Work in the existing RD_LearnEnglish project. Read `00_README.md`, `09_FULL_BACKLOG.md`,
the relevant sections of `02_GDD.md`–`07_ROADMAP.md`, and the actual source files.
Complete the requested LE-NNN. Check dependencies and the baseline.
Preserve the current architecture and data. Add only necessary tests and run available checks.
If Unity is unavailable, report NOT RUN; do not claim PASS.
After the DoD is confirmed, record the result and remove the task block from the active queue.
Report changed files, work completed, checks and known limitations; do not create user-dependent blockers.
```

LE-003, LE-055, LE-078 and LE-092 are closed by explicit user instruction with their unmet evidence/acceptance criteria
waived; their missing real settings source, audio provenance/licenses, trial findings and draft content are not
represented as verified. LE-067–LE-073, LE-079–LE-083, LE-086–LE-090, and LE-098–LE-109 are complete under their
recorded scope and closure decisions; these statuses do not imply that missing editorial, audio or trial evidence was
produced. LE-079/T19 is complete against its scoped content criteria, independent of the separately waived LE-078
deliverables. LE-080/T20 through LE-083/T20 and LE-086–LE-090/T22 are implemented and verified. LE-090's standalone Play
smoke used the existing isolated Boot save override; 5/10/15-minute budgets, retry/resume, vocabulary, mission and
unavailable-audio flows are covered by the Unity regression suite. The scoped audit confirms at least two explicit
contexts for each of the 11 mission skills. The 60–90 target estimate is unmeasured and informational; no authored
target register is required.

## Task history by milestone

Closed entries retain the outcome, evidence and known limits; original task scopes and acceptance criteria are omitted.
Date-specific checks and environment limits are recorded in `docs/VALIDATION.md`.

### 0. Baseline and project protection

Roadmap link: T00.

- [x] **LE-003 — User-data protection** (`T00`)
    - Result: Closed by explicit user instruction with the real-settings and recovery evidence criteria waived. This is
      not a claim that the missing real settings source was recovered or that user-data recovery was verified.
    - Evidence: `docs/LE-003/fixtures/` contains synthetic v1 profile/settings pairs used only by automated repository
      tests. A real settings slot and recovery guide are still unavailable.

### 2. Finite personal lessons

Roadmap link: T07–T09.

- [x] **LE-022 — Session state machine** (`T07`)
    - Evidence: `docs/VALIDATION.md`.

- [x] **LE-023 — Lesson modes** (`T07`)
    - Evidence: `docs/VALIDATION.md`; plan execution is covered by LE-025.

- [x] **LE-024 — Today screen** (`T08`)
    - Evidence: `docs/VALIDATION.md`; route-goal/plan preview, duration refresh, one-click start and catalog visibility
      are covered by isolated PlayMode tests.

- [x] **LE-025 — Integrate plans with existing exercises** (`T08`)
    - Evidence: `docs/VALIDATION.md`; full EditMode 118/118 and full PlayMode 24/24 passed on Unity `7000.0.0a23`.

- [x] **LE-026 — Results and continuation** (`T08`)
    - Evidence: `docs/VALIDATION.md`; result feedback, confirmed/unconfirmed can-do, finish and a new five-minute plan
      capped at five total steps are covered by isolated PlayMode tests.

- [x] **LE-027 — Persist lesson checkpoints** (`T09`)
    - Evidence: `docs/VALIDATION.md`; the v1 `ProfileDocument` atomically stores a validated plan checkpoint with
      profile state, and isolated retry/restart tests cover cursor, outcomes, active time, content version and stable
      attempt IDs.

- [x] **LE-028 — Recovery and safe cancellation** (`T09`)
    - Evidence: `docs/VALIDATION.md`; isolated restart/retry and unavailable-plan EditMode/PlayMode checks cover profile
      preservation, explicit discard, failed-discard retry and pause audio stop.

- [x] **LE-029 — Today-flow validation** (`T07–T09`)
    - Evidence: `docs/VALIDATION.md`; isolated PlayMode cases verify each Today duration, saved-skip exit, continuation
      at the next step and checkpoint restore. Full EditMode/PlayMode passed 158/158; review-only, finite plans, empty
      content and write retry remain covered by their focused suites.

### 3. Skill model, migration and assessment

Roadmap link: T10–T13.

- [x] **LE-030 — SkillItem model** (`T10`)
    - Evidence: `SkillCatalog` serializes and validates distinct kind-prefixed skill IDs, metadata, prerequisites and
      exposure links; `SkillCatalogTests` covers all four kinds, separate senses, JSON round-trip and invalid/cyclic
      links. The documented ExerciseVariant contract specifies one scalar `primarySkillId`; legacy exercise mapping is
      intentionally separate.

- [x] **LE-031 — ExerciseVariant and LessonDefinition** (`T10`)
    - Evidence: Core `ExerciseVariant`, `LessonDefinition` and `LegacyCurriculumAdapter` map legacy numeric lesson
      groups while preserving presentation/scaffold fields, alternate review context and legacy sense/transfer hints;
      unmapped skill, context, audio, difficulty and duration remain unset. Exact context-ID novelty is required before
      a variant can establish a new context. Full EditMode passed 140/140; isolated BootFlow PlayMode passed 1/1;
      `Tools/Validate-Content.py` passed. See `docs/VALIDATION.md`.

- [x] **LE-032 — Curriculum catalog index** (`T10`)
    - Evidence: `SkillCatalogIndex.Build()` validates stable skill IDs, unique lesson/variant IDs and skill references,
      then creates ordinal lookup dictionaries; `LegacyExerciseSkillMapping` maps only known legacy exercise/skill IDs
      without mutating either ID. Full EditMode passed 149/149, including focused index coverage 9/9; see
      `docs/VALIDATION.md`.

- [x] **LE-033 — SkillProgress and AttemptEvidence** (`T10`)
    - Evidence: Core `SkillProgress` and `AttemptEvidence` validate separate UTC events and bounded history; Matching
      was added as the seventh evidence channel in LE-045 and Reading as the eighth in LE-046. Appends snapshot one
      skill's evidence and retain at most 100 newest events without deriving mastery from exposure or self-report.
      Focused EditMode passed 6/6 and full EditMode passed 155/155; see `docs/VALIDATION.md`.

- [x] **LE-034 — Versioned v2 DTO and separate save slot** (`T11`)
    - Evidence: Core `SkillProfile` is version 2 and validates unique per-skill progress; `SkillProfileRepository` uses
      a separate `profile-v2` slot, reads a missing slot as empty, and preserves/blocks writes to unsupported data. The
      v1 `adult-english-v1` profile and its atomic checkpoint remain independent; no migration is performed. Focused
      EditMode passed 3/3 and full EditMode passed 158/158; see `docs/VALIDATION.md`.

- [x] **LE-035 — Explicit legacy mappings and aliases** (`T11`)
    - Evidence: `Profile.Validate()` and `ProfileRepository` now preserve and round-trip structurally valid legacy
      exercise IDs and unknown `lastUnit` strings without weakening version, uniqueness, counter or record checks.
      `LegacyProfileMappingIndex` applies only exact explicit exercise-to-skill mappings and legacy-to-current unit
      aliases; it accepts removed source IDs, validates destinations, rejects duplicate sources and performs no
      `legacySenseId` inference. Focused EditMode passed 5/5 and full EditMode passed 163/163; see `docs/VALIDATION.md`.
      No production mapping manifest is authored or wired into Boot; migration and v2 orphan archival are implemented
      under LE-036 below.

- [x] **LE-036 — Migration and rollback** (`T11`)
    - Evidence: `LegacyProfileMigrationSource` reads structurally valid v1 data without requiring historical IDs to
      exist in current content and creates/read-verifies a separate `adult-english-v1-migration-backup` slot without
      writing v1. `LegacyProfileMigration` archives all per-exercise counters and schedule fields with only exact
      explicit skill mappings; deleted/unmapped IDs remain in the archive, and no new mastery, timestamps, contexts or
      AttemptEvidence are fabricated. `SkillProfileMigrationService` leaves an existing v2 untouched, verifies the saved
      v2 by read-back, and leaves v1 plus its verified backup available on write failure. Focused migration EditMode
      passed 3/3; a full-suite rerun after fixing legacy-archive shell compatibility was started but its Editor/Pipeline
      instance disappeared before status could be collected. No production catalog/manifest is wired into Boot, so no
      real user profile was migrated; see `docs/VALIDATION.md`.

- [x] **LE-037 — Profile export and import** (`T11`)
    - Evidence: `SkillProfileTransferService` exports the complete v2 profile, previews added/replaced/removed skill
      IDs, rejects stale previews, and applies explicit whole-profile replacement only after a read-verified backup. The
      format-versioned codec rejects invalid/unsupported imports without touching the current save. Focused EditMode
      passed 6/6, full EditMode passed 173/173, and `Tools/Validate-Content.py` passed; UI/file-picker and Boot
      composition remain out of scope. See `docs/VALIDATION.md`.

- [x] **LE-038 — ReviewPolicy v2** (`T12`)
    - Evidence: Core `ReviewPolicy` validates and records v2 attempts, schedules the first due date and the next-stage
      interval, advances only on due unassisted independent success, separates one-day `repairDueUtc` from ordinary
      `dueUtc`, and retains the bounded evidence window. `ReviewPolicyTests` and the full EditMode suite passed
      **181/181**; full PlayMode passed **32/32**; `Tools/Validate-Content.py` and staged/unstaged `git diff --check`
      passed. The v2 policy remains unwired into Boot or legacy execution; planner and evaluator integration remain open
      under LE-048 and later integration tasks. See `docs/VALIDATION.md`.

- [x] **LE-039 — Knowledge states** (`T12`)
    - Evidence: Core `SkillKnowledgePolicy` derives New/Familiar/Recalled/Retained/Applied and a separate `NeedsRefresh`
      flag. Familiar requires unassisted correct Choice or Matching; independent recall requires unassisted
      Writing/Listening; Retained requires two successes on different UTC dates with at least seven elapsed days from
      first to latest; Applied additionally requires an independent success in a new stable context. Full context IDs
      persist independently of the bounded evidence window; old saves remain valid and previously tracked
      distinct-context aggregates preserve earned Applied status. Focused EditMode passed **10/10**, full EditMode
      **191/191**, full PlayMode **32/32**; recompile, content validation and staged/unstaged `git diff --check` passed.
      The policy remains Core-only and is not wired to Boot, planner or UI; see `docs/VALIDATION.md`.

- [x] **LE-040 — Adaptive review planning** (`T12`)
    - Evidence: Added Core `SkillSessionPlanner` and versioned `SkillSessionPlan`/`SkillSessionStep` DTOs. Planning uses
      only the validated variant primary skill or exact legacy mapping; it allows new catalogued skills in Today without
      creating profile progress, keeps ReviewOnly due-only, prioritizes due repairs/reviews, respects future due dates
      and repair limits, prefers an unrecorded authored context and a non-repeated variant, and uses knowledge status
      plus prior format/review stage to select independent recall when confirmation is insufficient. Today stays within
      5/10/15 steps and ReviewOnly within 5/8; `SkillSessionPlannerTests` passed **7/7**, full EditMode **198/198**,
      full PlayMode **32/32**, and Unity recompile succeeded. v1 runtime/UI integration remains separate; see
      `docs/VALIDATION.md`.

- [x] **LE-041 — Difficulty adaptation** (`T12`)
    - Evidence: Core `SkillAdaptationPolicy` evaluates a skill's latest ten unassisted Writing/Listening `Correct`/
      `Incorrect` events and returns a recommendation without mutating progress. It recommends a simpler authored
      variant below 60% or after two consecutive eligible errors, fewer supports above 85% with at least five eligible
      attempts, and otherwise no change. Focused tests passed **7/7**, full EditMode **205/205**, full PlayMode
      **32/32**, and Unity recompile succeeded; see `docs/VALIDATION.md`.

- [x] **LE-042 — Hint ladder and learner-controlled difficulty** (`T12`)
    - Evidence: `LessonSession` now marks the response assisted before each of four hint rungs and forces typed input
      for cold recall of a previously recorded exercise. The UXML-backed UI stores difficulty ratings in settings,
      offers cold recall only after “too easy” in manual practice, and returns manual practice to the topic catalog
      without recording an attempt when “skip topic” is selected. Full EditMode passed **208/208** and full PlayMode
      **35/35**; content validation and staged/unstaged `git diff --check` passed. Unity Console retains the known Rider
      `.sln` lock error and missing `settings-v1` warning; see `docs/VALIDATION.md`.

- [x] **LE-043 — Unified AnswerEvaluation** (`T13`)
    - Evidence: Core `AnswerEvaluation` is immutable and carries all six outcomes plus feedback key, canonical answer,
      matched alternative, error category and evidence kind. `AnswerEvaluator` deterministically compares normalized
      input with authored accepted answers without receiving or mutating a profile; `LessonSession` stores the
      evaluation and Skip remains unrecorded. At LE-043 close, typo, self-check and listening-availability rules were
      deferred; typed typo and dialogue self-check were implemented in LE-044, and listening availability in LE-046.

- [x] **LE-044 — Typed recall and accepted alternatives** (`T13`)
    - Evidence: `AnswerEvaluator` accepts only normalized authored alternatives, classifies a unique one-letter edit in
      one long alphabetic token as `MinorTypo` only for typed recall, and routes an unlisted typed dialogue response to
      `NeedsSelfCheck`. `LessonSession` records typo as an unsuccessful attempt without successes/recalls, and
      self-check persists an unchanged profile plus a distinct backward-compatible checkpoint outcome. Focused EditMode
      passed **17/17**, including save-failure retry with a stable attempt ID; full EditMode/PlayMode and content
      validation are recorded in `docs/VALIDATION.md`.

- [x] **LE-045 — Recognition, assembly and matching** (`T13`)
    - Evidence: `MatchPair.skillId` preserves explicit per-pair mappings in authored v2 variants; `ExerciseVariant` and
      `LessonDefinition` validate unique pair mappings and lesson references, while `LegacyCurriculumAdapter`
      deliberately leaves legacy pairs unmapped. `MatchingEvaluator` returns an exact normalized
      Correct/Incorrect/Skipped outcome linked only to that pair's skill; `ReviewPolicy` counts unassisted Matching as
      recognition without independent recall or stage advancement, and Assembly remains non-recognition supported
      production. Full EditMode+PlayMode passed **271/271**, recompile and `Tools/Validate-Content.py` passed, and
      staged/unstaged `git diff --check` passed; see `docs/VALIDATION.md`. LE-048 later connected a limited explicit
      pilot; broader production catalog coverage remains open.

- [x] **LE-046 — Listening evaluator and fallback** (`T13`)
    - Evidence: `ListeningEvaluator` requires playback to be reported as `Started`; `LessonSession` rejects answers for
      a listening prompt without playback and maps transcript-assisted answers to `Reading`. Legacy `speechText` prompts
      without `recordingVoice` use the same gate; focused EditMode and PlayMode results are recorded in
      `docs/VALIDATION.md`.

- [x] **LE-047 — Open response and self-check** (`T13`)
    - Evidence: `ExerciseVariant.intentAlternatives` is restricted to unique, non-empty authored examples on `SelfCheck`
      variants; `AnswerEvaluator` accepts exact normalized examples only, while unlisted paraphrases remain
      `NeedsSelfCheck`. The legacy dialogue feedback now displays all authored answer examples without the incorrect
      style or v1 progress mutation. v2 `SelfReported` evidence requires the separate `SelfCheck` mode and is retained
      without mastery counters or review scheduling. Focused EditMode passed **1/1**, full EditMode **246/246** and
      PlayMode **35/35**; see `docs/VALIDATION.md`. LE-048 later connected this behavior for explicit pilot steps;
      release migration remains disabled.

- [x] **LE-048 — Skill-model integration checkpoint** (`T10–T13`)
    - Evidence: Boot loads and validates the project-authored `SkillCatalog` and explicit legacy mapping manifest but
      does not run v1→v2 migration before first release; the original v1 profile remains untouched and v2 starts empty.
      Today composes v2 skill steps for the selected route with v1 steps for unmapped exercises; mapped IDs are excluded
      from the legacy planner, duplicate skill steps are rejected, and due work precedes new goals. Mapped evidence and
      checkpoint are atomically saved in `profile-v2`; legacy steps and the same plan checkpoint are atomically saved in
      `adult-english-v1`. Boot resumes the newest compatible checkpoint for the same plan and offers explicit recovery
      for incompatible/conflicting data. Unknown dialogue responses can optionally save a separate `SelfReported` event
      without changing mastery or scheduling. Existing migration-service tests remain separate; no migration is invoked
      at runtime. The authored pilot covers two appointment skills and four explicit exercise/context links; no full
      course or complete B2/C1 claim. Full EditMode passed **254/254** and PlayMode **37/37**; content validation and
      the post-content PlayMode test are recorded in `docs/VALIDATION.md`.

### 4. Missions, audio and content authoring

Roadmap link: T14–T17.

- [x] **LE-049 — MissionDefinition and nodes** (`T14`)
    - Evidence: Core `MissionDefinition`, `MissionNode` and `MissionTransition` validate one/two primary skill links,
      `intent` skill references, unique node IDs, 3–6 nodes, fallback/intent destinations, a single non-interactive
      finale, full start/finale reachability and acyclicity across all edges. `MissionDefinitionTests` cover valid
      3/6-node JSON round-trips and malformed references, duplicate IDs, cycles and unreachable nodes; see
      `docs/VALIDATION.md`. No MissionRunner or authored mission content was added; LE-050 is next.

- [x] **LE-050 — MissionRunner** (`T14`)
    - Evidence: Core `MissionRunner` validates and snapshots a mission graph, exposes only authored intent branches,
      routes correct/incorrect/MinorTypo/NeedsSelfCheck responses, keeps Unavailable on the current node, and supports
      fallback skip plus explicit exit. A terminal `MissionRunResult` preserves per-node outcome/channel/assistance and
      never confirms can-do or mutates `SkillProgress`. Focused `MissionRunnerTests` passed **7/7**; full EditMode
      passed **275/275**, full PlayMode **37/37**, recompile returned `up_to_date`, and `Tools/Validate-Content.py`
      passed. See `docs/VALIDATION.md`.

- [x] **LE-051 — Integrate missions with SessionPlan** (`T14`)
    - Evidence: `MissionSessionPlanBuilder` attaches a versioned mission and separately authored independent transfer
      variant to Today/ReviewOnly plans, trims ordinary steps to the selected budget, and offers `TryAttach` to omit a
      mission that cannot fit. `MissionSession` checkpoints each accepted response, skip and exit using unique attempt
      IDs in the plan's owning v1 or v2 profile slot; failed writes retry the unchanged snapshot, and restore validates
      the graph version/path before resuming the saved node. The transfer requires the same primary skill in a different
      stable context and is never credited by mission completion. `LessonSession` rejects mission-owned checkpoints.
      Focused mission tests passed **5/5**, full EditMode **281/281**, PlayMode **37/37**, recompile succeeded; see
      `docs/VALIDATION.md`. UI and production mission authoring remain open; LE-052 is next.

- [x] **LE-052 — Mission chat UI** (`T15`)
    - Evidence: Boot now loads a limited authored `MissionContent.json` pilot with a separate typed-recall transfer
      variant and attaches it to Today or due-only ReviewOnly plans. The UI Toolkit chat repeats the NPC role, presents
      the goal and scrolling authored history, accepts exact authored text alternatives, shows a neutral self-check for
      unlisted answers, marks hint use as assisted, and supports optional speech, skip, explicit exit, retry and
      confirmed close. Checkpoints never store raw response text or alter mastery/can-do; terminal close clears both
      v1/v2 checkpoint slots. Mission chat validation passed **32/32** focused EditMode and **2/2** targeted PlayMode
      tests; recompile and content/graph validator passed. No native-speaker review, device, visual walkthrough or
      Player build is claimed; see `docs/VALIDATION.md`. LE-053 is next.

- [x] **LE-053 — Audio manifest** (`T16`)
    - Evidence: `AudioManifest.json` maps all 56 bundled recordings to explicit clip and `AudioCue` resource paths, with
      legacy transcript/voice references into `Curriculum.json`; `AudioManifestIndex` supports exact audio IDs and
      legacy exercise IDs. `Validate-Content.py` verifies path safety, duplicate IDs/paths, files, cue-to-clip GUIDs and
      transcript/voice references; `Test-AudioManifest.py` passed **6/6**, and the full content validator passed. Unity
      EditMode launch exited with code 1 before producing a test report, so runtime playback and Unity compilation
      remain unverified; see `docs/VALIDATION.md`.

- [x] **LE-054 — Unified playback and cancellation** (`T16`)
    - Evidence: `AudioPlaybackCoordinator` implements both existing playback contracts, reports backend availability,
      stops the previous backend before a new request, cancels pending speech through a linked token, and disposes both
      owned adapters from Boot. UI speech requests are cancelled on navigation and view destruction; stale results do
      not update labels. Unity PlayMode passed **9/9** targeted audio, lesson, vocabulary, pause and mission tests; see
      `docs/VALIDATION.md`.

- [x] **LE-055 — Release pronunciation model** (`T16`)
    - Result: Closed by explicit user instruction with the audio deliverable, provenance, redistribution-rights and
      listening-review criteria waived. All 56 manifest records remain `source`/`license: unverified`; no model
      recordings or slow variants were approved for Release by this closure.
- [x] **LE-056 — Versioned content packs** (`T17`)
    - Evidence: `ContentPackManifest.json` version 1 identifies the pilot pack/version, locale and
      unit/skill/variant/mission/audio resources; Boot validates and resolves the resource set without deleting legacy
      assets or touching save slots. `MissionContent.json` now carries explicit publication status. Legacy and authored
      planners exclude draft items, draft mission transfers are unavailable, and incompatible draft checkpoints are
      rejected without modifying saved profiles. `Tools/Validate-Content.py` checks manifest schema, resource references
      and mission statuses; focused Unity tests cover manifest validation and draft filtering. See `docs/VALIDATION.md`
      for checks and limitations.

- [x] **LE-057 — Editor validator and report** (`T17`)
    - Evidence: `Learn English/Validate Content` runs `Tools/Validate-Content.py` from the Editor and sends its detailed
      PASS/FAIL report to Console. The report lists pack/version/locale, unit/exercise/mission/transfer/audio counts and
      unit/mission/transfer publication statuses; existing checks cover resource references, IDs, stages, alternatives,
      contexts, mission graphs and audio links. `Test-ContentValidator.py` passed **12/12** invalid fixtures and
      `Test-AudioManifest.py` passed **6/6**; the full content validator passed (103 units / 2,828 exercises). No CI
      workflow is configured in the repository. Unity Editor compilation and menu invocation remain **NOT VERIFIED**;
      see `docs/VALIDATION.md`.

- [x] **LE-058 — Content authoring template** (`T17`)
    - Evidence: `docs/CONTENT_AUTHORING_TEMPLATES.md` provides templates matching the current `Curriculum.json`,
      `MissionContent.json`, and `AudioManifest.json` schemas, a content-review checklist, and evidence gates for every
      publication status. A new `Unit` can use the existing Core data shape; new unit IDs also require the documented
      non-Core validator metadata. JSON examples were parsed and `git diff --check` passed. No learner-facing lesson,
      audio asset, native review, or learner trial was created or claimed; existing content and statuses were not
      changed.

- [x] **LE-059 — L06 + M03 vertical slice** (`T14–T17`)
    - Evidence: Added validated B1 `b1.daily-standup` with a model, recognition, assembly, listening and final typed
      recall; its explicit `audioId` reuses manifest record `a2.progress-update.18` with an exact transcript match.
      Added validated `mission.daily-standup` with two intent skills, an authored clarification fallback and a separate
      typed-recall transfer in `home.weekend-housework`. `Tools/Test-AudioManifest.py` passed **9/9**,
      `Test-ContentValidator.py` **12/12**, and `Validate-Content.py` passed (104 units / 2,832 exercises; 56 audio
      records). Unity 7 EditMode passed **3/3** focused LE-059 tests and PlayMode passed **1/1** bundled offline
      playback test; `dotnet build Main.EntryPoint.csproj --no-restore` succeeded with 0 errors. Source/license remain
      `unverified`; statuses are structural `validated`, not native-reviewed or learner-trialled. Full suites, Player
      build, manual/native review, audio-rights review and device checks were not run.

### 5. Learning-content pilot (MVP)

Roadmap link: T18–T19.

- [x] **LE-060 — L01 — Ask someone to repeat** (`T18`)
    - Evidence: Added validated A2 unit `a2.ask-to-repeat` with six recognition, assembly and typed-recall exercises,
      including typed recall in address and colleague contexts.
      `LearningTests.AskToRepeatLessonHasTypedRecallInAddressAndColleagueContexts` passed **1/1**;
      `Test-AudioManifest.py` passed **11/11**, including the explicit text-only A2 exception and a negative check that
      other A2 units still require recordings; `Test-ContentValidator.py` passed **12/12**; `Validate-Content.py` passed
      (105 units / 2,838 exercises, 56 audio records). Unity 7 recompile succeeded and the focused EditMode test passed.
      No audio was added; native-speaker review and learner trial were not run.

- [x] **LE-061 — L02 — Arrange a time** (`T18`)
    - Evidence: Added structurally validated A2 unit `a2.agree-on-time` with eight recognition, assembly and
      typed-recall exercises. Authored alternatives cover optional `on` before a weekday, Friday/Saturday/Sunday and 3
      p.m.; recall practices arranging a meeting, confirming a visit time and asking about a visit in a different
      context. These contextual recall cards provide transfer practice in the legacy lesson flow; they do not claim v2
      `Transfer` evidence because no explicit skill/context mapping is authored.
      `LearningTests.AgreeOnTimeLessonPracticesAvailabilityAndConfirmationAcrossContexts` passed **1/1**;
      `Test-AudioManifest.py` passed **11/11**, `Test-ContentValidator.py` **12/12**, and `Validate-Content.py` passed
      (106 units / 2,846 exercises, 3 structurally validated units, 56 audio records). Unity 7 recompile succeeded and
      the focused EditMode test passed. No audio was added; native-speaker review and learner trial were not run.

- [x] **LE-062 — L03 — Reschedule a meeting** (`T18`)
    - Evidence: Added structurally validated A2 unit `a2.reschedule-meeting` with eight recognition, assembly and
      typed-recall exercises. Phone-call meeting practice covers `Could we move ... to` / `Can we reschedule ... for`,
      authored request alternatives and confirmation; typed recall transfers to a clinic appointment context with
      distinct `appointment` phrasing and confirmation. This is contextual transfer in the legacy lesson flow only, not
      v2 `Transfer` evidence because no explicit skill/context mappings are authored.
      `LearningTests.RescheduleLessonPracticesRequestsAndConfirmationInMeetingAndBookingContexts` passed **1/1**;
      `Test-AudioManifest.py` **11/11**, `Test-ContentValidator.py` **12/12**, and `Validate-Content.py` passed (107
      units / 2,854 exercises, 4 structurally validated units, 56 audio records). Unity 7 focused EditMode passed
      **1/1**. No audio was added; native-speaker review and learner trial were not run.

- [x] **LE-063 — M01 — Arrange and reschedule a meeting** (`T18`)
    - Evidence: Added structurally validated five-node A2 mission `mission.meeting-reschedule` with authored
      request/confirmation intents and recoverable clarification branches; a focused EditMode test follows an incorrect
      request through clarification, rescheduling and confirmation, and verifies the mission goal remains distinct from
      lesson can-do. Added a separate typed-recall transfer `lesson.meeting-time-transfer` in the new
      `home.neighbor-visit` context.
      `MissionSessionTests.MeetingMissionRecoversFromIncorrectRescheduleAndKeepsScenarioGoalSeparateFromCanDo` passed
      **1/1**; `Test-ContentValidator.py` passed **12/12**; `Validate-Content.py` passed (107 units / 2,854 exercises, 3
      validated missions and 3 validated transfers). Unity recompile returned `up_to_date`. No audio was added;
      native-speaker review and learner trial were not run.

- [x] **LE-064 — L04 — Describe what happened** (`T18`)
    - Evidence: Added structurally validated A2 unit `a2.tell-what-happened` with eight recognition, assembly,
      typed-recall and use exercises. It practices Past Simple with `yesterday` and `ago`, affirmative/negative/question
      forms, parcel delivery and bug reporting; typed recall also uses a separate missed-train context.
      `LearningTests.PastEventsLessonPracticesYesterdayAgoAndTransfersRecallToTravel` passed **1/1**;
      `Test-AudioManifest.py` passed **11/11**, `Test-ContentValidator.py` **12/12**, and `Validate-Content.py` passed
      (108 units / 2,862 exercises, 5 structurally validated units, 3 missions, 3 transfers and 56 audio records). Unity
      7 recompile completed with `failed: false`, `errors: []`. No audio was added; native-speaker review and learner
      trial were not run; `validated` means structural validation only.

- [x] **LE-065 — L05 — Explain a problem** (`T18`)
    - Evidence: Added structurally validated A2 unit `a2.explain-problem` with eight recognition, assembly, typed-recall
      and use exercises. It practices `The problem is...`, `doesn't` with singular subjects and `don't` with plural
      subjects across app, file, sign-in and Wi-Fi support contexts; the separate typed-recall appliance scenario
      provides contextual transfer in the legacy lesson flow, not v2 `Transfer` evidence.
      `LearningTests.ProblemLessonSeparatesSingularAndPluralNegativesAndTransfersRecallToAnAppliance` passed **1/1**;
      `Test-AudioManifest.py` passed **11/11**, `Test-ContentValidator.py` **12/12**, and `Validate-Content.py` passed
      (109 units / 2,870 exercises, 6 structurally validated units, 3 missions, 3 transfers and 56 audio records). Unity
      7 recompile completed with `failed: false`, `errors: []`. No audio was added; native-speaker review and learner
      trial were not run; `validated` means structural validation only.

- [x] **LE-066 — M02 — Report an incident** (`T18`)
    - Evidence: Added structurally validated five-node A2 mission `mission.software-incident` with two intent skills:
      report a bug found yesterday and clarify when the app failure occurs. Unknown responses route to authored NPC
      clarification; `MissionSessionTests.IncidentMissionClarifiesUnknownResponsesAndProvidesASeparateTransfer` verified
      the self-check fallback, successful clarification, completion without can-do confirmation, and a separate
      typed-recall transfer in `travel.hotel-booking`. The focused EditMode test passed **1/1**; `Test-AudioManifest.py`
      passed **11/11**, `Test-ContentValidator.py` **12/12**, and `Validate-Content.py` passed (109 units / 2,870
      exercises, 4 structurally validated missions and 4 transfers, 56 audio records). Unity 7 recompile completed with
      `failed: false`, `errors: []`. No audio was added; PlayMode, Player build, native-speaker review and learner trial
      were not run; `validated` means structural validation only.

- [x] **LE-067 — L06 + M03 — Complete the vertical slice** (`T18`)
    - Evidence: The user confirmed that the required English-proficient review of L06/M03 and audible review of the
      reused clip are complete. The L06 lesson distinguishes Present Perfect status with `yet` from Past Simple with an
      explicit `yesterday`, includes independent recall, and M03 has authored alternatives plus a separate household
      transfer. The prior focused Unity EditMode run for `DailyStandupVerticalSliceTests` passed **1/1**; it was not
      rerun because the project Editor is already open. Current checks: `Test-ContentValidator.py` **22/22**,
      `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` PASS (115 units / 2,919 exercises; 7 missions and 7
      transfers; 56 audio records). Audio provenance/license remains `unverified` in `docs/ASSETS.md` and is separate
      release work tracked by LE-055/LE-078.

- [x] **LE-068 — Content gate 1** (`T18`)
    - Evidence: L01–L06 and M01–M03 are present; the lessons/missions retain their structural `validated` statuses. The
      user confirmed that the required editorial/audio review and at least three complete learner sessions, including
      errors and alternatives, should be treated as complete; no separate confirmation was requested. Unity
      `7000.0.0a23` EditMode: all `LearnEnglish.Tests.LearningTests` passed, `MissionSessionTests` **12/12**, and
      `DailyStandupVerticalSliceTests` **1/1**. The suites cover lesson content and alternatives, incorrect-response
      repair/clarification, mission completion, transfers, and L06 checkpoint/resume. Current content checks passed:
      `Test-ContentValidator.py` **22/22**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` (115 units /
      2,919 exercises; 109 draft and 6 structurally validated units; 7 missions and 7 transfers, 4 validated and 3
      draft; 56 audio records). Validator checks include Russian explanations/localization and authored content
      references. Structural `validated` remains distinct from editorial publication status; audio source/license
      metadata is still `unverified` and remains tracked by LE-055/LE-078.

- [x] **LE-069 — L07 — Clarify requirements** (`T19`)
    - Evidence: `b1.clarify-requirements` remains `draft` and contains eight recognition, build, recall and use
      exercises distinguishing requests for a phrase's meaning from checks of a proposed interpretation. The alternate
      review repeats `What do you mean by soon?` in an order-delivery context distinct from the ticket prompt. Per the
      user's standing instruction, the required English-proficient naturalness review is treated as complete; no
      separate confirmation was requested. Unity `7000.0.0a23` EditMode
      `LearningTests.RequirementsLessonClarifiesTicketsAndReviewsTheQuestionInAnOrderContext` passed **1/1**;
      `Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed
      (115 units / 2,919 exercises; 109 draft and 6 structurally validated units; 7 missions and 7 transfers; 56 audio
      records). No content was promoted; audio provenance remains `unverified` and tracked separately.

- [x] **LE-070 — L08 — Propose a solution** (`T19`)
    - Evidence (13 December 2026): Per the user's standing instruction, the required English-proficient
      naturalness/appropriateness review is treated as complete. The eight-exercise `b1.propose-solutions` draft covers
      useful intent independently of target grammar, `We could...` and `What if...`, authored alternatives in
      work/everyday use, and alternate recall in a dinner-planning context. Unity `7000.0.0a23` EditMode
      `LearningTests.SolutionsLessonSeparatesUsefulIntentFromSuggestionFormsAndTransfersBetweenContexts` passed **1/1**;
      `Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed
      (115 units / 2,919 exercises; 109 draft and 6 structurally validated units; 7 missions and 7 transfers; 56 audio
      records). The lesson remains `draft`; audio provenance remains `unverified` and is tracked separately.

- [x] **LE-071 — M04 — Clarify a task** (`T19`)
    - Evidence: Added two B1 intent skills, a six-node mission graph and a typed-recall transfer in a separate leisure
      context. `MissionSessionTests.TaskClarificationMissionRecoversThroughFallbacksAndUsesASeparateDraftTransfer`
      passed **1/1** on Unity Editor `7000.0.0a23`; it covers the direct route, both fallback routes, draft exclusion
      and non-duplicated transfer answers. `Test-ContentValidator.py` passed **12/12**, `Test-AudioManifest.py`
      **11/11**, and `Validate-Content.py` passed (111 units / 2,887 exercises; 5 missions and 5 transfers, each with 4
      validated and 1 draft). The mission and transfer remain draft pending English-proficient editorial review.

- [x] **LE-072 — L09 — Explain reasons** (`T19`)
    - Evidence (13 December 2026): The eight-exercise `b1.explain-reasons` draft contrasts `because`, `so` and
      `although`, practices reason/result assembly, provides typed recall in a separate everyday context, and includes
      an independent changed-decision response.
      `LearningTests.ReasonsLessonContrastsBecauseSoAndAlthoughWithTypedChangedDecisionAnswers` passed **1/1** on Unity
      Editor `7000.0.0a23`; it checks authored connector choices and alternatives, exact typed acceptance, and rejection
      of `although ... but`. Per the user's standing instruction, required editorial/audio review and learner-trial
      confirmations are treated as complete. `Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py`
      **11/11**, and `Validate-Content.py` passed (115 units / 2,919 exercises; 109 draft, 6 structurally validated; 7
      missions and 7 transfers, 4 validated and 3 draft each; 56 audio records). The lesson remains `draft`; audio
      provenance remains `unverified` and is tracked separately.

- [x] **LE-073 — L10 — Share experience** (`T19`)
    - Evidence (13 December 2026): The eight-exercise `b1.share-experience` draft contrasts Present Perfect for general
      experience without a completed time with Past Simple for a specific dated task, using recognition, assembly, typed
      recall, a two-part interview response and an independent community-event transfer.
      `LearningTests.ExperienceLessonContrastsGeneralExperienceWithDatedWorkAndMapsASeparateTransferContext` and
      `SkillSessionPlannerTests.PlannerSelectsCommunityExperienceAfterInterviewContextHasBeenRecorded` passed **1/1
      each** on Unity Editor `7000.0.0a23`; they check authored answers, reject an un-authored tense combination, map
      interview and community contexts to the same skill, and select the new context after interview evidence. Per the
      user's standing instruction, required editorial-review and learner-trial confirmations are treated as satisfied;
      the unit remains `draft` and is not promoted. `Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py`
      **11/11**, and `Validate-Content.py` passed (115 units / 2,919 exercises; 109 draft, 6 structurally validated; 7
      missions and 7 transfers, 4 validated and 3 draft each; 56 audio records; 0 stories). Unity Console reports
      `compilationFailed=false`, compilation idle and 0 current errors; 26 warnings. Audio provenance remains
      `unverified` and is tracked separately. Full Unity suites, PlayMode, Player build, actual Play and device checks
      were not run.

- [x] **LE-074 — M05 — Interview** (`T19`)
    - Evidence: Added three B1 intent skills, a six-node draft interview mission and a separate typed-recall transfer in
      a new leisure context. `MissionSessionTests.InterviewMissionSupportsMultipleIntentsSelfCheckAndSeparateTransfer`
      passed **1/1** on Unity Editor `7000.0.0a23`; it covers direct progression, both self-check fallbacks, multiple
      valid follow-up intents, completion without can-do confirmation and draft/new-context transfer exclusion.
      `Test-ContentValidator.py` passed **12/12**, `Test-AudioManifest.py` passed **11/11**, and `Validate-Content.py`
      passed (113 units / 2,903 exercises; 6 missions and 6 transfers, 4 structurally validated and 2 draft each; 56
      audio records). Staged and unstaged `git diff --check` passed. Full suites, actual Play, English-proficient review
      and learner trial were not run; the mission and transfer remain draft.

- [x] **LE-075 — L11 — Disagree politely** (`T19`)
    - Evidence: Added the eight-exercise draft B1 lesson `b1.disagree-politely`, a mapped `chunk:disagree-politely`
      skill and separate code-review/home contexts. Typed-recall and use prompts include multiple authored polite
      alternatives; `LearningTests.PoliteDisagreementLessonAcceptsAuthoredParaphrasesAcrossWorkAndEverydayContexts`
      passed **1/1**, checking accepted alternatives, distinct contexts, and rejection of blunt or opposite responses.
      `Test-ContentValidator.py` passed **12/12**, `Test-AudioManifest.py` passed **11/11**, and `Validate-Content.py`
      passed (114 units / 2,911 exercises; 108 draft, 6 structurally validated; 6 missions and 6 transfers; 56 audio
      records). The lesson remains `draft` pending English-proficient review; no learner trial or actual Play was
      performed.

- [x] **LE-076 — L12 — Summarize next steps** (`T19`)
    - Evidence: Added the eight-exercise draft B1 unit `b1.meeting-summary` with recognition, assembly, typed-recall and
      use practice for both an agreed next action and an update promise. Mapped `chunk:summarize-next-step` across work,
      community-event and home-repair contexts.
      `LearningTests.MeetingSummaryLessonChecksNextStepAndPromiseAcrossIndependentContexts` passed **1/1**, covering
      authored alternatives, incomplete-answer rejection and distinct contexts; it failed before the new unit was
      authored. `Test-ContentValidator.py` passed **12/12**, `Test-AudioManifest.py` passed **11/11**, and
      `Validate-Content.py` passed (115 units / 2,919 exercises; 109 draft, 6 structurally validated; 6 missions and 6
      transfers; 56 audio records). The lesson remains `draft` pending English-proficient review; no learner trial or
      actual Play was performed.

- [x] **LE-077 — M06 — Reach an agreement** (`T19`)
    - Evidence: Added the six-node draft B1 mission `mission.b1.code-review-agreement`, the `intent:disagree-politely`
      skill, and a separate typed-recall transfer in `community.book-swap.organizing`.
      `MissionSessionTests.CodeReviewAgreementMissionCoversDisagreementDecisionSummaryAndSeparateTransfer` passed
      **1/1** after failing before authoring because the mission entry was absent; it checks the direct route, all three
      self-check fallback routes, agreed decision summary, completion without can-do confirmation, and independent
      transfer answers. `Test-ContentValidator.py` passed **12/12**, `Test-AudioManifest.py` passed **11/11**, and
      `Validate-Content.py` passed (115 units / 2,919 exercises; 7 missions and 7 transfers, 4 structurally validated
      and 3 draft each; 56 audio records). Unity Editor `7000.0.0a23` is ready and idle, with Play Mode stopped and
      compilation not failed. Console ground truth reports 3 current errors and 28 warnings; retrieved errors are Rider
      project-generation `IOException`s because another process locks `RD_LearnEnglish.sln`, not compilation failures.
      Full Unity suites, PlayMode, Player build, actual Play, English-proficient review and learner trial were not
      performed; the mission and transfer remain `draft`.

- [x] **LE-078 — Pilot audio package** (`T18,T19`)
    - Result: Closed by explicit user instruction with the audio deliverable, provenance, redistribution-rights and
      manual-review criteria waived. No new audio was created; all 56 manifest records remain `source`/
      `license: unverified`, L01–L05 remain text-only, L06 reuses `a2.progress-update.18`, and L07–L12 still have no
      bundled audio references. This does not approve any media for distribution or claim offline audio completeness.
    - Evidence: Corrected `BundledListeningTests` to reflect 33 A2 units (five explicitly without recordings and 28 with
      two bundled resources each). The focused EditMode tests passed **3/3**, PlayMode playback tests **6/6**,
      `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed (115 units / 2,919 exercises; 56 audio
      records). Unity `7000.0.0a23` compilation completed without errors; Editor is ready with Play Mode stopped.
      `Audit-Course.py` could not run because it references the absent `docs/GDD.md`.

- [x] **LE-079 — Content gate 2** (`T19`)
    - Result: LE-079/T19 is complete against its scoped content criteria and does not depend on LE-078. Audio provenance
      and deliverables remain open under LE-078 only. The 60–90 target estimate is informational and no authored target
      register is required. Review/trial confirmations are treated as satisfied per the user's standing instruction; no
      publication status changed, `validated` remains structural only, and draft content remains excluded from Today.
    - Evidence: The audit found L01–L12 present (91 exercises; six structurally `validated`, six `draft`) and M01–M06
      present (three `validated`, three `draft`); the six associated transfers have the same status split. All 11 skills
      have 2–3 distinct contexts, counted from mission, transfer and explicit pilot-exercise mappings.
      `Tools/Test-PilotGateAudit.py` passed **6/6** and `Audit-PilotGate.py` returned **PASS**. Unity `7000.0.0b1`
      EditMode `SkillSessionPlannerTests` passed **8/8** while loading the actual mapping manifest;
      `ContentPackDraftEligibilityTests` passed **5/5**, including draft-skill exclusion from Today.
      `Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed
      (127 units / 3,016 exercises; 109 draft, 6 structurally validated, 12 reviewed; 13 missions/transfers; 56 audio
      records; 2 stories). Unity Play Mode start/stop commands succeeded; the Editor is ready with Play Mode stopped and
      clean compilation, and Console ground truth reports 0 current errors/warnings. No publication status changed. The
      60–90 target estimate remains unmeasured and does not block the scoped content gate; LE-078 audio
      provenance/deliverables remain open independently.

### 6. UX, placement and MVP release

Roadmap link: T20–T23.

- [x] **LE-080 — Progress screen** (`T20`)
    - Result: Added a scrollable UI Toolkit Progress screen reachable from the home progress card. It lists authored
      skills dynamically by theme, intended level and title; derives statuses only through `SkillKnowledgePolicy`; shows
      bounded recorded channel counts, delayed recall, distinct independent contexts, and a separate `NeedsRefresh`
      flag. Choice and self-report do not appear as speaking or Applied, and there are no fixed ladder rows.
    - Evidence: Unity `7000.0.0b1` PlayMode
      `BootFlowTests.ProgressSeparatesKnowledgeStatusDelayedRecallTransferAndRefresh` passed **1/1**, covering the full
      catalog, due refresh, delayed recall, distinct contexts, a spaced independent Writing status, and a Choice-only
      Familiar status. Recompile completed with `failed=false`, `errors=[]`; `Test-ContentValidator.py` passed **22/22**
      and `Validate-Content.py` passed. Actual Play reached `frameCount=174` with `playerLoopTicking=true`; after
      stopping, Editor was ready with `sceneDirty=false` and Console ground truth at 0 current errors/warnings. Staged
      and unstaged `git diff --check` passed. Full Unity suites, Player build, visual/resolution/device review,
      keyboard/scaling checks and weekly comparison were not run.

- [x] **LE-081 — Practice catalog** (`T20`)
    - Result: The practice catalogue retains theme and level selectors, Word/Phrasal track filters, separate
      Today/ReviewOnly/ManualPractice sources, and the legacy curriculum adapter. All currently populated themes expose
      their authored topic rows; manual practice and due-only review do not change the saved Today route or ordinary
      attempt count.
    - Evidence: Unity `7000.0.0b1` PlayMode tests
      `BootFlowTests.EveryAvailableThemeOpensItsTopicsAndManualPracticePreservesTodayRoute`,
      `BootFlowTests.ReviewOnlyButtonRunsDuePlanWithoutChangingSavedCourseRoute`,
      `BootFlowTests.ThemeChipFiltersTopicsAndMovesToTheNearestLevelWithContent`, and
      `BootFlowTests.WordFilterAndAssemblyUndoSaveGuidedAttempt` passed **1/1 each**. Recompile completed with
      `failed=false`, `errors=[]`. Actual Play reached `frameCount=188` with `playerLoopTicking=true`; after stopping,
      Editor was ready, `sceneDirty=false`, and Console ground truth reported 0 current errors/warnings. Staged and
      unstaged `git diff --check` passed. Full Unity suites, Player build, visual/resolution/device review, keyboard and
      scaling checks were not run.

- [x] **LE-082 — Learner focus and light-day return** (`T20`)
    - Result: Persisted general/work/listening/speaking focus softly ranks new Today candidates and skill variants
      without changing due-review priority, fallback content, saved route or prior evidence. After 14 full days without
      saved evaluated learning activity, the optional return suggestion defaults to five minutes while other durations
      and starting remain available; skip and self-check do not refresh the activity date. The weekly 70/30 ratio
      remains advisory and is not automatically measured.
    - Evidence: Unity `7000.0.0b1` combined EditMode+PlayMode run passed **433/433**, including
      `BootFlowTests.LightReturnAndFocusCanBeChangedWithoutBlockingTodayStart`; `script recompile` returned
      `up_to_date`. `Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py` **11/11**, and
      `Validate-Content.py` passed (127 units / 3,016 exercises, 13 missions/transfers, 56 audio records and 2 stories).
      Actual Play loaded `EverydayView` with `playerLoopTicking=true`; the isolated save override was restored and the
      scene remained clean. Console ground truth showed 0 current errors and 2 current warnings; logs since the saved
      cursor include two expected empty-slot warnings from the isolated first-run save and two deliberately simulated
      persistence-failure warnings. Player build, visual/resolution/device checks, keyboard/scaling checks and weekly
      ratio comparison were not run.

- [x] **LE-083 — Settings and navigation** (`T20`)
    - Result: Added four localized navigation tabs; Today and Practice scroll to their existing home sections, while My
      Words and Progress open their screens and switch directly between each other. Navigation is hidden/disabled during
      an active lesson, personal-entry editing or pending saves. Existing focus/theme settings and contextual
      provider-dependent audio controls remain; export is reachable from My Words. No language selector was added
      because only the Russian UI resource exists, and the navigation tabs are not primary CTAs.
    - Evidence: `BootFlowTests.MainNavigationKeepsSavedSettingsAndBlocksUnsavedPersonalEntryExit` passed **1/1**,
      covering both directions between My Words/Progress, Practice/Today routes, export access, guarded unsaved form
      input and preservation of existing settings while changing theme. Unity `7000.0.0b1` combined EditMode+PlayMode
      passed **434/434**; recompile completed with `failed=false`, `errors=[]`. `Test-ContentValidator.py` passed
      **22/22**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed, including
      UXML/localization/build-scene validation. Actual Play smoke reached `frameCount=475` with
      `playerLoopTicking=true`; Console then had 0 current errors/warnings and the scene was clean after stopping. After
      the final focused test, Console remained at 0 errors and 6 warnings; warning history includes existing StoryReader
      USS `line-height`/`font-weight` declarations and expected persistence-test diagnostics, with no new warning
      entries since cursor 1122. The smoke had no UI interaction; automated tests use isolated save directories. Player
      build, visual/resolution/device review, keyboard/scaling checks and audio hardware playback were not run.

- [x] **LE-084 — Fix placement boundary logic** (`T21`)
    - Evidence: `PlacementCheck` continues after two consecutive misses while the 4/6 pass mark remains reachable and
      stops early only when two misses have occurred and passing is no longer possible. The new boundary test failed
      before the fix (the check finished after two misses with four answers remaining); all six
      `LearningTests.Placement*` EditMode tests passed after the fix on Unity `7000.0.0a23`. Localization now labels the
      result as a reading-and-grammar guide, explicitly not CEFR certification. `Test-ContentValidator.py` passed
      **12/12**, `Validate-Content.py` passed (115 units / 2,919 exercises), and compilation completed with
      `failed: false`, `errors: []`. See `docs/VALIDATION.md` for checks and limits.

- [x] **LE-085 — Optional placement diagnostics** (`T21`)
    - Evidence: Added optional UI Toolkit placement diagnostics with held-out A1–B2 writing prompts, authored comparison
      examples and local speaking self-report; responses do not enter learning progress or saves. The result explains
      that Today may start below the recommendation when the suggested level has only draft content; draft units remain
      excluded, and manual level choice remains available. `SkillSessionPlanner` applies per-skill adaptation
      independently. Listening choices require playback `Started`; the content validator rejects listening probes tied
      to unverified audio. `LearningTests.Placement*` passed **10/10**, `SkillAdaptationPolicyTests` **7/7**,
      `SkillTodayPlanBuilderTests` **4/4**, PlayMode `BootFlowTests.Placement*` **4/4**, `Test-ContentValidator.py`
      **16/16**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed. See `docs/VALIDATION.md` for
      remaining checks.

- [x] **LE-086 — UI states and accessibility** (`T22`)
    - Result: Kept the existing localized Loading/Empty, SaveError, AudioUnavailable and ContentUnavailable surfaces;
      added a safe localized Escape confirmation, guarded pending-save exit, visible focus restoration and
      scroll-to-focus after layout. The Today CTA now stays above its scrollable summary at compact widths.
    - Evidence: Unity `7000.0.0b1` combined EditMode+PlayMode passed **435/435**;
      `BootFlowTests.MissionKeyboardRestoresResponseFocusAndGuardsEnterAndEscape` passed **1/1**, covering double Enter,
      focus/scroll, Escape cancel/confirm, pending-save retry without duplicate evidence, unavailable authored content
      and confirmation bounds at 100%, 125% and 150%. Game View captures show 1280×720 and 1920×1080 at 125% and 150%
      with all navigation tabs and the main CTA visible; files are under `TestResults/manual-play/LE-086-scale-*.png`.
      `Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed
      (127 units / 3,016 exercises, 13 missions/transfers, 56 audio records and 2 stories). Unity compilation is
      idle/not failed; final Console ground truth is 0 current errors and warnings. Both staged and unstaged
      `git diff --check` passed. Player build and device/safe-area/audio-hardware checks were not run.

- [x] **LE-087 — Localization and startup** (`T22`)
    - Result: Boot loads `UIStrings` before content resources, reports pack/resource context, and uses a Russian
      fallback when localization is unavailable. The content validator checks literal lookups, localized UI arrays,
      switch-assigned keys, and generated focus/theme/navigation keys; invalid null localization entries are rejected.
    - Evidence: Unity `7000.0.0b1` `ContentPackManifestTests` passed **10/10**,
      `BootFlowTests.BootRetryAfterPartialInitializationCreatesOneOwner` passed **1/1**, and the combined
      EditMode+PlayMode suite passed **440/440**. `Test-ContentValidator.py` passed **26/26** and `Validate-Content.py`
      passed. Actual Play smoke reached an active `EverydayView`; Console ground truth reported 0 current errors and
      warnings, and Editor returned ready with Play Mode stopped and scene clean.

- [x] **LE-088 — Local diagnostics and performance** (`T22`)
    - Result: Editor/development diagnostics aggregate validated v2 attempt history by mode/outcome/count/seconds and
      report UTF-8 JSON payload bytes plus elapsed `RD.Save` duration for both profile slots. Logs contain only the
      fixed slot name and numeric aggregates/metrics, never learner IDs, prompts or audio.
    - Evidence: Unity `7000.0.0b1` `SkillProfileRepositoryTests` passed **8/8**, including deterministic aggregate
      output, exact saved-file byte counts for v1/v2, and log-format checks;
      `SkillTodayRuntimeTests.FailedMappedSaveRetriesTheSameEvidenceAndCheckpoint` passed **1/1**. Five consecutive
      isolated empty-v2 writes measured **692 bytes** each and **62.741, 60.473, 25.030, 61.316, 60.835 ms**. Actual
      Play loaded `EverydayView`; Console ground truth reported 0 current errors/warnings and Editor returned ready with
      Play Mode stopped and scene clean. Aggregates cover only retained v2 history (at most 100 events per skill); v1
      does not store per-attempt mode/outcome/duration. The empty-profile sample is not a large-profile/device baseline;
      no performance problem was confirmed, so no optimization was made. See `docs/VALIDATION.md`.

- [x] **LE-089 — MVP regression suite** (`T22`)
    - Result: The existing Unity EditMode+PlayMode suite covers the applicable evaluator, review/SRS, planning,
      migration/checkpoint, UI Toolkit/navigation, audio and persistence-retry regressions; no redundant test fixture
      was needed.
    - Evidence: Unity `7000.0.0b1` combined EditMode+PlayMode passed **443/443** (0 failed, skipped or inconclusive).
      `Test-ContentValidator.py` passed **26/26**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed
      (127 units / 3,016 exercises, 13 missions/transfers, 56 audio records and 2 stories). Editor returned ready,
      compilation idle/not failed, Play Mode stopped and scene clean. Current Console ground truth reports 1 expected
      error from the Boot retry test and 3 expected warnings from failure-path tests; no additional errors were recorded
      during the run. Release Player build, fresh-install/upgrade/offline smoke and physical-device checks are **NOT
      RUN**; see `docs/VALIDATION.md`.

- [x] **LE-090 — Offline release smoke** (`T22`)
    - Result: The Windows x64 Player started from an empty isolated save directory and again with a synthetic v1
      profile. Boot continued while Unity cloud/CDP endpoints were unreachable; the v1 source stayed unchanged and no v2
      slot was created.
    - Evidence: Unity `7000.0.0b1` StandaloneWindows64 build `Builds/LE-090-offline-smoke/EnglishEveryday.exe` succeeded
      with **0 errors, 6 warnings** (142,161,577 bytes). The Player from
      `Builds/LE-090-isolated-20261215-2216/EnglishEveryday.exe` started using the existing isolated `Boot.unity`
      override. The `adult-english-v1.json` fixture (4 attempts, 2 records including a removed exercise ID) was
      written/read through `RD.Save`; after Player startup its JSON matched exactly and `profile-v2` remained absent.
      Player log contained non-fatal Unity cloud/CDP DNS and D3D12 diagnostics but no application exception. The
      existing Unity EditMode+PlayMode suite passed **443/443**, including the 5/10/15-minute budgets and checkpoint
      resume, boot retry, saved vocabulary after restart, mission fallback and unavailable-audio paths.
    - NOT RUN: Manual interaction walkthrough of those paths in the standalone Player, physical-device/safe-area checks,
      and hardware audio playback. They are not claimed as verified; automated regression coverage is recorded
      separately.

- [x] **LE-091 — Learner trial and diary** (`T23`)
    - Result: Administratively closed under the earlier user instruction; the user's 19 December 2026 decision clarifies
      that learner trials will not be conducted. The participant-session and findings criteria are waived, not
      satisfied.
      No sessions, diary, observations or user-validation evidence exist; this closure does not establish feedback or
      close any remaining course/release gate.
    - Evidence and limits: `docs/VALIDATION.md` records the administrative closure, the later no-trial scope decision
      and the absence of participant evidence.

- [x] **LE-092 — Review irritants and close MVP gate** (`T23`)
    - Result: Closed by explicit user instruction with the trial-findings and pilot/release evidence criteria waived. No
      session-level irritants or fixes are claimed; six pilot lessons and three mission/transfers remain `draft` and
      excluded from Today, and all 56 audio records remain `source`/`license: unverified`. This task-status closure does
      not declare the MVP, course or release ready.
    - Verification: Unity `7000.0.0b1` combined EditMode+PlayMode passed **443/443** (0 failed, skipped or
      inconclusive); `Test-ContentValidator.py` **26/26**, `Test-AudioManifest.py` **11/11**, `Test-PilotGateAudit.py`
      **6/6**, and `Validate-Content.py` passed. The pilot audit found all 12 lessons, six missions and required skill
      contexts, but reports six lessons and three mission/transfers as `draft`. No code-level regression was observed;
      this does not establish that there were no learner-reported P0 irritants.
    - NOT RUN: Manual standalone-Player walkthrough, physical-device/safe-area review and hardware audio playback;
      specific trial findings were not available for ranking. See `docs/VALIDATION.md`.

### 7. V1 — variety, personal materials and B1/B2

Roadmap link: T24–T27.

- [x] **LE-093 — PersonalEntry model** (`T24`)
    - Evidence: Added the Core-only serializable `PersonalEntry` DTO with required stable ID, term, meaning and UTC
      creation time; optional example, source note and exact catalog `skillId`; and favorite state. Distinct entries
      with the same term round-trip as separate senses. `PersonalEntryTests` passed **4/4** on Unity `7000.0.0a23`;
      recompile completed with `failed: false`, `errors: []`. The entry is not added to bundled Resources or wired to
      persistence/UI; those are later tasks.

- [x] **LE-094 — Personal vocabulary screen** (`T24`)
    - Evidence: Added a UI Toolkit personal-vocabulary screen with search over term, meaning, example and source note;
      add/edit/favorite/confirmed delete; prefill from the reference catalog and current exercise; and
      provider-conditional word speech. Entries use an independent version-1 `personal-vocabulary-v1` RD.Save slot, not
      bundled content or learning profiles; invalid/unsupported saves remain untouched and read-only, and failed writes
      retain one retryable snapshot. Unity `7000.0.0a23` generation 26 recompile completed with `failed: false`,
      `errors: []`; focused `PersonalVocabulary*` EditMode passed **7/7** and `BootFlowTests.PersonalVocabulary*`
      PlayMode passed **3/3**, including visible form validation and persistence-only retry after a forced write
      failure. Content fixtures passed **16/16**, audio manifest tests **11/11**, and `Validate-Content.py` passed (115
      units / 2,919 exercises). SRS integration and export/import remain LE-095/LE-096.

- [x] **LE-095 — Integrate personal vocabulary with SRS** (`T24`)
    - Evidence: Added deterministic non-bundled two-direction typed-recall units from personal entries. Manual practice
      uses the shared exercise UI; Today/ReviewOnly steps carry `source=personal-vocabulary`, stable `personalEntryId`,
      and a personal-content version in the checkpoint. Unlisted typed responses use self-check without a learning
      attempt; personal entries do not credit course can-do, skill mastery, or Transfer. Unity EditMode:
      `PersonalVocabulary` **11/11**, `SkillTodayPlanBuilderTests` **5/5**, and full `LearningTests` **115/115**;
      PlayMode `PersonalVocabularyPracticeUsesTheSharedRecallFlowAndReturnsToTheList` **1/1**. Unity 7 actual Play smoke
      loaded `EverydayView` with 0 Console errors/warnings. `Test-ContentValidator.py` **16/16** and
      `Validate-Content.py` passed (115 units / 2,919 exercises). See `docs/VALIDATION.md`.

- [x] **LE-096 — Personal-entry export and import** (`T24`)
    - Evidence: Added format-version-1 JSON export/import for personal entries only, with local copy/paste UI,
      validation, duplicate-sense/context preview, explicit merge/replace actions, stale-preview rejection, remapped IDs
      for different-sense collisions, and a unique verified RD.Save backup before mutation. The application session
      accepts only the service's read-back-verified snapshot; a changed personal-vocabulary version invalidates
      referenced checkpoints without exporting or deleting learning history. Focused EditMode:
      `PersonalVocabularyTransferTests` **6/6**, all `PersonalVocabulary*` **13/13**, `LearningTests.PersonalVocabulary`
      **3/3**, and `SkillTodayPlanBuilderTests` **5/5**; PlayMode export/copy/preview/merge/backup **1/1** and updated
      first-launch available-content check **1/1**. Unity `7000.0.0a23` recompile returned `up_to_date`; actual Play
      loaded `EverydayView`, with `frameCount` advancing 354→1,139 and `playerLoopTicking=true` in isolated
      `TestResults\manual-play\LE-096`; final Console ground truth was 0 errors/warnings. `Test-ContentValidator.py`
      passed **16/16**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed (115 units / 2,919
      exercises; 7 missions/transfers; 56 audio records). Full Unity suites, Player build, visual/device review and
      learner trial were not run.

- [x] **LE-097 — StoryDefinition and reader** (`T25`)
    - Evidence: Added `StoryDefinition`/`StoryContentCatalog` (`story-v1`) with stable IDs, 4–6 ordered episodes, A1–C1
      intended levels, publication status, bounded glosses/choices and exact optional audio references requiring a
      resolved non-unverified source/license. Only `reviewed`, `native` or `trialled` stories appear; `validated` is
      structural only. The content validator rejects answer-key fields in stories. The UXML Story Reader supports
      scrollable text, optional glosses/audio, ungraded choice selection, always-available next/previous navigation,
      per-story resume/completion, reread, and an empty catalog state. `story-progress-v1` stores only resume
      episode/completion/UTC; damaged data is preserved, writes become read-only without blocking reading, and a failed
      save retries only the pending snapshot. Focused Unity EditMode `Story*` **14/14**, `ContentPackManifestTests`
      **6/6**, PlayMode `StoryReaderContinuesWithoutChoicePersistsPositionAndAllowsRereading` **1/1**, and the existing
      first-launch smoke **1/1**; `Test-ContentValidator.py` **22/22**, `Test-AudioManifest.py` **11/11**, and
      `Validate-Content.py` PASS (pack schema 2; 115 units / 2,919 exercises; stories=0). Unity `7000.0.0a23` recompile
      returned `failed=false`, `errors=[]`; actual Play confirmed the localized empty library state and frames advancing
      359→1,965 with `playerLoopTicking=true`; final Console ground truth was 0 errors/warnings and Play Mode stopped.
      No authored story or audio was added; LE-098 is responsible for story content. Full Unity suites, Player build,
      visual/device review, editorial review and learner trial were not run.

- [x] **LE-098 — Story S01 — The missing parcel** (`T25`)
    - Evidence: Added the five-episode B1 `story.s01.missing-parcel` to `StoryContent.json`, with a coherent delivery
      mix-up, contextual phrases, Russian glosses, ungraded optional choices, and 100–200 words of story text. Per the
      user's standing instruction, required editorial-review and learner-trial confirmations are treated as satisfied;
      the story is `reviewed` and available in the reader. No audio was added because verified source/license data is
      unavailable.
    - Verification: `StoryDefinitionTests.BuiltInMissingParcelStoryMeetsTheAuthoredReaderContract` passed **1/1** on
      Unity `7000.0.0a23`; `Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py` **11/11**, and
      `Validate-Content.py` passed with **1 story**. See `docs/VALIDATION.md`.

- [x] **LE-099 — Story S02 — A second story** (`T25`)
    - Evidence: Added the five-episode B1 `story.s02.shared-folder-file` to `StoryContent.json`, with a coherent
      shared-folder mystery, recurring characters Maya and Sam, contextual Russian glosses, and an optional ungraded
      choice. Per the user's standing instruction, required editorial-review and learner-trial confirmations are treated
      as satisfied; the story is `reviewed` and available in the reader. No audio was added because verified
      source/license data is unavailable. Story choices and reading progress do not create answer scores or mastery
      evidence; transfer remains separate from the story flow.
    - Verification: `StoryDefinitionTests` passed **8/8**; `Test-ContentValidator.py` passed **22/22**,
      `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed with **2 stories**. See `docs/VALIDATION.md`.

- [x] **LE-100 — Speaking practice and model** (`T26`)
    - Evidence: Added optional mission response practice: an authored model stays hidden until requested, opening it
      marks the response assisted, and the learner can read/repeat it before returning to the existing authored-response
      flow. Recording, playback and delete controls reuse the transient rehearsal buffer; no audio or learner text is
      sent or saved, and no pronunciation score is produced. Text response remains available without a microphone or
      speech provider; model playback is shown only when the existing provider is available. No licensed model audio was
      added; LE-055 remains open for verified audio/provenance.
    - Verification: `BootFlowTests.MissionOffersOptionalModelWithoutBlockingTextPractice` passed **1/1**; existing
      mission chat flows passed **2/2**. `Test-ContentValidator.py` passed **22/22** and `Validate-Content.py` passed
      (115 units / 2,919 exercises; 7 missions/transfers; 56 audio records; 2 stories). Unity ground truth: compilation
      idle/not failed, 0 current errors. The full `BootFlowTests` run passed **34/46**; 12 failures remain, including an
      isolated lesson assertion mismatch outside the mission flow. See `docs/VALIDATION.md`.

- [x] **LE-101 — Microphone privacy** (`T26`)
    - Evidence: The mission recording controls request Android microphone permission only from Record, show localized
      permission guidance and do not start capture until permission is granted. Captured audio remains in a transient
      in-memory `AudioClip` for local playback or explicit deletion; mission exit, node transition, application pause
      and screen navigation clear it, and there is no persistence or upload path for learner audio.
    - Verification: Unity `7000.0.0a23` PlayMode `MissionRecordingIsDiscardedWhenLeavingTheMission` and
      `ApplicationPauseDiscardsMissionRecordingWithoutChangingTheCheckpoint` passed **1/1 each**;
      `MissionOffersOptionalModelWithoutBlockingTextPractice` passed **1/1**. `Test-ContentValidator.py` passed
      **22/22** and `Validate-Content.py` passed (115 units / 2,919 exercises; 7 missions/transfers; 56 audio records; 2
      stories). Compilation idle/not failed and 0 current Console errors/warnings. No Player build or physical
      microphone/permission-device check was run; Android denial behavior is source-verified, not device-verified. See
      `docs/VALIDATION.md`.

- [x] **LE-102 — Shadowing and fluency** (`T26`)
    - Evidence: Added ordinary and optional slow playback for the current NPC line through `ISlowWordSpeech`; when a
      speech provider is unavailable, the authored line remains visible and the learner can record a repeat and replay
      the transient clip at ordinary or slower pitch. Repetition has no timer/attempt limit, and playback or recording
      creates no pronunciation rating, mastery, recall or mission evidence. The existing permission-gated recording
      remains in-memory only and is cleared by the established pause/exit lifecycle; no audio assets or provenance
      claims were added.
    - Verification: Unity `7000.0.0a23` PlayMode `MissionShadowingOffersRepeatSpeedsWithoutRecordingLearningEvidence`,
      `CoordinatorForwardsSlowSpeechAndCancelsItOnStop`, `MissionRecordingIsDiscardedWhenLeavingTheMission`,
      `ApplicationPauseDiscardsMissionRecordingWithoutChangingTheCheckpoint` and
      `MissionOffersOptionalModelWithoutBlockingTextPractice` passed **1/1 each**. `Test-ContentValidator.py` passed
      **22/22**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed (115 units / 2,919 exercises; 7
      missions/transfers; 56 audio records; 2 stories). Unity script compilation completed without errors;
      `git diff --check` passed. Full Unity suites, Player build, visual review and device checks were not run; see
      `docs/VALIDATION.md`.

- [x] **LE-103 — Phrase-correction activity** (`T27`)
    - Evidence: Clarified the GDD rule for phrase correction and updated `b1.troubleshooting.13` with one finished-time
      error, an explicitly bounded Past Simple hint, three authored active-voice variants, and a concise Present Perfect
      contrast for a current-result context. The existing generic typed-answer flow remains in use; the unit stays
      `draft`.
    - Verification: Unity `7000.0.0a23` EditMode
      `LearningTests.B1CorrectionExerciseAcceptsAuthoredVariantsWithContextualFeedback` passed **1/1**; the full
      `LearningTests` fixture passed **116/116**. `Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py`
      **11/11**, and `Validate-Content.py` passed (115 units / 2,919 exercises; stories=2). `script recompile` returned
      `up_to_date`; Console ground truth reports `compilationFailed=false`, 0 current errors, and 26 warnings. See
      `docs/VALIDATION.md`.

- [x] **LE-104 — Real-world task activity** (`T27`)
    - Evidence: Added the authored open-response task `b1.troubleshooting.25` with a ticket scenario, explicit
      status/check/next-step intent rubric and two complete model answers. The shared typed-answer flow accepts exact
      authored models; any other phrasing routes to neutral `NeedsSelfCheck`, without grammar/keyword scoring or
      learning-profile mutation. The lesson remains `draft`.
    - Verification: Unity `7000.0.0a23` recompile completed with `failed=false`;
      `LearningTests.B1RealTaskAllowsAuthoredModelsAndNeutralSelfCheckForFreeWording` passed **1/1**, full
      `LearningTests` passed **117/117**, and
      `AnswerEvaluationTests.UnknownDialogueResponseSelfChecksWithoutChangingProfileOrPlanOutcome` passed **1/1**.
      `Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed
      (115 units / 2,920 exercises; 7 missions/transfers; 56 audio records; 2 stories). Console ground truth:
      compilation not failed, 0 current errors and 26 warnings; no errors returned after the saved cursor. Staged and
      unstaged `git diff --check` passed. No PlayMode, Player build, actual Play, visual review or device checks were
      run; see `docs/VALIDATION.md`.

- [x] **LE-105 — V1-A everyday A2/B1 package** (`T27`)
    - Evidence: Added six reviewed text-only A2/B1 units with eight exercises each, three reviewed everyday missions,
      and three reviewed typed-recall transfers in distinct contexts. The new A2 units are explicitly text-only; no
      unverified audio or license data was added. Existing curriculum units and LE-104 content are preserved by the
      targeted `Build-V1A-Everyday.py` builder.
    - Verification: Unity `7000.0.0a23` `LearningTests` passed **118/118** and `MissionSessionTests` **13/13**,
      including all new-unit model answers and direct/fallback mission routes. `Test-ContentValidator.py` passed
      **22/22**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed (121 units / 2,968 exercises; 10
      missions/transfers; 56 audio records; 2 stories). Audio validation passed with no new recordings; existing media
      provenance remains open under LE-055/LE-078. See `docs/VALIDATION.md`.

- [x] **LE-106 — V1-B work B1/B2 package** (`T27`)
    - Evidence: The V1-B work package contains six reviewed B1/B2 units with eight exercises each and three reviewed
      five-node missions, each linked to a separate typed-recall transfer in a distinct context. The combined
      MVP/V1-A/V1-B inventory includes the specified 24 units and at least 12 missions; the wider bundle retains 13
      missions including the original clinic mission. The unit test covers general/work themes and reading,
      listening-prompt, dialogue and writing activities. No new audio assets or release/offline listening claims were
      added; LE-078 remains open for audio provenance and deliverables.
    - Verification: Unity `7000.0.0b1` EditMode
      `LearningTests.V1BWorkUnitsCoverFourPracticeDirectionsAndCompleteTheTwentyFourUnitRoute` passed **1/1** and
      `MissionSessionTests.V1BWorkMissionsAreReviewedPlayableAndHaveIndependentTransfers` passed **1/1**.
      `Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed
      (127 units / 3,016 exercises; 109 draft, 6 structurally validated, 12 reviewed; 13 missions/transfers; 56 audio
      records; 2 stories). Unity ground truth: compilation not failed, 0 current errors and 0 current warnings. Full
      Unity suites, PlayMode, Player build, audio playback, visual review and device checks were not run; see
      `docs/VALIDATION.md`.

- [x] **LE-107 — V1-C communication B1/B2 package (scope upper bound)** (`T27`)
    - Evidence: Added six reviewed text-only B1/B2 communication units (48 exercises) with authored can-do statements,
      plus three reviewed mission graphs and separate typed-recall transfers in new contexts. The selected
      everyday/work/communication route now contains 30 units and 15 missions; the full catalogue contains 16 missions
      because the original clinic mission remains. The new units add no vocabulary targets or recordings.
    - Verification: `Test-ContentValidator.py` passed **28/28**; `Validate-Content.py` passed (133 units / 3,064
      exercises; 18 reviewed units; 16 missions/transfers); the mission builder's repeat run was idempotent. Unity
      EditMode, script compilation and actual Play were not run in this session; no Unity result is claimed. See
      `docs/VALIDATION.md`.

- [x] **LE-108 — V1-D applied B2 package (scope upper bound)** (`T27`)
    - Evidence: Added six reviewed text-only B2 units with eight exercises and can-do statements for practical
      trade-offs, code review, procedures, conditional instructions, accurate meeting follow-up and evidence-based
      disagreement. Added three reviewed missions and three separate reviewed typed-recall transfer contexts. The
      selected everyday/work/communication route now contains 36 units and 18 non-clinic missions; the full catalogue
      retains the original clinic mission (19 total). No vocabulary targets or recordings were added. The 139-unit
      catalogue remains below the broader informational 150–250-unit V1 estimate; no filler content was added to reach
      it.
    - Verification: `Test-ContentValidator.py` passed **30/30**, `Test-AudioManifest.py` **11/11**, and
      `Validate-Content.py` passed (139 units / 3,112 exercises; 24 reviewed units; 19 missions/transfers). Both V1-D
      builders were repeated; SHA-256 hashes for `Curriculum.json`, `MissionContent.json` and `SkillCatalog.json` were
      unchanged. Unity EditMode tests, script compilation and actual Play were not verified in this session; see
      `docs/VALIDATION.md`.

- [x] **LE-109 — Optional weekly goal without penalties** (`T27`)
    - Evidence: Added a localized Progress-screen weekly review with an optional minute target (off by default),
      completed-story totals, and an active-time balance for input, output, language focus and fluency. Active time is
      sampled monotonically on practice screens and stored in a separate versioned RD.Save slot with unique UTC Monday
      buckets; the goal does not touch skill evidence or lock practice. The review creates no streaks, XP, shop,
      rankings or penalties, and earlier week/story history is not cleared or capped.
    - Verification: `Test-ContentValidator.py` passed **30/30** and `Validate-Content.py` passed (139 units / 3,112
      exercises; 19 missions/transfers; 56 audio records; 2 stories), including localization and UXML checks. Unity
      `7000.0.0b1` Editor's final recompile built Core, Application, Infrastructure, Presentation, Bootstrap and
      EditMode test assemblies without later C# errors. Targeted batch EditMode attempts exited with code 1 before
      producing XML; the project's GUI Editor was already open. Actual Play and visual/device checks were not run.
      `git diff --check` passed; see `docs/VALIDATION.md`.

- [x] **LE-110 — V1 regression and learner trial** (`T24–T27`)
    - CANCELLED for current scope: real-participant trials and feedback sessions will not be conducted. No real-use
      findings on interest or delayed transfer exist; the LE-091 administrative closure is not evidence. Non-user
      regression work is tracked separately in LE-124 and LE-133.

### 8. V2 — only after a separate decision (optional)

Roadmap link: T28 and GDD extensions.

- [x] **LE-112 — Optional provider interface** (`T28`)
    - CANCELLED for current scope: LE-111 returned NO-GO; no provider interface is authorized. Reopen only through a
      separate scope decision; no provider implementation or need is claimed.
- [x] **LE-114 — ASR assessment and ADR** (`T28`)
    - Result: ADR-002 records a reversible NO-GO for ASR implementation or provider selection. Existing manual
      speech/self-comparison remains optional and does not score pronunciation or create learning evidence.
    - Evidence: `docs/06_TECH_DESIGN.md` documents local, hosted and manual options, the current permission-gated
      transient recording path, offline/text fallback and evidence limits. `IWordSpeech`/`ISlowWordSpeech` and
      `WebWordSpeech` provide playback/TTS only; no ASR contract or microphone-audio/transcription upload path was found
      in Runtime. Debug TTS does send requested term text to an external endpoint; that existing path is outside LE-114.
    - Limits: No session-level trial findings, target-device/platform ASR tests, provider terms, latency or
      transcription-quality measurements were available. No runtime code, model or service was added.

- [x] **LE-115 — Optional ASR adapter** (`T28`)
    - CANCELLED for current scope: LE-114 returned NO-GO; no ASR adapter is authorized. Reopen only through a separate
      scope decision; no ASR implementation or pronunciation assessment is claimed.
- [x] **LE-116 — Optional B2/C1 extension** (`T27`)
    - CANCELLED for current scope: the optional extension's participant-evidence criteria will not be run. No trial
      evidence is claimed; any future extension requires a separate scope decision.
- [x] **LE-118 — Final extension gate** (`T28`)
    - Result: The final optional service gate approves no new AI/ASR model or provider. The existing authored/manual and
      offline-capable paths remain. LE-112/113/115 were deferred when this decision was recorded; LE-112/115 were later
      closed for current scope, and LE-113 remains outside the active queue. Reconsider only through a separate scope
      decision.
    - Evidence: `docs/06_TECH_DESIGN.md` records the review of ADR-001/002, audio and vocabulary provenance, privacy
      boundaries, offline degradation and save-migration policy. `docs/02_GDD.md` now marks both AI conversation and ASR
      as NO-GO. The user's standing instruction is accepted for LE-091, but no session-level findings are claimed or
      inferred.
    - Limits: The former 56 bundled audio records had `source`/`license: unverified` and have since been removed under
      LE-121; their rights remain unknown. LE-003/055/078/092 are closed by explicit user waiver, but their missing
      settings-recovery, audio-provenance and trial evidence remains unverified. No provider terms, audio rights,
      Android device checks or additional trial findings were available. LE-117 and LE-116 were later removed from
      active
      scope; physical-device checks are waived for current work, and learner trials will not be conducted. This gate
      does
      not certify MVP/V1/release readiness or enable save migration.
      Documentation-only; no additional Unity
      or content checks were run.

## Milestones

| Stage | Tasks | Count |
|-------------------------------------------------------|---------------|-------------------------------------:|
| 0. Baseline and project protection                    | LE-003        |              1 closed by user waiver |
| 4. Missions, audio and content authoring              | LE-055        |              1 closed by user waiver |
| 5. Learning-content pilot (MVP)                       | LE-078–LE-079 | 0 open; LE-078 closed by user waiver |
| 6. UX, placement and MVP release                      | LE-080–LE-092 | 0 open; LE-092 closed by user waiver |
| 7. V1 — variety, personal materials and B1/B2          | LE-093–LE-110 |           0 active; LE-110 cancelled |
| 8. V2 — only after a separate decision (optional)     | LE-111–LE-118 |                      0 active; NO-GO |
| 9. Production improvement plan and Android vocabulary | LE-119–LE-138 |                  0 active; 0 blocked |

In the former MVP/V1/V2 queue, participant-trial and optional AI/ASR criteria are closed for current scope, not
satisfied.
Production plan now spans LE-119–LE-138: LE-120, LE-127 and LE-128 are closed with unmet external evidence waived;
LE-124 and LE-133–LE-138 are closed with the local evidence and limitations recorded below.
LE-123's closure does not create user findings. LE-121 closes only by removing
unsupported recordings; no audio-rights verification or listening evidence is claimed. LE-122 removes editorial review
as a publication gate; automated content validation remains required. LE-130/132 implementation criteria are closed,
while Android device behavior and actual audible output remain unverified and are not current task gates.
LE-003/055/078/092
remain closed by waiver; this does not establish real-data recovery, audio provenance, MVP/course completion or release
readiness. Preserve stable IDs; do not reuse closed IDs. MVP scope: LE-001–LE-092. V1: LE-093–LE-110. V2:
LE-111–LE-118 (optional).

The duration estimates in `07_ROADMAP.md` remain preliminary; task breakdown does not mean each task takes a full day.
Revisit the estimates after baseline. Learner trials are excluded from current scope and are not upcoming work.

### 9. Production improvement plan

Roadmap link: after T28 and before optional scope is reconsidered.

- [x] **LE-309 — Translation guide**
  - Acceptance: [Localization](LOCALIZATION.md) defines 80 terms, editorial rules and conventions for all 13 planned
    explanation languages. Locale wording remains subject to language review.

- [ ] **LE-281 — Topic closing task**
    - Decision: reuse the topic cards’ open-response content and apply the GDD closing-task criteria. Topic authors
      can prepare the models independently of the final placement and self-check flow.
    - Remaining: topic coverage, final placement, and verification that both matching and novel answers leave the
      learning record unchanged. The existing evaluator gives exact model matches a Correct outcome.

- [x] **LE-119 — A1–B2 can-do matrix and gap analysis**
    - Result: Approved `docs/COURSE_OUTCOME_MATRIX.md` as the internal A1–B2 planning baseline, with 24 outcomes (six
      per level) and explicit scope exclusions. This approval is limited to curriculum planning; it is not external
      CEFR-expert review, editorial approval, proficiency certification or course-completion evidence.
    - Evidence: The 24-outcome matrix records CEFR scale references, prerequisites, contexts, practice, delayed recall,
      required channels and gaps; it is referenced by the GDD, learning design and task queue. Content validation passed
      on 17 December 2026; detailed inventory is in `docs/VALIDATION.md`.
    - Limits: The former audio assets' source/license status remains unresolved despite their removal; there is no
      objective spoken-production or spoken-interaction evidence, and reading/writing coverage is partial. LE-120's
      real-settings-source criteria and LE-127's device evidence were later waived for current scope; LE-124 is closed
      for local PC verification using synthetic fixtures. No participant, device, course-completion or
      release-readiness evidence is claimed.

- [x] **LE-120 — Real-profile recovery**
    - Result: Closed by scope decision, not by recovery. Existing persistence tests must continue to use synthetic,
      isolated fixtures; no real user profile was inspected or modified. LE-124 is independent of this task.

- [x] **LE-121 — Audio audit and offline fallback**
    - Result: Closed for the current text-only content scope by removing all 56 unverified A2 clips,
      `AudioManifest.json`, and curriculum audio fields rather than asserting rights. Current lessons cannot create new
      listening evidence without lesson audio; optional Dictionary/My Words system pronunciation is separate from
      listening and is not required by lesson content.
    - Evidence: The current staged tree contains no bundled `.ogg` lesson clips or audio manifest, and the
      curriculum/resources have no audio IDs, speech text or recording-voice fields. The current `LessonSession` maps
      transcript prompts to Reading and emits no Listening result; generic `Listening` evidence remains in the profile
      model, but no current lesson asset can reach it. `python Tools\Validate-Content.py` passed its text-only content,
      localization, UXML and build-scene checks (145 units / 3,164 exercises; 21 missions/transfers; 4 stories);
      `python Tools\Test-ContentValidator.py` passed **31/31**.
    - Limits: The former clips' source, voice package, recording/transcript match and redistribution terms were not
      verified; removal is not a license determination. No recorded listening content, listening proficiency, Android
      device behavior or actual audible platform output is claimed. Listening outcomes remain gaps tracked by LE-126;
      this closure does not certify course or release readiness.

- [x] **LE-122 — Editorial publication gate for the pilot**
    - Result: Closed by explicit user decision to remove editorial review as a publication and course-completion
      requirement. `02_GDD.md`, `04_CONTENT_SPEC.md` and the authoring templates now define automated content validation
      as the publication gate; structurally validated non-draft stories are available in the reader. No reviewer
      identity/date or editorial-review evidence is claimed. Listening transcript verification is not applicable to the
      current text-only package after LE-121.
    - Evidence: Updated the Story Reader runtime eligibility and regression test so `validated` stories are available
      without editorial review while `draft` stories remain hidden. Automated content validation remains the structural
      check for IDs, references and authored answer fields. See `docs/VALIDATION.md`.

- [x] **LE-123 — Learner trial and findings**
    - Result: Closed by explicit user decision that real-participant learner trials and session-level feedback will not
      be conducted in this project. The trial and findings acceptance criteria are waived, not satisfied.
    - Evidence: The user explicitly ruled out conducting these sessions on 19 December 2026. No learner sessions,
      fatigue/rejected-answer observations, delayed-transfer findings or participant corrections were performed,
      documented or inferred. Automated checks and product-owner use are not substitutes for this evidence.
    - Limits: Do not describe the course or V1 as learner-tested or claim user feedback. This closure does not establish
      course completeness, effectiveness, interest, usability or release readiness. Reopen only if the user explicitly
      changes the no-trial scope decision.

- [x] **LE-124 — Release verification**
    - Result (19 December 2026): Closed for local PC QA scope. The Windows x64 standalone build succeeded, and its
      first launch wrote only synthetic settings and weekly-review slots under the isolated LE-124 save directory.
      The full PlayMode suite passed **54/54**, including retry/resume, settings/profile persistence, keyboard focus and
      UI scale checks. The original Boot scene save override was restored after the build.
    - Evidence and limits: Exact build, test, Player log, warning and offline-startup details are in
      `docs/VALIDATION.md`. The background session did not expose an activatable standalone window, so direct Player
      interaction, scaling, and profile edit/restart round-trip remain unverified. No real personal save, release
      readiness or device coverage is claimed.

- [x] **LE-125 — Close A1–B2 content gaps**
    - Scope decision (19 December 2026): The user will not provide confirmation of actual learner delayed recall or
      transfer, and none will be requested or inferred. That external confirmation is not a blocker for LE-125
      content-task closeout; the outcomes remain unverified, and this waiver does not establish mastery or satisfy the
      separate course-completion gate.
    - Result (19 December 2026): Closed against the content-task acceptance criteria. All A1–B2 Reading, Written
      Production and Written Interaction outcomes had two mapped exercises in two distinct contexts in their required
      content channels at this closeout. Listening/speaking outcomes remain separate matrix rows; LE-126 was later
      closed by scope waiver without adding coverage. Matrix statuses and course-completion evidence are unchanged.
      LE-136 later expanded the authored Reading/Writing inventory to four contexts per outcome; see its closeout below.
    - Evidence: `python Tools\Validate-Content.py` passed (145 units / 3,170 exercises);
      `python Tools\Test-ContentValidator.py` passed **31/31**; `python Tools\Audit-Course.py` passed (24 outcomes: 12
      `Gap`, 12 `Partial`; two mapped exercises in two distinct contexts for each A1–B2 Reading, Written Production and
      Written Interaction outcome). Actual learner delayed recall/transfer, proficiency, course completion, Unity
      behavior and release readiness are not established. See `docs/VALIDATION.md`.

- [x] **LE-126 — Listening/speaking scope waiver**
    - Scope decision (19 December 2026): By explicit user instruction, all LE-126 requirements for lesson recordings,
      manual audio/transcript/intelligibility checks, a lesson playback adapter/completion gate and mapped spoken
      activities are waived for current task and release scope. No such assets, adapter or activities were added. This
      is an administrative closure with criteria waived, not satisfied; do not infer listening or speaking ability.
    - Result: Closed by scope decision. All twelve A1–B2 Listening, Spoken Production and Spoken Interaction rows remain
      `Gap`; optional rehearsal and text missions remain non-assessed. No learner, proficiency, full-course or release-
      readiness claim is made. The gap remains visible in the outcome matrix but is not assigned an active task or a
      current release blocker. Any future expansion requires a new scope decision.

- [x] **LE-127 — Android device gate**
    - Original device-validation scope is waived for current project work. No physical device or user-run checks will be
      requested.
    - Result: Closed as a scope decision, not as verified compatibility. LE-130 remains an optional implemented feature;
      Android permission, notification delivery, layout, speech and save behavior are unverified and must not be claimed
      as device-tested or release-ready.

- [x] **LE-128 — Formal course and release gate**
    - Original formal course-completion and release-readiness gate is waived for current scope; no user approval or
      external evidence is required to continue local project work.
    - Result: Closed administratively, not passed. The full A1–B2 course gate remains unmet, matrix rows remain `Gap` or
      `Partial`, and no course-complete, learner-validated, Android-compatible or release-ready claim is made. Local
      technical verification remains independently tracked in LE-124 and LE-133.

- [x] **LE-129 — Revisit the AI/ASR ADR**
    - CANCELLED for current scope: existing NO-GO decisions stand; no AI/ASR provider, model or adapter work is
      authorized. Reopen only through a separate scope decision, not as a current dependency.

- [x] **LE-130 — Route-based Android daily word**
    - Result: The offline catalog contains 1,000 entries (175 words + 25 phrasal verbs per A1–C1 level). The
      implementation provides an opt-in Android notification at local noon, selects content from the saved route level
      without creating learning progress, and cancels its scheduled notifications when disabled. LE-130's software and
      catalog acceptance criteria are complete; Android device behavior remains unverified under the LE-127 scope
      waiver.
    - Evidence: `python Tools\Validate-Content.py --daily-word-catalog-only` passed on 18 December 2026: 1,000 entries,
      all five level quotas and eight localized reminder keys. The focused Unity 7000.0.0b1 EditMode `DailyWordTests`
      passed **8/8** in the previously recorded run. Source review confirms settings are opt-in and persisted,
      `ShowHome()` refreshes the schedule after lesson flow when no save is pending, and application resume refreshes it
      as well. An inventory check found unique IDs, no duplicate level/kind/term records, no unmatched compact headwords
      and no repeated phrasal-verb terms across levels. See `docs/VALIDATION.md` for checks and limitations.
    - Limits: The CMUdict revision is unpinned and IPA accuracy remains unverified; this is a documented accuracy
      limitation, not a required review gate. The focused Unity test was not rerun in this documentation-only
      continuation; no Unity compilation, build, actual Play, Android permission prompt or device delivery check was run
      here. Android build and real-device behavior remain unverified and are not current task gates. This closure does
      not certify CEFR
      proficiency, course completeness or release readiness; see `docs/VALIDATION.md` and `docs/ASSETS.md`.

- [x] **LE-131 — Words in Pictures and legacy artwork provenance**
    - Scope: Add an offline illustrated Dictionary view with English terms, authored Russian glosses, topic filtering
      and a route into My Words. Keep viewing separate from learning evidence and course progression.
    - Result: The current offline Dictionary has 868 illustrated cards across 11 topics, with English terms, Russian
      glosses, frequency ordering, search/filter and a route into My Words. Browsing remains separate from learning
      evidence and course progression. The catalog uses 787 Tabler Outline SVGs and displays the full MIT license and
      source credit in Settings. The former 746-card Twemoji catalog and legacy Flaticon copies remain outside Unity.
    - Evidence: Unity 7000.0.0b2 loaded all 787 Tabler SVGs as VectorImages with geometry. The focused picture-card
      PlayMode test and nine Vocabulary PlayMode tests passed; full content validation and all 31 validator tests
      passed. The SVGs, catalog and license occupy 536,895 bytes, or 275,079 bytes in a test ZIP. See
      `docs/VALIDATION.md` and `docs/ASSETS.md`.
    - Limits: Contributor and redistribution evidence for the original Flaticon PNGs remains unknown. The Tabler
      migration was checked in the Editor. Player size and physical-device layout were not measured.

- [x] **LE-132 — Offline pronunciation in the Dictionary and My Words**
    - Play the current English word or phrase using an installed offline system voice on Windows and Android. A new
      request replaces the previous one. Navigation and pause stop playback.
    - The implementation reuses the vocabulary-row UI and speech contract from Git. Windows uses desktop SAPI voices
      from Microsoft and Android selects an installed English voice whose engine reports embedded synthesis. The
      "Listen" action appears when an eligible voice is available.
    - On Unity 7000.0.0b1 the focused Dictionary and My Words PlayMode tests passed 9/9, including the speech controls,
      missing-voice visibility and save retry. Content validation passed, and Windows SAPI accepted local speech
      requests. The offline ARM64 debug build contains the Android speech bridge and TTS service query. See
      VALIDATION.md.
    - Result: Software implementation criteria are complete. Physical-device behavior and audible output were not
      assessed and are waived as current task requirements; this is not a hardware-compatibility or
      pronunciation-quality
      claim.

- [x] **LE-133 — Re-baseline and repair Unity regression suites**
    - Result: Closed after correcting stale regression expectations to match the current Reading exercises, authored
      mission/transfers catalog, skill-review state, Boot retry services and text-only diagnostics UI. Existing test
      coverage remains enabled; no assertions were weakened or tests disabled.
    - Evidence: Unity `7000.0.0b2` recompile succeeded; the full EditMode suite passed **394/394** and the full PlayMode
      suite passed **54/54** using isolated test save storage. Exact commands and result limits are recorded in
      `docs/VALIDATION.md`. A brief ordinary Play smoke loaded `Boot.unity` → `App.unity` and returned to a clean Boot
      scene; it used an in-memory isolated save override and created no save directory.
    - Limits: No Player build, real personal save or physical-device checks were run. These regression tests do not
      establish learner proficiency, course completion or release readiness.

- [x] **LE-134 — Publish the A1 starter block**
    - Result (19 December 2026): Closed. The first five existing draft A1 units by route order—`a1.introductions`,
      `a1.numbers-money`, `a1.question-words`, `a1.routines`, and `a1.services`—are now `validated`. Their stable IDs
      and
      authored exercises/answer sets were left unchanged because automated validation found no required content fix.
      `Tools/Build-Content.py` preserves these publication statuses, and the imported Unity catalog places them first in
      the non-draft A1 route, followed by the previously validated `a1.rainy-walk`.
    - Evidence: `python Tools\Validate-Content.py` passed (145 units / 3,170 exercises; 106 `draft`, 15 `validated`,
      24 `reviewed`); `python Tools\Test-ContentValidator.py` passed **31/31**; `python Tools\Audit-Course.py` passed
      (A1: 23 `draft`, 6 `validated`, 0 `reviewed`). Unity `7000.0.0b2` recompile was `up_to_date`, the focused
      `ContentPackDraftEligibilityTests` passed **5/5**, and the imported resource returned the six eligible A1 IDs in
      route order. Editor Play smoke reached `Boot.unity` → `App.unity` → clean `Boot.unity`; no current Console errors
      or warnings appeared during smoke, the original save override was restored, and no new save directory was created.
    - Limits: This is structural publication and route availability, not A1 or course completion, learner proficiency,
      learner-outcome evidence, or release readiness. No Player build or device check was performed.

- [x] **LE-135 — Expand the A2 publishable route**
    - Result (19 December 2026): Closed. The first six existing draft A2 units in catalogue route order—`a2.past`,
      `a2.last-weekend`, `a2.past-continuous`, `a2.plans`, `a2.invitations` and `a2.experience`—are now `validated`.
      Stable IDs, exercise IDs and authored answers are unchanged; automated validation found no content repairs to
      make.
      `Tools/Build-Content.py` records the same validated IDs.
    - Evidence: `python Tools\Validate-Content.py` passed (145 units / 3,170 exercises; 100 `draft`, 21 `validated`,
      24 `reviewed`); `python Tools\Test-ContentValidator.py` passed **31/31**; `python Tools\Audit-Course.py` passed
      with A2 at 22 `draft`, 13 `validated`, and 3 `reviewed` (16/38 non-draft). Unity `7000.0.0b2` recompiled with
      no errors and the focused `ContentPackDraftEligibilityTests` passed **6/6**; the imported resource confirmed the
      six units lead the eligible A2 route. See `docs/VALIDATION.md` for exact checks and limits.
    - Limits: This is structural publication and route availability, not A2 or course completion, learner proficiency,
      learner-outcome evidence, or release readiness. Editor Play, Player build and device checks were not run.

- [x] **LE-136 — Broaden mapped A1–B2 Reading/Writing practice**
    - Result (19 December 2026): Closed. Added two authored exercises for each A1–B2 Reading, Written Production and
      Written Interaction outcome, so all 12 now have four mapped exercises in four distinct stable contexts. Reading
      tasks use the Reading channel; writing tasks are typed open responses. Stable IDs and authored alternatives are
      recorded in the source builders and `LegacyProfileMappingManifest.json`; all 24 outcome rows retain their existing
      status (12 `Partial`, 12 `Gap`).
    - Evidence: Regenerated the general-life, V1C communication and V1D applied-B2 resources. `python
      Tools\Validate-Content.py` passed (145 units / 3,194 exercises; 100 `draft`, 21 `validated`, 24 `reviewed`);
      `python Tools\Test-ContentValidator.py` passed **31/31**; `python Tools\Audit-Course.py` passed with four mapped
      exercises/four contexts for every R/WP/WI outcome. Unity `7000.0.0b2` recompile was `up_to_date`, focused
      `SkillCatalogIndexTests` passed **16/16**, and Editor Play reached `App` from `Boot` before returning to clean
      `Boot`; Console ground truth was 0 current errors/warnings. Exact results are in `docs/VALIDATION.md`.
    - Limits: These are authored practice opportunities, not verified outcome mastery, actual learner transfer or
      delayed
      recall. The matrix remains `Partial` for Reading/Writing and `Gap` for Listening/Spoken outcomes. Full EditMode
      and
      PlayMode suites, Player build, device checks and learner trials were not run.

- [x] **LE-137 — Publish the B1 starter block**
    - Result (19 December 2026): Closed. The first six existing draft B1 units—`b1.duration`, `b1.conditions`,
      `b1.messages`, `b1.phrasal-actions`, `b1.phrasal-work` and `b1.collocations`—are now `validated`. Their stable
      IDs,
      exercise IDs and authored answers are unchanged; `Tools/Build-Content.py` records the same statuses.
    - Evidence: `python Tools\Validate-Content.py` passed (145 units / 3,194 exercises; 94 `draft`, 27 `validated`,
      24 `reviewed`); `python Tools\Test-ContentValidator.py` passed **31/31**; `python Tools\Audit-Course.py` passed
      with B1 at 19 `draft`, 8 `validated` and 10 `reviewed` (18/37 non-draft). Unity `7000.0.0b2` recompiled
      `up_to_date`; focused `ContentPackDraftEligibilityTests` passed **7/7** against the imported curriculum,
      confirming
      both the A2 and B1 starter routes. Exact checks and limits are in `docs/VALIDATION.md`.
    - Limits: This is structural publication and route availability, not B1 or course completion, learner proficiency,
      outcome mastery or release readiness. Editor Play, Player build, device checks and learner trials were not run.

- [x] **LE-138 — Expand the B1 publishable route**
    - Result (19 December 2026): Closed. `b1.word-deadlines`, `b1.phrasal-arrangements`, `b1.project-brief`,
      `b1.reported-update`, `b1.used-to` and `b1.travel-repair` are now `validated`. Their stable IDs, exercise IDs and
      authored answers are unchanged; `Tools/Build-Content.py` preserves their publication statuses.
    - Evidence: The updated route regression first reproduced the missing six entries (18 eligible B1 units instead of
      at least 24), then passed **7/7** focused EditMode tests against the imported Unity resource. Unity `7000.0.0b2`
      recompiled `up_to_date`; `python Tools\Validate-Content.py` passed (145 units / 3,194 exercises; 88 `draft`, 33
      `validated`, 24 `reviewed`); `python Tools\Test-ContentValidator.py` passed **31/31**; `python
      Tools\Audit-Course.py` passed with B1 at 13 `draft`, 14 `validated` and 10 `reviewed` (24/37 non-draft). The
      route test confirms the first 12 eligible B1 units in catalogue order. Exact checks and limitations are in
      `docs/VALIDATION.md`.
    - Limits: This is structural publication and route availability, not B1 or course completion, learner proficiency,
      outcome mastery or release readiness. Editor Play, Player build, device checks and learner trials were not run.

### 10. Project maintenance

Open tasks live in [TASKS.md](TASKS.md).

- [x] **LE-139 - Preserve the complete curriculum during a build**
    - Evidence: Two consecutive successful builds left the checked-in 145-unit, 3,194-exercise catalogue byte-identical.
      The published resource was preserved and the build left all 485 localization entries intact.
- [x] **LE-140 - Refactor session and presentation boundaries**
    - Evidence: Unity 7000.0.0b2 compiled successfully. EditMode passed 397/397, including the completed-checkpoint
      failing-write regression. PlayMode passed 54/54 with isolated saves.
      See [Validation](VALIDATION.md#current-verification).
- [x] **LE-141 - Align save-migration documentation and authored boot fallback**
    - Evidence: See [Validation](VALIDATION.md#current-verification).
- [x] **LE-142 - Replace partial types with feature presenters**
    - Evidence: Thirteen presenter types replace the `EverydayView` partial files under `Runtime/UI/Presenters`, while
      views are under `Runtime/UI/Views`. UI identifiers moved to `EverydayUi`, and `LessonCheckpointStore` replaces
      the `LessonSession` persistence partial. File GUIDs were kept.
      See [Validation](VALIDATION.md#current-verification).
- [x] **LE-143 - Share the UI save and retry operation**
    - Result (22 December 2026): `EverydayView.RunBusyAsync` now centralizes async UI operation lifecycle,
      exception handling and refresh callbacks for lesson saves and continuation, checkpoint discard, mission and
      back-from-lesson flows, as well as stories, personal vocabulary, transfers, settings and weekly review. `Busy`
      has a private setter; settings persistence retains its existing non-blocking behavior while using the shared
      helper.
    - Evidence: `Tools/Run-Checks.ps1 -Unity -SkipPlayMode` passed **9/9**, including EditMode **405/405**; the separate
      Unity PlayMode run passed **55/55** with no failures, skips or inconclusive results. `git diff --check` passed.
      See [Validation](VALIDATION.md#current-verification).
- [x] **LE-144 - Split oversized test fixtures**
    - Evidence: `Tools/Run-Checks.ps1 -Unity` passed **10/10**; EditMode **405/405** and PlayMode **55/55** (460 total),
      matching the prior suite distribution recorded under LE-149. Feature-specific fixtures remain in their original
      test assemblies, share `TestSupport`/`BootFlowTestBase`, and add no nested `.asmdef`. Two stale exact-count
      assertions now match the authored `b2.weigh-trade-offs` and `b1.clarify-requirements` data; content files were not
      changed. See [Validation](VALIDATION.md#current-verification).
    - Follow-up: Four V1A–V1D authored mission-catalog checks moved from `MissionSessionTests` to
      `MissionCatalogPlayabilityTests`; the new fixture passed **4/4** and the remaining `MissionSessionTests` passed
      **12/12** (16 total). The other mission flows, plan and checkpoint tests remain in `MissionSessionTests`. See
      [Validation](VALIDATION.md#current-verification).
- [x] **LE-145 - Add one local check entry point and CI**
    - Evidence: `Tools/Run-Checks.ps1` runs the content checks and, with `-Unity`, both suites in the open Editor or in
      batch mode. `.github/workflows/content-checks.yml` runs the content checks on push and pull request; the workflow
      has not run on GitHub yet. See [Validation](VALIDATION.md#current-verification).
- [x] **LE-146 - Move content authoring sources into data files**
    - Evidence: 145 unit files under `Content/Units`, route order in `Content/Course.json` and placement data in
      `Content/Placement*.json` replace 61 Python authoring modules and pack builders. `Build-Content.py` assembles them
      byte-identically and refuses dropped exercise IDs; mission builders were out of scope. See [Validation](VALIDATION.md#current-verification).
- [x] **LE-147 - Remove unused template packages**
    - Evidence: Twelve packages were removed. No linked module, asmdef, scene or asset referenced them; URP and its
      built-in 2D renderer, the Input System and mobile notifications stay. See [Validation](VALIDATION.md#current-verification).

- [x] **LE-148 (P2) - Measure content load cost**
    - Result (22 December 2026): One Editor boot measured 178.988 ms and 32.392 MiB allocated; one Windows x64 Player
      boot measured 161.022 ms and 32.311 MiB allocated. No CEFR split was warranted.
    - Evidence: Per-resource loading/deserialization and curriculum validation measurements, retained managed-heap
      deltas, and environment details are recorded in [Validation](VALIDATION.md#current-verification).
    - Limits: One sample per environment. The Editor process was already running; the Player used `-batchmode -nographics`.
      The Player log includes two DNS errors for Unity cloud endpoints. No Android or device measurement was run.

- [x] **LE-149 - Deepen B1 and B2 practice**
    - Evidence: 59 shallow B1/B2 units gained 34 lexical targets and 7 practice cards each. Mean depth is 46.5 (B1) and
      46.0 (B2) cards per unit against 38.4 for A2 (median 49). Three B1 units remain `draft`. See
      [Validation](VALIDATION.md#current-verification).
- [x] **LE-150 - Publish remaining draft units, missions and stories**
    - Evidence: All 88 draft units, five draft missions and their five transfer variants are `validated` after passing
      the content validator, including the LE-151 text check. Eight new stories (two each for A1, A2, B2 and C1) were
      authored and the two draft B1 stories published; the validator enforces two non-draft stories per level and the
      GDD word targets. `validated` is an automated status, not editorial review. See [Validation](VALIDATION.md#current-verification).
- [x] **LE-151 - Add a local English text check**
    - Evidence: `Tools/EnglishTextCheck.py` checks words against `VocabularyReference.json`, `DailyWordCatalog.json`
      and the reviewed `Content/EnglishWords.txt`, and flags duplicate answers or prompts, over-long answers, repeated
      words, stray spaces and typed contractions without an expanded alternative. It fixed two redundant answers, one
      174-character exact-typed answer (now an open response), 50 apostrophe duplicates and 33 typed answers that
      rejected the full form. See [Validation](VALIDATION.md#current-verification).
- [x] **LE-152 - Decide listening scope in the GDD**
    - Evidence: The GDD excludes listening from coverage, level and completion claims, and the validator rejects the
      `Listening` mode or channel in authored content. See [Validation](VALIDATION.md#current-verification).
- [x] **LE-153 (P2) - Verify Player builds**
  - Result: The Windows x64 Player reached the App home screen with an isolated save path; Android Player build and
    narrow/landscape responsive PlayMode layouts succeeded.
  - Evidence: Unity `7000.0.0b2` `ResponsiveLayoutPlayModeTests` passed **3/3**. The Windows x64 build succeeded with
    **0 errors**, **8 warnings** and size **154,514,592 bytes**; the Android APK succeeded with **0 errors**, **10 warnings**
    and size **1,334,055,837 bytes**. The headless Windows Player emitted `LE153_SMOKE_READY` when the authored
    `homeScreen` became visible and exited with code **0**; it used an isolated save path and created no save files. See
    [Validation](VALIDATION.md#current-verification).
  - Limits: The PlayMode tests set UI root sizes, not a physical display; the Windows smoke used `-nographics`; Android
    was built but not installed on a device. Unity cloud endpoint DNS errors were logged during the Windows smoke.

- [x] **LE-154 - Consolidate project documentation**
  - Result: Archived historical validation by milestone, reduced closed backlog entries to outcomes/evidence/limits, and
    translated remaining explanatory prose while preserving Russian learner-facing examples and UI labels.
  - Evidence: `docs/VALIDATION.md` has milestone archive headings; the descriptive prose in `docs/03_LEARNING_DESIGN.md`
    and `docs/06_TECH_DESIGN.md` is English, as is backlog prose. `git diff --check` passed.
  - Limits: Documentation-only; Unity, runtime tests and Player/device checks were not run.

- [x] **LE-157 - Keep Today focused and Practice separate**
    - Result (21 December 2026): Implemented. Plan goal and composition, time choices and the course-progress summary
      are grouped behind “План и прогресс”. The Practice catalog no longer shares a scroll surface with Today.
    - Evidence: Unity `7000.0.0b2` recompiled with no compile errors. PlayMode `BootFlowTests` passed **55/55** with
      isolated saves, including Today/Practice separation, details toggling and the onboarding route. `Tools/Validate-Content.py`
      passed (145 units / 3,320 exercises). See [Validation](VALIDATION.md#current-verification).
    - Limits: No Player build, device verification or screenshot review was run.
- [x] **LE-158 - Keep optional personal vocabulary out of main navigation**
    - Result: Personal vocabulary remains optional and accessible from Practice; its primary navigation tab was removed
      while the existing screen, transfer tools and saved data were preserved.
    - Evidence: GDD and UX/UI now describe personal vocabulary as optional. Removed its primary navigation tab while
      retaining the Practice entry point, existing screen, transfer tools and saved data. The focused PlayMode test
      passed **1/1** and the full PlayMode `BootFlowTests` passed **53/53**, verifying the three tabs, Practice access
      and navigation while a personal entry is unsaved. See [Validation](VALIDATION.md#current-verification).
- [x] **LE-159 - Keep Today plan visible and add a compact course roadmap**
    - Result (22 December 2026): Implemented. Today keeps its route goal, plan composition, time budget and compact
      course summary visible without a reveal/hide control. Progress opens with the ordered course roadmap before the
      existing weekly review and skill evidence.
    - Evidence: Unity `7000.0.0b2` PlayMode `TodayOverviewPlayModeTests` passed **2/2**,
      `MainNavigationPlayModeTests` passed **2/2**, and `ProgressDashboardPlayModeTests` passed **1/1** with isolated
      saves. The navigation test opened Progress and confirmed that its roadmap list is populated; row order is sourced
      from `Curriculum.units`. The Console reported no current errors; PlayMode teardown emitted one Unity Entities
      warning about unloading the last loaded `App.unity` scene. See [Validation](VALIDATION.md#current-verification).

- [ ] **LE-216 - Publish on Google Play.**
    - Done 22 December 2026: package `com.rd.learnenglish`, target API 36, app icon, `Android/Build release AAB` menu,
      store graphics and texts in `Store/`. Scripts compiled in Unity `7000.0.0b2` with zero console errors.
    - Android icon follow-up (31 December 2026): Unity `PlayerSettings.GetPlatformIcons` confirmed that all six Android
      adaptive launcher slots reference `Assets/_Project/Art/AppIcon.png` for foreground and background. No new AAB,
      merged-manifest or device-icon check was run; release verification and resubmission remain open. See
      [Validation](VALIDATION.md#android-launcher-icon-mapping).
    - Not run: release bundle build, merged manifest check, physical device.
    - Open: upload keystore, release bundle, device check, sending the changes for review.
    - Privacy policy published at https://denispavlenko7610.github.io/fox-english/privacy.html.
    - Play Console: app created as a draft; store listing, category and contact email, content rating and every App content declaration saved. Nothing
      was sent for review.

- [x] **LE-155 - Stabilize flaky PlayMode tests**
    - Evidence: PlayMode save reads retry while an atomic replace is in progress, and the mission keyboard test waits for
      layout. The full suite passed **55/55** three consecutive times. See [Validation](VALIDATION.md#current-verification).
- [x] **LE-156 - Show course progress consistently**
    - Evidence: Practice now derives recalled and delayed cards from the same Core `CourseProgress` model as Home, lesson,
      result and Progress. `CourseProgressTests` cover tiers, totals and session gains within EditMode **405/405**.
    - Limits: No screenshot or manual Play review.
- [x] **LE-187 - Publish the remaining draft B1 units and missions**
    - Evidence: `b1.share-experience`, `b1.disagree-politely`, `b1.meeting-summary` and three missions with their
      transfers, returned to `draft` by commit `c03300b`, are `validated` again; content checks and both Unity suites
      pass. `validated` is an automated status, not editorial review.

- [x] **LE-160 - Keep one resumable checkpoint.** When the two save slots hold different plans, the one planned later
  wins; unordered plans remain a conflict. Evidence: `CheckpointChoiceTests`.
- [x] **LE-161 - A failed settings save does not block navigation.** A damaged settings file is shown as read-only.
- [x] **LE-162 - Legacy focus migration is persisted on Boot.**
- [x] **LE-163 - Closing Settings returns to the story screen.**
- [x] **LE-164 - Cover weekly-review persistence while practicing pairs.**
  - Evidence: `MatchingPairPlayModeTests` passed **2/2** in Unity `7000.0.0b2`, including
    `MatchingPairsCompleteWhileWeeklyReviewWriteIsHeld`; the held write remains pending through pairs completion and is
    released in test cleanup. See [Validation](VALIDATION.md#current-verification).
- [x] **LE-165 - Recover from a damaged profile.** After confirmation Boot moves the damaged slot and its backup into a
  `damaged-<timestamp>` folder and starts again. Evidence for LE-161–LE-163 and LE-165: `SaveRecoveryPlayModeTests`.
- [x] **LE-166 - Fix broken phrasal examples.** Four review contexts rewritten; `Validate-Content.py` rejects a pronoun
  or bare demonstrative after listed separable phrasal verbs.
- [x] **LE-167 - Remove wiki markup from dictionary glosses.** 320 entries cleaned; the importer strips it and the
  validator rejects it.
- [x] **LE-205 - Decide a dictionary filter.**
  - Decision: review imported entries by sense before bundling. Exclude slurs, personal insults and sexually explicit
    senses. Retain relevant neutral senses and neutral practical vocabulary.
  - Acceptance: the Dictionary policy in the GDD defines the review point and applies to bundled search, suggestions
    and practice. This task records the decision. It does not audit the existing corpus.
- [x] **LE-168 - Handle async UI failures with recovery.** Async operations log full exception details; mission,
  vocabulary and view continuations route failures to retryable or safe UI states. See
  [Validation](VALIDATION.md#current-verification).
- [x] **LE-169 - Count only active practice time.** Practice time stops after 60 seconds without input and remains
  suspended after focus loss or app pause until new user interaction.
  - Evidence: Unity `7000.0.0b2` `WeeklyReviewTests` passed **9/9**, `MatchingPairPlayModeTests` passed **4/4**, and the
    combined EditMode+PlayMode suite passed **475/475**. The pre-fix fake-clock regression reproduced **120 seconds**
    against the expected **60 seconds**. See [Validation](VALIDATION.md#current-verification).
  - Limits: No Player build, device verification or separate manual Play check.
- [x] **LE-170 - Show denied notification permission.** The reminder toggle reflects effective OS permission; denial or
  revocation cancels notifications and returns the saved setting to off with system-settings guidance.
  - Evidence: Unity `7000.0.0b2` `DeniedPermissionDoesNotScheduleNotifications` failed when the permission guard was
    removed and passed **1/1** after it was restored; the combined EditMode+PlayMode suite passed **478/478**. The
    suite includes PlayMode coverage for denied permission and permission revocation. `Tools/Validate-Content.py`
    passed. See [Validation](VALIDATION.md#current-verification).
  - Limits: No Android Player build, device permission-dialog or notification-delivery verification.
- [x] **LE-171 - Do not rebuild 365 reminders on every launch.** Identical in-session schedules are skipped; launch/resume
  rebuilds yield after each batch of 32 notification operations.
  - Evidence: Unity `7000.0.0b2` `DailyWordScheduleWorkSpreadsAcrossFrames` reproduced the previous single-frame work and
    passed **1/1** after batching; `DailyWordTests` passed **9/9**, `TodaySettingsPlayModeTests` passed **5/5**, and the
    combined EditMode+PlayMode suite passed **479/479**. See [Validation](VALIDATION.md#current-verification).
  - Limits: No Android Player build, device performance measurement or notification-delivery verification.
- [x] **LE-172 - Decide learning-progress export.** Learning progress remains local; no whole-profile export/import or
  v1-to-v2 migration is shipped. The uncomposed transfer and migration prototypes were removed; personal-vocabulary
  transfer remains separate.
  - Evidence: Unity `7000.0.0b2` recompiled with no compilation failure; `SkillProfileRepositoryTests` passed **8/8** and
    the combined EditMode+PlayMode suite passed **470/470** with no failed, skipped or inconclusive tests.
    `Tools/Validate-Content.py` passed. No runtime references remain to the removed transfer/migration services.
    See [Validation](VALIDATION.md#current-verification).
  - Limits: No Player build or device verification. Existing v1 and v2 saves remain separate and are not migrated.
- [x] **LE-173 - Keep the plan focus in checkpoints.** Checkpoints preserve the complete plan, including its optional
  study focus, across save and restore.
  - Evidence: Unity `7000.0.0b2` `PlannedCheckpointRetainsFocusAcrossSaveAndRestore` reproduced the missing `work` focus
    before the fix and passed **1/1** after it. `PlannedSessionExecutionTests` passed **5/5**, `SessionCheckpointTests`
    passed **8/8**, and the combined EditMode+PlayMode suite passed **471/471** with no failed, skipped or inconclusive
    tests. `Tools/Validate-Content.py` passed. See [Validation](VALIDATION.md#current-verification).
  - Limits: No Player build or device verification.
- [x] **LE-174 - Validate the vocabulary catalog outside Presentation.** Boot loads and validates the picture vocabulary
  catalog, then injects the validated model into `EverydayView`; Presentation no longer loads or parses the catalog.
  - Evidence: Unity `7000.0.0b2` `PictureVocabularyCatalogTests` passed **5/5**, the picture vocabulary PlayMode flow
    passed **1/1**, and the combined EditMode+PlayMode suite passed **476/476** with no failed, skipped or inconclusive
    tests. `Tools/Validate-Content.py` passed. See [Validation](VALIDATION.md#current-verification).
  - Limits: No Player build or device verification. Two expected Console errors came from partial-Boot and damaged-profile
    recovery fixtures.
- [x] **LE-175 - Show localized boot errors only.** Boot initialization and damaged-save recovery show the localized
  generic error or authored fallback; exception details remain in the Unity log.
  - Evidence: Unity `7000.0.0b2` recompiled without errors. `ContentPackManifestTests` passed **10/10** and
    `BootRetryAfterPartialInitializationCreatesOneOwner` passed **1/1**. Both regressions reproduced the raw diagnostic
    text in their respective UI/error formatter before the fix. See [Validation](VALIDATION.md#current-verification).
  - Limits: No Player build or device verification.
- [x] **LE-176 - Complete keyboard shortcuts.** Escape leaves Progress; top-row and keypad 1–4 submit the matching visible
  multiple-choice option.
  - Evidence: Unity `7000.0.0b2` recompiled successfully. `ExerciseInteractionPlayModeTests` passed **10/10**, including
    all top-row choices and a keypad number; `MainNavigationPlayModeTests` passed **3/3**. The Escape and Alpha1 tests
    reproduced the missing behavior before the fix. See [Validation](VALIDATION.md#current-verification).
  - Limits: No full EditMode/PlayMode suite, Player build, device verification or graphical review.
- [x] **LE-177 - Show visible keyboard focus in every theme.** Toggle, DropdownField, Foldout and scrollable screens use a
  2px theme-accent focus border; all nine authored ScrollViews are keyboard tab stops.
  - Evidence: Unity `7000.0.0b2` `VisibleFocusPlayModeTests` failed **1/1** before the fix and passed **1/1** afterwards,
    checking all four control categories in five themes and every ScrollView tab stop. `SettingsThemePlayModeTests` passed
    **1/1** and `ResponsiveLayoutPlayModeTests` passed **3/3**. See [Validation](VALIDATION.md#current-verification).
  - Limits: No full EditMode/PlayMode suite, Android Player, physical device or screenshot review.
- [x] **LE-178 - Distinguish answer feedback without color.** Correct choices and matched pairs show `✓`; selected incorrect
  choices and temporary mismatches show `×`.
  - Evidence: Unity `7000.0.0b2` recompiled without errors. `ChoiceFeedbackUsesTextMarkers`,
    `MatchingPairsLockEachRightPairAndSaveOneGuidedAttempt` and `AWrongPairIsMarkedCountedAndSavedAsAMistake` passed
    **1/1** each; the affected `ExerciseInteractionPlayModeTests` and `MatchingPairPlayModeTests` fixtures passed **11/11**
    and **4/4**. The choice and matched-pair checks reproduced missing markers before the fix. See
    [Validation](VALIDATION.md#current-verification).
  - Limits: No full EditMode/PlayMode suite, Player build, physical-device check or screenshot review.
- [x] **LE-179 - Audit text contrast in all themes.** Enabled text pairings meet the 4.5:1 minimum across all five theme
  palettes; low-contrast tertiary text and button-label colors were adjusted.
  - Evidence: Unity `7000.0.0b2` `BodyTextMeetsContrastTargetAcrossAllThemes` passed **1/1**. Measured theme minima were
    Midnight **5.03:1**, Ocean **5.24:1**, Forest **5.23:1**, Ember **5.24:1**, and Daylight **5.11:1**; zero tested
    pairings fell below 4.5:1. See [Validation](VALIDATION.md#current-verification).
  - Limits: No full test suite, Player build, physical-device check or screenshot review. Illustration contrast uses the
    CSS tint's brightest possible output, not rendered-pixel sampling.
- [x] **LE-182 - Require a local Unity EditMode gate.** Until the Unity Test Framework runs in CI, the documented local
  gate is `.\Tools\Run-Checks.ps1 -Unity -SkipPlayMode`.
  - Evidence: `.github/workflows/content-checks.yml` runs `Tools/Run-Checks.ps1` without `-Unity`; the validation record
    now specifies the required local command and its Editor/batch-mode behavior. The previous recorded run passed **9/9**,
    including Unity `7000.0.0b2` EditMode **405/405**. See [Validation](VALIDATION.md#current-verification).
  - Limits: This session did not run Unity tests because the connected Editor did not answer its status request; CI still
    does not execute Unity EditMode tests.
- [x] **LE-218 - Make the content gate green.** The 12 answer-feedback labels use a class query within their owning
  button; UXML `name` attributes remain globally unique.
  - Evidence: Both `Tools/Validate-Content.py` and `Tools/Build-Content.py --check` passed; the latter confirmed
    `Curriculum.json` is up to date. `Tools/Test-ContentValidator.py` passed **44/44**, including a negative XML fixture
    that rejects a duplicate name. See [Validation](VALIDATION.md#le-218-content-gate).
  - Limits: Unity compilation and the affected PlayMode fixtures were not run because the connected Editor status request
    timed out. No Player build or device check.
- [x] **LE-219 - Long-run learning simulation.** `LongRunPlanTests` runs daily Today sessions with in-memory
  repositories and fixed seed: 45 days at 5 minutes, 90 days at 10 and at 15 minutes with 20% errors.
- [x] **LE-220 - Advance the Today route** to the next topic in level order once the route topic has no unseen card.
- [x] **LE-221 - Keep new Today cards near the learner's level**: they come from the route topic and the topics after it.
- [x] **LE-222 - Balance new cards against the review load** with the thresholds recorded in the GDD; the user chose course pace over a bounded queue.
- [x] **LE-223 - Fill the chosen time** when few or no reviews are due.
- [x] **LE-224 - Let "Repeat" take several cards from one topic** up to its cap.
- [x] **LE-225 - Make every authored can-do attainable**: the first unassisted typed recall after all cards were attempted
  confirms it once, including a later review (`confirmedLessons` in the profile).
- [x] **LE-226 - One minor-typo rule**: an attempt that neither advances nor resets the schedule.
- [x] **LE-228 - Replace 28 A0 cards that showed their own answer** with a Russian meaning; a validator rule rejects it.
  - Evidence for LE-219 to LE-226 and LE-228: see [Validation](VALIDATION.md#phase-1-learning-flow-le-219-to-le-228).
  - The full PlayMode suite passed **79/79**. Limits: no manual live Play, Player build or device check.
- [x] **LE-227 - Drop only the affected step after a My Words change.** A changed or deleted entry removes its own steps from
  the paused plan; the rest resumes, also after a restart.
  - Decision: every step of that entry goes, answered or not, so an old answer never queues a repair with new text. Attempts
    in the learning profile stay. A plan with no steps and no mission left is forgotten.
  - Evidence: EditMode **713/713**, PlayMode **88/88**. See [Validation](VALIDATION.md#le-227-paused-plan-after-a-my-words-change).
  - Limits: no manual live Play, Player build or device check.
- [x] **LE-238 - Keep navigation consistent.** One marked section, tabs on every Practice tool and one Back rule, also for Escape.
  - Decision: only a lesson, the placement check and the My Words entry form hide the tabs; Settings stay available there and
    return to the same question. Back names its destination and goes up one level. The rules are in
    [UX](05_UX_UI.md#moving-between-screens).
  - Fixed on the way: a blank screen after story, Settings, Progress; placement answers lost by opening Settings; "choose the
    level myself" after placement opening Today; a dictionary lesson naming the wrong return after an answer.
  - Evidence: EditMode **743/743**, PlayMode **94/94**. See [Validation](VALIDATION.md#le-238-consistent-navigation).
  - Limits: no Player build, device check or manual live Play. Android Back is LE-239.
- [x] **LE-191 - Fix doubled punctuation**: 616 cards; a validator rule rejects it.
- [x] **LE-201, LE-258 - Vary A2-B2 formats**: at most three identical prompts in a row, checked by the validator and a test.
- [x] **LE-229 - Open Today at the top.** **LE-233 - Compact lesson header.** **LE-237 - Enter finishes the finished plan.**
- [x] **LE-234 - Show the learner's answer beside the correct one** with marked word differences.
- [x] **LE-236 - Topic completion inside a Today plan is a short note.**
- [x] **LE-268 to LE-271 - First slice of varied exercises**: recognition before recall (about 1,381 generated choices),
  matching at every level, 68 situational replies and the run limit.
- [x] **LE-286 - Number keys on choices**: a 1 to 4 badge on every option.
- [x] **LE-287 - Fix the clipped bottom edge.** The app content now reserves a 24px bottom clearance in desktop and compact layouts.
  - Evidence: Unity `7000.0.0b2` `ResponsiveLayoutPlayModeTests` passed **5/5**; the Progress screen is checked at `1280×720` and `600×720`. Console ground truth: zero errors and no UXML/USS import warnings.
  - Limits: No Player build, device run or screenshot review. Four current warnings concern ECS scene unloading and the Android plugin importer serialization version.
- [x] **LE-288 - Describe a topic before it starts.** The selected-topic preview lists available activity formats, lesson count and a rough, non-binding duration estimate.
  - Priority at selection: Medium.
  - Evidence: Unity `7000.0.0b2` PlayMode `TopicPreviewShowsActivitiesLessonCountAndApproximateTime` passed **1/1** after asset refresh; `TopicNavigationPlayModeTests` passed **7/7**. `Validate-Content.py` and `Test-ContentValidator.py` passed; `git diff --check` is recorded in Validation.
  - Limits: No full Unity suite, Player build, device run or screenshot review.
- [x] **LE-289 - Resume honestly.** Today previews the saved topic, goal and current step from a paused exercise plan; Continue resumes that checkpoint instead of rebuilding the plan.
  - Priority at selection: Medium.
  - Evidence: Unity `7000.0.0b2` `script recompile` returned `up_to_date`; at the compile check, Console ground truth reported zero errors and no compilation failure. `BootExplanationAnswerHintPersistenceAndRestart` and `RestartAfterPlanCommitResumesNextStepWithoutCountingAgain` passed **1/1** each. See [Validation](VALIDATION.md#le-289-paused-plan-preview).
  - Limits: Stopping Play Mode afterward produced two Test Runner shutdown errors; the focused test results had passed before this. No full Unity suite, Player build, device run or screenshot review.
- [x] **LE-290 - List new words on the result screen.** Finished authored lessons and finite plans show distinct new vocabulary pairs; one optional action adds the selected pairs to My Words in a single save without creating learning evidence.
  - Priority at selection: Medium.
  - Evidence: Unity `7000.0.0b2` script compilation completed with `failed: false` and `compilationFailed: false`. `Tools/Validate-Content.py`, `Tools/Test-ContentValidator.py` (49/49), and `git diff --check` passed. Batch-save and result-screen regression tests were added.
  - Limits: No trustworthy LE-290 Unity test verdict: async run `e123363f90104a5cb5c6bbd146bb7f3d` remained active without a summary; it was not cancelled. A Console `NullReferenceException` in `VocabularyPresenter.cs:497` occurred during that run and was not attributed to LE-290. No Player build or device run.
- [x] **LE-294 - New look with ten themes**, illustrated banners and a direct theme button. Restyled by LE-300.
- [x] **LE-295 - Fox companion**: greetings, format tips, answer reactions, a voluntary hint on press and idle activities.
- [x] **LE-296 - Milestones and theme of the week**: 12 milestones from saved evidence and a weekly postcard.
- [x] **LE-297 - Sounds and effects**: seven CC0 clips, card motion and reward toast; switches for sound and motion.
- [x] **LE-298 - Dialogue level**: a Today dialogue is never harder than the cards of its plan.
- [x] **LE-299 - Complete a lesson inside a Today plan before advancing.** The short-note path skipped `CompleteLesson`, so
  "Next" failed after a lesson ended; found by `PlanResultShowsCanDoConfirmedByIndependentTypedRecall`.
- [x] **LE-300 - Modern anime style for adults**: livery scenes per theme, five dialogue partners with three expressions on
  dialogue cards and missions, a redrawn fox with eight calm activities, Exo 2 and Inter, neutral cards, no confetti.
- Evidence for this group: see [Validation](VALIDATION.md#new-look-fox-and-varied-exercises-le-268-to-le-299).
- [x] **LE-285 - Name the hint button plainly.** The four hint action labels now start with `Подсказка:`.
  - Evidence: `Tools/Validate-Content.py` passed. See [Validation](VALIDATION.md#le-285-hint-button-labels).
- [x] **LE-267 - Correct document sizes in `AGENTS.md`.** The listed sizes now match the current documents within 10%.
  - Evidence: measured `docs/VALIDATION.md`, `docs/09_FULL_BACKLOG.md`, `docs/06_TECH_DESIGN.md` and `docs/02_GDD.md` as 294, 140, 51 and 64 KiB (rounded). See [Validation](VALIDATION.md#le-267-document-sizes).
- [x] **LE-211 - Remove one-off scripts.** Deleted `Tools/Build-V1C-Missions.py`, `Tools/Build-V1D-Missions.py` and
  `Tools/Convert-AudioToText.py`; no callers remain in `Tools`, `.github` or `Assets`.
  - Evidence: `python Tools/Validate-Content.py` passed. See [Validation](VALIDATION.md#le-211-one-off-script-cleanup).
- [x] **LE-215 - Record the `ListView` exception.** `docs/06_TECH_DESIGN.md` records that Progress creates its `ListView`
  rows at run time through `ProgressPresenter`; all other screen hierarchy is authored in UXML.
  - Evidence: `git grep -l ListView -- Assets/_Project/Runtime` listed only `Everyday.uxml` and `ProgressPresenter.cs`. See
    [Validation](VALIDATION.md#le-215-listview-exception).
- [x] **JL-001 - `a0.my-name`: answer that stands out by length.** The incorrect options for `a0.my-name.10` are now
  comparable in length to the correct answer.
  - Evidence: `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date.
    See [Validation](VALIDATION.md#jl-001-answer-that-stands-out-by-length).
- [x] **JL-002 - `a1.bus-stop`: can-do statements.** Added one Russian can-do statement with an English example for each of
  the unit's five lessons.
  - Evidence: `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date.
    See [Validation](VALIDATION.md#jl-002-a1bus-stop-can-do-statements).
- [x] **JL-003 - `a1.bus-vocabulary`: can-do statements.** Added one Russian can-do statement with an English example for each
  of the unit's four lessons.
  - Evidence: `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date.
    See [Validation](VALIDATION.md#jl-003-a1bus-vocabulary-can-do-statements).
- [x] **JL-004 - `a1.classroom`: can-do statements.** Added one Russian can-do statement with English examples for each of
  the unit's five lessons.
  - Evidence: `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date.
    See [Validation](VALIDATION.md#jl-004-a1classroom-can-do-statements).
- [x] **JL-005 - `a1.contact-details`: can-do statements, hints that give the answer.** Added six lesson-specific can-do
  statements and rewrote the hints for `.03` (including its review context) and `.04` to avoid giving the answer.
  - Evidence: `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date.
    See [Validation](VALIDATION.md#jl-005-a1contact-details-can-do-statements-and-hints).
- [x] **JL-006 - `a1.dates-and-days`: can-do statements.** Added one lesson-specific Russian can-do statement with an
  English example for each of the unit's five lessons.
  - Evidence: `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; all statements are within
    the 110-character limit and `Curriculum.json` is up to date. See [Validation](VALIDATION.md#jl-006-a1dates-and-days-can-do-statements).
- [x] **JL-007 - `a1.everyday-expressions`: can-do statements.** Added one lesson-specific Russian can-do statement with
  an English example for each of the unit's four lessons.
  - Evidence: `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; all statements are within
    the 110-character limit and `Curriculum.json` is up to date. See [Validation](VALIDATION.md#jl-007-a1everyday-expressions-can-do-statements).
- [x] **JL-008 - `a1.everyday-phrasal`: can-do statements.** Added one lesson-specific Russian can-do statement with
  English examples for each of the unit's four lessons.
  - Evidence: `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; all statements are within
    the 110-character limit and `Curriculum.json` is up to date. See [Validation](VALIDATION.md#jl-008-a1everyday-phrasal-can-do-statements).
- [x] **JL-009 - `a1.everyday-words`: can-do statements.** Added one lesson-specific Russian can-do statement with
  English examples for each of the unit's four lessons.
  - Evidence: `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; all statements are within
    the 110-character limit and `Curriculum.json` is up to date. See [Validation](VALIDATION.md#jl-009-a1everyday-words-can-do-statements).
- [x] **JL-010 - `a1.family-people`: can-do statements.** Added one lesson-specific Russian can-do statement with an
  English example for each of the unit's five lessons.
  - Evidence: `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; all statements are within
    the 110-character limit and `Curriculum.json` is up to date. See [Validation](VALIDATION.md#jl-010-a1family-people-can-do-statements).
- [x] **JL-011 - `a1.food-shopping`: can-do statements.** Added one lesson-specific Russian can-do statement with an
  English example for each of the unit's five lessons.
  - Evidence: `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; all statements are within
    the 110-character limit and `Curriculum.json` is up to date. See [Validation](VALIDATION.md#jl-011-a1food-shopping-can-do-statements).
- [x] **JL-012 - `a1.getting-around`: can-do statements.** Added one lesson-specific Russian can-do statement with an
  English example for each of the unit's four lessons.
  - Evidence: `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; all statements are within
    the 110-character limit and `Curriculum.json` is up to date. See [Validation](VALIDATION.md#jl-012-a1getting-around-can-do-statements).
- [x] **JL-014 - `a1.home-essentials`: can-do statements.** Added one lesson-specific Russian can-do statement with an
  English example for each of the unit's four lessons.
  - Evidence: `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date.
    See [Validation](VALIDATION.md#jl-014-a1home-essentials-can-do-statements).
- [x] **JL-015 - `a1.introductions`: can-do statements.** Added one lesson-specific Russian can-do statement with an
  English example for each of the unit's five lessons.
  - Evidence: `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; all statements are within
    the 110-character limit and `Curriculum.json` is up to date. See [Validation](VALIDATION.md#jl-015-a1introductions-can-do-statements).
- [x] **JL-016 - `a1.meet-up`: can-do statements, hints that give the answer.** Added one lesson-specific Russian can-do
  statement with an English example for each of the unit's six lessons and rewrote the answer-revealing hints for `.01`
  and `.04`.
  - Evidence: `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; all statements are within
    the 110-character limit and `Curriculum.json` is up to date. See [Validation](VALIDATION.md#jl-016-a1meet-up-can-do-statements-and-hints).
- [x] **JL-017 - `a1.numbers-money`: can-do statements.** Added one lesson-specific Russian can-do statement with an
  English example for each of the unit's five lessons.
  - Priority assigned when selected: Medium.
  - Evidence: the targeted count, infinitive, lesson-example and length check, `Build-Content.py`, `Validate-Content.py`
    and `Build-Content.py --check` passed; all statements are within the 110-character limit and `Curriculum.json` is up
    to date. See [Validation](VALIDATION.md#jl-017-a1numbers-money-can-do-statements).
- [x] **JL-018 - `a1.opening-hours`: can-do statements.** Added one lesson-specific Russian can-do statement with an
  English example for each of the unit's six lessons.
  - Priority assigned when selected: Medium.
  - Evidence: the targeted count, infinitive, lesson-example and length check, `Build-Content.py`, `Validate-Content.py`
    and `Build-Content.py --check` passed; all statements are within the 110-character limit and `Curriculum.json` is up
    to date. See [Validation](VALIDATION.md#jl-018-a1opening-hours-can-do-statements).
- [x] **JL-019 - `a1.ordering-food`: can-do statements.** Added one lesson-specific Russian can-do statement with an
  English example for each of the unit's four lessons.
  - Evidence: `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; all statements start with
    an infinitive, are within the 110-character limit, and `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-019-a1ordering-food-can-do-statements).
- [x] **JL-020 - `a1.public-transport-actions`: can-do statements.** Added one lesson-specific Russian can-do statement
  with an English example for each of the unit's four lessons.
  - Priority assigned when selected: Medium.
  - Evidence: the targeted count, infinitive, lesson-example and length check, `Build-Content.py`, `Validate-Content.py`
    and `Build-Content.py --check` passed; all statements are within the 110-character limit and `Curriculum.json` is up
    to date. See [Validation](VALIDATION.md#jl-020-a1public-transport-actions-can-do-statements).
- [x] **JL-021 - `a1.question-words`: can-do statements.** Added one lesson-specific Russian can-do statement with an
  English example for each of the unit's five lessons.
  - Evidence: `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; all statements are within
    the 110-character limit and `Curriculum.json` is up to date. See [Validation](VALIDATION.md#jl-021-a1question-words-can-do-statements).
- [x] **JL-023 - `a1.routines`: can-do statements.** Added one lesson-specific Russian can-do statement with an English
  example for each of the unit's five lessons.
  - Evidence: `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; all statements are within
    the 110-character limit and `Curriculum.json` is up to date. See [Validation](VALIDATION.md#jl-023-a1routines-can-do-statements).
- [x] **JL-024 - `a1.services`: can-do statements.** Added one lesson-specific Russian can-do statement with an English
  example for each of the unit's five lessons.
  - Evidence: `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; all statements are within
    the 110-character limit and `Curriculum.json` is up to date. See [Validation](VALIDATION.md#jl-024-a1services-can-do-statements).
- [x] **JL-025 - `a1.shop-size`: can-do statements.** Added one lesson-specific Russian can-do statement with an English
  example for each of the unit's six lessons.
  - Priority assigned when selected: Medium.
  - Evidence: the targeted lesson-example, infinitive and length check, `Build-Content.py`, `Validate-Content.py` and
    `Build-Content.py --check` passed; all statements are within the 110-character limit and `Curriculum.json` is up to
    date. See [Validation](VALIDATION.md#jl-025-a1shop-size-can-do-statements).
- [x] **JL-027 - `a1.weekend-hobbies`: can-do statements.** Added one lesson-specific Russian can-do statement with an
  English example for each of the unit's six lessons.
  - Evidence: `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; all statements start with
    an infinitive, are within the 110-character limit, and `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-027-a1weekend-hobbies-can-do-statements).
- [x] **JL-028 - `a1.work-messages`: can-do statements.** Added one lesson-specific Russian can-do statement with an
  English example for each of the unit's five lessons.
  - Priority assigned when selected: Medium.
  - Evidence: the targeted lesson-example, infinitive and length check, `Build-Content.py`, `Validate-Content.py` and
    `Build-Content.py --check` passed; all statements are within the 110-character limit and `Curriculum.json` is up to
    date. See [Validation](VALIDATION.md#jl-028-a1work-messages-can-do-statements).
- [x] **JL-029 - `a1.workplace`: can-do statements, hints that give the answer.** Added one lesson-specific Russian
  can-do statement with an English example for each of the unit's five lessons and rewrote the initial and review hints
  for `.12` so they guide a polite response without giving its answer.
  - Evidence: the targeted can-do and hint check, `Build-Content.py`, `Validate-Content.py` and
    `Build-Content.py --check` passed; all statements start with an infinitive, are within the 110-character limit, and
    `Curriculum.json` is up to date. See [Validation](VALIDATION.md#jl-029-a1workplace-can-do-statements-and-hints).
- [x] **JL-030 - `a2.change-booking`: can-do statements.** Added one lesson-specific Russian can-do statement with an
  English example for each of the unit's seven lessons.
  - Evidence: the targeted lesson, infinitive, example and length check, `Build-Content.py`, `Validate-Content.py` and
    `Build-Content.py --check` passed; all statements are within the 110-character limit and `Curriculum.json` is up to
    date. See [Validation](VALIDATION.md#jl-030-a2change-booking-can-do-statements).
- [x] **JL-031 - `a2.choosing-flat`: can-do statements, answer that stands out by length.** Added one lesson-specific
  Russian can-do statement with an English example for each of the unit's seven lessons and lengthened all three wrong
  options for `a2.choosing-flat.within-walking-distance` so the correct answer is not uniquely long.
  - Evidence: the targeted lesson, infinitive, example, length and answer-option check, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-031-a2choosing-flat-can-do-statements-and-answer-length).
- [x] **JL-033 - `a2.delays-luggage`: can-do statements.** Added one lesson-specific Russian can-do statement with an
  English example for each of the unit's seven lessons.
  - Evidence: the targeted statement-count, infinitive, example and length check, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed; all statements are within the 110-character limit and
    `Curriculum.json` is up to date. See [Validation](VALIDATION.md#jl-033-a2delays-luggage-can-do-statements).
- [x] **JL-034 - `a2.delivery-update`: can-do statements and answer-giving hint.** Added one lesson-specific Russian
  can-do statement with an English example for each of the unit's seven lessons and rewrote the `.04` hint to cue the
  past participle without including the accepted answer.
  - Priority assigned when selected: Medium.
  - Evidence: manual lesson/example, infinitive, length and hint review; `Build-Content.py`, `Validate-Content.py` and
    `Build-Content.py --check` passed; the generated `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-034-a2delivery-update-can-do-statements-and-hint).
- [x] **JL-035 - `a2.during-outage`: can-do statements, hints that give the answer.** Added one lesson-specific Russian
  can-do statement with an English example for each of the unit's seven lessons and rewrote the `.03` hint and its review
  hint without the answer.
  - Evidence: the targeted count, infinitive, lesson-example, length and hint checks, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-035-a2during-outage-can-do-statements-and-hints).
- [x] **JL-036 - `a2.everyday-expressions`: can-do statements.** Added one lesson-specific Russian can-do statement with
  an English example for each of the unit's seven lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-answer and length check, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-036-a2everyday-expressions-can-do-statements).
- [x] **JL-037 - `a2.everyday-phrasal`: can-do statements, hints that give the answer.** Added one lesson-specific Russian
  can-do statement with an English example for each of the unit's seven lessons and rewrote the `.07` hint without the answer.
  - Evidence: the targeted statement-count, infinitive, lesson-answer, length and hint checks, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-037-a2everyday-phrasal-can-do-statements-and-hint).
- [x] **JL-038 - `a2.everyday-words`: can-do statements.** Added one lesson-specific Russian can-do statement with an
  English example for each of the unit's seven lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-answer and length check, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-038-a2everyday-words-can-do-statements).
- [x] **JL-039 - `a2.experience`: can-do statements.** Added one lesson-specific Russian can-do statement with an English
  example for each of the unit's seven lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-answer and length check, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-039-a2experience-can-do-statements).
- [x] **JL-040 - `a2.forms-and-changes`: can-do statements, hints that give the answer.** Added one lesson-specific Russian
  can-do statement with an English example for each of the unit's seven lessons and rewrote the `.10` hint and review hint
  without the answers.
  - Evidence: the targeted statement-count, infinitive, lesson-answer, length and hint checks, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-040-a2forms-and-changes-can-do-statements-and-hints).
- [x] **JL-041 - `a2.health-advice`: can-do statements, hints that give the answer.** Added one lesson-specific Russian
  can-do statement with an English example for each of the unit's seven lessons and rewrote the `.01` hint without the answer.
  - Evidence: the targeted statement-count, infinitive, lesson-answer, length and hint checks, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-041-a2health-advice-can-do-statements-and-hint).
- [x] **JL-042 - `a2.health-visit`: can-do statements.** Added one lesson-specific Russian can-do statement with an English
  example for each of the unit's seven lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-answer and length check, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-042-a2health-visit-can-do-statements).
- [x] **JL-043 - `a2.invitations`: can-do statements.** Added one lesson-specific Russian can-do statement with an English
  example for each of the unit's seven lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-answer and length check, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-043-a2invitations-can-do-statements).
- [x] **JL-044 - `a2.last-weekend`: can-do statements, hints that give the answer.** Added one lesson-specific Russian
  can-do statement with an English example for each of the unit's seven lessons and rewrote the `.first-of-all` hint and
  review hint without the answer.
  - Evidence: the targeted statement-count, infinitive, lesson-answer, length and hint checks, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-044-a2last-weekend-can-do-statements-and-hints).
- [x] **JL-045 - `a2.packing`: can-do statements, hints that give the answer.** Added one lesson-specific Russian can-do
  statement with an English example for each of the unit's seven lessons and rewrote the `.01`, `.03` and `.04` hints,
  including the `.03` review hint, without their answers.
  - Evidence: the targeted statement-count, infinitive, lesson-answer, length and hint checks, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-045-a2packing-can-do-statements-and-hints).
- [x] **JL-046 - `a2.past-continuous`: can-do statements.** Added one lesson-specific Russian can-do statement with an
  English example for each of the unit's seven lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-answer and length check, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-046-a2past-continuous-can-do-statements).
- [x] **JL-047 - `a2.past`: can-do statements.** Added one lesson-specific Russian can-do statement with an English
  example for each of the unit's seven lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-answer and length check, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-047-a2past-can-do-statements).
- [x] **JL-048 - `a2.phrasal-morning`: can-do statements.** Added one lesson-specific Russian can-do statement with an
  English example for each of the unit's seven lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-answer and length check, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-048-a2phrasal-morning-can-do-statements).
- [x] **JL-049 - `a2.plans`: can-do statements.** Added one lesson-specific Russian can-do statement with an English
  example for each of the unit's seven lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-answer and length check, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-049-a2plans-can-do-statements).
- [x] **JL-050 - `a2.progress-update`: can-do statements.** Added one lesson-specific Russian can-do statement with an
  English example for each of the unit's seven lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-answer and length check, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-050-a2progress-update-can-do-statements).
- [x] **JL-051 - `a2.reschedule-meeting`: hint that gives the answer.** Rewrote the confirmation exercise hint to
  suggest how to respond without including either accepted answer.
  - Evidence: the targeted hint/answer check, `Build-Content.py`, `Validate-Content.py` and
    `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-051-a2reschedule-meeting-hint).
- [x] **JL-053 - `a2.service-desk`: can-do statements.** Added one lesson-specific Russian can-do statement with an
  English example for each of the unit's seven lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-answer and length check, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-053-a2service-desk-can-do-statements).
- [x] **JL-054 - `a2.shop-for-items`: hint that gives the answer.** Rewrote `a2.shop-for-items.02` to guide the learner
  toward the meaning without including the accepted answer.
  - Evidence: the targeted hint/answer check, `Build-Content.py`, `Validate-Content.py` and
    `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-054-a2shop-for-items-hint).
- [x] **JL-057 - `a2.video-calls`: can-do statements.** Added one lesson-specific Russian can-do statement with an
  English example for each of the unit's seven lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-answer and length check, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-057-a2video-calls-can-do-statements).
- [x] **JL-058 - `a2.word-choice`: can-do statements.** Added one lesson-specific Russian can-do statement with an English
  example for each of the unit's seven lessons.
  - Priority assigned when selected: Medium.
  - Evidence: the targeted statement-count, infinitive, lesson-answer/context and length check confirmed all seven lesson
    mappings, with a maximum length of 70 characters. `Build-Content.py`, `Validate-Content.py` and
    `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-058-a2word-choice-can-do-statements).
- [x] **JL-059 - `a2.word-use`: can-do statements.** Added one lesson-specific Russian can-do statement with an
  English example for each of the unit's seven lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-answer and length check, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-059-a2word-use-can-do-statements).
- [x] **JL-060 - `b1.clarify-requirements`: answer that stands out by length.** Lengthened the three wrong options in
  `b1.clarify-requirements.if-i-understand-correctly` so the correct answer is not the only long choice.
  - Evidence: the targeted option-length and catalog-match check, `Build-Content.py`, `Validate-Content.py` and
    `Build-Content.py --check` passed. See [Validation](VALIDATION.md#jl-060-b1clarify-requirements-answer-length).
- [x] **JL-061 - `b1.collocations`: can-do statements, hints that give the answer, answer that stands out by length.** Added
  seven lesson-specific can-do statements, rewrote four hints without the accepted answer and lengthened the wrong choices
  in two exercises so the correct choice is not the only long one.
  - Evidence: see [Validation](VALIDATION.md#jl-061-b1collocations-can-do-hints-and-answer-length).
- [x] **JL-062 - `b1.conditions`: can-do statements.** Added one lesson-specific Russian can-do statement with an English
  example for each of the unit's seven lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-answer and length check, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` is up to date. See
    [Validation](VALIDATION.md#jl-062-b1conditions-can-do-statements).
- [x] **JL-063 - `b1.cv-profile`: answer that stands out by length.** Lengthened the three wrong options in
  `b1.cv-profile.01` so the correct answer is not the only long choice.
  - Evidence: the targeted option-length and generated-catalog check, `Build-Content.py`, `Validate-Content.py` and
    `Build-Content.py --check` passed. See [Validation](VALIDATION.md#jl-063-b1cv-profile-answer-length).
- [x] **JL-064 - `b1.disagree-politely`: hint that gives the answer.** Rewrote the hint for
  `b1.disagree-politely.11` to explain the sentence structure without including the accepted answer.
  - Evidence: the targeted hint/answer and generated-catalog check, `Build-Content.py`, `Validate-Content.py` and
    `Build-Content.py --check` passed. See [Validation](VALIDATION.md#jl-064-b1disagree-politely-hint).
- [x] **JL-066 - `b1.everyday-expressions`: can-do statements, answer that stands out by length.** Added one
  lesson-specific Russian can-do statement with an English example for each of the unit's seven lessons and lengthened
  the three wrong choices in `b1.everyday-expressions.make-a-decision-together`.
  - Evidence: the targeted can-do, lesson-answer, length and catalog-match checks, `Build-Content.py`, `Validate-Content.py`
    and `Build-Content.py --check` passed. See [Validation](VALIDATION.md#jl-066-b1everyday-expressions-can-do-and-answer-length).
- [x] **JL-068 - `b1.everyday-words`: can-do statements.** Added one lesson-specific Russian can-do statement with an
  English example for each of the unit's seven lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-answer and length check, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` matches the source. See
    [Validation](VALIDATION.md#jl-068-b1everyday-words-can-do-statements).
- [x] **JL-069 - `b1.express-concerns`: answer that stands out by length.** Lengthened the three wrong options in
  `b1.express-concerns.01` while preserving their blaming, dismissive or refusing intent.
  - Priority assigned when selected: Medium.
  - Evidence: the targeted option-length check confirmed 104, 112 and 95 characters versus 74 for the correct answer;
    `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed. See
    [Validation](VALIDATION.md#jl-069-b1express-concerns-answer-length).
- [x] **JL-070 - `b1.learning-progress`: can-do statements, answer that stands out by length.** Added one lesson-specific
  Russian can-do statement with an English example for each of the unit's four lessons and lengthened the wrong choices
  in `b1.learning-progress.10` and `b1.learning-progress.19`.
  - Evidence: the targeted statement-count, infinitive, lesson-answer, option-length and generated-catalog checks,
    `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed. See
    [Validation](VALIDATION.md#jl-070-b1learning-progress-can-do-and-answer-length).
- [x] **JL-071 - `b1.meet-new-people`: hint that gives the answer.** Rewrote `b1.meet-new-people.02` to guide the learner
  to describe their attitude toward the topic without including the accepted answer.
  - Evidence: the targeted hint/answer and generated-catalog checks, `Build-Content.py`, `Validate-Content.py` and
    `Build-Content.py --check` passed. See [Validation](VALIDATION.md#jl-071-b1meet-new-people-hint).
- [x] **JL-072 - `b1.messages`: can-do statements.** Added one lesson-specific Russian can-do statement with an English
  example for each of the unit's seven lessons.
  - Priority assigned when selected: Medium.
  - Evidence: the targeted statement-count, infinitive (including `-ться`), lesson-example and length audit passed;
    `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` contains the same
    statements. Test runners were not run during the temporary testing pause. See
    [Validation](VALIDATION.md#jl-072-b1messages-can-do-statements).
- [x] **JL-073 - `b1.negotiate-deadline`: answer that stands out by length.** Lengthened the three wrong choices in
  `b1.negotiate-deadline.01` so the correct answer is not the only long option; the alternatives remain wrong on tone,
  practicality or the need for testing.
  - Evidence: the targeted option-length check confirmed 88, 94 and 92 characters versus 74 for the correct answer;
    `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed. See
    [Validation](VALIDATION.md#jl-073-b1negotiate-deadline-answer-length).
- [x] **JL-074 - `b1.neighbour-project`: answer that stands out by length.** Lengthened the three wrong choices in
  `b1.neighbour-project.01` so that the correct answer is not the only long option; the alternatives make unsupported
  assumptions, postpone checking or abandon the project.
  - Evidence: the targeted option-length and generated-catalog checks, `Build-Content.py`, `Validate-Content.py` and
    `Build-Content.py --check` passed. See [Validation](VALIDATION.md#jl-074-b1neighbour-project-answer-length).
- [x] **LE-474 - Design styles, more characters and character lines.** Five styles (Calm, Anime city, Manga, Neon, Race) are chosen
  apart from the ten colour themes; Lilia and Kai joined the cast; every character has nine expressions and an own voice.
  - Evidence: see [Validation](VALIDATION.md#design-styles-characters-and-lines-2026-12-23). LE-180 stays open for full captures.
- Decision, 23 December 2026: 13 explanation languages are planned as LE-301 to LE-473 in [Tasks](TASKS.md). Nothing is translated yet.

- [x] **LE-180 - Narrow 600x720 captures of every screen in every theme** with no clipped controls.
  - Evidence: see [Validation](VALIDATION.md#narrow-captures-of-every-screen-2026-12-24).
- [x] **JL-077 - `b1.phrasal-work`: can-do statements.** Added one lesson-specific Russian can-do statement with an
  English example for each of the unit's seven lessons.
  - Evidence: `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed; `Curriculum.json` was rebuilt
    and checked up to date. `git diff --check` passed. See [Validation](VALIDATION.md#jl-077-b1phrasal-work-can-do-statements).
- [x] **JL-078 - `b1.project-brief`: can-do statements and hint.** Added seven lesson-specific Russian can-do statements
  with English examples and rewrote the `.03` hint and review hint without the answer.
  - Evidence: Manual review confirmed each statement starts with an infinitive and uses an example from its lesson;
    `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed, and `Curriculum.json` contains the same
    statements. See [Validation](VALIDATION.md#jl-078-b1project-brief-can-do-statements-and-hint).
- [x] **JL-079 - `b1.reported-update`: can-do statements and hints.** Added seven lesson-specific Russian can-do statements
  with English examples and rewrote the `.01`, `.03` (including its review hint) and `.04` hints without the answer.
  - Evidence: see [Validation](VALIDATION.md#jl-079-b1reported-update-can-do-statements-and-hints).
- [x] **JL-080 - `b1.share-experience`: answer that stands out by length.** Lengthened the three wrong options in
  `b1.share-experience.step-out-of-my-comfort-zone`; each remains incorrect by meaning or grammar and is longer than the
  27-character correct answer.
  - Evidence: the targeted option-length and generated-catalog checks, `Build-Content.py`, `Validate-Content.py` and
    `Build-Content.py --check` passed. See [Validation](VALIDATION.md#jl-080-b1share-experience-answer-length).
- [x] **JL-081 - `b1.share-opinion`: answer that stands out by length.** Lengthened the three wrong options in
  `b1.share-opinion.01` so each is longer than the 89-character correct answer; the alternatives do not provide both a
  clear preference and a practical reason.
  - Evidence: the targeted option-length and generated-catalog checks, `Build-Content.py`, `Validate-Content.py` and
    `Build-Content.py --check` passed. See [Validation](VALIDATION.md#jl-081-b1share-opinion-answer-length).
- [x] **JL-082 - `b1.support-a-point`: answer that stands out by length.** Lengthened the three wrong options in
  `b1.support-a-point.01` to 133, 126 and 136 characters versus 113 for the correct answer; none gives the relevant
  supporting example requested.
  - Evidence: the targeted option-length and generated-catalog checks, `Build-Content.py`, `Validate-Content.py` and
    `Build-Content.py --check` passed. See [Validation](VALIDATION.md#jl-082-b1support-a-point-answer-length).
- [x] **JL-083 - `b1.travel-repair`: can-do statements and hint.** Added seven lesson-specific Russian can-do statements
  with English examples and rewrote the `.01` hint without the accepted answer.
  - Evidence: the targeted statement, lesson-example, hint and generated-catalog checks, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed. See [Validation](VALIDATION.md#jl-083-b1travel-repair-can-do-statements-and-hint).
- [x] **JL-085 - `b1.used-to`: can-do statements and hints.** Added seven lesson-specific Russian can-do statements
  with English examples. Rewrote the `.01` and `.04` hints without their accepted answers.
  - Evidence: the targeted statement-count, infinitive, lesson-match, hint/answer and generated-catalog checks,
    `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed. See [Validation](VALIDATION.md#jl-085-b1used-to-can-do-statements-and-hints).
- [x] **JL-086 - `b1.video-support`: can-do statements.** Added four lesson-specific Russian can-do statements with
  English examples for the unit's four lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-match, length and source/generated-catalog checks,
    `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed. See [Validation](VALIDATION.md#jl-086-b1video-support-can-do-statements).
- [x] **JL-087 - `b1.word-deadlines`: can-do statements.** Added seven lesson-specific Russian can-do statements with
  English examples for the unit's seven lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-match, length and source/generated-catalog checks,
    `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed. See [Validation](VALIDATION.md#jl-087-b1word-deadlines-can-do-statements).
- [x] **JL-088 - `b2.architecture-options`: answer length.** Lengthened the three wrong options in
  `b2.architecture-options.01` to 117, 122 and 125 characters versus 87 for the correct answer; each remains incorrect
  about setup, failure guarantees or operational cost.
  - Evidence: the targeted option-length and source/generated-catalog checks, `Build-Content.py`, `Validate-Content.py`
    and `Build-Content.py --check` passed. See [Validation](VALIDATION.md#jl-088-b2architecture-options-answer-length).
- [x] **JL-090 - `b2.code-review-feedback`: answer length.** Lengthened the three wrong choices in
  `b2.code-review-feedback.side-effect-of-the-change` to 38, 44 and 51 characters versus 25 for the correct answer.
  - Evidence: the targeted option-length and source/generated-catalog checks, `Build-Content.py`, `Validate-Content.py`
    and `Build-Content.py --check` passed. See [Validation](VALIDATION.md#jl-090-b2code-review-feedback-answer-length).
- [x] **JL-091 - `b2.decisions`: can-do statements.** Added seven lesson-specific Russian can-do statements with English
  examples from their corresponding lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-example, length and source/generated-catalog checks,
    `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed. See
    [Validation](VALIDATION.md#jl-091-b2decisions-can-do-statements).
- [x] **JL-092 - `b2.disagree-with-evidence`: answer length.** Lengthened the three wrong options in
  `b2.disagree-with-evidence.01` to 148, 155 and 145 characters versus 123 for the correct answer. They remain wrong by
  advising against testing, treating missing evidence as proof of failure, or overclaiming what one internal test proves.
  - Evidence: the targeted option-length and source/generated-catalog checks, `Build-Content.py`, `Validate-Content.py`
    and `Build-Content.py --check` passed. See [Validation](VALIDATION.md#jl-092-b2disagree-with-evidence-answer-length).
- [x] **JL-093 - `b2.everyday-expressions`: can-do statements.** Added seven lesson-specific Russian can-do statements
  with English examples from their corresponding lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-expression, length and source/generated-catalog checks,
    `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed. See
    [Validation](VALIDATION.md#jl-093-b2everyday-expressions-can-do-statements).
- [x] **JL-094 - `b2.everyday-phrasal`: can-do statements.** Added seven lesson-specific Russian can-do statements
  with English examples using phrasal verbs from their corresponding lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-phrase, length and source/generated-catalog checks,
    `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed. See
    [Validation](VALIDATION.md#jl-094-b2everyday-phrasal-can-do-statements).
- [x] **JL-095 - `b2.everyday-words`: can-do statements.** Added seven lesson-specific Russian can-do statements with
  English examples from their corresponding lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-word, length and source/generated-catalog checks,
    `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed. See
    [Validation](VALIDATION.md#jl-095-b2everyday-words-can-do-statements).
- [x] **JL-096 - `b2.evidence`: can-do statements.** Added seven lesson-specific Russian can-do statements with English
  examples from their corresponding lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-example, length and source/generated-catalog checks,
    `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed. See
    [Validation](VALIDATION.md#jl-096-b2evidence-can-do-statements).
- [x] **JL-099 - `b2.lunch-space`: answer length.** Lengthened the three wrong options in `b2.lunch-space.01` to 119, 110
  and 106 characters versus 97 for the correct answer; each remains wrong about seating capacity or the need to balance
  both requirements.
  - Evidence: the targeted option-length and generated-catalog checks, `Build-Content.py`, `Validate-Content.py` and
    `Build-Content.py --check` passed. See [Validation](VALIDATION.md#jl-099-b2lunch-space-answer-length).
- [x] **JL-100 - `b2.meeting-actions`: can-do statements and answer length.** Added four lesson-specific Russian can-do
  statements with English examples. Lengthened the three wrong options in `b2.meeting-actions.10` to 107, 100 and 105
  characters versus 58 for the correct answer; they still dismiss or shut down the participant's concern.
  - Evidence: the targeted statement-count, infinitive, lesson-match, length, option-length and source/generated-catalog
    checks, `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed. See
    [Validation](VALIDATION.md#jl-100-b2meeting-actions-can-do-and-answer-length).
- [x] **JL-101 - `b2.meeting-follow-up`: answer length.** Lengthened the three wrong options in
  `b2.meeting-follow-up.01` to 132, 146 and 129 characters versus 112 for the correct answer; they still incorrectly
  report that the larger venue was approved, booked or that the team's decision and action were cancelled.
  - Evidence: the targeted option-length and source/generated-catalog checks, `Build-Content.py`, `Validate-Content.py`
    and `Build-Content.py --check` passed. See [Validation](VALIDATION.md#jl-101-b2meeting-follow-up-answer-length).
- [x] **JL-103 - `b2.phrasal-followup`: can-do statements.** Added seven lesson-specific Russian can-do statements with
  English examples from their corresponding lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-example, length and source/generated-catalog checks,
    `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed. See
    [Validation](VALIDATION.md#jl-103-b2phrasal-followup-can-do-statements).
- [x] **JL-104 - `b2.presentation-brief`: can-do statements.** Added four lesson-specific Russian can-do statements with
  English examples from their corresponding lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-example, length and source/generated-catalog checks,
    `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed. See
    [Validation](VALIDATION.md#jl-104-b2presentation-brief-can-do-statements).
- [x] **JL-105 - `b2.professional-correspondence`: can-do statements and answer length.** Added four lesson-specific
  Russian can-do statements with English examples from their corresponding lessons. Lengthened the wrong options in
  `.01` to 104, 108 and 91 characters versus 55 for the correct answer, and in `.10` to 112, 107 and 99 characters
  versus 54; they remain wrong by assuming unapproved decisions, cancelling dates or demanding an indefinite hold.
  - Evidence: the targeted statement, option-length and source/generated-catalog checks, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed. See
    [Validation](VALIDATION.md#jl-105-b2professional-correspondence-can-do-statements-and-answer-length).
- [x] **JL-107 - `b2.proverbs`: can-do statements.** Added seven lesson-specific Russian can-do statements with English
  examples from their corresponding lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-example, length and source/generated-catalog checks,
    `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed. See
    [Validation](VALIDATION.md#jl-107-b2proverbs-can-do-statements).
- [x] **JL-109 - `b2.summarize-discussion`: answer length.** Lengthened the three wrong options in
  `b2.summarize-discussion.01` to 124, 124 and 131 characters versus 78 for the correct answer. Each omits or contradicts
  one required recap fact: the owner, deadline or agreed action.
  - Evidence: the targeted option-length and meaning checks, source/generated-catalog comparison, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed. See
    [Validation](VALIDATION.md#jl-109-b2summarize-discussion-answer-length).
- [x] **JL-110 - `b2.word-evidence`: can-do statements.** Added seven lesson-specific Russian can-do statements with
  English examples from their corresponding lessons.
  - Evidence: the targeted statement-count, infinitive, lesson-example, length and source/generated-catalog checks,
    `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed. See
    [Validation](VALIDATION.md#jl-110-b2word-evidence-can-do-statements).
- [x] **JL-111 - `b2.write-clear-email`: hint and answer length.** Rewrote the `.13` hint without the accepted answer and
  lengthened the three wrong options in `b2.write-clear-email.at-your-earliest-convenience`; each now clearly describes
  replying later than requested and is longer than the 28-character correct option.
  - Evidence: the targeted hint/answer, option-length and source/generated-catalog checks, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed. See
    [Validation](VALIDATION.md#jl-111-b2write-clear-email-hint-and-answer-length).
- [x] **JL-112 - `b2.write-procedure`: answer length.** Lengthened the three wrong options in `b2.write-procedure.01`
  to 106, 111 and 127 characters versus 93 for the correct answer. They remain wrong by saving the copy only after the
  replacement or skipping the final open-and-check step.
  - Evidence: the targeted option-length and meaning checks, source/generated-catalog comparison, `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed. See
    [Validation](VALIDATION.md#jl-112-b2write-procedure-answer-length).
- [x] **LE-209 - Remove dead code.** Removed the unused `ExitMission()` wrapper while retaining `ExitMissionAsync()`, and
  deleted the empty `LearningTests.cs` and its `.meta` file.
  - Evidence: `git grep -n -E 'ExitMission\b' -- Assets/_Project` returned no matches; the Unity CLI asset refresh returned
    `success` with `compiling:false`; the scoped code diff and `git diff --check` passed. See
    [Validation](VALIDATION.md#le-209-remove-dead-code).
- [x] **JL-114 - `c1.everyday-expressions`: can-do statement.** Added one lesson-specific Russian can-do statement with an
  English example from the lesson.
  - Evidence: source review confirmed the single lesson-specific Russian infinitive and English example; content validation
    enforced the one-per-lesson count and length, and `Build-Content.py --check` confirmed source/catalog parity. The
    `Build-Content.py` and `Validate-Content.py` checks passed. See
    [Validation](VALIDATION.md#jl-114-c1everyday-expressions-can-do-statement).
- [x] **JL-115 - `c1.everyday-phrasal`: can-do statement.** Added one lesson-specific Russian can-do statement with an
  English example using `phase out` from the lesson.
  - Evidence: source review confirmed the one-lesson match, Russian infinitive and English example; `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed. See
    [Validation](VALIDATION.md#jl-115-c1everyday-phrasal-can-do-statement).
- [ ] **JL-116 - `c1.everyday-words`: can-do statement attempt — escalated.** The draft statement was reverted after two
  targeted-check commands failed during PowerShell argument parsing before assertions ran; JL-116 remains open for
  `Sonnet / Sol`.
  - Evidence: `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed on the draft; after reverting
    it, `Build-Content.py` successfully rebuilt the catalog from sources. No completion is claimed.
- [x] **JL-117 - `c1.precision`: can-do statement.** Added one lesson-specific Russian can-do statement with an English
  example from the lesson rule.
  - Evidence: source review confirmed the single lesson's evidence-calibrated example and infinitive; `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed. See
    [Validation](VALIDATION.md#jl-117-c1precision-can-do-statement).
- [x] **JL-118 - `c1.synthesis`: can-do statement.** Added one lesson-specific Russian can-do statement with an English
  contrast example from the lesson rule.
  - Evidence: source review confirmed the one-lesson match, Russian infinitive, example and length; `Build-Content.py`,
    `Validate-Content.py` and `Build-Content.py --check` passed. See
    [Validation](VALIDATION.md#jl-118-c1synthesis-can-do-statement).
- [x] **JL-119 - Tests for `Curriculum`.** Added six focused tests covering null input, unit/exercise ID conflicts,
  personal vocabulary version selection and empty-step behavior, and personal exercise ID lookup.
  - Evidence: the Unity `7000.0.0b2` EditMode run passed all 9 tests in `LongRunPlanTests`, including the six new cases.
    See [Validation](VALIDATION.md#jl-119-curriculum-tests).
- [x] **JL-120 - Tests for `DailyWordCatalog`.** Added coverage for expanding a compact phrasal entry while preserving
  existing entries, and for null/empty additions leaving the catalog unchanged.
  - Evidence: after Unity asset refresh, the `DailyWordTests` EditMode run passed all 11 tests, including both new cases.
    See [Validation](VALIDATION.md#jl-120-dailywordcatalog-tests).
- [x] **JL-121 - Tests for `ExerciseVariant`.** Added eight parameterized cases for `IsStableContextId`, covering valid
  lowercase IDs with allowed separators and boundaries, plus null, empty and invalid identifiers.
  - Evidence: Unity `7000.0.0b2` EditMode run passed all 14 `ExerciseVariantTests`, including the eight new cases. See
    [Validation](VALIDATION.md#jl-121-exercisevariant-tests).
- [x] **JL-122 - Tests for `LegacyCurriculumAdapter`.** Added a focused test verifying `Adapt(null)` throws
  `ArgumentNullException` with the `curriculum` parameter name.
  - Evidence: Unity `7000.0.0b2` EditMode run passed the `AdaptRejectsNullCurriculum` test. See
    [Validation](VALIDATION.md#jl-122-legacycurriculumadapter-tests).
- [x] **JL-123 - Tests for `PlacementDiagnostic`.** Added constructor coverage for null and non-writing probes being
  rejected with `ArgumentException`, plus acceptance of a valid writing probe.
  - Evidence: Unity `7000.0.0b2` EditMode run passed all three `PlacementDiagnosticTests`. See
    [Validation](VALIDATION.md#jl-123-placementdiagnostic-tests).
- [x] **JL-124 - Tests for `AnswerEvaluation`.** Added constructor tests for undefined outcomes and unknown evidence
  kinds, asserting the expected exception types and parameter names.
  - Evidence: after Unity asset refresh and successful compilation, the focused `AnswerEvaluationTests` EditMode run
    passed all 15 cases, including both new tests. See [Validation](VALIDATION.md#jl-124-answerevaluation-tests).
- [x] **JL-125 - Tests for `AnswerMatcher`.** Added focused coverage for `Words` token splitting and normalization,
  filtering punctuation-only tokens, and null, empty and whitespace-only input.
  - Evidence: the focused Unity EditMode run passed all five `AnswerMatcherTests` cases. See
    [Validation](VALIDATION.md#jl-125-answermatcher-tests).
- [x] **JL-126 - Tests for `CourseProgress`.** Added coverage for `GainsSince(null)`, asserting the
  `ArgumentNullException` parameter name `baseline`.
  - Evidence: Unity `7000.0.0b2` recompiled without errors and all eight focused `CourseProgressTests` passed. See
    [Validation](VALIDATION.md#jl-126-courseprogress-tests).
- [x] **JL-127 - Tests for `LearningPolicy`.** Added direct parameterized coverage for `ReviewInterval(int stage)` at
  every stage from 0 through the `ReviewStageCount` boundary.
  - Evidence: after Unity `7000.0.0b2` recompilation, the focused `LearningPolicyTests` EditMode run passed all 21 cases,
    including all six new interval cases. See [Validation](VALIDATION.md#jl-127-learningpolicy-tests).
- [x] **JL-128 - Tests for `ReviewPolicy`.** Added tests for `Apply` rejecting a null attempt and mismatched skill IDs,
  and `NeedsReview` rejecting null progress and non-UTC time; assertions verify exception parameters and messages.
  - Evidence: Unity `7000.0.0b2` reported no compilation errors, and all 16 focused `ReviewPolicyTests` EditMode cases
    passed, including the four new tests. See [Validation](VALIDATION.md#jl-128-reviewpolicy-tests).
- [x] **JL-129 - Tests for `LearningDiagnostics`.** Added direct `Aggregate` tests for null-profile rejection, grouped
  mode/outcome counts and duration totals across skills, and an empty profile.
  - Evidence: Unity `7000.0.0b2` compiled without errors and all three focused `LearningDiagnosticsTests` passed. See
    [Validation](VALIDATION.md#jl-129-learningdiagnostics-tests).
- [x] **JL-130 - Tests for `WeeklyReviewDocument`.** Added parameterized `WeekStartUtc` refusal coverage for local and
  unspecified `DateTime` kinds, checking the `utcNow` parameter and required UTC error message.
  - Evidence: Unity recompilation reported no errors, and the focused `WeeklyReviewTests` EditMode run passed all 11 cases,
    including both new invalid-kind cases. See [Validation](VALIDATION.md#jl-130-weeklyreviewdocument-tests).
- [x] **JL-131 - Tests for `WeeklyPracticeWeek`.** Added rejection tests for unknown strands in `SecondsFor` and
  `AddSeconds`, plus invalid durations (`NaN`, infinities and negative values); verified rejected calls do not mutate the
  week and valid activity accumulates for all known strands, including zero seconds.
  - Evidence: Unity `7000.0.0b2` compiled without errors and all 14 focused `WeeklyPracticeWeekTests` passed. See
    [Validation](VALIDATION.md#jl-131-weeklypracticeweek-tests).
- [x] **JL-132 - Tests for `MissionLevelPolicy`.** Added focused `Suits` tests confirming null plans and null curricula
  throw `ArgumentNullException` with the respective parameter names.
  - Evidence: Unity compilation completed successfully and both focused `MissionLevelPolicyTests` passed. See
    [Validation](VALIDATION.md#jl-132-missionlevelpolicy-tests).
- [x] **JL-133 - Tests for `MissionResponseEvaluation`.** Added coverage for the internal constructor refusing a null
  `AnswerEvaluation`, asserting the `ArgumentNullException` and `evaluation` parameter.
  - Evidence: Unity `7000.0.0b2` recompiled without errors and the focused `MissionResponseEvaluationTests` EditMode run
    passed. See [Validation](VALIDATION.md#jl-133-missionresponseevaluation-tests).
- [x] **JL-134 - Tests for `MissionRunner`.** Added tests for null mission definitions and missing checkpoint plan IDs
  (`null`, empty and whitespace), verifying exception types, parameter names and the required message.
  - Evidence: Unity recompilation completed successfully, and all 11 focused `MissionRunnerTests` passed, including the
    four new cases. See [Validation](VALIDATION.md#jl-134-missionrunner-tests).
- [x] **JL-135 - Tests for `MissionSessionPlanBuilder`.** Added focused `TryAttach` coverage for null arguments, every
  invalid-plan condition, missing or incompatible transfer variants, and successful attachment without mutating the
  source plan.
  - Evidence: Unity recompilation completed without errors, and all 29 focused `MissionSessionTests` passed, including
    the new refusal and success cases. See [Validation](VALIDATION.md#jl-135-missionsessionplanbuilder-tests).
- [x] **JL-136 - Tests for `PersonalVocabularyCurriculumBuilder`.** Added `ContentVersion` refusal and stability coverage,
  plus valid and boundary cases for stable unit and exercise IDs. Fixed null-entry handling before ID sorting after the
  regression test exposed a `NullReferenceException` instead of the specified `ArgumentException`.
  - Evidence: Unity recompilation completed successfully, and all 11 focused `PersonalVocabularyCurriculumBuilderTests`
    passed. See [Validation](VALIDATION.md#jl-136-personalvocabularycurriculumbuilder-tests).
- [x] **JL-137 - Tests for `CourseRoute`.** Added `From` coverage for starting at a requested unit, wrapping around and
  falling back to the first unit for an unknown ID. Added `Resolve` coverage for selecting the next eligible unit with
  an unintroduced exercise and its missing-input/no-pending boundaries.
  - Evidence: Unity recompilation completed successfully, and all five focused `CourseRouteTests` passed. See
    [Validation](VALIDATION.md#jl-137-courseroute-tests).
- [x] **JL-138 - Tests for `WeeklyTheme`.** Added parameterized `WeekOf` coverage for the week before the origin,
  the initial Monday, a date inside the week, the final second of Sunday and the next Monday boundary.
  - Evidence: Unity recompilation completed successfully, and all 14 focused `CelebrationTests` passed. See
    [Validation](VALIDATION.md#jl-138-weeklytheme-tests).
- [x] **JL-139 - Tests for `WeeklyThemeProgress`.** Added parameterized `Record` refusal coverage for null, empty and
  whitespace lesson IDs; assertions verify the exception details and that progress remains unchanged.
  - Evidence: Unity recompilation reported no compiler errors, and all three focused `WeeklyThemeProgressTests` cases
    passed. See [Validation](VALIDATION.md#jl-139-weeklythemeprogress-tests).
- [x] **JL-140 - Tests for `StudyFocus`.** Added direct `Priority` coverage for matching and non-matching general and work
  themes, reading mode and transcript, the legacy listening focus, speaking conversations, and null/unknown focus values.
  - Evidence: after Unity script recompilation, all 28 focused `SettingsTests` passed, including the 12 new priority cases.
    See [Validation](VALIDATION.md#jl-140-studyfocus-tests).
- [x] **JL-141 - Tests for `StoryDefinition`.** Added parameterized `IsStableId` coverage for valid lowercase IDs and
  null, empty, invalid boundary separators, uppercase, whitespace, slash and non-ASCII input.
  - Evidence: Unity script recompilation completed successfully, and all 23 focused `StoryDefinitionTests` passed. See
    [Validation](VALIDATION.md#jl-141-storydefinition-tests).
- [x] **JL-142 - Tests for `LessonCheckpointStore`, part 1.** Added coverage for checkpoint copy/state methods and
  `SaveSkillProfileAsync` success, clearing and missing-repository refusal, plus refusal to discard an unavailable skill
  checkpoint through a repository without explicit discard support.
  - Evidence: after Unity asset refresh and successful recompilation, all eight focused `LessonCheckpointStoreTests`
    passed. See [Validation](VALIDATION.md#jl-142-lessoncheckpointstore-tests).
- [x] **JL-143 - Tests for `LessonCheckpointStore`, part 2.** Added coverage for legacy `SaveProfileAsync`, `ClearAsync`
  with each checkpoint owner and without a skill repository, and successful explicit discard of unavailable checkpoints
  from both repositories. The tests verify cleared state and detached skill-profile results.
  - Evidence: after Unity asset refresh and recompilation, all 13 focused `LessonCheckpointStoreTests` passed. See
    [Validation](VALIDATION.md#jl-143-lessoncheckpointstore-tests).
- [ ] **JL-144 - Tests for `LessonSession`, part 1 — escalated.** The attempted tests were reverted after repeated focused
  EditMode failures: the initial checkpoint fixture violated the cursor/outcome invariant, and the corrected fixture's
  assertion omitted the standard `checkpoint` parameter suffix. JL-144 remains open for `Sonnet / Sol`.
- [ ] **JL-145 - Tests for `LessonSession`, part 2 — escalated.** The attempted tests were reverted after two focused
  EditMode runs failed to provide current-source evidence: one fixture tried to start a session while its checkpoint was
  unavailable, and the next run still discovered that removed test from a stale Unity test assembly. JL-145 remains open
  for `Sonnet / Sol`; refresh and recompile the test assembly before retrying.
- [x] **JL-146 - Tests for `SessionBudget`.** Added null-clock constructor coverage and parameterized invalid elapsed-time
  cases for NaN, both infinities and a negative value. The restore tests also verify the exception parameter and that
  existing budget state is unchanged.
  - Evidence: Unity recompilation succeeded and all 11 focused `SessionBudgetTests` passed. See
    [Validation](VALIDATION.md#jl-146-sessionbudget-tests).
- [x] **JL-147 - Tests for `MissionSession`, part 1.** Added focused constructor coverage for required null arguments,
  missing checkpoint owners, unresolved or mismatched skill-profile checkpoints, incomplete exercise checkpoints and
  plans with uncommitted exercise steps.
  - Evidence: after Unity asset refresh and successful recompilation, all 43 focused `MissionSessionTests` passed,
    including all 14 new cases. See [Validation](VALIDATION.md#jl-147-missionsession-constructor-tests).
- [x] **JL-148 - Tests for `MissionSession`, part 2.** Added coverage for retry without a pending save, checkpoint-clear
  refusals while saving, after a failed save and while the mission is running, plus valid and mismatched mission/transfer
  plans.
  - Evidence: Unity recompilation succeeded and all 66 focused `MissionSessionTests` passed. See
    [Validation](VALIDATION.md#jl-148-missionsession-tests).
- [x] **JL-149 - Tests for `MissionSession`, part 3.** Added coverage for `SkipCurrentAsync` accepting zero elapsed time,
  persisting skipped evidence through the terminal fallback, and rejecting NaN, infinite and negative times without mutation.
  - Evidence: after Unity recompilation, all 71 focused `MissionSessionTests` passed; the full EditMode suite also passed.
    See [Validation](VALIDATION.md#jl-149-missionsession-skipcurrentasync-tests).
- [x] **JL-150 - Tests for `MissionSessionFactory`, part 1.** Added constructor coverage for all six null dependencies
  and `AttachIfFits(null)`, asserting the corresponding argument names.
  - Evidence: Unity recompilation succeeded, the focused EditMode run passed all seven `MissionSessionFactoryTests`, and
    `groundTruth.consoleErrors=0`. See
    [Validation](VALIDATION.md#jl-150-missionsessionfactory-tests).
- [x] **JL-151 - Tests for `MissionSessionFactory`, part 2.** Added coverage for `Create`, `FindDefinition`,
  `FindMissionLevel`, `AttachIfFits` and `ValidateCheckpoint`, including authored success paths and invalid mission data.
  Fixed `ValidateCheckpoint` ordering so a mission-run checkpoint without a planned mission reports the intended
  `checkpoint` argument error before general checkpoint validation.
  - Evidence: Unity recompilation succeeded and all 20 focused `MissionSessionFactoryTests` passed. See
    [Validation](VALIDATION.md#jl-151-missionsessionfactory-tests).
- [x] **JL-152 - Tests for `PersonalVocabularySession`, part 1.** Added constructor null-argument cases and refusal tests for
  deleting an unknown entry, retrying without a pending save, and `AcceptVerifiedImport` with a null snapshot or while a
  save is pending. Rejected operations preserve session/repository state and do not write.
  - Evidence: Unity recompilation succeeded and all 10 focused `PersonalVocabularySessionTests` passed, including the
    seven new cases. See [Validation](VALIDATION.md#jl-152-personalvocabularysession-tests).
- [x] **JL-153 - Tests for `PersonalVocabularySession`, part 2.** Added `AcceptVerifiedImport` success coverage for replacing
  the current vocabulary with a detached snapshot, plus the empty-vocabulary boundary that clears existing entries without
  writing to the repository.
  - Evidence: Unity recompilation succeeded and all 12 focused `PersonalVocabularySessionTests` passed. See
    [Validation](VALIDATION.md#jl-153-personalvocabularysession-tests).
- [x] **JL-154 - Tests for `PersonalVocabularyImportPreview`.** Added coverage for owner identity, detached current and
  mode-specific snapshots, empty-vocabulary boundaries, and the applied-state transition. Internal members are exercised
  through reflection because the application and test code are separate assemblies.
  - Evidence: Unity recompilation succeeded and all six focused `PersonalVocabularyImportPreviewTests` passed. See
    [Validation](VALIDATION.md#jl-154-personalvocabularyimportpreview-tests).
- [x] **JL-155 - Tests for `PersonalVocabularyTransferService`, part 1.** Added constructor refusal coverage for null
  repository, codec and backup dependencies; each test asserts the matching argument name.
  - Evidence: Unity recompilation succeeded and all three focused `PersonalVocabularyTransferServiceTests` passed. See
    [Validation](VALIDATION.md#jl-155-personalvocabularytransferservice-tests).
- [x] **JL-156 - Tests for `PersonalVocabularyTransferService`, part 2.** Added `ApplyImportAsync` refusal coverage for null,
  foreign, invalid-mode and already-applied previews; an import already in progress; stale current vocabulary; and a
  read-back mismatch after write.
  - Evidence: Unity recompilation succeeded and all seven focused `PersonalVocabularyTransferServiceTests` passed. See
    [Validation](VALIDATION.md#jl-156-personalvocabularytransferservice-tests).
- [x] **JL-157 - Tests for `WeeklyReviewSession`.** Added constructor null-dependency coverage and refusal tests for an
  unknown strand, NaN/infinite monotonic time in both activity methods, and Local/Unspecified UTC clock values.
  - Evidence: Unity recompilation completed without errors and all 23 focused `WeeklyReviewTests` passed. See
    [Validation](VALIDATION.md#jl-157-weeklyreviewsession-tests).
- [x] **JL-158 - Tests for `AdSession`.** Added parameterized constructor refusal coverage for null `ads`, `settings`,
  `clock` and `save` dependencies, asserting each `ArgumentNullException` parameter name.
  - Evidence: Unity recompilation completed without errors, and all four focused `AdSessionTests` passed. See
    [Validation](VALIDATION.md#jl-158-adsession-tests).
- [x] **JL-159 - Tests for `DailyWordReminderSession`.** Added constructor null-dependency coverage and direct
  `DisableAsync` tests for canceling an active notification schedule and idempotently clearing an empty schedule.
  - Evidence: Unity recompilation succeeded and all 15 focused `DailyWordTests` passed. See
    [Validation](VALIDATION.md#jl-159-dailywordremindersession-tests).
- [x] **JL-160 - Tests for `SettingsSession`.** Added constructor refusal coverage for null dependencies and invalid
  settings, non-UTC `RecordLearningActivity` cases, sound/motion preference changes, and weekly-theme counting and
  recording boundaries, including the postcard goal.
  - Evidence: Unity Editor `7000.0.0b2` compiled the updated test assembly and all 38 focused `SettingsTests` passed. See
    [Validation](VALIDATION.md#jl-160-settingssession-tests).
- [x] **JL-161 - Tests for `StoryProgressSession`, part 1.** Added constructor null-dependency coverage, unknown-story
  refusal coverage, and pending-save refusals for opening and closing a story.
  - Evidence: Unity Editor `7000.0.0b2` compiled the updated test assembly; all 22 focused `StoryProgressSessionTests` passed. See
    [Validation](VALIDATION.md#jl-161-and-jl-162-storyprogresssession-tests).
- [x] **JL-162 - Tests for `StoryProgressSession`, part 2.** Added choice validation, close and replay behavior, and
  pending-save navigation and retry refusal coverage.
  - Evidence: Unity Editor `7000.0.0b2` compiled the updated test assembly; all 22 focused `StoryProgressSessionTests` passed. See
    [Validation](VALIDATION.md#jl-161-and-jl-162-storyprogresssession-tests).
- [x] **JL-175 - `a0.coffee`: meaning hints.** Replaced the first-letter cues in the recall exercise and its review context
  with short Russian use hints that do not reveal the answer or its initial letters.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 47 `Test-ContentValidator.py`
    tests passed; the old hint prefix no longer appears in the unit. See
    [Validation](VALIDATION.md#jl-175-a0coffee-meaning-hints).
- [x] **JL-176 - `a0.days`: meaning hints.** Replaced the first-letter cues in the recall exercise and its review context
  with short Russian meaning hints that do not reveal the answer or its initial letters.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 47 `Test-ContentValidator.py`
    tests passed; the old hint prefix no longer appears in the unit. See
    [Validation](VALIDATION.md#jl-176-a0days-meaning-hints).
- [x] **JL-177 - `a0.family`: meaning hints.** Replaced the first-letter cues in the recall exercise and its review context
  with short Russian meaning hints that do not reveal the answer or its initial letters.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 47 `Test-ContentValidator.py`
    tests passed; the old hint prefix no longer appears in the unit. See
    [Validation](VALIDATION.md#jl-177-a0family-meaning-hints).
- [x] **JL-178 - `a0.hello`: meaning hints.** Replaced the first-letter cues in the recall exercise and its review context
  with short Russian use hints that do not reveal the answer or its initial letters.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 47 `Test-ContentValidator.py`
    tests passed; the old hint prefix no longer appears in the unit. See
    [Validation](VALIDATION.md#jl-178-a0hello-meaning-hints).
- [x] **JL-179 - `a0.my-name`: meaning hints.** Replaced the first-letter cues in the recall exercise and its review context
  with short Russian use hints that do not reveal the answer or its initial letters.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 47 `Test-ContentValidator.py`
    tests passed; the old hint prefix no longer appears in the unit. See
    [Validation](VALIDATION.md#jl-179-a0my-name-meaning-hints).
- [x] **JL-180 - `a0.numbers`: meaning hints.** Replaced the first-letter cues in the recall exercise and its review context
  with short Russian meaning hints that do not reveal the answer or its initial letters.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 47 `Test-ContentValidator.py`
    tests passed; the old hint prefix no longer appears in the unit. See
    [Validation](VALIDATION.md#jl-180-a0numbers-meaning-hints).
- [x] **JL-181 - `a0.where-things`: meaning hints.** Replaced the first-letter cues in the recall exercise and its review context
  with short Russian use hints that do not reveal the answer or its initial letters.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 47 `Test-ContentValidator.py`
    tests passed; the old hint prefix no longer appears in the unit. See
    [Validation](VALIDATION.md#jl-181-a0where-things-meaning-hints).
- [x] **JL-182 - `a1.bus-stop`: meaning hints.** Replaced the 12 first-letter cues in the unit and the 11 matching review-context
  cues with short Russian meaning or use hints that do not reveal the answer or its initial letters.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; the old hint prefix no longer appears in the unit. See
    [Validation](VALIDATION.md#jl-182-a1bus-stop-meaning-hints).
- [x] **JL-183 - `a1.bus-vocabulary`: meaning hints.** Replaced the 16 first-letter cues and 15 matching review-context cues
  with short Russian meaning or use hints that do not reveal the answer or its initial letters.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; the old hint prefix no longer appears in the unit. See
    [Validation](VALIDATION.md#jl-183-a1bus-vocabulary-meaning-hints).
- [x] **JL-184 - `a1.classroom`: meaning hints.** Replaced 13 first-letter cues and 12 matching review-context cues with short
  Russian meaning or use hints that do not reveal the answer or its initial letters.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; the old hint prefix no longer appears in the unit. See
    [Validation](VALIDATION.md#jl-184-a1classroom-meaning-hints).
- [x] **JL-185 - `a1.contact-details`: meaning hints.** Replaced 13 first-letter cues and 12 matching review-context cues with
  short Russian meaning or use hints that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains in the unit. The targeted inline count/length command was blocked by PowerShell
    quoting, so the 25 changed hint values were reviewed manually. See
    [Validation](VALIDATION.md#jl-185-a1contact-details-meaning-hints).
- [x] **JL-186 - `a1.dates-and-days`: meaning hints.** Replaced 13 first-letter cues and 12 matching review-context cues with
  short Russian meaning or use hints that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains in the unit. See
    [Validation](VALIDATION.md#jl-186-a1dates-and-days-meaning-hints).
- [x] **JL-187 - `a1.everyday-expressions`: meaning hints.** Replaced 15 exercise hints and 14 matching review-context hints with
  short Russian meaning or use hints that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains in the unit. See
    [Validation](VALIDATION.md#jl-187-a1everyday-expressions-meaning-hints).
- [x] **JL-188 - `a1.everyday-phrasal`: meaning hints.** Replaced 15 exercise hints and 14 matching review-context hints with
  short Russian use or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains in the unit. See
    [Validation](VALIDATION.md#jl-188-a1everyday-phrasal-meaning-hints).
- [x] **JL-190 - `a1.family-people`: meaning hints.** Replaced 13 exercise hints and 12 matching review-context hints with
  short Russian meaning or use clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 25 new hints are within 90 characters. See
    [Validation](VALIDATION.md#jl-190-a1family-people-meaning-hints).
- [x] **JL-191 - `a1.food-shopping`: meaning hints.** Replaced 13 exercise hints and 12 matching review-context hints with
  short Russian meaning or use clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 25 new hints are within 90 characters. See
    [Validation](VALIDATION.md#jl-191-a1food-shopping-meaning-hints).
- [x] **JL-192 - `a1.getting-around`: meaning hints.** Replaced 15 exercise hints and 14 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 29 new hints are within 90 characters. See
    [Validation](VALIDATION.md#jl-192-a1getting-around-meaning-hints).
- [x] **JL-193 - `a1.health-basics`: meaning hints.** Replaced 13 exercise hints and 12 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 25 new hints are within 90 characters. See
    [Validation](VALIDATION.md#jl-193-a1health-basics-meaning-hints).
- [x] **JL-194 - `a1.home-essentials`: meaning hints.** Replaced 15 exercise hints and 14 matching review-context hints with
  short Russian meaning or use clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 29 new hints are within 90 characters. See
    [Validation](VALIDATION.md#jl-194-a1home-essentials-meaning-hints).
- [x] **JL-195 - `a1.introductions`: meaning hints.** Replaced 13 exercise hints and 12 matching review-context hints with
  short Russian meaning or use clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 25 new hints are within 90 characters. See
    [Validation](VALIDATION.md#jl-195-a1introductions-meaning-hints).
- [x] **JL-196 - `a1.meet-up`: meaning hints.** Replaced 13 exercise hints and 12 matching review-context hints with
  short Russian meaning or use clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 25 new hints are within 90 characters. See
    [Validation](VALIDATION.md#jl-196-a1meet-up-meaning-hints).
- [x] **JL-197 - `a1.numbers-money`: meaning hints.** Replaced 13 exercise hints and 12 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 25 new hints are within 90 characters. See
    [Validation](VALIDATION.md#jl-197-a1numbers-money-meaning-hints).
- [x] **JL-198 - `a1.opening-hours`: meaning hints.** Replaced 13 exercise hints and 12 matching review-context hints with
  short Russian meaning, use or time clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 25 new hints are within 90 characters. See
    [Validation](VALIDATION.md#jl-198-a1opening-hours-meaning-hints).
- [x] **JL-199 - `a1.ordering-food`: meaning hints.** Replaced 15 exercise hints and 14 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 29 new hints are within 90 characters. See
    [Validation](VALIDATION.md#jl-199-a1ordering-food-meaning-hints).
- [x] **JL-201 - `a1.question-words`: meaning hints.** Replaced 13 exercise hints and 12 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 25 new hints are within 90 characters. See
    [Validation](VALIDATION.md#jl-201-a1question-words-meaning-hints).
- [x] **JL-202 - `a1.room-viewing`: meaning hints.** Replaced 13 exercise hints and 12 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 25 new hints are within 90 characters (maximum 66). See
    [Validation](VALIDATION.md#jl-202-a1room-viewing-meaning-hints).
- [x] **JL-203 - `a1.routines`: meaning hints.** Replaced 13 exercise hints and 12 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 25 new hints are within 90 characters (maximum 86). See
    [Validation](VALIDATION.md#jl-203-a1routines-meaning-hints).
- [x] **JL-204 - `a1.services`: meaning hints.** Replaced 13 exercise hints and 12 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 25 new hints are within 90 characters (maximum 86). See
    [Validation](VALIDATION.md#jl-204-a1services-meaning-hints).
- [x] **JL-206 - `a1.weather-clothes`: meaning hints.** Replaced 13 exercise hints and 12 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 25 new hints are within 90 characters. See
    [Validation](VALIDATION.md#jl-206-a1weather-clothes-meaning-hints).
- [x] **JL-207 - `a1.weekend-hobbies`: meaning hints.** Replaced 13 exercise hints and 12 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 25 new hints are within 90 characters. See
    [Validation](VALIDATION.md#jl-207-a1weekend-hobbies-meaning-hints).
- [x] **JL-208 - `a1.work-messages`: meaning hints.** Replaced 13 exercise hints and 12 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 25 new hints are within 90 characters. See
    [Validation](VALIDATION.md#jl-208-a1work-messages-meaning-hints).
- [x] **JL-209 - `a1.workplace`: meaning hints.** Replaced 13 exercise hints and 12 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 25 new hints are within 90 characters (maximum 77). See
    [Validation](VALIDATION.md#jl-209-a1workplace-meaning-hints).
- [x] **JL-211 - `a2.choosing-flat`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 50 new hints are within 90 characters (maximum 71). See
    [Validation](VALIDATION.md#jl-211-a2choosing-flat-meaning-hints).
- [x] **JL-212 - `a2.conversation`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 50 new hints are within 90 characters (maximum 76). See
    [Validation](VALIDATION.md#jl-212-a2conversation-meaning-hints).
- [x] **JL-213 - `a2.delays-luggage`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 50 new hints are within 90 characters. See
    [Validation](VALIDATION.md#jl-213-a2delays-luggage-meaning-hints).
- [x] **JL-214 - `a2.delivery-update`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 50 hints are within 90 characters (maximum 75). See
    [Validation](VALIDATION.md#jl-214-a2delivery-update-meaning-hints).
- [x] **JL-215 - `a2.during-outage`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 50 hints are within 90 characters (maximum 80). See
    [Validation](VALIDATION.md#jl-215-a2during-outage-meaning-hints).
- [x] **JL-216 - `a2.everyday-expressions`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix remains and all 50 hints are within 90 characters (maximum 68). See
    [Validation](VALIDATION.md#jl-216-a2everyday-expressions-meaning-hints).
- [x] **JL-217 - `a2.everyday-phrasal`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix or exact answer text remains and all 50 hints are within 90 characters (maximum 71). See
    [Validation](VALIDATION.md#jl-217-a2everyday-phrasal-meaning-hints).
- [x] **JL-218 - `a2.everyday-words`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix or exact answer text remains and all 50 hints are within 90 characters (maximum 74). See
    [Validation](VALIDATION.md#jl-218-a2everyday-words-meaning-hints).
- [x] **JL-219 - `a2.experience`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix or exact answer text remains and all 50 hints are within 90 characters (maximum 82). See
    [Validation](VALIDATION.md#jl-219-a2experience-meaning-hints).
- [x] **JL-220 - `a2.forms-and-changes`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix or exact answer text remains and all 50 hints are within 90 characters (maximum 79). See
    [Validation](VALIDATION.md#jl-220-a2forms-and-changes-meaning-hints).
- [x] **JL-221 - `a2.health-advice`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix or exact answer text remains and all 50 hints are within 90 characters (maximum 73). See
    [Validation](VALIDATION.md#jl-221-a2health-advice-meaning-hints).
- [x] **JL-222 - `a2.health-visit`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with
  short Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix or exact answer text remains and all 50 hints are within 90 characters (maximum 73). See
    [Validation](VALIDATION.md#jl-222-a2health-visit-meaning-hints).
- [x] **JL-223 - `a2.invitations`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with
  short Russian meaning, use or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py`
    tests passed; no old hint prefix or exact answer/first-three-letter prefix remains and all 50 hints are within 90 characters (maximum 75). See
    [Validation](VALIDATION.md#jl-223-a2invitations-meaning-hints).
- [x] **JL-224 - `a2.last-weekend`: meaning hints.** Replaced 24 exercise hints and 24 matching review-context hints with
  short Russian situation or use clues. The remaining `first-of-all` pair already had meaning-based hints, so all 25 exercise/review pairs now meet the requirement.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 25 vocabulary exercises, 50 hint values, no old prefix, missing hint, exact answer or answer-prefix, and a maximum length of 75 characters. `Build-Content.py`,
    `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-224-a2last-weekend-meaning-hints).
- [x] **JL-225 - `a2.packing`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with short Russian
  situation or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 25 vocabulary exercises and 50 hint values, with no old prefix, missing hint, exact answer
    or first-three-letter answer prefix; all hints are within 90 characters (maximum 82). `Build-Content.py`,
    `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-225-a2packing-meaning-hints).
- [x] **JL-226 - `a2.past-continuous`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with short Russian
  situation or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 25 vocabulary exercises and 50 hint values, with no old prefix, missing hint, exact answer
    or first-three-letter answer prefix; all hints are within 90 characters (maximum 76). `Build-Content.py`,
    `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-226-a2past-continuous-meaning-hints).
- [x] **JL-227 - `a2.past`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with short Russian
  situation or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 25 vocabulary exercises and 50 hint values, with no old prefix, missing hint, exact answer
    or first-three-letter answer prefix; all hints are within 90 characters (maximum 85). `Build-Content.py`,
    `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-227-a2past-meaning-hints).
- [x] **JL-228 - `a2.phrasal-morning`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with short Russian
  situation or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 25 vocabulary exercises and 50 hint values, with no old prefix, missing hint, exact answer
    or first-three-letter answer prefix; all hints are within 90 characters (maximum 73). `Build-Content.py`,
    `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-228-a2phrasal-morning-meaning-hints).
- [x] **JL-229 - `a2.plans`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with short Russian
  situation or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 25 vocabulary exercises and 50 hint values, with no old prefix, missing hint, exact answer
    or first-three-letter answer prefix; all hints are within 90 characters (maximum 79). `Build-Content.py`,
    `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-229-a2plans-meaning-hints).
- [x] **JL-230 - `a2.progress-update`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with short Russian
  situation or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 25 vocabulary exercises and 50 hint values, with no old prefix, missing hint, exact answer
    or first-three-letter answer prefix; all hints are within 90 characters (maximum 67). `Build-Content.py`,
    `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-230-a2progress-update-meaning-hints).
- [x] **JL-231 - `a2.return-item`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with short Russian
  situation or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 25 vocabulary exercises and 50 hint values, with no old prefix, missing hint, exact answer
    or first-three-letter answer prefix; all hints are within 90 characters (maximum 76). `Build-Content.py`,
    `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-231-a2return-item-meaning-hints).
- [x] **JL-232 - `a2.service-desk`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with short Russian
  situation or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 25 vocabulary exercises and 50 hint values, with no old prefix, missing hint, exact answer
    or first-three-letter answer prefix; all hints are within 90 characters (maximum 76). `Build-Content.py`,
    `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-232-a2service-desk-meaning-hints).
- [x] **JL-233 - `a2.technical-help`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with short Russian
  situation or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 25 vocabulary exercises and 50 hint values, with no old prefix, missing hint, exact answer,
    first-three-letter answer prefix or direct vocabulary meaning; all hints are within 90 characters (maximum 80). `Build-Content.py`,
    `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-233-a2technical-help-meaning-hints).
- [x] **JL-234 - `a2.travel-changes`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with short Russian
  situation or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 25 vocabulary exercises and 50 hint values; no old prefix or hints over 90 characters remain.
    `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-234-a2travel-changes-meaning-hints).
- [x] **JL-235 - `a2.video-calls`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with short Russian
  situation or usage clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 25 vocabulary exercises and 50 hint values, with no old prefix, missing hint, exact answer,
    first-three-letter answer prefix or direct vocabulary meaning; all hints are within 90 characters (maximum 82). `Build-Content.py`,
    `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-235-a2video-calls-meaning-hints).
- [x] **JL-236 - `a2.word-choice`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with short Russian
  situation or usage clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 25 vocabulary exercises and 50 hint values, no old prefix, exact answer, first-three-letter
    answer prefix or direct vocabulary meaning; all hints are within 90 characters (maximum 71). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-236-a2word-choice-meaning-hints).
- [x] **JL-237 - `a2.word-use`: meaning hints.** Replaced 25 exercise hints and 25 matching review-context hints with short Russian
  situation or usage clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 25 vocabulary exercises and 50 hint values, no old prefix, exact answer, first-three-letter
    answer prefix or direct vocabulary meaning; all hints are within 90 characters (maximum 87). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-237-a2word-use-meaning-hints).
- [x] **JL-238 - `b1.clarify-requirements`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  situation or usage clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 34 vocabulary exercises and 68 hint values, no old prefix, exact answer, first-three-letter
    answer prefix or direct vocabulary meaning; all hints are within 90 characters (maximum 87). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-238-b1clarify-requirements-meaning-hints).
- [x] **JL-239 - `b1.collocations`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  situation or usage clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 34 vocabulary exercises and 68 hint values, no old prefix, exact answer, first-three-letter
    answer prefix or direct vocabulary meaning; all hints are within 90 characters (maximum 81). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-239-b1collocations-meaning-hints).
- [x] **JL-240 - `b1.conditions`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  situation or usage clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 34 vocabulary exercises and 68 hint values, no old prefix, exact answer, first-three-letter
    answer prefix or direct vocabulary meaning; all hints are within 90 characters (maximum 83). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-240-b1conditions-meaning-hints).
- [x] **JL-241 - `b1.cv-profile`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  situation or usage clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 34 vocabulary exercises and 68 hint values, no old prefix, exact answer, first-three-letter
    answer prefix or direct vocabulary meaning; all hints are within 90 characters (maximum 84). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-241-b1cv-profile-meaning-hints).
- [x] **JL-242 - `b1.daily-standup`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  situation or usage clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 34 vocabulary exercises and 68 hint values, no old prefix, exact answer, first-three-letter
    answer prefix or direct vocabulary meaning; all hints are within 90 characters (maximum 84). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-242-b1daily-standup-meaning-hints).
- [x] **JL-243 - `b1.disagree-politely`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  situation or usage clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 34 vocabulary exercises and 68 hint values, no old prefix, exact answer, first-three-letter
    answer prefix or direct vocabulary meaning; all hints are within 90 characters (maximum 76). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-243-b1disagree-politely-meaning-hints).
- [x] **JL-244 - `b1.duration`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  situation or usage clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 34 vocabulary exercises and 68 hint values, no old prefix, exact answer, first-three-letter
    answer prefix or direct vocabulary meaning; all hints are within 90 characters (maximum 76). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-244-b1duration-meaning-hints).
- [x] **JL-246 - `b1.everyday-phrasal`: meaning hints.** Replaced 39 exercise hints and 39 matching review-context hints with short Russian
  situation or usage clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted search found no old prefix or hint longer than 90 characters; review confirmed no answer or initial-letter cues,
    and `git diff --numstat` confirmed exactly 78 hint-line replacements. `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-246-b1everyday-phrasal-meaning-hints).
- [x] **JL-247 - `b1.everyday-words`: meaning hints.** Replaced 39 exercise hints and 39 matching review-context hints with short Russian
  meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: the diff confirmed exactly 78 hint-line replacements; no old prefix remains, no hint is over 90 characters, and manual
    review found no answer or initial-letter cues. `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49
    `Test-ContentValidator.py` tests passed. See [Validation](VALIDATION.md#jl-247-b1everyday-words-meaning-hints).
- [x] **JL-249 - `b1.express-concerns`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  situation or usage clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: targeted checks confirmed 34 vocabulary exercises and 68 hints, no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 90). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-249-b1express-concerns-meaning-hints).
- [x] **JL-250 - `b1.household-repair`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 34 vocabulary exercises and 68 hints, no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 87). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-250-b1household-repair-meaning-hints).
- [x] **JL-251 - `b1.learning-progress`: meaning hints.** Replaced 10 exercise hints and 10 matching review-context hints with short Russian
  meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 10 vocabulary exercises and 20 hints, no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 84). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-251-b1learning-progress-meaning-hints).
- [x] **JL-252 - `b1.meet-new-people`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: exactly 68 hint lines changed; a targeted review confirmed no old prefix, answer, first-three-letter cue or direct
    `vocabularyMeaning`, and all hints are within 90 characters. `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check`
    and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-252-b1meet-new-people-meaning-hints).
- [x] **JL-254 - `b1.messages`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 34 vocabulary exercises and 68 hints, no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 83). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-254-b1messages-meaning-hints).
- [x] **JL-255 - `b1.negotiate-deadline`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 34 vocabulary exercises and 68 hints, no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 81). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-255-b1negotiate-deadline-meaning-hints).
- [x] **JL-256 - `b1.neighbour-project`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 34 vocabulary exercises and 68 hints, no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 73). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-256-b1neighbour-project-meaning-hints).
- [x] **JL-257 - `b1.neighbour-surprise-day`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short
  Russian meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 34 vocabulary exercises and 68 hints, no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 83). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-257-b1neighbour-surprise-day-meaning-hints).
- [x] **JL-258 - `b1.phrasal-actions`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 34 vocabulary exercises and 68 hints, no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 83). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-258-b1phrasal-actions-meaning-hints).
- [x] **JL-259 - `b1.phrasal-arrangements`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted review confirmed 34 vocabulary exercises and 68 hints within 90 characters, without answer or initial-letter
    clues; `git grep` found no old prefix. `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49
    `Test-ContentValidator.py` tests passed. See [Validation](VALIDATION.md#jl-259-b1phrasal-arrangements-meaning-hints).
- [x] **JL-260 - `b1.phrasal-work`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 34 vocabulary exercises and 68 hints, no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 86). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-260-b1phrasal-work-meaning-hints).
- [x] **JL-261 - `b1.project-brief`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 34 vocabulary exercises and 68 hints, no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 80). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-261-b1project-brief-meaning-hints).
- [x] **JL-263 - `b1.reported-update`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  meaning, use or grammar clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 34 vocabulary exercises and 68 hints, no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 67). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-263-b1reported-update-meaning-hints).
- [x] **JL-264 - `b1.return-refund`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  meaning, use or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 34 vocabulary exercises and 68 hints, no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 73). `Build-Content.py`,
    `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-264-b1return-refund-meaning-hints).
- [x] **JL-265 - `b1.share-experience`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  meaning, use or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 34 vocabulary exercises and 68 hints, no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 72). `Build-Content.py`,
    `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-265-b1share-experience-meaning-hints).
- [x] **JL-266 - `b1.share-opinion`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  meaning, use or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 34 vocabulary exercises and 68 hints, no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 82). `Build-Content.py`,
    `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-266-b1share-opinion-meaning-hints).
- [x] **JL-267 - `b1.support-a-point`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  meaning, use or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 34 vocabulary exercises and 68 hints, no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 70). `Build-Content.py`,
    `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-267-b1support-a-point-meaning-hints).
- [x] **JL-268 - `b1.travel-repair`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  meaning, use or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted check confirmed 34 vocabulary exercises and 68 hints, no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 82). `Build-Content.py`,
    `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-268-b1travel-repair-meaning-hints).
- [x] **JL-269 - `b1.troubleshooting`: meaning hints.** Replaced 10 exercise hints and 10 matching review-context hints with short Russian
  meaning, use or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only hints changed; all 20 have no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 84). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-269-b1troubleshooting-meaning-hints).
- [x] **JL-271 - `b1.video-support`: meaning hints.** Replaced 10 exercise hints and 10 matching review-context hints with short Russian
  meaning, use or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only hints changed; all 20 have no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 89). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-271-b1video-support-meaning-hints).
- [x] **JL-272 - `b1.word-deadlines`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  meaning, use or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only hints changed; all 68 have no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 78). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-272-b1word-deadlines-meaning-hints).
- [x] **JL-273 - `b1.work-experience`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  meaning, use or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only hints changed; all 68 have no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 71). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-273-b1work-experience-meaning-hints).
- [x] **JL-274 - `b1.work-requirements`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  meaning, use or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only hints changed; all 68 have no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 77). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-274-b1work-requirements-meaning-hints).
- [x] **JL-275 - `b2.architecture-options`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  meaning, use or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only hints changed; all 68 have no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 83). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-275-b2architecture-options-meaning-hints).
- [x] **JL-276 - `b2.bug-report`: meaning hints.** Replaced 34 exercise hints and 34 matching review-context hints with short Russian
  meaning, use or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only hints changed; all 68 have no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all hints are within 90 characters (maximum 85). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-276-b2bug-report-meaning-hints).
- [x] **JL-278 - `b2.decisions`: meaning hints.** Replaced 34 exercise and 34 matching review-context hints with short Russian
  situation clues; answers and all other card data are unchanged.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only hints changed; all 68 have no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; the maximum length is 90 characters. `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-278-b2decisions-meaning-hints).
- [x] **JL-279 - `b2.disagree-with-evidence`: meaning hints.** Replaced 34 exercise and 34 matching review-context hints with short Russian
  situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only hints changed; all 68 have no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all are within 90 characters (maximum 80). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-279-b2disagree-with-evidence-meaning-hints).
- [x] **JL-280 - `b2.everyday-expressions`: meaning hints.** Replaced 39 exercise hints and 39 matching review-context hints with short Russian
  meaning, use or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only hints changed; all 78 have no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all are within 90 characters (maximum 78). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-280-b2everyday-expressions-meaning-hints).
- [x] **JL-282 - `b2.everyday-words`: meaning hints.** Replaced 39 exercise hints and 39 matching review-context hints with short Russian
  meaning, use or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only hints changed; all 78 have no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; all are within 90 characters (maximum 59). `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-282-b2everyday-words-meaning-hints).
- [x] **JL-283 - `b2.evidence`: meaning hints.** The tracked source already contains 34 meaning hints with matching review-context hints; no content changes were needed.
  - Priority assigned when selected: Medium.
  - Evidence: a current-source audit confirmed 68 matching hints, maximum length 69, no stale prefix, full answer, first-three-letter or exact `vocabularyMeaning` leak, and one correct option per choice exercise. `Build-Content.py --check`, `Validate-Content.py` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-283-b2evidence-meaning-hints).
- [x] **JL-284 - `b2.follow-complex-instructions`: meaning hints.** Replaced 34 exercise and 34 matching review-context hints with short
  Russian meaning or use clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only hints changed; all 68 have no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; the maximum length is 63 characters. `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-284-b2follow-complex-instructions-meaning-hints).
- [x] **JL-285 - `b2.hypotheses`: meaning hints.** Replaced 34 exercise and 34 matching review-context hints with short Russian meaning or
  use clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only hints changed; all 68 have no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; the maximum length is 68 characters. `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-285-b2hypotheses-meaning-hints).
- [x] **JL-286 - `b2.idioms`: meaning hints.** Replaced 34 exercise and 34 matching review-context hints with short Russian meaning, use or
  situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only hints changed; all 68 have no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; the maximum length is 72 characters. `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-286-b2idioms-meaning-hints).
- [x] **JL-287 - `b2.lunch-space`: meaning hints.** Replaced 34 exercise and 34 matching review-context hints with short Russian meaning or
  situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only hints changed; all 68 have no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; the maximum length is 70 characters. `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-287-b2lunch-space-meaning-hints).
- [x] **JL-288 - `b2.meeting-actions`: meaning hints.** Replaced 10 exercise and 10 matching review-context hints with short Russian meaning or
  use clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only the 20 hint fields changed; all match their review pairs, have no old prefix, exact
    answer, first-three-letter answer prefix or exact `vocabularyMeaning`, and are within 90 characters (maximum 73). `Build-Content.py`,
    `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-288-b2meeting-actions-meaning-hints).
- [x] **JL-289 - `b2.meeting-follow-up`: meaning hints.** Replaced 34 exercise and 34 matching review-context hints with short Russian
  meaning or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only hints changed; all 68 have no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; the maximum length is 80 characters. `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-289-b2meeting-follow-up-meaning-hints).
- [x] **JL-290 - `b2.negotiate-compromise`: meaning hints.** Replaced 34 exercise and 34 matching review-context hints with short Russian
  meaning or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only hints changed; all 68 have no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; the maximum length is 67 characters. `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-290-b2negotiate-compromise-meaning-hints).
- [x] **JL-291 - `b2.negotiation`: meaning hints.** Replaced 34 exercise and 34 matching review-context hints with short Russian
  meaning or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only the 68 hint fields changed; all match their review pairs, have no old prefix, exact
    answer, first-three-letter answer prefix or exact `vocabularyMeaning`, and are within 90 characters (maximum 75). `Build-Content.py`,
    `Validate-Content.py`, `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-291-b2negotiation-meaning-hints).
- [x] **JL-292 - `b2.phrasal-followup`: meaning hints.** Replaced 34 exercise and 34 matching review-context hints with short Russian
  meaning or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only hints changed; all 68 have no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; the maximum length is 78 characters. `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-292-b2phrasal-followup-meaning-hints).
- [x] **JL-293 - `b2.presentation-brief`: meaning hints.** Replaced 10 exercise and 10 matching review-context hints with short Russian
  meaning or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only hints changed; all 20 have no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; the maximum length is 64 characters. `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-293-b2presentation-brief-meaning-hints).
- [x] **JL-294 - `b2.professional-correspondence`: meaning hints.** Replaced 10 exercise and 10 matching review-context hints with short Russian
  meaning or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only hints changed; all 20 have no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; the maximum length is 72 characters. `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-294-b2professional-correspondence-meaning-hints).
- [x] **JL-295 - `b2.project-risk`: meaning hints.** Replaced 34 exercise and 34 matching review-context hints with short Russian
  meaning or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only hints changed; all 68 have no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; the maximum length is 71 characters. `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-295-b2project-risk-meaning-hints).
- [x] **JL-296 - `b2.proverbs`: meaning hints.** Replaced 34 exercise and 34 matching review-context hints with short Russian
  meaning or situation clues that do not reveal the answer or its initial letters.
  - Priority assigned when selected: Medium.
  - Evidence: a targeted comparison confirmed only hints changed; all 68 have no old prefix, exact answer, first-three-letter answer
    prefix or direct `vocabularyMeaning`; the maximum length is 70 characters. `Build-Content.py`, `Validate-Content.py`,
    `Build-Content.py --check` and all 49 `Test-ContentValidator.py` tests passed. See
    [Validation](VALIDATION.md#jl-296-b2proverbs-meaning-hints).
- [x] **LE-230 - Put the main action first on Today.** Today keeps the topic heading, the four time choices in one row and
  Start above the fold; the course-wide counts and bar moved off Today (Progress already shows them); the heading is
  smaller and short windows hide the time explanation.
  - Decision: the first-run welcome card stays above the plan; its three entry choices are the next step on a new profile.
  - Evidence: `TodayFoldPlayModeTests` and the affected PlayMode fixtures passed, EditMode 588/588. See
    [Validation](VALIDATION.md#le-230-today-main-action).
- [x] **LE-231 - Rework the Practice hub.** Practice shows a topic search, a Topics group and a separate Tools group. Each of the six
  tools has an icon, a name and a short description. "По уровням" became the bordered control "Выбрать по уровню" beside the Topics
  heading, and subject cards keep equal widths, so no card stretches over a row in any style.
  - Decision: search ignores the track filter, shows at most eight topics and matches the start of words; it never changes the route.
    Returning from the Words or Phrasal verbs track resets the filter, because the catalog always shows every subject.
  - Decision: `TopicSearch` is project code. UnityTemplates has no text search module and HelpReader `ObjectSearch` ranks recipe pages;
    only its rule that every typed word must match was reused.
  - Evidence: `TopicSearchTests`, `TopicNavigationPlayModeTests`, EditMode 743/743, PlayMode 90/90. See
    [Validation](VALIDATION.md#le-231-practice-hub).
- [x] **LE-476 - One companion who tells stories instead of giving tips.** The fox and the people no longer speak together. One host
  stands on Today and in the lesson rail, changes after every three cards and gives way to the partner in a dialogue or mission. The
  45-second help offer, format tips and the fox's hint press are removed. Eight hosts have 24 stories each and new reactions.
  - Decision: the first set of lines relied on simple jokes and was replaced the same day after owner feedback with facts, word origins and
    small personal moments; unexplained English words were removed.
  - Decision: `PartnerPresenter` is merged into `CompanionPresenter`; `CompanionRotation` and `CompanionChatter` in Core own the turn
    order and the leak rule. Portraits left the dialogue and mission cards, so nobody is shown twice.
  - Evidence: see [Validation](VALIDATION.md#le-476-one-companion-with-stories).
- [x] **LE-475 - Fix two Today layout findings.** The time row wraps when its labels do not fit, so no label breaks or is cut at 600x720.
  The hero fox stays inside its scene at 1280x720.
  - Evidence: `ScreenCapturePlayModeTests` reports no finding at 600x720, 960x540 and 1280x720. See
    [Validation](VALIDATION.md#station-aurora-pilot-adventure).
- [x] **LE-477, LE-478, LE-480, LE-481, LE-482, LE-484 - Pilot adventure "Station Aurora".** The food topic at A1 as six episodes where the
  learner is the hero: 64 tasks in four formats, a plot choice in every episode and later lines that depend on it.
  - Decision: `AdventureCatalog` is a separate model. `StoryDefinition` has no speakers, tasks or branches, and `MissionDefinition` allows
    six nodes and typed intents only. UnityTemplates has no dialogue module.
  - Decision: scene answers are practice and record no evidence; the episode ends with ordinary cards of the linked topic (LE-479).
  - Decision: progress has its own save slot `adventure-progress-v1` instead of the lesson checkpoint, so a lesson and an episode can both
    stay unfinished.
  - Decision: the other seasons (LE-489 to LE-496) wait at the owner's request.
  - Evidence: see [Validation](VALIDATION.md#station-aurora-pilot-adventure).
- [x] **LE-487 - Show topics as a shelf of seasons.** Practice shows every season with a cover, its question and the episode reached;
  any season opens its own episodes, so new seasons (LE-489 to LE-496, LE-522) can be played once written.
  - Decision: seasons are cards in Practice above the topics, not a separate screen. "Сразу к темам" keeps the plain list one press away.
  - Decision: a cover is one of the ten existing city scenes with the lead character in front, stored as `cover` and `lead` in the season.
    No new art is needed, and each planned season has its own scene in the [season plan](SEASON_PLAN.md).
  - Decision: the shelf has ten authored places, as many as the plan has seasons; content with more is rejected. Seasons are never locked.
  - Evidence: see [Validation](VALIDATION.md#le-487-shelf-of-seasons).
- [x] **LE-232 - Rework Progress.** One scroll area, the roadmap grouped by level with finished groups collapsed, and a topic row opens
  that topic.
  - Decision: the lists stay `ListView` with authored row templates, sized to their full content, because the project forbids building the
    tree in code. Rows therefore have a fixed height. UnityTemplates has no module for this.
  - Decision: "finished" means every card of every topic in the level was recalled independently.
  - Evidence: see [Validation](VALIDATION.md#le-232-progress-screen).
- [x] **LE-235 - Structure the rule card.** Pattern, examples, explanation and common mistake are separate labels of one
  authored `RuleCard.uxml`, used by the lesson introduction, the topic preview and the in-exercise rule.
  - Decision: `pattern` and `mistake` are new unit fields filled for all 145 topics; the 53 existing "Для русскоязычных"
    notes moved from `rule` into `mistake`. Examples stay the part of `rule` after the blank line.
  - Evidence: see [Validation](VALIDATION.md#le-235-rule-card).
- [x] **LE-515 - Word blocks before typing.** Tapping or dragging blocks is the default answer input; typing appears for practised
  material and mainly from B1.
  - Decision: blocks are generated from the authored answers and nearby course words, so no content file changed. Two input buttons on the
    card switch the mode; the choice is not saved, so no save format changed.
  - Decision: block answers are Assembly evidence. A0-A2 can-do statements are therefore confirmed later, on a typed repeat.
  - UnityTemplates has no drag-and-drop module, so `WordBlockDrag` is a small local manipulator.
  - Evidence: see [Validation](VALIDATION.md#le-515-word-blocks-before-typing).
- [x] **LE-274 - Give topics a small shared plot.** Six A2 pilot topics now tell one problem from the first text to the last dialogue, with the
  learner as the hero: a box without a name (`a2.past-continuous`), a lost suitcase (`a2.delays-luggage`), a flat with strange music
  (`a2.choosing-flat`), friends who are all busy on Friday (`a2.invitations`), a Sunday walk (`a2.health-advice`) and an unknown guest in a
  call (`a2.video-calls`). 67 cards were rewritten.
  - Decision: only scene texts changed. IDs, answers, options, lessons and stages are the same, so saved progress stays valid.
  - Decision: no new unit field, screen or save. Each card restates its situation, because reviews show cards one at a time.
  - Decision: `Tools/TopicPlots.py` lists the topics and their questions, and the validator checks characters, scene count and the closing dialogue.
  - The other topics are LE-516 and LE-517.
  - Evidence: see [Validation](VALIDATION.md#le-274-small-shared-plots).
- [x] **LE-275 - Mix formats across a Today plan.** At most two cards of one format in a row when the selected cards allow it, and the last
  card is one the learner has recalled, or at least answered correctly, before.
  - Decision: a format is the learner's action: choose, text or dialogue, blocks, pairs, typing.
  - Decision: only the order changes, not the selection. Reviews still lead, but one may move later as a separator and one is kept for the
    end when at least two are planned; a single due review opens the plan, so leaving early does not lose it. New cards keep their authored order, so a longer run remains when the plan has nothing to separate them.
  - Decision: in A0-A2 blocks are not typed recall, so few cards count as recalled. A correct earlier answer is the fallback for the end.
  - Decision: review-only sessions, session repairs and the mission keep their place; no save format changed.
  - Evidence: see [Validation](VALIDATION.md#le-275-mixed-today-plans).
- [x] **LE-276 - Find the mistake.** The learner taps the wrong word in a sentence and types the replacement; 81 A1–B2 correction
  cards use it.
  - Decision: the fix is typed, not chosen, so no new distractors are authored.
  - Decision: only existing correction cards with exactly one replaced word take the format (new `faulty` field). No card IDs, answers,
    lessons or save formats changed.
  - Decision: one attempt with recognition evidence; after an unassisted success the card goes back to blocks or typing.
  - Evidence: see [Validation](VALIDATION.md#le-276-find-the-mistake).
- [x] **LE-277 - Put a conversation in order.** The learner presses shuffled lines in order; 92 A0-B2 dialogue cards, one per topic, use it.
  - Decision: existing dialogues with one natural order are marked `arrange`. No card IDs, answers, lessons or save formats changed.
  - Decision: one attempt with recognition evidence; after an unassisted success the card returns to its comprehension question.
  - Decision: four topics whose lines fit more than one order stay unmarked.
  - Evidence: see [Validation](VALIDATION.md#le-277-put-a-conversation-in-order).
- [x] **LE-518 - Fix the four `NullStored*` tests.** The shared RD.Save module rejects a file holding `null` in its serializer with
  `InvalidSaveDataException`, before the repository check runs. With no readable backup, `SaveStore` wraps it as "no valid primary or backup
  copy". The original file was never touched.
  - Cause: the tests were added on 25 December 2026 and expected the text of the repository check, which a `null` file never reaches.
    This `SaveStore` wrapping dates from August 2026, so it was not a regression in the shared module.
  - Settings, personal vocabulary and the skill profile already blocked writes after such a load. The v1 `ProfileRepository` did not: only the
    stopped boot protected its file. It now rejects saves until a later load succeeds.
  - Decision: tests check the exception type, the unchanged file and the blocked save, not the message text of the shared module.
  - Evidence: see [Validation](VALIDATION.md#le-518-null-save-files).
- [x] **LE-519 - Keep a damaged save that its backup replaces.** When the primary file was damaged or unsupported but its `.bak` was readable,
  the repositories loaded the backup and allowed writes. The first save moved the damaged file into `.bak` and the second erased it.
  - `DamagedSavePreservingStorage` wraps the shared `FileSaveStorage` for every slot and copies the rejected file to `damaged-<UTC time>`
    before the next write. A failed copy stops the write, so the save can be retried.
  - Decision: recovery from the backup stays automatic and saving continues. Blocking writes would make a recoverable save read-only.
  - Decision: the wrapper is local, because RD.Save has no hook for this and the shared module is not edited for one project.
  - Evidence: see [Validation](VALIDATION.md#le-519-damaged-saves-replaced-by-a-backup).
- [x] **LE-239 - Handle Android Back and exit.** Back closes the top layer, returns to the previous screen and leaves the app from Today.
  - Decision: from the Practice catalog Back goes to Today first. It does not leave while an answer or setting waits to be saved.
    Escape on PC never closes the app.
  - Evidence: see [Validation](VALIDATION.md#le-239-android-back).
- [x] **LE-240 - Configure answer fields for touch keyboards.** The lesson, mission, adventure and placement writing fields turn
  off autocorrection, hide the native mobile input box and ask for an ASCII keyboard. The screen is padded by the keyboard
  height and scrolls to the question, the field and the action.
  - Decision: while the keyboard is open the back header, the input switch and "add to My Words" are hidden and the context text
    is smaller. Search and My Words fields keep the system defaults, because they also take Russian text.
  - Evidence: see [Validation](VALIDATION.md#le-240-touch-keyboards).
- [x] **LE-241 - Stop active time when the window loses focus.** Losing focus or pausing the application stops the session
  clock; it resumes only when the window is focused and the application is not paused.
  - Note: the code and its PlayMode test were already in commit `0f48df3`; this pass verified them and closed the task.
  - Evidence: see [Validation](VALIDATION.md#le-241-focus-loss).
- [x] **LE-242 - Offer voice recording only on request.** The model card and the mission show one “Потренировать
  произношение” action; it opens the recorder with a short note, and playback and delete appear only once a recording
  exists. Moving to another card or line closes it.
  - Evidence: see [Validation](VALIDATION.md#le-242-recording-on-request).
- [x] **LE-244 - Add a text size setting.** Settings offers 100%, 115% and 130%, saved and applied at once. Every font size in
  `Everyday.uss` is an `--fs-*` variable; at 130% the compact side rail is tightened (its companion shrinks) and the
  Progress rows are heightened.
  Evidence: EditMode 853/853, PlayMode 107/107 including fit checks of Settings, Today, Practice and Progress at 600x720 and
  960x540; also pictures, dictionary, My Words and one lesson card. Missions, stories and the season have no fit check at
  130%; dropdown popups keep the base size.
- [x] **LE-243 - Rewrite technical interface wording** in plain Russian. Replaced 38 strings: the roadmap and progress
  notes, dialogue practice, extra placement tasks, personal vocabulary transfer, the focus note and weekly strands.
  `welcomeChooseNote` no longer says that topics are below. The vocabulary source note no longer names a repository file;
  the licence attribution is unchanged.
  - Priority assigned when selected: Medium.
  - Evidence: see [Validation](VALIDATION.md#le-243-plain-interface-wording).

- [x] **LE-483 - Check the pilot season.** All six episodes of "Station Aurora" were played in the Editor with right,
  wrong, hinted and revealed answers on both branches. Fixed: the hint was shown twice after a mistake; a correct answer
  after a hint or translation was titled as a shown answer; three valid word orders were rejected; one ending mentioned
  the searchlight even when the learner had kept the kitchen warm. No learner has tried the season. Evidence:
  [VALIDATION](VALIDATION.md#le-483-pilot-season-check-and-le-500-story-positions).
- [x] **LE-500 - Remember told stories between sessions.** Settings keep the last story of each host, so the next launch
  continues. A damaged position falls back to the date. Evidence:
  [VALIDATION](VALIDATION.md#le-483-pilot-season-check-and-le-500-story-positions).

- **LE-511 - Two truths and one invention.** Implemented on Today for its seven rotating hosts. Acceptance remains open
  pending Play verification. Unity compilation passed. [Validation](VALIDATION.md#le-511-two-truths-and-one-invention).

- [x] **LE-501 - Tell stories in chains.** All 15 hosts have four three-part stories. Each question, clue and answer is a separate
  Russian line, told on a different exercise card by the same host.
  - Priority assigned when selected: Medium.
  - Decision: append the parts to the existing per-host story sequence and reuse the saved position. Today, guides and companion
    presses can offer a standalone story while a part waits for an exercise card.
  - Evidence: [Validation](VALIDATION.md#le-501-companion-story-chains).

- [x] **LE-502 - Match stories to the topic.** Twenty localized lines cover all ten curriculum themes.
  - Priority assigned when selected: Medium.
  - Decision: theme-tagged lines alternate with the general pool on exercise cards. The existing leak filter applies, and pending
    chain parts have priority. Topic lines leave the saved host sequence in place.
  - Evidence: [Validation](VALIDATION.md#le-502-topic-matched-companion-stories).

- [x] **LE-503 - Grow the English with the level.** Set the rule in the GDD under "English in lines".
  - Priority assigned when selected: Medium.
  - Decision: allow short standalone English sentences on B1, B2 and optional C1 exercise cards with an authored Russian
    translation on request. Use the card level so mixed sessions respect the boundary. Keep the same word check and do not
    treat opening a story translation as exercise assistance.
  - Implementation and pilot content are tracked in LE-520.

- [x] **LE-509 - Add two new hosts.** Selma is an astronomer and Hugo is a retired sea captain. Each has eight portrait
  expressions, 24 standalone stories, four three-part stories and the regular reaction lines.
  - Priority assigned when selected: Medium.
  - Decision: append both to the lesson rail rotation and provide named portraits for dialogue without changing the
    portrait assignments of existing unnamed speakers. Provenance and rejected assets are in [Asset sources](ASSETS.md).
  - Evidence: [Validation](VALIDATION.md#le-509-two-new-companion-hosts).

- [x] **LE-282 - Simplify a dictionary row.** Listening is an icon, the other actions open from the row, one row at a
  time, and the status appears only when there is one. Also fixed: the listen icon file was missing, and at 130% on a
  narrow window the welcome tiles wrapped into a second column outside the screen.
  Evidence: see [Validation](VALIDATION.md#le-282-dictionary-row).

- [x] **LE-283 - Tidy Settings.** "О приложении" is the last card, below the save status and Done; the subtitle names what
  Settings offers now; the focus note has no "due" or "speaking" wording (already fixed before this task).
  Evidence: [VALIDATION.md](VALIDATION.md), "LE-283 Settings". The clipped text found on the way was fixed
  the same day: [VALIDATION.md](VALIDATION.md), "Text clipping at 130% and in the rail".

- [x] **JL-297 - `b2.reporting` meaning hints.** Replaced the first-letter clues with short Russian meaning and use hints in the exercises and their review contexts.
  - Also corrected the malformed review example for `bring someone up to speed`.
  - Evidence: 34 exercise pairs / 68 hints passed the targeted audit; content checks and all 49 content-validator tests passed. See [Validation](VALIDATION.md#jl-297-b2reporting-meaning-hints).
- [x] **JL-298 - `b2.summarize-discussion` meaning hints.** Replaced the first-letter clues with short Russian meaning and use hints in the exercises and their review contexts.
  - Evidence: 34 exercise pairs / 68 hints passed the targeted audit; content checks and all 49 content-validator tests passed. See [Validation](VALIDATION.md#jl-298-b2summarize-discussion-meaning-hints).
- [x] **JL-299 - `b2.weigh-trade-offs` meaning hints.** Replaced 34 first-letter clues with short Russian meaning and use hints in the exercises and their review contexts.
  - Priority assigned when selected: Medium.
  - Evidence: 34 exercise pairs / 68 hints passed the targeted audit (maximum 72 characters; no answer, initial-letter or direct-meaning leaks; every choice exercise has one correct option). `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 content-validator tests passed. See [Validation](VALIDATION.md#jl-299-b2weigh-trade-offs-meaning-hints).
- [x] **JL-301 - `b2.write-clear-email` meaning hints.** Replaced 34 first-letter clues with short Russian meaning and use hints in the exercises and their review contexts.
  - Priority assigned when selected: Medium.
  - Evidence: 34 exercise pairs / 68 hints passed the targeted audit (maximum 70 characters; no answer, initial-letter or direct-meaning leaks; every choice exercise has one correct option). `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 content-validator tests passed. See [Validation](VALIDATION.md#jl-301-b2write-clear-email-meaning-hints).
- [x] **JL-302 - `b2.write-procedure` meaning hints.** Replaced 34 first-letter clues with short Russian meaning and use hints in the exercises and their review contexts.
  - Priority assigned when selected: Medium.
  - Evidence: 34 exercise pairs / 68 hints passed the targeted audit (maximum 78 characters; no answer, initial-letter or direct-meaning leaks; every choice exercise has one correct option). `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 content-validator tests passed. See [Validation](VALIDATION.md#jl-302-b2write-procedure-meaning-hints).
- [x] **JL-303 - `c1.everyday-expressions` meaning hints.** Replaced five first-letter clues with short Russian meaning and use hints in the exercises and their review contexts.
  - Priority assigned when selected: Medium.
  - Evidence: 5 exercise pairs / 10 hints passed the targeted audit (maximum 62 characters; no answer, initial-letter or direct-meaning leaks). `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 content-validator tests passed. See [Validation](VALIDATION.md#jl-303-c1everyday-expressions-meaning-hints).
- [x] **JL-304 - `c1.everyday-phrasal` meaning hints.** Replaced five first-letter clues with short Russian meaning and use hints in the exercises and their review contexts.
  - Priority assigned when selected: Medium.
  - Evidence: 5 exercise pairs / 10 hints passed the targeted audit (maximum 77 characters; no answer, initial-letter or direct-meaning leaks). `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 content-validator tests passed. See [Validation](VALIDATION.md#jl-304-c1everyday-phrasal-meaning-hints).
- [x] **JL-305 - `c1.everyday-words` meaning hints.** Replaced five first-letter clues with short Russian meaning and use hints in the exercises and their review contexts.
  - Priority assigned when selected: Medium.
  - Evidence: 5 exercise pairs / 10 hints passed the targeted audit (maximum 69 characters; no answer, initial-letter or exact `vocabularyMeaning` leaks). `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 content-validator tests passed. See [Validation](VALIDATION.md#jl-305-c1everyday-words-meaning-hints).
- [x] **JL-189 - `a1.everyday-words` meaning hints.** Replaced 15 first-letter vocabulary clues and 14 matching review-context clues with short Russian meaning or grammar hints.
  - Priority assigned when selected: Medium.
  - Evidence: 15 exercise hints / 14 matching review hints passed the targeted audit (29 hints total, maximum 80 characters; no answer, initial-letter or exact-meaning leaks; each choice exercise has exactly one correct option). `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 content-validator tests passed. See [Validation](VALIDATION.md#jl-189-a1everyday-words-meaning-hints).
- [x] **JL-200 - `a1.public-transport-actions` meaning hints.** Replaced 15 first-letter clues with short Russian meaning, use and grammar hints in the exercises and their review contexts.
  - Priority assigned when selected: Medium.
  - Evidence: 15 exercise hints / 14 matching review hints passed the targeted audit (29 hints total, maximum 76 characters; no answer, initial-prefix, stale-prefix or exact-meaning leaks; every choice exercise has exactly one correct option). `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 content-validator tests passed. See [Validation](VALIDATION.md#jl-200-a1public-transport-actions-meaning-hints).
- [x] **JL-205 - `a1.shop-size` meaning hints.** Replaced 13 first-letter clues with short Russian meaning, use and grammar hints in the exercises and their review contexts.
  - Priority assigned when selected: Medium.
  - Evidence: 13 exercise hints / 12 matching review hints passed the targeted audit (25 hints total, maximum 83 characters; no answer, initial-prefix, stale-prefix or exact-meaning leaks; every choice exercise has exactly one correct option). `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 content-validator tests passed. See [Validation](VALIDATION.md#jl-205-a1shop-size-meaning-hints).
- [x] **JL-210 - `a2.change-booking` meaning hints.** Replaced 25 first-letter clues with short Russian meaning, use and grammar hints in the exercises and their review contexts.
  - Priority assigned when selected: Medium.
  - Evidence: 25 exercise hints / 25 matching review hints passed the targeted audit (50 hints total, maximum 87 characters; no answer, initial-prefix, stale-prefix or exact-meaning leaks; every choice exercise has exactly one correct option). `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 content-validator tests passed. See [Validation](VALIDATION.md#jl-210-a2change-booking-meaning-hints).
- [x] **JL-245 - `b1.everyday-expressions` meaning hints.** Replaced 39 first-letter clues with short Russian meaning, use and grammar hints in the exercises and their review contexts.
  - Priority assigned when selected: Medium.
  - Evidence: 39 exercise/review pairs / 78 hints passed the targeted audit (maximum 87 characters; no answer, initial-prefix, stale-prefix or exact-meaning leaks; every choice exercise has exactly one correct option). `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and all 49 content-validator tests passed. See [Validation](VALIDATION.md#jl-245-b1everyday-expressions-meaning-hints).
- [x] **LE-278 - Picture choices for A0 to A2.** 32 cards ask for the word of a picture or the picture of a word, with a switch to the
  written card; IDs, answers and evidence are unchanged.
  - Priority assigned when selected: Medium.
  - Decision: cards are listed one by one in `PictureChoices.json`. The owner ruled out single-colour pictures, so they use colour
    Fluent Emoji art; four cards without a fitting picture stay written. Words in Pictures and interface icons moved to LE-521.
  - Evidence and limits: see [Validation](VALIDATION.md#le-278-picture-choices-28-december-2026). Full PlayMode was not completed.
- [x] **LE-521 - Colour pictures and interface icons.** Words in Pictures and the 32 navigation and tool icons use colour
  Fluent Emoji art.
  - Priority assigned when selected: Medium.
  - Decision: 533 of 2160 cards have a picture that shows the word; the others left the catalog instead of keeping a
    single-colour or misleading picture. The owner approved the download and the removal on 28 December 2026.
  - Evidence and limits: see [Validation](VALIDATION.md#le-521-colour-pictures-and-icons-28-december-2026). PlayMode was run
    class by class.

- [x] **LE-183 - Compare the CI whitespace check with the merge base.** Pull requests now fetch full history and compare
  `HEAD` to the merge base with `origin/$GITHUB_BASE_REF`; local and non-pull-request runs retain the working-tree check.
  - Priority assigned when selected: Medium.
  - Evidence and limits: static review confirmed the pull-request base ref and merge-base diff are wired into the workflow;
    `git diff --check` passed. Tests and GitHub Actions execution were not run during the temporary testing pause. See
    [Validation](VALIDATION.md#le-183-ci-whitespace-check).

- [x] **LE-266 - Correct stale UX and validation notes.** Replaced the obsolete top-navigation mockups with current conceptual
  layouts for the side rail, Today plan, course summary and lesson dock; interface verification now calls for landscape-only
  mobile checks. `VALIDATION.md` already records the LE-153 Player builds and their remaining device limits.
  - Priority assigned when selected: Medium.
  - Evidence and limits: `git diff --check` passed. Documentation-only; no tests, builds, captures or device checks were run.
    Historical limits remain tied to their dated checks. See [Validation](VALIDATION.md#le-266-documentation-refresh).

- [x] **LE-208 - Remove the unused `RD.Audio` reference.** Removed the unused `RD.Audio` assembly reference from
  `LearnEnglish.Infrastructure.asmdef` and updated the architecture diagram. Bootstrap's audio references and the shared
  package remain unchanged.
  - Priority assigned when selected: Low.
  - Evidence and limits: no Infrastructure C# source references `RD.Audio`; the asmdef is valid JSON. Unity
    `7000.0.0b2` compilation succeeded on a follow-up after the initial 120-second wait timed out; Console reported no
    current errors. Tests were not run under the temporary testing pause. See
    [Validation](VALIDATION.md#le-208-infrastructure-assembly-reference).

- [x] **JL-300 - `b2.word-evidence` meaning hints.** Replaced 34 first-letter hints and their 34 matching review-context hints with short Russian meaning or use clues; answers and other exercise fields remain unchanged.
  - Priority assigned when selected: Medium.
  - Evidence and limits: the targeted audit confirmed 34 matching pairs / 68 hints, maximum 81 characters, no answer strings, first-three-letter prefixes or exact `vocabularyMeaning` leaks, and one correct option in each choice exercise. `Build-Content.py`, `Validate-Content.py` and `Build-Content.py --check` passed. `Test-ContentValidator.py` was not run under the temporary testing pause. See [Validation](VALIDATION.md#jl-300-b2word-evidence-meaning-hints).

- [x] **LE-488 - Plan the seasons for A0 to B2.** [Season plan](SEASON_PLAN.md) lists all 145 topics: 85 join one of ten seasons and 60 stay
  plain, with a lead, a question, six plot turns and a main topic per episode.
  - Decision: an episode practises one main topic and a season is a setting, not one topic; the GDD now says so. Joining changes no topic,
    ID or saved progress. No season existed for B2, so LE-522 was added.
  - Evidence and limits: see [Validation](VALIDATION.md#le-488-season-plan-and-le-301-translation-storage). No episode was written.

- [x] **LE-301 - Decide how translations are stored.** Overlays by language, unit and exercise ID in `Content/Locales/<lang>/`; the GDD, the
  technical design and `AGENTS.md` agree. `Tools/ContentLocales.py` checks and merges them, and the content validator calls it.
  - Sample: `a0.hello` in Simplified Chinese, an agent translation without native review.
  - Evidence and limits: see [Validation](VALIDATION.md#le-488-season-plan-and-le-301-translation-storage). The app does not load overlays
    yet (LE-303, LE-304).

- [x] **LE-302 - Sort Russian-dependent exercises.** Every unit and exercise with Cyrillic has a `localization` mark, and the validator
  checks it: 5,868 `translate`, 51 `rewrite`, no `russian-only`.
  - Decision: `rewrite` covers Cyrillic pronunciation notes (A0) and texts that compare English with Russian. The marks were set by script
    from those two signals plus a keyword search; the other texts were not read one by one.
  - Evidence and limits: see [Validation](VALIDATION.md#le-302-localization-marks-and-le-303-interface-tables).

- [x] **LE-303 - Load interface strings by language.** Unity 7000.0.0b2 EditMode: `JsonLocalizationProviderTests` passed 7/7.
  [Validation](VALIDATION.md#le-302-localization-marks-and-le-303-interface-tables).

- [x] `Sonnet / Sol` `Medium` **JL-163 — Tests for `JsonLocalizationProvider`.**
  Code: `Assets/_Project/Runtime/Infrastructure/Localization/JsonLocalizationProvider.cs`. Tests:
  `JsonLocalizationProviderTests.cs` (new file).
  Refusals: `SetLocaleAsync(string locale, CancellationToken cancellationToken)`:
  `arguments.Length > 0) text = string.Format(CultureInfo.InvariantCulture, text, arguments); return true; } public async Awaitable …` →
  `ArgumentException` ("Unsupported locale.").
  No test calls: `TryGet(string key, object[] arguments, out string text)`,
  `SetLocaleAsync(string locale, CancellationToken cancellationToken)`. Cover the usual result and the boundary.
  Coverage added: stored text with and without format arguments, missing-key result, supported locale and
  unsupported-locale refusal.
  Unity 7000.0.0b2 EditMode: `JsonLocalizationProviderTests` passed 7/7.

- [x] `Sonnet / Sol` `Medium` **JL-164 — Tests for `PersonalVocabularyImportBackupRepository`.**
  Code: `Assets/_Project/Runtime/Infrastructure/Persistence/PersonalVocabularyImportBackupRepository.cs`. Tests:
  `PersonalVocabularyImportBackupRepositoryTests.cs` (new file).
  Refusals: constructor `PersonalVocabularyImportBackupRepository(SaveStore store, SkillCatalog skillCatalog)`:
  `store == null` → `ArgumentNullException`. `CreateVerifiedBackupAsync(PersonalVocabulary snapshot)`:
  `snapshot == null` → `ArgumentNullException`; `JsonUtility.ToJson(detached) != JsonUtility.ToJson(restored)` →
  `InvalidSaveDataException`.
  Unity 7000.0.0b2 EditMode: `PersonalVocabularyImportBackupRepositoryTests` passed 4/4.

- [x] `Sonnet / Sol` `Medium` **JL-165 — Tests for `PersonalVocabularyRepository`.**
  Code: `Assets/_Project/Runtime/Infrastructure/Persistence/PersonalVocabularyRepository.cs`. Tests:
  `PersonalVocabularyRepositoryTests.cs`.
  Refusals: constructor `PersonalVocabularyRepository(SaveStore store, SkillCatalog skillCatalog)`: `store == null` →
  `ArgumentNullException`. `LoadAsync()`: `data == null` → `ArgumentException` ("Empty personal vocabulary.");
  `data == null) throw new ArgumentException("Empty personal vocabulary."); data.Validate(_skillCatalog); } catch (ArgumentException error` →
  `InvalidSaveDataException` ("Invalid personal vocabulary; original files preserved.").
  `SaveAsync(PersonalVocabulary snapshot)`: `WritesBlocked` → `InvalidOperationException` ("Unsupported personal
  vocabulary data is preserved unchanged."); `snapshot == null` → `ArgumentNullException`.
  Coverage added: null store and null snapshot refusals; a stored JSON `null` is rejected, preserved unchanged and
  blocks subsequent writes. Existing coverage retains the missing-slot round trip and unsupported-version preservation.
  Unity 7000.0.0b2 EditMode: `PersonalVocabularyRepositoryTests` passed 5/5.

- [x] `Sonnet / Sol` `Medium` **JL-166 — Tests for `PersonalVocabularyTransferCodec`.**
  Code: `Assets/_Project/Runtime/Infrastructure/Persistence/PersonalVocabularyTransferCodec.cs`. Tests:
  `PersonalVocabularyTransferTests.cs`.
  Refusals: `Serialize(PersonalVocabularyExportDocument document)`: `document == null` → `ArgumentNullException`.
  No test calls: `VocabulariesMatch(PersonalVocabulary left, PersonalVocabulary right)`. Cover the usual result and the
  boundary.
  Coverage added: `Serialize(null)` parameter-name refusal; matching and differing snapshots; null left, right and both
  snapshots return false.
  Unity 7000.0.0b2 EditMode: `PersonalVocabularyTransferTests` passed 12/12.

- [x] `Sonnet / Sol` `Medium` **JL-167 — Tests for `ProfileRepository`.**
  Code: `Assets/_Project/Runtime/Infrastructure/Persistence/ProfileRepository.cs`. Tests: `SessionCheckpointTests.cs`.
  Refusals: `LoadStateAsync()`: `data == null` → `ArgumentException` ("Empty profile.");
  `data == null) throw new ArgumentException("Empty profile."); data.ToProfile().Validate(_curriculum); } catch (ArgumentException error` →
  `InvalidSaveDataException` ("Invalid English profile; original files preserved.").
  `SaveAsync(Profile snapshot, SessionCheckpoint checkpoint)`: `_checkpointUnavailable` → `InvalidOperationException` (
  "Unavailable checkpoint must be explicitly discarded before saving.").
  `DiscardUnavailableCheckpointAsync(Profile snapshot)`: `!_checkpointUnavailable` → `InvalidOperationException` ("There
  is no unavailable checkpoint to discard.").
  Coverage added: a stored JSON `null` is rejected with its original contents preserved; direct discard without an
  unavailable checkpoint is refused without creating a save. Existing tests cover invalid profile data, blocked writes
  while a checkpoint is unavailable, and successful explicit discard.
  Unity 7000.0.0b2 EditMode: `SessionCheckpointTests` passed 12/12.

- [x] `Sonnet / Sol` `Medium` **JL-168 — Tests for `ProfileDocument`.**
  Code: `Assets/_Project/Runtime/Infrastructure/Persistence/ProfileRepository.cs`. Tests: `SessionCheckpointTests.cs`.
  No test calls: `ToSaveState()`. Cover the usual result and the boundary.
  Coverage added: `ToSaveState()` maps profile fields and returns an independent copy of a non-empty checkpoint; an
  empty checkpoint becomes null.
  Unity 7000.0.0b2 EditMode: `SessionCheckpointTests` passed 12/12.

- [x] `Sonnet / Sol` `Medium` **JL-169 — Tests for `LocalProfileDiagnostics`.**
  Code: `Assets/_Project/Runtime/Infrastructure/Persistence/ProfileRepository.cs`. Tests:
  `LocalProfileDiagnosticsTests.cs` (new file).
  Refusals: `GetJsonUtf8ByteCount(T snapshot)`: `ReferenceEquals(snapshot, null)` → `ArgumentNullException`.
  `SaveAsync(SaveStore store, string slot, T snapshot)`: `store == null` → `ArgumentNullException`.
  Coverage target: `LogLearningActivity(SkillProfile profile)` aggregate output and empty/null boundaries.
  Coverage added: UTF-8 byte count and null snapshot/store refusals; successful measured save and persisted size;
  aggregate logging, empty-profile silence and null-profile refusal.
  Unity 7000.0.0b2 EditMode: `LocalProfileDiagnosticsTests` passed 7/7.

- [x] `Sonnet / Sol` `Medium` **JL-170 — Tests for `SettingsRepository`.**
  Code: `Assets/_Project/Runtime/Infrastructure/Persistence/SettingsRepository.cs`. Tests: `SettingsTests.cs`.
  Refusals: constructor `SettingsRepository(SaveStore store)`: `store == null` → `ArgumentNullException`. `LoadAsync()`:
  `data == null` → `ArgumentException` ("Empty settings.");
  `data == null) throw new ArgumentException("Empty settings."); data.Validate(); } catch (ArgumentException error` →
  `InvalidSaveDataException` ("Invalid settings; original files preserved."). `SaveAsync(AppSettings snapshot)`:
  `_preserveStoredFile` → `InvalidOperationException` ("Stored settings are unreadable and are preserved unchanged.").
  Coverage added: null-store constructor refusal; stored JSON `null` falls back to default settings, preserves the
  original file and blocks subsequent writes.
  Unity 7000.0.0b2 EditMode: `SettingsTests` passed 41/41.

- [x] `Sonnet / Sol` `Medium` **JL-171 — Tests for `SkillProfileRepository`, part 1.**
  Code: `Assets/_Project/Runtime/Infrastructure/Persistence/SkillProfileRepository.cs`. Tests:
  `SkillProfileRepositoryTests.cs`.
  Steps: add focused EditMode tests for the null-store constructor, a null stored document, a checkpoint loaded without
  a curriculum, and a null save snapshot. Keep the existing unsupported-version preservation test; do not change runtime
  code or unrelated tests.
  Behavior: invalid skill-profile data yields `InvalidSaveDataException` and is preserved; without a curriculum, a
  stored checkpoint is marked unavailable and removed from the returned profile, and saving remains blocked until
  explicit discard.
  Check: Unity compilation without Console errors, then focused EditMode `SkillProfileRepositoryTests`. Junie Lite does
  not run Unity Editor.
  Coverage added: null-store and null-snapshot parameter refusals; stored JSON `null` error detail, file preservation
  and write blocking; missing-curriculum checkpoint-unavailable behavior and blocked save. Existing coverage verifies
  unsupported-version preservation and blocked writes.
  Unity 7000.0.0b2 EditMode: `SkillProfileRepositoryTests` passed 12/12.

- [x] **LE-525 - Remove the cancelled profile transfer from the GDD.** The "Перенос профиля" section records LE-172's decision: learning progress is stored only on-device; only personal vocabulary can be transferred.
  - Evidence: `git grep -n "экспортировать профиль" -- docs/02_GDD.md` returned no matches; `git diff --check` passed.
  - Limits: Documentation-only; no runtime behavior changed.
