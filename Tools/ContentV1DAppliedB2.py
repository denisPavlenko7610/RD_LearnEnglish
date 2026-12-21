from UnitKit import Kit, WRITE


def build_v1d_applied_b2(units):
    build_weigh_trade_offs(units)
    build_code_review_feedback(units)
    build_write_procedure(units)
    build_follow_complex_instructions(units)
    build_meeting_follow_up(units)
    build_disagree_with_evidence(units)


def build_weigh_trade_offs(units):
    k = Kit('b2.weigh-trade-offs', 1)
    k.choice('A team needs a report that managers can scan and analysts can filter. Which recommendation addresses both needs?',
             'We could send a short PDF summary and provide a CSV for filtering the monthly figures.',
             ['A PDF is best for every reader, so we should remove the CSV.',
              'The team should choose one format before checking how anyone uses it.',
              'CSV is always clearer than a short summary.'],
             'Учитывайте, кому важно быстро читать итог, а кому нужно фильтровать данные.',
             'Краткий PDF удобен для обзора, а CSV позволяет анализировать отдельные показатели.')
    k.cloze('The PDF is easier to scan, ___ the CSV lets the operations team filter individual totals.',
            ['whereas'],
            'Введите союз для сопоставления двух различий.',
            'Whereas связывает два параллельных, но различающихся свойства.')
    k.assemble('Сопоставьте удобство PDF для чтения и возможность фильтровать данные в CSV.',
               ['PDFs are easy to scan; CSVs allow filtering.'],
               'Сопоставьте удобство обзора PDF и фильтрации данных в CSV.',
               'PDF подходит для краткого обзора, а CSV позволяет фильтровать показатели.')
    k.read('Monthly report options\nPDF summary: easy to scan in a meeting; figures cannot be filtered.\nCSV export: figures can be filtered by month or team; readers need a spreadsheet.\nThe reporting tool can create both from the same saved data.',
           'How do the two formats address different reader needs, and what practical advantage does the tool provide?',
           ['It can create a scannable PDF and a CSV that filters figures by month or team from the same saved data.',
            'A short PDF supports meeting review, while the CSV lets operations filter figures; both use the same saved data.'],
           'Свяжите потребность в кратком обзоре с фильтрацией данных и общим источником.',
           'PDF помогает быстро просмотреть итоги, CSV — фильтровать показатели, а оба формата создаются из одних данных.',
           as_reading_source=True)
    k.dialogue(['Maya: The managers want something they can scan before the meeting.',
                'Alex: Operations still needs to compare monthly totals.',
                'Maya: Can one format meet both needs?'],
               'Ответьте за Alex: предложите два взаимодополняющих формата и объясните их пользу.',
               ['We could send a short PDF summary for the meeting and keep a CSV for filtering the totals.',
                'A PDF would be easy to scan, while a CSV would let operations compare the monthly figures.'],
               'Разделите краткий обзор и фильтрацию данных между форматами.',
               'Рекомендация учитывает разные задачи читателей, не объявляя один формат универсальным.')
    k.write('Команда выбирает между печатным расписанием и общей электронной таблицей. Предложите сочетание для посетителей и организаторов, учитывая, что таблица уже обновляется из одного источника.',
            ['We could display a short printed schedule for visitors and keep the shared sheet for organisers who need to check changes. The sheet can remain the single source for updates.',
             'A printed overview would be easy to read on site, whereas the shared sheet would help organisers check changes without maintaining a second data source.'],
            'Назовите полезный вариант для каждой группы и учтите единый источник обновлений.',
            'Сопоставление показывает преимущества вариантов и не предлагает дублировать данные.')
    k.translate('PDF удобно быстро просмотреть, тогда как в таблице проще отфильтровать показатели.',
                ['A PDF is easy to scan, whereas a spreadsheet makes it easier to filter the figures.',
                 'A PDF is convenient for a quick overview, while a spreadsheet makes the figures easier to filter.'],
                'Сохраните оба преимущества и используйте whereas или while для сопоставления.',
                'Whereas и while здесь сопоставляют удобство обзора с возможностью фильтрации.')
    k.open_response(WRITE,
                    'У небольшой команды два варианта ежемесячного отчёта: один файл PDF или краткий PDF вместе с CSV из того же источника данных. Напишите рекомендацию. Рубрика: учтите читаемость, фильтрацию и обслуживание; не утверждайте, что один вариант подходит всем.',
                    ['I would send a short PDF summary and keep the CSV export for people who need to filter the figures. Both can come from the same saved data, so the team can meet both needs without maintaining duplicate totals.'],
                    'Сравните, кому нужен обзор, кому нужна фильтрация и как избежать дублирования.',
                    'Это модель для сравнения ограничений и преимуществ; другие формулировки доступны для самостоятельной проверки.')
    k.read('Community centre booking options\nThe shared calendar shows staff the latest room changes. A printed weekly schedule is easier for visitors to read, but staff must replace it when a booking changes. The centre already updates a shared calendar.',
           'How can the centre keep one current record and give visitors a readable schedule?',
           ['use the shared calendar as the current record and replace the printed schedule after changes',
            'keep the shared calendar current and update the printed weekly schedule when bookings change'],
           'Сопоставьте единый источник изменений с удобным расписанием для посетителей.',
           'Общий календарь остаётся текущей записью, а печатное расписание обновляют при изменениях.',
           as_reading_source=True)
    k.read('Training plan review\nA short online module reaches staff on every shift, but the practice room is available only in the afternoon. Survey replies came from nine of twelve staff members; three evening staff have not replied. The coordinator will confirm the format after checking their availability.',
           'What can the team conclude now, and what should it check before choosing a format?',
           ['the online module reaches every shift; check the availability of the three evening staff who have not replied',
            'an online module is available to all shifts, but the evening staff availability is still unknown'],
           'Отделите известную доступность от мнения, которое ещё не получено.',
           'Онлайн-модуль доступен всем сменам, но трое вечерних сотрудников ещё не ответили.',
           as_reading_source=True)
    k.open_response(WRITE,
                    'The community centre records room bookings in a shared spreadsheet and on paper. Staff have found conflicting times, and there is no budget for new software. Write a recommendation to the coordinator. Include one booking record, a readable update for visitors and a practical check; do not claim one format suits everyone.',
                    ['I recommend using the shared spreadsheet as the single booking record and printing a weekly schedule for visitors. This would avoid entering bookings twice; the coordinator could check the notice against the calendar each Monday.',
                     'We could keep the spreadsheet as the current record and post a printed weekly copy for visitors. That should reduce conflicting entries, and the coordinator can review the update at the start of each week.'],
                    'Свяжите единый источник с удобным обзором и назовите проверку.',
                    'Оба варианта предлагают ограниченный процесс без новой программы и дублирующей записи.')
    k.open_response(WRITE,
                    'A small team receives maintenance requests by email. Same-day issues are hard to spot among routine requests, and the team already uses a shared spreadsheet. Write a recommendation. Include a way to flag urgency, who reviews it and how to check the process; do not propose new software.',
                    ['I recommend adding an urgency field to the shared spreadsheet and asking the duty coordinator to review it each morning. The team could try this for two weeks and check whether any same-day request was missed.',
                     'The team could label requests that need same-day action and have the coordinator review the list daily. After two weeks, they can check for missed urgent items before deciding whether to keep the process.'],
                    'Предложите ограниченную правку, ответственного и проверку результата.',
                    'Оба варианта используют существующую таблицу и предусматривают проверку после пробного периода.')
    k.create(units, 'B2', 'Взвесить преимущества и ограничения вариантов',
             'Сопоставить практические преимущества и ограничения вариантов и обосновать рекомендацию.',
             'Сравнивая варианты, называйте критерии, важные именно для этой ситуации: кому удобно читать, что можно проверить или отфильтровать и сколько поддержки потребуется. Не представляйте рекомендацию как универсально лучшую.\n\n'
             'A PDF is easy to scan, whereas a CSV lets the operations team filter the figures.',
             [], 'A short PDF summary and a CSV export can serve different readers.')


