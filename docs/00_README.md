# RD_LearnEnglish — проект развития v2

Дата: 8 декабря 2026. Рабочее название продукта: English Everyday. Проект остаётся RD_LearnEnglish.

## Как пользоваться комплектом

1. `01_AUDIT.md` — фактический аудит текущего Runtime, риски и порядок исправлений.
2. `02_GDD.md` — продуктовая концепция, сценарии, игровые механики и границы проекта.
3. `03_LEARNING_DESIGN.md` — методика, программа обучения, адаптация, оценивание и повторения.
4. `04_CONTENT_SPEC.md` — спецификация контента, примеры уроков и миссий, шаблон производства.
5. `05_UX_UI.md` — экраны, навигация, состояния и обратная связь.
6. `06_TECH_DESIGN.md` — архитектура, контракты, данные, сохранения, миграция, аудио, тестирование.
7. `07_ROADMAP.md` — последовательный backlog, критерии готовности и рамки объёма.
8. `08_CODEX_FIRST_TASK.md` — первая ограниченная задача для агента. Передать вместе с аудитом.
9. `09_FULL_BACKLOG.md` — the active task queue with acceptance criteria, T00–T28 links, and a Codex template. IDs LE-001–LE-118 remain stable; completed tasks are removed from the active queue. LE-003 remains blocked; LE-009 is the next unblocked task.
10. `VALIDATION.md` — dated evidence from actual checks, including failures, unrun checks, and environment limits.
11. `ASSETS.md` — source, attribution, license, and provenance records for project content and media.
12. `LE-004_CONTENT_INVENTORY.md` — the dated static content inventory and its review limitations.

Keep these documents under the repository's `docs/` directory. They are proposals, not descriptions of implemented features. The initial audit used `project-code-dump-001.txt`, which contains Runtime only and omits the rest of the project. The full repository contains Curriculum/VocabularyReference/UIStrings, scenes, packages, audio, tests, and UI Toolkit assets; see the verified inventory in `01_AUDIT.md`. Actual test/build results and checks that remain unrun are recorded in `VALIDATION.md`; file presence does not establish content quality, audible playback, or license compliance.

## Главное решение

Сохранить существующие UI Toolkit, RD.Save, RD.Audio, RD.Localization, RD.SceneFlow и структуру сборок. Не создавать новый проект и не заменять рабочие модули по эстетическим причинам. Вместо бесконечной очереди упражнений сделать конечное персональное занятие и повторение по языковым навыкам. Основная аудитория — один взрослый пользователь с техническим английским около B1 (предварительное самоописание, не результат теста); основной маршрут A2–B2 с возможностью заполнить пробелы A0/A1. C1 — отдельное расширение. Offline-first; desktop прежде всего, затем проверить Android, если нужен. Без сервера, платных API, обязательной регистрации или облачной синхронизации в базовой версии. Это выбранные проектные допущения, а не обязательные требования пользователя.

## Источники методики (внешние, не из дампа)

- Council of Europe, CEFR: https://www.coe.int/en/web/portfolio/the-common-european-framework-of-reference-for-languages-learning-teaching-assessment-cefr- — функциональные цели и отдельные виды языковой деятельности; приложение не сертифицирует CEFR.
- Paul Nation, Best Practice in Vocabulary Teaching and Learning: https://www.cambridge.org/core/books/abs/methodology-in-language-teaching/best-practice-in-vocabulary-teaching-and-learning/DB2CDA1901F8974EA424E745D05AA505 — баланс понятного входа, самостоятельного выхода, фокусированной практики и беглости.
- Rice & Tokowicz, A Review of Laboratory Studies of Adult Second Language Vocabulary Training: https://www.cambridge.org/core/journals/studies-in-second-language-acquisition/article/abs/review-of-laboratory-studies-of-adult-second-language-vocabulary-training/18F0A5D1FFC829CE05931B2EEE83124A — интервалы, извлечение из памяти и связь формы со смыслом.

Числа в правилах планирования, интервалы, пороги освоения и размеры контента — стартовые инженерные гипотезы; корректировать по реальному личному использованию.
