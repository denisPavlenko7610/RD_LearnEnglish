from UnitKit import Kit, WRITE


def build_v1c_communication(units):
    build_share_opinion(units)
    build_support_a_point(units)
    build_express_concerns(units)
    build_negotiate_compromise(units)
    build_write_clear_email(units)
    build_summarize_discussion(units)


def build_share_opinion(units):
    k = Kit('b1.share-opinion', 1)
    k.choice('The library wants to try one weekend activity. Which reply gives a clear preference and a practical reason?',
             'I think a short book exchange would work well because visitors could drop in for an hour.',
             ['The book exchange is obviously the only good idea.', 'I do not know what the library should do.', 'People who choose the other activity are wrong.'],
             'Начните с I think… и объясните выбор через because.',
             'Мнение связано с конкретной причиной, но не объявляет другие варианты неправильными.')
    k.cloze('In my ___, an afternoon session would be easier for families.', ['view'],
            'Для нейтрального выражения мнения используйте устойчивое сочетание.',
            'In my view вводит личную точку зрения.')
    k.assemble('Скажите: «Я предпочитаю утро, потому что тогда свободно больше соседей».',
               ['I prefer mornings because more neighbours are free.'],
               'Назовите предпочтение и причину через because.',
               'Because связывает выбранный вариант с его практической причиной.')
    k.read('Weekend programme\nThe library can host a book exchange from 10:00 to 12:00. An outdoor reading hour would need a quiet, dry space. Most volunteers are available before lunch.',
           'Which activity fits the volunteers’ available time? Answer with three words.', ['a book exchange'],
           'Найдите время доступности волонтёров и сравните его с расписанием.',
           'Обмен книг проходит утром, когда доступны большинство волонтёров.')
    k.dialogue(['Maya: We could hold the reading hour outside.',
                'Alex: The weather may change, and the library room is free in the morning.',
                'Maya: Which option do you prefer?'],
               'Ответьте за Alex: выберите утренний обмен книгами и назовите одну практическую причину.',
               ['I think the morning book exchange is a better fit because the room is available.',
                'In my view, the book exchange would be easier because we can use the library room.'],
               'Выразите предпочтение и свяжите его с доступным помещением.',
               'Ответ подходит к фактам диалога и даёт причину, а не только оценку.')
    k.write('В группе прогулок выбирают короткий маршрут или длинную прогулку. Скажите, какой вариант вам подходит, и назовите одну причину.',
            ['I think the short route would suit me because I can join after work.',
             'In my view, the short route is a good option because more people can finish it before dinner.'],
            'Используйте I think или In my view, затем назовите практическую причину.',
            'Краткое мнение становится понятнее, когда за ним следует причина.')
    k.translate('На мой взгляд, утренняя встреча удобнее, потому что в это время свободна комната.',
                ['In my view, a morning meeting is more convenient because the room is free then.',
                 'I think a morning meeting is more convenient because the room is available then.'],
                'Назовите точку зрения, сравнительную оценку и причину.',
                'In my view и because связывают мнение с проверяемым обстоятельством.')
    k.open_response(WRITE,
                    'В районном центре выбирают между обменом книгами и коротким мастер-классом по ремонту вещей. Напишите рекомендацию. Рубрика: выберите один вариант, назовите одну практическую причину и не представляйте предпочтение как единственно верное решение.',
                    ['I think a short repair workshop would be a useful first event because visitors could bring one small item and learn a practical skill.'],
                    'Начните с I think…; укажите одну причину, связанную с форматом мероприятия.',
                    'Это модель для сравнения мнения и причины; другие формулировки доступны для самостоятельной проверки.')
    k.create(units, 'B1', 'Выразить мнение и объяснить выбор',
             'Выбрать подходящий вариант для взрослого повседневного сценария и объяснить выбор одной причиной.',
             'Для спокойного выражения мнения можно использовать I think… или In my view…. Свяжите выбор с причиной через because; личное мнение не делает другие варианты неправильными.\n\n'
             'In my view, a morning meeting is more convenient because the room is available then.',
             [], 'I think a book exchange would work well because visitors can drop in.')


