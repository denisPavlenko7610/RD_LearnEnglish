# 05. UX/UI — спокойно, понятно, без лишнего

## Навигация

The three main navigation sections are Today, Practice, and Progress. A left side rail exposes three navigation tabs (the rail keeps Settings at its bottom and hides the tabs during a lesson): Today and Practice switch between separate areas of the home screen, while Progress opens its own screen. My Words is an optional utility opened from Practice, not a main navigation section; the core learning flow never requires adding or importing personal entries. Today keeps starting or continuing a lesson in view; the route goal, plan composition, time budget, and progress summary are behind the “План и прогресс” button. The topic catalog, levels, ladders, filters, and special tracks appear only in Practice. Settings remains a separate icon; navigation must not interrupt an active response or unsaved input. Settings offers focus and color themes; audio buttons stay beside exercises and appear only when a provider is available. There is no language switch while Russian is the only UI resource. Do not create a scene for each card; keep UI Toolkit and the current App scene.

| Экран | Основное действие | Дополнительное |
|---|---|---|
| Сегодня | Start / continue a lesson | Route goal, plan composition, 5/10/15-minute or unlimited budget, and progress summary under “План и прогресс”; the timer never limits an answer |
| План занятия | Начать или пропустить вступление | Что сегодня: повторы / новое / миссия |
| Упражнение | Ответить / послушать | Подсказка, пропустить, выйти |
| Миссия | Ответить NPC | Образец, повтор аудио, self-check |
| Результат | Завершить | Темы и шаги, только подтверждённые can-do, один совет; новый конечный план ещё на 5 минут |
| Практика | Browse topics or start manual practice | Catalog, levels, filters, review, lessons, stories, speaking, work; optional personal vocabulary |
| Прогресс | Посмотреть статус навыков и недельный обзор | Отложенное воспроизведение, перенос и необходимость повтора показаны отдельно; цель минут необязательна |
| Настройки | Выбрать фокус практики | General/work/listening/speaking; цветовая тема; optional Android-only daily-word toggle. Фокус мягко меняет порядок новых элементов Today, без строгой недельной квоты и без изменения сохранённого маршрута |

On Android, Settings offers an off-by-default “слово дня” toggle and explains that it schedules a local notification for 12:00 device-local time. Enabling it is the only point that requests Android notification permission; permission denial keeps the toggle manageable and learning usable, and the UI directs the learner to system settings if notifications are blocked. Disabling the toggle cancels this feature's pending notifications. Each notification contains one English headword or phrasal verb, its IPA transcription and Russian meaning; the level is the last saved route unit (A0 uses the A1 list), not an overall proficiency estimate. The setting is absent on other platforms.

Settings displays the picture catalog's source and a collapsible section with the full graphics license and copyright notice.

## Progress

The Progress screen lists skills from the authored skill catalog dynamically, with each skill's theme, intended level, and title. Show its derived knowledge status and recorded practice channels separately; present delayed recall, successful use in a distinct authored context, and `NeedsRefresh` as independent facts. A due flag never removes or downgrades an earned status.

Channel counts describe recorded practice, not proficiency: Choice, Matching, Assembly, Reading, assistance, and self-report do not establish independent recall or transfer. Label self-report as a learner reflection, never as assessed speaking. Only the evidence policy may produce `Applied`; historical recall alone and choice must not imply it. Keep the list scrollable and data-driven, without XP, rankings, or fixed ladder rows. With no skill evidence, catalog skills remain visible as `New`.

Above the weekly review, a course card shows course card tiers (practised, recalled independently, recalled after a delay) as “X of Y” with a stacked bar and a plain legend, plus started and fully recalled topic counts. Below it, authored rows break the same tiers down by intended content level (Start/A0–C1) and by theme. The skill catalog list follows under its own heading together with its four skill counters. Home shows the same course bar, the three card counts, the due-review count and the current route topic with its recalled count. The lesson header shows the current topic's recalled count, and lesson, plan and closing result cards show the changes since the session was opened. Personal vocabulary practice shows none of these course counts.

