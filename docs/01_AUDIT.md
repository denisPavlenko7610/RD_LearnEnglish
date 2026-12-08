# 01. Аудит RD_LearnEnglish

## Что сохранить

- `Core` не зависит от UnityEngine, есть отдельные сборки; чистые политики можно тестировать без сцены.
- `LessonSession` централизует попытки и сохраняет detached snapshot перед переходом. Сбой записи не уничтожает pending answer.
- `Curriculum.Validate` проверяет уникальность ID, допустимость форматов, варианты ответа, пары, токены, контексты и placement.
- Есть `senseId`, `transfer`, `stage`, `canDo`, `descriptors`, `UnitStatus`, тематические маршруты и словарь — полезные заготовки для развития.
- Поддерживаются разные виды заданий, подсказки, транскрипт, диктофон, фразы, уровни и пять UI-тем. Не заменять UI Toolkit.
- Есть delayedRecalls: хорошая идея различать узнавание и запоминание спустя время.

## Найденные проблемы (статический анализ)

P0 — исправить до расширения курса; P1 — следующая итерация; P2 — по мере роста.

| ID | Приоритет | Место в дампе | Проблема / последствия | Изменение |
|---|---|---|---|---|
| A01 | P0 | LessonSession.Record / CompletesLesson, 224–239, 308–312 | `LessonFinished` зависит от первого предъявления и наличия записей других упражнений; не требует правильности. Последний новый вопрос может быть ошибочным, но UI показывает can-do. | Урок пройден = выполнен план; освоение = отдельная проверка; сообщение «потренировал», если нет независимого успеха. |
| A02 | P0 | LessonSession.Next / LearningPolicy.Record, 264–305, 1252–1257 | Глобальное повторение может выбрать Exercise другой Unit, но Record получает `Unit.id` текущей темы. Автопереход Unit зависит от Answered, не от завершения конкретного плана. `lastUnit` записывается выбранной Unit, даже при работе над чужой. | Разделить `SelectedUnit`, `ExerciseOwner`, `ResumeUnit`; повторение не должно двигать основной курс. Не менять lastUnit при review. |
| A03 | P0 | LessonSession.IsFirstAttempt, 154–157; UI 4950–4978 | После первой попытки (даже ошибочной) choice, assembly, pairs автоматически исчезают. Слишком резкое повышение сложности, даже если пользователь не понял материал. | Ввести явный mode и лестницу помощи. После ошибки — подходящая опора, затем самостоятельное восстановление. |
| A04 | P0 | LearningPolicy.Record, 1264–1286 | Правильный ответ с подсказкой не изменяет dueTicks, новый item получает 0; повторение может вернуться сразу. У ошибочного item подсказанная правильность не снимает failed. | Разделить assisted practice / failed / independent; назначать ближайший review с интервалом, не увеличивать mastery. Ограничить повторения в сессии. |
| A05 | P0 | BundledListeningPlayback 1635–1640; Bootstrap 539; UI 4920–5025 | Путь фиксирован `Listening/A2/`; сетевой TTS только Debug. Без звука включается транскрипт с assisted; пользователь не может самостоятельно выполнить такой listening и может застрять на recall-gate. Сбой TTS (в отличие от bundled playback) не гарантирует показ транскрипта. | Разрешать аудио по manifest; проверять возможность до планирования. Fallback = reading, не listening. Не блокировать прогресс при недоступном аудио. |
| A06 | P1 | AnswerMatcher 701–715 | Нормализация учитывает регистр, пробелы и конечную пунктуацию, но exact equality не принимает неописанные корректные парафразы и типографский апостроф в Normalize. | Явные допустимые ответы, нормализация апострофов, британские/американские варианты, мягкая обработка безопасных опечаток; неоднозначный ответ не считать неверным автоматически. |
| A07 | P1 | LearningPolicy 1241–1306; Profile 1517–1527 | Состояние привязано к ID упражнения, а не к sense/construction/intent и режиму. Одни и те же фразы могут запоминаться как тест. | Ввести SkillItem и SkillProgress; новые контексты проверяют одно знание. Сохранить exercise evidence как историю. |
| A08 | P1 | LessonSession.Next 271–304; SessionBudget 326–368; UI 5218–5240 | Нет конечного плана на сессию. Время проверяется при LessonDone, а незавершённый/старый урок может не дать такой экран. Выбор нового Unit по индексам массива, не по цели. | SessionPlan из конечных шагов, ограниченные remedial slots, добровольное завершение и resume. |
| A09 | P1 | Curriculum 887–890, 1128–1130 | stage и transfer описаны, но в Runtime не используются для выбора формата и оценки переноса. Наличие stage само по себе не гарантирует методику. | Planner учитывает этап обучения и отдельные transfer-варианты. |
| A10 | P1 | Placement 1370–1446 | 4 варианта, 6 на уровень, прекращение после двух последовательных ошибок; не измеряет активную речь/аудирование. | Назвать «рекомендация маршрута», тестировать навыки раздельно, не делать вывод о сертифицированном уровне. |
| A11 | P1 | Profile.Validate 1470–1503; ProfileRepository 1799–1846 | Удаление/переименование exercise или unit ID делает старый профиль невалидным. Обновление курса может заблокировать загрузку. | Версионированная миграция, alias ID, архив orphan progress, резервная копия, не удалять исходник. |
| A12 | P1 | EverydayView.cs 4120–5416 + partials | Один view отвечает за навигацию, планирование, профиль, аудио, vocabulary, placement, запись; рост сценариев увеличивает связность. | Выделять feature presenters по мере работы. Не делать большой rewrite. |
| A13 | P1 | EverydayView.Vocabulary 6000–6215; Advance 5190+ | StartVocabulary открывает отдельное упражнение, но Next продолжает общий урок, хотя UI обещает возврат. Справочные слова не тренируются, отсутствуют избранное и собственные слова. | Отдельная короткая vocabulary session, завершение/возврат, добавить в личный список. |
| A14 | P2 | ThemeLadder 1559–1589; UI 4766–4799 | Ступень основана на historical recalls, а failed не исключается; фиксированное количество ladder rows ограничивает отображение новых тем. | Доказательства по навыку, список из данных, фильтры вторичны. |
| A15 | P1 | EverydayView.Pairs 5475–5551; Curriculum 948–960 | Одна ошибка делает весь набор неверным; при следующем показе typed recall проверяет лишь answer, связанный с первой парой, а не со всеми. | Пары считать тренировкой; явные links всех слов и самостоятельные варианты по каждому. |
| A16 | P2 | EnglishBootstrap 524–550; UI 5880–5930 | Hardcoded locale ru, загрузка всех Resources без явной проверки наличия, reference entries могут быть null; валидация качества перевода и аудио не видна. | Нормальное сообщение о недостающем пакете, manifest/content validator, настройка языка интерфейса при необходимости. |
| A17 | P2 | LessonSession.Record/PersistAsync, Profile.Copy | Копирование профиля и полный Validate на каждый ответ, поиск по спискам многократно. Может расти задержка при большом курсе, но не измерена. | Индексы и измерения после роста; сейчас не оптимизировать вслепую. |
| A18 | P1 | EverydayView.Rehearsal 5713–5870 | Запись/прослушивание собственного голоса только на model intro; нет объективной оценки речи. | Перенести возможность в миссии, честно маркировать self-check; не выдавать запись или ASR за проверку произношения. |