def build_support_a_point(units):
    k = Kit('b1.support-a-point', 1)
    k.choice('A group is deciding when to open a shared workshop. Which response supports a preference with a relevant example?',
             'An earlier start could help people who take the first bus; for example, they could collect the tools before work.',
             ['An earlier start is always better for everyone.', 'The other time is a bad idea.', 'I like mornings. That is all.'],
             'Сначала назовите позицию, затем свяжите её с примером.',
             'Пример раскрывает причину предпочтения, не превращая её в универсальное правило.')
    k.cloze('For ___, the community room is already open at nine.', ['example'],
            'Введите слово, которым обычно вводят конкретный пример.',
            'For example показывает один конкретный факт в поддержку мысли.')
    k.assemble('Скажите: «Суббота подходит, потому что общая комната свободна».',
               ['Saturday works because the room is available.'],
               'Назовите предпочтение и факт, который его поддерживает.',
               'Because связывает выбранное время с доступностью комнаты.')
    k.read('Community workshop options\nTuesday evening: the room is available, but two volunteers finish work at 19:00. Saturday morning: the room and all four volunteers are available. Either time is possible.',
           'What fact supports choosing Saturday morning? Answer in five words.', ['all four volunteers are available'],
           'Сравните доступность волонтёров в двух вариантах.',
           'В субботу утром доступны все четыре волонтёра.')
    k.dialogue(['Rina: I would choose Saturday morning for the workshop.',
                'Sam: What supports that choice?',
                'Rina: All four volunteers can help then.'],
               'Ответьте за Sam: попросите привести ещё один проверяемый факт, который поддерживает выбор.',
               ['Could you give one more example?', 'What is another practical reason for Saturday morning?'],
               'Задайте нейтральный вопрос о дополнительном примере или причине.',
               'Уточняющий вопрос помогает проверить аргумент, не отвергая чужое мнение.')
    k.write('Вы предлагаете библиотеке оставить стол для обмена книгами на весь день. Назовите один довод и конкретный пример.',
            ['Keeping the table open all day would give people more choice; for example, visitors could bring a book after work.',
             'One reason to keep the table open all day is that people can visit at different times. For example, someone could bring a book after work.'],
            'Соедините позицию с причиной или примером через for example.',
            'Конкретный пример показывает, как предложенный вариант поможет посетителям.')
    k.translate('Например, короткая пробная встреча покажет, сколько людей сможет прийти.',
                ['For example, a short trial session will show how many people can attend.',
                 'A short trial session, for example, will show how many people can attend.'],
                'Сохраните идею примера и цель пробной встречи.',
                'Пример должен подтверждать мысль, а не добавлять неподтверждённую статистику.')
    k.open_response(WRITE,
                    'Взрослая учебная группа решает, проводить ли еженедельные занятия утром или вечером. Напишите две короткие фразы. Рубрика: выберите время, приведите один аргумент и подкрепите его примером из расписания; не утверждайте, что оно подходит всем.',
                    ['I would choose an evening session because several members finish work at six. For example, a 7 p.m. start gives them time to travel.'],
                    'Сначала назовите время и причину, затем добавьте конкретный пример.',
                    'Причина и пример показывают ход мысли без преувеличения её универсальности.')
    k.create(units, 'B1', 'Поддержать мнение доводом и примером',
             'Объяснить практический выбор через одну причину и подходящий пример.',
             'Сначала назовите позицию, затем добавьте релевантную причину. For example вводит пример, который помогает проверить, как предложение сработает в заданной ситуации.\n\n'
             'One reason to choose Saturday is that the shared room is available then. For example, all four volunteers can help.',
             [], 'I would choose an evening session because several members finish work at six.')


