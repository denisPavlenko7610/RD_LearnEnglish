from UnitKit import Kit

SERVICE_DESCRIPTORS = (
    'a2.interaction.services',
    'a2.listening.short-messages',
    'a2.reading.messages',
    'a2.writing.messages',
    'a2.mediation.relay',
    'a2.vocabulary.range',
)

TALK_DESCRIPTORS = (
    'a2.interaction.conversation',
    'a2.listening.short-messages',
    'a2.reading.messages',
    'a2.writing.messages',
    'a2.mediation.relay',
    'a2.vocabulary.range',
)

INFO_DESCRIPTORS = (
    'a2.interaction.information',
    'a2.listening.short-messages',
    'a2.reading.messages',
    'a2.writing.messages',
    'a2.mediation.relay',
    'a2.vocabulary.range',
)


def extend_conversation(units):
    k = Kit('a2.conversation', 5)
    k.lex('catch', 'расслышать, уловить', 'words',
          'Sorry, I did not ___ that. (Простите, я не расслышал. Начните с c.)',
          'Could you speak up? I cannot ___ you. (Говорите громче? Я вас не улавливаю. Начните с c.)',
          'Catch — расслышать, уловить: I didn’t catch your name.')
    k.lex('repeat', 'повторять', 'words',
          'Could you ___ that, please? (Не могли бы вы повторить? Начните с r.)',
          'Please ___ the number slowly. (Пожалуйста, повторите номер медленно. Начните с r.)',
          'Repeat — повторять.')
    k.lex('explain', 'объяснять', 'words',
          'Can you ___ what this word means? (Можете объяснить, что значит это слово? Начните с e.)',
          'Let me ___ the problem. (Позвольте объяснить проблему. Начните с e.)',
          'Explain — объяснять.')
    k.lex('clear', 'ясный, понятный', 'words',
          'Is that ___? (Вам понятно? Начните с c.)',
          'The instructions are not ___. (Инструкции непонятны. Начните с c.)',
          'Clear — ясный, понятный.')
    k.lex('speak up', 'говорить громче', 'phrasal',
          'Could you ___, please? It is noisy. (Не могли бы вы говорить громче? Шумно. Два слова. Начните с s.)',
          'Please ___. I cannot hear you. (Пожалуйста, говорите громче. Я вас не слышу. Два слова. Начните с s.)',
          'Speak up — говорить громче.')
    k.lex('in other words', 'другими словами', 'expressions',
          'It is too expensive. ___, we cannot buy it. (Это слишком дорого. Другими словами, мы не можем это купить. Три слова. Начните с i.)',
          'I need more time. ___, the deadline is too early. (Мне нужно больше времени. Другими словами, срок слишком ранний. Три слова. Начните с i.)',
          'In other words — другими словами, то есть.')
    k.lex('for example', 'например', 'expressions',
          'I like sports, ___, football and tennis. (Я люблю спорт, например футбол и теннис. Два слова. Начните с f.)',
          'Please bring something warm, ___ a coat. (Принесите что-нибудь тёплое, например пальто. Два слова. Начните с f.)',
          'For example — например.')
    k.lex('I see', 'понятно, ясно', 'expressions',
          '‘The shop is closed on Mondays.’ ‘___.’ (Магазин по понедельникам закрыт. — Понятно. Два слова. Начните с i.)',
          '‘The bus is late because of the snow.’ ‘Oh, ___.’ (Автобус опаздывает из-за снега. — А, понятно. Два слова. Начните с i.)',
          'I see — «понятно», показывает, что вы поняли.')
    k.lex('exactly', 'именно, точно', 'words',
          '‘Do you mean Friday?’ ‘___!’ (Вы имеете в виду пятницу? — Именно! Начните с e.)',
          'That is ___ what I said. (Это именно то, что я сказал. Начните с e.)',
          'Exactly — именно, точно.')
    k.lex('misunderstand', 'неправильно понять', 'words',
          'I am sorry, I think I ___ you. (Простите, кажется, я вас неправильно понял. Начните с m.)',
          'I do not want to ___ the instructions. (Я не хочу неправильно понять инструкции. Начните с m.)',
          'Misunderstand — неправильно понять. Прошедшее время: misunderstood.')
    k.lex('make sense', 'иметь смысл, быть понятным', 'expressions',
          'This does not ___. Can you explain? (Это не имеет смысла. Можете объяснить? Два слова. Начните с m.)',
          'Does the plan ___? (План имеет смысл? Два слова. Начните с m.)',
          'Make sense — иметь смысл, быть понятным.')
    k.lex('what do you mean', 'что вы имеете в виду', 'expressions',
          '___ by “soon”? (Что вы имеете в виду под «скоро»? Четыре слова. Начните с w.)',
          '___? I do not follow. (Что вы имеете в виду? Я не понимаю. Четыре слова. Начните с w.)',
          'What do you mean? — Что вы имеете в виду? Вопрос, чтобы уточнить смысл.')

    k.choice('Sorry, I did not ___ that. Could you repeat it?', 'catch', ['catches', 'catching', 'caught'],
             'После did not глагол в начальной форме.', 'I did not catch that. После did not глагол не меняется.')
    k.cloze('Do you ___ this Friday or next Friday? (Вы имеете в виду эту пятницу или следующую?)', ['mean'],
            'Нужен глагол для уточнения смысла.', 'Do you mean this Friday? Do you mean … — вопрос для проверки догадки.',
            review=('Do you ___ the blue one? (Вы имеете в виду синий?)',
                    'Do you mean the blue one? Do you mean … — вопрос для проверки догадки.'))
    k.cloze('Could you ___ that again, please? (Не могли бы вы повторить это ещё раз? Используйте say.)', ['say'],
            'После could глагол в начальной форме.', 'Could you say that again? После could глагол стоит без to.',
            review=('Could you ___ it more slowly? (Не могли бы вы сказать это помедленнее? Используйте say.)',
                    'Could you say it more slowly? После could глагол стоит без to.'))
    k.assemble('Скажите: «Простите, я не расслышал.»', ["Sorry, I didn't catch that.", 'Sorry, I did not catch that.'],
               'Начните с Sorry.', "Sorry, I didn't catch that. После didn't глагол в начальной форме.")
    k.assemble('Спросите: «Вы имеете в виду пятницу?»', ['Do you mean Friday?'], 'Начните с Do you mean.',
               'Do you mean Friday? — вопрос для проверки догадки.')
    k.assemble('Попросите: «Можете говорить медленнее?»', ['Could you speak more slowly?'], 'Начните с Could you.',
               'Could you speak more slowly? More slowly — медленнее.')
    k.fix('Could you to say that again? Исправьте фразу.', ['Could you say that again'], 'После could нет to.',
          'Could you say that again? После could глагол стоит без to.')
    k.fix('What means this word? Исправьте вопрос.', ['What does this word mean'], 'В вопросе нужен does.',
          'What does this word mean? В вопросе перед подлежащим стоит does.')
    k.translate('Простите, не могли бы вы повторить? Используйте repeat.',
                ['Sorry, could you repeat that', 'Sorry could you repeat that'], 'После could глагол без to.',
                'Sorry, could you repeat that? — вежливая просьба повторить.')
    k.write('Коллега говорит быстро. Попросите: «Не могли бы вы говорить помедленнее, пожалуйста?» Начните с Could you.',
            ['Could you speak more slowly, please', 'Could you speak more slowly please',
             'Could you speak slower, please', 'Could you speak slower please'], 'После could глагол без to.',
            'Could you speak more slowly, please? — вежливая просьба.')
    k.write('Проверьте понимание: «Вы имеете в виду эту пятницу?» Начните с Do you mean.', ['Do you mean this Friday'],
            'Нужен вопрос с do.', 'Do you mean this Friday? Do you mean … — проверка догадки.',
            review=('Менеджер говорит “next week”. Уточните: «Вы имеете в виду эту пятницу?» Напишите: ___',
                    'Do you mean this Friday? Do you mean … — проверка догадки.'))
    k.relay('Коллега не расслышал. В записке: Meeting moved to 3:30\n\n'
            'Скажите ему по-английски, на какое время перенесли встречу. Начните с The meeting is.',
            ['The meeting is at three thirty', 'The meeting is at 3:30', 'The meeting is at half past three'],
            'Возьмите время из записки.', 'The meeting is at three thirty. Перед точным временем используется at.')
    k.read('A: The delivery is on the 13th. B: Sorry, did you say the 13th or the 30th? A: The 13th, one-three. '
           'B: Thanks, I see.', 'Which date is correct? Write the number in digits.', ['13', '13th'],
           'Ответ A после вопроса B.', 'A уточняет: The 13th, one-three. Правильная дата — 13-е.')
    k.listen('The meeting is on Tuesday, not Thursday.', 'Какой день правильный? Напишите день.', ['Tuesday', 'on Tuesday'],
             'Правильный день назван первым.', 'Говорящий: on Tuesday, not Thursday. Встреча во вторник.')
    k.dialogue(['Tom: The password is blue, one, two, three.', 'Anna: Sorry, I did not catch that. Was it blue one two three?',
                'Tom: Yes, exactly.'],
               'Какое слово — первая часть пароля? Напишите слово.', ['blue'], 'Слово названо в первой реплике.',
               'Том говорит: blue, one, two, three. Первая часть пароля — blue.')
    k.listen('Platform six, not sixteen. The train leaves at nine.',
             'Объявление уточняет платформу. Какая платформа? Напишите цифрой.', ['6', 'six'],
             'Правильный номер назван первым.', 'Говорящий: Platform six, not sixteen. Платформа 6.', transfer=True)
    k.read('Message: Meeting on Monday at ten. Sorry, I mean Tuesday at ten! Please ignore the first message. Eva',
           'Which day is the meeting? Write the day.', ['Tuesday', 'on Tuesday'], 'Найдите слова Sorry, I mean.',
           'Eva исправляется: I mean Tuesday. Встреча во вторник.', transfer=True)
    k.write('Вы не поняли слово. Спросите: «Что вы имеете в виду под “soon”?» Начните с What do you mean.',
            ['What do you mean by soon', 'What do you mean by “soon”', 'What do you mean by "soon"'],
            'После mean нужен предлог by.', 'What do you mean by soon? What do you mean by … — уточнение смысла.',
            transfer=True)
    k.dialogue(['You: Sorry, did you say fifteen or fifty?', 'Colleague: Fifteen. One-five.', 'You: I see, thanks.'],
               'Какое число правильное? Напишите цифрами.', ['15', 'fifteen'], 'Ответ коллеги на вопрос.',
               'Коллега уточняет: Fifteen. One-five. Правильное число — 15.', transfer=True)
    k.apply(units, None, (
        'В разговоре важнее восстановить понимание, чем сделать вид, что всё ясно. Could you say that again? — вежливая '
        'просьба повторить. What do you mean by …? — уточнение смысла. Do you mean …? — проверка догадки. Sorry, I '
        'didn’t catch that — «Простите, я не расслышал». Для русскоязычных: после could глагол стоит без to.'
        '\n\nCould you say that again, please?\nDo you mean this Friday?'),
        TALK_DESCRIPTORS, 'Sorry, I didn’t catch that. Could you say it again?')


