# 04. Content: specification and initial curriculum

## Lesson format

Use one clear objective: `I can ask a colleague to clarify a task.` Include context (1–2 sentences), a model (1–3 lines), a brief Russian explanation, 2–4 activities in different formats and a small application task. Author separate variants for future recall/transfer. Match text and background-vocabulary difficulty to the intended audience. Do not reveal the target answer in a recall prompt. Do not use sentences that a native speaker would not say in the given situation.

Integrate a real-world task into existing practice as an authored open-response exercise. Explicitly list the intent rubric in the context: required facts, actions and a request/next step. Include complete model messages for comparison; an exact match may use the normal answer policy, but any other non-empty text must go to neutral self-check without automated grammar or keyword checks and without creating a learning attempt. Do not store raw text.

## Story content and progress

`StoryContent.json` contains a `stories` array of `StoryDefinition` records. A story has a stable ID, `story-v1` content version, title, intended level (A1–B2, with optional C1 extension), publication status, and four to six ordered episodes. Status is one of `draft`, `validated`, `reviewed`, `native`, or `trialled`; all structurally validated non-draft stories appear in the reader. `reviewed`, `native` and `trialled` are optional factual labels and are not publication requirements. Each episode has a stable ID, English narrative text, zero or more Russian term/meaning glosses, and zero to three optional choices with stable IDs and display text. A choice is not an answer key or a branch gate; the next ordered episode is always available. Word targets count the complete story, not one episode: 60–120 at A1, 100–180 at A2, 100–200 at B1, 150–260 at B2 and 180–320 at C1. The validator enforces these ranges and at least two non-draft stories per level.

Reader progress is stored separately from authored content and learning profiles in the version-1 `story-progress-v1` save slot. It records the current/resume episode, completion state and UTC timestamps only; it does not store a quiz result, mastery evidence or selected choices. Completed stories reopen from the beginning and can be reread without clearing their completion record.

### Story S01 — The missing parcel (A2/B1)

Episode 1: `Maya was expecting a parcel on Tuesday. The delivery app said it had arrived, but there was nothing at her door. She checked the photo. The door in the picture was blue. Hers was green. She sent a message to her neighbour.`

Comprehension question: Why did Maya message her neighbour? (The parcel may have been delivered to the wrong address.) Useful chunks: `I was expecting...`, `It looks like...`, `Could you check...?` Next, let the learner choose a polite message to the neighbour; the next episode opens without requiring a correct answer. Episodes: the photo → the neighbour → the wrong number → a message to the courier → the parcel is found. For A2, simplify `said it had arrived` to `showed "Delivered"`. For B1, keep the natural version and explain it if needed.

## Varied and engaging course template

Each 5–10-minute session should introduce no more than one new simultaneous challenge alongside comprehensible input. A basic topic sequence:

1. **Situation** — 2–4 sentences about a real everyday or work-related task.
2. **Model** — 1–3 natural lines with one clear purpose.
3. **Meaning** — a brief Russian explanation and 1–2 usage examples.
4. **Guided practice** — Choice, Assembly or Matching without penalizing errors.
5. **Independent recall** — typed/cloze/correct model in a different stable context.
6. **Transfer** — a different place or person, without repeating the same line.

Do not make the entire route “for developers.” Expand the topic map across domains and increase difficulty gradually:

| Level | New topics and social situations | Language scaffolding | Approximate outcome |
|---|---|---|---|
| A1 | Family, home, food, parks, weather, transport, shops, introductions | be, Present Simple, can, basic questions, quantities | Make a request, name something, explain a simple fact |
| A2 | Lost property, repairs, picnics, neighbours, appointments, returns, travel, volunteering | Past Simple, going to, Present Perfect, can/could/may | Make arrangements, describe a problem, explain progress and the next step |
| B1 | Shared project, hobby group, hiking story, differing plans, health, culture, work | Present Perfect, past narrative, conditionals, politeness, collocations | Take part in a short conversation and write a connected message |
| B2 | Argument, compromise, cultural differences in communication, complex instructions, reports, programs, advice | Nuance, hedging, emphasis, passive, relative clauses, reported speech | Compare options, justify a position, summarize and reach an agreement |
| C1 | Tone, register, implied meaning, sources, academic/professional comparison | Precision, concessions, discourse markers, reformulation | Read a complex text and express a nearly exact meaning |

Use recurring characters and realistic micro-situations to sustain interest: forgotten keys, an oversized umbrella, a closed park, a broken scooter, a neighbours’ picnic, a book with the wrong shelf label or an awkwardly warm café meeting. Keep humour gentle and non-aggressive:

- **A1:** Maya brings a small umbrella on a day when Sam brings one larger than she is.
- **A2:** Leo spends five minutes looking for his keys, which are under the cat’s bed.
- **B1:** A neighbours’ group prepares a surprise, but one sign is accidentally left in plain sight.
- **B2:** A lunch group chooses a quiet room and discovers it has half as many chairs as they need.

Genre mix for a month or learning block:

| Genre | Communicative goal | Format |
|---|---|---|
| Short story | Understand people and a problem | 4–6 episodes |
| Conversation map | Act in a dialogue | Mission with 3–6 nodes |
| Micro-document | Find a fact in a text | Notice, message, schedule, instructions |
| Everyday instructions | Follow a sequence | Number, before/after, conditions |
| Opinions | Support a practical choice | Reason + example + limitation |
| Letter/message | Convey a specific intent | Exact model + neutral self-check |

Do not turn this into a collection mechanic or add streak penalties. Interest comes from changing contexts, familiar characters, a concrete human problem and a bounded session goal.

## Practical expansion plan: A1–B2 with a C1 extension

The curriculum follows a spiral: introduce one new element of difficulty in a familiar format, place it in a new real-life situation, then practise transfer in a different context. CEFR labels describe intended content difficulty, not a level certificate. Each lesson offers a phrase learners can use today; each block revisits a skill in another topic rather than repeating the same text.

| Stage | Primary goal | Typical block | Approximate outcome |
|---|---|---|---|
| A1 | Quick wins in immediately familiar situations | Ordering, keys, weather, directions, prices, simple introductions | Make a request, name something, confirm, explain a simple fact |
| A2 | Routine tasks and small surprises | Lost property, returns, rescheduling, travel, breakdowns, neighbours | Describe a problem, clarify, make arrangements, state the next step |
| B1 | Connected everyday communication | Hobby group, hike, café, health language without medical advice, messages, opinions | Tell a story, explain a reason, disagree politely |
| B2 | Confident choices and arguments | Compromise, review, instructions, report, comparing options, advice | Compare options, justify a position, summarize an agreement |
| C1 groundwork | Precision and nuance, without a separate full course | Rephrasing, softening, concession, register, implied meaning | Express a nearly exact idea and explain a limitation without harsh judgment |

Rotate domains in every block: daily life and food, travel and the city, shopping and services, health as a language scenario, hobbies and leisure, communication and community, work and technology, ideas and opinions. Do not make a block entirely about software development. A text is fit for use when it has a useful goal, one vivid detail, a clear learner response and an opportunity to transfer the skill to a new situation.

Use only situational humour: an absurd timer, an umbrella larger than its owner, keys under a cat’s bed or a sign accidentally left in plain sight. Never make fun of a person, accent, appearance, age, background or language level. Gentle awkwardness is better than a crude joke.

### Useful phrase bank

- A1: `Excuse me.`, `Can you help me?`, `How much is it?`, `I'm looking for...`, `That's fine.`
- A2: `I'm running late.`, `Could we change the time?`, `I didn't catch that.`, `It doesn't work.`, `Let me check.`
- B1: `That makes sense.`, `I ended up...`, `It turned out...`, `Just in case...`, `I'll get back to you.`
- B2: `I see your point, but...`, `It depends.`, `The main issue is...`, `To be honest,...`, `We might need a backup plan.`
- C1 groundwork: `What I mean is...`, `I'd put it differently.`, `It's not ideal, but it'll do.`, `There's a slight difference between...`

Introduce idioms and proverbs sparingly, only when their meaning is clear and they serve the scenario: `better late than never` (B1), `a bit of a mess` (B1), `get the hang of it` (B2).

## Placement probes

`Curriculum.json` keeps optional skill probes in `placementProbes`, separate from the scored reading/grammar/vocabulary placement items. The current pilot has exactly one `writing` probe for each tested level A1–B2; each has a stable ID, Russian prompt and authored English `samples`. The learner's text is transient and compared only with those complete samples using the project's exact normalization; an unmatched response is not marked wrong and neither response changes the suggested level, skill progress or mastery.

A `listening` probe is outside the current task/release scope; no recording, playback gate or manual audio check is required, and its absence is not a blocker. The current pilot contains no listening probe and its listening outcomes remain `Gap`. Speaking is a local self-report only: do not record, save or treat it as evidence. If a separate future scope adds third-party media, document its source and redistribution permission in `ASSETS.md` before inclusion.

## Skill-variant schema sketch (not a copyable current asset)