def build_code_review_feedback(units):
    k = Kit('b2.code-review-feedback', 1)
    k.choice('A reviewer reports that an empty date filter returns an unclear blank page. Which reply is specific and collaborative?',
             'Could we show a clear prompt when the date is empty, then add a test for that case?',
             ['This review makes no sense.', 'I will rewrite the whole report before checking the filter.', 'The page is fine; the reviewer should try harder.'],
             'Назовите конкретное состояние и предложите ограниченную проверку.',
             'Ответ переводит замечание в конкретное изменение и проверку без личной оценки.')
    k.cloze('Could we show a message when the date field is empty, rather than ___ an unclear blank page?',
            ['returning'],
            'После rather than используйте форму глагола с окончанием -ing.',
            'Rather than returning описывает действие, которое предложение предлагает заменить.')
    k.assemble('Предложите проверить пустое поле до отправки запроса.',
               ['Could we check the empty date first?'],
               'Используйте вежливую форму Could we… и назовите конкретный шаг.',
               'Validate the field означает проверить введённое значение до следующего действия.')
    k.read('Review comment\n“When the date is empty, the page shows no results without explaining why. Could we distinguish an empty filter from a search with no matching records?”\nCurrent behavior\nThe report request is sent with an empty date value.',
           'What two cases should the page distinguish?',
           ['an empty filter and a search with no matching records',
            'an empty date filter and a search with no matching records'],
           'Сравните вопрос в комментарии с текущим поведением.',
           'Замечание различает неуказанный фильтр и запрос, у которого нет совпадений.')
    k.dialogue(['Rina: I left a review comment about the empty date filter.',
                'Sam: Do you want the page to reject every search without a date?',
                'Rina: No, I want the empty filter explained separately from a search with no matches.'],
               'Ответьте за Sam: проверьте, правильно ли вы поняли область изменения.',
               ['So the prompt should explain the empty filter, while searches with no matches keep their own message?',
                'You mean we should explain an empty filter without changing the no-results message?'],
               'Переспросите о двух состояниях, не предлагая переписывать весь экран.',
               'Уточняющий вопрос сохраняет различие, которое обозначила Rina.')
    k.write('Ответьте на комментарий ревьюера: поле даты может быть пустым, и пользователю нужно понятное сообщение. Назовите изменение и соответствующий тест.',
            ['Thanks for catching this. I will add a prompt for an empty date field and test it separately from a search with no matching records.',
             'Good point. I will explain the empty filter and add a test to keep its message distinct from the no-results state.'],
            'Поблагодарите за конкретное замечание, назовите правку и случай для теста.',
            'Полный ответ показывает, что будет изменено и чем проверят оба состояния.')
    k.translate('Я добавлю проверку пустого поля и отдельный тест перед слиянием изменений.',
                ['I will validate the empty field and add a separate test before merging the changes.',
                 'I will check the empty field and add a separate test before I merge the changes.'],
                'Назовите проверку поля и тест до слияния.',
                'Before merging задаёт последовательность действий, а не срок ответа.')
    k.open_response(WRITE,
                    'Ревьюер отметил, что пустой фильтр даты показывает непонятную пустую страницу. Напишите ответ. Рубрика: поблагодарите за замечание, ограничьте изменение этим состоянием и назовите отдельную проверку; не обещайте переписывать весь отчёт.',
                    ['Thanks for pointing this out. I will add a clear message for an empty date filter and test it separately from a search with no matching records.'],
                    'Подтвердите замечание, назовите точечную правку и случай для проверки.',
                    'Модель отвечает по существу и не расширяет изменение за пределы найденного риска.')
    k.create(units, 'B2', 'Ответить на комментарий code review',
             'Ответить на комментарий кода, уточнив риск, конкретное изменение и нужную проверку.',
             'В code review отвечайте по наблюдаемому поведению: подтвердите замечание, уточните границу изменения, предложите небольшой шаг и проверку именно этого случая. Не приписывайте комментарию намерения и не обещайте лишний рефакторинг.\n\n'
             'Thanks for pointing this out. I will add a clear message for an empty date filter and test it separately.',
             [], 'Could we validate the date field before sending the request?')


