from UnitKit import Kit

DESCRIPTORS = ('a2.vocabulary.range', 'a2.reading.messages')


def extend_a2_everyday_expressions(units):
    k = Kit('a2.everyday-expressions', 1)
    k.lex('at first', 'сначала', 'expressions',
          '___ I was nervous, but now I like my job. (Сначала я нервничал, но теперь мне нравится моя работа. Два слова с at.)',
          '___ the lesson was difficult, but it is easy now. (Сначала урок был трудным, но теперь он лёгкий. Два слова с at.)',
          'At first — сначала, в начале: противопоставляется тому, что стало потом.')
    k.lex('in fact', 'на самом деле', 'expressions',
          'I thought it was easy. ___, it was quite hard. (Я думал, это легко. На самом деле это было довольно трудно. Два слова с in.)',
          'It is not expensive. ___, it is quite cheap. (Это не дорого. На самом деле это довольно дёшево. Два слова с in.)',
          'In fact — на самом деле: вводит уточнение или поправку к сказанному.')
    k.lex('to be honest', 'честно говоря', 'expressions',
          '___, I did not like the film. (Честно говоря, мне не понравился фильм. Три слова. Начните с to.)',
          '___, I am a bit tired today. (Честно говоря, я сегодня немного устал. Три слова. Начните с to.)',
          'To be honest — честно говоря. Смягчает неприятное мнение.')
    k.lex('as usual', 'как обычно', 'expressions',
          'I got up at six ___. (Я встал в шесть, как обычно. Два слова с as.)',
          '___, the bus was late. (Как обычно, автобус опоздал. Два слова с as.)',
          'As usual — как обычно. Фраза стоит в начале или в конце предложения.')
    k.lex('by mistake', 'по ошибке', 'expressions',
          'I took your umbrella ___. (Я взял ваш зонт по ошибке. Два слова с by.)',
          'She sent the message to the wrong person ___. (Она по ошибке отправила сообщение не тому человеку. Два слова с by.)',
          'By mistake — по ошибке, не нарочно.')
    k.lex('for a while', 'какое-то время', 'expressions',
          'Please wait ___. The doctor is busy. (Пожалуйста, подождите немного. Врач занят. Три слова с for.)',
          'I lived in Leeds ___. (Я какое-то время жил в Лидсе. Три слова с for.)',
          'For a while — некоторое время. Точная длительность не называется.')
    k.lex('in the end', 'в конце концов', 'expressions',
          'We were lost for an hour, but ___ we found the hotel. (Мы час блуждали, но в конце концов нашли отель. Три слова с in.)',
          'The weather was bad, but ___ the trip was great. (Погода была плохая, но в итоге поездка получилась отличной. Три слова с in.)',
          'In the end — в конце концов, в итоге. Не путайте с at the end — в самом конце чего-то.')
    k.lex('up to you', 'решать вам', 'expressions',
          'Pizza or pasta? It is ___. (Пицца или паста? Решать вам. Три слова с up.)',
          'I don’t mind where we go. It is ___. (Мне всё равно, куда идти. Решай ты. Три слова с up.)',
          'Up to you — решать вам. Вежливый способ передать выбор собеседнику.')
    k.lex('looking forward to', 'с нетерпением жду', 'expressions',
          'I am ___ the weekend. (Я с нетерпением жду выходных. Три слова с looking.)',
          'We are ___ meeting you. (Мы с нетерпением ждём встречи с вами. Три слова с looking.)',
          'Look forward to — с нетерпением ждать. После to идёт существительное или форма с -ing.')

    k.choice('I took your pen ___. I thought it was mine.', 'by mistake', ['on time', 'in a hurry', 'for a while'],
             'Вы не хотели брать чужую ручку.', 'By mistake — по ошибке, не нарочно.')
    k.choice('We were late, but ___ we arrived before the film started.', 'in the end',
             ['as usual', 'by mistake', 'up to you'], 'Нужно слово «в итоге».',
             'In the end — в итоге. As usual — как обычно, но здесь это не подходит по смыслу.')
    k.fix('I am looking forward to see you. Исправьте фразу.', ['I am looking forward to seeing you'],
          'После looking forward to глагол принимает форму -ing.',
          'I am looking forward to seeing you. После to в этом выражении стоит -ing.')
    k.translate('Сначала я нервничал. Начните с At first.', ['At first I was nervous', 'At first, I was nervous'],
                'Нужны at first и was nervous.', 'At first I was nervous. At first — сначала, в начале.')
    k.assemble('Скажите: «Честно говоря, мне не понравилось.»', ['To be honest, I did not like it.'],
               'Начните с To be honest.', 'To be honest, I did not like it. To be honest — честно говоря.')
    k.assemble('Скажите: «Решать вам.»', ['It is up to you.'], 'Начните с It is.',
               'It is up to you. Up to you — решать вам.')
    k.read('Sam was in a hurry this morning. As usual, he got up late. By mistake, he took his brother’s bag. In the '
           'end, he arrived at work on time.', 'Did Sam arrive at work on time? Write yes or no.', ['yes'],
           'Найдите слова in the end.', 'In the end, he arrived at work on time — в итоге он пришёл вовремя.')
    k.apply(units, None, (
        'Выражения делают речь связной. At first — сначала, in fact — на самом деле, to be honest '
        '— честно говоря, as usual — как обычно, by mistake — по ошибке, for a while — какое-то время, in the end — в '
        'конце концов, up to you — решать вам. После looking forward to идёт существительное или форма с -ing. Для '
        'русскоязычных: не говорите looking forward to see, нужно seeing.'
        '\n\nTo be honest, I am tired. — Честно говоря, я устал.\n'
        'I am looking forward to the weekend. — Я жду выходных.'), DESCRIPTORS, None)


