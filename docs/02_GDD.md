# 02. GDD — English Everyday

## Видение

A personal learning app that helps adults use English in everyday life. It is not an exam, school textbook or points competition. The promise is a useful 5–15-minute session, not a guaranteed proficiency level. The core course path is A1–B2; the current MVP is a limited pilot, not a complete course. A0 is internal preparatory material, and C1 is an optional extension. Never promise a level within a fixed number of days.

### Принципы

1. Пользователь понимает, зачем ему фраза, до начала упражнения.
2. Большая часть материала знакома, новых целей немного. Нет таймера на ответ, наказания за ошибку, жизней, ежедневных обязательств.
3. Научить понимать смысл, выразить мысль, сделать это снова в другом контексте.
4. Сначала общая речь, затем прикладной английский разработчика. Не заменять весь курс технической терминологией.
5. Обычная версия полностью работает без обязательной сети; дополнительные сервисы подключаются по желанию.

## Основной цикл

Домой → «Сегодня» (персональный план) → восстановление 2–4 знакомых целей → короткая модель нового языка → несколько разнородных упражнений → ситуация с целью → результат → сохранение и свободное завершение. Занятие конечно, пауза и возврат доступны всегда. Смешанный Today-план на 5/10/15 минут содержит не более 5/10/15 шагов соответственно; если в срезе профиля есть оба типа, он включает due-повторы и новые упражнения. Порядок выбирается детерминированно по seed, а в план попадают только упражнения со стабильными ID из доступного каталога. Это верхняя граница плана, не обещание длительности ответа: бюджет занятия учитывает только активное время по монотонным часам и останавливается при паузе приложения; календарные сроки повторения используют UTC независимо от активного времени. Не нужно проходить всю просроченную очередь.

| Режим | Состав, стартовая настройка | Цель |
|---|---|---|
| 5 минут | 2 повтора, 1 модель, 2 коротких действия, необязательный мини-диалог | Даже в плохой день есть смысл открыть |
| 10 минут (по умолчанию) | 3 повтора, 1–2 новые цели, 2–3 действия, миссия из 3–4 реплик | Основной цикл |
| 15 минут | 4–5 повторов, 2–3 новые цели, понимание истории/записи, миссия и перенос | Больше полноценной речи |
| Повторить | 5–8 приоритетных целей, новые не добавлять | Самостоятельное обслуживание памяти |
| Свободный | Любой урок/тема/слово, явно конечная порция | Выбор без вмешательства курса |

Это ориентиры, не гарантированное время: длинная реплика оценивается по большей длительности; если бюджет закончился, закончить текущий шаг и предложить выход.

Словарь запускает одну выбранную карточку за раз. После ответа или выхода пользователь возвращается к тому же списку с сохранёнными фильтрами; словарная практика не продвигает маршрут курса, не меняет его курсор или `lastUnit` и не подтверждает цель урока.

## Механики

| Механика | Что делает пользователь | Награда / учебная ценность | Этап |
|---|---|---|---|
| Контекстная карточка | Слышит/читает короткую реплику, понимает значение | Первое знакомство, не тест | MVP |
| Выбор смысла | Сопоставляет фразу с намерением, выбирает реакцию | Понимание | MVP |
| Конструктор | Собирает выражение, исправляет один порядок слов | Опора перед самостоятельным вводом | MVP (переиспользовать) |
| Активное воспроизведение | Пишет нужную реплику без вариантов | Вспоминание формы и смысла | MVP |
| Исправь фразу | Выбирает и правит одну ошибку | Осознаёт причину | v1 |
| Миссия | Достигает цели в сценарном разговоре из нескольких реплик | Английский как средство действия | MVP |
| Голосовое | Слушает, определяет главное и выполняет действие | Понимание речи | MVP |
| Скажи по-своему | Говорит, пишет или записывает; сверяется с образцом | Производство речи без ложной оценки произношения | v1 |
| Истории | Читает/слушает 100–200 слов на B1, принимает решение | Интерес и понятный вход | v1 |
| Личный словарь | Добавляет фразу из своей жизни и контекст | Персональная значимость | v1 |
| Реальная задача | Пишет рабочее сообщение, резюмирует тикет, готовит ответ | Перенос | v1 |
| Shadowing | Слушает короткий отрывок и повторяет с небольшим отставанием | Ритм и беглость, self-check | v1 |
| AI собеседник | Необязательный открытый разговор с подсказками | Свободная практика, без обязательного API | v2 optional |

