# RD Learn English project rules

Think in English and respond in Russian. Code, documentation, tooling and commit titles use English.

## Product and documentation

- `docs/02_GDD.md` owns product, curriculum, learning and feedback rules. Update it before changing those rules.
- `docs/07_ROADMAP.md` distinguishes implemented features from planned scope. `docs/VALIDATION.md` records actual checks
  and limits; `docs/ASSETS.md` records provenance and licenses.
- Read the large documents by section: `docs/VALIDATION.md` ~335 KB, `docs/09_FULL_BACKLOG.md` ~171 KB,
  `docs/06_TECH_DESIGN.md` ~51 KB and `docs/02_GDD.md` ~67 KB. Search the heading, stage or feature id and read only
  that range; read a document end to end only when the task changes its structure. Re-read the exact section before
  editing it and never cite a file you only searched.
- Personal English learning for adults. A1 through B2 is the core path; C1 is an optional extension. Russian UI and
  explanations, English learning material. Strings live in localization/content assets.
- Use practical, neutral adult topics: daily life, work, technology, travel and hobbies. Exclude sexual content, LGBT
  relationship/identity themes, political campaigning and religious persuasion from authored lessons. Never use
  disparaging descriptions of people.
- Ads follow the "Advertising" section of `docs/02_GDD.md`: one capped interstitial after a finished session, nothing
  else.
- No lives, energy, purchases, compulsory streaks, punishment for absence or collectible economies. Hints
  are unlimited and voluntary; assisted answers are never independent mastery.
- CEFR labels describe intended content difficulty, never certify proficiency. Do not call a sample corpus a complete B2
  or C1 course. Listening and speaking require separate content and validation.
- One integrated learning flow, no supplementary trainers. Integrate vocabulary, conversation, collocations, phrasal verbs, idioms and occasional proverbs.
- Progress records recognition, independent recall and delayed recall separately. Pictures are optional instructional context.
- The fox companion, milestones, weekly theme, sounds and effects follow "Companion and celebration" in `docs/02_GDD.md`:
  they mark real learning evidence, never sell, hurry, shame or take anything away, and can be switched off.
- Visual style is modern anime with race-livery graphics for adults ("Visual style" in `docs/02_GDD.md`): original adult
  characters, clean linework, diagonals, halftone and night city. No sexualised poses or clothing, no school uniforms, no
  retro or childish cartoon look, no lookalikes of known anime or game characters. Follow each author's terms on AI use.

## Architecture

- Inspect sibling HelpReader before inventing reusable infrastructure; for UnityTemplates see "Check UnityTemplates first". Do not edit
  linked sources for project-specific needs.
- `Assets/_Project/Runtime`: Core is pure C# without Unity references; Application owns orchestration and ports;
  Infrastructure adapts RD.Save/RD.Localization; UI owns presentation; Bootstrap owns composition and RD.SceneFlow.
  Enforce assembly boundaries.
- Compose services by direct construction in Bootstrap (UnityTemplates removed RD.DependencyInjection). No service locator in
  domain/presenters. Dispose services with the persistent Boot owner. Use Unity Awaitable, not Task, in new runtime
  async code; catch exceptions in async void lifecycle/UI callbacks.
- Boot initializes services and saves; App owns presentation. No static mutable runtime state. Preserve correct repeated
  Play behavior without domain reload.
- UI Toolkit only. Author hierarchy in UXML and styling in USS, editable in UI Builder. No runtime tree construction,
  CloneTree, uGUI or TMP. Query and bind authored controls in C#.
- PC keyboard/mouse and Android touch; landscape in either direction, resizable 1280x720 default. Keep long content
  scrollable. Validate software keyboard and safe area on devices before release.
- Stable content IDs, authored alternative answers, meaningful explanations. Normalize case, whitespace and terminal
  punctuation only; never silently accept spelling/grammar mistakes via fuzzy matching.
- Validate complete versioned saves before applying. Save detached snapshots with RD.Save atomic storage. Preserve
  unsupported/damaged files. Failed writes retry persistence only, never replay an answer mutation. No save migration
  before first release.

## Your own additions

- When you want to add something that was not asked for, either propose it, or just add it if you are confident the user would agree.
- End the reply with what you added on your own and why.

## Autonomous decisions

