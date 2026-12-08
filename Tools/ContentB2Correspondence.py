from UnitKit import Kit, RELAY


def build_professional_correspondence(units):
    k = Kit('b2.professional-correspondence', 1)
    k.lex('acknowledge receipt', 'подтвердить получение', 'expressions',
          'Please ___ of the revised proposal by email. (Подтвердите получение обновлённого предложения по электронной почте.)',
          'The coordinator will ___ once the document has arrived. (Координатор подтвердит получение, как только документ поступит.)',
          'Acknowledge receipt — письменно сообщить, что документ получен.')
    k.lex('revised estimate', 'обновлённая смета', 'expressions',
          'The supplier sent a ___ after the delivery date changed. (Поставщик прислал обновлённую смету после изменения даты поставки.)',
          'Could you compare the ___ with the original figures? (Сравните обновлённую смету с исходными цифрами.)',
          'Revised estimate — обновлённая оценка стоимости или объёма работ.')
    k.lex('point of contact', 'контактное лицо', 'expressions',
          'Who will be our ___ during the installation? (Кто будет нашим контактным лицом во время установки?)',
          'The project lead is the main ___ for schedule questions. (Руководитель проекта — основное контактное лицо по вопросам сроков.)',
          'Point of contact — человек, к которому обращаются по конкретному вопросу.')
    k.lex('subject line', 'тема письма', 'expressions',
          'Use a clear ___ so the recipient can find the email later. (Укажите понятную тему письма, чтобы получатель мог найти его позже.)',
          'The ___ should state the project and the requested date. (В теме письма укажите проект и нужную дату.)',
          'Subject line — короткий заголовок электронного письма.')
    k.lex('proposed timetable', 'предлагаемый график', 'expressions',
          'The ___ allows two days for testing. (Предлагаемый график отводит на проверку два дня.)',
          'We reviewed the ___ before confirming the delivery date. (Мы рассмотрели предлагаемый график до подтверждения даты поставки.)',
          'Proposed timetable — предложенная последовательность этапов и сроков.')
    k.lex('confirmation deadline', 'срок подтверждения', 'expressions',
          'The ___ is Thursday at noon. (Срок подтверждения — четверг, полдень.)',
          'Please note the ___ before reserving the earlier date. (Перед резервированием ранней даты учтите срок подтверждения.)',
          'Confirmation deadline — последний момент, когда нужно подтвердить решение.')
    k.lex('alternative arrangement', 'альтернативный вариант договорённости', 'expressions',
          'A later start is an ___ if the first date is unavailable. (Более позднее начало — альтернативный вариант, если первая дата недоступна.)',
          'We can discuss an ___ that gives both teams more preparation time. (Можно обсудить альтернативный вариант, который даст обеим командам больше времени на подготовку.)',
          'Alternative arrangement — другой практический вариант, согласованный сторонами.')
    k.lex('formal request', 'официальная просьба', 'expressions',
          'The client sent a ___ for a cost breakdown. (Клиент направил официальную просьбу предоставить разбивку стоимости.)',
          'A ___ should state what information is needed and by when. (В официальной просьбе следует указать нужные сведения и срок.)',
          'Formal request — вежливо и ясно сформулированная просьба в деловой переписке.')
    k.lex('response deadline', 'срок ответа', 'expressions',
          'The ___ gives the team time to review both options. (Срок ответа даёт команде время рассмотреть оба варианта.)',
          'We need to agree on a realistic ___ before sending the proposal. (Перед отправкой предложения нужно согласовать реалистичный срок ответа.)',
          'Response deadline — дата или время, к которому ожидается ответ.')
    k.lex('written confirmation', 'письменное подтверждение', 'expressions',
          'We need ___ before booking the room. (Перед бронированием помещения нужно письменное подтверждение.)',
          'Please keep the ___ with the project records. (Сохраните письменное подтверждение в документах проекта.)',
          'Written confirmation — зафиксированное письменно согласие или подтверждение.')

    k.choice('You need one detail clarified in a supplier email. Which reply is most appropriate?',
             'Could you clarify one point about the revised estimate?',
             ['You did not explain this properly', 'Send the answer immediately', 'This makes no sense'],
             'Keep the request specific and neutral.',
             'A focused question invites clarification without sounding accusatory.')
    k.assemble('Попросите подтвердить обновлённую смету к пятнице.',
               ['Could you confirm the revised estimate by Friday?'],
               'Начните с Could you confirm the revised estimate.',
               'By Friday задаёт срок, к которому нужно подтвердить смету.')
    k.cloze('We would appreciate it if you ___ the delivery date by Wednesday.', ['confirmed'],
            'Используйте вежливую конструкцию с would appreciate it if.',
            'После would appreciate it if уместна форма прошедшего времени confirmed для вежливой просьбы.',
            review=('I would be grateful if you ___ the proposed timetable today.',
                    'В вежливой просьбе после if используйте confirmed.'))
    k.fix('Could you tell us when will the revised estimate be ready? Исправьте фразу.',
          ['Could you tell us when the revised estimate will be ready'],
          'В косвенном вопросе используйте прямой порядок слов.',
          'После when подлежащее предшествует will: when the estimate will be ready.')
    k.translate('Мы получили ваше письмо и уточним срок после обсуждения с командой.',
                ['We have received your email and will confirm the date after discussing it with the team'],
                'Обозначьте полученное письмо и последующее действие.',
                'Have received сообщает о получении; will confirm — о следующем шаге.')
    k.read('Dear team,\n\nWe can deliver the equipment on 12 June or 19 June. The earlier date requires written '
           'confirmation by Thursday noon. Please tell us which option suits your schedule.',
           'By when is confirmation needed for the earlier date?', ['Thursday noon', 'by Thursday noon'],
           'Найдите срок рядом с earlier date.',
           'Для ранней даты письменное подтверждение нужно by Thursday noon.')
    k.dialogue(['Nadia: The supplier has sent a revised estimate, but the date is still tentative.',
                'Oleg: Should we ask who will be our point of contact?',
                'Nadia: Yes, and request written confirmation of the date.'],
               'What should they request in writing? Answer with a short phrase.',
               ['confirmation of the date', 'written confirmation of the date'],
               'Найдите просьбу в последней реплике.',
               'Nadia предлагает запросить письменное подтверждение даты.')
    k.write('Подтвердите получение обновлённой сметы и спросите, кто будет вашим контактным лицом.',
            ['Thank you for the revised estimate. Could you confirm who our point of contact will be?'],
            'Сначала подтвердите получение, затем задайте косвенный вопрос.',
            'В вопросе после confirm сохраняется прямой порядок слов.')
    k.listen('The estimate is ready, but Friday’s delivery date is still tentative.',
             'Что пока не подтверждено? Ответьте коротко.', ['the delivery date', 'Friday’s delivery date'],
             'Прослушайте часть после but.',
             'Пока остаётся предварительной дата поставки в пятницу.')
    k.choice('A supplier offers two dates, and your team needs more time to review the estimate. What is a tactful reply?',
             'Would it be possible to hold both dates until Tuesday?',
             ['We refuse to decide today', 'You must keep every date open', 'Your options are unacceptable'],
             'Ask for a specific and reasonable next step.',
             'The question makes a clear request without claiming that the supplier has agreed.')
    k.assemble('Скажите: «Буду признателен за письменное подтверждение до вторника».',
               ['I would appreciate your written confirmation by Tuesday.'],
               'Начните с I would appreciate your.',
               'Would appreciate смягчает просьбу о письменном подтверждении.')
    k.cloze('___ the proposed timetable is workable, we still need written confirmation.', ['Although'],
            'Сопоставьте положительную оценку с ещё не выполненным условием.',
            'Although вводит уступку: график приемлем, но подтверждение ещё нужно.',
            review=('___ we received the estimate, the delivery date remains tentative.',
                    'Although связывает получение сметы с тем, что дата пока не подтверждена.'))
    k.fix('Could you tell us when will you send the revised estimate? Исправьте фразу.',
          ['Could you tell us when you will send the revised estimate'],
          'В косвенном вопросе не меняйте порядок слов на вопросительный.',
          'Правильно: when you will send, а не when will you send.')
    k.read('Schedule update: The first delivery date is unavailable. The supplier can offer 18 July instead, provided '
           'that the team sends the final specifications to the installation team by 10 July.',
           'What must the team send by 10 July? Answer with two words.', ['final specifications'],
           'Найдите условие, введённое provided that.',
           'Для даты 18 July команда должна отправить final specifications к 10 июля.', transfer=True)
    k.dialogue(['Marek: The supplier can hold the earlier date until Tuesday.',
                'Lina: We will not have the cost review until Wednesday.',
                'Marek: Then let us request an alternative arrangement and explain the timing.'],
               'What should they request? Answer with a short phrase.',
               ['an alternative arrangement', 'alternative arrangement'],
               'Найдите план в последней реплике.',
               'Marek предлагает запросить альтернативный вариант.', transfer=True)
    k.write('Ответьте поставщику: предложенный график подходит, но попросите письменно подтвердить дату установки до среды.',
            ['The proposed timetable works for us. Could you provide written confirmation of the installation date by Wednesday?'],
            'Сначала подтвердите согласие с графиком, затем попросите конкретное подтверждение.',
            'Сообщение ясно обозначает согласованный пункт и срок ответа.', transfer=True)
    k.card(RELAY, 'Поручение руководителя: “Acknowledge receipt, request a revised estimate by Thursday, and keep the delivery date tentative.”\n\n'
           'Передайте три действия в деловом письме.',
           ['Please acknowledge receipt and send a revised estimate by Thursday. The delivery date remains tentative.'],
           'Передайте получение, новый срок и статус даты.',
           'Не выдавайте предварительную дату за подтверждённую.')
    k.listen('The later slot is open until Wednesday noon. Please confirm before then.',
             'До какого срока нужно отправить подтверждение?', ['Wednesday noon', 'by Wednesday noon'],
             'Прослушайте последнее предложение.',
             'Подтверждение нужно отправить до среды, полудня.')
    k.choice('The estimate includes installation but excludes travel. What should your reply do?',
             'Ask whether travel costs can be added as a separate item',
             ['Assume travel is included', 'Confirm the full price without checking', 'Remove the installation request'],
             'Clarify the scope before confirming the total.',
             'The email explicitly excludes travel, so ask for the missing cost rather than assume it.')
    k.cloze('If we receive the revised estimate today, we ___ it with finance tomorrow.', ['will review'],
            'Постройте реальное условие о будущем действии.',
            'В первой части используйте Present Simple, в главной — will review.',
            review=('If we receive approval today, we ___ the final draft tomorrow.',
                    'В главной части первого условного предложения используйте will review.'))
    k.translate('Не могли бы вы подтвердить, кто будет нашим контактным лицом на период проекта?',
                ['Could you confirm who our point of contact will be during the project'],
                'Сформулируйте вежливую просьбу и используйте прямой порядок слов.',
                'После confirm: who our point of contact will be.')
    k.read('Supplier update: The revised estimate includes installation but excludes travel. The total is valid until '
           '30 June. Please reply if this scope suits your team.',
           'Which cost is excluded from the estimate? Answer with one word.', ['travel'],
           'Найдите слово после excludes.',
           'В смету не включены travel costs.', transfer=True)
    k.write('Попросите поставщика прислать обновлённую смету к четвергу и указать отдельной строкой расходы на поездку.',
            ['Could you send the revised estimate by Thursday and list the travel costs separately'],
            'Сформулируйте две связанные просьбы одним вежливым предложением.',
            'By Thursday задаёт срок, а separately уточняет способ указать расходы.', transfer=True)
    k.read('Project email: The supplier can deliver in June if the final specifications arrive by 20 May. The price is '
           'unchanged. A July slot must be confirmed by 15 May.',
           'What must arrive by 20 May for a June delivery? Answer with two words.', ['final specifications'],
           'Найдите условие в первом предложении.',
           'Для июньской поставки нужны final specifications к 20 мая.', transfer=True)
    k.create(units, 'B2', 'Деловая переписка о сроках',
             'Написать ясное и тактичное деловое письмо с уточнением сроков, условий и следующего действия.',
             'В деловом письме кратко подтвердите получение, назовите конкретное уточнение и предложите следующий шаг. '
             'Косвенный вопрос сохраняет прямой порядок слов; would appreciate it if смягчает просьбу. Не представляйте '
             'предварительную дату как окончательно согласованную.\n\n'
             'Could you confirm when the revised estimate will be ready?\n'
             'We would appreciate written confirmation by Wednesday.',
             ['b2.writing.professional-correspondence'],
             'Could you confirm who will be our point of contact for the revised timetable?')