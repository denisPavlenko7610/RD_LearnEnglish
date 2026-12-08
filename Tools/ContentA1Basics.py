from UnitKit import Kit

MONEY_DESCRIPTORS = (
    'a1.interaction.transactions',
    'a1.listening.short-statements',
    'a1.reading.orientation',
    'a1.writing.messages',
    'a1.mediation.relay',
    'a1.vocabulary.range',
)

PEOPLE_DESCRIPTORS = (
    'a1.interaction.conversation',
    'a1.production.self-description',
    'a1.listening.short-statements',
    'a1.reading.messages',
    'a1.writing.messages',
    'a1.vocabulary.range',
)

INFO_DESCRIPTORS = (
    'a1.interaction.information',
    'a1.listening.short-statements',
    'a1.reading.orientation',
    'a1.writing.messages',
    'a1.mediation.relay',
    'a1.vocabulary.range',
)


def build_numbers_money(units):
    k = Kit('a1.numbers-money', 1)
    k.lex('number', 'число, номер', 'words',
          'What is your house ___? (Какой номер у вашего дома? Начните с n.)',
          'Write a ___ from one to ten. (Напишите число от одного до десяти. Начните с n.)',
          'Number — число, номер.')
    k.lex('price', 'цена', 'words',
          'What is the ___ of this shirt? (Какова цена этой рубашки? Начните с p.)',
          'The ___ is on the label. (Цена указана на этикетке. Начните с p.)',
          'Price — цена, которую назначил продавец.')
    k.lex('pound', 'фунт', 'words',
          'The ticket is one ___ fifty. (Билет стоит один фунт пятьдесят. Начните с p.)',
          'I have a ten-___ note. (У меня десятифунтовая банкнота. Начните с p.)',
          'Pound — фунт, денежная единица Великобритании. После числа больше одного: two pounds.')
    k.lex('money', 'деньги', 'words',
          'I do not have much ___. (У меня мало денег. Начните с m.)',
          'How much ___ do you need? (Сколько денег вам нужно? Начните с m.)',
          'Money — деньги. Слово несчитаемое: some money, а не a money.')
    k.lex('cash', 'наличные деньги', 'words',
          'Can I pay in ___? (Можно заплатить наличными? Начните с c.)',
          'I have no ___, only a card. (У меня нет наличных, только карта. Начните с c.)',
          'Cash — наличные деньги. Pay in cash — платить наличными.')
    k.lex('card', 'банковская карта', 'words',
          'Can I pay by ___? (Можно заплатить картой? Начните с c.)',
          'My ___ does not work. (Моя карта не работает. Начните с c.)',
          'Card — банковская карта. Pay by card — платить картой.')
    k.lex('total', 'итоговая сумма', 'words',
          'The ___ is nine pounds. (Итого девять фунтов. Начните с t.)',
          'What is the ___? (Какая общая сумма? Начните с t.)',
          'Total — итоговая сумма.')
    k.lex('hundred', 'сто', 'words',
          'It costs a ___ pounds. (Это стоит сто фунтов. Начните с h.)',
          'There are a ___ people here. (Здесь сто человек. Начните с h.)',
          'Hundred — сто. Можно сказать a hundred или one hundred.')
    k.lex('free', 'бесплатный', 'words',
          'The museum is ___ on Sundays. (По воскресеньям музей бесплатный. Начните с f.)',
          'Is the water ___? (Вода бесплатная? Начните с f.)',
          'Free — бесплатный. Это слово означает и «свободный».')
    k.lex('half', 'половина', 'words',
          'A ___ kilo of apples, please. (Полкило яблок, пожалуйста. Начните с h.)',
          'I have ___ an hour. (У меня полчаса. Начните с h.)',
          'Half — половина. Half a kilo — полкило.')
    k.lex('how many', 'сколько (считаемых)', 'expressions',
          '___ apples do you want? (Сколько яблок вы хотите? Два слова. Начните с h.)',
          '___ people are there? (Сколько там людей? Два слова. Начните с h.)',
          'How many — сколько считаемых предметов. How much — сколько несчитаемого и о цене.')
    k.lex('twenty', 'двадцать', 'words',
          'I am ___ years old. (Мне двадцать лет. Начните с t.)',
          'The bus costs ___ pounds. (Автобус стоит двадцать фунтов. Начните с t.)',
          'Twenty — двадцать. Двадцать один — twenty-one, через дефис.')

    k.choice('The ticket costs £3.50. It is three ___ fifty.', 'pounds', ['pound', 'pennies', 'money'],
             'После числа больше одного нужно множественное число.',
             'Three pounds fifty — три фунта пятьдесят. После three нужно pounds.')
    k.choice('How ___ is the ticket?', 'much', ['many', 'long', 'old'], 'Спрашиваем о цене.',
             'How much is the ticket? — вопрос о цене.')
    k.cloze('Twenty plus five is twenty-___. (20 + 5 = 25.)', ['five'], 'Прибавьте пять.',
            'Twenty-five — двадцать пять. Числа от 21 до 99 пишутся через дефис.',
            review=('Thirty plus four is thirty-___. (30 + 4 = 34.)',
                    'Thirty-four — тридцать четыре. Числа от 21 до 99 пишутся через дефис.'))
    k.cloze('Can I pay ___ card? (Можно заплатить картой?)', ['by'], 'Нужен предлог способа оплаты.',
            'Pay by card — платить картой. Pay in cash — платить наличными.',
            review=('I always pay ___ card. (Я всегда плачу картой.)',
                    'Pay by card — платить картой. Pay in cash — платить наличными.'))
    k.assemble('Спросите: «Сколько это стоит?»', ['How much is it?'], 'Начните с How much.',
               'How much is it? — вопрос о цене.')
    k.assemble('Спросите: «Можно заплатить картой?»', ['Can I pay by card?'], 'Начните с Can I.',
               'Can I pay by card? Pay by card — заплатить картой.')
    k.assemble('Скажите: «Это стоит двадцать фунтов.»', ['It costs twenty pounds.', 'It is twenty pounds.'],
               'Начните с It.', 'It costs twenty pounds. Costs — стоит.')
    k.fix('It is two pound. Исправьте фразу.', ['It is two pounds'], 'После two нужно множественное число.',
          'It is two pounds. После числа больше одного к pound добавляется -s.')
    k.fix('How many is the ticket? Исправьте слово.', ['How much is the ticket'], 'Спрашиваем о цене.',
          'How much is the ticket? О цене спрашивают с how much.')
    k.translate('Сколько стоят эти яблоки? Начните с How much.', ['How much are these apples'],
                'Apples — несколько предметов, нужна форма are.', 'How much are these apples? Для нескольких предметов используется are.')
    k.translate('Я плачу наличными. Начните с I pay.', ['I pay in cash'], 'Наличными — in cash.',
                'I pay in cash. Платить наличными — pay in cash.')
    k.write('Кассир спрашивает: “Cash or card?” Ответьте: «Картой, пожалуйста.»',
            ['Card, please', 'By card, please', 'Card please', 'By card please'], 'Назовите способ оплаты и добавьте please.',
            'Card, please. Вежливый короткий ответ с please.',
            review=('Официант спрашивает: “How would you like to pay?” Ответьте: «Картой, пожалуйста.» Напишите: ___',
                    'Card, please. Вежливый короткий ответ с please.'))
    k.write('Скажите цену: «Это стоит пять фунтов.» Начните с It is.', ['It is five pounds', 'It is £5'],
            'Нужно слово pounds.', 'It is five pounds. После five нужно pounds.')
    k.relay('Турист не видит чек. На чеке: Total £12\n\nСкажите ему по-английски, сколько нужно заплатить. '
            'Начните с The total is.', ['The total is twelve pounds', 'The total is £12', 'The total is 12 pounds'],
            'Возьмите сумму с чека.', 'The total is twelve pounds. Total — итоговая сумма.')
    k.read('Price list\nTea £2\nCake £3\nSoup £4', 'How much are tea and cake together? Write the number in digits.',
           ['5', '£5'], 'Сложите цены чая и пирога.', 'Tea — £2, cake — £3. Вместе £5.')
    k.read('Notice: The museum is free on Sundays. On other days a ticket is eight pounds.',
           'How much is a ticket on Monday? Write the number in digits.', ['8', '£8'], 'Найдите слова on other days.',
           'On other days a ticket is eight pounds — в остальные дни билет стоит 8 фунтов.')
    k.read('Receipt: 2 coffees at £3 each. Total: £6', 'How much is one coffee? Write the number in digits.', ['3', '£3'],
           'Найдите слова at … each.', 'Coffees at £3 each — каждый кофе стоит 3 фунта.')
    k.listen('That is thirty pounds, please.', 'Кассир называет сумму. Сколько фунтов? Напишите цифрами.', ['30', 'thirty'],
             'Число названо перед словом pounds.', 'Кассир говорит: thirty pounds. Нужно заплатить 30 фунтов.')
    k.dialogue(['You: How much is the ticket?', 'Clerk: It is twelve pounds.', 'You: Can I pay by card?',
                'Clerk: Yes, of course.'],
               'Сколько стоит билет? Напишите цифрами.', ['12', 'twelve'], 'Цена названа во второй реплике.',
               'Клерк говорит: twelve pounds. Билет стоит 12 фунтов.')
    k.dialogue(['Clerk: That is fifteen pounds fifty.', 'You: Sorry, how much?', 'Clerk: Fifteen fifty.'],
               'Сколько нужно заплатить? Напишите цифрами с точкой.', ['15.50', '15.5', '£15.50', '£15.5'],
               'Фунты и пенсы называют подряд: fifteen fifty.', 'Fifteen fifty — 15 фунтов 50 пенсов, то есть £15.50.')
    k.listen('It is nineteen pounds, please.', 'Кассир называет сумму. Сколько фунтов? Напишите цифрами.',
             ['19', 'nineteen'], 'Число названо перед словом pounds.', 'Кассир говорит: nineteen pounds. Это 19 фунтов.',
             transfer=True)
    k.read('Bus ticket: £2. Day ticket: £6. Week ticket: £20.', 'How much is a week ticket? Write the number in digits.',
           ['20', '£20'], 'Найдите слова Week ticket.', 'Week ticket: £20 — недельный билет стоит 20 фунтов.', transfer=True)
    k.write('Вы покупаете билет. Спросите цену: «Сколько стоит этот билет?» Начните с How much.',
            ['How much is this ticket', 'How much is the ticket'], 'Ticket — один предмет, нужна форма is.',
            'How much is this ticket? — вопрос о цене.', transfer=True)
    k.dialogue(['You: Can I pay by card?', 'Shop assistant: Sorry, the machine is broken. Cash only.',
                'You: OK. How much is it?'],
               'Можно ли сегодня платить картой? Напишите yes или no.', ['no'],
               'Ассистент говорит: Cash only.', 'Cash only — только наличные. Платить картой нельзя.', transfer=True)
    k.create(units, 'A1', 'Числа, цены и деньги', 'Называть числа и цены, понимать сумму и расплатиться.', (
        'Числа до ста строятся просто: twenty-one, thirty-five, a hundred. Цену в фунтах читают так: £3.50 — three '
        'pounds fifty. How much is it? — «Сколько стоит?», How much are they? — о нескольких вещах. Pay by card и pay '
        'in cash — заплатить картой и наличными. Для русскоязычных: после числа больше одного нужно pounds, а '
        'числа от 21 до 99 пишутся через дефис.'
        '\n\nHow much is the ticket? — Сколько стоит билет?\nIt is three pounds fifty. — Три фунта пятьдесят.'),
        MONEY_DESCRIPTORS, 'How much is it? Three pounds fifty.')


