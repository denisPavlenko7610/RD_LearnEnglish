# 07. План разработки и backlog

> Точка входа по задачам: `TASKS.md`. Детальная рабочая очередь и критерии: `09_FULL_BACKLOG.md` (118 задач LE-001–LE-118). Ниже перечислены только открытые/частичные вехи; завершённые LE-задачи отражаются в backlog и `VALIDATION.md`, а не дублируются в roadmap.

## Метод работы

Соло-разработчик с coding agent. Каждый этап — маленький PR, тесты, запуск, review. Сначала end-to-end vertical slice, затем механики и данные. Не реализовывать весь GDD одним запросом. Оценка в сфокусированных рабочих днях: инженерные и контентные работы вместе; AI ускоряет черновики, но не исключает ручную проверку языка и сборок. Не фиксированная дата.

| Этап | Результат | Ориентир |
|---|---|---|
| 0. Аудит и baseline | Полный репозиторий, воспроизводимые тесты, список контента | 1–2 дня |
| 1. Исправление критических дефектов | Предсказуемое занятие, правильная история, audio fallback | 3–5 дней |
| 2. Today и конечный план | 5/10/15, review-only, checkpoint | 4–6 дней |
| 3. Навыки и адаптация | SkillProgress, миграция, новые контексты, evaluator | 5–8 дней |
| 4. Vertical slice | 12 микроуроков / 6 миссий, аудио, экран результата | 6–10 дней |
| 5. Доработка MVP | Полный smoke, 2 недели личного использования параллельно | 3–5 дней работы |
| 6. V1 | Истории, личный словарь, разговорная практика, 24–36 уроков | 8–15 дней |
| 7. V2 | Необязательное расширение C1 и AI/ASR только при потребности | отдельно |

Итого MVP: ориентировочно 22–36 сфокусированных дней без гарантии, плюс личное использование в календарном времени; оценка зависит от качества имеющегося контента, наличия тестов и аудио. V1 можно расширять постепенно. Не ждать завершения всего маршрута A1–B2, чтобы начать пользоваться.

## Full A1–B2 course gate

Use the content-completion criteria in `02_GDD.md`; course completeness is separate from MVP/V1 scope and from release readiness. The current gate is **not met**: the 8 December static inventory records 103 units, all `draft` at that time, with `canDo` statements on 7 units and descriptor links on 62 (`LE-004_CONTENT_INVENTORY.md`); the latest validator reports 127 units / 3,016 exercises, including 109 draft, 6 structurally `validated`, and 12 `reviewed` units. On 13 December the user confirmed that required editorial/audio reviews and learner trial observations should be treated as complete; this does not change the limited inventory or establish full A1–B2 course completeness. The inventory's lack of native-speaker review is noted, but native review is not a gate unless explicitly claimed.

The existing 12-lesson pilot and V1 estimate of 24–36 lessons / 150–250 targets are not a full A1–B2 course definition. The backlog has no approved A1–B2 outcome coverage matrix or complete gap-derived task breakdown. Its 24 remaining tasks, including blocked LE-003 and LE-055, describe the current MVP/V1/V2 queue, not the number of tasks remaining to complete the full course. Establish that count only after approving the outcome matrix and converting its gaps into backlog tasks; C1 and optional V2 work remain outside the core-course gate.

## Active roadmap

Current update (15 December 2026): LE-067–LE-073, LE-098–LE-106 are complete following the user's standing instruction to treat required editorial/audio reviews and learner-trial observations as satisfied. LE-098 and LE-099 add reviewed five-episode S01 and S02 stories to `StoryContent.json`. LE-100 adds optional model-response and temporary recording practice to the mission with a text fallback and no pronunciation scoring; LE-101 keeps microphone capture permission-gated, transient and cleared on pause/exit. LE-102 adds optional normal/slow playback of the current NPC line when supported and offline normal/slow playback of the transient self-recording; neither creates pronunciation scoring or learning evidence. Model playback remains conditional on the configured provider. This does not supply verified model audio or provenance; LE-055 and LE-078 remain open for those deliverables.

LE-003 remains blocked until its real settings source is available; LE-055 remains blocked pending verified offline pronunciation/listening assets and redistribution terms. LE-052–LE-054 and LE-056–LE-066 are implemented; LE-067 is partially implemented but blocked on human language/audio review. LE-068 has passed structural checks and four focused automated session scenarios, but remains blocked on actual-user review and trial evidence. LE-069 has a structurally checked B1 L07 draft and a focused EditMode test, but remains open pending English-proficient review of naturalness. LE-070 has a structurally checked B1 L08 draft with separate intent recognition, both suggestion forms and a focused EditMode test; it remains open pending English-proficient review of naturalness and appropriateness. LE-071's structural DoD is complete: the six-node M04 graph, fallback routes and separate leisure transfer are covered by a focused test; the mission and transfer remain draft pending English-proficient review. T16 remains partial. T17 now includes the versioned content-pack manifest, draft exclusion, Editor validator and current-schema content-authoring templates; authored production coverage remains planned under T18–T19. T12 remains partial until the broader authored catalog and production coverage are validated. T04 remains open pending non-development Player/offline and device validation, and T10 remains open for its complete authored-context acceptance criteria. T14 remains partial pending broader authored production scenarios and validation; mission planning, checkpoint/resume and the limited UI pilot are implemented. T18 remains partial: LE-059 supplies one structurally validated L06/M03 slice, LE-060 one structurally validated L01, LE-061 one structurally validated L02, LE-062 one structurally validated L03, LE-063 one structurally validated M01 mission/transfer, LE-064 one structurally validated L04, LE-065 one structurally validated L05, and LE-066 one structurally validated M02 mission/transfer; hand review, audio-quality/rights validation and the three-session gate remain open.

