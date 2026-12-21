# English Everyday

Personal English learning for adults. The interface and explanations are in Russian; learning content is in English. The core path is A1–B2, with C1 as an optional extension. Lessons integrate vocabulary, grammar, conversation, phrasal verbs, idioms and spaced review.

Start with the [documentation index](docs/00_README.md) for product rules, implementation status, task records and verification.

## Open and run

Requires Unity `7000.0.x` and the sibling UnityTemplates checkout. For a fresh clone, run the link script from the project root:

```powershell
..\UnityTemplates\Tools\Link-UnityTemplates.ps1
```

Open the project in Unity. Play starts from `Assets/_Project/Scenes/Boot.unity`, which composes services and loads App. UI hierarchies and styles are authored in UI Toolkit under `Assets/_Project/Runtime/UI`.

Rebuild and validate the curriculum from the repository root. Units are authored as JSON files in `Content/Units`
and ordered by `Content/Course.json`; `Tools\Run-Checks.ps1` runs every content check, and `-Unity` adds the Unity
EditMode and PlayMode suites. Localization is authored in `Assets/_Project/Localization/Resources/UIStrings.json`
and validated with the catalogue.

```powershell
python Tools\Build-Content.py
python Tools\Validate-Content.py
.\Tools\Run-Checks.ps1
```

Shared Runtime/Editor sources are linked from UnityTemplates; do not edit them for project-specific learning policy. Preserve upstream licenses. Android, physical-device behavior and manual Player walkthroughs have not been verified; see `docs/VALIDATION.md` before treating them as supported.

Local progress uses RD.Save under `Application.persistentDataPath/EnglishEveryday`. Automated checks use isolated save directories; do not run them against a live user session.