def extend_delivery_update(units):
    k = Kit('a2.delivery-update', 6)
    k.lex('parcel', 'посылка', 'words',
          'My ___ has not arrived yet. (Моя посылка ещё не пришла. Начните с p.)',
          'I am waiting for a ___ from Spain. (Я жду посылку из Испании. Начните с p.)',
          'Parcel — посылка.')
    k.lex('deliver', 'доставлять', 'words',
          'They ___ on Mondays. (Они доставляют по понедельникам. Начните с d.)',
          'Can you ___ it to my office? (Можете доставить это в мой офис? Начните с d.)',
          'Deliver — доставлять.')
    k.lex('delivery', 'доставка', 'words',
          'The ___ is on Thursday. (Доставка в четверг. Начните с d.)',
          'Is ___ free? (Доставка бесплатная? Начните с d.)',
          'Delivery — доставка.')
    k.lex('courier', 'курьер', 'words',
          'The ___ called me an hour ago. (Курьер позвонил мне час назад. Начните с c.)',
          'A ___ brought the parcel. (Курьер привёз посылку. Начните с c.)',
          'Courier — курьер.')
    k.lex('track', 'отслеживать', 'words',
          'You can ___ your parcel online. (Вы можете отслеживать посылку онлайн. Начните с t.)',
          'I want to ___ my order. (Я хочу отследить свой заказ. Начните с t.)',
          'Track — отслеживать.')
    k.lex('tracking number', 'номер для отслеживания', 'expressions',
          'Can I have the ___, please? (Можно номер для отслеживания? Два слова. Начните с t.)',
          'I lost the ___ for my parcel. (Я потерял номер для отслеживания посылки. Два слова. Начните с t.)',
          'Tracking number — номер для отслеживания посылки.')
    k.lex('depot', 'склад, пункт выдачи', 'words',
          'The parcel is still at the ___. (Посылка всё ещё на складе. Начните с d.)',
          'You can collect it from the ___. (Вы можете забрать её со склада. Начните с d.)',
          'Depot — склад, пункт выдачи у перевозчика.')
    k.lex('collect', 'забирать', 'words',
          'You can ___ the parcel tomorrow. (Вы можете забрать посылку завтра. Начните с c.)',
          'I need to ___ my keys from the office. (Мне нужно забрать ключи из офиса. Начните с c.)',
          'Collect — забирать.')
    k.lex('still', 'всё ещё', 'words',
          'It is ___ at the depot. (Она всё ещё на складе. Начните с s.)',
          'The parcel is ___ on the way. (Посылка всё ещё в пути. Начните с s.)',
          'Still — всё ещё.')
    k.lex('on its way', 'в пути', 'expressions',
          'Your parcel is ___. (Ваша посылка в пути. Три слова. Начните с o.)',
          'The order is ___ to you. (Заказ идёт к вам. Три слова. Начните с o.)',
          'On its way — в пути, уже едет.')
    k.lex('out for delivery', 'передано курьеру', 'expressions',
          'The status says: ___. (В статусе написано: передано курьеру. Четыре слова. Начните с o.)',
          'It is ___ today. (Сегодня посылка у курьера на доставке. Четыре слова. Начните с o.)',
          'Out for delivery — передано курьеру для доставки.')
    k.lex('sign for', 'расписаться при получении', 'phrasal',
          'You need to ___ the parcel. (Вам нужно расписаться за посылку. Два слова. Начните с s.)',
          'Can my neighbour ___ it? (Может мой сосед расписаться за неё? Два слова. Начните с s.)',
          'Sign for — расписаться при получении.')

    k.choice('Has the parcel arrived ___?', 'yet', ['already', 'ago', 'before'], 'Вопрос о том, пришла ли она уже.',
             'Has the parcel arrived yet? Yet стоит в конце вопроса.')
    k.cloze('It has ___ arrived. It is on my desk. (Она уже пришла. Она у меня на столе.)', ['already'],
            'Действие уже произошло.', 'It has already arrived. Already — «уже» в утверждении.',
            review=('The courier has ___ called. He is outside. (Курьер уже позвонил. Он снаружи.)',
                    'The courier has already called. Already — «уже» в утверждении.'))
    k.cloze('We ___ the parcel yesterday. (Мы отправили посылку вчера. Используйте send.)', ['sent'],
            'Yesterday — Past Simple.', 'We sent the parcel yesterday. Sent — Past Simple от send.',
            review=('They ___ my order last week. (Они отправили мой заказ на прошлой неделе. Используйте send.)',
                    'They sent my order last week. Sent — Past Simple от send.'))
    k.assemble('Спросите: «Моя посылка уже пришла?»', ['Has my parcel arrived yet?'], 'Начните с Has.',
               'Has my parcel arrived yet? Has + причастие и yet в конце.')
    k.assemble('Скажите: «Она ещё не пришла.»', ["It hasn't arrived yet.", 'It has not arrived yet.'], 'Начните с It.',
               "It hasn't arrived yet. Yet стоит в конце отрицания.")
    k.assemble('Спросите: «Можно отследить мою посылку?»', ['Can I track my parcel?'], 'Начните с Can I.',
               'Can I track my parcel? Track — отслеживать.')
    k.fix('Has the parcel arrive yet? Исправьте глагол.', ['Has the parcel arrived yet'], 'После has нужно причастие.',
          'Has the parcel arrived yet? После has глагол стоит в форме причастия.')
    k.fix('The parcel has arrived yesterday. Исправьте фразу.', ['The parcel arrived yesterday'],
          'Со словом yesterday нужен Past Simple.', 'The parcel arrived yesterday. Точное время в прошлом требует Past Simple.')
    k.translate('Курьер уже приехал. Начните с The courier.',
                ['The courier has already arrived', 'The courier has arrived already'], 'Нужны has и already.',
                'The courier has already arrived. Present Perfect с already.')
    k.write('Поддержка спрашивает: “What is your tracking number?” Ответьте: «У меня нет номера для отслеживания.» '
            'Начните с I do not have.',
            ['I do not have a tracking number', "I don't have a tracking number", 'I don’t have a tracking number'],
            'Перед tracking number нужен артикль a.', 'I do not have a tracking number. Артикль a нужен перед number.')
    k.write('Спросите в магазине: «Когда придёт моя посылка?» Начните с When.',
            ['When will my parcel arrive', 'When is my parcel going to arrive'], 'Нужны will или going to.',
            'When will my parcel arrive? Will — вопрос о будущем.')
    k.relay('Сосед не видит сообщение. В сообщении: Parcel: out for delivery, today\n\n'
            'Скажите ему по-английски, что посылка сегодня у курьера. Начните с Your parcel is.',
            ['Your parcel is out for delivery today'], 'Возьмите статус из сообщения.',
            'Your parcel is out for delivery today. Out for delivery — передано курьеру.')
    k.read('Tracking update\nMonday: Parcel left the depot.\nTuesday: Delivery attempt. Nobody at home.\n'
           'Wednesday: Parcel at local depot. Collect from the depot.', 'Where can you collect the parcel? Write two words.',
           ['the depot', 'local depot', 'the local depot'], 'Найдите слова Collect from.',
           'Collect from the depot — забрать можно со склада.')
    k.listen('Your parcel is out for delivery today.', 'Сообщение о доставке. Когда доставят? Напишите одно слово.',
             ['today'], 'Время названо в конце.', 'Сообщение: out for delivery today. Доставят сегодня.')
    k.dialogue(['Support: Have you checked the tracking number?', 'You: Yes. It says out for delivery.',
                'Support: Then the courier is on the way.', 'You: Thanks. I will wait at home.'],
               'Что герой будет делать? Напишите три слова.', ['wait at home'], 'Ответ героя в последней реплике.',
               'Вы говорите: I will wait at home. Вы будете ждать дома.')
    k.listen('The courier tried to deliver at ten, but nobody was home.',
             'Курьер сообщает. Во сколько он приезжал? Напишите цифрами.', ['10', 'ten'],
             'Время названо после слов deliver at.', 'Курьер говорит: at ten. Он приезжал в десять.', transfer=True)
    k.read('Message: Your parcel has not arrived yet. It is delayed because of the snow. We will deliver it on Friday. '
           'Sorry for the delay.', 'When will they deliver it? Write the day.', ['Friday', 'on Friday'],
           'Найдите слова We will deliver it.', 'We will deliver it on Friday — доставят в пятницу.', transfer=True)
    k.write('Вы звоните в службу доставки. Спросите: «Посылка уже в пути?» Начните с Is my parcel.',
            ['Is my parcel on its way', 'Is my parcel on its way yet'], 'Нужно выражение on its way.',
            'Is my parcel on its way? On its way — в пути.', transfer=True)
    k.dialogue(['You: Has my order arrived yet?', 'Shop: Not yet. It is still at the depot.', 'You: Can I collect it myself?',
                'Shop: Yes, from tomorrow.'],
               'Когда можно забрать заказ? Напишите одно слово.', ['tomorrow', 'from tomorrow'],
               'Ответ магазина в последней реплике.', 'Магазин говорит: from tomorrow. Забрать можно завтра.',
               transfer=True)
    k.apply(units, None, (
        'Has it arrived yet? — «Она уже пришла?». Yet стоит в конце вопроса или отрицания; already — «уже» в '
        'утверждении. Track — отслеживать посылку, deliver — доставлять, collect — забирать. Для русскоязычных: в вопросе '
        'с yet нужен Present Perfect, а не Past Simple.'
        '\n\nHas the parcel arrived yet? — Посылка уже пришла?\nIt hasn’t arrived yet. — Она ещё не пришла.'),
        INFO_DESCRIPTORS, 'Has my parcel arrived yet?')