def build_write_procedure(units):
    k = Kit('b2.write-procedure', 1)
    k.choice('A teammate needs to replace a shared report safely. Which instruction makes the prerequisite and result clear?',
             'First save a copy of the current file; then replace it and confirm that the new report opens.',
             ['Replace the file and hope the report is correct.', 'Save a copy only if the new report fails.', 'The report should probably be changed soon.'],
             'Проверьте, названы ли предварительное условие, действие и итоговая проверка.',
             'Инструкция сохраняет копию до замены и требует проверить результат.')
    k.cloze('Before you replace the shared report, make sure the latest copy has been ___.',
            ['saved'],
            'Назовите, что нужно сделать с актуальным файлом заранее.',
            'Saved завершает условие до замены общего отчёта.')
    k.assemble('Опишите первый шаг перед заменой настроек.',
               ['Save a copy before replacing it.'],
               'Начните с First и сохраните исходный файл до изменения.',
               'First маркирует начальный шаг последовательности.')
    k.read('Monthly export procedure\n1. Confirm that you have access to the shared report folder.\n2. Save a copy of the current report.\n3. Export the new report to the review folder.\n4. Open it and check the month and total before replacing the shared copy.',
           'What should you check before replacing the shared copy?',
           ['the month and total in the exported report', 'the month and the total in the exported report'],
           'Найдите проверку после экспорта и до замены.',
           'Перед заменой нужно проверить месяц и итоговую сумму в новом отчёте.')
    k.dialogue(['Alex: The new guide says to request access before exporting.',
                'Maya: Why is that step needed?',
                'Alex: The export folder is shared only with authorised team members.'],
               'Ответьте за Maya: объясните назначение предварительного шага.',
               ['It confirms that the person can use the shared export folder before starting.',
                'It checks access to the shared folder before the export begins.'],
               'Свяжите разрешение на папку с началом экспорта.',
               'Предварительное условие предотвращает начало процедуры без нужного доступа.')
    k.write('Напишите коллеге короткую инструкцию: сначала запросить доступ к папке, затем сохранить копию, после экспорта проверить месяц и итог.',
            ['First request access to the shared folder. Then save a copy before exporting, and check the month and total before replacing the report.',
             'Request access first, save a copy before you export, and verify the month and total before replacing the shared report.'],
            'Сохраните порядок: доступ, копия, экспорт, проверка.',
            'Порядковые маркеры и before помогают сделать процедуру однозначной.')
    k.translate('Если файл уже существует, сохраните его копию перед заменой.',
                ['If the file already exists, save a copy before replacing it.',
                 'If there is already a file, save a copy before you replace it.'],
                'Сохраните условие if и действие, которое нужно выполнить до замены.',
                'If задаёт условие, а before устанавливает нужный порядок действий.')
    k.open_response(WRITE,
                    'Коллеге нужно передать отчёт в общую папку. Напишите краткую процедуру. Рубрика: укажите предварительный доступ, резервную копию, куда сохранить экспорт и какие два значения проверить до замены; не добавляйте неуказанные шаги.',
                    ['First confirm that you have access to the shared folder and save a copy of the current report. Export the new report to the review folder, then check the month and total before replacing the shared copy.'],
                    'Включите доступ, копию, папку экспорта и проверку месяца с итогом.',
                    'Модель содержит условия и порядок; формулировка не обещает автоматической проверки других данных.')
    k.create(units, 'B2', 'Написать ясную рабочую процедуру',
             'Описать рабочую процедуру с предварительным условием, последовательностью действий и проверяемым результатом.',
             'Пишите инструкции как последовательность наблюдаемых действий. Укажите доступ или другой предварительный шаг, затем само действие и проверку результата до замены или отправки. Условия с if и before помогают не перепутать порядок.\n\n'
             'First save a copy of the current report; then check the month and total before replacing it.',
             [], 'Save a copy, export the report, and verify its month and total.')


