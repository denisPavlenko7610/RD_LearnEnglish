from UnitKit import Kit

EXPERIENCE_DESCRIPTORS = (
    'a2.production.experience',
    'a2.listening.short-messages',
    'a2.reading.messages',
    'a2.writing.messages',
    'a2.mediation.relay',
    'a2.vocabulary.range',
)

PLANS_DESCRIPTORS = (
    'a2.production.plans',
    'a2.interaction.conversation',
    'a2.listening.short-messages',
    'a2.reading.messages',
    'a2.writing.messages',
    'a2.vocabulary.range',
)


def extend_past(units):
    k = Kit('a2.past', 5)
    k.lex('yesterday', 'вчера', 'words',
          'I worked at home ___. (Вчера я работал дома. Начните с y.)',
          '___ was a busy day. (Вчера был напряжённый день. Начните с y.)',
          'Yesterday — вчера. Со словом yesterday используется Past Simple.')
    k.lex('last night', 'вчера вечером, прошлой ночью', 'expressions',
          'I went to bed early ___. (Прошлой ночью я рано лёг спать. Два слова. Начните с l.)',
          'We watched a film ___. (Вчера вечером мы смотрели фильм. Два слова. Начните с l.)',
          'Last night — вчера вечером или прошлой ночью. Предлог не нужен.')
    k.lex('last week', 'на прошлой неделе', 'expressions',
          'I started my new job ___. (На прошлой неделе я начал новую работу. Два слова. Начните с l.)',
          '___ we had a meeting. (На прошлой неделе у нас была встреча. Два слова. Начните с l.)',
          'Last week — на прошлой неделе. Предлог не нужен.')
    k.lex('ago', 'назад', 'words',
          'I called her two days ___. (Я звонил ей два дня назад. Начните с a.)',
          'He left ten minutes ___. (Он ушёл десять минут назад. Начните с a.)',
          'Ago — назад. Слово стоит после периода времени: two days ago.')
    k.lex('miss the bus', 'опоздать на автобус', 'expressions',
          'Hurry up, or we will ___. (Поторопитесь, или мы опоздаем на автобус. Три слова. Начните с m.)',
          'I did not want to ___. (Я не хотел опоздать на автобус. Три слова. Начните с m.)',
          'Miss the bus — не успеть на автобус.')
    k.lex('stay at home', 'остаться дома', 'expressions',
          'It is cold, so I want to ___. (Холодно, поэтому я хочу остаться дома. Три слова. Начните с s.)',
          'I did not go out. I decided to ___. (Я не выходил. Я решил остаться дома. Три слова. Начните с s.)',
          'Stay at home — остаться дома.')
    k.lex('take a taxi', 'поехать на такси', 'expressions',
          'It was late, so we decided to ___. (Было поздно, поэтому мы решили поехать на такси. Три слова. Начните с t.)',
          'Let’s ___ to the airport. (Давайте поедем на такси в аэропорт. Три слова. Начните с t.)',
          'Take a taxi — поехать на такси.')
    k.lex('visit', 'навещать, посещать', 'words',
          'I want to ___ my parents at the weekend. (Я хочу навестить родителей в выходные. Начните с v.)',
          'Did you ___ the museum? (Вы посетили музей? Начните с v.)',
          'Visit — навещать, посещать.')
    k.lex('decide', 'решать', 'words',
          'I cannot ___. Tea or coffee? (Я не могу решить. Чай или кофе? Начните с d.)',
          'We need to ___ today. (Нам нужно решить сегодня. Начните с d.)',
          'Decide — решать. Decide to go — решить пойти.')
    k.lex('forget', 'забывать', 'words',
          'Please do not ___ your keys. (Пожалуйста, не забудьте ключи. Начните с f.)',
          'I never ___ his name. (Я никогда не забываю его имя. Начните с f.)',
          'Forget — забывать. Противоположное слово: remember.')
    k.lex('lose', 'терять', 'words',
          'Be careful, do not ___ your ticket. (Осторожно, не потеряйте билет. Начните с l.)',
          'I am afraid I will ___ my phone. (Боюсь потерять телефон. Начните с l.)',
          'Lose — терять. Прошедшее время: lost.')
    k.lex('invite', 'приглашать', 'words',
          'I want to ___ you to dinner. (Я хочу пригласить вас на ужин. Начните с i.)',
          'Can I ___ my colleague too? (Можно пригласить и коллегу? Начните с i.)',
          'Invite — приглашать. Invite someone to dinner — пригласить на ужин.')

    k.choice('I ___ to the cinema last night.', 'went', ['go', 'goes', 'have gone'],
             'Last night — завершённое прошлое.', 'Went — Past Simple от go. С last night нужен Past Simple.')
    k.cloze('Did you ___ the email yesterday? (Вы отправили письмо вчера?)', ['send'],
            'После did глагол в начальной форме.', 'Did you send …? После did глагол не меняется.',
            review=('Did she ___ the report last week? (Она отправила отчёт на прошлой неделе?)',
                    'Did she send …? После did глагол не меняется.'))
    k.cloze('We ___ a great film last Friday. (Мы посмотрели отличный фильм в прошлую пятницу. Используйте see.)',
            ['saw'], 'Это неправильная форма от see.', 'Saw — Past Simple от see.',
            review=('I ___ my old friend at the station yesterday. (Вчера я увидел старого друга на вокзале. Используйте see.)',
                    'Saw — Past Simple от see.'))
    k.assemble('Скажите: «Вчера я не ходил на работу.»', ["I didn't go to work yesterday.", 'I did not go to work yesterday.'],
               'Начните с I didn’t.', "I didn't go to work yesterday. После didn't глагол в начальной форме.")
    k.assemble('Спросите: «Вы вчера звонили в отель?»', ['Did you call the hotel yesterday?'], 'Начните с Did you.',
               'Did you call the hotel yesterday? После did глагол call без -ed.')
    k.assemble('Скажите: «Мы приехали два дня назад.»', ['We arrived two days ago.'], 'Ago стоит в конце.',
               'We arrived two days ago. Ago стоит после периода времени.')
    k.fix('I goed to the office on Monday. Исправьте глагол.', ['I went to the office on Monday'],
          'Go — неправильный глагол.', 'I went to the office on Monday. Went — Past Simple от go.')
    k.fix('Did you went to the party? Исправьте вопрос.', ['Did you go to the party'],
          'После did глагол в начальной форме.', 'Did you go to the party? После did глагол не меняется.')
    k.translate('Я потерял ключи вчера. Начните с I.', ['I lost my keys yesterday', 'I lost the keys yesterday'],
                'Lose — неправильный глагол.', 'I lost my keys yesterday. Lost — Past Simple от lose.')
    k.write('Коллега спрашивает: “What did you do yesterday?” Ответьте: «Вчера я закончил отчёт и пошёл домой.» '
            'Начните с Yesterday.',
            ['Yesterday I finished the report and went home', 'Yesterday, I finished the report and went home'],
            'Оба глагола в Past Simple.', 'Yesterday I finished the report and went home. Оба глагола стоят в Past Simple.',
            review=('Менеджер спрашивает о вашем вчерашнем дне. Напишите: «Вчера я закончил отчёт и пошёл домой.» ___',
                    'Yesterday I finished the report and went home. Оба глагола стоят в Past Simple.'))
    k.write('Скажите: «Прошлой ночью я мало спал.» Начните с I did not.',
            ['I did not sleep much last night', "I didn't sleep much last night", 'I didn’t sleep much last night'],
            'После did not глагол в начальной форме.', 'I did not sleep much last night. После did not глагол не меняется.')
    k.relay('Коллега не видит журнал. В журнале: Delivery arrived Tuesday 10:00\n\n'
            'Скажите ему по-английски, когда пришла доставка. Начните с The delivery arrived.',
            ['The delivery arrived on Tuesday at ten', 'The delivery arrived on Tuesday at 10',
             'The delivery arrived on Tuesday at 10:00'], 'Возьмите день и время из журнала.',
            'The delivery arrived on Tuesday at ten. On — перед днём, at — перед временем.')
    k.read('On Saturday I visited my parents. We had lunch together and then we walked in the park. I took a taxi '
           'home because it was late.', 'What did the writer do after lunch? Write four words.', ['walked in the park'],
           'Найдите слова after lunch: and then.', 'We had lunch and then we walked in the park — после обеда гуляли в парке.')
    k.listen('I missed the bus, so I took a taxi.',
             'Говорящий рассказывает о поездке. Что он сделал, когда опоздал на автобус? Напишите три слова.',
             ['took a taxi', 'take a taxi'], 'Действие названо после слова so.', 'Говорящий: I took a taxi. Он поехал на такси.')
    k.dialogue(['Anna: What did you do at the weekend?', 'Tom: I stayed at home. I watched a film.',
                'Anna: Was it good?', 'Tom: Yes, I loved it.'],
               'Где был Том в выходные? Напишите три слова.', ['at home', 'stayed at home'], 'Место названо во второй реплике.',
               'Том говорит: I stayed at home. Он оставался дома.')
    k.dialogue(['Kate: Did you call the hotel?', 'You: Yes, I called yesterday.', 'Kate: And did they answer?',
                'You: No, they did not.'],
               'Ответили ли в отеле? Напишите yes или no.', ['no'], 'Ответ в последней реплике.',
               'Вы говорите: No, they did not. В отеле не ответили.')
    k.listen('We arrived at the hotel two hours ago.',
             'Говорящий рассказывает о приезде. Сколько часов назад они приехали? Напишите цифрой.', ['2', 'two'],
             'Число стоит перед словом hours.', 'Говорящий: two hours ago. Они приехали два часа назад.', transfer=True)
    k.read('Message: Hi Sam, I tried to call you yesterday, but you did not answer. I left a message at ten. Call me back. Eva',
           'When did Eva leave a message? Write the time in digits.', ['10', '10:00', 'ten'],
           'Время названо после слов left a message at.', 'Eva пишет: I left a message at ten. Сообщение в десять.',
           transfer=True)
    k.write('Менеджер спрашивает: “Did you finish the report?” Ответьте: «Нет, я не закончил его вчера.» Начните с No.',
            ["No, I did not finish it yesterday", "No, I didn't finish it yesterday", 'No, I didn’t finish it yesterday'],
            'После did not глагол в начальной форме.', 'No, I did not finish it yesterday. После did not глагол не меняется.',
            transfer=True)
    k.dialogue(['You: Where were you yesterday?', 'Colleague: I was ill, so I stayed at home. I did not come to work.',
                'You: I am sorry.'],
               'Почему коллега не пришёл вчера? Напишите одно слово.', ['ill', 'was ill'], 'Причина названа после слов I was.',
               'Коллега говорит: I was ill. Он болел.', transfer=True)
    k.apply(units, None, (
        'Past Simple нужен для завершённого прошлого. Правильные глаголы получают -ed (worked, called), '
        'неправильные меняют форму (go — went, see — saw, have — had). Вопрос и отрицание строят с did: Did you go? '
        'I didn’t go. После did глагол в начальной форме. Время: yesterday, last week, two days ago. Для русскоязычных: '
        'в вопросе нужен did — Did you work?, а не «You worked?».'
        '\n\nI finished the report yesterday. — Вчера я закончил отчёт.\nI didn’t go to the office. — Я не ходил в офис.'),
        EXPERIENCE_DESCRIPTORS, 'Yesterday I finished the report and went home.')


