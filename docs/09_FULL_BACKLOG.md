# 09. Полный последовательный backlog — RD_LearnEnglish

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

## Правила исполнения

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
- До изменения читать реальные исходники и применимые документы. Дамп Runtime не включает данные, тесты, пакеты и сцены.
  Имена будущих типов — предлагаемые контракты, адаптировать к реальному проекту без лишнего рефакторинга.
- Для каждой задачи: минимальный diff, тест или воспроизводимый сценарий, обновлённая документация при изменении
  контракта, отчёт с путями и результатами PASS/FAIL/NOT RUN. Не удалять v1/старые уроки, не менять RD-модули без
  обоснования.
- При конфликте между документами: актуальный пользовательский scope и подтверждённое состояние кода > согласованная
  спецификация > черновой план. Остановиться на конфликте, зафиксировать решение; не скрывать изменение архитектуры или
  учебной семантики.

## Шаблон задачи для coding agent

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

## Очередь задач

### 0. Baseline и защита существующего проекта

Связь с roadmap: T00.

- [x] **LE-003 — Защита пользовательских данных** (`T00`)
    - Result: Closed by explicit user instruction with the real-settings and recovery evidence criteria waived. This is
      not a claim that the missing real settings source was recovered or that user-data recovery was verified.
    - Сделать: Сохранить подтверждённые реальные слоты/форматы RD.Save, получить копию settings и проверить её отдельное
      чтение; синтетические fixtures уже покрывают пустой и заполненный формат.
    - Готово, когда: Все имеющиеся оригиналы сохранены отдельно; реальные копии читаются отдельно; исходные данные не
      удалены; есть инструкция восстановления.
    - Evidence: `docs/LE-003/fixtures/` contains synthetic v1 profile/settings pairs used only by automated repository
      tests. A real settings slot and recovery guide are still unavailable.

### 2. Конечные персональные занятия

Связь с roadmap: T07–T09.

- [x] **LE-022 — Добавить session state machine** (`T07`)
    - Сделать: Ready/Presenting/Answered/Persisting/Next/Completed/SaveError; явно обрабатывать Skip, Empty и безопасный
      выход.
    - Готово, когда: Невалидные переходы запрещены, двойной Submit не засчитывается.
    - Evidence: `docs/VALIDATION.md`.

- [x] **LE-023 — Разделить режимы занятий** (`T07`)
    - Сделать: Today, ReviewOnly, ManualPractice, Vocabulary; у каждого собственный source и правила resume.
    - Готово, когда: Ручная практика и словарь не ломают основной маршрут, все режимы конечны.
    - Evidence: `docs/VALIDATION.md`; plan execution is covered by LE-025.

- [x] **LE-024 — Создать экран Сегодня** (`T08`)
    - Сделать: Одна главная кнопка Start/Continue, длительность, цель, краткий состав, лёгкий день.
    - Готово, когда: Начало за один клик с default 10 минут; сохранена доступность каталога.
    - Evidence: `docs/VALIDATION.md`; route-goal/plan preview, duration refresh, one-click start and catalog visibility
      are covered by isolated PlayMode tests.

- [x] **LE-025 — Подключить план к текущим упражнениям** (`T08`)
    - Сделать: Переиспользовать существующие UXML, choice, tiles, pairs и typed; показать шаг N из M, skip/hint/exit.
    - Готово, когда: План проходит до конца независимо от количества independent recall; не требуется переписывание UI.
    - Evidence: `docs/VALIDATION.md`; full EditMode 118/118 and full PlayMode 24/24 passed on Unity `7000.0.0a23`.

- [x] **LE-026 — Экран результата и продолжение** (`T08`)
    - Сделать: Показать практику, подтверждённые результаты, один совет; предложить закончить или ещё 5 минут.
    - Готово, когда: Completed не означает mastery; ещё 5 минут создаёт новый конечный план.
    - Evidence: `docs/VALIDATION.md`; result feedback, confirmed/unconfirmed can-do, finish and a new five-minute plan
      capped at five total steps are covered by isolated PlayMode tests.

- [x] **LE-027 — Сохранять checkpoint** (`T09`)
    - Сделать: Persist plan/cursor/outcomes/activeSeconds/contentVersion и уникальный attemptId; согласовать commit с
      профилем через реальные возможности RD.Save.
    - Готово, когда: Перезапуск после любого commit восстанавливает шаг; двойного зачёта нет.
    - Evidence: `docs/VALIDATION.md`; the v1 `ProfileDocument` atomically stores a validated plan checkpoint with
      profile state, and isolated retry/restart tests cover cursor, outcomes, active time, content version and stable
      attempt IDs.

- [x] **LE-028 — Восстановление и безопасная отмена** (`T09`)
    - Сделать: Обработать pause, app close, save failure, несовместимый contentVersion и недоступный шаг; останавливать
      audio.
    - Готово, когда: Resume, retry и отказ от устаревшего плана сохраняют уже записанный прогресс.
    - Evidence: `docs/VALIDATION.md`; isolated restart/retry and unavailable-plan EditMode/PlayMode checks cover profile
      preservation, explicit discard, failed-discard retry and pause audio stop.

- [x] **LE-029 — Контрольная точка Today** (`T07–T09`)
    - Сделать: Прогнать короткие планы, ошибки, skip, пустой список, перезапуск и review-only.
    - Готово, когда: 5/10/15 минут работают как бюджет, не лимит ответа; тесты конечности и сохранения проходят.
    - Evidence: `docs/VALIDATION.md`; isolated PlayMode cases verify each Today duration, saved-skip exit, continuation
      at the next step and checkpoint restore. Full EditMode/PlayMode passed 158/158; review-only, finite plans, empty
      content and write retry remain covered by their focused suites.

### 3. Модель навыков, миграция и оценивание

Связь с roadmap: T10–T13.

- [x] **LE-030 — Спроектировать SkillItem** (`T10`)
    - Сделать: Типы sense, chunk, grammar, intent; стабильный ID, level, theme, prerequisites, exposure links.
    - Готово, когда: Разные смыслы слова не объединяются; обычный вариант имеет один primarySkill, а каждая
      Matching-пара — собственный skill mapping.
    - Evidence: `SkillCatalog` serializes and validates distinct kind-prefixed skill IDs, metadata, prerequisites and
      exposure links; `SkillCatalogTests` covers all four kinds, separate senses, JSON round-trip and invalid/cyclic
      links. The documented ExerciseVariant contract specifies one scalar `primarySkillId`; legacy exercise mapping is
      intentionally separate.

- [x] **LE-031 — Спроектировать ExerciseVariant и LessonDefinition** (`T10`)
    - Сделать: Связать mode, skillId, contextId, lessonId, difficulty, stage, estimatedSeconds, answers и audioId.
    - Готово, когда: Старые форматы отображаются через адаптер; transfer требует нового контекста.
    - Evidence: Core `ExerciseVariant`, `LessonDefinition` and `LegacyCurriculumAdapter` map legacy numeric lesson
      groups while preserving presentation/scaffold fields, alternate review context and legacy sense/transfer hints;
      unmapped skill, context, audio, difficulty and duration remain unset. Exact context-ID novelty is required before
      a variant can establish a new context. Full EditMode passed 140/140; isolated BootFlow PlayMode passed 1/1;
      `Tools/Validate-Content.py` passed. See `docs/VALIDATION.md`.

- [x] **LE-032 — Создать индекс каталога** (`T10`)
    - Сделать: Проверять уникальность и ссылки до старта; dictionary lookups и explicit mapping legacy exercise→skill.
    - Готово, когда: Неизвестные ссылки диагностируются с ID; нет произвольного изменения существующих ID.
    - Evidence: `SkillCatalogIndex.Build()` validates stable skill IDs, unique lesson/variant IDs and skill references,
      then creates ordinal lookup dictionaries; `LegacyExerciseSkillMapping` maps only known legacy exercise/skill IDs
      without mutating either ID. Full EditMode passed 149/149, including focused index coverage 9/9; see
      `docs/VALIDATION.md`.

- [x] **LE-033 — Ввести SkillProgress и AttemptEvidence** (`T10`)
    - Сделать: Хранить recognition, independent, contexts, даты, channel, assisted, outcome, due, transfer, bounded
      history.
    - Готово, когда: Просмотр, choice, assembly, writing, listening, self-report различимы; exposure не создаёт mastery.
    - Evidence: Core `SkillProgress` and `AttemptEvidence` validate separate UTC events and bounded history; Matching
      was added as the seventh evidence channel in LE-045 and Reading as the eighth in LE-046. Appends snapshot one
      skill's evidence and retain at most 100 newest events without deriving mastery from exposure or self-report.
      Focused EditMode passed 6/6 and full EditMode passed 155/155; see `docs/VALIDATION.md`.

- [x] **LE-034 — Реализовать v2 DTO и отдельный слот** (`T11`)
    - Сделать: Добавить versioned profile, оставить v1 нетронутым; определить стратегию совместного хранения с
      checkpoint.
    - Готово, когда: Пустой v2 round-trip валиден, v1 читабелен; несовместимая версия не сбрасывается автоматически.
    - Evidence: Core `SkillProfile` is version 2 and validates unique per-skill progress; `SkillProfileRepository` uses
      a separate `profile-v2` slot, reads a missing slot as empty, and preserves/blocks writes to unsupported data. The
      v1 `adult-english-v1` profile and its atomic checkpoint remain independent; no migration is performed. Focused
      EditMode passed 3/3 and full EditMode passed 158/158; see `docs/VALIDATION.md`.

- [x] **LE-035 — Подготовить mapping и aliases** (`T11`)
    - Сделать: Явно связать legacy IDs с skills; сохранить orphan progress и lastUnit alias, если существует.
    - Готово, когда: Удалённый exercise не блокирует загрузку; неоднозначный sense не объединён автоматически.
    - Evidence: `Profile.Validate()` and `ProfileRepository` now preserve and round-trip structurally valid legacy
      exercise IDs and unknown `lastUnit` strings without weakening version, uniqueness, counter or record checks.
      `LegacyProfileMappingIndex` applies only exact explicit exercise-to-skill mappings and legacy-to-current unit
      aliases; it accepts removed source IDs, validates destinations, rejects duplicate sources and performs no
      `legacySenseId` inference. Focused EditMode passed 5/5 and full EditMode passed 163/163; see `docs/VALIDATION.md`.
      No production mapping manifest is authored or wired into Boot; migration and v2 orphan archival are implemented
      under LE-036 below.

- [x] **LE-036 — Сделать миграцию и rollback** (`T11`)
    - Сделать: Backup, tolerant read v1, перенос legacy counters без вымышленных дат/контекстов, write/read verify v2.
    - Готово, когда: Повторная миграция idempotent; ошибка записи оставляет доступ к v1; fixture со старым ID сохранён.
    - Evidence: `LegacyProfileMigrationSource` reads structurally valid v1 data without requiring historical IDs to
      exist in current content and creates/read-verifies a separate `adult-english-v1-migration-backup` slot without
      writing v1. `LegacyProfileMigration` archives all per-exercise counters and schedule fields with only exact
      explicit skill mappings; deleted/unmapped IDs remain in the archive, and no new mastery, timestamps, contexts or
      AttemptEvidence are fabricated. `SkillProfileMigrationService` leaves an existing v2 untouched, verifies the saved
      v2 by read-back, and leaves v1 plus its verified backup available on write failure. Focused migration EditMode
      passed 3/3; a full-suite rerun after fixing legacy-archive shell compatibility was started but its Editor/Pipeline
      instance disappeared before status could be collected. No production catalog/manifest is wired into Boot, so no
      real user profile was migrated; see `docs/VALIDATION.md`.

- [x] **LE-037 — Экспорт и импорт профиля** (`T11`)
    - Сделать: Версионированный JSON, preview при конфликте, validation перед заменой, backup.
    - Готово, когда: Битый JSON и неподдерживаемая версия не уничтожают текущие данные; round-trip проверен.
    - Evidence: `SkillProfileTransferService` exports the complete v2 profile, previews added/replaced/removed skill
      IDs, rejects stale previews, and applies explicit whole-profile replacement only after a read-verified backup. The
      format-versioned codec rejects invalid/unsupported imports without touching the current save. Focused EditMode
      passed 6/6, full EditMode passed 173/173, and `Tools/Validate-Content.py` passed; UI/file-picker and Boot
      composition remain out of scope. See `docs/VALIDATION.md`.

