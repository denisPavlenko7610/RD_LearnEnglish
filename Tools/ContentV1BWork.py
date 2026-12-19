from UnitKit import Kit, WRITE


def build_v1b_work(units):
    build_cv_profile(units)
    build_work_experience(units)
    build_work_requirements(units)
    build_deadline_negotiation(units)
    build_bug_report(units)
    build_architecture_options(units)


def build_cv_profile(units):
    k = Kit('b1.cv-profile', 1)
    k.choice('Which CV profile gives a specific, supportable fact?',
             'I have experience preparing weekly reports for a small team.',
             ['I am the best person in every team.', 'I can do any job perfectly.', 'I have every qualification.'],
             'Prefer a concrete responsibility over an absolute claim.',
             'A useful profile gives a relevant fact that the applicant can explain.')
    k.cloze('I was responsible ___ preparing the weekly report.', ['for'],
            'После responsible используйте устойчивый предлог.',
            'Responsible for — отвечать за что-либо.')
    k.assemble('Скажите: «У меня есть опыт подготовки еженедельных отчётов».',
               ['I have experience preparing weekly reports.'],
               'Начните с I have experience…',
               'Experience preparing — опыт подготовки чего-либо.')
    k.read('CV profile\nJordan supports a small operations team. Jordan prepares weekly reports and checks spreadsheet totals. Jordan has used the team issue tracker for two years.',
           'What is the main point of Jordan’s profile? Answer in one sentence.',
           ['Jordan supports an operations team by preparing reports and checking spreadsheet totals.',
            'Jordan has practical experience supporting a team with reports, spreadsheet checks and an issue tracker.'],
           'Сведите роль и регулярные обязанности в общий вывод, а не только найдите название инструмента.',
           'Профиль показывает практическую поддержку команды: подготовку отчётов и проверку таблиц; инструмент дополняет этот опыт.',
           as_reading_source=True)
    k.listen('I prepare weekly reports and check the totals before sharing them.',
             'Какую задачу выполняет человек перед отправкой отчётов?', ['check the totals'],
             'Прослушайте действие перед sharing them.',
             'Перед отправкой человек проверяет суммы: check the totals.')
    k.dialogue(['Recruiter: Which part of the role have you done before?',
                'Jordan: I have prepared weekly reports for a small team.',
                'Recruiter: What do you check before sending them?'],
               'Что Jordan проверяет перед отправкой отчёта? Ответьте коротко.',
               ['the totals', 'spreadsheet totals'],
               'Найдите, что Jordan проверяет в CV profile.',
               'Jordan checks spreadsheet totals before sharing the reports.')
    k.translate('Я отвечал за еженедельные отчёты.',
                ['I was responsible for weekly reports.', 'I was responsible for the weekly reports.'],
                'Используйте конструкцию was responsible for.',
                'I was responsible for weekly reports. — Я отвечал за еженедельные отчёты.')
    k.open_response(WRITE,
                    'Вымышленный пример для CV: вы два года готовили недельные отчёты и проверяли таблицы. Напишите две короткие строки профиля. Рубрика: назовите одну обязанность и один инструмент; не добавляйте неуказанные квалификации.',
                    ['I have two years of experience preparing weekly reports. I use spreadsheets to check the totals.'],
                    'Назовите длительность опыта, конкретную обязанность и инструмент.',
                    'Это модель для сравнения, а не утверждение о вашем личном опыте.')
    k.create(units, 'B1', 'Составить краткий профиль CV',
             'Кратко описать проверяемые навыки и релевантные обязанности в профиле CV.',
             'В кратком профиле назовите релевантную обязанность и навык, которыми можете подтвердить опыт. '
             'Не добавляйте вымышленные квалификации.' + chr(10) + chr(10) +
             'I have experience preparing weekly reports. — У меня есть опыт подготовки еженедельных отчётов.',
             [], 'I have experience preparing weekly reports.')


