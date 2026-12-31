# 02. GDD — English Everyday

## Видение

A personal learning app that helps adults use English in everyday life. It is not an exam, school textbook or points
competition. The promise is a useful 5–15-minute session, not a guaranteed proficiency level. The core course path is
A1–B2; the current MVP is a limited pilot, not a complete course. A0 is internal preparatory material, and C1 is an
optional extension. Never promise a level within a fixed number of days.

### Принципы

1. Пользователь понимает, зачем ему фраза, до начала упражнения.
2. Большая часть материала знакома, новых целей немного. Нет таймера на ответ, наказания за ошибку, жизней, ежедневных
   обязательств.
3. Научить понимать смысл, выразить мысль, сделать это снова в другом контексте.
4. Сначала общая речь, затем прикладной английский разработчика. Не заменять весь курс технической терминологией.
5. Обычная версия полностью работает без обязательной сети; дополнительные сервисы подключаются по желанию.

Transfer is separate evidence: a correct independent answer counts as transfer only when its non-empty authored
`contextId` has not already been recorded for that skill. A changed prompt or a legacy transfer flag without a stable
context ID does not establish a new context.

## Основной цикл

The first visit asks which level to learn. From zero starts at A0; another choice starts at the first available topic of
that level. Earlier levels count as passed on the route by learner choice and carry no answer, recall or mastery
evidence. The home action continues the next unfinished authored lesson in the current topic. After the last lesson it
moves forward in course order. A learner may skip the current topic and return to it from the course map. Review remains
optional. An existing saved session can still be resumed.

The daily mixed planner below describes compatible saved sessions. New home sessions follow the course route.

Домой → «Сегодня» (персональный план) → восстановление 2–4 знакомых целей → короткая модель нового языка → несколько
разнородных упражнений → ситуация с целью → результат → сохранение и свободное завершение. Занятие конечно, пауза и
возврат доступны всегда. Пользователь не выбирает длительность занятия: смешанный Today-план содержит не более 10 шагов
и вводит не более трёх новых целей; в текущем legacy-каталоге цель представлена unit, поэтому в одной цели могут быть
несколько шагов-упражнений. Today заполняет это число шагов, пока есть доступные карточки. Доля новых карточек зависит
от очереди due-повторов: обычно новых до половины плана, а когда очередь превышает утроенное число шагов — до двух
пятых. Темп курса важнее размера очереди: при ежедневных занятиях очередь может расти, просроченные повторы идут по
приоритету. Если повторов меньше, чем свободных мест, остаток занимают новые; если новых нет, повторы заполняют план.
Очистить весь долг приложение не требует и не показывает его как долг. Маршрутная тема — последняя сохранённая; когда в
ней не осталось неизученных карточек, Today переходит к следующей теме в порядке курса (по уровням A0–C1, внутри уровня
по авторскому порядку). Новые карточки берутся из маршрутной темы, затем из следующих тем по порядку, поэтому без выбора
пользователя не приходят темы более чем на уровень выше маршрутной. Личные записи занимают не более одной из трёх целей
раньше следующих тем. Фокус меняет порядок тем только внутри уровня. Review-only выбирает приоритетные due-карточки: не
более 8 (5 в коротком дополнительном занятии), без новых; сначала по одной из каждой темы, затем оставшиеся места
занимают следующие по приоритету карточки тех же тем. В план попадают только упражнения со стабильными ID из доступного
каталога. Это верхняя граница плана, не обещание длительности ответа: учёт занятия считает только активное время по
монотонным часам и останавливается при паузе приложения; календарные сроки повторения используют UTC независимо от
активного времени. Не нужно проходить всю просроченную очередь.

Пропуск упражнения не создаёт учебную попытку в профиле и не меняет прогресс или подтверждение can-do. В конечном
Today/ReviewOnly checkpoint сохраняет пропуск только как исход шага и новый курсор, атомарно с профилем; он не
превращается в учебную попытку. Выход до ответа безопасно закрывает текущую карточку; после ответа, а в плане также
после пропуска, выход разрешён только после успешного сохранения. Если запись не удалась, результат остаётся ожидающим
повтора сохранения и не теряется при попытке выйти; при принудительном закрытии приложения восстановление начинается с
последнего успешно записанного checkpoint, а незаписанный ответ не считается попыткой. Пауза останавливает аудио, запись
и активный таймер. Если сохранённый план больше не совместим с версией содержимого или содержит недоступный шаг,
приложение не применяет его и не теряет сохранённый профиль: оно предлагает явно отказаться от старого плана и начать
новый; пока отказ не записан успешно, старое сохранение остаётся нетронутым. Пустое содержимое показывает отдельное
пустое состояние и позволяет вернуться без создания фиктивной попытки.

| Режим       | Состав, стартовая настройка                                                                       | Цель                                |
|-------------|---------------------------------------------------------------------------------------------------|-------------------------------------|
| Today       | До 10 шагов: ориентировочно 40–50% повторов, до 3 новых целей; 2–3 действия, миссия из 3–4 реплик | Основной цикл                       |
| Ещё занятие | До 5 шагов после завершённого плана, по желанию                                                   | Короткое продолжение                |
| Повторить   | 5–8 приоритетных целей, новые не добавлять                                                        | Самостоятельное обслуживание памяти |
| Свободный   | Любой урок/тема/слово, явно конечная порция                                                       | Выбор без вмешательства курса       |

Занятие ограничено объёмом, а не временем: порога по минутам и предложения остановиться по таймеру нет.

Today and ReviewOnly execute the generated finite plan in its exact ordered step sequence on the existing exercise UI
and show the current step out of the total. Saved answers and skips advance by the plan cursor, not by independent
recall or mastery; skipping records no learning attempt or profile progress, but its plan outcome and cursor are
checkpointed with the profile. Finishing the plan is not a mastery claim. Existing authored micro-lesson can-do rules
still apply when a planned step completes that lesson. When the time choice is Free, Today uses a bounded 10-minute plan
without starting the active-time closing threshold.

Home presents Today as the single primary Start/Continue action. Before starting, it shows the route goal, selected
duration and a concise preview of the generated plan's step, review and new-goal counts; the default is 10 minutes, and
5 minutes is explicitly presented as a light day. Choosing a duration refreshes the preview without starting or changing
progress. The full topic catalog and its manual-practice actions remain available below the Today panel.

When a saved exercise plan is paused, Today replaces the generated preview with the topic and current step from its next
saved exercise. Continue resumes that saved checkpoint without rebuilding the plan.

Session sources are explicit: Today continues and updates the main route; ReviewOnly contains a bounded list of due
reviews and preserves the route; ManualPractice in a selected topic takes the next authored micro-lesson with
unattempted cards, or the first micro-lesson when none remain, and preserves the route; Vocabulary contains one selected
bundled dictionary card and returns to the list. A personal entry may be a manual-practice goal or a Today/ReviewOnly
step; it remains part of the same finite plan and shared exercise UI, not a separate trainer. Every source is bounded.
An unknown source never silently becomes Today.

On a completed authored lesson or finite-session result, show distinct authored vocabulary term-and-meaning pairs first
presented in that session. Learners may select any subset and add it to My Words in one optional save; matching existing
entries are not duplicated, and adding words creates no learning evidence.

The selected Practice topic preview summarizes available activity formats, authored lesson count and a rough duration
based on 45 seconds per authored exercise, rounded up to five-minute blocks. This estimate is informational only; it is
not a timer, a session budget or a stopping condition.

