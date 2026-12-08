from UnitKit import Kit

DESCRIPTORS = ('a1.vocabulary.range', 'a1.reading.orientation')


def extend_everyday_words(units):
    k = Kit('a1.everyday-words', 1)
    k.lex('family', 'семья', 'words',
          'My ___ lives in Spain. (Моя семья живёт в Испании. Начните с f.)',
          'We have lunch with the ___ on Sundays. (По воскресеньям мы обедаем с семьёй. Начните с f.)',
          'Family — семья.')
    k.lex('friend', 'друг, подруга', 'words',
          'She is my best ___. (Она моя лучшая подруга. Начните с f.)',
          'I meet a ___ after work. (После работы я встречаюсь с другом. Начните с f.)',
          'Friend — друг или подруга. A friend — один друг.')
    k.lex('neighbour', 'сосед, соседка', 'words',
          'My ___ has a dog. (У моего соседа есть собака. Начните с n.)',
          'Our new ___ lives next door. (Наш новый сосед живёт дверь в дверь. Начните с n.)',
          'Neighbour — сосед или соседка (британское написание; американское — neighbor).',
          answers=['neighbour', 'neighbor'])
    k.lex('busy', 'занятой, людный', 'words',
          'I am ___ today. Can we talk tomorrow? (Я сегодня занят. Можем поговорить завтра? Начните с b.)',
          'The shop is very ___ on Saturdays. (По субботам в магазине очень людно. Начните с b.)',
          'Busy — занятой, людный: I am busy; a busy street.')
    k.lex('tired', 'уставший', 'words',
          'I am ___ after work. (После работы я устал. Начните с t.)',
          'The children are ___ and want to go home. (Дети устали и хотят домой. Начните с t.)',
          'Tired — уставший. Be tired — чувствовать усталость.')
    k.lex('ready', 'готовый', 'words',
          'Are you ___? Let’s go. (Вы готовы? Пойдёмте. Начните с r.)',
          'Dinner is ___ at seven. (Ужин будет готов в семь. Начните с r.)',
          'Ready — готовый. Be ready — быть готовым.')
    k.lex('want', 'хотеть', 'words',
          'I ___ a cup of coffee. (Я хочу чашку кофе. Начните с w.)',
          'Do you ___ to come with us? (Вы хотите пойти с нами? Начните с w.)',
          'Want — хотеть. Перед глаголом нужно to: want to go; перед существительным to не нужно: want a coffee.')
    k.lex('know', 'знать', 'words',
          'I do not ___ his name. (Я не знаю его имени. Начните с k.)',
          'Do you ___ this street? (Вы знаете эту улицу? Начните с k.)',
          'Know — знать. Первая буква k в этом слове не произносится.')
    k.lex('remember', 'помнить, не забывать', 'words',
          'I do not ___ her phone number. (Я не помню её номер телефона. Начните с r.)',
          'Please ___ your keys. (Пожалуйста, не забудьте ключи. Начните с r.)',
          'Remember — помнить, не забывать.')

    k.choice('I ___ to go home. I am tired.', 'want', ['wants', 'wanting', 'to want'], 'Подлежащее I.',
             'I want to go home. С I используется want без -s.')
    k.choice('My neighbour is very ___. She works two jobs.', 'busy', ['ready', 'early', 'together'],
             'Она работает на двух работах.', 'Busy — занятой. Две работы — значит, у неё мало свободного времени.')
    k.fix('I want go home. Исправьте фразу.', ['I want to go home'], 'После want перед глаголом нужно to.',
          'I want to go home. После want перед глаголом ставится to.')
    k.translate('Я знаю его имя. Начните с I know.', ['I know his name'], 'Притяжательное слово — his.',
                'I know his name. Know — знать, his — его.')
    k.assemble('Спросите: «Вы готовы идти?»', ['Are you ready to go?'], 'Начните с Are you.',
               'Are you ready to go? Ready to go — готовы идти.')
    k.assemble('Скажите: «Мой сосед очень занят.»', ['My neighbour is very busy.', 'My neighbor is very busy.'],
               'Начните с My.', 'My neighbour is very busy. Very стоит перед прилагательным.')
    k.read('Anna is tired today. She wants to go home early, but she is busy. She has a meeting at five.',
           'Why can Anna not go home early? Write one word.', ['busy'], 'Найдите слово but.',
           'She is busy — она занята, у неё встреча в пять.')
    k.apply(units, None, (
        'Эти слова нужны почти в каждом разговоре. Want — «хотеть», need — «нуждаться»: I want a coffee, I need a coat. '
        'Know — «знать», remember — «помнить». Be busy, be tired, be ready — прилагательные после be. '
        'Для русскоязычных: перед глаголом после want нужно to — I want to go.'
        '\n\nI am busy today. — Сегодня я занят.\nShe is ready. — Она готова.'), DESCRIPTORS, None)