Add a weekly review card above the skill list with active practice minutes, an optional goal selector (off by default), completion marks for stories, and a neutral four-strand activity balance: input, output, language focus and fluency. Use the UTC Monday-start week; changing or missing a goal never blocks practice, clears history, creates a streak, or presents a penalty. Strand time describes the visible activity format only; do not label typed dialogue or self-report as assessed speaking or mastery. Preserve completed-story marks independently from skill evidence.

## Story Reader

Stories live in Practice as a browsable library. All structurally validated non-draft stories are listed; editorial or native-speaker review is not required for publication. Optional `reviewed`, `native` and `trialled` labels report evidence only when it exists. Each card shows its title, intended level and reading status; the reader restores an unfinished story at its saved episode, while a completed story opens from the beginning for rereading. Show episode text in a scrollable region, optional Russian glosses and an audio control only when audio is authored and available. Optional decision choices are never graded, and the primary Continue action remains available without selecting one; the learner can move back, continue, leave for the library and reread at any time. Save episode position and completion locally, separately from learning progress; never show mastery, a score or a mandatory quiz.

## Dictionary

Practice opens Words in Pictures in the Dictionary. The picture view shows a single card with an illustration, English term and Russian gloss, with Previous and Next actions, a bilingual search and the existing topic filter. Add opens the My Words form with the term and gloss filled in. Returning from the form restores the visible card and filters. Browsing changes no learning progress.

## Personal Vocabulary

My Words is an optional Practice utility; learners can ignore it without setup or import. It supports search across the English phrase, meaning, example, and note; add, edit, and favorite actions. Adding from the catalog or current exercise prefills only the known term and meaning, which the learner can edit; entries with the same term but different meanings remain separate. Examples and notes are optional. The Listen button appears next to English terms in the Dictionary and My Words when an installed offline English voice is available. A new request interrupts the current pronunciation. Leaving the list or pausing the app stops playback. Each entry has a manual “Review” action in the shared exercise UI; it does not start a separate trainer and returns to the list when finished.

Deletion requires explicit confirmation and removes the entry by stable ID without changing the bundled catalog, skills, or learning progress. An unknown or damaged save remains untouched and makes the section read-only; a failed write can be retried without reapplying the mutation.

Personal entries may appear in a finite Today/ReviewOnly plan as identified personal-vocabulary steps. Recall uses only the learner-entered term/meaning and any available example/note; an unlisted answer goes to neutral self-check and does not create an attempt. A personal response does not confirm can-do or Transfer, and editing/deleting an entry never changes bundled content.

When a learner chooses to use My Words, the screen offers export to a read-only, versioned JSON field with an explicit copy action, and import from pasted JSON. Import first shows a preview of the merge and replace outcomes, including duplicate senses, retained context variants, ID remapping and entries removed by replacement. Merge and replace are separate confirmation actions; both create and verify a local backup before saving. The screen states that transfer stays on-device, does not include learning progress, and is not cloud sync. Invalid data, a stale preview or a blocked dictionary keeps the active entries unchanged and explains that no import was applied.

## Wireframes (логические, не проверенные скриншоты)

```text
┌───────────────────────────────────────────────────┐
│ English Everyday  Сегодня · Практика · Прогресс · ⚙   │
│                                                   │
│ Добро пожаловать                                 │
│ Сегодня: рассказать о ходе работы                 │
│               [ Начать занятие ]                  │
│                                                   │
│                 [ План и прогресс ]               │
└───────────────────────────────────────────────────┘
```

