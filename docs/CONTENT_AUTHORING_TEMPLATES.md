# Content authoring templates

This guide provides copyable starting points for the current content assets. Replace every placeholder, keep new material at `draft` until the content validator passes, and publish validated content without waiting for human review. These examples describe data shape; they are not complete learner-facing content.

## Adding a lesson without changing Core

For a lesson that uses the existing exercise UI, add a `Unit` record as `Content/Units/<unit-id>.json`, list its ID in `Content/Course.json` at its place in the route, and run `python Tools/Build-Content.py` to regenerate `Assets/_Project/Content/Resources/Curriculum.json`. Core already deserializes and validates this shape. Keep stable IDs, use a known level and theme, and leave the unit at `draft` until automated content validation passes. Do not add a new runtime type for a content-only lesson.

The Python validator also maintains pilot-specific content metadata and inventory assumptions. A new unit ID must be registered in `Tools/ContentThemes.py`; if it changes the pilot baseline, descriptor/template coverage, or the established A2 recording inventory, update the corresponding validation data/checks in the same change without weakening existing checks. This is content-validation tooling, not a Core change. Keep the content-pack resource references unchanged when extending an existing JSON resource.

`Unit` template for a `Content/Units` file:

```json
{
  "id": "b1.work.replace-topic",
  "level": "B1",
  "theme": "work",
  "status": "draft",
  "descriptors": [],
  "canDo": [
    "I can replace this with one observable learner outcome."
  ],
  "title": "Replace with a concise Russian title",
  "goal": "Replace with one practical learner goal in Russian.",
  "rule": "Replace with a concise Russian explanation.\n\nAdd an English example and its Russian meaning.",
  "modelPhrase": "Replace with a short, natural English model.",
  "exercises": [
    {
      "id": "b1.work.replace-topic.01",
      "prompt": "Replace with a clear Russian task.",
      "context": "Replace with the situation needed to answer.",
      "answers": [
        "Replace with one complete accepted English answer."
      ],
      "options": [],
      "hint": "Replace with an optional, non-punitive hint.",
      "explanation": "Replace with useful Russian feedback.",
      "lesson": 1,
      "stage": "recall"
    }
  ]
}
```

The example is intentionally not validator-ready until all placeholder text and IDs are replaced and the unit is registered. `level`, `theme`, `title`, `goal`, `rule`, `exercises`, and `status` are required by the current content workflow; `descriptors`, `canDo`, and `modelPhrase` are optional where the content does not use them. If `canDo` is present, provide one statement per numbered lesson. `rule` must include Russian explanation and examples; the current validator limits it to 750 characters and expects a blank line between explanation and examples.

## Exercise template

Add exercises inside the parent unit's `exercises` array. Use unique IDs and contiguous lesson numbers starting at 1. The current lesson planner targets eight cards per lesson, allows four-card short lessons, and caps a lesson at ten cards; use fewer only when the learning sequence genuinely needs it. Every exercise has a non-empty `answers` array and `options` array, even when there are no choices.

```json
{
  "id": "b1.work.replace-topic.02",
  "prompt": "Replace with a learner-facing instruction in Russian.",
  "context": "Replace with enough context to make the intended meaning clear.",
  "answers": [
    "Replace with a complete English answer.",
    "Add another answer only when it is genuinely acceptable."
  ],
  "options": [],
  "hint": "Replace with a useful optional hint.",
  "explanation": "Explain the meaning or form in Russian.",
  "lesson": 1,
  "stage": "recall"
}
```

Use only fields required by the selected exercise format; the current `Exercise` fields are defined in `Assets/_Project/Runtime/Core/Curriculum/Curriculum.cs`.

