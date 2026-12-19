# RD_LearnEnglish — Project Documentation

Date: 19 December 2026. The working product name is English Everyday; the project remains RD_LearnEnglish.

## Document guide

1. `02_GDD.md` — product, curriculum and learning rules.
2. `03_LEARNING_DESIGN.md` — learning method, evidence and review scheduling.
3. `04_CONTENT_SPEC.md` — content format and validation workflow; `CONTENT_AUTHORING_TEMPLATES.md` contains current-schema templates and publication rules.
4. `05_UX_UI.md` — screens, navigation, states and feedback.
5. `06_TECH_DESIGN.md` — architecture, data, persistence, audio and testing.
6. `07_ROADMAP.md` — milestones and implemented-versus-planned scope.
7. `TASKS.md` — single entry point for task groups and links to the relevant design and implementation documents.
8. `09_FULL_BACKLOG.md` — complete ordered queue, stable LE IDs, current statuses and detailed acceptance criteria.
9. `VALIDATION.md` — checks actually run, results and limitations.
10. `ASSETS.md` — provenance, attribution and licensing.
11. Real personal-save recovery is outside current scope; LE-003/LE-120 are closed with evidence waived. Automated persistence checks use synthetic fixtures under `LE-003/fixtures/`.

Product and design documents describe intended behavior; `TASKS.md` is the task entry point, while implementation status belongs in `07_ROADMAP.md` and `09_FULL_BACKLOG.md`. The latest 19 December validator reports 145 units and 3,170 exercises, including 106 draft, 15 structurally validated and 24 reviewed units. Editorial review is not required for publication or course completion. Structural checks do not establish course completeness, learner outcomes, audible playback or license compliance. No active task depends on user-supplied data, participant trials or physical-device checks; waivers do not imply those checks passed. Actual checks and unrun validation are recorded in `VALIDATION.md`.

## Product direction

Keep the existing UI Toolkit, RD.Save, RD.Audio, RD.Localization, RD.SceneFlow and assembly structure. Do not replace working modules for aesthetic reasons. The core course path is A1–B2; the current MVP is a limited pilot, not a complete course. C1 is an optional extension. PC is the current local verification target; Android implementation exists, but physical-device behavior is unverified and is not an active task gate. The base version is offline-first and requires no server, paid API, account or cloud sync.

## Learning references

- Council of Europe, CEFR: https://www.coe.int/en/web/portfolio/the-common-european-framework-of-reference-for-languages-learning-teaching-assessment-cefr/ — communicative goals and separate language activities; the app does not certify CEFR proficiency.
- Paul Nation, Best Practice in Vocabulary Teaching and Learning: https://www.cambridge.org/core/books/abs/methodology-in-language-teaching/best-practice-in-vocabulary-teaching-and-learning/DB2CDA1901F8974EA424E745D05AA505 — balancing comprehensible input, output, focused learning and fluency.
- Rice & Tokowicz, A Review of Laboratory Studies of Adult Second Language Vocabulary Training: https://www.cambridge.org/core/journals/studies-in-second-language-acquisition/article/abs/review-of-laboratory-studies-of-adult-second-language-vocabulary-training/18F0A5D1FFC829CE05931B2EEE83124A — spacing, retrieval and form–meaning links.

Planning quantities, review intervals, mastery thresholds and content sizes are initial engineering hypotheses. Learner trials and user confirmation of delayed recall/transfer are out of scope; automated checks must not be described as learner evidence.