def build_work_experience(units):
    k = Kit('b1.work-experience', 1)
    k.choice('You are describing your career generally, with no finished date. Choose the natural form.',
             'I have worked with the support team since 2022.',
             ['I worked with the support team since 2022.', 'I have work with the support team since 2022.', 'I working with the support team since 2022.'],
             'Since 2022 connects the experience to the present.',
             'Present Perfect is natural for experience that continues from a past starting point.')
    k.cloze('I worked on the booking project ___ year.', ['last'],
            'Назовите завершённый период в прошлом.',
            'Last year обозначает завершённое время и сочетается с Past Simple.')
    k.assemble('Скажите: «Я работал над проектом бронирования в прошлом году».',
               ['I worked on a booking project last year.'],
               'Используйте Past Simple и укажите завершённое время.',
               'I worked on… last year описывает законченный проект в конкретный период.')
    k.read('Project history\nSam has supported the booking service since 2023. Last spring, Sam worked on a payment update. The update reduced the number of manual checks.',
           'Which project did Sam finish last spring? Answer with three words.', ['a payment update'],
           'Найдите предложение с Last spring.',
           'В прошлом весеннем проекте Sam работал над a payment update.')
    k.listen('I worked on the booking update last year and have supported it since then.',
             'Что человек продолжал делать после завершения обновления?', ['supported it'],
             'Прослушайте часть после and.',
             'После обновления человек продолжал поддерживать сервис.')
    k.dialogue(['Interviewer: Have you worked with payment systems?',
                'Sam: I have supported a booking service since 2023.',
                'Interviewer: Did you work on a particular update?'],
               'Какой проект Sam завершил прошлой весной? Ответьте коротко.',
               ['a payment update', 'the payment update'],
               'Найдите в проектной истории период Last spring.',
               'Sam worked on a payment update last spring.')
    k.translate('Я работаю с командой поддержки с 2022 года.',
                ['I have worked with the support team since 2022.',
                 "I've worked with the support team since 2022."],
                'Для опыта, продолжающегося до настоящего времени, используйте have worked.',
                'Since 2022 указывает, когда начался продолжающийся опыт.')
    k.open_response(WRITE,
                    'Сценарий: вы поддерживаете сервис бронирования с 2023 года и завершили обновление платежей прошлой весной. Напишите две фразы: общий опыт и один датированный проект. Рубрика: различите продолжающийся опыт и законченную задачу; не добавляйте неподтверждённые результаты.',
                    ['I have supported the booking service since 2023. I worked on a payment update last spring.'],
                    'Свяжите продолжающийся опыт с since, а датированный проект — с Past Simple.',
                    'Have supported since описывает продолжающийся опыт; worked last spring — завершённый проект.')
    k.create(units, 'B1', 'Рассказать об опыте работы',
             'Различить общий профессиональный опыт и один завершённый проект с датой.',
             'Для опыта, который продолжается сейчас, используйте Present Perfect с since/for. Для завершённой '
             'задачи с конкретным временем используйте Past Simple.' + chr(10) + chr(10) +
             'I have supported the service since 2023. I worked on an update last spring.',
             [], 'I have supported the service since 2023.')


