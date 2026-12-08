from UnitKit import Kit

LIFE_DESCRIPTORS = (
    'a1.interaction.information',
    'a1.listening.short-statements',
    'a1.reading.orientation',
    'a1.writing.messages',
    'a1.mediation.relay',
    'a1.vocabulary.range',
)


def build_dates_and_days(units):
    k = Kit('a1.dates-and-days', 1)
    k.lex('week', 'неделя', 'words',
          'There are seven days in a ___. (В неделе семь дней. Начните с w.)',
          'I go to the gym three times a ___. (Я хожу в спортзал три раза в неделю. Начните с w.)',
          'Week — неделя. Three times a week — три раза в неделю.')
    k.lex('month', 'месяц', 'words',
          'May is the fifth ___ of the year. (Май — пятый месяц года. Начните с m.)',
          'The rent is 700 pounds a ___. (Аренда стоит 700 фунтов в месяц. Начните с m.)',
          'Month — месяц.')
    k.lex('year', 'год', 'words',
          'This ___ I start a new job. (В этом году я начинаю новую работу. Начните с y.)',
          'A ___ has twelve months. (В году двенадцать месяцев. Начните с y.)',
          'Year — год.')
    k.lex('date', 'дата, число', 'words',
          'What is the ___ today? (Какое сегодня число? Начните с d.)',
          'Please write the ___ at the top. (Пожалуйста, напишите дату сверху. Начните с d.)',
          'Date — дата, число. What’s the date? — Какое сегодня число?')
    k.lex('birthday', 'день рождения', 'words',
          'My ___ is in May. (Мой день рождения в мае. Начните с b.)',
          'Happy ___! (С днём рождения! Начните с b.)',
          'Birthday — день рождения. Happy birthday! — С днём рождения!')
    k.lex('tonight', 'сегодня вечером', 'words',
          'Are you free ___? Let’s have dinner. (Вы свободны сегодня вечером? Давайте поужинаем. Начните с t.)',
          'I am busy ___. (Я занят сегодня вечером. Начните с t.)',
          'Tonight — сегодня вечером. Предлог перед tonight не нужен.')
    k.lex('calendar', 'календарь', 'words',
          'I write the meeting in my ___. (Я записываю встречу в календарь. Начните с c.)',
          'There is a ___ on the wall. (На стене висит календарь. Начните с c.)',
          'Calendar — календарь.')
    k.lex('first', 'первый', 'words',
          'January is the ___ month. (Январь — первый месяц. Начните с f.)',
          'My birthday is on the ___ of May. (Мой день рождения первого мая. Начните с f.)',
          'First — первый. Порядковые числа: first, second, third.')
    k.lex('every week', 'каждую неделю', 'expressions',
          'I go to the market ___. (Я хожу на рынок каждую неделю. Два слова. Начните с e.)',
          'We have a team meeting ___. (У нас командное совещание каждую неделю. Два слова. Начните с e.)',
          'Every week — каждую неделю, без предлога.')
    k.lex('every month', 'каждый месяц', 'expressions',
          'I pay the rent ___. (Я плачу аренду каждый месяц. Два слова. Начните с e.)',
          'She calls her mother ___. (Она звонит маме каждый месяц. Два слова. Начните с e.)',
          'Every month — каждый месяц, без предлога.')
    k.lex('next month', 'в следующем месяце', 'expressions',
          'The course starts ___. (Курс начинается в следующем месяце. Два слова. Начните с n.)',
          'We move to a new flat ___. (В следующем месяце мы переезжаем в новую квартиру. Два слова. Начните с n.)',
          'Next month — в следующем месяце, без предлога.')
    k.lex('on Monday', 'в понедельник', 'expressions',
          'The meeting is ___. (Встреча в понедельник. Два слова. Начните с o.)',
          'I have a lesson ___ at six. (У меня урок в понедельник в шесть. Два слова. Начните с o.)',
          'On Monday — в понедельник. Перед днём недели нужен on.')

    k.choice('The meeting is ___ Friday.', 'on', ['in', 'at', 'to'], 'Перед днём недели нужен предлог.',
             'On Friday — в пятницу. Перед днями недели используется on.')
    k.choice('My birthday is ___ May.', 'in', ['on', 'at', 'to'], 'Перед месяцем нужен предлог.',
             'In May — в мае. Перед месяцем используется in.')
    k.cloze('What day ___ it today? (Какой сегодня день?)', ['is'], 'Нужна форма be.',
            'What day is it today? После what в вопросе с be стоит is.',
            review=('What time ___ it now? (Который сейчас час?)', 'What time is it now? После what в вопросе с be стоит is.'))
    k.cloze('Today is the ___ of May. It is 5 May. (Сегодня пятое мая.)', ['fifth'],
            'Порядковое число от five.', 'Fifth — пятое. Порядковые числа: first, second, third, fourth, fifth.',
            review=('My birthday is on the ___ of May. It is 5 May. (Мой день рождения пятого мая.)',
                    'Fifth — пятое. Порядковые числа: first, second, third, fourth, fifth.'))
    k.assemble('Спросите: «Какое сегодня число?»', ["What's the date today?", 'What is the date today?'],
               'Начните с What’s.', "What's the date today? — вопрос о сегодняшнем числе.")
    k.assemble('Скажите: «Мой день рождения в мае.»', ['My birthday is in May.'], 'Начните с My birthday.',
               'My birthday is in May. Перед месяцем используется in.')
    k.assemble('Скажите: «Встреча в пятницу.»', ['The meeting is on Friday.'], 'Начните с The meeting.',
               'The meeting is on Friday. Перед днём недели используется on.')
    k.fix('The meeting is in Friday. Исправьте предлог.', ['The meeting is on Friday'], 'Перед днём недели нужен on.',
          'The meeting is on Friday. Перед днями недели используется on.')
    k.fix('My birthday is on May. Исправьте предлог.', ['My birthday is in May'], 'Перед месяцем нужен in.',
          'My birthday is in May. Перед месяцем используется in.')
    k.translate('Какой сегодня день? Начните с What day.', ['What day is it today', 'What day is today'],
                'Нужен вопрос с be.', 'What day is it today? — вопрос о дне недели.')
    k.translate('Мы встречаемся каждую неделю. Начните с We.', ['We meet every week'], 'Предлог перед every не нужен.',
                'We meet every week. Every week — каждую неделю.')
    k.write('Друг спрашивает: “When is your birthday?” Ответьте: «В мае.» Начните с In.', ['In May'],
            'Перед месяцем нужен in.', 'In May. Перед месяцем используется in.',
            review=('Коллега спрашивает: “What month is your birthday?” Ответьте: «В мае.» Напишите: ___',
                    'In May. Перед месяцем используется in.'))
    k.write('Коллега спрашивает: “When is the meeting?” Ответьте: «В понедельник.» Начните с On.', ['On Monday'],
            'Перед днём недели нужен on.', 'On Monday. Перед днями недели используется on.')
    k.relay('Турист не видит календарь. В календаре: Museum — closed on Monday\n\n'
            'Скажите ему по-английски, в какой день музей закрыт. Начните с The museum is closed on.',
            ['The museum is closed on Monday'], 'Возьмите день из календаря.',
            'The museum is closed on Monday. Перед днём недели используется on.')
    k.read('Calendar: Monday — gym. Tuesday — English lesson. Wednesday — free. Thursday — meeting.',
           'What day is free? Write the day.', ['Wednesday'], 'Найдите слово free.',
           'Wednesday — free. В среду день свободен.')
    k.read('Hi Sam, my birthday is on the tenth of June. Please come at seven. Ana',
           'In which month is Ana’s birthday? Write one word.', ['June'], 'Месяц назван после слов the tenth of.',
           'Ana пишет: the tenth of June. Её день рождения в июне.')
    k.read('Notice: The library is closed every Sunday and on the first of May.',
           'Is the library open on Sunday? Write yes or no.', ['no'], 'Найдите слова every Sunday.',
           'The library is closed every Sunday — по воскресеньям библиотека закрыта.')
    k.listen('The lesson is on Thursday at six.', 'Учитель называет день занятия. Какой это день? Напишите день.',
             ['Thursday', 'on Thursday'], 'День назван после слова on.', 'Говорящий: on Thursday. Занятие в четверг.')
    k.dialogue(['Anna: What is the date today?', 'Tom: It is the twelfth of March.',
                'Anna: Thanks. My lesson is on the fifteenth.'],
               'Какого числа урок у Анны? Напишите порядковое число словом.', ['fifteenth', 'the fifteenth'],
               'Число названо в последней реплике.', 'Анна говорит: on the fifteenth. Урок пятнадцатого.')
    k.dialogue(['Kate: Are you free tonight?', 'You: No, I have a lesson. How about tomorrow?',
                'Kate: Tomorrow is fine.'],
               'На какой день они договорились? Напишите одно слово.', ['tomorrow'],
               'Кейт соглашается на день, который вы предлагаете.', 'Кейт говорит: Tomorrow is fine. Они встретятся завтра.')
    k.listen('My birthday is on the second of April.',
             'Говорящий называет дату дня рождения. В каком месяце? Напишите одно слово.', ['April'],
             'Месяц назван после слов the second of.', 'Говорящий: the second of April. День рождения в апреле.',
             transfer=True)
    k.read('Class schedule\nEnglish — Tuesday and Thursday\nSpanish — Friday', 'Which day is Spanish? Write the day.',
           ['Friday', 'on Friday'], 'Найдите слово Spanish.', 'Spanish — Friday. Испанский в пятницу.', transfer=True)
    k.write('Подруга спрашивает: “Are you free on Saturday?” Ответьте: «Да, в субботу я свободна.» Начните с Yes.',
            ['Yes, I am free on Saturday', "Yes, I'm free on Saturday"], 'Нужны be и free.',
            'Yes, I am free on Saturday. Перед днём недели используется on.', transfer=True)
    k.dialogue(['You: When is the party?', 'Friend: It is on the twentieth of June.', 'You: Great, see you there.'],
               'В каком месяце вечеринка? Напишите одно слово.', ['June'], 'Месяц назван после слов the twentieth of.',
               'Друг говорит: the twentieth of June. Вечеринка в июне.', transfer=True)
    k.create(units, 'A1', 'Дни, даты и месяцы',
             'Назвать день недели, месяц и дату и договориться о дне встречи.', (
                 'Дни недели и месяцы пишутся с большой буквы: Monday, May. День недели — с on: on Friday; месяц — '
                 'с in: in May. Порядковые числа: first, second, third, fourth, fifth. What day is it? — «Какой '
                 'сегодня день?» What’s the date? — «Какое сегодня число?» Для русскоязычных: по-английски on '
                 'Monday, а не «in Monday».'
                 '\n\nThe meeting is on Friday. — Встреча в пятницу.\nMy birthday is in May. — Мой день рождения в мае.'),
             LIFE_DESCRIPTORS, 'What day is it today?')