| Format | Additional fields | Authoring checks |
|---|---|---|
| Recognition | `options` | Use 2–4 distinct options and exactly one authored correct option. Keep distractors plausible but not also correct. |
| Assembly | `tokens`, optionally `distractors` | The tokens must reconstruct an accepted answer; no answer token may be repeated as a distractor. Keep within the current tile limit. |
| Matching | `pairs` with `left` and `right` | Use distinct pairs with unambiguous mapping. Skill-linked variants also require a distinct `skillId` for each pair. |
| Dialogue / use | `dialogue` | Provide enough turns to establish context. Keep an authored answer or route unknown intent to a neutral self-check/fallback. |
| Listening | `speechText`; optional `recordingVoice` or explicit `audioId` | The transcript must not appear in the visible prompt/context. Use `audioId` to reference an existing manifest record when the clip ID differs from the exercise ID; the validator requires an exact transcript match. Verify the actual clip and its rights separately. |
| Alternate review | `reviewContext` with `context`, `hint`, `explanation` | Use a meaningfully different situation from the original context. |

Allowed legacy `stage` values are `meet`, `recognise`, `build`, `recall`, and `use`. Select the stage to match the activity, not to imply mastery. The exact answer matcher normalizes only its documented case, whitespace, apostrophe, and terminal-punctuation differences; spellings, grammar, negation, internal punctuation, and paraphrases must be authored explicitly. Never rely on fuzzy matching.

## Authored transfer lesson template

Mission transfers are separate `LessonDefinition` records in `MissionContent.json` under `transferLessons`. Use a new stable `contextId` for the same primary skill; do not copy the mission context or merely reword its prompt. The example uses typed recall. For a listening transfer, set `mode` to `Listening`, provide a valid `audioId`, and complete the audio manifest and manual recording checks.

```json
{
  "id": "lesson.b1.replace-topic.transfer",
  "title": "Replace with a short title",
  "goal": "Replace with a practical independent-recall goal.",
  "introduction": "Replace with the new situation, distinct from the mission context.",
  "modelPhrase": "Replace with an appropriate model phrase.",
  "skillIds": [
    "chunk:replace-with-catalogued-skill"
  ],
  "level": "B1",
  "theme": "work",
  "legacyLessonNumber": 0,
  "isLegacy": false,
  "variants": [
    {
      "id": "variant.b1.replace-topic.transfer",
      "primarySkillId": "chunk:replace-with-catalogued-skill",
      "exposureSkillIds": [],
      "contextId": "work.replace-topic.new-situation",
      "lessonId": "lesson.b1.replace-topic.transfer",
      "mode": "TypedRecall",
      "difficulty": 2,
      "stage": "use",
      "estimatedSeconds": 45,
      "answers": [
        "Replace with an explicitly accepted complete answer."
      ],
      "intentAlternatives": [],
      "audioId": "",
      "prompt": "Replace with a Russian instruction that does not reveal the answer.",
      "context": "Replace with the new, stable learner context.",
      "hint": "Replace with an optional Russian hint.",
      "explanation": "Replace with meaningful Russian feedback.",
      "alternateContext": "",
      "alternateHint": "",
      "alternateExplanation": "",
      "options": [],
      "tokens": [],
      "distractors": [],
      "pairs": [],
      "dialogue": "",
      "speechText": "",
      "recordingVoice": "",
      "vocabularyTerm": "",
      "vocabularyMeaning": "",
      "vocabularyKind": "",
      "status": "draft",
      "legacySenseId": "",
      "legacyTransferIntent": false,
      "isLegacy": false
    }
  ]
}
```

Replace the `chunk:` example with an existing stable skill ID from `SkillCatalog.json`, or author and validate the required catalog entry as part of the same content change. Keep `lessonId` equal to the lesson `id`, `primarySkillId` within `skillIds`, and `contextId` different from the source lesson/mission context. The mission entry must reference this variant with `transferVariantId`; only a separate independent answer in this new context can provide transfer evidence.

## Mission template

Add the mission entry under `entries` in `MissionContent.json`; its transfer lesson and variant are authored separately as above. The template below has one primary intent, three interactive nodes and one finale. Replace IDs with existing catalogued `intent` skills and keep all nodes reachable from `startNodeId` and able to reach the single finale. Every fallback and transition target must exist; the combined graph must be acyclic.