```text
┌───────────────────────────────────────────────────┐
│ ← Выйти / сохранить             Шаг 4 из 8         │
│ Миссия · Daily meeting                            │
│ Alex: Have you tested the build yet?                │
│ [Обычный темп] [Медленно] · Повторяйте без спешки │
│ Запись [Записать себя] [Послушать себя]            │
│ [Слушать медленно] [Удалить запись]                │
│ Самопроверка без оценки произношения               │
│                                                   │
│ Сообщи, что ещё не проверял сборку.                │
│ [ I haven't tested the build yet.              ]  │
│ [Подсказка] [Пропустить]             [Проверить]  │
│                                                   │
│ ✓ Подходит.                                        │
│ Yet — пока ещё; полезно в отрицаниях.             │
│                                      [Дальше]     │
└───────────────────────────────────────────────────┘
```

After the placement guide, the learner can open optional diagnostics: a separate independent-writing field with an example-comparison button, a speaking self-report, and a listening control only when a designated recording exists. Unavailable audio shows a clear skip state, never blocks continuation, and never credits listening. The result states that the default Today plan may begin below the suggested band when higher-level units are draft; “Choose a level manually” opens Practice and scrolls to the authored level tabs, where the learner can select any level. “Skip probes” returns to the result. Diagnostics do not save typed responses or present speaking as an assessed skill.

## Layout and devices

Practice has two steps in one screen: the catalog (track filters, subject cards and the utility links below them) and the chosen topic (level tabs, preview, start, pager and ladder) with “К темам” back to the catalog. In a lesson, Continue, save status and save retry stay in a bottom dock outside the scrolling exercise; a plan session shows a step progress bar. Progress keeps the course card and weekly review visible and folds the level and theme breakdown into one collapsed section. The pilot notice and tagline live in Settings.

On a touch device the panel uses a 960×540 reference resolution and at least 56px buttons. Widths below 1100 panel units use the compact rail, heights below 600 the short spacing. The device safe area is applied as padding of the panel root. Physical touch sizes and safe areas are not yet verified on a device.

## Визуальная система

Сохранить пять тем. Один нейтральный фон, карточки и один accent на тему; семантические цвета дополнить иконкой/текстом. Не использовать яркий красный на весь экран при ошибке. Шрифтовая иерархия: заголовок 24–30, основной текст 16–20, английская реплика 20–26 logical px; фактически проверять масштаб DPI и PanelSettings. Достаточные зоны касания, контраст, читаемые английские апострофы и кириллица. Анимации 120–220 мс по желанию, без задержки ввода. Кнопки disabled имеют объяснение причины, не просто исчезают.

## Правила взаимодействия

- Не требовать подтверждения каждого правильного ответа, но давать время прочитать feedback; Enter проверяет, следующий Enter продолжает, не отправляет дважды. Esc в активном занятии открывает подтверждение выхода с действиями «Остаться» и «Выйти»; Escape закрывает подтверждение, а выход недоступен при pending-save. Фокус должен переходить к активному ответу или следующему доступному действию и оставаться в видимой области прокручиваемого экрана.
- Одна основная кнопка на экране. Не показывать все статистики и фильтры одновременно. Для ввода фразы поддержать вставку, удаление, обычный апостроф, клавиатуру.
- Аудио: Play/Pause или Stop, повтор, естественная и медленная модель при наличии. Транскрипт открывается по кнопке и помечается как канал чтения; его просмотр до ответа считается assisted и не подтверждает аудирование. Если звук отсутствует, пользователь может прочитать текст или пропустить аудио и завершить занятие.
- Подсказка появляется ступенчато: смысл → первое слово → банк слов → точная модель ответа. Подсказки безлимитны и без штрафа; текущий ответ заранее помечается assisted, даже если пользователь закрыл подсказку.
- Результат typed recall: принимать только нормализованный authored alternative; возможную опечатку показывать как предложение сравнить с примером без красного креста и без recall/mastery. Неизвестный ответ в диалоге или реальной задаче показывать как self-check с authored model examples, не меняя учебный профиль и не оценивая грамматику. Для явно mapped v2 pilot можно предложить отдельное необязательное действие «Сохранить отметку о самопроверке»; показывать подтверждение только после записи, не как оценку ответа. `SelfReported` не меняет mastery или расписание.
- После ручного микроурока пользователь может оценить сложность: это настройка предпочтения, а не учебное evidence. «Легко» предлагает typed cold recall последней уже записанной карточки; только независимый правильный ответ добавляет recall. «Сложно» может предложить соседний уровень после повторной оценки, но маршрут меняется только по выбору пользователя. «Пропустить тему» возвращает из ручной практики в каталог без записи текущего упражнения.
- Бюджет Today ограничивает активное время занятия, но не время на ответ. После сохранения ответа или пропуска текущего шага показать предложение остановиться; продолжение открывает следующий шаг, выход сохраняет возможность возобновить план.
- Результат: показать темы и шаги конечного плана, can-do только при подтверждённом независимом typed recall и один нейтральный совет. Завершение или пропуски не являются mastery; пользователь может завершить занятие или запустить новый 5-минутный план.
- Прерывание: подтверждение не требуется, если запись успешна; предложить «Продолжить с шага N». При ошибке сохранения сохранить pending и понятное сообщение, не сбрасывать сессию; повторяет только запись. При закрытии ОС восстановить последний сохранённый checkpoint, незаписанный ответ не засчитывать. Несовместимую версию плана или недоступный шаг не применять: показать предупреждение, сохранить профиль и предложить явно отказаться от старого плана; после успешной записи отказа запустить новый Today. Если отказ не записался, оставить исходное сохранение и дать повторить.