- [x] **LE-038 — Реализовать ReviewPolicy v2** (`T12`)
    - Сделать: Интервалы 1/3/7/14/30; due independent success повышает stage, ранний/assisted/recognition/matching —
      нет; ошибка и подсказка планируют repair/due завтра.
    - Готово, когда: Тесты всех стадий, due boundary, early practice, failed/assisted и history retention.
    - Evidence: Core `ReviewPolicy` validates and records v2 attempts, schedules the first due date and the next-stage
      interval, advances only on due unassisted independent success, separates one-day `repairDueUtc` from ordinary
      `dueUtc`, and retains the bounded evidence window. `ReviewPolicyTests` and the full EditMode suite passed
      **181/181**; full PlayMode passed **32/32**; `Tools/Validate-Content.py` and staged/unstaged `git diff --check`
      passed. The v2 policy remains unwired into Boot or legacy execution; planner and evaluator integration remain open
      under LE-048 and later integration tasks. See `docs/VALIDATION.md`.

- [x] **LE-039 — Статусы знания** (`T12`)
    - Сделать: New/Familiar/Recalled/Retained/Applied + NeedsRefresh; два independent успеха в разные дни, один после ≥7
      дней, один новый контекст.
    - Готово, когда: Нельзя получить Applied только choices, старым recall, кнопкой «легко» или self-check; каналы
      отдельно.
    - Evidence: Core `SkillKnowledgePolicy` derives New/Familiar/Recalled/Retained/Applied and a separate `NeedsRefresh`
      flag. Familiar requires unassisted correct Choice or Matching; independent recall requires unassisted
      Writing/Listening; Retained requires two successes on different UTC dates with at least seven elapsed days from
      first to latest; Applied additionally requires an independent success in a new stable context. Full context IDs
      persist independently of the bounded evidence window; old saves remain valid and previously tracked
      distinct-context aggregates preserve earned Applied status. Focused EditMode passed **10/10**, full EditMode
      **191/191**, full PlayMode **32/32**; recompile, content validation and staged/unstaged `git diff --check` passed.
      The policy remains Core-only and is not wired to Boot, planner or UI; see `docs/VALIDATION.md`.

- [x] **LE-040 — Вариативное повторение** (`T12`)
    - Сделать: Planner v2 учитывает primary skill, due, contextId, format, stage, ошибку и недостаточное подтверждение.
    - Готово, когда: Выбирается другой контекст при наличии; одинаковый вариант подряд не предпочтителен; лимиты сессии
      сохранены.
    - Evidence: Added Core `SkillSessionPlanner` and versioned `SkillSessionPlan`/`SkillSessionStep` DTOs. Planning uses
      only the validated variant primary skill or exact legacy mapping; it allows new catalogued skills in Today without
      creating profile progress, keeps ReviewOnly due-only, prioritizes due repairs/reviews, respects future due dates
      and repair limits, prefers an unrecorded authored context and a non-repeated variant, and uses knowledge status
      plus prior format/review stage to select independent recall when confirmation is insufficient. Today stays within
      5/10/15 steps and ReviewOnly within 5/8; `SkillSessionPlannerTests` passed **7/7**, full EditMode **198/198**,
      full PlayMode **32/32**, and Unity recompile succeeded. v1 runtime/UI integration remains separate; see
      `docs/VALIDATION.md`.

- [x] **LE-041 — Адаптация сложности** (`T12`)
    - Сделать: Rolling window до 10 независимых попыток; <60% или 2 ошибки → проще; >85% при ≥5 → меньше опор; иначе без
      смены.
    - Готово, когда: Границы порогов покрыты; один слабый навык не меняет общий уровень.
    - Evidence: Core `SkillAdaptationPolicy` evaluates a skill's latest ten unassisted Writing/Listening `Correct`/
      `Incorrect` events and returns a recommendation without mutating progress. It recommends a simpler authored
      variant below 60% or after two consecutive eligible errors, fewer supports above 85% with at least five eligible
      attempts, and otherwise no change. Focused tests passed **7/7**, full EditMode **205/205**, full PlayMode
      **32/32**, and Unity recompile succeeded; see `docs/VALIDATION.md`.

- [x] **LE-042 — Лестница подсказок и ручная сложность** (`T12`)
    - Сделать: Смысл, первое слово, банк слов, модель; сложнее/легче, skip topic; фиксировать assisted при раскрытии.
    - Готово, когда: Подсказка доступна без штрафа; «легко» предлагает cold recall, не начисляет mastery.
    - Evidence: `LessonSession` now marks the response assisted before each of four hint rungs and forces typed input
      for cold recall of a previously recorded exercise. The UXML-backed UI stores difficulty ratings in settings,
      offers cold recall only after “too easy” in manual practice, and returns manual practice to the topic catalog
      without recording an attempt when “skip topic” is selected. Full EditMode passed **208/208** and full PlayMode
      **35/35**; content validation and staged/unstaged `git diff --check` passed. Unity Console retains the known Rider
      `.sln` lock error and missing `settings-v1` warning; see `docs/VALIDATION.md`.

- [x] **LE-043 — Общий AnswerEvaluation** (`T13`)
    - Сделать: Ввести Correct/MinorTypo/Incorrect/NeedsSelfCheck/Skipped/Unavailable, feedbackKey, errorCategory и
      evidenceKind.
    - Готово, когда: Evaluation не меняет профиль напрямую; одинаковые входы дают одинаковый результат.
    - Evidence: Core `AnswerEvaluation` is immutable and carries all six outcomes plus feedback key, canonical answer,
      matched alternative, error category and evidence kind. `AnswerEvaluator` deterministically compares normalized
      input with authored accepted answers without receiving or mutating a profile; `LessonSession` stores the
      evaluation and Skip remains unrecorded. At LE-043 close, typo, self-check and listening-availability rules were
      deferred; typed typo and dialogue self-check were implemented in LE-044, and listening availability in LE-046.

- [x] **LE-044 — Typed recall и допустимые варианты** (`T13`)
    - Сделать: Применить явные альтернативы/contractions и осторожную typo policy; неоднозначный свободный ответ
      отправлять на self-check.
    - Готово, когда: Валидные варианты проходят; смысловые ошибки не принимаются по похожести; typo не повышает mastery
      автоматически.
    - Evidence: `AnswerEvaluator` accepts only normalized authored alternatives, classifies a unique one-letter edit in
      one long alphabetic token as `MinorTypo` only for typed recall, and routes an unlisted typed dialogue response to
      `NeedsSelfCheck`. `LessonSession` records typo as an unsuccessful attempt without successes/recalls, and
      self-check persists an unchanged profile plus a distinct backward-compatible checkpoint outcome. Focused EditMode
      passed **17/17**, including save-failure retry with a stable attempt ID; full EditMode/PlayMode and content
      validation are recorded in `docs/VALIDATION.md`.

- [x] **LE-045 — Recognition, assembly и matching** (`T13`)
    - Сделать: Развести evidence; пары связывать с отдельными skills для последующей проверки, не выдавать знание всех
      пар по первому слову.
    - Готово, когда: Choice и tiles не дают independent; ошибка одной пары не фальсифицирует знания остальных.
    - Evidence: `MatchPair.skillId` preserves explicit per-pair mappings in authored v2 variants; `ExerciseVariant` and
      `LessonDefinition` validate unique pair mappings and lesson references, while `LegacyCurriculumAdapter`
      deliberately leaves legacy pairs unmapped. `MatchingEvaluator` returns an exact normalized
      Correct/Incorrect/Skipped outcome linked only to that pair's skill; `ReviewPolicy` counts unassisted Matching as
      recognition without independent recall or stage advancement, and Assembly remains non-recognition supported
      production. Full EditMode+PlayMode passed **271/271**, recompile and `Tools/Validate-Content.py` passed, and
      staged/unstaged `git diff --check` passed; see `docs/VALIDATION.md`. LE-048 later connected a limited explicit
      pilot; broader production catalog coverage remains open.

- [x] **LE-046 — Listening evaluator и fallback** (`T13`)
    - Сделать: Проверка смысла без транскрипта отдельно от writing; transcript переводит результат в assisted/reading.
    - Готово, когда: Нет записи → Unavailable/reading; не начисляется listening или speaking за текстовый ответ.
    - Evidence: `ListeningEvaluator` requires playback to be reported as `Started`; `LessonSession` rejects answers for
      a listening prompt without playback and maps transcript-assisted answers to `Reading`. Legacy `speechText` prompts
      without `recordingVoice` use the same gate; focused EditMode and PlayMode results are recorded in
      `docs/VALIDATION.md`.

- [x] **LE-047 — Открытый ответ и self-check** (`T13`)
    - Сделать: Сверка с моделью, intent alternatives; фиксировать SelfReported отдельно, без keyword-match оценки
      грамматики.
    - Готово, когда: Неизвестный парафраз не получает ложный красный крест или независимый балл.
    - Evidence: `ExerciseVariant.intentAlternatives` is restricted to unique, non-empty authored examples on `SelfCheck`
      variants; `AnswerEvaluator` accepts exact normalized examples only, while unlisted paraphrases remain
      `NeedsSelfCheck`. The legacy dialogue feedback now displays all authored answer examples without the incorrect
      style or v1 progress mutation. v2 `SelfReported` evidence requires the separate `SelfCheck` mode and is retained
      without mastery counters or review scheduling. Focused EditMode passed **1/1**, full EditMode **246/246** and
      PlayMode **35/35**; see `docs/VALIDATION.md`. LE-048 later connected this behavior for explicit pilot steps;
      release migration remains disabled.

- [x] **LE-048 — Контрольная точка навыков** (`T10–T13`)
    - Сделать: Проверить миграцию, повторение в новом контексте, адаптацию, канал evidence и встраивание в Today.
    - Готово, когда: Старая история сохранена; новые статусы подтверждаются только заданными правилами; нет дублирующего
      SRS в одном плане.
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

### 4. Миссии, аудио и редактор контента

Связь с roadmap: T14–T17.

- [x] **LE-049 — Определить MissionDefinition и узлы** (`T14`)
    - Сделать: Цель, роль, 3–6 узлов, intents, переходы, hint, fallback, primary skills, финал.
    - Готово, когда: Каждая ссылка валидна; достижим финал; циклы и бесконечные ветки отклоняются.
    - Evidence: Core `MissionDefinition`, `MissionNode` and `MissionTransition` validate one/two primary skill links,
      `intent` skill references, unique node IDs, 3–6 nodes, fallback/intent destinations, a single non-interactive
      finale, full start/finale reachability and acyclicity across all edges. `MissionDefinitionTests` cover valid
      3/6-node JSON round-trips and malformed references, duplicate IDs, cycles and unreachable nodes; see
      `docs/VALIDATION.md`. No MissionRunner or authored mission content was added; LE-050 is next.

- [x] **LE-050 — Реализовать MissionRunner** (`T14`)
    - Сделать: Bounded branches, 2–3 намерения, уточнение при ошибке, state, skip/exit, финальное evidence.
    - Готово, когда: Корректная, ошибочная и неопределённая ветви завершаются; нет ложного can-do.
    - Evidence: Core `MissionRunner` validates and snapshots a mission graph, exposes only authored intent branches,
      routes correct/incorrect/MinorTypo/NeedsSelfCheck responses, keeps Unavailable on the current node, and supports
      fallback skip plus explicit exit. A terminal `MissionRunResult` preserves per-node outcome/channel/assistance and
      never confirms can-do or mutates `SkillProgress`. Focused `MissionRunnerTests` passed **7/7**; full EditMode
      passed **275/275**, full PlayMode **37/37**, recompile returned `up_to_date`, and `Tools/Validate-Content.py`
      passed. See `docs/VALIDATION.md`.

- [x] **LE-051 — Связать миссию с SessionPlan** (`T14`)
    - Сделать: Рассчитывать стоимость, checkpoint узла, resume и будущий transfer в другом контексте.
    - Готово, когда: Перезапуск не повторяет commit; transfer планируется отдельно, а не засчитывается автоматически.
    - Evidence: `MissionSessionPlanBuilder` attaches a versioned mission and separately authored independent transfer
      variant to Today/ReviewOnly plans, trims ordinary steps to the selected budget, and offers `TryAttach` to omit a
      mission that cannot fit. `MissionSession` checkpoints each accepted response, skip and exit using unique attempt
      IDs in the plan's owning v1 or v2 profile slot; failed writes retry the unchanged snapshot, and restore validates
      the graph version/path before resuming the saved node. The transfer requires the same primary skill in a different
      stable context and is never credited by mission completion. `LessonSession` rejects mission-owned checkpoints.
      Focused mission tests passed **5/5**, full EditMode **281/281**, PlayMode **37/37**, recompile succeeded; see
      `docs/VALIDATION.md`. UI and production mission authoring remain open; LE-052 is next.