Home предлагает отдельное действие «Повторить» только при наличии готовых повторов; оно запускает конечный
ReviewOnly-план в том же интерфейсе упражнений и не меняет основной маршрут.

The Dictionary launches one selected bundled exercise at a time. After answering or exiting, the learner returns to the
same list with filters preserved. Dictionary practice preserves the course route, cursor and lastUnit.

Review imported dictionary entries by sense before bundling them. Exclude slurs, personal insults and sexually explicit
senses from bundled search, suggestions and practice. Keep neutral senses of the same spelling when relevant to the
course, and keep neutral health, safety and travel vocabulary. Apply the decision to each sense and its examples when
authoring or importing content. Learner-authored My Words entries retain their existing storage and practice behavior.

The practice area also opens Words in Pictures, an offline Dictionary view that shows one illustration, English term and
authored Russian gloss at a time. Learners can browse, search in either language, filter by topic, including Nature in
the picture view, and optionally add cards to My Words for practice in the shared exercise flow. Browsing records no
learning evidence and does not schedule new Today goals. The picture catalog lists entries with known headword frequency
first, then sorts entries of equal priority alphabetically. Its illustrations use one documented art style and an in-app
license notice. A term is listed only when a colour picture clearly shows it. Unverified legacy artwork is stored
outside the Unity project. Personal vocabulary is optional: the core Today and Practice learning flow works without
adding or importing personal entries.

My Words is an optional utility opened from Practice, not a core section in the primary navigation. A learner may
practise a selected entry in the shared exercise UI; adding or importing entries is never required to use the core Today
and Practice learning flow. Without a generative service, `term` and `meaning` produce two controlled typed-recall
directions; `example` and `sourceNote` provide only learner-authored context. An unlisted free response is offered for
self-check without automatic acceptance or a learning attempt. Today/ReviewOnly personal steps use stable
`personalEntryId` values and a `personal-vocabulary` source, follow the existing review schedule, and save attempts with
the profile checkpoint. Deleted or edited entries cannot silently resume against stale content or be mixed with bundled
content. Personal entries do not confirm authored can-do, catalog skill mastery, or Transfer; a learner-provided example
alone is not a validated new context.

Picture choices are one presentation of the ordinary A0–A2 multiple-choice card, not a separate trainer. Only cards
listed in the authored `PictureChoices` content use them, and only with licensed colour pictures whose meaning is clear
without text. No picture or icon the learner sees is black-and-white or single-colour. A card asks either for the
English word that names the picture, using its authored options, or for the picture that matches the English word. Its
content ID, answer, hints, explanation, review schedule and recognition evidence stay unchanged. The learner can always
switch to the written form of the same card; that is not assistance.

## Механики

| Механика                 | Что делает пользователь                                                                                 | Награда / учебная ценность                                   | Этап                         |
|--------------------------|---------------------------------------------------------------------------------------------------------|--------------------------------------------------------------|------------------------------|
| Контекстный текст        | Читает короткую реплику и понимает значение                                                             | Первое знакомство, не тест                                   | MVP                          |
| Выбор смысла             | Сопоставляет фразу с намерением, выбирает реакцию                                                       | Понимание                                                    | MVP                          |
| Конструктор              | Собирает выражение, исправляет один порядок слов                                                        | Опора перед самостоятельным вводом                           | MVP (переиспользовать)       |
| Активное воспроизведение | Пишет нужную реплику без вариантов                                                                      | Вспоминание формы и смысла                                   | MVP                          |
| Исправь фразу            | Выбирает и правит одну ошибку                                                                           | Осознаёт причину                                             | v1                           |
| Миссия                   | Достигает цели в сценарном разговоре из нескольких реплик                                               | Английский как средство действия                             | MVP                          |
| Текстовый пример         | Читает транскрипцию/реплику, затем отвечает по содержанию                                               | Практика чтения; не listening evidence                       | MVP                          |
| Скажи по-своему          | Может произнести фразу самостоятельно вне приложения или написать ответ и сравнить с текстовым образцом | Без записи, оценки произношения или speaking evidence        | v1, optional                 |
| Истории                  | Читает 100–200 слов на B1, принимает решение                                                            | Интерес и понятный вход                                      | v1                           |
| Личный словарь           | Добавляет фразу из своей жизни и контекст                                                               | Персональная значимость                                      | v1                           |
| Реальная задача          | Пишет рабочее сообщение, резюмирует тикет, готовит ответ                                                | Перенос                                                      | v1                           |
| ASR                      | Не используется; пользователь может говорить и сравнивать ответ с видимым образцом вручную              | Не оценивается произношение и не создаётся speaking evidence | v2 optional, NO-GO (ADR-002) |
| AI собеседник            | Не используется; сохраняются авторские миссии и self-check                                              | Нет сетевой зависимости или автоматической оценки            | v2 optional, NO-GO (ADR-001) |

### Опора после ошибки

После ошибки сохранять подходящую опору упражнения: выбор, конструктор или сопоставление. Не переключать пользователя на
ввод только потому, что карточка уже предъявлялась. Правильный ответ без подсказки в опорном формате открывает следующий
формат по правилам раздела «Word blocks before typing»; ошибка или assisted answer не продвигают формат.

### Find the mistake

Some correction cards hold one authored faulty sentence that differs from the accepted answer by exactly one replaced
word (`faulty`). Added, removed or reordered words stay ordinary correction cards.

- While the card is new, failed or has no success, the learner sees the faulty sentence as word tiles, taps the wrong
  word and types
  its replacement. The tapped word can be changed until Check.
- Both steps are one attempt: it is correct only when the right word is tapped and the replacement matches, ignoring
  case and
  surrounding punctuation.
- It is recognition evidence, like a choice card. After an unassisted success the card returns to its usual blocks or
  typed recall.
- Mapped skill cards, cards with choices, tiles, pairs or a text, and open tasks do not use this format.

### Put a conversation in order

Some dialogue cards are marked `arrange`: their dialogue has three to five different lines and only one natural order.

- While the card is new, failed or has no success, the learner sees the lines shuffled and presses them in the order of
  the
  conversation. A placed line returns when it is pressed again. Check works when every line is placed. Click, touch and
  keyboard use the same buttons.
- The answer is correct only when the whole order matches. It is recognition evidence, like a choice card. After an
  unassisted success the card returns to its comprehension question.
- The hint shows the first line and marks the answer as assisted. Feedback shows the conversation in the right order.
- The comprehension question, its options and its explanation are not shown in this format.
- Mapped skill cards, cards with tiles, pairs, a text or a faulty sentence, and open tasks do not use this format.

### Fill the gaps in a text

Some reading cards name three to five words of their text as `gaps`. Each word occurs once in the text, in lower case,
and fits one gap.

- While the card is new, failed or has no success, the learner sees the message or notice with numbered gaps and one
  shared word
  bank: the missing words and at most two extra words (`gapDistractors`). A pressed word goes into the marked gap and
  the next empty
  gap is marked. Pressing a gap marks it and returns its word to the bank. Check works when every gap is filled. Click,
  touch and
  keyboard use the same buttons.
- The answer is correct only when every gap is right. It is recognition evidence, like a choice card. After an
  unassisted success
  the card returns to its reading question.
- The hint names the word for the marked gap and marks the answer as assisted; it can be repeated. Feedback underlines
  the wrong words
  and shows the whole text.
