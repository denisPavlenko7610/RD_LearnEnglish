from UnitKit import Kit

GOAL = 'Заказать еду и напиток, понять цену, заплатить и вежливо отказаться от лишнего.'

RULE = (
    'Can I have ...? — простая вежливая просьба. Порцию в кафе называют с артиклем: a coffee, a tea, a sandwich. '
    'Воду и сахар посчитать нельзя, поэтому some water, some sugar. Would you like …? — «Хотите …?». '
    'How much is …? — «Сколько стоит …?». Для русскоязычных: артикль нужен перед исчисляемым предметом, '
    'а несколько предметов получают -s или -es (two sandwiches).'
    '\n\nCan I have a coffee, please?\nI would like an apple.'
)

MODEL = 'Can I have a coffee and a sandwich, please?'

DESCRIPTORS = (
    'a1.interaction.transactions',
    'a1.reading.orientation',
    'a1.listening.short-statements',
    'a1.interaction.information',
    'a1.writing.messages',
    'a1.mediation.relay',
)


def extend_services(units):
    k = Kit('a1.services', 5)
    k.lex('menu', 'меню', 'words',
          'Can I see the ___, please? (Можно посмотреть меню? Начните с m.)',
          'The ___ has soup, salad and sandwiches. (В меню есть суп, салат и сэндвичи. Начните с m.)',
          'Menu — список блюд и напитков в кафе или ресторане.')
    k.lex('order', 'заказывать', 'words',
          'I am ready to ___. (Я готов сделать заказ. Начните с o.)',
          'We can ___ at the counter. (Мы можем сделать заказ у стойки. Начните с o.)',
          'Order — заказывать еду или напитки. Ready to order — готов сделать заказ.')
    k.lex('waiter', 'официант', 'words',
          'The ___ brings the menu. (Официант приносит меню. Начните с w.)',
          'Excuse me, ___! Can we pay? (Простите, официант! Можно расплатиться? Начните с w.)',
          'Waiter — официант. Женский вариант: waitress.')
    k.lex('sandwich', 'сэндвич', 'words',
          'I would like a cheese ___. (Я бы хотел сэндвич с сыром. Начните с s.)',
          'A ___ and a tea, please. (Сэндвич и чай, пожалуйста. Начните с s.)',
          'Sandwich — два ломтика хлеба с начинкой. Множественное число: sandwiches.')
    k.lex('salad', 'салат', 'words',
          'I will have a green ___. (Я возьму зелёный салат. Начните с s.)',
          'The ___ comes with bread. (Салат подаётся с хлебом. Начните с s.)',
          'Salad — блюдо из овощей. Один салат: a salad.')
    k.lex('juice', 'сок', 'words',
          'Can I have a glass of orange ___? (Можно стакан апельсинового сока? Начните с j.)',
          'I do not drink ___ in the evening. (Вечером я не пью сок. Начните с j.)',
          'Juice — сок. Слово несчитаемое: some juice, a glass of juice.')
    k.lex('sugar', 'сахар', 'words',
          'Would you like some ___ in your tea? (Хотите сахар в чай? Начните с s.)',
          'I do not take ___ in coffee. (Я не кладу сахар в кофе. Начните с s.)',
          'Sugar — сахар. Слово несчитаемое: some sugar.')
    k.lex('cheap', 'дешёвый, недорогой', 'words',
          'This café is ___. Lunch is only four pounds. (Это кафе недорогое. Обед стоит четыре фунта. Начните с c.)',
          'Tea is ___, but coffee costs more. (Чай дешёвый, а кофе стоит дороже. Начните с c.)',
          'Cheap — недорогой, дешёвый. Противоположное слово — expensive.')
    k.lex('expensive', 'дорогой', 'words',
          'This restaurant is ___. A salad costs fifteen pounds. (Этот ресторан дорогой. Салат стоит пятнадцать фунтов. Начните с e.)',
          'The coffee is nice, but it is ___. (Кофе вкусный, но дорогой. Начните с e.)',
          'Expensive — дорогой. Не путайте: cost — стоить, expensive — дорогой.')
    k.lex('how much', 'сколько стоит', 'expressions',
          '___ is the tea? (Сколько стоит чай? Два слова. Начните с h.)',
          '___ is a sandwich and a coffee? (Сколько стоят сэндвич и кофе? Два слова. Начните с h.)',
          'How much is …? — вопрос о цене. How much are …? — если предметов несколько.')
    k.lex('a cup of tea', 'чашка чая', 'expressions',
          'I would like ___, please. (Мне чашку чая. Четыре слова. Начните с a.)',
          'She drinks ___ every morning. (Каждое утро она пьёт чашку чая. Четыре слова. Начните с a.)',
          'A cup of tea — чашка чая. Tea несчитаемое, поэтому считают чашки: two cups of tea.')
    k.lex('a glass of water', 'стакан воды', 'expressions',
          'Can I have ___, please? (Можно стакан воды? Четыре слова. Начните с a.)',
          'He drinks ___ after running. (Он пьёт стакан воды после бега. Четыре слова. Начните с a.)',
          'A glass of water — стакан воды. Water несчитаемое, поэтому порцию называют через a glass of.')

    k.choice('I would like ___ water.', 'some', ['a', 'an', 'many'], 'Water нельзя посчитать на штуки.',
             'Some water — немного воды. Water несчитаемое, поэтому a и an не нужны.')
    k.choice('Can I have ___ sandwich, please?', 'a', ['an', 'two', 'much'],
             'Sandwich — один предмет, начинается с согласного звука.',
             'A sandwich — один сэндвич. Перед согласным звуком используется a.')
    k.choice('Would you like ___ sugar?', 'some', ['many', 'a', 'an'], 'Sugar нельзя посчитать на штуки.',
             'Would you like some sugar? Перед несчитаемым словом в предложении используется some.')
    k.cloze('How ___ is the tea? (Сколько стоит чай?)', ['much'], 'Вопрос о цене начинается с How.',
            'How much is the tea? — стандартный вопрос о цене.',
            review=('How ___ is a sandwich? (Сколько стоит сэндвич?)', 'How much is a sandwich? — вопрос о цене.'))
    k.cloze('Two ___, please. (Два сэндвича.)', ['sandwiches'], 'После ch во множественном числе добавляется -es.',
            'Sandwiches — множественное число от sandwich. После ch нужно -es.',
            review=('We would like three ___, please. (Нам три сэндвича.)',
                    'Sandwiches — множественное число от sandwich. После ch нужно -es.'))
    k.assemble('Скажите: «Можно мне чай, пожалуйста?»', ['Can I have a tea, please?'], 'Начните с Can I have.',
               'Can I have a tea, please? — вежливая просьба.')
    k.assemble('Спросите: «Сколько стоит чай?»', ['How much is the tea?'], 'Начните с How much.',
               'How much is the tea? — вопрос о цене.')
    k.fix('I would like a water. Исправьте слово перед water.', ['I would like some water'],
          'Water несчитаемое.', 'I would like some water. Перед несчитаемым словом ставится some, а не a.')
    k.fix('Can I have two coffee? Исправьте слово coffee.', ['Can I have two coffees'],
          'После two нужно множественное число.', 'Two coffees — два кофе. После числа существительное получает -s.')
    k.read('Menu:\nTea £2\nCoffee £3\nSandwich £4\nSalad £5',
           'How much are a coffee and a sandwich together? Write the number in digits.', ['7', '£7'],
           'Сложите цены кофе и сэндвича.', 'Coffee — £3, sandwich — £4. Вместе £7.')
    k.read('Notice: Today the soup is finished. Please choose a salad or a sandwich.',
           'Is there soup today? Write yes or no.', ['no'], 'Слово finished означает, что суп закончился.',
           'Soup is finished — супа нет. Ответ no.')
    k.listen('Two coffees, please. That is six pounds.',
             'Гость заказывает кофе. Сколько фунтов нужно заплатить? Напишите цифрой.', ['6', '£6', 'six'],
             'Цена названа после слов That is.', 'Говорящий: That is six pounds. Нужно заплатить 6 фунтов.')
    k.dialogue(['Waiter: Hello. What would you like?', 'Guest: A tea and a salad, please.',
                'Waiter: Anything else?', 'Guest: No, thank you.'],
               'Что гость заказал к чаю? Напишите одно слово.', ['salad'],
               'Гость называет второй предмет после and.', 'Гость говорит: A tea and a salad. Ко второму предмету — salad.')
    k.translate('Сколько стоит кофе? Начните с How much is the.', ['How much is the coffee'],
                'Вопрос о цене начинается с How much.', 'How much is the coffee? — Сколько стоит кофе?')
    k.translate('Мне, пожалуйста, сэндвич. Начните с Can I have a.',
                ['Can I have a sandwich, please', 'Can I have a sandwich please'],
                'Перед sandwich нужен артикль a.', 'Can I have a sandwich, please? — вежливая просьба.')
    k.write('Официант спрашивает: “Anything else?” Ответьте: «Нет, спасибо.»',
            ['No, thank you', 'No, thanks', 'No thank you', 'No thanks'], 'Короткий вежливый отказ.',
            'No, thank you. — вежливый отказ. No, thanks. — разговорный вариант.',
            review=('Кассир спрашивает: “Would you like anything else?” Ответьте: «Нет, спасибо.» Напишите: ___',
                    'No, thank you. — вежливый отказ. No, thanks. — разговорный вариант.'))
    k.write('Напишите заказ: «Я бы хотел чай и салат, пожалуйста.» Начните с I would like.',
            ['I would like a tea and a salad, please', 'I would like a tea and a salad please'],
            'Перед tea и salad нужен артикль a.',
            'I would like a tea and a salad, please. Would like — вежливое «хотел бы».')
    k.relay('Турист не видит меню. В меню: Soup £4\n\nСкажите ему по-английски цену супа. Начните с The soup is.',
            ['The soup is £4', 'The soup is 4 pounds', 'The soup is four pounds'], 'Возьмите цену из меню.',
            'The soup is £4. Цена супа — четыре фунта.')
    k.listen('Some water and a sandwich, please. That is five pounds.',
             'Гость заказывает еду. Что он берёт к сэндвичу? Напишите одно слово.', ['water'],
             'Напиток назван перед словом and.', 'Говорящий: Some water and a sandwich. К сэндвичу гость берёт воду.',
             transfer=True)
    k.read('Menu:\nSoup £4\nPasta £6\nJuice £2',
           'How much are the soup and the juice together? Write the number in digits.', ['6', '£6'],
           'Сложите цены супа и сока.', 'Soup — £4, juice — £2. Вместе £6.', transfer=True)
    k.write('Вы в кафе. Попросите воду: «Можно мне воды, пожалуйста?» Используйте some.',
            ['Can I have some water, please', 'Can I have some water please'], 'Water несчитаемое, нужно some.',
            'Can I have some water, please? — вежливая просьба о воде.', transfer=True)
    k.dialogue(['Waiter: Sorry, we have no tea today.', 'Guest: OK. Do you have coffee?', 'Waiter: Yes, we do.'],
               'Есть ли сегодня кофе? Напишите yes или no.', ['yes'], 'Официант отвечает Yes, we do.',
               'Yes, we do — да, кофе есть.', transfer=True)
    k.apply(units, GOAL, RULE, DESCRIPTORS, MODEL)