- Do not ask the user clarifying questions. Resolve ambiguity from the request, project rules and existing conventions; choose the safest minimal, reversible option and proceed.
- If uncertainty remains, state the assumption and any limitation in the final response. Do not invent missing facts or take irreversible/destructive actions without required authorization; when blocked, explain the blocker and the safest next step without asking a question.

## Changes and checks

- Read applicable nested AGENTS.md files. Inspect Git status first and preserve pre-existing work, including staged
  changes. Verify existence before writing. Preserve GUIDs/.meta files. Never edit Library, Temp, generated solutions or
  package caches.
- Follow Allman braces, tabs, PascalCase members and _camelCase fields. No new code comments/XML comments; express
  intent through names and documentation.
- Run focused learning, review, persistence/failing-write and content tests. Verify compilation and actual Play in Unity
  7 (7000.x). Check UI import warnings and build scene paths. Use isolated save directories for automated/interactive
  validation.
- Run git diff --check. Record unrun checks honestly. Never claim course completion, native review, device verification
  or Play coverage without evidence.
- Do not commit unless requested. Commit messages: one concise English title only; no body, trailers, signatures or attribution.

## Asset selection

- First search the project for existing assets and use suitable ones. Only if none fits should you download free assets that match the project's learning needs and visual direction; verify from the authoritative source that the license permits commercial use, and record provenance and license details in `docs/ASSETS.md`.

- No black-and-white or single-colour pictures and icons: every picture and icon the learner sees is in colour.

## Check UnityTemplates first

- Before writing reusable code (parsing, saves, settings, audio, input, navigation, UI helpers, timers, localization, startup, state machines, stats, wallet, inventory, quests, cameras and so on), look in the sibling `../UnityTemplates` for an existing module or kit. Scan `../UnityTemplates/Assets/UnityTemplates/Documentation/ModulesCatalog.md` (every package in one line with its dependencies), then read the module `README.md`.
- Reuse or adapt a fitting module. Write own code only when nothing fits, and say why in the task report. Never copy or fork module sources into this project.
- Shared modules are local packages (`com.rd.templates.*`, `file:` entries in `Packages/manifest.json`). Add one with `../UnityTemplates/Tools/Templates.ps1 install -Project <game> -Packages <names> -Source Local -Apply`; it also adds the RD dependencies. Package files are the shared UnityTemplates working tree.

## Task records

- Use `docs/TASKS.md` as the task entry point and keep backlog status and acceptance evidence in `docs/09_FULL_BACKLOG.md`.
- After acceptance, either keep the task marked complete with its stable ID or remove its card; removal is optional. A missing dependency ID does not block queue selection unless `docs/09_FULL_BACKLOG.md` explicitly records unfinished or blocked work. This does not bypass acceptance or Gate rules.

## Fix what you notice

- While working on code, if you notice something else worth fixing and you are certain the fix is correct, fix it along the way.
  This is an exception to the rules that limit a change to the requested scope.
- If you are not certain, leave the code as is and mention it in the reply.
- Keep the user's uncommitted work intact, and list every extra fix in the reply.


## Test scope and order

- Temporary testing pause: do not start automated or manual test runs (including Unity EditMode/PlayMode and other test runners) until the owner explicitly lifts this rule. Do not cancel or interfere with an already-active run; report it as active without treating it as a pass. Relevant non-test static and validation checks may still run.
- Match the test run to the change. Do not run every test after a small edit. Where this file says tests must pass, it means the
  tests of the scope chosen here.
- Choose the widest scope that any changed file hits:
  - None: documentation and task-list edits only.
  - Module: a change inside one module or feature that keeps its public contract: its own tests (EditMode, plus PlayMode when runtime or
    scene behaviour changed).
  - Dependents: a changed public contract or shared code: that module and every test assembly that depends on it, found through asmdef
    references.
  - Full: shared foundation or bootstrap code, asmdefs, packages, Unity version or project settings, save formats or migrations, mass
    moves or large refactoring, a release or store build, or an owner request.
- Run in priority order and stop at the first failure: compilation and console; tests that cover the changed behaviour; the rest of the
  affected EditMode tests; affected PlayMode tests; then slow, performance, `Explicit` and player-build checks, only when the change
  concerns them or for a release.
- Narrow a run with `unity command test run --filter <name> --filter-type TestName|Assembly|Category` (PlayMode adds
  `--mode playmode --async-tests true`). One filter per run.