def build_express_concerns(units):
    k = Kit('b1.express-concerns', 1)
    k.choice('A schedule change may leave too little time to test a file. Which reply raises the concern without blaming anyone?',
             'I’m a little concerned that we may not have enough time to check the file.',
             ['You have made the schedule impossible.', 'This plan is careless.', 'I refuse to discuss the schedule.'],
             'Опишите возможный риск, а не обвиняйте собеседника.',
             'I’m concerned that… позволяет спокойно обозначить сомнение по поводу ситуации.')
    k.cloze('I’m concerned ___ the room may be too small for the group.', ['that'],
            'Введите союз перед целым предложением о причине беспокойства.',
            'После I’m concerned that можно назвать конкретную возможную проблему.')
    k.assemble('Спросите: «Можем проверить помещение в четверг?»',
               ['Could we check the room on Thursday?'],
               'Начните с Could we check… и назовите день.',
               'Could we check… задаёт нейтральный вопрос для проверки факта.')
    k.read('Room booking\nThe workshop has 18 places. Twenty people have registered. The organiser can add chairs, but the fire-safety limit is 20.',
           'What should the organiser check before adding chairs? Answer with three words.', ['the safety limit'],
           'Найдите ограничение перед решением добавить стулья.',
           'Нужно проверить fire-safety limit, а не предполагать, что вместимость можно менять.')
    k.dialogue(['Alex: We could invite everyone to the small room.',
                'Mina: I’m concerned that it may be crowded.',
                'Alex: What could we check first?'],
               'Ответьте за Mina: спокойно назовите, что стоит проверить до подтверждения места.',
               ['Could we check the room capacity before we confirm?',
                'Could we confirm how many people the room can safely hold?'],
               'Задайте вопрос о вместимости до подтверждения.',
               'Проверка конкретного факта помогает обсудить риск без обвинений.')
    k.write('Коллега предлагает отправить общий файл без проверки. Обозначьте сомнение и предложите проверить одну деталь.',
            ['I’m a little concerned that the dates may be out of date. Could we check the latest version first?',
             'I’m concerned that the schedule may have changed. Could we confirm the dates before sending it?'],
            'Назовите возможную проблему и задайте конкретный вопрос для проверки.',
            'Ответ отделяет сомнение от утверждения о том, кто допустил ошибку.')
    k.translate('Я беспокоюсь, что расписание может измениться. Можем уточнить время до рассылки?',
                ['I’m concerned that the schedule may change. Could we confirm the time before we send it?',
                 'I’m a little concerned that the schedule could change. Could we check the time before sending it?'],
                'Сохраните осторожность: возможное изменение не представлено как факт.',
                'May или could передаёт возможность, а Could we… формулирует следующий шаг.')
    k.open_response(WRITE,
                    'Вы помогаете организовать встречу в общем помещении. В списке 18 участников, а подтверждённая вместимость — 16 мест. Напишите организатору. Рубрика: обозначьте конкретное опасение, не обвиняйте людей и предложите проверить допустимый вариант до подтверждения.',
                    ['I’m concerned that there may not be enough seats for everyone. Could we check whether another room is available before we confirm the booking?'],
                    'Начните с I’m concerned that… и предложите одну проверку.',
                    'Сначала сообщите о возможном несоответствии, затем предложите проверить доступный вариант.')
    k.create(units, 'B1', 'Тактично обозначить опасение',
             'Спокойно назвать возможный риск и предложить проверить факт до принятия решения.',
             'Чтобы выразить сомнение без обвинения, используйте I’m concerned that… и назовите конкретное возможное последствие. Затем предложите проверку через Could we check whether…? Возможность не следует выдавать за установленный факт.\n\n'
             'I’m concerned that there may not be enough seats. Could we check the room capacity?',
             [], 'I’m concerned that there may not be enough seats for everyone.')