def extend_a2_everyday_phrasal(units):
    k = Kit('a2.everyday-phrasal', 1)
    k.lex('look after', 'присматривать за, заботиться о', 'phrasal',
          'Can you ___ my cat this weekend? (Можете присмотреть за моей кошкой на выходных? Два слова с look.)',
          'She has to ___ her little brother after school. (Ей нужно присматривать за младшим братом после школы. Два слова с look.)',
          'Look after — присматривать, заботиться. Объект идёт сразу после after: look after my cat.')
    k.lex('carry on', 'продолжать', 'phrasal',
          'Please ___ with your work. I will wait. (Пожалуйста, продолжайте работу. Я подожду. Два слова с carry.)',
          'If the road is clear, we can ___ driving. (Если дорога свободна, можно ехать дальше. Два слова с carry.)',
          'Carry on — продолжать начатое. Звучит разговорнее, чем continue.')
    k.lex('give up', 'сдаваться, бросать', 'phrasal',
          'Don’t ___. Try one more time! (Не сдавайтесь. Попробуйте ещё раз! Два слова с give.)',
          'I want to ___ sugar in my tea. (Я хочу отказаться от сахара в чае. Два слова с give.)',
          'Give up — сдаться или бросить привычку. Give up sugar — отказаться от сахара.')
    k.lex('throw away', 'выбросить', 'phrasal',
          'Please don’t ___ the box. We need it. (Пожалуйста, не выбрасывайте коробку. Она нам нужна. Два слова с throw.)',
          'I will ___ these old shoes. (Я выброшу эти старые туфли. Два слова с throw.)',
          'Throw away — выбросить. С местоимением: throw it away.')
    k.lex('hand in', 'сдать', 'phrasal',
          'You must ___ the form by Friday. (Вы должны сдать форму до пятницы. Два слова с hand.)',
          'Please ___ your keys at the desk when you leave. (Пожалуйста, сдайте ключи на стойке при выезде. Два слова с hand.)',
          'Hand in — сдать работу, форму, ключи. Hand — вручить, in — внутрь.')
    k.lex('show up', 'прийти, появиться', 'phrasal',
          'The doctor did not ___ for the meeting. (Врач не явился на встречу. Два слова с show.)',
          'I hope everyone will ___ on time. (Надеюсь, все придут вовремя. Два слова с show.)',
          'Show up — прийти на встречу, появиться. Разговорный вариант слова arrive.')
    k.lex('put away', 'убрать на место', 'phrasal',
          'Please ___ your toys. (Пожалуйста, уберите свои игрушки. Два слова с put.)',
          'Can you ___ the plates in the cupboard? (Можешь убрать тарелки в шкаф? Два слова с put.)',
          'Put away — убрать вещь на её место. С местоимением: put them away.')
    k.lex('sort out', 'разобраться, упорядочить', 'phrasal',
          'I need to ___ my papers. (Мне нужно разобрать свои бумаги. Два слова с sort.)',
          'Don’t worry. We will ___ the problem. (Не волнуйтесь. Мы разберёмся с проблемой. Два слова с sort.)',
          'Sort out — разобрать, упорядочить или решить проблему.')
    k.lex('fill up', 'наполнить, заправить', 'phrasal',
          'Let’s ___ the car before the trip. (Давайте заправим машину перед поездкой. Два слова с fill.)',
          'Please ___ the bottle with water. (Пожалуйста, наполните бутылку водой. Два слова с fill.)',
          'Fill up — наполнить до краёв. Не путайте с fill in — заполнить форму.')

    k.choice('Please ___ your homework on Monday.', 'hand in', ['look after', 'throw away', 'fill up'],
             'Домашнюю работу нужно отдать преподавателю.', 'Hand in — сдать работу. Look after — присматривать за кем-то.')
    k.choice('Please ___ the old newspapers. We do not need them.', 'throw away', ['look after', 'carry on', 'hand in'],
             'Газеты больше не нужны.', 'Throw away — выбросить ненужную вещь.')
    k.fix('Please look after of my cat. Исправьте фразу.', ['Please look after my cat'],
          'После look after предлог не нужен.', 'Please look after my cat. Объект идёт сразу после look after.')
    k.translate('Пожалуйста, продолжайте работу. Начните с Please.',
                ['Please carry on with your work', 'Please carry on working'], 'Нужны carry on и work.',
                'Please carry on with your work. Carry on — продолжать.')
    k.assemble('Скажите: «Нам нужно разобраться с этой проблемой.»', ['We need to sort out this problem.'],
               'Начните с We need to.', 'We need to sort out this problem. Sort out — разобраться.')
    k.assemble('Попросите: «Пожалуйста, уберите тарелки.»', ['Please put away the plates.'], 'Начните с Please.',
               'Please put away the plates. Put away — убрать на место.')
    k.read('Tom must hand in his form by Friday. He filled it in on Monday, but he threw it away by mistake. Now he '
           'must fill it in again.', 'When must Tom hand in the form? Write one word.', ['Friday'],
           'Найдите слова by Friday.', 'Tom must hand in the form by Friday — Том должен сдать форму до пятницы.')
    k.apply(units, None, (
        'Фразовый глагол — это глагол с частицей, и значение часто нельзя угадать по частям. Look after — '
        'присматривать, carry on — продолжать, give up — сдаваться или бросать, sort out — разобраться, fill up — '
        'наполнить. Hand in — сдать, show up — прийти, throw away — выбросить, put away — убрать. Если после глагола '
        'стоит местоимение, оно идёт внутрь: throw it away, put them away. Для русскоязычных: look after — без of.'
        '\n\nPlease hand in the form on Friday. — Пожалуйста, сдайте форму в пятницу.\n'
        'I will throw it away. — Я это выброшу.'), DESCRIPTORS, None)