def extend_plans(units):
    k = Kit('a2.plans', 5)
    k.lex('plan', 'план', 'words',
          'What is your ___ for the weekend? (Какие у вас планы на выходные? Начните с p.)',
          'We have a ___ for tomorrow. (У нас есть план на завтра. Начните с p.)',
          'Plan — план. Make a plan — составить план.')
    k.lex('arrange', 'организовать, договориться', 'words',
          'Can you ___ a meeting for Monday? (Можете организовать встречу на понедельник? Начните с a.)',
          'I will ___ a taxi for you. (Я закажу вам такси. Начните с a.)',
          'Arrange — организовать, договориться о чём-то.')
    k.lex('cancel', 'отменять', 'words',
          'I have to ___ the meeting. (Мне нужно отменить встречу. Начните с c.)',
          'Please do not ___ my booking. (Пожалуйста, не отменяйте моё бронирование. Начните с c.)',
          'Cancel — отменять.')
    k.lex('confirm', 'подтверждать', 'words',
          'Please ___ the time by email. (Пожалуйста, подтвердите время по почте. Начните с c.)',
          'Can you ___ my booking? (Можете подтвердить моё бронирование? Начните с c.)',
          'Confirm — подтверждать.')
    k.lex('prepare', 'готовиться, готовить', 'words',
          'I need to ___ for the meeting. (Мне нужно подготовиться к встрече. Начните с p.)',
          'She is going to ___ dinner. (Она собирается приготовить ужин. Начните с p.)',
          'Prepare — готовиться, готовить.')
    k.lex('in two weeks', 'через две недели', 'expressions',
          'The course starts ___. (Курс начинается через две недели. Три слова. Начните с i.)',
          'I will call you ___. (Я позвоню вам через две недели. Три слова. Начните с i.)',
          'In two weeks — через две недели. In + период — «через».')
    k.lex('tomorrow morning', 'завтра утром', 'expressions',
          'Let’s meet ___. (Давайте встретимся завтра утром. Два слова. Начните с t.)',
          'I am going to call you ___. (Я позвоню вам завтра утром. Два слова. Начните с t.)',
          'Tomorrow morning — завтра утром. Предлог не нужен.')
    k.lex('next Friday', 'в следующую пятницу', 'expressions',
          'The meeting is ___. (Встреча в следующую пятницу. Два слова. Начните с n.)',
          'I am flying to Paris ___. (Я лечу в Париж в следующую пятницу. Два слова. Начните с n.)',
          'Next Friday — в следующую пятницу. Предлог не нужен.')
    k.lex('sounds good', 'звучит хорошо', 'expressions',
          '‘How about six?’ ‘___.’ (Как насчёт шести? — Звучит хорошо. Два слова. Начните с s.)',
          'A: Let’s meet at the café. B: ___! (Давайте встретимся в кафе. — Отлично! Два слова. Начните с s.)',
          'Sounds good — «звучит хорошо», согласие с предложением.', answers=['sounds good', 'sounds great'])
    k.lex("I'd love to", 'с удовольствием', 'expressions',
          '‘Would you like to come?’ ‘Yes, ___!’ (Хотите прийти? — Да, с удовольствием! Три слова. Начните с i.)',
          '‘Come to dinner on Friday.’ ‘___, thank you.’ (Приходите на ужин в пятницу. — С удовольствием, спасибо. Три слова. Начните с i.)',
          'I’d love to — вежливое согласие на приглашение.', answers=["I'd love to", 'I would love to', 'I’d love to'])
    k.lex("I'm afraid", 'к сожалению, боюсь', 'expressions',
          '___ I cannot come on Friday. (К сожалению, я не могу прийти в пятницу. Два слова. Начните с i.)',
          '___ the manager is busy. (Боюсь, менеджер занят. Два слова. Начните с i.)',
          'I’m afraid — вежливое «к сожалению», когда вы отказываете или сообщаете плохую новость.',
          answers=["I'm afraid", 'I am afraid', 'I’m afraid'])
    k.lex('maybe', 'может быть', 'words',
          '___ we can meet on Saturday. (Может быть, мы встретимся в субботу. Начните с m.)',
          '‘Are you coming?’ ‘___. I do not know yet.’ (Вы придёте? — Может быть. Я ещё не знаю. Начните с m.)',
          'Maybe — может быть.')

    k.choice('I ___ my friend at six tonight. It is arranged.', 'am meeting', ['meet', 'will meeting', 'met'],
             'Встреча уже назначена.', 'I am meeting — Present Continuous для заранее назначенной встречи.')
    k.cloze('It is cold. I think I ___ take a taxi. (Холодно. Думаю, я возьму такси.)', ['will'],
            'Решение принято в момент речи.', 'I will take a taxi. Will показывает решение в момент речи.',
            review=('The phone is ringing. I ___ answer it. (Телефон звонит. Я отвечу.)',
                    'I will answer it. Will показывает решение в момент речи.'))
    k.cloze('We are ___ to visit the museum on Sunday. (Мы собираемся посетить музей в воскресенье.)', ['going'],
            'Нужна форма для намерения.', 'We are going to visit the museum. Be going to показывает намерение.',
            review=('She is ___ to study English next year. (Она собирается изучать английский в следующем году.)',
                    'She is going to study English. Be going to показывает намерение.'))
    k.assemble('Скажите: «Завтра я встречаюсь с клиентом.»', ['I am meeting a client tomorrow.', "I'm meeting a client tomorrow."],
               'Начните с I am.', 'I am meeting a client tomorrow. Present Continuous для назначенной встречи.')
    k.assemble('Спросите: «Что вы собираетесь делать сегодня вечером?»', ['What are you going to do tonight?'],
               'Начните с What are you.', 'What are you going to do tonight? После going to глагол в начальной форме.')
    k.assemble('Скажите: «Я приеду в понедельник утром.»', ['I will arrive on Monday morning.'], 'Начните с I will.',
               'I will arrive on Monday morning. После will глагол без to.')
    k.fix('I going to visit my parents. Исправьте фразу.', ['I am going to visit my parents', "I'm going to visit my parents"],
          'Нужна форма be.', 'I am going to visit my parents. Be going to требует am, is или are.')
    k.fix('We will to meet at six. Исправьте фразу.', ['We will meet at six'], 'После will нет to.',
          'We will meet at six. После will глагол стоит без to.')
    k.translate('Мы встречаемся в пятницу в шесть. Начните с We.', ['We are meeting on Friday at six'],
                'Назначенная встреча — Present Continuous.', 'We are meeting on Friday at six. Present Continuous для встречи.')
    k.write('Друг предлагает пойти в кино. Откажитесь вежливо: «К сожалению, я не могу.» Начните с I’m afraid.',
            ["I'm afraid I can't", 'I am afraid I cannot', 'I’m afraid I can’t', "I'm afraid I cannot", "I am afraid I can't"],
            'Вежливый отказ начинается с I’m afraid.', 'I’m afraid I can’t. I’m afraid смягчает отказ.')
    k.write('Коллега спрашивает: “What are you doing tomorrow?” Ответьте: «Завтра я встречаюсь с клиентом в десять.» '
            'Начните с Tomorrow.',
            ['Tomorrow I am meeting a client at ten', "Tomorrow I'm meeting a client at ten",
             'Tomorrow I am meeting a client at 10', "Tomorrow I'm meeting a client at 10"],
            'Назначенная встреча — Present Continuous.', 'Tomorrow I am meeting a client at ten. Present Continuous для встречи.')
    k.relay('Гость не видит приглашение. В приглашении: Party — Saturday, 7 p.m., my flat\n\n'
            'Скажите ему по-английски, когда вечеринка. Начните с The party is on.',
            ['The party is on Saturday at seven', 'The party is on Saturday at 7'], 'Возьмите день и время из приглашения.',
            'The party is on Saturday at seven. On — перед днём, at — перед временем.')
    k.read('Hi Tom, I am going to have a small party on Saturday. It starts at seven. Please come, and bring a friend if '
           'you want. Anna', 'What time does the party start? Write the time in digits.', ['7', '7:00', 'seven'],
           'Время названо после слов It starts at.', 'It starts at seven — вечеринка начинается в семь.')
    k.listen('I am going to travel to Spain next month.',
             'Говорящий рассказывает о планах. Куда он поедет? Напишите одно слово.', ['Spain'],
             'Страна названа после слов travel to.', 'Говорящий: travel to Spain. Он поедет в Испанию.')
    k.dialogue(['Anna: Are you free on Friday?', 'Tom: I am afraid not. I am meeting a client.',
                'Anna: How about Saturday?', 'Tom: Sounds good.'],
               'Когда они встретятся? Напишите день.', ['Saturday', 'on Saturday'], 'Том соглашается на предложенный день.',
               'Том говорит: Sounds good — соглашается на субботу.')
    k.listen('We are meeting at the station at eight.',
             'Друг сообщает о встрече. Где они встречаются? Напишите два слова.', ['the station', 'at the station'],
             'Место названо после слов meeting at.', 'Говорящий: meeting at the station. Встреча на вокзале.', transfer=True)
    k.read('Message: I cannot come tomorrow. I am going to see the doctor at ten. Can we meet on Thursday?',
           'Who is the writer going to see? Write two words.', ['the doctor'], 'Найдите слова going to see.',
           'Writer пишет: going to see the doctor. Он идёт к врачу.', transfer=True)
    k.write('Начальник спрашивает: “Are you free on Monday?” Ответьте: «К сожалению, нет.» Начните с I’m afraid.',
            ["I'm afraid not", 'I am afraid not', 'I’m afraid not'], 'Вежливый отказ начинается с I’m afraid.',
            'I’m afraid not. I’m afraid смягчает отказ.', transfer=True)
    k.dialogue(['You: Shall we go out on Saturday?', 'Friend: I would love to, but I am going to visit my mother.',
                'You: OK, maybe next week.'],
               'Кого друг навестит в субботу? Напишите два слова.', ['my mother'], 'Намерение названо после going to visit.',
               'Друг говорит: going to visit my mother. Он навестит маму.', transfer=True)
    k.apply(units, None, (
        'Be going to + глагол — намерение: I am going to study tonight. Present Continuous с будущим временем — '
        'договорённость, которая уже назначена: We are meeting the client tomorrow. Will — решение в момент речи или '
        'обещание: I will call you. Для русскоязычных: am, is или are обязательны — I am going to, а не «I going to»; '
        'после will нет to.'
        '\n\nI am going to study tonight. — Сегодня вечером я собираюсь заниматься.\n'
        'We are meeting the client tomorrow. — Завтра мы встречаемся с клиентом.'),
        PLANS_DESCRIPTORS, 'I am going to visit my parents on Saturday.')


