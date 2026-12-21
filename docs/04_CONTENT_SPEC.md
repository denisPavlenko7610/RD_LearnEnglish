# 04. Контент: спецификация и первая программа

## Формат урока

Одна понятная цель: `Я могу попросить коллегу уточнить задачу`. Контекст (1–2 предложения), модель (1–3 реплики), короткое объяснение на русском, 2–4 активности разных форматов, маленькое применение. Отдельные варианты для будущего recall/transfer. Сложность текста и фоновых слов соответствует целевой аудитории. Не показывать целевой ответ в вопросе на recall. Не использовать предложения, которые носитель языка не сказал бы в указанной ситуации.

Реальная задача встраивается в существующую практику как authored open-response exercise. В контексте явно перечислите intent rubric: нужные факты, действия и запрос/следующий шаг. Добавьте целые модельные сообщения для сравнения; точное совпадение может использовать обычную политику ответа, но другой непустой текст должен идти в нейтральную self-check без автоматической проверки грамматики или ключевых слов и без учебной попытки. Не сохраняйте сырой текст.

### Контент первого среза

| ID | Уровень-ориентир | Цель | Язык | Миссия / перенос |
|---|---|---|---|---|
| L01 | A2 | Попросить повторить | Could you say that again?; a bit slower | Не услышал адрес / коллегу |
| L02 | A2 | Договориться о времени | Are you free...?; Does ... work for you? | Встреча / визит |
| L03 | A2 | Перенести встречу | Could we move it to...?; reschedule | Звонок / запись |
| L04 | A2 | Рассказать, что случилось | Past Simple; yesterday; ago | Потерянная посылка / баг |
| L05 | A2/B1 | Объяснить проблему | The problem is...; It doesn't work when... | Поддержка / QA |
| L06 | B1 | Рассказать о прогрессе | I've fixed...; I haven't finished... yet | Daily meeting / домашние дела |
| L07 | B1 | Уточнить требования | What do you mean by...?; Do you mean...? | Тикет / заказ |
| L08 | B1 | Предложить решение | We could...; What if...? | Дизайн решения / планы |
| L09 | B1 | Пояснить причину | because; so; although | Почему изменил решение |
| L10 | B1 | Рассказать об опыте | I've worked with...; I worked on... | Интервью / знакомство |
| L11 | B1 | Вежливо не согласиться | I see your point, but...; I'm not sure... | Code review / бытовое решение |
| L12 | B1 | Подвести итог | So, the next step is...; I'll let you know | Итог созвона / обсуждения |

Шесть полноценных миссий: L02–03 (планы), L04–05 (инцидент), L06 (daily), L07–08 (уточнение задачи), L09–10 (интервью), L11–12 (согласование). Это прототип маршрута; остальные уровни и тематические курсы не удалять.

### Пример полноценного микроурока L06

**Цель:** рассказать, что уже сделал и что ещё не закончил. Новые конструкции: `I've fixed ...`, `I haven't ... yet`. Модель: Alex: `How's the build going?` — You: `I've fixed the crash, but I haven't tested the build yet.` Перевод: «Я исправил вылет, но пока не протестировал сборку». Объяснение: Present Perfect связывает выполненное действие с текущей ситуацией; `yet` часто в вопросах и отрицаниях. Если указан завершённый момент в прошлом, например yesterday, обычно нужен Past Simple.

| Шаг | Задание | Ответ / оценивание |
|---|---|---|
| Meet | Прочитай модель, прослушай реплику | Не оценивается |
| Recognise | Что уже сделано? | Crash fixed; выбор из 3 осмысленных вариантов |
| Build | «Я ещё не протестировал сборку» | I / haven't / tested / the / build / yet |
| Recall | «Я исправил проблему» (текущий статус) | I've fixed the problem. / I have fixed the problem. / I've fixed the issue. |
| Listening | Запись: `I've updated the UI, but I haven't checked it on mobile yet.` Что осталось? | Check/test it on mobile; выбор смысла без транскрипта |
| Use | Alex: `Can we send the build to QA now?` Ты исправил ошибку, но ещё не тестировал сборку. | Подходящее намерение: сообщить оба факта; образцы, допустимые варианты или self-check |
| Transfer | На другой день: «Я отправил письмо, но ещё не получил ответ» | I've sent the email, but I haven't received a reply yet. / допустимые парафразы |