def extend_everyday_expressions(units):
    k = Kit('a1.everyday-expressions', 1)
    k.lex('please', 'пожалуйста (при просьбе)', 'words',
          'Can I have some water, ___? (Можно воды, пожалуйста? Начните с p.)',
          'Two tickets, ___. (Два билета, пожалуйста. Начните с p.)',
          'Please — пожалуйста при просьбе. Не путайте с You’re welcome — ответом на thank you.')
    k.lex('sorry', 'извините, мне жаль', 'words',
          '___, I am late. (Простите, я опоздал. Начните с s.)',
          'I am ___ about the mistake. (Мне жаль из-за ошибки. Начните с s.)',
          'Sorry — извините, мне жаль. I’m sorry — вежливое извинение.')
    k.lex("you're welcome", 'пожалуйста, не за что', 'expressions',
          '‘Thank you for your help.’ ‘___.’ (Спасибо за помощь. — Пожалуйста. Два слова. Начните с y.)',
          '‘Thanks!’ ‘___!’ (Спасибо! — Не за что! Два слова. Начните с y.)',
          'You’re welcome — ответ на thank you: «пожалуйста», «не за что».',
          answers=["you're welcome", 'you’re welcome', 'you are welcome'])
    k.lex('good morning', 'доброе утро', 'expressions',
          '___, everyone! (Доброе утро всем! Два слова. Начните с g.)',
          'The bus driver says “___” to every passenger. (Водитель говорит каждому пассажиру «Доброе утро». Два слова. Начните с g.)',
          'Good morning — доброе утро. После полудня: good afternoon, вечером: good evening.')
    k.lex('how are you', 'как дела', 'expressions',
          'A: ___? B: Fine, thanks. (А: Как дела? Три слова. Начните с h.)',
          'Hello, Anna! ___? (Привет, Анна! Как дела? Три слова. Начните с h.)',
          'How are you? — вопрос о самочувствии, обычно вежливое приветствие. Ответ: Fine, thanks.')
    k.lex("I don't know", 'я не знаю', 'expressions',
          '‘Where is the bank?’ ‘___.’ (Где банк? — Не знаю. Три слова. Начните с i.)',
          '‘What time is it?’ ‘Sorry, ___.’ (Сколько времени? — Простите, не знаю. Три слова. Начните с i.)',
          'I don’t know — не знаю. Don’t — сокращение от do not.',
          answers=["I don't know", 'I do not know', 'I don’t know'])
    k.lex("I don't understand", 'я не понимаю', 'expressions',
          'Sorry, ___. Can you say it again? (Простите, я не понимаю. Повторите? Три слова. Начните с i.)',
          '‘Turn left at the bank.’ ‘Sorry, ___.’ (Простите, я не понимаю. Три слова. Начните с i.)',
          'I don’t understand — не понимаю. После don’t глагол стоит без -s и без to.',
          answers=["I don't understand", 'I do not understand', 'I don’t understand'])
    k.lex('have a nice day', 'хорошего дня', 'expressions',
          '‘Here is your coffee.’ ‘Thank you!’ ‘___!’ (Хорошего дня! Четыре слова. Начните с h.)',
          'Goodbye, and ___! (До свидания и хорошего дня! Четыре слова. Начните с h.)',
          'Have a nice day — «хорошего дня»; так прощаются с покупателями и знакомыми.')
    k.lex('goodbye', 'до свидания', 'words',
          '‘___, Tom!’ ‘See you tomorrow!’ (До свидания, Том! Начните с g.)',
          'She says “___” and goes home. (Она говорит «до свидания» и идёт домой. Начните с g.)',
          'Goodbye — до свидания. В разговоре чаще говорят bye.', answers=['goodbye', 'bye'])

    k.choice('‘Thank you!’ ‘___.’', "You're welcome", ['Please', 'Sorry', 'Excuse me'],
             'Так отвечают на благодарность.', 'You’re welcome — ответ на thank you. Please говорят при просьбе.')
    k.choice('You step on someone’s foot. You say: “___!”', 'Sorry', ['Please', 'Goodbye', 'Of course'],
             'Нужно извиниться.', 'Sorry — извините. Так извиняются, когда причинили неудобство.')
    k.fix('I no understand. Исправьте фразу.', ["I don't understand", 'I do not understand', 'I don’t understand'],
          'Отрицание строят с do not.', 'I don’t understand. Отрицание в Present Simple строится с don’t.')
    k.translate('Простите, я не знаю. Начните с Sorry.',
                ["Sorry, I don't know", 'Sorry, I do not know', 'Sorry, I don’t know'], 'Отрицание строят с do not.',
                'Sorry, I don’t know. Sorry — извините, I don’t know — я не знаю.')
    k.assemble('Скажите: «Доброе утро, как дела?»', ['Good morning, how are you?'], 'Начните с Good morning.',
               'Good morning, how are you? — приветствие и вопрос о делах.')
    k.assemble('Скажите: «Хорошего дня!»', ['Have a nice day!'], 'Начните с Have.',
               'Have a nice day! — пожелание на прощание.')
    k.read('Tom: Good morning! How are you? Anna: Fine, thanks. And you? Tom: I am OK. Have a nice day!',
           'How is Anna? Write one word.', ['fine'], 'Ответ Анны на вопрос How are you?',
           'Anna says: Fine, thanks. Значит, у неё всё хорошо.')
    k.apply(units, None, (
        'Вежливые фразы делают просьбу и ответ мягче. Please добавляйте к просьбе, sorry — когда извиняетесь или не '
        'расслышали, you’re welcome — ответ на thank you. How are you? — вопрос о делах, ответ: Fine, thanks. '
        'Для русскоязычных: на thank you отвечают you’re welcome, а не please.'
        '\n\nCan I have some water, please? — Можно воды, пожалуйста?\n'
        'Thank you! — You’re welcome. — Спасибо! — Пожалуйста.'), DESCRIPTORS, None)