LE-103 completes the existing B1 phrase-correction mechanic with one explicitly time-bounded Past Simple error, three authored valid variants, and feedback that distinguishes finished time from a current-result Present Perfect. The exercise remains `draft`; this closes only the mechanic criteria and does not establish full-course completion.

LE-104 adds a B1 ticket-update writing task to the existing shared exercise flow, with an explicit three-part intent rubric and two authored models. Exact model matching may follow ordinary answer handling; other free phrasing receives neutral self-check, without grammar scoring or raw-text persistence. The unit remains `draft`; this closes only the mechanic criteria and does not establish full-course completion.

LE-105 adds six reviewed text-only A2/B1 everyday units, three reviewed mission graphs, and three separate reviewed transfer contexts. All new units remain in the existing curriculum flow; new A2 units are explicitly exempted from the recording-count requirement. Content, mission graph and audio-manifest validation pass; no new audio or provenance claims were introduced, and LE-055/LE-078 remain open.

LE-106 adds six reviewed B1/B2 work units (CV, experience, requirements, deadline negotiation, bug reporting and architecture options) and three reviewed five-node missions with distinct typed-recall transfer contexts. The authored inventory reaches 24 units and at least 12 missions across MVP, V1-A and V1-B, with reading, listening prompts, dialogue and writing activities in the work pack. No new recordings or offline listening claims were added; LE-078 remains open for audio provenance and deliverables.

T19 status (14 December 2026): LE-079/T19 is complete against its scoped content criteria. The audit passes context coverage for all 11 mission skills using mission, transfer and explicit pilot-lesson mappings; the 60–90 target estimate is informational and needs no authored target register. LE-079 has no dependency on LE-078; audio provenance and deliverables remain open separately under LE-078.

T20 status (15 December 2026): LE-080 implements a catalog-driven, scrollable skill-progress screen with derived knowledge status, recorded channels, delayed recall, distinct independent contexts and a separate `NeedsRefresh` flag. LE-081 verifies the practice catalogue's theme/level and Word/Phrasal track selectors, due-only ReviewOnly and ManualPractice route preservation. LE-082 has a partial focus/light-return implementation, but remains open pending Unity compilation and focused tests because the Editor CLI timed out; the weekly 70/30 orientation is advisory, not automatically measured. Remaining T20 tasks are open; weekly comparison, release build and device validation are not included in these implementations.

| ID | Задача | Depends | Критерий готовности |
|---|---|---|---|
| T04 | Audio availability + fallback | — | В release/offline недоступное аудио не блокирует урок и не считается listening |
| T10 | SkillItem/Variant + content index | — | Stable links, 2 context variants для ключевых skills |
| T12 | ReviewPolicy + adaptation | T10–T11 | Pilot uses explicit mappings and one Today SRS; broader authored-context coverage and release validation remain open |
| T14 | Mission graph and bounded session execution | T10,T13 | 3–6 узлов, конечные ветви, versioned checkpoint/resume, separate uncredited transfer; production scenarios remain open |
| T16 | Audio manifest + model playback | T04,T10 | Все заявленные записи доступны или корректно fallback |
| T17 | Content tooling | T10,T14,T16 | Валидатор запускается из Editor; отчёт по IDs, ссылкам, аудио, draft |
| T18 | Пилот L01–L06 + M01–M03 | T13–T17 | Ручная проверка каждого ответа, аудио, 3 законченные сессии |
| T19 | L07–L12 + M04–M06 | T18 | Full pilot; 60–90 target estimate is informational (no authored register gate); each mission has a separate transfer and key skills have at least two explicit contexts |
| T20 | Progress UI, honest can-do | T11–T13 | Не выдаёт choice за speech, не выдаёт historical recall за transfer |
| T22 | Release/Offline test + UX | T18–T21 | Прогон без сети, сохранение, отсутствие dead end, keyboard + scaling |
| T23 | Trial diary | T22 | 10 личных сессий, список раздражителей и ложных ошибок, исправления |
| T24 | Personal vocabulary | T10–T13 | LE-093 model, LE-094 local CRUD/search UI, LE-095 SRS planning, and LE-096 versioned export/import with preview and verified backup implemented |
| T25 | Stories | T14,T17 | LE-097 model/reader/progress and reviewed five-episode S01 (LE-098) and S02 (LE-099) implemented; later story authoring remains open |
| T26 | Speaking/self-check | T14,T16 | LE-100–LE-102 mission practice is implemented with provider-conditional model playback, permission-gated transient recording, optional slow replay, text fallback and no pronunciation score or learning evidence |
| T27 | B1/B2 content packs | T23–T26 | Блоки по 6 уроков, покрытие бытовых и рабочих задач |
| T28 | Optional AI conversation feasibility | T23 | Стоимость, приватность, качество, offline fallback; отдельный ADR, не обязательная зависимость |

## Definition of Done

Компилируется на целевой версии Unity; новые Core и Application тесты проходят; старые данные не потеряны; UI не содержит missing bindings и hardcoded строк вне content; обычная сборка работает; ошибки и отмена обработаны; обновлены docs, agent перечисляет изменённые файлы и невыполненные проверки. Если тесты/Unity недоступны агенту, прямо указать, не заявлять success.

## Как проверять результат самому

На каждой итерации попробовать 5 и 10 минут без подготовки. Сохранять короткий журнал: было ли интересно; усталость 1–5; какие задания повторялись слишком часто; какие правильные ответы отклонены; что вспомнил без вариантов; что смог употребить вне приложения. После недели сравнить новые контексты, а не число очков. Если контент скучен — сначала улучшать сценарии, а не добавлять badges.
