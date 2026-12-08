# 06. Technical Design

## Архитектурное решение

Сохранить текущие asmdef и зависимости. Core — чистый C#, Application — оркестрация, Infrastructure — адаптеры Unity и сохранения, Presentation — UI Toolkit, Bootstrap — composition root. Не внедрять ECS, EventBus, глобальный service locator, VContainer исключительно ради этого приложения; текущий явный composition root достаточен. Если в полном проекте DI уже используется, не дублировать.

```text
Bootstrap -> Presentation, Application, Infrastructure, Core
Presentation -> Application, Core
Infrastructure -> Application contracts, Core, RD.Save/Audio/Localization
Application -> Core
Core -> System only
```

Распределить `EverydayView` постепенно: TodayPresenter, PracticePresenter, SessionPresenter, MissionPresenter, VocabularyPresenter, ProgressPresenter, SettingsPresenter. Вид отвечает за отображение и ввод; presenter переводит UI-действие в application command; Core не знает UI. Не переносить весь view в одном PR.

## Модель данных

| Тип | Поля / инвариант |
|---|---|
| SkillItem | id, kind, level, theme, title, meaning, tags, prerequisites; ID стабилен, sense отдельный |
| ExerciseVariant | id, primarySkillId, contextId, mode, lessonId, difficulty, expected, hint, explanation, audioId, estimatedSeconds, status |
| LessonDefinition | id, goal, skillIds, ordered intro/variants, optional missionId, level, theme |
| SkillProgress | skillId, recognitionCount, independentCount, firstIndependentUtc, lastIndependentUtc, lastContextId, distinctContextCount, lastDelayedRecallUtc, stage, dueUtc, needsRepair, lastOutcome; отдельные channel evidence |
| AttemptEvidence | attemptId, sessionId, variantId, skillId, contextId, mode, channel, result, assisted, utc, duration, isTransfer, isDueReview; append/compact bounded history |
| SessionRequest | source, budget (minutes), seed, optional resumeUnitId, maxRepairs |
| SessionStep | unitId, exerciseId; stable IDs into the existing curriculum |
| SessionPlan | id, source, resumeUnitId, budget (minutes), seed, ordered SessionStep[], maxRepairs, plannedUtc (UTC ISO 8601 string), contentVersion |
| SessionCheckpoint | plan, cursor, completed outcomes, pending attempt if persisted, activeSeconds, contentVersion |
| MissionDefinition | id, goal, startNodeId, nodes, primarySkills, estimatedSeconds |
| PersonalEntry | id, term, meaning, example, sourceNote, optional skill mapping, createdUtc, favorite |

`SessionRequest` describes planning intent; `SessionPlan` snapshots that request together with an ordered array of stable legacy unit/exercise IDs, a content version, and its UTC planning time. Keep these DTOs serializable with Unity `JsonUtility`, use no runtime references, and leave existing curriculum JSON unchanged so older content remains readable. Do not serialize polymorphism blindly: use explicit discriminants and validated fields. Build `Dictionary<string, Unit/Exercise/Skill>` indexes only after validation; use simple structures for small collections.

`SessionPlanner` accepts the current curriculum and profile snapshot, treats only exercises with stable IDs in that catalog as available, and skips progress for missing content. For a mixed Today request of 5/10/15 minutes it produces at most 5/10/15 unique steps, seeded deterministically; it alternates due reviews and unseen exercises while both pools have candidates, and returns an empty finite plan when no content is available. This step ceiling does not replace the monotonic active-time budget; source-specific ratios and review-only rules remain separate planner work.

### Пример application-контрактов (псевдокод C#, уточнить под проект)

```csharp
public interface IClock
{
    DateTime UtcNow { get; }
    double MonotonicSeconds { get; }
}
public interface ISessionPlanner
{
    SessionPlan Build(SessionRequest request, CurriculumCatalog catalog,
                      LearningSnapshot progress, AudioAvailability audio, DateTime now);
}
public interface IAnswerEvaluator
{
    AnswerEvaluation Evaluate(ExerciseVariant variant, AnswerInput input);
}
public interface IReviewPolicy
{
    SkillProgress Apply(SkillProgress current, AttemptEvidence attempt);
}
```

AnswerEvaluation: outcome enum (Correct, MinorTypo, Incorrect, NeedsSelfCheck, Skipped, Unavailable), feedbackKey, canonicalAnswer, matchedAlternative, errorCategory, evidenceKind. `assisted` отдельно; typed без hints может быть independent, assembly никогда. Не смешивать evaluation и SRS. `NeedsSelfCheck` → user compares model → SelfReported, не independent. Для speaking не обещать объективную оценку; microphone only/self-check до явного выбора ASR.

`IClock.UtcNow` is the calendar source passed to review scheduling; `IClock.MonotonicSeconds` is a separate elapsed-time source. `SystemClock` adapts UTC wall time and `Stopwatch`; `SessionBudget` accumulates only monotonic active seconds and pauses/resumes around application suspension, so clock corrections and background time cannot consume the chosen session length.

### Оценивание текста

