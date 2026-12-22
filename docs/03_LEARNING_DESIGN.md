# 03. Learning system

## Learning unit

A SkillItem represents a specific word sense (`sense:issue.problem`), fixed expression (`chunk:could_we_move`), grammatical construction (`grammar:present_perfect_experience`), or communicative intent (`intent:ask_clarification`). Its stable ID includes the kind and semantic key; different meanings of one lemma use different IDs. Each authored ExerciseVariant has exactly one scalar `primarySkillId`; Matching variants additionally assign every pair to a distinct skill, and each pair result applies only to its own mapping. Optional `exposureSkillIds` provide context without progress. Prerequisites define sequencing, not knowledge or mastery.

Transfer requires an independent correct answer in a non-empty authored `contextId` that has not already been recorded for that skill. A changed prompt or a legacy transfer flag without a stable context ID is not transfer evidence. `LegacyCurriculumAdapter` preserves legacy `senseId` and transfer intent for display/migration, but leaves skill and context mappings unset.

`SkillCatalogIndex` validates lesson and variant skill references before lookup, then resolves stable IDs with exact ordinal dictionaries. Legacy exercise-to-skill links are separate explicit mappings; they do not rewrite exercise IDs or infer a skill from legacy text.

## Four strands of learning

- Comprehensible input: read and listen for meaning. Use mostly familiar words and offer translation on demand; do not require translating the whole text.
- Meaningful output: formulate requests, replies and short messages, and speak. Do not reduce practice to multiple-choice tests.
- Language-focused learning: use brief explanations, contrast two constructions, practise pronunciation and retrieve words from memory.
- Fluency development: repeat familiar language more easily and naturally; never use speed as a penalty.

Aim for a roughly balanced mix of these activities over a week; each five-minute session does not need to include all of them. This approach draws on Nation's Four Strands. CEFR describes real communicative actions, not grammar alone. References are listed in the README.

## Learning pathway

Meet: model and meaning → Recognise: understand the meaning → Build: assembly or hint → Recall: independent production → Use: a new context or mission. These are not five mandatory repetitions for every word. Familiar targets may start at Recall; an error returns the learner to the previous scaffold. Repeating language in a new situation matters more than mechanically completing every stage.

### Evidence

| Event | Record | Do not claim |
|---|---|---|
| Viewing | Exposed | Does not mean “knows it” |
| Unassisted Choice / Matching | Recognition for the primary skill in Choice and for each pair in Matching | Does not show free production |
| Assembly | SupportedProduction | Not independent recall |
| Typed cloze/translation without a hint | Recall, channel=Writing | Not a pronunciation assessment |
| Audio starts successfully and is understood without a transcript | ListeningComprehension, channel=Listening | Not evidence of speaking; without successful playback there is no Listening evidence |
| Transcript before answering / hint | Assisted; a transcript is tagged channel=Reading | Not independent recall or listening evidence |
| Correct independent answer in a new context | Transfer | Not B1/B2 certification |
| Recording / self-check | Optional separate `SelfReported` event in `SelfCheck` mode | Not an objective assessment of text, grammar or pronunciation; does not affect mastery or scheduling |

Mission dialogue is scenario practice, not a mastery probe. Only exact normalized authored response alternatives select an intent; an unlisted answer is shown as a non-judgmental self-check, and neither its raw text nor a mission completion creates independent-recall, transfer, can-do, or review evidence. A revealed hint marks the submitted mission response as assisted; a skip is checkpoint history only.

Statuses are evidence-derived, not lesson-completion or CEFR labels. `New` has no positive recognition/recall evidence; `Familiar` requires an unassisted correct Choice or Matching result for that skill; `Recalled` requires an unassisted correct Writing attempt or Listening attempt after playback starts successfully without transcript reveal. `Retained` requires at least two independent successes on different UTC dates, with one at least seven elapsed days after the first. `Applied` additionally requires independent success in a previously unseen authored context; that success may also satisfy the delayed-recall threshold. `NeedsRefresh` is a separate due-state flag and does not erase the underlying status or evidence. Reading, Assembly, assistance, self-report and a learner's “easy” rating do not establish independent recall or application. These are internal product thresholds, not an international standard.

## Review scheduling

Keep 1/3/7/14/30-day intervals as a simple initial policy. An independent success on a due review advances the stage; early practice does not. Recognition and assisted answers do not advance the recall stage. First exposure is reviewed the next day. An error schedules a repair within the main practice flow after two other actions, when available. Limit repairs to one per legacy exercise ID as a temporary skill proxy and two per `LessonSession`; an error from the current session must not re-enter the shared due queue. Avoid repeating an item consecutively when another exercise is available. After two errors in three independent attempts, reduce the difficulty scaffold rather than creating an endless loop; incorrect answers still allow a finite lesson to reach Completed without confirming can-do. An assisted correct answer may receive light support or a repair if needed and is due the next day; do not erase historical confirmations. Store one-day repairs separately from the ordinary schedule: v1 uses optional `repairTicks`, while v2 uses `repairDueUtc`; a missing v1 field means zero. In v2, a pending repair does not change ordinary `dueUtc` and prevents an immediate retry even when the ordinary due date has passed; legacy v1 retains its existing `repairTicks` and planner rules. Never move a due date earlier than today when practising before it is due. Use UTC dates, an injectable clock and monotonic active session duration; paused time does not count.