def extend_change_booking(units):
    k = Kit('a2.change-booking', 6)
    k.lex('reschedule', 'перенести на другое время', 'words',
          'I need to ___ my appointment. (Мне нужно перенести встречу. Начните с r.)',
          'Can we ___ the meeting for Friday? (Можем перенести встречу на пятницу? Начните с r.)',
          'Reschedule — перенести на другое время.')
    k.lex('slot', 'свободное время для записи', 'words',
          'Do you have a free ___ on Friday? (Есть свободное время в пятницу? Начните с s.)',
          'The last ___ is at five. (Последнее время для записи в пять. Начните с s.)',
          'Slot — свободное время для записи.')
    k.lex('convenient', 'удобный', 'words',
          'Is Friday ___ for you? (Вам удобна пятница? Начните с c.)',
          'What time is ___? (Какое время вам удобно? Начните с c.)',
          'Convenient — удобный.')
    k.lex('earlier', 'раньше, более ранний', 'words',
          'Is there an ___ time? (Есть время пораньше? Начните с e.)',
          'Could we meet ___? (Можем встретиться раньше? Начните с e.)',
          'Earlier — раньше. Later — позже.')
    k.lex('later', 'позже, более поздний', 'words',
          'Can we talk ___? (Можем поговорить позже? Начните с l.)',
          'A ___ time is better for me. (Более позднее время мне удобнее. Начните с l.)',
          'Later — позже, более поздний.')
    k.lex('instead', 'вместо этого', 'words',
          'I cannot come on Monday. How about Tuesday ___? (Я не могу в понедельник. Как насчёт вторника вместо этого? Начните с i.)',
          'We cannot meet on Friday, so let’s meet on Saturday ___. (В пятницу не получится, давайте встретимся вместо этого в субботу. Начните с i.)',
          'Instead — вместо этого.')
    k.lex('booking', 'бронирование', 'words',
          'I have a ___ for Friday. (У меня бронь на пятницу. Начните с b.)',
          'Can I change my ___? (Могу я изменить бронь? Начните с b.)',
          'Booking — бронирование.')
    k.lex('change', 'менять, изменять', 'words',
          'Can I ___ my appointment? (Могу я изменить время приёма? Начните с c.)',
          'I want to ___ the date. (Я хочу изменить дату. Начните с c.)',
          'Change — менять, изменять.')
    k.lex('that works for me', 'мне подходит', 'expressions',
          '‘How about Friday at ten?’ ‘___.’ (Как насчёт пятницы в десять? — Мне подходит. Четыре слова. Начните с t.)',
          'Tuesday at six? Yes, ___. (Вторник в шесть? Да, мне подходит. Четыре слова. Начните с t.)',
          'That works for me — «мне подходит», согласие с предложением времени.',
          answers=['that works for me', 'that works'])
    k.lex('in the afternoon', 'днём, после обеда', 'expressions',
          'I am free ___. (Днём я свободен. Три слова. Начните с i.)',
          'Is ___ OK for you? (Вам подходит время после обеда? Три слова. Начните с i.)',
          'In the afternoon — днём, после обеда.')
    k.lex('first thing', 'с самого утра', 'expressions',
          'I can meet you ___ on Monday. (Я могу встретиться с вами с самого утра в понедельник. Два слова. Начните с f.)',
          'The doctor sees patients ___ in the morning. (Врач принимает с самого начала утра. Два слова. Начните с f.)',
          'First thing — с самого утра, в первую очередь.')
    k.lex('at short notice', 'в последний момент', 'expressions',
          'I am sorry to cancel ___. (Простите, что отменяю в последний момент. Три слова. Начните с a.)',
          'They changed the plan ___. (Они изменили план в последний момент. Три слова. Начните с a.)',
          'At short notice — в последний момент, с коротким предупреждением.')

    k.choice('Does Tuesday work ___ you?', 'for', ['to', 'at', 'of'], 'Нужен предлог, который показывает, для кого.',
             'Does Tuesday work for you? Work for you — подходить вам.')
    k.cloze('Could we move it ___ Monday? (Можем перенести на понедельник?)', ['to'], 'Нужен предлог направления.',
            'Could we move it to Monday? Move it to — перенести на.',
            review=('Could we move the meeting ___ Wednesday? (Можем перенести встречу на среду?)',
                    'Could we move the meeting to Wednesday? Move it to — перенести на.'))
    k.cloze('Friday at ten ___ for me. (Пятница в десять мне подходит. Используйте work.)', ['works'],
            'Friday at ten — одно время, нужно -s.', 'Friday at ten works for me. С одним подлежащим глагол получает -s.',
            review=('Tuesday ___ for me. (Вторник мне подходит. Используйте work.)',
                    'Tuesday works for me. С одним подлежащим глагол получает -s.'))
    k.assemble('Спросите: «Вам подходит пятница?»', ['Does Friday work for you?'], 'Начните с Does.',
               'Does Friday work for you? После does глагол без -s.')
    k.assemble('Предложите: «Можем встретиться пораньше в пятницу?»', ['Could we meet earlier on Friday?'],
               'Начните с Could we.', 'Could we meet earlier on Friday? Earlier — раньше.')
    k.assemble('Скажите: «К сожалению, мне нужно всё перенести.»',
               ['I am afraid I need to reschedule.', "I'm afraid I need to reschedule."], 'Начните с I am afraid.',
               'I am afraid I need to reschedule. I am afraid смягчает плохую новость.')
    k.fix('Could we move it on Friday? Исправьте предлог.', ['Could we move it to Friday'], 'Нужен предлог направления.',
          'Could we move it to Friday? Move it to — перенести на.')
    k.fix('Does Friday works for you? Исправьте глагол.', ['Does Friday work for you'], 'После does глагол без -s.',
          'Does Friday work for you? После does глагол не меняется.')
    k.translate('Мне подходит пятница в десять. Начните с Friday.',
                ['Friday at ten works for me', 'Friday at 10 works for me'], 'Нужно слово works.',
                'Friday at ten works for me. Works for me — мне подходит.')
    k.write('Регистратор: “We have a slot on Thursday.” Предложите другой день: «Можем перенести на понедельник?» '
            'Начните с Could we.', ['Could we move it to Monday'], 'Нужны move it to.',
            'Could we move it to Monday? — вежливое предложение переноса.')
    k.write('Подтвердите: «Да, вторник в три мне подходит.» Начните с Yes.',
            ['Yes, Tuesday at three works for me', 'Yes, Tuesday at three works', 'Yes, Tuesday at 3 works for me',
             'Yes, Tuesday at 3 works'], 'Нужно слово works.', 'Yes, Tuesday at three works for me. Works for me — подходит.',
            review=('Врач предлагает вторник в три. Ответьте: «Да, вторник в три мне подходит.» Напишите: ___',
                    'Yes, Tuesday at three works for me. Works for me — подходит.'))
    k.skills[-1]['dialogue'] = 'Receptionist: We have an opening on Tuesday at three.\n\nYou: Is that the only available time?\n\nReceptionist: That is our only opening this week.'
    k.relay('Коллега не видит письмо. В письме: Your appointment: Wed 15 May, 10:00\n\n'
            'Скажите ему по-английски, когда запись. Начните с The appointment is on.',
            ['The appointment is on Wednesday at ten', 'The appointment is on Wednesday at 10',
             'The appointment is on Wednesday at 10:00'], 'Возьмите день и время из письма.',
            'The appointment is on Wednesday at ten. On — перед днём, at — перед временем.')
    k.read('Hello Mr Park, I am sorry, but I have to cancel your appointment on Monday because the doctor is ill. We '
           'have a new slot on Thursday at nine. Please confirm by email. Reception',
           'When is the new slot? Write the day and time.', ['Thursday at nine', 'Thursday at 9', 'Thursday at 9:00'],
           'Найдите слова new slot.', 'We have a new slot on Thursday at nine — новое время в четверг в девять.')
    k.listen('Can we move our meeting to Friday at two?', 'Коллега предлагает перенос. На какой день? Напишите день.',
             ['Friday', 'to Friday'], 'День назван после слов move our meeting to.',
             'Говорящий: to Friday at two. Перенос на пятницу.')
    k.dialogue(['Reception: We have a slot on Monday at nine.', 'You: Sorry, I cannot do mornings. Is there anything later?',
                'Reception: Yes, Monday at four.', 'You: That works for me.'],
               'Во сколько герой запишется? Напишите цифрой.', ['4', 'four'], 'Герой соглашается на предложенное время.',
               'Регистратор предлагает Monday at four, и вы отвечаете: That works for me.')
    k.listen('I am afraid I cannot come on Friday. Could we meet on Monday?',
             'Человек просит о переносе. На какой день он предлагает? Напишите день.', ['Monday', 'on Monday'],
             'Новый день назван во втором предложении.', 'Говорящий: meet on Monday. Он предлагает понедельник.',
             transfer=True)
    k.read('Message: Hi Eva, my train is late, so I will be there at eleven, not at ten. Could we start the meeting at '
           'eleven? Tom', 'What time does Tom suggest? Write the time in digits.', ['11', '11:00', 'eleven'],
           'Найдите слова start the meeting at.', 'Tom предлагает: start the meeting at eleven. Встреча в 11.',
           transfer=True)
    k.write('Врач предлагает среду. Предложите четверг: «Может, лучше четверг?» Начните с How about.',
            ['How about Thursday', 'How about Thursday instead'], 'Нужно выражение how about.',
            'How about Thursday? — предложение другого дня.', transfer=True)
    k.dialogue(['You: Could we move my appointment to Friday?',
                'Receptionist: I am sorry, Friday is full. We have Thursday.', 'You: Thursday is fine.'],
               'На какой день перенесли запись? Напишите день.', ['Thursday', 'on Thursday'],
               'Герой соглашается на предложенный день.', 'Вы говорите: Thursday is fine. Запись перенесли на четверг.',
               transfer=True)
    k.apply(units, None, (
        'Could we move it to …? — вежливый способ предложить перенос. Does Friday work for you? — «Вам подходит '
        'пятница?» Reschedule — перенести на другое время, change — изменить, confirm — подтвердить. Для русскоязычных: '
        '«в пятницу» — on Friday, «в десять» — at ten, а «на пятницу» после move — to Friday.'
        '\n\nCould we move it to Friday? — Можем перенести на пятницу?\nFriday works for me. — Мне подходит пятница.'),
        SERVICE_DESCRIPTORS, 'Could we move our appointment to Friday?')