def build_negotiate_compromise(units):
    k = Kit('b2.negotiate-compromise', 1)
    k.choice('A team needs to share an update on Thursday, but testing needs one more day. Which reply offers a workable compromise?',
             'We could share a brief status on Thursday and send the tested version on Friday.',
             ['We must publish everything on Thursday, even if testing is unfinished.', 'The schedule is your problem.', 'Let us cancel the update without discussing another option.'],
             'Разделите короткое обновление и проверенную версию на два шага.',
             'Компромисс учитывает срок общения и необходимость завершить проверку.')
    k.cloze('We can send the full report on Friday, as long as testing ___ complete.', ['is'],
            'После as long as укажите условие в Present Simple.',
            'As long as вводит условие, при котором предложение остаётся приемлемым.')
    k.assemble('Предложите отправить итог в пятницу, если проверка будет завершена.',
               ['Send it Friday if testing is complete.'],
               'Назовите день и условие отправки.',
               'If testing is complete задаёт условие для отправки результата.')
    k.read('Release plan\nThe team can send a short progress note on Thursday. The tested package will be ready on Friday if the final check finds no blocking issue. The client needs an update before the weekly call.',
           'What can the team send before the tested package is ready? Answer with three words.', ['a short progress note'],
           'Найдите, что можно отправить в четверг.',
           'Клиент может получить короткое обновление до готовности проверенного пакета.')
    k.dialogue(['Nadia: The draft is ready, but the accessibility check needs another day.',
                'Omar: The client still needs an update tomorrow.',
                'Nadia: Could we separate the update from the final package?'],
               'Ответьте за Omar: предложите компромисс, сохранив завтрашнее обновление и время для проверки.',
               ['We could send a brief update tomorrow and share the checked package on Friday.',
                'That could work if we send the status tomorrow and keep Friday for the final check.'],
               'Сохраните короткий срок для статуса, а проверку не сокращайте.',
               'Ответ предлагает два шага и не утверждает, что финальный пакет уже готов.')
    k.write('Вам нужно согласовать срок короткого руководства. Предложите прислать оглавление в четверг, если полная проверка завершится в пятницу.',
            ['We could send the contents page on Thursday, provided that the full review is finished on Friday.',
             'Would Thursday work for the contents page, as long as we keep Friday for the full review?'],
            'Назовите ранний частичный результат и условие для полного завершения.',
            'Компромисс позволяет продвинуть работу, не обещая непроверенный результат.')
    k.translate('Мы можем подтвердить дату сегодня, если команда сначала проверит доступность комнаты.',
                ['We can confirm the date today as long as the team checks that the room is available first.',
                 'We could confirm the date today provided that the team checks the room availability first.'],
                'Назовите действие и условие, которое должно быть выполнено заранее.',
                'As long as и provided that вводят явное условие договорённости.')
    k.open_response(WRITE,
                    'План выпуска запрашивает короткий отчёт в среду, но итоговый файл требует проверки до четверга. Напишите коллеге. Рубрика: сохраните промежуточный статус в среду, не обещайте непроверенный итог и явно укажите условие для отправки финального файла.',
                    ['We could send a brief status on Wednesday and share the final file on Thursday, provided that the checks are complete.'],
                    'Разделите промежуточный статус и финальный результат; добавьте условие.',
                    'Модель согласует промежуточную коммуникацию с проверкой перед отправкой окончательного файла.')
    k.create(units, 'B2', 'Найти рабочий компромисс',
             'Согласовать промежуточный результат и условие для окончательного действия.',
             'Компромисс учитывает реальные ограничения обеих сторон. Разделите доступный промежуточный шаг и окончательный результат; условие обозначьте через as long as или provided that. Не обещайте результат до завершения необходимой проверки.\n\n'
             'We could send a brief status on Wednesday and share the final file on Thursday, provided that the checks are complete.',
             ['b2.interaction.meetings'], 'We could share a brief status on Thursday and send the tested version on Friday.')