def extend_experience(units):
    k = Kit('a2.experience', 5)
    k.lex('ever', 'когда-либо', 'words',
          'Have you ___ been to Spain? (Вы когда-нибудь были в Испании? Начните с e.)',
          'Is this the best coffee you have ___ had? (Это лучший кофе из всех, что вы пробовали? Начните с e.)',
          'Ever — когда-либо. Используется в вопросах: Have you ever …?')
    k.lex('already', 'уже', 'words',
          'I have ___ sent the email. (Я уже отправил письмо. Начните с a.)',
          'She has ___ left. (Она уже ушла. Начните с a.)',
          'Already — уже. Слово стоит между have или has и причастием.')
    k.lex('yet', 'ещё, уже (в вопросе)', 'words',
          'Have you finished the report ___? (Вы уже закончили отчёт? Начните с y.)',
          'I have not called him ___. (Я ещё не позвонил ему. Начните с y.)',
          'Yet — «уже» в вопросе и «ещё» в отрицании. Обычно стоит в конце предложения.')
    k.lex('just', 'только что', 'words',
          'I have ___ arrived. (Я только что приехал. Начните с j.)',
          'He has ___ finished the report. (Он только что закончил отчёт. Начните с j.)',
          'Just — только что. Слово стоит между have или has и причастием.')
    k.lex('recently', 'недавно', 'words',
          'I have ___ changed my job. (Недавно я сменил работу. Начните с r.)',
          'Have you seen him ___? (Вы видели его в последнее время? Начните с r.)',
          'Recently — недавно, в последнее время.')
    k.lex('so far', 'до сих пор, пока', 'expressions',
          'I have visited three cities ___. (Пока я посетил три города. Два слова. Начните с s.)',
          'How many emails have you sent ___? (Сколько писем вы отправили к этому моменту? Два слова. Начните с s.)',
          'So far — до сих пор, пока.')
    k.lex('before', 'раньше, прежде', 'words',
          'I have never seen this film ___. (Я никогда раньше не видел этот фильм. Начните с b.)',
          'Have you been here ___? (Вы здесь бывали раньше? Начните с b.)',
          'Before — раньше. Не путайте с ago, которое называет, сколько времени прошло.')
    k.lex('once', 'один раз', 'words',
          'I have been to Rome ___. (Я был в Риме один раз. Начните с o.)',
          'We have met ___, but I do not remember his name. (Мы встречались один раз, но я не помню его имени. Начните с o.)',
          'Once — один раз. Two times или twice — два раза.')
    k.lex('twice', 'дважды', 'words',
          'I have called him ___ today. (Я звонил ему дважды сегодня. Начните с t.)',
          'She has been to Paris ___. (Она была в Париже дважды. Начните с t.)',
          'Twice — дважды, два раза.')
    k.lex('been to', 'побывал в', 'expressions',
          'I have ___ London twice. (Я был в Лондоне дважды. Два слова. Начните с b.)',
          'Have you ___ the new museum? (Вы были в новом музее? Два слова. Начните с b.)',
          'Have been to — побывать и вернуться. Have gone to — уехать и ещё быть там.')
    k.lex('for the first time', 'в первый раз', 'expressions',
          'I am flying ___. I am nervous. (Я лечу в первый раз. Мне страшно. Четыре слова. Начните с f.)',
          'She tried sushi ___ yesterday. (Вчера она впервые попробовала суши. Четыре слова. Начните с f.)',
          'For the first time — в первый раз.')
    k.lex('experience', 'опыт', 'words',
          'I have a lot of ___ in teaching. (У меня большой опыт в преподавании. Начните с e.)',
          'This job needs some ___. (Для этой работы нужен опыт. Начните с e.)',
          'Experience — опыт. Слово несчитаемое: a lot of experience.')

    k.choice('I ___ my keys. I cannot open the door.', 'have lost', ['lost', 'lose', 'am losing'],
             'Результат важен сейчас: ключей нет.', 'I have lost my keys — Present Perfect: потерял, и ключей до сих пор нет.')
    k.cloze('I have ___ been to Japan. (Я никогда не был в Японии.)', ['never'], 'Опыта нет.',
            'I have never been to Japan. Never — «никогда», опыта нет.',
            review=('She has ___ seen snow. (Она никогда не видела снег.)',
                    'She has never seen snow. Never — «никогда», опыта нет.'))
    k.cloze('He has ___ to the bank. He is not here. (Он ушёл в банк. Его нет.)', ['gone'], 'Это третья форма от go.',
            'He has gone to the bank. Has gone — ушёл и ещё не вернулся.',
            review=('They have ___ to the airport. They are not here. (Они уехали в аэропорт. Их нет здесь.)',
                    'They have gone to the airport. Have gone — уехали и ещё не вернулись.'))
    k.assemble('Скажите: «Я никогда не был в Лондоне.»', ['I have never been to London.', "I've never been to London."],
               'Начните с I have.', 'I have never been to London. Never стоит между have и причастием.')
    k.assemble('Спросите: «Вы когда-нибудь были в Париже?»', ['Have you ever been to Paris?'], 'Начните с Have you ever.',
               'Have you ever been to Paris? Ever — «когда-либо» в вопросе.')
    k.assemble('Скажите: «Она уже отправила письмо.»', ['She has already sent the email.'], 'Already стоит после has.',
               'She has already sent the email. Already стоит между has и причастием.')
    k.fix('I have seen him yesterday. Исправьте фразу.', ['I saw him yesterday'],
          'Со словом yesterday нужен Past Simple.', 'I saw him yesterday. Точное время в прошлом требует Past Simple.')
    k.fix('She has went to the bank. Исправьте глагол.', ['She has gone to the bank'], 'Нужна третья форма go.',
          'She has gone to the bank. После has нужно причастие gone.')
    k.translate('Я уже закончил отчёт. Начните с I have.',
                ['I have already finished the report', "I've already finished the report"], 'Already стоит после have.',
                'I have already finished the report. Present Perfect связывает прошлое с результатом.')
    k.write('Коллега спрашивает: “Have you ever been to London?” Ответьте: «Да, я был там дважды.» Начните с Yes.',
            ['Yes, I have been there twice', "Yes, I've been there twice", 'Yes, I have been to London twice',
             "Yes, I've been to London twice"], 'Нужны have been и twice.',
            'Yes, I have been there twice. Have been — побывал, twice — дважды.',
            review=('Друг спрашивает: “Have you been to London?” Ответьте: «Да, я был там дважды.» Напишите: ___',
                    'Yes, I have been there twice. Have been — побывал, twice — дважды.'))
    k.write('Менеджер спрашивает: “Have you sent the email yet?” Ответьте: «Нет, ещё не отправил.» Начните с No.',
            ["No, I haven't sent it yet", 'No, I have not sent it yet', 'No, I haven’t sent it yet'],
            'Нужны have not и yet.', 'No, I haven’t sent it yet. Yet стоит в конце отрицательного предложения.')
    k.relay('Коллега не видит отчёт. В отчёте: Tasks done: 3 of 5\n\n'
            'Скажите ему по-английски, сколько задач выполнено. Начните с We have done three.',
            ['We have done three tasks', 'We have done three of the five tasks', 'We have done three of five tasks'],
            'Возьмите число из отчёта.', 'We have done three tasks. Present Perfect описывает результат на сегодня.')
    k.read('I have lived in this city for two years. I have visited many museums, but I have not been to the castle yet. '
           'I am going there next week.', 'Has the writer been to the castle? Write yes or no.', ['no'],
           'Найдите слова have not been.', 'I have not been to the castle yet — в замке автор ещё не был.')
    k.listen('I have just finished my work.',
             'Говорящий сообщает, что он только что сделал. Что он закончил? Напишите одно слово.', ['work', 'my work'],
             'Объект назван после слова finished.', 'Говорящий: I have just finished my work. Он закончил работу.')
    k.dialogue(['Anna: Have you ever been to Italy?', 'Tom: Yes, I have. I have been there twice.',
                'Anna: Did you like it?', 'Tom: Yes, I loved it.'],
               'Сколько раз Том был в Италии? Напишите цифрой.', ['2', 'two', 'twice'], 'Число названо во второй реплике.',
               'Том говорит: twice. Он был в Италии два раза.')
    k.dialogue(['Boss: Have you finished the report yet?', 'You: Not yet. I have done half.', 'Boss: OK. Send it by five.'],
               'Закончил ли герой отчёт? Напишите yes или no.', ['no'], 'Герой отвечает Not yet.',
               'Not yet — ещё нет. Отчёт готов наполовину.')
    k.listen('She has just arrived at the hotel.',
             'Говорящий сообщает о приезде. Куда приехала она? Напишите два слова.', ['the hotel', 'at the hotel'],
             'Место названо после слов arrived at.', 'Говорящий: arrived at the hotel. Она приехала в отель.', transfer=True)
    k.read('Message: Hi Ben, I have already booked the tickets, but I have not paid yet. Can you send me the money? Max',
           'Has Max paid? Write yes or no.', ['no'], 'Найдите слова not paid yet.',
           'I have not paid yet — Макс ещё не заплатил.', transfer=True)
    k.write('Подруга спрашивает: “Have you ever eaten sushi?” Ответьте: «Нет, я никогда не ел суши.» Начните с No.',
            ['No, I have never eaten sushi', "No, I've never eaten sushi", 'No, I’ve never eaten sushi'],
            'Нужны have never и eaten.', 'No, I have never eaten sushi. Never стоит между have и причастием.',
            transfer=True)
    k.dialogue(['You: Have you seen my keys?', 'Colleague: Yes, I have just seen them on your desk.', 'You: Thank you!'],
               'Где коллега только что видел ключи? Напишите три слова.', ['on your desk'], 'Место названо после слов seen them.',
               'Коллега говорит: on your desk. Ключи на столе.', transfer=True)
    k.apply(units, None, (
        'Present Perfect: have или has + причастие. Он связывает прошлое с настоящим: важен результат или опыт. '
        'Ever и never — «когда-либо» и «никогда»; already и yet — «уже» и «ещё». При точном завершённом времени '
        '(yesterday, last week) нужен Past Simple. Для русскоязычных: не говорите I have seen him yesterday — со словом '
        'yesterday используется Past Simple.'
        '\n\nI have sent the email. — Я отправил письмо.\nI sent it yesterday. — Я отправил его вчера.'),
        EXPERIENCE_DESCRIPTORS, 'I have never been to London.')