For copyable templates that match the current `Curriculum.json` and `MissionContent.json` structures, use `CONTENT_AUTHORING_TEMPLATES.md`. The following example is a conceptual skill variant only; it is not a complete current asset record.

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
  "tags": ["work", "status"],
  "status": "reviewed"
}
```

Unit, Skill, Exercise, Mission and Story content use separate purpose-specific packs with stable IDs. `primarySkillId` contains exactly one ID; exposure skills receive no evidence for an answer. Different meanings of one lemma are separate SkillItems with different IDs. Answer variants must list only acceptable responses for the specific exercise; enumerate valid contractions and paraphrases explicitly. An open-response `SelfCheck` variant may also list full-utterance `intentAlternatives`; these are exact authored examples of the same communicative intent, not keywords. Compare them with the standard answer normalization only: an exact match is accepted, while an unlisted response requests self-check and shows the model and all authored examples without a grammar score or red incorrect state. A separate learner self-report is stored only as `SelfReported` evidence in `SelfCheck` mode; it is not answer correctness, recall, transfer or mastery. Never use keyword matching to score free text. Recognition Choice records only its primary skill. Authored Matching variants contain three or four pairs; each pair has a distinct `skillId` referenced by its lesson, and normalized left/right labels are unique. Evaluate each selected pair independently as Correct, Incorrect or Skipped against its authored option; a result applies only to that pair's skill, and Matching never establishes independent recall. Assembly is supported production, not recognition or independent recall. Legacy pairs remain unmapped in `LegacyCurriculumAdapter`; do not infer skill IDs from pair text or legacy exercise metadata. Each MissionNode defines its intent, allowed next nodes, example, hint and fallback. Transfer requires an independent correct answer with a non-empty `contextId` not previously recorded for that skill; prompt variation alone does not establish a new context. The adapter preserves legacy prompts, alternatives, review contexts and transfer intent but does not infer skill links, stable contexts from legacy fields.

Mission content uses `MissionDefinition` with an ID, goal, role, introduction, explicit start/final node IDs, one or two primary skill IDs, stable context ID, estimated duration, and three to six nodes. Each interactive node has an NPC line, learner prompt, hint, fallback node ID, and one to three intent transitions. Each transition maps a catalogued `intent` skill ID to a node ID and contains one to six unique, complete authored English response alternatives; exact normalized matches alone select that intent. The final node contains only the NPC finale line. The fallback target's NPC line supplies the clarification, so fallback does not add an extra unbounded dialogue turn. All nodes must be reachable from the start and lead to the single finale; every reference must resolve and the combined intent/fallback graph must be acyclic.

`Assets/_Project/Content/Resources/MissionContent.json` is the authored mission bundle. Each entry pairs a mission definition with a separate typed-recall transfer variant in a different stable context. The bundle is validated at Boot and by `Tools/Validate-Content.py`; `validated` status records structural/content checks and does not certify proficiency or learning outcomes. No raw learner response is part of authored mission content or checkpoint history.

`ContentPackManifest.json` versions the resource bundle and maps units, skills, variant sources, and missions separately. For compatibility, legacy unit exercises remain inside `Curriculum.json`, and mission transfer variants remain alongside missions in `MissionContent.json`. Draft units, variants, missions and mission transfers are excluded from Today/ReviewOnly; non-draft content must pass automated validation before publication. Editorial or native-speaker review is not required. ManualPractice remains a separate authored-unit flow and is not changed by the Today publication gate.

The current runtime pilot uses a separate `LegacyProfileMappingManifest.json` with explicit `exerciseId` → `skillId`/`contextId` links (64 exercises for 22 skills). These mappings are authored independently from legacy `senseId`, IDs and prompt text; mapped exercise IDs are excluded from the legacy Today candidate pool. The pilot is limited and is not a complete course catalog.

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
4. Run automated validation for JSON, IDs, references, stages, alternatives, contexts, mission reachability/cycles, localization and project assets.
5. Set `validated` only after automated validation passes. `reviewed`, `native` and `trialled` are optional factual labels and may be used only when their evidence exists; they are not required next steps. Keep unresolved material at `draft` and do not put drafts in Today/ReviewOnly.

Every unit and exercise with Russian text needs a `localization` mark: `translate`, `rewrite` or `russian-only`. See "Explanation
languages" in [Technical design](06_TECH_DESIGN.md#explanation-languages).

## Content beyond MVP

Everyday life: introductions, shopping, returns, household problems, travel, emotions and opinions, calls, arrangements, and health as a language scenario without medical advice. Work: CVs, experience, architecture, bug reports, requirements, deadlines, estimates, trade-offs, conflict, documentation, code review, meetings and correspondence. Leisure: games, short stories, films without copying protected dialogue, and discussing ideas. Create six-lesson blocks rather than authoring the whole course at once.