def build_work_requirements(units):
    k = Kit('b1.work-requirements', 1)
    k.choice('A request says “include weekly totals”, but does not say whether a chart is needed. Which question checks the missing requirement?',
             'Could you clarify whether the report needs a chart?',
             ['Could you clarify whether does the report need a chart?', 'Why you need a chart?', 'The report has a chart already.'],
             'In an indirect question, keep statement word order after whether.',
             'Could you clarify whether the report needs…? asks about one specific missing requirement.')
    k.cloze('The brief lists three acceptance ___.', ['criteria'],
            'Нужен термин для условий, по которым принимают результат.',
            'Acceptance criteria — критерии приёмки.')
    k.assemble('Уточните, что именно должен включать отчёт.',
               ['Could you confirm what the report must include?'],
               'Начните с Could you confirm what…',
               'В косвенном вопросе после what сохраняется прямой порядок слов.')
    k.read('Request: Prepare a one-page weekly summary. It must include total requests and unresolved items. Save it as a PDF by 18 May. A chart is optional.',
           'Which details are required, and which detail is optional?',
           ['The one-page PDF must include total requests and unresolved items; a chart is optional.',
            'The summary must be one page in PDF and show total requests and unresolved items; the chart is not required.'],
           'Сопоставьте обязательные требования с отдельной пометкой A chart is optional.',
           'Запрос требует одностраничный PDF с двумя показателями; диаграмма не обязательна.',
           as_reading_source=True)
    k.listen('The summary must show weekly totals and the number of unresolved items.',
             'Какой второй показатель нужно включить?', ['the number of unresolved items'],
             'Прослушайте часть после and.',
             'Кроме недельных итогов, в сводке нужно указать число нерешённых пунктов.')
    k.dialogue(['Analyst: The brief says to prepare a weekly summary.',
                'Colleague: Should it include every request or only unresolved ones?',
                'Analyst: Include the total requests and the unresolved items.'],
               'Какие две категории нужно указать в сводке? Ответьте коротко.',
               ['total requests and unresolved items', 'the total requests and unresolved items'],
               'Найдите ответ аналитика в последней реплике.',
               'В ответе перечислены total requests и unresolved items.')
    k.write('Вежливо спросите, должен ли отчёт включать диаграмму.',
            ['Could you clarify whether the report needs a chart?',
             'Could you confirm whether the report needs a chart?'],
            'Начните с Could you clarify whether…',
            'После whether используйте прямой порядок слов: the report needs.')
    k.open_response(WRITE,
                    'Задача: нужно подготовить еженедельную сводку, но неясно, входят ли мобильные заявки. Спросите коллегу. Рубрика: назовите отчёт, укажите, что граница объёма неясна, и задайте один прямой уточняющий вопрос.',
                    ['Could you clarify whether the weekly summary should include mobile requests?'],
                    'Используйте Could you clarify whether… и оставьте прямой порядок слов.',
                    'Уточнение проверяет объём задачи, а не предполагает ответ за коллегу.')
    k.create(units, 'B1', 'Уточнить требования к результату',
             'Уточнить обязательный результат и критерии приёмки рабочей задачи.',
             'Отделяйте обязательные требования от необязательных деталей. В косвенном вопросе сохраняйте прямой '
             'порядок слов: Could you clarify whether the chart is required? Acceptance criteria — проверяемые '
             'условия готового результата.' + chr(10) + chr(10) +
             'Could you clarify whether the report needs a chart?',
             [], 'Could you clarify whether the report needs a chart?')


def build_deadline_negotiation(units):
    k = Kit('b1.negotiate-deadline', 1)
    k.choice('The requested delivery date leaves no time for testing. Which reply is polite and gives a practical alternative?',
             'Could we move the deadline to Wednesday? I need Tuesday to test the draft.',
             ['That date is impossible. Pick another one.', 'I will send it whenever I can.', 'You gave us the wrong deadline.'],
             'State the constraint and suggest a specific date.',
             'A clear alternative and reason make the request actionable without blaming anyone.')
    k.cloze('I can send the tested version ___ Wednesday afternoon.', ['by'],
            'Нужен предлог для срока «не позднее среды».',
            'By Wednesday afternoon задаёт крайний срок.')
    k.assemble('Предложите перенести срок на среду.',
               ['Could we move the deadline to Wednesday?'],
               'Начните с Could we move…',
               'Could we move the deadline…? — вежливая просьба изменить срок.')
    k.read('Delivery plan\nMonday: finish the first draft. Tuesday: run the checks. Wednesday morning: share the tested version. If a serious issue appears, tell the team before noon.',
           'When is the tested version planned to be shared? Answer with two words.', ['Wednesday morning'],
           'Найдите строку с tested version.',
           'План предусматривает отправку tested version в среду утром.')
    k.listen('Could we move the review to Wednesday? Tuesday is needed for testing.',
             'На какой день предлагают перенести review?', ['Wednesday'],
             'Прослушайте дату после move the review to.',
             'Собеседник предлагает Wednesday — среду.')
    k.dialogue(['Manager: Can you share the tested draft by Tuesday?',
                'Mina: Tuesday is needed for the final checks. Could we share it on Wednesday morning?',
                'Manager: Yes, if you send me the short summary first.'],
               'Что Mina должна отправить сначала? Ответьте коротко.',
               ['the short summary', 'a short summary'],
               'Найдите условие после Yes, if…',
               'Сначала Mina отправит краткую сводку, затем полный черновик.')
    k.translate('Нам нужен ещё один день на проверку.',
                ['We need one more day to test it.', 'We need another day to check it.'],
                'Назовите дополнительный срок и цель.',
                'One more day to test it — ещё один день на проверку.')
    k.open_response(WRITE,
                    'Сценарий: отчёт почти готов, но его ещё нужно проверить; текущий срок — вторник. Напишите коллеге. Рубрика: назовите проверку, предложите среду как новый срок и пообещайте короткий статус до конца дня.',
                    ['The report is nearly ready, but I need Tuesday to test it. Could we move the deadline to Wednesday? I will send you a status update today.'],
                    'Сначала сообщите ограничение, затем предложите дату и следующий шаг.',
                    'Ответ не обещает готовность до завершения проверки и предлагает конкретную договорённость.')
    k.create(units, 'B1', 'Договориться о реалистичном сроке',
             'Объяснить ограничение по времени и предложить реалистичный новый срок.',
             'Для изменения срока назовите причину, предложите конкретную дату и договоритесь о промежуточном '
             'обновлении.' + chr(10) + chr(10) +
             'Could we move the deadline to Wednesday? — Можем перенести срок на среду?',
             [], 'Could we move the deadline to Wednesday?')


