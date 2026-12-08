from UnitKit import Kit

PLANS = (
    'a2.production.plans',
    'a2.interaction.conversation',
    'a2.listening.short-messages',
    'a2.reading.messages',
    'a2.writing.messages',
    'a2.vocabulary.range',
)

INFO = (
    'a2.interaction.information',
    'a2.listening.short-messages',
    'a2.reading.messages',
    'a2.writing.messages',
    'a2.mediation.relay',
    'a2.vocabulary.range',
)


def build_invitations(units):
    k = Kit('a2.invitations', 1)
    k.lex('join', 'присоединяться', 'words',
          'Would you like to ___ us for dinner? (Хотите присоединиться к нам на ужин? Начните с j.)',
          'Can I ___ you? (Можно к вам присоединиться? Начните с j.)',
          'Join — присоединиться.')
    k.lex('accept', 'принимать', 'words',
          'I would like to ___ your invitation. (Я хотел бы принять ваше приглашение. Начните с a.)',
          'Please ___ our invitation. (Пожалуйста, примите наше приглашение. Начните с a.)',
          'Accept — принять.')
    k.lex('decline', 'вежливо отказаться', 'words',
          'I have to ___ the invitation. (Мне придётся отклонить приглашение. Начните с d.)',
          'He had to ___ politely. (Ему пришлось вежливо отказаться. Начните с d.)',
          'Decline — вежливо отказаться, отклонить.')
    k.lex('guest', 'гость', 'words',
          'She is my ___ at the party. (Она моя гостья на вечеринке. Начните с g.)',
          'Every ___ got a small gift. (Каждый гость получил небольшой подарок. Начните с g.)',
          'Guest — гость.')
    k.lex('host', 'хозяин, принимающая сторона', 'words',
          'Thank the ___ for the dinner. (Поблагодарите хозяина за ужин. Начните с h.)',
          'The ___ opened the door. (Хозяин открыл дверь. Начните с h.)',
          'Host — хозяин, принимающая сторона.')
    k.lex('party', 'вечеринка', 'words',
          'I am having a ___ on Saturday. (В субботу я устраиваю вечеринку. Начните с p.)',
          'The ___ starts at eight. (Вечеринка начинается в восемь. Начните с p.)',
          'Party — вечеринка.')
    k.lex('come along', 'пойти вместе', 'phrasal',
          'Do you want to ___? We have a free seat. (Хотите пойти с нами? У нас есть свободное место. Два слова. Начните с c.)',
          'Why don’t you ___ with us? (Почему бы вам не пойти с нами? Два слова. Начните с c.)',
          'Come along — пойти вместе с кем-то.')
    k.lex('drop by', 'зайти ненадолго', 'phrasal',
          'Please ___ any time. (Заходите в любое время. Два слова. Начните с d.)',
          'I will ___ after work. (Я зайду после работы. Два слова. Начните с d.)',
          'Drop by — зайти ненадолго.')
    k.lex('another time', 'в другой раз', 'expressions',
          'Sorry, I am busy. Maybe ___? (Простите, я занят. Может быть, в другой раз? Два слова. Начните с a.)',
          'Can we do it ___? (Можем сделать это в другой раз? Два слова. Начните с a.)',
          'Another time — в другой раз.')
    k.lex('thanks for asking', 'спасибо, что позвали', 'expressions',
          'I cannot come, but ___. (Я не смогу прийти, но спасибо, что позвали. Три слова. Начните с t.)',
          'A: Would you like some tea? B: No, ___. (А: Хотите чаю? Б: Нет, спасибо, что предложили. Три слова. Начните с t.)',
          'Thanks for asking — «спасибо, что спросили или позвали».',
          answers=['thanks for asking', 'thank you for asking'])
    k.lex("why don't we", 'почему бы нам не', 'expressions',
          '___ go to the cinema? (Почему бы нам не сходить в кино? Три слова. Начните с w.)',
          '___ meet at six? (Почему бы нам не встретиться в шесть? Три слова. Начните с w.)',
          'Why don’t we …? — предложение. После why don’t we глагол без to.',
          answers=["why don't we", 'why do not we', 'why don’t we'])
    k.lex('it depends', 'это зависит от обстоятельств', 'expressions',
          '‘Can you come on Friday?’ ‘___. I do not know my schedule yet.’ (Можете в пятницу? — Зависит. Пока не знаю расписание. Два слова. Начните с i.)',
          '‘Do you like tea?’ ‘___. Which kind?’ (Любите чай? — Зависит. Какой? Два слова. Начните с i.)',
          'It depends — «это зависит», когда нельзя ответить сразу.')

    k.choice('Would you like ___ come to the party?', 'to', ['for', 'at', 'in'], 'После would like нужен инфинитив с to.',
             'Would you like to come? После would like нужен to + глагол.')
    k.choice('Why don’t we ___ at six?', 'meet', ['to meet', 'meeting', 'meets'], 'После why don’t we глагол без to.',
             'Why don’t we meet at six? После why don’t we глагол стоит без to.')
    k.cloze('Would you ___ to join us? (Хотите присоединиться к нам?)', ['like'], 'Нужен глагол вежливого приглашения.',
            'Would you like to join us? — вежливое приглашение.',
            review=('Would you ___ to have some tea? (Хотите чаю?)', 'Would you like to have some tea? — вежливое предложение.'))
    k.cloze('I am afraid I ___ come on Friday. (К сожалению, я не смогу прийти в пятницу.)', ["can't", 'cannot', 'can’t'],
            'Нужна отрицательная форма can.', "I am afraid I can't come on Friday. I am afraid смягчает отказ.",
            review=('I am afraid I ___ join you tonight. (К сожалению, я не смогу присоединиться сегодня вечером.)',
                    "I am afraid I can't join you tonight. I am afraid смягчает отказ."))
    k.assemble('Пригласите: «Хотите прийти на ужин?»', ['Would you like to come for dinner?'], 'Начните с Would you like.',
               'Would you like to come for dinner? — вежливое приглашение.')
    k.assemble('Предложите: «Почему бы нам не сходить в кино?»', ["Why don't we go to the cinema?"], 'Начните с Why.',
               "Why don't we go to the cinema? После why don't we глагол без to.")
    k.assemble('Откажитесь вежливо: «К сожалению, я занят в субботу.»',
               ["I'm afraid I'm busy on Saturday.", 'I am afraid I am busy on Saturday.'], 'Начните с I’m afraid.',
               "I'm afraid I'm busy on Saturday. I’m afraid смягчает отказ.")
    k.fix('Would you like come to dinner? Исправьте фразу.', ['Would you like to come to dinner'],
          'После would like нужен to.', 'Would you like to come to dinner? После would like нужен to + глагол.')
    k.fix('Why don’t we to meet at six? Исправьте фразу.', ['Why don’t we meet at six', "Why don't we meet at six"],
          'После why don’t we нет to.', 'Why don’t we meet at six? После why don’t we глагол без to.')
    k.translate('Хотите присоединиться к нам? Начните с Would you like.', ['Would you like to join us'],
                'После would like нужен to.', 'Would you like to join us? — вежливое приглашение.')
    k.translate('Спасибо, что пригласили. Начните с Thank you.',
                ['Thank you for inviting me', 'Thank you for the invitation'], 'После for идёт существительное или -ing.',
                'Thank you for inviting me. После for глагол получает -ing.')
    k.write('Друг приглашает: “Would you like to come to my party on Saturday?” Примите приглашение: «С удовольствием, '
            'спасибо!» Начните с Yes.',
            ["Yes, I'd love to, thank you", "Yes, I would love to, thank you", 'Yes, I’d love to, thank you',
             "Yes, I'd love to", 'Yes, I would love to', 'Yes, I’d love to'], 'Нужно выражение I’d love to.',
            'Yes, I’d love to, thank you. I’d love to — вежливое согласие.',
            review=('Коллега зовёт вас на ужин. Примите: «С удовольствием, спасибо!» Напишите: ___',
                    'Yes, I’d love to, thank you. I’d love to — вежливое согласие.'))
    k.write('Откажитесь вежливо: «К сожалению, не смогу, но спасибо, что позвали.» Начните с I’m afraid.',
            ["I'm afraid I can't, but thanks for asking", 'I am afraid I cannot, but thanks for asking',
             'I’m afraid I can’t, but thanks for asking', "I'm afraid I can't, but thank you for asking",
             'I’m afraid I can’t, but thank you for asking', 'I am afraid I cannot, but thank you for asking'],
            'Отказ смягчается словами thanks for asking.', 'I’m afraid I can’t, but thanks for asking. Вежливый отказ.')
    k.relay('Гость не видит приглашение. В приглашении: Dinner — Friday, 8 p.m., Park Road 5\n\n'
            'Скажите ему по-английски, во сколько ужин. Начните с Dinner is at.',
            ['Dinner is at eight', 'Dinner is at 8', 'Dinner is at 8 p.m.'], 'Возьмите время из приглашения.',
            'Dinner is at eight. Перед временем используется at.')
    k.read('Hi Tom! I am having a small party on Saturday at seven. We are going to have pizza and music. Would you like to '
           'come? Please let me know by Thursday. Nina', 'When must Tom reply? Write the day.', ['Thursday', 'by Thursday'],
           'Найдите слова let me know by.', 'Let me know by Thursday — ответить нужно до четверга.')
    k.read('Message: Thank you for asking, but I cannot come on Friday. I have a lesson. Maybe next week? Sam',
           'Why can Sam not come? Write two words.', ['a lesson', 'has a lesson', 'he has a lesson'],
           'Найдите слова I have.', 'I have a lesson — у Сэма урок в пятницу.')
    k.read('Invitation: Join us for coffee on Sunday at four! Drop by anytime. Address: 12 Green Street. Ben and Eva',
           'What is the address? Write the number and street.', ['12 Green Street'], 'Найдите слово Address.',
           'Address: 12 Green Street — адрес указан в приглашении.')
    k.listen('Would you like to join us for lunch on Sunday?', 'Вас приглашают. На какой день? Напишите день.',
             ['Sunday', 'on Sunday'], 'День назван в конце.', 'Говорящий: lunch on Sunday. Приглашение на воскресенье.')
    k.dialogue(['Anna: Would you like to come to the cinema on Friday?', 'Tom: I would love to, but I am busy on Friday.',
                'Anna: How about Saturday?', 'Tom: Saturday works for me.'],
               'Когда они пойдут в кино? Напишите день.', ['Saturday', 'on Saturday'], 'Том соглашается на другой день.',
               'Том говорит: Saturday works for me. Они пойдут в субботу.')
    k.dialogue(['Kate: Why don’t we have lunch together?', 'You: Good idea. Where shall we go?',
                'Kate: Let’s try the new café.'],
               'Куда предлагает пойти Кейт? Напишите три слова.', ['the new café', 'the new cafe'],
               'Место названо в последней реплике.', 'Кейт говорит: Let’s try the new café. Она предлагает новое кафе.')
    k.listen('We are having a party on Friday. Please come along!', 'Приглашение. Что планируют? Напишите одно слово.',
             ['party', 'a party'], 'Событие названо после слов having.', 'Говорящий: having a party. Планируют вечеринку.',
             transfer=True)
    k.read('Message: Thank you for the invitation. I would love to come, but I will be late because I finish work at eight. '
           'Is that OK? Max', 'When does Max finish work? Write the time in digits.', ['8', '8:00', 'eight'],
           'Найдите слова finish work at.', 'I finish work at eight — Макс заканчивает работу в восемь.', transfer=True)
    k.write('Коллега зовёт вас на кофе. Предложите другой день: «Может, в другой раз?» Начните с Maybe.',
            ['Maybe another time', 'Maybe some other time'], 'Нужно выражение another time.',
            'Maybe another time? — вежливое предложение другого раза.', transfer=True)
    k.dialogue(['You: Would you like to join us for dinner?', 'Friend: It depends. What time?', 'You: At seven.',
                'Friend: OK, I can come at seven.'],
               'Во сколько ужин? Напишите цифрой.', ['7', 'seven'], 'Время названо в третьей реплике.',
               'Вы говорите: At seven. Ужин в семь.', transfer=True)
    k.create(units, 'A2', 'Приглашения и предложения',
             'Пригласить, принять приглашение или вежливо отказаться и договориться о времени.', (
                 'Would you like to …? — приглашение: Would you like to come to dinner? Принять: I’d love to. '
                 'Отказаться вежливо: I’m afraid I can’t, but thanks for asking. Предложить: Why don’t we …? '
                 'Shall we …? Let’s …. Для русскоязычных: после would like нужен to + глагол, а после why don’t we, '
                 'shall we и let’s глагол стоит без to.'
                 '\n\nWould you like to come to dinner on Friday? — Хотите прийти на ужин в пятницу?\n'
                 'I’d love to, but I’m afraid I’m busy. — С удовольствием, но, боюсь, я занят.'),
             PLANS, 'Would you like to come to dinner on Friday?')


