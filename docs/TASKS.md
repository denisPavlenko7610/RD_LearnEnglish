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

## P2 — UX and accessibility

- [ ] **LE-179 - Contrast audit** of all themes with measured ratios of at least 4.5:1 for body text.
- [ ] **LE-180 - Narrow 600x720 captures of every screen in every theme** with no clipped controls.

## P2 — Tests, tooling and structure

- [ ] **LE-181 - Fixed clock in PlayMode tests**, including a Monday boundary.
- [ ] **LE-182 - Run Unity EditMode in CI**, or record the required local gate in `VALIDATION.md`.
- [ ] **LE-183 - Make the CI whitespace check compare against the merge base**; it checks nothing on a clean checkout.
- [ ] **LE-184 - Move lesson flow and done screens out of `EverydayView`** (about 1,500 lines; target below 700).
- [ ] **LE-185 - Split `LessonSession`** (about 1,200 lines): one repair-insertion method, separate restore and
  checkpoint construction, unchanged behavior tests.
- [ ] **LE-186 - Add validator rules for text defects** (doubled punctuation, lowercase example sentences, wiki markup,
  prompt/context duplicates, duplicate unit titles), each with a negative fixture.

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

## P2 — Licensing

- [ ] **LE-207 - Ship the CMUdict notice** in the Player (Settings credits), with a test.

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