def build_family_people(units):
    k = Kit('a1.family-people', 1)
    k.lex('mother', 'мать, мама', 'words',
          'My ___ is a teacher. (Моя мама — учительница. Начните с m.)',
          'I call my ___ every Sunday. (Я звоню маме каждое воскресенье. Начните с m.)',
          'Mother — мать. В разговоре чаще mum (британский английский) или mom (американский).',
          answers=['mother', 'mum', 'mom'])
    k.lex('father', 'отец, папа', 'words',
          'My ___ works in a bank. (Мой папа работает в банке. Начните с f.)',
          'Her ___ is sixty. (Её отцу шестьдесят. Начните с f.)',
          'Father — отец. В разговоре часто dad.', answers=['father', 'dad'])
    k.lex('parents', 'родители', 'words',
          'My ___ live in Spain. (Мои родители живут в Испании. Начните с p.)',
          'Do you live with your ___? (Вы живёте с родителями? Начните с p.)',
          'Parents — родители, мать и отец. Слово всегда во множественном числе.')
    k.lex('brother', 'брат', 'words',
          'I have one ___. (У меня один брат. Начните с b.)',
          'Is that your ___? He looks like you. (Это ваш брат? Он на вас похож. Начните с b.)',
          'Brother — брат. Множественное число: brothers.')
    k.lex('sister', 'сестра', 'words',
          'My ___ is a nurse. (Моя сестра — медсестра. Начните с s.)',
          'Do you have a ___? (У вас есть сестра? Начните с s.)',
          'Sister — сестра. Множественное число: sisters.')
    k.lex('son', 'сын', 'words',
          'They have a ___ and a daughter. (У них сын и дочь. Начните с s.)',
          'Her ___ is five years old. (Её сыну пять лет. Начните с s.)',
          'Son — сын. Дочь называется daughter.')
    k.lex('daughter', 'дочь', 'words',
          'My ___ goes to school. (Моя дочь ходит в школу. Начните с d.)',
          'They have one ___. (У них одна дочь. Начните с d.)',
          'Daughter — дочь. Сын называется son.')
    k.lex('wife', 'жена', 'words',
          'My ___ works at a hospital. (Моя жена работает в больнице. Начните с w.)',
          'Is this your ___? (Это ваша жена? Начните с w.)',
          'Wife — жена. Множественное число: wives.')
    k.lex('husband', 'муж', 'words',
          'Her ___ is a driver. (Её муж — водитель. Начните с h.)',
          'My ___ cooks dinner. (Мой муж готовит ужин. Начните с h.)',
          'Husband — муж.')
    k.lex('children', 'дети', 'words',
          'They have two ___. (У них двое детей. Начните с c.)',
          'The ___ are at school. (Дети в школе. Начните с c.)',
          'Children — дети. Это множественное число от child — ребёнок.')
    k.lex('years old', 'лет (о возрасте)', 'expressions',
          'She is ten ___. (Ей десять лет. Два слова. Начните с y.)',
          'How old are you? — I am thirty ___. (Мне тридцать лет. Два слова. Начните с y.)',
          'Years old — лет: I am thirty years old. Можно сказать и просто I am thirty.')
    k.lex('tall', 'высокий', 'words',
          'My brother is very ___. (Мой брат очень высокий. Начните с t.)',
          'She is ___ and has long hair. (Она высокая, у неё длинные волосы. Начните с t.)',
          'Tall — высокий (о человеке).')

    k.choice('This is my sister. ___ is thirty.', 'She', ['He', 'It', 'They'], 'Sister — женщина.',
             'She is thirty. Для женщины используется she.')
    k.choice('My parents ___ in Spain.', 'live', ['lives', 'living', 'is live'], 'Parents — несколько человек.',
             'My parents live in Spain. С they и parents глагол без -s.')
    k.cloze('How ___ are you? (Сколько вам лет?)', ['old'], 'Это вопрос о возрасте.',
            'How old are you? — Сколько вам лет?',
            review=('How ___ is your brother? (Сколько лет вашему брату?)', 'How old is your brother? — Сколько лет вашему брату?'))
    k.cloze('She ___ two children. (У неё двое детей.)', ['has'], 'Подлежащее she.',
            'She has two children. С she используется has.',
            review=('He ___ a daughter. (У него есть дочь.)', 'He has a daughter. С he используется has.'))
    k.assemble('Спросите: «Сколько вам лет?»', ['How old are you?'], 'Начните с How old.',
               'How old are you? — вопрос о возрасте.')
    k.assemble('Скажите: «Это моя сестра.»', ['This is my sister.'], 'Начните с This is.',
               'This is my sister. This is вводит человека.')
    k.assemble('Скажите: «У меня два брата.»', ['I have two brothers.'], 'Brother во множественном числе — brothers.',
               'I have two brothers. После two слово получает -s.')
    k.fix('I have thirty years. Исправьте фразу.', ['I am thirty years old', 'I am thirty'],
          'Возраст называют с be.', 'I am thirty years old. Возраст называют с be, а не с have.')
    k.fix('She have two children. Исправьте глагол.', ['She has two children'], 'Подлежащее she.',
          'She has two children. С she используется has.')
    k.translate('Моему брату тридцать лет. Начните с My brother.',
                ['My brother is thirty', 'My brother is thirty years old'], 'Возраст называют с be.',
                'My brother is thirty. Возраст называют с be.')
    k.translate('У меня есть сестра. Начните с I have.', ['I have a sister'], 'Перед sister нужен артикль.',
                'I have a sister. Перед одним человеком нужен артикль a.')
    k.write('Друг спрашивает: “Do you have a brother?” Ответьте: «Да, у меня один брат.» Начните с Yes.',
            ['Yes, I have one brother', 'Yes, I have a brother'], 'Нужен глагол have.',
            'Yes, I have one brother. Один брат — one brother или a brother.')
    k.write('Скажите одним предложением: «Моему отцу шестьдесят.» Начните с My father.',
            ['My father is sixty', 'My father is sixty years old'], 'Возраст называют с be.',
            'My father is sixty. Возраст называют с be.',
            review=('Врач спрашивает возраст вашего отца. Ответьте: «Моему отцу шестьдесят.» Напишите: ___',
                    'My father is sixty. Возраст называют с be.'))
    k.relay('Гость не видит анкету. В анкете: Name: Anna Cole, age: 32\n\n'
            'Скажите ему по-английски, сколько лет Anna. Начните с Anna is.',
            ['Anna is thirty-two', 'Anna is 32', 'Anna is thirty-two years old', 'Anna is 32 years old'],
            'Возьмите возраст из анкеты.', 'Anna is thirty-two. Возраст называют с be.')
    k.read('Hi! I am Ben. I have a brother and a sister. My brother is twenty and my sister is seventeen.',
           'How old is Ben’s sister? Write the number in digits.', ['17'], 'Найдите слово sister.',
           'My sister is seventeen — сестре семнадцать лет.')
    k.read('This is my family. My mother is a nurse. My father is a driver. My sister is a student.',
           'What is the father’s job? Write one word.', ['driver', 'a driver'], 'Найдите слова My father.',
           'My father is a driver — отец водитель.')
    k.read('Photo note: The tall man is my husband. The girl is our daughter. She is six.',
           'How old is the daughter? Write the number in digits.', ['6'], 'Найдите слово daughter.',
           'The girl is our daughter. She is six — дочери шесть лет.')
    k.listen('I have two children, a son and a daughter.',
             'Говорящий рассказывает о семье. Сколько у него детей? Напишите цифрой.', ['2', 'two'],
             'Число названо перед словом children.', 'Говорящий: two children. У него двое детей.')
    k.dialogue(['Anna: Do you have any brothers or sisters?', 'You: I have one sister.', 'Anna: How old is she?',
                'You: She is twenty-five.'],
               'Сколько лет сестре? Напишите цифрами.', ['25', 'twenty-five'], 'Возраст назван в последней реплике.',
               'Вы говорите: She is twenty-five. Сестре 25 лет.')
    k.dialogue(['Tom: Is this your mother?', 'Kate: No, it is my aunt. My mother is in the garden.', 'Tom: Nice.'],
               'Кто на фото? Напишите одно слово.', ['aunt', 'an aunt', 'her aunt'], 'Кейт отвечает No, it is my.',
               'Kate говорит: it is my aunt. На фото её тётя.')
    k.listen('My father is sixty and my mother is fifty-eight.',
             'Говорящий называет возраст матери. Сколько ей лет? Напишите цифрами.', ['58', 'fifty-eight', 'fifty eight'],
             'Возраст матери назван после слов my mother is.', 'Говорящий: my mother is fifty-eight. Матери 58 лет.',
             transfer=True)
    k.read('Family list\nMother: Maria, 45\nFather: Tom, 47\nSon: Max, 12', 'How old is Max? Write the number in digits.',
           ['12'], 'Найдите строку Son.', 'Son: Max, 12 — сыну Максу 12 лет.', transfer=True)
    k.write('Новая коллега спрашивает: “Do you have children?” Ответьте: «Да, у меня двое детей.» Начните с Yes.',
            ['Yes, I have two children', 'Yes I have two children'], 'Нужен глагол have.',
            'Yes, I have two children. Два ребёнка — two children.', transfer=True)
    k.dialogue(['You: Is that your son?', 'Colleague: Yes, he is nine. And that is my daughter. She is five.',
                'You: They are nice.'],
               'Сколько лет дочери? Напишите цифрой.', ['5', 'five'], 'Возраст дочери назван после слов my daughter.',
               'Коллега говорит: my daughter. She is five. Дочери пять лет.', transfer=True)
    k.create(units, 'A1', 'Семья и люди', 'Рассказать о семье и близких, назвать возраст и описать человека.', (
        'Члены семьи: mother, father, sister, brother, wife, husband, son, daughter; родители — parents, дети — '
        'children. Возраст называют с be: I am thirty, She is ten years old. Описание человека: tall — высокий. '
        'Для русскоязычных: возраст называют с be, а не с have — I am thirty, а не «I have thirty».'
        '\n\nThis is my sister. She is thirty. — Это моя сестра. Ей тридцать.\nHe has two children. — У него двое детей.'),
        PEOPLE_DESCRIPTORS, 'This is my sister. She is thirty.')