def extend_everyday_phrasal(units):
    k = Kit('a1.everyday-phrasal', 1)
    k.lex('wake up', 'проснуться', 'phrasal',
          'I ___ at six every day. (Я просыпаюсь в шесть каждый день. Два слова с wake.)',
          'The alarm clock rings, and I ___. (Звенит будильник, и я просыпаюсь. Два слова с wake.)',
          'Wake up — проснуться. Get up — встать с кровати.')
    k.lex('put on', 'надеть', 'phrasal',
          'It is cold. ___ your coat. (Холодно. Наденьте пальто. Два слова с put.)',
          'I ___ my shoes and go out. (Я надеваю туфли и выхожу. Два слова с put.)',
          'Put on — надеть одежду или обувь.')
    k.lex('switch on', 'включить', 'phrasal',
          'Please ___ the light. (Пожалуйста, включите свет. Два слова с switch.)',
          'I ___ the TV in the evening. (Вечером я включаю телевизор. Два слова с switch.)',
          'Switch on — включить. Также говорят turn on.')
    k.lex('switch off', 'выключить', 'phrasal',
          'Please ___ the light when you leave. (Выключайте свет, когда уходите. Два слова с switch.)',
          'I always ___ my phone at night. (Ночью я всегда выключаю телефон. Два слова с switch.)',
          'Switch off — выключить. Также говорят turn off.')
    k.lex('clean up', 'прибраться', 'phrasal',
          'Let’s ___ the kitchen before dinner. (Давайте уберём кухню до ужина. Два слова с clean.)',
          'I need to ___ my room. (Мне нужно прибраться в комнате. Два слова с clean.)',
          'Clean up — прибраться, навести порядок.')
    k.lex('wash up', 'мыть посуду', 'phrasal',
          'After dinner I ___. (После ужина я мою посуду. Два слова с wash.)',
          'Can you ___ the plates, please? (Можете помыть тарелки? Два слова с wash.)',
          'Wash up — мыть посуду (британский английский). В американском: wash the dishes.')
    k.lex('eat out', 'поесть вне дома', 'phrasal',
          'We often ___ on Fridays. (По пятницам мы часто едим вне дома. Два слова с eat.)',
          'I do not like to ___ every day. (Я не люблю питаться вне дома каждый день. Два слова с eat.)',
          'Eat out — поесть в кафе или ресторане, а не дома.')
    k.lex('give back', 'вернуть', 'phrasal',
          'Can you ___ my book tomorrow? (Можете вернуть мою книгу завтра? Два слова с give.)',
          'I will ___ the key at six. (Я верну ключ в шесть. Два слова с give.)',
          'Give back — вернуть вещь владельцу. Come back — вернуться самому.')
    k.lex('hold on', 'подождать минуту', 'phrasal',
          '___ a moment, please. (Подождите минуту, пожалуйста. Два слова с hold.)',
          '‘Is Anna there?’ ‘___, I will get her.’ (Минутку, я позову её. Два слова с hold.)',
          'Hold on — подождать минуту; по телефону: не вешайте трубку.')

    k.choice('It is dark. Please ___ the light.', 'switch on', ['switch off', 'put on', 'wake up'],
             'Свет нужно включить.', 'Switch on — включить. Switch off — выключить.')
    k.choice('It is cold outside. ___ your coat.', 'Put on', ['Wake up', 'Eat out', 'Give back'],
             'Одежду надевают.', 'Put on — надеть одежду.')
    k.fix('Please switch on it. Исправьте порядок слов.', ['Please switch it on'],
          'Местоимение стоит между глаголом и частицей.', 'Please switch it on. С местоимением it частица on ставится после него.')
    k.translate('Выключите его, пожалуйста. Начните с Switch.', ['Switch it off, please', 'Switch it off please'],
                'Его — it, оно стоит между switch и off.', 'Switch it off, please. Местоимение ставится между switch и off.')
    k.assemble('Скажите: «Я просыпаюсь в семь.»', ['I wake up at seven.'], 'Начните с I wake.',
               'I wake up at seven. Wake up — проснуться.')
    k.assemble('Скажите: «Мы часто едим вне дома.»', ['We often eat out.'], 'Начните с We often.',
               'We often eat out. Often стоит перед глаголом.')
    k.read('Mia wakes up at seven. She puts on her coat and goes out. She switches off the light.',
           'What does Mia switch off? Write one word.', ['light', 'the light'], 'Найдите слова switches off.',
           'She switches off the light — она выключает свет.')
    k.apply(units, None, (
        'Эти фразовые глаголы описывают домашние дела. Wake up — проснуться, get up — встать с кровати. Put on — '
        'надеть, switch on и switch off — включить и выключить. С существительным частица может стоять после него или '
        'перед ним: switch on the light и switch the light on; с местоимением — только между: switch it on. '
        'Для русскоязычных: не говорите switch on it.'
        '\n\nSwitch the light on, please. — Включите свет, пожалуйста.\n'
        'I always wake up at six. — Я всегда просыпаюсь в шесть.'), DESCRIPTORS, None)


