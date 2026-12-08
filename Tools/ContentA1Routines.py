from UnitKit import Kit

GOAL = 'Рассказать о своём дне, назвать время и частоту и задать вопрос о привычках.'

RULE = (
    'Present Simple описывает привычки и расписание. После he/she/it добавляйте -s. В вопросах и отрицаниях '
    'используйте do/does и don’t/doesn’t; после does глагол без -s: Does she work…? Время: at nine, on Monday, '
    'in the morning. Для русскоязычных: -s нужен только с he/she/it, а в вопросе он «переходит» к does.'
    '\n\nI work from home.\nDoes she work on Fridays?'
)

MODEL = 'I start work at nine and finish at five.'

DESCRIPTORS = (
    'a1.production.routines',
    'a1.listening.short-statements',
    'a1.reading.orientation',
    'a1.interaction.information',
    'a1.writing.messages',
    'a1.mediation.relay',
)


def extend_routines(units):
    k = Kit('a1.routines', 5)
    k.lex('start', 'начинать, начинаться', 'words',
          'I ___ work at nine. (Я начинаю работу в девять. Начните с s.)',
          'The lesson will ___ in five minutes. (Урок начнётся через пять минут. Начните с s.)',
          'Start — начинать или начинаться. Start work — начинать работу. Синоним: begin.',
          answers=['start', 'begin'])
    k.lex('finish', 'заканчивать', 'words',
          'I ___ work at five. (Я заканчиваю работу в пять. Начните с f.)',
          'Please ___ your coffee before the meeting. (Допейте кофе до встречи. Начните с f.)',
          'Finish — заканчивать. Finish work — закончить работу.')
    k.lex('have lunch', 'обедать', 'expressions',
          'We ___ at one o’clock. (Мы обедаем в час. Два слова. Начните с h.)',
          'Can we ___ together today? (Пообедаем вместе сегодня? Два слова. Начните с h.)',
          'Have lunch — обедать. Глагол have используется и для еды: have breakfast, have dinner.')
    k.lex('go home', 'идти или ехать домой', 'expressions',
          'I ___ at five o’clock. (Я иду домой в пять. Два слова. Начните с g.)',
          'Let’s ___ now. It is late. (Пойдём домой. Уже поздно. Два слова. Начните с g.)',
          'Go home — идти или ехать домой. Перед home предлог to не нужен.')
    k.lex('in the morning', 'утром', 'expressions',
          'I drink coffee ___. (Я пью кофе утром. Три слова. Начните с i.)',
          'The shop is busy ___. (Магазин людный утром. Три слова. Начните с i.)',
          'In the morning — утром. С временем суток используют in: in the morning, in the evening, но at night.')
    k.lex('at the weekend', 'в выходные', 'expressions',
          'I visit my parents ___. (Я навещаю родителей в выходные. Три слова. Начните с a.)',
          'We do not work ___. (Мы не работаем в выходные. Три слова. Начните с a.)',
          'At the weekend — в выходные (британский английский). В американском: on the weekend.',
          answers=['at the weekend', 'on the weekend'])
    k.lex('usually', 'обычно', 'words',
          'I ___ have lunch at one. (Обычно я обедаю в час. Начните с u.)',
          'She ___ walks to work. (Обычно она ходит на работу пешком. Начните с u.)',
          'Usually — обычно. Наречие стоит перед основным глаголом, но после be: He is usually late.')
    k.lex('always', 'всегда', 'words',
          'I ___ drink tea in the morning. (Я всегда пью чай по утрам. Начните с a.)',
          'He is ___ on time. (Он всегда приходит вовремя. Начните с a.)',
          'Always — всегда. Стоит перед глаголом: I always work; после be: She is always on time.')
    k.lex('sometimes', 'иногда', 'words',
          'I ___ work from home. (Иногда я работаю из дома. Начните с s.)',
          'We ___ eat out on Fridays. (Иногда мы обедаем вне дома по пятницам. Начните с s.)',
          'Sometimes — иногда, не каждый раз. Слово пишется с -s на конце.')
    k.lex('never', 'никогда', 'words',
          'I ___ drink coffee at night. (Я никогда не пью кофе ночью. Начните с n.)',
          'She is ___ late for work. (Она никогда не опаздывает. Начните с n.)',
          'Never — никогда. Слово уже содержит отрицание, поэтому don’t не нужен: I never drink.')
    k.lex('every day', 'каждый день', 'expressions',
          'I walk to work ___. (Я хожу на работу каждый день. Два слова. Начните с e.)',
          'She studies English ___. (Она учит английский каждый день. Два слова. Начните с e.)',
          'Every day — каждый день (два слова). Everyday — прилагательное «повседневный».')
    k.lex('day off', 'выходной день', 'expressions',
          'Tomorrow is my ___. (Завтра мой выходной. Два слова. Начните с d.)',
          'Everyone needs a ___ after a long week. (Всем нужен выходной после долгой недели. Два слова. Начните с d.)',
          'Day off — свободный от работы день.')

    k.choice('He ___ coffee in the morning.', 'drinks', ['drink', 'drinking', 'is drink'],
             'Подлежащее he — третье лицо.', 'Для he в Present Simple к глаголу добавляется -s: drinks.')
    k.choice('I ___ work on Sundays.', "don't", ["doesn't", 'not', 'am not'], 'Нужно отрицание для I.',
             "С I в отрицании используется don't: I don't work on Sundays.")
    k.cloze('We have a meeting ___ Monday.', ['on'], 'Перед днём недели нужен предлог.',
            'On Monday — в понедельник. Перед днями недели используется on.',
            review=('I swim ___ Fridays.', 'On Fridays — по пятницам. Перед днями недели используется on.'))
    k.cloze('The shop opens ___ eight o’clock.', ['at'], 'Перед точным временем нужен предлог.',
            'At eight o’clock — в восемь часов. Перед точным временем используется at.',
            review=('The meeting starts ___ ten.', 'At ten — в десять. Перед точным временем используется at.'))
    k.assemble('Скажите: «Я обедаю в час.»', ['I have lunch at one.'], 'Начните с I have.',
               'I have lunch at one. Have lunch — обедать, at one — в час.')
    k.assemble('Скажите: «Она не работает по пятницам.»',
               ["She doesn't work on Fridays.", 'She does not work on Fridays.'],
               'После doesn’t глагол без -s.', "She doesn't work on Fridays. После doesn't глагол work остаётся без -s.")
    k.assemble('Спросите: «Во сколько вы начинаете работу?»', ['What time do you start work?'],
               'Начните с What time.', 'What time do you start work? После do глагол start без -s.')
    k.fix('She work from home on Mondays. Исправьте глагол.', ['She works from home on Mondays'],
          'Подлежащее she — нужен -s.', 'She works from home on Mondays. С she к глаголу добавляется -s.')
    k.choice('Every weekday I walk to work. I ___ walk to work on weekdays.', 'always',
             ['never', 'sometimes', 'rarely'], 'Каждый день — это всегда.',
             'Always — всегда. Every weekday означает без исключений.')
    k.read('Mia gets up at six. She starts work at eight. She has lunch at one. She goes home at five.',
           'What time does Mia have lunch? Write the hour in digits.', ['1', '1:00'],
           'Найдите слова has lunch.', 'Mia has lunch at one — в час.')
    k.listen('I start work at nine. I have lunch at one. I finish at five.',
             'Говорящий рассказывает о рабочем дне. Во сколько он заканчивает работу? Напишите цифрой.',
             ['5', 'five'], 'Окончание работы названо после слова finish.',
             'Говорящий: I finish at five. Он заканчивает в пять.')
    k.dialogue(['Anna: What time do you start work?', 'Tom: I start at eight.', 'Anna: And when do you finish?',
                'Tom: At four.'],
               'Во сколько Том заканчивает работу? Напишите цифрой.', ['4', 'four'],
               'Ответ Тома на вопрос о конце работы.',
               'Том отвечает на вопрос When do you finish? словами At four.')
    k.read('Hi Ben, our team meeting is on Tuesday at ten. We meet every week. See you there, Laura',
           'What day is the team meeting? Write the day.', ['Tuesday', 'on Tuesday'],
           'День называется после слов meeting is on.', 'Laura пишет: meeting is on Tuesday. Встреча по вторникам.')
    k.read('Tom goes to the gym on Monday, Wednesday and Friday.',
           'Does Tom go to the gym on Tuesday? Write yes or no.', ['no'], 'Вторника нет среди названных дней.',
           'Tuesday нет среди дней: Monday, Wednesday and Friday. Ответ no.')
    k.translate('Я начинаю работу в девять. Начните с I start work.', ['I start work at nine', 'I start work at 9'],
                'Время называется с предлогом at.', 'I start work at nine. Перед точным временем используется at.')
    k.translate('Он не работает по субботам. Начните с He.',
                ["He doesn't work on Saturdays", 'He does not work on Saturdays', 'He doesn’t work on Saturdays'],
                'После doesn’t глагол без -s.', "He doesn't work on Saturdays. После doesn't глагол work без -s.")
    k.write('Друг спрашивает: “What time do you get up?” Ответьте: «Я встаю в семь.»',
            ['I get up at seven', 'I get up at 7'], 'Get up — вставать, перед временем нужен at.',
            'I get up at seven. Get up — встать с постели.',
            review=('Коллега спрашивает: “When do you get up?” Ответьте: «Я встаю в семь.» '
                    'Напишите полное предложение: ___', 'I get up at seven. Get up — встать с постели.'))
    k.write('Коллега спрашивает: “Do you work on Saturdays?” Ответьте: «Нет, не работаю.»',
            ["No, I don't", 'No, I do not', 'No, I don’t'], 'Нужны No и вспомогательный глагол с not.',
            "No, I don't. В кратком ответе повторяется do, а глагол work не нужен.")
    k.relay('Турист не видит табличку. На табличке:\nOpen: Monday to Friday, 8:00 to 17:00\n'
            'Closed: Saturday and Sunday\n\nСкажите ему по-английски, что в субботу закрыто. Начните с It is closed.',
            ['It is closed on Saturday', "It's closed on Saturday", 'It is closed on Saturdays',
             "It's closed on Saturdays"],
            'Возьмите слово closed с таблички.', 'It is closed on Saturday. В субботу закрыто.')
    k.listen('Anna gets up at six. She starts work at seven.',
             'Анна рассказывает о своём утре. Во сколько она начинает работу? Напишите цифрой.', ['7', 'seven'],
             'Начало работы названо после слова starts.', 'Анна говорит: She starts work at seven. Работа начинается в семь.',
             transfer=True)
    k.read('On Saturday Ravi sleeps until nine, plays football at eleven and sees friends at three.',
           'What does Ravi do at eleven? Write two words.', ['plays football'], 'Найдите время eleven.',
           'Ravi plays football at eleven. Он играет в футбол в одиннадцать.', transfer=True)
    k.write('Новая коллега спрашивает: “When do you have lunch?” Ответьте: «Я обедаю в двенадцать.»',
            ['I have lunch at twelve', 'I have lunch at 12'], 'Обедать — have lunch, время называется с at.',
            'I have lunch at twelve. Have lunch — обедать.', transfer=True)
    k.dialogue(['Anna: Is the office open on Saturday?', 'Tom: No, it isn’t. It opens on Monday at eight.',
                'Anna: Thanks!'],
               'Когда снова откроется офис? Напишите день.', ['Monday', 'on Monday'],
               'Том называет день после слов It opens on.', 'Том говорит: It opens on Monday. Офис откроется в понедельник.',
               transfer=True)
    k.apply(units, GOAL, RULE, DESCRIPTORS, MODEL)