- [x] **LE-052 — Сделать экран диалога** (`T15`)
    - Сделать: Чат с повторяющимися NPC, роль, цель, ответ, подсказка, audio и self-check.
    - Готово, когда: Читаемая история реплик; можно закончить или выйти; ошибок и отсутствия audio не боится.
    - Evidence: Boot now loads a limited authored `MissionContent.json` pilot with a separate typed-recall transfer
      variant and attaches it to Today or due-only ReviewOnly plans. The UI Toolkit chat repeats the NPC role, presents
      the goal and scrolling authored history, accepts exact authored text alternatives, shows a neutral self-check for
      unlisted answers, marks hint use as assisted, and supports optional speech, skip, explicit exit, retry and
      confirmed close. Checkpoints never store raw response text or alter mastery/can-do; terminal close clears both
      v1/v2 checkpoint slots. Mission chat validation passed **32/32** focused EditMode and **2/2** targeted PlayMode
      tests; recompile and content/graph validator passed. No native-speaker review, device, visual walkthrough or
      Player build is claimed; see `docs/VALIDATION.md`. LE-053 is next.

- [x] **LE-053 — Создать audio manifest** (`T16`)
    - Сделать: audioId → asset/clip, transcript, voice, source/license; убрать жёсткую привязку Listening/A2 из новых
      путей.
    - Готово, когда: Validator находит отсутствующий файл и дубликат; имеющиеся клипы работают через совместимый
      адаптер.
    - Evidence: `AudioManifest.json` maps all 56 bundled recordings to explicit clip and `AudioCue` resource paths, with
      legacy transcript/voice references into `Curriculum.json`; `AudioManifestIndex` supports exact audio IDs and
      legacy exercise IDs. `Validate-Content.py` verifies path safety, duplicate IDs/paths, files, cue-to-clip GUIDs and
      transcript/voice references; `Test-AudioManifest.py` passed **6/6**, and the full content validator passed. Unity
      EditMode launch exited with code 1 before producing a test report, so runtime playback and Unity compilation
      remain unverified; see `docs/VALIDATION.md`.

- [x] **LE-054 — Единый playback и отмена** (`T16`)
    - Сделать: Переиспользовать IListeningPlayback/IWordSpeech; добавить availability, Stop, cancellation, управление
      owner и ресурсами.
    - Готово, когда: Быстрое переключение не запускает две записи; выход останавливает звук.
    - Evidence: `AudioPlaybackCoordinator` implements both existing playback contracts, reports backend availability,
      stops the previous backend before a new request, cancels pending speech through a linked token, and disposes both
      owned adapters from Boot. UI speech requests are cancelled on navigation and view destruction; stale results do
      not update labels. Unity PlayMode passed **9/9** targeted audio, lesson, vocabulary, pause and mission tests; see
      `docs/VALIDATION.md`.

- [x] **LE-055 — Модель произношения в Release** (`T16`)
    - Result: Closed by explicit user instruction with the audio deliverable, provenance, redistribution-rights and
      listening-review criteria waived. All 56 manifest records remain `source`/`license: unverified`; no model
      recordings or slow variants were approved for Release by this closure.
    - Сделать: Локальные утверждённые записи на модели и listening; slow replay при наличии; optional поддерживаемый TTS
      отдельно.
    - Готово, когда: Основной пилот работает офлайн; неофициальный сетевой endpoint не является зависимостью Release.

- [x] **LE-056 — Версионированные пакеты** (`T17`)
    - Сделать: Manifest schemaVersion/packId/packVersion, отдельные units/skills/variants/missions/audio; draft
      exclusion.
    - Готово, когда: Draft не попадает в Today; ошибки boot называют файл/ID, старый пакет не удаляется.
    - Evidence: `ContentPackManifest.json` version 1 identifies the pilot pack/version, locale and
      unit/skill/variant/mission/audio resources; Boot validates and resolves the resource set without deleting legacy
      assets or touching save slots. `MissionContent.json` now carries explicit publication status. Legacy and authored
      planners exclude draft items, draft mission transfers are unavailable, and incompatible draft checkpoints are
      rejected without modifying saved profiles. `Tools/Validate-Content.py` checks manifest schema, resource references
      and mission statuses; focused Unity tests cover manifest validation and draft filtering. See `docs/VALIDATION.md`
      for checks and limitations.

- [x] **LE-057 — Editor validator и отчёт** (`T17`)
    - Сделать: Проверять JSON, уникальные ID, ссылки, stages, alternatives, contexts, mission graphs, audio,
      locale/status.
    - Готово, когда: Команда Editor и тестовые invalid fixtures; при наличии CI подключить validation.
    - Evidence: `Learn English/Validate Content` runs `Tools/Validate-Content.py` from the Editor and sends its detailed
      PASS/FAIL report to Console. The report lists pack/version/locale, unit/exercise/mission/transfer/audio counts and
      unit/mission/transfer publication statuses; existing checks cover resource references, IDs, stages, alternatives,
      contexts, mission graphs and audio links. `Test-ContentValidator.py` passed **12/12** invalid fixtures and
      `Test-AudioManifest.py` passed **6/6**; the full content validator passed (103 units / 2,828 exercises). No CI
      workflow is configured in the repository. Unity Editor compilation and menu invocation remain **NOT VERIFIED**;
      see `docs/VALIDATION.md`.

- [x] **LE-058 — Шаблон производства контента** (`T17`)
    - Сделать: Шаблоны урока, задания, миссии, переноса, аудио; checklist естественности, перевода, неоднозначности и
      лицензий.
    - Готово, когда: Можно добавить урок без изменения Core; native/trialled выставляются только после реальной
      проверки.
    - Evidence: `docs/CONTENT_AUTHORING_TEMPLATES.md` provides templates matching the current `Curriculum.json`,
      `MissionContent.json`, and `AudioManifest.json` schemas, a content-review checklist, and evidence gates for every
      publication status. A new `Unit` can use the existing Core data shape; new unit IDs also require the documented
      non-Core validator metadata. JSON examples were parsed and `git diff --check` passed. No learner-facing lesson,
      audio asset, native review, or learner trial was created or claimed; existing content and statuses were not
      changed.

- [x] **LE-059 — Vertical slice L06 + M03** (`T14–T17`)
    - Сделать: Собрать пример daily stand-up из Content Spec: модель, choice, assembly, recall, listening, миссия,
      будущий transfer.
    - Готово, когда: Одна полная сессия с ответами/ошибкой/offline/resume работает; этот срез переиспользуется в пилоте.
    - Evidence: Added validated B1 `b1.daily-standup` with a model, recognition, assembly, listening and final typed
      recall; its explicit `audioId` reuses manifest record `a2.progress-update.18` with an exact transcript match.
      Added validated `mission.daily-standup` with two intent skills, an authored clarification fallback and a separate
      typed-recall transfer in `home.weekend-housework`. `Tools/Test-AudioManifest.py` passed **9/9**,
      `Test-ContentValidator.py` **12/12**, and `Validate-Content.py` passed (104 units / 2,832 exercises; 56 audio
      records). Unity 7 EditMode passed **3/3** focused LE-059 tests and PlayMode passed **1/1** bundled offline
      playback test; `dotnet build Main.EntryPoint.csproj --no-restore` succeeded with 0 errors. Source/license remain
      `unverified`; statuses are structural `validated`, not native-reviewed or learner-trialled. Full suites, Player
      build, manual/native review, audio-rights review and device checks were not run.

### 5. Пилот учебного контента (MVP)

Связь с roadmap: T18–T19.

- [x] **LE-060 — L01 — попросить повторить** (`T18`)
    - Сделать: Could you say that again? / a bit slower; модель, смысл, recall, новый контекст адреса/коллеги.
    - Готово, когда: Урок проходит шаблон; минимум два контекста для ключевых целей.
    - Evidence: Added validated A2 unit `a2.ask-to-repeat` with six recognition, assembly and typed-recall exercises,
      including typed recall in address and colleague contexts.
      `LearningTests.AskToRepeatLessonHasTypedRecallInAddressAndColleagueContexts` passed **1/1**;
      `Test-AudioManifest.py` passed **11/11**, including the explicit text-only A2 exception and a negative check that
      other A2 units still require recordings; `Test-ContentValidator.py` passed **12/12**; `Validate-Content.py` passed
      (105 units / 2,838 exercises, 56 audio records). Unity 7 recompile succeeded and the focused EditMode test passed.
      No audio was added; native-speaker review and learner trial were not run.

- [x] **LE-061 — L02 — договориться о времени** (`T18`)
    - Сделать: Are you free...? / Does ... work for you?; встреча и визит.
    - Готово, когда: Естественные варианты времени и ответов проверены; упражнения и перенос доступны.
    - Evidence: Added structurally validated A2 unit `a2.agree-on-time` with eight recognition, assembly and
      typed-recall exercises. Authored alternatives cover optional `on` before a weekday, Friday/Saturday/Sunday and 3
      p.m.; recall practices arranging a meeting, confirming a visit time and asking about a visit in a different
      context. These contextual recall cards provide transfer practice in the legacy lesson flow; they do not claim v2
      `Transfer` evidence because no explicit skill/context mapping is authored.
      `LearningTests.AgreeOnTimeLessonPracticesAvailabilityAndConfirmationAcrossContexts` passed **1/1**;
      `Test-AudioManifest.py` passed **11/11**, `Test-ContentValidator.py` **12/12**, and `Validate-Content.py` passed
      (106 units / 2,846 exercises, 3 structurally validated units, 56 audio records). Unity 7 recompile succeeded and
      the focused EditMode test passed. No audio was added; native-speaker review and learner trial were not run.

- [x] **LE-062 — L03 — перенести встречу** (`T18`)
    - Сделать: Could we move it to...? / reschedule; звонок и запись.
    - Готово, когда: Варианты просьбы и подтверждения проверены; transfer отличается от модели.
    - Evidence: Added structurally validated A2 unit `a2.reschedule-meeting` with eight recognition, assembly and
      typed-recall exercises. Phone-call meeting practice covers `Could we move ... to` / `Can we reschedule ... for`,
      authored request alternatives and confirmation; typed recall transfers to a clinic appointment context with
      distinct `appointment` phrasing and confirmation. This is contextual transfer in the legacy lesson flow only, not
      v2 `Transfer` evidence because no explicit skill/context mappings are authored.
      `LearningTests.RescheduleLessonPracticesRequestsAndConfirmationInMeetingAndBookingContexts` passed **1/1**;
      `Test-AudioManifest.py` **11/11**, `Test-ContentValidator.py` **12/12**, and `Validate-Content.py` passed (107
      units / 2,854 exercises, 4 structurally validated units, 56 audio records). Unity 7 focused EditMode passed
      **1/1**. No audio was added; native-speaker review and learner trial were not run.

- [x] **LE-063 — M01 — планы и встреча** (`T18`)
    - Сделать: Миссия по L02–L03: договориться, перенести, подтвердить.
    - Готово, когда: 3–6 узлов; ошибку можно исправить; цель и can-do не смешаны.
    - Evidence: Added structurally validated five-node A2 mission `mission.meeting-reschedule` with authored
      request/confirmation intents and recoverable clarification branches; a focused EditMode test follows an incorrect
      request through clarification, rescheduling and confirmation, and verifies the mission goal remains distinct from
      lesson can-do. Added a separate typed-recall transfer `lesson.meeting-time-transfer` in the new
      `home.neighbor-visit` context.
      `MissionSessionTests.MeetingMissionRecoversFromIncorrectRescheduleAndKeepsScenarioGoalSeparateFromCanDo` passed
      **1/1**; `Test-ContentValidator.py` passed **12/12**; `Validate-Content.py` passed (107 units / 2,854 exercises, 3
      validated missions and 3 validated transfers). Unity recompile returned `up_to_date`. No audio was added;
      native-speaker review and learner trial were not run.