def build_follow_complex_instructions(units):
    k = Kit('b2.follow-complex-instructions', 1)
    k.choice('A request says: “Back up the current file. If validation passes, replace the shared copy. If it fails, keep the original and report the error.” What should you do when validation fails?',
             'Keep the original file and report the error.',
             ['Replace the shared copy anyway.', 'Delete the original before checking validation.', 'Send the report without mentioning the failure.'],
             'Найдите действие, которое относится именно к условию validation fails.',
             'При неудачной проверке инструкция требует сохранить оригинал и сообщить об ошибке.')
    k.cloze('Only after the backup has been verified should you ___ the shared file.',
            ['replace'],
            'Назовите действие, которое разрешено только после проверки копии.',
            'Only after задаёт обязательную последовательность действий.')
    k.assemble('Перескажите условие для неудачной проверки.',
               ['If validation fails, keep it; report the error.'],
               'Начните с If validation fails и сохраните оба действия.',
               'Условная часть указывает, когда нужно сохранить файл и сообщить об ошибке.')
    k.read('Update instructions\n• Back up the current schedule.\n• Check that every shift has an owner.\n• If all shifts have an owner, share the schedule with the team.\n• If any shift is unassigned, keep the draft private and ask the coordinator to assign an owner.',
           'What should you do if one shift has no owner?',
           ['keep the draft private and ask the coordinator to assign an owner'],
           'Найдите ветку для unassigned shift.',
           'Для незакреплённой смены нужно оставить черновик закрытым и уточнить ответственного.')
    k.dialogue(['Maya: We need to update the schedule, but the instructions have two conditions.',
                'Alex: What happens if every shift has an owner?',
                'Maya: Then we can share it. If one is unassigned, we keep the draft private and ask the coordinator.'],
               'Ответьте за Alex: кратко передайте оба условия и следующие действия.',
               ['If every shift has an owner, we can share the schedule; otherwise, we keep it private and ask the coordinator.',
                'We share it only when every shift has an owner. If one is unassigned, we ask the coordinator first.'],
               'Сохраните условие публикации и безопасный вариант при пропуске ответственного.',
               'Only when и if связывают действие с проверенным условием.')
    k.write('Коллега спрашивает, что произойдёт при ошибке проверки: сначала сохраните резервную копию, заменяйте общий файл только при успешной проверке, иначе оставьте оригинал и сообщите об ошибке.',
            ['I will save a backup first. I will replace the shared file only if validation passes; otherwise, I will keep the original and report the error.',
             'First I will back up the file. If validation is successful, I will replace the shared copy; if not, I will keep the original and report the problem.'],
            'Используйте only if и otherwise, чтобы не смешать две ветки.',
            'Условные связки сохраняют разные действия для успешной и неуспешной проверки.')
    k.translate('Не отправляйте отчёт, пока владелец не подтвердит цифры.',
                ['Do not send the report until the owner has confirmed the figures.',
                 'Do not send the report before the owner confirms the figures.'],
                'Сохраните запрет до подтверждения владельцем.',
                'Until задаёт границу: отправка возможна только после подтверждения.')
    k.open_response(WRITE,
                    'Перескажите инструкцию: сделайте копию; если проверка успешна, замените общий файл; иначе оставьте оригинал и сообщите координатору. Рубрика: сохраните порядок и обе ветки, не добавляйте других действий.',
                    ['First, save a copy. Replace the shared file only if validation passes; otherwise, keep the original and report the error to the coordinator.'],
                    'Назовите резервную копию до проверки и разделите результат через if/otherwise.',
                    'Модель отражает все условия, не превращая неудачную проверку в разрешение на замену.')
    k.create(units, 'B2', 'Следовать многошаговой инструкции',
             'Пересказать многошаговую инструкцию, сохранив порядок, условия и ограничения.',
             'В длинной инструкции отделяйте обязательный порядок действий от условных веток. Связки only after, only if, until и otherwise показывают, когда действие разрешено и что делать при другом результате. Не добавляйте шаги, которых нет в запросе.\n\n'
             'Replace the shared file only if validation passes; otherwise, keep the original and report the error.',
             [], 'Save a copy first; replace the shared file only if validation passes.')