def extend_home_essentials(units):
    k = Kit('a1.home-essentials', 1)
    k.lex('table', 'стол', 'words',
          'The keys are on the ___. (Ключи лежат на столе. Начните с t.)',
          'We eat at the ___. (Мы едим за столом. Начните с t.)',
          'Table — стол. On the table — на столе, at the table — за столом.')
    k.lex('chair', 'стул', 'words',
          'Please sit on this ___. (Пожалуйста, садитесь на этот стул. Начните с c.)',
          'She puts her bag on the ___. (Она кладёт сумку на стул. Начните с c.)',
          'Chair — стул. Armchair — кресло.')
    k.lex('bed', 'кровать', 'words',
          'I go to ___ at eleven. (Я ложусь спать в одиннадцать. Начните с b.)',
          'The ___ is next to the window. (Кровать стоит у окна. Начните с b.)',
          'Bed — кровать. Go to bed — ложиться спать, без артикля.')
    k.lex('window', 'окно', 'words',
          'Please open the ___. It is hot. (Откройте окно, пожалуйста. Жарко. Начните с w.)',
          'There is a big ___ in the living room. (В гостиной большое окно. Начните с w.)',
          'Window — окно.')
    k.lex('door', 'дверь', 'words',
          'Please close the ___. (Пожалуйста, закройте дверь. Начните с d.)',
          'Someone is at the ___. (Кто-то у двери. Начните с d.)',
          'Door — дверь. Next door — по соседству, дверь в дверь.')
    k.lex('sofa', 'диван', 'words',
          'We watch TV on the ___. (Мы смотрим телевизор на диване. Начните с s.)',
          'The ___ is in the living room. (Диван стоит в гостиной. Начните с s.)',
          'Sofa — диван. Также говорят couch.', answers=['sofa', 'couch'])
    k.lex('cupboard', 'шкаф для посуды', 'words',
          'The cups are in the ___. (Чашки стоят в шкафу. Начните с c.)',
          'Put the plates in the ___. (Поставьте тарелки в шкаф. Начните с c.)',
          'Cupboard — шкаф для посуды и еды. Шкаф для одежды называется wardrobe.')
    k.lex('plate', 'тарелка', 'words',
          'Can I have a clean ___, please? (Можно чистую тарелку? Начните с p.)',
          'The ___ is on the table. (Тарелка на столе. Начните с p.)',
          'Plate — тарелка.')
    k.lex('soap', 'мыло', 'words',
          'There is no ___ in the bathroom. (В ванной нет мыла. Начните с s.)',
          'Wash your hands with ___. (Мойте руки с мылом. Начните с s.)',
          'Soap — мыло. Слово несчитаемое: some soap.')

    k.choice('The books are ___ the shelf.', 'on', ['in', 'at', 'to'], 'Книги лежат на поверхности полки.',
             'On the shelf — на полке. Для предмета на поверхности используется on.')
    k.choice('Put the milk ___ the fridge.', 'in', ['on', 'at', 'to'], 'Молоко кладут внутрь.',
             'In the fridge — в холодильник. Для предмета внутри используется in.')
    k.fix('This is table. Исправьте фразу.', ['This is a table'], 'Перед одной вещью нужен артикль.',
          'This is a table. В английском перед одной вещью нужен артикль a или an.')
    k.translate('Ключ на столе. Начните с The key.', ['The key is on the table'], 'Нужны be и on.',
                'The key is on the table. Is связывает ключ и место.')
    k.assemble('Спросите: «Где мыло?»', ['Where is the soap?'], 'Начните с Where.',
               'Where is the soap? В вопросе с be глагол стоит перед подлежащим.')
    k.assemble('Скажите: «Тарелки в шкафу.»', ['The plates are in the cupboard.'], 'Начните с The plates.',
               'The plates are in the cupboard. Plates — несколько предметов, поэтому are.')
    k.read('The sofa is in the living room. The table is next to the window. There is a plate on the table.',
           'What is on the table? Write one word.', ['plate', 'a plate'], 'Найдите слова on the table.',
           'There is a plate on the table — на столе стоит тарелка.')
    k.apply(units, None, (
        'Названия вещей в доме обычно можно посчитать: a table, two tables. Перед одной вещью нужен артикль a или an: '
        'a chair, an armchair. Где стоит вещь, показывают предлоги: on the table, in the cupboard, next to the sofa. '
        'Для русскоязычных: артикль нужен и в простом предложении — This is a table, а не «This is table».'
        '\n\nThe key is on the table. — Ключ лежит на столе.\n'
        'There is a plate in the cupboard. — В шкафу стоит тарелка.'), DESCRIPTORS, None)