def build_write_clear_email(units):
    k = Kit('b2.write-clear-email', 1)
    k.choice('A colleague needs to send a short project update. Which opening makes the purpose clear without adding unnecessary background?',
             'The room booking is confirmed. Could you send the final attendee count by Tuesday?',
             ['I am writing to discuss many things about the event.', 'You have not sent the numbers.', 'Please deal with this immediately.'],
             'Назовите актуальный факт и одну конкретную просьбу со сроком.',
             'Короткое сообщение сразу показывает контекст и ожидаемое действие.')
    k.cloze('Could you send the final attendee count ___ Tuesday?', ['by'],
            'Выберите предлог для срока «не позднее вторника».',
            'By Tuesday задаёт крайний срок получения информации.')
    k.assemble('Попросите прислать проверенную версию к четвергу.',
               ['Please send the checked version by Thursday.'],
               'Начните с Please и назовите действие со сроком.',
               'Краткая просьба содержит действие и понятный срок.')
    k.read('Subject: Thursday workshop\nThe room is booked for 18:00. Please confirm the equipment list by Tuesday so the organiser can prepare the tables.',
           'What should the recipient confirm? Answer with three words.', ['the equipment list'],
           'Найдите действие после Please.',
           'В письме просят подтвердить список оборудования.')
    k.dialogue(['Mina: I need to ask the venue about projector access.',
                'Alex: What should the email include?',
                'Mina: A clear question and a reply date.'],
               'Напишите одну вежливую просьбу площадке: уточните, будет ли доступен проектор, и попросите ответить до среды.',
               ['Could you confirm whether a projector will be available by Wednesday?',
                'Could you let me know by Wednesday whether a projector will be available?'],
               'Используйте косвенный вопрос с прямым порядком слов и задайте срок ответа.',
               'В письме ясно указаны нужные сведения и срок ответа.')
    k.open_response(WRITE,
                    'Lee пишет в рабочем чате: “I can send the attendee list on Friday.” Ответьте: поблагодарите за обновление, объясните, что организатору нужно время на подготовку, и попросите прислать список к полудню четверга.',
                    ['Thanks for the update, Lee. The organiser needs time to prepare the materials. Could you send the attendee list by noon on Thursday instead?',
                     'Thanks, Lee. To give the organiser time to prepare, could you share the attendee list by Thursday at noon?'],
                    'Подтвердите обновление, укажите причину и предложите новый срок.',
                    'Ответ учитывает исходное обещание и предлагает конкретное изменение без обвинения.')
    k.translate('Подтвердите получение плана и пришлите окончательный вариант до полудня в четверг.',
                ['Please confirm that you have received the plan and send the final version by noon on Thursday.'],
                'Сформулируйте два связанных действия и конкретный срок.',
                'Письмо отделяет подтверждение получения от отправки финальной версии.')
    k.open_response(WRITE,
                    'Команда готовит короткое письмо поставщику: вы получили обновлённый план, но не знаете, включена ли установка. Напишите ответ. Рубрика: подтвердите получение, задайте один прямой уточняющий вопрос и попросите ответить до вторника; не предполагайте, что услуга включена.',
                    ['Thank you for the updated plan. Could you confirm whether installation is included? Please let me know by Tuesday.',
                     'Thank you for the updated plan. Is installation part of the service? Could you confirm by Tuesday?'],
                    'Кратко подтвердите получение, затем уточните одну неизвестную деталь и срок.',
                    'Сообщение отделяет известный факт от вопроса и не выдаёт предположение за договорённость.')
    k.open_response(WRITE,
                    'A venue contact writes: “The room is available from 18:00. Chairs are included. Please tell me your setup time by Wednesday.” Reply: confirm the details, say your team will arrive at 18:00, ask whether you can place a small sign at the entrance, and request confirmation by Wednesday.',
                    ['Thanks for confirming the room and chairs. Our team will arrive at 18:00. Could we put a small sign by the entrance? Please let me know by Wednesday.',
                     'Thank you for the details. We will arrive at six. Would it be possible to place one sign at the entrance? Could you confirm by Wednesday?'],
                    'Подтвердите детали, укажите время прибытия и задайте вопрос со сроком.',
                    'Оба ответа подтверждают полученные сведения и уточняют разрешение на знак.')
    k.open_response(WRITE,
                    'A colleague writes: “We can send the figures today.” The totals will not be checked until tomorrow. Reply: acknowledge the suggestion, offer a brief status today and the checked figures tomorrow, and ask whether that plan works.',
                    ['Thanks for the suggestion. We can send a short status today and share the figures tomorrow after the totals are checked. Would that work for you?',
                     'I see why you want to send an update today. Let us share the status now and send the verified figures tomorrow. Does that plan work?'],
                    'Сохраните сегодняшнее обновление, проверку и срок отправки итогов.',
                    'Оба ответа не выдают непроверенные цифры за окончательные.')
    k.create(units, 'B2', 'Написать ясное рабочее письмо',
             'Передать контекст, сформулировать одну конкретную просьбу и обозначить срок ответа.',
             'Краткое рабочее письмо сообщает только нужный контекст, задаёт конкретный вопрос или действие и указывает срок. В косвенном вопросе сохраняйте прямой порядок слов: Could you confirm whether installation is included? Не представляйте неизвестное как факт.\n\n'
             'Thank you for the updated plan. Could you confirm whether installation is included by Tuesday?',
             ['b2.writing.professional-correspondence'], 'Could you confirm whether installation is included? Please reply by Tuesday.')