def build_meeting_follow_up(units):
    k = Kit('b2.meeting-follow-up', 1)
    k.choice('Meeting notes: “The team agreed to keep the pilot open for one week. Priya will check room availability by Tuesday. A larger venue was suggested but not decided.” Which recap is accurate?',
             'The pilot continues for one week; Priya checks room availability by Tuesday, and the venue choice is still open.',
             ['The team approved a larger venue and a one-week extension.', 'Priya will book the larger venue by Tuesday.', 'The venue decision was cancelled.'],
             'Разделите согласованные действия и предложение, по которому решения ещё нет.',
             'Заметки подтверждают продление пилота и проверку комнаты, но не выбор площадки.')
    k.cloze('The team agreed to extend the pilot, but the venue choice is still ___.',
            ['open'],
            'Назовите состояние вопроса, который ещё не решён.',
            'Still open означает, что решения пока нет.')
    k.assemble('Зафиксируйте срок проверки и нерешённый вопрос.',
               ['Check room availability by Tuesday; venue undecided.'],
               'Свяжите действие Priya со сроком и не превращайте выбор площадки в решение.',
               'Remains open показывает, что обсуждение выбора ещё не завершено.')
    k.read('Meeting notes\nDecision: keep the community workshop pilot open for one more week.\nAction: Lee checks room availability by Tuesday.\nOpen question: whether to add a second session; no decision was made.\nSuggestion: Sam mentioned inviting another instructor.',
           'Which point is explicitly still undecided?',
           ['whether to add a second session'],
           'Найдите строку Open question.',
           'Заметки прямо говорят, что решение о второй сессии ещё не принято.')
    k.dialogue(['Sam: We agreed to keep the pilot open for another week.',
                'Rina: Correct. Lee will check the room by Tuesday.',
                'Sam: And did we agree to add a second session?',
                'Rina: No, that question is still open.'],
               'Ответьте за Sam: кратко подведите итог и не выдавайте открытый вопрос за решение.',
               ['The pilot continues for one more week, and Lee checks the room by Tuesday. The second session is still undecided.',
                'We agreed to extend the pilot and check the room; we have not decided about a second session.'],
               'Включите продление, действие Lee и нерешённый вопрос.',
               'Точный итог различает согласованное действие и вопрос без решения.')
    k.write('Подготовьте две строки заметок: принято решение оставить тестирование ещё на неделю; Jordan проверит доступность команды к четвергу; формат отчёта пока не выбран.',
            ['Decision: keep the trial open for one more week. Jordan will check team availability by Thursday. The report format is still undecided.',
             'We agreed to extend the trial by a week. Jordan checks team availability by Thursday; the report format remains open.'],
            'Пометьте решение и действие отдельно от вопроса, который ещё обсуждается.',
            'Статус still open не превращает предложенный формат в утверждённое решение.')
    k.translate('Мы подтвердили срок черновика, но окончательное решение по формату остаётся открытым.',
                ['We confirmed the draft deadline, but the final decision on the format remains open.',
                 'The draft deadline is confirmed, but we have not made a final decision about the format.'],
                'Сохраните контраст между подтверждённым сроком и открытым решением.',
                'Confirmed и remains open обозначают разный статус двух пунктов.')
    k.open_response(WRITE,
                    'Составьте итог встречи. Подтверждено: пилот продолжается ещё неделю. Действие: Lee проверит комнату к вторнику. Открытый вопрос: добавлять ли вторую сессию. Рубрика: сообщите все три пункта и не утверждайте, что сессию уже добавили.',
                    ['We agreed to keep the pilot open for one more week. Lee will check room availability by Tuesday. Whether to add a second session remains open.'],
                    'Разделите confirmed decision, assigned action и вопрос без решения.',
                    'Итог точно фиксирует договорённость, владельца действия и нерешённый вопрос.')
    k.create(units, 'B2', 'Зафиксировать итог встречи без выдуманных решений',
             'Зафиксировать согласованное решение и действия отдельно от вопросов, которые ещё не решены.',
             'В follow-up отдельно обозначайте согласованные решения, действия с ответственными и сроки, а также открытые вопросы. Предложение участника не становится решением, пока группа его не подтвердила.\n\n'
             'We agreed to extend the pilot by a week. The second session is still undecided.',
             [], 'The pilot continues for one week; the second session remains an open question.')


