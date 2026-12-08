from UnitKit import Kit, RELAY


def build_meeting_actions(units):
    k = Kit('b2.meeting-actions', 1)
    k.lex('agenda', 'повестка встречи', 'words',
          'The team added two items to the ___. (Команда добавила два пункта в повестку встречи.)',
          'Please read the ___ before the discussion starts. (Прочитайте повестку до начала обсуждения.)',
          'Agenda — список вопросов, которые планируют обсудить.')
    k.lex('minutes', 'протокол встречи', 'words',
          'The coordinator will circulate the ___ after the meeting. (Координатор разошлёт протокол после встречи.)',
          'Check the ___ for the decisions and owners. (Посмотрите в протоколе решения и ответственных.)',
          'Minutes — письменная запись основных решений и действий встречи.')
    k.lex('action point', 'пункт о следующем действии', 'expressions',
          'Each ___ should have an owner and a date. (У каждого пункта о следующем действии должны быть ответственный и срок.)',
          'The final ___ is to confirm the supplier’s availability. (Последний пункт — подтвердить доступность поставщика.)',
          'Action point — конкретная задача, о которой договорились на встрече.')
    k.lex('facilitator', 'ведущий обсуждения', 'words',
          'The ___ invited everyone to comment before the vote. (Ведущий обсуждения предложил всем высказаться до голосования.)',
          'A neutral ___ can keep a difficult discussion focused. (Нейтральный ведущий помогает не уходить от сложной темы.)',
          'Facilitator — человек, который помогает группе организовать обсуждение.')
    k.lex('stakeholder', 'заинтересованная сторона', 'words',
          'We should ask each ___ how the change will affect their work. (Стоит спросить каждую заинтересованную сторону о влиянии изменений.)',
          'The project team shared the draft with a key ___. (Команда показала проект ключевой заинтересованной стороне.)',
          'Stakeholder — человек или организация, на которых влияет решение.')
    k.lex('consensus', 'общее согласие', 'words',
          'The group reached ___ on the date, but not on the budget. (Группа согласовала дату, но не бюджет.)',
          'There was broad ___ that the trial should be limited to one team. (В целом согласились ограничить пробный запуск одной командой.)',
          'Consensus — широкое согласие участников по вопросу.')
    k.lex('compromise', 'компромисс', 'words',
          'They found a ___ that kept the launch date and reduced the cost. (Они нашли компромисс, сохранив дату запуска и снизив расходы.)',
          'A short trial was an acceptable ___ for both teams. (Короткий пробный период стал приемлемым компромиссом для обеих команд.)',
          'Compromise — решение, учитывающее разные интересы сторон.')
    k.lex('allocate', 'распределять', 'words',
          'We need to ___ enough time for user feedback. (Нужно выделить достаточно времени на отзывы пользователей.)',
          'The manager will ___ one person to each task. (Руководитель назначит по одному человеку на каждую задачу.)',
          'Allocate — распределять ресурс или ответственность.')
    k.lex('circulate', 'разослать участникам', 'words',
          'Please ___ the revised agenda before noon. (Разошлите обновлённую повестку до полудня.)',
          'The coordinator will ___ the minutes to all participants. (Координатор разошлёт протокол всем участникам.)',
          'Circulate — распространить документ среди группы.')
    k.lex('trade-off', 'компромисс между преимуществами и затратами', 'expressions',
          'The main ___ is speed versus cost. (Главный компромисс — скорость против стоимости.)',
          'We discussed the ___ between flexibility and predictability. (Мы обсудили компромисс между гибкостью и предсказуемостью.)',
          'Trade-off — выбор, при котором преимущество в одном требует уступки в другом.')

    k.choice('Option A can be ready on Friday but costs more. Option B is cheaper but takes two extra weeks. What is the main trade-off?',
             'Speed versus cost', ['Quality versus location', 'Training versus staffing', 'Risk versus ownership'],
             'Compare the delivery time with the price.',
             'Option A is faster and more expensive; Option B is slower and cheaper.')
    k.assemble('Предложите назначить ответственного за рассылку протокола.',
               ['Can we assign someone to circulate the minutes?'],
               'Начните с Can we assign someone to.',
               'Circulate the minutes — разослать протокол участникам.')
    k.cloze('We can confirm the supplier ___ they guarantee support for six months.', ['provided'],
            'Нужен союз для обязательного условия.',
            'Provided вводит условие: подтвердить поставщика можно при гарантии поддержки.',
            review=('The team can publish the schedule ___ the venue confirms the room.',
                    'Provided вводит необходимое условие для публикации расписания.'))
    k.fix('Although the room was available, but we moved the meeting online. Исправьте фразу.',
          ['Although the room was available, we moved the meeting online'],
          'Although уже вводит уступку; уберите лишний союз.',
          'Although не сочетается с but в одной такой конструкции.')
    k.translate('Мы можем распределить задачи, если согласуем срок.',
                ['We can allocate the tasks if we agree on the deadline'],
                'Используйте allocate и условие с if.',
                'Allocate the tasks — распределить задачи; agree on the deadline — согласовать срок.')
    k.read('Decision note: Option A meets the launch date but requires weekend support. Option B avoids weekend work '
           'but delays the launch by two weeks. The team will ask the client whether the later date is acceptable.',
           'What will the team ask the client? Answer with a short phrase.',
           ['whether the later date is acceptable', 'if the later date is acceptable'],
           'Найдите действие после will ask.',
           'Команда уточнит, приемлема ли более поздняя дата.')
    k.dialogue(['Ava: The Friday launch would keep the client’s schedule.',
                'Omar: It would also require weekend support.',
                'Ava: Could we compare the full cost before deciding?'],
               'What does Ava suggest doing before a decision? Answer with a short phrase.',
               ['Compare the full cost', 'Compare the full cost first'],
               'Найдите предложение в последней реплике.',
               'Ava предлагает сначала сравнить полную стоимость.')
    k.write('Попросите коллегу уточнить, что включает пункт о следующем действии. Начните с Could you clarify.',
            ['Could you clarify what the action point includes'],
            'В косвенном вопросе используйте прямой порядок слов.',
            'Could you clarify what the action point includes? — вежливая просьба уточнить состав задачи.')
    k.listen('Option A saves time, whereas Option B cuts the cost by ten percent.',
             'Какой вариант снижает общую стоимость? Назовите вариант.', ['Option B', 'B'],
             'Прослушайте часть после Whereas.',
             'Option B would reduce the total cost by ten percent.')
    k.choice('A participant disagrees with the proposed deadline. Which reply invites a useful discussion?',
             'Could you explain which part of the timeline concerns you?',
             ['That concern is irrelevant', 'We will not discuss it', 'Everyone else has already agreed'],
             'Ask for the specific reason before dismissing the concern.',
             'The open question invites the participant to explain the concern.')
    k.assemble('Скажите: «Мы продолжим, если вскоре пересмотрим предложение».',
               ['We can proceed if we review it soon.'],
               'Начните с We can proceed.',
               'If вводит условие, при котором группа готова продолжить.')
    k.cloze('The chair asked ___ anyone had a different view on the revised schedule.', ['whether', 'if'],
            'Выберите союз для косвенного вопроса с ответом «да» или «нет».',
            'Whether или if вводит косвенный вопрос; порядок слов остаётся прямым.',
            review=('Could you confirm ___ the supplier can meet the earlier date?',
                    'Whether или if вводит косвенный вопрос о возможности поставщика.'))
    k.fix('We should to circulate the minutes before the next meeting. Исправьте фразу.',
          ['We should circulate the minutes before the next meeting'],
          'После should используйте начальную форму без to.',
          'We should circulate — после should ставится circulate без to.')
    k.read('Planning note: The pilot can start in May if the support team is available. If not, it will start in June. '
           'The budget remains unchanged, and the final decision is due on Thursday.',
           'When will the pilot start if the support team is not available? Write the month.', ['June'],
           'Найдите условие If not.',
           'Если команда поддержки недоступна, пилот начнётся in June.', transfer=True)
    k.dialogue(['Mina: The proposed timeline seems too short for both departments.',
                'Pavel: We could begin with one department and review the results.',
                'Mina: That would give us time to adjust the process.'],
               'What smaller first step do they discuss? Answer with a short phrase.',
               ['Begin with one department', 'Start with one department'],
               'Найдите предложение Pavel.',
               'Pavel предлагает начать с одного отдела.')
    k.write('Зафиксируйте договорённость: «Мы проведём пилот в течение одного месяца».',
            ['We will run the pilot for one month', "We'll run the pilot for one month"],
            'Начните с We will или We’ll.',
            'For one month обозначает продолжительность пилота.')
    k.card(RELAY, 'Решение группы: “Review the supplier’s terms on Thursday. No final decision has been made.”\n\n'
           'Передайте коллеге, что произойдёт в четверг и принято ли решение.',
           ['We will review the supplier’s terms on Thursday, but no final decision has been made'],
           'Передайте и действие, и отсутствие окончательного решения.',
           'В четверг группа рассмотрит условия поставщика; окончательное решение ещё не принято.')
    k.listen('We have reached consensus on the timing, but the budget still needs approval.',
             'Что ещё требует утверждения? Ответьте одним словом.', ['the budget', 'budget'],
             'Прослушайте часть после but.',
             'The budget still needs approval — бюджет ещё нужно утвердить.')
    k.choice('The venue is available, but the final cost is not confirmed. What is the most accurate update?',
             'We can proceed provided that the final cost is approved',
             ['The final cost has already been approved', 'The venue has refused the booking', 'No other condition remains'],
             'Keep the unconfirmed cost as a condition.',
             'The venue is available, but the cost still needs approval.')
    k.cloze('The schedule is workable; ___, we need to confirm who will cover support.', ['however'],
            'Свяжите два самостоятельных утверждения с противопоставлением.',
            'However связывает самостоятельные мысли и вводит ограничение.',
            review=('The draft is clear; ___, the client has not approved the figures.',
                    'However вводит ограничение после положительной оценки.'))
    k.translate('Было бы полезно, если бы вы разослали протокол сегодня.',
                ['It would be helpful if you circulated the minutes today'],
                'Используйте would be helpful и форму прошедшего времени после if.',
                'It would be helpful if you circulated the minutes today — вежливая просьба.')
    k.read('Meeting record: The group agreed to test the revised process for two weeks. Nia will collect feedback. '
           'The rollout decision will be made at the next meeting after the results are reviewed.',
           'Who will collect feedback? Write the name.', ['Nia'],
           'Найдите имя перед will collect.',
           'В записи указано: Nia will collect feedback.', transfer=True)
    k.write('Напишите группе: пробный запуск длится две недели, Nia собирает отзывы, а решение о запуске примут после проверки результатов.',
            ['The pilot will run for two weeks. Nia will collect feedback. We will decide on the rollout after reviewing the results'],
            'Передайте все три пункта в указанном порядке.',
            'Сообщение сохраняет срок, ответственного и условие для решения.', transfer=True)
    k.read('Follow-up note: The supplier can reserve the room until Tuesday. Lee will confirm the equipment list by '
           'Monday noon. If the list is late, the supplier cannot guarantee two microphones.',
           'By when must Lee confirm the equipment list? Answer with a day and time.', ['Monday noon'],
           'Найдите срок рядом с именем Lee.',
           'Lee will confirm the list by Monday noon.', transfer=True)
    k.create(units, 'B2', 'Встреча: согласовать решение',
             'Сопоставить предложения, уточнить ограничения и зафиксировать следующие действия.',
             'Whereas помогает сопоставить варианты, а provided that вводит необходимое условие. В косвенном вопросе '
             'сохраняется прямой порядок слов. Would be helpful смягчает просьбу.\n\n'
             'Option A saves time, whereas Option B reduces the cost.\n'
             'We can confirm the supplier provided that support is guaranteed.',
             ['b2.interaction.meetings'],
             'Could we agree on who will circulate the minutes?')