- The reading question, its options and its explanation are not shown in this format.
- An unfinished text is not saved. After leaving, the card starts again with empty gaps, like other cards.
- Mapped skill cards, cards with a dialogue, tiles, pairs or a faulty sentence, and open tasks do not use this format.

### Word blocks before typing

Building an answer from word blocks is the default input; typing is occasional and grows with level and practice. Choice
and
matching cards keep their own first format. For every other answer:

- **A0-A2.** The learner uses blocks. Typing appears only when every card of the topic has been attempted and this card
  has at
  least two successes, and then on every second repeat.
- **B1 and above.** The first meeting uses blocks. After a success the card is typed. Open writing tasks start with
  typing.
- **After a mistake** the card returns to blocks at every level. Mapped skill steps use blocks until the latest scored
  answer for
  the skill is an unassisted success.
- **The learner may switch** between blocks and typing on the card. Choosing typing also applies to the next cards until
  the
  learner chooses blocks again or restarts the app.
- Blocks are tapped or dragged into the answer row. A placed block can be moved or returned by a tap or by dragging it
  out.
- Blocks come from the first authored answer. Wrong blocks come from the reading text, the same topic, theme or level
  and never
  occur in an accepted answer. A sentence to correct offers its own wrong words first. Longer answers are grouped into
  at most eight blocks. If two plausible wrong blocks cannot be
  found for a one-word answer, the card is typed; a yes/no answer needs only the opposite word.
- Blocks are supported production: they advance review but are not recognition, independent recall, mastery or can-do
  evidence. An
  answer typed after its blocks were shown counts the same way.
- The cold-recall attempt, missions, the placement writing prompt and My Words keep typing.

### Exercise variety

A topic should feel like using English, not filling in the same form. These rules apply from A2 to B2:

- **Meet, then recall.** About half of the vocabulary cards in each lesson start as a choice of three or four words and
  return in blocks or as typed recall. The choice is recognition evidence only. A choice card never shows a first-letter
  cue; when
  the same card returns as typed recall, the instruction names the first letter.
- **Consolidate.** Every topic with vocabulary has one matching card built from its own words, placed after they appear.
- **Use it in a situation.** A situational reply shows one line of a small everyday scene and asks which answer works.
  All options are grammatical unless the topic teaches that form; the wrong ones fail on fact, tone or purpose, and the
  explanation says why. It stays a choice on review, because an equally good free answer cannot be scored exactly. It
  is therefore never recall or can-do evidence.
- **One topic, one small plot.** The dialogues, messages and situational reply of a topic follow one problem of the
  learner and the
  recurring characters (Maya, Sam, Leo, Anna, Tom, Ben): it opens in the first text, develops in each scene and is
  resolved in the last
  dialogue. The learner is the hero, and the question is worth an answer (who left the box?), without the unusual
  worlds, branches or
  narrator of story topics. Cards also return alone in reviews, so each one restates what it needs and never depends on
  another card.
  A plot changes scenes, not targets: exercise IDs and answers stay. Service roles (doctor, agent, staff) may speak. Six
  A2 topics are
  the pilot; the other topics follow in LE-516 and LE-517.
- **Topic closing task.** After the topic practice, give the learner a new practical situation that combines three
  targets from the topic. Use a short message at A1–A2 and a rewrite with a clear purpose at B1–B2. Show at least
  two authored models for comparison after submission. Every submission, including an exact match to a model, uses
  self-check and leaves mastery and review scheduling unchanged.
- **Change the activity.** At most three cards in a row use the same instruction inside a topic.
- **Mix a Today plan.** A format is what the learner does: choose, work with a text or dialogue, fill gaps in a text,
  put a conversation in order, build from blocks, match or
  type. A Today plan shows at most two cards of one format in a row whenever its cards allow it. Failed and due reviews
  come first, but
  one may move later to separate cards of one format. New cards never change their authored order, so a plan with too
  few
  other formats, such as the first day, can still have a longer run. The last card is one the learner recalled before,
  or,
  when there is none, one answered correctly before. A single due review opens the plan instead of
  waiting for the end; then, or without such a card, the plan ends as it falls. A repair added during the session and a
  mission after the cards keep their own place. Selection does not change, and review-only sessions stay in due order.
- Distractors come from the same topic or theme, match the word type where possible and never fit the shown meaning.

Interest comes first from people, problems and choices, and then from the companion below. Do not add points, timers or
streaks to create it.

### Companion and celebration

The product owner asked on 23 December 2026 for a warmer look, a fox companion, events, rewards, sounds and effects.
This replaces the earlier ban on mascots. The same day the owner rejected a childish look and chose modern anime.

- **Visual style.** Modern anime for adults: one painted city sky per theme fills the whole window, with volumetric
  clouds,
  light, power lines and diagonal beams in the livery accent. A large character stands in the scene on Today. Task text
  always has a calm, nearly opaque surface.
  Characters are original adults in everyday city clothes, expressive but never sexualised.
- **Design styles.** The learner chooses one of five styles in Settings, separately from the colour theme: Calm (light
  cards), Anime city (default), Manga (ink and screentone), Neon (dim neon city behind flat, calm panels) and Race
  (livery stripes, slanted
  buttons, hard shadows). A style changes background, frames, fonts and layout, never content or rules. Every colour
  theme works in every style.
- **Expressions.** Each character has nine expressions with small anime marks (note, sweat drop, exclamation, question,
  stars, spark). They vary after correct and incorrect answers and hints; none of them mocks or scolds the learner. The
  character on Today changes daily.
- **One companion at a time.** The product owner decided this on 25 December 2026. A fox and a person never speak on the
  same
  screen. One host stands on Today; one host is always visible in the left rail during a lesson, a mission, the result
  and
  the reading and word screens. Practice, Progress and Settings keep only their banner art.
- **Hosts.** The fox, Nora, Rin, Lilia, Jun, Sam, Aravind and Kai take turns: a new host of the day on Today (Rin has no
  large
  art and appears only in the rail) and a new host after every three cards in a lesson. On 27 December 2026 the product
  owner added Zoya, Vera, Lada, Dina, Timur, Mark and Arsen from the sibling RDLearn project; like Rin they have
  no large art and appear only in the rail. Selma (astronomy) and Hugo (retired sea captain) also join the rail
  rotation.
  They tell small stories about observing the sky and life at sea. In a dialogue or a mission the
  conversation partner becomes the host under their own name, so the same speaker always looks the same.
- **Stories, not tips.** A host never explains how to solve a card. With each new card, and on each press, the host
  tells one
  curious thing: a true fact, where a word came from, or a small moment from their life. Each has a field: the fox knows
  animals,
  Nora books and words, Rin technology, Lilia travel, Jun sound and sleep, Sam food, Aravind plants, Kai speed, space
  and film,
  Zoya radio and signals, Vera records and dates, Lada weather and warmth, Dina light and screens, Timur streets and
  post,
  Mark experiments, Arsen railways. Each
  host has 24 standalone stories and four three-part stories, with at most 120 characters per line. The first part asks
  a question,
  the second gives a clue and the third answers it. The parts are entirely in Russian and appear on separate exercise
  cards when
  that host speaks. Today, guide screens and companion presses can show a standalone line while a part waits for a card.
  The ordered story position is kept per host across launches and is written with the next settings save or when the app
  loses focus.
- **Topic stories.** On exercise cards, a standalone line from the card's curriculum theme can alternate with the
  general
  host stories. An eligible chain part takes priority. All lines pass the same word check; a missing or unsuitable
  topic line falls back to the general host pool.