def build_last_weekend(units):
    k = Kit('a2.last-weekend', 1)
    k.lex('trip', 'поездка', 'words',
          'How was your ___? (Как прошла ваша поездка? Начните с t.)',
          'We went on a short ___ to the coast. (Мы съездили на короткую поездку на побережье. Начните с t.)',
          'Trip — поездка. Go on a trip — отправиться в поездку.')
    k.lex('beach', 'пляж', 'words',
          'We walked on the ___. (Мы гуляли по пляжу. Начните с b.)',
          'The ___ was empty in the morning. (Утром на пляже никого не было. Начните с b.)',
          'Beach — пляж. On the beach — на пляже.')
    k.lex('photo', 'фотография', 'words',
          'Can you take a ___ of us, please? (Можете сфотографировать нас? Начните с p.)',
          'This is a nice ___ of the castle. (Это красивая фотография замка. Начните с p.)',
          'Photo — фотография. Take a photo — сфотографировать.')
    k.lex('souvenir', 'сувенир', 'words',
          'I bought a small ___ for my mother. (Я купил маме небольшой сувенир. Начните с s.)',
          'This is a nice ___ from Spain. (Это хороший сувенир из Испании. Начните с s.)',
          'Souvenir — сувенир, памятная вещь из поездки.')
    k.lex('enjoy', 'наслаждаться, получать удовольствие', 'words',
          'Did you ___ the trip? (Вам понравилась поездка? Начните с e.)',
          'I really ___ walking on the beach. (Мне очень нравится гулять по пляжу. Начните с e.)',
          'Enjoy — получать удовольствие. После enjoy глагол получает -ing.')
    k.lex('wonderful', 'замечательный', 'words',
          'The weather was ___. (Погода была замечательной. Начните с w.)',
          'We had a ___ time. (Мы замечательно провели время. Начните с w.)',
          'Wonderful — замечательный, очень хороший.')
    k.lex('first of all', 'прежде всего, сначала', 'expressions',
          '___, we visited the old town. (Прежде всего мы посетили старый город. Три слова. Начните с f.)',
          '___, I had breakfast, and then I went out. (Прежде всего я позавтракал, а потом вышел. Три слова. Начните с f.)',
          'First of all — прежде всего, сначала. В рассказе часто достаточно сказать first.',
          answers=['first of all', 'first'])
    k.lex('then', 'потом', 'words',
          'First we had lunch. ___ we went to the beach. (Сначала мы пообедали. Потом пошли на пляж. Начните с t.)',
          'I finished work, and ___ I went home. (Я закончил работу, а потом пошёл домой. Начните с t.)',
          'Then — потом, затем.')
    k.lex('after that', 'после этого', 'expressions',
          'We had lunch. ___ we visited a museum. (Мы пообедали. После этого мы посетили музей. Два слова. Начните с a.)',
          'First I called him. ___ I sent an email. (Сначала я позвонил ему. После этого отправил письмо. Два слова. Начните с a.)',
          'After that — после этого.')
    k.lex('finally', 'наконец', 'words',
          '___ we took the train home. (Наконец мы поехали домой на поезде. Начните с f.)',
          'We waited for an hour, and ___ the bus came. (Мы ждали час, и наконец пришёл автобус. Начните с f.)',
          'Finally — наконец, в конце.')
    k.lex('on the way', 'по дороге', 'expressions',
          '___ home, we bought a souvenir. (По дороге домой мы купили сувенир. Три слова. Начните с o.)',
          'I met a friend ___ to work. (Я встретил друга по дороге на работу. Три слова. Начните с o.)',
          'On the way — по дороге. On the way home — по дороге домой.')
    k.lex('go sightseeing', 'осматривать достопримечательности', 'expressions',
          'Tomorrow we are going to ___ in the city. (Завтра мы будем осматривать достопримечательности города. Два слова. Начните с g.)',
          'Do you want to ___ this afternoon? (Хотите осмотреть достопримечательности сегодня днём? Два слова. Начните с g.)',
          'Go sightseeing — ходить по достопримечательностям.')

    k.choice('First we visited the beach. ___ we had lunch.', 'Then', ['Because', 'Before', 'Ago'], 'Нужно слово «потом».',
             'Then — потом. Так связывают события по порядку.')
    k.choice('Yesterday I ___ a lot of photos.', 'took', ['take', 'taken', 'taking'], 'Yesterday — Past Simple.',
             'Took — Past Simple от take. Со словом yesterday нужен Past Simple.')
    k.cloze('We ___ lunch at a small restaurant. (Мы пообедали в маленьком ресторане. Используйте have.)', ['had'],
            'Это неправильная форма от have.', 'We had lunch. Had — Past Simple от have.',
            review=('I ___ a great time at the party. (Я отлично провёл время на вечеринке. Используйте have.)',
                    'I had a great time. Had — Past Simple от have.'))
    k.cloze('On the way home, we ___ a souvenir. (По дороге домой мы купили сувенир. Используйте buy.)', ['bought'],
            'Это неправильная форма от buy.', 'We bought a souvenir. Bought — Past Simple от buy.',
            review=('She ___ a new coat last week. (На прошлой неделе она купила новое пальто. Используйте buy.)',
                    'She bought a new coat. Bought — Past Simple от buy.'))
    k.assemble('Скажите: «Сначала мы пошли на пляж.»', ['First we went to the beach.'], 'Начните с First.',
               'First we went to the beach. Went — Past Simple от go.')
    k.assemble('Скажите: «После этого мы пообедали.»', ['After that we had lunch.'], 'Начните с After that.',
               'After that we had lunch. After that — после этого.')
    k.assemble('Спросите: «Вам понравилась поездка?»', ['Did you enjoy the trip?'], 'Начните с Did you.',
               'Did you enjoy the trip? После did глагол без изменений.')
    k.fix('We buyed a souvenir. Исправьте глагол.', ['We bought a souvenir'], 'Buy — неправильный глагол.',
          'We bought a souvenir. Bought — Past Simple от buy.')
    k.fix('Yesterday we go to the beach. Исправьте глагол.', ['Yesterday we went to the beach'],
          'Со словом yesterday нужен Past Simple.', 'Yesterday we went to the beach. Went — Past Simple от go.')
    k.translate('Мы сделали много фотографий. Начните с We.',
                ['We took a lot of photos', 'We took many photos', 'We took lots of photos'], 'Take — неправильный глагол.',
                'We took a lot of photos. Took — Past Simple от take.')
    k.translate('Поездка была замечательной. Начните с The trip.', ['The trip was wonderful'], 'Нужна форма was.',
                'The trip was wonderful. Was — Past Simple от be.')
    k.write('Друг спрашивает: “How was your trip?” Ответьте: «Это было замечательно.» Начните с It was.',
            ['It was wonderful'], 'Нужна форма was.', 'It was wonderful. Was — Past Simple от be.',
            review=('Коллега спрашивает: “What was the weekend like?” Ответьте: «Это было замечательно.» Напишите: ___',
                    'It was wonderful. Was — Past Simple от be.'))
    k.write('Расскажите по порядку: «Сначала мы пообедали, потом пошли на пляж.» Начните с First.',
            ['First we had lunch, then we went to the beach', 'First we had lunch and then we went to the beach',
             'First we had lunch. Then we went to the beach'], 'Свяжите события словами first и then.',
            'First we had lunch, then we went to the beach. First и then показывают порядок.')
    k.relay('Друг не видит билет. На билете: Museum visit — Sunday, 11:00\n\n'
            'Скажите ему по-английски, когда экскурсия. Начните с The visit is on.',
            ['The visit is on Sunday at eleven', 'The visit is on Sunday at 11', 'The visit is on Sunday at 11:00'],
            'Возьмите день и время с билета.', 'The visit is on Sunday at eleven. On — перед днём, at — перед временем.')
    k.read('Last weekend we went to the coast. First we walked on the beach. Then we had fish and chips. After that we '
           'bought souvenirs, and finally we took the train home.', 'What did they do after lunch? Write two words.',
           ['bought souvenirs'], 'Найдите слова After that.', 'After that we bought souvenirs — после обеда купили сувениры.')
    k.read('Postcard: Hi Mum, we are having a wonderful time. Yesterday we visited a castle and took lots of photos. '
           'Tomorrow we are going sightseeing in the city. Love, Anna', 'What did Anna do yesterday? Write three words.',
           ['visited a castle'], 'Найдите слово Yesterday.', 'Yesterday we visited a castle — вчера Анна посетила замок.')
    k.read('Message: Sorry I did not call. I was on the beach all day and my phone was in my bag. I am back on Friday. Ben',
           'Where was Ben all day? Write three words.', ['on the beach'], 'Найдите слова all day.',
           'I was on the beach all day — Бен весь день был на пляже.')
    k.listen('We visited the museum and then we had lunch.',
             'Говорящий рассказывает о дне. Что они сделали после музея? Напишите два слова.', ['had lunch', 'they had lunch'],
             'Действие названо после слова then.', 'Говорящий: then we had lunch. После музея они пообедали.')
    k.dialogue(['Kate: How was your trip?', 'You: It was wonderful. We went to the beach.', 'Kate: Did you take any photos?',
                'You: Yes, a lot.'],
               'Куда они пошли? Напишите три слова.', ['to the beach'], 'Место названо во второй реплике.',
               'Вы говорите: We went to the beach. Они ходили на пляж.')
    k.dialogue(['Tom: What did you buy?', 'Anna: I bought a small souvenir for my mother.', 'Tom: Nice. Was it expensive?',
                'Anna: No, it was cheap.'],
               'Был ли сувенир дорогим? Напишите одно слово: expensive или cheap.', ['cheap'],
               'Ответ Анны в последней реплике.', 'Анна говорит: it was cheap. Сувенир был дешёвым.')
    k.listen('We took a lot of photos on the beach.',
             'Говорящий рассказывает о пляже. Чего они сделали много? Напишите одно слово.', ['photos'],
             'Объект назван после слов a lot of.', 'Говорящий: a lot of photos. Они сделали много фотографий.', transfer=True)
    k.read('Email: Hi Eva, our trip was great! First we visited the old town. Then we ate in a small restaurant. Finally we '
           'took a taxi to the hotel.', 'How did they get to the hotel? Write two words.', ['a taxi', 'took a taxi', 'by taxi'],
           'Найдите слово Finally.', 'Finally we took a taxi — в отель они поехали на такси.', transfer=True)
    k.write('Подруга спрашивает: “What did you do on Sunday?” Ответьте: «В воскресенье я навестил родителей.» '
            'Начните с On Sunday.', ['On Sunday I visited my parents', 'On Sunday, I visited my parents'],
            'Visit — правильный глагол, нужно -ed.', 'On Sunday I visited my parents. Visited — Past Simple от visit.',
            transfer=True)
    k.dialogue(['You: Did you enjoy the trip?', 'Friend: Yes, but the weather was bad. It rained all day.', 'You: What a pity.'],
               'Какой была погода? Напишите одно слово.', ['bad', 'rainy'], 'Погода названа во второй реплике.',
               'Друг говорит: the weather was bad. Погода была плохой.', transfer=True)
    k.create(units, 'A2', 'Прошлые выходные', 'Рассказать о прошедших выходных или поездке по порядку.', (
        'Рассказ о прошлом строят по порядку: First, … Then, … After that, … Finally, … Правильные глаголы получают '
        '-ed (visited, walked), неправильные меняют форму: go — went, see — saw, buy — bought, take — took. Для '
        'русскоязычных: в рассказе все глаголы стоят в прошедшем — I visited the museum and bought a ticket, а не '
        '«I visit … and buy».'
        '\n\nFirst we visited the beach. Then we had lunch. — Сначала мы пошли на пляж. Потом пообедали.\n'
        'Finally, we went home by train. — Наконец, мы поехали домой на поезде.'),
        EXPERIENCE_DESCRIPTORS, 'First we visited the beach, then we had lunch.')