def build_food_shopping(units):
    k = Kit('a1.food-shopping', 1)
    k.lex('milk', 'молоко', 'words',
          'I need some ___ for my coffee. (Мне нужно молоко для кофе. Начните с m.)',
          'Is there any ___ in the fridge? (В холодильнике есть молоко? Начните с m.)',
          'Milk — молоко. Слово несчитаемое: some milk.')
    k.lex('egg', 'яйцо', 'words',
          'I would like an ___ for breakfast. (Я хочу яйцо на завтрак. Начните с e.)',
          'We need an ___ for the cake. (Нам нужно яйцо для торта. Начните с e.)',
          'Egg — яйцо. Перед гласным звуком нужен an: an egg.')
    k.lex('apple', 'яблоко', 'words',
          'I eat an ___ every day. (Я ем яблоко каждый день. Начните с a.)',
          'The ___ is red. (Яблоко красное. Начните с a.)',
          'Apple — яблоко.')
    k.lex('tomato', 'помидор', 'words',
          'I would like a ___ salad. (Я бы хотел салат с помидорами. Начните с t.)',
          'A ___ is red. (Помидор красный. Начните с t.)',
          'Tomato — помидор. Множественное число: tomatoes.')
    k.lex('potato', 'картофель', 'words',
          'I like ___ soup. (Я люблю картофельный суп. Начните с p.)',
          'A ___ is a vegetable. (Картофель — это овощ. Начните с p.)',
          'Potato — картофель. Множественное число: potatoes.')
    k.lex('supermarket', 'супермаркет', 'words',
          'I buy food at the ___. (Я покупаю продукты в супермаркете. Начните с s.)',
          'The ___ opens at eight. (Супермаркет открывается в восемь. Начните с s.)',
          'Supermarket — супермаркет.')
    k.lex('bottle', 'бутылка', 'words',
          'Can I have a ___ of water, please? (Можно бутылку воды? Начните с b.)',
          'There is a ___ of milk in the fridge. (В холодильнике бутылка молока. Начните с b.)',
          'Bottle — бутылка. A bottle of water — бутылка воды.')
    k.lex('packet', 'пачка, пакет', 'words',
          'I need a ___ of rice. (Мне нужна пачка риса. Начните с p.)',
          'There is a ___ of tea on the shelf. (На полке пачка чая. Начните с p.)',
          'Packet — пачка, пакет. A packet of tea — пачка чая.', answers=['packet', 'pack'])
    k.lex('kilo', 'килограмм', 'words',
          'I would like a ___ of apples, please. (Мне килограмм яблок, пожалуйста. Начните с k.)',
          'A ___ of rice costs two pounds. (Килограмм риса стоит два фунта. Начните с k.)',
          'Kilo — килограмм. A kilo of apples — килограмм яблок.', answers=['kilo', 'kilogram'])
    k.lex('bag', 'сумка, пакет', 'words',
          'Do you want a ___? (Вам нужен пакет? Начните с b.)',
          'I put the apples in my ___. (Я кладу яблоки в сумку. Начните с b.)',
          'Bag — сумка, пакет. A bag of rice — пакет риса.')
    k.lex('fruit', 'фрукты', 'words',
          'I eat ___ every day. (Я ем фрукты каждый день. Начните с f.)',
          'Apples and bananas are ___. (Яблоки и бананы — это фрукты. Начните с f.)',
          'Fruit — фрукты. Слово несчитаемое: some fruit.')
    k.lex('vegetables', 'овощи', 'words',
          'I eat ___ with lunch. (Я ем овощи на обед. Начните с v.)',
          'Tomatoes and potatoes are ___. (Помидоры и картофель — овощи. Начните с v.)',
          'Vegetables — овощи. Один овощ: a vegetable.')

    k.choice('I need ___ milk.', 'some', ['a', 'an', 'many'], 'Milk нельзя посчитать на штуки.',
             'Some milk — немного молока. Milk несчитаемое, поэтому a и an не нужны.')
    k.choice('How ___ apples do you want?', 'many', ['much', 'some', 'a'], 'Яблоки можно посчитать.',
             'How many apples — сколько яблок. Для считаемых предметов используется how many.')
    k.cloze('How ___ is the milk? (Сколько стоит молоко?)', ['much'], 'Вопрос о цене начинается с How.',
            'How much is the milk? — вопрос о цене.',
            review=('How ___ is a kilo of apples? (Сколько стоит килограмм яблок?)',
                    'How much is a kilo of apples? — вопрос о цене.'))
    k.cloze('Do you have ___ eggs? (У вас есть яйца?)', ['any'], 'В вопросе используется any.',
            'Do you have any eggs? В вопросах и отрицаниях используется any.',
            review=('Is there ___ milk in the fridge? (В холодильнике есть молоко?)',
                    'Is there any milk in the fridge? В вопросах и отрицаниях используется any.'))
    k.assemble('Попросите: «Килограмм яблок, пожалуйста.»', ['A kilo of apples, please.'], 'Начните с A kilo.',
               'A kilo of apples, please. A kilo of — килограмм чего-либо.')
    k.assemble('Спросите: «Сколько стоит молоко?»', ['How much is the milk?'], 'Начните с How much.',
               'How much is the milk? — вопрос о цене.')
    k.assemble('Скажите: «Мне нужны яйца и молоко.»', ['I need some eggs and some milk.', 'I need eggs and milk.'],
               'Начните с I need.', 'I need some eggs and some milk. Some — немного, несколько.')
    k.fix('I need a milk. Исправьте фразу.', ['I need some milk'], 'Milk несчитаемое.',
          'I need some milk. Перед несчитаемым словом ставится some, а не a.')
    k.fix('How much apples do you want? Исправьте фразу.', ['How many apples do you want'],
          'Яблоки можно посчитать.', 'How many apples do you want? Для считаемых предметов используется how many.')
    k.translate('Сколько стоит килограмм яблок? Начните с How much.', ['How much is a kilo of apples'],
                'Нужны how much и a kilo of.', 'How much is a kilo of apples? — вопрос о цене килограмма.')
    k.translate('У вас есть молоко? Начните с Do you.', ['Do you have any milk', 'Do you have milk'],
                'Нужен глагол have.', 'Do you have any milk? В вопросе обычно используется any.')
    k.write('Продавец спрашивает: “Do you want a bag?” Ответьте: «Да, пожалуйста.»', ['Yes, please', 'Yes please'],
            'Вежливое согласие.', 'Yes, please. Please делает ответ вежливым.',
            review=('Кассир спрашивает: “Would you like a bag?” Ответьте: «Да, пожалуйста.» Напишите: ___',
                    'Yes, please. Please делает ответ вежливым.'))
    k.write('Попросите бутылку воды: «Можно бутылку воды, пожалуйста?» Начните с Can I have.',
            ['Can I have a bottle of water, please', 'Can I have a bottle of water please'],
            'Перед bottle нужен артикль a.', 'Can I have a bottle of water, please? — вежливая просьба.')
    k.relay('Турист не видит ценник. На ценнике: Apples £2 a kilo\n\n'
            'Скажите ему по-английски цену яблок. Начните с The apples are.',
            ['The apples are £2 a kilo', 'The apples are two pounds a kilo', 'The apples are £2 per kilo',
             'The apples are two pounds per kilo'], 'Возьмите цену с ценника.',
            'The apples are £2 a kilo. A kilo — за килограмм.')
    k.read('Shopping list: milk, eggs, tomatoes, a packet of rice', 'How many things are on the list? Write the number in digits.',
           ['4'], 'Сосчитайте продукты в списке.', 'В списке четыре продукта: milk, eggs, tomatoes, rice.')
    k.read('Price list\nMilk £1\nEggs £2\nApples £3 a kilo', 'How much are eggs and milk together? Write the number in digits.',
           ['3', '£3'], 'Сложите цены яиц и молока.', 'Eggs — £2, milk — £1. Вместе £3.')
    k.read('Notice: Fresh fruit and vegetables are on the left. Milk and eggs are on the right.',
           'Where are the eggs? Write one word.', ['right', 'on the right'], 'Найдите слово eggs.',
           'Milk and eggs are on the right — яйца справа.')
    k.listen('Two kilos of tomatoes and a bottle of milk, please.',
             'Покупатель называет заказ. Сколько килограммов помидоров? Напишите цифрой.', ['2', 'two'],
             'Число названо перед словом kilos.', 'Говорящий: Two kilos of tomatoes. Помидоров два килограмма.')
    k.dialogue(['Assistant: Can I help you?', 'You: Yes. Do you have any eggs?',
                'Assistant: Yes, on the shelf by the door.'],
               'Где лежат яйца? Напишите три слова.', ['by the door'], 'Место названо в последней реплике.',
               'Ассистент говорит: on the shelf by the door. Яйца лежат у двери.')
    k.dialogue(['Assistant: How many apples do you want?', 'You: Four, please.', 'Assistant: That is two pounds.'],
               'Сколько яблок хочет покупатель? Напишите цифрой.', ['4', 'four'], 'Число названо во второй реплике.',
               'Покупатель говорит: Four, please. Он хочет четыре яблока.')
    k.listen('A kilo of potatoes and some eggs, please.',
             'Покупатель называет заказ. Чего он берёт килограмм? Напишите одно слово.', ['potatoes'],
             'Название стоит после слов a kilo of.', 'Говорящий: A kilo of potatoes. Килограмм картофеля.',
             transfer=True)
    k.read('Price list\nBananas £2 a kilo\nPotatoes £1 a kilo\nOranges £3 a kilo',
           'Which fruit costs £3 a kilo? Write one word.', ['oranges'], 'Найдите цену £3.',
           'Oranges — £3 a kilo. Апельсины стоят 3 фунта за килограмм.', transfer=True)
    k.write('Вы в магазине. Спросите: «Сколько стоят яйца?» Начните с How much.',
            ['How much are the eggs', 'How much are eggs'], 'Eggs — несколько предметов, нужна форма are.',
            'How much are the eggs? Для нескольких предметов используется are.', transfer=True)
    k.dialogue(['You: Do you have any milk?', 'Assistant: Sorry, we have no milk today. We have juice.',
                'You: OK, a bottle of juice, please.'],
               'Есть ли сегодня молоко? Напишите yes или no.', ['no'], 'Ассистент говорит we have no milk.',
               'Ассистент говорит: we have no milk. Молока сегодня нет.', transfer=True)
    k.create(units, 'A1', 'Покупка продуктов',
             'Купить продукты: спросить цену и количество, назвать нужное и понять, что есть в магазине.', (
                 'Продукты бывают считаемые и несчитаемые. Считаемые: an apple, two apples — вопрос How many? '
                 'Несчитаемые: milk, rice, water — вопрос How much? и слова some и any: I need some milk. Do you have '
                 'any eggs? Количество называют так: a kilo of rice, a bottle of water, a packet of tea. Для '
                 'русскоязычных: не говорите a milk — используйте some milk или a bottle of milk.'
                 '\n\nHow much is the cheese? — Сколько стоит сыр?\n'
                 'I need some apples and a bottle of water. — Мне нужны яблоки и бутылка воды.'),
             LIFE_DESCRIPTORS, 'I need some milk and a kilo of apples.')