Экран миссии — встроенная часть Today/ReviewOnly-плана: показывает русскую цель и роль, повторяет NPC-роль у каждой английской реплики, хранит прокручиваемую историю authored реплик и даёт текстовый ответ, подсказку и пропуск. История не сохраняет свободный текст пользователя: известный ответ отображает совпавший authored пример, неизвестный — нейтральную отметку self-check, пропуск — явную отметку. Только точный ответ после нормализации выбирает intent-переход; неизвестная фраза получает authored alternatives и следует по fallback без красного неправильного состояния. Показ подсказки или примера ответа помечает текущий ответ assisted. Для текущей короткой реплики пользователь может нажать обычное или медленное воспроизведение при наличии speech provider и повторять её столько раз, сколько хочет; звуковая практика не имеет таймера-наказания. По желанию можно записать повтор и локально воспроизвести его в обычном или медленном темпе; запись можно удалить, она временная и предназначена только для самопроверки, без автоматической оценки, mastery или учебного evidence. По желанию пользователь также сначала формулирует ответ самостоятельно, затем раскрывает один authored пример и сравнивает его со своей временной записью. Без микрофона или озвучивания остаются доступны текстовый ответ, пример для чтения, пропуск и выход.

У миссии отдельный итог Completed/Exited без can-do или утверждения mastery. Ответ/skip/exit сохраняются до показа следующего состояния; при ошибке остаётся повтор записи того же checkpoint. Кнопка закрытия результата очищает checkpoint в обоих profile slots только после успешной записи; если очистка не удалась, результат и повтор остаются доступны.

## Состояния

Loading, Ready, Empty, Answered, Saving, SaveError, Paused, Completed, AudioUnavailable, MicDenied, ContentUnavailable. Для каждого есть текст и понятное действие. Пустой личный список сообщает, что он необязателен и его можно оставить пустым. После 14 полных дней без сохранённой оцениваемой попытки предложить 5 минут по умолчанию; остальные варианты и старт без лимита остаются доступны. Разрешения микрофона запрашивать только при первом Record, без принуждения. Не хранить запись без явного действия пользователя.

## Проверка интерфейса

Проверить реальный desktop 1280×720 / 1920×1080 и масштаб 125–150%; если нужен телефон — портрет и touch. Все реплики вмещаются либо прокручиваются без потери главной кнопки; действия подтверждения выхода переносятся на следующую строку при узкой ширине. Упражнения доступны клавиатурой, focus возвращается в поле или к следующему доступному действию, и focused control прокручивается в видимую область. Проверить контраст и длинные русские строки без обрезанных действий. Не создавать кастомные контролы без конкретной необходимости.