### Опора после ошибки

После ошибки сохранять подходящую опору упражнения: выбор, конструктор или сопоставление. Не переключать пользователя на ввод только потому, что карточка уже предъявлялась. Правильный ответ без подсказки в опорном формате переводит следующее предъявление к самостоятельному recall; ошибка или assisted answer не продвигают формат.

### Assisted answers and review timing

An answer completed with a hint or model never increases the independent stage, successes, recalls, or delayed recalls, and never changes the ordinary review date. Schedule a separate repair for the following day; it becomes reviewable on that date even when the ordinary review is later. A failed answer resets the stage and becomes eligible for repair after two other actions when available, rather than entering an immediate retry loop. Only an independent success on or after the ordinary due date advances the stage using the 1/3/7/14/30-day intervals.

### Доступность аудио

Локальные записи доступны без сети; интерфейс различает отсутствие записи, успешный запуск воспроизведения и сбой сетевой озвучки. Debug-only TTS не является условием обычного занятия или релиза: если звук недоступен, это явно сообщается, а ответ и сохранение остаются доступными. Пользователь может пропустить звук или открыть расшифровку; открытая до ответа расшифровка помечается отдельным каналом чтения и делает ответ assisted, а не доказательством аудирования.

### Проверка введённого ответа

Текстовый ответ сравнивается только с явно заданными для упражнения вариантами. Для сопоставления нормализуются Unicode Form C, регистр, последовательности пробелов и прямой/типографский апостроф; конечные `.`, `!` и `?` не влияют на текстовое сравнение. Слова и внутренняя пунктуация, отрицания, числа и грамматические формы остаются значимыми: не исправлять ответы нечётким сравнением. Contractions и парафразы принимаются только тогда, когда явно перечислены как варианты ответа.

## Миссии

Каждая имеет цель, роль, короткую вводную, 3–6 узлов диалога, 1–2 языковые цели, допустимые намерения, подсказки, реакции и 1 перенос после миссии. При неверном ответе собеседник может уточнить, а не обрывать диалог. Ветвление ограничено: 2–3 намерения, ветки сходятся; максимум 6 реплик NPC. Никаких бесконечных деревьев.

Пример: «Перенести встречу» — коллега предлагает 10:00, пользователь просит после обеда, коллега уточняет 14:00, пользователь подтверждает. Допустимы `Could we move it to the afternoon?`, `Can we reschedule for this afternoon?`, а при свободном ответе неизвестный вариант получает self-check, не красный крест. Перенос: через несколько дней нужно перенести звонок врачу, а не встречу.

### Мир и интерес

Не нужен 3D-мир. Небольшой набор повторяющихся героев, чат, иллюстрация по желанию, 4–6 эпизодов на историю. Например: Alex (коллега), Maya (друг), Sam (сосед), Robin (собеседник на интервью). Персонажи не привязаны к изучению новых слов, не блокируются прогрессом. Сюжетный набор: странный звонок, потерянная посылка, загадочный файл, поездка, неожиданный баг, интервью, знакомство с новым соседом. Отдельный режим свободного чтения/прослушивания без обязательных вопросов.

## Прогресс и возвращение

Показывать не XP, а «сегодня ты потренировал…», «самостоятельно вспомнил…», «через неделю смог снова…». Карта навыков: понимать / выражать / использовать в ситуации. Небольшие отметки за завершённые истории, необязательная недельная цель минут, без обнуления достижений при пропуске. Никаких рейтингов, валют, сундуков, анимаций на каждое нажатие. Если пропущено 14 дней — предложить лёгкое возвращение, не показывать огромный долг на главной.

### Lesson completion and can-do evidence

Completing the planned attempts in a micro-lesson is not mastery. Show its authored can-do only after the final new card is answered correctly through unassisted typed recall; incorrect, assisted and guided answers may finish the attempts but must not claim the can-do. Session summaries include only confirmed can-do statements. Keep the existing completion card and return option available after the answer is saved.