def build_past_continuous(units):
    k = Kit('a2.past-continuous', 1)
    k.lex('while', 'пока, в то время как', 'words',
          'I was cooking ___ he was cleaning. (Я готовил, пока он убирал. Начните с w.)',
          'She called ___ I was driving. (Она позвонила, пока я был за рулём. Начните с w.)',
          'While — пока, в то время как. После while обычно Past Continuous.')
    k.lex('suddenly', 'вдруг, внезапно', 'words',
          '___ the lights went out. (Вдруг погас свет. Начните с s.)',
          'I was walking home when ___ it started to rain. (Я шёл домой, когда вдруг пошёл дождь. Начните с s.)',
          'Suddenly — внезапно, неожиданно.')
    k.lex('meanwhile', 'тем временем', 'words',
          'I cooked dinner. ___, Tom cleaned the kitchen. (Я готовил ужин. Тем временем Том убирал кухню. Начните с m.)',
          'The train was late. ___, we waited in a café. (Поезд опаздывал. Тем временем мы ждали в кафе. Начните с m.)',
          'Meanwhile — тем временем, пока это происходило.')
    k.lex('at that moment', 'в тот момент', 'expressions',
          '___ the phone rang. (В тот момент зазвонил телефон. Три слова. Начните с a.)',
          'I was reading, and ___ someone knocked. (Я читал, и в тот момент кто-то постучал. Три слова. Начните с a.)',
          'At that moment — в тот момент.')
    k.lex('all day', 'весь день', 'expressions',
          'It was raining ___. (Дождь шёл весь день. Два слова. Начните с a.)',
          'I was working ___ yesterday. (Вчера я работал весь день. Два слова. Начните с a.)',
          'All day — весь день, предлог не нужен.')
    k.lex('loud', 'громкий', 'words',
          'The music was too ___. (Музыка была слишком громкой. Начните с l.)',
          'Please do not be ___. The baby is asleep. (Пожалуйста, не шумите. Ребёнок спит. Начните с l.)',
          'Loud — громкий.')
    k.lex('noise', 'шум', 'words',
          'I heard a strange ___. (Я услышал странный шум. Начните с n.)',
          'There was a lot of ___ in the street. (На улице было много шума. Начните с n.)',
          'Noise — шум. Слово несчитаемое: a lot of noise.')
    k.lex('asleep', 'спящий', 'words',
          'The baby was ___. (Ребёнок спал. Начните с a.)',
          'I fell ___ on the sofa. (Я заснул на диване. Начните с a.)',
          'Asleep — спящий. Be asleep — спать, fall asleep — заснуть.')
    k.lex('ring', 'звонить (о телефоне)', 'words',
          'The phone began to ___. (Телефон начал звонить. Начните с r.)',
          'Did the bell ___ at eight? (Звонок прозвенел в восемь? Начните с r.)',
          'Ring — звонить о телефоне или звонке. Прошедшее время: rang.')
    k.lex('knock', 'стучать', 'words',
          'Someone began to ___ at the door. (Кто-то начал стучать в дверь. Начните с k.)',
          'Please ___ before you come in. (Пожалуйста, постучите, прежде чем войти. Начните с k.)',
          'Knock — стучать. Первая буква k не произносится.')
    k.lex('fall', 'падать', 'words',
          'Be careful, you will ___. (Осторожно, вы упадёте. Начните с f.)',
          'I do not want to ___ on the ice. (Я не хочу упасть на льду. Начните с f.)',
          'Fall — падать. Прошедшее время: fell.')
    k.lex('at the time', 'в то время', 'expressions',
          'I lived in Spain ___. (В то время я жил в Испании. Три слова. Начните с a.)',
          'I was very busy ___. (В то время я был очень занят. Три слова. Начните с a.)',
          'At the time — в то время, тогда.')

    k.choice('At eight yesterday I ___ dinner.', 'was cooking', ['cooked', 'am cooking', 'cook'],
             'Действие шло в конкретный момент прошлого.', 'Was cooking — Past Continuous: готовил в момент в прошлом.')
    k.choice('I was working ___ the phone rang.', 'when', ['because', 'so', 'after'],
             'Короткое событие прервало процесс.', 'When + Past Simple — короткое событие, прервавшее длительное действие.')
    k.cloze('What ___ you doing at eight? (Что вы делали в восемь?)', ['were'], 'Подлежащее you.',
            'What were you doing? С you и they используется were.',
            review=('What ___ they doing at ten? (Что они делали в десять?)',
                    'What were they doing? С you и they используется were.'))
    k.cloze('I was walking home ___ it started to rain. (Я шёл домой, когда начался дождь.)', ['when'],
            'Нужен союз для короткого события.', 'I was walking when it started to rain. When вводит короткое событие.',
            review=('She was cooking ___ the lights went out. (Она готовила, когда выключился свет.)',
                    'She was cooking when the lights went out. When вводит короткое событие.'))
    k.assemble('Скажите: «Я работал, когда вы позвонили.»', ['I was working when you called.'], 'Начните с I was.',
               'I was working when you called. Был процесс, и его прервал звонок.')
    k.assemble('Спросите: «Что вы делали в восемь?»', ['What were you doing at eight?'], 'Начните с What were.',
               'What were you doing at eight? Past Continuous для момента в прошлом.')
    k.assemble('Скажите: «Они не спали.»', ['They were not sleeping.', "They weren't sleeping."], 'Начните с They.',
               'They were not sleeping. Отрицание: were not и глагол с -ing.')
    k.fix('I was work when you called. Исправьте глагол.', ['I was working when you called'], 'После was нужен -ing.',
          'I was working when you called. После was или were глагол получает -ing.')
    k.fix('She was cook when the phone rang. Исправьте фразу.', ['She was cooking when the phone rang'],
          'После was нужен -ing.', 'She was cooking when the phone rang. После was глагол получает -ing.')
    k.translate('Мы ужинали, когда он пришёл. Начните с We were.',
                ['We were having dinner when he arrived', 'We were having dinner when he came'], 'Нужны were и -ing.',
                'We were having dinner when he arrived. Процесс и короткое событие.')
    k.translate('Что вы делали в семь? Начните с What.', ['What were you doing at seven'], 'Нужны were и -ing.',
                'What were you doing at seven? Past Continuous для момента в прошлом.')
    k.write('Друг спрашивает: “What were you doing at eight?” Ответьте: «Я смотрел фильм.» Начните с I was.',
            ['I was watching a film', 'I was watching a movie'], 'После was нужен -ing.',
            'I was watching a film. После was глагол получает -ing.',
            review=('Коллега спрашивает: “What were you doing last night at eight?” Ответьте: «Я смотрел фильм.» Напишите: ___',
                    'I was watching a film. После was глагол получает -ing.'))
    k.write('Ответьте на вопрос “Why did you not answer?”: «Потому что я спал.» Начните с Because.',
            ['Because I was sleeping', 'Because I was asleep'], 'Процесс в прошлом — was и -ing.',
            'Because I was sleeping. Past Continuous объясняет, чем вы были заняты.')
    k.relay('Коллега не видит запись. В записи: 8:00 — meeting, 9:00 — lunch\n\n'
            'Скажите ему по-английски, что Anna делала в восемь. Начните с At eight Anna was.',
            ['At eight Anna was in a meeting', 'At eight Anna was having a meeting'], 'Возьмите занятие из записи.',
            'At eight Anna was in a meeting. Past Continuous описывает процесс в момент.')
    k.read('Yesterday evening I was cooking when my neighbour knocked at the door. He was holding a small box. He asked me '
           'to look after it.', 'What was the neighbour holding? Write three words.', ['a small box'],
           'Найдите слова was holding.', 'He was holding a small box — сосед держал маленькую коробку.')
    k.read('At nine the shop was very busy. A man was shouting and children were running around. Then the manager arrived '
           'and everything was quiet.', 'What was the man doing? Write one word.', ['shouting'], 'Найдите слова A man was.',
           'A man was shouting — мужчина кричал.')
    k.read('Message: Sorry I missed your call. I was driving and I could not answer. I am at home now. Call me back. Tom',
           'Why did Tom miss the call? Write two words.', ['was driving', 'he was driving'], 'Найдите слова I was.',
           'I was driving — Том вёл машину и не мог ответить.')
    k.listen('I was sleeping when the phone rang.',
             'Говорящий рассказывает, что случилось. Что делал он, когда зазвонил телефон? Напишите одно слово.',
             ['sleeping', 'asleep'], 'Процесс назван после слов I was.', 'Говорящий: I was sleeping. Он спал.')
    k.dialogue(['Anna: Why did you not answer?', 'Tom: I was cooking and the radio was loud.', 'Anna: Oh, I see.'],
               'Что делал Том? Напишите одно слово.', ['cooking'], 'Процесс назван после слов I was.',
               'Том говорит: I was cooking. Он готовил.')
    k.dialogue(['Kate: What were you doing at ten?', 'You: I was waiting for the bus.', 'Kate: For an hour?',
                'You: No, for ten minutes.'],
               'Чего ждал герой? Напишите два слова.', ['the bus', 'for the bus'], 'Ответ героя во второй реплике.',
               'Вы говорите: I was waiting for the bus. Вы ждали автобус.')
    k.listen('We were walking when it started to rain.',
             'Говорящий рассказывает о прогулке. Что началось? Напишите одно слово.', ['rain', 'it started to rain'],
             'Событие названо после слова when.', 'Говорящий: it started to rain. Начался дождь.', transfer=True)
    k.read('Note: While I was shopping, my phone fell out of my bag. A kind man found it and brought it to the shop.',
           'What was the writer doing? Write one word.', ['shopping'], 'Найдите слово While.',
           'While I was shopping — автор делал покупки.', transfer=True)
    k.write('Друг спрашивает: “Why were you late?” Ответьте: «Потому что я ждал автобус.» Начните с Because.',
            ['Because I was waiting for the bus'], 'Процесс в прошлом — was и -ing.',
            'Because I was waiting for the bus. Past Continuous объясняет причину.', transfer=True)
    k.dialogue(['You: What was he doing when you arrived?', 'Colleague: He was talking on the phone.', 'You: OK, I will wait.'],
               'Что он делал? Напишите четыре слова.', ['talking on the phone'], 'Процесс назван после слов He was.',
               'Коллега говорит: He was talking on the phone. Он говорил по телефону.', transfer=True)
    k.create(units, 'A2', 'Что вы делали, когда…',
             'Рассказать, что происходило в момент в прошлом и что произошло в это время.', (
                 'Past Continuous (was или were + глагол с -ing) описывает действие, которое шло в момент в прошлом: '
                 'At eight I was working. Past Simple называет короткое событие, которое произошло в это время: I was '
                 'cooking when the phone rang. While — «пока», when — «когда». Для русскоязычных: после was и were нужен '
                 '-ing — I was working, а не «I was work».'
                 '\n\nI was working when you called. — Я работал, когда вы позвонили.\n'
                 'What were you doing at eight? — Что вы делали в восемь?'),
             EXPERIENCE_DESCRIPTORS, 'I was working when you called.')