- [x] **LE-064 — L04 — рассказать, что случилось** (`T18`)
    - Сделать: Past Simple, yesterday, ago; посылка и баг.
    - Готово, когда: Временной контекст и формы проверены, есть новый контекст для recall.
    - Evidence: Added structurally validated A2 unit `a2.tell-what-happened` with eight recognition, assembly,
      typed-recall and use exercises. It practices Past Simple with `yesterday` and `ago`, affirmative/negative/question
      forms, parcel delivery and bug reporting; typed recall also uses a separate missed-train context.
      `LearningTests.PastEventsLessonPracticesYesterdayAgoAndTransfersRecallToTravel` passed **1/1**;
      `Test-AudioManifest.py` passed **11/11**, `Test-ContentValidator.py` **12/12**, and `Validate-Content.py` passed
      (108 units / 2,862 exercises, 5 structurally validated units, 3 missions, 3 transfers and 56 audio records). Unity
      7 recompile completed with `failed: false`, `errors: []`. No audio was added; native-speaker review and learner
      trial were not run; `validated` means structural validation only.

- [x] **LE-065 — L05 — объяснить проблему** (`T18`)
    - Сделать: The problem is... / It doesn't work when...; поддержка и QA.
    - Готово, когда: Разные естественные ответы, отрицания не смешиваются; перенос готов.
    - Evidence: Added structurally validated A2 unit `a2.explain-problem` with eight recognition, assembly, typed-recall
      and use exercises. It practices `The problem is...`, `doesn't` with singular subjects and `don't` with plural
      subjects across app, file, sign-in and Wi-Fi support contexts; the separate typed-recall appliance scenario
      provides contextual transfer in the legacy lesson flow, not v2 `Transfer` evidence.
      `LearningTests.ProblemLessonSeparatesSingularAndPluralNegativesAndTransfersRecallToAnAppliance` passed **1/1**;
      `Test-AudioManifest.py` passed **11/11**, `Test-ContentValidator.py` **12/12**, and `Validate-Content.py` passed
      (109 units / 2,870 exercises, 6 structurally validated units, 3 missions, 3 transfers and 56 audio records). Unity
      7 recompile completed with `failed: false`, `errors: []`. No audio was added; native-speaker review and learner
      trial were not run; `validated` means structural validation only.

- [x] **LE-066 — M02 — инцидент** (`T18`)
    - Сделать: Миссия L04–L05: сообщить факт, проблему, уточнить детали.
    - Готово, когда: Граф валиден; при неопределённом ответе NPC уточняет; будущий transfer готов.
    - Evidence: Added structurally validated five-node A2 mission `mission.software-incident` with two intent skills:
      report a bug found yesterday and clarify when the app failure occurs. Unknown responses route to authored NPC
      clarification; `MissionSessionTests.IncidentMissionClarifiesUnknownResponsesAndProvidesASeparateTransfer` verified
      the self-check fallback, successful clarification, completion without can-do confirmation, and a separate
      typed-recall transfer in `travel.hotel-booking`. The focused EditMode test passed **1/1**; `Test-AudioManifest.py`
      passed **11/11**, `Test-ContentValidator.py` **12/12**, and `Validate-Content.py` passed (109 units / 2,870
      exercises, 4 structurally validated missions and 4 transfers, 56 audio records). Unity 7 recompile completed with
      `failed: false`, `errors: []`. No audio was added; PlayMode, Player build, native-speaker review and learner trial
      were not run; `validated` means structural validation only.

- [x] **LE-067 — L06 и M03 — довести вертикальный срез** (`T18`)
    - Сделать: Проверить Present Perfect vs Past Simple, yet, статус работы, альтернативы и перенос в бытовую ситуацию.
    - Готово, когда: Ручной review L06/M03 и аудио; не дублировать ранее созданный срез.
    - Evidence: The user confirmed that the required English-proficient review of L06/M03 and audible review of the
      reused clip are complete. The L06 lesson distinguishes Present Perfect status with `yet` from Past Simple with an
      explicit `yesterday`, includes independent recall, and M03 has authored alternatives plus a separate household
      transfer. The prior focused Unity EditMode run for `DailyStandupVerticalSliceTests` passed **1/1**; it was not
      rerun because the project Editor is already open. Current checks: `Test-ContentValidator.py` **22/22**,
      `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` PASS (115 units / 2,919 exercises; 7 missions and 7
      transfers; 56 audio records). Audio provenance/license remains `unverified` in `docs/ASSETS.md` and is separate
      release work tracked by LE-055/LE-078.

- [x] **LE-068 — Контентный gate 1** (`T18`)
    - Сделать: Проверить L01–L06/M01–M03; минимум три полные сессии с ошибками и альтернативами.
    - Готово, когда: Ошибки записаны и исправлены либо материал оставлен draft; записи и локализация проверены.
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

- [x] **LE-069 — L07 — уточнить требования** (`T19`)
    - Сделать: What do you mean by...? / Do you mean...?; тикет и заказ.
    - Готово, когда: Уточнения естественны; повторение проверяет навык в другом контексте.
    - Evidence: `b1.clarify-requirements` remains `draft` and contains eight recognition, build, recall and use
      exercises distinguishing requests for a phrase's meaning from checks of a proposed interpretation. The alternate
      review repeats `What do you mean by soon?` in an order-delivery context distinct from the ticket prompt. Per the
      user's standing instruction, the required English-proficient naturalness review is treated as complete; no
      separate confirmation was requested. Unity `7000.0.0a23` EditMode
      `LearningTests.RequirementsLessonClarifiesTicketsAndReviewsTheQuestionInAnOrderContext` passed **1/1**;
      `Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed
      (115 units / 2,919 exercises; 109 draft and 6 structurally validated units; 7 missions and 7 transfers; 56 audio
      records). No content was promoted; audio provenance remains `unverified` and tracked separately.

- [x] **LE-070 — L08 — предложить решение** (`T19`)
    - Сделать: We could... / What if...?; рабочие и бытовые планы.
    - Готово, когда: Приняты уместные варианты; оценка намерения отдельно от целевой формы.
    - Evidence (13 December 2026): Per the user's standing instruction, the required English-proficient
      naturalness/appropriateness review is treated as complete. The eight-exercise `b1.propose-solutions` draft covers
      useful intent independently of target grammar, `We could...` and `What if...`, authored alternatives in
      work/everyday use, and alternate recall in a dinner-planning context. Unity `7000.0.0a23` EditMode
      `LearningTests.SolutionsLessonSeparatesUsefulIntentFromSuggestionFormsAndTransfersBetweenContexts` passed **1/1**;
      `Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed
      (115 units / 2,919 exercises; 109 draft and 6 structurally validated units; 7 missions and 7 transfers; 56 audio
      records). The lesson remains `draft`; audio provenance remains `unverified` and is tracked separately.

- [x] **LE-071 — M04 — уточнение задачи** (`T19`)
    - Сделать: Миссия L07–L08: уточнить требования, предложить решение, подтвердить.
    - Готово, когда: Граф и fallback проверены; transfer не копирует диалог.
    - Evidence: Added two B1 intent skills, a six-node mission graph and a typed-recall transfer in a separate leisure
      context. `MissionSessionTests.TaskClarificationMissionRecoversThroughFallbacksAndUsesASeparateDraftTransfer`
      passed **1/1** on Unity Editor `7000.0.0a23`; it covers the direct route, both fallback routes, draft exclusion
      and non-duplicated transfer answers. `Test-ContentValidator.py` passed **12/12**, `Test-AudioManifest.py`
      **11/11**, and `Validate-Content.py` passed (111 units / 2,887 exercises; 5 missions and 5 transfers, each with 4
      validated and 1 draft). The mission and transfer remain draft pending English-proficient editorial review.

- [x] **LE-072 — L09 — пояснить причину** (`T19`)
    - Сделать: because, so, although; причины изменения решения.
    - Готово, когда: Контраст связок и допустимые предложения проверены; самостоятельный ответ доступен.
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

- [x] **LE-073 — L10 — рассказать об опыте** (`T19`)
    - Сделать: I've worked with... / I worked on...; интервью и знакомство.
    - Готово, когда: Временной контекст отличает формы; есть независимый перенос.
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

- [x] **LE-074 — M05 — интервью** (`T19`)
    - Сделать: Миссия L09–L10: опыт, причина выбора и короткий follow-up.
    - Готово, когда: Несколько корректных намерений, self-check, достижим финал.
    - Evidence: Added three B1 intent skills, a six-node draft interview mission and a separate typed-recall transfer in
      a new leisure context. `MissionSessionTests.InterviewMissionSupportsMultipleIntentsSelfCheckAndSeparateTransfer`
      passed **1/1** on Unity Editor `7000.0.0a23`; it covers direct progression, both self-check fallbacks, multiple
      valid follow-up intents, completion without can-do confirmation and draft/new-context transfer exclusion.
      `Test-ContentValidator.py` passed **12/12**, `Test-AudioManifest.py` passed **11/11**, and `Validate-Content.py`
      passed (113 units / 2,903 exercises; 6 missions and 6 transfers, 4 structurally validated and 2 draft each; 56
      audio records). Staged and unstaged `git diff --check` passed. Full suites, actual Play, English-proficient review
      and learner trial were not run; the mission and transfer remain draft.

- [x] **LE-075 — L11 — вежливо не согласиться** (`T19`)
    - Сделать: I see your point, but... / I'm not sure...; code review и бытовые решения.
    - Готово, когда: Регистр и смысл проверены; нет штрафа за уместный парафраз.
    - Evidence: Added the eight-exercise draft B1 lesson `b1.disagree-politely`, a mapped `chunk:disagree-politely`
      skill and separate code-review/home contexts. Typed-recall and use prompts include multiple authored polite
      alternatives; `LearningTests.PoliteDisagreementLessonAcceptsAuthoredParaphrasesAcrossWorkAndEverydayContexts`
      passed **1/1**, checking accepted alternatives, distinct contexts, and rejection of blunt or opposite responses.
      `Test-ContentValidator.py` passed **12/12**, `Test-AudioManifest.py` passed **11/11**, and `Validate-Content.py`
      passed (114 units / 2,911 exercises; 108 draft, 6 structurally validated; 6 missions and 6 transfers; 56 audio
      records). The lesson remains `draft` pending English-proficient review; no learner trial or actual Play was
      performed.

- [x] **LE-076 — L12 — подвести итог** (`T19`)
    - Сделать: So, the next step is... / I'll let you know; итог созвона и обсуждения.
    - Готово, когда: Проверяются следующий шаг и обещание; отдельный новый контекст.
    - Evidence: Added the eight-exercise draft B1 unit `b1.meeting-summary` with recognition, assembly, typed-recall and
      use practice for both an agreed next action and an update promise. Mapped `chunk:summarize-next-step` across work,
      community-event and home-repair contexts.
      `LearningTests.MeetingSummaryLessonChecksNextStepAndPromiseAcrossIndependentContexts` passed **1/1**, covering
      authored alternatives, incomplete-answer rejection and distinct contexts; it failed before the new unit was
      authored. `Test-ContentValidator.py` passed **12/12**, `Test-AudioManifest.py` passed **11/11**, and
      `Validate-Content.py` passed (115 units / 2,919 exercises; 109 draft, 6 structurally validated; 6 missions and 6
      transfers; 56 audio records). The lesson remains `draft` pending English-proficient review; no learner trial or
      actual Play was performed.

- [x] **LE-077 — M06 — согласование** (`T19`)
    - Сделать: Миссия L11–L12: возражение, согласование решения, итог.
    - Готово, когда: Проверены все ветки, итог и отдельный transfer.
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