def build_summarize_discussion(units):
    k = Kit('b2.summarize-discussion', 1)
    k.choice('A meeting ends with a decision, an owner and a deadline. Which recap captures all three?',
             'We agreed that Nora will check the venue and send the final details by Monday.',
             ['The meeting was useful and everyone had ideas.', 'Someone should check the venue soon.', 'Nora mentioned a venue.'],
             'Проверьте, указаны ли решение, ответственный и срок.',
             'Хорошее резюме фиксирует согласованное действие, владельца задачи и срок.')
    k.cloze('We agreed ___ the venue team will send the updated plan by Tuesday.', ['that'],
            'Введите союз, связывающий agreed с содержанием решения.',
            'We agreed that вводит содержание общей договорённости.')
    k.assemble('Подведите итог: «Mina отправит обновление до пятницы».',
               ['Mina will send the update by Friday.'],
               'Назовите ответственного и срок действия.',
               'Краткий итог показывает, кто что сделает и когда.')
    k.read('Meeting notes\nDecision: keep the current workshop format. Owner: Lee will check the room capacity. Deadline: send the confirmed number by 14 June. Follow-up: review registrations next week.',
           'Who will check the room capacity? Answer with one name.', ['Lee'],
           'Сопоставьте пункт Owner с действием.',
           'В заметках за room capacity отвечает Lee.')
    k.dialogue(['Sam: We will keep the current workshop format.',
                'Rina: I can check the room capacity by Tuesday.',
                'Sam: Please send the confirmed number to the organiser.'],
               'Напишите короткий итог для участников: укажите решение, ответственного и срок.',
               ['We will keep the current workshop format. Rina will confirm the room capacity by Tuesday.',
                'The format stays the same, and Rina will send the confirmed room capacity by Tuesday.'],
               'Сначала назовите решение, затем действие Rina и срок.',
               'Итог фиксирует agreed action и не добавляет неизвестных обещаний.')
    k.write('После обсуждения команда решила оставить текущую форму регистрации. Lee проверит текст и отправит финальную версию до пятницы. Подведите итог в двух предложениях.',
            ['We agreed to keep the current registration form. Lee will check the wording and send the final version by Friday.'],
            'Отделите принятое решение от действия ответственного.',
            'Первое предложение фиксирует решение, второе — владельца задачи и срок.')
    k.translate('Мы договорились оставить дату встречи. Omar пришлёт обновлённый список до среды.',
                ['We agreed to keep the meeting date. Omar will send the updated list by Wednesday.'],
                'Назовите решение, ответственного и срок.',
                'Keep the meeting date передаёт решение, а Omar и by Wednesday — действие и срок.')
    k.open_response(WRITE,
                    'Встреча закончилась следующими договорённостями: формат остаётся прежним; Lee проверит доступность комнаты; Mina сообщит число участников до четверга. Напишите итог для команды. Рубрика: сохраните решение, укажите обоих ответственных и сроки; не добавляйте новые задачи.',
                    ['We agreed to keep the current format. Lee will check the room availability, and Mina will confirm the attendee count by Thursday.'],
                    'Сохраните принятое решение и перечислите владельцев с их действиями и сроком.',
                    'Резюме связывает каждое действие с ответственным и не меняет содержание договорённости.')
    k.create(units, 'B2', 'Подвести итог обсуждения',
             'Кратко зафиксировать решение, ответственных и сроки после рабочего обсуждения.',
             'В резюме отделяйте принятое решение от последующих действий. Для каждой задачи укажите ответственного и срок; не добавляйте обещания, которых не было в обсуждении.\n\n'
             'We agreed to keep the current format. Lee will check the room, and Mina will confirm the attendee count by Thursday.',
             ['b2.interaction.meetings'], 'We agreed to keep the format. Lee will check the room by Thursday.')