```json
{
  "mission": {
    "id": "mission.b1.replace-topic",
    "contentVersion": "mission-graph-v1",
    "goal": "Replace with the action the learner needs to complete.",
    "role": "Replace with a neutral adult role.",
    "introduction": "Replace with a concise English scenario introduction.",
    "contextId": "work.replace-topic.mission",
    "startNodeId": "request",
    "finalNodeId": "finale",
    "primarySkillIds": [
      "intent:replace-with-catalogued-intent"
    ],
    "estimatedSeconds": 90,
    "nodes": [
      {
        "id": "request",
        "npcLine": "Replace with a natural English NPC line.",
        "learnerPrompt": "Replace with a clear Russian communicative task.",
        "hint": "Replace with an optional concise hint.",
        "fallbackNodeId": "clarify",
        "transitions": [
          {
            "intentId": "intent:replace-with-catalogued-intent",
            "nextNodeId": "follow-up",
            "responseAlternatives": [
              "Replace with a complete natural English response."
            ]
          }
        ]
      },
      {
        "id": "clarify",
        "npcLine": "Replace with a helpful clarification, not a penalty.",
        "learnerPrompt": "Restate the goal without revealing a required exact string.",
        "hint": "Replace with an optional hint.",
        "fallbackNodeId": "follow-up",
        "transitions": [
          {
            "intentId": "intent:replace-with-catalogued-intent",
            "nextNodeId": "follow-up",
            "responseAlternatives": [
              "Replace with a complete natural English response."
            ]
          }
        ]
      },
      {
        "id": "follow-up",
        "npcLine": "Replace with a natural follow-up NPC line.",
        "learnerPrompt": "Replace with the next meaningful action.",
        "hint": "Replace with an optional hint.",
        "fallbackNodeId": "finale",
        "transitions": [
          {
            "intentId": "intent:replace-with-catalogued-intent",
            "nextNodeId": "finale",
            "responseAlternatives": [
              "Replace with a complete natural English response."
            ]
          }
        ]
      },
      {
        "id": "finale",
        "npcLine": "Replace with a concise natural English closing line."
      }
    ]
  },
  "transferVariantId": "variant.b1.replace-topic.transfer",
  "status": "draft"
}
```

Each intent transition has 1–6 unique, complete, explicitly accepted responses. A fallback node's NPC line supplies the clarification; do not add an unbounded extra turn. The final node has only its `npcLine`. The mission and transfer must share a primary skill, but their stable contexts must differ. A completed mission is not itself transfer or mastery evidence.

## Audio manifest template

Add a record under `records` in `Assets/_Project/Content/Resources/AudioManifest.json`, keeping `schemaVersion` at the supported value. Paths use forward slashes; `clipPath` is project-relative and starts with `Assets/`, while `cueResourcePath` is relative to Resources and omits the extension. Supply exactly one transcript source and exactly one voice source: inline text or a reference to an authored exercise.

```json
{
  "audioId": "model.b1.replace-topic.line-01",
  "legacyExerciseId": "",
  "clipPath": "Assets/_Project/Content/Audio/ReplaceTopic/line-01.ogg",
  "cueResourcePath": "Audio/ReplaceTopic/line-01",
  "transcript": "Replace with the exact spoken words.",
  "transcriptExerciseId": "",
  "voice": "Replace with the actual speaker or approved voice/model and version.",
  "voiceExerciseId": "",
  "source": "Replace with the actual recording source and version.",
  "license": "Replace with verified terms, attribution, and redistribution permission."
}
```

This template uses inline transcript and voice values for an authored variant that references `audioId`. For a legacy `Curriculum.json` exercise, use its legacy exercise ID and the corresponding transcript/voice exercise-reference fields; the current validation inventory only expects its established A2 legacy recordings, so extending that legacy set also requires updating and rerunning those checks. Never ship placeholder or `unverified` provenance as approved. For recordings, confirm the source, voice/model version, license and redistribution rights; record attribution and evidence in `docs/ASSETS.md`. Check that the clip is present, its Unity metadata and `AudioCue` reference match, its transcript matches the spoken content, and playback is intelligible at normal speed. The validator checks file/reference structure, not audible quality or legal rights.