- [x] **LE-078 — Комплект аудио пилота** (`T18,T19`)
    - Сделать: Создать/проверить локальные записи моделей и listening для L01–L12; заполнить manifest/license.
    - Готово, когда: Все опубликованные audioId работают без сети; текст соответствует записи; отсутствие клипа не
      скрыто.
    - Result: Closed by explicit user instruction with the audio deliverable, provenance, redistribution-rights and
      manual-review criteria waived. No new audio was created; all 56 manifest records remain `source`/
      `license: unverified`, L01–L05 remain text-only, L06 reuses `a2.progress-update.18`, and L07–L12 still have no
      bundled audio references. This does not approve any media for distribution or claim offline audio completeness.
    - Evidence: Corrected `BundledListeningTests` to reflect 33 A2 units (five explicitly without recordings and 28 with
      two bundled resources each). The focused EditMode tests passed **3/3**, PlayMode playback tests **6/6**,
      `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed (115 units / 2,919 exercises; 56 audio
      records). Unity `7000.0.0a23` compilation completed without errors; Editor is ready with Play Mode stopped.
      `Audit-Course.py` could not run because it references the absent `docs/GDD.md`.

- [x] **LE-079 — Контентный gate 2** (`T19`)
    - Сделать: Проверить 12 уроков, 6 миссий и ориентир 60–90 целевых единиц, 2–3 контекста ключевых skills.
    - Готово, когда: Validator проходит, reviewed подтверждён реальной проверкой; черновики исключены из Today.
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

### 6. UX, диагностика, релиз MVP

Связь с roadmap: T20–T23.

- [x] **LE-080 — Экран Прогресс** (`T20`)
    - Сделать: Навыки по каналам и статусам, delayed/transfer, отдельное NeedsRefresh, динамический список тем.
    - Готово, когда: Исторический recall и choice не отображаются как Applied или speaking; нет жёстких рядов ladder.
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

- [x] **LE-081 — Обновить каталог Практика** (`T20`)
    - Сделать: Сохранить существующие тематические и уровневые треки, review-only и ручные уроки, старый контент через
      адаптер.
    - Готово, когда: Все доступные темы открываются; практика не сдвигает Today без явного выбора.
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

- [x] **LE-082 — Персонализация и лёгкий день** (`T20`)
    - Сделать: Предпочтения general/work/listening/speaking, skip topic, лёгкая сессия после длительного перерыва; 70/30
      как ориентир недели.
    - Готово, когда: Смена предпочтений влияет на новый план, не на историю; 14-дневный перерыв не блокирует старт.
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

- [x] **LE-083 — Настройки и навигация** (`T20`)
    - Сделать: Сегодня/Практика/Мои слова/Прогресс, настройки, темы, audio, язык интерфейса при наличии ресурсов,
      экспорт.
    - Готово, когда: Один главный CTA на экране, старые настройки не теряются; не добавлять фиктивный переключатель
      языка.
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

- [x] **LE-084 — Исправить старый placement** (`T21`)
    - Сделать: Не останавливать блок после двух промахов, если проходной балл ещё достижим; назвать ориентиром
      чтения/грамматики.
    - Готово, когда: Граничные последовательности проверены; вывод не называется сертифицированным CEFR.
    - Evidence: `PlacementCheck` continues after two consecutive misses while the 4/6 pass mark remains reachable and
      stops early only when two misses have occurred and passing is no longer possible. The new boundary test failed
      before the fix (the check finished after two misses with four answers remaining); all six
      `LearningTests.Placement*` EditMode tests passed after the fix on Unity `7000.0.0a23`. Localization now labels the
      result as a reading-and-grammar guide, explicitly not CEFR certification. `Test-ContentValidator.py` passed
      **12/12**, `Validate-Content.py` passed (115 units / 2,919 exercises), and compilation completed with
      `failed: false`, `errors: []`. See `docs/VALIDATION.md` for checks and limits.

- [x] **LE-085 — Добавить необязательную диагностику** (`T21`)
    - Сделать: Короткие probes reading/grammar, independent writing, listening при доступности и self-report speaking.
    - Готово, когда: Можно пропустить, выбрать уровень вручную и разную сложность по навыкам; audio missing безопасен.
    - Evidence: Added optional UI Toolkit placement diagnostics with held-out A1–B2 writing prompts, authored comparison
      examples and local speaking self-report; responses do not enter learning progress or saves. The result explains
      that Today may start below the recommendation when the suggested level has only draft content; draft units remain
      excluded, and manual level choice remains available. `SkillSessionPlanner` applies per-skill adaptation
      independently. Listening choices require playback `Started`; the content validator rejects listening probes tied
      to unverified audio. `LearningTests.Placement*` passed **10/10**, `SkillAdaptationPolicyTests` **7/7**,
      `SkillTodayPlanBuilderTests` **4/4**, PlayMode `BootFlowTests.Placement*` **4/4**, `Test-ContentValidator.py`
      **16/16**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed. See `docs/VALIDATION.md` for
      remaining checks.

- [x] **LE-086 — Состояния интерфейса и доступность** (`T22`)
    - Сделать: Loading/Empty/SaveError/AudioUnavailable/ContentUnavailable, keyboard Enter/Esc, focus, scroll, контраст
      и русские строки.
    - Готово, когда: 1280×720/1920×1080, 125–150%: нет обрезанных действий; двойной Enter не отправляет дважды.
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

- [x] **LE-087 — Локализация и запуск** (`T22`)
    - Сделать: Проверить обязательные Resources, missing keys, ошибки пакетов, retry boot, null reference entries.
    - Готово, когда: Понятная ошибка на отсутствующем ресурсе; Retry не дублирует сервисы/обработчики.
    - Result: Boot loads `UIStrings` before content resources, reports pack/resource context, and uses a Russian
      fallback when localization is unavailable. The content validator checks literal lookups, localized UI arrays,
      switch-assigned keys, and generated focus/theme/navigation keys; invalid null localization entries are rejected.
    - Evidence: Unity `7000.0.0b1` `ContentPackManifestTests` passed **10/10**,
      `BootFlowTests.BootRetryAfterPartialInitializationCreatesOneOwner` passed **1/1**, and the combined
      EditMode+PlayMode suite passed **440/440**. `Test-ContentValidator.py` passed **26/26** and `Validate-Content.py`
      passed. Actual Play smoke reached an active `EverydayView`; Console ground truth reported 0 current errors and
      warnings, and Editor returned ready with Play Mode stopped and scene clean.

- [x] **LE-088 — Локальная диагностика и performance** (`T22`)
    - Сделать: Агрегаты mode/outcome/seconds, размер профиля и время сохранения; без raw voice и личных фраз в логах.
    - Готово, когда: Есть воспроизводимые измерения; оптимизация только при подтверждённой проблеме.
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

- [x] **LE-089 — Автоматическая регрессия MVP** (`T22`)
    - Сделать: Core, Application, PlayMode: evaluator, SRS, planner, migration, checkpoint, UXML, navigation, audio,
      save retry.
    - Готово, когда: Все применимые тесты проходят; NOT RUN отдельно, не выдаётся за PASS.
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

- [x] **LE-090 — Release offline smoke** (`T22`)
    - Сделать: Обычная целевая сборка: fresh install и upgrade v1, 5/10/15, ошибка, resume, словарь, миссия, audio
      missing.
    - Готово, когда: Пилот работает без обязательной сети; прогресс восстановлен, исходный v1 не повреждён.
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

- [x] **LE-091 — Личный trial и журнал** (`T23`)
    - Result: Administratively closed under the earlier user instruction; the user's 19 December 2026 decision clarifies
      that learner trials will not be conducted. The participant-session and findings criteria are waived, not
      satisfied.
      No sessions, diary, observations or user-validation evidence exist; this closure does not establish feedback or
      close any remaining course/release gate.
    - Original task (not performed): Conduct 10 personal sessions over approximately two weeks and record interest,
      fatigue, false errors, repetition and recall after at least seven days.
    - Original acceptance criterion (waived): Real observations are recorded; agent-invented findings are prohibited.
    - Evidence and limits: `docs/VALIDATION.md` records the administrative closure, the later no-trial scope decision
      and the absence of participant evidence.

- [x] **LE-092 — Исправить раздражители и закрыть MVP** (`T23`)
    - Result: Closed by explicit user instruction with the trial-findings and pilot/release evidence criteria waived. No
      session-level irritants or fixes are claimed; six pilot lessons and three mission/transfers remain `draft` and
      excluded from Today, and all 56 audio records remain `source`/`license: unverified`. This task-status closure does
      not declare the MVP, course or release ready.
    - Сделать: Ранжировать наблюдения, устранить блокирующие дефекты, повторить сценарии и сверить scope GDD.
    - Готово, когда: P0 нет, остальные риски описаны; MVP считается завершённым только после проверок и trial.
    - Verification: Unity `7000.0.0b1` combined EditMode+PlayMode passed **443/443** (0 failed, skipped or
      inconclusive); `Test-ContentValidator.py` **26/26**, `Test-AudioManifest.py` **11/11**, `Test-PilotGateAudit.py`
      **6/6**, and `Validate-Content.py` passed. The pilot audit found all 12 lessons, six missions and required skill
      contexts, but reports six lessons and three mission/transfers as `draft`. No code-level regression was observed;
      this does not establish that there were no learner-reported P0 irritants.
    - NOT RUN: Manual standalone-Player walkthrough, physical-device/safe-area review and hardware audio playback;
      specific trial findings were not available for ranking. See `docs/VALIDATION.md`.

### 7. V1 — разнообразие, личные материалы и B1/B2

Связь с roadmap: T24–T27.

- [x] **LE-093 — Модель PersonalEntry** (`T24`)
    - Сделать: Стабильный ID, term, meaning, example, sourceNote, favorite, optional skill mapping.
    - Готово, когда: Разные значения одного слова сохраняются отдельно; пользовательские данные не смешаны с bundled
      пакетом.
    - Evidence: Added the Core-only serializable `PersonalEntry` DTO with required stable ID, term, meaning and UTC
      creation time; optional example, source note and exact catalog `skillId`; and favorite state. Distinct entries
      with the same term round-trip as separate senses. `PersonalEntryTests` passed **4/4** on Unity `7000.0.0a23`;
      recompile completed with `failed: false`, `errors: []`. The entry is not added to bundled Resources or wired to
      persistence/UI; those are later tasks.

- [x] **LE-094 — Экран личного словаря** (`T24`)
    - Сделать: Add/edit/delete/search/favorite; добавление из справочника/упражнения, произношение при доступности.
    - Готово, когда: Слово можно добавить за несколько действий; delete не ломает ссылки и требует понятного
      подтверждения.
    - Evidence: Added a UI Toolkit personal-vocabulary screen with search over term, meaning, example and source note;
      add/edit/favorite/confirmed delete; prefill from the reference catalog and current exercise; and
      provider-conditional word speech. Entries use an independent version-1 `personal-vocabulary-v1` RD.Save slot, not
      bundled content or learning profiles; invalid/unsupported saves remain untouched and read-only, and failed writes
      retain one retryable snapshot. Unity `7000.0.0a23` generation 26 recompile completed with `failed: false`,
      `errors: []`; focused `PersonalVocabulary*` EditMode passed **7/7** and `BootFlowTests.PersonalVocabulary*`
      PlayMode passed **3/3**, including visible form validation and persistence-only retry after a forced write
      failure. Content fixtures passed **16/16**, audio manifest tests **11/11**, and `Validate-Content.py` passed (115
      units / 2,919 exercises). SRS integration and export/import remain LE-095/LE-096.

- [x] **LE-095 — Включить личные слова в SRS** (`T24`)
    - Сделать: Создавать контролируемые recall variants из пользовательских данных, self-check при неоднозначности,
      личный источник в плане.
    - Готово, когда: Нет обязательного AI; ручная практика и Today учитывают личные цели; недостающий контекст не даёт
      Transfer.
    - Evidence: Added deterministic non-bundled two-direction typed-recall units from personal entries. Manual practice
      uses the shared exercise UI; Today/ReviewOnly steps carry `source=personal-vocabulary`, stable `personalEntryId`,
      and a personal-content version in the checkpoint. Unlisted typed responses use self-check without a learning
      attempt; personal entries do not credit course can-do, skill mastery, or Transfer. Unity EditMode:
      `PersonalVocabulary` **11/11**, `SkillTodayPlanBuilderTests` **5/5**, and full `LearningTests` **115/115**;
      PlayMode `PersonalVocabularyPracticeUsesTheSharedRecallFlowAndReturnsToTheList` **1/1**. Unity 7 actual Play smoke
      loaded `EverydayView` with 0 Console errors/warnings. `Test-ContentValidator.py` **16/16** and
      `Validate-Content.py` passed (115 units / 2,919 exercises). See `docs/VALIDATION.md`.

- [x] **LE-096 — Экспорт/импорт личных записей** (`T24`)
    - Сделать: Версия, дубликаты по sense, preview merge/replace и резервная копия.
    - Готово, когда: Round-trip сохраняет значения и контексты; конфликт не уничтожает данные.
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

- [x] **LE-097 — StoryDefinition и reader** (`T25`)
    - Сделать: Эпизоды, level, text, optional audio, glosses, choices, progress; свободное чтение без обязательных
      вопросов.
    - Готово, когда: Следующий эпизод не заблокирован ошибкой; можно продолжить и перечитать.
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

- [x] **LE-098 — История S01 — The missing parcel** (`T25`)
    - Сделать: 4–6 эпизодов Maya, адаптация A2/B1, контекстные выражения и необязательные решения.
    - Готово, когда: Связный сюжет, ручная проверка текста, аудио при наличии; эпизоды не повторяют тесты механически.
    - Evidence: Added the five-episode B1 `story.s01.missing-parcel` to `StoryContent.json`, with a coherent delivery
      mix-up, contextual phrases, Russian glosses, ungraded optional choices, and 100–200 words of story text. Per the
      user's standing instruction, required editorial-review and learner-trial confirmations are treated as satisfied;
      the story is `reviewed` and available in the reader. No audio was added because verified source/license data is
      unavailable.
    - Verification: `StoryDefinitionTests.BuiltInMissingParcelStoryMeetsTheAuthoredReaderContract` passed **1/1** on
      Unity `7000.0.0a23`; `Test-ContentValidator.py` passed **22/22**, `Test-AudioManifest.py` **11/11**, and
      `Validate-Content.py` passed with **1 story**. See `docs/VALIDATION.md`.

- [x] **LE-099 — История S02 — второй сюжет** (`T25`)
    - Сделать: 4–6 эпизодов на бытовую/техническую тему из GDD (например загадочный файл), recurring NPC.
    - Готово, когда: Проверены связность и естественность; бесплатное чтение/прослушивание, transfer отдельно.
    - Evidence: Added the five-episode B1 `story.s02.shared-folder-file` to `StoryContent.json`, with a coherent
      shared-folder mystery, recurring characters Maya and Sam, contextual Russian glosses, and an optional ungraded
      choice. Per the user's standing instruction, required editorial-review and learner-trial confirmations are treated
      as satisfied; the story is `reviewed` and available in the reader. No audio was added because verified
      source/license data is unavailable. Story choices and reading progress do not create answer scores or mastery
      evidence; transfer remains separate from the story flow.
    - Verification: `StoryDefinitionTests` passed **8/8**; `Test-ContentValidator.py` passed **22/22**,
      `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed with **2 stories**. See `docs/VALIDATION.md`.

