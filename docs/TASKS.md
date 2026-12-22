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
reproduction. The phase order is in the [roadmap](07_ROADMAP.md#delivery-plan); start with phase 1.

## P1 — Learning flow

- [ ] **LE-227 - Drop only the affected step after a My Words change.** `[read]` Editing entries the paused plan does
  not use now keeps it. A changed or deleted entry that the plan uses still makes the whole checkpoint unavailable.
  Done when only that step is removed and the rest of the plan resumes.
## P2 — UX and accessibility

- [ ] **LE-180 - Narrow 600x720 captures of every screen in every theme** with no clipped controls.

- [ ] **LE-229 - Open the first run at the top.** `[read]` The first Today capture is scrolled down and cuts off the
  welcome card with "start from zero" and "find my level"; the likely cause is `ScrollTo` on a section taller than the
  viewport. Done when a PlayMode test shows the welcome title and both actions at 1280x720 and 960x540.
- [ ] **LE-230 - Put the main action first on Today.** Show one next step, its duration and Start without scrolling at
  1280x720 and 960x540. Keep the four time choices in one row, shorten the topic heading, move secondary statistics to
  Progress and stop leading with "0 of 5,613".
- [ ] **LE-231 - Rework the Practice hub.** Group subjects apart from tools (dictionary, pictures, My Words, stories,
  placement), give each tool an icon and one line of description, remove the orphan full-width card, make "By level" look
  like a control and add topic search in Russian and English.
- [ ] **LE-232 - Rework Progress.** Use one scroll area instead of fixed-height lists inside a scroll view, group topics
  by level with collapsed finished groups, and let a topic row open that topic.
- [ ] **LE-233 - Compact the lesson header.** Five metadata lines precede the task. Keep the step progress and exit
  visible and move the rest to details. Done when prompt, input and Check fit at 960x540 for typed and choice cards.
- [ ] **LE-234 - Show the learner's answer beside the correct one** with word-level differences marked by text or shape
  as well as color. Cover typed, translation and correction cards; do not change scoring.
- [ ] **LE-235 - Structure the rule card**: pattern, English examples, Russian explanation and a common mistake as
  separate authored labels instead of one block of text. Long rules stay scrollable.
- [ ] **LE-236 - Show topic completion inside a Today plan as a short note**, not a full completion screen in the middle
  of the session.
- [ ] **LE-237 - Make Enter finish the finished plan.** `[read]` "Finish" is styled as primary, but focus goes to
  "Continue", so Enter starts another plan. Cover the plan-done and time-reached screens.
- [ ] **LE-238 - Keep navigation consistent.** Add icons with labels, mark the current section, provide one Back rule for
  dictionary, stories, placement and pictures, and define which destinations stay available during a lesson.
- [ ] **LE-239 - Handle Android Back and exit.** Back closes the top layer, then returns to the previous screen, then
  leaves the app from Home, never losing a saved answer. Cover the mapping with input tests; device behavior belongs to
  LE-216.
- [ ] **LE-240 - Configure answer fields for touch keyboards.** Disable autocorrection and suggestions where Unity
  allows it, choose the keyboard type, and keep the prompt and Check above the keyboard. Test with a simulated keyboard
  area and record what only a device can show.
- [ ] **LE-241 - Stop the session budget when the window loses focus.** `[read]` It stops only on application pause, so
  Alt+Tab on PC uses up the chosen time, against the active-time rule in the GDD.
- [ ] **LE-242 - Offer voice recording only on request.** Do not show two disabled recording buttons on the first A0
  card; open the recorder from one optional action with a short explanation.
- [ ] **LE-243 - Rewrite technical interface wording** in plain Russian, for example "история учебных свидетельств",
  and correct `welcomeChooseNote`, which says topics are below.
- [ ] **LE-244 - Add a text size setting** (100%, 115%, 130%) with no clipped controls at 960x540 and 600x720.

## P2 — Visual design

- [ ] **LE-245 - Define design tokens and component states** in the UX document and USS: type, spacing, radius, elevation,
  icon size, and the default, hover, focus, pressed, disabled and selected states. Replace one-off values in
  `Everyday.uss` screen by screen, keeping the LE-179 contrast.
- [ ] **LE-246 - Ship an authored font** with full Cyrillic, English punctuation and IPA coverage, normal letter spacing
  and a recorded license. Test glyph coverage against all content.
- [ ] **LE-247 - Settle the brand.** The interface and store say Fox English, the GDD says English Everyday, the artwork
  is an owl and the in-app mark is a dot. Choose one name and mark, and apply them without a mascot character.
- [ ] **LE-248 - Give each subject its own illustration or icon.** One owl image serves nearly all topics. Reuse the
  picture-vocabulary style and existing assets first, and record provenance in `ASSETS.md`.
- [ ] **LE-249 - Design empty, loading, error and finished states** for every screen, each with one clear next action.

## P2 — Tests, tooling and structure

- [ ] **LE-181 - Fixed clock in PlayMode tests**, including a Monday boundary.
- [ ] **LE-183 - Make the CI whitespace check compare against the merge base**; it checks nothing on a clean checkout.
- [ ] **LE-184 - Move lesson flow and done screens out of `EverydayView`** (about 1,500 lines; target below 700).
- [ ] **LE-185 - Split `LessonSession`** (about 1,200 lines): one repair-insertion method, separate restore and
  checkpoint construction, unchanged behavior tests.
- [ ] **LE-186 - Add validator rules for text defects** (doubled punctuation, lowercase example sentences, wiki markup,
  prompt/context duplicates, duplicate unit titles), each with a negative fixture.

- [ ] **LE-250 - Measure and reduce UI work.** Record screen opening, topic selection and dictionary typing times.
  Suspects: course progress rebuilt several times per topic, tree queries on every `Show`, and filtering on every
  keystroke. Done with before and after numbers and a recorded budget.
- [ ] **LE-251 - Measure cold start** split into content loading, validation and first frame. All content is validated
  synchronously at startup; move what the build gate already proves only if the numbers justify it.
- [ ] **LE-252 - Remove the 44-topic ladder limit.** The authored ladder has 44 rows and Work already has 44 topics, so
  the next one cannot be shown. Use a virtualized list or a documented reserve with a validator check.
- [ ] **LE-253 - Remove the unused direct lesson start** (`LessonSession.Start` and its automatic next topic) after
  LE-220, or make it the one shared route rule.

## P2 — Content

- [ ] **LE-188 - Decide the first-letter cue.** About 2,800 contexts say "Начните с …" and still count as independent
  recall. Move it to the hint ladder (assisted) or justify it in the GDD.
- [ ] **LE-189 - Replace "Начало ответа: ..." hints** (about 3,200) with meaning hints.
- [ ] **LE-190 - No hint may reveal the whole short answer.**
- [ ] **LE-191 - Fix doubled punctuation** such as `?.` (about 600 exercises).
- [ ] **LE-192 - Capitalize English example sentences** in explanations (about 190).
- [ ] **LE-193 - Add missing contraction and full-form answers** (about 140 typed items).
- [ ] **LE-194 - Review single-answer typed items** for valid alternatives, translation and message tasks first.
- [ ] **LE-195 - Disambiguate identical prompts with different answers** (`in reply to` / `in response to` and similar).
- [ ] **LE-196 - Define when `reviewContext` is required** and fill the gaps (about 2,250 without it).
- [ ] **LE-197 - Give every unit a `canDo`** (96 missing, mostly A1 and C1).
- [ ] **LE-198 - Add `modelPhrase` and descriptors** where missing.
- [ ] **LE-199 - Rebalance B1/B2 themes.** Work is at most 45%; home, travel, health and leisure exist at both levels.
- [ ] **LE-200 - Add A1/A2 open-response writing**, at least 24 tasks per level.
- [ ] **LE-201 - Vary A2-B2 formats.** At least three formats per unit and at most 75% typed.
- [ ] **LE-202 - Map skills beyond the pilot.** Every catalogued skill has at least two mapped contexts.
- [ ] **LE-203 - Label C1 as a preview in the UI** or raise it to at least 30 exercises per unit.
- [ ] **LE-204 - Deduplicate dictionary glosses** that differ only by stress marks, in the importer.
- [ ] **LE-205 - Decide a dictionary filter** for sensitive or insulting reference headwords and record it in the GDD.
- [ ] **LE-206 - Triage about 160 vocabulary terms repeated across units**: merge, contrast by sense or allowlist.

- [ ] **LE-254 - Restore level order in the course.** `[data]` Four B1 topics (`b1.explain-reasons`,
  `b1.share-experience`, `b1.disagree-politely`, `b1.meeting-summary`) come after C1. Add a validator rule for level
  order.
- [ ] **LE-255 - Map grammar and functions from A1 to B2**: where each point is introduced, practised, recalled and
  reused. Add missing topics as separate tasks. Do this before new topics are written.
- [ ] **LE-256 - Add real reading at B1 and B2.** `[data]` Only 15 and 12 reading items exist. Add at least 12 texts of
  120-220 words per level (messages, instructions, articles) with gist, detail and inference questions.
- [ ] **LE-257 - Deepen the stories.** `[data]` Twelve stories have 21-48 words per episode and their choices change
  nothing. Reach the length for the level, make at least one choice matter, and add comprehension questions and reused
  course vocabulary.
- [ ] **LE-258 - Break up repeated card types.** `[data]` In 128 of 145 topics at least six cards in a row use the same
  prompt, and half the course uses one gap-fill prompt. Allow at most three in a row; pair with LE-201.
- [ ] **LE-259 - Write distinct contexts for vocabulary cards.** `[data]` About 210 typed cards reuse a bare frame such as
  "Please ___." or "Let us ___.". Each context must make only the intended answer fit; pair with LE-195.
- [ ] **LE-260 - Make short explanations useful.** `[data]` About 745 are only "term - translation". Add usage, a typical
  partner word or a contrast, starting with B1 and B2.
- [ ] **LE-261 - Remove listening wording from text cards.** `[data]` About 59 candidates such as "Слушайте последнее
  слово" remain. Triage them, since some may be legitimate, and add a validator rule.
- [ ] **LE-262 - Add a review topic after every 6-8 topics** that mixes earlier language in new situations and gives no
  first-time material.
- [ ] **LE-263 - Extend missions beyond work**: at least two each for home, travel, health, services and leisure from A2
  to B2, with choices that lead to different replies.

## P2 — Licensing

- [ ] **LE-207 - Ship the CMUdict notice** in the Player (Settings credits), with a test.

## P2 — Release and documentation

- [ ] **LE-264 - Align store and privacy texts with advertising** before any release that contains the ad SDK. The
  listing, privacy policy and Play Console notes still say there are no ads and no data collection, which the
  Advertising section of the GDD contradicts. Check the merged manifest permissions and the data safety answers.
  2026-12-22: repository listing, policy and Console notes now describe advertising; in Play Console the Ads,
  Advertising ID, Data safety and listing answers are saved, not sent for review; the public privacy page is updated. Open: the
  merged manifest check, which needs an Android build.
- [ ] **LE-265 - Retake store captures** after LE-229 to LE-233 and LE-246 to LE-248, and list only features that work in
  the released build.
- [ ] **LE-266 - Correct stale documents.** The UX document asks for a portrait check although the app is landscape only
  and its wireframes are old; the limits in `VALIDATION.md` predate the LE-153 Player builds.

## P3 — Cleanup

- [ ] **LE-208 - Remove the unused `RD.Audio` reference and link unit.**
- [ ] **LE-209 - Remove dead code**: `MissionPresenter.ExitMission`, the empty `LearningTests.cs` and its meta.
- [ ] **LE-210 - Remove unused localization keys** and add a missing/unused key check.
- [ ] **LE-211 - Remove or document one-off scripts** `Build-V1C-Missions.py`, `Build-V1D-Missions.py`,
  `Convert-AudioToText.py`.
- [ ] **LE-212 - Clean test save directories** through one shared fixture.
- [ ] **LE-213 - Bound personal-vocabulary import backups.**
- [ ] **LE-214 - Log damaged story progress** like the other repositories.
- [ ] **LE-215 - Record the `ListView` exception** to the authored-hierarchy rule in the technical design.

- [ ] **LE-216 - Publish on Google Play**: upload keystore, release bundle, device check, privacy policy URL and Play
  Console forms (`Store/play-console.md`).

## References

| Concern | Source |
|---|---|
| Product, curriculum, learning and feedback rules | [GDD](02_GDD.md), [learning design](03_LEARNING_DESIGN.md) |
| Outcomes and course gaps | [Course outcome matrix](COURSE_OUTCOME_MATRIX.md) |
| Lesson format and templates | [Content specification](04_CONTENT_SPEC.md), [templates](CONTENT_AUTHORING_TEMPLATES.md) |
| Screens and interaction | [UX and UI](05_UX_UI.md) |
| Architecture | [Technical design](06_TECH_DESIGN.md) |
| Scope, checks, assets | [Roadmap](07_ROADMAP.md), [validation](VALIDATION.md), [assets](ASSETS.md) |