def build_delays_luggage(units):
    k = Kit('a2.delays-luggage', 1)
    k.lex('flight', 'рейс, перелёт', 'words',
          'My ___ leaves at six. (Мой рейс вылетает в шесть. Начните с f.)',
          'How long is the ___? (Сколько длится перелёт? Начните с f.)',
          'Flight — рейс, перелёт.')
    k.lex('delayed', 'задержанный', 'words',
          'The train is ___ by twenty minutes. (Поезд задержан на двадцать минут. Начните с d.)',
          'Our flight is ___. (Наш рейс задержан. Начните с d.)',
          'Delayed — задержанный.')
    k.lex('gate', 'выход на посадку', 'words',
          'Please go to ___ 12. (Пожалуйста, пройдите к выходу 12. Начните с g.)',
          'The ___ closes at five. (Выход на посадку закрывается в пять. Начните с g.)',
          'Gate — выход на посадку.')
    k.lex('boarding pass', 'посадочный талон', 'expressions',
          'Please show your ___. (Покажите, пожалуйста, посадочный талон. Два слова. Начните с b.)',
          'I cannot find my ___. (Я не могу найти посадочный талон. Два слова. Начните с b.)',
          'Boarding pass — посадочный талон.')
    k.lex('departure', 'отправление, вылет', 'words',
          'The ___ time is 10:30. (Время вылета 10:30. Начните с d.)',
          'The ___ is delayed. (Вылет задерживается. Начните с d.)',
          'Departure — отправление, вылет. Arrival — прибытие.')
    k.lex('baggage claim', 'зона выдачи багажа', 'expressions',
          'Our bags are at the ___. (Наш багаж в зоне выдачи багажа. Два слова. Начните с b.)',
          'Where is the ___? (Где зона выдачи багажа? Два слова. Начните с b.)',
          'Baggage claim — зона выдачи багажа.')
    k.lex('connecting flight', 'стыковочный рейс', 'expressions',
          'I missed my ___. (Я опоздал на стыковочный рейс. Два слова. Начните с c.)',
          'Is there a ___ to Rome? (Есть стыковочный рейс до Рима? Два слова. Начните с c.)',
          'Connecting flight — стыковочный рейс.')
    k.lex('announcement', 'объявление', 'words',
          'Listen to the ___. (Слушайте объявление. Начните с a.)',
          'There was an ___ about the delay. (Было объявление о задержке. Начните с a.)',
          'Announcement — объявление, оповещение.')
    k.lex('lost property', 'бюро находок', 'expressions',
          'Go to the ___ office. (Обратитесь в бюро находок. Два слова. Начните с l.)',
          'I left my bag in the ___. (Я оставил сумку в бюро находок. Два слова. Начните с l.)',
          'Lost property — бюро находок, потерянные вещи.')
    k.lex('miss a flight', 'опоздать на рейс', 'expressions',
          'Hurry up, or we will ___. (Поторопитесь, или мы опоздаем на рейс. Три слова. Начните с m.)',
          'I do not want to ___. (Я не хочу опоздать на рейс. Три слова. Начните с m.)',
          'Miss a flight — опоздать на рейс.')
    k.lex('terminal', 'терминал', 'words',
          'The flight leaves from ___ 2. (Рейс вылетает из терминала 2. Начните с t.)',
          'Which ___ is it? (Какой это терминал? Начните с t.)',
          'Terminal — терминал аэропорта.')
    k.lex('land', 'приземляться', 'words',
          'The plane will ___ at nine. (Самолёт приземлится в девять. Начните с l.)',
          'When did the flight ___? (Когда приземлился рейс? Начните с l.)',
          'Land — приземляться. Прошедшее время: landed.')

    k.choice('Our flight ___ by two hours.', 'is delayed', ['delays', 'delaying', 'is delay'], 'Рейс задержан.',
             'Our flight is delayed — рейс задержан. Delayed — прилагательное.')
    k.choice('My luggage ___ arrived yet.', "hasn't", ["doesn't", "isn't", "didn't"], 'Present Perfect с yet.',
             "My luggage hasn't arrived yet. Present Perfect с yet.")
    k.cloze('How long is the ___? (Какова задержка? Используйте delay.)', ['delay'], 'Нужно существительное.',
            'How long is the delay? Delay — задержка, delayed — задержанный.',
            review=('There is a short ___ because of the weather. (Небольшая задержка из-за погоды. Используйте delay.)',
                    'There is a short delay. Delay — существительное.'))
    k.cloze('I have ___ my suitcase. (Я потерял чемодан. Используйте lose.)', ['lost'], 'Нужна третья форма lose.',
            'I have lost my suitcase. Lost — причастие от lose.',
            review=('She has ___ her passport. (Она потеряла паспорт. Используйте lose.)',
                    'She has lost her passport. Lost — причастие от lose.'))
    k.assemble('Скажите: «Наш рейс задержан.»', ['Our flight is delayed.'], 'Начните с Our flight.',
               'Our flight is delayed. Delayed — задержан.')
    k.assemble('Спросите: «Где находится выход номер десять?»', ['Where is gate ten?'], 'Начните с Where.',
               'Where is gate ten? В вопросе с be глагол стоит после where.')
    k.assemble('Скажите: «Мой чемодан ещё не прибыл.»', ["My suitcase hasn't arrived yet.", 'My suitcase has not arrived yet.'],
               'Начните с My suitcase.', "My suitcase hasn't arrived yet. Yet стоит в конце отрицания.")
    k.fix('My luggages are lost. Исправьте фразу.', ['My luggage is lost'], 'Luggage несчитаемое.',
          'My luggage is lost. Luggage несчитаемое, поэтому is.')
    k.fix('The flight has delayed. Исправьте фразу.', ['The flight is delayed', 'The flight has been delayed'],
          'Нужна форма be.', 'The flight is delayed. Delayed — «задержан», нужна форма be.')
    k.translate('Когда вылетает мой рейс? Начните с When.',
                ['When does my flight leave', 'When does my flight depart', 'When does my flight take off'],
                'После does глагол без -s.', 'When does my flight leave? После does глагол не меняется.')
    k.translate('Я опоздал на стыковочный рейс. Начните с I missed.', ['I missed my connecting flight'],
                'Miss — правильный глагол.', 'I missed my connecting flight. Missed — Past Simple от miss.')
    k.write('Сотрудник спрашивает: “How can I help you?” Ответьте: «Мой багаж не прибыл.» Начните с My luggage.',
            ["My luggage hasn't arrived", 'My luggage has not arrived', 'My luggage hasn’t arrived',
             "My luggage hasn't arrived yet", 'My luggage has not arrived yet', 'My luggage hasn’t arrived yet'],
            'Нужен Present Perfect.', "My luggage hasn't arrived. Present Perfect: ожидаемое ещё не произошло.",
            review=('Сотрудница аэропорта спрашивает: “What is the problem?” Ответьте: «Мой багаж не прибыл.» Напишите: ___',
                    "My luggage hasn't arrived. Present Perfect: ожидаемое ещё не произошло."))
    k.write('Спросите: «Как долго продлится задержка?» Начните с How long.',
            ['How long is the delay', 'How long will the delay be', 'How long will the delay last'],
            'Нужно слово delay.', 'How long is the delay? How long — как долго.')
    k.relay('Попутчик не слышит объявление. В объявлении: Flight BA204 delayed — new departure 11:45\n\n'
            'Скажите ему по-английски, во сколько новый вылет. Начните с The new departure is at.',
            ['The new departure is at 11:45', 'The new departure is at eleven forty-five',
             'The new departure is at a quarter to twelve'], 'Возьмите время из объявления.',
            'The new departure is at 11:45. Перед временем используется at.')
    k.read('Flight information\nBA204 to Rome — Gate 12 — 10:30 — DELAYED (11:45)\nBA310 to Paris — Gate 5 — 10:40 — On time',
           'Which gate is the Paris flight? Write the number in digits.', ['5', 'gate 5'], 'Найдите строку Paris.',
           'BA310 to Paris — Gate 5. Рейс в Париж у выхода 5.')
    k.read('Message: Sorry, my flight is delayed and I missed my connecting flight. I will arrive tomorrow morning. Can you '
           'tell the hotel? Ana', 'When will Ana arrive? Write two words.', ['tomorrow morning'],
           'Найдите слова I will arrive.', 'I will arrive tomorrow morning — Ана приедет завтра утром.')
    k.read('Lost property form\nName: Ali Reza\nItem: black suitcase\nLast seen: baggage claim 3\nPhone: 07700 900111',
           'Where was the suitcase last seen? Write three words.', ['baggage claim 3'], 'Найдите строку Last seen.',
           'Last seen: baggage claim 3 — чемодан видели в зоне выдачи 3.')
    k.listen('Flight 204 to Rome is delayed by one hour.', 'Объявление. На сколько задержан рейс? Напишите цифрой.',
             ['1', 'one'], 'Срок назван после слов delayed by.', 'Диктор: delayed by one hour. Задержка на час.')
    k.dialogue(['You: Excuse me, my suitcase has not arrived.', 'Staff: I am sorry. What does it look like?',
                'You: It is black and has a red label.', 'Staff: Please fill in this form.'],
               'Какого цвета чемодан? Напишите одно слово.', ['black'], 'Цвет назван в третьей реплике.',
               'Вы говорите: It is black. Чемодан чёрный.')
    k.dialogue(['Anna: Is our flight on time?', 'Tom: No, it is delayed by two hours.', 'Anna: Then we have time for lunch.'],
               'На сколько часов задержан рейс? Напишите цифрой.', ['2', 'two'], 'Срок назван во второй реплике.',
               'Том говорит: delayed by two hours. Задержка два часа.')
    k.listen('Passengers for Paris, please go to gate five.', 'Объявление. К какому выходу? Напишите цифрой.',
             ['5', 'five'], 'Номер назван в конце.', 'Диктор: gate five. Нужно идти к выходу 5.', transfer=True)
    k.read('Email: We are sorry that your flight was delayed. We will send your luggage to your hotel tomorrow. Please keep '
           'this email.', 'Where will they send the luggage? Write two words.', ['your hotel', 'to your hotel', 'the hotel'],
           'Найдите слова send your luggage to.', 'We will send your luggage to your hotel — багаж привезут в отель.',
           transfer=True)
    k.write('Сотрудник спрашивает: “Which flight?” Ответьте: «Рейс из Рима.» Начните с The flight.',
            ['The flight from Rome'], 'Нужен предлог from.', 'The flight from Rome. From — откуда.', transfer=True)
    k.dialogue(['You: Has the flight to Berlin left yet?', 'Staff: No, it is delayed. It leaves at six.', 'You: Thank you.'],
               'Когда вылетает рейс в Берлин? Напишите цифрой.', ['6', 'six'], 'Время названо во второй реплике.',
               'Сотрудник говорит: It leaves at six. Рейс вылетает в шесть.', transfer=True)
    k.create(units, 'A2', 'Задержки и потерянный багаж',
             'Узнать о задержке рейса, сообщить о потерянном багаже и понять объявление.', (
                 'Если рейс задержали, говорят: The flight is delayed. Спросить: How long is the delay? Сообщить о '
                 'потерянном багаже: My luggage hasn’t arrived. Delay — задержка (существительное), delayed — '
                 'задержанный (прилагательное). Для русскоязычных: luggage несчитаемое — my luggage is, а не «my '
                 'luggages are».'
                 '\n\nOur flight is delayed by two hours. — Наш рейс задержан на два часа.\n'
                 'My suitcase hasn’t arrived. — Мой чемодан не прибыл.'),
             INFO, 'Excuse me, my flight is delayed. What should I do?')