- **Two truths and one invention.** On Today, the daily host offers an optional reading game with three short English
  sentences about themselves. Use familiar A1 words and simple present forms. Two statements are true within the host's
  story. The third is invented. A single choice reveals it and explains it in Russian. The game creates no learning
  evidence, does not affect the plan and has no saved state.
- **Humour.** The product owner rejected simple jokes on 25 December 2026. A line must stay interesting with the joke
  removed. No
  slapstick, forced puns, food theft, clumsiness or talking tails; when in doubt, write it without humour. Reactions are
  short
  and human.
- **English in lines.** Below B1, most lines are entirely Russian. When a line features an English word, it is bold and
  explained
  in the same line. B1, B2 and optional C1 exercise cards may occasionally show one standalone English sentence, at most
  120
  characters, with an authored Russian translation available in the same bubble by touch or keyboard. Use the current
  card's
  level, including in mixed sessions. When an eligible line or its translation is unavailable, use the ordinary story
  pool.
  English sentences follow the same word check as other stories. Opening the translation is optional and never creates
  learning evidence or marks the exercise answer as assisted.
- **No leaks.** Before an answer a story may not contain an English word that stands anywhere on the current card.
  Missions,
  placement, dictionary and story screens use only stories without English.
- **Reactions.** After an answer, hint, skip or finished lesson the host adds one line. Lines never contain the answer,
  hurry,
  mock, shame or mention a missed day. Pressing the host opens another story, never a hint; hints stay on their own
  button.
- **Milestones.** Twelve milestones are calculated from saved evidence: first correct card, independent recall (10, 100,
  500), delayed recall (5, 50, 250), confirmed can-do statements (1, 10, 40) and completed topics (1, 10). They are
  never lost, bought or needed to open content, and do not certify a level.
- **Theme of the week.** One of the ten subjects is suggested each week. Three different finished lessons on it earn a
  completed theme. Missing a week costs nothing and is never mentioned.
- **Dialogue level.** A Today dialogue is never harder than the hardest card of the same plan, so a beginner does not
  meet an A2 conversation after the first greeting lesson.
- **Celebration.** A finished lesson, a milestone and a completed theme get a short sound and a calm card movement,
  without
  confetti. Effects never block input or delay the next action.
- **Idle life.** While nothing is asked of it, the fox looks around, listens, yawns, stretches, naps, watches a
  butterfly,
  catches a leaf or sweeps its tail. Beside a task it uses only the quiet activities with longer pauses. It never covers
  a
  control or text.
- **Themes.** Ten colour themes, each with its own livery scene and accent: Sunrise (default), Meadow, Sky, Lavender,
  Daylight, Dusk, Midnight,
  Ocean, Forest and Ember. A profile that used Midnight, the old default, moves to Sunrise once; a later choice is kept.
- **Control.** Settings has separate switches for sounds and for motion. Without motion the fox keeps its poses and
  text.

### Answer feedback cues

After a wrong typed or assembled answer, show the learner's answer above the closest authored answer and underline the
words that differ in both. When nothing matches, show both without marking. A self-check shows the learner's answer
above
the authored examples. This changes only the display, never the result.

After a choice is submitted, show `✓` on the correct option and `×` on the selected incorrect option. In matching, mark
each found pair with `✓` and show `×` briefly on a mismatch. These text markers supplement semantic colors and
distinguish states without relying on color.

### Assisted answers and review timing

An answer completed with a hint or model never increases the independent stage, successes, recalls, or delayed recalls,
and never changes the ordinary review date. Schedule a separate repair for the following day; it becomes reviewable on
that date even when the ordinary review is later. A failed answer resets the stage and may return once per legacy
exercise (the current skill proxy), after two other actions when available; show no more than two such repairs per
session. Avoid consecutive repeats when another exercise is available, and keep lesson completion independent of
correctness so an all-incorrect session remains finite. Only an independent success on or after the ordinary due date
advances the stage using the 1/3/7/14/30-day intervals.

### Hint ladder and manual difficulty

Hints are unlimited, optional and penalty-free. Reveal them in this order: the authored meaning hint, the first word of
an accepted answer, an available word bank, then the exact authored answer model. Mark the current response assisted
before showing any hint rung or the model; an assisted correct answer is practice, not independent recall or mastery.
Closing the hint panel does not remove that flag.

After a manual micro-lesson, the learner may rate it as too easy, about right or too hard. This rating is a preference
only and does not mutate learning progress or mastery. “Too easy” offers an optional cold-recall attempt for the last
completed exercise with choices and tiles removed; only a later correct, unassisted typed answer may add recall
evidence. “Too hard” may suggest the adjacent simpler authored level, but never changes the route unless the learner
accepts. “Skip topic” exits manual practice to the topic catalog without recording an attempt for the current exercise.
Today and ReviewOnly retain their existing finite-plan skip and checkpoint rules.

### Optional placement diagnostics

The initial placement check is a short reading, grammar and vocabulary guide, not a CEFR assessment. Accepting its
suggestion starts the available Today plan, which can begin below the suggested band when higher-level units are still
draft; never schedule draft units to make the recommendation appear exact, and state this availability limit in the
result. The learner can instead choose a level manually. After the guide, the learner may try a separate
independent-writing prompt and compare the response with authored examples; an unlisted answer is not marked wrong, and
the response is neither saved nor counted as recall or mastery. No listening probe is provided; reading a transcript is
not listening evidence. Speaking is self-report only: it does not record speech or establish speaking evidence. All
probes are optional, do not change the suggested route or profile, and the learner can choose a route manually.
Subsequent content difficulty continues to adapt independently per skill from eligible learning evidence; placement
responses do not override those recommendations.

### Текстовые учебные материалы

The Dictionary and My Words offer optional pronunciation of the displayed English term through an installed offline
system voice on Windows and Android. Playback requires no account, network connection, or usage quota and creates no
learning evidence. Lessons and missions use authored text transcripts. The app ships no reference recordings. By the
user's 19 December 2026 scope decision, lesson recordings, a listening playback path, mapped spoken activities and
manual audio checks are not required for current task or release work. The twelve A1–B2 Listening, Spoken Production and
Spoken Interaction outcomes remain `Gap`; existing speech rehearsal and self-recording remain unassessed, and neither
those outcomes nor full-course completion may be claimed.

Пользователь по желанию может временно записать и прослушать только собственный голос: клип хранится в памяти текущего
экрана, не отправляется, не сохраняется и не считается учебным evidence. Чтение транскрипции относится только к Reading
и никогда не считается аудированием, произношением или speaking evidence. Listening и speaking остаются отдельными
целями курса с незакрытыми gaps: их нельзя объявлять освоенными или заменять чтением текста.

### Проверка введённого ответа

Текстовый ответ сравнивается только с явно заданными для упражнения вариантами. Для сопоставления нормализуются Unicode
Form C, регистр, последовательности пробелов и прямой/типографский апостроф; конечные `.`, `!` и `?` не влияют на
текстовое сравнение. Слова и внутренняя пунктуация, отрицания, числа и грамматические формы остаются значимыми.
Contractions и парафразы принимаются только тогда, когда явно перечислены как варианты ответа или authored intent
alternatives; не раскрывать и не сжимать их автоматически. Intent alternatives — полные примеры реплик с тем же
коммуникативным намерением, а не список ключевых слов.

