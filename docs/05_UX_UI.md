# 05. UX/UI — спокойно, понятно, без лишнего

## Навигация

Четыре основных раздела: Сегодня, Практика, Мои слова, Прогресс. Настройки — отдельная иконка. Каталог тем, уровни, лестницы и специальные треки находятся в Практике. На текущей главной поверхности карточка Today расположена над доступным каталогом тем и ручными занятиями; у Today одна главная кнопка. Не создавать новую сцену для каждой карточки; сохранить UI Toolkit и текущий App scene.

| Экран | Основное действие | Дополнительное |
|---|---|---|
| Сегодня | Начать 10 мин / продолжить | Цель маршрута, состав конечного плана, бюджет 5/10/15 мин; таймер не ограничивает ответ |
| План занятия | Начать или пропустить вступление | Что сегодня: повторы / новое / миссия |
| Упражнение | Ответить / послушать | Подсказка, пропустить, выйти |
| Миссия | Ответить NPC | Образец, повтор аудио, self-check |
| Результат | Завершить | Темы и шаги, только подтверждённые can-do, один совет; новый конечный план ещё на 5 минут |
| Практика | Открыть выбранный маршрут | Повторить, уроки, истории, speaking, work |
| Мои слова | Найти / добавить фразу | Произношение, контекст, любимое, повторить |
| Прогресс | Посмотреть освоенные навыки | Сравнить с предыдущей неделей, слабые места |
| Настройки | Сохранить предпочтения | Язык интерфейса, тема, аудио, приватность, экспорт |

## Story Reader

Stories live in Practice as a browsable library. Only `reviewed`, `native` or `trialled` stories are listed; `validated` means structural checks passed, not editorial approval. Each card shows its title, intended level and reading status; the reader restores an unfinished story at its saved episode, while a completed story opens from the beginning for rereading. Show episode text in a scrollable region, optional Russian glosses and an audio control only when audio is authored and available. Optional decision choices are never graded, and the primary Continue action remains available without selecting one; the learner can move back, continue, leave for the library and reread at any time. Save episode position and completion locally, separately from learning progress; never show mastery, a score or a mandatory quiz.

## Personal Vocabulary

My Words supports search across the English phrase, meaning, example, and note; add, edit, and favorite actions. Adding from the catalog or current exercise prefills only the known term and meaning, which the learner can edit; entries with the same term but different meanings remain separate. Examples and notes are optional, and pronunciation appears only when a provider is available. Each entry has a manual “Review” action in the shared exercise UI; it does not start a separate trainer and returns to the list when finished.

Deletion requires explicit confirmation and removes the entry by stable ID without changing the bundled catalog, skills, or learning progress. An unknown or damaged save remains untouched and makes the section read-only; a failed write can be retried without reapplying the mutation.

Personal entries may appear in a finite Today/ReviewOnly plan as identified personal-vocabulary steps. Recall uses only the learner-entered term/meaning and any available example/note; an unlisted answer goes to neutral self-check and does not create an attempt. A personal response does not confirm can-do or Transfer, and editing/deleting an entry never changes bundled content.

The My Words screen offers export to a read-only, versioned JSON field with an explicit copy action, and import from pasted JSON. Import first shows a preview of the merge and replace outcomes, including duplicate senses, retained context variants, ID remapping and entries removed by replacement. Merge and replace are separate confirmation actions; both create and verify a local backup before saving. The screen states that transfer stays on-device, does not include learning progress, and is not cloud sync. Invalid data, a stale preview or a blocked dictionary keeps the active entries unchanged and explains that no import was applied.

## Wireframes (логические, не проверенные скриншоты)

```text
┌───────────────────────────────────────────────────┐
│ English Everyday       Сегодня  Практика  Слова ⚙ │
│                                                   │
│ Добро пожаловать                                 │
│ Сегодня: рассказать о ходе работы                 │
│ [5 минут · лёгкий день] [10 минут ✓] [15 минут]   │
│                                                   │
│ План: N шагов · N повторов · N новых целей        │
│               [ Начать занятие ]                  │
│                                                   │
│ Каталог тем и ручная практика доступны ниже       │
└───────────────────────────────────────────────────┘
```