def build_disagree_with_evidence(units):
    k = Kit('b2.disagree-with-evidence', 1)
    k.choice('A colleague wants to publish a new setup guide today. One internal test worked, but no first-time user has tried it. Which reply is careful and constructive?',
             'I see why we want to publish today, but we have only tested it internally. Could we try it with a first-time user tomorrow?',
             ['That plan is careless and must be cancelled.', 'The guide is definitely unsafe for everyone.', 'We should publish now because one internal test proves it works.'],
             'Признайте понятную цель, укажите ограничение данных и предложите следующую проверку.',
             'Ответ выражает сомнение без обвинений и не делает более сильный вывод, чем позволяют данные.')
    k.cloze('I understand the deadline; ___, the guide has only been checked internally so far.',
            ['however'],
            'Введите нейтральный связующий элемент для оговорки.',
            'However вводит ограничение, важное для предложенного срока.')
    k.assemble('Вежливо предложите проверить инструкцию на новом пользователе.',
               ['Could we test it with a new user?'],
               'Используйте Could we и назовите проверку до публикации.',
               'Вопрос с Could we предлагает следующий шаг без категоричного запрета.')
    k.read('Readiness check\nInternal test account: completed setup successfully.\nFirst-time user test: not run.\nKnown issue: the access step may be unclear to people without a saved login.\nA colleague proposes publishing the guide today.',
           'What conclusion about first-time-user readiness is supported by the evidence?',
           ['The guide’s first-time-user readiness is not established: an internal account succeeded, but no first-time user has tested the access step.',
            'Only internal setup is confirmed; first-time-user readiness remains untested.'],
           'Используйте успешную внутреннюю проверку и отсутствие теста новичком; не объявляйте инструкцию заведомо небезопасной.',
           'Успешная внутренняя настройка не подтверждает понятность первого входа: проверка с новичком не проводилась.',
           as_reading_source=True)
    k.dialogue(['Alex: We should publish the guide today; the internal account completed setup.',
                'Maya: I understand the timing, but the access step may confuse new users.',
                'Alex: What would you suggest instead?'],
               'Ответьте за Maya: выразите ограниченное несогласие и предложите конкретную проверку.',
               ['Could we ask one first-time user to try the access step before we publish?',
                'I would wait until we test the access step with a first-time user.'],
               'Сошлитесь на возможную путаницу и предложите проверить шаг доступа.',
               'Предложение опирается на конкретный риск и остаётся ограниченным до проверки.')
    k.write('Ответьте на предложение выпустить отчёт сегодня. Данные подтверждают корректность внутренних цифр, но внешний формат ещё не проверяли. Вежливо назовите ограничение и предложите проверить отображение на одном устройстве.',
            ['I see why we want to send it today, but we have only checked the internal figures. Could we review the layout on one device before sending it?',
             'The figures look correct internally. However, we have not checked the external layout yet, so I suggest testing it on one device first.'],
            'Разделите подтверждённый факт и непроверенную часть, затем предложите ограниченный тест.',
            'Оговорка не опровергает проверенные цифры, а точно обозначает то, что ещё неизвестно.')
    k.translate('Понимаю, почему этот вариант кажется проще, но тесты пока не подтверждают его.',
                ['I understand why this option seems simpler, but the tests do not support it yet.',
                 'I can see why this option looks simpler, but the tests have not confirmed it yet.'],
                'Сохраните признание причины и ограничение по результатам тестов.',
                'Yet подчёркивает, что подтверждения пока нет; это не доказывает, что вариант неверен.')
    k.open_response(WRITE,
                    'На встрече коллега предлагает выпустить новую инструкцию сразу после одного внутреннего теста. Напишите ответ. Рубрика: признайте понятную цель, укажите, что новичок ещё не пробовал инструкцию, и предложите небольшую проверку; не называйте план небрежным и не делайте выводов за пределами данных.',
                    ['I understand why we want to publish today, but the guide has only been tested internally. Could we ask one first-time user to check the access steps tomorrow?',
                     'I see the value of publishing soon. However, we have not tested the guide with a new user yet, so I suggest one short first-time-user check before release.'],
                    'Сначала признайте цель, затем ограничьте вывод имеющимися данными и предложите проверку.',
                    'Модель выражает несогласие уважительно и предлагает следующий шаг, соразмерный имеющимся данным.')
    k.create(units, 'B2', 'Вежливо не согласиться с опорой на данные',
             'Вежливо выразить несогласие, сославшись на ограниченные данные и предложив проверяемый следующий шаг.',
             'В сложном рабочем обсуждении признайте, что в предложении понятно или полезно. Затем точно назовите ограничение данных: отсутствие проверки — не доказательство ошибки. Предложите небольшой тест, который поможет принять решение.\n\n'
             'I understand the deadline; however, we have only completed an internal test.',
             [], 'I understand the deadline; we have only tested it internally.')