## Персонализация

Цель по умолчанию: повседневный английский + рабочая коммуникация. Рекомендовать 70% general, 30% work/tech по недельному набору, а не строгая квота каждого урока. Переключатель «больше разговоров / работы / понимания речи». Режим лёгкого дня, кнопка «мне это уже знакомо», «сложно», «не хочу эту тему». Никаких длинных настроек до первого занятия.

## Scope

MVP: один маршрут A2/B1, 12 микроуроков, 6 миссий, 60–90 целевых единиц (включая выражения и грамматику), 2–3 разных контекста на ключевой навык, аудио на listening/модели, 3 режима времени, миграция, проверка в обычной сборке. Использовать старый контент, если прошёл аудит. V1: 24–36 уроков, 12–18 миссий, 150–250 единиц, истории и личный словарь, расширение B1/B2. Цифры — лимит для первого работающего среза, не полнота CEFR. Не делать многопользовательский режим, облако, магазин, игровые локации, кастомные аватары, полноценную ML-модель оценки акцента, генерацию уроков на лету. V2 только после личного использования.

## Full A1–B2 course completion gate

The full course means the complete, reviewed core route for the project's stated adult everyday and work communication scope across A1, A2, B1 and B2. It does not mean coverage of every CEFR descriptor, official CEFR certification, A0 preparation, or optional C1. A lesson/exercise count is not a completion criterion; set production quantities only after the outcome map and gap analysis are approved.

Mark the course content-complete only when every gate below has recorded evidence:

1. **Outcome map:** An approved coverage matrix lists the intended can-do outcomes for each of A1, A2, B1 and B2, links each outcome to relevant CEFR descriptors, and records its sequence, prerequisites, practical context and required skill channels. Every in-scope outcome is taught and assessed; excluded descriptor areas are named rather than implied to be covered.
2. **Balanced skill coverage:** The matrix and authored content provide level-appropriate reading, listening, writing, spoken production and interaction where relevant to the outcome. Listening and speaking have their own content and validation. Reading a transcript is not listening evidence; recognition choices are not independent production or speaking evidence. Do not claim a skill for which the course has no validated activity.
3. **Practice and transfer:** Every core outcome has authored practice that can produce independent evidence in its appropriate channel and a later opportunity to use it in a different context. Delayed recall and transfer are tracked separately from recognition and assisted answers; mastery claims follow the evidence rules in `03_LEARNING_DESIGN.md`.
4. **Editorial approval:** Every learner-facing unit and exercise has a traceable review by an English-proficient reviewer (identity and date recorded) for natural English, level fit, accurate Russian explanation, unambiguous prompts, valid alternative answers, appropriate neutral adult context and meaningful feedback. All released content is `reviewed` or `trialled`; no `draft` content is available in the course route. Native-speaker review is not assumed and may be claimed only when evidenced. Content validation passes.
5. **Media and provenance:** Every required listening item has a matching, manually checked recording and transcript, with source, voice and redistribution terms recorded in `ASSETS.md`. Missing optional audio has an honest fallback; an unavailable recording never counts as completed listening practice. Required course content does not depend on an unverified network speech endpoint.
6. **Learner trial:** A real-user pilot has exercised representative material and complete sessions at each of the four levels, including the applicable skill channels. Findings, corrections and unresolved limitations are recorded; no known critical content or learning-flow issue remains. Do not invent trial or reviewer evidence.

This is a course-content gate, not a release gate. Release readiness additionally requires the applicable Unity build, save/persistence, offline, UI and platform checks recorded in `07_ROADMAP.md` and `VALIDATION.md`. Unit and exercise totals may be reported as inventory, but cannot substitute for any gate above.

## Успех продукта

Через 2–4 недели реального использования проверить: хочется ли открыть приложение без напоминаний; сколько сессий закончены без усталости; удаётся ли вспомнить выражение в новом контексте через 7+ дней; сколько ошибок проверки оказалось ложными; сколько раз мешала недоступная озвучка. Цель — улучшать навык, не максимизировать время в приложении.