## Что проверить в полном репозитории

Количество контента и его качество, наличие тестов, порядок уровней, покрытие аудио всех Unit, версию Unity, платформы, package API, реальные строки локализации, лицензионные ограничения словаря и записей, поведение RD.Save при восстановлении. Нельзя оценить визуальную красоту по UXML/USS без запуска. Текущий аудит не подтверждает воспроизведение каждого бага — это исходно-кодовые риски с конкретными ветками для регрессионных тестов.

## Repository inventory (LE-001, 2026-12-08)

- Unity Editor version: `7000.0.0a23` (from `ProjectSettings/ProjectVersion.txt`). `Packages/manifest.json` and `Packages/packages-lock.json` are present; notable direct dependencies include Input System `7.0.0`, Test Framework `1.9.0`, and URP `17.7.0`.
- Runtime: `Assets/_Project/Runtime` contains 25 C# files across Core, Application, Infrastructure, UI, and Bootstrap, with five corresponding runtime assembly definitions. Editor scripts are in `Assets/_Project/Editor` (`EnglishProjectSetup.cs`, `PlayFromBoot.cs`); one Editor assembly definition is present.
- Tests: three EditMode test files (`LearningTests.cs`, `SettingsTests.cs`, `BundledListeningTests.cs`) and two PlayMode test files (`BootFlowTests.cs`, `BundledListeningPlaybackTests.cs`), with separate test assembly definitions. Their presence is confirmed; execution is not part of LE-001 and remains for LE-002.
- Content and localization: `Assets/_Project/Content/Resources/Curriculum.json`, `VocabularyReference.json`, listening assets under `Assets/_Project/Content/Resources/Listening/A2`, and audio under `Assets/_Project/Content/Audio/A2` exist. UI strings are in `Assets/_Project/Localization/Resources/UIStrings.json`.
- UI and scenes: `Assets/_Project/Runtime/UI` contains `Boot.uxml`, `Everyday.uxml`, and `Everyday.uss`. `ProjectSettings/EditorBuildSettings.asset` enables `Assets/_Project/Scenes/Boot.unity` and `App.unity`; additional sample/template scenes also exist.
- Shared RD modules: `UnityTemplates.txt` lists Foundation, Core Audio, Core Save, Core SceneFlow, and Framework Localization. Their project paths under `Assets/UnityTemplates` are junctions to the sibling `UnityTemplates` repository; project assembly definitions reference `RD.Audio`, `RD.Save`, `RD.Localization`, and `RD.SceneFlow`.
- Platform configuration: Player settings contain a `1280x720` default, Android-specific settings, and a Standalone application identifier. `EditorUserBuildSettings.asset` is absent, so the active editor build target is not established by the checked-in settings. No build was run; configured settings are not evidence of a verified platform build.
- Reconciliation: `project-code-dump-001.txt` is a Runtime-only dump, so its lack of content, localization, scenes, packages, and tests does not mean those files are absent from the repository. This inventory confirms paths and configuration only; it does not assess content quality/licensing or prove runtime behavior. No code was changed.