def build_weather_clothes(units):
    k = Kit('a1.weather-clothes', 1)
    k.lex('weather', 'погода', 'words',
          'What is the ___ like today? (Какая сегодня погода? Начните с w.)',
          'The ___ is nice at the weekend. (В выходные хорошая погода. Начните с w.)',
          'Weather — погода. What is the weather like? — Какая погода?')
    k.lex('sunny', 'солнечный', 'words',
          'It is ___ today. Let’s go to the park. (Сегодня солнечно. Пойдёмте в парк. Начните с s.)',
          'A ___ day is good for a walk. (Солнечный день хорош для прогулки. Начните с s.)',
          'Sunny — солнечный. It is sunny — солнечно.')
    k.lex('rainy', 'дождливый', 'words',
          'It is ___ today. Take an umbrella. (Сегодня дождливо. Возьмите зонт. Начните с r.)',
          'A ___ day is good for a film. (Дождливый день хорош для фильма. Начните с r.)',
          'Rainy — дождливый. It is rainy — дождливо.')
    k.lex('windy', 'ветреный', 'words',
          'It is very ___ today. (Сегодня очень ветрено. Начните с w.)',
          'A ___ day is cold. (Ветреный день холодный. Начните с w.)',
          'Windy — ветреный. It is windy — ветрено.')
    k.lex('cold', 'холодный, холодно', 'words',
          'It is very ___ in winter. (Зимой очень холодно. Начните с c.)',
          'My hands are ___. (У меня холодные руки. Начните с c.)',
          'Cold — холодный, холодно. Противоположное слово: hot.')
    k.lex('hot', 'жаркий, горячий', 'words',
          'It is ___ in the summer. (Летом жарко. Начните с h.)',
          'The coffee is too ___. (Кофе слишком горячий. Начните с h.)',
          'Hot — жаркий, горячий. Противоположное слово: cold.')
    k.lex('coat', 'пальто', 'words',
          'It is cold. Put on your ___. (Холодно. Наденьте пальто. Начните с c.)',
          'She has a long black ___. (У неё длинное чёрное пальто. Начните с c.)',
          'Coat — пальто, верхняя одежда.')
    k.lex('umbrella', 'зонт', 'words',
          'Take an ___, it is rainy. (Возьмите зонт, дождливо. Начните с u.)',
          'I have my ___ in my bag. (У меня в сумке зонт. Начните с u.)',
          'Umbrella — зонт. Перед гласным звуком нужен an: an umbrella.')
    k.lex('red', 'красный', 'words',
          'The bus is ___. (Автобус красный. Начните с r.)',
          'She has a ___ coat. (У неё красное пальто. Начните с r.)',
          'Red — красный. Цвет стоит перед существительным: a red coat.')
    k.lex('green', 'зелёный', 'words',
          'The park is ___ in summer. (Летом парк зелёный. Начните с g.)',
          'I like the ___ jacket. (Мне нравится зелёная куртка. Начните с g.)',
          'Green — зелёный.')
    k.lex('black', 'чёрный', 'words',
          'He has a ___ bag. (У него чёрная сумка. Начните с b.)',
          'My shoes are ___. (Мои туфли чёрные. Начните с b.)',
          'Black — чёрный.')
    k.lex('white', 'белый', 'words',
          'The wall is ___. (Стена белая. Начните с w.)',
          'My new shirt is ___. (Моя новая рубашка белая. Начните с w.)',
          'White — белый.')

    k.choice('___ is cold today.', 'It', ['He', 'She', 'They'], 'Погоду описывают с it.',
             'It is cold today. Для погоды используется подлежащее it.')
    k.choice('I ___ a warm coat in winter.', 'wear', ['wears', 'wearing', 'to wear'], 'Подлежащее I.',
             'I wear a warm coat. С I глагол стоит без -s.')
    k.cloze('What is the weather ___ today? (Какая сегодня погода?)', ['like'], 'Это вопрос о погоде.',
            'What is the weather like? — Какая погода?',
            review=('What is the weather ___ in London? (Какая погода в Лондоне?)',
                    'What is the weather like in London? — Какая погода в Лондоне?'))
    k.cloze('Is it sunny? — Yes, it ___.', ['is'], 'Краткий ответ повторяет be.',
            'Yes, it is. В кратком ответе повторяется is.',
            review=('Is it cold? — Yes, it ___.', 'Yes, it is. В кратком ответе повторяется is.'))
    k.assemble('Спросите: «Какая сегодня погода?»', ['What is the weather like today?'], 'Начните с What is.',
               'What is the weather like today? — вопрос о погоде.')
    k.assemble('Скажите: «Сегодня холодно.»', ['It is cold today.'], 'Начните с It.',
               'It is cold today. Для погоды нужно подлежащее it.')
    k.assemble('Скажите: «У меня красное пальто.»', ['I have a red coat.'], 'Цвет стоит перед существительным.',
               'I have a red coat. Цвет стоит перед существительным.')
    k.fix('Is cold today. Добавьте подлежащее.', ['It is cold today'], 'Нужно подлежащее it.',
          'It is cold today. По-английски в предложении нужно подлежащее it.')
    k.fix('I have a coat red. Исправьте порядок слов.', ['I have a red coat'], 'Цвет стоит перед существительным.',
          'I have a red coat. Цвет стоит перед существительным.')
    k.translate('Сегодня солнечно. Начните с It.', ['It is sunny today', 'It is sunny'], 'Нужно подлежащее it.',
                'It is sunny today. Для погоды используется it.')
    k.translate('Мне нужен зонт. Начните с I need.', ['I need an umbrella'], 'Перед umbrella нужен an.',
                'I need an umbrella. An стоит перед гласным звуком.')
    k.write('Друг спрашивает: “What is the weather like?” Ответьте: «Холодно и ветрено.» Начните с It is.',
            ['It is cold and windy'], 'Две характеристики соединяются словом and.',
            'It is cold and windy. And соединяет две характеристики.',
            review=('Коллега спрашивает: “How is the weather?” Ответьте: «Холодно и ветрено.» Напишите: ___',
                    'It is cold and windy. And соединяет две характеристики.'))
    k.write('Скажите, что вы носите: «Зимой я ношу тёплое пальто.» Начните с In winter.',
            ['In winter I wear a warm coat', 'In winter, I wear a warm coat'], 'Нужен глагол wear.',
            'In winter I wear a warm coat. Wear — носить.')
    k.relay('Турист не видит прогноз. В прогнозе: Tomorrow — rainy, 12°C\n\n'
            'Скажите ему по-английски, какая завтра погода. Начните с Tomorrow it is.', ['Tomorrow it is rainy'],
            'Возьмите погоду из прогноза.', 'Tomorrow it is rainy. Для погоды используется it.')
    k.read('Weather: Monday — sunny. Tuesday — rainy. Wednesday — windy. Thursday — cold.',
           'What is the weather on Tuesday? Write one word.', ['rainy'], 'Найдите слово Tuesday.',
           'Tuesday — rainy. Во вторник дождливо.')
    k.read('Hi Ana, it is hot here, 30 degrees. I wear a hat and a white shirt. Ben',
           'What colour is Ben’s shirt? Write one word.', ['white'], 'Найдите слово shirt.',
           'I wear a white shirt — рубашка белая.')
    k.read('Note: It is cold tomorrow. Please wear a warm coat and bring an umbrella.',
           'What should you bring? Write one word.', ['umbrella', 'an umbrella'], 'Найдите слово bring.',
           'Bring an umbrella — возьмите зонт.')
    k.listen('It is sunny and warm today.', 'Диктор описывает погоду. Какая погода? Напишите три слова.',
             ['sunny and warm', 'warm and sunny'], 'Две характеристики соединены словом and.',
             'Диктор говорит: sunny and warm. Солнечно и тепло.')
    k.dialogue(['Anna: What is the weather like?', 'Tom: It is windy and cold.', 'Anna: Then I will wear my coat.'],
               'Что наденет Анна? Напишите одно слово.', ['coat', 'her coat', 'a coat', 'my coat'],
               'Ответ Анны в последней реплике.', 'Анна говорит: I will wear my coat. Она наденет пальто.')
    k.dialogue(['Kate: Is it sunny today?', 'You: No, it is cloudy. But it is warm.', 'Kate: Good. I will take my jacket.'],
               'Какая сегодня погода по ответу героя? Напишите одно слово.', ['cloudy'],
               'Герой отвечает на вопрос Is it sunny? словами No, it is.', 'Герой говорит: it is cloudy. Сегодня облачно.')
    k.listen('It is rainy and windy in the evening.',
             'Диктор описывает погоду вечером. Какая она? Напишите три слова с and.', ['rainy and windy', 'windy and rainy'],
             'Две характеристики соединены словом and.', 'Диктор говорит: rainy and windy. Дождливо и ветрено.',
             transfer=True)
    k.read('Weekend weather: Saturday — hot and sunny. Sunday — cold and rainy.',
           'What is the weather on Sunday? Write three words.', ['cold and rainy', 'rainy and cold'],
           'Найдите слово Sunday.', 'Sunday — cold and rainy. В воскресенье холодно и дождливо.', transfer=True)
    k.write('Подруга спрашивает: “What colour is your bag?” Ответьте: «Моя сумка чёрная.» Начните с My bag.',
            ['My bag is black'], 'Нужны be и цвет.', 'My bag is black. Цвет называют после be.', transfer=True)
    k.dialogue(['You: Do I need an umbrella?', 'Friend: Yes, it is rainy now.', 'You: OK, I will take my coat too.'],
               'Нужен ли зонт? Напишите yes или no.', ['yes'], 'Друг отвечает Yes.',
               'Друг говорит: Yes, it is rainy now. Зонт нужен.', transfer=True)
    k.create(units, 'A1', 'Погода, одежда и цвета', 'Описать погоду, выбрать одежду и назвать цвет.', (
        'О погоде говорят с it: It is sunny — «Солнечно», It is cold — «Холодно». What is the weather like? — «Какая '
        'погода?» Одежду носят: I wear a coat; цвет стоит перед существительным: a red coat. Для русскоязычных: '
        'в английском нужно подлежащее it — It is cold, а не «Is cold».'
        '\n\nIt is cold today. — Сегодня холодно.\nI wear a warm coat. — Я ношу тёплое пальто.'),
        INFO_DESCRIPTORS, 'It is cold today, so I wear a warm coat.')