1. Normalize Unicode Form C, curly apostrophes, whitespace and invariant case. The current matcher also ignores terminal `.`, `!` and `?`; punctuation-targeted exercises need a distinct evaluation mode before they can be authored.
2. Exact по списку явных альтернатив и допустимым contractions (контролируемые варианты, не слепое удаление not). При задании на пунктуацию/орфографию отдельный режим.
3. MinorTypo только для заранее разрешённой проверки: одна локальная ошибка в длинном слове, не отрицание, не числительное/имя, не целевая грамматическая морфема, не смысловая оппозиция. Пример `teh` → `the`; `can` vs `can't`, `15` vs `50`, `is` vs `was` — не принимать. В сомнении — NeedsSelfCheck; опечатка не повышает mastery автоматически.
4. Открытые ответы: explicit intent alternatives или self-check. Не оценивать свободную речь по keyword substring/Levenshtein как полноценную грамматику.

## Session state machine

Ready → Presenting → Answered → Persisting → Next / Completed. На ошибке записи: SaveError → Retry same attempt ID. Pause/Exit после commit; resume по cursor. Ответ принимается единожды, `attemptId` служит idempotency key; duplicate submission не увеличивает счётчики. Review из другой темы не меняет resumeUnit, actual owner хранится отдельно. План создаётся детерминированно (seed), не пересоздаётся после каждого ответа. Дополнительный repair ограничен 1 на skill и 2 на сессию. Если нет контента — Empty/Completed с причиной, не бесконечный Next. Сессия словаря ограничена одной выбранной карточкой: `Next` не продвигает курс, после сохранения ответа UI возвращает к прежнему списку с теми же фильтрами; основной курсор и `resumeUnit` не меняются. Today и ManualPractice различаются.

Сессия не должна требовать каждый exercise с recalls>0, чтобы закончиться. Разделить `Completed` (объём выполнен/осознанно пропущен), `Practiced` (была практика), `CanDoEvidence` (подтверждено). Не выдавать completion до успешного commit. Закрытие приложения между commit и показом следующего шага восстанавливает состояние без двойного зачёта. При паузе остановить звук, микрофон и активный таймер; запись не персистить по умолчанию.

## Профиль v2 и миграция

Текущий слот `adult-english-v1`, version=1; не менять его destructive. Ввести v2 DTO и `profile-v2` slot; миграцию запустить один раз после validation каталога. Использовать реальные API RD.Save после проверки реализации.

- Сделать backup v1; читать v1 tolerant migration reader, отдельно проверить version/ranges/duplicate IDs, не требовать membership новых ID.
- `Exercise.id -> SkillId` mapping из manifest; vocabulary senseId пригоден как стабильная основа, другие — explicit map. Не объединять разные значения. Для исчезнувших упражнений сохранить архив orphan records.
- Перенести attempts, successful/recall/delayed counters как legacy evidence, не фабриковать timestamps, distinct contexts или mastery. Recall historical — prior evidence, не полноценное v2 Retained/Applied; назначить gentle confirmation.
- lastUnit переносить при наличии alias, иначе рекомендованный маршрут. recentReviews legacy можно сохранить отдельно, но план новой версии не зависит от окна старых попыток.
- Записать v2, перечитать и проверить, переключиться только после успеха. При сбое v1 остаётся читаемым; не overwite v1, не сбрасывать автоматически. Повторная миграция idempotent; не повторять перенос при существующем валидном v2. Экспорт/импорт JSON с версией; при конфликте импорт preview и подтверждение.

## Контент и аудио

Manifest: schemaVersion, packId, packVersion, locale, files, contentHash при необходимости, audio records. Boot проверяет обязательные ресурсы и сообщает название недостающего файла. Аудио: `audioId -> asset path / AudioCue`, без `Listening/A2/` в доменной логике. В MVP локальные клипы и естественная запись речи; при необходимости локальная TTS или официально поддерживаемый provider после проверки платформы и лицензии. Не полагаться на неофициальный Google Translate TTS endpoint в release. Текущие `IListeningPlayback` и `IWordSpeech` возвращают `AudioPlaybackResult`: `Started`, `Unavailable`, `NetworkError` или `PlaybackFailed`; `Started` означает, что активный `AudioSource` принял `PlayOneShot`, а не подтверждённую слышимость на устройстве. Bundled adapter распознаёт отсутствующий cue/no playable clip как unavailable, а web TTS ограничивает сетевой запрос семью секундами. В non-debug сборке Bootstrap не создаёт optional TTS; UI сообщает о недоступности и сохраняет обычный ответ. Manifest-level `IAudioAvailability` и проверка ресурсов до планирования остаются планом. Не использовать fallback transcript как независимое аудирование. Проверить clip unload/cache, отсутствие нескольких одновременных дорожек, остановку при смене экрана. Запись голоса локально, разрешение по запросу, явно удалить; отправка в облако только opt-in, с указанием данных.

## Тесты и диагностика

EditMode Core tests: normalization, apostrophes, contractions, wrong negatives, numbers, pair evidence, all result kinds, interval boundaries, early reviews, failure/assistance, independent delayed recall, transfer context, plan reproducibility, cap, empty catalog, missing audio, all review queue, manual/vocab isolation, migration. Application tests fake repository/clock: pending save, failed retry, double submit, pause, checkpoint after commit, migration retry. PlayMode: UXML binding, theme, keyboard, feedback, navigation, audio unavailable, mic denied, save failure, return to vocabulary. Build smoke: normal release, no Debug TTS assumptions, offline, start/finish/reopen, verify profile. Local diagnostics without telemetry by default: aggregate mode/outcome/seconds; no raw voice or personal prompts in logs. Add content validation Editor command and CI if present.