Ошибка `I have fixed it yesterday`: объяснить только yesterday + Past Simple, дать отдельный контраст `I fixed it yesterday`. Не считать эту форму ошибочной в контексте, где пользователь уместно использовал Past Simple. Если целью является конкретная грамматика, заранее сформулировать ограничение.

### Пример миссии M03 — Daily stand-up

- Вводная: ты Unity Developer. Вчера обнаружил сбой, сегодня исправил, тестирование впереди. Цель — сообщить статус и следующий шаг.
- NPC Alex: `Morning! How's the crash fix going?` Состояния: fixed, notTested, nextStep.
- Действие 1: `I've fixed the crash.` / `The crash is fixed.` — обе реплики сообщают факт; первая дополнительно проверяет целевую форму, если она была явно запрошена.
- Alex: `Great. Have you tested the build yet?` Действие 2: `Not yet. I'll test it this morning.` / `No, I haven't. I'll test it today.`
- При неопределённом ответе: `Just to confirm: is the build ready for QA?` Дать подсказку «Сообщи, что тестирование ещё не завершено».
- Alex: `Sounds good. Let me know when it's ready.` Действие 3: `Sure, I'll let you know.`
- Завершение: «Ты потренировал сообщение о статусе и следующем шаге»; «самостоятельно» только по реальным независимым ответам. Перенос через 3–7 дней — статус домашнего дела или подготовки поездки.

## Story content and progress

`StoryContent.json` contains a `stories` array of `StoryDefinition` records. A story has a stable ID, `story-v1` content version, title, intended level (A1–B2, with optional C1 extension), publication status, and four to six ordered episodes. Status is one of `draft`, `validated`, `reviewed`, `native`, or `trialled`; all structurally validated non-draft stories appear in the reader. `reviewed`, `native` and `trialled` are optional factual labels and are not publication requirements. Each episode has a stable ID, English narrative text, optional validated `audioId`, zero or more Russian term/meaning glosses, and zero to three optional choices with stable IDs and display text. A choice is not an answer key or a branch gate; the next ordered episode is always available. Word targets count the complete story, not one episode: 60–120 at A1, 100–180 at A2, 100–200 at B1, 150–260 at B2 and 180–320 at C1. The validator enforces these ranges and at least two non-draft stories per level.

Reader progress is stored separately from authored content and learning profiles in the version-1 `story-progress-v1` save slot. It records the current/resume episode, completion state and UTC timestamps only; it does not store a quiz result, mastery evidence or selected choices. Completed stories reopen from the beginning and can be reread without clearing their completion record. Missing optional audio never blocks reading or progression.

### История S01 — The missing parcel (A2/B1)

Эпизод 1: `Maya was expecting a parcel on Tuesday. The delivery app said it had arrived, but there was nothing at her door. She checked the photo. The door in the picture was blue. Hers was green. She sent a message to her neighbour.`

Вопрос смысла: почему Maya написала соседу? (Посылку могли доставить не туда.) Полезные chunks: `I was expecting...`, `It looks like...`, `Could you check...?` Дальше выбрать вежливое сообщение соседу; следующий эпизод открывается без обязательного правильного ответа. Эпизоды: фотография → сосед → ошибочный номер → сообщение курьеру → найденная посылка. Для A2 упростить `said it had arrived` до `showed "Delivered"`. Для B1 оставить естественный вариант и при необходимости объяснить.

## Шаблон интересного и неоднотипного курса

Каждая 5–10 минутная сессия должна смешивать не более одной новой синхронной трудности с понятным входом. Базовая форма одной темы:

1. **Situation** — 2–4 предложения о реальной бытовой или рабочей задаче.
2. **Model** — 1–3 естественные реплики с одной видимой целью.
3. **Meaning** — короткое русское объяснение и 1–2 примера употребления.
4. **Guided practice** — choice, assembly или matching без наказания за ошибку.
5. **Independent recall** — typed/cloze/correct model in a different stable context.
6. **Transfer** — другое место или человек, без повторения той же реплики.

Не делать весь маршрут «под разработчиками». Карта тем должна расти по доменам и постепенно усложняться:

| Уровень | Новые темы и социальные ситуации | Языковая опора | Примерный итог |
|---|---|---|---|
| A1 | семья, дом, еда, парк, погода, проезд, магазин, знакомство | be, Present Simple, can, basic questions, quantities | попросить, назвать, объяснить простой факт |
| A2 | потерянная вещь, ремонт, пикник, сосед, запись, возврат, поездка, волонтёрство | Past Simple, going to, Present Perfect, can/could/may | договориться, описать проблему, сообщить ход и следующий шаг |
| B1 | общий проект, хобби-группа, история похода, спорные планы, здоровье, культура, работа | Present Perfect, past narrative, conditionals, politeness, collocations | участвовать в коротком разговоре и написать связное сообщение |
| B2 | аргумент, компромисс, культурные различия в общении, сложные инструкции, отчёт, программа, советы | nuance, hedging, emphasis, passive, relative clauses, reported speech | сопоставить варианты, обосновать позицию, резюмировать и договориться |
| C1 | тон, регистр, имплицитный смысл, источники, академическое/профессиональное сравнение | precision, concessions, discourse markers, reformulation | читать сложно структурированный текст и выражать почти точный смысл |

Для интереса использовать повторяющихся героев и реальные микроситуации: забытые ключи, громоздкий зонт, закрытый парк, неработающий самокат, соседский пикник, книга на полке с неверной наклейкой, тёплая неудачная встреча в кафе. Юмор должен быть мягким и без агрессии:

- **A1:** Maya берёт маленький зонтик в день, когда Sam приносит зонт больше неё.
- **A2:** Leo пять минут ищет ключи, а они лежат под кошачьей кроваткой.
- **B1:** соседская группа готовит сюрприз, но одна табличка случайно оказывается на виду.
- **B2:** организация обеда выбирает тихую комнату и выясняет, что в ней вдвое меньше стульев.

Жанровый набор на один месяц или блок:

| Жанр | Коммуникативная цель | Формат |
|---|---|---|
| короткая история | понять людей и проблему | 4–6 эпизодов, optional audio |
| разговорная карта | действовать в диалоге | mission 3–6 узлов |
| микродокумент | получить факт из текста | notice, message, schedule, instructions |
| бытовая инструкция | выполнить последовательность | number, before/after, conditions |
| мнения | защитить практический выбор | reason + example + limitation |
| письмо/сообщение | достигнуть точного intent | exact model + neutral self-check |

Не превращать это в коллекционную механику и не вводить streak punishment. Интерес создают смена контекста, узнаваемые герои, конкретная человеческая проблема и ограниченная цель сессии.

## Практическая программа расширения: A1–B2 с заделом на C1

Программа растёт по спирали: один новый элемент трудности, знакомый формат, новая жизненная ситуация и отдельный перенос в другой контекст. CEFR-метки описывают intended difficulty контента, а не сертификат уровня. Один урок даёт фразу, которую можно применить уже сегодня; один блок повторяет навык в другой теме, а не тем же текстом.

| Этап | Ведущая цель | Типовой блок | Примерный итог |
|---|---|---|---|
| A1 | быстрые победы в сразу понятных ситуациях | заказ, ключи, погода, дорога, цена, простое знакомство | попросить, назвать, подтвердить, объяснить простой факт |
| A2 | рутинные задачи и маленькие неожиданности | потерянная вещь, возврат, перенос времени, поездка, поломка, сосед | описать проблему, уточнить, договориться, сообщить следующий шаг |
| B1 | связная everyday-коммуникация | хобби-группа, поход, кафе, здоровье без медсоветов, сообщение, мнение | рассказать историю, объяснить причину, вежливо не согласиться |
| B2 | уверенный выбор и аргумент | компромисс, отзыв, инструкция, отчёт, сравнение вариантов, совет | сопоставить варианты, обосновать позицию, резюмировать договорённость |
| C1 groundwork | точность и оттенки, без отдельного полного курса | переформулировка, смягчение, уступка, регистр, имплицитный смысл | сказать почти точную мысль и объяснить ограничение без жёсткой оценки |