def build_choosing_flat(units):
    k = Kit('a2.choosing-flat', 1)
    k.lex('area', 'район, местность', 'words',
          'It is a nice ___ with many shops. (Это приятный район с множеством магазинов. Начните с a.)',
          'Which ___ do you live in? (В каком районе вы живёте? Начните с a.)',
          'Area — район, местность.')
    k.lex('quiet', 'тихий', 'words',
          'The street is very ___ at night. (Ночью улица очень тихая. Начните с q.)',
          'I need a ___ room to study. (Мне нужна тихая комната, чтобы заниматься. Начните с q.)',
          'Quiet — тихий.')
    k.lex('noisy', 'шумный', 'words',
          'The flat is ___ because of the traffic. (Квартира шумная из-за движения. Начните с n.)',
          'A ___ neighbour can be a problem. (Шумный сосед может быть проблемой. Начните с n.)',
          'Noisy — шумный.')
    k.lex('spacious', 'просторный', 'words',
          'The living room is very ___. (Гостиная очень просторная. Начните с s.)',
          'I want a more ___ flat. (Я хочу более просторную квартиру. Начните с s.)',
          'Spacious — просторный.')
    k.lex('modern', 'современный', 'words',
          'The kitchen is ___ and clean. (Кухня современная и чистая. Начните с m.)',
          'I like ___ furniture. (Мне нравится современная мебель. Начните с m.)',
          'Modern — современный.')
    k.lex('comfortable', 'удобный', 'words',
          'The sofa is very ___. (Диван очень удобный. Начните с c.)',
          'I want a ___ bed. (Я хочу удобную кровать. Начните с c.)',
          'Comfortable — удобный.')
    k.lex('view', 'вид', 'words',
          'The flat has a nice ___ of the park. (Из квартиры красивый вид на парк. Начните с v.)',
          'There is no ___ from the kitchen. (Из кухни нет вида. Начните с v.)',
          'View — вид из окна или места.')
    k.lex('landlord', 'хозяин жилья', 'words',
          'I will call the ___ about the heating. (Я позвоню хозяину квартиры насчёт отопления. Начните с l.)',
          'The ___ lives in the same building. (Хозяин живёт в этом же доме. Начните с l.)',
          'Landlord — владелец, который сдаёт жильё.')
    k.lex('deposit', 'залог', 'words',
          'You must pay a ___ of 500 pounds. (Нужно заплатить залог 500 фунтов. Начните с d.)',
          'Do I get the ___ back? (Мне вернут залог? Начните с d.)',
          'Deposit — залог, депозит.')
    k.lex('bills', 'коммунальные счета', 'words',
          'The rent does not include ___. (В аренду не входят коммунальные счета. Начните с b.)',
          'We share the ___. (Мы делим счета. Начните с b.)',
          'Bills — счета за коммунальные услуги; слово обычно во множественном числе.')
    k.lex('close to', 'близко к', 'expressions',
          'The flat is ___ the station. (Квартира недалеко от вокзала. Два слова. Начните с c.)',
          'I want to live ___ my work. (Я хочу жить близко к работе. Два слова. Начните с c.)',
          'Close to — близко к.')
    k.lex('viewing', 'осмотр жилья', 'words',
          'I have a ___ at three. (У меня осмотр квартиры в три. Начните с v.)',
          'Can we arrange a ___ for Saturday? (Можно назначить осмотр на субботу? Начните с v.)',
          'Viewing — осмотр жилья.')

    k.choice('This flat is ___ than that one.', 'cheaper', ['more cheap', 'cheapest', 'the cheaper'],
             'Короткое прилагательное получает -er.', 'Cheaper than — дешевле, чем. Короткие прилагательные получают -er.')
    k.choice('This is the ___ flat in the area.', 'most expensive', ['more expensive', 'expensiver', 'expensivest'],
             'Нужна превосходная степень длинного прилагательного.',
             'The most expensive — самая дорогая. У длинных прилагательных используется the most.')
    k.cloze('The new flat is bigger ___ the old one. (Новая квартира больше старой.)', ['than'], 'Нужно слово сравнения.',
            'Bigger than — больше, чем. После сравнительной степени используется than.',
            review=('Tea is cheaper ___ coffee. (Чай дешевле кофе.)', 'Cheaper than — дешевле, чем. После сравнительной степени используется than.'))
    k.cloze('The kitchen is ___ modern than the bathroom. (Кухня современнее ванной.)', ['more'], 'Длинное прилагательное.',
            'More modern than — современнее, чем. У длинных прилагательных используется more.',
            review=('This sofa is ___ comfortable than that one. (Этот диван удобнее того.)',
                    'More comfortable than — удобнее, чем. У длинных прилагательных используется more.'))
    k.assemble('Скажите: «Эта квартира дешевле той.»', ['This flat is cheaper than that one.'], 'Начните с This flat.',
               'This flat is cheaper than that one. Cheaper than — дешевле, чем.')
    k.assemble('Спросите: «Какая квартира самая большая?»', ['Which flat is the biggest?'], 'Начните с Which.',
               'Which flat is the biggest? The biggest — самая большая.')
    k.assemble('Скажите: «Эта комната тише, чем та.»', ['This room is quieter than that one.'], 'Начните с This room.',
               'This room is quieter than that one. Quieter than — тише, чем.')
    k.fix('This flat is more cheap than that one. Исправьте фразу.', ['This flat is cheaper than that one'],
          'У короткого прилагательного нужно -er.', 'This flat is cheaper than that one. С короткими прилагательными -er, а не more.')
    k.fix('The kitchen is more big than the bathroom. Исправьте фразу.', ['The kitchen is bigger than the bathroom'],
          'У короткого прилагательного нужно -er.', 'The kitchen is bigger than the bathroom. Big — bigger.')
    k.translate('Это самая дешёвая квартира. Начните с This is.', ['This is the cheapest flat', 'This is the cheapest apartment'],
                'Нужна превосходная степень.', 'This is the cheapest flat. The cheapest — самая дешёвая.')
    k.translate('Здесь тише, чем в центре. Начните с It is.',
                ['It is quieter here than in the centre', 'It is quieter here than in the center'],
                'Нужны quieter и than.', 'It is quieter here than in the centre. Quieter than — тише, чем.')
    k.write('Агент спрашивает: “Which flat do you prefer?” Ответьте: «Первая просторнее второй.» Начните с The first.',
            ['The first one is more spacious than the second one', 'The first is more spacious than the second',
             'The first flat is more spacious than the second', 'The first one is more spacious than the second'],
            'У длинных прилагательных используется more.', 'The first one is more spacious than the second one.')
    k.write('Друг спрашивает, какая квартира дороже. Ответьте: «Эта квартира дороже, чем та.» Напишите: ___',
            ['This flat is more expensive than that one'], 'У длинного прилагательного используется more.',
            'This flat is more expensive than that one. More expensive than — дороже, чем.',
            review=('Сравните цены. Скажите другу: «Эта квартира дороже, чем та.» Напишите: ___',
                    'This flat is more expensive than that one. More expensive than — дороже, чем.'))
    k.relay('Друг не видит объявление. В объявлении: Flat A: £800 per month. Flat B: £950 per month.\n\n'
            'Скажите ему по-английски, какая квартира дешевле. Начните с Flat A is.',
            ['Flat A is cheaper than Flat B', 'Flat A is cheaper', 'Flat A is the cheaper one'],
            'Сравните цены из объявления.', 'Flat A is cheaper than Flat B. £800 меньше, чем £950.')
    k.read('Flat A has two bedrooms and a balcony. It is £900 a month. Flat B has one bedroom and a garden. It is £700 a '
           'month. Flat B is closer to the station.', 'Which flat is cheaper? Write A or B.', ['B', 'Flat B'],
           'Сравните цены.', 'Flat B is £700, flat A is £900. Дешевле квартира B.')
    k.read('Message: I saw three flats today. The first was the biggest, but it was very noisy. The second was the quietest, '
           'and the third was the cheapest. I like the second one. Mia', 'Which flat does Mia like? Write the word.',
           ['second', 'the second', 'the second one'], 'Найдите слова I like.', 'I like the second one — Миа нравится вторая.')
    k.read('Viewing notes: The kitchen is more modern than in my old flat. The bedroom is smaller, but the view is nicer. '
           'The landlord says the deposit is one month’s rent.', 'What is the deposit? Write three words.',
           ["one month's rent", 'one month’s rent'], 'Найдите слово deposit.', 'The deposit is one month’s rent — залог равен месячной аренде.')
    k.listen('This flat is bigger, but that one is cheaper.', 'Агент сравнивает. Какая квартира дешевле? Напишите одно слово: this или that.',
             ['that'], 'Дешевле названа после слова but.', 'Агент: that one is cheaper. Дешевле та квартира.')
    k.dialogue(['Agent: This is the biggest flat in the area.', 'You: Is it the most expensive too?',
                'Agent: No, the one on Park Road is more expensive.', 'You: OK, I like this one.'],
               'Где находится самая дорогая квартира? Напишите два слова.', ['Park Road'], 'Улица названа в третьей реплике.',
               'Агент говорит: the one on Park Road. Самая дорогая на Park Road.')
    k.dialogue(['Anna: Which area is quieter?', 'Tom: The old town is quieter than the centre.',
                'Anna: And is it close to the station?', 'Tom: Yes, it is.'],
               'Какой район тише? Напишите три слова.', ['the old town'], 'Район назван во второй реплике.',
               'Том говорит: The old town is quieter. Старый город тише.')
    k.listen('The second flat is the quietest of all.', 'Агент сравнивает. Какая квартира самая тихая? Напишите одно слово.',
             ['second', 'the second'], 'Номер назван после слова flat.', 'Агент: The second flat is the quietest. Самая тихая вторая.',
             transfer=True)
    k.read('Message: I like the flat in the centre because it is closer to my work. It is smaller than the others, but it is '
           'more modern. Eva', 'Why does Eva like the flat? Write four words.', ['closer to my work', 'it is closer to my work'],
           'Найдите слово because.', 'It is closer to my work — квартира ближе к работе.', transfer=True)
    k.write('Агент спрашивает: “Is it big enough?” Ответьте: «Да, она больше, чем моя старая квартира.» Начните с Yes.',
            ['Yes, it is bigger than my old flat', 'Yes it is bigger than my old flat', 'Yes, it is bigger than my old one'],
            'Big — bigger.', 'Yes, it is bigger than my old flat. Bigger than — больше, чем.', transfer=True)
    k.dialogue(['You: Is the rent cheaper than in the old flat?', 'Agent: Yes, it is £100 cheaper.',
                'You: Great, I will take it.'],
               'На сколько фунтов дешевле? Напишите цифрами.', ['100', '£100'], 'Сумма названа во второй реплике.',
               'Агент говорит: £100 cheaper. Аренда дешевле на 100 фунтов.', transfer=True)
    k.create(units, 'A2', 'Выбираем жильё: сравнения',
             'Сравнить квартиры по цене, размеру и району и объяснить свой выбор.', (
                 'Короткие прилагательные получают -er в сравнительной степени и the -est в превосходной: cheaper, the '
                 'cheapest. Длинные используют more и the most: more expensive, the most expensive. Than — «чем»: This '
                 'flat is cheaper than that one. Для русскоязычных: не говорите «more cheap» — для коротких прилагательных '
                 'нужно cheaper, а после сравнительной степени нужен than.'
                 '\n\nThis flat is bigger than the old one. — Эта квартира больше старой.\n'
                 'It is the cheapest in the area. — Она самая дешёвая в районе.'),
             INFO, 'This flat is cheaper than that one.')
