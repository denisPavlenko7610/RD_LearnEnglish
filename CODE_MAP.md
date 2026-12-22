# Code map

Read the [technical design](docs/06_TECH_DESIGN.md) for runtime contracts and the [task index](docs/TASKS.md)
for implementation work.

| Area | Entry point |
|---|---|
| Composition and scene startup | [EnglishBootstrap](Assets/_Project/Runtime/Bootstrap/EnglishBootstrap.cs) |
| Learning and checkpoint coordination | [LessonSession](Assets/_Project/Runtime/Application/Lessons/LessonSession.cs) and [checkpoint store](Assets/_Project/Runtime/Application/Lessons/LessonCheckpointStore.cs) |
| Application operations and ports | [Application](Assets/_Project/Runtime/Application) |
| Pure learning rules and planning | [Core](Assets/_Project/Runtime/Core) |
| Save adapters and platform integrations | [Infrastructure](Assets/_Project/Runtime/Infrastructure) |
| Authored layout and screen bindings | [UXML](Assets/_Project/Runtime/UI/Everyday.uxml), [USS](Assets/_Project/Runtime/UI/Everyday.uss), [views](Assets/_Project/Runtime/UI/Views) and [screen presenters](Assets/_Project/Runtime/UI/Presenters) |
| Curriculum generation and validation | [unit sources](Content/Units), [Build-Content.py](Tools/Build-Content.py), [Validate-Content.py](Tools/Validate-Content.py) and [Run-Checks.ps1](Tools/Run-Checks.ps1) |
| Automated Unity checks | [EditMode](Assets/_Project/Tests/EditMode) and [PlayMode](Assets/_Project/Tests/PlayMode) |