Build a finite plan budget around due work and learning goals. Prioritize an unrepaired error, then long-overdue recall, under-confirmed skills and new material. Prefer another `contextId` and format, and avoid repeating the same ID consecutively when alternatives exist. In Today, aim for 40–50% due reviews and select 1–3 new goals without turning a backlog into a compulsory marathon; the current legacy plan groups goals by unit, which may contain several exercises. Review-only selects 5–8 priority due goals, adds no new material and preserves the rest of the queue. Transcripts count as Reading, never Listening; listening is outside the current scope.

LE-040 adds a separate Core v2 `SkillSessionPlanner` over validated `SkillCatalogIndex`, `LessonDefinition` and `SkillProfile` snapshots. It uses only an explicit primary-skill or exact legacy mapping, treats a catalogued skill without a profile record as New in Today, schedules due work before unscheduled under-confirmed recall, respects future due dates and pending repairs, and restricts ReviewOnly to due work. It returns at most one variant per skill. Variant selection prefers an unrecorded authored context, avoids the most recently attempted variant, considers the latest format and skill review stage, and prefers Writing/Listening recall while independent confirmation is insufficient. Today remains within 5/10/15 steps and ReviewOnly within 5/8; LE-048 runs it for explicitly mapped skills in Today and ReviewOnly.

## Adaptation and hints

For each skill, consider its ten most recent eligible history events: unassisted Writing or Listening with an objective `Correct` or `Incorrect` outcome. Exclude Choice, Assembly, assisted answers, minor typos, self-checks, skips and unavailable activities. Fewer than 60% correct, or two consecutive eligible independent `Incorrect` answers, recommends a simpler next authored variant. More than 85% correct across at least five eligible attempts recommends fewer supports or a new context. These thresholds are strict; otherwise, keep the current difficulty. This is a recommendation, not new evidence or a CEFR assessment; a weak skill does not change the overall level. The current legacy exercise flow offers unlimited hints: authored meaning → first word of an accepted answer → word bank from authored options/tokens → exact model. Revealing any hint marks the response assisted in advance. After a completed manual micro-lesson, “easy / okay / difficult” is stored only as a preference. “Easy” offers separate typed cold recall for an already recorded exercise; the rating adds no progress, and mastery requires a correct independent answer. Repeated “difficult” ratings may suggest a neighbouring, easier level without changing the route automatically. “Skip topic” returns to the catalog without recording the current exercise. Adaptation thresholds are initial hypotheses to review against data.

## Placement

Optional placement includes a reading, grammar and vocabulary test (`Content/Placement.json`), separate A1–B2 writing probes and a speaking self-report; it has no audio. Learners may skip it and choose a level manually. Placement does not certify CEFR proficiency.

## Topic route

The intended A1–B2 outcomes, CEFR anchors, prerequisites, required channels, transfer contexts and current gaps are listed in [`COURSE_OUTCOME_MATRIX.md`](COURSE_OUTCOME_MATRIX.md). These are planning targets, not CEFR proficiency claims or proof of current coverage.

| Level | Goals and constructions | Real-world task |
|---|---|---|
| A0/Pre-A1 | Basic formulas, numbers, I/you, simple requests | Introduce oneself, understand a price |
| A1 | Present Simple, be/have, there is, can, questions, place/time, quantity | Daily routines, a café, directions |
| A2 | Past Simple, going to, comparatives, must/should, some/any, basic connectors | Make arrangements, explain a problem, make a purchase or return an item |
| B1 | Present Perfect vs Past, selected 0/1/2 conditionals, relative clauses, modal politeness, basic reported speech | Workplace conversation, a story, an interview, a technical explanation |
| B2 | Modal nuance, argument, cohesion, paraphrasing, complex instructions | Explain a trade-off, disagree politely, summarize a meeting |
| C1 | Register, nuance, complex texts and free expression | Later, after a strong B2 foundation |

Do not treat a list of topics as complete level coverage. Progress through can-do outcomes. Prioritize frequent words and chunks, introduce 1–3 new goals per session and teach contrasting meanings separately. Do not add rare terms just to increase counts. A0 is an internal label; official CEFR levels are A1–C2, with pre-A1 descriptors.

## Feedback

Start with the outcome and meaning, then give at most one useful reason. For example, `I have finished it yesterday` → “With yesterday, use the Past Simple: I finished it yesterday.” The next attempt should use a different context. Accept an exact authored alternative; for a possible typo, invite the learner to compare it with the example without awarding recall. Route an unknown free response to self-check without a red error state or mastery change, and show the model plus all authored intent alternatives. Store optional self-assessment separately as `SelfReported`; it does not assess grammar or affect review. Do not reject a correct phrase only because the author omitted that alternative, and do not accept semantic errors based on string similarity.
