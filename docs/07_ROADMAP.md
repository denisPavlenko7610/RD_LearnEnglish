# 07. План разработки и backlog

> Детальная рабочая очередь: `09_FULL_BACKLOG.md` (118 задач LE-001–LE-118). Ниже перечислены только открытые/частичные вехи; завершённые LE-задачи отражаются в backlog и `VALIDATION.md`, а не дублируются в roadmap.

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

Use the content-completion criteria in `02_GDD.md`; course completeness is separate from MVP/V1 scope and from release readiness. The current gate is **not met**: the static inventory records 103 units, all `draft`, with `canDo` statements on 7 units and descriptor links on 62; it also records no listening-quality review or learner trial (`LE-004_CONTENT_INVENTORY.md`). The inventory's lack of native-speaker review is noted, but native review is not a gate unless explicitly claimed.

The existing 12-lesson pilot and V1 estimate of 24–36 lessons / 150–250 targets are not a full A1–B2 course definition. The backlog has no approved A1–B2 outcome coverage matrix or complete gap-derived task breakdown. Its 68 remaining tasks, including blocked LE-003, describe the current MVP/V1/V2 queue, not the number of tasks remaining to complete the full course. Establish that count only after approving the outcome matrix and converting its gaps into backlog tasks; C1 and optional V2 work remain outside the core-course gate.

## Active roadmap

LE-003 remains blocked until its real settings source is available. LE-052 is next. T12 remains partial until the broader authored catalog and production coverage are validated. T04 remains open pending non-development Player/offline and device validation, and T10 remains open for its complete authored-context acceptance criteria. T14 remains partial pending authored production scenarios and validation; mission planning, checkpoint and resume contracts are implemented.

| ID | Задача | Depends | Критерий готовности |
|---|---|---|---|
| T04 | Audio availability + fallback | — | В release/offline недоступное аудио не блокирует урок и не считается listening |
| T10 | SkillItem/Variant + content index | — | Stable links, 2 context variants для ключевых skills |
| T12 | ReviewPolicy + adaptation | T10–T11 | Pilot uses explicit mappings and one Today SRS; broader authored-context coverage and release validation remain open |
| T14 | Mission graph and bounded session execution | T10,T13 | 3–6 узлов, конечные ветви, versioned checkpoint/resume, separate uncredited transfer; production scenarios remain open |
| T15 | Mission UI | T14 | Чат, подсказка, запись результата, можно выйти |
| T16 | Audio manifest + model playback | T04,T10 | Все заявленные записи доступны или корректно fallback |
| T17 | Content tooling | T10,T14,T16 | Валидатор запускается из Editor; отчёт по IDs, ссылкам, аудио, draft |
| T18 | Пилот L01–L06 + M01–M03 | T13–T17 | Ручная проверка каждого ответа, аудио, 3 законченные сессии |
| T19 | L07–L12 + M04–M06 | T18 | Полный пилот, 60–90 targets ориентир, у каждой миссии перенос |
| T20 | Progress UI, honest can-do | T11–T13 | Не выдаёт choice за speech, не выдаёт historical recall за transfer |
| T21 | Placement update | T13 | Reading/grammar estimate, optional skill probes, ручной выбор |
| T22 | Release/Offline test + UX | T18–T21 | Прогон без сети, сохранение, отсутствие dead end, keyboard + scaling |
| T23 | Trial diary | T22 | 10 личных сессий, список раздражителей и ложных ошибок, исправления |
| T24 | Personal vocabulary | T10–T13 | Add/edit/delete, duplicate sense handling, планирование, export |
| T25 | Stories | T14,T17 | 2 серии по 4–6 эпизодов, свободное чтение, аудио по возможности |
| T26 | Speaking/self-check | T14,T16 | Микрофон opt-in, модель, запись/удаление, no fake pronunciation score |
| T27 | B1/B2 content packs | T23–T26 | Блоки по 6 уроков, покрытие бытовых и рабочих задач |
| T28 | Optional AI conversation feasibility | T23 | Стоимость, приватность, качество, offline fallback; отдельный ADR, не обязательная зависимость |

## Definition of Done

Компилируется на целевой версии Unity; новые Core и Application тесты проходят; старые данные не потеряны; UI не содержит missing bindings и hardcoded строк вне content; обычная сборка работает; ошибки и отмена обработаны; обновлены docs, agent перечисляет изменённые файлы и невыполненные проверки. Если тесты/Unity недоступны агенту, прямо указать, не заявлять success.

## Как проверять результат самому

На каждой итерации попробовать 5 и 10 минут без подготовки. Сохранять короткий журнал: было ли интересно; усталость 1–5; какие задания повторялись слишком часто; какие правильные ответы отклонены; что вспомнил без вариантов; что смог употребить вне приложения. После недели сравнить новые контексты, а не число очков. Если контент скучен — сначала улучшать сценарии, а не добавлять badges.
