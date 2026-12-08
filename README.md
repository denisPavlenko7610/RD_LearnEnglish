# English Everyday

Personal English learning for adults. The interface and explanations are in Russian; learning content is in English. The core path is A1–B2, with C1 as an optional extension. Lessons integrate vocabulary, grammar, conversation, phrasal verbs, idioms and spaced review.

The dated static inventory records 103 curriculum units and 2,828 exercises across A0–C1. All 103 units are still marked `draft`; these counts do not represent a reviewed or complete course. The offline vocabulary reference contains 8,693 entries, and the curriculum has 1,164 vocabulary-target exercises. See the [content inventory](docs/LE-004_CONTENT_INVENTORY.md) for counts, gaps and limitations.

## Project documents

- [GDD](docs/02_GDD.md): product, curriculum and learning rules.
- [Learning design](docs/03_LEARNING_DESIGN.md) and [content specification](docs/04_CONTENT_SPEC.md).
- [Technical design](docs/06_TECH_DESIGN.md) and [roadmap](docs/07_ROADMAP.md).
- [Active task backlog](docs/09_FULL_BACKLOG.md): remaining work and acceptance criteria.
- [Validation](docs/VALIDATION.md): checks actually run and known limits.
- [Assets](docs/ASSETS.md): provenance, attribution and licensing notes.

## Open and run

Requires Unity `7000.0.0a23` and the sibling UnityTemplates checkout. For a fresh clone, run the link script from the project root:

```powershell
..\UnityTemplates\Tools\Link-UnityTemplates.ps1
```

Open the project in Unity. Play starts from `Assets/_Project/Scenes/Boot.unity`, which composes services and loads App. UI hierarchies and styles are authored in UI Toolkit under `Assets/_Project/Runtime/UI`.

Build and validate curriculum data with:

```powershell
python Tools\Build-Content.py
python Tools\Validate-Content.py
```

Shared Runtime/Editor sources are linked from UnityTemplates; do not edit them for project-specific learning policy. Preserve upstream licenses. Android, physical-device behavior and manual Player walkthroughs have not been verified; see `docs/VALIDATION.md` before treating them as supported.

Local progress uses RD.Save under `Application.persistentDataPath/EnglishEveryday`. Automated checks use isolated save directories; do not run them against a live user session.