def build_question_words(units):
    k = Kit('a1.question-words', 1)
    k.lex('what', 'что, какой', 'words',
          '___ is your name? (Как вас зовут? Начните с w.)',
          '___ do you want? (Что вы хотите? Начните с w.)',
          'What — что, какой.')
    k.lex('where', 'где, куда', 'words',
          '___ do you live? (Где вы живёте? Начните с w.)',
          '___ is the station? (Где вокзал? Начните с w.)',
          'Where — где, куда.')
    k.lex('who', 'кто', 'words',
          '___ is that man? (Кто этот мужчина? Начните с w.)',
          '___ is your teacher? (Кто ваш учитель? Начните с w.)',
          'Who — кто.')
    k.lex('when', 'когда', 'words',
          '___ is the meeting? (Когда встреча? Начните с w.)',
          '___ do you start work? (Когда вы начинаете работу? Начните с w.)',
          'When — когда.')
    k.lex('why', 'почему', 'words',
          '___ are you late? (Почему вы опоздали? Начните с w.)',
          '___ do you learn English? (Почему вы учите английский? Начните с w.)',
          'Why — почему. Ответ начинают с because.')
    k.lex('because', 'потому что', 'words',
          'I am tired ___ I work a lot. (Я устал, потому что много работаю. Начните с b.)',
          '‘Why are you late?’ ‘___ the bus is slow.’ (Потому что автобус медленный. Начните с b.)',
          'Because — потому что. Так отвечают на вопрос why.')
    k.lex('which', 'какой (из нескольких)', 'words',
          '___ bus goes to the station? (Какой автобус идёт до вокзала? Начните с w.)',
          '___ do you like, tea or coffee? (Что вы любите больше: чай или кофе? Начните с w.)',
          'Which — какой из нескольких, который.')
    k.lex('how', 'как, каким образом', 'words',
          '___ do you spell your name? (Как вы пишете своё имя? Начните с h.)',
          '___ do you go to work? By bus. (Как вы добираетесь на работу? На автобусе. Начните с h.)',
          'How — как, каким образом.')
    k.lex('how often', 'как часто', 'expressions',
          '___ do you go to the gym? (Как часто вы ходите в спортзал? Два слова. Начните с h.)',
          '___ does the bus come? (Как часто приходит автобус? Два слова. Начните с h.)',
          'How often — как часто. Ответ: every day, twice a week.')
    k.lex('what time', 'во сколько, который час', 'expressions',
          '___ does the shop open? (Во сколько открывается магазин? Два слова. Начните с w.)',
          '___ is it? (Который час? Два слова. Начните с w.)',
          'What time — во сколько, который час.')
    k.lex('how long', 'как долго', 'expressions',
          '___ is the journey? (Как долго длится поездка? Два слова. Начните с h.)',
          '___ does the lesson take? (Сколько длится урок? Два слова. Начните с h.)',
          'How long — как долго, сколько времени.')
    k.lex('whose', 'чей', 'words',
          '___ bag is this? (Чья это сумка? Начните с w.)',
          '___ phone is on the desk? (Чей телефон на столе? Начните с w.)',
          'Whose — чей. Не путайте с who’s — «кто это».')

    k.choice('___ do you live?', 'Where', ['Who', 'When', 'Why'], 'Нужно слово «где».',
             'Where do you live? Where — где.')
    k.choice('___ are you late? — Because the bus is slow.', 'Why', ['Where', 'Who', 'Which'],
             'Ответ начинается с because.', 'Why are you late? Why — почему, ответ начинают с because.')
    k.cloze('Where ___ you work? (Где вы работаете?)', ['do'], 'Нужен вспомогательный глагол.',
            'Where do you work? После вопросительного слова нужен do.',
            review=('What ___ you want? (Что вы хотите?)', 'What do you want? После вопросительного слова нужен do.'))
    k.cloze('Who ___ your teacher? (Кто ваш учитель?)', ['is'], 'Нужна форма be.',
            'Who is your teacher? С who и be глагол стоит в форме is.',
            review=('Who ___ your neighbour? (Кто ваш сосед?)', 'Who is your neighbour? С who и be глагол стоит в форме is.'))
    k.assemble('Спросите: «Где вы живёте?»', ['Where do you live?'], 'Начните с Where.',
               'Where do you live? После where нужен do.')
    k.assemble('Спросите: «Почему вы опоздали?»', ['Why are you late?'], 'Начните с Why.',
               'Why are you late? После why с be стоит are.')
    k.assemble('Спросите: «Кто ваш учитель?»', ['Who is your teacher?'], 'Начните с Who.',
               'Who is your teacher? После who с be стоит is.')
    k.fix('Where you live? Исправьте вопрос.', ['Where do you live'], 'Нужен вспомогательный глагол.',
          'Where do you live? В вопросе нужен do.')
    k.fix('What time opens the shop? Исправьте порядок слов.', ['What time does the shop open'],
          'В вопросе нужен does.', 'What time does the shop open? В вопросе нужен does, а open без -s.')
    k.translate('Когда у вас урок? Начните с When.',
                ['When is your lesson', 'When do you have a lesson', 'When do you have your lesson'],
                'Можно использовать be или have.', 'When is your lesson? Когда урок?')
    k.translate('Как часто вы ходите в спортзал? Начните с How often.', ['How often do you go to the gym'],
                'Нужен вспомогательный глагол do.', 'How often do you go to the gym? После how often нужен do.')
    k.write('Сосед спрашивает: “Where do you work?” Ответьте: «Я работаю в банке.» Начните с I work.',
            ['I work in a bank'], 'Перед bank нужен артикль.', 'I work in a bank. In a bank — в банке.')
    k.write('Объясните причину: «Я опоздал, потому что автобус медленный.» Начните с I am late.',
            ['I am late because the bus is slow'], 'Причину вводит слово because.',
            'I am late because the bus is slow. Because вводит причину.',
            review=('Менеджер спрашивает: “Why are you late?” Ответьте: «Я опоздал, потому что автобус медленный.» '
                    'Напишите полное предложение: ___',
                    'I am late because the bus is slow. Because вводит причину.'))
    k.relay('Турист не видит расписание. В расписании: Bus 5 — every 10 minutes\n\n'
            'Скажите ему по-английски, как часто ходит автобус 5. Начните с Bus 5 comes.',
            ['Bus 5 comes every ten minutes', 'Bus 5 comes every 10 minutes'], 'Возьмите интервал из расписания.',
            'Bus 5 comes every ten minutes. Every ten minutes — каждые десять минут.')
    k.read('Hi! I am Rita. I live in Leeds. I work in a school. I start at eight because the lesson is at nine.',
           'Where does Rita live? Write one word.', ['Leeds', 'in Leeds'], 'Найдите слова I live in.',
           'I live in Leeds — Рита живёт в Лидсе.')
    k.read('Form\nName: Omar\nAge: 28\nCity: Bristol\nJob: nurse', 'Where does Omar live? Write one word.', ['Bristol'],
           'Найдите строку City.', 'City: Bristol — Омар живёт в Бристоле.')
    k.read('Notice: Who? The new manager. When? Monday at ten. Where? Room 4.',
           'Where is the meeting? Write the room number in digits.', ['4', 'room 4'], 'Найдите слово Where.',
           'Where? Room 4 — встреча в комнате 4.')
    k.listen('Where is the station? It is next to the bank.',
             'Прохожий отвечает на вопрос «Где вокзал?». Что рядом с вокзалом? Напишите одно слово.', ['bank', 'the bank'],
             'Место названо после слов next to.', 'Прохожий говорит: next to the bank. Рядом банк.')
    k.dialogue(['Anna: Who is that?', 'Tom: That is my teacher.', 'Anna: What is her name?',
                'Tom: Her name is Mrs Green.'],
               'Как зовут учителя? Напишите два слова.', ['Mrs Green'], 'Имя названо в последней реплике.',
               'Том говорит: Her name is Mrs Green. Учителя зовут миссис Грин.')
    k.dialogue(['Kate: Why are you tired?', 'You: Because I work a lot.', 'Kate: How often do you work at night?',
                'You: Twice a week.'],
               'Как часто герой работает ночью? Напишите три слова.', ['twice a week'],
               'Ответ героя на вопрос How often.', 'Герой говорит: Twice a week. Он работает ночью два раза в неделю.')
    k.listen('When is the lesson? It is on Friday at six.',
             'Вопрос и ответ о занятии. Когда урок? Напишите день.', ['Friday', 'on Friday'],
             'День назван после слова on.', 'Говорящий: on Friday at six. Урок в пятницу.', transfer=True)
    k.read('Poster: Who? Anna and Tom. What? Concert. When? Saturday. Where? The park.',
           'Where is the concert? Write two words.', ['the park', 'in the park'], 'Найдите слово Where.',
           'Where? The park — концерт в парке.', transfer=True)
    k.write('Спросите коллегу: «Где ваш офис?» Начните с Where.', ['Where is your office'],
            'После where с be стоит is.', 'Where is your office? В вопросе с be глагол стоит после where.',
            transfer=True)
    k.dialogue(['You: Whose bag is this?', 'Colleague: It is Anna’s. She is in the meeting room.', 'You: Thanks.'],
               'Чья это сумка? Напишите имя.', ['Anna', 'Anna’s', "Anna's"], 'Коллега называет имя после слов It is.',
               'Коллега говорит: It is Anna’s. Сумка принадлежит Анне.', transfer=True)
    k.create(units, 'A1', 'Вопросительные слова',
             'Задавать простые вопросы с what, where, who, when, why и how и понимать ответ.', (
                 'What — что, where — где, who — кто, when — когда, why — почему, how — как. Вопросительное слово '
                 'стоит в начале: Where do you live? С be глагол идёт после него: Where is the bank? Why — вопрос, '
                 'because — ответ. Для русскоязычных: после вопросительного слова нужен do или does — Where do you '
                 'work?, а не «Where you work?».'
                 '\n\nWhere do you live? — Где вы живёте?\nWhy are you late? — Почему вы опоздали?'),
             INFO_DESCRIPTORS, 'Where do you live? I live in London.')