Для обычного typed recall можно осторожно пометить возможную опечатку как `MinorTypo`, только если ответ отличается
ровно одной вставкой, удалением или заменой буквы в одном алфавитном слове длиной не менее пяти букв, число слов
совпадает и среди авторских ответов есть ровно один такой кандидат. Апострофы, числа, внутренняя пунктуация и
перестановка букв исключают такую классификацию. Это подсказка для самопроверки, не автоматическое исправление или
правильный ответ: `MinorTypo` не подтверждает mastery, independent recall или can-do. Неоднозначный/неизвестный ответ в
диалоге получает `NeedsSelfCheck`; интерфейс показывает модель и все authored intent alternatives без красной оценки.
Self-check не изменяет учебный профиль. Необязательная самооценка сохраняется только как отдельное `SelfReported`
evidence и не подтверждает recognition, recall, transfer, mastery или can-do; текст ответа не оценивается по ключевым
словам или грамматике. Другой неизвестный ответ в закрытом recall остаётся `Incorrect`.

В упражнении «Исправь фразу» контекст и инструкция должны задавать одну объяснимую ошибку. Подсказка и обратная связь
ограничивают правило этим контекстом, а не превращают его в универсальный запрет; грамматически уместные варианты ответа
задаются явно и принимаются только точным сопоставлением.

Реальная задача — часть единого потока упражнений: пользователь пишет рабочее сообщение, резюме тикета или ответ на
запрос по видимому intent-rubric (какие факты, выполненные действия и следующий шаг сообщить). После ответа показываются
один или несколько authored model examples для сравнения. Только точное совпадение с полным авторским примером получает
обычный результат Correct; любая другая непустая формулировка получает нейтральный `NeedsSelfCheck`, без оценки
грамматики, ключевых слов или качества письма. Самопроверка не создаёт учебную попытку, mastery или can-do, а сырой
текст ответа не сохраняется. Механика использует общий экран упражнений и не создаёт отдельный тренажёр.

### Карточка правила

Карточка правила темы состоит из четырёх отдельных частей: образец (английская схема фразы), примеры с переводом,
объяснение по-русски и одна частая ошибка с правильным вариантом. Каждая тема курса заполняет все четыре части. Для
личных слов показывается только объяснение.

Текст урока выделяется по ролям, одинаково во всех темах. Английский внутри русского текста получает цвет акцента и
полужирное начертание, транскрипция мелкая и приглушённая, каждый пример с переводом занимает две строки: английская
крупнее,
перевод приглушён. Пропуск `___` и изучаемая конструкция отмечаются маркером; конструкцию задаёт автор темы (поле
`focus`,
не больше двух фрагментов из образца или примеров). Частая ошибка может начинаться с пары «Не так / Так» (поля `wrong` и
`right`): неверный вариант зачёркнут. Каждая тема заполняет `focus`, `wrong` и `right`. Различие не передаётся только
цветом.
Реплики лиса и персонажей этим правилом не оформляются.

## Миссии

Каждая имеет цель, роль, короткую вводную, 3–6 уникальных узлов диалога, 1–2 primary skills, допустимые намерения,
подсказки, fallback-реакции и 1 перенос после миссии. У графа есть явные стартовый и единственный финальный узлы; все
узлы достижимы от старта и каждый путь ведёт к финалу. Переходы по намерениям и fallback ссылаются только на
существующие узлы; intent ID ссылаются на навыки вида `intent`. Циклы и тупиковые ветви запрещены, поэтому миссия всегда
конечна.

Каждый интерактивный узел задаёт реплику NPC, задачу пользователю, подсказку и fallback-переход; для известных ответов
он содержит от одного до трёх authored intent-переходов. Если узел предлагает выбор намерения, обычно доступно 2–3
варианта; fallback остаётся отдельной веткой. Неизвестный или ошибочный ответ может вести к узлу уточнения NPC, а не
обрывать диалог; реплика целевого узла и есть уточнение, дополнительная внеплановая реплика не добавляется. Финальный
узел содержит завершающую реплику NPC и не принимает ответ. На любом пути не более 6 реплик NPC; после миссии
предусмотрен отдельный перенос, который не засчитывается автоматически. Никаких бесконечных деревьев.

MissionRunner показывает только authored intent-переходы текущего узла (не более трёх); fallback не предлагается как
ответ. Оценённое корректное намерение ведёт по соответствующему переходу, неверный ответ, MinorTypo или NeedsSelfCheck —
по fallback-узлу уточнения; Unavailable не двигает миссию. Пропуск следует по fallback и остаётся только исходом шага,
без учебной попытки; явный выход завершает миссию без фиктивного финала. Итоговый снимок хранит outcome, канал evidence,
assistance и переходы по узлам, но раннер не меняет профиль и не подтверждает can-do: завершение сценария или выбор
намерения сами по себе не доказывают независимое владение primary skill.

Миссия включается в конечный Today/ReviewOnly `SessionPlan` как отдельная деятельность с authored `estimatedSeconds`;
стоимость упражнений и миссии вместе с отдельно запланированным переносом учитывается в выбранном бюджете. Это оценка
плана, не таймер ответа; если миссия не помещается, план сокращает обычные шаги или не включает миссию. После каждого
принятого ответа, пропуска или явного выхода checkpoint атомарно сохраняет plan ID, mission ID, текущий узел, исход
перехода и уникальный attempt ID до показа следующего узла. Повтор записи использует тот же checkpoint, а восстановление
продолжает с текущего сохранённого узла, не применяя прежний ответ заново. Transfer после миссии — отдельная авторская
практика того же навыка в новом стабильном контексте; планирование и прохождение миссии не создают transfer evidence или
can-do автоматически. Лишь независимый успешный ответ в самой transfer-практике может быть оценён обычной политикой
evidence.

Экран миссии показывает цель, роль NPC и историю чата; роль повторяется у каждой реплики персонажа. Каждый переход
содержит полные authored английские варианты ответа. Текст сопоставляется только точной нормализацией этих вариантов;
неизвестный ответ сохраняется как `NeedsSelfCheck`, показывает authored примеры без красной ошибки и ведёт по fallback.
Сырой введённый текст не входит в историю или checkpoint: история показывает сохранённый authored вариант, self-check
либо пропуск. Подсказка отмечает текущий ответ assisted до раскрытия и не подтверждает навык. Реплики NPC только
текстовые; озвучивания реплик в приложении нет. Shadowing использует короткую текущую авторскую реплику NPC:
пользователь повторяет её вручную без таймера и ограничения количества повторов. Собственную необязательную временную
запись можно слушать в обычном или медленном темпе офлайн. Она служит только самопроверке и не получает автоматической
оценки произношения/беглости, не создаёт mastery, recall или evidence миссии. Завершение миссии не подтверждает can-do;
явный выход сохраняет terminal state, а checkpoint остаётся до отдельного подтверждённого закрытия итогового экрана
после завершения или выхода.

Пример: «Перенести встречу» — коллега предлагает 10:00, пользователь просит после обеда, коллега уточняет 14:00,
пользователь подтверждает. Допустимы `Could we move it to the afternoon?`, `Can we reschedule for this afternoon?`, а
при свободном ответе неизвестный вариант получает self-check, не красный крест. Перенос: через несколько дней нужно
перенести звонок врачу, а не встречу.

### Story topics

The product owner chose the direction on 25 December 2026. The pilot season "Station Aurora" (food, A1) is implemented;
other seasons wait.