```text
┌───────────────────────────────────────────────────┐
│ ← Выйти / сохранить             Шаг 4 из 8         │
│ Миссия · Daily meeting                            │
│ Alex: Have you tested the build yet?    [▶]       │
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

After the placement guide, the learner can open optional diagnostics: a separate independent-writing field with an example-comparison button, a speaking self-report, and a listening control only when a designated recording exists. Unavailable audio shows a clear skip state, never blocks continuation, and never credits listening. The result states that the default Today plan may begin below the suggested band when higher-level units are draft; “Choose a level manually” returns to the home screen and scrolls to the authored level tabs, where the learner can select any level. “Skip probes” returns to the result. Diagnostics do not save typed responses or present speaking as an assessed skill.

## Визуальная система

Сохранить пять тем. Один нейтральный фон, карточки и один accent на тему; семантические цвета дополнить иконкой/текстом. Не использовать яркий красный на весь экран при ошибке. Шрифтовая иерархия: заголовок 24–30, основной текст 16–20, английская реплика 20–26 logical px; фактически проверять масштаб DPI и PanelSettings. Достаточные зоны касания, контраст, читаемые английские апострофы и кириллица. Анимации 120–220 мс по желанию, без задержки ввода. Кнопки disabled имеют объяснение причины, не просто исчезают.

## Правила взаимодействия

- Не требовать подтверждения каждого правильного ответа, но давать время прочитать feedback; Enter проверяет, следующий Enter продолжает, не отправляет дважды. Esc открывает безопасный выход, pending сохраняется/может быть повторён.
- Одна основная кнопка на экране. Не показывать все статистики и фильтры одновременно. Для ввода фразы поддержать вставку, удаление, обычный апостроф, клавиатуру.
- Аудио: Play/Pause или Stop, повтор, естественная и медленная модель при наличии. Транскрипт открывается по кнопке и помечается как канал чтения; его просмотр до ответа считается assisted и не подтверждает аудирование. Если звук отсутствует, пользователь может прочитать текст или пропустить аудио и завершить занятие.
- Подсказка появляется ступенчато: смысл → первое слово → банк слов → точная модель ответа. Подсказки безлимитны и без штрафа; текущий ответ заранее помечается assisted, даже если пользователь закрыл подсказку.
- Результат typed recall: принимать только нормализованный authored alternative; возможную опечатку показывать как предложение сравнить с примером без красного креста и без recall/mastery. Неизвестный ответ в диалоге показывать как self-check, не меняя учебный профиль. Для явно mapped v2 pilot можно предложить отдельное необязательное действие «Сохранить отметку о самопроверке»; показывать подтверждение только после записи, не как оценку ответа. `SelfReported` не меняет mastery или расписание.
- После ручного микроурока пользователь может оценить сложность: это настройка предпочтения, а не учебное evidence. «Легко» предлагает typed cold recall последней уже записанной карточки; только независимый правильный ответ добавляет recall. «Сложно» может предложить соседний уровень после повторной оценки, но маршрут меняется только по выбору пользователя. «Пропустить тему» возвращает из ручной практики в каталог без записи текущего упражнения.
- Бюджет Today ограничивает активное время занятия, но не время на ответ. После сохранения ответа или пропуска текущего шага показать предложение остановиться; продолжение открывает следующий шаг, выход сохраняет возможность возобновить план.
- Результат: показать темы и шаги конечного плана, can-do только при подтверждённом независимом typed recall и один нейтральный совет. Завершение или пропуски не являются mastery; пользователь может завершить занятие или запустить новый 5-минутный план.
- Прерывание: подтверждение не требуется, если запись успешна; предложить «Продолжить с шага N». При ошибке сохранения сохранить pending и понятное сообщение, не сбрасывать сессию; повторяет только запись. При закрытии ОС восстановить последний сохранённый checkpoint, незаписанный ответ не засчитывать. Несовместимую версию плана или недоступный шаг не применять: показать предупреждение, сохранить профиль и предложить явно отказаться от старого плана; после успешной записи отказа запустить новый Today. Если отказ не записался, оставить исходное сохранение и дать повторить.

Экран миссии — встроенная часть Today/ReviewOnly-плана: показывает русскую цель и роль, повторяет NPC-роль у каждой английской реплики, хранит прокручиваемую историю authored реплик и даёт текстовый ответ, подсказку и пропуск. История не сохраняет свободный текст пользователя: известный ответ отображает совпавший authored пример, неизвестный — нейтральную отметку self-check, пропуск — явную отметку. Только точный ответ после нормализации выбирает intent-переход; неизвестная фраза получает authored alternatives и следует по fallback без красного неправильного состояния. Показ подсказки помечает этот ответ assisted до отправки. Озвучка NPC доступна только при наличии speech provider; её отсутствие/ошибка оставляет текст, ответ, пропуск и выход доступными.

У миссии отдельный итог Completed/Exited без can-do или утверждения mastery. Ответ/skip/exit сохраняются до показа следующего состояния; при ошибке остаётся повтор записи того же checkpoint. Кнопка закрытия результата очищает checkpoint в обоих profile slots только после успешной записи; если очистка не удалась, результат и повтор остаются доступны.

## Состояния

Loading, Ready, Empty, Answered, Saving, SaveError, Paused, Completed, AudioUnavailable, MicDenied, ContentUnavailable. Для каждого есть текст и понятное действие. Пустой личный словарь предлагает добавить одну фразу. После длинного перерыва — лёгкий план на 5 минут. Разрешения микрофона запрашивать только при первом Record, без принуждения. Не хранить запись без явного действия пользователя.

## Проверка интерфейса

Проверить реальный desktop 1280×720 / 1920×1080 и масштаб 125–150%; если нужен телефон — портрет и touch. Все реплики вмещаются либо прокручиваются без потери главной кнопки. Упражнения доступны клавиатурой, focus возвращается в поле. Длинная русская локализация не ломает layout. Не создавать кастомные контролы без конкретной необходимости.
