# Tasks — RD_LearnEnglish

This is the single entry point for implementation, product and learning design, content, and UX/UI work in RD_LearnEnglish. It routes work to the relevant task group and source documents. `09_FULL_BACKLOG.md` remains the source of truth for stable LE IDs, task status, dependencies, execution order, detailed acceptance criteria, and task evidence; do not maintain a parallel status list here.

## Task groups

| Work area | Task scope | Detailed queue |
|---|---|---|
| Existing app and data safety | Save recovery and offline speech/audio release readiness (`LE-003`, `LE-055`). | [`09_FULL_BACKLOG.md`](09_FULL_BACKLOG.md) |
| Learning-content pilot | Lessons, missions, authored alternatives, audio, and automated content validation (`LE-067`–`LE-079`). | [`09_FULL_BACKLOG.md`](09_FULL_BACKLOG.md) |
| UX/UI and MVP release | Progress and practice screens, optional diagnosis, accessibility, localization, regression, offline smoke, and user trial (`LE-080`–`LE-092`). | [`09_FULL_BACKLOG.md`](09_FULL_BACKLOG.md) |
| V1 | Personal vocabulary, stories, speaking, and B1/B2 content (`LE-093`–`LE-110`). | [`09_FULL_BACKLOG.md`](09_FULL_BACKLOG.md) |
| Optional V2 | AI/ASR feasibility, optional integrations, course extension, and platform decisions (`LE-111`–`LE-118`). | [`09_FULL_BACKLOG.md`](09_FULL_BACKLOG.md) |
| Production improvement plan | A1–B2 outcome gaps, media evidence, release verification and final gates (`LE-119`–`LE-129`). | [`09_FULL_BACKLOG.md`](09_FULL_BACKLOG.md) |
| Words in pictures | Offline illustrated cards, My Words integration and artwork licensing (LE-131). | [09_FULL_BACKLOG.md](09_FULL_BACKLOG.md) |
| Android daily vocabulary | Optional local-noon word and phrasal-verb notifications with level-tagged offline content (`LE-130`). | [`09_FULL_BACKLOG.md`](09_FULL_BACKLOG.md) |
| Offline vocabulary speech | System pronunciation in the Dictionary and My Words on Windows and Android (`LE-132`). | [`09_FULL_BACKLOG.md`](09_FULL_BACKLOG.md) |

The complete queue, including earlier implementation and skill-model tasks, is in the detailed backlog, which remains the source of truth for task IDs, dependencies, acceptance criteria, status, and evidence. The ranges above are navigation aids, not a second status register.

## Design and implementation references

| Concern | Source of truth |
|---|---|
| Product, curriculum, learning, and feedback rules | [`02_GDD.md`](02_GDD.md), [`03_LEARNING_DESIGN.md`](03_LEARNING_DESIGN.md) |
| A1–B2 intended outcomes, CEFR anchors, and course gaps | [`COURSE_OUTCOME_MATRIX.md`](COURSE_OUTCOME_MATRIX.md) |
| Lesson format, content workflow, and copyable asset templates | [`04_CONTENT_SPEC.md`](04_CONTENT_SPEC.md), [`CONTENT_AUTHORING_TEMPLATES.md`](CONTENT_AUTHORING_TEMPLATES.md) |
| Screens, navigation, interaction, and interface states | [`05_UX_UI.md`](05_UX_UI.md) |
| Runtime architecture and technical contracts | [`06_TECH_DESIGN.md`](06_TECH_DESIGN.md) |
| Planned versus implemented scope | [`07_ROADMAP.md`](07_ROADMAP.md) |
| Checks actually run and known validation limits | [`VALIDATION.md`](VALIDATION.md) |
| Asset sources, licenses, and provenance | [`ASSETS.md`](ASSETS.md) |

## Working rules

- Use the detailed backlog's dependencies and acceptance criteria when selecting backlog work.
- Update `02_GDD.md` before changing product, curriculum, learning, or feedback rules; update `05_UX_UI.md` before changing intended interaction behavior.
- Keep implementation acceptance and task status in `09_FULL_BACKLOG.md`; record roadmap scope and actual verification in their linked documents.
- Follow the content and asset references before authoring or publishing material. Editorial review is not required; do not treat structural validation as proficiency or course-completion evidence.
- This queue covers RD_LearnEnglish only. Neighboring projects keep their own product-specific task IDs and backlogs.

## Next priorities

1. **LE-125**: close remaining content-addressable A1–B2 gaps; listening/speaking outcomes remain with LE-126.
2. **LE-126**: address separate listening/speaking outcomes after content-gap work.
3. **LE-120 → LE-124**: obtain the real settings source, then run PC release verification; LE-120 is externally blocked.
4. **LE-127 → LE-128**: verify Android on a named device when available, then make separate course/release decisions.

LE-123 is closed by explicit decision not to conduct learner trials; no sessions or findings exist, and no user-validation claim is made. LE-110 and LE-116 are deferred on that basis. LE-120 remains blocked by the missing real settings source; LE-124 depends on it, and LE-127 requires a real Android device. LE-129 remains deferred. LE-121 is closed for current content scope by removing unverified lesson audio; this does not verify the former assets' rights or listening outcomes.