В каждом блоке чередовать домены: быт и еда, поездки и город, покупки и сервисы, здоровье как языковой сценарий, хобби и досуг, общение и сообщество, работа и технология, идеи и мнения. Не делать блок только про разработку. Текст считается годным, если у него есть полезная цель, одна живая деталь, понятный выход и перенос навыка в новую ситуацию.

Юмор — только ситуационный: нелепый таймер, зонт больше человека, ключи под кошачьей кроваткой, табличка, случайно оставленная на виду. Нельзя смеяться над человеком, акцентом, внешностью, возрастом, происхождением или уровнем языка. Тёплая неловкость лучше грубой шутки.

### Переписанный микроурок L06 — статус без разработки

**Цель:** сказать, что уже сделано и что всё ещё не сделано.
**Целевые модели:** `I've packed...`, `I haven't ... yet`.
**Ситуация:** “You are leaving for a short trip in 20 minutes. Your friend texts: `Are you ready?`”
**Модель:** `I've packed my bag, but I haven't found my passport yet.`

| Этап | Задание | Пример / критерий |
|---|---|---|
| Meet | короткая ситуация и телефонное сообщение | без длинного вступления |
| Recognise | что уже сделано? | bag packed; passport not found |
| Build | собрать фразу | `I / haven't / charged / my / phone / yet` |
| Recall | русский стимул: «Окно закрыл, но свет ещё не выключил» | `I've closed the window, but I haven't turned off the light yet.` |
| Listening | `I've updated the plan, but I haven't checked the platform yet.` | понять, что именно не проверено |
| Use | друг спрашивает, можно ли уже выходить | ответить статусом и следующим шагом |
| Transfer | «Резюме отправлено, ответ ещё не пришёл» | `I've sent my CV, but I haven't received a reply yet.` |

Ошибка `I have found it yesterday`: с finished time `yesterday` используется `I found it yesterday`. Present Perfect здесь нужен для результата, важного сейчас, а не для законченного времени в прошлом.

### Переписанная миссия M03 — живой статус и следующий шаг

Тот же навык `status + next step`, но вместо автомобильного баг-репорта — обычная человеческая заминка.

- Goal: Сообщить статус и следующий шаг спокойно и ясно.
- Role: Member of a small group.
- Intro: “You promised to send the event photos today. The photos are ready, but the message is still in drafts because your cat sat on the keyboard.”
- Alex: `Morning! How's it going with the photos?` -> `I've prepared the photos.` / `The photos are ready.`
- Alex: `Great. Have you sent them to the group yet?` -> `Not yet. I'll send them this morning.` / `I haven't sent them yet. I'll send them after this call.`
- Alex: `Thanks. People are asking for them.` -> `Sure, I'll let you know when they're sent.` / `No problem. I'll message you as soon as I send them.`

Лёгкий юмор не меняет communicative goal: статус остаётся точным, а следующий шаг — конкретным.

### Готовые текстовые заготовки

A1, кафе: `Hi! A coffee, please.` / `And a bottle of water, please.` Перенос: `One ticket, please.`

A2, опоздание: `Sorry, I'm running late. I'll be there in ten minutes.` Микро-деталь: `My keys were in my hand. I checked my bag twice.` Перенос: сообщение курьеру, другу или коллеге.

B1, миссия `mission.city.lost-headphones`: потерянные наушники на станции; нужно сказать, что утеряно, описать чехол и подтвердить деталь.

B1, история `story.s04.quick-dinner`: герой обещает «быстрый ужин», рецепт из пяти минут оказывается на двенадцать шагов, а самый полезный совет звучит как `Step one: do not believe the word "quick".`

B2, миссия `mission.leisure.weekend-plan-compromise`: один хочет долгую прогулку, другой — спокойный день; нужно признать чужое желание, предложить короткий вариант и зафиксировать запасной план. Новые тексты остаются в черновиках до прохождения content validation.

C1 groundwork, переформулировка: `That came out wrong. What I mean is that the plan is good, but the timing is risky.` Полезные chunks: `To be fair...`, `I'm not against it; I'm just worried about...`, `Maybe a better way to put it is...`

### Банк живых выражений

