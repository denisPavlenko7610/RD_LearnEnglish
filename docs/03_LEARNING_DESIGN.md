# 03. Учебная система

## Единица обучения

A SkillItem represents a specific word sense (`sense:issue.problem`), fixed expression (`chunk:could_we_move`), grammatical construction (`grammar:present_perfect_experience`), or communicative intent (`intent:ask_clarification`). Its stable ID includes the kind and semantic key; different meanings of one lemma use different IDs. Each authored ExerciseVariant has exactly one scalar `primarySkillId`; Matching variants additionally assign every pair to a distinct skill, and each pair result applies only to its own mapping. Optional `exposureSkillIds` provide context without progress. Prerequisites define sequencing, not knowledge or mastery.

Transfer requires an independent correct answer in a non-empty authored `contextId` that has not already been recorded for that skill. A changed prompt or a legacy transfer flag without a stable context ID is not transfer evidence. `LegacyCurriculumAdapter` preserves legacy `senseId` and transfer intent for display/migration, but leaves skill and context mappings unset.

`SkillCatalogIndex` validates lesson and variant skill references before lookup, then resolves stable IDs with exact ordinal dictionaries. Legacy exercise-to-skill links are separate explicit mappings; they do not rewrite exercise IDs or infer a skill from legacy text.

## Четыре стороны обучения

- Понятный вход: читать и слушать ради смысла. Достаточно знакомых слов; перевод по нажатию. Не заставлять переводить весь текст.
- Выход: формулировать просьбы, ответы, короткие сообщения, говорить. Не сводить к тесту выбора.
- Фокус на языке: короткие объяснения, контраст двух конструкций, произношение, извлечение слова из памяти.
- Беглость: повторять знакомую речь легче и естественнее; скорость не используется как наказание.

В течение недели стремиться к примерно сбалансированному набору этих активностей; в каждой 5-минутной сессии это не обязательно. Основание — Four Strands (Nation); CEFR описывает реальные коммуникативные действия, а не только грамматику. Ссылки в README.

## Путь освоения

Meet: модель + значение + аудио → Recognise: понять смысл → Build: конструктор/подсказка → Recall: самостоятельное воспроизведение → Use: новый контекст или миссия. Это не пять обязательных повторов на каждое слово. Уже знакомые цели можно начать с Recall; ошибка возвращает на предыдущую опору. Повторения в новой ситуации важнее механического прохождения всех stage.

### Доказательства

| Событие | Что фиксировать | Чего не утверждать |
|---|---|---|
| Просмотр | Exposed | Не «знаю» |
| Choice / matching без помощи | Recognition для primary skill в Choice и для каждой пары в Matching | Не могу свободно сказать |
| Assembly | SupportedProduction | Не independent recall |
| Typed cloze/translation без подсказки | Recall, channel=Writing | Не оценка произношения |
| Успешный запуск аудио → понимание без транскрипта | ListeningComprehension, channel=Listening | Не доказательство speaking; без воспроизведения нет Listening evidence |
| Транскрипт до ответа / подсказка | Assisted; транскрипт помечается как channel=Reading | Не independent recall или listening evidence |
| Новый контекст, правильный самостоятельный ответ | Transfer | Не сертификация B1/B2 |
| Запись / self-check | Необязательный отдельный `SelfReported` event в режиме `SelfCheck` | Не объективная оценка текста, грамматики или произношения; не влияет на mastery и расписание |

Mission dialogue is scenario practice, not a mastery probe. Only exact normalized authored response alternatives select an intent; an unlisted answer is shown as a non-judgmental self-check, and neither its raw text nor a mission completion creates independent-recall, transfer, can-do, or review evidence. A revealed hint marks the submitted mission response as assisted; a skip is checkpoint history only.

Statuses are evidence-derived, not lesson-completion or CEFR labels. `New` has no positive recognition/recall evidence; `Familiar` requires an unassisted correct Choice or Matching result for that skill; `Recalled` requires an unassisted correct Writing attempt or Listening attempt after playback starts successfully without transcript reveal. `Retained` requires at least two independent successes on different UTC dates, with one at least seven elapsed days after the first. `Applied` additionally requires independent success in a previously unseen authored context; that success may also satisfy the delayed-recall threshold. `NeedsRefresh` is a separate due-state flag and does not erase the underlying status or evidence. Reading, Assembly, assistance, self-report and a learner's “easy” rating do not establish independent recall or application. These are internal product thresholds, not an international standard.

## Планирование повторений

Оставить интервалы 1/3/7/14/30 дней как простую стартовую политику. Независимый success на due review повышает stage; ранняя практика — не повышает. Recognition/assisted не продвигает recall stage. Первое знакомство → review завтра. Ошибка → repair в рамках основной практики после 2 других действий (если доступны), не более 1 repair на legacy exercise ID как временный proxy навыка и не более 2 repair за `LessonSession`; ошибка текущей сессии не возвращается через общую due-очередь. Не повторять подряд, если есть другое упражнение. При двух ошибках за 3 независимых попытки уменьшить опору сложности, не бесконечный цикл; все неверные ответы всё равно позволяют конечному уроку достичь Completed без подтверждения can-do. Assisted correct → лёгкая помощь/repair при необходимости, due завтра, не сбрасывать исторические подтверждения. Сохранять однодневный repair отдельно от обычного расписания: v1 использует необязательный `repairTicks`, v2 — `repairDueUtc`; отсутствующее поле v1 трактуется как ноль. В v2 pending repair не меняет обычный `dueUtc` и не допускает немедленный повтор даже при просроченном ordinary due; legacy v1 продолжает использовать прежние правила `repairTicks` и planner. Нельзя автоматически переносить due ранее чем сегодня при повторе до срока. Даты UTC, тестируемый clock, длительность сессии монотонная/активная, пауза не считается.

