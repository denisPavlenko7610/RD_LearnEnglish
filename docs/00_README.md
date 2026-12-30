# RD_LearnEnglish documentation

English Everyday is an offline-first English practice app for adults. The interface and explanations are in Russian.
The core route targets A1-B2, and C1 is an optional preview.

| Find | Document |
|---|---|
| Product, curriculum and feedback rules | [GDD](02_GDD.md) |
| Learning evidence and review scheduling | [Learning design](03_LEARNING_DESIGN.md) |
| Topics by adventure season | [Season plan](SEASON_PLAN.md) |
| Lesson format and authoring workflow | [Content specification](04_CONTENT_SPEC.md) and [templates](CONTENT_AUTHORING_TEMPLATES.md) |
| Intended A1-B2 outcomes and their gaps | [Course outcome matrix](COURSE_OUTCOME_MATRIX.md) |
| Screens, navigation and interaction | [UX and UI](05_UX_UI.md) |
| Runtime responsibilities and persistence | [Technical design](06_TECH_DESIGN.md) and [code map](../CODE_MAP.md) |
| Implemented features and remaining scope | [Roadmap](07_ROADMAP.md) |
| Work entry point and detailed acceptance criteria | [Tasks](TASKS.md) and [backlog](09_FULL_BACKLOG.md) |
| Executed checks and limits | [Validation](VALIDATION.md) |
| Asset provenance and rights | [Assets](ASSETS.md) |

[Open and run the project](../README.md#open-and-run). Persistence tests use isolated directories and
[synthetic fixtures](LE-003/fixtures/).

## Learning references

- Council of Europe, CEFR: https://www.coe.int/en/web/portfolio/the-common-european-framework-of-reference-for-languages-learning-teaching-assessment-cefr/ — communicative goals and separate language activities; the app does not certify CEFR proficiency.
- Paul Nation, Best Practice in Vocabulary Teaching and Learning: https://www.cambridge.org/core/books/abs/methodology-in-language-teaching/best-practice-in-vocabulary-teaching-and-learning/DB2CDA1901F8974EA424E745D05AA505 — balancing comprehensible input, output, focused learning and fluency.
- Rice & Tokowicz, A Review of Laboratory Studies of Adult Second Language Vocabulary Training: https://www.cambridge.org/core/journals/studies-in-second-language-acquisition/article/abs/review-of-laboratory-studies-of-adult-second-language-vocabulary-training/18F0A5D1FFC829CE05931B2EEE83124A — spacing, retrieval and form–meaning links.

Planning quantities, review intervals, mastery thresholds and content sizes are initial engineering hypotheses. Learner trials and user confirmation of delayed recall/transfer are out of scope; automated checks must not be described as learner evidence.
