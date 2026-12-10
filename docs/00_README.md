# RD_LearnEnglish — Project Documentation

Date: 10 December 2026. The working product name is English Everyday; the project remains RD_LearnEnglish.

## Document guide

1. `02_GDD.md` — product, curriculum and learning rules.
2. `03_LEARNING_DESIGN.md` — learning method, evidence and review scheduling.
3. `04_CONTENT_SPEC.md` — content format and editorial workflow.
4. `05_UX_UI.md` — screens, navigation, states and feedback.
5. `06_TECH_DESIGN.md` — architecture, data, persistence, audio and testing.
6. `07_ROADMAP.md` — milestones and implemented-versus-planned scope.
7. `09_FULL_BACKLOG.md` — active tasks and acceptance criteria; LE-003 is blocked and LE-051 is next.
8. `VALIDATION.md` — checks actually run, results and limitations.
9. `ASSETS.md` — provenance, attribution and licensing.
10. LE-003 real-save recovery remains blocked until the missing settings source is available; synthetic fixtures are under `LE-003/fixtures/`.
11. `LE-004_CONTENT_INVENTORY.md` — dated static content inventory and its limitations.

Product and design documents describe intended behavior; implementation status belongs in `07_ROADMAP.md` and `09_FULL_BACKLOG.md`. The 8 December 2026 static inventory records 103 units and 2,828 exercises, with every unit marked `draft`; file presence does not establish content quality, audible playback, native-speaker review or license compliance. Actual checks and unrun validation are recorded in `VALIDATION.md`.

## Product direction

Keep the existing UI Toolkit, RD.Save, RD.Audio, RD.Localization, RD.SceneFlow and assembly structure. Do not replace working modules for aesthetic reasons. The core course path is A1–B2; the current MVP is a limited pilot, not a complete course. C1 is an optional extension. Target platforms are PC and Android; Android device verification remains open. The base version is offline-first and requires no server, paid API, account or cloud sync.

## Learning references

- Council of Europe, CEFR: https://www.coe.int/en/web/portfolio/the-common-european-framework-of-reference-for-languages-learning-teaching-assessment-cefr/ — communicative goals and separate language activities; the app does not certify CEFR proficiency.
- Paul Nation, Best Practice in Vocabulary Teaching and Learning: https://www.cambridge.org/core/books/abs/methodology-in-language-teaching/best-practice-in-vocabulary-teaching-and-learning/DB2CDA1901F8974EA424E745D05AA505 — balancing comprehensible input, output, focused learning and fluency.
- Rice & Tokowicz, A Review of Laboratory Studies of Adult Second Language Vocabulary Training: https://www.cambridge.org/core/journals/studies-in-second-language-acquisition/article/abs/review-of-laboratory-studies-of-adult-second-language-vocabulary-training/18F0A5D1FFC829CE05931B2EEE83124A — spacing, retrieval and form–meaning links.

Planning quantities, review intervals, mastery thresholds and content sizes are initial engineering hypotheses and should be revised using real personal-use evidence.
