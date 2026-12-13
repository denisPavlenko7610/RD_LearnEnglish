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

Use the content-completion criteria in `02_GDD.md`; course completeness is separate from MVP/V1 scope and from release readiness. The current gate is **not met**: the 8 December static inventory records 103 units, all `draft` at that time, with `canDo` statements on 7 units and descriptor links on 62 (`LE-004_CONTENT_INVENTORY.md`); the current validator reports 115 units / 2,919 exercises, including 109 draft and 6 structurally `validated` units. Neither the dated inventory nor structural validation establishes listening-quality review or learner trial; neither is recorded. The inventory's lack of native-speaker review is noted, but native review is not a gate unless explicitly claimed.

The existing 12-lesson pilot and V1 estimate of 24–36 lessons / 150–250 targets are not a full A1–B2 course definition. The backlog has no approved A1–B2 outcome coverage matrix or complete gap-derived task breakdown. Its 42 remaining tasks, including blocked LE-003 and LE-055, describe the current MVP/V1/V2 queue, not the number of tasks remaining to complete the full course. Establish that count only after approving the outcome matrix and converting its gaps into backlog tasks; C1 and optional V2 work remain outside the core-course gate.

## Active roadmap

LE-003 remains blocked until its real settings source is available; LE-055 remains blocked pending verified offline pronunciation/listening assets and redistribution terms. LE-052–LE-054 and LE-056–LE-066 are implemented; LE-067 is partially implemented but blocked on human language/audio review. LE-068 has passed structural checks and four focused automated session scenarios, but remains blocked on actual-user review and trial evidence. LE-069 has a structurally checked B1 L07 draft and a focused EditMode test, but remains open pending English-proficient review of naturalness. LE-070 has a structurally checked B1 L08 draft with separate intent recognition, both suggestion forms and a focused EditMode test; it remains open pending English-proficient review of naturalness and appropriateness. LE-071's structural DoD is complete: the six-node M04 graph, fallback routes and separate leisure transfer are covered by a focused test; the mission and transfer remain draft pending English-proficient review. T16 remains partial. T17 now includes the versioned content-pack manifest, draft exclusion, Editor validator and current-schema content-authoring templates; authored production coverage remains planned under T18–T19. T12 remains partial until the broader authored catalog and production coverage are validated. T04 remains open pending non-development Player/offline and device validation, and T10 remains open for its complete authored-context acceptance criteria. T14 remains partial pending broader authored production scenarios and validation; mission planning, checkpoint/resume and the limited UI pilot are implemented. T18 remains partial: LE-059 supplies one structurally validated L06/M03 slice, LE-060 one structurally validated L01, LE-061 one structurally validated L02, LE-062 one structurally validated L03, LE-063 one structurally validated M01 mission/transfer, LE-064 one structurally validated L04, LE-065 one structurally validated L05, and LE-066 one structurally validated M02 mission/transfer; hand review, audio-quality/rights validation and the three-session gate remain open.

| ID | Задача | Depends | Критерий готовности |
|---|---|---|---|
| T04 | Audio availability + fallback | — | В release/offline недоступное аудио не блокирует урок и не считается listening |
| T10 | SkillItem/Variant + content index | — | Stable links, 2 context variants для ключевых skills |
| T12 | ReviewPolicy + adaptation | T10–T11 | Pilot uses explicit mappings and one Today SRS; broader authored-context coverage and release validation remain open |
| T14 | Mission graph and bounded session execution | T10,T13 | 3–6 узлов, конечные ветви, versioned checkpoint/resume, separate uncredited transfer; production scenarios remain open |
| T16 | Audio manifest + model playback | T04,T10 | Все заявленные записи доступны или корректно fallback |
| T17 | Content tooling | T10,T14,T16 | Валидатор запускается из Editor; отчёт по IDs, ссылкам, аудио, draft |
| T18 | Пилот L01–L06 + M01–M03 | T13–T17 | Ручная проверка каждого ответа, аудио, 3 законченные сессии |
| T19 | L07–L12 + M04–M06 | T18 | Полный пилот, 60–90 targets ориентир, у каждой миссии перенос |
| T20 | Progress UI, honest can-do | T11–T13 | Не выдаёт choice за speech, не выдаёт historical recall за transfer |
| T22 | Release/Offline test + UX | T18–T21 | Прогон без сети, сохранение, отсутствие dead end, keyboard + scaling |
| T23 | Trial diary | T22 | 10 личных сессий, список раздражителей и ложных ошибок, исправления |
| T24 | Personal vocabulary | T10–T13 | LE-093 model, LE-094 local CRUD/search UI, LE-095 SRS planning, and LE-096 versioned export/import with preview and verified backup implemented |
| T25 | Stories | T14,T17 | LE-097 model, validated-content-gated reader and separate local progress implemented; LE-098+ story authoring remains open |
| T26 | Speaking/self-check | T14,T16 | Микрофон opt-in, модель, запись/удаление, no fake pronunciation score |
| T27 | B1/B2 content packs | T23–T26 | Блоки по 6 уроков, покрытие бытовых и рабочих задач |
| T28 | Optional AI conversation feasibility | T23 | Стоимость, приватность, качество, offline fallback; отдельный ADR, не обязательная зависимость |

## Definition of Done

Компилируется на целевой версии Unity; новые Core и Application тесты проходят; старые данные не потеряны; UI не содержит missing bindings и hardcoded строк вне content; обычная сборка работает; ошибки и отмена обработаны; обновлены docs, agent перечисляет изменённые файлы и невыполненные проверки. Если тесты/Unity недоступны агенту, прямо указать, не заявлять success.

## Как проверять результат самому

На каждой итерации попробовать 5 и 10 минут без подготовки. Сохранять короткий журнал: было ли интересно; усталость 1–5; какие задания повторялись слишком часто; какие правильные ответы отклонены; что вспомнил без вариантов; что смог употребить вне приложения. После недели сравнить новые контексты, а не число очков. Если контент скучен — сначала улучшать сценарии, а не добавлять badges.
