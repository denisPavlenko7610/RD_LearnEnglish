# 07. План разработки и backlog

> Детальная рабочая очередь: `09_FULL_BACKLOG.md` (118 задач LE-001–LE-118). T00–T28 ниже остаются крупными вехами; выполнять и отмечать отдельные LE-задачи.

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
| 7. V2 | B2/C1 и опциональный AI/ASR только при потребности | отдельно |

Итого MVP: ориентировочно 22–36 сфокусированных дней без гарантии, плюс личное использование в календарном времени; оценка зависит от качества имеющегося контента, наличия тестов и аудио. V1 можно расширять постепенно. Не ждать полного A1–C1, чтобы начать пользоваться.

## Backlog

Baseline status (2026-12-08): Unity 7 EditMode and PlayMode suites passed (65/65 and 17/17), and the `StandaloneWindows64` Player build succeeded. The build reported Rider project-generation errors because the legacy `.sln` was locked, plus a warning about the existing `.slnx`; the manual Player walkthrough was not run to protect user save data. See `VALIDATION.md`. This baseline does not close the specific acceptance gates for T01–T03; keep those milestones open until their focused criteria are confirmed.

| ID | Задача | Depends | Критерий готовности |
|---|---|---|---|
| T00 | Сверить проект, README, package versions, resources, existing tests, запустить текущую сборку | — | Список реальных файлов, baseline ошибок; ничего не перезаписано |
| T01 | Отделить owner и выбранную тему, исправить lastUnit/review | T00 | Review другой Unit не меняет resume и не завершает выбранный урок |
| T02 | Completion vs mastery | T01 | Неверный последний ответ не заявляет can-do; сохранение retry сохраняет состояние |
| T03 | Лестница помощи после ошибки и assisted due | T01 | Неверный выбор не превращается принудительно в typing; нет бесконечного due |
| T04 | Audio availability + fallback | T00 | В release/offline недоступное аудио не блокирует урок и не считается listening |
| T05 | Normalize + явные варианты | T00 | Curly apostrophe проходит; wrong negation не проходит |
| T06 | Vocabulary session изолирована | T01 | После одного задания вернуться в список; основной курс не сдвинут |
| T07 | SessionPlan/Planner, deterministic seed, finite repair cap | T01–T04 | Нет бесконечной сессии, пустой план корректно завершён, 5/10/15 |
| T08 | Today UI + результат | T07 | Начало за один клик; exit/continue, честный feedback |
| T09 | Checkpoint + safe persistence | T07 | После перезапуска курсор и результаты восстановлены, без double commit |
| T10 | SkillItem/Variant + content index | T07 | Stable links, 2 context variants для ключевых skills |
| T11 | Profile v2 migration | T10 | Fixture v1, missing IDs, rollback, повторная миграция |
| T12 | ReviewPolicy + adaptation | T10–T11 | Assisted не повышает stage; context transfer и delay учитываются отдельно |
| T13 | Typed/recognition/assembly/listening evaluators | T05,T10 | Evidence разделена по режимам; ambiguous → self-check |
| T14 | Mission runner + graph validation | T10,T13 | 3–6 узлов, fallback, bounded branches, достижим финал |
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
