# Roadmap

[Tasks](TASKS.md) is the work entry point. The [backlog](09_FULL_BACKLOG.md) records individual tasks and
scope decisions. [Validation](VALIDATION.md) records executed checks and current limits.

## Implemented scope

- The offline PC app offers Today sessions with the route goal, plan composition, time budget and compact course progress
  always visible, plus a separate Progress screen with the ordered course roadmap, skill evidence and weekly review.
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

## Technical acceptance

Compile on the target Unity version, run the affected content and Unity tests, and verify the applicable Player build
and offline flows. Use isolated saves and preserve the handling of failed writes and unsupported files. Record check
results and any limits in [Validation](VALIDATION.md).