- A1: `Excuse me.`, `Can you help me?`, `How much is it?`, `I'm looking for...`, `That's fine.`
- A2: `I'm running late.`, `Could we change the time?`, `I didn't catch that.`, `It doesn't work.`, `Let me check.`
- B1: `That makes sense.`, `I ended up...`, `It turned out...`, `Just in case...`, `I'll get back to you.`
- B2: `I see your point, but...`, `It depends.`, `The main issue is...`, `To be honest,...`, `We might need a backup plan.`
- C1 groundwork: `What I mean is...`, `I'd put it differently.`, `It's not ideal, but it'll do.`, `There's a slight difference between...`

Идиомы и пословицы вводить редко, только когда смысл прозрачен и нужен в сценарии: `better late than never` (B1), `a bit of a mess` (B1), `get the hang of it` (B2).

## Placement probes

`Curriculum.json` keeps optional skill probes in `placementProbes`, separate from the scored reading/grammar/vocabulary placement items. The current pilot has exactly one `writing` probe for each tested level A1–B2; each has a stable ID, Russian prompt and authored English `samples`. The learner's text is transient and compared only with those complete samples using the project's exact normalization; an unmatched response is not marked wrong and neither response changes the suggested level, skill progress or mastery.

A `listening` probe is outside the current task/release scope; no recording, playback gate or manual audio check is required, and its absence is not a blocker. The current pilot contains no listening probe and its listening outcomes remain `Gap`. Speaking is a local self-report only: do not record, save or treat it as evidence. If a separate future scope adds third-party media, document its source and redistribution permission in `ASSETS.md` before inclusion.

## Skill-variant schema sketch (not a copyable current asset)

For copyable templates that match the current `Curriculum.json`, `MissionContent.json`, and `AudioManifest.json` structures, use `CONTENT_AUTHORING_TEMPLATES.md`. The following example is a conceptual skill variant only; it is not a complete current asset record.

```json
{
  "id": "b1.work.status.recall.v1",
  "primarySkillId": "chunk:have_not_yet",
  "exposureSkillIds": [],
  "contextId": "work.qa.status",
  "lessonId": "b1.work.status.lesson.06",
  "mode": "TypedRecall",
  "stage": "recall",
  "prompt": "Скажи, что пока не протестировал сборку.",
  "context": "Коллега спрашивает о текущем статусе.",
  "answers": ["I haven't tested the build yet.", "I have not tested the build yet."],
  "hint": "Начни с I haven't...",
  "explanation": "Yet подчёркивает, что действие пока не выполнено.",
  "difficulty": 2,
  "estimatedSeconds": 35,
  "audioId": "model.b1.work.status.not_tested",
  "tags": ["work", "status"],
  "status": "reviewed"
}
```

Unit, Skill, Exercise, Mission and Story content use separate purpose-specific packs with stable IDs. `primarySkillId` contains exactly one ID; exposure skills receive no evidence for an answer. Different meanings of one lemma are separate SkillItems with different IDs. `audioId` is optional for typed exercises and required for listening. Answer variants must list only acceptable responses for the specific exercise; enumerate valid contractions and paraphrases explicitly. An open-response `SelfCheck` variant may also list full-utterance `intentAlternatives`; these are exact authored examples of the same communicative intent, not keywords. Compare them with the standard answer normalization only: an exact match is accepted, while an unlisted response requests self-check and shows the model and all authored examples without a grammar score or red incorrect state. A separate learner self-report is stored only as `SelfReported` evidence in `SelfCheck` mode; it is not answer correctness, recall, transfer or mastery. Never use keyword matching to score free text. Recognition Choice records only its primary skill. Authored Matching variants contain three or four pairs; each pair has a distinct `skillId` referenced by its lesson, and normalized left/right labels are unique. Evaluate each selected pair independently as Correct, Incorrect or Skipped against its authored option; a result applies only to that pair's skill, and Matching never establishes independent recall. Assembly is supported production, not recognition or independent recall. Legacy pairs remain unmapped in `LegacyCurriculumAdapter`; do not infer skill IDs from pair text or legacy exercise metadata. Each MissionNode defines its intent, allowed next nodes, example, hint and fallback. Transfer requires an independent correct answer with a non-empty `contextId` not previously recorded for that skill; prompt variation alone does not establish a new context. The adapter preserves legacy prompts, alternatives, review contexts and transfer intent but does not infer skill links, stable contexts or `audioId` from legacy fields.

