# Roadmap

[Tasks](TASKS.md) is the work entry point. The [backlog](09_FULL_BACKLOG.md) records individual tasks and
scope decisions. [Validation](VALIDATION.md) records executed checks and current limits.

## Implemented scope

- The offline PC app continues authored lessons in course order, with starting-level selection and a topic skip on Today.
  Progress shows a compact map of topic tiles, skill evidence and weekly review.
  Practice remains a separate catalog. Personal vocabulary is an optional Practice utility, not a primary navigation section.
- The dictionary and optional personal vocabulary integrate system pronunciation where available. Android also has
  opt-in local daily-word reminders. Audio output and physical Android device behavior have separate verification limits.
- The current text course has 145 units (A0 7, A1–B2 132, C1 preview 6), plus 21 missions and 12 stories. [The course outcome matrix](COURSE_OUTCOME_MATRIX.md) records the remaining gaps.

## Planned scope

- The [GDD course gate](02_GDD.md#full-a1b2-course-completion-gate) defines the full A1-B2 course.
  The current catalogue has partial written and reading coverage and gaps in listening and speaking.
- Listening and assessed speech remain outside current task and release scope under LE-126.
  Optional AI conversation and automatic speech recognition remain deferred under the technical design decisions.
- Editorial review is optional. Participant trials and physical-device checks are outside the current work queue.
  [Validation](VALIDATION.md) records which checks have actually run.

## Delivery plan

Phases follow risk: first what makes learning wrong, then daily use, then breadth. Phase 1 is implemented;
[Tasks](TASKS.md) holds the details and acceptance of each item.

| Phase | Goal | Tasks | Exit condition |
|---|---|---|---|
| 1. Reliable learning flow | Today moves through the course at the right level with a bearable review load | LE-218 to LE-228 | Content gate is green; the 90-day simulation meets the documented route, level and backlog rules |
| 2. Daily use | The first minute, a lesson and its end are clear on PC and touch | LE-180, LE-229 to LE-244, LE-282 to LE-290 | Every screen is captured at 1280x720, 960x540 and 600x720 with no clipped controls; focused PlayMode tests pass |
| 2A. Interesting practice | Each lesson changes activity and uses English in small human situations | LE-201, LE-256 to LE-259, LE-263, LE-268 to LE-281 | Every A2-B2 topic has at least five formats and two situations; no instruction repeats more than three times in a row |
| 3. Visual design | One coherent, readable look | LE-245 to LE-249 | Tokens documented and used; contrast stays at 4.5:1 or higher in all themes |
| 4. Honest exercises | Cards test recall and explain mistakes | LE-186, LE-188 to LE-198, LE-201, LE-204 to LE-206, LE-254, LE-258 to LE-261 | Validator rules cover each fixed defect class |
| 5. Course breadth | Balanced A1-B2 reading, writing and topics | LE-199, LE-200, LE-202, LE-203, LE-255 to LE-257, LE-262, LE-263 | The outcome matrix is updated from evidence; listening and speaking remain gaps |
| 6. Structure and speed | Safe changes and measured performance | LE-181, LE-184 to LE-185, LE-209 to LE-215, LE-250 to LE-253 | Behavior tests are unchanged; before and after measurements are recorded |
| 7. Release | A truthful store release | LE-207, LE-216, LE-264 to LE-265 | Store, privacy and in-app statements match the released build |
| 8. Languages | The course explains English in 13 more languages | LE-301 to LE-473 | The Chinese pilot passes its gate; each enabled language is complete and captured in every design style |

### New look and companion

Done on 23 December 2026: modern anime style with dialogue partners (LE-300), ten themes, the fox companion, milestones, theme of the week, sounds and effects (LE-294 to
LE-297). Real-device performance, battery use and sound balance are not checked.

Done on 25 December 2026: one companion at a time with stories instead of tips (LE-476). The pilot
adventure "Station Aurora" (food, A1) has six episodes where the learner is the hero (LE-477, LE-478, LE-480 to LE-482, LE-484).
Done on 28 December 2026: all 15 hosts tell four three-part stories across exercise cards (LE-501).
Done on 28 December 2026: companions can tell stories matched to the exercise theme (LE-502).
Done on 28 December 2026: Selma and Hugo join the lesson rail (LE-509).
Done on 29 December 2026: the [season plan](SEASON_PLAN.md) places all 145 topics (LE-488).
Done on 30 December 2026: Practice shows a shelf of seasons (LE-487).
Planned: owner review of the pilot, more seasons (LE-479, LE-485, LE-486, LE-489 to LE-497, LE-522), and further host features (LE-498, LE-499, LE-504 to LE-508, LE-510 to LE-514, LE-520).

### Phase 2A order

1. **Done in the first slice:** recognition before recall, matching at every level, 68 situational replies, and the
   run limit (LE-258, LE-268 to LE-271).
2. **Next, no new mechanics:** finish the scenes (LE-272), check every generated choice (LE-273), extend the shared
   plot from the six pilot topics (LE-274, done) to the others (LE-516, LE-517) and mix formats across a whole Today plan (LE-275, done).
3. **New mechanics, one at a time:** find the mistake (LE-276), put a conversation in order (LE-277, done), picture choices for
   beginners (LE-278), a short text with several gaps (LE-279, done for A2; B1 and B2 texts follow in LE-528). Each needs a GDD rule, authored UXML, keyboard and touch
   input, save and resume behavior and tests before content is written for it.
4. **Deeper tasks:** rewrite for a new tone or tense (LE-280) and a closing real-life task per topic (LE-281), together
   with reading (LE-256), stories with consequences (LE-257) and missions beyond work (LE-263).

Phase 1 comes first. Phases 2, 2A and 4 can then run in parallel, because they touch different files. Phase 3 follows the
layout changes of phase 2, new content in phase 5 follows the rules set in phase 4, and LE-184 and LE-185 are best done
between phases rather than during them. LE-264 blocks any release that contains ads.

## Technical acceptance

Compile on the target Unity version, run the affected content and Unity tests, and verify the applicable Player build
and offline flows. Use isolated saves and preserve the handling of failed writes and unsupported files. Record check
results and any limits in [Validation](VALIDATION.md).