- After a fix rerun the failed tests first, then the chosen scope once. Do not rerun a passed scope when nothing it covers has changed.
- When the dependents are unclear, go one scope wider. Report the scope that was run and what was not.
- A content change runs `Tools/Validate-Content.py` and the content tests. `Tools/Run-Checks.ps1 -Unity` is the full run.

## Update the task list after a task

- Completion still follows the task's acceptance and Gate rules. An accepted task may remain marked complete with its stable ID or be removed; do not remove unfinished work or a Gate that has not passed.
- A dependency blocks only while its task is listed as open or the current status explicitly records it as incomplete or blocked. A missing task ID is assumed complete for queue selection and does not block by itself; this assumption is not proof that acceptance passed and does not override explicit status evidence.
- Completed or missing IDs may remain in dependency references, tables and `stage-order` comments. Update waiting tasks only when their actual remaining scope or blocker changes; keep partially complete work explicitly listed with what remains.

## Task priority

- Every open task carries one priority: `Critical`, `High`, `Medium` or `Low`. Add it in the same edit that adds a task, right after the
  difficulty label: ``- [ ] `Sonnet / Sol` `High` Task text``.
- `Critical`: broken build or tests, data or save loss, a crash, a security leak or a release blocker. `High`: a broken or missing core
  feature needed for the next release. `Medium`: a normal feature or quality improvement. `Low`: cosmetics, cleanup and ideas.
- Take the highest-priority open, unblocked task with your own difficulty label; list order decides only between equal priorities.
  An unblocked `Critical` task goes first, ahead of the current queue. A task named by the owner still wins.
- Priority never overrides dependencies or gates. When a `Critical` task is blocked, take its open blocker first if your label allows it.
- An older open task without a priority gets one when the queue is next read for work. Existing `P1`, `P2` and `P3` marks mean
  `High`, `Medium` and `Low`.

## Task difficulty labels

- Every open task in `docs/TASKS.md` carries one label: `Junie Lite / Luna`, `Sonnet / Sol`, `Opus / Astra` or `Owner`. The table and rules are in that file.
- The name after the slash is the GPT counterpart (Luna, Sol, Astra). Always write the full label.
- Add the label in the same edit that adds a task. When unsure, pick the stronger label.
- `Junie Lite / Luna` (JetBrains Junie, free Lite model): a complete task with named files (up to 5), exact steps, what not to touch and a
  console check. No decisions and no Unity Editor work. Anything less complete is `Sonnet / Sol`.
- `Sonnet / Sol`: a feature that follows an existing pattern, with tests; content with clear criteria. `Opus / Astra`: architecture, saves and migrations,
  simulation, economy and balance, large refactoring, visual design, gates.
- `Owner`: only what an agent may not do: money, accounts and secrets, the final publish button, inviting live testers. Opus makes every
  other decision, including removing unused files that are in Git, and records it in the task as "Decision:".
- Split mixed tasks: the decision goes to `Opus / Astra`, the mechanical part becomes a `Junie Lite / Luna` task.
- Take the first open, unblocked task with your own label. A label never overrides task order between stages, dependencies or gates.
- Name what a task waits for by ID inside its card, one sentence: `Depends on LE-301 and LE-303–LE-305.` Use exact IDs or ranges. The task counter reads only this form
  (dependency tables with an `ID` column work too), so a blocker described only in prose counts as free.
- `docs/TASKS.md` starts with hidden `<!-- stage-order: ... -->` lines: `foundation = LE-301–LE-316 → pilot = LE-317–LE-328` means that the next stage waits until every open task of the
  previous one is closed. Update them in the same edit that adds an ID prefix, a stage or a gate, or changes their order. P1–P3 are
  priorities, not blockers.
- After two failed checks, or when the task needs a decision or files it does not name, a weaker model stops, reverts its own edits,
  raises the label by one level and records why. If only a Unity check is left, Junie Lite keeps its edits and sets the label to `Sonnet / Sol`.
- Never present a check without live testers or a real device as feedback from people or a device run.

## Task reports

- Report task results in the chat reply only. Never create report, summary or status files for a task (for example `*_Report.md`, `*_SUMMARY.md`, `TASK_RESULT.md`).

## Partial types

- Do not use `partial` types. Allow `partial` only when a framework or source generator requires it (for example attributes or Unity/source-generated code); otherwise keep each type in one file.

## No side branches

- Commit directly to `master`. Do not create feature or task branches unless the user asks for one.
- Do not create git worktrees either, unless the user asks for one.