- The learner is the hero. Characters speak to them, and their answers change what happens next.
- The setting is unusual: a mystery, an expedition, a space station, a night train that is not on the timetable.
  Everyday topics (food,
  travel, home, work, health) are studied inside the adventure because the plot needs them, not as a cafe or shop
  sketch.
- One season is one setting with six episodes and one question that is answered in the last one. Each episode practises
  one main course
  topic; [the season plan](SEASON_PLAN.md) says which topics join and which stay plain. Each episode has a turn and at
  least one
  choice with a visible consequence. No choice is punished, and every path teaches the same targets.
- Tension comes from the mystery. No gore, cruelty, politics or religion, and the humour rule of the companions applies.
- Practice shows the seasons as a shelf. Each season has a cover with its lead character, its question and the episode
  reached. Every season can be started at any time; the level is information, not a lock. Ordinary topics never depend on
  the shelf and stay one press away.
- The fox narrates in Russian, everyone else speaks English. One speaker is on screen at a time and replaces the
  companion in the rail. The
  translation of a line, the hint and the answer are always available.
- A wrong answer leaves the task open for another try and changes nothing in the plot. Only an explicit choice changes
  the plot.
- A listening task hides the line until it is answered. Without an English voice on the device the line is shown as
  text.
- Scene tasks are practice, not evidence: they never change skill progress or reviews. An episode ends with the lines
  that needed help and
  a button that opens ordinary cards of the linked topic, where evidence and review follow the normal rules.
- An episode opens after the previous one is finished and can be replayed; a replay forgets only the choices of that
  episode.

### Мир и интерес

Не нужен 3D-мир. Небольшой набор повторяющихся героев, чат, иллюстрация по желанию, 4–6 эпизодов на историю. Например:
Alex (коллега), Maya (друг), Sam (сосед), Robin (собеседник на интервью). Персонажи не привязаны к изучению новых слов,
не блокируются прогрессом. Сюжетный набор: странный звонок, потерянная посылка, загадочный файл, поездка, неожиданный
баг, интервью, знакомство с новым соседом. Отдельный режим свободного чтения без обязательных вопросов.

Each story is a short 4–6 episode free-reading experience. Word targets for the complete story are 60–120 at A1, 100–180
at A2, 100–200 at B1, 150–260 at B2 and 180–320 at C1, and each level offers at least two stories. English episode text
is primary, with optional Russian glosses; stories ship no audio. Optional choices are personal narrative decisions,
never right/wrong answers; the learner can always continue to the next ordered episode without choosing or getting an
answer correct. Reading, choices and story completion do not create exercise attempts, skill mastery, can-do or
listening evidence. Save the current reading position and completion separately from learning profiles; completed
stories remain available to reread, and progress never expires. Structurally validated stories are available to read
unless they remain `draft`. `reviewed`, `native` and `trialled` are optional factual labels, not publication or
course-completion requirements; never claim an activity that did not occur.

Content breadth is a learning feature, not a second game economy. The route alternates practical everyday domains —
home, family, friends, food, shopping, health, travel, neighbourhood, nature, hobbies, media, culture and general work —
instead of concentrating only on development or office scenarios. A repeated character can carry an ordinary problem, a
misunderstanding or a gentle, situational joke. Humour must come from the situation, timing or harmless
misunderstanding, never from ridicule of a person, group, accent or learner. Drafts are not published to Today until
content validation passes and their status is changed to `validated`; editorial or native-speaker review is not
required.

## Прогресс и возвращение

Показывать не XP, а «сегодня ты потренировал…», «самостоятельно вспомнил…», «через неделю смог снова…». Карта навыков:
понимать / выражать / использовать в ситуации. Небольшие отметки за завершённые истории, необязательная недельная цель
минут, без обнуления достижений при пропуске. Никаких рейтингов, валют, сундуков, анимаций на каждое нажатие. Если
пропущено 14 дней — предложить лёгкое возвращение, не показывать огромный долг на главной.

Недельный обзор показывает активные минуты практики, отметки завершённых историй и примерный баланс четырёх strands:
понятный вход, выход, фокус на языке и беглость. Неделя считается с понедельника 00:00 UTC; цель по минутам
необязательна и выключена по умолчанию. Активное время измеряется монотонными часами только на экранах практики, пока
приложение в фокусе; после 60 секунд без пользовательского ввода отсчёт останавливается, а потеря фокуса или пауза
останавливает его сразу. После возвращения отсчёт возобновляется только при новом взаимодействии. Это ориентир, а не
оценка учебного качества. Баланс описывает выполненные форматы, не proficiency и не mastery; текстовый диалог или
self-report не обозначается как подтверждённое говорение. Цель не ограничивает занятия: пропуск дней, недостижение цели
и смена недели ничего не обнуляют, не создают долг или напоминание и не дают XP, наград либо рейтинга. История практики
и завершённых историй сохраняется независимо от недельной цели.

### Course card progress

Course progress is shown consistently on Home, in Practice, inside a lesson, on the result card and on the Progress
screen. It counts authored course cards (exercises), not XP, time or skill levels. Each card has one cumulative evidence
tier: `Not started`; `Practised` after any recorded answer or viewing attempt other than a skip, unavailable item or
self-report; `Recalled` after an unassisted correct Writing or Listening answer; `Delayed` after such an answer in a due
review. Legacy exercise records and mapped skill evidence are merged per card, with mapped legacy records ignored as in
planning; personal vocabulary is not part of course totals. Tiers never decrease because of a later mistake or a due
review.

Totals are shown as “X of Y cards” per course, intended content level, theme and topic, with a stacked bar for the three
tiers. A topic counts as started when any card is practised, and as fully recalled when every card has been recalled
independently; neither is mastery, a CEFR result or course completion. The current route topic is the last saved course
unit. Result cards report only tier changes recorded since the session was opened (newly practised, newly recalled,
newly delayed) and the current topic's recalled count; when nothing changed, they say so neutrally without penalty. The
skill catalog list on the Progress screen remains a separate, smaller view of situation skills.

### Minor typos

A minor typo is neither a success nor a failure: it counts as an attempt, does not raise or reset the review stage, does
not confirm can-do or mastery, and leaves an existing review schedule unchanged. A card seen for the first time is
scheduled for review the next day.

### Lesson completion and can-do evidence

Completing the planned attempts in a micro-lesson is not mastery. Its authored can-do is confirmed once, by the first
unassisted correct typed recall of any of its cards made after every card of the lesson has been attempted. That can be
the last new card or a later review, so a lesson that ends with a choice card can still be confirmed. Incorrect,
minor-typo, assisted and guided answers never confirm it. Session summaries include only confirmed can-do statements.
Keep the existing completion card and return option available after the answer is saved.

At the end of a finite Today or ReviewOnly plan, the result card reports the plan's step count and distinct topic
titles, shows only can-do statements confirmed during the session, and offers one neutral recall tip. It must not
present completion or skipped steps as progress or mastery. The learner may finish or choose another five minutes; that
choice exits the completed session and builds a fresh Today plan from the current saved profile and route, bounded to
five total steps, with capped repair steps using only the remaining capacity, rather than extending the old plan or
replaying answer mutations.

### Skill knowledge status