def build_bug_report(units):
    k = Kit('b2.bug-report', 1)
    k.choice('Which issue report is easiest to reproduce?',
             'On desktop, open Reports, select Export and choose CSV. The file is not saved, although the progress bar reaches 100%.',
             ['Export is terrible and everything is broken.', 'The app sometimes has problems.', 'The developer should rewrite the whole system.'],
             'Include the environment, action and observed result.',
             'A reproducible report separates observable facts from a guess about the cause.')
    k.cloze('The issue occurs ___ I select Export.', ['when'],
            'Свяжите наблюдение с условием его появления.',
            'When I select Export указывает, при каком действии возникает проблема.')
    k.assemble('Сообщите: «Ошибка появляется после загрузки файла».',
               ['The error appears after file upload.'],
               'Начните с The error appears…',
               'Фраза описывает наблюдаемое поведение без догадки о причине.')
    k.read('Issue 248\nEnvironment: desktop, version 3.2. Steps: open Reports; select Export; choose CSV. Expected: a CSV file is saved. Actual: progress reaches 100%, then the dashboard opens and no file appears.',
           'What should happen after export? Answer with five words.', ['a CSV file is saved'],
           'Найдите строку Expected.',
           'Expected поведение: a CSV file is saved.')
    k.listen('The export fails after I upload a file with more than five hundred rows.',
             'При каком условии не удаётся экспорт?', ['a file with more than five hundred rows'],
             'Прослушайте часть после after I upload.',
             'Сбой происходит с файлом больше пятисот строк.')
    k.dialogue(['Tester: The CSV export reaches 100%, but no file appears.',
                'Engineer: Does it happen with every report?',
                'Tester: It happens with reports larger than five hundred rows.'],
               'При каком размере отчёта воспроизводится ошибка? Ответьте кратко.',
               ['larger than five hundred rows', 'reports larger than five hundred rows'],
               'Найдите условие в последней реплике.',
               'Ошибка воспроизводится на отчётах больше пятисот строк.')
    k.write('Опишите наблюдение: экспорт завершается на 100%, но CSV-файл не появляется.',
            ['The export reaches 100%, but the CSV file does not appear.',
             'The progress reaches 100%, but no CSV file appears.'],
            'Отделите завершение индикатора от фактического результата.',
            'Сообщите ожидаемое отличие без предположения о технической причине.')
    k.open_response(WRITE,
                    'Сценарий: на desktop версии 3.2 откройте Reports, выберите Export и CSV; индикатор доходит до 100%, но файл не появляется. Напишите bug report. Рубрика: укажите среду, шаги воспроизведения, ожидаемое и фактическое поведение; не выдумывайте причину.',
                    ['Desktop 3.2: open Reports, select Export and choose CSV. Expected: the CSV file is saved. Actual: progress reaches 100%, but no file appears.'],
                    'Разделите сообщение на среду/шаги, Expected и Actual.',
                    'В отчёте зафиксированы воспроизводимые шаги и наблюдаемое расхождение, без диагноза причины.')
    k.create(units, 'B2', 'Составить воспроизводимый bug report',
             'Описать шаги воспроизведения, ожидаемое и фактическое поведение ошибки.',
             'Для полезного bug report укажите среду, шаги, ожидаемый результат и фактическое поведение. Не '
             'выдавайте предположение о причине за факт.' + chr(10) + chr(10) +
             'Expected: the file is saved. Actual: no file appears.',
             [], 'The export reaches 100%, but the CSV file does not appear.')