def extend_ordering_food(units):
    k = Kit('a1.ordering-food', 1)
    k.lex('breakfast', 'завтрак', 'words',
          'I have ___ at seven. (Я завтракаю в семь. Начните с b.)',
          'The café serves ___ until eleven. (Кафе подаёт завтрак до одиннадцати. Начните с b.)',
          'Breakfast — завтрак. Have breakfast — позавтракать, без артикля.')
    k.lex('dinner', 'ужин', 'words',
          'We have ___ at eight. (Мы ужинаем в восемь. Начните с d.)',
          'What is for ___ tonight? (Что на ужин сегодня вечером? Начните с d.)',
          'Dinner — ужин или основной приём пищи вечером.')
    k.lex('soup', 'суп', 'words',
          'I would like the ___, please. (Мне, пожалуйста, суп. Начните с s.)',
          'The ___ is hot. Be careful. (Суп горячий. Осторожно. Начните с s.)',
          'Soup — суп. Слово несчитаемое: some soup.')
    k.lex('bread', 'хлеб', 'words',
          'Can I have some ___ with the soup? (Можно хлеба к супу? Начните с b.)',
          'We need some ___ for breakfast. (Нам нужен хлеб на завтрак. Начните с b.)',
          'Bread — хлеб. Слово несчитаемое: some bread, a slice of bread.')
    k.lex('cheese', 'сыр', 'words',
          'I would like a ___ sandwich. (Мне сэндвич с сыром. Начните с c.)',
          'Is there any ___ in the fridge? (В холодильнике есть сыр? Начните с c.)',
          'Cheese — сыр. Слово несчитаемое: some cheese.')
    k.lex('chicken', 'курица', 'words',
          'The ___ with rice is very good. (Курица с рисом очень вкусная. Начните с c.)',
          'I do not eat ___, but I eat fish. (Я не ем курицу, но ем рыбу. Начните с c.)',
          'Chicken — курица, мясо курицы.')
    k.lex('rice', 'рис', 'words',
          'I would like chicken and ___, please. (Мне курицу с рисом, пожалуйста. Начните с r.)',
          'We eat ___ every week. (Мы едим рис каждую неделю. Начните с r.)',
          'Rice — рис. Слово несчитаемое: some rice.')
    k.lex('hungry', 'голодный', 'words',
          'I am ___. Let’s have lunch. (Я голоден. Давайте пообедаем. Начните с h.)',
          'Are you ___? There is some soup. (Вы голодны? Есть суп. Начните с h.)',
          'Hungry — голодный. I am hungry — я хочу есть, а не «I have hunger».')
    k.lex('delicious', 'очень вкусный', 'words',
          'This soup is ___! (Этот суп очень вкусный! Начните с d.)',
          'The cake looks ___. (Торт выглядит очень вкусным. Начните с d.)',
          'Delicious — очень вкусный. Сильнее, чем good.')

    k.choice('I would like ___ bread, please.', 'some', ['a', 'an', 'many'], 'Bread нельзя посчитать на штуки.',
             'Some bread — немного хлеба. Bread несчитаемое, поэтому a и an не нужны.')
    k.choice('I am ___. Can I have a sandwich?', 'hungry', ['delicious', 'busy', 'early'], 'Хочется есть.',
             'Hungry — голодный. Delicious описывает еду, а не человека.')
    k.fix('I have hunger. Исправьте фразу.', ['I am hungry'], 'Нужны be и прилагательное.',
          'I am hungry. По-английски голод описывают прилагательным hungry после be.')
    k.translate('Мне, пожалуйста, суп. Начните с I would like.',
                ['I would like some soup, please', 'I would like some soup please'],
                'Перед soup нужно some.', 'I would like some soup, please. Soup несчитаемое, поэтому some.')
    k.assemble('Скажите: «Этот суп очень вкусный.»', ['This soup is delicious.'], 'Начните с This soup.',
               'This soup is delicious. Delicious — очень вкусный.')
    k.assemble('Попросите: «Можно хлеба, пожалуйста?»', ['Can I have some bread, please?'], 'Начните с Can I have.',
               'Can I have some bread, please? Bread несчитаемое, поэтому some.')
    k.read('Menu: Breakfast until 11:00. Soup and bread £5. Chicken and rice £9.',
           'How much is soup and bread? Write the number in digits.', ['5', '£5'], 'Найдите слова soup and bread.',
           'Soup and bread — £5.')
    k.apply(units, None, (
        'В кафе используют вежливые просьбы Can I have …? и I would like …. Названия блюд — существительные: soup, '
        'bread, cheese. Многие продукты нельзя посчитать, поэтому some bread, some cheese, some rice, а не «a bread». '
        'Hungry — «голодный», delicious — «очень вкусный». Для русскоязычных: I am hungry, а не «I have hunger».'
        '\n\nI would like some soup, please. — Я бы хотел суп, пожалуйста.\n'
        'The bill, please. — Счёт, пожалуйста.'), DESCRIPTORS, None)
