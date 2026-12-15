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

`StoryContent.json` contains a `stories` array of `StoryDefinition` records. A story has a stable ID, `story-v1` content version, title, intended level (A1–B2, with optional C1 extension), publication status, and four to six ordered episodes. Status is one of `draft`, `validated`, `reviewed`, `native`, or `trialled`; only `reviewed`, `native` and `trialled` stories appear in the reader, while `validated` records structural checks only. Each episode has a stable ID, English narrative text, optional validated `audioId`, zero or more Russian term/meaning glosses, and zero to three optional choices with stable IDs and display text. A choice is not an answer key or a branch gate; the next ordered episode is always available. The B1 pilot target is 100–200 words across the complete story, not per episode.

Reader progress is stored separately from authored content and learning profiles in the version-1 `story-progress-v1` save slot. It records the current/resume episode, completion state and UTC timestamps only; it does not store a quiz result, mastery evidence or selected choices. Completed stories reopen from the beginning and can be reread without clearing their completion record. Missing optional audio never blocks reading or progression.

### История S01 — The missing parcel (A2/B1)

Эпизод 1: `Maya was expecting a parcel on Tuesday. The delivery app said it had arrived, but there was nothing at her door. She checked the photo. The door in the picture was blue. Hers was green. She sent a message to her neighbour.`

Вопрос смысла: почему Maya написала соседу? (Посылку могли доставить не туда.) Полезные chunks: `I was expecting...`, `It looks like...`, `Could you check...?` Дальше выбрать вежливое сообщение соседу; следующий эпизод открывается без обязательного правильного ответа. Эпизоды: фотография → сосед → ошибочный номер → сообщение курьеру → найденная посылка. Для A2 упростить `said it had arrived` до `showed "Delivered"`. Для B1 оставить естественный вариант и при необходимости объяснить.

## Placement probes

`Curriculum.json` keeps optional skill probes in `placementProbes`, separate from the scored reading/grammar/vocabulary placement items. The current pilot has exactly one `writing` probe for each tested level A1–B2; each has a stable ID, Russian prompt and authored English `samples`. The learner's text is transient and compared only with those complete samples using the project's exact normalization; an unmatched response is not marked wrong and neither response changes the suggested level, skill progress or mastery.

A `listening` probe may be authored only with a manifest `audioId` whose source and redistribution license are verified, plus a prompt, four unique options and one exact answer. The UI accepts a response only after playback reports `Started`; a missing or failed recording hides the choices and leaves the probe skippable. Speaking is a local self-report only: do not record, save or treat it as evidence. The current pilot contains no listening probe because existing audio provenance and licenses remain unverified.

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

`Assets/_Project/Content/Resources/MissionContent.json` is the current limited authored pilot bundle. Each entry pairs a mission definition with a separate typed-recall/listening transfer variant in a different stable context. The bundle is validated at Boot and by `Tools/Validate-Content.py`; `validated` status here records structural/content checks only, not native-speaker or pedagogical review. No raw learner response is part of authored mission content or checkpoint history.

`ContentPackManifest.json` versions the resource bundle and maps units, skills, variant sources, missions and audio separately. For compatibility, legacy unit exercises remain inside `Curriculum.json`, and mission transfer variants remain alongside missions in `MissionContent.json`. Draft units, variants, missions and mission transfers are excluded from Today/ReviewOnly; `validated` records structural checks only and does not imply editorial approval. ManualPractice remains a separate authored-unit flow and is not changed by the Today publication gate.

The current runtime pilot uses a separate `LegacyProfileMappingManifest.json` with four explicit `exerciseId` → `skillId`/`contextId` links for two appointment skills. These mappings are authored independently from legacy `senseId`, IDs and prompt text; mapped exercise IDs are excluded from the legacy Today candidate pool. The pilot is limited and is not a reviewed or complete course catalog.

## Editorial process

Use the copyable schemas and gates in `CONTENT_AUTHORING_TEMPLATES.md`.

1. Define one observable goal and 1–3 language targets. Write the model and contexts before exercises.
2. Review English naturalness, Russian meaning, ambiguity, explicit accepted alternatives, level fit, neutral adult context, useful feedback, and answer leakage. AI is a drafting aid, not a language-review guarantee.
3. Create audio only from approved text. Manually check pronunciation, prosody, intelligibility and transcript alignment; record source, voice/version, license and redistribution permission.
4. Run automated validation for JSON, IDs, references, stages, alternatives, contexts, mission reachability/cycles, audio links, localization and project assets.
5. Record real review and trial evidence before setting `reviewed`, `native`, or `trialled`. `validated` means structural checks only; `native` requires actual native-speaker review, and `trialled` requires real learners. Keep unsupported content at `draft` and do not put drafts in Today/ReviewOnly.

## Контент после MVP

Повседневное: знакомство, покупки, возврат, бытовые проблемы, поездки, эмоции и мнение, звонки, договорённости, здоровье (языковые сценарии без медицинских советов). Работа: CV, опыт, архитектура, баг-репорт, требования, срок, оценки, компромиссы, конфликт, документация, code review, созвон, переписка. Развлечения: игры, короткие истории, фильмы без копирования защищённых диалогов, обсуждение идей. Создавать блоками по 6 уроков, а не сразу весь курс.
