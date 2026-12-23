# Tasks — RD_LearnEnglish

This file is the single queue of open work. [09_FULL_BACKLOG.md](09_FULL_BACKLOG.md) keeps the history of closed tasks
with their evidence and scope decisions. Do not reuse LE IDs.

## Rules

- `- [ ]` is open, `- [x]` is done. When a task is done, move it with its evidence to the backlog.
- Every task must be executable with repository fixtures and local tooling: no user files, participants, external
  reviewers or physical devices. Close anything else as waived with the unmet evidence stated; never leave it blocked.
- Update `02_GDD.md` before changing product or learning rules and `05_UX_UI.md` before changing interaction behavior.
- Record executed checks and limits in [VALIDATION.md](VALIDATION.md).
- Findings below come from the 22 December 2026 audit by reading code and data. Reproduce a defect before fixing it.
  Counts are script heuristics and need triage.

Order: P1 data safety and broken UI, then P2 quality, then P3 cleanup.

LE-218 and later come from the second 22 December 2026 audit (design, UX, learning flow and content). `[run]` was
executed, `[data]` was counted by script and `[read]` was found by reading code or captures and still needs a
reproduction. LE-268 and later come from the 23 December 2026 audit of the running app. The phase order is in the [roadmap](07_ROADMAP.md#delivery-plan); start with phase 1.

## Who takes which task

Every open task carries a label after its checkbox. Search for `` - [ ] `Junie Lite / Luna` `` to list one level.

| Label | For | Fits |
|---|---|---|
| `Junie Lite / Luna` | JetBrains Junie, the free Lite model | A complete task: named files, exact steps, what not to touch and a console check. No decisions, no Unity Editor work, up to 5 files |
| `Sonnet / Sol` | Medium model | A feature on an existing pattern across several files, with tests; content with clear criteria |
| `Opus / Astra` | Strong model | Architecture, checkpoints and saves, learning rules, large refactoring, curriculum and visual design |
| `Owner` | Person | Only what no agent may do: money, accounts and secrets, the final publish button, inviting live testers |

A label names the Claude or Junie model first and its GPT counterpart second; either may take the task. The counterparts follow the Codex model list of
23 December 2026: Astra is the strongest, Sol is the main coding model, Luna is for easier tasks. GPT Terra (pictures and computer use) suits `Sonnet / Sol` tasks
that mostly check screens.

- Take the first open, unblocked task with your label. A label never overrides the P1, P2, P3 order or dependencies.
- Junie Lite takes only `Junie Lite / Luna`. Sonnet takes `Sonnet / Sol`, then `Junie Lite / Luna`. Opus takes `Opus / Astra` and anything that got stuck.
- Junie Lite follows the card literally. A card without files, steps or a check is not for it and gets `Sonnet / Sol`.
- When acceptance needs Unity and it cannot run, Junie Lite leaves `[ ]`, sets the label to `Sonnet / Sol` and adds "Edit done, remaining: ...".
- Sonnet and Opus split ready cards for Junie Lite out of their own tasks: one card is one mechanical edit.
- Opus decides product, design, code, documents and removal of unused files that are in Git, and records it as "Decision:". Do not wait for the owner.
- Name a check without live testers or a device as exactly that. Never present it as feedback from people or a run on a phone.
- After two failed checks, or when a decision or an unnamed file is needed, a weaker model stops, reverts its own edits, raises the label
  by one level and records why in the task.
- A new task gets its label at once; when unsure, use the stronger one. Split mixed tasks: the decision is `Opus / Astra`, the repetitive part is `Junie Lite / Luna`.
- Bulk content edits go in batches of at most 50 items, each followed by the content validator.

| Label | Tasks |
|---|---|
| `Junie Lite / Luna` | LE-285, LE-267, LE-208, LE-209, LE-211, LE-215, JL-001–JL-305 |
| `Sonnet / Sol` | LE-180, LE-230, LE-232, LE-235, LE-239, LE-240, LE-241, LE-242, LE-243, LE-244, LE-282, LE-283, LE-284, LE-287, LE-288, LE-289, LE-290, LE-272, LE-273, LE-280, LE-246, LE-249, LE-181, LE-183, LE-186, LE-251, LE-252, LE-253, LE-189, LE-190, LE-192, LE-193, LE-194, LE-195, LE-197, LE-198, LE-200, LE-202, LE-203, LE-204, LE-206, LE-254, LE-256, LE-259, LE-260, LE-261, LE-263, LE-207, LE-264, LE-265, LE-266, LE-210, LE-212, LE-213, LE-214, LE-291, LE-292 |
| `Opus / Astra` | LE-227, LE-231, LE-238, LE-274, LE-275, LE-276, LE-277, LE-278, LE-279, LE-281, LE-245, LE-247, LE-248, LE-184, LE-185, LE-250, LE-188, LE-196, LE-199, LE-205, LE-255, LE-257, LE-262, LE-293 |
| `Owner` | LE-216 |

## P1 — Learning flow

- [ ] `Opus / Astra` **LE-227 - Drop only the affected step after a My Words change.** `[read]` Editing entries the paused plan does
  not use now keeps it. A changed or deleted entry that the plan uses still makes the whole checkpoint unavailable.
  Done when only that step is removed and the rest of the plan resumes.

## P2 — UX and accessibility

- [ ] `Sonnet / Sol` **LE-180 - Narrow 600x720 captures of every screen in every theme** with no clipped controls.

- [ ] `Sonnet / Sol` **LE-230 - Put the main action first on Today.** Show one next step, its duration and Start without scrolling at
  1280x720 and 960x540. Keep the four time choices in one row, shorten the topic heading, move secondary statistics to
  Progress and stop leading with "0 of 5,613".
- [ ] `Opus / Astra` **LE-231 - Rework the Practice hub.** Group subjects apart from tools (dictionary, pictures, My Words, stories,
  placement), give each tool an icon and one line of description, remove the orphan full-width card, make "By level" look
  like a control and add topic search in Russian and English.
- [ ] `Sonnet / Sol` **LE-232 - Rework Progress.** Use one scroll area instead of fixed-height lists inside a scroll view, group topics
  by level with collapsed finished groups, and let a topic row open that topic.
- [ ] `Sonnet / Sol` **LE-235 - Structure the rule card**: pattern, English examples, Russian explanation and a common mistake as
  separate authored labels instead of one block of text. Long rules stay scrollable.
- [ ] `Opus / Astra` **LE-238 - Keep navigation consistent.** Add icons with labels, mark the current section, provide one Back rule for
  dictionary, stories, placement and pictures, and define which destinations stay available during a lesson.
- [ ] `Sonnet / Sol` **LE-239 - Handle Android Back and exit.** Back closes the top layer, then returns to the previous screen, then
  leaves the app from Home, never losing a saved answer. Cover the mapping with input tests; device behavior belongs to
  LE-216.
- [ ] `Sonnet / Sol` **LE-240 - Configure answer fields for touch keyboards.** Disable autocorrection and suggestions where Unity
  allows it, choose the keyboard type, and keep the prompt and Check above the keyboard. Test with a simulated keyboard
  area and record what only a device can show.
- [ ] `Sonnet / Sol` **LE-241 - Stop the session budget when the window loses focus.** `[read]` It stops only on application pause, so
  Alt+Tab on PC uses up the chosen time, against the active-time rule in the GDD.
- [ ] `Sonnet / Sol` **LE-242 - Offer voice recording only on request.** Do not show two disabled recording buttons on the first A0
  card; open the recorder from one optional action with a short explanation.
- [ ] `Sonnet / Sol` **LE-243 - Rewrite technical interface wording** in plain Russian, for example "история учебных свидетельств",
  and correct `welcomeChooseNote`, which says topics are below.
- [ ] `Sonnet / Sol` **LE-244 - Add a text size setting** (100%, 115%, 130%) with no clipped controls at 960x540 and 600x720.
- [ ] `Sonnet / Sol` **LE-282 - Simplify a dictionary row.** `[run]` Every row shows three text buttons and "Ещё не проверено". Make
  listening an icon, open the rest from the row and show the status only when there is one.
- [ ] `Sonnet / Sol` **LE-283 - Tidy Settings.** `[run]` Themes push licences and credits into the middle, the focus note says
  "due-повторы" and "speaking", and Practice stays highlighted together with Settings.
- [ ] `Sonnet / Sol` **LE-284 - Return a chosen assembly word by tapping it.** `[run]` Only the last word can be removed now.
- [ ] `Junie Lite / Luna` **LE-285 - Name the hint button plainly.** `[run]` "Смысл" does not say that it is a hint. In `UIStrings.json`
  prefix `hintButtonMeaning`, `hintButtonFirstWord`, `hintButtonWordBank` and `hintButtonModel` with "Подсказка: ". No keys or code. Check: `python Tools/Validate-Content.py`.
- [ ] `Sonnet / Sol` **LE-287 - Fix the clipped bottom edge.** `[run]` Long screens end about 10 px above the window edge, which cuts
  through cards.
- [ ] `Sonnet / Sol` **LE-288 - Describe a topic before it starts**: its activities, lesson count and rough time instead of one tag.
- [ ] `Sonnet / Sol` **LE-289 - Resume honestly.** With a paused plan, Today names its topic and step beside Continue.
- [ ] `Sonnet / Sol` **LE-290 - List the new words on the result screen** with one action to add chosen ones to My Words.

## P2 — Interesting practice

- [ ] `Sonnet / Sol` **LE-272 - Finish the situational replies.** 68 of 145 topics have one. Give every A1 to B2 topic at least two, in
  different places and with different people. Topics without vocabulary come first: they have the fewest formats.
- [ ] `Sonnet / Sol` **LE-273 - Read all 1,381 generated vocabulary choices.** `[data]` The distractors were selected by script and 340
  were read. Fix any that also fit the sentence or that no learner would pick, starting with phrasal verbs.
- [ ] `Opus / Astra` **LE-274 - Give topics a small shared plot.** Use the recurring characters (Maya, Sam, Leo, Anna, Tom, Ben), so the
  scenes and dialogues of one topic follow one problem from start to finish. Pilot on six topics before the rest.
- [ ] `Opus / Astra` **LE-275 - Mix formats across a Today plan.** The run limit holds inside a topic, not after reviews are added. Allow
  at most two cards of one format in a row and end on a card the learner has recalled before. Keep due reviews first.
- [ ] `Opus / Astra` **LE-276 - Find the mistake.** Tap the wrong word in a sentence, then choose or type the fix. Reuse the word tiles.
  Record the two steps as one attempt.
- [ ] `Opus / Astra` **LE-277 - Put a conversation in order.** Arrange three to five authored lines. Works by click, touch and keyboard.
- [ ] `Opus / Astra` **LE-278 - Picture choices for A0 to A2.** Choose the word for a picture or the picture for a word, using only the
  existing licensed icons whose meaning is clear without text. The text alternative stays available.
- [ ] `Opus / Astra` **LE-279 - Several gaps in one short text.** Three to five gaps in a message or notice with a shared word bank.
- [ ] `Sonnet / Sol` **LE-280 - Rewrite for a purpose.** Make a message more polite, shorter or about the past. Authored models and
  self-check; at least one per B1 and B2 topic.
- [ ] `Opus / Astra` **LE-281 - Close each topic with a real-life task** that combines three of its targets in a new situation, such as a
  note to a neighbour or a reply to a hotel. Reuse the open response and never claim mastery from it.

## P2 — Visual design

- [ ] `Opus / Astra` **LE-245 - Define design tokens and component states** in the UX document and USS: type, spacing, radius, elevation,
  icon size, and the default, hover, focus, pressed, disabled and selected states. Replace one-off values in
  `Everyday.uss` screen by screen, keeping the LE-179 contrast.
- [ ] `Sonnet / Sol` **LE-246 - Finish the authored font.** Inter with Cyrillic and IPA and Exo 2 for titles
  now ship. Add a test of glyph coverage against all content and confirm the IPA rendering in the player.
- [ ] `Opus / Astra` **LE-247 - Settle the brand.** The interface and store say Fox English, the GDD says English Everyday, the artwork
  is an owl and the in-app mark is a dot. Choose one name and mark that goes with the fox companion (GDD, "Companion and celebration").
  Decision (23 December 2026): the name is Fox English, because the build, listing and privacy policy already use it. The mark is a
  simple geometric fox-ear letter sign, the same in the icon and in the app. The owl stays as an illustration only. Rename in the GDD and UX documents;
  do not rename save folders or the package id.
- [ ] `Opus / Astra` **LE-248 - Give each subject its own illustration or icon.** One owl image serves nearly all topics. Reuse the
  picture-vocabulary style and existing assets first, and record provenance in `ASSETS.md`.
- [ ] `Sonnet / Sol` **LE-249 - Design empty, loading, error and finished states** for every screen, each with one clear next action.

## P2 — Tests, tooling and structure

- [ ] `Sonnet / Sol` **LE-181 - Fixed clock in PlayMode tests**, including a Monday boundary.
- [ ] `Sonnet / Sol` **LE-183 - Make the CI whitespace check compare against the merge base**; it checks nothing on a clean checkout.
- [ ] `Opus / Astra` **LE-184 - Move lesson flow and done screens out of `EverydayView`** (about 1,500 lines; target below 700).
- [ ] `Opus / Astra` **LE-185 - Split `LessonSession`** (about 1,200 lines): one repair-insertion method, separate restore and
  checkpoint construction, unchanged behavior tests.
- [ ] `Sonnet / Sol` **LE-186 - Add validator rules for text defects** (doubled punctuation, lowercase example sentences, wiki markup,
  prompt/context duplicates, duplicate unit titles), each with a negative fixture.

- [ ] `Opus / Astra` **LE-250 - Measure and reduce UI work.** Record screen opening, topic selection and dictionary typing times.
  Suspects: course progress rebuilt several times per topic, tree queries on every `Show`, and filtering on every
  keystroke. Done with before and after numbers and a recorded budget.
- [ ] `Sonnet / Sol` **LE-251 - Measure cold start** split into content loading, validation and first frame. All content is validated
  synchronously at startup; move what the build gate already proves only if the numbers justify it.
- [ ] `Sonnet / Sol` **LE-252 - Remove the 44-topic ladder limit.** The authored ladder has 44 rows and Work already has 44 topics, so
  the next one cannot be shown. Use a virtualized list or a documented reserve with a validator check.
- [ ] `Sonnet / Sol` **LE-253 - Remove the unused direct lesson start** (`LessonSession.Start` and its automatic next topic) after
  LE-220, or make it the one shared route rule.

## P2 — Content

- [ ] `Opus / Astra` **LE-188 - Decide the first-letter cue.** About 2,800 contexts say "Начните с …" and still count as independent
  recall. Move it to the hint ladder (assisted) or justify it in the GDD.
- [ ] `Sonnet / Sol` **LE-189 - Close the "Начало ответа" hints.** The edits are split by unit into JL-175 and later. Then read a sample of ten per level and make the validator reject the prefix.
- [ ] `Sonnet / Sol` **LE-190 - No hint may reveal the whole short answer.** The known cases are in the Junie Lite unit tasks; this task closes with LE-292.
- [ ] `Sonnet / Sol` **LE-192 - Capitalize English example sentences** in explanations (about 190).
- [ ] `Sonnet / Sol` **LE-193 - Add missing contraction and full-form answers** (about 140 typed items).
- [ ] `Sonnet / Sol` **LE-194 - Review single-answer typed items** for valid alternatives, translation and message tasks first.
- [ ] `Sonnet / Sol` **LE-195 - Disambiguate identical prompts with different answers** (`in reply to` / `in response to` and similar).
- [ ] `Opus / Astra` **LE-196 - Define when `reviewContext` is required** and fill the gaps (about 2,250 without it).
- [ ] `Sonnet / Sol` **LE-197 - Give every unit a `canDo`.** The writing is split into the Junie Lite unit tasks; this task closes with LE-291 and LE-293.
- [ ] `Sonnet / Sol` **LE-198 - Add `modelPhrase` and descriptors** where missing.
- [ ] `Opus / Astra` **LE-199 - Rebalance B1/B2 themes.** Work is at most 45%; home, travel, health and leisure exist at both levels.
- [ ] `Sonnet / Sol` **LE-200 - Add A1/A2 open-response writing**, at least 24 tasks per level.
- [ ] `Sonnet / Sol` **LE-202 - Map skills beyond the pilot.** Every catalogued skill has at least two mapped contexts.
- [ ] `Sonnet / Sol` **LE-203 - Label C1 as a preview in the UI** or raise it to at least 30 exercises per unit.
- [ ] `Sonnet / Sol` **LE-204 - Deduplicate dictionary glosses** that differ only by stress marks, in the importer.
- [ ] `Opus / Astra` **LE-205 - Decide a dictionary filter** for sensitive or insulting reference headwords and record it in the GDD.
- [ ] `Sonnet / Sol` **LE-206 - Triage about 160 vocabulary terms repeated across units**: merge, contrast by sense or allowlist.

- [ ] `Sonnet / Sol` **LE-254 - Restore level order in the course.** `[data]` Four B1 topics (`b1.explain-reasons`,
  `b1.share-experience`, `b1.disagree-politely`, `b1.meeting-summary`) come after C1. Add a validator rule for level
  order.
- [ ] `Opus / Astra` **LE-255 - Map grammar and functions from A1 to B2**: where each point is introduced, practised, recalled and
  reused. Add missing topics as separate tasks. Do this before new topics are written.
- [ ] `Sonnet / Sol` **LE-256 - Add real reading at B1 and B2.** `[data]` Only 15 and 12 reading items exist. Add at least 12 texts of
  120-220 words per level (messages, instructions, articles) with gist, detail and inference questions.
- [ ] `Opus / Astra` **LE-257 - Deepen the stories.** `[data]` Twelve stories have 21-48 words per episode and their choices change
  nothing. Reach the length for the level, make at least one choice matter, and add comprehension questions and reused
  course vocabulary.
- [ ] `Sonnet / Sol` **LE-259 - Write distinct contexts for vocabulary cards.** `[data]` About 210 typed cards reuse a bare frame such as
  "Please ___." or "Let us ___.". Each context must make only the intended answer fit; pair with LE-195.
- [ ] `Sonnet / Sol` **LE-260 - Make short explanations useful.** `[data]` About 745 are only "term - translation". Add usage, a typical
  partner word or a contrast, starting with B1 and B2.
- [ ] `Sonnet / Sol` **LE-261 - Remove listening wording from text cards.** `[data]` About 59 candidates such as "Слушайте последнее
  слово" remain. Triage them, since some may be legitimate, and add a validator rule.
- [ ] `Opus / Astra` **LE-262 - Add a review topic after every 6-8 topics** that mixes earlier language in new situations and gives no
  first-time material.
- [ ] `Sonnet / Sol` **LE-263 - Extend missions beyond work**: at least two each for home, travel, health, services and leisure from A2
  to B2, with choices that lead to different replies.

## P2 — Licensing

- [ ] `Sonnet / Sol` **LE-207 - Ship the CMUdict notice** in the Player (Settings credits), with a test.

## P2 — Release and documentation

- [ ] `Sonnet / Sol` **LE-264 - Align store and privacy texts with advertising** before any release that contains the ad SDK. The
  listing, privacy policy and Play Console notes still say there are no ads and no data collection, which the
  Advertising section of the GDD contradicts. Check the merged manifest permissions and the data safety answers.
  2026-12-22: repository listing, policy and Console notes now describe advertising; in Play Console the Ads,
  Advertising ID, Data safety and listing answers are saved, not sent for review; the public privacy page is updated. Open: the
  merged manifest check, which needs an Android build.
- [ ] `Sonnet / Sol` **LE-265 - Retake store captures** after LE-229 to LE-233 and LE-246 to LE-248, and list only features that work in
  the released build.
- [ ] `Sonnet / Sol` **LE-266 - Correct stale documents.** The UX document asks for a portrait check although the app is landscape only
  and its wireframes are old; the limits in `VALIDATION.md` predate the LE-153 Player builds.

## P3 — Cleanup

- [ ] `Junie Lite / Luna` **LE-267 - Correct document sizes in `AGENTS.md`.** `[run]` It gives ~127 KB for `docs/VALIDATION.md`, ~63 KB for
  `09_FULL_BACKLOG.md`, ~41 KB for `06_TECH_DESIGN.md` and ~40 KB for `02_GDD.md`; on 23 December they were 299, 141, 52 and 61 KB. Measure
  again and change only those four numbers. Done when they match the files within 10%.
- [ ] `Junie Lite / Luna` **LE-208 - Remove the unused `RD.Audio` reference.** File:
  `Assets/_Project/Runtime/Infrastructure/LearnEnglish.Infrastructure.asmdef`. Run `git grep -n "RD\.Audio" -- Assets/_Project`; if no
  `.cs` file matches, delete the `"RD.Audio",` line and keep the JSON valid. Remove `RD.Audio` from line 12 of `docs/06_TECH_DESIGN.md`.
  Do not change `UnityTemplates.txt` or linked folders: Sonnet decides on the link after the compile. Done when the search finds nothing
  and Unity compiles.
- [ ] `Junie Lite / Luna` **LE-209 - Remove dead code.** Files: `Assets/_Project/Runtime/UI/Presenters/MissionPresenter.cs` and
  `Assets/_Project/Tests/EditMode/LearningTests.cs` with its `.meta`. Run `git grep -n "ExitMission\b" -- Assets/_Project`; if the only
  match is the `private async void ExitMission()` definition, delete that method and keep `ExitMissionAsync`. Delete the empty
  `LearningTests.cs` and its `.meta` with Unity closed. Done when the search finds nothing, `git diff` touches only these files and
  Unity compiles.
- [ ] `Sonnet / Sol` **LE-210 - Remove unused localization keys** and add a missing/unused key check.
- [ ] `Junie Lite / Luna` **LE-211 - Remove one-off scripts** `Tools/Build-V1C-Missions.py`, `Tools/Build-V1D-Missions.py` and
  `Tools/Convert-AudioToText.py`. Decision: delete them, they stay in Git history. First run `git grep -n -e Build-V1C-Missions -e
  Build-V1D-Missions -e Convert-AudioToText -- Tools .github Assets`; if something calls a script, keep it and report. Done when
  `python Tools/Validate-Content.py` passes and `git status` shows only the three deletions.
- [ ] `Sonnet / Sol` **LE-212 - Clean test save directories** through one shared fixture.
- [ ] `Sonnet / Sol` **LE-213 - Bound personal-vocabulary import backups.**
- [ ] `Sonnet / Sol` **LE-214 - Log damaged story progress** like the other repositories.
- [ ] `Junie Lite / Luna` **LE-215 - Record the `ListView` exception.** File: `docs/06_TECH_DESIGN.md`. After the sentence "Project code has no
  `partial` types." add: "Screen hierarchy is authored in UXML; the only exception is the `ListView` on Progress, whose rows are created
  by `ProgressPresenter` at run time." Before editing check that `git grep -l ListView -- Assets/_Project/Runtime` lists only
  `Everyday.uxml` and `ProgressPresenter.cs`; otherwise stop and report. Done when only this sentence is added.

- [ ] `Owner` **LE-216 - Publish on Google Play**: upload keystore, release bundle, device check, privacy policy URL and Play
  Console forms (`Store/play-console.md`).

## P2 — Tasks for Junie Lite (23 December 2026)

Each finding was counted by script: the unit has no `canDo`, a hint repeats the answer, or no test calls the method. Take one at a time, top down.

### Steps for unit tasks

1. Edit only the named file in `Content/Units`. Keep ids, answers, order and formatting.
2. `canDo`: a Russian phrase that starts with an infinitive, then a colon and an English example from that lesson. At most 110 characters, one string per
   `lesson` number in order. Sample: `Content/Units/a0.coffee.json`. Put the field after `status`.
3. `hint`: name the rule, the first word or the meaning, never the whole answer. If the answer cannot be avoided, leave the hint and say why.
4. Wrong `options` stay clearly wrong in meaning or grammar; never make a second correct answer.
5. Run `python Tools/Build-Content.py` (it updates `Curriculum.json`), then `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check`.
   All pass, and `git diff --stat` adds only the unit and `Curriculum.json`.

### Steps for test tasks

1. Open the file under "Code" and read the condition. Do not change product code.
2. Open the file under "Tests" inside `Assets/_Project/Tests/EditMode`. For a new file copy `using`, `namespace LearnEnglish.Tests` and the class shape from
   `Learning/LearningPolicyTests.cs` and put it in the folder that matches the code.
3. For each refusal write `Assert.Throws<Exception>(() => ...)`: one argument breaks the condition, the others are valid. Skip and name a refusal that is
   already covered or cannot be reached.
4. For a method no test calls, cover the usual result and the boundary. If the code looks wrong, stop and describe it.
5. Check: `unity command asset refresh --wait --project-path .`, then `unity command test run --mode editor --filter TEST_CLASS --project-path .`. Unity creates
   the `.meta`. If Unity is closed, follow the general rule.

### List

- [ ] `Junie Lite / Luna` **JL-001 — `a0.my-name`: answer that stands out by length.**
  File: `Content/Units/a0.my-name.json` — “Меня зовут…”, 3 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `a0.my-name.10`.
- [ ] `Junie Lite / Luna` **JL-002 — `a1.bus-stop`: can-do statements.**
  File: `Content/Units/a1.bus-stop.json` — “Остановка и автобус”, 5 lessons.
  Add `canDo` with exactly 5 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-003 — `a1.bus-vocabulary`: can-do statements.**
  File: `Content/Units/a1.bus-vocabulary.json` — “Слова для поездки на автобусе”, 4 lessons.
  Add `canDo` with exactly 4 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-004 — `a1.classroom`: can-do statements.**
  File: `Content/Units/a1.classroom.json` — “Занятие английским”, 5 lessons.
  Add `canDo` with exactly 5 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-005 — `a1.contact-details`: can-do statements, hints that give the answer.**
  File: `Content/Units/a1.contact-details.json` — “Контакты и запись”, 6 lessons.
  Add `canDo` with exactly 6 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `a1.contact-details.03`, `a1.contact-details.04`.
- [ ] `Junie Lite / Luna` **JL-006 — `a1.dates-and-days`: can-do statements.**
  File: `Content/Units/a1.dates-and-days.json` — “Дни, даты и месяцы”, 5 lessons.
  Add `canDo` with exactly 5 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-007 — `a1.everyday-expressions`: can-do statements.**
  File: `Content/Units/a1.everyday-expressions.json` — “Простые просьбы и вежливые фразы”, 4 lessons.
  Add `canDo` with exactly 4 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-008 — `a1.everyday-phrasal`: can-do statements.**
  File: `Content/Units/a1.everyday-phrasal.json` — “Фразовые глаголы в быту”, 4 lessons.
  Add `canDo` with exactly 4 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-009 — `a1.everyday-words`: can-do statements.**
  File: `Content/Units/a1.everyday-words.json` — “Базовые слова на каждый день”, 4 lessons.
  Add `canDo` with exactly 4 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-010 — `a1.family-people`: can-do statements.**
  File: `Content/Units/a1.family-people.json` — “Семья и люди”, 5 lessons.
  Add `canDo` with exactly 5 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-011 — `a1.food-shopping`: can-do statements.**
  File: `Content/Units/a1.food-shopping.json` — “Покупка продуктов”, 5 lessons.
  Add `canDo` with exactly 5 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-012 — `a1.getting-around`: can-do statements.**
  File: `Content/Units/a1.getting-around.json` — “Ориентиры и дорога”, 4 lessons.
  Add `canDo` with exactly 4 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-013 — `a1.health-basics`: can-do statements, hints that give the answer.**
  File: `Content/Units/a1.health-basics.json` — “Самочувствие и помощь”, 5 lessons.
  Add `canDo` with exactly 5 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `a1.health-basics.18`.
- [ ] `Junie Lite / Luna` **JL-014 — `a1.home-essentials`: can-do statements.**
  File: `Content/Units/a1.home-essentials.json` — “Дом и нужные вещи”, 4 lessons.
  Add `canDo` with exactly 4 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-015 — `a1.introductions`: can-do statements.**
  File: `Content/Units/a1.introductions.json` — “Знакомство и работа”, 5 lessons.
  Add `canDo` with exactly 5 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-016 — `a1.meet-up`: can-do statements, hints that give the answer.**
  File: `Content/Units/a1.meet-up.json` — “Где встретимся”, 6 lessons.
  Add `canDo` with exactly 6 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `a1.meet-up.01`, `a1.meet-up.04`.
- [ ] `Junie Lite / Luna` **JL-017 — `a1.numbers-money`: can-do statements.**
  File: `Content/Units/a1.numbers-money.json` — “Числа, цены и деньги”, 5 lessons.
  Add `canDo` with exactly 5 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-018 — `a1.opening-hours`: can-do statements.**
  File: `Content/Units/a1.opening-hours.json` — “Часы работы”, 6 lessons.
  Add `canDo` with exactly 6 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-019 — `a1.ordering-food`: can-do statements.**
  File: `Content/Units/a1.ordering-food.json` — “Заказ еды и оплата”, 4 lessons.
  Add `canDo` with exactly 4 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-020 — `a1.public-transport-actions`: can-do statements.**
  File: `Content/Units/a1.public-transport-actions.json` — “Действия в дороге”, 4 lessons.
  Add `canDo` with exactly 4 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-021 — `a1.question-words`: can-do statements.**
  File: `Content/Units/a1.question-words.json` — “Вопросительные слова”, 5 lessons.
  Add `canDo` with exactly 5 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-022 — `a1.room-viewing`: can-do statements.**
  File: `Content/Units/a1.room-viewing.json` — “Осмотр квартиры”, 6 lessons.
  Add `canDo` with exactly 6 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-023 — `a1.routines`: can-do statements.**
  File: `Content/Units/a1.routines.json` — “Обычный рабочий день”, 5 lessons.
  Add `canDo` with exactly 5 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-024 — `a1.services`: can-do statements.**
  File: `Content/Units/a1.services.json` — “Кафе и простые просьбы”, 5 lessons.
  Add `canDo` with exactly 5 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-025 — `a1.shop-size`: can-do statements.**
  File: `Content/Units/a1.shop-size.json` — “Размер одежды”, 6 lessons.
  Add `canDo` with exactly 6 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-026 — `a1.weather-clothes`: can-do statements.**
  File: `Content/Units/a1.weather-clothes.json` — “Погода, одежда и цвета”, 5 lessons.
  Add `canDo` with exactly 5 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-027 — `a1.weekend-hobbies`: can-do statements.**
  File: `Content/Units/a1.weekend-hobbies.json` — “Увлечения на выходных”, 6 lessons.
  Add `canDo` with exactly 6 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-028 — `a1.work-messages`: can-do statements.**
  File: `Content/Units/a1.work-messages.json` — “Короткие сообщения коллегам”, 5 lessons.
  Add `canDo` with exactly 5 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-029 — `a1.workplace`: can-do statements, hints that give the answer.**
  File: `Content/Units/a1.workplace.json` — “Рабочее место и помощь”, 5 lessons.
  Add `canDo` with exactly 5 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `a1.workplace.12`.
- [ ] `Junie Lite / Luna` **JL-030 — `a2.change-booking`: can-do statements.**
  File: `Content/Units/a2.change-booking.json` — “Перенос записи”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-031 — `a2.choosing-flat`: can-do statements, answer that stands out by length.**
  File: `Content/Units/a2.choosing-flat.json` — “Выбираем жильё: сравнения”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Lengthen the wrong `options` so that the right one is not the only long one: `a2.choosing-flat.within-walking-distance`.
- [ ] `Junie Lite / Luna` **JL-032 — `a2.conversation`: can-do statements.**
  File: `Content/Units/a2.conversation.json` — “Когда вы не расслышали”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-033 — `a2.delays-luggage`: can-do statements.**
  File: `Content/Units/a2.delays-luggage.json` — “Задержки и потерянный багаж”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-034 — `a2.delivery-update`: can-do statements, hints that give the answer.**
  File: `Content/Units/a2.delivery-update.json` — “Где моя посылка”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `a2.delivery-update.04`.
- [ ] `Junie Lite / Luna` **JL-035 — `a2.during-outage`: can-do statements, hints that give the answer.**
  File: `Content/Units/a2.during-outage.json` — “Что случилось во время звонка”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `a2.during-outage.03`.
- [ ] `Junie Lite / Luna` **JL-036 — `a2.everyday-expressions`: can-do statements.**
  File: `Content/Units/a2.everyday-expressions.json` — “Фразы для планов и встреч”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-037 — `a2.everyday-phrasal`: can-do statements, hints that give the answer.**
  File: `Content/Units/a2.everyday-phrasal.json` — “Поездка и дела с фразовыми глаголами”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `a2.everyday-phrasal.07`.
- [ ] `Junie Lite / Luna` **JL-038 — `a2.everyday-words`: can-do statements.**
  File: `Content/Units/a2.everyday-words.json` — “Поездки и повседневные дела”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-039 — `a2.experience`: can-do statements.**
  File: `Content/Units/a2.experience.json` — “Опыт и результат”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-040 — `a2.forms-and-changes`: can-do statements, hints that give the answer.**
  File: `Content/Units/a2.forms-and-changes.json` — “Формы, звонки и перенос планов”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `a2.forms-and-changes.10`.
- [ ] `Junie Lite / Luna` **JL-041 — `a2.health-advice`: can-do statements, hints that give the answer.**
  File: `Content/Units/a2.health-advice.json` — “Советы и здоровье”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `a2.health-advice.01`.
- [ ] `Junie Lite / Luna` **JL-042 — `a2.health-visit`: can-do statements.**
  File: `Content/Units/a2.health-visit.json` — “Запись к врачу”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-043 — `a2.invitations`: can-do statements.**
  File: `Content/Units/a2.invitations.json` — “Приглашения и предложения”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-044 — `a2.last-weekend`: can-do statements, hints that give the answer.**
  File: `Content/Units/a2.last-weekend.json` — “Прошлые выходные”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `a2.last-weekend.first-of-all`.
- [ ] `Junie Lite / Luna` **JL-045 — `a2.packing`: can-do statements, hints that give the answer.**
  File: `Content/Units/a2.packing.json` — “Собираемся в поездку”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `a2.packing.01`, `a2.packing.03`, `a2.packing.04`.
- [ ] `Junie Lite / Luna` **JL-046 — `a2.past-continuous`: can-do statements.**
  File: `Content/Units/a2.past-continuous.json` — “Что вы делали, когда…”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-047 — `a2.past`: can-do statements.**
  File: `Content/Units/a2.past.json` — “Как прошёл день”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-048 — `a2.phrasal-morning`: can-do statements.**
  File: `Content/Units/a2.phrasal-morning.json` — “Проснуться, встать и выйти”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-049 — `a2.plans`: can-do statements.**
  File: `Content/Units/a2.plans.json` — “Планы и договорённости”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-050 — `a2.progress-update`: can-do statements.**
  File: `Content/Units/a2.progress-update.json` — “Что уже сделано”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-051 — `a2.reschedule-meeting`: hints that give the answer.**
  File: `Content/Units/a2.reschedule-meeting.json` — “Перенести встречу”, 1 lessons.
  Rewrite `hint` so that it does not contain the answer: `a2.reschedule-meeting.recall-call-confirmation`.
- [ ] `Junie Lite / Luna` **JL-052 — `a2.return-item`: can-do statements, hints that give the answer.**
  File: `Content/Units/a2.return-item.json` — “Обмен и возврат”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `a2.return-item.01`, `a2.return-item.04`.
- [ ] `Junie Lite / Luna` **JL-053 — `a2.service-desk`: can-do statements.**
  File: `Content/Units/a2.service-desk.json` — “Договорённости и помощь”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-054 — `a2.shop-for-items`: hints that give the answer.**
  File: `Content/Units/a2.shop-for-items.json` — “Выбрать подходящую вещь”, 1 lessons.
  Rewrite `hint` so that it does not contain the answer: `a2.shop-for-items.02`.
- [ ] `Junie Lite / Luna` **JL-055 — `a2.technical-help`: can-do statements, hints that give the answer.**
  File: `Content/Units/a2.technical-help.json` — “Помощь с приложением”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `a2.technical-help.01`.
- [ ] `Junie Lite / Luna` **JL-056 — `a2.travel-changes`: can-do statements.**
  File: `Content/Units/a2.travel-changes.json` — “Изменения в дороге”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-057 — `a2.video-calls`: can-do statements.**
  File: `Content/Units/a2.video-calls.json` — “Видеозвонки и сообщения”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-058 — `a2.word-choice`: can-do statements.**
  File: `Content/Units/a2.word-choice.json` — “Цена и ценность”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-059 — `a2.word-use`: can-do statements.**
  File: `Content/Units/a2.word-use.json` — “Слова в полезных сочетаниях”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-060 — `b1.clarify-requirements`: answer that stands out by length.**
  File: `Content/Units/b1.clarify-requirements.json` — “Уточнить требования”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b1.clarify-requirements.if-i-understand-correctly`.
- [ ] `Junie Lite / Luna` **JL-061 — `b1.collocations`: can-do statements, hints that give the answer, answer that stands out by length.**
  File: `Content/Units/b1.collocations.json` — “Естественные словосочетания”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `b1.collocations.01`, `b1.collocations.02`, `b1.collocations.06`, `b1.collocations.08`.
  Lengthen the wrong `options` so that the right one is not the only long one: `b1.collocations.make-a-phone-call-home`, `b1.collocations.keep-a-promise-to-someone`.
- [ ] `Junie Lite / Luna` **JL-062 — `b1.conditions`: can-do statements.**
  File: `Content/Units/b1.conditions.json` — “Реальные и возможные решения”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-063 — `b1.cv-profile`: answer that stands out by length.**
  File: `Content/Units/b1.cv-profile.json` — “Составить краткий профиль CV”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b1.cv-profile.01`.
- [ ] `Junie Lite / Luna` **JL-064 — `b1.disagree-politely`: hints that give the answer.**
  File: `Content/Units/b1.disagree-politely.json` — “Вежливо не согласиться”, 7 lessons.
  Rewrite `hint` so that it does not contain the answer: `b1.disagree-politely.11`.
- [ ] `Junie Lite / Luna` **JL-065 — `b1.duration`: can-do statements, hints that give the answer.**
  File: `Content/Units/b1.duration.json` — “Опыт работы и длительность”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `b1.duration.07`.
- [ ] `Junie Lite / Luna` **JL-066 — `b1.everyday-expressions`: can-do statements, answer that stands out by length.**
  File: `Content/Units/b1.everyday-expressions.json` — “Рабочие сочетания”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Lengthen the wrong `options` so that the right one is not the only long one: `b1.everyday-expressions.make-a-decision-together`.
- [ ] `Junie Lite / Luna` **JL-067 — `b1.everyday-phrasal`: can-do statements.**
  File: `Content/Units/b1.everyday-phrasal.json` — “Фразовые глаголы для задач”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-068 — `b1.everyday-words`: can-do statements.**
  File: `Content/Units/b1.everyday-words.json` — “Что важно для решения”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-069 — `b1.express-concerns`: answer that stands out by length.**
  File: `Content/Units/b1.express-concerns.json` — “Тактично обозначить опасение”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b1.express-concerns.01`.
- [ ] `Junie Lite / Luna` **JL-070 — `b1.learning-progress`: can-do statements, answer that stands out by length.**
  File: `Content/Units/b1.learning-progress.json` — “Прогресс на учебном курсе”, 4 lessons.
  Add `canDo` with exactly 4 strings, one per lesson.
  Lengthen the wrong `options` so that the right one is not the only long one: `b1.learning-progress.10`, `b1.learning-progress.19`.
- [ ] `Junie Lite / Luna` **JL-071 — `b1.meet-new-people`: hints that give the answer.**
  File: `Content/Units/b1.meet-new-people.json` — “Познакомиться в новой группе”, 7 lessons.
  Rewrite `hint` so that it does not contain the answer: `b1.meet-new-people.02`.
- [ ] `Junie Lite / Luna` **JL-072 — `b1.messages`: can-do statements.**
  File: `Content/Units/b1.messages.json` — “Рабочие сообщения”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-073 — `b1.negotiate-deadline`: answer that stands out by length.**
  File: `Content/Units/b1.negotiate-deadline.json` — “Договориться о реалистичном сроке”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b1.negotiate-deadline.01`.
- [ ] `Junie Lite / Luna` **JL-074 — `b1.neighbour-project`: answer that stands out by length.**
  File: `Content/Units/b1.neighbour-project.json` — “План общего сада”, 8 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b1.neighbour-project.01`.
- [ ] `Junie Lite / Luna` **JL-075 — `b1.phrasal-actions`: can-do statements, hints that give the answer.**
  File: `Content/Units/b1.phrasal-actions.json` — “Фразовые глаголы: повседневные действия”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `b1.phrasal-actions.do-up`.
- [ ] `Junie Lite / Luna` **JL-076 — `b1.phrasal-arrangements`: can-do statements.**
  File: `Content/Units/b1.phrasal-arrangements.json` — “Назначить, перенести или отменить”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-077 — `b1.phrasal-work`: can-do statements.**
  File: `Content/Units/b1.phrasal-work.json` — “Фразовые глаголы: рабочие вопросы”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-078 — `b1.project-brief`: can-do statements, hints that give the answer.**
  File: `Content/Units/b1.project-brief.json` — “Уточнение требований”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `b1.project-brief.03`.
- [ ] `Junie Lite / Luna` **JL-079 — `b1.reported-update`: can-do statements, hints that give the answer.**
  File: `Content/Units/b1.reported-update.json` — “Передать сообщение коллеги”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `b1.reported-update.01`, `b1.reported-update.03`, `b1.reported-update.04`.
- [ ] `Junie Lite / Luna` **JL-080 — `b1.share-experience`: answer that stands out by length.**
  File: `Content/Units/b1.share-experience.json` — “Рассказать об опыте”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b1.share-experience.step-out-of-my-comfort-zone`.
- [ ] `Junie Lite / Luna` **JL-081 — `b1.share-opinion`: answer that stands out by length.**
  File: `Content/Units/b1.share-opinion.json` — “Выразить мнение и объяснить выбор”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b1.share-opinion.01`.
- [ ] `Junie Lite / Luna` **JL-082 — `b1.support-a-point`: answer that stands out by length.**
  File: `Content/Units/b1.support-a-point.json` — “Поддержать мнение доводом и примером”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b1.support-a-point.01`.
- [ ] `Junie Lite / Luna` **JL-083 — `b1.travel-repair`: can-do statements, hints that give the answer.**
  File: `Content/Units/b1.travel-repair.json` — “Когда планы в дороге меняются”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `b1.travel-repair.01`.
- [ ] `Junie Lite / Luna` **JL-084 — `b1.troubleshooting`: can-do statements, answer that stands out by length.**
  File: `Content/Units/b1.troubleshooting.json` — “Рабочая техническая неполадка”, 5 lessons.
  Add `canDo` with exactly 5 strings, one per lesson.
  Lengthen the wrong `options` so that the right one is not the only long one: `b1.troubleshooting.19`.
- [ ] `Junie Lite / Luna` **JL-085 — `b1.used-to`: can-do statements, hints that give the answer.**
  File: `Content/Units/b1.used-to.json` — “Что изменилось со временем”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `b1.used-to.01`, `b1.used-to.04`.
- [ ] `Junie Lite / Luna` **JL-086 — `b1.video-support`: can-do statements.**
  File: `Content/Units/b1.video-support.json` — “Безопасность видеовстреч”, 4 lessons.
  Add `canDo` with exactly 4 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-087 — `b1.word-deadlines`: can-do statements.**
  File: `Content/Units/b1.word-deadlines.json` — “Дедлайны: by, until и within”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-088 — `b2.architecture-options`: answer that stands out by length.**
  File: `Content/Units/b2.architecture-options.json` — “Обсудить архитектурные варианты”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b2.architecture-options.01`.
- [ ] `Junie Lite / Luna` **JL-089 — `b2.bug-report`: answer that stands out by length.**
  File: `Content/Units/b2.bug-report.json` — “Составить воспроизводимый bug report”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b2.bug-report.01`.
- [ ] `Junie Lite / Luna` **JL-090 — `b2.code-review-feedback`: answer that stands out by length.**
  File: `Content/Units/b2.code-review-feedback.json` — “Ответить на комментарий code review”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b2.code-review-feedback.side-effect-of-the-change`.
- [ ] `Junie Lite / Luna` **JL-091 — `b2.decisions`: can-do statements.**
  File: `Content/Units/b2.decisions.json` — “Сравнение решений”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-092 — `b2.disagree-with-evidence`: answer that stands out by length.**
  File: `Content/Units/b2.disagree-with-evidence.json` — “Вежливо не согласиться с опорой на данные”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b2.disagree-with-evidence.01`.
- [ ] `Junie Lite / Luna` **JL-093 — `b2.everyday-expressions`: can-do statements.**
  File: `Content/Units/b2.everyday-expressions.json` — “Аргументы и оговорки”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-094 — `b2.everyday-phrasal`: can-do statements.**
  File: `Content/Units/b2.everyday-phrasal.json` — “Фразовые глаголы в проектах”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-095 — `b2.everyday-words`: can-do statements.**
  File: `Content/Units/b2.everyday-words.json` — “Точные слова для обсуждения решений”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-096 — `b2.evidence`: can-do statements.**
  File: `Content/Units/b2.evidence.json` — “Причина или совпадение”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-097 — `b2.hypotheses`: can-do statements, hints that give the answer.**
  File: `Content/Units/b2.hypotheses.json` — “Ошибки прошлого и выводы”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `b2.hypotheses.02`.
- [ ] `Junie Lite / Luna` **JL-098 — `b2.idioms`: can-do statements.**
  File: `Content/Units/b2.idioms.json` — “Идиомы без буквального перевода”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-099 — `b2.lunch-space`: answer that stands out by length.**
  File: `Content/Units/b2.lunch-space.json` — “Обед в двух залах”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b2.lunch-space.01`.
- [ ] `Junie Lite / Luna` **JL-100 — `b2.meeting-actions`: can-do statements, answer that stands out by length.**
  File: `Content/Units/b2.meeting-actions.json` — “Встреча: согласовать решение”, 4 lessons.
  Add `canDo` with exactly 4 strings, one per lesson.
  Lengthen the wrong `options` so that the right one is not the only long one: `b2.meeting-actions.10`.
- [ ] `Junie Lite / Luna` **JL-101 — `b2.meeting-follow-up`: answer that stands out by length.**
  File: `Content/Units/b2.meeting-follow-up.json` — “Зафиксировать итог встречи без выдуманных решений”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b2.meeting-follow-up.01`.
- [ ] `Junie Lite / Luna` **JL-102 — `b2.negotiation`: can-do statements, hints that give the answer.**
  File: `Content/Units/b2.negotiation.json` — “Переговоры о сроках”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `b2.negotiation.03`.
- [ ] `Junie Lite / Luna` **JL-103 — `b2.phrasal-followup`: can-do statements.**
  File: `Content/Units/b2.phrasal-followup.json` — “Разобраться и довести до конца”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-104 — `b2.presentation-brief`: can-do statements.**
  File: `Content/Units/b2.presentation-brief.json` — “Рабочая презентация и вопросы аудитории”, 4 lessons.
  Add `canDo` with exactly 4 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-105 — `b2.professional-correspondence`: can-do statements, answer that stands out by length.**
  File: `Content/Units/b2.professional-correspondence.json` — “Деловая переписка о сроках”, 4 lessons.
  Add `canDo` with exactly 4 strings, one per lesson.
  Lengthen the wrong `options` so that the right one is not the only long one: `b2.professional-correspondence.01`, `b2.professional-correspondence.10`.
- [ ] `Junie Lite / Luna` **JL-106 — `b2.project-risk`: can-do statements, hints that give the answer.**
  File: `Content/Units/b2.project-risk.json` — “Риски и оговорки”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `b2.project-risk.01`, `b2.project-risk.03`, `b2.project-risk.04`.
- [ ] `Junie Lite / Luna` **JL-107 — `b2.proverbs`: can-do statements.**
  File: `Content/Units/b2.proverbs.json` — “Пословицы в живом контексте”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-108 — `b2.reporting`: can-do statements, answer that stands out by length.**
  File: `Content/Units/b2.reporting.json` — “Передача информации”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Lengthen the wrong `options` so that the right one is not the only long one: `b2.reporting.bring-someone-up-to-speed`.
- [ ] `Junie Lite / Luna` **JL-109 — `b2.summarize-discussion`: answer that stands out by length.**
  File: `Content/Units/b2.summarize-discussion.json` — “Подвести итог обсуждения”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b2.summarize-discussion.01`.
- [ ] `Junie Lite / Luna` **JL-110 — `b2.word-evidence`: can-do statements.**
  File: `Content/Units/b2.word-evidence.json` — “Данные, доказательства и выводы”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-111 — `b2.write-clear-email`: hints that give the answer, answer that stands out by length.**
  File: `Content/Units/b2.write-clear-email.json` — “Написать ясное рабочее письмо”, 7 lessons.
  Rewrite `hint` so that it does not contain the answer: `b2.write-clear-email.13`.
  Lengthen the wrong `options` so that the right one is not the only long one: `b2.write-clear-email.at-your-earliest-convenience`.
- [ ] `Junie Lite / Luna` **JL-112 — `b2.write-procedure`: answer that stands out by length.**
  File: `Content/Units/b2.write-procedure.json` — “Написать ясную рабочую процедуру”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b2.write-procedure.01`.
- [ ] `Junie Lite / Luna` **JL-113 — `c1.emphasis`: can-do statements.**
  File: `Content/Units/c1.emphasis.json` — “Акцент в формальной речи”, 1 lessons.
  Add `canDo` with exactly 1 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-114 — `c1.everyday-expressions`: can-do statements.**
  File: `Content/Units/c1.everyday-expressions.json` — “Устойчивые выражения для точной речи”, 1 lessons.
  Add `canDo` with exactly 1 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-115 — `c1.everyday-phrasal`: can-do statements.**
  File: `Content/Units/c1.everyday-phrasal.json` — “Точные фразовые глаголы в обсуждении”, 1 lessons.
  Add `canDo` with exactly 1 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-116 — `c1.everyday-words`: can-do statements.**
  File: `Content/Units/c1.everyday-words.json` — “Точность в сложных обсуждениях”, 1 lessons.
  Add `canDo` with exactly 1 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-117 — `c1.precision`: can-do statements.**
  File: `Content/Units/c1.precision.json` — “Точность и осторожные выводы”, 1 lessons.
  Add `canDo` with exactly 1 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-118 — `c1.synthesis`: can-do statements.**
  File: `Content/Units/c1.synthesis.json` — “Сопоставление источников”, 1 lessons.
  Add `canDo` with exactly 1 strings, one per lesson.
- [ ] `Junie Lite / Luna` **JL-119 — Tests for `Curriculum`.**
  Code: `Assets/_Project/Runtime/Core/Curriculum/Curriculum.cs`. Tests: `LongRunPlanTests.cs`.
  Refusals: `SetPersonalVocabularyEntries(PersonalEntry[] entries)`: `entries == null` → `ArgumentNullException`; `!unitIds.Add(unit.id)` → `ArgumentException` ("Personal vocabulary unit ID conflicts with the curriculum."); `!exerciseIds.Add(exercise.id)` → `ArgumentException` ("Personal vocabulary exercise ID conflicts with the curriculum.").
  No test calls: `PersonalVocabularyVersionFor(IEnumerable<SessionStep> steps)`, `PersonalEntryIdForExercise(string exerciseId)`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-120 — Tests for `DailyWordCatalog`.**
  Code: `Assets/_Project/Runtime/Core/Curriculum/DailyWordCatalog.cs`. Tests: `DailyWordTests.cs`.
  No test calls: `Expand()`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-121 — Tests for `ExerciseVariant`.**
  Code: `Assets/_Project/Runtime/Core/Curriculum/ExerciseVariant.cs`. Tests: `ExerciseVariantTests.cs`.
  No test calls: `IsStableContextId(string value)`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-122 — Tests for `LegacyCurriculumAdapter`.**
  Code: `Assets/_Project/Runtime/Core/Curriculum/ExerciseVariant.cs`. Tests: `LegacyCurriculumAdapterTests.cs` (new file).
  Refusals: `Adapt(Curriculum curriculum)`: `curriculum == null` → `ArgumentNullException`.
- [ ] `Junie Lite / Luna` **JL-123 — Tests for `PlacementDiagnostic`.**
  Code: `Assets/_Project/Runtime/Core/Curriculum/Placement.cs`. Tests: `PlacementDiagnosticTests.cs` (new file).
  Refusals: constructor `PlacementDiagnostic(PlacementProbeItem writing)`: `writing == null || writing.skill != PlacementSkills.Writing` → `ArgumentException` ("A writing probe is required.").
- [ ] `Junie Lite / Luna` **JL-124 — Tests for `AnswerEvaluation`.**
  Code: `Assets/_Project/Runtime/Core/Learning/AnswerEvaluation.cs`. Tests: `AnswerEvaluationTests.cs`.
  Refusals: constructor `AnswerEvaluation(outcome, evidenceKind, canonicalAnswer, matchedAlternative, errorCategory)`: `!Enum.IsDefined(typeof(AnswerOutcome), outcome)` → `ArgumentOutOfRangeException`; `!EvidenceChannel.IsKnown(evidenceKind)` → `ArgumentException` ("Unknown answer evidence kind.").
- [ ] `Junie Lite / Luna` **JL-125 — Tests for `AnswerMatcher`.**
  Code: `Assets/_Project/Runtime/Core/Learning/AnswerMatcher.cs`. Tests: `AnswerMatcherTests.cs` (new file).
  No test calls: `Words(string value)`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-126 — Tests for `CourseProgress`.**
  Code: `Assets/_Project/Runtime/Core/Learning/CourseProgress.cs`. Tests: `CourseProgressTests.cs`.
  Refusals: `GainsSince(CourseProgress baseline)`: `baseline == null` → `ArgumentNullException`.
- [ ] `Junie Lite / Luna` **JL-127 — Tests for `LearningPolicy`.**
  Code: `Assets/_Project/Runtime/Core/Learning/LearningPolicy.cs`. Tests: `LearningPolicyTests.cs`.
  No test calls: `ReviewInterval(int stage)`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-128 — Tests for `ReviewPolicy`.**
  Code: `Assets/_Project/Runtime/Core/Learning/ReviewPolicy.cs`. Tests: `ReviewPolicyTests.cs`.
  Refusals: `Apply(SkillProgress current, AttemptEvidence attempt)`: `attempt == null` → `ArgumentNullException`; `!string.Equals(current.skillId, attempt.skillId, StringComparison.Ordinal)` → `ArgumentException` ("Attempt evidence skill ID does not match progress."). `NeedsReview(SkillProgress progress, DateTime utcNow)`: `progress == null` → `ArgumentNullException`; `utcNow.Kind != DateTimeKind.Utc` → `ArgumentException` ("Review time must be UTC.").
- [ ] `Junie Lite / Luna` **JL-129 — Tests for `LearningDiagnostics`.**
  Code: `Assets/_Project/Runtime/Core/Learning/SkillProgress.cs`. Tests: `LearningDiagnosticsTests.cs` (new file).
  Refusals: `Aggregate(SkillProfile profile)`: `profile == null` → `ArgumentNullException`.
  No test calls: `Aggregate(SkillProfile profile)`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-130 — Tests for `WeeklyReviewDocument`.**
  Code: `Assets/_Project/Runtime/Core/Learning/WeeklyReview.cs`. Tests: `WeeklyReviewTests.cs`.
  Refusals: `WeekStartUtc(DateTime utcNow)`: `utcNow.Kind != DateTimeKind.Utc` → `ArgumentException` ("Weekly review time must be UTC.").
- [ ] `Junie Lite / Luna` **JL-131 — Tests for `WeeklyPracticeWeek`.**
  Code: `Assets/_Project/Runtime/Core/Learning/WeeklyReview.cs`. Tests: `WeeklyPracticeWeekTests.cs` (new file).
  Refusals: `SecondsFor(string strand)`: "Unknown practice strand." → `ArgumentException`. `AddSeconds(string strand, double seconds)`: `!PracticeStrand.IsKnown(strand) || double.IsNaN(seconds) || double.IsInfinity(seconds) || seconds < 0d` → `ArgumentException` ("Invalid weekly practice activity.").
- [ ] `Junie Lite / Luna` **JL-132 — Tests for `MissionLevelPolicy`.**
  Code: `Assets/_Project/Runtime/Core/Missions/MissionLevelPolicy.cs`. Tests: `MissionLevelPolicyTests.cs` (new file).
  Refusals: `Suits(SessionPlan plan, string missionLevel, Curriculum curriculum)`: `plan == null` → `ArgumentNullException`; `curriculum == null` → `ArgumentNullException`.
- [ ] `Junie Lite / Luna` **JL-133 — Tests for `MissionResponseEvaluation`.**
  Code: `Assets/_Project/Runtime/Core/Missions/MissionResponseEvaluator.cs`. Tests: `MissionResponseEvaluationTests.cs` (new file).
  Refusals: constructor `MissionResponseEvaluation(string intentId, AnswerEvaluation evaluation)`: `evaluation == null` → `ArgumentNullException`.
- [ ] `Junie Lite / Luna` **JL-134 — Tests for `MissionRunner`.**
  Code: `Assets/_Project/Runtime/Core/Missions/MissionRunner.cs`. Tests: `MissionRunnerTests.cs`.
  Refusals: constructor `MissionRunner(MissionDefinition definition, SkillCatalog catalog)`: `definition == null` → `ArgumentNullException`. `CreateCheckpoint(string planId)`: "Mission checkpoint plan ID is required." → `ArgumentException`.
- [ ] `Junie Lite / Luna` **JL-135 — Tests for `MissionSessionPlanBuilder`.**
  Code: `Assets/_Project/Runtime/Core/Missions/MissionSessionPlan.cs`. Tests: `MissionSessionTests.cs`.
  Refusals: `TryAttach(plan, mission, catalog, skillCatalog, transferVariantId, attached)`: `plan == null` → `ArgumentNullException`; `mission == null` → `ArgumentNullException`; `catalog == null` → `ArgumentNullException`; `skillCatalog == null` → `ArgumentNullException`; `string.IsNullOrWhiteSpace(plan.id) || (plan.source != SessionPlanner.TodaySource && plan.source != SessionPlanner.ReviewOnlySource) || …` → `ArgumentException` ("Mission requires a valid Today or ReviewOnly plan without another mission."); `transferVariant == null || transferVariant.isLegacy || transferVariant.mode != ExerciseMode.TypedRecall || …` → `ArgumentException`.
- [ ] `Junie Lite / Luna` **JL-136 — Tests for `PersonalVocabularyCurriculumBuilder`.**
  Code: `Assets/_Project/Runtime/Core/PersonalVocabulary/PersonalVocabularyCurriculumBuilder.cs`. Tests: `PersonalVocabularyCurriculumBuilderTests.cs` (new file).
  Refusals: `ContentVersion(PersonalEntry[] entries)`: `entries == null` → `ArgumentNullException`; `entry == null` → `ArgumentException` ("Personal vocabulary contains a null entry.").
  No test calls: `UnitId(string entryId)`, `ExerciseId(string entryId, bool meaningToTerm)`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-137 — Tests for `CourseRoute`.**
  Code: `Assets/_Project/Runtime/Core/Planning/CourseRoute.cs`. Tests: `CourseRouteTests.cs` (new file).
  No test calls: `From(Curriculum curriculum, string unitId)`, `Resolve(Curriculum curriculum, ICollection<string> introducedExerciseIds, string unitId)`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-138 — Tests for `WeeklyTheme`.**
  Code: `Assets/_Project/Runtime/Core/Planning/WeeklyTheme.cs`. Tests: `CelebrationTests.cs`.
  No test calls: `WeekOf(DateTime utcNow)`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-139 — Tests for `WeeklyThemeProgress`.**
  Code: `Assets/_Project/Runtime/Core/Planning/WeeklyTheme.cs`. Tests: `WeeklyThemeProgressTests.cs` (new file).
  Refusals: `Record(string theme, string lessonId, DateTime utcNow)`: `string.IsNullOrWhiteSpace(lessonId)` → `ArgumentException` ("Lesson id is required.").
- [ ] `Junie Lite / Luna` **JL-140 — Tests for `StudyFocus`.**
  Code: `Assets/_Project/Runtime/Core/Profiles/AppSettings.cs`. Tests: `SettingsTests.cs`.
  No test calls: `Priority(focus, theme, mode, hasTranscript, hasConversation)`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-141 — Tests for `StoryDefinition`.**
  Code: `Assets/_Project/Runtime/Core/Stories/StoryDefinition.cs`. Tests: `StoryDefinitionTests.cs`.
  No test calls: `IsStableId(string value)`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-142 — Tests for `LessonCheckpointStore`, part 1.**
  Code: `Assets/_Project/Runtime/Application/Lessons/LessonCheckpointStore.cs`. Tests: `LessonCheckpointStoreTests.cs` (new file).
  Refusals: constructor `LessonCheckpointStore(repository, skillRepository, checkpoint, checkpointUnavailable, skillCheckpointUnavailable, checkpointInSkillProfile, checkpointConflict)`: `repository == null` → `ArgumentNullException`. `SaveSkillProfileAsync(SkillProfile snapshot, SessionCheckpoint checkpoint)`: `_skillRepository == null` → `InvalidOperationException` ("A skill profile repository is required."). `DiscardUnavailableAsync(Profile profile, SkillProfile skillProfile)`: `_skillRepository is not ISkillProfileCheckpointRepository checkpointRepository` → `InvalidOperationException` ("Skill checkpoint repository does not support explicit discard.").
  No test calls: `Remember(SessionCheckpoint checkpoint)`, `MarkUnavailable()`, `ForgetCleared()`, `SaveSkillProfileAsync(SkillProfile snapshot, SessionCheckpoint checkpoint)`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-143 — Tests for `LessonCheckpointStore`, part 2.**
  Code: `Assets/_Project/Runtime/Application/Lessons/LessonCheckpointStore.cs`. Tests: `LessonCheckpointStoreTests.cs`.
  No test calls: `SaveProfileAsync(Profile snapshot, SessionCheckpoint checkpoint)`, `ClearAsync(Profile profile, SkillProfile skillProfile)`, `DiscardUnavailableAsync(Profile profile, SkillProfile skillProfile)`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-144 — Tests for `LessonSession`, part 1.**
  Code: `Assets/_Project/Runtime/Application/Lessons/LessonSession.cs`. Tests: `LessonEvaluationFlowTests.cs`.
  Refusals: constructor `LessonSession(curriculum, repository, profile, checkpoint, checkpointUnavailable, skillRepository, skillProfile, skillCatalog, skillCheckpointUnavailable, checkpointInSkillProfile, checkpointConflict)`: `(checkpointUnavailable || skillCheckpointUnavailable) && checkpoint != null` → `ArgumentException` ("An unavailable checkpoint cannot be restored."); `checkpoint?.plan?.steps?.Any(step => step != null && step.isSkillStep) == true && (skillRepository == null || _skillCatalog == null)` → `ArgumentException` ("Skill session checkpoint requires its profile repository and catalog."). `StartVocabulary(string exerciseId, DateTime utcNow)`: `string.IsNullOrEmpty(exercise.vocabularyTerm)` → `ArgumentException` ("Unknown vocabulary exercise."). `ConfirmExternalCheckpointCleared()`: `_checkpoints.Saving || HasPendingSave || State == LessonSessionState.Persisting || State == LessonSessionState.SaveError` → `InvalidOperationException` ("A pending exercise checkpoint cannot be cleared externally."). `PersistAsync(double activeSeconds)`: `_checkpoints.Saving` → `InvalidOperationException` ("A save is already running."); `(_pending == null && _pendingSkillProfile == null && _pendingOutcome == null) || (State != LessonSessionState.Answered && State != …` → `InvalidOperationException` ("There is no answered result to save."). `ClearCheckpointAsync()`: `_checkpoints.Saving || HasPendingSave || State != LessonSessionState.Completed || !_planCompleted` → `InvalidOperationException` ("Only a saved completed plan checkpoint can be cleared.").
- [ ] `Junie Lite / Luna` **JL-145 — Tests for `LessonSession`, part 2.**
  Code: `Assets/_Project/Runtime/Application/Lessons/LessonSession.cs`. Tests: `LessonEvaluationFlowTests.cs`.
  Refusals: `DiscardUnavailableCheckpointAsync()`: `!_checkpoints.CheckpointUnavailable || _checkpoints.Saving || HasPendingSave || State != LessonSessionState.Ready` → `InvalidOperationException` ("Only an unavailable checkpoint can be discarded from the ready state.").
  No test calls: `IsMappedExercise(string exerciseId)`, `SkillProgressForExercise(string exerciseId)`, `HasLearningEvidenceForExercise(string exerciseId)`, `ConfirmExternalCheckpointCleared()`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-146 — Tests for `SessionBudget`.**
  Code: `Assets/_Project/Runtime/Application/Lessons/SessionBudget.cs`. Tests: `SessionBudgetTests.cs`.
  Refusals: constructor `SessionBudget(IClock clock)`: `clock == null` → `ArgumentNullException`. `Restore(int minutes, double activeSeconds, IEnumerable<SessionStepOutcome> outcomes)`: `double.IsNaN(activeSeconds) || double.IsInfinity(activeSeconds) || activeSeconds < 0d` → `ArgumentOutOfRangeException`.
- [ ] `Junie Lite / Luna` **JL-147 — Tests for `MissionSession`, part 1.**
  Code: `Assets/_Project/Runtime/Application/Missions/MissionSession.cs`. Tests: `MissionSessionTests.cs`.
  Refusals: constructor `MissionSession(curriculum, definition, catalog, skillCatalog, plan, repository, profile, checkpoint, skillRepository, skillProfile, checkpointInSkillProfile)`: `curriculum == null` → `ArgumentNullException`; `definition == null` → `ArgumentNullException`; `catalog == null` → `ArgumentNullException`; `skillCatalog == null` → `ArgumentNullException`; `plan == null` → `ArgumentNullException`; `_checkpointInSkillProfile && _skillRepository == null` → `ArgumentException` ("A skill-version mission plan requires its skill profile repository."); `_checkpointInSkillProfile && skillProfile == null` → `ArgumentException` ("A skill-version mission plan requires its loaded skill profile."); `!_checkpointInSkillProfile && _repository == null` → `ArgumentException` ("A legacy mission plan requires its v1 profile repository."); `!_checkpointInSkillProfile && _profile == null` → `ArgumentException` ("A legacy mission plan requires its v1 profile."); `_checkpointInSkillProfile && _skillProfile.sessionCheckpoint != null && checkpoint == null` → `ArgumentException` ("A saved skill mission checkpoint must be resumed or explicitly resolved."); `_checkpointInSkillProfile && checkpoint != null && JsonUtility.ToJson(_skillProfile.sessionCheckpoint) != JsonUtility.ToJson(checkpoint)` → `ArgumentException` ("Mission checkpoint does not match the skill profile checkpoint owner."); `checkpoint.plan.id != _plan.id || checkpoint.cursor != _plan.steps.Length` → `ArgumentException` ("Mission session must resume from the completed exercise portion of its plan."); `_plan.steps.Length != 0` → `ArgumentException` ("A mission cannot start before the planned exercise steps are committed.").
- [ ] `Junie Lite / Luna` **JL-148 — Tests for `MissionSession`, part 2.**
  Code: `Assets/_Project/Runtime/Application/Missions/MissionSession.cs`. Tests: `MissionSessionTests.cs`.
  Refusals: `RetrySaveAsync()`: `_pendingCheckpoint == null` → `InvalidOperationException` ("There is no failed mission checkpoint to retry."). `ClearCheckpointAsync()`: `_saving || _pendingCheckpoint != null` → `InvalidOperationException` ("Save the current mission checkpoint before closing the result."); `_runner.State == MissionRunState.Running` → `InvalidOperationException` ("A running mission cannot clear its checkpoint."). `ValidatePlan(SessionPlan plan, MissionDefinition definition, SkillCatalogIndex skillCatalog)`: `string.IsNullOrWhiteSpace(plan.id) || plan.mission == null || plan.steps == null || plan.mission.missionId != definition.id || …` → `ArgumentException` ("Mission session plan does not match the authored mission."); `transferVariant == null || transferVariant.isLegacy || transferVariant.primarySkillId != plan.mission.transfer.skillId || …` → `ArgumentException` ("Mission transfer plan no longer matches an authored independent variant.").
- [ ] `Junie Lite / Luna` **JL-149 — Tests for `MissionSession`, part 3.**
  Code: `Assets/_Project/Runtime/Application/Missions/MissionSession.cs`. Tests: `MissionSessionTests.cs`.
  No test calls: `SkipCurrentAsync(double activeSeconds)`, `ValidatePlan(SessionPlan plan, MissionDefinition definition, SkillCatalogIndex skillCatalog)`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-150 — Tests for `MissionSessionFactory`, part 1.**
  Code: `Assets/_Project/Runtime/Application/Missions/MissionSessionFactory.cs`. Tests: `MissionSessionFactoryTests.cs` (new file).
  Refusals: constructor `MissionSessionFactory(curriculum, content, catalog, skillCatalog, repository, skillRepository)`: `curriculum == null` → `ArgumentNullException`; `content == null` → `ArgumentNullException`; `catalog == null` → `ArgumentNullException`; `skillCatalog == null` → `ArgumentNullException`; `repository == null` → `ArgumentNullException`; `skillRepository == null` → `ArgumentNullException`. `AttachIfFits(SessionPlan plan)`: `plan == null` → `ArgumentNullException`.
- [ ] `Junie Lite / Luna` **JL-151 — Tests for `MissionSessionFactory`, part 2.**
  Code: `Assets/_Project/Runtime/Application/Missions/MissionSessionFactory.cs`. Tests: `MissionSessionFactoryTests.cs`.
  Refusals: `Create(plan, profile, skillProfile, checkpoint, checkpointInSkillProfile)`: `plan?.mission == null` → `ArgumentException` ("A mission session requires a planned mission."); `entry == null` → `ArgumentException` ("Session plan references unavailable authored mission "). `ValidateCheckpoint(SessionCheckpoint checkpoint)`: `checkpoint == null` → `ArgumentNullException`; `checkpoint.plan.mission == null` → `ArgumentException` ("Mission checkpoint has no planned mission."); `entry == null` → `ArgumentException` ("Mission checkpoint references unavailable content ").
  No test calls: `FindDefinition(string missionId)`, `FindMissionLevel(string missionId)`, `AttachIfFits(SessionPlan plan)`, `ValidateCheckpoint(SessionCheckpoint checkpoint)`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-152 — Tests for `PersonalVocabularySession`, part 1.**
  Code: `Assets/_Project/Runtime/Application/PersonalVocabulary/PersonalVocabularySession.cs`. Tests: `PersonalVocabularySessionTests.cs`.
  Refusals: constructor `PersonalVocabularySession(IPersonalVocabularyRepository repository, PersonalVocabulary vocabulary, IClock clock)`: `repository == null` → `ArgumentNullException`; `clock == null` → `ArgumentNullException`; `vocabulary == null` → `ArgumentNullException`. `DeleteAsync(string id)`: `candidate.entries.RemoveAll(entry => entry.id == id) != 1` → `InvalidOperationException` ("Personal entry does not exist."). `RetryPendingSaveAsync()`: `_pendingSave == null` → `InvalidOperationException` ("There is no personal vocabulary save to retry."). `AcceptVerifiedImport(PersonalVocabulary snapshot)`: `snapshot == null` → `ArgumentNullException`; `_pendingSave != null` → `InvalidOperationException` ("Retry the pending personal vocabulary save first.").
- [ ] `Junie Lite / Luna` **JL-153 — Tests for `PersonalVocabularySession`, part 2.**
  Code: `Assets/_Project/Runtime/Application/PersonalVocabulary/PersonalVocabularySession.cs`. Tests: `PersonalVocabularySessionTests.cs`.
  No test calls: `AcceptVerifiedImport(PersonalVocabulary snapshot)`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-154 — Tests for `PersonalVocabularyImportPreview`.**
  Code: `Assets/_Project/Runtime/Application/PersonalVocabulary/PersonalVocabularyTransferService.cs`. Tests: `PersonalVocabularyImportPreviewTests.cs` (new file).
  No test calls: `BelongsTo(object owner)`, `CopyCurrent()`, `CopyFor(PersonalVocabularyImportMode mode)`, `MarkApplied()`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-155 — Tests for `PersonalVocabularyTransferService`, part 1.**
  Code: `Assets/_Project/Runtime/Application/PersonalVocabulary/PersonalVocabularyTransferService.cs`. Tests: `PersonalVocabularyTransferServiceTests.cs` (new file).
  Refusals: constructor `PersonalVocabularyTransferService(IPersonalVocabularyRepository repository, IPersonalVocabularyTransferCodec codec, IPersonalVocabularyImportBackup backup, SkillCatalog skillCatalog)`: `repository == null` → `ArgumentNullException`; `codec == null` → `ArgumentNullException`; `backup == null` → `ArgumentNullException`.
- [ ] `Junie Lite / Luna` **JL-156 — Tests for `PersonalVocabularyTransferService`, part 2.**
  Code: `Assets/_Project/Runtime/Application/PersonalVocabulary/PersonalVocabularyTransferService.cs`. Tests: `PersonalVocabularyTransferServiceTests.cs`.
  Refusals: `ApplyImportAsync(PersonalVocabularyImportPreview preview, PersonalVocabularyImportMode mode)`: `preview == null` → `ArgumentNullException`; `!preview.BelongsTo(this)` → `ArgumentException` ("Import preview was created by a different transfer service."); `mode != PersonalVocabularyImportMode.Merge && mode != PersonalVocabularyImportMode.Replace` → `ArgumentOutOfRangeException`; `preview.WasApplied` → `InvalidOperationException` ("Import preview has already been applied."); `_importInProgress` → `InvalidOperationException` ("A personal vocabulary import is already in progress."); `!_codec.VocabulariesMatch(preview.CopyCurrent(), current)` → `InvalidOperationException` ("Personal vocabulary changed after import preview; create a new preview before importing."); `!_codec.VocabulariesMatch(candidate, restored)` → `IOException`.
- [ ] `Junie Lite / Luna` **JL-157 — Tests for `WeeklyReviewSession`.**
  Code: `Assets/_Project/Runtime/Application/Reviews/WeeklyReviewSession.cs`. Tests: `WeeklyReviewTests.cs`.
  Refusals: constructor `WeeklyReviewSession(IWeeklyReviewRepository repository, WeeklyReviewDocument document, IClock clock)`: `repository == null` → `ArgumentNullException`; `document == null` → `ArgumentNullException`; `clock == null` → `ArgumentNullException`. `TrackActivity(string strand)`: `strand != null && !PracticeStrand.IsKnown(strand)` → `ArgumentException` ("Unknown practice strand."); `double.IsNaN(monotonicNow) || double.IsInfinity(monotonicNow)` → `InvalidOperationException` ("Monotonic clock returned an invalid time."); `utcNow.Kind != DateTimeKind.Utc` → `InvalidOperationException` ("Weekly review clock must return UTC."). `RecordUserInteraction(string strand)`: `double.IsNaN(monotonicNow) || double.IsInfinity(monotonicNow)` → `InvalidOperationException` ("Monotonic clock returned an invalid time.").
- [ ] `Junie Lite / Luna` **JL-158 — Tests for `AdSession`.**
  Code: `Assets/_Project/Runtime/Application/Settings/AdSession.cs`. Tests: `AdSessionTests.cs` (new file).
  Refusals: constructor `AdSession(IInterstitialAds ads, SettingsSession settings, IClock clock, Action save)`: `ads == null` → `ArgumentNullException`; `settings == null` → `ArgumentNullException`; `clock == null` → `ArgumentNullException`; `save == null` → `ArgumentNullException`.
- [ ] `Junie Lite / Luna` **JL-159 — Tests for `DailyWordReminderSession`.**
  Code: `Assets/_Project/Runtime/Application/Settings/DailyWordReminderSession.cs`. Tests: `DailyWordTests.cs`.
  Refusals: constructor `DailyWordReminderSession(DailyWordCatalog catalog, IDailyWordNotificationScheduler scheduler, Func<Awaitable> nextFrameAsync)`: `catalog == null` → `ArgumentNullException`; `scheduler == null` → `ArgumentNullException`.
  No test calls: `DisableAsync()`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-160 — Tests for `SettingsSession`.**
  Code: `Assets/_Project/Runtime/Application/Settings/SettingsSession.cs`. Tests: `SettingsTests.cs`.
  Refusals: constructor `SettingsSession(ISettingsRepository repository, AppSettings settings)`: `settings == null` → `ArgumentNullException`; `settings == null) throw new ArgumentNullException(nameof(settings)); settings.Validate();` → `ArgumentNullException`. `RecordLearningActivity(DateTime utcNow)`: `utcNow.Kind != DateTimeKind.Utc` → `ArgumentException` ("Learning activity time must be UTC.").
  No test calls: `SelectSounds(bool enabled)`, `SelectMotion(bool enabled)`, `WeeklyThemeLessons(DateTime utcNow)`, `RecordWeeklyThemeLesson(string theme, string lessonId, DateTime utcNow)`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-161 — Tests for `StoryProgressSession`, part 1.**
  Code: `Assets/_Project/Runtime/Application/Stories/StoryProgressSession.cs`. Tests: `StoryProgressSessionTests.cs`.
  Refusals: constructor `StoryProgressSession(StoryContentCatalog catalog, IStoryProgressRepository repository, StoryProgressDocument progress, IClock clock)`: `catalog == null` → `ArgumentNullException`; `repository == null` → `ArgumentNullException`; `progress == null` → `ArgumentNullException`; `clock == null` → `ArgumentNullException`. `OpenStory(string storyId)`: `HasPendingSave` → `InvalidOperationException` ("Retry the pending story progress save before opening another story."); `story == null` → `ArgumentException` ("Story is not in the content catalog."). `CloseStory()`: `HasPendingSave` → `InvalidOperationException` ("Retry the pending story progress save before leaving the reader.").
- [ ] `Junie Lite / Luna` **JL-162 — Tests for `StoryProgressSession`, part 2.**
  Code: `Assets/_Project/Runtime/Application/Stories/StoryProgressSession.cs`. Tests: `StoryProgressSessionTests.cs`.
  Refusals: `SelectChoice(string choiceId)`: "No story is open." → `InvalidOperationException`; `episode.choices.All(choice => choice.id != choiceId)` → `ArgumentException` ("Story choice is not part of the current episode."). `ContinueAsync()`: `HasPendingSave` → `InvalidOperationException` ("Retry the pending story progress save first."). `PreviousAsync()`: `HasPendingSave` → `InvalidOperationException` ("Retry the pending story progress save first."). `ReplayAsync()`: `HasPendingSave` → `InvalidOperationException` ("Retry the pending story progress save first."). `RetryPendingSaveAsync()`: `_pendingSave == null` → `InvalidOperationException` ("There is no story progress save to retry.").
  No test calls: `CloseStory()`, `SelectChoice(string choiceId)`, `ReplayAsync()`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-163 — Tests for `JsonLocalizationProvider`.**
  Code: `Assets/_Project/Runtime/Infrastructure/Localization/JsonLocalizationProvider.cs`. Tests: `JsonLocalizationProviderTests.cs` (new file).
  Refusals: `SetLocaleAsync(string locale, CancellationToken cancellationToken)`: `arguments.Length > 0) text = string.Format(CultureInfo.InvariantCulture, text, arguments); return true; } public async Awaitable …` → `ArgumentException` ("Unsupported locale.").
  No test calls: `TryGet(string key, object[] arguments, out string text)`, `SetLocaleAsync(string locale, CancellationToken cancellationToken)`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-164 — Tests for `PersonalVocabularyImportBackupRepository`.**
  Code: `Assets/_Project/Runtime/Infrastructure/Persistence/PersonalVocabularyImportBackupRepository.cs`. Tests: `PersonalVocabularyImportBackupRepositoryTests.cs` (new file).
  Refusals: constructor `PersonalVocabularyImportBackupRepository(SaveStore store, SkillCatalog skillCatalog)`: `store == null` → `ArgumentNullException`. `CreateVerifiedBackupAsync(PersonalVocabulary snapshot)`: `snapshot == null` → `ArgumentNullException`; `JsonUtility.ToJson(detached) != JsonUtility.ToJson(restored)` → `InvalidSaveDataException`.
- [ ] `Junie Lite / Luna` **JL-165 — Tests for `PersonalVocabularyRepository`.**
  Code: `Assets/_Project/Runtime/Infrastructure/Persistence/PersonalVocabularyRepository.cs`. Tests: `PersonalVocabularyRepositoryTests.cs`.
  Refusals: constructor `PersonalVocabularyRepository(SaveStore store, SkillCatalog skillCatalog)`: `store == null` → `ArgumentNullException`. `LoadAsync()`: `data == null` → `ArgumentException` ("Empty personal vocabulary."); `data == null) throw new ArgumentException("Empty personal vocabulary."); data.Validate(_skillCatalog); } catch (ArgumentException error` → `InvalidSaveDataException` ("Invalid personal vocabulary; original files preserved."). `SaveAsync(PersonalVocabulary snapshot)`: `WritesBlocked` → `InvalidOperationException` ("Unsupported personal vocabulary data is preserved unchanged."); `snapshot == null` → `ArgumentNullException`.
- [ ] `Junie Lite / Luna` **JL-166 — Tests for `PersonalVocabularyTransferCodec`.**
  Code: `Assets/_Project/Runtime/Infrastructure/Persistence/PersonalVocabularyTransferCodec.cs`. Tests: `PersonalVocabularyTransferTests.cs`.
  Refusals: `Serialize(PersonalVocabularyExportDocument document)`: `document == null` → `ArgumentNullException`.
  No test calls: `VocabulariesMatch(PersonalVocabulary left, PersonalVocabulary right)`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-167 — Tests for `ProfileRepository`.**
  Code: `Assets/_Project/Runtime/Infrastructure/Persistence/ProfileRepository.cs`. Tests: `SessionCheckpointTests.cs`.
  Refusals: `LoadStateAsync()`: `data == null` → `ArgumentException` ("Empty profile."); `data == null) throw new ArgumentException("Empty profile."); data.ToProfile().Validate(_curriculum); } catch (ArgumentException error` → `InvalidSaveDataException` ("Invalid English profile; original files preserved."). `SaveAsync(Profile snapshot, SessionCheckpoint checkpoint)`: `_checkpointUnavailable` → `InvalidOperationException` ("Unavailable checkpoint must be explicitly discarded before saving."). `DiscardUnavailableCheckpointAsync(Profile snapshot)`: `!_checkpointUnavailable` → `InvalidOperationException` ("There is no unavailable checkpoint to discard.").
- [ ] `Junie Lite / Luna` **JL-168 — Tests for `ProfileDocument`.**
  Code: `Assets/_Project/Runtime/Infrastructure/Persistence/ProfileRepository.cs`. Tests: `SessionCheckpointTests.cs`.
  No test calls: `ToSaveState()`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-169 — Tests for `LocalProfileDiagnostics`.**
  Code: `Assets/_Project/Runtime/Infrastructure/Persistence/ProfileRepository.cs`. Tests: `LocalProfileDiagnosticsTests.cs` (new file).
  Refusals: `GetJsonUtf8ByteCount(T snapshot)`: `ReferenceEquals(snapshot, null)` → `ArgumentNullException`. `SaveAsync(SaveStore store, string slot, T snapshot)`: `store == null` → `ArgumentNullException`.
  No test calls: `LogLearningActivity(SkillProfile profile)`. Cover the usual result and the boundary.
- [ ] `Junie Lite / Luna` **JL-170 — Tests for `SettingsRepository`.**
  Code: `Assets/_Project/Runtime/Infrastructure/Persistence/SettingsRepository.cs`. Tests: `SettingsTests.cs`.
  Refusals: constructor `SettingsRepository(SaveStore store)`: `store == null` → `ArgumentNullException`. `LoadAsync()`: `data == null` → `ArgumentException` ("Empty settings."); `data == null) throw new ArgumentException("Empty settings."); data.Validate(); } catch (ArgumentException error` → `InvalidSaveDataException` ("Invalid settings; original files preserved."). `SaveAsync(AppSettings snapshot)`: `_preserveStoredFile` → `InvalidOperationException` ("Stored settings are unreadable and are preserved unchanged.").
- [ ] `Junie Lite / Luna` **JL-171 — Tests for `SkillProfileRepository`, part 1.**
  Code: `Assets/_Project/Runtime/Infrastructure/Persistence/SkillProfileRepository.cs`. Tests: `SkillProfileRepositoryTests.cs`.
  Refusals: constructor `SkillProfileRepository(SaveStore store, Curriculum curriculum)`: `store == null` → `ArgumentNullException`. `LoadAsync()`: `data == null` → `ArgumentException` ("Empty skill profile."); `_curriculum == null` → `ArgumentException` ("Skill session checkpoint validation requires the current curriculum."); "Invalid skill profile; original files preserved." → `InvalidSaveDataException`. `SaveAsync(SkillProfile snapshot)`: `_checkpointUnavailable` → `InvalidOperationException` ("Unavailable skill checkpoint must be explicitly discarded before saving."); `_preserveStoredFile` → `InvalidOperationException` ("Unsupported skill profile data is preserved unchanged."); `snapshot == null` → `ArgumentNullException`.
- [ ] `Junie Lite / Luna` **JL-172 — Tests for `SkillProfileRepository`, part 2.**
  Code: `Assets/_Project/Runtime/Infrastructure/Persistence/SkillProfileRepository.cs`. Tests: `SkillProfileRepositoryTests.cs`.
  Refusals: `DiscardUnavailableCheckpointAsync(SkillProfile snapshot)`: `!_checkpointUnavailable` → `InvalidOperationException` ("There is no unavailable skill checkpoint to discard."); `_preserveStoredFile` → `InvalidOperationException` ("Unsupported skill profile data is preserved unchanged."); `snapshot == null` → `ArgumentNullException`.
- [ ] `Junie Lite / Luna` **JL-173 — Tests for `StoryProgressRepository`.**
  Code: `Assets/_Project/Runtime/Infrastructure/Persistence/StoryProgressRepository.cs`. Tests: `StoryProgressRepositoryTests.cs`.
  Refusals: constructor `StoryProgressRepository(SaveStore store)`: `store == null` → `ArgumentNullException`. `SaveAsync(StoryProgressDocument snapshot)`: `snapshot == null` → `ArgumentNullException`; `WritesBlocked` → `InvalidOperationException` ("Unsupported story progress is preserved unchanged.").
- [ ] `Junie Lite / Luna` **JL-174 — Tests for `WeeklyReviewRepository`.**
  Code: `Assets/_Project/Runtime/Infrastructure/Persistence/WeeklyReviewRepository.cs`. Tests: `WeeklyReviewRepositoryTests.cs` (new file).
  Refusals: constructor `WeeklyReviewRepository(SaveStore store)`: `store == null` → `ArgumentNullException`. `SaveAsync(WeeklyReviewDocument snapshot)`: `snapshot == null` → `ArgumentNullException`; `WritesBlocked` → `InvalidOperationException` ("Unsupported weekly review data is preserved unchanged.").

### Steps for meaning hints

LE-189 split by unit. In the named file replace only the `hint` values that start with "Начало ответа". Follow the general rules in "Steps for unit tasks".

1. Write a short Russian hint that explains the meaning, use or grammar in up to 90 characters. For `seat`: "то, на чём сидят в автобусе".
2. Never write the answer, its first letters or its direct translation when the context already shows that translation.
3. The hint must point to one answer among the `options`.
4. Find the rest with `git grep -c "Начало ответа" -- Content/Units/FILE`; the count must become zero. Then run the three content checks from step 5.

- [ ] `Junie Lite / Luna` **JL-175 — `a0.coffee`: meaning hints.**
  File: `Content/Units/a0.coffee.json` — 1 hints start with "Начало ответа". Exercises: `a0.coffee.coffee`.
- [ ] `Junie Lite / Luna` **JL-176 — `a0.days`: meaning hints.**
  File: `Content/Units/a0.days.json` — 1 hints start with "Начало ответа". Exercises: `a0.days.monday`.
- [ ] `Junie Lite / Luna` **JL-177 — `a0.family`: meaning hints.**
  File: `Content/Units/a0.family.json` — 1 hints start with "Начало ответа". Exercises: `a0.family.my-family`.
- [ ] `Junie Lite / Luna` **JL-178 — `a0.hello`: meaning hints.**
  File: `Content/Units/a0.hello.json` — 1 hints start with "Начало ответа". Exercises: `a0.hello.hello`.
- [ ] `Junie Lite / Luna` **JL-179 — `a0.my-name`: meaning hints.**
  File: `Content/Units/a0.my-name.json` — 1 hints start with "Начало ответа". Exercises: `a0.my-name.name`.
- [ ] `Junie Lite / Luna` **JL-180 — `a0.numbers`: meaning hints.**
  File: `Content/Units/a0.numbers.json` — 1 hints start with "Начало ответа". Exercises: `a0.numbers.two`.
- [ ] `Junie Lite / Luna` **JL-181 — `a0.where-things`: meaning hints.**
  File: `Content/Units/a0.where-things.json` — 1 hints start with "Начало ответа". Exercises: `a0.where-things.phone`.
- [ ] `Junie Lite / Luna` **JL-182 — `a1.bus-stop`: meaning hints.**
  File: `Content/Units/a1.bus-stop.json` — 12 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-183 — `a1.bus-vocabulary`: meaning hints.**
  File: `Content/Units/a1.bus-vocabulary.json` — 16 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-184 — `a1.classroom`: meaning hints.**
  File: `Content/Units/a1.classroom.json` — 13 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-185 — `a1.contact-details`: meaning hints.**
  File: `Content/Units/a1.contact-details.json` — 13 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-186 — `a1.dates-and-days`: meaning hints.**
  File: `Content/Units/a1.dates-and-days.json` — 13 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-187 — `a1.everyday-expressions`: meaning hints.**
  File: `Content/Units/a1.everyday-expressions.json` — 15 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-188 — `a1.everyday-phrasal`: meaning hints.**
  File: `Content/Units/a1.everyday-phrasal.json` — 15 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-189 — `a1.everyday-words`: meaning hints.**
  File: `Content/Units/a1.everyday-words.json` — 15 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-190 — `a1.family-people`: meaning hints.**
  File: `Content/Units/a1.family-people.json` — 13 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-191 — `a1.food-shopping`: meaning hints.**
  File: `Content/Units/a1.food-shopping.json` — 13 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-192 — `a1.getting-around`: meaning hints.**
  File: `Content/Units/a1.getting-around.json` — 15 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-193 — `a1.health-basics`: meaning hints.**
  File: `Content/Units/a1.health-basics.json` — 13 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-194 — `a1.home-essentials`: meaning hints.**
  File: `Content/Units/a1.home-essentials.json` — 15 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-195 — `a1.introductions`: meaning hints.**
  File: `Content/Units/a1.introductions.json` — 13 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-196 — `a1.meet-up`: meaning hints.**
  File: `Content/Units/a1.meet-up.json` — 13 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-197 — `a1.numbers-money`: meaning hints.**
  File: `Content/Units/a1.numbers-money.json` — 13 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-198 — `a1.opening-hours`: meaning hints.**
  File: `Content/Units/a1.opening-hours.json` — 13 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-199 — `a1.ordering-food`: meaning hints.**
  File: `Content/Units/a1.ordering-food.json` — 15 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-200 — `a1.public-transport-actions`: meaning hints.**
  File: `Content/Units/a1.public-transport-actions.json` — 15 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-201 — `a1.question-words`: meaning hints.**
  File: `Content/Units/a1.question-words.json` — 13 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-202 — `a1.room-viewing`: meaning hints.**
  File: `Content/Units/a1.room-viewing.json` — 13 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-203 — `a1.routines`: meaning hints.**
  File: `Content/Units/a1.routines.json` — 13 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-204 — `a1.services`: meaning hints.**
  File: `Content/Units/a1.services.json` — 13 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-205 — `a1.shop-size`: meaning hints.**
  File: `Content/Units/a1.shop-size.json` — 13 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-206 — `a1.weather-clothes`: meaning hints.**
  File: `Content/Units/a1.weather-clothes.json` — 13 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-207 — `a1.weekend-hobbies`: meaning hints.**
  File: `Content/Units/a1.weekend-hobbies.json` — 13 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-208 — `a1.work-messages`: meaning hints.**
  File: `Content/Units/a1.work-messages.json` — 13 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-209 — `a1.workplace`: meaning hints.**
  File: `Content/Units/a1.workplace.json` — 13 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-210 — `a2.change-booking`: meaning hints.**
  File: `Content/Units/a2.change-booking.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-211 — `a2.choosing-flat`: meaning hints.**
  File: `Content/Units/a2.choosing-flat.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-212 — `a2.conversation`: meaning hints.**
  File: `Content/Units/a2.conversation.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-213 — `a2.delays-luggage`: meaning hints.**
  File: `Content/Units/a2.delays-luggage.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-214 — `a2.delivery-update`: meaning hints.**
  File: `Content/Units/a2.delivery-update.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-215 — `a2.during-outage`: meaning hints.**
  File: `Content/Units/a2.during-outage.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-216 — `a2.everyday-expressions`: meaning hints.**
  File: `Content/Units/a2.everyday-expressions.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-217 — `a2.everyday-phrasal`: meaning hints.**
  File: `Content/Units/a2.everyday-phrasal.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-218 — `a2.everyday-words`: meaning hints.**
  File: `Content/Units/a2.everyday-words.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-219 — `a2.experience`: meaning hints.**
  File: `Content/Units/a2.experience.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-220 — `a2.forms-and-changes`: meaning hints.**
  File: `Content/Units/a2.forms-and-changes.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-221 — `a2.health-advice`: meaning hints.**
  File: `Content/Units/a2.health-advice.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-222 — `a2.health-visit`: meaning hints.**
  File: `Content/Units/a2.health-visit.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-223 — `a2.invitations`: meaning hints.**
  File: `Content/Units/a2.invitations.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-224 — `a2.last-weekend`: meaning hints.**
  File: `Content/Units/a2.last-weekend.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-225 — `a2.packing`: meaning hints.**
  File: `Content/Units/a2.packing.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-226 — `a2.past-continuous`: meaning hints.**
  File: `Content/Units/a2.past-continuous.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-227 — `a2.past`: meaning hints.**
  File: `Content/Units/a2.past.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-228 — `a2.phrasal-morning`: meaning hints.**
  File: `Content/Units/a2.phrasal-morning.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-229 — `a2.plans`: meaning hints.**
  File: `Content/Units/a2.plans.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-230 — `a2.progress-update`: meaning hints.**
  File: `Content/Units/a2.progress-update.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-231 — `a2.return-item`: meaning hints.**
  File: `Content/Units/a2.return-item.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-232 — `a2.service-desk`: meaning hints.**
  File: `Content/Units/a2.service-desk.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-233 — `a2.technical-help`: meaning hints.**
  File: `Content/Units/a2.technical-help.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-234 — `a2.travel-changes`: meaning hints.**
  File: `Content/Units/a2.travel-changes.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-235 — `a2.video-calls`: meaning hints.**
  File: `Content/Units/a2.video-calls.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-236 — `a2.word-choice`: meaning hints.**
  File: `Content/Units/a2.word-choice.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-237 — `a2.word-use`: meaning hints.**
  File: `Content/Units/a2.word-use.json` — 25 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-238 — `b1.clarify-requirements`: meaning hints.**
  File: `Content/Units/b1.clarify-requirements.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-239 — `b1.collocations`: meaning hints.**
  File: `Content/Units/b1.collocations.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-240 — `b1.conditions`: meaning hints.**
  File: `Content/Units/b1.conditions.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-241 — `b1.cv-profile`: meaning hints.**
  File: `Content/Units/b1.cv-profile.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-242 — `b1.daily-standup`: meaning hints.**
  File: `Content/Units/b1.daily-standup.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-243 — `b1.disagree-politely`: meaning hints.**
  File: `Content/Units/b1.disagree-politely.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-244 — `b1.duration`: meaning hints.**
  File: `Content/Units/b1.duration.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-245 — `b1.everyday-expressions`: meaning hints.**
  File: `Content/Units/b1.everyday-expressions.json` — 39 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-246 — `b1.everyday-phrasal`: meaning hints.**
  File: `Content/Units/b1.everyday-phrasal.json` — 39 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-247 — `b1.everyday-words`: meaning hints.**
  File: `Content/Units/b1.everyday-words.json` — 39 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-248 — `b1.explain-reasons`: meaning hints.**
  File: `Content/Units/b1.explain-reasons.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-249 — `b1.express-concerns`: meaning hints.**
  File: `Content/Units/b1.express-concerns.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-250 — `b1.household-repair`: meaning hints.**
  File: `Content/Units/b1.household-repair.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-251 — `b1.learning-progress`: meaning hints.**
  File: `Content/Units/b1.learning-progress.json` — 10 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-252 — `b1.meet-new-people`: meaning hints.**
  File: `Content/Units/b1.meet-new-people.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-253 — `b1.meeting-summary`: meaning hints.**
  File: `Content/Units/b1.meeting-summary.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-254 — `b1.messages`: meaning hints.**
  File: `Content/Units/b1.messages.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-255 — `b1.negotiate-deadline`: meaning hints.**
  File: `Content/Units/b1.negotiate-deadline.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-256 — `b1.neighbour-project`: meaning hints.**
  File: `Content/Units/b1.neighbour-project.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-257 — `b1.neighbour-surprise-day`: meaning hints.**
  File: `Content/Units/b1.neighbour-surprise-day.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-258 — `b1.phrasal-actions`: meaning hints.**
  File: `Content/Units/b1.phrasal-actions.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-259 — `b1.phrasal-arrangements`: meaning hints.**
  File: `Content/Units/b1.phrasal-arrangements.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-260 — `b1.phrasal-work`: meaning hints.**
  File: `Content/Units/b1.phrasal-work.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-261 — `b1.project-brief`: meaning hints.**
  File: `Content/Units/b1.project-brief.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-262 — `b1.propose-solutions`: meaning hints.**
  File: `Content/Units/b1.propose-solutions.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-263 — `b1.reported-update`: meaning hints.**
  File: `Content/Units/b1.reported-update.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-264 — `b1.return-refund`: meaning hints.**
  File: `Content/Units/b1.return-refund.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-265 — `b1.share-experience`: meaning hints.**
  File: `Content/Units/b1.share-experience.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-266 — `b1.share-opinion`: meaning hints.**
  File: `Content/Units/b1.share-opinion.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-267 — `b1.support-a-point`: meaning hints.**
  File: `Content/Units/b1.support-a-point.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-268 — `b1.travel-repair`: meaning hints.**
  File: `Content/Units/b1.travel-repair.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-269 — `b1.troubleshooting`: meaning hints.**
  File: `Content/Units/b1.troubleshooting.json` — 10 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-270 — `b1.used-to`: meaning hints.**
  File: `Content/Units/b1.used-to.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-271 — `b1.video-support`: meaning hints.**
  File: `Content/Units/b1.video-support.json` — 10 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-272 — `b1.word-deadlines`: meaning hints.**
  File: `Content/Units/b1.word-deadlines.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-273 — `b1.work-experience`: meaning hints.**
  File: `Content/Units/b1.work-experience.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-274 — `b1.work-requirements`: meaning hints.**
  File: `Content/Units/b1.work-requirements.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-275 — `b2.architecture-options`: meaning hints.**
  File: `Content/Units/b2.architecture-options.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-276 — `b2.bug-report`: meaning hints.**
  File: `Content/Units/b2.bug-report.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-277 — `b2.code-review-feedback`: meaning hints.**
  File: `Content/Units/b2.code-review-feedback.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-278 — `b2.decisions`: meaning hints.**
  File: `Content/Units/b2.decisions.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-279 — `b2.disagree-with-evidence`: meaning hints.**
  File: `Content/Units/b2.disagree-with-evidence.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-280 — `b2.everyday-expressions`: meaning hints.**
  File: `Content/Units/b2.everyday-expressions.json` — 39 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-281 — `b2.everyday-phrasal`: meaning hints.**
  File: `Content/Units/b2.everyday-phrasal.json` — 39 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-282 — `b2.everyday-words`: meaning hints.**
  File: `Content/Units/b2.everyday-words.json` — 39 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-283 — `b2.evidence`: meaning hints.**
  File: `Content/Units/b2.evidence.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-284 — `b2.follow-complex-instructions`: meaning hints.**
  File: `Content/Units/b2.follow-complex-instructions.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-285 — `b2.hypotheses`: meaning hints.**
  File: `Content/Units/b2.hypotheses.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-286 — `b2.idioms`: meaning hints.**
  File: `Content/Units/b2.idioms.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-287 — `b2.lunch-space`: meaning hints.**
  File: `Content/Units/b2.lunch-space.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-288 — `b2.meeting-actions`: meaning hints.**
  File: `Content/Units/b2.meeting-actions.json` — 10 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-289 — `b2.meeting-follow-up`: meaning hints.**
  File: `Content/Units/b2.meeting-follow-up.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-290 — `b2.negotiate-compromise`: meaning hints.**
  File: `Content/Units/b2.negotiate-compromise.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-291 — `b2.negotiation`: meaning hints.**
  File: `Content/Units/b2.negotiation.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-292 — `b2.phrasal-followup`: meaning hints.**
  File: `Content/Units/b2.phrasal-followup.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-293 — `b2.presentation-brief`: meaning hints.**
  File: `Content/Units/b2.presentation-brief.json` — 10 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-294 — `b2.professional-correspondence`: meaning hints.**
  File: `Content/Units/b2.professional-correspondence.json` — 10 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-295 — `b2.project-risk`: meaning hints.**
  File: `Content/Units/b2.project-risk.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-296 — `b2.proverbs`: meaning hints.**
  File: `Content/Units/b2.proverbs.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-297 — `b2.reporting`: meaning hints.**
  File: `Content/Units/b2.reporting.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-298 — `b2.summarize-discussion`: meaning hints.**
  File: `Content/Units/b2.summarize-discussion.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-299 — `b2.weigh-trade-offs`: meaning hints.**
  File: `Content/Units/b2.weigh-trade-offs.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-300 — `b2.word-evidence`: meaning hints.**
  File: `Content/Units/b2.word-evidence.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-301 — `b2.write-clear-email`: meaning hints.**
  File: `Content/Units/b2.write-clear-email.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-302 — `b2.write-procedure`: meaning hints.**
  File: `Content/Units/b2.write-procedure.json` — 34 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-303 — `c1.everyday-expressions`: meaning hints.**
  File: `Content/Units/c1.everyday-expressions.json` — 5 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-304 — `c1.everyday-phrasal`: meaning hints.**
  File: `Content/Units/c1.everyday-phrasal.json` — 5 hints start with "Начало ответа".
- [ ] `Junie Lite / Luna` **JL-305 — `c1.everyday-words`: meaning hints.**
  File: `Content/Units/c1.everyday-words.json` — 5 hints start with "Начало ответа".

### Follow-ups

- [ ] `Sonnet / Sol` **LE-291 - Require `canDo` in every unit.** After the unit tasks above, make `Tools/Validate-Content.py` and `Curriculum.Validate` reject a unit without it. Done when removing
  one string fails both with the unit id.
- [ ] `Sonnet / Sol` **LE-292 - Keep the hint and length checks.** Add the two heuristics (answer inside `hint`, right option over 1.6 times longer) to the validator as warnings with a count.
  Done when the count is printed and a test covers one good and one bad exercise.
- [ ] `Opus / Astra` **LE-293 - Review the new can-do statements.** Read all of them by level for truth and tone; a statement must match what the lesson really asks. Done when every level is read
  and wrong ones are fixed.

## References

| Concern | Source |
|---|---|
| Product, curriculum, learning and feedback rules | [GDD](02_GDD.md), [learning design](03_LEARNING_DESIGN.md) |
| Outcomes and course gaps | [Course outcome matrix](COURSE_OUTCOME_MATRIX.md) |
| Lesson format and templates | [Content specification](04_CONTENT_SPEC.md), [templates](CONTENT_AUTHORING_TEMPLATES.md) |
| Screens and interaction | [UX and UI](05_UX_UI.md) |
| Architecture | [Technical design](06_TECH_DESIGN.md) |
| Scope, checks, assets | [Roadmap](07_ROADMAP.md), [validation](VALIDATION.md), [assets](ASSETS.md) |