Knowledge status is derived from evidence, not from lesson completion or a CEFR label. `New` means no positive
recognition or independent-recall evidence; `Familiar` requires unassisted correct Choice or Matching evidence;
`Recalled` requires an unassisted correct Writing attempt or Listening attempt after playback was successfully started
without revealing the transcript. `Retained` requires at least two independent successes on different UTC dates, with a
success at least seven elapsed days after the first. `Applied` additionally requires an independent success in a
previously unseen authored context; that success may also satisfy the delayed-recall requirement. Reading, Recognition,
Assembly, assistance, self-report/self-check and a learner's “easy” rating do not establish independent recall or
application.

Recognition and matching are recorded separately from independent recall. A matching activity assigns every authored
pair to its own distinct skill and evaluates each selected pair independently: a correct pair may establish recognition
only for its linked skill, and an incorrect pair records failure only for that skill. Never infer all pair skills from
the first prompt or collapse the whole matching activity into one success/failure for every skill. Choice and matching
never establish independent recall; Assembly remains supported production and does not establish recognition or
independent recall.

`NeedsRefresh` is a separate due-state flag, not a replacement for the knowledge status. It follows the ordinary or
repair review schedule and never removes evidence or resets an earned status.

### Skill review planning

The v2 planner uses only validated authored variants with an explicit primary skill or an exact legacy mapping; exposure
links never receive review progress. Due repairs and due ordinary reviews have priority, with eligible errors ahead of
other due work. Today may include a catalogued skill with no profile record as a `New` goal, or a skill with
insufficient independent-recall evidence before it has a due date, but never before a pending repair or ordinary due
date. ReviewOnly contains due items only. Select at most one variant per skill in a plan.

For a selected skill, prefer an authored context not already recorded for that skill when one is available, then prefer
a variant other than the most recently attempted one. Use the latest format and review stage to guide variation; when
independent recall is still insufficient, prefer an authored independent-recall format and a suitable `recall`/`use`
stage when available. If no alternative exists, a repeated context, format or variant is permitted rather than inventing
content. Planning never creates evidence or claims transfer.

The v2 plan remains finite: at most ten steps (five for the optional extra session); ReviewOnly is additionally capped
at eight steps (five for the extra session). Seeded ties are deterministic. The LE-048 runtime pilot composes v2 skill
steps for explicit legacy mappings with legacy steps for unmapped exercises in one ordered Today/ReviewOnly plan. A
mapped exercise ID is excluded from the legacy candidate pool, and no more than one step per skill is included; both
sources use the existing exercise UI.

The pilot starts mapped skills with an empty v2 profile; existing v1 history remains untouched in its original
`adult-english-v1` slot and is never imported into mastery or scheduling before the first release. A mapped-step commit
stores the v2 profile and composed-plan checkpoint together in `profile-v2`; an unmapped-step commit stores the v1
profile and the same checkpoint together in `adult-english-v1`. On resume, Boot accepts the newest valid checkpoint for
the same plan; conflicting or incompatible checkpoints remain preserved until explicit discard. Finishing a plan clears
both checkpoint copies. A `NeedsSelfCheck` answer on a mapped step may optionally append a distinct `SelfReported`
event; it never scores the answer, changes mastery or advances review.

### Skill-level difficulty adaptation

Assess each skill independently from its latest ten eligible attempts: unassisted Writing or Listening evidence with an
objectively `Correct` or `Incorrect` result. Choice, Assembly, assisted answers, minor typos, self-checks, skips and
unavailable items do not enter the sample. Fewer than 60% correct, or two consecutive eligible incorrect attempts,
recommends a simpler next authored variant for that skill. More than 85% correct with at least five eligible attempts
recommends fewer supports or a new context. Threshold comparisons are strict; otherwise keep the current difficulty.
This recommendation changes neither mastery evidence nor the learner's overall CEFR route or level.

## Персонализация

Цель по умолчанию: повседневный английский + рабочая коммуникация. Недельный ориентир — примерно 70% general и 30%
work/tech; это не квота отдельной сессии и не основание исключать доступный материал. Пользователь может выбрать фокус
general, work, listening или speaking. Фокус только мягко ранжирует доступные новые элементы следующего Today-плана:
обязательные due-повторы и repair сохраняют приоритет, а при отсутствии подходящего содержимого план использует другие
доступные элементы. Смена фокуса не переписывает попытки, прогресс, маршрут или сохранённый checkpoint. Listening-фокус
не превращает текст/транскрипт или недоступную запись в listening evidence; speaking-фокус и текстовые диалоги не
подтверждают speaking evidence.

После 14 полных дней без успешно сохранённой оцениваемой учебной попытки предложить лёгкое возвращение приветствием
компаньона. План не меняется, старт остаётся доступен, пропуск не создаёт долг, не обнуляет прогресс и не блокирует
занятия. Дата обновляется только после успешного сохранения учебной попытки, а не при открытии приложения или пропуске.

«Не хочу эту тему» в ручной практике возвращает в каталог без учебной попытки; пропуск шага Today/ReviewOnly остаётся
только исходом конечного плана и не меняет учебный профиль. Никаких длинных настроек до первого занятия.

### Daily word reminders

On Android, the learner may explicitly enable an optional local notification for 12:00 in the device's current local
time. The notification presents one bundled item with its English term, IPA transcription and Russian meaning; phrasal
verbs are included alongside single words. Android permission is requested only after the learner enables the setting.
After a denied request or later permission revocation, the schedule is cancelled and the toggle and persisted setting
return to off, with guidance to Android system settings. Disabling it cancels this feature's pending notifications;
denial or revocation of OS permission leaves learning available and creates no warning debt, streak or penalty. Other
platforms do not show this setting.

Choose the content band from the level of the last saved course unit (`Profile.lastUnit`), not from skill mastery,
placement answers or a proficiency claim. A new profile starts with the first available route unit; A0 maps to the A1
notification list because A0 is internal preparatory material, not a CEFR level. A1–B2 are the core path and C1 is
optional. The catalog supplies a distinct ordered sequence per band and cycles only after that band's entries are
exhausted. The daily reminder is a reading prompt only: opening it or viewing its contents does not create an attempt,
recall, mastery, can-do or route progress. Rebuild future local schedules when the app next opens so the current saved
route is used; Android may delay delivery under system power policies.

### Перенос профиля

Решение LE-172: экспорт и импорт учебного прогресса не предусмотрены, прогресс хранится только на устройстве. Переносить можно только личный словарь.

### Personal vocabulary transfer

Learners may export their personal entries to a versioned JSON document, copy it for local safekeeping, and import it on
another device. This transfers entry fields only; learning profiles, review history and session checkpoints are
excluded. It is local data portability, not cloud sync, an account or a network upload.

Before applying an import, validate the full document and show a preview with separate merge and replace outcomes. Merge
deduplicates only entries with the same normalized term and meaning and identical example, note and skill link; it keeps
distinct meanings and differing contexts as separate entries. If an imported stable ID belongs to a different sense,
assign a new ID so existing review history is not silently attributed to another meaning. Replace is a separate explicit
choice and retains every imported sense and context, except for such ID remapping.

Before either mutation, reload the current dictionary, reject a stale preview, and create and verify a detached backup
of the existing entries. Invalid or unsupported exports, stale previews and backup failures do not change the active
dictionary. A change or deletion of a personal entry removes only the steps of that entry from a paused plan, answered
or not; the other steps, their answers and the active time stay, and the plan resumes at the next remaining step.
Attempts already recorded in the learning profile stay. A plan with no steps and no mission left is forgotten. Editing
entries the plan does not use keeps it whole. Unsupported or damaged existing vocabulary data stays preserved and
read-only.