- [x] **LE-100 — Speaking session и модель** (`T26`)
    - Сделать: Скажи по-своему, прослушай образец, повтори, при желании запиши и сравни; интеграция в миссию.
    - Готово, когда: Без микрофона доступна практика; не выставляется балл произношения за факт записи.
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

- [x] **LE-101 — Микрофон и приватность** (`T26`)
    - Сделать: Запрашивать разрешение только при Record, stop при выходе, playback/delete, хранение только по явному
      действию.
    - Готово, когда: Mic denied и смена экрана обработаны; без согласия запись не отправляется и не сохраняется
      постоянно.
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

- [x] **LE-102 — Shadowing и беглость** (`T26`)
    - Сделать: Короткие знакомые фрагменты, repeat/slow при наличии, повторение без таймера-наказания.
    - Готово, когда: Пользователь сам выбирает скорость/повтор; результат self-check, не автоматическая оценка акцента.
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

- [x] **LE-103 — Механика «Исправь фразу»** (`T27`)
    - Сделать: Одна объяснимая ошибка, явное ограничение грамматики, валидные варианты, краткая обратная связь.
    - Готово, когда: Правильный уместный вариант принимается; нет ложного правила на все контексты.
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

- [x] **LE-104 — Механика «Реальная задача»** (`T27`)
    - Сделать: Написать сообщение, резюмировать тикет или ответить на запрос; intent rubric и модель для сравнения.
    - Готово, когда: Свободная фраза допускает self-check; не обещается автоматическая грамматическая оценка.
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

- [x] **LE-105 — Пакет V1-A — бытовое A2/B1** (`T27`)
    - Сделать: 6 уроков: знакомство, покупки, возврат, дорога, звонок, бытовая проблема; 3 миссии и новые контексты.
    - Готово, когда: Контент прошёл review/validator/audio; новые уроки добавлены без удаления старых.
    - Evidence: Added six reviewed text-only A2/B1 units with eight exercises each, three reviewed everyday missions,
      and three reviewed typed-recall transfers in distinct contexts. The new A2 units are explicitly text-only; no
      unverified audio or license data was added. Existing curriculum units and LE-104 content are preserved by the
      targeted `Build-V1A-Everyday.py` builder.
    - Verification: Unity `7000.0.0a23` `LearningTests` passed **118/118** and `MissionSessionTests` **13/13**,
      including all new-unit model answers and direct/fallback mission routes. `Test-ContentValidator.py` passed
      **22/22**, `Test-AudioManifest.py` **11/11**, and `Validate-Content.py` passed (121 units / 2,968 exercises; 10
      missions/transfers; 56 audio records; 2 stories). Audio validation passed with no new recordings; existing media
      provenance remains open under LE-055/LE-078. See `docs/VALIDATION.md`.

- [x] **LE-106 — Пакет V1-B — рабочее B1/B2** (`T27`)
    - Сделать: 6 уроков: CV, опыт, требования, срок, баг-репорт, обсуждение архитектуры; 3 миссии.
    - Готово, когда: Итого с MVP не менее 24 уроков/12 миссий; проверено покрытие general/work и четыре направления
      практики.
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

- [x] **LE-107 — Пакет V1-C — общение B1/B2 (до верхней границы scope)** (`T27`)
    - Сделать: При необходимости 6 уроков: мнения, аргументы, эмоции, компромисс, переписка, пересказ; 3 миссии.
    - Готово, когда: Итого 30 уроков/15 миссий; новые can-do и transfer, не искусственный рост словаря.
    - Evidence: Added six reviewed text-only B1/B2 communication units (48 exercises) with authored can-do statements,
      plus three reviewed mission graphs and separate typed-recall transfers in new contexts. The selected
      everyday/work/communication route now contains 30 units and 15 missions; the full catalogue contains 16 missions
      because the original clinic mission remains. The new units add no vocabulary targets or recordings.
    - Verification: `Test-ContentValidator.py` passed **28/28**; `Validate-Content.py` passed (133 units / 3,064
      exercises; 18 reviewed units; 16 missions/transfers); the mission builder's repeat run was idempotent. Unity
      EditMode, script compilation and actual Play were not run in this session; no Unity result is claimed. See
      `docs/VALIDATION.md`.

- [x] **LE-108 — Пакет V1-D — прикладной B2 (до верхней границы scope)** (`T27`)
    - Сделать: При необходимости 6 уроков: trade-offs, code review, документация, сложные инструкции, резюме встречи,
      вежливый спор; 3 миссии.
    - Готово, когда: Итого 36 уроков/18 миссий; ориентир V1 150–250 единиц, качество важнее количества.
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

- [x] **LE-109 — Недельная цель и интерес без штрафов** (`T27`)
    - Сделать: Необязательная цель минут, отметки завершённых историй, баланс четырёх направлений и weekly review.
    - Готово, когда: Пропуски не стирают историю, не вводятся streak penalty, XP/магазин/рейтинги.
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

- [x] **LE-110 — Регрессия и trial V1** (`T24–T27`)
    - CANCELLED for current scope: real-participant trials and feedback sessions will not be conducted. No real-use
      findings on interest or delayed transfer exist; the LE-091 administrative closure is not evidence. Non-user
      regression work is tracked separately in LE-124 and LE-133.
    - Сделать: Проверить словарь, истории, speaking, новые форматы, совместимость профиля, release/offline; оценить
      интерес и delayed transfer.
    - Готово, когда: V1 закрыта после реального использования; пакеты C/D можно явно отложить, не скрывая scope.

### 8. V2 — только после отдельного решения (optional)

Связь с roadmap: T28 и расширение GDD.

- [x] **LE-112 — Опциональный интерфейс провайдера** (`T28`)
    - CANCELLED for current scope: LE-111 returned NO-GO; no provider interface is authorized. Reopen only through a
      separate scope decision; no provider implementation or need is claimed.
    - Сделать: Только при go: contract, timeout/cancellation, ошибки, отключение, безопасное хранение ключа вне
      репозитория.
    - Готово, когда: При отсутствии ключа/сети offline функциональность полностью доступна; секреты не в логах.


- [x] **LE-114 — ADR и проба ASR** (`T28`)
    - Сделать: Отдельно проверить необходимость распознавания речи, поддержку платформ, согласие и приватность; не
      путать ASR с оценкой акцента.
    - Готово, когда: Go/no-go; без разрешения/сети можно говорить и сравнивать локально.
    - Result: ADR-002 records a reversible NO-GO for ASR implementation or provider selection. Existing manual
      speech/self-comparison remains optional and does not score pronunciation or create learning evidence.
    - Evidence: `docs/06_TECH_DESIGN.md` documents local, hosted and manual options, the current permission-gated
      transient recording path, offline/text fallback and evidence limits. `IWordSpeech`/`ISlowWordSpeech` and
      `WebWordSpeech` provide playback/TTS only; no ASR contract or microphone-audio/transcription upload path was found
      in Runtime. Debug TTS does send requested term text to an external endpoint; that existing path is outside LE-114.
    - Limits: No session-level trial findings, target-device/platform ASR tests, provider terms, latency or
      transcription-quality measurements were available. No runtime code, model or service was added.

- [x] **LE-115 — Опциональный ASR адаптер** (`T28`)
    - CANCELLED for current scope: LE-114 returned NO-GO; no ASR adapter is authorized. Reopen only through a separate
      scope decision; no ASR implementation or pronunciation assessment is claimed.
    - Сделать: Только при go: транскрипция короткой реплики, локальная/разрешённая обработка, редактирование и
      self-check.
    - Готово, когда: Отказ, неточность распознавания и timeout не штрафуют за произношение; нет автоматического балла
      акцента.

- [x] **LE-116 — Расширение B2/C1** (`T27`)
    - CANCELLED for current scope: the optional extension's participant-evidence criteria will not be run. No trial
      evidence is claimed; any future extension requires a separate scope decision.
    - Сделать: После качественного B2 добавить validated блоки сложных текстов, регистра, оттенков, аргументации и
      свободной речи; начать с 6 уроков.
    - Готово, когда: Реальные can-do и новые контексты; не обещать полный CEFR C1.

- [x] **LE-118 — Итоговый gate расширений** (`T28`)
    - Сделать: Сверить ADR, лицензии, приватность, деградацию без сервиса, миграции и личный trial.
    - Готово, когда: Включены только доказанно полезные функции; остальное Deferred или Cancelled с причиной.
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

## Контрольные точки

| Этап                                                  | Задачи        |                           Количество |
|-------------------------------------------------------|---------------|-------------------------------------:|
| 0. Baseline и защита существующего проекта            | LE-003        |              1 closed by user waiver |
| 4. Миссии, аудио и редактор контента                  | LE-055        |              1 closed by user waiver |
| 5. Пилот учебного контента (MVP)                      | LE-078–LE-079 | 0 open; LE-078 closed by user waiver |
| 6. UX, диагностика, релиз MVP                         | LE-080–LE-092 | 0 open; LE-092 closed by user waiver |
| 7. V1 — разнообразие, личные материалы и B1/B2        | LE-093–LE-110 |           0 active; LE-110 cancelled |
| 8. V2 — только после отдельного решения (optional)    | LE-111–LE-118 |                      0 active; NO-GO |
| 9. Production improvement plan and Android vocabulary | LE-119–LE-138 |                  0 active; 0 blocked |

В прежнем MVP/V1/V2 queue participant-trial and optional AI/ASR criteria are closed for current scope, not satisfied.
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

Связь с roadmap: после T28, до повторного включения optional scope.

- [x] **LE-119 — Матрица полных can-do и gap analysis**
    - Сделать: Одобрить outcome matrix A1–B2 с CEFR-ссылками, последовательностью, prerequisites, каналами и
      transfer-контекстами; исключённые области назвать явно.
    - Зависимости: нет.
    - Готово, когда: Для каждого can-do назначены teaching, independent practice, delayed recall и required
      listening/speaking/writing evidence; gaps превращены в следующую backlog очередность.
    - Result: Approved `docs/COURSE_OUTCOME_MATRIX.md` as the internal A1–B2 planning baseline, with 24 outcomes (six
      per level) and explicit scope exclusions. This approval is limited to curriculum planning; it is not external
      CEFR-expert review, editorial approval, proficiency certification or course-completion evidence.
    - Evidence: Each outcome has a CEFR Companion Volume scale reference, prerequisites, practical context,
      teaching/independent-practice task, delayed recall in a distinct context, required channel and current gap. At
      approval, the matrix mapped gaps to LE-121 and LE-123–LE-128; later scope decisions closed several of those tasks
      with criteria waived. The current agent-executable follow-up was LE-124 and LE-133–LE-138; all are now closed.
      `docs/02_GDD.md`, `docs/03_LEARNING_DESIGN.md` and `docs/TASKS.md` reference the matrix.
      `python Tools\Validate-Content.py` passed on 17 December 2026; see `docs/VALIDATION.md` for exact inventory and
      limits.
    - Content evidence: `docs/04_CONTENT_SPEC.md` defines a varied 5–10 minute lesson shape and domain/genre expansion.
      Six general-life units cover rainy walking, missing keys, a neighbourhood picnic, a surprise day, a community
      project and lunch-space trade-offs. `story.s03.the-long-way-home` adds a five-episode everyday story with gentle
      situational humour. Selected starter batches have been structurally published by LE-134, LE-135, LE-137 and
      LE-138;
      other draft inventory remains outside those scoped route updates and is not an external-review gate. Learner
      trials are
      excluded, and no user-validation evidence is claimed.
    - Limits: The former audio assets' source/license status remains unresolved despite their removal; there is no
      objective spoken-production or spoken-interaction evidence, and reading/writing coverage is partial. LE-120's
      real-settings-source criteria and LE-127's device evidence were later waived for current scope; LE-124 is closed
      for local PC verification using synthetic fixtures. No participant, device, course-completion or
      release-readiness evidence is claimed.