def build_health_basics(units):
    k = Kit('a1.health-basics', 1)
    k.lex('headache', 'головная боль', 'words',
          'I have a ___. I need a tablet. (У меня болит голова. Мне нужна таблетка. Начните с h.)',
          'She has a ___ today. (У неё сегодня болит голова. Начните с h.)',
          'Headache — головная боль. I have a headache — у меня болит голова.')
    k.lex('ill', 'больной', 'words',
          'I feel ___ today. (Я сегодня плохо себя чувствую. Начните с i.)',
          'He is ___, so he is at home. (Он болен, поэтому он дома. Начните с i.)',
          'Ill — больной. Be ill — болеть.')
    k.lex('doctor', 'врач', 'words',
          'I want to see a ___. (Я хочу сходить к врачу. Начните с d.)',
          'The ___ is in room five. (Врач в пятой комнате. Начните с d.)',
          'Doctor — врач. See a doctor — сходить к врачу.')
    k.lex('pharmacy', 'аптека', 'words',
          'I buy medicine at the ___. (Я покупаю лекарства в аптеке. Начните с p.)',
          'The ___ is next to the bank. (Аптека рядом с банком. Начните с p.)',
          'Pharmacy — аптека. В Британии говорят и chemist’s.', answers=['pharmacy', 'chemist'])
    k.lex('medicine', 'лекарство', 'words',
          'Take this ___ twice a day. (Принимайте это лекарство два раза в день. Начните с m.)',
          'I need some ___ for my cold. (Мне нужно лекарство от простуды. Начните с m.)',
          'Medicine — лекарство. Слово несчитаемое: some medicine.')
    k.lex('hurt', 'болеть', 'words',
          'Does your head ___? (У вас болит голова? Начните с h.)',
          'Do your feet ___? (У вас болят ноги? Начните с h.)',
          'Hurt — болеть. С he, she, it: it hurts. В вопросе с does глагол без -s.')
    k.lex('rest', 'отдыхать, отдых', 'words',
          'You should ___ today. (Вам стоит сегодня отдохнуть. Начните с r.)',
          'I need a ___. I am tired. (Мне нужен отдых. Я устал. Начните с r.)',
          'Rest — отдыхать и отдых.')
    k.lex('tablet', 'таблетка', 'words',
          'Take one ___ after lunch. (Принимайте по одной таблетке после обеда. Начните с t.)',
          'I need a ___ for my headache. (Мне нужна таблетка от головной боли. Начните с t.)',
          'Tablet — таблетка.')
    k.lex('back', 'спина', 'words',
          'My ___ hurts. (У меня болит спина. Начните с b.)',
          'She cannot sit for a long time because of her ___. (Она не может долго сидеть из-за спины. Начните с b.)',
          'Back — спина. Также «назад»: come back.')
    k.lex('sore throat', 'боль в горле', 'expressions',
          'I have a ___. (У меня болит горло. Два слова. Начните с s.)',
          'Tea with honey is good for a ___. (Чай с мёдом полезен при боли в горле. Два слова. Начните с s.)',
          'Sore throat — боль в горле. Sore — болезненный.')
    k.lex('feel better', 'почувствовать себя лучше', 'expressions',
          'I want to ___ soon. (Я хочу скоро почувствовать себя лучше. Два слова. Начните с f.)',
          'Rest and you will ___. (Отдохните, и вам станет лучше. Два слова. Начните с f.)',
          'Feel better — почувствовать себя лучше. Get better — поправиться.')
    k.lex("what's the matter", 'что случилось', 'expressions',
          '___? You look ill. (Что случилось? Вы плохо выглядите. Три слова. Начните с w.)',
          'Doctor: ___? Patient: I have a headache. (Врач: Что случилось? Три слова. Начните с w.)',
          'What’s the matter? — Что случилось? Так спрашивают, когда человеку плохо или у него проблема.',
          answers=["what's the matter", 'what is the matter', 'what’s the matter'])

    k.choice('I have ___ headache.', 'a', ['an', 'the', 'some'], 'Headache — один предмет, начинается с согласного звука.',
             'I have a headache. Перед одной болью используется a.')
    k.choice('What is the ___? You look ill.', 'matter', ['mean', 'ill', 'doctor'], 'Это устойчивое выражение.',
             'What is the matter? — Что случилось? Устойчивый вопрос о проблеме.')
    k.cloze('My back ___. (У меня болит спина.)', ['hurts'], 'Подлежащее back — как it.',
            'My back hurts. С he, she, it и существительным в единственном числе к глаголу добавляется -s.',
            review=('My head ___. (У меня болит голова.)',
                    'My head hurts. С существительным в единственном числе к глаголу добавляется -s.'))
    k.cloze('You should ___ to the doctor. (Вам стоит пойти к врачу.)', ['go'], 'После should глагол без to.',
            'You should go to the doctor. После should глагол стоит в начальной форме.',
            review=('You should ___ to bed early. (Вам стоит лечь спать пораньше.)',
                    'You should go to bed early. После should глагол стоит в начальной форме.'))
    k.assemble('Скажите: «У меня болит голова.»', ['I have a headache.'], 'Начните с I have.',
               'I have a headache. Перед headache нужен артикль a.')
    k.assemble('Спросите: «Что случилось?»', ["What's the matter?", 'What is the matter?'], 'Начните с What’s.',
               "What's the matter? — вопрос о проблеме.")
    k.assemble('Посоветуйте: «Вам стоит отдохнуть.»', ['You should rest.'], 'Начните с You should.',
               'You should rest. После should глагол стоит без to.')
    k.fix('I have headache. Исправьте фразу.', ['I have a headache'], 'Перед headache нужен артикль.',
          'I have a headache. Перед одной болью нужен артикль a.')
    k.fix('My back hurt. Исправьте глагол.', ['My back hurts'], 'Подлежащее в единственном числе.',
          'My back hurts. С существительным в единственном числе нужен -s.')
    k.translate('Мне плохо. Используйте ill. Начните с I feel.', ['I feel ill'], 'Нужны feel и ill.',
                'I feel ill. Feel ill — плохо себя чувствовать.')
    k.translate('Мне нужен врач. Начните с I need.', ['I need a doctor'], 'Перед doctor нужен артикль.',
                'I need a doctor. Перед исчисляемым предметом нужен a.')
    k.write('Врач спрашивает: “What’s the matter?” Ответьте: «У меня болит горло.» Начните с I have.',
            ['I have a sore throat'], 'Перед sore throat нужен артикль a.',
            'I have a sore throat. Артикль a нужен перед названием боли.',
            review=('Медсестра спрашивает: “What is the problem?” Ответьте: «У меня болит горло.» Напишите: ___',
                    'I have a sore throat. Артикль a нужен перед названием боли.'))
    k.write('Дайте совет другу: «Вам стоит пойти к врачу.» Начните с You should.',
            ['You should go to the doctor', 'You should see a doctor'], 'После should глагол без to.',
            'You should go to the doctor. Should — совет.')
    k.relay('Турист не видит вывеску. На вывеске: Pharmacy — open 9:00 to 18:00\n\n'
            'Скажите ему по-английски, во сколько аптека закрывается. Начните с The pharmacy closes at.',
            ['The pharmacy closes at six', 'The pharmacy closes at 6', 'The pharmacy closes at 18:00'],
            'Возьмите время закрытия с вывески.', 'The pharmacy closes at six. 18:00 — шесть вечера.')
    k.read('Doctor’s note: Take one tablet after lunch. Drink water. Rest for two days.',
           'How long should the patient rest? Write the number in digits.', ['2', 'two'], 'Найдите слово rest.',
           'Rest for two days — отдыхать два дня.')
    k.read('Hi Anna, I feel ill today and I have a headache. I am at home. I will call the doctor. Tom',
           'Where is Tom? Write one word.', ['home', 'at home'], 'Найдите слова I am at.',
           'Tom пишет: I am at home. Он дома.')
    k.read('Pharmacy sign: Open Monday to Saturday, 9:00 to 18:00. Closed on Sunday.',
           'Is the pharmacy open on Sunday? Write yes or no.', ['no'], 'Найдите слово Sunday.',
           'Closed on Sunday — по воскресеньям закрыто.')
    k.listen('Take this medicine twice a day.',
             'Фармацевт объясняет, как принимать лекарство. Сколько раз в день? Напишите цифрой.', ['2', 'two', 'twice'],
             'Слово twice означает «два раза».', 'Говорящий: twice a day. Лекарство принимают два раза в день.')
    k.dialogue(['Doctor: What is the matter?', 'You: I have a headache and a sore throat.',
                'Doctor: You should rest and drink water.'],
               'Что врач советует пить? Напишите одно слово.', ['water'], 'Совет врача в последней реплике.',
               'Врач говорит: drink water. Нужно пить воду.')
    k.dialogue(['Anna: You look ill. Do you feel OK?', 'Tom: No, my back hurts.', 'Anna: You should see a doctor.'],
               'Что болит у Тома? Напишите одно слово.', ['back', 'his back'], 'Ответ Тома во второй реплике.',
               'Том говорит: my back hurts. У него болит спина.')
    k.listen('I have a headache, so I am at home today.',
             'Человек говорит, что болен. Где он сегодня? Напишите одно слово.', ['home', 'at home'],
             'Место названо после слов I am at.', 'Говорящий: I am at home. Он сегодня дома.', transfer=True)
    k.read('Sign: Doctor Green sees patients on Monday and Thursday from 9:00 to 12:00.',
           'On which days does Doctor Green see patients? Write two days with and.', ['Monday and Thursday'],
           'Дни названы после слов sees patients on.', 'Doctor Green sees patients on Monday and Thursday.',
           transfer=True)
    k.write('Аптекарь спрашивает: “What is the matter?” Ответьте: «У меня болит голова.» Начните с I have.',
            ['I have a headache'], 'Перед headache нужен артикль.', 'I have a headache. Артикль a нужен перед названием боли.',
            transfer=True)
    k.dialogue(['You: Can I see the doctor today?', 'Receptionist: Sorry, the doctor is out today. Can you come tomorrow?',
                'You: Yes, tomorrow is fine.'],
               'Когда вы придёте к врачу? Напишите одно слово.', ['tomorrow'], 'Вы соглашаетесь на день, который предлагают.',
               'Вы говорите: tomorrow is fine. Вы придёте завтра.', transfer=True)
    k.create(units, 'A1', 'Самочувствие и помощь',
             'Сказать, что болит или как вы себя чувствуете, попросить помощи и понять простой совет.', (
                 'Жалобу описывают так: I have a headache — «у меня болит голова»; I feel ill — «я плохо себя '
                 'чувствую»; My back hurts — «болит спина». Совет: You should rest — «вам стоит отдохнуть». Вопрос '
                 'What’s the matter? — «Что случилось?» Для русскоязычных: при боли говорят I have a headache с '
                 'артиклем, а не «I have headache».'
                 '\n\nI have a headache. — У меня болит голова.\nWhat’s the matter? — Что случилось?'),
             LIFE_DESCRIPTORS, 'I have a headache and I feel ill.')