## Explanation languages

Decided on 29 December 2026 (LE-301). Russian is the source language and today the only one offered; the others are
planned.

- The learner studies English. The **explanation language** is the language of the interface, titles, goals, rules,
  prompts, contexts,
  hints, explanations, can-do statements, word meanings and the translations of character lines.
- English answers, options, word blocks, dialogues, transcripts, terms, model phrases and stable IDs are the same in
  every language.
- A translation explains English to its own reader. It may replace a comparison with Russian or a Russian pronunciation
  note, but never
  changes what is asked or which answer is correct. Pronunciation notes use IPA or the reader's own script.
- A language is offered only when every required text exists. The learner never sees two explanation languages mixed on
  one card.
- If an installed language cannot be loaded, the whole app opens in Russian and says so. The choice is kept for the next
  launch.
- Changing the language changes texts only. Progress, reviews, plans, themes and the open session stay. Words and notes
  in My Words stay
  as the learner saved them.
- A machine or agent translation is never described as reviewed by a native speaker.

## Advertising

Ads pay for a free app without touching the learning flow. The design reference is one interstitial after every lesson;
Fox English shows at most one per three finished sessions.

| Rule        | Value                                                                                                        |
|-------------|--------------------------------------------------------------------------------------------------------------|
| Format      | One AdMob interstitial. No banners, rewarded ads, app-open ads or self-promotion screens                     |
| Place       | Only on the return to Home from a finished lesson, plan or mission                                           |
| New learner | The first 5 finished sessions are ad-free; the ad SDK does not start and no consent form appears before that |
| Frequency   | At most 1 ad per 3 finished sessions, at least 20 minutes apart, at most 2 per UTC day                       |
| Sound       | Ads start muted                                                                                              |
| Content     | Rated T or lower, never mature; sensitive categories are blocked in AdMob                                    |

Ads never appear before or during a lesson, after an answer or mistake, when the learner continues with another lesson,
after an early exit, or in stories, dictionary, placement, progress and settings. Hints, lessons and progress are never
exchanged for ads. Without a network or a loaded ad the app continues at once, with no waiting or placeholder. Saves
finish
before an ad can open. Consent follows Google UMP where it is required, and Settings keeps a way to change it. PC builds
have
no ads.

## Scope

Current inventory is recorded in `VALIDATION.md`; it is not a completion criterion. Не делать многопользовательский
режим, облако, магазин, игровые локации, кастомные аватары, полноценную ML-модель оценки акцента, генерацию уроков на
лету. AI-собеседник и ASR не одобрены для реализации в V2 (ADR-001/ADR-002); добровольная речь и сравнение с видимым
образцом остаются ручными, запись/прослушивание записи требуют микрофонного доступа платформы, но не требуют ASR или
сети. Пересматривать решения только при конкретной повторяющейся потребности, подтверждённой использованием V1. V2
только после личного использования.

## Full A1–B2 course completion gate

The full course means the complete, validated core route for the project's stated adult everyday and work communication
scope across A1, A2, B1 and B2. It does not mean coverage of every CEFR descriptor, official CEFR certification, A0
preparation, or optional C1. A lesson/exercise count is not a completion criterion; set production quantities only after
the outcome map and gap analysis are approved.

The intended A1–B2 outcomes, CEFR descriptor anchors, prerequisites, required practice/evidence channels, transfer
contexts, exclusions and current gaps are maintained in `docs/COURSE_OUTCOME_MATRIX.md`. This planning matrix is not a
proficiency certification and does not claim that current content already meets every outcome.

Mark the course content-complete only when gates 1–5 have recorded evidence. Learner-trial research is excluded from the
current project scope by explicit user decision; this does not create user-validation evidence.

1. **Outcome map:** An approved coverage matrix lists the intended can-do outcomes for each of A1, A2, B1 and B2, links
   each outcome to relevant CEFR descriptors, and records its sequence, prerequisites, practical context and required
   skill channels. Every in-scope outcome is taught and assessed; excluded descriptor areas are named rather than
   implied to be covered.
2. **Balanced skill coverage:** The matrix and authored content provide level-appropriate reading, listening, writing,
   spoken production and interaction where relevant to the outcome. Listening and speaking remain distinct outcome
   channels, but the user's scope decision waives lesson recordings, playback-gated listening, mapped spoken activities
   and manual audio checks for current task/release work. Their matrix rows remain `Gap`; this waiver does not establish
   those abilities or permit a full-course completion claim. Reading a transcript is not listening evidence; recognition
   choices are not independent production or speaking evidence. Do not claim a skill for which the course has no
   validated activity. **Listening scope decision (LE-152):** listening is excluded from all current coverage, level and
   completion claims. The course ships no listening pack: authored content may not use the `Listening` exercise mode or
   evidence channel, transcripts are reading practice, and offline system-voice playback of a term is a pronunciation
   aid that creates no evidence. Listening returns only as a separate pack with its own audio provenance, an automated
   audio check and its own validation record.
3. **Practice and transfer:** Every core outcome has authored practice that can produce independent evidence in its
   appropriate channel and a later opportunity to use it in a different context. Delayed recall and transfer are tracked
   separately from recognition and assisted answers; mastery claims follow the evidence rules in
   `03_LEARNING_DESIGN.md`.
4. **Authored content and validation:** Every learner-facing unit and exercise has clear English, an accurate Russian
   explanation, an unambiguous prompt, explicitly authored valid alternatives, an appropriate neutral adult context and
   meaningful feedback. Automated content validation passes; released content is `validated` or carries an optional,
   truthful evidence status, and no `draft` content is available in the course route. Editorial and native-speaker
   review are not required for publication or course completion and are never claimed without evidence.
5. **Media and provenance:** Lesson audio is not required in the current scope, and recording/transcript/intelligibility
   checks are not LE-126 or current release gates. No listening evidence may be claimed without an actual listening
   activity. Do not add third-party media without recording its source and redistribution terms in `ASSETS.md`; the
   current scope decision does not clear any removed or unverified assets. Required course content does not depend on an
   unverified network speech endpoint.
6. **Learner-evidence limitation (not a LE-125 blocker):** The project will not conduct real-participant learner trials
   or collect session-level trial findings under the current scope. The user will not provide separate confirmation of
   actual learner delayed recall or transfer; do not seek or infer that confirmation. Keep those outcomes explicitly
   unverified. Structural checks may verify authored opportunities and stable context mappings only; they do not prove
   that learners used or retained the language. This scope decision removes user confirmation as a prerequisite for
   LE-125 content-task closeout, but does not satisfy the evidence gates above or establish course completion. Do not
   claim user-tested usability, interest, fatigue, critical-issue absence or delayed transfer from learner feedback.
   Automated checks and product-owner use are not substitutes for participant evidence.

This is a course-content gate, not a release gate. Release readiness additionally requires the applicable Unity build,
save/persistence, offline, UI and platform checks recorded in `07_ROADMAP.md` and `VALIDATION.md`. Unit and exercise
totals may be reported as inventory, but cannot substitute for gates 1–5. Course completion does not imply learner
validation.

## Успех продукта

Learner trials and collection of participant-session findings are explicitly out of current scope. Interest, fatigue,
repeated false rejections and skill transfer based on actual user data remain unverified; do not infer these results
from
automated checks, content inventory or developer use. If the user changes the research scope, document its evidence
separately.