План: выбрать конечный бюджет, учесть due и цели. Приоритет: ранее не исправленная ошибка → давно просроченный recall → недостаточно проверенный навык → новое. Стараться выбирать другой contextId и формат, не повторять тот же ID подряд, если альтернатив нет. В Today стремиться к 40–50% due-повторов, выбрать 1–3 новые цели и не превращать долг в обязательный марафон; в текущем legacy-плане цель группирует unit, внутри которого возможны несколько упражнений. Review-only выбирает 5–8 приоритетных due-целей без новых и сохраняет остальную очередь. При недоступном аудио предложить расшифровку как assisted Reading или пропуск; не засчитывать текстовый ответ как Listening. Неподдерживаемый модуль не должен блокировать курс.

LE-040 adds a separate Core v2 `SkillSessionPlanner` over validated `SkillCatalogIndex`, `LessonDefinition` and `SkillProfile` snapshots. It uses only an explicit primary-skill or exact legacy mapping, treats a catalogued skill without a profile record as New in Today, schedules due work before unscheduled under-confirmed recall, respects future due dates and pending repairs, and restricts ReviewOnly to due work. It returns at most one variant per skill. Variant selection prefers an unrecorded authored context, avoids the most recently attempted variant, considers the latest format and skill review stage, and prefers Writing/Listening recall while independent confirmation is insufficient. Today remains within 5/10/15 steps and ReviewOnly within 5/8; this planner does not yet replace legacy planner or UI execution.

## Адаптация и подсказки

Для каждого навыка отдельно брать последние 10 подходящих событий истории: unassisted Writing или Listening с объективным исходом `Correct` либо `Incorrect`. Choice, Assembly, assisted answers, minor typos, self-check, пропуски и недоступные задания не входят в выборку. Меньше 60% правильных или два последовательных подходящих независимых ответа `Incorrect` рекомендуют более простой следующий authored variant. Более 85% правильных при минимум пяти подходящих попытках рекомендуют уменьшить опоры или выбрать новый контекст; пороги строгие, в остальных случаях сложность сохраняется. Это рекомендация, не новое evidence и не оценка CEFR; слабый навык не меняет общий уровень. В текущем legacy exercise flow доступны безлимитные подсказки: авторский смысл → первое слово принятого ответа → банк слов из authored вариантов/токенов → точная модель; каждый показ заранее помечает ответ assisted. После завершённого ручного микроурока оценка «легко / нормально / сложно» сохраняется только как предпочтение. «Легко» предлагает отдельный typed cold recall для уже записанного упражнения; оценка не начисляет прогресс, а mastery не выдаётся до правильного самостоятельного ответа. Повторные «сложно» могут показать предложение соседнего более простого уровня без автоматического изменения маршрута. «Пропустить тему» возвращает в каталог без учебной записи текущего упражнения. Порог адаптации — стартовая гипотеза, которую следует пересмотреть по данным.

## Диагностика

Необязательная 3–5 минутная рекомендация маршрута, например 6 заданий на понимание/грамматику, 3 на самостоятельный ответ, 2 коротких аудио если доступны, self-report speaking. Сохранить старый placement для быстрого старта, переименовать в «ориентир по чтению и грамматике». Не прекращать на двух промахах, пока ещё достижим проходной балл; в новой версии использовать адаптивные мини-блоки. Пользователь может пропустить и начать B1, отдельно выбрать более простое аудирование. Диагностика не сертифицирует CEFR.

## Маршрут тем

The intended A1–B2 outcomes, CEFR anchors, prerequisites, required channels, transfer contexts and current gaps are listed in [`COURSE_OUTCOME_MATRIX.md`](COURSE_OUTCOME_MATRIX.md). These are planning targets, not CEFR proficiency claims or proof of current coverage.

| Уровень | Цели и конструкции | Реальная задача |
|---|---|---|
| A0/Pre-A1 | базовые формулы, числа, I/you, простые просьбы | представиться, понять цену |
| A1 | Present Simple, be/have, there is, can, вопросы, место/время, количество | распорядок, кафе, дорога |
| A2 | Past Simple, going to, сравнительные, must/should, some/any, базовые связки | договориться, объяснить проблему, покупка/возврат |
| B1 | Present Perfect vs Past, conditionals 0/1/2 по частям, relative clauses, modal politeness, reported speech basics | разговор на работе, история, интервью, техническое объяснение |
| B2 | нюансы модальности, аргумент, связность, перефразирование, сложные инструкции | объяснить trade-off, спорить вежливо, резюмировать встречу |
| C1 | регистр, оттенки, сложные тексты и свободное выражение | позже, после качественного B2 |

Не пытаться закрыть весь уровень перечислением тем. Двигаться по can-do. Лексика — частотные слова и chunks, по 1–3 новых цели на сессию, контрастные значения вводить отдельно. Не учить редкие термины ради количества. A0 — внутренний label; официальные CEFR уровни A1–C2, есть pre-A1 descriptors.

## Feedback

Сначала результат и смысл, затем максимум одна полезная причина. Например `I have finished it yesterday` → «Если говоришь yesterday, нужен Past Simple: I finished it yesterday». Следующая попытка в другом контексте. Точный authored alternative принимается; при возможной опечатке предложить сравнить с примером, не засчитывая recall; неизвестный свободный ответ отправить на self-check без красной оценки и изменения mastery, показывая модель и все authored intent alternatives. Необязательная самооценка сохраняется отдельно как `SelfReported`; она не оценивает грамматику и не влияет на review. Не отклонять правильную фразу из-за не предусмотренного автором варианта и не принимать смысловые ошибки по сходству строк.
