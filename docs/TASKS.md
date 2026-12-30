# Tasks — RD_LearnEnglish

<!-- stage-order: phase 2 = LE-180, LE-229–LE-244, LE-282–LE-288 → phase 3 = LE-245–LE-249 -->
<!-- stage-order: phase 4 = LE-186, LE-188–LE-197, LE-204–LE-206, LE-254, LE-258, LE-261 → phase 5 = LE-199, LE-200, LE-202, LE-203, LE-262 -->
<!-- stage-order: content tools = LE-529, LE-530 → topic cards = LE-531–LE-669 -->
<!-- stage-order: grammar map = LE-255 → new topics = LE-724–LE-749 -->
<!-- stage-order: UI changes = LE-229–LE-233, LE-246–LE-248 → store captures = LE-265 -->
<!-- stage-order: advertising texts = LE-264 → publishing = LE-216 -->
<!-- stage-order: language foundation = LE-303–LE-316 → Chinese pilot = LE-317–LE-328 → pilot gate = LE-329 → other languages = LE-330–LE-473 -->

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
reproduction. LE-268 and later come from the 23 December 2026 audit of the running app. The phase order is in
the [roadmap](07_ROADMAP.md#delivery-plan); start with phase 1.

## Who takes which task

Every open task carries a label after its checkbox. Search for `` - [ ] `Junie Lite / Luna` `` to list one level.

| Label               | For                                  | Fits                                                                                                                                |
|---------------------|--------------------------------------|-------------------------------------------------------------------------------------------------------------------------------------|
| `Junie Lite / Luna` | JetBrains Junie, the free Lite model | A complete task: named files, exact steps, what not to touch and a console check. No decisions, no Unity Editor work, up to 5 files |
| `Sonnet / Sol`      | Medium model                         | A feature on an existing pattern across several files, with tests; content with clear criteria                                      |
| `Opus / Astra`      | Strong model                         | Architecture, checkpoints and saves, learning rules, large refactoring, curriculum and visual design                                |
| `Owner`             | Person                               | Only what no agent may do: money, accounts and secrets, the final publish button, inviting live testers                             |

A label names the Claude or Junie model first and its GPT counterpart second; either may take the task. The counterparts
follow the Codex model list of
23 December 2026: Astra is the strongest, Sol is the main coding model, Luna is for easier tasks. GPT Terra (pictures
and computer use) suits `Sonnet / Sol` tasks
that mostly check screens.

- Take the first open, unblocked task with your label. A label never overrides the P1, P2, P3 order or dependencies.
- Junie Lite takes only `Junie Lite / Luna`. Sonnet takes `Sonnet / Sol`, then `Junie Lite / Luna`. Opus takes
  `Opus / Astra` and anything that got stuck.
- Junie Lite follows the card literally. A card without files, steps or a check is not for it and gets `Sonnet / Sol`.
- When acceptance needs Unity and it cannot run, Junie Lite leaves `[ ]`, sets the label to `Sonnet / Sol` and adds
  "Edit done, remaining: ...".
- Sonnet and Opus split ready cards for Junie Lite out of their own tasks: one card is one mechanical edit.
- Opus decides product, design, code, documents and removal of unused files that are in Git, and records it as
  "Decision:". Do not wait for the owner.
- Name a check without live testers or a device as exactly that. Never present it as feedback from people or a run on a
  phone.
- After two failed checks, or when a decision or an unnamed file is needed, a weaker model stops, reverts its own edits,
  raises the label
  by one level and records why in the task.
- A new task gets its label at once; when unsure, use the stronger one. Split mixed tasks: the decision is
  `Opus / Astra`, the repetitive part is `Junie Lite / Luna`.
- Bulk content edits go in batches of at most 50 items, each followed by the content validator.

| Label               | Tasks                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            |
|---------------------|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `Junie Lite / Luna` | LE-525, LE-324–LE-325, LE-337–LE-338, LE-349–LE-350, LE-361–LE-362, LE-373–LE-374, LE-385–LE-386, LE-397–LE-398, LE-409–LE-410, LE-421–LE-422, LE-433–LE-434, LE-445–LE-446, LE-457–LE-458, LE-469–LE-470                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        |
| `Sonnet / Sol`      | LE-529–LE-787, LE-789–LE-806, LE-809–LE-825, LE-528, LE-523, LE-524, LE-526, LE-527, LE-520, LE-516, LE-517, LE-485, LE-486, LE-489, LE-490, LE-491, LE-492, LE-493, LE-494, LE-495, LE-496, LE-522, LE-497, LE-498, LE-499, LE-504, LE-505, LE-506, LE-507, LE-508, LE-510, LE-513, LE-514, LE-284, LE-272, LE-273, LE-280, LE-246, LE-249, LE-181, LE-186, LE-251, LE-252, LE-253, LE-189, JL-248, JL-253, JL-262, JL-270, JL-277, LE-190, LE-192, LE-193, LE-194, LE-195, LE-197, LE-198, LE-200, LE-202, LE-203, LE-204, LE-206, LE-254, LE-256, LE-259, LE-260, LE-261, LE-263, LE-207, LE-264, LE-265, LE-210, LE-212, LE-213, LE-214, LE-291, LE-292, JL-075, JL-076, JL-089, JL-097, JL-098, JL-102, JL-106, JL-108, JL-113, JL-116, JL-144, JL-145, JL-084, JL-163–JL-174, LE-303–LE-305, LE-307–LE-308, LE-310–LE-311, LE-313, LE-315–LE-318, LE-320–LE-323, LE-326–LE-327, LE-330–LE-331, LE-333–LE-336, LE-339–LE-340, LE-342–LE-343, LE-345–LE-348, LE-351–LE-352, LE-354–LE-355, LE-357–LE-360, LE-363–LE-364, LE-366–LE-367, LE-369–LE-372, LE-375–LE-376, LE-378–LE-379, LE-381–LE-384, LE-387–LE-388, LE-390–LE-391, LE-393–LE-396, LE-399–LE-400, LE-402–LE-403, LE-405–LE-408, LE-411–LE-412, LE-414–LE-415, LE-417–LE-420, LE-423–LE-424, LE-426–LE-427, LE-429–LE-432, LE-435–LE-436, LE-438–LE-439, LE-441–LE-444, LE-447–LE-448, LE-450–LE-451, LE-453–LE-456, LE-459–LE-460, LE-462–LE-463, LE-465–LE-468, LE-471–LE-472 |
| `Opus / Astra`      | LE-788, LE-807–LE-808, LE-479, LE-487, LE-511, LE-512, LE-281, LE-245, LE-247, LE-248, LE-184, LE-185, LE-250, LE-188, LE-196, LE-199, LE-255, LE-257, LE-262, LE-293, LE-306, LE-309, LE-312, LE-314, LE-319, LE-328–LE-329, LE-332, LE-341, LE-344, LE-353, LE-356, LE-365, LE-368, LE-377, LE-380, LE-389, LE-392, LE-401, LE-404, LE-413, LE-416, LE-425, LE-428, LE-437, LE-440, LE-449, LE-452, LE-461, LE-464, LE-473                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     |
| `Opus / Astra`      | JL-281 (escalated from `Sonnet / Sol`)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| `Opus / Astra`      | JL-013 (escalated from `Sonnet / Sol`)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| `Opus / Astra`      | JL-022 (escalated from `Sonnet / Sol`)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| `Opus / Astra`      | JL-026 (escalated from `Sonnet / Sol`)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| `Opus / Astra`      | JL-032 (escalated from `Sonnet / Sol`)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| `Opus / Astra`      | JL-052 (escalated from `Sonnet / Sol`)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| `Opus / Astra`      | JL-055 (escalated from `Sonnet / Sol`)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| `Opus / Astra`      | JL-056 (escalated from `Sonnet / Sol`)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| `Opus / Astra`      | JL-065 (escalated from `Sonnet / Sol`)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| `Opus / Astra`      | JL-067 (escalated from `Sonnet / Sol`)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| `Owner`             | LE-216                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |

## P2 — UX and accessibility

- [ ] `Sonnet / Sol` `Medium` **LE-284 - Return a chosen assembly word by tapping it.** `[run]` Only the last word can
  be removed now.
  Edit done, remaining: PlayMode verdict for `TappingAnyPlacedBlockReturnsItToTheBank`. Test discovery found it in
  `LearnEnglish.PlayModeTests` (118 PlayMode tests total), but status polls spanning more than two minutes showed
  `running` while frames advanced, so the focused run was cancelled; the Editor returned to Edit Mode with no scene
  changes and zero Console errors.
  A second focused attempt on 28 December 2026 showed the same no-verdict state after more than two minutes while
  `playerLoopTicking` remained true; it was cancelled, and the Editor again returned to Edit Mode with a clean scene and
  zero Console errors.
  A third focused attempt on 29 December 2026 also remained `running` for over two minutes while the player loop
  advanced; it was cancelled without a verdict. The Editor returned to Edit Mode with a clean scene and zero current
  Console errors.

## P2 — Interesting practice

- [ ] `Sonnet / Sol` `Medium` **LE-272 - Finish the situational replies.** 79 of 145 topics have one. Give every A1 to
  B2 topic at least two, in
  different places and with different people. Topics without vocabulary come first: they have the fewest formats.
  Progress (29 December 2026): added 20 situational choice cards to ten A2 topics without vocabulary and two to
  `a1.introductions`; static content validation passed. Remaining: cover the other A1–B2 topics through the topic cards
  LE-531–LE-669 and run content tests. This card closes after them. Depends on LE-531–LE-669.
- [ ] `Sonnet / Sol` `Medium` **LE-273 - Read all 1,381 generated vocabulary choices.** `[data]` The distractors were
  selected by script and 340
  were read. Fix any that also fit the sentence or that no learner would pick, starting with phrasal verbs.
  Progress (29 December 2026): manually reviewed 19 selected phrasal choice cards across seven units; a follow-up
  batch reviewed 14 distinct A1 phrasal choices in `a1.everyday-phrasal.json` and clarified the `clean-up` context.
  A third batch manually reviewed 20 distinct multiple-choice cards in `b1.phrasal-work.json` and clarified the
  `log-off` and `wind-down` contexts. A fourth batch reviewed ten multiple-choice cards in `a2.phrasal-morning.json`:
  `.01`, `sleep-in`, `drop-off`, `leave-for`, `.05`, `get-out-of-bed`, `rinse-out`, `pack-up`, `comb-your-hair` and `.11`.
  Clarified `.05` and `pack-up`, replaced its competing `tidy up` distractor with `get dressed`, strengthened
  `comb-your-hair` and replaced its broad distractor. Earlier first-batch IDs were not recorded, so overlap cannot be
  ruled out. A fifth batch reviewed ten multiple-choice cards in `b1.phrasal-actions.json`: `clear-out`, `take-apart`,
  `air-out`, `pull-down`, `wipe-off`, `pack-away`, `top-up`, `put-out`, `scrub-off` and `rake-up`. Clarified the
  `take-apart`, `pack-away`, `put-out` and `scrub-off` contexts; answers and options stayed unchanged. The earlier
  340-read count is not reconciled for overlap. Remaining: the complete 1,381-choice audit; keep this task open.
- [ ] `Sonnet / Sol` `Medium` **LE-516 - Extend the shared plot to 40 A1 and A2 topics.** Follow the pilot of LE-274
  (GDD, "One topic, one small
  plot"). These topics already have six scenes and end in a dialogue. Write one question per topic, rewrite only
  `context`, `hint`,
  `explanation`, `dialogue` and `transcript` of its scenes, and add the topic to `PLOTS` in `Tools/TopicPlots.py`. IDs,
  answers, options and
  lessons stay. Do not repeat a pilot plot. Split into the topic cards; this card closes after a read of all A1 and A2
  plots side by side. Depends on LE-531–LE-669.
- [ ] `Sonnet / Sol` `Medium` **LE-517 - Give B1 and B2 topics a shared plot.** Same rule, with adult problems for the
  level, in topics that have
  at least six scenes. Split into the topic cards, which also add the missing scenes; closes after a read of all B1 and
  B2 plots. Depends on LE-531–LE-669.
- [x] `Opus / Astra` `Medium` **LE-279 - Several gaps in one short text.** Three to five gaps in a message or notice
  with a shared word bank.
  Done on 30 December 2026. Decision: the format marks existing reading cards with `gaps`, so no IDs, answers, lessons or
  save formats
  change; it is one recognition attempt and the reading question returns after an unassisted success. 27 A2 cards use
  it.
  See [Validation](VALIDATION.md#le-279-several-gaps-in-one-text).
- [ ] `Sonnet / Sol` `Medium` **LE-528 - Write texts with gaps for B1 and B2.** The reading texts of these levels belong
  to mapped skill cards,
  which do not use the format. Add one new unmapped reading card with `gaps` (GDD, "Fill the gaps in a text") to each of
  ten B1 and ten B2
  topics: a 45-70 word message or notice, a reading question, and only one complete solution for the word bank. Batches
  of at most 50 cards,
  each followed by the validator. Depends on LE-279.
- [ ] `Sonnet / Sol` `Medium` **LE-280 - Rewrite for a purpose.** Make a message more polite, shorter or about the past.
  Authored models and
  self-check; at least one per B1 and B2 topic. Split into the topic cards; closes with them. Depends on LE-531–LE-669.
- [ ] `Opus / Astra` `Medium` **LE-281 - Close each topic with a real-life task** that combines three of its targets in
  a new situation, such as a
  note to a neighbour or a reply to a hotel. Decision: reuse the same authored response as the topic cards, with at
  least two models and a self-check even for exact matches. Adapt the shared typed-answer flow for this closing task
  while preserving scoring for existing dialogues. Verify that exact and different responses both leave mastery and
  review scheduling unchanged, and that the task appears after topic practice. Full coverage depends on the topic cards.
  Depends on LE-531–LE-669.

## P2 — Story topics

The product owner asked on 25 December 2026 for separate topics, such as food, with a full story that the characters
tell and the learner
studies through. They then chose the learner as the hero and unusual adventures instead of everyday sketches. LE-257
(deeper stories) should reuse this format; the small plots of ordinary topics (LE-274, LE-516) take only the learner as
the hero and one question. The pilot season is done; on the owner's request the other seasons wait until it has been
played.

- [ ] `Opus / Astra` `Medium` **LE-479 - Decide whether scene answers count as evidence.** The pilot records none and
  leads to ordinary cards instead (GDD, "Story topics"). After the owner has played it, decide whether an unassisted
  typed or built answer should count as recall, and how a
  review would use a new context without spoiling the plot.
- [ ] `Sonnet / Sol` `Medium` **LE-485 - Open an episode with a recap.** Two or three lines of "previously" where the
  learner recalls words of the
  last episode. Uses due reviews first.
- [ ] `Sonnet / Sol` `Medium` **LE-486 - Tease the next episode on the result screen.** One line from the host about
  what happens next. No timer,
  countdown or mention of absence.
- [ ] `Opus / Astra` `Medium` **LE-487 - Show topics as a shelf of seasons.** Practice shows a cover, the question of
  the season and the episode
  reached; the plain topic list stays one press away. Update the UX document first. `AdventurePresenter` reads only
  `Seasons[0]`,
  so until this is done a second season (LE-489 to LE-496, LE-522) can be written but not opened.
- [ ] `Sonnet / Sol` `Medium` **LE-489 - Write a season, home, A1: The house with one extra room.** Working idea: the
  plan of the house does not
  match its rooms, and the notes on the furniture are addressed to the learner. Six episodes, 8-12 tasks each, at least
  four formats,
  existing vocabulary first. Topics and lead: [season plan](SEASON_PLAN.md). Outline first, then LE-670–LE-675, then one
  read of the whole season.
- [ ] `Sonnet / Sol` `Medium` **LE-490 - Write a season, travel, A2: The train outside the timetable.** Working idea: a
  night train stops where no
  station exists; tickets, directions and passengers who know where the learner is going. Six episodes, 8-12 tasks each,
  at least four
  formats, existing vocabulary first. Topics and lead: [season plan](SEASON_PLAN.md). Outline first, then LE-682–LE-687,
  then one read of the whole season.
- [ ] `Sonnet / Sol` `Medium` **LE-491 - Write a season, work, A2-B1: First shift at mission control.** Working idea: a
  ship that was lost forty
  years ago answers a routine call; messages, instructions and deadlines. Six episodes, 8-12 tasks each, at least four
  formats, existing
  vocabulary first. Topics and lead: [season plan](SEASON_PLAN.md). Outline first, then LE-700–LE-705, then one read of
  the whole season.
- [ ] `Sonnet / Sol` `Medium` **LE-492 - Write a season, health and habits, A2: The sleep laboratory.** Working idea:
  five volunteers see the same
  dream; body, sleep, symptoms and advice. Six episodes, 8-12 tasks each, at least four formats, existing vocabulary
  first. Topics and lead: [season plan](SEASON_PLAN.md). Outline first, then LE-688–LE-693, then one read of the whole
  season.
- [ ] `Sonnet / Sol` `Medium` **LE-493 - Write a season, money and shopping, A2: The market of lost things.** Working
  idea: every stall sells
  something its owner forgot; prices, bargaining, returns and descriptions. Six episodes, 8-12 tasks each, at least four
  formats, existing
  vocabulary first. Topics and lead: [season plan](SEASON_PLAN.md). Outline first, then LE-694–LE-699, then one read of
  the whole season.
- [ ] `Sonnet / Sol` `Medium` **LE-494 - Write a season, nature and weather, A1-A2: The valley without wind.** Working
  idea: plants in an abandoned
  greenhouse react to words; weather, plants and past events. Six episodes, 8-12 tasks each, at least four formats,
  existing vocabulary
  first. Topics and lead: [season plan](SEASON_PLAN.md). Outline first, then LE-676–LE-681, then one read of the whole
  season.
- [ ] `Sonnet / Sol` `Medium` **LE-495 - Write a season, technology, B1: The message from next Tuesday.** Working idea:
  a phone receives messages a
  week early; devices, plans and explanations. Six episodes, 8-12 tasks each, at least four formats, existing vocabulary
  first. Topics and lead: [season plan](SEASON_PLAN.md). Outline first, then LE-706–LE-711, then one read of the whole
  season.
- [ ] `Sonnet / Sol` `Medium` **LE-496 - Write a season, art and events, B1: The unfinished film.** Working idea: a
  director vanished in 1974 and
  left the last scene to the learner; opinions, invitations and retelling. Six episodes, 8-12 tasks each, at least four
  formats, existing
  vocabulary first. Topics and lead: [season plan](SEASON_PLAN.md). Outline first, then LE-712–LE-717, then one read of
  the whole season.
- [ ] `Sonnet / Sol` `Medium` **LE-522 - Write a season, evidence and decisions, B2: The report with two endings.**
  Working idea: a museum
  keeps two signed reports about a vanished invention, and both signatures are the learner's. Six episodes, 8-12 tasks
  each, at least four
  formats, existing vocabulary first. Topics and lead: [season plan](SEASON_PLAN.md). Outline first, then LE-718–LE-723,
  then one read of the whole season.
- [ ] `Sonnet / Sol` `Medium` **LE-497 - Find scene backgrounds.** A polar station, night train, old house, control
  room, laboratory, night market,
  greenhouse and film studio. Search project assets first, then free art whose license allows commercial use; follow
  each author's AI terms
  and record provenance in `ASSETS.md`.

## P2 — Living companions

LE-476 replaced the tips with one host who tells stories. These tasks make the hosts richer; none may bring tips or a
second speaker back.

- [ ] `Sonnet / Sol` `Medium` **LE-498 - Explain a bold English word on press.** Pressing a word in a host's story shows
  its Russian meaning in
  place. Meanings are authored with the line, and every English word in a story has one. Works by touch and keyboard.
- [ ] `Sonnet / Sol` `Medium` **LE-499 - Add a story word to My Words.** One optional action after the meaning is open.
  It adds an entry and never
  counts as recall. Depends on LE-498.
- [ ] `Sonnet / Sol` `Medium` **LE-520 - Show optional English companion sentences on B1+ cards.** Implement the GDD
  rule from
  LE-503 using the translation control from LE-498. Author a small pilot set with Russian translations. Verify the B1
  boundary
  and mixed-level cards, the word check and fallback, optional reveal by touch and keyboard, and unchanged answer
  assistance.
  Depends on LE-498.
- [ ] `Sonnet / Sol` `Medium` **LE-504 - Write 24 more stories per host.** Same fields, at most 120 characters, no
  advice and no simple jokes; mostly
  Russian, with any English word explained in the line. Every fact has a source recorded with the batch. Remove a line
  that is not
  interesting without its joke.
- [ ] `Sonnet / Sol` `High` **LE-505 - Check every fact in the stories.** The 192 stories were written from general
  knowledge without looking
  anything up. Confirm each fact and word origin in a reliable source, record it in `docs/COMPANION_FACTS.md`, and fix
  or replace the wrong
  ones. Do this before a release.
  Progress: sourced `talkFoxStory0` through `talkFoxStory23` in [COMPANION_FACTS.md](COMPANION_FACTS.md); a third batch
  verified five selected Nora story claims (`talkNoraStory0`, `3`, `11`, `13` and `16`). Remaining: source and check the
  other 163 stories for the seven other original hosts; do not extend the card to hosts added later.
- [ ] `Sonnet / Sol` `Medium` **LE-506 - Match the face to the line.** Give each story an expression (laugh, surprise,
  shy, proud) instead of the
  current cycle, for the people and the fox.
- [ ] `Sonnet / Sol` `Medium` **LE-507 - Choose how much the hosts talk.** Settings: stories and reactions, reactions
  only, or quiet. The host stays
  visible in every mode.
- [ ] `Sonnet / Sol` `Medium` **LE-508 - Choose favourite hosts.** Settings let the learner switch hosts off; at least
  one stays on. Dialogue
  partners are not affected.
- [ ] `Sonnet / Sol` `Medium` **LE-510 - Give Rin large art for Today.** Rin is the only person who never stands on
  Today. Build the pose from the
  licensed layered sprite, or record why it is impossible.
- [ ] `Opus / Astra` `Medium` **LE-511 - Two truths and one invention.** A short reading game: a host says three English
  sentences about themselves and the
  learner finds the invented one. Uses known vocabulary and gives no mastery.
  Implementation ready. Decision: use an optional Today card with one authored round for each of its seven rotating
  hosts.
  Unity compilation passed. Remaining: keyboard/touch Play verification. See
  [Validation](VALIDATION.md#le-511-two-truths-and-one-invention).
- [ ] `Opus / Astra` `Medium` **LE-512 - Ask the learner back.** Now and then a host asks an easy open question about
  the learner's day ("Tea or
  coffee?"). The answer is optional, stays on the device, is self-checked and gives no evidence.
- [ ] `Sonnet / Sol` `Medium` **LE-513 - False friends.** A host tells what happens when a false friend (magazine,
  artist, accurate) is taken
  literally, followed by one normal exercise. At least twelve, mapped to existing topics.
- [ ] `Sonnet / Sol` `Medium` **LE-514 - More interesting example sentences.** Replace flat contexts in the ten most
  used A1 and A2 topics with small
  situations worth reading. Keep answers, IDs and one correct option. No simple jokes. Batches of at most 50 items, each
  followed by the
  validator.

## P2 — Visual design

- [ ] `Opus / Astra` `Medium` **LE-245 - Define design tokens and component states** in the UX document and USS: type,
  spacing, radius, elevation,
  icon size, and the default, hover, focus, pressed, disabled and selected states. Replace one-off values in
  `Everyday.uss` screen by screen, keeping the LE-179 contrast.
- [ ] `Sonnet / Sol` `Medium` **LE-246 - Finish the authored font.** Inter with Cyrillic and IPA and Exo 2 for titles
  now ship. Add a test of glyph coverage against all content and confirm the IPA rendering in the player.
- [ ] `Opus / Astra` `Medium` **LE-247 - Settle the brand.** The interface and store say Fox English, the GDD says
  English Everyday, the artwork
  is an owl and the in-app mark is a dot. Choose one name and mark that goes with the fox companion (GDD, "Companion and
  celebration").
  Decision (23 December 2026): the name is Fox English, because the build, listing and privacy policy already use it.
  The mark is a
  simple geometric fox-ear letter sign, the same in the icon and in the app. The owl stays as an illustration only.
  Rename in the GDD and UX documents;
  do not rename save folders or the package id.
- [ ] `Opus / Astra` `Medium` **LE-248 - Give each subject its own illustration or icon.** One owl image serves nearly
  all topics. Reuse the
  picture-vocabulary style and existing assets first, and record provenance in `ASSETS.md`.
- [ ] `Sonnet / Sol` `Medium` **LE-249 - Design empty, loading, error and finished states** for every screen, each with
  one clear next action.

## P2 — Tests, tooling and structure

- [ ] `Sonnet / Sol` `Medium` **LE-181 - Fixed clock in PlayMode tests**, including a Monday boundary.
- [ ] `Opus / Astra` `Medium` **LE-184 - Move lesson flow and done screens out of `EverydayView`** (1,785 lines on 29
  December 2026; target below 700).
- [ ] `Opus / Astra` `Medium` **LE-185 - Split `LessonSession`** (1,297 lines on 29 December 2026): one repair-insertion
  method, separate restore and
  checkpoint construction, unchanged behavior tests.
- [ ] `Sonnet / Sol` `Medium` **LE-186 - Add validator rules for text defects** (doubled punctuation, lowercase example
  sentences, wiki markup,
  prompt/context duplicates, duplicate unit titles), each with a negative fixture.

- [ ] `Opus / Astra` `Medium` **LE-250 - Measure and reduce UI work.** Record screen opening, topic selection and
  dictionary typing times.
  Suspects: course progress rebuilt several times per topic, tree queries on every `Show`, and filtering on every
  keystroke. Done with before and after numbers and a recorded budget.
- [ ] `Sonnet / Sol` `Medium` **LE-251 - Measure cold start** split into content loading, validation and first frame.
  All content is validated
  synchronously at startup; move what the build gate already proves only if the numbers justify it.
- [ ] `Sonnet / Sol` `Medium` **LE-252 - Remove the 44-topic ladder limit.** The authored ladder has 44 rows and Work
  already has 44 topics, so
  the next one cannot be shown. Use a virtualized list or a documented reserve with a validator check.
- [ ] `Sonnet / Sol` `Medium` **LE-253 - Remove the unused direct lesson start** (`LessonSession.Start` and its
  automatic next topic) after
  LE-220, or make it the one shared route rule.

## P2 — Content

- [ ] `Opus / Astra` `Medium` **LE-188 - Decide the first-letter cue.** 1,410 contexts say "Начните с …" and still count
  as independent
  recall. Move it to the hint ladder (assisted) or justify it in the GDD.
- [ ] `Sonnet / Sol` `Medium` **LE-189 - Close the "Начало ответа" hints.** The edits are split by unit into JL-175 and
  later. Then read a sample of ten per level and make the validator reject the prefix.
- [ ] `Sonnet / Sol` `Medium` **LE-190 - No hint may reveal the whole short answer.** The known cases are in the Junie
  Lite unit tasks; this task closes with LE-292.
- [ ] `Sonnet / Sol` `Medium` **LE-192 - Capitalize English example sentences** in explanations (about 190 in the first
  count; a stricter search on 29 December 2026 finds about 23, so recount first).
- [ ] `Sonnet / Sol` `Medium` **LE-193 - Add missing contraction and full-form answers** (about 140 typed items).
- [ ] `Sonnet / Sol` `Medium` **LE-194 - Review single-answer typed items** for valid alternatives, translation and
  message tasks first.
- [ ] `Sonnet / Sol` `Medium` **LE-195 - Disambiguate identical prompts with different answers** (`in reply to` /
  `in response to` and similar).
- [ ] `Opus / Astra` `Medium` **LE-196 - Define when `reviewContext` is required** and fill the gaps (2,436 of 5,794
  without it; every vocabulary card already has one).
- [ ] `Sonnet / Sol` `Medium` **LE-197 - Give every unit a `canDo`.** The writing is split into the Junie Lite unit
  tasks; this task closes with LE-291 and LE-293.
- [ ] `Sonnet / Sol` `Medium` **LE-198 - Add `modelPhrase` and descriptors** where missing: 52 topics have no model
  phrase and 80 no descriptors. Split into the topic cards; closes when the validator requires both from A1 to B2.
  Depends on LE-531–LE-669.
- [ ] `Opus / Astra` `Medium` **LE-199 - Rebalance B1/B2 themes.** Work is at most 45%; home, travel, health and leisure
  exist at both levels. Today work is 22 of 37 (B1) and 17 of 28 (B2). Closes with the new topics. Depends on
  LE-724–LE-749.
- [ ] `Sonnet / Sol` `Medium` **LE-200 - Add A1/A2 open-response writing**, at least 24 tasks per level (8 and 8 today).
  Split into the topic cards. Depends on LE-531–LE-669.
- [ ] `Sonnet / Sol` `Medium` **LE-202 - Map skills beyond the pilot.** Every catalogued skill has at least two mapped
  contexts.
- [ ] `Sonnet / Sol` `Medium` **LE-203 - Label C1 as a preview in the UI** or raise it to at least 30 exercises per
  unit.
- [ ] `Sonnet / Sol` `Medium` **LE-204 - Deduplicate dictionary glosses** that differ only by stress marks, in the
  importer.
- [x] **LE-205 - Decide a dictionary filter.** Decision: review imported entries by sense before bundling, following
  the Dictionary policy in the GDD. See LE-205 in the full backlog.
- [ ] `Sonnet / Sol` `Medium` **LE-206 - Triage about 160 vocabulary terms repeated across units**: merge, contrast by
  sense or allowlist.

- [ ] `Sonnet / Sol` `Medium` **LE-254 - Restore level order in the course.** `[data]` Four B1 topics
  (`b1.explain-reasons`,
  `b1.share-experience`, `b1.disagree-politely`, `b1.meeting-summary`) come after C1. Add a validator rule for level
  order.
- [ ] `Opus / Astra` `Medium` **LE-255 - Map grammar and functions from A1 to B2**: where each point is introduced,
  practised, recalled and
  reused. Add missing topics as separate tasks. Do this before new topics are written.
  A search over all 145 rule cards on 29 December 2026 found no rule for Past Perfect, question tags, so/such, wish,
  Future Perfect, obligation (must, have to) and frequency adverbs; relative clauses, passive and deduction have one
  card each. LE-724–LE-749 propose a place for most of them: confirm or change it here.
- [ ] `Sonnet / Sol` `Medium` **LE-256 - Add real reading at B1 and B2.** `[data]` No B1 or B2 reading item reaches 80
  words. Split into LE-780–LE-787; closes with the read of all 24 texts. Depends on LE-780–LE-787. Add at least 12 texts
  of
  120-220 words per level (messages, instructions, articles) with gist, detail and inference questions.
- [ ] `Opus / Astra` `Medium` **LE-257 - Deepen the stories.** `[data]` Twelve stories have 21-48 words per episode and
  their choices change
  nothing. Reach the length for the level, make at least one choice matter, and add comprehension questions and reused
  course vocabulary. Split into LE-788 (rules and code) and LE-789–LE-800 (one story each). Depends on LE-788 and
  LE-789–LE-800.
- [ ] `Sonnet / Sol` `Medium` **LE-259 - Write distinct contexts for vocabulary cards.** Split into the topic cards;
  closes with them and LE-195. Depends on LE-531–LE-669. `[data]` About 210 typed cards reuse a bare frame such as
  "Please ___." or "Let us ___.". Each context must make only the intended answer fit; pair with LE-195.
- [ ] `Sonnet / Sol` `Medium` **LE-260 - Make short explanations useful.** Split into the topic cards; closes with them.
  Depends on LE-531–LE-669. `[data]` About 745 are only "term - translation". Add usage, a typical
  partner word or a contrast, starting with B1 and B2.
- [ ] `Sonnet / Sol` `Medium` **LE-261 - Remove listening wording from text cards.** `[data]` About 29 candidates (59 in
  the first count) such as "Слушайте последнее
  слово" remain. Triage them, since some may be legitimate, and add a validator rule.
- [ ] `Opus / Astra` `Medium` **LE-262 - Add a review topic after every 6-8 topics** that mixes earlier language in new
  situations and gives no
  first-time material. This card decides the format and the place in the route in the GDD; the topics themselves are
  LE-750–LE-767.
- [ ] `Sonnet / Sol` `Medium` **LE-263 - Extend missions beyond work**: at least two each for home, travel, health,
  services and leisure from A2
  to B2, with choices that lead to different replies. Split into LE-768–LE-779. Depends on LE-768–LE-779.

## P2 — Licensing

- [ ] `Sonnet / Sol` `High` **LE-207 - Ship the CMUdict notice** in the Player (Settings credits), with a test.

## P2 — Release and documentation

- [ ] `Sonnet / Sol` `High` **LE-264 - Align store and privacy texts with advertising** before any release that contains
  the ad SDK. The
  listing, privacy policy and Play Console notes still say there are no ads and no data collection, which the
  Advertising section of the GDD contradicts. Check the merged manifest permissions and the data safety answers.
  2026-12-22: repository listing, policy and Console notes now describe advertising; in Play Console the Ads,
  Advertising ID, Data safety and listing answers are saved, not sent for review; the public privacy page is updated.
  Open: the
  merged manifest check, which needs an Android build.
  2026-12-27: release bundle 1.0 (code 1) built; merged manifest has the AdMob app ID, AD_ID and ad-services
  permissions, plus
  microphone and notifications, which the privacy text describes.
- [ ] `Sonnet / Sol` `Medium` **LE-265 - Retake store captures** after LE-229 to LE-233 and LE-246 to LE-248, and list
  only features that work in
  the released build.
  2026-12-27: `ScreenCapturePlayModeTests.CaptureStoreScreens` retakes `Store/screenshots` in four themes across A2, B1,
  B2 and
  the A0–C1 roadmap; the four images replaced the old ones in the Play Console draft. Open: check them against the
  released build.

## P2 — Audit of 29 December 2026

Found by reading code and by a script over all 145 units. No test was run because of the testing pause, so reproduce a
defect before fixing it.

- [ ] `Sonnet / Sol` `High` **LE-523 - Do not call a different word a typo.** `[read]` `[data]`
  `AnswerEvaluator.IsOneWordTypo` accepts any one-letter
  difference in a word of five or more letters. A missing ending (`option` for `options`) or another real word (`close`
  for `closer`, `these` for
  `those`) is therefore shown as a spelling slip and never scheduled for repair. About 294 of 3,430 typed cards have a
  first answer where
  dropping the final -s or -d leaves a word that the course itself uses.
  Decision: a one-letter difference is a typo only when the typed word is not a real word. If it is an authored answer
  word, a headword of
  `VocabularyReference` or a regular -s, -d, -ed or -er form of one, the answer is `Incorrect`. Update "Minor typos" in
  the GDD first; keep Core free of
  Unity and pass the word list in. Done when tests cover a dropped ending, a real other word, a misspelling that is no
  word (`recieve`-like cases stay
  as they are) and a card with two accepted answers.
- [ ] `Sonnet / Sol` `Medium` **LE-524 - Offer recovery for every damaged save.** `[read]` Boot offers `bootRecover`
  only for `adult-english-v1` and `profile-v2`. The
  personal vocabulary, story, adventure, weekly review and settings repositories catch `InvalidSaveDataException`
  themselves and stay read-only on
  every launch, so the learner sees a notice but has no way out, and `LoadSlotAsync` around four of them in
  `EnglishBootstrap` never does anything.
  Decision: keep Boot open and add one confirmed "Start again with a new file" action in Settings that moves the damaged
  slot with `DamagedSaveQuarantine`
  and reloads that section; nothing is deleted. Remove the useless `LoadSlotAsync` calls. Log a damaged adventure file
  as well (LE-214 covers only
  stories). Done when an isolated save test damages each slot, recovers it, writes again and finds the old file in
  `damaged-<UTC time>`.
- [ ] `Sonnet / Sol` `Medium` **LE-526 - Hear the right answer after a card.** Proposal. `TrySpeak` is used only by the
  dictionary and the adventure, so an ordinary card
  is silent although the offline system voice exists. Add one optional button to the feedback that reads the accepted
  answer. It appears only
  after an answer and when `IWordSpeech.IsAvailable`, stops on the next card, is never automatic and creates no evidence
  (GDD, LE-152). Update the GDD and
  UX documents first. Done when PlayMode tests cover shown, hidden without a voice, keyboard focus and unchanged
  evidence.
- [ ] `Sonnet / Sol` `High` **LE-527 - Run the pending checks.** Run
  the scopes named under "remaining" in LE-272, LE-284, LE-303, LE-307, LE-511 and JL-163 to JL-174, one filter at a
  time, then the full run once.
  Close each card whose checks pass, record the result in `VALIDATION.md` and add a task for each failure.
  Progress: Python content and transfer tests passed, and ten focused EditMode suites passed. LE-303 and
  JL-163–JL-171 are accepted. The LE-284 PlayMode run again returned no verdict. Remaining: resolve the LE-284
  runner stall, finish JL-172–JL-174 and the LE-511 interaction check, then run the full checks.

## P2 — Working tools for content (29 December 2026)

These two tools come first: they give every topic card below a check that does not depend on shell quoting.

- [ ] `Sonnet / Sol` `High` **LE-529 - Print what a topic still needs.** `Tools/Audit-Topic.py [unit]` reads
  `Content/Units` and prints per topic: situational replies (prompt "Выберите подходящую реплику"), plot scenes and
  `PLOTS` entry, formats, open responses, explanations that are only "term - translation", typed cards with a bare
  frame, missing `modelPhrase`, `descriptors` and `canDo`. UTF-8 output on Windows, exit code 1 with `--strict` when
  something is missing. Done when `Tools/Test-ContentValidator.py` covers one complete and one incomplete topic.
- [ ] `Sonnet / Sol` `High` **LE-530 - Check meaning hints by file.** JL-248, JL-253, JL-262, JL-270, JL-277 and JL-281
  were all escalated because an inline Python check broke in PowerShell, not because of the content.
  `Tools/Check-Hints.py <unit>` reports hints that start with "Начало ответа", are longer than 90 characters, contain
  the answer or the start of an answer word, or repeat the translation shown in the context. Done when a fixture has one
  bad hint of each kind and `Again` in `set off again` and `bac` in `feedback` are judged by whole words.

## P2 — Finish every topic (29 December 2026)

Each card finishes one topic and replaces the topic share of LE-272, LE-516, LE-517, LE-200, LE-280, LE-259, LE-260 and
LE-198. Counts are script heuristics; triage them.

### Steps for topic cards

1. Edit only the named file and, for a plot, `PLOTS` in `Tools/TopicPlots.py`. Keep existing IDs, answers, options and
   lessons. Never work on two topic cards at once: all of them rebuild `Curriculum.json`.
2. **Situational reply**: ID `<unit>.situational.01`, prompt "Выберите подходящую реплику.", stage `recognise`;
   different places and people; all options are grammatical and the explanation says why the others fail.
3. **Plot**: GDD "One topic, one small plot". One question, the learner is the hero, at least three recurring
   characters, at least six scenes, the last one a dialogue. Change only `context`, `hint`, `explanation`, `dialogue`
   and `transcript`; do not repeat a plot already in `PLOTS`.
4. **Open response**: a short message for A1 and A2, a rewrite for a purpose (more polite, shorter, about the past) for
   B1 and B2; combine three topic targets in a new situation and provide at least two authored models. LE-281 owns
   the final placement and self-check for every submission. Authoring can proceed before that runtime work.
5. **Bare explanation**: add use, a typical partner word or a contrast. **Bare frame**: give a context in which only the
   intended answer fits.
6. At most 50 changed items per batch, each followed by `python Tools/Build-Content.py`,
   `python Tools/Validate-Content.py` and `python Tools/Build-Content.py --check`. Done when all pass and the counts
   named in the card are zero or the exception is written in the card.

### A0 topics

- [ ] `Sonnet / Sol` `Low` **LE-531 - `a0.hello`: finish the topic.** "Привет и пока", 21 exercises. Improve 3 bare
  explanations: `.08`, `.14`, `.20`.
- [ ] `Sonnet / Sol` `Low` **LE-532 - `a0.my-name`: finish the topic.** "Меня зовут…", 21 exercises. Improve 1 bare
  explanation: `.08`.
- [ ] `Sonnet / Sol` `Low` **LE-533 - `a0.coffee`: finish the topic.** "Кофе, пожалуйста", 21 exercises. Improve 3 bare
  explanations: `.01`, `.03`, `.04`.
- [ ] `Sonnet / Sol` `Low` **LE-534 - `a0.numbers`: finish the topic.** "Числа от 1 до 10", 21 exercises. Improve 9 bare
  explanations: `.01`, `.02`, `.04`, `.05`, `.08`, `.09`, `.10`, `.11` and 1 more.
- [ ] `Sonnet / Sol` `Low` **LE-535 - `a0.family`: finish the topic.** "Моя семья", 21 exercises. Improve 6 bare
  explanations: `.01`, `.02`, `.04`, `.05`, `.10`, `.16`; replace 1 bare frame: `.my-family`.
- [ ] `Sonnet / Sol` `Low` **LE-536 - `a0.days`: finish the topic.** "Дни недели", 21 exercises. Improve 10 bare
  explanations: `.02`, `.04`, `.05`, `.06`, `.08`, `.09`, `.12`, `.13` and 2 more; replace 1 bare frame: `.monday`.
- [ ] `Sonnet / Sol` `Low` **LE-537 - `a0.where-things`: finish the topic.** "Где что лежит", 21 exercises. Improve 5
  bare explanations: `.01`, `.02`, `.04`, `.05`, `.15`.

### A1 topics

- [ ] `Sonnet / Sol` `Medium` **LE-538 - `a1.introductions`: finish the topic.** "Знакомство и работа", 39 exercises.
  Add 2 situational replies (has 0); write one shared plot over its 9 scenes; add one open response; improve 5 bare
  explanations: `.manager`, `.student`, `.colleague`, `.this-is`, `.15`. Progress (29 December 2026): added two
  situational choices and one self-check response, connected the nine existing scenes into one plot, and improved all
  five explanations; static content checks passed. Content tests remain pending.
- [ ] `Sonnet / Sol` `Medium` **LE-539 - `a1.numbers-money`: finish the topic.** "Числа, цены и деньги", 37 exercises.
  Add 2 situational replies (has 0); write one shared plot over its 9 scenes; add one open response; improve 7 bare
  explanations: `.number`, `.price`, `.pairs`, `.total`, `.16`, `.17`, `.22`.
- [ ] `Sonnet / Sol` `Medium` **LE-540 - `a1.question-words`: finish the topic.** "Вопросительные слова", 37 exercises.
  Add 2 situational replies (has 0); write one shared plot over its 9 scenes; add one open response; improve 11 bare
  explanations: `.what`, `.where`, `.who`, `.when`, `.pairs`, `.which`, `.how`, `.what-time` and 3 more.
- [ ] `Sonnet / Sol` `Medium` **LE-541 - `a1.routines`: finish the topic.** "Обычный рабочий день", 40 exercises. Add 2
  situational replies (has 0); write one shared plot over its 9 scenes; add one open response; improve 2 bare
  explanations: `.day-off`, `.14`.
- [ ] `Sonnet / Sol` `Medium` **LE-542 - `a1.services`: finish the topic.** "Кафе и простые просьбы", 40 exercises. Add
  2 situational replies (has 0); write one shared plot over its 9 scenes; add one open response; improve 4 bare
  explanations: `.03`, `.menu`, `.pairs`, `.26`; replace 1 bare frame: `.09`.
- [ ] `Sonnet / Sol` `Medium` **LE-543 - `a1.bus-stop`: finish the topic.** "Остановка и автобус", 37 exercises. Add 2
  situational replies (has 0); write one shared plot over its 10 scenes; add one open response; improve 7 bare
  explanations: `.02`, `.03`, `.04`, `.passenger`, `.single-ticket`, `.city-centre`, `.15`.
- [ ] `Sonnet / Sol` `Medium` **LE-544 - `a1.bus-vocabulary`: finish the topic.** "Слова для поездки на автобусе", 23
  exercises. Add 2 situational replies (has 0); write one shared plot and raise its 1 scenes to at least six; add one
  open response; improve 7 bare explanations: `.bus-stop`, `.route`, `.driver`, `.next-stop`, `.tram`, `.02`, `.07`; add
  `modelPhrase`.
- [ ] `Sonnet / Sol` `Medium` **LE-545 - `a1.public-transport-actions`: finish the topic.** "Действия в дороге", 22
  exercises. Add 2 situational replies (has 0); write one shared plot and raise its 1 scenes to at least six; add one
  open response; improve 7 bare explanations: `.get-on`, `.get-off`, `.come-back`, `.set-off`, `.slow-down`, `.stay-on`,
  `.07`; add `modelPhrase`.
- [ ] `Sonnet / Sol` `Medium` **LE-546 - `a1.shop-size`: finish the topic.** "Размер одежды", 41 exercises. Add 2
  situational replies (has 0); write one shared plot over its 10 scenes; add one open response; improve 10 bare
  explanations: `.01`, `.03`, `.04`, `.colour`, `.pairs`, `.too-small`, `.receipt`, `.16` and 2 more.
- [ ] `Sonnet / Sol` `Medium` **LE-547 - `a1.opening-hours`: finish the topic.** "Часы работы", 41 exercises. Add 2
  situational replies (has 0); write one shared plot over its 10 scenes; add one open response; improve 7 bare
  explanations: `.02`, `.04`, `.half-past`, `.on-weekdays`, `.public-holiday`, `.swimming-pool`, `.16`.
- [ ] `Sonnet / Sol` `Medium` **LE-548 - `a1.dates-and-days`: finish the topic.** "Дни, даты и месяцы", 37 exercises.
  Add 2 situational replies (has 0); write one shared plot over its 9 scenes; add one open response; improve 8 bare
  explanations: `.month`, `.year`, `.pairs`, `.calendar`, `.every-week`, `.every-month`, `.next-month`, `.17`.
- [ ] `Sonnet / Sol` `Medium` **LE-549 - `a1.room-viewing`: finish the topic.** "Осмотр квартиры", 41 exercises. Add 2
  situational replies (has 0); write one shared plot over its 10 scenes; add one open response; improve 7 bare
  explanations: `.03`, `.05`, `.pairs`, `.living-room`, `.15`, `.16`, `.26`.
- [ ] `Sonnet / Sol` `Medium` **LE-550 - `a1.contact-details`: finish the topic.** "Контакты и запись", 41 exercises.
  Add 2 situational replies (has 0); write one shared plot over its 10 scenes; add one open response; improve 4 bare
  explanations: `.01`, `.03`, `.again`, `.18`.
- [ ] `Sonnet / Sol` `Medium` **LE-551 - `a1.health-basics`: finish the topic.** "Самочувствие и помощь", 37 exercises.
  Add 2 situational replies (has 0); write one shared plot over its 9 scenes; add one open response; improve 5 bare
  explanations: `.pairs`, `.rest`, `.tablet`, `.15`, `.17`; replace 1 bare frame: `.03`.
- [ ] `Sonnet / Sol` `Medium` **LE-552 - `a1.meet-up`: finish the topic.** "Где встретимся", 41 exercises. Add 2
  situational replies (has 0); write one shared plot over its 10 scenes; add one open response; improve 4 bare
  explanations: `.02`, `.03`, `.05`, `.restaurant`.
- [ ] `Sonnet / Sol` `Medium` **LE-553 - `a1.weekend-hobbies`: finish the topic.** "Увлечения на выходных", 41
  exercises. Add 2 situational replies (has 0); write one shared plot over its 10 scenes; add one open response; improve
  10 bare explanations: `.01`, `.04`, `.05`, `.pairs`, `.go-for-a-walk`, `.watch-a-film`, `.15`, `.16` and 2 more.
- [ ] `Sonnet / Sol` `Medium` **LE-554 - `a1.weather-clothes`: finish the topic.** "Погода, одежда и цвета", 37
  exercises. Add 2 situational replies (has 0); write one shared plot over its 9 scenes; add one open response; improve
  7 bare explanations: `.pairs`, `.coat`, `.green`, `.black`, `.white`, `.16`, `.17`.
- [ ] `Sonnet / Sol` `Medium` **LE-555 - `a1.everyday-words`: finish the topic.** "Базовые слова на каждый день", 22
  exercises. Add 2 situational replies (has 0); write one shared plot and raise its 1 scenes to at least six; add one
  open response; improve 4 bare explanations: `.family`, `.neighbour`, `.remember`, `.07`; add `modelPhrase`.
- [ ] `Sonnet / Sol` `Medium` **LE-556 - `a1.family-people`: finish the topic.** "Семья и люди", 37 exercises. Add 2
  situational replies (has 0); write one shared plot over its 9 scenes; add one open response; improve 6 bare
  explanations: `.pairs`, `.husband`, `.tall`, `.15`, `.16`, `.22`.
- [ ] `Sonnet / Sol` `Medium` **LE-557 - `a1.everyday-expressions`: finish the topic.** "Простые просьбы и вежливые
  фразы", 22 exercises. Add 2 situational replies (has 0); write one shared plot and raise its 1 scenes to at least six;
  add one open response; improve 3 bare explanations: `.of-course`, `.see-you`, `.pairs`; add `modelPhrase`.
- [ ] `Sonnet / Sol` `Medium` **LE-558 - `a1.everyday-phrasal`: finish the topic.** "Фразовые глаголы в быту", 22
  exercises. Add 2 situational replies (has 0); write one shared plot and raise its 1 scenes to at least six; add one
  open response; improve 9 bare explanations: `.stand-up`, `.come-in`, `.pairs`, `.go-out`, `.put-on`, `.clean-up`,
  `.eat-out`, `.02` and 1 more; add `modelPhrase`.
- [ ] `Sonnet / Sol` `Medium` **LE-559 - `a1.home-essentials`: finish the topic.** "Дом и нужные вещи", 22 exercises.
  Add 2 situational replies (has 0); write one shared plot and raise its 1 scenes to at least six; add one open
  response; improve 6 bare explanations: `.towel`, `.fridge`, `.pairs`, `.window`, `.plate`, `.07`; add `modelPhrase`.
- [ ] `Sonnet / Sol` `Medium` **LE-560 - `a1.ordering-food`: finish the topic.** "Заказ еды и оплата", 22 exercises. Add
  2 situational replies (has 0); write one shared plot and raise its 1 scenes to at least six; add one open response;
  improve 3 bare explanations: `.dinner`, `.chicken`, `.07`; add `modelPhrase`.
- [ ] `Sonnet / Sol` `Medium` **LE-561 - `a1.food-shopping`: finish the topic.** "Покупка продуктов", 37 exercises. Add
  2 situational replies (has 0); write one shared plot over its 9 scenes; add one open response; improve 4 bare
  explanations: `.apple`, `.pairs`, `.supermarket`, `.17`.
- [ ] `Sonnet / Sol` `Medium` **LE-562 - `a1.getting-around`: finish the topic.** "Ориентиры и дорога", 22 exercises.
  Add 2 situational replies (has 0); write one shared plot and raise its 1 scenes to at least six; add one open
  response; improve 6 bare explanations: `.go-straight`, `.across-the-street`, `.go-past`, `.map`, `.02`, `.07`; add
  `modelPhrase`.
- [ ] `Sonnet / Sol` `Medium` **LE-563 - `a1.workplace`: finish the topic.** "Рабочее место и помощь", 37 exercises. Add
  2 situational replies (has 0); write one shared plot over its 9 scenes; add one open response; improve 5 bare
  explanations: `.pairs`, `.file`, `.notebook`, `.print`, `.meeting-room`.
- [ ] `Sonnet / Sol` `Medium` **LE-564 - `a1.work-messages`: finish the topic.** "Короткие сообщения коллегам", 37
  exercises. Add 2 situational replies (has 0); write one shared plot over its 9 scenes; add one open response; improve
  6 bare explanations: `.report`, `.pairs`, `.today`, `.tomorrow`, `.this-week`, `.out-of-the-office`.
- [ ] `Sonnet / Sol` `Medium` **LE-565 - `a1.classroom`: finish the topic.** "Занятие английским", 37 exercises. Add 2
  situational replies (has 0); write one shared plot over its 9 scenes; add one open response; improve 8 bare
  explanations: `.lesson`, `.exercise`, `.answer`, `.word`, `.sentence`, `.dictionary`, `.15`, `.16`.
- [ ] `Sonnet / Sol` `Medium` **LE-566 - `a1.rainy-walk`: finish the topic.** "Зонт для дождливой прогулки", 22
  exercises. Add 2 situational replies (has 0); write one shared plot over its 6 scenes; improve 4 bare explanations:
  `.light-bag-vocab`, `.raincoat-vocab`, `.wet-path-vocab`, `.pairs`; add `descriptors`.

### A2 topics

- [ ] `Sonnet / Sol` `Medium` **LE-567 - `a2.past`: finish the topic.** "Как прошёл день", 51 exercises. Add 1
  situational reply (has 1); write one shared plot over its 9 scenes; add one open response; improve 8 bare
  explanations: `.01`, `.04`, `.miss-the-bus`, `.stay-at-home`, `.take-a-taxi`, `.visit`, `.07`, `.17`.
- [ ] `Sonnet / Sol` `Medium` **LE-568 - `a2.last-weekend`: finish the topic.** "Прошлые выходные", 51 exercises. Add 1
  situational reply (has 1); write one shared plot over its 10 scenes; add one open response; improve 10 bare
  explanations: `.souvenir`, `.wonderful`, `.then`, `.after-that`, `.finally`, `.go-sightseeing`, `.15`, `.16` and 2
  more.
- [ ] `Sonnet / Sol` `Medium` **LE-569 - `a2.past-continuous`: finish the topic.** "Что вы делали, когда…", 51
  exercises. Add 1 situational reply (has 1); add one open response; improve 12 bare explanations: `.02`, `.suddenly`,
  `.meanwhile`, `.at-that-moment`, `.all-day`, `.loud`, `.at-the-time`, `.pairs` and 4 more.
- [ ] `Sonnet / Sol` `Medium` **LE-570 - `a2.plans`: finish the topic.** "Планы и договорённости", 51 exercises. Add 1
  situational reply (has 1); write one shared plot over its 9 scenes; add one open response; improve 10 bare
  explanations: `.arrange`, `.cancel`, `.confirm`, `.prepare`, `.sounds-good`, `.i-d-love-to`, `.maybe`, `.05` and 2
  more; replace 1 bare frame: `.tomorrow-morning`.
- [ ] `Sonnet / Sol` `Medium` **LE-571 - `a2.invitations`: finish the topic.** "Приглашения и предложения", 51
  exercises. Add 1 situational reply (has 1); add one open response; improve 15 bare explanations: `.accept`, `.join`,
  `.decline`, `.guest`, `.host`, `.party`, `.come-along`, `.another-time` and 7 more.
- [ ] `Sonnet / Sol` `Medium` **LE-572 - `a2.experience`: finish the topic.** "Опыт и результат", 51 exercises. Add 1
  situational reply (has 1); write one shared plot over its 9 scenes; add one open response; improve 8 bare
  explanations: `.01`, `.recently`, `.so-far`, `.twice`, `.for-the-first-time`, `.pairs`, `.17`, `.22`.
- [ ] `Sonnet / Sol` `Medium` **LE-573 - `a2.word-use`: finish the topic.** "Слова в полезных сочетаниях", 51 exercises.
  Add 1 situational reply (has 1); write one shared plot over its 8 scenes; add one open response; improve 3 bare
  explanations: `.01`, `.10`, `.11`; add `modelPhrase`.
- [ ] `Sonnet / Sol` `Medium` **LE-574 - `a2.conversation`: finish the topic.** "Когда вы не расслышали", 51 exercises.
  Add 1 situational reply (has 1); write one shared plot over its 9 scenes; add one open response; improve 9 bare
  explanations: `.repeat`, `.explain`, `.clear`, `.speak-up`, `.in-other-words`, `.for-example`, `.i-see`, `.exactly`
  and 1 more.
- [ ] `Sonnet / Sol` `Medium` **LE-575 - `a2.ask-to-repeat`: finish the topic.** "Попросить повторить", 8 exercises.
  Write one shared plot and raise its 0 scenes to at least six; add one open response; reach five formats (has 3:
  blocks, choice, typed); grow from 8 to at least 24 exercises, with typed recall of the same targets in a new context;
  add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-576 - `a2.agree-on-time`: finish the topic.** "Договориться о времени", 10 exercises.
  Write one shared plot and raise its 0 scenes to at least six; add one open response; reach five formats (has 3:
  blocks, choice, typed); grow from 10 to at least 24 exercises, with typed recall of the same targets in a new context;
  add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-577 - `a2.reschedule-meeting`: finish the topic.** "Перенести встречу", 10 exercises.
  Write one shared plot and raise its 0 scenes to at least six; add one open response; reach five formats (has 3:
  blocks, choice, typed); grow from 10 to at least 24 exercises, with typed recall of the same targets in a new context;
  add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-578 - `a2.tell-what-happened`: finish the topic.** "Рассказать, что случилось", 10
  exercises. Write one shared plot and raise its 0 scenes to at least six; add one open response; reach five formats
  (has 3: blocks, choice, typed); grow from 10 to at least 24 exercises, with typed recall of the same targets in a new
  context; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-579 - `a2.explain-problem`: finish the topic.** "Объяснить проблему", 10 exercises.
  Write one shared plot and raise its 0 scenes to at least six; add one open response; reach five formats (has 3:
  blocks, choice, typed); grow from 10 to at least 24 exercises, with typed recall of the same targets in a new context;
  improve 1 bare explanation: `.assembly-when`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-580 - `a2.progress-update`: finish the topic.** "Что уже сделано", 51 exercises. Add
  1 situational reply (has 1); write one shared plot over its 10 scenes; add one open response; improve 13 bare
  explanations: `.draft`, `.task`, `.complete`, `.review`, `.approve`, `.on-schedule`, `.behind-schedule`, `.half-done`
  and 5 more; replace 1 bare frame: `.on-schedule`.
- [ ] `Sonnet / Sol` `Medium` **LE-581 - `a2.word-choice`: finish the topic.** "Цена и ценность", 51 exercises. Add 1
  situational reply (has 1); write one shared plot over its 8 scenes; add one open response; improve 13 bare
  explanations: `.01`, `.02`, `.bargain`, `.special-offer`, `.save-money`, `.10`, `.11`, `.12` and 5 more; add
  `modelPhrase`.
- [ ] `Sonnet / Sol` `Medium` **LE-582 - `a2.choosing-flat`: finish the topic.** "Выбираем жильё: сравнения", 51
  exercises. Add 1 situational reply (has 1); add one open response; improve 15 bare explanations: `.quiet`, `.area`,
  `.noisy`, `.spacious`, `.modern`, `.comfortable`, `.view`, `.landlord` and 7 more.
- [ ] `Sonnet / Sol` `Medium` **LE-583 - `a2.phrasal-morning`: finish the topic.** "Проснуться, встать и выйти", 51
  exercises. Add 1 situational reply (has 1); write one shared plot over its 8 scenes; add one open response; improve 10
  bare explanations: `.02`, `.04`, `.sleep-in`, `.lock-up`, `.drop-off`, `.12`, `.17`, `.20` and 2 more; add
  `modelPhrase`.
- [ ] `Sonnet / Sol` `Medium` **LE-584 - `a2.delivery-update`: finish the topic.** "Где моя посылка", 51 exercises. Add
  1 situational reply (has 1); write one shared plot over its 9 scenes; add one open response; improve 14 bare
  explanations: `.parcel`, `.deliver`, `.delivery`, `.courier`, `.track`, `.tracking-number`, `.depot`, `.collect` and 6
  more.
- [ ] `Sonnet / Sol` `Medium` **LE-585 - `a2.change-booking`: finish the topic.** "Перенос записи", 51 exercises. Add 1
  situational reply (has 1); write one shared plot over its 10 scenes; add one open response; improve 14 bare
  explanations: `.01`, `.04`, `.reschedule`, `.slot`, `.convenient`, `.later`, `.instead`, `.booking` and 6 more.
- [ ] `Sonnet / Sol` `Medium` **LE-586 - `a2.return-item`: finish the topic.** "Обмен и возврат", 51 exercises. Add 1
  situational reply (has 1); write one shared plot over its 9 scenes; add one open response; improve 19 bare
  explanations: `.01`, `.02`, `.03`, `.05`, `.refund`, `.replacement`, `.faulty`, `.damaged` and 11 more.
- [ ] `Sonnet / Sol` `Medium` **LE-587 - `a2.during-outage`: finish the topic.** "Что случилось во время звонка", 51
  exercises. Add 1 situational reply (has 1); write one shared plot over its 9 scenes; add one open response; improve 13
  bare explanations: `.04`, `.connection`, `.signal`, `.screen`, `.battery`, `.restart`, `.crash`, `.save` and 5 more.
- [ ] `Sonnet / Sol` `Medium` **LE-588 - `a2.packing`: finish the topic.** "Собираемся в поездку", 51 exercises. Add 1
  situational reply (has 1); write one shared plot over its 9 scenes; add one open response; improve 14 bare
  explanations: `.02`, `.03`, `.suitcase`, `.backpack`, `.charger`, `.passport`, `.pack`, `.bring` and 6 more.
- [ ] `Sonnet / Sol` `Medium` **LE-589 - `a2.delays-luggage`: finish the topic.** "Задержки и потерянный багаж", 51
  exercises. Add 1 situational reply (has 1); add one open response; improve 13 bare explanations: `.delayed`,
  `.flight`, `.gate`, `.boarding-pass`, `.baggage-claim`, `.connecting-flight`, `.announcement`, `.lost-property` and 5
  more.
- [ ] `Sonnet / Sol` `Medium` **LE-590 - `a2.technical-help`: finish the topic.** "Помощь с приложением", 51 exercises.
  Add 1 situational reply (has 1); write one shared plot over its 9 scenes; add one open response; improve 15 bare
  explanations: `.01`, `.03`, `.04`, `.password`, `.username`, `.account`, `.app`, `.update` and 7 more; replace 1 bare
  frame: `.settings`.
- [ ] `Sonnet / Sol` `Medium` **LE-591 - `a2.video-calls`: finish the topic.** "Видеозвонки и сообщения", 51 exercises.
  Add 1 situational reply (has 1); add one open response; improve 17 bare explanations: `.02`, `.camera`, `.microphone`,
  `.speaker`, `.mute`, `.share`, `.link`, `.echo` and 9 more.
- [ ] `Sonnet / Sol` `Medium` **LE-592 - `a2.everyday-words`: finish the topic.** "Поездки и повседневные дела", 51
  exercises. Add 1 situational reply (has 1); write one shared plot over its 8 scenes; add one open response; improve 16
  bare explanations: `.return`, `.01`, `.02`, `.07`, `.08`, `.09`, `.10`, `.11` and 8 more; add `modelPhrase`.
- [ ] `Sonnet / Sol` `Medium` **LE-593 - `a2.everyday-expressions`: finish the topic.** "Фразы для планов и встреч", 51
  exercises. Add 1 situational reply (has 1); write one shared plot over its 8 scenes; add one open response; improve 9
  bare explanations: `.in-a-hurry`, `.by-mistake`, `.01`, `.07`, `.09`, `.10`, `.13`, `.18` and 1 more; add
  `modelPhrase`.
- [ ] `Sonnet / Sol` `Medium` **LE-594 - `a2.everyday-phrasal`: finish the topic.** "Поездка и дела с фразовыми
  глаголами", 51 exercises. Add 1 situational reply (has 1); write one shared plot over its 8 scenes; add one open
  response; improve 15 bare explanations: `.pick-up`, `.take-back`, `.sort-out`, `.02`, `.07`, `.08`, `.09`, `.10` and 7
  more; add `modelPhrase`.
- [ ] `Sonnet / Sol` `Medium` **LE-595 - `a2.health-visit`: finish the topic.** "Запись к врачу", 51 exercises. Add 1
  situational reply (has 1); write one shared plot over its 8 scenes; add one open response; improve 14 bare
  explanations: `.appointment`, `.fever`, `.receptionist`, `.medical-history`, `.painkiller`, `.01`, `.03`, `.04` and 6
  more; add `modelPhrase`.
- [ ] `Sonnet / Sol` `Medium` **LE-596 - `a2.health-advice`: finish the topic.** "Советы и здоровье", 50 exercises. Add
  2 situational replies (has 0); add one open response; improve 14 bare explanations: `.sleep`, `.healthy`, `.diet`,
  `.flu`, `.recover`, `.stay-in-bed`, `.take-care`, `.plenty-of` and 6 more; replace 1 bare frame: `.plenty-of`.
- [ ] `Sonnet / Sol` `Medium` **LE-597 - `a2.service-desk`: finish the topic.** "Договорённости и помощь", 51 exercises.
  Add 1 situational reply (has 1); write one shared plot over its 8 scenes; add one open response; improve 15 bare
  explanations: `.in-advance`, `.confirm-in-writing`, `.reference-number`, `.get-back-to`, `.within-two-days`,
  `.would-you-mind`, `.thank-you-for-your-patience`, `.01` and 7 more; add `modelPhrase`.
- [ ] `Sonnet / Sol` `Medium` **LE-598 - `a2.forms-and-changes`: finish the topic.** "Формы, звонки и перенос планов",
  51 exercises. Add 1 situational reply (has 1); write one shared plot over its 8 scenes; add one open response; improve
  13 bare explanations: `.call-back`, `.write-down`, `.check-out`, `.application-form`, `.07`, `.08`, `.09`, `.10` and 5
  more; add `modelPhrase`.
- [ ] `Sonnet / Sol` `Medium` **LE-599 - `a2.travel-changes`: finish the topic.** "Изменения в дороге", 51 exercises.
  Add 1 situational reply (has 1); write one shared plot over its 8 scenes; add one open response; improve 13 bare
  explanations: `.platform`, `.return-ticket`, `.ticket-office`, `.final-stop`, `.waiting-area`, `.connecting-train`,
  `.04`, `.06` and 5 more; add `modelPhrase`.
- [ ] `Sonnet / Sol` `Medium` **LE-600 - `a2.shop-for-items`: finish the topic.** "Выбрать подходящую вещь", 10
  exercises. Write one shared plot and raise its 2 scenes to at least six; add one open response; grow from 10 to at
  least 24 exercises, with typed recall of the same targets in a new context; improve 2 bare explanations: `.02`, `.03`;
  add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-601 - `a2.ask-directions`: finish the topic.** "Спросить дорогу в городе", 10
  exercises. Write one shared plot and raise its 2 scenes to at least six; add one open response; grow from 10 to at
  least 24 exercises, with typed recall of the same targets in a new context; improve 2 bare explanations: `.02`, `.07`;
  add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-602 - `a2.phone-calls`: finish the topic.** "Позвонить и уточнить информацию", 10
  exercises. Write one shared plot and raise its 2 scenes to at least six; add one open response; grow from 10 to at
  least 24 exercises, with typed recall of the same targets in a new context; improve 1 bare explanation: `.07`; add
  `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-603 - `a2.missing-keys`: finish the topic.** "Ключи пропали", 14 exercises. Write one
  shared plot and raise its 3 scenes to at least six; grow from 14 to at least 24 exercises, with typed recall of the
  same targets in a new context; improve 1 bare explanation: `.09`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-604 - `a2.neighbourhood-picnic`: finish the topic.** "План пикника с запасным
  вариантом", 14 exercises. Write one shared plot and raise its 3 scenes to at least six; grow from 14 to at least 24
  exercises, with typed recall of the same targets in a new context; improve 1 bare explanation: `.07`; add
  `descriptors`.

### B1 topics

- [ ] `Sonnet / Sol` `Medium` **LE-605 - `b1.duration`: finish the topic.** "Опыт работы и длительность", 47 exercises.
  Add 1 situational reply (has 1); write one shared plot and raise its 3 scenes to at least six; add one rewrite for a
  purpose; improve 2 bare explanations: `.02`, `.10`; replace 2 bare frames: `.work-shifts`, `.take-a-gap-year`; add
  `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-606 - `b1.conditions`: finish the topic.** "Реальные и возможные решения", 47
  exercises. Add 1 situational reply (has 1); write one shared plot and raise its 3 scenes to at least six; add one
  rewrite for a purpose; improve 3 bare explanations: `.05`, `.07`, `.09`; add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-607 - `b1.messages`: finish the topic.** "Рабочие сообщения", 47 exercises. Add 1
  situational reply (has 1); write one shared plot and raise its 3 scenes to at least six; add one rewrite for a
  purpose; improve 3 bare explanations: `.05`, `.07`, `.08`; add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-608 - `b1.phrasal-actions`: finish the topic.** "Фразовые глаголы: повседневные
  действия", 47 exercises. Add 1 situational reply (has 1); write one shared plot and raise its 3 scenes to at least
  six; add one rewrite for a purpose; improve 2 bare explanations: `.02`, `.05`; replace 1 bare frame: `.pick-up-after`;
  add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-609 - `b1.phrasal-work`: finish the topic.** "Фразовые глаголы: рабочие вопросы", 47
  exercises. Add 2 situational replies (has 0); write one shared plot and raise its 3 scenes to at least six; add one
  rewrite for a purpose; improve 5 bare explanations: `.01`, `.02`, `.04`, `.06`, `.08`; replace 2 bare frames:
  `.clock-in`, `.draw-up-a-budget`; add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-610 - `b1.collocations`: finish the topic.** "Естественные словосочетания", 48
  exercises. Add 1 situational reply (has 1); write one shared plot and raise its 4 scenes to at least six; add one
  rewrite for a purpose; improve 6 bare explanations: `.01`, `.02`, `.06`, `.07`, `.08`, `.09`; replace 1 bare frame:
  `.break-the-news`; add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-611 - `b1.word-deadlines`: finish the topic.** "Дедлайны: by, until и within", 46
  exercises. Add 2 situational replies (has 0); write one shared plot and raise its 1 scenes to at least six; add one
  rewrite for a purpose; improve 5 bare explanations: `.02`, `.05`, `.06`, `.09`, `.11`; replace 1 bare frame:
  `.set-a-time-limit`; add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-612 - `b1.phrasal-arrangements`: finish the topic.** "Назначить, перенести или
  отменить", 47 exercises. Add 1 situational reply (has 1); write one shared plot and raise its 2 scenes to at least
  six; add one rewrite for a purpose; improve 4 bare explanations: `.02`, `.04`, `.05`, `.07`; replace 2 bare frames:
  `.stay-over`, `.confirm-attendance`; add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-613 - `b1.project-brief`: finish the topic.** "Уточнение требований", 47 exercises.
  Add 2 situational replies (has 0); write one shared plot and raise its 3 scenes to at least six; add one rewrite for a
  purpose; improve 4 bare explanations: `.04`, `.07`, `.08`, `.09`; replace 2 bare frames: `.stakeholders`,
  `.draft-a-plan`; add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-614 - `b1.reported-update`: finish the topic.** "Передать сообщение коллеги", 48
  exercises. Add 1 situational reply (has 1); write one shared plot and raise its 4 scenes to at least six; add one
  rewrite for a purpose; improve 4 bare explanations: `.02`, `.03`, `.07`, `.09`; replace 1 bare frame:
  `.keep-it-short`; add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-615 - `b1.used-to`: finish the topic.** "Что изменилось со временем", 48 exercises.
  Add 1 situational reply (has 1); write one shared plot and raise its 4 scenes to at least six; add one rewrite for a
  purpose; improve 2 bare explanations: `.06`, `.12`; replace 1 bare frame: `.on-a-regular-basis`; add `modelPhrase` and
  `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-616 - `b1.travel-repair`: finish the topic.** "Когда планы в дороге меняются", 48
  exercises. Add 1 situational reply (has 1); write one shared plot and raise its 4 scenes to at least six; add one
  rewrite for a purpose; improve 5 bare explanations: `.02`, `.06`, `.07`, `.08`, `.12`; replace 2 bare frames:
  `.set-off`, `.check-in-online`; add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-617 - `b1.video-support`: finish the topic.** "Безопасность видеовстреч", 35
  exercises. Add 2 situational replies (has 0); write one shared plot over its 8 scenes; add one rewrite for a purpose;
  improve 12 bare explanations: `.personal-data`, `.suspicious-link`, `.privacy-notice`, `.two-step-verification`,
  `.share-your-location`, `.report-a-message`, `.meeting-passcode`, `.05` and 4 more.
- [ ] `Sonnet / Sol` `Medium` **LE-618 - `b1.troubleshooting`: finish the topic.** "Рабочая техническая неполадка", 37
  exercises. Add 1 situational reply (has 1); write one shared plot over its 9 scenes; add one rewrite for a purpose;
  improve 8 bare explanations: `.service-interruption`, `.sync-status`, `.diagnostic-check`, `.reproduce-the-fault`,
  `.restore-a-file`, `.version-history`, `.05`, `.21`.
- [ ] `Sonnet / Sol` `Medium` **LE-619 - `b1.clarify-requirements`: finish the topic.** "Уточнить требования", 51
  exercises. Add 1 situational reply (has 1); write one shared plot and raise its 2 scenes to at least six; add one
  rewrite for a purpose; improve 1 bare explanation: `.10`; replace 1 bare frame: `.ask-a-follow-up`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-620 - `b1.propose-solutions`: finish the topic.** "Предложить решение", 51 exercises.
  Add 1 situational reply (has 1); write one shared plot and raise its 2 scenes to at least six; add one rewrite for a
  purpose; improve 1 bare explanation: `.09`; replace 2 bare frames: `.give-it-a-try`, `.start-small`; add
  `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-621 - `b1.daily-standup`: finish the topic.** "Ежедневный статус работы", 47
  exercises. Add 2 situational replies (has 0); write one shared plot and raise its 2 scenes to at least six; add one
  rewrite for a purpose; improve 4 bare explanations: `.06`, `.07`, `.08`, `.12`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-622 - `b1.learning-progress`: finish the topic.** "Прогресс на учебном курсе", 35
  exercises. Add 2 situational replies (has 0); write one shared plot over its 8 scenes; add one rewrite for a purpose;
  improve 12 bare explanations: `.course-outline`, `.learning-objective`, `.entry-requirement`, `.assignment-deadline`,
  `.study-group`, `.feedback-session`, `.catch-up-on-a-lesson`, `.keep-up-with-the-course` and 4 more.
- [ ] `Sonnet / Sol` `Medium` **LE-623 - `b1.everyday-words`: finish the topic.** "Что важно для решения", 47 exercises.
  Add 2 situational replies (has 0); write one shared plot and raise its 1 scenes to at least six; add one rewrite for a
  purpose; improve 9 bare explanations: `.avoid`, `.suggest`, `.improve`, `.support`, `.06`, `.07`, `.08`, `.09` and 1
  more; replace 2 bare frames: `.prefer-to-wait`, `.support-the-idea`; add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-624 - `b1.everyday-expressions`: finish the topic.** "Рабочие сочетания", 47
  exercises. Add 2 situational replies (has 0); write one shared plot and raise its 1 scenes to at least six; add one
  rewrite for a purpose; improve 8 bare explanations: `.meet-a-deadline`, `.take-a-break`, `.keep-in-touch`, `.06`,
  `.07`, `.08`, `.09`, `.12`; replace 4 bare frames: `.get-started`, `.give-an-update`, `.set-a-goal-together`,
  `.on-its-way`; add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-625 - `b1.everyday-phrasal`: finish the topic.** "Фразовые глаголы для задач", 47
  exercises. Add 2 situational replies (has 0); write one shared plot and raise its 1 scenes to at least six; add one
  rewrite for a purpose; improve 4 bare explanations: `.put-off`, `.look-into`, `.06`, `.08`; replace 1 bare frame:
  `.keep-on`; add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-626 - `b1.meet-new-people`: finish the topic.** "Познакомиться в новой группе", 51
  exercises. Add 1 situational reply (has 1); write one shared plot and raise its 4 scenes to at least six; add one
  rewrite for a purpose; improve 5 bare explanations: `.01`, `.02`, `.08`, `.09`, `.12`; replace 2 bare frames:
  `.get-along`, `.exchange-numbers`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-627 - `b1.return-refund`: finish the topic.** "Попросить обмен или возврат денег", 51
  exercises. Add 1 situational reply (has 1); write one shared plot and raise its 4 scenes to at least six; add one
  rewrite for a purpose; improve 3 bare explanations: `.02`, `.09`, `.11`; replace 3 bare frames: `.customer-service`,
  `.process-a-return`, `.terms-of-sale`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-628 - `b1.household-repair`: finish the topic.** "Описать бытовую неисправность", 51
  exercises. Add 1 situational reply (has 1); write one shared plot and raise its 4 scenes to at least six; add one
  rewrite for a purpose; improve 4 bare explanations: `.04`, `.09`, `.11`, `.13`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-629 - `b1.cv-profile`: finish the topic.** "Составить краткий профиль CV", 50
  exercises. Add 2 situational replies (has 0); write one shared plot and raise its 4 scenes to at least six; add one
  rewrite for a purpose; improve 7 bare explanations: `.02`, `.03`, `.09`, `.10`, `.11`, `.12`, `.14`; replace 6 bare
  frames: `.employment-history`, `.weakness`, `.teamwork`, `.self-motivated`, `.language-level`, `.recent-example`; add
  `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-630 - `b1.work-experience`: finish the topic.** "Рассказать об опыте работы", 50
  exercises. Add 2 situational replies (has 0); write one shared plot and raise its 4 scenes to at least six; add one
  rewrite for a purpose; improve 2 bare explanations: `.08`, `.13`; replace 4 bare frames: `.train-new-staff`,
  `.work-independently`, `.keep-records`, `.learn-on-the-job`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-631 - `b1.work-requirements`: finish the topic.** "Уточнить требования к результату",
  50 exercises. Add 2 situational replies (has 0); write one shared plot and raise its 4 scenes to at least six; add one
  rewrite for a purpose; improve 2 bare explanations: `.02`, `.09`; replace 2 bare frames: `.include-a-summary`,
  `.attach-a-sample`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-632 - `b1.negotiate-deadline`: finish the topic.** "Договориться о реалистичном
  сроке", 50 exercises. Add 2 situational replies (has 0); write one shared plot and raise its 4 scenes to at least six;
  add one rewrite for a purpose; improve 6 bare explanations: `.05`, `.07`, `.09`, `.11`, `.12`, `.13`; replace 3 bare
  frames: `.ask-for-more-time`, `.shift-the-date`, `.agree-a-new-date`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-633 - `b1.share-opinion`: finish the topic.** "Выразить мнение и объяснить выбор", 51
  exercises. Add 1 situational reply (has 1); write one shared plot and raise its 4 scenes to at least six; add one
  rewrite for a purpose; improve 1 bare explanation: `.09`; replace 4 bare frames: `.strongly-agree`, `.it-depends-on`,
  `.sound-reasonable`, `.have-a-point`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-634 - `b1.support-a-point`: finish the topic.** "Поддержать мнение доводом и
  примером", 50 exercises. Add 2 situational replies (has 0); write one shared plot and raise its 3 scenes to at least
  six; add one rewrite for a purpose; improve 2 bare explanations: `.09`, `.11`; replace 3 bare frames:
  `.as-a-matter-of-fact`, `.the-main-reason`, `.rely-on-facts`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-635 - `b1.express-concerns`: finish the topic.** "Тактично обозначить опасение", 51
  exercises. Add 1 situational reply (has 1); write one shared plot and raise its 4 scenes to at least six; add one
  rewrite for a purpose; improve 3 bare explanations: `.10`, `.11`, `.12`; replace 5 bare frames: `.what-if`,
  `.go-wrong`, `.voice-a-doubt`, `.not-convinced`, `.be-cautious`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-636 - `b1.neighbour-surprise-day`: finish the topic.** "Небольшой сюрприз для
  соседа", 51 exercises. Add 1 situational reply (has 1); write one shared plot and raise its 4 scenes to at least six;
  add one rewrite for a purpose; improve 2 bare explanations: `.scene`, `.11`; replace 5 bare frames: `.guest-list`,
  `.candle`, `.whisper`, `.paper-plates`, `.overjoyed`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-637 - `b1.neighbour-project`: finish the topic.** "План общего сада", 57 exercises.
  Add 1 situational reply (has 1); write one shared plot over its 6 scenes; add one rewrite for a purpose; improve 2
  bare explanations: `.15`, `.17`; replace 5 bare frames: `.water-the-plants`, `.gloves`, `.wheelbarrow`,
  `.share-the-harvest`, `.gate`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-638 - `b1.explain-reasons`: finish the topic.** "Объяснить причину решения", 51
  exercises. Add 1 situational reply (has 1); write one shared plot and raise its 2 scenes to at least six; add one
  rewrite for a purpose; improve 1 bare explanation: `.15`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-639 - `b1.share-experience`: finish the topic.** "Рассказать об опыте", 50 exercises.
  Add 2 situational replies (has 0); write one shared plot and raise its 1 scenes to at least six; add one rewrite for a
  purpose; improve 1 bare explanation: `.use-interview`; replace 4 bare frames: `.deal-with-customers`, `.embarrassing`,
  `.turn-out-well`, `.feel-confident`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-640 - `b1.disagree-politely`: finish the topic.** "Вежливо не согласиться", 51
  exercises. Add 1 situational reply (has 1); write one shared plot and raise its 2 scenes to at least six; add one
  rewrite for a purpose; replace 6 bare frames: `.with-respect`, `.open-to-other-views`, `.calm-down`, `.interrupt`,
  `.on-the-whole`, `.politely`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-641 - `b1.meeting-summary`: finish the topic.** "Подвести итог обсуждения", 50
  exercises. Add 2 situational replies (has 0); write one shared plot and raise its 1 scenes to at least six; add one
  rewrite for a purpose; improve 2 bare explanations: `.10`, `.11`; replace 2 bare frames: `.sum-up-the-discussion`,
  `.for-next-time`; add `descriptors`.

### B2 topics

- [ ] `Sonnet / Sol` `Medium` **LE-642 - `b2.hypotheses`: finish the topic.** "Ошибки прошлого и выводы", 47 exercises.
  Add 1 situational reply (has 1); write one shared plot and raise its 3 scenes to at least six; add one rewrite for a
  purpose; improve 5 bare explanations: `.02`, `.05`, `.06`, `.07`, `.11`; replace 2 bare frames: `.could-have-been`,
  `.jump-to-conclusions`; add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-643 - `b2.decisions`: finish the topic.** "Сравнение решений", 48 exercises. Add 1
  situational reply (has 1); write one shared plot and raise its 4 scenes to at least six; add one rewrite for a
  purpose; improve 1 bare explanation: `.02`; replace 5 bare frames: `.judgement`, `.a-close-call`, `.must-be-kept`,
  `.sit-on-the-fence`, `.exhaust-the-options`; add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-644 - `b2.reporting`: finish the topic.** "Передача информации", 48 exercises. Add 1
  situational reply (has 1); write one shared plot and raise its 4 scenes to at least six; add one rewrite for a
  purpose; improve 1 bare explanation: `.08`; replace 2 bare frames: `.sum-up-the-point`, `.neutral-tone`; add
  `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-645 - `b2.idioms`: finish the topic.** "Идиомы без буквального перевода", 47
  exercises. Add 1 situational reply (has 1); write one shared plot and raise its 3 scenes to at least six; add one
  rewrite for a purpose; improve 4 bare explanations: `.01`, `.02`, `.04`, `.06`; replace 5 bare frames:
  `.get-the-ball-rolling`, `.once-in-a-blue-moon`, `.a-rough-idea`, `.a-long-shot`, `.pull-your-weight`; add
  `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-646 - `b2.proverbs`: finish the topic.** "Пословицы в живом контексте", 46 exercises.
  Add 2 situational replies (has 0); write one shared plot and raise its 2 scenes to at least six; add one rewrite for a
  purpose; improve 2 bare explanations: `.02`, `.11`; replace 6 bare frames: `.get-to-the-point`, `.haste-makes-waste`,
  `.rome-was-not-built-in-a-day`, `.cross-that-bridge-when-we-come-to-it`, `.learn-from-experience`,
  `.see-how-things-go`; add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-647 - `b2.word-evidence`: finish the topic.** "Данные, доказательства и выводы", 47
  exercises. Add 1 situational reply (has 1); write one shared plot and raise its 2 scenes to at least six; add one
  rewrite for a purpose; improve 4 bare explanations: `.02`, `.04`, `.06`, `.11`; replace 1 bare frame:
  `.solid-evidence`; add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-648 - `b2.phrasal-followup`: finish the topic.** "Разобраться и довести до конца", 46
  exercises. Add 2 situational replies (has 0); write one shared plot and raise its 1 scenes to at least six; add one
  rewrite for a purpose; improve 8 bare explanations: `.01`, `.02`, `.03`, `.04`, `.05`, `.06`, `.07`, `.11`; replace 1
  bare frame: `.crop-up`; add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-649 - `b2.project-risk`: finish the topic.** "Риски и оговорки", 48 exercises. Add 1
  situational reply (has 1); write one shared plot and raise its 4 scenes to at least six; add one rewrite for a
  purpose; improve 3 bare explanations: `.03`, `.06`, `.08`; replace 2 bare frames: `.severity-level`,
  `.reduce-exposure`; add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-650 - `b2.negotiation`: finish the topic.** "Переговоры о сроках", 48 exercises. Add
  1 situational reply (has 1); write one shared plot and raise its 4 scenes to at least six; add one rewrite for a
  purpose; improve 1 bare explanation: `.08`; replace 3 bare frames: `.draft-agreement`, `.back-out`,
  `.make-an-exception`; add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-651 - `b2.evidence`: finish the topic.** "Причина или совпадение", 48 exercises. Add
  1 situational reply (has 1); write one shared plot and raise its 4 scenes to at least six; add one rewrite for a
  purpose; improve 3 bare explanations: `.03`, `.06`, `.09`; replace 2 bare frames: `.happen-by-chance`,
  `.narrow-the-field`; add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-652 - `b2.meeting-actions`: finish the topic.** "Встреча: согласовать решение", 36
  exercises. Add 1 situational reply (has 1); write one shared plot over its 9 scenes; add one rewrite for a purpose;
  improve 14 bare explanations: `.02`, `.agenda`, `.minutes`, `.action-point`, `.facilitator`, `.stakeholder`,
  `.consensus`, `.compromise` and 6 more.
- [ ] `Sonnet / Sol` `Medium` **LE-653 - `b2.professional-correspondence`: finish the topic.** "Деловая переписка о
  сроках", 36 exercises. Add 1 situational reply (has 1); write one shared plot over its 9 scenes; add one rewrite for a
  purpose; improve 12 bare explanations: `.acknowledge-receipt`, `.revised-estimate`, `.point-of-contact`,
  `.subject-line`, `.proposed-timetable`, `.confirmation-deadline`, `.alternative-arrangement`, `.formal-request` and 4
  more.
- [ ] `Sonnet / Sol` `Medium` **LE-654 - `b2.presentation-brief`: finish the topic.** "Рабочая презентация и вопросы
  аудитории", 36 exercises. Add 1 situational reply (has 1); write one shared plot over its 9 scenes; add one rewrite
  for a purpose; improve 11 bare explanations: `.presentation-outline`, `.opening-statement`, `.key-finding`,
  `.supporting-evidence`, `.slide-deck`, `.time-limit`, `.audience-question`, `.transition-phrase` and 3 more.
- [ ] `Sonnet / Sol` `Medium` **LE-655 - `b2.everyday-words`: finish the topic.** "Точные слова для обсуждения решений",
  47 exercises. Add 2 situational replies (has 0); write one shared plot and raise its 1 scenes to at least six; add one
  rewrite for a purpose; improve 5 bare explanations: `.assume`, `.maintain`, `.06`, `.07`, `.08`; replace 3 bare
  frames: `.emerge`, `.apparent`, `.rewarding-work`; add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-656 - `b2.everyday-expressions`: finish the topic.** "Аргументы и оговорки", 47
  exercises. Add 2 situational replies (has 0); write one shared plot and raise its 1 scenes to at least six; add one
  rewrite for a purpose; improve 3 bare explanations: `.take-into-account`, `.reach-an-agreement`, `.06`; replace 2 bare
  frames: `.to-a-certain-extent`, `.more-often-than-not`; add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-657 - `b2.everyday-phrasal`: finish the topic.** "Фразовые глаголы в проектах", 47
  exercises. Add 2 situational replies (has 0); write one shared plot and raise its 1 scenes to at least six; add one
  rewrite for a purpose; improve 5 bare explanations: `.carry-out`, `.rule-out`, `.06`, `.07`, `.08`; replace 1 bare
  frame: `.take-over`; add `modelPhrase` and `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-658 - `b2.bug-report`: finish the topic.** "Составить воспроизводимый bug report", 51
  exercises. Add 1 situational reply (has 1); write one shared plot and raise its 5 scenes to at least six; add one
  rewrite for a purpose; improve 1 bare explanation: `.10`; replace 5 bare frames: `.log-file`, `.stack-trace`,
  `.build-number`, `.affected-users`, `.rarely`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-659 - `b2.architecture-options`: finish the topic.** "Обсудить архитектурные
  варианты", 50 exercises. Add 2 situational replies (has 0); write one shared plot and raise its 4 scenes to at least
  six; add one rewrite for a purpose; improve 4 bare explanations: `.01`, `.03`, `.07`, `.09`; replace 1 bare frame:
  `.security-review`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-660 - `b2.negotiate-compromise`: finish the topic.** "Найти рабочий компромисс", 51
  exercises. Add 1 situational reply (has 1); write one shared plot and raise its 4 scenes to at least six; add one
  rewrite for a purpose; replace 8 bare frames: `.in-principle`, `.split-the-difference`, `.meet-a-condition`,
  `.review-later`, `.work-out-the-details`, `.go-halfway`, `.dig-your-heels-in`, `.trade-a-favour`.
- [ ] `Sonnet / Sol` `Medium` **LE-661 - `b2.write-clear-email`: finish the topic.** "Написать ясное рабочее письмо", 53
  exercises. Add 1 situational reply (has 1); write one shared plot and raise its 4 scenes to at least six; add one
  rewrite for a purpose; replace 5 bare frames: `.yours-faithfully`, `.please-note-that`, `.clarify-a-point`,
  `.forward-to-a-colleague`, `.proofread`.
- [ ] `Sonnet / Sol` `Medium` **LE-662 - `b2.summarize-discussion`: finish the topic.** "Подвести итог обсуждения", 51
  exercises. Add 1 situational reply (has 1); write one shared plot and raise its 4 scenes to at least six; add one
  rewrite for a purpose; improve 2 bare explanations: `.06`, `.07`; replace 4 bare frames: `.in-summary`,
  `.split-opinions`, `.open-item`, `.to-sum-it-all-up`.
- [ ] `Sonnet / Sol` `Medium` **LE-663 - `b2.weigh-trade-offs`: finish the topic.** "Взвесить преимущества и ограничения
  вариантов", 55 exercises. Add 1 situational reply (has 1); write one shared plot over its 6 scenes; add one rewrite
  for a purpose; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-664 - `b2.code-review-feedback`: finish the topic.** "Ответить на комментарий code
  review", 50 exercises. Add 2 situational replies (has 0); write one shared plot and raise its 3 scenes to at least
  six; add one rewrite for a purpose; replace 4 bare frames: `.magic-number`, `.return-early`, `.approve-with-comments`,
  `.split-up`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-665 - `b2.write-procedure`: finish the topic.** "Написать ясную рабочую процедуру",
  50 exercises. Add 2 situational replies (has 0); write one shared plot and raise its 3 scenes to at least six; add one
  rewrite for a purpose; replace 7 bare frames: `.manual`, `.attach-a-file`, `.restart-the-device`, `.double-check`,
  `.numbered-list`, `.in-case-of-failure`, `.run-a-backup`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-666 - `b2.follow-complex-instructions`: finish the topic.** "Следовать многошаговой
  инструкции", 51 exercises. Add 1 situational reply (has 1); write one shared plot and raise its 4 scenes to at least
  six; add one rewrite for a purpose; replace 5 bare frames: `.beforehand`, `.once-complete`, `.at-intervals`,
  `.read-aloud`, `.switch-off-at-the-mains`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-667 - `b2.meeting-follow-up`: finish the topic.** "Зафиксировать итог встречи без
  выдуманных решений", 51 exercises. Add 1 situational reply (has 1); write one shared plot and raise its 4 scenes to at
  least six; add one rewrite for a purpose; replace 6 bare frames: `.second-the-idea`, `.put-to-a-vote`,
  `.outstanding-task`, `.give-notice`, `.send-apologies`, `.next-steps`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-668 - `b2.disagree-with-evidence`: finish the topic.** "Вежливо не согласиться с
  опорой на данные", 51 exercises. Add 1 situational reply (has 1); write one shared plot and raise its 4 scenes to at
  least six; add one rewrite for a purpose; replace 4 bare frames: `.see-the-flaw`, `.concrete-example`, `.reconsider`,
  `.stand-corrected`; add `descriptors`.
- [ ] `Sonnet / Sol` `Medium` **LE-669 - `b2.lunch-space`: finish the topic.** "Обед в двух залах", 51 exercises. Add 1
  situational reply (has 1); write one shared plot and raise its 4 scenes to at least six; add one rewrite for a
  purpose; replace 5 bare frames: `.leftovers`, `.staggered-breaks`, `.suggestion-box`, `.dietary-needs`,
  `.open-window`; add `descriptors`.

## P2 — Season episodes (29 December 2026)

One card is one episode of a season from the [season plan](SEASON_PLAN.md). The season card (LE-489 to LE-496, LE-522)
first writes the outline: the answer to the question, what each episode reveals, the cast and the choices that return
later. It closes after its six episodes with one read of the whole season.

Every episode: 8-12 tasks, at least four formats, existing vocabulary of the main and support topics first, the learner
as the hero, choices that lead to a different reply, a last line that carries the question on, and `practiceUnitId` of
the main topic. Write in `AdventureContent.json`; done when `Tools/Validate-Content.py` passes and every branch reaches
the end.

- [ ] `Sonnet / Sol` `Medium` **LE-670 - S1.1: A key lies where the plan shows a wall.** A1, lead Vera. Main topic
  `a0.where-things`; support `a1.question-words`.
- [ ] `Sonnet / Sol` `Medium` **LE-671 - S1.2: The rooms are counted: one too many.** A1, lead Vera. Main topic
  `a1.room-viewing`; support `a0.numbers`. Depends on LE-670.
- [ ] `Sonnet / Sol` `Medium` **LE-672 - S1.3: A note asks for four ordinary things.** A1, lead Vera. Main topic
  `a1.home-essentials`; support none. Depends on LE-671.
- [ ] `Sonnet / Sol` `Medium` **LE-673 - S1.4: The portraits show one family, and one frame is empty.** A1, lead Vera.
  Main topic `a1.family-people`; support `a0.family`. Depends on LE-672.
- [ ] `Sonnet / Sol` `Medium` **LE-674 - S1.5: The lights are switched on in the order of the notes.** A1, lead Vera.
  Main topic `a1.everyday-phrasal`; support none. Depends on LE-673.
- [ ] `Sonnet / Sol` `Medium` **LE-675 - S1.6: The author of the notes introduces themselves.** A1, lead Vera. Main
  topic `a1.introductions`; support `a0.my-name`, `a0.hello`. Depends on LE-674.
- [ ] `Sonnet / Sol` `Medium` **LE-676 - S6.1: The forecast has been the same for a year.** A1-A2, lead Aravind. Main
  topic `a1.weather-clothes`; support none.
- [ ] `Sonnet / Sol` `Medium` **LE-677 - S6.2: Rain falls only over the greenhouse.** A1-A2, lead Aravind. Main topic
  `a1.rainy-walk`; support none. Depends on LE-676.
- [ ] `Sonnet / Sol` `Medium` **LE-678 - S6.3: The path follows leaves that turn towards a voice.** A1-A2, lead Aravind.
  Main topic `a1.getting-around`; support none. Depends on LE-677.
- [ ] `Sonnet / Sol` `Medium` **LE-679 - S6.4: The plants repeat what the gardener liked to do.** A1-A2, lead Aravind.
  Main topic `a1.weekend-hobbies`; support none. Depends on LE-678.
- [ ] `Sonnet / Sol` `Medium` **LE-680 - S6.5: The last windy day is put back in order.** A1-A2, lead Aravind. Main
  topic `a2.past`; support `a2.last-weekend`. Depends on LE-679.
- [ ] `Sonnet / Sol` `Medium` **LE-681 - S6.6: A meal outside waits for the first gust.** A1-A2, lead Aravind. Main
  topic `a2.neighbourhood-picnic`; support none. Depends on LE-680.
- [ ] `Sonnet / Sol` `Medium` **LE-682 - S2.1: A platform is announced that the station does not have.** A2, lead Arsen.
  Main topic `a2.travel-changes`; support `a1.bus-vocabulary`.
- [ ] `Sonnet / Sol` `Medium` **LE-683 - S2.2: A packed bag with the learner's name.** A2, lead Arsen. Main topic
  `a2.packing`; support none. Depends on LE-682.
- [ ] `Sonnet / Sol` `Medium` **LE-684 - S2.3: A passenger asks to be picked up at a stop that is not there.** A2, lead
  Arsen. Main topic `a2.everyday-phrasal`; support `a1.public-transport-actions`. Depends on LE-683.
- [ ] `Sonnet / Sol` `Medium` **LE-685 - S2.4: One suitcase is late by thirty years.** A2, lead Arsen. Main topic
  `a2.delays-luggage`; support none. Depends on LE-684.
- [ ] `Sonnet / Sol` `Medium` **LE-686 - S2.5: Directions through a town with no name.** A2, lead Arsen. Main topic
  `a2.ask-directions`; support `a1.bus-stop`. Depends on LE-685.
- [ ] `Sonnet / Sol` `Medium` **LE-687 - S2.6: The learner chooses where the train goes next.** A2, lead Arsen. Main
  topic `a2.everyday-words`; support none. Depends on LE-686.
- [ ] `Sonnet / Sol` `Medium` **LE-688 - S4.1: The form already has the learner's answers.** A2, lead Jun. Main topic
  `a2.health-visit`; support `a1.contact-details`.
- [ ] `Sonnet / Sol` `Medium` **LE-689 - S4.2: Five people wake up at the same minute.** A2, lead Jun. Main topic
  `a2.phrasal-morning`; support `a1.routines`. Depends on LE-688.
- [ ] `Sonnet / Sol` `Medium` **LE-690 - S4.3: The advice on the wall comes from the dream.** A2, lead Jun. Main topic
  `a2.health-advice`; support `a1.health-basics`. Depends on LE-689.
- [ ] `Sonnet / Sol` `Medium` **LE-691 - S4.4: One volunteer asks to move the last night.** A2, lead Jun. Main topic
  `a2.change-booking`; support none. Depends on LE-690.
- [ ] `Sonnet / Sol` `Medium` **LE-692 - S4.5: What each person was doing when the sound began.** A2, lead Jun. Main
  topic `a2.past-continuous`; support none. Depends on LE-691.
- [ ] `Sonnet / Sol` `Medium` **LE-693 - S4.6: The laboratory desk gives back the recording.** A2, lead Jun. Main topic
  `a2.service-desk`; support none. Depends on LE-692.
- [ ] `Sonnet / Sol` `Medium` **LE-694 - S5.1: The first stall sells an umbrella the learner knows.** A2, lead Mark.
  Main topic `a2.shop-for-items`; support `a1.numbers-money`.
- [ ] `Sonnet / Sol` `Medium` **LE-695 - S5.2: Keys that fit no door in the city.** A2, lead Mark. Main topic
  `a2.missing-keys`; support none. Depends on LE-694.
- [ ] `Sonnet / Sol` `Medium` **LE-696 - S5.3: A price that is paid with a memory.** A2, lead Mark. Main topic
  `a2.word-choice`; support none. Depends on LE-695.
- [ ] `Sonnet / Sol` `Medium` **LE-697 - S5.4: A coat is returned, but its pocket is not empty.** A2, lead Mark. Main
  topic `a2.return-item`; support `a1.shop-size`. Depends on LE-696.
- [ ] `Sonnet / Sol` `Medium` **LE-698 - S5.5: A parcel sent to the learner years ago.** A2, lead Mark. Main topic
  `a2.delivery-update`; support none. Depends on LE-697.
- [ ] `Sonnet / Sol` `Medium` **LE-699 - S5.6: The last stall asks for an exact description.** A2, lead Mark. Main topic
  `a2.word-use`; support none. Depends on LE-698.
- [ ] `Sonnet / Sol` `Medium` **LE-700 - S3.1: A routine status check gets an extra answer.** A2-B1, lead Zoya. Main
  topic `a2.progress-update`; support `a1.workplace`.
- [ ] `Sonnet / Sol` `Medium` **LE-701 - S3.2: The voice is unclear and must be asked again.** A2-B1, lead Zoya. Main
  topic `a2.conversation`; support `a2.ask-to-repeat`. Depends on LE-700.
- [ ] `Sonnet / Sol` `Medium` **LE-702 - S3.3: A call to the only person who remembers the ship.** A2-B1, lead Zoya.
  Main topic `a2.forms-and-changes`; support `a2.phone-calls`. Depends on LE-701.
- [ ] `Sonnet / Sol` `Medium` **LE-703 - S3.4: The shift reports what is done and what is not.** A2-B1, lead Zoya. Main
  topic `b1.daily-standup`; support none. Depends on LE-702.
- [ ] `Sonnet / Sol` `Medium` **LE-704 - S3.5: The ship has air until midnight, by its own clock.** A2-B1, lead Zoya.
  Main topic `b1.word-deadlines`; support `b1.negotiate-deadline`. Depends on LE-703.
- [ ] `Sonnet / Sol` `Medium` **LE-705 - S3.6: The learner passes on the last message.** A2-B1, lead Zoya. Main topic
  `b1.reported-update`; support `b1.messages`, `a1.work-messages`. Depends on LE-704.
- [ ] `Sonnet / Sol` `Medium` **LE-706 - S7.1: The phone is checked and works perfectly.** B1, lead Rin. Main topic
  `b1.troubleshooting`; support `a2.technical-help`.
- [ ] `Sonnet / Sol` `Medium` **LE-707 - S7.2: A video call shows the room a week later.** B1, lead Rin. Main topic
  `b1.video-support`; support `a2.video-calls`. Depends on LE-706.
- [ ] `Sonnet / Sol` `Medium` **LE-708 - S7.3: If the learner does nothing, the message comes true.** B1, lead Rin. Main
  topic `b1.conditions`; support none. Depends on LE-707.
- [ ] `Sonnet / Sol` `Medium` **LE-709 - S7.4: A meeting is called off before it is set up.** B1, lead Rin. Main topic
  `b1.phrasal-arrangements`; support `a2.reschedule-meeting`. Depends on LE-708.
- [ ] `Sonnet / Sol` `Medium` **LE-710 - S7.5: The sender explains the reason.** B1, lead Rin. Main topic
  `b1.explain-reasons`; support none. Depends on LE-709.
- [ ] `Sonnet / Sol` `Medium` **LE-711 - S7.6: A way to answer last Tuesday.** B1, lead Rin. Main topic
  `b1.propose-solutions`; support none. Depends on LE-710.
- [ ] `Sonnet / Sol` `Medium` **LE-712 - S8.1: An invitation to a premiere that never took place.** B1, lead Kai. Main
  topic `b1.meet-new-people`; support `a2.invitations`.
- [ ] `Sonnet / Sol` `Medium` **LE-713 - S8.2: What the studio used to be.** B1, lead Kai. Main topic `b1.used-to`;
  support none. Depends on LE-712.
- [ ] `Sonnet / Sol` `Medium` **LE-714 - S8.3: The crew tell what they have seen.** B1, lead Kai. Main topic
  `b1.share-experience`; support `a2.experience`. Depends on LE-713.
- [ ] `Sonnet / Sol` `Medium` **LE-715 - S8.4: Two versions of the same scene.** B1, lead Kai. Main topic
  `b1.share-opinion`; support none. Depends on LE-714.
- [ ] `Sonnet / Sol` `Medium` **LE-716 - S8.5: The actors do not agree on the ending.** B1, lead Kai. Main topic
  `b1.disagree-politely`; support none. Depends on LE-715.
- [ ] `Sonnet / Sol` `Medium` **LE-717 - S8.6: The learner defends the last scene.** B1, lead Kai. Main topic
  `b1.support-a-point`; support none. Depends on LE-716.
- [ ] `Sonnet / Sol` `Medium` **LE-718 - S9.1: Two reports, one date, both signed by the learner.** B2, lead Nora. Main
  topic `b2.evidence`; support `b2.word-evidence`.
- [ ] `Sonnet / Sol` `Medium` **LE-719 - S9.2: Witnesses are quoted, but not word for word.** B2, lead Nora. Main topic
  `b2.reporting`; support none. Depends on LE-718.
- [ ] `Sonnet / Sol` `Medium` **LE-720 - S9.3: Every report rests on one assumption.** B2, lead Nora. Main topic
  `b2.everyday-words`; support none. Depends on LE-719.
- [ ] `Sonnet / Sol` `Medium` **LE-721 - S9.4: What would have happened if the door had been locked.** B2, lead Nora.
  Main topic `b2.hypotheses`; support none. Depends on LE-720.
- [ ] `Sonnet / Sol` `Medium` **LE-722 - S9.5: The museum defends the wrong version.** B2, lead Nora. Main topic
  `b2.disagree-with-evidence`; support `b2.everyday-expressions`. Depends on LE-721.
- [ ] `Sonnet / Sol` `Medium` **LE-723 - S9.6: The learner signs a third report.** B2, lead Nora. Main topic
  `b2.decisions`; support `b2.idioms`. Depends on LE-722.

## P2 — New everyday topics at B1 and B2 (29 December 2026)

Work is 22 of 37 B1 topics and 17 of 28 B2 topics; B1 has no health topic and B2 has no home, health, travel, food,
people or leisure topic. These 26 topics bring work to about 43% at both levels (LE-199) and
carry grammar that no rule card teaches today, found by a search over all 145 rules. LE-255 confirms or changes the
grammar of each card before it is written.

Every topic: a rule card with a model, examples and a common mistake, `canDo`, `descriptors`, `modelPhrase`, theme, one
shared plot, two situational replies, at least five formats, one matching card, one reading text, one open response and
typed recall of every target in a second context. A
size of 30-50 exercises is a guide, not a goal. Avoid vocabulary already taught elsewhere, or contrast it by sense.
Register the topic in `Tools/ContentThemes.py`, `Tools/LessonPlan.py` and the season plan as a plain topic. All of them
wait for the map.

- [ ] `Sonnet / Sol` `Medium` **LE-724 - New topic `b1.specialist-visit`: Describe symptoms and understand a treatment
  plan.** Theme `health`. Grammar: must, have to, don't have to and mustn't. Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-725 - New topic `b1.healthy-habits`: Talk about changing a habit.** Theme `health`.
  Grammar: verbs with an infinitive or -ing: stop smoking, stop to rest, try. Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-726 - New topic `b1.moving-house`: Plan a move with friends and a van.** Theme
  `home`. Grammar: causative: have something moved, get something done. Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-727 - New topic `b1.rental-agreement`: Read and question a rental agreement.** Theme
  `home`. Grammar: present passive in rules: pets are not allowed. Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-728 - New topic `b1.noisy-neighbours`: Settle a problem with a neighbour.** Theme
  `home`. Grammar: indirect questions and polite requests. Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-729 - New topic `b1.missed-connection`: Explain a missed connection and get a new
  one.** Theme `travel`. Grammar: Past Perfect: the train had left. Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-730 - New topic `b1.hotel-problem`: Report a problem in a hotel room.** Theme
  `travel`. Grammar: too, enough, so and such. Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-731 - New topic `b1.city-tour`: Recommend places to a visitor.** Theme `travel`.
  Grammar: relative clauses with who, which, that and where. Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-732 - New topic `b1.film-and-book`: Recommend a film or a book without spoilers.**
  Theme `leisure`. Grammar: -ed and -ing adjectives, so and such. Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-733 - New topic `b1.trip-with-friends`: Agree on a trip when everybody wants
  something else.** Theme `leisure`. Grammar: question tags: you like hiking, don't you?. Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-734 - New topic `b1.new-hobby`: Start a class as an adult.** Theme `leisure`.
  Grammar: present habits: usually, hardly ever, be used to. Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-735 - New topic `b1.restaurant-problem`: Solve a mistake in an order or a bill.**
  Theme `food`. Grammar: quantifiers: a few, a little, hardly any, too many. Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-736 - New topic `b1.cook-together`: Follow and explain a recipe.** Theme `food`.
  Grammar: sequence and purpose: once, until, so that, in order to. Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-737 - New topic `b1.advice-to-friend`: Give advice about an everyday decision.**
  Theme `people`. Grammar: had better, could, I would ... if I were you. Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-738 - New topic `b2.treatment-options`: Compare treatment options and ask about
  risks.** Theme `health`. Grammar: modals of deduction: must, might and can't have. Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-739 - New topic `b2.renovation-contract`: Agree on a renovation and its delays.**
  Theme `home`. Grammar: Future Perfect and future continuous: will have finished. Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-740 - New topic `b2.energy-at-home`: Decide how to cut energy use at home.** Theme
  `home`. Grammar: the more ..., the more ...; double comparatives. Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-741 - New topic `b2.travel-claim`: Claim compensation for a cancelled trip.** Theme
  `travel`. Grammar: perfect passive: should have been informed. Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-742 - New topic `b2.responsible-travel`: Discuss crowded places and visitor limits.**
  Theme `travel`. Grammar: concession: despite, even though, however much. Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-743 - New topic `b2.review-and-critique`: Write a balanced review of a performance.**
  Theme `leisure`. Grammar: participle clauses: set in a small town, the film .... Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-744 - New topic `b2.volunteering`: Organise a volunteer day.** Theme `leisure`.
  Grammar: verb patterns with an object: encourage somebody to, prevent somebody from. Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-745 - New topic `b2.neighbourhood-transport`: Argue for a change in local
  transport.** Theme `city`. Grammar: cleft sentences: what we need is .... Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-746 - New topic `b2.food-waste`: Explain how a kitchen reduces waste.** Theme `food`.
  Grammar: articles with general and specific nouns. Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-747 - New topic `b2.misunderstanding`: Clear up a misunderstanding between friends.**
  Theme `people`. Grammar: wish and if only about the present and the past. Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-748 - New topic `b2.family-decision`: Reach a family decision with different
  interests.** Theme `people`. Grammar: mixed conditionals. Depends on LE-255.
- [ ] `Sonnet / Sol` `Medium` **LE-749 - New topic `b2.privacy-settings`: Explain privacy settings to a relative.**
  Theme `tech`. Grammar: reporting verbs: warn, advise, recommend, insist. Depends on LE-255.

## P2 — Review topics (29 December 2026)

Each card is one review topic after the listed block of topics (LE-262). It mixes targets of the block in new
situations, teaches nothing for the first time and uses new `contextId` values, so a correct typed answer can count as
transfer. Written in route order; LE-262 sets the format and the place in the route.

- [ ] `Sonnet / Sol` `Medium` **LE-750 - Review topic `a1.review-1`.** After 7 topics, `a1.introductions` to
  `a1.bus-vocabulary`. At least one card per topic, 16-24 cards, at most three with the same instruction in a row, one
  reading text and one closing dialogue. Depends on LE-262.
- [ ] `Sonnet / Sol` `Medium` **LE-751 - Review topic `a1.review-2`.** After 7 topics, `a1.public-transport-actions` to
  `a1.health-basics`. At least one card per topic, 16-24 cards, at most three with the same instruction in a row, one
  reading text and one closing dialogue. Depends on LE-262.
- [ ] `Sonnet / Sol` `Medium` **LE-752 - Review topic `a1.review-3`.** After 8 topics, `a1.meet-up` to
  `a1.home-essentials`. At least one card per topic, 16-24 cards, at most three with the same instruction in a row, one
  reading text and one closing dialogue. Depends on LE-262.
- [ ] `Sonnet / Sol` `Medium` **LE-753 - Review topic `a1.review-4`.** After 7 topics, `a1.ordering-food` to
  `a1.rainy-walk`. At least one card per topic, 16-24 cards, at most three with the same instruction in a row, one
  reading text and one closing dialogue. Depends on LE-262.
- [ ] `Sonnet / Sol` `Medium` **LE-754 - Review topic `a2.review-1`.** After 8 topics, `a2.past` to `a2.conversation`.
  At least one card per topic, 16-24 cards, at most three with the same instruction in a row, one reading text and one
  closing dialogue. Depends on LE-262.
- [ ] `Sonnet / Sol` `Medium` **LE-755 - Review topic `a2.review-2`.** After 7 topics, `a2.ask-to-repeat` to
  `a2.word-choice`. At least one card per topic, 16-24 cards, at most three with the same instruction in a row, one
  reading text and one closing dialogue. Depends on LE-262.
- [ ] `Sonnet / Sol` `Medium` **LE-756 - Review topic `a2.review-3`.** After 8 topics, `a2.choosing-flat` to
  `a2.delays-luggage`. At least one card per topic, 16-24 cards, at most three with the same instruction in a row, one
  reading text and one closing dialogue. Depends on LE-262.
- [ ] `Sonnet / Sol` `Medium` **LE-757 - Review topic `a2.review-4`.** After 7 topics, `a2.technical-help` to
  `a2.health-advice`. At least one card per topic, 16-24 cards, at most three with the same instruction in a row, one
  reading text and one closing dialogue. Depends on LE-262.
- [ ] `Sonnet / Sol` `Medium` **LE-758 - Review topic `a2.review-5`.** After 8 topics, `a2.service-desk` to
  `a2.neighbourhood-picnic`. At least one card per topic, 16-24 cards, at most three with the same instruction in a row,
  one reading text and one closing dialogue. Depends on LE-262.
- [ ] `Sonnet / Sol` `Medium` **LE-759 - Review topic `b1.review-1`.** After 7 topics, `b1.duration` to
  `b1.word-deadlines`. At least one card per topic, 16-24 cards, at most three with the same instruction in a row, one
  reading text and one closing dialogue. Depends on LE-262.
- [ ] `Sonnet / Sol` `Medium` **LE-760 - Review topic `b1.review-2`.** After 8 topics, `b1.phrasal-arrangements` to
  `b1.clarify-requirements`. At least one card per topic, 16-24 cards, at most three with the same instruction in a row,
  one reading text and one closing dialogue. Depends on LE-262.
- [ ] `Sonnet / Sol` `Medium` **LE-761 - Review topic `b1.review-3`.** After 7 topics, `b1.propose-solutions` to
  `b1.meet-new-people`. At least one card per topic, 16-24 cards, at most three with the same instruction in a row, one
  reading text and one closing dialogue. Depends on LE-262.
- [ ] `Sonnet / Sol` `Medium` **LE-762 - Review topic `b1.review-4`.** After 8 topics, `b1.return-refund` to
  `b1.support-a-point`. At least one card per topic, 16-24 cards, at most three with the same instruction in a row, one
  reading text and one closing dialogue. Depends on LE-262.
- [ ] `Sonnet / Sol` `Medium` **LE-763 - Review topic `b1.review-5`.** After 7 topics, `b1.express-concerns` to
  `b1.meeting-summary`. At least one card per topic, 16-24 cards, at most three with the same instruction in a row, one
  reading text and one closing dialogue. Depends on LE-262.
- [ ] `Sonnet / Sol` `Medium` **LE-764 - Review topic `b2.review-1`.** After 7 topics, `b2.hypotheses` to
  `b2.phrasal-followup`. At least one card per topic, 16-24 cards, at most three with the same instruction in a row, one
  reading text and one closing dialogue. Depends on LE-262.
- [ ] `Sonnet / Sol` `Medium` **LE-765 - Review topic `b2.review-2`.** After 7 topics, `b2.project-risk` to
  `b2.everyday-words`. At least one card per topic, 16-24 cards, at most three with the same instruction in a row, one
  reading text and one closing dialogue. Depends on LE-262.
- [ ] `Sonnet / Sol` `Medium` **LE-766 - Review topic `b2.review-3`.** After 7 topics, `b2.everyday-expressions` to
  `b2.summarize-discussion`. At least one card per topic, 16-24 cards, at most three with the same instruction in a row,
  one reading text and one closing dialogue. Depends on LE-262.
- [ ] `Sonnet / Sol` `Medium` **LE-767 - Review topic `b2.review-4`.** After 7 topics, `b2.weigh-trade-offs` to
  `b2.lunch-space`. At least one card per topic, 16-24 cards, at most three with the same instruction in a row, one
  reading text and one closing dialogue. Depends on LE-262.

## P2 — Missions, reading and stories (29 December 2026)

- [ ] `Sonnet / Sol` `Medium` **LE-768 - Mission, home, A2: Ask a neighbour to accept a parcel.** Explain when it comes
  and thank them. Five or six nodes in `MissionContent.json`, at least two choices with different replies, a transfer
  lesson, Russian goal and role, authored alternatives and an unknown-answer path. Done when the mission validator
  passes.
- [ ] `Sonnet / Sol` `Medium` **LE-769 - Mission, home, B2: Agree on shared repairs in the building.** Cost, order of
  work and who calls the contractor. Five or six nodes in `MissionContent.json`, at least two choices with different
  replies, a transfer lesson, Russian goal and role, authored alternatives and an unknown-answer path. Done when the
  mission validator passes.
- [ ] `Sonnet / Sol` `Medium` **LE-770 - Mission, travel, A2: Buy the right ticket at a closed ticket office.** The
  machine fails and a passer-by helps. Five or six nodes in `MissionContent.json`, at least two choices with different
  replies, a transfer lesson, Russian goal and role, authored alternatives and an unknown-answer path. Done when the
  mission validator passes.
- [ ] `Sonnet / Sol` `Medium` **LE-771 - Mission, travel, B1: Find another way home after the last train.** Compare a
  night bus, a taxi and a room. Five or six nodes in `MissionContent.json`, at least two choices with different replies,
  a transfer lesson, Russian goal and role, authored alternatives and an unknown-answer path. Done when the mission
  validator passes.
- [ ] `Sonnet / Sol` `Medium` **LE-772 - Mission, travel, B2: Rebook a cancelled flight at the desk.** The first offer
  does not fit; ask for the reason and an alternative. Five or six nodes in `MissionContent.json`, at least two choices
  with different replies, a transfer lesson, Russian goal and role, authored alternatives and an unknown-answer path.
  Done when the mission validator passes.
- [ ] `Sonnet / Sol` `Medium` **LE-773 - Mission, health, A2: Ask a pharmacist for something for a cold.** Describe the
  symptom and understand how often to take it; no dosage advice. Five or six nodes in `MissionContent.json`, at least
  two choices with different replies, a transfer lesson, Russian goal and role, authored alternatives and an
  unknown-answer path. Done when the mission validator passes.
- [ ] `Sonnet / Sol` `Medium` **LE-774 - Mission, health, B1: Join a gym without a long contract.** Ask about conditions
  and leave politely. Five or six nodes in `MissionContent.json`, at least two choices with different replies, a
  transfer lesson, Russian goal and role, authored alternatives and an unknown-answer path. Done when the mission
  validator passes.
- [ ] `Sonnet / Sol` `Medium` **LE-775 - Mission, health, B2: Prepare questions before a planned treatment.** Compare
  two options and ask what happens next; no medical advice. Five or six nodes in `MissionContent.json`, at least two
  choices with different replies, a transfer lesson, Russian goal and role, authored alternatives and an unknown-answer
  path. Done when the mission validator passes.
- [ ] `Sonnet / Sol` `Medium` **LE-776 - Mission, services, A2: Pick up a parcel without the notice.** Prove who you are
  without giving document numbers. Five or six nodes in `MissionContent.json`, at least two choices with different
  replies, a transfer lesson, Russian goal and role, authored alternatives and an unknown-answer path. Done when the
  mission validator passes.
- [ ] `Sonnet / Sol` `Medium` **LE-777 - Mission, services, B2: Dispute an unexpected charge.** State facts, react to a
  refusal and agree on a written reply. Five or six nodes in `MissionContent.json`, at least two choices with different
  replies, a transfer lesson, Russian goal and role, authored alternatives and an unknown-answer path. Done when the
  mission validator passes.
- [ ] `Sonnet / Sol` `Medium` **LE-778 - Mission, leisure, A2: Join a board game evening late.** Apologise, ask the
  rules and choose a side. Five or six nodes in `MissionContent.json`, at least two choices with different replies, a
  transfer lesson, Russian goal and role, authored alternatives and an unknown-answer path. Done when the mission
  validator passes.
- [ ] `Sonnet / Sol` `Medium` **LE-779 - Mission, leisure, B2: Plan a farewell party with a tight budget.** Defend one
  idea and give up another. Five or six nodes in `MissionContent.json`, at least two choices with different replies, a
  transfer lesson, Russian goal and role, authored alternatives and an unknown-answer path. Done when the mission
  validator passes.
- [ ] `Sonnet / Sol` `Medium` **LE-780 - B1 reading: three messages.** About a landlord, a course office and a friend.
  120-170 words each (today no B1 reading item reaches 80 words), with one gist, one detail and one inference question,
  each answer provable from the text. Original texts only. Place them in the topics whose vocabulary they reuse.
- [ ] `Sonnet / Sol` `Medium` **LE-781 - B1 reading: three instructions.** About a washing machine, a parcel locker and
  a first-aid course. 120-170 words each (today no B1 reading item reaches 80 words), with one gist, one detail and one
  inference question, each answer provable from the text. Original texts only. Place them in the topics whose vocabulary
  they reuse.
- [ ] `Sonnet / Sol` `Medium` **LE-782 - B1 reading: three articles.** About sleep, second-hand furniture and a city
  garden. 120-170 words each (today no B1 reading item reaches 80 words), with one gist, one detail and one inference
  question, each answer provable from the text. Original texts only. Place them in the topics whose vocabulary they
  reuse.
- [ ] `Sonnet / Sol` `Medium` **LE-783 - B1 reading: three announcements and reviews.** About a road closure, a museum
  and a guest house. 120-170 words each (today no B1 reading item reaches 80 words), with one gist, one detail and one
  inference question, each answer provable from the text. Original texts only. Place them in the topics whose vocabulary
  they reuse.
- [ ] `Sonnet / Sol` `Medium` **LE-784 - B2 reading: three messages.** About a claim reply, a residents' notice and a
  project hand-over. 160-220 words each (today no B2 reading item reaches 80 words), with one gist, one detail and one
  inference question, each answer provable from the text. Original texts only. Place them in the topics whose vocabulary
  they reuse.
- [ ] `Sonnet / Sol` `Medium` **LE-785 - B2 reading: three instructions.** About a data backup, a tenancy check-out and
  an event plan. 160-220 words each (today no B2 reading item reaches 80 words), with one gist, one detail and one
  inference question, each answer provable from the text. Original texts only. Place them in the topics whose vocabulary
  they reuse.
- [ ] `Sonnet / Sol` `Medium` **LE-786 - B2 reading: three articles.** About remote work, repair cafes and food labels.
  160-220 words each (today no B2 reading item reaches 80 words), with one gist, one detail and one inference question,
  each answer provable from the text. Original texts only. Place them in the topics whose vocabulary they reuse.
- [ ] `Sonnet / Sol` `Medium` **LE-787 - B2 reading: three opinion pairs.** About two views on street noise, tourist
  limits and paper books. 160-220 words each (today no B2 reading item reaches 80 words), with one gist, one detail and
  one inference question, each answer provable from the text. Original texts only. Place them in the topics whose
  vocabulary they reuse.
- [ ] `Opus / Astra` `Medium` **LE-788 - Let a story choice matter.** Story episodes hold 21-49 words and one choice per
  story that changes nothing. Decide in the GDD how a choice changes a later episode, how two comprehension questions
  work without giving mastery, and how the reader position is restored. Extend `StoryContent.json`, `StoryReader` and
  the validator with fixtures. Keep existing story and episode IDs.
- [ ] `Sonnet / Sol` `Medium` **LE-789 - Deepen the story s05 "The wrong door".** A1: raise every episode to 60-120
  words, make its choice change a later episode, add two comprehension questions and glosses for new words, and reuse
  vocabulary of the level. Depends on LE-788.
- [ ] `Sonnet / Sol` `Medium` **LE-790 - Deepen the story s06 "Saturday at the market".** A1: raise every episode to
  60-120 words, make its choice change a later episode, add two comprehension questions and glosses for new words, and
  reuse vocabulary of the level. Depends on LE-788.
- [ ] `Sonnet / Sol` `Medium` **LE-791 - Deepen the story s07 "The cake box".** A2: raise every episode to 100-180
  words, make its choice change a later episode, add two comprehension questions and glosses for new words, and reuse
  vocabulary of the level. Depends on LE-788.
- [ ] `Sonnet / Sol` `Medium` **LE-792 - Deepen the story s08 "Ten minutes a day".** A2: raise every episode to 100-180
  words, make its choice change a later episode, add two comprehension questions and glosses for new words, and reuse
  vocabulary of the level. Depends on LE-788.
- [ ] `Sonnet / Sol` `Medium` **LE-793 - Deepen the story s01 "The missing parcel".** B1: raise every episode to 100-200
  words, make its choice change a later episode, add two comprehension questions and glosses for new words, and reuse
  vocabulary of the level. Depends on LE-788.
- [ ] `Sonnet / Sol` `Medium` **LE-794 - Deepen the story s02 "The file in the shared folder".** B1: raise every episode
  to 100-200 words, make its choice change a later episode, add two comprehension questions and glosses for new words,
  and reuse vocabulary of the level. Depends on LE-788.
- [ ] `Sonnet / Sol` `Medium` **LE-795 - Deepen the story s03 "The long way home".** B1: raise every episode to 100-200
  words, make its choice change a later episode, add two comprehension questions and glosses for new words, and reuse
  vocabulary of the level. Depends on LE-788.
- [ ] `Sonnet / Sol` `Medium` **LE-796 - Deepen the story s04 "A quick dinner".** B1: raise every episode to 100-200
  words, make its choice change a later episode, add two comprehension questions and glosses for new words, and reuse
  vocabulary of the level. Depends on LE-788.
- [ ] `Sonnet / Sol` `Medium` **LE-797 - Deepen the story s09 "The ghost meeting".** B2: raise every episode to 150-260
  words, make its choice change a later episode, add two comprehension questions and glosses for new words, and reuse
  vocabulary of the level. Depends on LE-788.
- [ ] `Sonnet / Sol` `Medium` **LE-798 - Deepen the story s10 "The compost question".** B2: raise every episode to
  150-260 words, make its choice change a later episode, add two comprehension questions and glosses for new words, and
  reuse vocabulary of the level. Depends on LE-788.
- [ ] `Sonnet / Sol` `Low` **LE-799 - Deepen the story s11 "When the machine sulks".** C1: raise every episode to
  150-260 words, make its choice change a later episode, add two comprehension questions and glosses for new words, and
  reuse vocabulary of the level. Depends on LE-788.
- [ ] `Sonnet / Sol` `Low` **LE-800 - Deepen the story s12 "The quiet carriage".** C1: raise every episode to 150-260
  words, make its choice change a later episode, add two comprehension questions and glosses for new words, and reuse
  vocabulary of the level. Depends on LE-788.

## P2 — Code, interface and release (29 December 2026)

Found by reading code and settings; reproduce a defect before fixing it.

- [ ] `Sonnet / Sol` `High` **LE-801 - Set the company name before the first release.**
  `ProjectSettings/ProjectSettings.asset` still has `companyName: DefaultCompany`. On Windows it is part of the save
  folder, so a change after release would hide every save. Decision: use the publisher name of `Store/play-console.md`;
  the package ID and product name stay. Done when a fresh start writes to the new folder and `VALIDATION.md` says that
  older development saves are not moved.
- [ ] `Sonnet / Sol` `High` **LE-802 - Give the Android build its own splash and icon set.** `androidSplashScreen` is
  empty and the icon depends on LE-247. Add the splash image, adaptive foreground and background and a coloured
  notification icon from the brand of LE-247, and check them in an emulator-free build report. Depends on LE-247.
- [ ] `Sonnet / Sol` `Medium` **LE-803 - Test the adventure save repository.** `AdventureProgressRepository` is the only
  progress repository without a test. Cover the first load, save and reload, a damaged file, an unsupported version and
  blocked writes, in the shape of `StoryProgressRepositoryTests`.
- [ ] `Sonnet / Sol` `Medium` **LE-804 - Test skill session plan validation.** No test names `SkillSessionPlan` or
  `SkillSessionStep`. Cover refused arguments, copies that do not share state and an empty plan.
- [ ] `Sonnet / Sol` `Medium` **LE-805 - Test the adventure graph definitions.** `AdventureNode`, `AdventureChoice` and
  `AdventureEpisode` hold the branch rules of nine planned seasons. Cover an unknown target, a node without an exit, a
  duplicate ID and a speaker outside the list before the seasons are written.
- [ ] `Sonnet / Sol` `Medium` **LE-806 - Put the number and Enter keys in one place.** `AdventurePresenter` and
  `EverydayView` each map Alpha1-4 and Keypad1-4 and handle Enter themselves. Move the mapping to one UI helper and use
  it in both and in the picture, host quiz and story choices, so every choice answers to its number. Update
  `05_UX_UI.md`.
- [ ] `Opus / Astra` `Medium` **LE-807 - Split the style sheet by screen.** `Everyday.uss` has 5,930 lines and is edited
  by nearly every UI task. After the tokens of LE-245, split it into tokens, shared controls, one file per screen and
  one per design style, loaded in a fixed order. Done when captures of every screen in all five styles are identical
  before and after. Depends on LE-245.
- [ ] `Opus / Astra` `Medium` **LE-808 - Split the screen document into authored parts.** `Everyday.uxml` has 2,194
  lines and about 970 named controls for eleven screens. Decide whether `ui:Instance` of one UXML per screen keeps UI
  Builder editing, names and the rule against runtime tree construction; if so, move one screen as a pilot and then the
  rest. Done when all control queries still pass their boot check.
- [ ] `Sonnet / Sol` `Medium` **LE-809 - Show a missing control at build time.** A renamed control in UXML breaks a
  presenter only at run time. Extend `validate_ui_names` to compare every `Q<T>("name")` with the control type in UXML,
  including `RuleCard`, `Fox` and the row files. Done when a wrong name and a wrong type each fail with the file and the
  line.
- [ ] `Sonnet / Sol` `Medium` **LE-810 - Read keyboard help in the app.** Enter, Esc, 1-4 and Tab work, but nothing in
  the app says so. Add a short section to Settings on desktop only; the strings live in the interface table. Done when
  it is hidden on touch and reachable by keyboard.
- [ ] `Sonnet / Sol` `Medium` **LE-811 - Repeat the mistakes of the last session.** Proposal. The result shows topics
  but offers no direct way to practise only what went wrong. Add one optional action that builds a finite plan from
  today's wrong and assisted cards; repairs already done are not repeated and early practice does not move the review
  stage. Update the GDD first.
- [ ] `Sonnet / Sol` `Medium` **LE-812 - See why a review is due.** Proposal. A due card shows no reason. Add one line
  in the lesson ("You last recalled this 7 days ago") from the stored interval, without blame or a count of missed days.
- [ ] `Sonnet / Sol` `Medium` **LE-813 - Search inside My Words by topic and state.** Proposal. Add filters for new,
  familiar and due words with a clear empty state; search and filters combine, and nothing is deleted. Fits 600x720 and
  keyboard focus.
- [ ] `Sonnet / Sol` `Medium` **LE-814 - Separate volumes for sounds.** Settings has one switch for sounds. Add a volume
  for effects and one for the system voice where the platform allows it; the switch stays. Values are saved and applied
  at once. Add colour and focus states like the other controls.
- [ ] `Sonnet / Sol` `Medium` **LE-815 - Slow playback of a word.** Proposal. Pressing the speak button a second time
  reads the term slower, if the platform voice has a rate. Windows and Android adapters behave the same and no evidence
  is created.
- [ ] `Sonnet / Sol` `Medium` **LE-816 - Save after a phone call.** Add a PlayMode test that pauses and resumes the
  application during a typed answer, a word-block answer, a mission node and an adventure node, and checks that the
  checkpoint and the unsent text are kept or clearly lost as the UX document says.
- [ ] `Sonnet / Sol` `Medium` **LE-817 - Handle a full disk.** `SaveError` offers a retry, but no test covers a storage
  that fails several times and then recovers on every screen that saves. Cover lesson, mission, story, adventure,
  settings and My Words; an answer is never recorded twice.
- [ ] `Sonnet / Sol` `Medium` **LE-818 - Check the clock moved back.** Reviews, weekly progress, ads and the light
  return use UTC time. Cover a device clock that moves back by a day and by a year: no review disappears, no negative
  interval is shown and no ad limit is bypassed.
- [ ] `Sonnet / Sol` `Medium` **LE-819 - Measure a long profile.** Build a fixture with all 5,794 exercises answered and
  two years of activity. Measure load, save, the Today plan, Progress and the dictionary against the budget of LE-250
  and record the numbers.
- [ ] `Sonnet / Sol` `Medium` **LE-820 - Check contrast by script.** The 4.5:1 rule covers ten themes and five styles,
  so 50 combinations. Compute it from the USS variables in a tool and fail with theme, style and pair. Depends on
  LE-245.
- [ ] `Sonnet / Sol` `Medium` **LE-821 - Find clipped controls by script.** Extend the responsive tests to walk every
  screen at 1280x720, 960x540 and 600x720 with 100% and 130% text and report controls outside their parent or with cut
  text, with an allowlist for scrolling content.
- [ ] `Sonnet / Sol` `Medium` **LE-822 - Generate the inventory numbers.** Counts of units, exercises, strings and
  stories are typed by hand in `TASKS.md`, `07_ROADMAP.md` and the language cards and went stale within a week. Print
  them from one tool and check the documents in `Tools/Validate-Content.py`.
- [ ] `Sonnet / Sol` `Medium` **LE-823 - Write the release checklist.** One section in `Store/play-console.md` with the
  order of version code, content gate, tests, bundle, manifest check, captures and texts, and what blocks a release.
  Commands only; publishing stays with LE-216.
- [ ] `Sonnet / Sol` `Medium` **LE-824 - Prepare an update without losing progress.** No migration exists before the
  first release. Before the second one, freeze sample saves of every slot from release 1.0 as fixtures and test that a
  newer build reads them; removed content IDs are kept as history. Do this right after the release build is final.
- [ ] `Sonnet / Sol` `Low` **LE-825 - Write C1 as a real preview.** If LE-203 keeps C1 as a preview, give each of its
  six topics (4-5 exercises today) a rule card, one situational reply, one reading text and one open response. Depends
  on LE-203.

## P3 — Cleanup

- [x] `Junie Lite / Luna` **LE-209 - Remove dead code.** Files:
  `Assets/_Project/Runtime/UI/Presenters/MissionPresenter.cs` and
  `Assets/_Project/Tests/EditMode/LearningTests.cs` with its `.meta`. Run
  `git grep -n "ExitMission\b" -- Assets/_Project`; if the only
  match is the `private async void ExitMission()` definition, delete that method and keep `ExitMissionAsync`. Delete the
  empty
  `LearningTests.cs` and its `.meta` with Unity closed. Done when the search finds nothing, `git diff` touches only
  these files and
  Unity compiles.
- [ ] `Sonnet / Sol` `Low` **LE-210 - Remove unused localization keys** and add a missing/unused key check.
- [ ] `Sonnet / Sol` `Low` **LE-212 - Clean test save directories** through one shared fixture.
- [ ] `Sonnet / Sol` `Low` **LE-213 - Bound personal-vocabulary import backups.**
- [ ] `Sonnet / Sol` `Low` **LE-214 - Log damaged story progress** like the other repositories.
- [ ] `Owner` `Critical` **LE-216 - Publish on Google Play**: upload keystore, release bundle, device check, privacy
  policy URL and Play
  Console forms (`Store/play-console.md`). The device check includes Android Back, also before the first tap (LE-239).

## P2 — Tasks for Junie Lite (23 December 2026)

Each finding was counted by script: the unit has no `canDo`, a hint repeats the answer, or no test calls the method.
Take one at a time, top down.

### Steps for unit tasks

1. Edit only the named file in `Content/Units`. Keep ids, answers, order and formatting.
2. `canDo`: a Russian phrase that starts with an infinitive, then a colon and an English example from that lesson. At
   most 110 characters, one string per
   `lesson` number in order. Sample: `Content/Units/a0.coffee.json`. Put the field after `status`.
3. `hint`: name the rule, the first word or the meaning, never the whole answer. If the answer cannot be avoided, leave
   the hint and say why.
4. Wrong `options` stay clearly wrong in meaning or grammar; never make a second correct answer.
5. Run `python Tools/Build-Content.py` (it updates `Curriculum.json`), then `python Tools/Validate-Content.py` and
   `python Tools/Build-Content.py --check`.
   All pass, and `git diff --stat` adds only the unit and `Curriculum.json`.

### Steps for test tasks

1. Open the file under "Code" and read the condition. Do not change product code.
2. Open the file under "Tests" inside `Assets/_Project/Tests/EditMode`. For a new file copy `using`,
   `namespace LearnEnglish.Tests` and the class shape from
   `Learning/LearningPolicyTests.cs` and put it in the folder that matches the code.
3. For each refusal write `Assert.Throws<Exception>(() => ...)`: one argument breaks the condition, the others are
   valid. Skip and name a refusal that is
   already covered or cannot be reached.
4. For a method no test calls, cover the usual result and the boundary. If the code looks wrong, stop and describe it.
5. Check: `unity command asset refresh --wait --project-path .`, then
   `unity command test run --mode editor --filter TEST_CLASS --project-path .`. Unity creates
   the `.meta`. If Unity is closed, follow the general rule.

### List

- [ ] `Opus / Astra` `Medium` **JL-013 — `a1.health-basics`: can-do statements, hints that give the answer.**
  File: `Content/Units/a1.health-basics.json` — “Самочувствие и помощь”, 5 lessons.
  Add `canDo` with exactly 5 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `a1.health-basics.18`.
  Escalated from `Junie Lite / Luna` to `Sonnet / Sol` after two verifier-command errors, then to `Opus / Astra` after
  two more targeted checks: the first Python audit did not parse because of PowerShell quoting; the second raised
  `AssertionError` without identifying the failed predicate. Source edits were reverted; establish a reliable targeted
  check before editing the unit.
- [ ] `Opus / Astra` `Medium` **JL-022 — `a1.room-viewing`: can-do statements.**
  File: `Content/Units/a1.room-viewing.json` — “Осмотр квартиры”, 6 lessons.
  Add `canDo` with exactly 6 strings, one per lesson.
  Escalated from `Junie Lite / Luna` to `Sonnet / Sol` after two unsuccessful targeted-check attempts, then to
  `Opus / Astra` after repeated audit failures: PowerShell mangled the first command and follow-up assertions used
  examples that did not exactly match the source punctuation. No source edits were made; reliable evidence for lesson
  mapping, infinitive starts and the 110-character limit is still required.
- [ ] `Opus / Astra` `Medium` **JL-026 — `a1.weather-clothes`: can-do statements.**
  File: `Content/Units/a1.weather-clothes.json` — “Погода, одежда и цвета”, 5 lessons.
  Add `canDo` with exactly 5 strings, one per lesson.
  Escalated from `Junie Lite / Luna` to `Sonnet / Sol` after two unsuccessful targeted checks, then to `Opus / Astra`
  after two additional audit failures: PowerShell removed quotes from the first inline command, and the second raised
  `ValueError` because a byte decoder was given Cyrillic code points. No source changes remain; establish a reliable
  lesson-mapping, infinitive and length audit before editing the unit.
- [ ] `Opus / Astra` `Medium` **JL-032 — `a2.conversation`: can-do statements.**
  File: `Content/Units/a2.conversation.json` — “Когда вы не расслышали”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Escalated from `Junie Lite / Luna` to `Sonnet / Sol` after two unsuccessful targeted checks. A later Sonnet retry also
  failed twice before assertions: PowerShell stripped literals from the first inline command, and the next audit used
  the misspelled key `exercives`. The trial source edit was reverted; establish reliable lesson-mapping, infinitive and
  length evidence before editing again.
- [ ] `Opus / Astra` `Medium` **JL-052 — `a2.return-item`: can-do statements, hints that give the answer.**
  File: `Content/Units/a2.return-item.json` — “Обмен и возврат”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `a2.return-item.01`, `a2.return-item.04`.
  Escalated from `Junie Lite / Luna` to `Sonnet / Sol` after two unsuccessful targeted checks. Two further checks failed
  before assertions while taking this task: the first was mangled by PowerShell quoting; the second raised `KeyError`
  for a misspelled JSON key. Source edits were reverted; reliable targeted evidence is still required.
- [ ] `Opus / Astra` `Medium` **JL-055 — `a2.technical-help`: can-do statements, hints that give the answer.**
  File: `Content/Units/a2.technical-help.json` — “Помощь с приложением”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `a2.technical-help.01`.
  Escalated from `Junie Lite / Luna` to `Sonnet / Sol` after two unsuccessful targeted checks. Two further checks while
  taking this task raised `AssertionError` without identifying the failed predicate. Source edits were reverted;
  reliable targeted evidence is still required.
- [ ] `Opus / Astra` `Medium` **JL-056 — `a2.travel-changes`: can-do statements.**
  File: `Content/Units/a2.travel-changes.json` — “Изменения в дороге”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Escalated from `Junie Lite / Luna` to `Sonnet / Sol` after two unsuccessful checks. Two further checks while taking
  this task failed: the first found punctuation immediately after the opening infinitive; after correction, the second
  showed the lesson 1 example actually belonged to lesson 3. Source edits were reverted; reliable lesson mapping and
  infinitive evidence is still required.
- [ ] `Opus / Astra` `Medium` **JL-065 — `b1.duration`: can-do statements, hints that give the answer.**
  File: `Content/Units/b1.duration.json` — “Опыт работы и длительность”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `b1.duration.07`.
  Escalated from `Junie Lite / Luna` to `Sonnet / Sol` after two unsuccessful targeted checks, then to `Opus / Astra`
  after two more checks failed before assertions: PowerShell stripped Python string quotes, then a misspelled
  `exercives` key raised `KeyError`. Source edits were reverted; establish a reliable targeted check before editing the
  unit.
- [ ] `Opus / Astra` `Medium` **JL-067 — `b1.everyday-phrasal`: can-do statements.**
  File: `Content/Units/b1.everyday-phrasal.json` — “Фразовые глаголы для задач”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Escalated from `Junie Lite / Luna` to `Sonnet / Sol` after two unsuccessful targeted checks, then to `Opus / Astra`
  after two more checks failed before assertions: the infinitive audit passed Cyrillic code points to `bytes`, and the
  follow-up check misspelled the `exercises` key, raising `KeyError`. Source edits were reverted; establish a reliable
  infinitive check covering `-ть`, `-ти` and `-ться` before editing the unit.
- [ ] `Sonnet / Sol` `Medium` **JL-075 — `b1.phrasal-actions`: can-do statements, hints that give the answer.**
  File: `Content/Units/b1.phrasal-actions.json` — “Фразовые глаголы: повседневные действия”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `b1.phrasal-actions.do-up`.
  Escalated from `Junie Lite / Luna` after two unsuccessful targeted-check attempts: the infinitive predicate rejected
  punctuation after the Russian infinitive in multiple statements; a comma remained after the sixth statement's opening
  verb. Source edits were reverted; establish a reliable infinitive check that handles sentence punctuation before
  resuming.
- [ ] `Sonnet / Sol` `Medium` **JL-076 — `b1.phrasal-arrangements`: can-do statements.**
  File: `Content/Units/b1.phrasal-arrangements.json` — “Назначить, перенести или отменить”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Escalated from `Junie Lite / Luna` after two unsuccessful targeted-check attempts: the first inline command failed
  because PowerShell stripped nested quotes; the second assertion failed without identifying its predicate. Manual
  review found several proposed statements began with adverbs rather than infinitives. Unit edits were reverted and the
  generated catalogue was rebuilt and checked; establish a reliable targeted check before editing the unit.
- [x] `Junie Lite / Luna` **JL-077 — `b1.phrasal-work`: can-do statements.**
  File: `Content/Units/b1.phrasal-work.json` — “Фразовые глаголы: рабочие вопросы”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [x] `Junie Lite / Luna` **JL-078 — `b1.project-brief`: can-do statements, hints that give the answer.**
  File: `Content/Units/b1.project-brief.json` — “Уточнение требований”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `b1.project-brief.03`.
- [x] `Junie Lite / Luna` **JL-079 — `b1.reported-update`: can-do statements, hints that give the answer.**
  File: `Content/Units/b1.reported-update.json` — “Передать сообщение коллеги”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `b1.reported-update.01`, `b1.reported-update.03`,
  `b1.reported-update.04`.
- [x] `Junie Lite / Luna` **JL-080 — `b1.share-experience`: answer that stands out by length.**
  File: `Content/Units/b1.share-experience.json` — “Рассказать об опыте”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one:
  `b1.share-experience.step-out-of-my-comfort-zone`.
- [x] `Junie Lite / Luna` **JL-081 — `b1.share-opinion`: answer that stands out by length.**
  File: `Content/Units/b1.share-opinion.json` — “Выразить мнение и объяснить выбор”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b1.share-opinion.01`.
- [x] `Junie Lite / Luna` **JL-082 — `b1.support-a-point`: answer that stands out by length.**
  File: `Content/Units/b1.support-a-point.json` — “Поддержать мнение доводом и примером”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b1.support-a-point.01`.
- [x] `Junie Lite / Luna` **JL-083 — `b1.travel-repair`: can-do statements, hints that give the answer.**
  File: `Content/Units/b1.travel-repair.json` — “Когда планы в дороге меняются”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `b1.travel-repair.01`.
- [ ] `Sonnet / Sol` `Medium` **JL-084 — `b1.troubleshooting`: can-do statements, answer that stands out by length.**
  File: `Content/Units/b1.troubleshooting.json` — “Рабочая техническая неполадка”, 5 lessons.
  Add `canDo` with exactly 5 strings, one per lesson.
  Lengthen the wrong `options` so that the right one is not the only long one: `b1.troubleshooting.19`.
  Escalated from `Junie Lite / Luna` after two failed checks: the initial build rejected draft can-do strings over the
  110-character limit, and the later targeted assertion failed without identifying its predicate. Draft unit edits were
  reverted and `Curriculum.json` rebuilt from sources; JL-084 remains open.
- [x] `Junie Lite / Luna` **JL-085 — `b1.used-to`: can-do statements, hints that give the answer.**
  File: `Content/Units/b1.used-to.json` — “Что изменилось со временем”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `b1.used-to.01`, `b1.used-to.04`.
- [x] `Junie Lite / Luna` **JL-086 — `b1.video-support`: can-do statements.**
  File: `Content/Units/b1.video-support.json` — “Безопасность видеовстреч”, 4 lessons.
  Add `canDo` with exactly 4 strings, one per lesson.
- [x] `Junie Lite / Luna` **JL-087 — `b1.word-deadlines`: can-do statements.**
  File: `Content/Units/b1.word-deadlines.json` — “Дедлайны: by, until и within”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [x] `Junie Lite / Luna` **JL-088 — `b2.architecture-options`: answer that stands out by length.**
  File: `Content/Units/b2.architecture-options.json` — “Обсудить архитектурные варианты”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b2.architecture-options.01`.
- [ ] `Sonnet / Sol` `Medium` **JL-089 — `b2.bug-report`: answer that stands out by length.**
  File: `Content/Units/b2.bug-report.json` — “Составить воспроизводимый bug report”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b2.bug-report.01`.
  Escalated from `Junie Lite / Luna` after two failed content builds: the first rejected an unsupported English word in
  a distractor, and the second rejected an option over the 160-character limit. Draft unit edits were reverted; JL-089
  remains open.
- [x] `Junie Lite / Luna` **JL-090 — `b2.code-review-feedback`: answer that stands out by length.**
  File: `Content/Units/b2.code-review-feedback.json` — “Ответить на комментарий code review”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one:
  `b2.code-review-feedback.side-effect-of-the-change`.
- [x] `Junie Lite / Luna` **JL-091 — `b2.decisions`: can-do statements.**
  File: `Content/Units/b2.decisions.json` — “Сравнение решений”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [x] `Junie Lite / Luna` **JL-092 — `b2.disagree-with-evidence`: answer that stands out by length.**
  File: `Content/Units/b2.disagree-with-evidence.json` — “Вежливо не согласиться с опорой на данные”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b2.disagree-with-evidence.01`.
- [x] `Junie Lite / Luna` **JL-093 — `b2.everyday-expressions`: can-do statements.**
  File: `Content/Units/b2.everyday-expressions.json` — “Аргументы и оговорки”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [x] `Junie Lite / Luna` **JL-094 — `b2.everyday-phrasal`: can-do statements.**
  File: `Content/Units/b2.everyday-phrasal.json` — “Фразовые глаголы в проектах”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [x] `Junie Lite / Luna` **JL-095 — `b2.everyday-words`: can-do statements.**
  File: `Content/Units/b2.everyday-words.json` — “Точные слова для обсуждения решений”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [x] `Junie Lite / Luna` **JL-096 — `b2.evidence`: can-do statements.**
  File: `Content/Units/b2.evidence.json` — “Причина или совпадение”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Sonnet / Sol` `Medium` **JL-097 — `b2.hypotheses`: can-do statements, hints that give the answer.**
  File: `Content/Units/b2.hypotheses.json` — “Ошибки прошлого и выводы”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `b2.hypotheses.02`.
  Escalated after three targeted-check invocations failed during command quoting before assertions ran. Draft edits were
  reverted; content build and validation passed; JL-097 remains open.
- [ ] `Sonnet / Sol` `Medium` **JL-098 — `b2.idioms`: can-do statements.**
  File: `Content/Units/b2.idioms.json` — “Идиомы без буквального перевода”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Escalated after two targeted-check invocations failed during PowerShell argument parsing before assertions ran. Draft
  edits were reverted; content build, validation and catalog check passed; JL-098 remains open.
- [x] `Junie Lite / Luna` **JL-099 — `b2.lunch-space`: answer that stands out by length.**
  File: `Content/Units/b2.lunch-space.json` — “Обед в двух залах”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b2.lunch-space.01`.
- [x] `Junie Lite / Luna` **JL-100 — `b2.meeting-actions`: can-do statements, answer that stands out by length.**
  File: `Content/Units/b2.meeting-actions.json` — “Встреча: согласовать решение”, 4 lessons.
  Add `canDo` with exactly 4 strings, one per lesson.
  Lengthen the wrong `options` so that the right one is not the only long one: `b2.meeting-actions.10`.
- [x] `Junie Lite / Luna` **JL-101 — `b2.meeting-follow-up`: answer that stands out by length.**
  File: `Content/Units/b2.meeting-follow-up.json` — “Зафиксировать итог встречи без выдуманных решений”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b2.meeting-follow-up.01`.
- [ ] `Sonnet / Sol` `Medium` **JL-102 — `b2.negotiation`: can-do statements, hints that give the answer.**
  File: `Content/Units/b2.negotiation.json` — “Переговоры о сроках”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `b2.negotiation.03`.
  Escalated after two targeted checks failed while matching the lesson-1 can-do example to source exercise data. Draft
  edits were reverted; JL-102 remains open.
- [x] `Junie Lite / Luna` **JL-103 — `b2.phrasal-followup`: can-do statements.**
  File: `Content/Units/b2.phrasal-followup.json` — “Разобраться и довести до конца”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [x] `Junie Lite / Luna` **JL-104 — `b2.presentation-brief`: can-do statements.**
  File: `Content/Units/b2.presentation-brief.json` — “Рабочая презентация и вопросы аудитории”, 4 lessons.
  Add `canDo` with exactly 4 strings, one per lesson.
- [x] `Junie Lite / Luna` **JL-105 — `b2.professional-correspondence`: can-do statements, answer that stands out by
  length.**
  File: `Content/Units/b2.professional-correspondence.json` — “Деловая переписка о сроках”, 4 lessons.
  Add `canDo` with exactly 4 strings, one per lesson.
  Lengthen the wrong `options` so that the right one is not the only long one: `b2.professional-correspondence.01`,
  `b2.professional-correspondence.10`.
- [ ] `Sonnet / Sol` `Medium` **JL-106 — `b2.project-risk`: can-do statements, hints that give the answer.**
  File: `Content/Units/b2.project-risk.json` — “Риски и оговорки”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Rewrite `hint` so that it does not contain the answer: `b2.project-risk.01`, `b2.project-risk.03`,
  `b2.project-risk.04`.
  Escalated after two failed targeted-check attempts: one PowerShell command stopped during argument parsing; another
  rejected the lesson-3 example because its final period was absent from the source answer. Draft edits were reverted;
  JL-106 remains open.
- [x] `Junie Lite / Luna` **JL-107 — `b2.proverbs`: can-do statements.**
  File: `Content/Units/b2.proverbs.json` — “Пословицы в живом контексте”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [ ] `Sonnet / Sol` `Medium` **JL-108 — `b2.reporting`: can-do statements, answer that stands out by length.**
  File: `Content/Units/b2.reporting.json` — “Передача информации”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
  Lengthen the wrong `options` so that the right one is not the only long one: `b2.reporting.bring-someone-up-to-speed`.
  Escalated after two failed targeted-check attempts: one command stopped during Python argument parsing; another
  rejected a valid infinitive followed by a comma because its assertion required a space. Draft edits were reverted;
  JL-108 remains open.
- [x] `Junie Lite / Luna` **JL-109 — `b2.summarize-discussion`: answer that stands out by length.**
  File: `Content/Units/b2.summarize-discussion.json` — “Подвести итог обсуждения”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b2.summarize-discussion.01`.
- [x] `Junie Lite / Luna` **JL-110 — `b2.word-evidence`: can-do statements.**
  File: `Content/Units/b2.word-evidence.json` — “Данные, доказательства и выводы”, 7 lessons.
  Add `canDo` with exactly 7 strings, one per lesson.
- [x] `Junie Lite / Luna` **JL-111 — `b2.write-clear-email`: hints that give the answer, answer that stands out by
  length.**
  File: `Content/Units/b2.write-clear-email.json` — “Написать ясное рабочее письмо”, 7 lessons.
  Rewrite `hint` so that it does not contain the answer: `b2.write-clear-email.13`.
  Lengthen the wrong `options` so that the right one is not the only long one:
  `b2.write-clear-email.at-your-earliest-convenience`.
- [x] `Junie Lite / Luna` **JL-112 — `b2.write-procedure`: answer that stands out by length.**
  File: `Content/Units/b2.write-procedure.json` — “Написать ясную рабочую процедуру”, 7 lessons.
  Lengthen the wrong `options` so that the right one is not the only long one: `b2.write-procedure.01`.
- [ ] `Sonnet / Sol` `Medium` **JL-113 — `c1.emphasis`: can-do statements.**
  File: `Content/Units/c1.emphasis.json` — “Акцент в формальной речи”, 1 lesson.
  Add `canDo` with exactly 1 string, one per lesson.
  Escalated after two targeted-check commands failed during PowerShell argument parsing before assertions ran. The draft
  can-do was reverted and the curriculum rebuilt from sources; Sonnet should add one lesson-specific statement and
  verify it with a quoting-safe check.
- [x] `Junie Lite / Luna` **JL-114 — `c1.everyday-expressions`: can-do statements.**
  File: `Content/Units/c1.everyday-expressions.json` — “Устойчивые выражения для точной речи”, 1 lesson.
  Add `canDo` with exactly 1 string, one per lesson.
- [x] `Junie Lite / Luna` **JL-115 — `c1.everyday-phrasal`: can-do statements.**
  File: `Content/Units/c1.everyday-phrasal.json` — “Точные фразовые глаголы в обсуждении”, 1 lesson.
  Add `canDo` with exactly 1 string, one per lesson.
- [ ] `Sonnet / Sol` `Medium` **JL-116 — `c1.everyday-words`: can-do statements.**
  File: `Content/Units/c1.everyday-words.json` — “Точность в сложных обсуждениях”, 1 lessons.
  Add `canDo` with exactly 1 strings, one per lesson.
  Escalated after two targeted-check commands failed during PowerShell argument parsing before assertions ran. The draft
  can-do was reverted and the curriculum rebuilt from sources; Sonnet should add one lesson-specific statement and
  verify it with quoting-safe checks.
- [x] `Junie Lite / Luna` **JL-117 — `c1.precision`: can-do statements.**
  File: `Content/Units/c1.precision.json` — “Точность и осторожные выводы”, 1 lesson.
  Add `canDo` with exactly 1 string, one per lesson.
- [x] `Junie Lite / Luna` **JL-118 — `c1.synthesis`: can-do statements.**
  File: `Content/Units/c1.synthesis.json` — “Сопоставление источников”, 1 lesson.
  Add `canDo` with exactly 1 string, one per lesson.
- [x] `Junie Lite / Luna` **JL-119 — Tests for `Curriculum`.**
  Code: `Assets/_Project/Runtime/Core/Curriculum/Curriculum.cs`. Tests: `LongRunPlanTests.cs`.
  Refusals: `SetPersonalVocabularyEntries(PersonalEntry[] entries)`: `entries == null` → `ArgumentNullException`;
  `!unitIds.Add(unit.id)` → `ArgumentException` ("Personal vocabulary unit ID conflicts with the curriculum.");
  `!exerciseIds.Add(exercise.id)` → `ArgumentException` ("Personal vocabulary exercise ID conflicts with the
  curriculum.").
  No test calls: `PersonalVocabularyVersionFor(IEnumerable<SessionStep> steps)`,
  `PersonalEntryIdForExercise(string exerciseId)`. Cover the usual result and the boundary.
- [x] `Junie Lite / Luna` **JL-120 — Tests for `DailyWordCatalog`.**
  Code: `Assets/_Project/Runtime/Core/Curriculum/DailyWordCatalog.cs`. Tests: `DailyWordTests.cs`.
  No test calls: `Expand()`. Cover the usual result and the boundary.
- [x] `Junie Lite / Luna` **JL-121 — Tests for `ExerciseVariant`.**
  Code: `Assets/_Project/Runtime/Core/Curriculum/ExerciseVariant.cs`. Tests: `ExerciseVariantTests.cs`.
  No test calls: `IsStableContextId(string value)`. Cover the usual result and the boundary.
- [x] `Junie Lite / Luna` **JL-122 — Tests for `LegacyCurriculumAdapter`.**
  Code: `Assets/_Project/Runtime/Core/Curriculum/ExerciseVariant.cs`. Tests: `LegacyCurriculumAdapterTests.cs` (new
  file).
  Refusals: `Adapt(Curriculum curriculum)`: `curriculum == null` → `ArgumentNullException`.
- [x] `Junie Lite / Luna` **JL-123 — Tests for `PlacementDiagnostic`.**
  Code: `Assets/_Project/Runtime/Core/Curriculum/Placement.cs`. Tests: `PlacementDiagnosticTests.cs` (new file).
  Refusals: constructor `PlacementDiagnostic(PlacementProbeItem writing)`:
  `writing == null || writing.skill != PlacementSkills.Writing` → `ArgumentException` ("A writing probe is required.").
- [x] `Junie Lite / Luna` **JL-124 — Tests for `AnswerEvaluation`.**
  Code: `Assets/_Project/Runtime/Core/Learning/AnswerEvaluation.cs`. Tests: `AnswerEvaluationTests.cs`.
  Refusals: constructor `AnswerEvaluation(outcome, evidenceKind, canonicalAnswer, matchedAlternative, errorCategory)`:
  `!Enum.IsDefined(typeof(AnswerOutcome), outcome)` → `ArgumentOutOfRangeException`;
  `!EvidenceChannel.IsKnown(evidenceKind)` → `ArgumentException` ("Unknown answer evidence kind.").
- [x] `Junie Lite / Luna` **JL-125 — Tests for `AnswerMatcher`.**
  Code: `Assets/_Project/Runtime/Core/Learning/AnswerMatcher.cs`. Tests: `AnswerMatcherTests.cs` (new file).
  No test calls: `Words(string value)`. Cover the usual result and the boundary.
- [x] `Junie Lite / Luna` **JL-126 — Tests for `CourseProgress`.**
  Code: `Assets/_Project/Runtime/Core/Learning/CourseProgress.cs`. Tests: `CourseProgressTests.cs`.
  Refusals: `GainsSince(CourseProgress baseline)`: `baseline == null` → `ArgumentNullException`.
- [x] `Junie Lite / Luna` **JL-127 — Tests for `LearningPolicy`.**
  Code: `Assets/_Project/Runtime/Core/Learning/LearningPolicy.cs`. Tests: `LearningPolicyTests.cs`.
  No test calls: `ReviewInterval(int stage)`. Cover the usual result and the boundary.
- [x] `Junie Lite / Luna` **JL-128 — Tests for `ReviewPolicy`.**
  Code: `Assets/_Project/Runtime/Core/Learning/ReviewPolicy.cs`. Tests: `ReviewPolicyTests.cs`.
  Refusals: `Apply(SkillProgress current, AttemptEvidence attempt)`: `attempt == null` → `ArgumentNullException`;
  `!string.Equals(current.skillId, attempt.skillId, StringComparison.Ordinal)` → `ArgumentException` ("Attempt evidence
  skill ID does not match progress."). `NeedsReview(SkillProgress progress, DateTime utcNow)`: `progress == null` →
  `ArgumentNullException`; `utcNow.Kind != DateTimeKind.Utc` → `ArgumentException` ("Review time must be UTC.").
- [x] `Junie Lite / Luna` **JL-129 — Tests for `LearningDiagnostics`.**
  Code: `Assets/_Project/Runtime/Core/Learning/SkillProgress.cs`. Tests: `LearningDiagnosticsTests.cs` (new file).
  Refusals: `Aggregate(SkillProfile profile)`: `profile == null` → `ArgumentNullException`.
  No test calls: `Aggregate(SkillProfile profile)`. Cover the usual result and the boundary.
- [x] `Junie Lite / Luna` **JL-130 — Tests for `WeeklyReviewDocument`.**
  Code: `Assets/_Project/Runtime/Core/Learning/WeeklyReview.cs`. Tests: `WeeklyReviewTests.cs`.
  Refusals: `WeekStartUtc(DateTime utcNow)`: `utcNow.Kind != DateTimeKind.Utc` → `ArgumentException` ("Weekly review
  time must be UTC.").
- [x] `Junie Lite / Luna` **JL-131 — Tests for `WeeklyPracticeWeek`.**
  Code: `Assets/_Project/Runtime/Core/Learning/WeeklyReview.cs`. Tests: `WeeklyPracticeWeekTests.cs` (new file).
  Refusals: `SecondsFor(string strand)`: "Unknown practice strand." → `ArgumentException`.
  `AddSeconds(string strand, double seconds)`:
  `!PracticeStrand.IsKnown(strand) || double.IsNaN(seconds) || double.IsInfinity(seconds) || seconds < 0d` →
  `ArgumentException` ("Invalid weekly practice activity.").
- [x] `Junie Lite / Luna` **JL-132 — Tests for `MissionLevelPolicy`.**
  Code: `Assets/_Project/Runtime/Core/Missions/MissionLevelPolicy.cs`. Tests: `MissionLevelPolicyTests.cs` (new file).
  Refusals: `Suits(SessionPlan plan, string missionLevel, Curriculum curriculum)`: `plan == null` →
  `ArgumentNullException`; `curriculum == null` → `ArgumentNullException`.
- [x] `Junie Lite / Luna` **JL-133 — Tests for `MissionResponseEvaluation`.**
  Code: `Assets/_Project/Runtime/Core/Missions/MissionResponseEvaluator.cs`. Tests: `MissionResponseEvaluationTests.cs`
  (new file).
  Refusals: constructor `MissionResponseEvaluation(string intentId, AnswerEvaluation evaluation)`:
  `evaluation == null` → `ArgumentNullException`.
- [x] `Junie Lite / Luna` **JL-134 — Tests for `MissionRunner`.**
  Code: `Assets/_Project/Runtime/Core/Missions/MissionRunner.cs`. Tests: `MissionRunnerTests.cs`.
  Refusals: constructor `MissionRunner(MissionDefinition definition, SkillCatalog catalog)`: `definition == null` →
  `ArgumentNullException`. `CreateCheckpoint(string planId)`: "Mission checkpoint plan ID is required." →
  `ArgumentException`.
- [x] `Junie Lite / Luna` **JL-135 — Tests for `MissionSessionPlanBuilder`.**
  Code: `Assets/_Project/Runtime/Core/Missions/MissionSessionPlan.cs`. Tests: `MissionSessionTests.cs`.
  Refusals: `TryAttach(plan, mission, catalog, skillCatalog, transferVariantId, attached)`: `plan == null` →
  `ArgumentNullException`; `mission == null` → `ArgumentNullException`; `catalog == null` → `ArgumentNullException`;
  `skillCatalog == null` → `ArgumentNullException`;
  `string.IsNullOrWhiteSpace(plan.id) || (plan.source != SessionPlanner.TodaySource && plan.source != SessionPlanner.ReviewOnlySource) || …` →
  `ArgumentException` ("Mission requires a valid Today or ReviewOnly plan without another mission.");
  `transferVariant == null || transferVariant.isLegacy || transferVariant.mode != ExerciseMode.TypedRecall || …` →
  `ArgumentException`.
- [x] `Junie Lite / Luna` **JL-136 — Tests for `PersonalVocabularyCurriculumBuilder`.**
  Code: `Assets/_Project/Runtime/Core/PersonalVocabulary/PersonalVocabularyCurriculumBuilder.cs`. Tests:
  `PersonalVocabularyCurriculumBuilderTests.cs` (new file).
  Refusals: `ContentVersion(PersonalEntry[] entries)`: `entries == null` → `ArgumentNullException`; `entry == null` →
  `ArgumentException` ("Personal vocabulary contains a null entry.").
  No test calls: `UnitId(string entryId)`, `ExerciseId(string entryId, bool meaningToTerm)`. Cover the usual result and
  the boundary.
- [x] `Junie Lite / Luna` **JL-137 — Tests for `CourseRoute`.**
  Code: `Assets/_Project/Runtime/Core/Planning/CourseRoute.cs`. Tests: `CourseRouteTests.cs` (new file).
  No test calls: `From(Curriculum curriculum, string unitId)`,
  `Resolve(Curriculum curriculum, ICollection<string> introducedExerciseIds, string unitId)`. Cover the usual result and
  the boundary.
- [x] `Junie Lite / Luna` **JL-138 — Tests for `WeeklyTheme`.**
  Code: `Assets/_Project/Runtime/Core/Planning/WeeklyTheme.cs`. Tests: `CelebrationTests.cs`.
  No test calls: `WeekOf(DateTime utcNow)`. Cover the usual result and the boundary.
- [x] `Junie Lite / Luna` **JL-139 — Tests for `WeeklyThemeProgress`.**
  Code: `Assets/_Project/Runtime/Core/Planning/WeeklyTheme.cs`. Tests: `WeeklyThemeProgressTests.cs` (new file).
  Refusals: `Record(string theme, string lessonId, DateTime utcNow)`: `string.IsNullOrWhiteSpace(lessonId)` →
  `ArgumentException` ("Lesson id is required.").
- [x] `Junie Lite / Luna` **JL-140 — Tests for `StudyFocus`.**
  Code: `Assets/_Project/Runtime/Core/Profiles/AppSettings.cs`. Tests: `SettingsTests.cs`.
  No test calls: `Priority(focus, theme, mode, hasTranscript, hasConversation)`. Cover the usual result and the
  boundary.
- [x] `Junie Lite / Luna` **JL-141 — Tests for `StoryDefinition`.**
  Code: `Assets/_Project/Runtime/Core/Stories/StoryDefinition.cs`. Tests: `StoryDefinitionTests.cs`.
  No test calls: `IsStableId(string value)`. Cover the usual result and the boundary.
- [x] `Junie Lite / Luna` **JL-142 — Tests for `LessonCheckpointStore`, part 1.**
  Code: `Assets/_Project/Runtime/Application/Lessons/LessonCheckpointStore.cs`. Tests: `LessonCheckpointStoreTests.cs`
  (new file).
  Refusals: constructor
  `LessonCheckpointStore(repository, skillRepository, checkpoint, checkpointUnavailable, skillCheckpointUnavailable, checkpointInSkillProfile, checkpointConflict)`:
  `repository == null` → `ArgumentNullException`.
  `SaveSkillProfileAsync(SkillProfile snapshot, SessionCheckpoint checkpoint)`: `_skillRepository == null` →
  `InvalidOperationException` ("A skill profile repository is required.").
  `DiscardUnavailableAsync(Profile profile, SkillProfile skillProfile)`:
  `_skillRepository is not ISkillProfileCheckpointRepository checkpointRepository` → `InvalidOperationException` ("Skill
  checkpoint repository does not support explicit discard.").
  No test calls: `Remember(SessionCheckpoint checkpoint)`, `MarkUnavailable()`, `ForgetCleared()`,
  `SaveSkillProfileAsync(SkillProfile snapshot, SessionCheckpoint checkpoint)`. Cover the usual result and the boundary.
- [x] `Junie Lite / Luna` **JL-143 — Tests for `LessonCheckpointStore`, part 2.**
  Code: `Assets/_Project/Runtime/Application/Lessons/LessonCheckpointStore.cs`. Tests: `LessonCheckpointStoreTests.cs`.
  No test calls: `SaveProfileAsync(Profile snapshot, SessionCheckpoint checkpoint)`,
  `ClearAsync(Profile profile, SkillProfile skillProfile)`,
  `DiscardUnavailableAsync(Profile profile, SkillProfile skillProfile)`. Cover the usual result and the boundary.
- [ ] `Sonnet / Sol` `Medium` **JL-144 — Tests for `LessonSession`, part 1.**
  Code: `Assets/_Project/Runtime/Application/Lessons/LessonSession.cs`. Tests: `LessonEvaluationFlowTests.cs`.
  Refusals: constructor
  `LessonSession(curriculum, repository, profile, checkpoint, checkpointUnavailable, skillRepository, skillProfile, skillCatalog, skillCheckpointUnavailable, checkpointInSkillProfile, checkpointConflict)`:
  `(checkpointUnavailable || skillCheckpointUnavailable) && checkpoint != null` → `ArgumentException` ("An unavailable
  checkpoint cannot be restored.");
  `checkpoint?.plan?.steps?.Any(step => step != null && step.isSkillStep) == true && (skillRepository == null || _skillCatalog == null)` →
  `ArgumentException` ("Skill session checkpoint requires its profile repository and catalog.").
  `StartVocabulary(string exerciseId, DateTime utcNow)`: `string.IsNullOrEmpty(exercise.vocabularyTerm)` →
  `ArgumentException` ("Unknown vocabulary exercise."). `ConfirmExternalCheckpointCleared()`:
  `_checkpoints.Saving || HasPendingSave || State == LessonSessionState.Persisting || State == LessonSessionState.SaveError` →
  `InvalidOperationException` ("A pending exercise checkpoint cannot be cleared externally.").
  `PersistAsync(double activeSeconds)`: `_checkpoints.Saving` → `InvalidOperationException` ("A save is already
  running.");
  `(_pending == null && _pendingSkillProfile == null && _pendingOutcome == null) || (State != LessonSessionState.Answered && State != …` →
  `InvalidOperationException` ("There is no answered result to save."). `ClearCheckpointAsync()`:
  `_checkpoints.Saving || HasPendingSave || State != LessonSessionState.Completed || !_planCompleted` →
  `InvalidOperationException` ("Only a saved completed plan checkpoint can be cleared.").
  Escalated after repeated focused EditMode failures: the initial skill-checkpoint fixture violated the cursor/outcome
  invariant; after correcting it, the remaining assertion expected the constructor message without the standard
  parameter suffix. All test edits from the attempt were reverted; task remains open for `Sonnet / Sol`.
- [ ] `Sonnet / Sol` `Medium` **JL-145 — Tests for `LessonSession`, part 2.**
  Code: `Assets/_Project/Runtime/Application/Lessons/LessonSession.cs`. Tests: `LessonEvaluationFlowTests.cs`.
  Refusals: `DiscardUnavailableCheckpointAsync()`:
  `!_checkpoints.CheckpointUnavailable || _checkpoints.Saving || HasPendingSave || State != LessonSessionState.Ready` →
  `InvalidOperationException` ("Only an unavailable checkpoint can be discarded from the ready state.").
  No test calls: `IsMappedExercise(string exerciseId)`, `SkillProgressForExercise(string exerciseId)`,
  `HasLearningEvidenceForExercise(string exerciseId)`, `ConfirmExternalCheckpointCleared()`. Cover the usual result and
  the boundary.
  Escalated after two failed focused EditMode runs: an unavailable-checkpoint session refuses `Start()` before the
  attempted not-ready discard case can run, and the next test run still discovered that removed case from a stale Unity
  test assembly. All JL-145 test edits were reverted; a fresh asset refresh/recompile is needed before continuing.
- [x] `Junie Lite / Luna` **JL-146 — Tests for `SessionBudget`.**
  Code: `Assets/_Project/Runtime/Application/Lessons/SessionBudget.cs`. Tests: `SessionBudgetTests.cs`.
  Refusals: constructor `SessionBudget(IClock clock)`: `clock == null` → `ArgumentNullException`.
  `Restore(int minutes, double activeSeconds, IEnumerable<SessionStepOutcome> outcomes)`:
  `double.IsNaN(activeSeconds) || double.IsInfinity(activeSeconds) || activeSeconds < 0d` →
  `ArgumentOutOfRangeException`.
- [x] `Junie Lite / Luna` **JL-147 — Tests for `MissionSession`, part 1.**
  Code: `Assets/_Project/Runtime/Application/Missions/MissionSession.cs`. Tests: `MissionSessionTests.cs`.
  Refusals: constructor
  `MissionSession(curriculum, definition, catalog, skillCatalog, plan, repository, profile, checkpoint, skillRepository, skillProfile, checkpointInSkillProfile)`:
  `curriculum == null` → `ArgumentNullException`; `definition == null` → `ArgumentNullException`; `catalog == null` →
  `ArgumentNullException`; `skillCatalog == null` → `ArgumentNullException`; `plan == null` → `ArgumentNullException`;
  `_checkpointInSkillProfile && _skillRepository == null` → `ArgumentException` ("A skill-version mission plan requires
  its skill profile repository."); `_checkpointInSkillProfile && skillProfile == null` → `ArgumentException` ("A
  skill-version mission plan requires its loaded skill profile."); `!_checkpointInSkillProfile && _repository == null` →
  `ArgumentException` ("A legacy mission plan requires its v1 profile repository.");
  `!_checkpointInSkillProfile && _profile == null` → `ArgumentException` ("A legacy mission plan requires its v1
  profile."); `_checkpointInSkillProfile && _skillProfile.sessionCheckpoint != null && checkpoint == null` →
  `ArgumentException` ("A saved skill mission checkpoint must be resumed or explicitly resolved.");
  `_checkpointInSkillProfile && checkpoint != null && JsonUtility.ToJson(_skillProfile.sessionCheckpoint) != JsonUtility.ToJson(checkpoint)` →
  `ArgumentException` ("Mission checkpoint does not match the skill profile checkpoint owner.");
  `checkpoint.plan.id != _plan.id || checkpoint.cursor != _plan.steps.Length` → `ArgumentException` ("Mission session
  must resume from the completed exercise portion of its plan."); `_plan.steps.Length != 0` → `ArgumentException` ("A
  mission cannot start before the planned exercise steps are committed.").
- [x] `Junie Lite / Luna` **JL-148 — Tests for `MissionSession`, part 2.**
  Code: `Assets/_Project/Runtime/Application/Missions/MissionSession.cs`. Tests: `MissionSessionTests.cs`.
  Refusals: `RetrySaveAsync()`: `_pendingCheckpoint == null` → `InvalidOperationException` ("There is no failed mission
  checkpoint to retry."). `ClearCheckpointAsync()`: `_saving || _pendingCheckpoint != null` →
  `InvalidOperationException` ("Save the current mission checkpoint before closing the result.");
  `_runner.State == MissionRunState.Running` → `InvalidOperationException` ("A running mission cannot clear its
  checkpoint."). `ValidatePlan(SessionPlan plan, MissionDefinition definition, SkillCatalogIndex skillCatalog)`:
  `string.IsNullOrWhiteSpace(plan.id) || plan.mission == null || plan.steps == null || plan.mission.missionId != definition.id || …` →
  `ArgumentException` ("Mission session plan does not match the authored mission.");
  `transferVariant == null || transferVariant.isLegacy || transferVariant.primarySkillId != plan.mission.transfer.skillId || …` →
  `ArgumentException` ("Mission transfer plan no longer matches an authored independent variant.").
- [x] `Junie Lite / Luna` **JL-149 — Tests for `MissionSession`, part 3.**
  Code: `Assets/_Project/Runtime/Application/Missions/MissionSession.cs`. Tests: `MissionSessionTests.cs`.
  Coverage: `SkipCurrentAsync(double activeSeconds)` accepts zero elapsed time, persists skipped evidence through the
  terminal fallback, and rejects invalid elapsed times without mutating the session or writing a checkpoint.
- [x] `Junie Lite / Luna` **JL-150 — Tests for `MissionSessionFactory`, part 1.**
  Code: `Assets/_Project/Runtime/Application/Missions/MissionSessionFactory.cs`. Tests: `MissionSessionFactoryTests.cs`
  (new file).
  Coverage: the constructor rejects each of its six null dependencies with the matching parameter name;
  `AttachIfFits(SessionPlan plan)` rejects a null plan with parameter name `plan`.
- [x] `Junie Lite / Luna` **JL-151 — Tests for `MissionSessionFactory`, part 2.**
  Code: `Assets/_Project/Runtime/Application/Missions/MissionSessionFactory.cs`. Tests: `MissionSessionFactoryTests.cs`.
  Refusals: `Create(plan, profile, skillProfile, checkpoint, checkpointInSkillProfile)`: `plan?.mission == null` →
  `ArgumentException` ("A mission session requires a planned mission."); `entry == null` → `ArgumentException` ("Session
  plan references unavailable authored mission "). `ValidateCheckpoint(SessionCheckpoint checkpoint)`:
  `checkpoint == null` → `ArgumentNullException`; `checkpoint.plan.mission == null` → `ArgumentException` ("Mission
  checkpoint has no planned mission."); `entry == null` → `ArgumentException` ("Mission checkpoint references
  unavailable content ").
  Coverage: `Create` rejection and success paths, `FindDefinition`/`FindMissionLevel` results, `AttachIfFits` attachment
  and unchanged-plan paths, and `ValidateCheckpoint` valid and refusal cases.
- [x] `Junie Lite / Luna` **JL-152 — Tests for `PersonalVocabularySession`, part 1.**
  Code: `Assets/_Project/Runtime/Application/PersonalVocabulary/PersonalVocabularySession.cs`. Tests:
  `PersonalVocabularySessionTests.cs`.
  Refusals: constructor
  `PersonalVocabularySession(IPersonalVocabularyRepository repository, PersonalVocabulary vocabulary, IClock clock)`:
  `repository == null` → `ArgumentNullException`; `clock == null` → `ArgumentNullException`; `vocabulary == null` →
  `ArgumentNullException`. `DeleteAsync(string id)`: `candidate.entries.RemoveAll(entry => entry.id == id) != 1` →
  `InvalidOperationException` ("Personal entry does not exist."). `RetryPendingSaveAsync()`: `_pendingSave == null` →
  `InvalidOperationException` ("There is no personal vocabulary save to retry.").
  `AcceptVerifiedImport(PersonalVocabulary snapshot)`: `snapshot == null` → `ArgumentNullException`;
  `_pendingSave != null` → `InvalidOperationException` ("Retry the pending personal vocabulary save first.").
  Coverage: all three null constructor arguments, deleting an unknown entry, retrying without a pending save, and both
  `AcceptVerifiedImport` refusals; rejected operations preserve state and do not write.
- [x] `Junie Lite / Luna` **JL-153 — Tests for `PersonalVocabularySession`, part 2.**
  Code: `Assets/_Project/Runtime/Application/PersonalVocabulary/PersonalVocabularySession.cs`. Tests:
  `PersonalVocabularySessionTests.cs`.
  No test calls: `AcceptVerifiedImport(PersonalVocabulary snapshot)`. Cover the usual result and the boundary.
  Coverage: successful import replaces the current vocabulary with a detached snapshot; an empty valid vocabulary clears
  existing entries without writing to the repository.
- [x] `Junie Lite / Luna` **JL-154 — Tests for `PersonalVocabularyImportPreview`.**
  Code: `Assets/_Project/Runtime/Application/PersonalVocabulary/PersonalVocabularyTransferService.cs`. Tests:
  `PersonalVocabularyImportPreviewTests.cs` (new file).
  No test calls: `BelongsTo(object owner)`, `CopyCurrent()`, `CopyFor(PersonalVocabularyImportMode mode)`,
  `MarkApplied()`. Cover the usual result and the boundary.
  Coverage: owner identity, detached current/merge/replace snapshots, empty-vocabulary boundaries, and the applied-state
  transition.
- [x] `Junie Lite / Luna` **JL-155 — Tests for `PersonalVocabularyTransferService`, part 1.**
  Code: `Assets/_Project/Runtime/Application/PersonalVocabulary/PersonalVocabularyTransferService.cs`. Tests:
  `PersonalVocabularyTransferServiceTests.cs` (new file).
  Refusals: constructor
  `PersonalVocabularyTransferService(IPersonalVocabularyRepository repository, IPersonalVocabularyTransferCodec codec, IPersonalVocabularyImportBackup backup, SkillCatalog skillCatalog)`:
  `repository == null` → `ArgumentNullException`; `codec == null` → `ArgumentNullException`; `backup == null` →
  `ArgumentNullException`.
  Coverage: all three required null dependencies are rejected with the matching parameter name.
- [x] `Junie Lite / Luna` **JL-156 — Tests for `PersonalVocabularyTransferService`, part 2.**
  Code: `Assets/_Project/Runtime/Application/PersonalVocabulary/PersonalVocabularyTransferService.cs`. Tests:
  `PersonalVocabularyTransferServiceTests.cs`.
  Refusals: `ApplyImportAsync(PersonalVocabularyImportPreview preview, PersonalVocabularyImportMode mode)`:
  `preview == null` → `ArgumentNullException`; `!preview.BelongsTo(this)` → `ArgumentException` ("Import preview was
  created by a different transfer service.");
  `mode != PersonalVocabularyImportMode.Merge && mode != PersonalVocabularyImportMode.Replace` →
  `ArgumentOutOfRangeException`; `preview.WasApplied` → `InvalidOperationException` ("Import preview has already been
  applied."); `_importInProgress` → `InvalidOperationException` ("A personal vocabulary import is already in
  progress."); `!_codec.VocabulariesMatch(preview.CopyCurrent(), current)` → `InvalidOperationException` ("Personal
  vocabulary changed after import preview; create a new preview before importing.");
  `!_codec.VocabulariesMatch(candidate, restored)` → `IOException`.
  Coverage: all listed refusals, including concurrent import while the first load is pending and read-back mismatch
  after write.
- [x] `Junie Lite / Luna` **JL-157 — Tests for `WeeklyReviewSession`.**
  Code: `Assets/_Project/Runtime/Application/Reviews/WeeklyReviewSession.cs`. Tests: `WeeklyReviewTests.cs`.
  Refusals: constructor
  `WeeklyReviewSession(IWeeklyReviewRepository repository, WeeklyReviewDocument document, IClock clock)`:
  `repository == null` → `ArgumentNullException`; `document == null` → `ArgumentNullException`; `clock == null` →
  `ArgumentNullException`. `TrackActivity(string strand)`: `strand != null && !PracticeStrand.IsKnown(strand)` →
  `ArgumentException` ("Unknown practice strand."); `double.IsNaN(monotonicNow) || double.IsInfinity(monotonicNow)` →
  `InvalidOperationException` ("Monotonic clock returned an invalid time."); `utcNow.Kind != DateTimeKind.Utc` →
  `InvalidOperationException` ("Weekly review clock must return UTC."). `RecordUserInteraction(string strand)`:
  `double.IsNaN(monotonicNow) || double.IsInfinity(monotonicNow)` → `InvalidOperationException` ("Monotonic clock
  returned an invalid time.").
  Coverage: all three constructor null dependencies, unknown strand, NaN and infinite monotonic values in both activity
  methods, and Local/Unspecified UTC clock values.
- [x] `Junie Lite / Luna` **JL-158 — Tests for `AdSession`.**
  Code: `Assets/_Project/Runtime/Application/Settings/AdSession.cs`. Tests: `AdSessionTests.cs` (new file).
  Refusals: constructor `AdSession(IInterstitialAds ads, SettingsSession settings, IClock clock, Action save)`:
  `ads == null` → `ArgumentNullException`; `settings == null` → `ArgumentNullException`; `clock == null` →
  `ArgumentNullException`; `save == null` → `ArgumentNullException`.
  Coverage: all four null dependencies are rejected with their matching parameter names.
- [x] `Junie Lite / Luna` **JL-159 — Tests for `DailyWordReminderSession`.**
  Code: `Assets/_Project/Runtime/Application/Settings/DailyWordReminderSession.cs`. Tests: `DailyWordTests.cs`.
  Refusals: constructor
  `DailyWordReminderSession(DailyWordCatalog catalog, IDailyWordNotificationScheduler scheduler, Func<Awaitable> nextFrameAsync)`:
  `catalog == null` → `ArgumentNullException`; `scheduler == null` → `ArgumentNullException`.
  No test calls: `DisableAsync()`. Cover the usual result and the boundary.
  Coverage: both constructor null arguments are rejected with their matching parameter names; `DisableAsync` cancels
  notifications for an active schedule and clears an empty schedule only once.
- [x] `Junie Lite / Luna` **JL-160 — Tests for `SettingsSession`.**
  Code: `Assets/_Project/Runtime/Application/Settings/SettingsSession.cs`. Tests: `SettingsTests.cs`.
  Refusals: constructor `SettingsSession(ISettingsRepository repository, AppSettings settings)`: `settings == null` →
  `ArgumentNullException`; `settings.Validate()` rejects invalid settings with `ArgumentException`;
  `repository == null` → `ArgumentNullException`. `RecordLearningActivity(DateTime utcNow)`:
  `utcNow.Kind != DateTimeKind.Utc` → `ArgumentException` ("Learning activity time must be UTC.").
  No test calls: `SelectSounds(bool enabled)`, `SelectMotion(bool enabled)`, `WeeklyThemeLessons(DateTime utcNow)`,
  `RecordWeeklyThemeLesson(string theme, string lessonId, DateTime utcNow)`. Cover the usual result and the boundary.
  Coverage: constructor refusals, non-UTC activity timestamps, changed/unchanged sound and motion preferences,
  current-week lesson counts, and weekly-theme lesson acceptance, duplicate/theme/goal boundaries, and postcard award.
- [x] `Sonnet / Sol` **JL-161 — Tests for `StoryProgressSession`, part 1.**
  Code: `Assets/_Project/Runtime/Application/Stories/StoryProgressSession.cs`. Tests: `StoryProgressSessionTests.cs`.
  Refusals: constructor
  `StoryProgressSession(StoryContentCatalog catalog, IStoryProgressRepository repository, StoryProgressDocument progress, IClock clock)`:
  `catalog == null` → `ArgumentNullException`; `repository == null` → `ArgumentNullException`; `progress == null` →
  `ArgumentNullException`; `clock == null` → `ArgumentNullException`. `OpenStory(string storyId)`: `HasPendingSave` →
  `InvalidOperationException` ("Retry the pending story progress save before opening another story."); `story == null` →
  `ArgumentException` ("Story is not in the content catalog."). `CloseStory()`: `HasPendingSave` →
  `InvalidOperationException` ("Retry the pending story progress save before leaving the reader.").
  Coverage: Unity Editor `7000.0.0b2` compiled the updated test assembly; all 22 focused `StoryProgressSessionTests`
  passed, including the constructor, open-story and pending-save cases.
- [x] `Sonnet / Sol` **JL-162 — Tests for `StoryProgressSession`, part 2.**
  Code: `Assets/_Project/Runtime/Application/Stories/StoryProgressSession.cs`. Tests: `StoryProgressSessionTests.cs`.
  Refusals: `SelectChoice(string choiceId)`: "No story is open." → `InvalidOperationException`;
  `episode.choices.All(choice => choice.id != choiceId)` → `ArgumentException` ("Story choice is not part of the current
  episode."). `ContinueAsync()`: `HasPendingSave` → `InvalidOperationException` ("Retry the pending story progress save
  first."). `PreviousAsync()`: `HasPendingSave` → `InvalidOperationException` ("Retry the pending story progress save
  first."). `ReplayAsync()`: `HasPendingSave` → `InvalidOperationException` ("Retry the pending story progress save
  first."). `RetryPendingSaveAsync()`: `_pendingSave == null` → `InvalidOperationException` ("There is no story progress
  save to retry.").
  Coverage added: `CloseStory()` clears the reader state; `SelectChoice(string choiceId)` accepts an authored choice and
  rejects a closed story or unknown choice; `ReplayAsync()` resets and persists progress; navigation rejects pending
  saves; retry rejects when no save is pending.
  Verification: Unity Editor `7000.0.0b2` compiled the updated test assembly; all 22 focused `StoryProgressSessionTests`
  passed. See [Validation](VALIDATION.md#jl-161-and-jl-162-storyprogresssession-tests).
- [ ] `Sonnet / Sol` `Medium` **JL-172 — Tests for `SkillProfileRepository`, part 2.**
  Code: `Assets/_Project/Runtime/Infrastructure/Persistence/SkillProfileRepository.cs`. Tests:
  `SkillProfileRepositoryTests.cs`.
  Refusals: `DiscardUnavailableCheckpointAsync(SkillProfile snapshot)`: `!_checkpointUnavailable` →
  `InvalidOperationException` ("There is no unavailable skill checkpoint to discard."); `_preserveStoredFile` →
  `InvalidOperationException` ("Unsupported skill profile data is preserved unchanged."); `snapshot == null` →
  `ArgumentNullException`.
  Escalated from `Junie Lite / Luna`: the card omits test steps and a check; `_preserveStoredFile` cannot coexist with
  `_checkpointUnavailable` through the public API, so exercising that guard needs a test-design decision.
- [ ] `Sonnet / Sol` `Medium` **JL-173 — Tests for `StoryProgressRepository`.**
  Code: `Assets/_Project/Runtime/Infrastructure/Persistence/StoryProgressRepository.cs`. Tests:
  `StoryProgressRepositoryTests.cs`.
  Refusals: constructor `StoryProgressRepository(SaveStore store)`: `store == null` → `ArgumentNullException`.
  `SaveAsync(StoryProgressDocument snapshot)`: `snapshot == null` → `ArgumentNullException`; `WritesBlocked` →
  `InvalidOperationException` ("Unsupported story progress is preserved unchanged.").
  Escalated from `Junie Lite / Luna`: the card names refusals but has no test steps or verification command.
- [ ] `Sonnet / Sol` `Medium` **JL-174 — Tests for `WeeklyReviewRepository`.**
  Code: `Assets/_Project/Runtime/Infrastructure/Persistence/WeeklyReviewRepository.cs`. Tests:
  `WeeklyReviewRepositoryTests.cs` (new file).
  Refusals: constructor `WeeklyReviewRepository(SaveStore store)`: `store == null` → `ArgumentNullException`.
  `SaveAsync(WeeklyReviewDocument snapshot)`: `snapshot == null` → `ArgumentNullException`; `WritesBlocked` →
  `InvalidOperationException` ("Unsupported weekly review data is preserved unchanged.").
  Escalated from `Junie Lite / Luna`: the card names refusals but has no test steps or verification command.

### Steps for meaning hints

LE-189 split by unit. In the named file replace only the `hint` values that start with "Начало ответа". Follow the
general rules in "Steps for unit tasks".

1. Write a short Russian hint that explains the meaning, use or grammar in up to 90 characters. For `seat`: "то, на чём
   сидят в автобусе".
2. Never write the answer, its first letters or its direct translation when the context already shows that translation.
3. The hint must point to one answer among the `options`.
4. Find the rest with `git grep -c "Начало ответа" -- Content/Units/FILE`; the count must become zero. Then run the
   three content checks from step 5.

- [ ] `Sonnet / Sol` `Medium` **JL-248 — `b1.explain-reasons`: meaning hints.**
  File: `Content/Units/b1.explain-reasons.json` — 34 hints start with "Начало ответа". Depends on LE-530.
  Escalated from `Junie Lite / Luna` after two targeted acceptance-check commands failed: inline Python was mangled by
  PowerShell quoting; the follow-up reported the acceptance predicates but failed while computing the maximum length
  with an unsupported `Measure-Object -Property` expression. The content edits were reverted; establish a reliable
  targeted check before editing the unit.
- [ ] `Sonnet / Sol` `Medium` **JL-253 — `b1.meeting-summary`: meaning hints.**
  File: `Content/Units/b1.meeting-summary.json` — 34 hints start with "Начало ответа". Depends on LE-530.
  Escalated from `Junie Lite / Luna` after two unsuccessful targeted checks: the old-prefix check found two unchanged
  hints, and the Python verifier failed during PowerShell argument parsing before its assertions. The content edits were
  reverted; establish a reliable targeted check before editing the unit.
- [ ] `Sonnet / Sol` `Medium` **JL-262 — `b1.propose-solutions`: meaning hints.**
  File: `Content/Units/b1.propose-solutions.json` — 34 hints start with "Начало ответа". Depends on LE-530.
  Escalated from `Junie Lite / Luna` after two targeted acceptance-check commands failed during PowerShell argument
  parsing before assertions ran. The content edits were reverted; establish a reliable targeted check before editing the
  unit.
- [ ] `Sonnet / Sol` `Medium` **JL-270 — `b1.used-to`: meaning hints.**
  File: `Content/Units/b1.used-to.json` — 34 hints start with "Начало ответа". Depends on LE-530.
  Escalated from `Junie Lite / Luna` after two targeted inspection commands failed: PowerShell quoting mangled the first
  Python command, and the second could not emit Russian output using the Windows console encoding. No content edits were
  made; use a UTF-8-safe targeted check before editing the unit.
- [ ] `Sonnet / Sol` `Medium` **JL-277 — `b2.code-review-feedback`: meaning hints.**
  File: `Content/Units/b2.code-review-feedback.json` — 34 hints start with "Начало ответа". Depends on LE-530.
  Escalated from `Junie Lite / Luna` after two targeted acceptance checks found separate hints over the 90-character
  limit (91 characters each). Draft edits were reverted; no content build, validation, catalog check or content tests
  ran. JL-277 remains open.
- [ ] `Opus / Astra` `Medium` **JL-281 — `b2.everyday-phrasal`: meaning hints.**
  File: `Content/Units/b2.everyday-phrasal.json` — 39 hints start with "Начало ответа". Depends on LE-530.
  Escalated from `Junie Lite / Luna` after two targeted Python audits failed during PowerShell argument parsing before
  assertions ran. Draft edits were reverted. `Build-Content.py`, `Validate-Content.py`, `Build-Content.py --check` and
  all 49 content tests passed on the draft; an independent scan found no hints over 90 characters, but the
  answer/meaning-leak audit did not run. A reliable targeted audit is still needed before completion.
  Later Sonnet attempt: manual review found answer-prefix leaks (`bac` within `feedback` for `hold back`, and `Again`
  exposing a word in `set off again`). After the second finding, all JL-281 source edits were reverted and the task was
  raised to `Opus / Astra`. No targeted audit, build or validation was run on that draft. After rollback,
  `Build-Content.py --check`, `Validate-Content.py` and `Test-ContentValidator.py` (49/49) passed on the restored
  project.

### Follow-ups

- [ ] `Sonnet / Sol` `Medium` **LE-291 - Require `canDo` in every unit.** After the unit tasks above, make
  `Tools/Validate-Content.py` and `Curriculum.Validate` reject a unit without it. Done when removing
  one string fails both with the unit id.
- [ ] `Sonnet / Sol` `Medium` **LE-292 - Keep the hint and length checks.** Add the two heuristics (answer inside
  `hint`, right option over 1.6 times longer) to the validator as warnings with a count.
  Done when the count is printed and a test covers one good and one bad exercise.
- [ ] `Opus / Astra` `Medium` **LE-293 - Review the new can-do statements.** Read all of them by level for truth and
  tone; a statement must match what the lesson really asks. Done when every level is read
  and wrong ones are fixed.

## P2 — Languages

The course teaches English and today explains it only in Russian. These tasks add 13 explanation languages: Simplified
Chinese (`zh-Hans`), Spanish (`es`), Brazilian Portuguese (`pt-BR`), Hindi (`hi`), Arabic (`ar`), Indonesian (`id`),
Turkish (`tr`), Japanese (`ja`), Korean (`ko`), Vietnamese (`vi`), French (`fr`), German (`de`) and Italian (`it`).
Decision of 23 December 2026: English answers,
options, dialogues and stable ids never change; only the interface, explanations, hints, glosses and character lines are
translated.

Volume on 29 December 2026, per language: 687 interface strings and 966 character lines (`talk*`); 145 units with 5,794
exercises (A0 147, A1 971, A2 1,533, B1 1,779,
B2 1,337, C1 27), about 1.6 million characters; 533 picture glosses; 7,703 dictionary glosses; 1,000 daily words;
missions and stories.

Order: the foundation, then Chinese as the pilot, then the pilot gate, then the other languages in the order below. No
language starts
before the gate. A language is offered in the app only after its last task is done. Never call a machine or agent
translation reviewed by a
native speaker.

### Foundation

Storage is decided (LE-301): see "Explanation languages"
in [06_TECH_DESIGN.md](06_TECH_DESIGN.md#explanation-languages). LE-304, LE-307 and LE-309 can start now.

- [ ] `Sonnet / Sol` `Medium` **LE-304 - Load course overlays by language.** Merge the chosen overlay into units,
  missions, stories, pictures, dictionary and daily words in `Build-Content.py` and at load. Unit format, checks and
  merge: `Tools/ContentLocales.py`; sample `Content/Locales/zh-Hans/Units/a0.hello.json`.
  Replace the `vocabularyMeaning` comparison in `AnswerBlocks` with `senseId`. Units marked `russian-only` (none today)
  get no overlay entry. Done when Russian output is byte-identical to today and a test overlay changes
  explanations but no answer or id.
- [ ] `Sonnet / Sol` `Medium` **LE-305 - Choose the language.** First launch proposes the system language and lets the
  learner change it; Settings gets the same list with names written in their own language. Progress and themes
  stay. Depends on LE-303. Done when a PlayMode test switches, restarts and finds the same progress.
- [ ] `Opus / Astra` `Medium` **LE-306 - Remove Russian from code and word order.** Move remaining Russian text from
  `Runtime` code and `Boot.uxml` to the table, replace glued sentences with full templates and add plural forms by
  language (Arabic has six, Chinese one). Done when a script finds no Cyrillic in runtime code and counts read correctly
  for 0, 1, 2, 5, 11 and 21.
- [ ] `Sonnet / Sol` `Medium` **LE-307 - Export and import translation batches.** `Tools/Locale-Export.py` writes
  batches of at most 50 items with id, field, Russian text, English answer and context; `Tools/Locale-Import.py` checks
  and merges
  them, reports progress by language and marks texts whose Russian source changed later. Done when a round trip without
  edits changes nothing.
  Edit in progress: the current implementation covers unit overlays only. Remaining: add other localized source
  collections after their formats are available, then run `Tools/Test-LocaleTransfer.py`.
- [ ] `Sonnet / Sol` `Medium` **LE-308 - Validate translations.** Check missing and extra ids, `{0}` placeholders, `___`
  gaps, leftover Cyrillic, unchanged English quotes, hints that reveal the answer and texts over 1.5 times the
  Russian length. Depends on LE-307. Done when one bad example of each kind fails in a tool test.
- [ ] `Opus / Astra` `Medium` **LE-309 - Write the translation guide.** `docs/LOCALIZATION.md`: a glossary of about 80
  terms (card, topic, hint, recall, milestone and grammar terms), tone, form of address per language, punctuation,
  neutral adult
  examples and how to adapt jokes. Done when all 13 languages have their own column or section.
- [ ] `Sonnet / Sol` `Medium` **LE-310 - Fonts by language and style.** Add a `lang-*` class on the app root that sets
  `--font-text`, `--font-strong`, `--font-title` and `--font-display` for every design style, and a tool that subsets
  a font to the characters used in the content. English and IPA must stay readable in every font. Depends on LE-303.
  Done when a test finds no missing glyph for each enabled language.
- [ ] `Sonnet / Sol` `Medium` **LE-311 - Stress the layout with a pseudo-language.** Add an editor-only table with 40%
  longer text and one with tall glyphs; capture every screen at 1280x720, 960x540 and 600x720 in all five styles and fix
  clipped
  controls. Depends on LE-303. Done when the overflow audit is empty.
- [ ] `Opus / Astra` `Medium` **LE-312 - Right-to-left and complex scripts.** Check Arabic joining and Hindi conjuncts
  in UI Toolkit of Unity 7000.x (Advanced Text Generator, `-unity-text-generator`, `languageDirection`).
  Mirror the layout for Arabic while English sentences, gaps and the race livery stay left-to-right. Done when a mixed
  Arabic and English lesson is captured correctly.
- [ ] `Sonnet / Sol` `Medium` **LE-313 - Line breaks for Chinese, Japanese and Korean.** Break lines without spaces,
  keep punctuation off the line start and keep Korean words whole. Check buttons, fox and character bubbles. Depends on
  LE-310. Done when
  captures of the longest 20 strings show no bad break.
- [ ] `Opus / Astra` `Medium` **LE-314 - Dictionary glosses for new languages.** Check which FreeDict/WikDict English
  pairs exist for the 13 languages, their quality and share-alike terms, and decide between import and authored glosses
  per language. Record it in `ASSETS.md`. Done when every language has a source, a license note and a sample of 50
  checked entries.
- [ ] `Sonnet / Sol` `Medium` **LE-315 - Keep the download small.** Load only the chosen language and fonts, measure the
  Android and PC build before and after two languages and set a size budget per language. Depends on LE-304 and LE-310.
  Done when
  the measurements are in `VALIDATION.md`.
- [ ] `Sonnet / Sol` `Medium` **LE-316 - Search, notifications and formats.** Dictionary and My Words search work in the
  chosen language (Arabic without vowel marks, Chinese without spaces); daily word notifications, dates and numbers
  follow it.
  Depends on LE-303. Done when tests cover Chinese, Arabic, Hindi and German.

### Steps for every language task

1. Read `docs/LOCALIZATION.md` (LE-309) and the note of the language. Export one batch of at most 50 items with
   `python Tools/Locale-Export.py --lang <lang> --batch <number> --output <file>`.
2. Translate from the Russian text and check the English answer beside it. Rewrite an explanation that compares English
   with Russian.
3. Keep ids, `{0}`, `___`, line breaks and English text exactly. A hint must not contain the answer.
4. Run `python Tools/Locale-Import.py --lang <lang> --batch <file>`, `python Tools/Validate-Content.py` and
   `python Tools/Build-Content.py --check` after each batch.
5. Do not touch Russian sources, other languages or code. An unclear source text goes into the task as a note, not into
   the translation.
6. A `Junie Lite / Luna` card ends when its listed files are complete and the three commands pass. After two failed
   checks follow the general escalation rule.

### Simplified Chinese (`zh-Hans`)

Language note: Neutral 你; short sentences; explain articles, tenses and plurals, which Chinese does not mark;
full-width punctuation, English in Latin letters.

- [ ] `Sonnet / Sol` `Medium` **LE-317 - Simplified Chinese: fonts.** Candidates from google/fonts, all OFL: text and
  buttons Noto Sans SC; titles ZCOOL KuaiLe (Anime city) and ZCOOL QingKe HuangYou (Manga, Neon, Race). Check glyphs,
  digits, English and IPA, add the license files and `ASSETS.md` records. Done when captures of all five styles
  show no empty boxes or clipped accents.
- [ ] `Sonnet / Sol` `Medium` **LE-318 - Simplified Chinese: interface.** `UIStrings.zh-Hans.json` without the `talk*`
  keys. Buttons stay as short as in Russian. Done when validation passes and Today, Practice, a lesson, Progress and
  Settings are captured at 600x720.
- [ ] `Opus / Astra` `Medium` **LE-319 - Simplified Chinese: characters and fox.** All `talk*` keys. Keep each
  character's voice and adapt wording and word-origin facts instead of translating them word for word; no shaming, hurry
  or guilt about absence. Done when no line is over
  120 characters and bubbles fit at 600x720.
- [ ] `Sonnet / Sol` `Medium` **LE-320 - Simplified Chinese: A0 and A1.** 36 units, 1,118 exercises: titles, goals,
  rules, can-do statements, prompts, contexts, hints, explanations and meanings. Done when the level reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-321 - Simplified Chinese: A2.** 38 units, 1,533 exercises, the same fields. Done when
  the level reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-322 - Simplified Chinese: B1.** 37 units, 1,779 exercises, the same fields. Done when
  the level reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-323 - Simplified Chinese: B2 and C1.** 34 units, 1,364 exercises, the same fields.
  Done when both levels report 100%.
- [ ] `Junie Lite / Luna` `Medium` **LE-324 - Simplified Chinese: picture words.** Files:
  `Content/Locales/zh-Hans/Pictures.json` only. Fill `meaning` for all 533 entries by the steps above, one or two words
  each, matching the picture topic. Do not
  change English terms or image names. Done when the import reports 533 of 533.
- [ ] `Junie Lite / Luna` `Medium` **LE-325 - Simplified Chinese: daily words.** Files:
  `Content/Locales/zh-Hans/DailyWords.json` only. Fill `meaning` for all 1,000 entries by the steps above, at most 60
  characters each. Done when the import reports 1,000 of 1,000.
- [ ] `Sonnet / Sol` `Medium` **LE-326 - Simplified Chinese: dictionary, missions and stories.** Dictionary glosses by
  the decision in LE-314; all mission goals, roles, prompts and hints; story glosses. Done when the import reports no
  missing item.
- [ ] `Sonnet / Sol` `Medium` **LE-327 - Simplified Chinese: store page.** Title, short and full description,
  screenshots with the translated app and the privacy text. No claim of a certified level or of native review. Files
  only; publishing stays with LE-216.
- [ ] `Opus / Astra` `Medium` **LE-328 - Simplified Chinese: final review.** Read 100 random items per level, all A0
  texts, hints and character lines; play one lesson per level in the Editor, capture every screen in all five styles and
  fix what is wrong. Depends on
  LE-317 to LE-327. Then enable `zh-Hans` in the language list.

### Pilot gate

- [ ] `Opus / Astra` `Medium` **LE-329 - Decide after the Chinese pilot.** Compare time, defects, build size and layout
  problems of LE-328, correct the guide, tools and the steps above and confirm or change the order of the other
  languages.
  Done when the decision is written here.

### Spanish (`es`)

Language note: Neutral Latin American Spanish with "tú"; warn about false friends (actually, embarrassed) and the
missing subject. Every task here depends on LE-329.

- [ ] `Sonnet / Sol` `Medium` **LE-330 - Spanish: fonts.** Candidates from google/fonts, all OFL: the current fonts;
  check ¿ ¡ ñ and accents in every style. Check glyphs, digits, English and IPA, add the license files and `ASSETS.md`
  records. Done when captures of all five styles
  show no empty boxes or clipped accents.
- [ ] `Sonnet / Sol` `Medium` **LE-331 - Spanish: interface.** `UIStrings.es.json` without the `talk*` keys. Buttons
  stay as short as in Russian. Done when validation passes and Today, Practice, a lesson, Progress and Settings are
  captured at 600x720.
- [ ] `Opus / Astra` `Medium` **LE-332 - Spanish: characters and fox.** All `talk*` keys. Keep each character's voice
  and adapt wording and word-origin facts instead of translating them word for word; no shaming, hurry or guilt about
  absence. Done when no line is over
  120 characters and bubbles fit at 600x720.
- [ ] `Sonnet / Sol` `Medium` **LE-333 - Spanish: A0 and A1.** 36 units, 1,118 exercises: titles, goals, rules, can-do
  statements, prompts, contexts, hints, explanations and meanings. Done when the level reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-334 - Spanish: A2.** 38 units, 1,533 exercises, the same fields. Done when the level
  reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-335 - Spanish: B1.** 37 units, 1,779 exercises, the same fields. Done when the level
  reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-336 - Spanish: B2 and C1.** 34 units, 1,364 exercises, the same fields. Done when
  both levels report 100%.
- [ ] `Junie Lite / Luna` `Medium` **LE-337 - Spanish: picture words.** Files: `Content/Locales/es/Pictures.json` only.
  Fill `meaning` for all 533 entries by the steps above, one or two words each, matching the picture topic. Do not
  change English terms or image names. Done when the import reports 533 of 533.
- [ ] `Junie Lite / Luna` `Medium` **LE-338 - Spanish: daily words.** Files: `Content/Locales/es/DailyWords.json` only.
  Fill `meaning` for all 1,000 entries by the steps above, at most 60 characters each. Done when the import reports
  1,000 of 1,000.
- [ ] `Sonnet / Sol` `Medium` **LE-339 - Spanish: dictionary, missions and stories.** Dictionary glosses by the decision
  in LE-314; all mission goals, roles, prompts and hints; story glosses. Done when the import reports no missing item.
- [ ] `Sonnet / Sol` `Medium` **LE-340 - Spanish: store page.** Title, short and full description, screenshots with the
  translated app and the privacy text. No claim of a certified level or of native review. Files only; publishing stays
  with LE-216.
- [ ] `Opus / Astra` `Medium` **LE-341 - Spanish: final review.** Read 100 random items per level, all A0 texts, hints
  and character lines; play one lesson per level in the Editor, capture every screen in all five styles and fix what is
  wrong. Depends on
  LE-330 to LE-340. Then enable `es` in the language list.

### Brazilian Portuguese (`pt-BR`)

Language note: "Você"; warn about false friends (pretend, push) and prepositions. Every task here depends on LE-329.

- [ ] `Sonnet / Sol` `Medium` **LE-342 - Brazilian Portuguese: fonts.** Candidates from google/fonts, all OFL: the
  current fonts; check ã õ ç in every style. Check glyphs, digits, English and IPA, add the license files and
  `ASSETS.md` records. Done when captures of all five styles
  show no empty boxes or clipped accents.
- [ ] `Sonnet / Sol` `Medium` **LE-343 - Brazilian Portuguese: interface.** `UIStrings.pt-BR.json` without the `talk*`
  keys. Buttons stay as short as in Russian. Done when validation passes and Today, Practice, a lesson, Progress and
  Settings are captured at 600x720.
- [ ] `Opus / Astra` `Medium` **LE-344 - Brazilian Portuguese: characters and fox.** All `talk*` keys. Keep each
  character's voice and adapt wording and word-origin facts instead of translating them word for word; no shaming, hurry
  or guilt about absence. Done when no line is over
  120 characters and bubbles fit at 600x720.
- [ ] `Sonnet / Sol` `Medium` **LE-345 - Brazilian Portuguese: A0 and A1.** 36 units, 1,118 exercises: titles, goals,
  rules, can-do statements, prompts, contexts, hints, explanations and meanings. Done when the level reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-346 - Brazilian Portuguese: A2.** 38 units, 1,533 exercises, the same fields. Done
  when the level reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-347 - Brazilian Portuguese: B1.** 37 units, 1,779 exercises, the same fields. Done
  when the level reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-348 - Brazilian Portuguese: B2 and C1.** 34 units, 1,364 exercises, the same fields.
  Done when both levels report 100%.
- [ ] `Junie Lite / Luna` `Medium` **LE-349 - Brazilian Portuguese: picture words.** Files:
  `Content/Locales/pt-BR/Pictures.json` only. Fill `meaning` for all 533 entries by the steps above, one or two words
  each, matching the picture topic. Do not
  change English terms or image names. Done when the import reports 533 of 533.
- [ ] `Junie Lite / Luna` `Medium` **LE-350 - Brazilian Portuguese: daily words.** Files:
  `Content/Locales/pt-BR/DailyWords.json` only. Fill `meaning` for all 1,000 entries by the steps above, at most 60
  characters each. Done when the import reports 1,000 of 1,000.
- [ ] `Sonnet / Sol` `Medium` **LE-351 - Brazilian Portuguese: dictionary, missions and stories.** Dictionary glosses by
  the decision in LE-314; all mission goals, roles, prompts and hints; story glosses. Done when the import reports no
  missing item.
- [ ] `Sonnet / Sol` `Medium` **LE-352 - Brazilian Portuguese: store page.** Title, short and full description,
  screenshots with the translated app and the privacy text. No claim of a certified level or of native review. Files
  only; publishing stays with LE-216.
- [ ] `Opus / Astra` `Medium` **LE-353 - Brazilian Portuguese: final review.** Read 100 random items per level, all A0
  texts, hints and character lines; play one lesson per level in the Editor, capture every screen in all five styles and
  fix what is wrong. Depends on
  LE-342 to LE-352. Then enable `pt-BR` in the language list.

### Hindi (`hi`)

Language note: "आप"; everyday Hindi with common English loans; explain articles and word order. Every task here depends
on LE-329.

- [ ] `Sonnet / Sol` `Medium` **LE-354 - Hindi: fonts.** Candidates from google/fonts, all OFL: text Noto Sans
  Devanagari or Mukta; titles Baloo 2 (Anime city), Modak (Manga), Teko or Rajdhani (Neon, Race). Check glyphs, digits,
  English and IPA, add the license files and `ASSETS.md` records. Done when captures of all five styles
  show no empty boxes or clipped accents.
- [ ] `Sonnet / Sol` `Medium` **LE-355 - Hindi: interface.** `UIStrings.hi.json` without the `talk*` keys. Buttons stay
  as short as in Russian. Done when validation passes and Today, Practice, a lesson, Progress and Settings are captured
  at 600x720.
- [ ] `Opus / Astra` `Medium` **LE-356 - Hindi: characters and fox.** All `talk*` keys. Keep each character's voice and
  adapt wording and word-origin facts instead of translating them word for word; no shaming, hurry or guilt about
  absence. Done when no line is over
  120 characters and bubbles fit at 600x720.
- [ ] `Sonnet / Sol` `Medium` **LE-357 - Hindi: A0 and A1.** 36 units, 1,118 exercises: titles, goals, rules, can-do
  statements, prompts, contexts, hints, explanations and meanings. Done when the level reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-358 - Hindi: A2.** 38 units, 1,533 exercises, the same fields. Done when the level
  reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-359 - Hindi: B1.** 37 units, 1,779 exercises, the same fields. Done when the level
  reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-360 - Hindi: B2 and C1.** 34 units, 1,364 exercises, the same fields. Done when both
  levels report 100%.
- [ ] `Junie Lite / Luna` `Medium` **LE-361 - Hindi: picture words.** Files: `Content/Locales/hi/Pictures.json` only.
  Fill `meaning` for all 533 entries by the steps above, one or two words each, matching the picture topic. Do not
  change English terms or image names. Done when the import reports 533 of 533.
- [ ] `Junie Lite / Luna` `Medium` **LE-362 - Hindi: daily words.** Files: `Content/Locales/hi/DailyWords.json` only.
  Fill `meaning` for all 1,000 entries by the steps above, at most 60 characters each. Done when the import reports
  1,000 of 1,000.
- [ ] `Sonnet / Sol` `Medium` **LE-363 - Hindi: dictionary, missions and stories.** Dictionary glosses by the decision
  in LE-314; all mission goals, roles, prompts and hints; story glosses. Done when the import reports no missing item.
- [ ] `Sonnet / Sol` `Medium` **LE-364 - Hindi: store page.** Title, short and full description, screenshots with the
  translated app and the privacy text. No claim of a certified level or of native review. Files only; publishing stays
  with LE-216.
- [ ] `Opus / Astra` `Medium` **LE-365 - Hindi: final review.** Read 100 random items per level, all A0 texts, hints and
  character lines; play one lesson per level in the Editor, capture every screen in all five styles and fix what is
  wrong. Depends on
  LE-354 to LE-364. Then enable `hi` in the language list.

### Arabic (`ar`)

Language note: Modern Standard Arabic, plain and gender-neutral where possible; explain "to be" in the present and
capital letters. Every task here depends on LE-329.

- [ ] `Sonnet / Sol` `Medium` **LE-366 - Arabic: fonts.** Candidates from google/fonts, all OFL: text Noto Sans Arabic
  or Vazirmatn; titles Rubik Arabic (Anime city), Lalezar (Manga), Changa (Neon, Race), Cairo for buttons. Check glyphs,
  digits, English and IPA, add the license files and `ASSETS.md` records. Done when captures of all five styles
  show no empty boxes or clipped accents.
- [ ] `Sonnet / Sol` `Medium` **LE-367 - Arabic: interface.** `UIStrings.ar.json` without the `talk*` keys. Buttons stay
  as short as in Russian. Done when validation passes and Today, Practice, a lesson, Progress and Settings are captured
  at 600x720.
- [ ] `Opus / Astra` `Medium` **LE-368 - Arabic: characters and fox.** All `talk*` keys. Keep each character's voice and
  adapt wording and word-origin facts instead of translating them word for word; no shaming, hurry or guilt about
  absence. Done when no line is over
  120 characters and bubbles fit at 600x720.
- [ ] `Sonnet / Sol` `Medium` **LE-369 - Arabic: A0 and A1.** 36 units, 1,118 exercises: titles, goals, rules, can-do
  statements, prompts, contexts, hints, explanations and meanings. Done when the level reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-370 - Arabic: A2.** 38 units, 1,533 exercises, the same fields. Done when the level
  reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-371 - Arabic: B1.** 37 units, 1,779 exercises, the same fields. Done when the level
  reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-372 - Arabic: B2 and C1.** 34 units, 1,364 exercises, the same fields. Done when both
  levels report 100%.
- [ ] `Junie Lite / Luna` `Medium` **LE-373 - Arabic: picture words.** Files: `Content/Locales/ar/Pictures.json` only.
  Fill `meaning` for all 533 entries by the steps above, one or two words each, matching the picture topic. Do not
  change English terms or image names. Done when the import reports 533 of 533.
- [ ] `Junie Lite / Luna` `Medium` **LE-374 - Arabic: daily words.** Files: `Content/Locales/ar/DailyWords.json` only.
  Fill `meaning` for all 1,000 entries by the steps above, at most 60 characters each. Done when the import reports
  1,000 of 1,000.
- [ ] `Sonnet / Sol` `Medium` **LE-375 - Arabic: dictionary, missions and stories.** Dictionary glosses by the decision
  in LE-314; all mission goals, roles, prompts and hints; story glosses. Done when the import reports no missing item.
- [ ] `Sonnet / Sol` `Medium` **LE-376 - Arabic: store page.** Title, short and full description, screenshots with the
  translated app and the privacy text. No claim of a certified level or of native review. Files only; publishing stays
  with LE-216.
- [ ] `Opus / Astra` `Medium` **LE-377 - Arabic: final review.** Read 100 random items per level, all A0 texts, hints
  and character lines; play one lesson per level in the Editor, capture every screen in all five styles and fix what is
  wrong. Depends on
  LE-366 to LE-376. Then enable `ar` in the language list.

### Indonesian (`id`)

Language note: "Kamu"; explain tenses, plurals and he/she, which Indonesian does not mark. Every task here depends on
LE-329.

- [ ] `Sonnet / Sol` `Medium` **LE-378 - Indonesian: fonts.** Candidates from google/fonts, all OFL: the current fonts.
  Check glyphs, digits, English and IPA, add the license files and `ASSETS.md` records. Done when captures of all five
  styles
  show no empty boxes or clipped accents.
- [ ] `Sonnet / Sol` `Medium` **LE-379 - Indonesian: interface.** `UIStrings.id.json` without the `talk*` keys. Buttons
  stay as short as in Russian. Done when validation passes and Today, Practice, a lesson, Progress and Settings are
  captured at 600x720.
- [ ] `Opus / Astra` `Medium` **LE-380 - Indonesian: characters and fox.** All `talk*` keys. Keep each character's voice
  and adapt wording and word-origin facts instead of translating them word for word; no shaming, hurry or guilt about
  absence. Done when no line is over
  120 characters and bubbles fit at 600x720.
- [ ] `Sonnet / Sol` `Medium` **LE-381 - Indonesian: A0 and A1.** 36 units, 1,118 exercises: titles, goals, rules,
  can-do statements, prompts, contexts, hints, explanations and meanings. Done when the level reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-382 - Indonesian: A2.** 38 units, 1,533 exercises, the same fields. Done when the
  level reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-383 - Indonesian: B1.** 37 units, 1,779 exercises, the same fields. Done when the
  level reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-384 - Indonesian: B2 and C1.** 34 units, 1,364 exercises, the same fields. Done when
  both levels report 100%.
- [ ] `Junie Lite / Luna` `Medium` **LE-385 - Indonesian: picture words.** Files: `Content/Locales/id/Pictures.json`
  only. Fill `meaning` for all 533 entries by the steps above, one or two words each, matching the picture topic. Do not
  change English terms or image names. Done when the import reports 533 of 533.
- [ ] `Junie Lite / Luna` `Medium` **LE-386 - Indonesian: daily words.** Files: `Content/Locales/id/DailyWords.json`
  only. Fill `meaning` for all 1,000 entries by the steps above, at most 60 characters each. Done when the import
  reports 1,000 of 1,000.
- [ ] `Sonnet / Sol` `Medium` **LE-387 - Indonesian: dictionary, missions and stories.** Dictionary glosses by the
  decision in LE-314; all mission goals, roles, prompts and hints; story glosses. Done when the import reports no
  missing item.
- [ ] `Sonnet / Sol` `Medium` **LE-388 - Indonesian: store page.** Title, short and full description, screenshots with
  the translated app and the privacy text. No claim of a certified level or of native review. Files only; publishing
  stays with LE-216.
- [ ] `Opus / Astra` `Medium` **LE-389 - Indonesian: final review.** Read 100 random items per level, all A0 texts,
  hints and character lines; play one lesson per level in the Editor, capture every screen in all five styles and fix
  what is wrong. Depends on
  LE-378 to LE-388. Then enable `id` in the language list.

### Turkish (`tr`)

Language note: "Sen"; explain word order, articles and prepositions against suffixes. Every task here depends on LE-329.

- [ ] `Sonnet / Sol` `Medium` **LE-390 - Turkish: fonts.** Candidates from google/fonts, all OFL: the current fonts;
  check İ ı ğ ş and upper case. Check glyphs, digits, English and IPA, add the license files and `ASSETS.md` records.
  Done when captures of all five styles
  show no empty boxes or clipped accents.
- [ ] `Sonnet / Sol` `Medium` **LE-391 - Turkish: interface.** `UIStrings.tr.json` without the `talk*` keys. Buttons
  stay as short as in Russian. Done when validation passes and Today, Practice, a lesson, Progress and Settings are
  captured at 600x720.
- [ ] `Opus / Astra` `Medium` **LE-392 - Turkish: characters and fox.** All `talk*` keys. Keep each character's voice
  and adapt wording and word-origin facts instead of translating them word for word; no shaming, hurry or guilt about
  absence. Done when no line is over
  120 characters and bubbles fit at 600x720.
- [ ] `Sonnet / Sol` `Medium` **LE-393 - Turkish: A0 and A1.** 36 units, 1,118 exercises: titles, goals, rules, can-do
  statements, prompts, contexts, hints, explanations and meanings. Done when the level reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-394 - Turkish: A2.** 38 units, 1,533 exercises, the same fields. Done when the level
  reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-395 - Turkish: B1.** 37 units, 1,779 exercises, the same fields. Done when the level
  reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-396 - Turkish: B2 and C1.** 34 units, 1,364 exercises, the same fields. Done when
  both levels report 100%.
- [ ] `Junie Lite / Luna` `Medium` **LE-397 - Turkish: picture words.** Files: `Content/Locales/tr/Pictures.json` only.
  Fill `meaning` for all 533 entries by the steps above, one or two words each, matching the picture topic. Do not
  change English terms or image names. Done when the import reports 533 of 533.
- [ ] `Junie Lite / Luna` `Medium` **LE-398 - Turkish: daily words.** Files: `Content/Locales/tr/DailyWords.json` only.
  Fill `meaning` for all 1,000 entries by the steps above, at most 60 characters each. Done when the import reports
  1,000 of 1,000.
- [ ] `Sonnet / Sol` `Medium` **LE-399 - Turkish: dictionary, missions and stories.** Dictionary glosses by the decision
  in LE-314; all mission goals, roles, prompts and hints; story glosses. Done when the import reports no missing item.
- [ ] `Sonnet / Sol` `Medium` **LE-400 - Turkish: store page.** Title, short and full description, screenshots with the
  translated app and the privacy text. No claim of a certified level or of native review. Files only; publishing stays
  with LE-216.
- [ ] `Opus / Astra` `Medium` **LE-401 - Turkish: final review.** Read 100 random items per level, all A0 texts, hints
  and character lines; play one lesson per level in the Editor, capture every screen in all five styles and fix what is
  wrong. Depends on
  LE-390 to LE-400. Then enable `tr` in the language list.

### Japanese (`ja`)

Language note: です/ます; kanji of everyday level; explain articles, plurals and subjects. Every task here depends on
LE-329.

- [ ] `Sonnet / Sol` `Medium` **LE-402 - Japanese: fonts.** Candidates from google/fonts, all OFL: text M PLUS Rounded
  1c or Noto Sans JP; titles RocknRoll One (Anime city), Dela Gothic One (Manga), Reggae One (Neon, Race). Check glyphs,
  digits, English and IPA, add the license files and `ASSETS.md` records. Done when captures of all five styles
  show no empty boxes or clipped accents.
- [ ] `Sonnet / Sol` `Medium` **LE-403 - Japanese: interface.** `UIStrings.ja.json` without the `talk*` keys. Buttons
  stay as short as in Russian. Done when validation passes and Today, Practice, a lesson, Progress and Settings are
  captured at 600x720.
- [ ] `Opus / Astra` `Medium` **LE-404 - Japanese: characters and fox.** All `talk*` keys. Keep each character's voice
  and adapt wording and word-origin facts instead of translating them word for word; no shaming, hurry or guilt about
  absence. Done when no line is over
  120 characters and bubbles fit at 600x720.
- [ ] `Sonnet / Sol` `Medium` **LE-405 - Japanese: A0 and A1.** 36 units, 1,118 exercises: titles, goals, rules, can-do
  statements, prompts, contexts, hints, explanations and meanings. Done when the level reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-406 - Japanese: A2.** 38 units, 1,533 exercises, the same fields. Done when the level
  reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-407 - Japanese: B1.** 37 units, 1,779 exercises, the same fields. Done when the level
  reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-408 - Japanese: B2 and C1.** 34 units, 1,364 exercises, the same fields. Done when
  both levels report 100%.
- [ ] `Junie Lite / Luna` `Medium` **LE-409 - Japanese: picture words.** Files: `Content/Locales/ja/Pictures.json` only.
  Fill `meaning` for all 533 entries by the steps above, one or two words each, matching the picture topic. Do not
  change English terms or image names. Done when the import reports 533 of 533.
- [ ] `Junie Lite / Luna` `Medium` **LE-410 - Japanese: daily words.** Files: `Content/Locales/ja/DailyWords.json` only.
  Fill `meaning` for all 1,000 entries by the steps above, at most 60 characters each. Done when the import reports
  1,000 of 1,000.
- [ ] `Sonnet / Sol` `Medium` **LE-411 - Japanese: dictionary, missions and stories.** Dictionary glosses by the
  decision in LE-314; all mission goals, roles, prompts and hints; story glosses. Done when the import reports no
  missing item.
- [ ] `Sonnet / Sol` `Medium` **LE-412 - Japanese: store page.** Title, short and full description, screenshots with the
  translated app and the privacy text. No claim of a certified level or of native review. Files only; publishing stays
  with LE-216.
- [ ] `Opus / Astra` `Medium` **LE-413 - Japanese: final review.** Read 100 random items per level, all A0 texts, hints
  and character lines; play one lesson per level in the Editor, capture every screen in all five styles and fix what is
  wrong. Depends on
  LE-402 to LE-412. Then enable `ja` in the language list.

### Korean (`ko`)

Language note: 해요 style; explain articles, prepositions and word order. Every task here depends on LE-329.

- [ ] `Sonnet / Sol` `Medium` **LE-414 - Korean: fonts.** Candidates from google/fonts, all OFL: text Noto Sans KR;
  titles Jua (Anime city), Black Han Sans (Manga), Do Hyeon (Neon, Race). Check glyphs, digits, English and IPA, add the
  license files and `ASSETS.md` records. Done when captures of all five styles
  show no empty boxes or clipped accents.
- [ ] `Sonnet / Sol` `Medium` **LE-415 - Korean: interface.** `UIStrings.ko.json` without the `talk*` keys. Buttons stay
  as short as in Russian. Done when validation passes and Today, Practice, a lesson, Progress and Settings are captured
  at 600x720.
- [ ] `Opus / Astra` `Medium` **LE-416 - Korean: characters and fox.** All `talk*` keys. Keep each character's voice and
  adapt wording and word-origin facts instead of translating them word for word; no shaming, hurry or guilt about
  absence. Done when no line is over
  120 characters and bubbles fit at 600x720.
- [ ] `Sonnet / Sol` `Medium` **LE-417 - Korean: A0 and A1.** 36 units, 1,118 exercises: titles, goals, rules, can-do
  statements, prompts, contexts, hints, explanations and meanings. Done when the level reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-418 - Korean: A2.** 38 units, 1,533 exercises, the same fields. Done when the level
  reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-419 - Korean: B1.** 37 units, 1,779 exercises, the same fields. Done when the level
  reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-420 - Korean: B2 and C1.** 34 units, 1,364 exercises, the same fields. Done when both
  levels report 100%.
- [ ] `Junie Lite / Luna` `Medium` **LE-421 - Korean: picture words.** Files: `Content/Locales/ko/Pictures.json` only.
  Fill `meaning` for all 533 entries by the steps above, one or two words each, matching the picture topic. Do not
  change English terms or image names. Done when the import reports 533 of 533.
- [ ] `Junie Lite / Luna` `Medium` **LE-422 - Korean: daily words.** Files: `Content/Locales/ko/DailyWords.json` only.
  Fill `meaning` for all 1,000 entries by the steps above, at most 60 characters each. Done when the import reports
  1,000 of 1,000.
- [ ] `Sonnet / Sol` `Medium` **LE-423 - Korean: dictionary, missions and stories.** Dictionary glosses by the decision
  in LE-314; all mission goals, roles, prompts and hints; story glosses. Done when the import reports no missing item.
- [ ] `Sonnet / Sol` `Medium` **LE-424 - Korean: store page.** Title, short and full description, screenshots with the
  translated app and the privacy text. No claim of a certified level or of native review. Files only; publishing stays
  with LE-216.
- [ ] `Opus / Astra` `Medium` **LE-425 - Korean: final review.** Read 100 random items per level, all A0 texts, hints
  and character lines; play one lesson per level in the Editor, capture every screen in all five styles and fix what is
  wrong. Depends on
  LE-414 to LE-424. Then enable `ko` in the language list.

### Vietnamese (`vi`)

Language note: "Bạn"; stacked accents must not be clipped; explain tenses and word endings. Every task here depends on
LE-329.

- [ ] `Sonnet / Sol` `Medium` **LE-426 - Vietnamese: fonts.** Candidates from google/fonts, all OFL: text Be Vietnam Pro
  or Inter; titles Dela Gothic One (Manga), Tektur (Neon), Exo 2 (Race) and Nunito instead of Rubik, which has no
  Vietnamese. Check glyphs, digits, English and IPA, add the license files and `ASSETS.md` records. Done when captures
  of all five styles
  show no empty boxes or clipped accents.
- [ ] `Sonnet / Sol` `Medium` **LE-427 - Vietnamese: interface.** `UIStrings.vi.json` without the `talk*` keys. Buttons
  stay as short as in Russian. Done when validation passes and Today, Practice, a lesson, Progress and Settings are
  captured at 600x720.
- [ ] `Opus / Astra` `Medium` **LE-428 - Vietnamese: characters and fox.** All `talk*` keys. Keep each character's voice
  and adapt wording and word-origin facts instead of translating them word for word; no shaming, hurry or guilt about
  absence. Done when no line is over
  120 characters and bubbles fit at 600x720.
- [ ] `Sonnet / Sol` `Medium` **LE-429 - Vietnamese: A0 and A1.** 36 units, 1,118 exercises: titles, goals, rules,
  can-do statements, prompts, contexts, hints, explanations and meanings. Done when the level reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-430 - Vietnamese: A2.** 38 units, 1,533 exercises, the same fields. Done when the
  level reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-431 - Vietnamese: B1.** 37 units, 1,779 exercises, the same fields. Done when the
  level reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-432 - Vietnamese: B2 and C1.** 34 units, 1,364 exercises, the same fields. Done when
  both levels report 100%.
- [ ] `Junie Lite / Luna` `Medium` **LE-433 - Vietnamese: picture words.** Files: `Content/Locales/vi/Pictures.json`
  only. Fill `meaning` for all 533 entries by the steps above, one or two words each, matching the picture topic. Do not
  change English terms or image names. Done when the import reports 533 of 533.
- [ ] `Junie Lite / Luna` `Medium` **LE-434 - Vietnamese: daily words.** Files: `Content/Locales/vi/DailyWords.json`
  only. Fill `meaning` for all 1,000 entries by the steps above, at most 60 characters each. Done when the import
  reports 1,000 of 1,000.
- [ ] `Sonnet / Sol` `Medium` **LE-435 - Vietnamese: dictionary, missions and stories.** Dictionary glosses by the
  decision in LE-314; all mission goals, roles, prompts and hints; story glosses. Done when the import reports no
  missing item.
- [ ] `Sonnet / Sol` `Medium` **LE-436 - Vietnamese: store page.** Title, short and full description, screenshots with
  the translated app and the privacy text. No claim of a certified level or of native review. Files only; publishing
  stays with LE-216.
- [ ] `Opus / Astra` `Medium` **LE-437 - Vietnamese: final review.** Read 100 random items per level, all A0 texts,
  hints and character lines; play one lesson per level in the Editor, capture every screen in all five styles and fix
  what is wrong. Depends on
  LE-426 to LE-436. Then enable `vi` in the language list.

### French (`fr`)

Language note: "Vous"; warn about false friends (library, actually) and present perfect against passé composé. Every
task here depends on LE-329.

- [ ] `Sonnet / Sol` `Medium` **LE-438 - French: fonts.** Candidates from google/fonts, all OFL: the current fonts;
  check œ, « » and the narrow space before ; : ! ?. Check glyphs, digits, English and IPA, add the license files and
  `ASSETS.md` records. Done when captures of all five styles
  show no empty boxes or clipped accents.
- [ ] `Sonnet / Sol` `Medium` **LE-439 - French: interface.** `UIStrings.fr.json` without the `talk*` keys. Buttons stay
  as short as in Russian. Done when validation passes and Today, Practice, a lesson, Progress and Settings are captured
  at 600x720.
- [ ] `Opus / Astra` `Medium` **LE-440 - French: characters and fox.** All `talk*` keys. Keep each character's voice and
  adapt wording and word-origin facts instead of translating them word for word; no shaming, hurry or guilt about
  absence. Done when no line is over
  120 characters and bubbles fit at 600x720.
- [ ] `Sonnet / Sol` `Medium` **LE-441 - French: A0 and A1.** 36 units, 1,118 exercises: titles, goals, rules, can-do
  statements, prompts, contexts, hints, explanations and meanings. Done when the level reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-442 - French: A2.** 38 units, 1,533 exercises, the same fields. Done when the level
  reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-443 - French: B1.** 37 units, 1,779 exercises, the same fields. Done when the level
  reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-444 - French: B2 and C1.** 34 units, 1,364 exercises, the same fields. Done when both
  levels report 100%.
- [ ] `Junie Lite / Luna` `Medium` **LE-445 - French: picture words.** Files: `Content/Locales/fr/Pictures.json` only.
  Fill `meaning` for all 533 entries by the steps above, one or two words each, matching the picture topic. Do not
  change English terms or image names. Done when the import reports 533 of 533.
- [ ] `Junie Lite / Luna` `Medium` **LE-446 - French: daily words.** Files: `Content/Locales/fr/DailyWords.json` only.
  Fill `meaning` for all 1,000 entries by the steps above, at most 60 characters each. Done when the import reports
  1,000 of 1,000.
- [ ] `Sonnet / Sol` `Medium` **LE-447 - French: dictionary, missions and stories.** Dictionary glosses by the decision
  in LE-314; all mission goals, roles, prompts and hints; story glosses. Done when the import reports no missing item.
- [ ] `Sonnet / Sol` `Medium` **LE-448 - French: store page.** Title, short and full description, screenshots with the
  translated app and the privacy text. No claim of a certified level or of native review. Files only; publishing stays
  with LE-216.
- [ ] `Opus / Astra` `Medium` **LE-449 - French: final review.** Read 100 random items per level, all A0 texts, hints
  and character lines; play one lesson per level in the Editor, capture every screen in all five styles and fix what is
  wrong. Depends on
  LE-438 to LE-448. Then enable `fr` in the language list.

### German (`de`)

Language note: "Du"; warn about false friends (become, gift) and word order. Every task here depends on LE-329.

- [ ] `Sonnet / Sol` `Medium` **LE-450 - German: fonts.** Candidates from google/fonts, all OFL: the current fonts; long
  compounds need care in buttons. Check glyphs, digits, English and IPA, add the license files and `ASSETS.md` records.
  Done when captures of all five styles
  show no empty boxes or clipped accents.
- [ ] `Sonnet / Sol` `Medium` **LE-451 - German: interface.** `UIStrings.de.json` without the `talk*` keys. Buttons stay
  as short as in Russian. Done when validation passes and Today, Practice, a lesson, Progress and Settings are captured
  at 600x720.
- [ ] `Opus / Astra` `Medium` **LE-452 - German: characters and fox.** All `talk*` keys. Keep each character's voice and
  adapt wording and word-origin facts instead of translating them word for word; no shaming, hurry or guilt about
  absence. Done when no line is over
  120 characters and bubbles fit at 600x720.
- [ ] `Sonnet / Sol` `Medium` **LE-453 - German: A0 and A1.** 36 units, 1,118 exercises: titles, goals, rules, can-do
  statements, prompts, contexts, hints, explanations and meanings. Done when the level reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-454 - German: A2.** 38 units, 1,533 exercises, the same fields. Done when the level
  reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-455 - German: B1.** 37 units, 1,779 exercises, the same fields. Done when the level
  reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-456 - German: B2 and C1.** 34 units, 1,364 exercises, the same fields. Done when both
  levels report 100%.
- [ ] `Junie Lite / Luna` `Medium` **LE-457 - German: picture words.** Files: `Content/Locales/de/Pictures.json` only.
  Fill `meaning` for all 533 entries by the steps above, one or two words each, matching the picture topic. Do not
  change English terms or image names. Done when the import reports 533 of 533.
- [ ] `Junie Lite / Luna` `Medium` **LE-458 - German: daily words.** Files: `Content/Locales/de/DailyWords.json` only.
  Fill `meaning` for all 1,000 entries by the steps above, at most 60 characters each. Done when the import reports
  1,000 of 1,000.
- [ ] `Sonnet / Sol` `Medium` **LE-459 - German: dictionary, missions and stories.** Dictionary glosses by the decision
  in LE-314; all mission goals, roles, prompts and hints; story glosses. Done when the import reports no missing item.
- [ ] `Sonnet / Sol` `Medium` **LE-460 - German: store page.** Title, short and full description, screenshots with the
  translated app and the privacy text. No claim of a certified level or of native review. Files only; publishing stays
  with LE-216.
- [ ] `Opus / Astra` `Medium` **LE-461 - German: final review.** Read 100 random items per level, all A0 texts, hints
  and character lines; play one lesson per level in the Editor, capture every screen in all five styles and fix what is
  wrong. Depends on
  LE-450 to LE-460. Then enable `de` in the language list.

### Italian (`it`)

Language note: "Tu"; warn about false friends (parents, argument), articles and the missing subject. Every task here
depends on LE-329.

- [ ] `Sonnet / Sol` `Medium` **LE-462 - Italian: fonts.** Candidates from google/fonts, all OFL: the current fonts.
  Check glyphs, digits, English and IPA, add the license files and `ASSETS.md` records. Done when captures of all five
  styles
  show no empty boxes or clipped accents.
- [ ] `Sonnet / Sol` `Medium` **LE-463 - Italian: interface.** `UIStrings.it.json` without the `talk*` keys. Buttons
  stay as short as in Russian. Done when validation passes and Today, Practice, a lesson, Progress and Settings are
  captured at 600x720.
- [ ] `Opus / Astra` `Medium` **LE-464 - Italian: characters and fox.** All `talk*` keys. Keep each character's voice
  and adapt wording and word-origin facts instead of translating them word for word; no shaming, hurry or guilt about
  absence. Done when no line is over
  120 characters and bubbles fit at 600x720.
- [ ] `Sonnet / Sol` `Medium` **LE-465 - Italian: A0 and A1.** 36 units, 1,118 exercises: titles, goals, rules, can-do
  statements, prompts, contexts, hints, explanations and meanings. Done when the level reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-466 - Italian: A2.** 38 units, 1,533 exercises, the same fields. Done when the level
  reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-467 - Italian: B1.** 37 units, 1,779 exercises, the same fields. Done when the level
  reports 100%.
- [ ] `Sonnet / Sol` `Medium` **LE-468 - Italian: B2 and C1.** 34 units, 1,364 exercises, the same fields. Done when
  both levels report 100%.
- [ ] `Junie Lite / Luna` `Medium` **LE-469 - Italian: picture words.** Files: `Content/Locales/it/Pictures.json` only.
  Fill `meaning` for all 533 entries by the steps above, one or two words each, matching the picture topic. Do not
  change English terms or image names. Done when the import reports 533 of 533.
- [ ] `Junie Lite / Luna` `Medium` **LE-470 - Italian: daily words.** Files: `Content/Locales/it/DailyWords.json` only.
  Fill `meaning` for all 1,000 entries by the steps above, at most 60 characters each. Done when the import reports
  1,000 of 1,000.
- [ ] `Sonnet / Sol` `Medium` **LE-471 - Italian: dictionary, missions and stories.** Dictionary glosses by the decision
  in LE-314; all mission goals, roles, prompts and hints; story glosses. Done when the import reports no missing item.
- [ ] `Sonnet / Sol` `Medium` **LE-472 - Italian: store page.** Title, short and full description, screenshots with the
  translated app and the privacy text. No claim of a certified level or of native review. Files only; publishing stays
  with LE-216.
- [ ] `Opus / Astra` `Medium` **LE-473 - Italian: final review.** Read 100 random items per level, all A0 texts, hints
  and character lines; play one lesson per level in the Editor, capture every screen in all five styles and fix what is
  wrong. Depends on
  LE-462 to LE-472. Then enable `it` in the language list.

## References

| Concern                                          | Source                                                                                   |
|--------------------------------------------------|------------------------------------------------------------------------------------------|
| Product, curriculum, learning and feedback rules | [GDD](02_GDD.md), [learning design](03_LEARNING_DESIGN.md)                               |
| Outcomes and course gaps                         | [Course outcome matrix](COURSE_OUTCOME_MATRIX.md)                                        |
| Lesson format and templates                      | [Content specification](04_CONTENT_SPEC.md), [templates](CONTENT_AUTHORING_TEMPLATES.md) |
| Screens and interaction                          | [UX and UI](05_UX_UI.md)                                                                 |
| Architecture                                     | [Technical design](06_TECH_DESIGN.md)                                                    |
| Scope, checks, assets                            | [Roadmap](07_ROADMAP.md), [validation](VALIDATION.md), [assets](ASSETS.md)               |