from UnitKit import Kit

GOAL = 'Договориться о месте и времени встречи и объяснить, где вы находитесь.'

RULE = (
    'Outside — снаружи, next to — рядом, opposite — напротив, between — между. Let’s meet … — простое предложение '
    'о встрече. Shall we meet at six? — «Давайте встретимся в шесть?» How about Friday? — «А как насчёт пятницы?» '
    'Для русскоязычных: после Let’s и shall we глагол без to (Let’s meet), а время называют с at: at six.'
    '\n\nLet’s meet outside the cinema. — Встретимся у кинотеатра снаружи.\n'
    'The café is opposite the library. — Кафе напротив библиотеки.'
)

MODEL = 'Let’s meet outside the cinema at six.'

DESCRIPTORS = (
    'a1.interaction.information',
    'a1.interaction.conversation',
    'a1.listening.short-statements',
    'a1.reading.messages',
    'a1.writing.messages',
    'a1.mediation.relay',
)


def extend_meet_up(units):
    k = Kit('a1.meet-up', 6)
    k.lex('outside', 'снаружи, на улице', 'words',
          'Let’s wait ___ the shop. (Давайте подождём снаружи у магазина. Начните с o.)',
          'It is cold ___ today. (Сегодня на улице холодно. Начните с o.)',
          'Outside — снаружи, на улице. Противоположное слово: inside.')
    k.lex('inside', 'внутри', 'words',
          'It is cold outside, so let’s go ___. (На улице холодно, давайте зайдём внутрь. Начните с i.)',
          'The tickets are ___ the building. (Билеты внутри здания. Начните с i.)',
          'Inside — внутри. Противоположное слово: outside.')
    k.lex('behind', 'позади, за', 'words',
          'The bus stop is ___ the school. (Остановка за школой. Начните с b.)',
          'My bag is ___ the chair. (Моя сумка за стулом. Начните с b.)',
          'Behind — позади, за. Противоположное выражение: in front of.')
    k.lex('between', 'между', 'words',
          'The bank is ___ the café and the shop. (Банк между кафе и магазином. Начните с b.)',
          'I sit ___ Anna and Tom. (Я сижу между Анной и Томом. Начните с b.)',
          'Between — между двумя предметами или людьми: between A and B.')
    k.lex('in front of', 'перед', 'expressions',
          'Meet me ___ the cinema. (Встретимся перед кинотеатром. Три слова. Начните с i.)',
          'There is a bus ___ the station. (Перед вокзалом стоит автобус. Три слова. Начните с i.)',
          'In front of — перед. Противоположное слово: behind.')
    k.lex('near', 'близко, рядом', 'words',
          'Is there a bank ___ here? (Есть здесь рядом банк? Начните с n.)',
          'I live ___ the station. (Я живу рядом с вокзалом. Начните с n.)',
          'Near — близко, рядом. Next to — вплотную, рядом.')
    k.lex('on the corner', 'на углу', 'expressions',
          'The café is ___. (Кафе на углу. Три слова. Начните с o.)',
          'There is a bank ___ of Park Street. (На углу улицы Парк есть банк. Три слова. Начните с o.)',
          'On the corner — на углу. On the corner of Park Street — на углу улицы Парк.')
    k.lex('cinema', 'кинотеатр', 'words',
          'Let’s go to the ___ on Friday. (Давайте сходим в кинотеатр в пятницу. Начните с c.)',
          'The ___ is next to the café. (Кинотеатр рядом с кафе. Начните с c.)',
          'Cinema — кинотеатр (британский английский); в американском: movie theater.',
          answers=['cinema', 'movie theater', 'movie theatre'])
    k.lex('park', 'парк', 'words',
          'We can walk in the ___ after lunch. (После обеда можно погулять в парке. Начните с p.)',
          'The ___ is next to the library. (Парк рядом с библиотекой. Начните с p.)',
          'Park — парк. Не путайте с глаголом park — парковать машину.')
    k.lex('restaurant', 'ресторан', 'words',
          'Let’s meet at the ___ at seven. (Давайте встретимся в ресторане в семь. Начните с r.)',
          'The ___ is on the corner. (Ресторан на углу. Начните с r.)',
          'Restaurant — ресторан, место, где заказывают еду и едят.')
    k.lex('shall we', 'давайте (предложение)', 'expressions',
          '___ meet at six? (Давайте встретимся в шесть? Два слова. Начните с s.)',
          'It is hot. ___ go inside? (Жарко. Может, зайдём внутрь? Два слова. Начните с s.)',
          'Shall we …? — предложение сделать что-то вместе. После shall we глагол стоит без to.')
    k.lex('how about', 'как насчёт', 'expressions',
          '___ Friday? (А как насчёт пятницы? Два слова. Начните с h.)',
          'I am busy at six. ___ seven? (В шесть я занят. А как насчёт семи? Два слова. Начните с h.)',
          'How about …? — предложение другого варианта. После how about идёт существительное, время или глагол с -ing.')

    k.choice('Shall we ___ a taxi?', 'take', ['takes', 'taking', 'to take'], 'После shall we глагол без to.',
             'Shall we take a taxi? После shall we глагол стоит в начальной форме.')
    k.choice('How about ___ at the café?', 'meeting', ['meet', 'meets', 'to meet'], 'После how about нужен -ing.',
             'How about meeting at the café? После how about глагол получает -ing.')
    k.cloze('Let’s meet ___ six. (В шесть.)', ['at'], 'Перед точным временем нужен предлог.',
            'At six — в шесть. Перед точным временем используется at.',
            review=('The film starts ___ eight. (Фильм начинается в восемь.)',
                    'At eight — в восемь. Перед точным временем используется at.'))
    k.cloze('We meet ___ Saturday morning. (В субботу утром.)', ['on'], 'Перед днём недели нужен предлог.',
            'On Saturday morning — в субботу утром. Перед днями недели используется on.',
            review=('The class is ___ Wednesday. (Урок в среду.)',
                    'On Wednesday — в среду. Перед днями недели используется on.'))
    k.assemble('Предложите: «Давайте встретимся в шесть.»', ["Let's meet at six.", 'Let us meet at six.'],
               'Начните с Let’s.', "Let's meet at six. После let's глагол без to.")
    k.assemble('Спросите: «Где мы встретимся?»', ['Where shall we meet?'], 'Начните с Where shall.',
               'Where shall we meet? После shall we глагол стоит без to.')
    k.assemble('Скажите: «Кафе рядом с парком.»', ['The café is next to the park.'], 'Начните с The café.',
               'The café is next to the park. Next to — рядом с.')
    k.fix('Let’s to meet at six. Исправьте фразу.', ["Let's meet at six", 'Let’s meet at six'],
          'После Let’s нет to.', 'Let’s meet at six. После Let’s глагол стоит без to.')
    k.fix('Shall we meeting at seven? Исправьте глагол.', ['Shall we meet at seven'], 'После shall we глагол без -ing.',
          'Shall we meet at seven? После shall we глагол стоит в начальной форме.')
    k.read('Hi Tom, let’s meet at the park at six. I will wait outside the café on the corner. See you! Nina',
           'Where will Nina wait? Write three words.', ['outside the café', 'outside the cafe'],
           'Место названо после слов I will wait.', 'Nina пишет: I will wait outside the café. Она будет ждать у кафе.')
    k.read('Map note: The cinema is between the bank and the library. The park is behind the library.',
           'What is behind the library? Write one word.', ['park', 'the park'], 'Найдите слово behind.',
           'The park is behind the library. За библиотекой находится парк.')
    k.listen('Let’s meet at the cinema at half past seven.',
             'Друг предлагает встретиться. Во сколько? Напишите время цифрами с двоеточием.', ['7:30', '19:30', '7.30'],
             'Слова half past означают тридцать минут.', 'Говорящий: half past seven. Встреча в 7:30.')
    k.dialogue(['Nina: Shall we meet at six?', 'You: Sorry, I am busy at six. How about seven?',
                'Nina: Seven is fine.'],
               'Во сколько они встретятся? Напишите цифрой.', ['7', 'seven'],
               'Они соглашаются на время, которое вы предлагаете.', 'Вы предлагаете seven, и Нина отвечает: Seven is fine.')
    k.read('Hi Anna, I am opposite the station, next to the bank. I am wearing a green coat. Ben',
           'What colour is Ben’s coat? Write one word.', ['green'], 'Цвет назван после слов I am wearing.',
           'Ben пишет: a green coat. Пальто зелёное.')
    k.translate('Давайте встретимся у кинотеатра. Используйте at и начните с Let’s.',
                ["Let's meet at the cinema", 'Let’s meet at the cinema'], 'После Let’s глагол без to.',
                'Let’s meet at the cinema. At the cinema — у кинотеатра.')
    k.translate('Как насчёт пятницы? Начните с How.', ['How about Friday'], 'Нужно выражение how about.',
                'How about Friday? — предложение другого дня.')
    k.write('Друг пишет: “Where are you?” Ответьте: «Я напротив вокзала.» Начните с I am.',
            ['I am opposite the station', "I'm opposite the station"], 'Opposite — напротив.',
            'I am opposite the station. Opposite — напротив.',
            review=('Коллега пишет: “Where are you now?” Ответьте: «Я напротив вокзала.» Напишите: ___',
                    'I am opposite the station. Opposite — напротив.'))
    k.write('Подруга предлагает: “Shall we meet at six?” Ответьте: «Да, в шесть хорошо.» Начните с Yes, six.',
            ['Yes, six is fine', 'Yes, six is good'], 'Нужны be и fine или good.',
            'Yes, six is fine. Six is fine — шесть подходит.')
    k.relay('Турист не видит карту. На карте: Cinema — opposite the park\n\n'
            'Скажите ему по-английски, где кинотеатр. Начните с The cinema is.',
            ['The cinema is opposite the park'], 'Возьмите место с карты.',
            'The cinema is opposite the park. Opposite — напротив.')
    k.listen('The café is on the corner, next to the bank.',
             'Прохожий объясняет, где кафе. Что находится рядом с кафе? Напишите одно слово.', ['bank', 'the bank'],
             'Соседнее место названо после слов next to.', 'Говорящий: next to the bank. Рядом с кафе банк.',
             transfer=True)
    k.read('Meeting point: the bridge, between the park and the station. Time: 5 p.m.',
           'What time is the meeting? Write only the hour.', ['5', 'five'], 'Найдите слово Time.',
           'В объявлении: Time: 5 p.m. Встреча в пять часов.', transfer=True)
    k.write('Новая знакомая спрашивает: “Where shall we meet?” Предложите: «Давайте встретимся у парка.» '
            'Используйте at и начните с Let’s.',
            ["Let's meet at the park", 'Let’s meet at the park'], 'После Let’s глагол без to.',
            'Let’s meet at the park. At the park — у парка.', transfer=True)
    k.dialogue(['You: Shall we meet outside the cinema?', 'Nina: It is closed today. How about the park?',
                'You: Good idea. See you there.'],
               'Куда они пойдут вместо кинотеатра? Напишите одно слово.', ['park', 'the park'],
               'Нина предлагает другой вариант после слов How about.',
               'Нина предлагает: How about the park? Вы соглашаетесь, значит они идут в парк.', transfer=True)
    k.apply(units, GOAL, RULE, DESCRIPTORS, MODEL)