def build_architecture_options(units):
    k = Kit('b2.architecture-options', 1)
    k.choice('A shared queue is easier to monitor, while separate queues isolate failures but need more setup. Which summary is accurate?',
             'The shared queue is simpler to monitor; separate queues reduce the impact of a failure.',
             ['Separate queues need no setup.', 'The shared queue guarantees there will be no failures.', 'Both options have exactly the same operational cost.'],
             'Keep both the benefit and the limitation of each option.',
             'A balanced comparison describes trade-offs without claiming a guarantee.')
    k.cloze('A shared service is simpler to monitor; ___, one failure could affect every team.', ['however'],
            'Свяжите преимущество с ограничением.',
            'However вводит ограничение, противопоставленное первому преимуществу.')
    k.assemble('Предложите сравнить оба варианта на небольшом пилоте.',
               ['A small pilot can compare both options.'],
               'Назовите небольшой pilot и действие.',
               'A small pilot can compare both options — небольшой пилот позволит сравнить варианты.')
    k.read('Architecture note\nOption A uses one shared queue. It needs less setup and is easy to monitor, but a queue failure could interrupt all services. Option B uses separate queues. It requires more setup, but failures are isolated. The team expects to add three services next quarter.',
           'What is the main risk of Option A? Answer with five words.', ['a queue failure could interrupt all services'],
           'Найдите ограничение после but.',
           'Сбой общей очереди может прервать работу всех сервисов.')
    k.listen('Separate queues isolate failures, but they need more setup.',
             'Какой дополнительный недостаток есть у отдельных очередей?', ['they need more setup'],
             'Прослушайте часть после but.',
             'Отдельные очереди изолируют сбои, но требуют больше настройки.')
    k.dialogue(['Ava: One shared queue would be easier to monitor.',
                'Omar: Separate queues could isolate a failure to one service.',
                'Ava: Which risk matters more for the next release?'],
               'Какой риск может затронуть все сервисы? Ответьте кратко.',
               ['a failure in the shared queue', 'a shared-queue failure'],
               'Сравните последствие общей и отдельных очередей.',
               'Общая очередь удобнее, но её сбой может затронуть все сервисы.')
    k.translate('Перед выбором стоит сравнить стоимость поддержки.',
                ['We should compare the support cost before choosing.',
                 'We should compare support costs before we choose.'],
                'Сначала назовите действие, которое нужно сделать до выбора.',
                'Compare the support cost before choosing — сравнить затраты на поддержку до выбора.')
    k.open_response(WRITE,
                    'Обсуждение архитектуры: команда выбирает одну общую очередь или отдельные очереди для сервисов; на запуске будет три сервиса, позже их станет больше. Напишите рекомендацию. Рубрика: назовите ограничение масштаба, по одному trade-off вариантов, выберите шаг проверки; не объявляйте риск невозможным.',
                    ['Separate queues need more setup, but they limit the impact of a failure as the number of services grows. I would test them with one service before the wider rollout.'],
                    'Сопоставьте цену настройки с изоляцией сбоев и предложите ограниченный тест.',
                    'Модель связывает ограничение роста, компромисс и обратимый способ проверить решение.')
    k.create(units, 'B2', 'Обсудить архитектурные варианты',
             'Сравнить технические подходы по ограничениям и предложить проверяемый выбор.',
             'Сравнивайте варианты по конкретным ограничениям и последствиям. Разделяйте наблюдаемые преимущества, '
             'риски и гипотезы; при неопределённости предложите ограниченный пилот.' + chr(10) + chr(10) +
             'A shared queue is simpler to monitor, while separate queues isolate failures.',
             [], 'A small pilot can compare both options.')