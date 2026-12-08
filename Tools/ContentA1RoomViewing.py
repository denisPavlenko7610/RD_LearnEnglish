from UnitKit import Kit

GOAL = 'Спросить о квартире, понять объявление, узнать цену и расположение и описать комнату.'

RULE = (
    'There is — когда говорим об одном предмете, there are — о нескольких. В вопросе is или are идёт первым: '
    'Is there a lift? Предлоги места: in, on, under, next to. Отрицание: There is no lift или There isn’t a lift. '
    'Для русскоязычных: английское предложение начинается с there is или there are, а не с предмета: '
    '«Есть стол» — There is a table.'
    '\n\nIs there a washing machine? — Есть стиральная машина?\n'
    'There are two chairs in the kitchen. — На кухне два стула.'
)

MODEL = 'Is there a washing machine in the kitchen?'

DESCRIPTORS = (
    'a1.interaction.information',
    'a1.production.places',
    'a1.listening.short-statements',
    'a1.reading.orientation',
    'a1.writing.messages',
    'a1.mediation.relay',
)


def extend_room_viewing(units):
    k = Kit('a1.room-viewing', 6)
    k.lex('flat', 'квартира', 'words',
          'I live in a small ___ near the station. (Я живу в небольшой квартире у вокзала. Начните с f.)',
          'The ___ has two rooms and a balcony. (В квартире две комнаты и балкон. Начните с f.)',
          'Flat — квартира (британский английский). В американском: apartment.', answers=['flat', 'apartment'])
    k.lex('bedroom', 'спальня', 'words',
          'I sleep in the ___. (Я сплю в спальне. Начните с b.)',
          'Is there a big bed in the ___? (В спальне есть большая кровать? Начните с b.)',
          'Bedroom — спальня. Bed — кровать, room — комната.')
    k.lex('bathroom', 'ванная комната', 'words',
          'There is a shower in the ___. (В ванной есть душ. Начните с b.)',
          'The ___ is next to the kitchen. (Ванная рядом с кухней. Начните с b.)',
          'Bathroom — ванная комната. Отдельный туалет в Британии часто называют toilet.')
    k.lex('kitchen', 'кухня', 'words',
          'We cook in the ___. (Мы готовим на кухне. Начните с k.)',
          'There is a table in the ___. (На кухне стоит стол. Начните с k.)',
          'Kitchen — кухня. Cook — готовить.')
    k.lex('living room', 'гостиная', 'expressions',
          'We watch TV in the ___. (Мы смотрим телевизор в гостиной. Два слова. Начните с l.)',
          'The sofa is in the ___. (Диван стоит в гостиной. Два слова. Начните с l.)',
          'Living room — гостиная, комната, где отдыхают и принимают гостей.')
    k.lex('balcony', 'балкон', 'words',
          'I drink my coffee on the ___. (Я пью кофе на балконе. Начните с b.)',
          'The ___ has a nice view of the park. (С балкона красивый вид на парк. Начните с b.)',
          'Balcony — балкон. On the balcony — на балконе.')
    k.lex('lift', 'лифт', 'words',
          'The flat is on the fifth floor, and there is a ___. (Квартира на пятом этаже, и есть лифт. Начните с l.)',
          'The ___ is not working today. (Сегодня лифт не работает. Начните с l.)',
          'Lift — лифт (британский английский). В американском: elevator.', answers=['lift', 'elevator'])
    k.lex('washing machine', 'стиральная машина', 'expressions',
          'Is there a ___ in the bathroom? (В ванной есть стиральная машина? Два слова. Начните с w.)',
          'The ___ is very old. (Стиральная машина очень старая. Два слова. Начните с w.)',
          'Washing machine — стиральная машина. Washing — стирка, machine — машина.')
    k.lex('rent', 'арендная плата', 'words',
          'The ___ is 700 pounds a month. (Аренда стоит 700 фунтов в месяц. Начните с r.)',
          'How much is the ___ for this flat? (Сколько стоит аренда этой квартиры? Начните с r.)',
          'Rent — арендная плата. Это слово также глагол: rent a flat — снимать квартиру.')
    k.lex('ground floor', 'первый этаж', 'expressions',
          'My flat is on the ___, so I do not need a lift. (Моя квартира на первом этаже. Два слова. Начните с g.)',
          'The shop is on the ___. (Магазин на первом этаже. Два слова. Начните с g.)',
          'Ground floor — первый этаж в британском английском. First floor — этаж выше.')
    k.lex('furnished', 'с мебелью', 'words',
          'The flat is ___, so it has a bed and a sofa. (Квартира с мебелью: есть кровать и диван. Начните с f.)',
          'I want a ___ flat because I have no furniture. (Мне нужна квартира с мебелью, у меня нет мебели. Начните с f.)',
          'Furnished — с мебелью. Противоположное слово: unfurnished — без мебели.')
    k.lex('per month', 'в месяц', 'expressions',
          'The rent is 700 pounds ___. (Аренда 700 фунтов в месяц. Два слова. Начните с p.)',
          'The internet costs 20 pounds ___. (Интернет стоит 20 фунтов в месяц. Два слова. Начните с p.)',
          'Per month или a month — в месяц. Так указывают регулярную плату.', answers=['per month', 'a month'])

    k.choice('There ___ a lift in the building.', 'is', ['are', 'be', 'do'], 'Lift — один предмет.',
             'There is a lift. С одним предметом используется there is.')
    k.choice('There ___ three chairs in the kitchen.', 'are', ['is', 'be', 'do'], 'Chairs — несколько предметов.',
             'There are three chairs. С несколькими предметами используется there are.')
    k.cloze('The bag is ___ the table. (Сумка под столом.)', ['under'], 'Нужен предлог места «под».',
            'Under the table — под столом. Under показывает, что предмет находится ниже другого.',
            review=('The shoes are ___ the bed. (Туфли под кроватью.)',
                    'Under the bed — под кроватью. Under показывает, что предмет находится ниже другого.'))
    k.cloze('The books are ___ the shelf. (Книги на полке.)', ['on'], 'Нужен предлог для поверхности.',
            'On the shelf — на полке. On используется, когда предмет лежит на поверхности.',
            review=('The lamp is ___ the table. (Лампа стоит на столе.)',
                    'On the table — на столе. On используется, когда предмет лежит на поверхности.'))
    k.assemble('Спросите: «Есть ли на кухне стиральная машина?»',
               ['Is there a washing machine in the kitchen?'], 'Начните с Is there.',
               'Is there a washing machine in the kitchen? В вопросе is стоит перед there.')
    k.assemble('Скажите: «В спальне две кровати.»', ['There are two beds in the bedroom.'], 'Начните с There are.',
               'There are two beds in the bedroom. Кроватей две, поэтому there are.')
    k.assemble('Скажите: «Лифта нет.»', ["There isn't a lift.", 'There is no lift.'], 'Начните с There.',
               "There isn't a lift. Отрицание: there isn't a … или there is no …")
    k.fix('There is two windows in the room. Исправьте форму be.', ['There are two windows in the room'],
          'Windows — несколько предметов.', 'There are two windows in the room. С несколькими предметами нужно there are.')
    k.fix('There is no a lift. Исправьте фразу.', ['There is no lift', "There isn't a lift", 'There is not a lift'],
          'После no артикль не нужен.', 'There is no lift. После no артикль a не ставится.')
    k.read('Flat to rent\nTwo bedrooms, one bathroom\nFirst floor, no lift\n£800 per month\nFurnished',
           'How much is the rent per month? Write the number in digits.', ['800', '£800'],
           'Цена указана со знаком £.', 'В объявлении указано £800 per month — 800 фунтов в месяц.')
    k.read('The kitchen is small. There is a cooker and a fridge, but there is no washing machine.',
           'Is there a washing machine in the kitchen? Write yes or no.', ['no'],
           'Слова there is no означают, что предмета нет.', 'There is no washing machine — стиральной машины нет.')
    k.listen('The flat has two bedrooms and a small balcony.',
             'Агент описывает квартиру. Сколько в ней спален? Напишите цифрой.', ['2', 'two'],
             'Число названо перед словом bedrooms.', 'Агент говорит: two bedrooms. В квартире две спальни.')
    k.dialogue(['Agent: This is the living room. There is a sofa and a table.', 'You: Is there a TV?',
                'Agent: No, there isn’t. But there is a big window.'],
               'Есть ли в гостиной телевизор? Напишите yes или no.', ['no'],
               'Агент отвечает No, there isn’t.', 'Агент говорит: No, there isn’t. Телевизора нет.')
    k.read('Hi Ana, the flat is on Park Street, next to the library. It is on the second floor. There is a lift. '
           'See you at five, Tom',
           'What is next to the flat? Write one word.', ['library', 'the library'],
           'Слова next to показывают, что находится рядом.', 'Tom пишет: next to the library. Рядом с домом библиотека.')
    k.translate('В комнате есть стол. Начните с There.', ['There is a table in the room'], 'Нужны there и be.',
                'There is a table in the room. Предложение начинается с there is.')
    k.translate('Есть ли лифт?', ['Is there a lift', 'Is there an elevator'], 'Вопрос с there начинается с Is.',
                'Is there a lift? В вопросе is стоит перед there.')
    k.write('Агент спрашивает: “What do you need?” Ответьте: «Мне нужна квартира с балконом.» Начните с I need a flat.',
            ['I need a flat with a balcony'], 'Балкон в квартире — with a balcony.',
            'I need a flat with a balcony. With показывает, что у квартиры есть балкон.')
    k.write('Друг спрашивает: “Is there a washing machine in your flat?” Ответьте: «Да, есть.»',
            ['Yes, there is', 'Yes there is'], 'Краткий ответ повторяет there is.',
            'Yes, there is. В кратком ответе повторяются there is.',
            review=('Сосед спрашивает: “Is there a lift in your building?” Ответьте: «Да, есть.» Напишите: ___',
                    'Yes, there is. В кратком ответе повторяются there is.'))
    k.relay('Гость не видит объявление. В объявлении: Flat to rent: 2 bedrooms, £800 per month\n\n'
            'Скажите ему по-английски, сколько спален в квартире. Начните с There are.',
            ['There are two bedrooms', 'There are 2 bedrooms'], 'Возьмите число из объявления.',
            'There are two bedrooms. Спален две, поэтому there are.')
    k.listen('There is a big kitchen and a small bathroom.',
             'Агент описывает другую квартиру. Какая комната маленькая? Напишите одно слово.',
             ['bathroom', 'the bathroom'], 'Слово small стоит перед названием комнаты.',
             'Агент говорит: a small bathroom. Маленькая комната — ванная.', transfer=True)
    k.read('Room to rent\nOne bedroom, one bathroom\nGround floor, there is a balcony\n£600 per month',
           'How much is the room per month? Write the number in digits.', ['600', '£600'],
           'Цена указана со знаком £.', 'В объявлении указано £600 per month — 600 фунтов в месяц.', transfer=True)
    k.write('Вы хотите узнать о квартире. Задайте вопрос: «Есть ли в квартире диван?» Начните с Is there.',
            ['Is there a sofa in the flat'], 'Вопрос с there начинается с Is.',
            'Is there a sofa in the flat? В вопросе is стоит перед there.', transfer=True)
    k.dialogue(['You: Is there a lift?', 'Agent: No, there isn’t. But the flat is on the ground floor.',
                'You: Oh, good.'],
               'На каком этаже квартира? Напишите два слова.', ['ground floor', 'the ground floor',
                                                               'on the ground floor'],
               'Агент называет этаж после слов But the flat is on.',
               'Агент говорит: on the ground floor. Квартира на первом этаже.', transfer=True)
    k.apply(units, GOAL, RULE, DESCRIPTORS, MODEL)