- [x] **LE-120 — Восстановление реального профиля**
    - Original scope waived: Do not request or copy personal save/settings data. The real settings source is unavailable
      and recovery is not part of current project work.
    - Result: Closed by scope decision, not by recovery. Existing persistence tests must continue to use synthetic,
      isolated fixtures; no real user profile was inspected or modified. LE-124 is independent of this task.

- [x] **LE-121 — Медиа-аудит и offline fallback**
    - Сделать: Для всех 56 записей определить source, voice, recording/transcript match и redistribution terms;
      присвоить resolved license или удалить/заменить проблемные assets.
    - Зависимости: доступ к source/licence metadata.
    - Готово, когда: `ASSETS.md` records verified rights for any retained lesson clips and documents any removed assets
      with unresolved provenance; unavailable lesson audio creates no Listening evidence; no required content depends on
      network TTS.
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

- [x] **LE-122 — Editorial publication gate пилота**
    - Result: Closed by explicit user decision to remove editorial review as a publication and course-completion
      requirement. `02_GDD.md`, `04_CONTENT_SPEC.md` and the authoring templates now define automated content validation
      as the publication gate; structurally validated non-draft stories are available in the reader. No reviewer
      identity/date or editorial-review evidence is claimed. Listening transcript verification is not applicable to the
      current text-only package after LE-121.
    - Evidence: Updated the Story Reader runtime eligibility and regression test so `validated` stories are available
      without editorial review while `draft` stories remain hidden. Automated content validation remains the structural
      check for IDs, references and authored answer fields. See `docs/VALIDATION.md`.

- [x] **LE-123 — Настоящий learner trial и findings**
    - Result: Closed by explicit user decision that real-participant learner trials and session-level feedback will not
      be conducted in this project. The trial and findings acceptance criteria are waived, not satisfied.
    - Evidence: The user explicitly ruled out conducting these sessions on 19 December 2026. No learner sessions,
      fatigue/rejected-answer observations, delayed-transfer findings or participant corrections were performed,
      documented or inferred. Automated checks and product-owner use are not substitutes for this evidence.
    - Limits: Do not describe the course or V1 as learner-tested or claim user feedback. This closure does not establish
      course completeness, effectiveness, interest, usability or release readiness. Reopen only if the user explicitly
      changes the no-trial scope decision.

- [x] **LE-124 — Release verification**
    - Scope: Run the standalone PC build, fresh-install/offline smoke, retry/resume, keyboard/focus, scaling and profile
      round-trip using synthetic fixtures in isolated save directories only; never require a real personal save.
    - Dependencies: None.
    - Done when: The build and local smoke are reproducible from a clean setup, synthetic save cases pass, and remaining
      limitations/warnings are recorded in `VALIDATION.md`. This does not claim release readiness or device coverage.
    - Result (19 December 2026): Closed for local PC QA scope. The Windows x64 standalone build succeeded, and its
      first launch wrote only synthetic settings and weekly-review slots under the isolated LE-124 save directory.
      The full PlayMode suite passed **54/54**, including retry/resume, settings/profile persistence, keyboard focus and
      UI scale checks. The original Boot scene save override was restored after the build.
    - Evidence and limits: Exact build, test, Player log, warning and offline-startup details are in
      `docs/VALIDATION.md`. The background session did not expose an activatable standalone window, so direct Player
      interaction, scaling, and profile edit/restart round-trip remain unverified. No real personal save, release
      readiness or device coverage is claimed.

- [x] **LE-125 — Закрытие A1–B2 gaps**
    - Сделать: По одобренной matrix авторить недостающие validated units/missions вместо роста общего количества;
      сохранять 2+ контекста для ключевых skills.
    - Зависимости: LE-119, LE-121.
    - Готово, когда: Content-addressable A1–B2 outcomes имеют авторскую практику в требуемом канале и минимум два
      различимых стабильных контекста; content validator и курс-аудит проходят. На момент исходной оценки
      listening/speaking gaps были назначены LE-126; позже LE-126 закрыт scope waiver без добавления покрытия. Проверка
      LE-125 подтверждает только наличие контента и контекстов, а не реальные результаты delayed recall или transfer.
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
    - Частичный прогресс: `docs/04_CONTENT_SPEC.md` defines the A1–B2/C1 topic-track and tone plan;
      `story.s04.quick-dinner`, `mission.city.lost-headphones` and `mission.leisure.weekend-plan-compromise` are
      authored as `draft` with matching transfer variants. Existing A1 (`a1.rainy-walk.06/.08`), A2
      (`a2.missing-keys.08`, `a2.neighbourhood-picnic.08`), B1 (`b1.neighbour-project.06/.08`) and B2
      (`b2.write-clear-email.06/.08`) units now provide two mapped open-response written-interaction contexts per
      level. The four matrix rows are `Partial`, not complete, because only authored models are credited and delayed
      recall remains unverified. `Validate-Content.py`, `Test-ContentValidator.py` and the course audit pass;
      `SkillCatalogIndexTests.BuiltInWrittenInteractionPracticeUsesTwoDistinctMappedContexts` and isolated PlayMode
      `BootFlowTests.FirstLaunchWelcomeStartsFromZeroAndIsNotShownAgain` each passed **1/1**; the latter is a boot
      smoke, not a manual full-course walkthrough, and its temporary save was removed. See `docs/VALIDATION.md`.
      Four mapped reading outcomes now each have two distinct Reading-channel text-comprehension contexts, with the
      source passage stored separately from the question: A1 (`a1.rainy-walk.09/.10`), A2 (`a2.shop-for-items.04`,
      `a2.ask-directions.04`), B1 (`b1.cv-profile.04`, `b1.work-requirements.04`) and B2 (`b2.weigh-trade-offs.04`,
      `b2.disagree-with-evidence.04`). The Reading rows remain `Partial`: these focused tasks do not establish broad
      reading outcomes, transfer or delayed recall. A2 prompts now combine two practical details (price plus extra
      charge; route turn plus landmark); B1 prompts include profile-main-point synthesis and required-vs-optional
      detail;
      B2 prompts synthesize two audiences' needs and draw a readiness conclusion bounded by the stated evidence. These
      deepen targeted practice but do not establish the full outcomes. The four Written Interaction rows
      also remain `Partial`; the other four
      Written Production rows now each have two typed contexts: A1 (`a1.rainy-walk.11/.12`), A2 (`a2.missing-keys.09`,
      `a2.neighbourhood-picnic.09`), B1 (`b1.cv-profile.08`, `b1.work-experience.08`) and B2
      (`b2.weigh-trade-offs.06/.08`). All four WP rows remain `Partial` because these exact-answer or
      authored-model tasks do not establish broad writing quality or delayed recall. Twelve listening/speaking rows
      remain gaps; LE-126 is closed by a later scope waiver, not by adding coverage. No
      participant trials or findings are claimed. Unity `7000.0.0b2` compilation, 7/7 focused `BuiltIn` EditMode tests
      and an actual-Play smoke are recorded in `docs/VALIDATION.md`; no full-course walkthrough, player build or release
      verification is claimed.