def extend_return_item(units):
    k = Kit('a2.return-item', 6)
    k.lex('exchange', 'обменять', 'words',
          'Can I ___ this for a larger size? (Можно обменять это на размер побольше? Начните с e.)',
          'I would like to ___ these shoes. (Я хотел бы обменять эти туфли. Начните с e.)',
          'Exchange — обменять. Exchange X for Y.')
    k.lex('refund', 'возврат денег', 'words',
          'I would like a ___, please. (Я хотел бы вернуть деньги. Начните с r.)',
          'The shop gave me a full ___. (Магазин вернул мне все деньги. Начните с r.)',
          'Refund — возврат денег.')
    k.lex('replacement', 'замена', 'words',
          'Would you like a ___ or your money back? (Вы хотите замену или деньги обратно? Начните с r.)',
          'I need a ___ for this phone. (Мне нужна замена для этого телефона. Начните с r.)',
          'Replacement — замена.')
    k.lex('faulty', 'неисправный, бракованный', 'words',
          'The headphones are ___. (Наушники неисправны. Начните с f.)',
          'This is a ___ product. (Это бракованный товар. Начните с f.)',
          'Faulty — неисправный, бракованный.')
    k.lex('damaged', 'повреждённый', 'words',
          'The box was ___ when it arrived. (Коробка пришла повреждённой. Начните с d.)',
          'I do not want a ___ coat. (Я не хочу повреждённое пальто. Начните с d.)',
          'Damaged — повреждённый.')
    k.lex('warranty', 'гарантия', 'words',
          'The phone has a two-year ___. (На телефон дана двухлетняя гарантия. Начните с w.)',
          'Is it still under ___? (Он ещё на гарантии? Начните с w.)',
          'Warranty — гарантия.')
    k.lex('hole', 'дырка', 'words',
          'There is a ___ in my sock. (В моём носке дырка. Начните с h.)',
          'I found a small ___ in the bag. (Я нашёл в сумке маленькую дырку. Начните с h.)',
          'Hole — дырка.')
    k.lex('stain', 'пятно', 'words',
          'There is a ___ on the shirt. (На рубашке пятно. Начните с s.)',
          'I cannot remove this ___. (Я не могу отстирать это пятно. Начните с s.)',
          'Stain — пятно.')
    k.lex('fit', 'подходить по размеру', 'words',
          'These trousers do not ___. (Эти брюки мне не подходят по размеру. Начните с f.)',
          'Does the jacket ___ you? (Куртка вам подходит по размеру? Начните с f.)',
          'Fit — подходить по размеру.')
    k.lex('wrong', 'неправильный, не тот', 'words',
          'I think this is the ___ size. (Я думаю, это не тот размер. Начните с w.)',
          'You gave me the ___ colour. (Вы дали мне не тот цвет. Начните с w.)',
          'Wrong — неправильный, не тот.')
    k.lex('within 14 days', 'в течение 14 дней', 'expressions',
          'You can return it ___. (Вы можете вернуть это в течение 14 дней. Три слова. Начните с w.)',
          'The refund arrives ___. (Деньги вернутся в течение 14 дней. Три слова. Начните с w.)',
          'Within 14 days — в течение 14 дней.', answers=['within 14 days', 'within fourteen days'])
    k.lex('money back', 'деньги обратно', 'expressions',
          'I want my ___, please. (Я хочу получить свои деньги обратно. Два слова. Начните с m.)',
          'You can have your ___ in cash. (Вы можете получить деньги обратно наличными. Два слова. Начните с m.)',
          'Money back — деньги обратно.')

    k.choice('Can I exchange this ___ a larger one?', 'for', ['to', 'with', 'at'], 'Exchange X for Y.',
             'Exchange this for a larger one — обменять это на размер больше.')
    k.cloze('The headphones ___ not work. (Наушники не работают.)', ['do'], 'Headphones — множественное число.',
            'The headphones do not work. Headphones — множественное число, нужен do.',
            review=('The shoes ___ not fit. (Туфли не подходят.)', 'The shoes do not fit. Shoes — множественное число, нужен do.'))
    k.cloze('I ___ the shirt yesterday, and it is damaged. (Я купил рубашку вчера, и она повреждена. Используйте buy.)',
            ['bought'], 'Yesterday — Past Simple.', 'I bought the shirt yesterday. Bought — Past Simple от buy.',
            review=('She ___ the phone last week, and it is faulty. (Она купила телефон на прошлой неделе, и он неисправен. Используйте buy.)',
                    'She bought the phone last week. Bought — Past Simple от buy.'))
    k.assemble('Попросите: «Можно вернуть деньги, пожалуйста?»', ['Could I have a refund, please?'], 'Начните с Could I.',
               'Could I have a refund, please? — вежливая просьба.')
    k.assemble('Скажите: «Эта рубашка мне мала.»', ['This shirt is too small for me.'], 'Начните с This shirt.',
               'This shirt is too small for me. Too small — слишком маленькая.')
    k.assemble('Спросите: «Он ещё на гарантии?»', ['Is it still under warranty?'], 'Начните с Is it.',
               'Is it still under warranty? Under warranty — на гарантии.')
    k.fix('I want to exchange it to a larger one. Исправьте предлог.', ['I want to exchange it for a larger one'],
          'Нужен другой предлог.', 'I want to exchange it for a larger one. Exchange X for Y.')
    k.fix('The headphones does not work. Исправьте глагол.',
          ['The headphones do not work', "The headphones don't work", 'The headphones don’t work'],
          'Headphones — множественное число.', 'The headphones do not work. С множественным числом нужен do.')
    k.translate('У меня есть чек. Начните с I have.', ['I have the receipt', 'I have a receipt', 'I have my receipt'],
                'Нужен артикль или притяжательное слово.', 'I have the receipt. Receipt — чек.')
    k.write('Продавец спрашивает: “What is the problem?” Ответьте: «Наушники не работают.» Начните с The headphones.',
            ["The headphones don't work", 'The headphones do not work', 'The headphones don’t work'],
            'Headphones — множественное число.', 'The headphones do not work. С множественным числом нужен do.',
            review=('Сотрудник спрашивает: “What seems to be the problem?” Ответьте: «Наушники не работают.» Напишите: ___',
                    'The headphones do not work. С множественным числом нужен do.'))
    k.write('Попросите замену: «Я хотел бы замену, пожалуйста.» Начните с I would like.',
            ['I would like a replacement, please', 'I would like a replacement please', "I'd like a replacement, please",
             "I'd like a replacement please"], 'Перед replacement нужен артикль a.',
            'I would like a replacement, please. Would like — вежливое «хотел бы».')
    k.relay('Друг не видит правила. На табличке: Returns within 14 days. Receipt needed.\n\n'
            'Скажите ему по-английски, сколько дней на возврат. Начните с You can return.',
            ['You can return it within 14 days', 'You can return it within fourteen days',
             'You can return items within 14 days', 'You can return items within fourteen days'],
            'Возьмите срок с таблички.', 'You can return it within 14 days. Within 14 days — в течение 14 дней.')
    k.read('Return policy: You can exchange items within 30 days. You can get a refund within 14 days. Please bring your '
           'receipt. Sale items cannot be returned.', 'Can you return sale items? Write yes or no.', ['no'],
           'Найдите слова Sale items.', 'Sale items cannot be returned — товары по акции вернуть нельзя.')
    k.listen('I would like to return this jacket, please.', 'Покупатель говорит. Что он хочет вернуть? Напишите одно слово.',
             ['jacket', 'this jacket'], 'Предмет назван после слова return.',
             'Покупатель говорит: return this jacket. Он хочет вернуть куртку.')
    k.dialogue(['Assistant: What is the problem?', 'You: The zip is broken.',
                'Assistant: Would you like a replacement or a refund?', 'You: A replacement, please.'],
               'Что выбирает герой? Напишите одно слово.', ['replacement', 'a replacement'], 'Выбор героя в последней реплике.',
               'Вы говорите: A replacement, please. Вы выбираете замену.')
    k.listen('You can have a full refund within fourteen days.',
             'Магазин объясняет правило. В течение скольких дней можно вернуть деньги? Напишите цифрами.',
             ['14', 'fourteen'], 'Срок назван после слова within.', 'Говорящий: within fourteen days. Срок 14 дней.',
             transfer=True)
    k.read('Email: Thank you for your message. We are sorry that the lamp was damaged. We will send you a replacement on '
           'Monday. Please keep the old one.', 'What will the shop send? Write two words.', ['a replacement'],
           'Найдите слова We will send you.', 'We will send you a replacement — магазин пришлёт замену.', transfer=True)
    k.write('Сотрудник спрашивает: “Do you have the receipt?” Ответьте: «Да, вот он.» Начните с Yes.',
            ['Yes, here it is', 'Yes here it is'], 'Here it is — «вот он».', 'Yes, here it is. Here it is — «вот он».',
            transfer=True)
    k.dialogue(['You: These shoes do not fit. Can I exchange them?',
                'Assistant: Of course. Do you want the same shoes in a larger size?', 'You: Yes, size forty-two, please.'],
               'Какой размер нужен? Напишите цифрами.', ['42', 'forty-two'], 'Размер назван в последней реплике.',
               'Вы говорите: size forty-two. Нужен размер 42.', transfer=True)
    k.apply(units, None, (
        'Exchange X for Y — обменять X на Y. Refund — возврат денег, replacement — замена, receipt — чек. Проблему '
        'описывают так: It doesn’t work, It’s too small, There is a hole in it. Для русскоязычных: после exchange '
        'нужен for — exchange it for a larger one.'
        '\n\nCould I exchange this for a smaller one? — Можно обменять это на размер меньше?\n'
        'I’d like a refund, please. — Я хотел бы вернуть деньги.'),
        SERVICE_DESCRIPTORS, 'Could I exchange this for a larger one?')