## Authoring checklist

### Learning and language

- [ ] One observable goal and 1–3 target language items; the CEFR label describes intended difficulty and does not certify proficiency.
- [ ] Adult, practical, neutral context; the model, register, collocations and requested action fit the stated situation.
- [ ] English is natural in context; Russian translation and explanation preserve meaning, politeness, tense/aspect and register.
- [ ] Prompts are answerable and do not leak the target during recall; hints are optional and assisted answers are not independent mastery.
- [ ] Every accepted answer and intent alternative is explicitly authored; no fuzzy spelling, grammar or paraphrase acceptance.
- [ ] Distractors are plausible, distinct, and not also correct; explain likely errors without disparaging the learner.
- [ ] The exercise sequence includes suitable input, supported practice and an independent recall/use opportunity; listening and speaking are authored and validated separately.
- [ ] A transfer task reuses the target skill in a genuinely different stable context and is not credited merely for completing the lesson or mission.

### Mission and data integrity

- [ ] IDs are stable and unique; levels, stages, themes, skill references and content-pack paths resolve.
- [ ] Mission has 3–6 nodes, a distinct start and finale, 1–2 primary skills, bounded turns, reachable nodes, valid fallbacks, no cycles and only authored intent answers.
- [ ] Every mission branch reaches the finale; fallback language is neutral and the finale contains no learner response fields.
- [ ] The mission references a separate transfer variant for the same skill and a different stable context.
- [ ] JSON parses and `python Tools/Validate-Content.py` passes; errors are fixed rather than waived.

### Translation, audio and rights

- [ ] Russian UI prompts, hints and explanations are clear and consistent; there are no missing localized strings.
- [ ] Listening prompt/context do not reveal the transcript; reveal/skip behavior remains honest when audio is unavailable.
- [ ] Recording, transcript and voice match exactly; pronunciation, pacing, intelligibility and naturalness were manually listened to.
- [ ] Source, creator/voice or model and version, license, attribution and redistribution terms are verified and recorded.
- [ ] Unity clip metadata, AudioCue reference, manifest ID/path, transcript/voice links and project resource paths resolve.
- [ ] Do not change audio provenance to verified or expose an item as production-ready while rights or quality remain uncertain.

### Publication status and optional evidence labels

| Status | Meaning |
|---|---|
| `draft` | New or unresolved material. It remains unpublished to Today/ReviewOnly. |
| `validated` | Automated schema, ID, reference, answer, locale and graph checks pass; the content is eligible for publication. |
| `reviewed` | Optional historical/evidence label; use only when an actual review occurred and its scope, date and outcome are known. Not required for publication or course completion. |
| `native` | Optional evidence label; use only when a native-speaker review actually occurred. Never infer it from fluency, AI output or automated validation. |
| `trialled` | Optional evidence label; use only after real learners tried the material. Never invent trial evidence. |

`validated` describes automated content checks and is sufficient for publication; it does not certify proficiency or course completion. `reviewed`, `native` and `trialled` are optional evidence claims, not automatic next steps or placeholders. Record actual evidence only when such an activity occurred; retain `draft` until automated validation passes.

| Content ID and revision | Status claim | Optional review/trial basis | Date | Scope and outcome / evidence reference |
|---|---|---|---|---|
| `<stable-content-id>` | `<draft / validated / reviewed / native / trialled>` | `<actual basis, if an optional review or trial label is used>` | `<YYYY-MM-DD>` | `<checks performed, outcome, unresolved issues>` |

## Adding content safely

1. Copy the relevant template and replace every placeholder; keep new records at `draft` until validation passes.
2. Add/update the content resource and only the required content-validation metadata. Do not change Core for a data-only lesson that fits the existing schema.
3. Run the content validator and inspect its complete report. Resolve schema and link failures before setting `validated`.
4. Record optional review/trial labels only when that activity actually occurred. Keep unsupported claims and unresolved rights at `draft`.
5. Update `docs/VALIDATION.md` with checks actually run and `docs/ASSETS.md` only when asset provenance or licensing records actually change.