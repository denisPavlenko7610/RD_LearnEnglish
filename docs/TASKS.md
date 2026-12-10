# Tasks — RD_LearnEnglish

This is the single entry point for implementation, product and learning design, content, and UX/UI work in RD_LearnEnglish. It routes work to the relevant task group and source documents. `09_FULL_BACKLOG.md` remains the source of truth for stable LE IDs, task status, dependencies, execution order, detailed acceptance criteria, and task evidence; do not maintain a parallel status list here.

## Task groups

| Work area | Task scope | Detailed queue |
|---|---|---|
| Existing app and data safety | Save recovery and offline speech/audio release readiness (`LE-003`, `LE-055`). | [`09_FULL_BACKLOG.md`](09_FULL_BACKLOG.md) |
| Learning-content pilot | Lessons, missions, authored alternatives, audio, editorial review, and content gates (`LE-067`–`LE-079`). | [`09_FULL_BACKLOG.md`](09_FULL_BACKLOG.md) |
| UX/UI and MVP release | Progress and practice screens, optional diagnosis, accessibility, localization, regression, offline smoke, and user trial (`LE-080`–`LE-092`). | [`09_FULL_BACKLOG.md`](09_FULL_BACKLOG.md) |
| V1 | Personal vocabulary, stories, speaking, and B1/B2 content (`LE-093`–`LE-110`). | [`09_FULL_BACKLOG.md`](09_FULL_BACKLOG.md) |
| Optional V2 | AI/ASR feasibility, optional integrations, course extension, and platform decisions (`LE-111`–`LE-118`). | [`09_FULL_BACKLOG.md`](09_FULL_BACKLOG.md) |

The complete queue, including earlier implementation and skill-model tasks, is in the detailed backlog. Always check that file for the current next unblocked task and its status; the ranges above are navigation aids, not a second status register.

## Design and implementation references

| Concern | Source of truth |
|---|---|
| Product, curriculum, learning, and feedback rules | [`02_GDD.md`](02_GDD.md), [`03_LEARNING_DESIGN.md`](03_LEARNING_DESIGN.md) |
| Lesson format, content workflow, and copyable asset templates | [`04_CONTENT_SPEC.md`](04_CONTENT_SPEC.md), [`CONTENT_AUTHORING_TEMPLATES.md`](CONTENT_AUTHORING_TEMPLATES.md) |
| Screens, navigation, interaction, and interface states | [`05_UX_UI.md`](05_UX_UI.md) |
| Runtime architecture and technical contracts | [`06_TECH_DESIGN.md`](06_TECH_DESIGN.md) |
| Planned versus implemented scope | [`07_ROADMAP.md`](07_ROADMAP.md) |
| Checks actually run and known validation limits | [`VALIDATION.md`](VALIDATION.md) |
| Asset sources, licenses, and provenance | [`ASSETS.md`](ASSETS.md) |

## Working rules

- Start with the next unblocked task in the detailed backlog, check its dependencies, and complete only that task.
- Update `02_GDD.md` before changing product, curriculum, learning, or feedback rules; update `05_UX_UI.md` before changing intended interaction behavior.
- Keep implementation acceptance and task status in `09_FULL_BACKLOG.md`; record roadmap scope and actual verification in their linked documents.
- Follow the content and asset references before authoring or publishing material. Do not treat structural validation as editorial approval or course completion.
- This queue covers RD_LearnEnglish only. Neighboring projects keep their own product-specific task IDs and backlogs.