- [x] **LE-126 — Listening/speaking scope waiver**
    - Original scope (waived): Check recording availability, transcript accuracy, listening response, spoken production,
      interaction and absence of ASR/pronunciation false claims.
    - Original dependencies (waived): LE-121, LE-125.
    - Original acceptance criteria (waived): Matching activities, evidence channels and honest fallbacks for required
      listening/speaking outcomes; manual practice not represented as assessed accent.
    - Audit snapshot before the scope decision (19 December 2026): At that time LE-126 was open. The repository had no
      lesson audio files,
      `AudioManifest.json` or curriculum audio IDs; `ExerciseVariant.Validate` rejects Listening exercises. Existing
      transcript tasks are Reading, word pronunciation uses the separate `IWordSpeech` port, and optional mission
      recording is transient self-check only. Text mission responses do not establish spoken production or interaction;
      no objective speaking evidence path is approved while ADR-002 keeps ASR at NO-GO. Keep all 12 A1–B2 Listening,
      Spoken Production and Spoken Interaction matrix rows as `Gap`; do not turn manual rehearsal into accent or
      proficiency assessment. This historical status was superseded by the scope waiver below.
    - Source check (19 December 2026):
      Mozilla's [Common Voice dataset listing](https://commonvoice.mozilla.org/datasets)
      labels Corpus 22 CC-0, but it is a general speech corpus rather than level-mapped, lesson-ready recordings. The
      [Tatoeba audio FAQ](https://tatoeba.org/en/faq) says recording licenses vary by file and requires checking and
      crediting each contributor/license. No individual clip was selected, downloaded or manually auditioned; neither
      source currently supplies approved lesson media or transcript/playback validation.
    - UI clarification (19 December 2026): The lesson-intro spoken-practice copy now says that speaking is optional,
      the temporary learner recording is not stored or assessed, and learners can speak without a microphone. This
      clarifies the existing self-check only; it adds no mapped oral activity or speaking evidence.
    - Mission rehearsal cue (19 December 2026): The mission instruction now invites an optional spoken response to
      the NPC before the required text response used to continue the existing dialogue. Speaking does not require a
      microphone; optional recording remains temporary self-check and is not assessed. This aligns the UI with the
      existing mission design but adds no spoken evidence or mapped outcome coverage.
    - Playback contract check (19 December 2026): `IWordSpeech.TrySpeak` reports only whether a request was accepted
      and exposes no completion signal. The Windows adapter uses asynchronous speech, and the Android adapter exposes
      only the bridge's Boolean `speak` result. This word-pronunciation path cannot gate lesson Listening evidence on
      completed playback and does not replace rights-cleared lesson media.
    - Audio-service check (19 December 2026): UnityTemplates Core Audio is already listed in `UnityTemplates.txt` and
      referenced by `LearnEnglish.Infrastructure.asmdef`. Its `AudioService` exposes distinct `VoiceCompleted` and
      `VoiceStopped` notifications; source review shows natural completion is reported only after the `AudioSource` is
      neither playing nor loading. This is a viable basis for a lesson-specific playback adapter, but the project has
      no such adapter, authored lesson `AudioCue`/media, or playback-gated exercise.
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

- [x] **LE-128 — Итоговый course/release gate**
    - Original formal course-completion and release-readiness gate is waived for current scope; no user approval or
      external evidence is required to continue local project work.
    - Result: Closed administratively, not passed. The full A1–B2 course gate remains unmet, matrix rows remain `Gap` or
      `Partial`, and no course-complete, learner-validated, Android-compatible or release-ready claim is made. Local
      technical verification remains independently tracked in LE-124 and LE-133.

- [x] **LE-129 — Повторный ADR AI/ASR**
    - CANCELLED for current scope: existing NO-GO decisions stand; no AI/ASR provider, model or adapter work is
      authorized. Reopen only through a separate scope decision, not as a current dependency.

- [x] **LE-130 — Ежедневное Android-слово по маршруту**
    - Сделать: Добавить добровольно включаемое Android-уведомление в 12:00 по локальному времени с одним новым словом
      или фразовым глаголом текущего маршрута, IPA и русским значением; создать офлайн-каталог A1–C1.
    - Зависимости: None for code and content; device behavior is outside current scope under LE-127's waiver.
    - Готово, когда: Настройка/разрешение/отключение обрабатываются без блокировки обучения; расписание использует
      последний сохранённый маршрут и не создаёт учебный прогресс; валидные тестовые записи содержат минимум 1,000
      элементов — не менее 175 слов и 25 фразовых глаголов на каждый уровень A1–C1.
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
    - Audit basis: The 18 December 2026 validation record reports 382/391 EditMode and 50/54 PlayMode passes, with
      failures in lesson/mission expectations, skill planning, Boot retry, bus scenario recall, mission model practice
      and placement diagnostics. This is historical evidence; current status must be reproduced before diagnosing.
    - Do: Recompile in Unity 7, rerun full EditMode and PlayMode suites with isolated save directories, reproduce
      current
      failures and fix genuine project regressions without disabling tests or weakening assertions.
    - Dependencies: None.
    - Done when: Unity compilation succeeds, both current full suites pass, and exact results/environment are recorded
      in `VALIDATION.md`. No learner trials, physical device or real personal save is required.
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
    - Audit basis: The current inventory has 29 A1 units: 1 `validated`, 28 `draft`, and none `reviewed`.
    - Do: Bring the first five existing draft A1 units in route order to `validated`, correcting content only where
      required by the existing authoring specification and automated validator; preserve stable IDs and exact-answer
      rules.
    - Dependencies: None.
    - Done when: At least 6 A1 units total are non-draft, the five selected units pass automated validation and are
      available to the route, and the course audit reports the updated inventory without claiming A1 completion or
      learner proficiency.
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
    - Audit basis: At task start, the A2 inventory had 38 units: 10 non-draft and 28 `draft`.
    - Do: Bring the next six existing draft A2 units in route order to `validated`, correcting only issues identified
      against the current content specification and validator; preserve stable IDs and answer semantics.
    - Dependencies: None.
    - Done when: At least 16 A2 units total are non-draft, the six selected units pass automated validation and appear
      in the route, and no course-completion or proficiency claim is added.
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
    - Audit basis: All 12 A1–B2 Reading, Written Production and Written Interaction outcomes are `Partial`, each with
      two mapped exercises in two contexts; authored breadth is still limited.
    - Do: Add two distinct, correctly channeled and mapped authored practice contexts for each of those 12 outcomes;
      update the course audit and focused mapping tests to verify the four-context minimum.
    - Dependencies: None.
    - Done when: Each of the 12 outcomes has four mapped exercises across four distinct stable contexts and all
      content/mapping checks pass. Keep matrix rows `Partial` unless actual outcome evidence exists; do not request or
      infer learner confirmation, delayed recall or transfer.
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
    - Audit basis: The B1 inventory had 37 units: 25 `draft`, 2 `validated` and 10 `reviewed` (12 non-draft).
    - Do: Bring the first six existing draft B1 units in catalogue route order to `validated`, preserving stable IDs and
      answer semantics; add route-order regression coverage.
    - Dependencies: None.
    - Done when: At least 18 B1 units are non-draft, the selected six pass automated validation and lead the eligible B1
      route in catalogue order, and no proficiency or course-completion claim is made.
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
    - Audit basis: After LE-137, the B1 inventory had 37 units: 19 `draft`, 8 `validated` and 10 `reviewed`; the next
      six
      catalogue-order units were still draft.
    - Do: Bring the next six existing draft B1 units in catalogue route order to `validated`, preserving stable IDs and
      answer semantics; add route-order regression coverage.
    - Dependencies: None.
    - Done when: At least 24 B1 units are non-draft, the selected six pass automated validation and directly follow the
      starter block in eligible route order, and no proficiency or course-completion claim is made.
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

- [x] **LE-139 - Preserve the complete curriculum during a build**
    - Done when: Build the base and every generated curriculum pack together. Preserve the existing catalogue, exercise
      and localization content. Validate the candidate before replacing the resource.
    - Evidence: Two consecutive successful builds left the checked-in 145-unit, 3,194-exercise catalogue byte-identical.
      The published resource was preserved and the build left all 485 localization entries intact.
- [x] **LE-140 - Refactor session and presentation boundaries**
    - Done when: Separate major UI responsibilities and isolate persistence coordination. Verify learning, review,
      interrupted writes, checkpoint recovery, authored UI bindings and scene startup in Unity 7 with isolated saves.
    - Work in scope: UI feature bindings, lesson session persistence, time budget and Boot checkpoint selection.
    - Evidence: Unity 7000.0.0b2 compiled successfully. EditMode passed 397/397, including the completed-checkpoint
      failing-write regression. PlayMode passed 54/54 with isolated saves.
      See [Validation](VALIDATION.md#current-verification).
- [x] **LE-141 - Align save-migration documentation and authored boot fallback**
    - Done when: The technical design no longer claims that Boot runs the LE-036 migration. The boot failure fallback
      text is authored in `Boot.uxml`, not hard-coded in C#.
    - Evidence: See [Validation](VALIDATION.md#current-verification).
- [x] **LE-142 - Replace partial types with feature presenters**
    - Done when: `EverydayView` and `LessonSession` contain no `partial` declarations. Each screen feature (lesson,
      mission, stories, vocabulary, personal vocabulary, progress, settings, placement) owns its state and authored
      element bindings in one type. Learning, review, failing-write and Play flows still pass with isolated saves.
    - Evidence: Thirteen presenter types replace the `EverydayView` partial files, the UI identifiers moved to
      `EverydayUi`, and `LessonCheckpointStore` replaces the `LessonSession` persistence partial. File GUIDs were kept.
      See [Validation](VALIDATION.md#current-verification).
- [ ] **LE-143 - Share the UI save and retry operation**
    - Done when: One presentation helper owns the busy state, save status, retry visibility and exception handling.
      Each async void UI callback only delegates to it.
    - Progress: `EverydayView.RunBusyAsync` serves the story, personal vocabulary and vocabulary transfer saves. The
      lesson save, lesson continuation, checkpoint discard, mission and back-from-lesson flows still manage the busy
      state themselves because their status and recovery steps differ.
- [ ] **LE-144 - Split oversized test fixtures**
    - Done when: `LearningTests` and `BootFlowTests` are split by feature with shared fixture builders, and the test
      counts are unchanged.
- [x] **LE-145 - Add one local check entry point and CI**
    - Done when: One script runs content validation, validator tests, the course audit, `git diff --check` and Unity
      EditMode/PlayMode with an isolated save directory. CI runs at least the Python content checks.
    - Evidence: `Tools/Run-Checks.ps1` runs the content checks and, with `-Unity`, both suites in the open Editor or in
      batch mode. `.github/workflows/content-checks.yml` runs the content checks on push and pull request; the workflow
      has not run on GitHub yet. See [Validation](VALIDATION.md#current-verification).
- [x] **LE-146 - Move content authoring sources into data files**
    - Done when: Authored units live in versioned data files. Python only builds, validates and audits them, and the
      generated `Curriculum.json` stays byte-identical.
    - Evidence: 145 unit files under `Content/Units`, route order in `Content/Course.json` and placement data in
      `Content/Placement*.json` replace 61 Python authoring modules and pack builders. `Build-Content.py` assembles them
      byte-identically and refuses dropped exercise IDs; mission builders were out of scope. See [Validation](VALIDATION.md#current-verification).
- [x] **LE-147 - Remove unused template packages**
    - Done when: Unused 2D, timeline, tutorial, collaboration and uGUI packages are removed after checking UnityTemplates
      module dependencies and render pipeline settings. The project compiles and Play passes.
    - Evidence: Twelve packages were removed. No linked module, asmdef, scene or asset referenced them; URP and its
      built-in 2D renderer, the Input System and mobile notifications stay. See [Validation](VALIDATION.md#current-verification).
- [ ] **LE-148 - Measure content load cost on Android**
    - Done when: Startup time and memory for loading the curriculum and vocabulary reference are measured with the
      Unity Profiler in the Editor and a Windows Player build. If they exceed the agreed budget, resources are split by
      level and loaded on demand.
- [x] **LE-149 - Deepen B1 and B2 practice**
    - Done when: B1 and B2 units reach exercise depth comparable to A2, and the B2 route has structurally validated units
      in catalogue order. This is structural coverage, not proficiency evidence.
    - Evidence: 59 shallow B1/B2 units gained 34 lexical targets and 7 practice cards each. Mean depth is 46.5 (B1) and
      46.0 (B2) cards per unit against 38.4 for A2 (median 49). Three B1 units remain `draft`. See
      [Validation](VALIDATION.md#current-verification).
- [x] **LE-150 - Publish remaining draft units, missions and stories**
    - Done when: Draft units and missions are validated in route order, and each CEFR level has at least two stories.
    - Evidence: All 88 draft units, five draft missions and their five transfer variants are `validated` after passing
      the content validator, including the LE-151 text check. Eight new stories (two each for A1, A2, B2 and C1) were
      authored and the two draft B1 stories published; the validator enforces two non-draft stories per level and the
      GDD word targets. `validated` is an automated status, not editorial review. See [Validation](VALIDATION.md#current-verification).
- [x] **LE-151 - Add a local English text check**
    - Done when: An offline check in the content validator flags spelling, duplicate and length problems in authored
      English text.
    - Evidence: `Tools/EnglishTextCheck.py` checks words against `VocabularyReference.json`, `DailyWordCatalog.json`
      and the reviewed `Content/EnglishWords.txt`, and flags duplicate answers or prompts, over-long answers, repeated
      words, stray spaces and typed contractions without an expanded alternative. It fixed two redundant answers, one
      174-character exact-typed answer (now an open response), 50 apostrophe duplicates and 33 typed answers that
      rejected the full form. See [Validation](VALIDATION.md#current-verification).
- [x] **LE-152 - Decide listening scope in the GDD**
    - Done when: The GDD either excludes listening from coverage claims or defines a separately validated listening pack.
    - Evidence: The GDD excludes listening from coverage, level and completion claims, and the validator rejects the
      `Listening` mode or channel in authored content. See [Validation](VALIDATION.md#current-verification).
- [ ] **LE-153 - Verify Windows and Android Player builds**
    - Done when: A Windows Player build passes an automated offline smoke. An Android Player build completes, and safe
      area, landscape and narrow layouts pass in the Unity Device Simulator and automated PlayMode checks.
- [ ] **LE-154 - Consolidate documentation history**
    - Done when: The roadmap holds scope only, task evidence lives in the backlog with validation links, validation
      history is archived by milestone, and project documentation is in English.
- [ ] **LE-155 - Stabilize flaky PlayMode tests**
    - Done when: PlayMode file reads tolerate an atomic replace in progress, and the mission keyboard focus test no
      longer depends on Editor frame timing. The full PlayMode suite passes three consecutive runs in the open Editor.
- [ ] **LE-156 - Show course progress consistently**
    - Done when: A pure Core course progress model merges legacy exercise and mapped skill evidence into cumulative card
      tiers. Home, the lesson header, result cards and the Progress screen show the tiers per course, level, theme and
      topic as described in the GDD (Course card progress) without XP, penalties or proficiency claims. EditMode tests
      cover tier derivation, aggregation and session gains; compilation and Play are verified in Unity 7.
- [x] **LE-157 - Keep Today focused and Practice separate**
    - Done when: Today keeps starting or continuing a lesson in view; optional plan, time-budget and course-progress
      details open on demand; Practice has a separate navigation state; and onboarding's “Choose for myself” action
      opens Practice.
    - Result (21 December 2026): Implemented. Plan goal and composition, time choices and the course-progress summary
      are grouped behind “План и прогресс”. The Practice catalog no longer shares a scroll surface with Today.
    - Evidence: Unity `7000.0.0b2` recompiled with no compile errors. PlayMode `BootFlowTests` passed **55/55** with
      isolated saves, including Today/Practice separation, details toggling and the onboarding route. `Tools/Validate-Content.py`
      passed (145 units / 3,320 exercises). See [Validation](VALIDATION.md#current-verification).
    - Limits: No Player build, device verification or screenshot review was run.
- [x] **LE-158 - Keep optional personal vocabulary out of main navigation**
    - Done when: Main navigation contains Today, Practice and Progress only; personal vocabulary remains optional and
      accessible from Practice; the core learning flow requires no personal entries or import; existing saved data stays
      intact.
    - Evidence: GDD and UX/UI now describe personal vocabulary as optional. Removed its primary navigation tab while
      retaining the Practice entry point, existing screen, transfer tools and saved data. The focused PlayMode test
      passed **1/1** and the full PlayMode `BootFlowTests` passed **53/53**, verifying the three tabs, Practice access
      and navigation while a personal entry is unsaved. See [Validation](VALIDATION.md#current-verification).