Mission content uses `MissionDefinition` with an ID, goal, role, introduction, explicit start/final node IDs, one or two primary skill IDs, stable context ID, estimated duration, and three to six nodes. Each interactive node has an NPC line, learner prompt, hint, fallback node ID, and one to three intent transitions. Each transition maps a catalogued `intent` skill ID to a node ID and contains one to six unique, complete authored English response alternatives; exact normalized matches alone select that intent. The final node contains only the NPC finale line. The fallback target's NPC line supplies the clarification, so fallback does not add an extra unbounded dialogue turn. All nodes must be reachable from the start and lead to the single finale; every reference must resolve and the combined intent/fallback graph must be acyclic.

`Assets/_Project/Content/Resources/MissionContent.json` is the current limited authored pilot bundle. Each entry pairs a mission definition with a separate typed-recall/listening transfer variant in a different stable context. The bundle is validated at Boot and by `Tools/Validate-Content.py`; `validated` status records structural/content checks and does not certify proficiency or learning outcomes. No raw learner response is part of authored mission content or checkpoint history.

`ContentPackManifest.json` versions the resource bundle and maps units, skills, variant sources, missions and audio separately. For compatibility, legacy unit exercises remain inside `Curriculum.json`, and mission transfer variants remain alongside missions in `MissionContent.json`. Draft units, variants, missions and mission transfers are excluded from Today/ReviewOnly; non-draft content must pass automated validation before publication. Editorial or native-speaker review is not required. ManualPractice remains a separate authored-unit flow and is not changed by the Today publication gate.

The current runtime pilot uses a separate `LegacyProfileMappingManifest.json` with four explicit `exerciseId` → `skillId`/`contextId` links for two appointment skills. These mappings are authored independently from legacy `senseId`, IDs and prompt text; mapped exercise IDs are excluded from the legacy Today candidate pool. The pilot is limited and is not a complete course catalog.

## Content authoring and validation

Authored curriculum data lives under `Content/` at the repository root: one `Content/Units/<unit-id>.json` file per
unit, the route order in `Content/Course.json`, and the placement check in `Content/Placement.json` and
`Content/PlacementProbes.json`. Lesson numbers, stages, sense IDs and distractors are stored in the unit files. Run
`python Tools/Build-Content.py` after editing them. The command assembles `Curriculum.json` in route order, refuses a
unit file missing from `Course.json` or a build that would drop a published exercise ID, and validates the candidate
before replacing the catalogue. `python Tools/Build-Content.py --check` fails when the catalogue differs from the
sources. Maintain localization
directly in `UIStrings.json`. The build reads and validates it alongside mission, skill and story resources.

Use the copyable schemas and validation guidance in `CONTENT_AUTHORING_TEMPLATES.md`. Editorial and native-speaker review are not required for publication or course completion.

1. Define one observable goal and 1–3 language targets. Write the model and contexts before exercises.
2. Author clear English, accurate Russian meaning, unambiguous prompts, explicit accepted alternatives, level-appropriate material, neutral adult context, useful feedback and no answer leakage. AI is a drafting aid, not a guarantee of content accuracy.
3. Lesson-audio creation and manual pronunciation, intelligibility or transcript checks are outside the current scope and are not task or release gates. Do not treat absent recordings or unperformed audio checks as blockers. If third-party media is separately added later, record its source and redistribution permission in `ASSETS.md` before inclusion.
4. Run automated validation for JSON, IDs, references, stages, alternatives, contexts, mission reachability/cycles, audio links, localization and project assets.
5. Set `validated` only after automated validation passes. `reviewed`, `native` and `trialled` are optional factual labels and may be used only when their evidence exists; they are not required next steps. Keep unresolved material at `draft` and do not put drafts in Today/ReviewOnly.

## Контент после MVP

Повседневное: знакомство, покупки, возврат, бытовые проблемы, поездки, эмоции и мнение, звонки, договорённости, здоровье (языковые сценарии без медицинских советов). Работа: CV, опыт, архитектура, баг-репорт, требования, срок, оценки, компромиссы, конфликт, документация, code review, созвон, переписка. Развлечения: игры, короткие истории, фильмы без копирования защищённых диалогов, обсуждение идей. Создавать блоками по 6 уроков, а не сразу весь курс.
