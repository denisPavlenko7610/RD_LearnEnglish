from UnitKit import Kit

GOAL = 'Назвать свои контакты, записаться на приём или забронировать столик и попросить повторить.'

RULE = (
    'Can you …? — простая просьба. Spell значит назвать слово по буквам, repeat — повторить. После can глагол идёт '
    'без to. What’s your phone number? — «Какой у вас номер телефона?» Номер называют по цифрам, а дату — '
    'с днём недели: Monday, 5 May. Для русскоязычных: в адресе электронной почты @ читают at, а точку — dot; '
    'после can нет to.'
    '\n\nCan you spell your name? — Можете назвать имя по буквам?\n'
    'Can you repeat that, please? — Можете повторить, пожалуйста?'
)

MODEL = 'Can you repeat that, please?'

DESCRIPTORS = (
    'a1.interaction.information',
    'a1.interaction.transactions',
    'a1.listening.short-statements',
    'a1.reading.messages',
    'a1.writing.messages',
    'a1.mediation.relay',
)


def extend_contact_details(units):
    k = Kit('a1.contact-details', 6)
    k.lex('phone number', 'номер телефона', 'expressions',
          'What is your ___? — 07700 900123. (Какой у вас номер телефона? Два слова. Начните с p.)',
          'Please write your ___ on the form. (Напишите номер телефона в форме. Два слова. Начните с p.)',
          'Phone number — номер телефона. Номер называют по цифрам: zero seven seven…',
          answers=['phone number', 'telephone number'])
    k.lex('email address', 'адрес электронной почты', 'expressions',
          'Can I have your ___, please? (Можно ваш адрес электронной почты? Два слова. Начните с e.)',
          'I will send you the form to your ___. (Я пришлю форму на ваш адрес электронной почты. Два слова. Начните с e.)',
          'Email address — адрес электронной почты. В нём @ читают at, а точку — dot.')
    k.lex('address', 'адрес', 'words',
          'What is your home ___? (Какой у вас домашний адрес? Начните с a.)',
          'Please write your ___ in the box. (Напишите ваш адрес в этой графе. Начните с a.)',
          'Address — адрес места жительства. Email address — адрес электронной почты.')
    k.lex('postcode', 'почтовый индекс', 'words',
          'What is your ___? — SW1A 1AA. (Какой у вас почтовый индекс? Начните с p.)',
          'I need your ___ for the delivery. (Мне нужен ваш почтовый индекс для доставки. Начните с p.)',
          'Postcode — почтовый индекс в Великобритании. В США: zip code.', answers=['postcode', 'zip code'])
    k.lex('date of birth', 'дата рождения', 'expressions',
          'What is your ___? — 5 May 1990. (Какова ваша дата рождения? Три слова. Начните с d.)',
          'Please write your name and ___. (Напишите имя и дату рождения. Три слова. Начните с d.)',
          'Date of birth — дата рождения. В анкетах часто сокращают: DOB.')
    k.lex('call', 'звонить', 'words',
          'I will ___ you tomorrow. (Я позвоню вам завтра. Начните с c.)',
          'Please ___ the office after nine. (Позвоните в офис после девяти. Начните с c.)',
          'Call — звонить. Call me — позвони мне, предлог to не нужен.', answers=['call', 'phone', 'ring'])
    k.lex('again', 'ещё раз', 'words',
          'Can you say that ___, please? (Можете сказать это ещё раз? Начните с a.)',
          'Please call ___ tomorrow. (Пожалуйста, позвоните ещё раз завтра. Начните с a.)',
          'Again — ещё раз, снова.')
    k.lex('slowly', 'медленно', 'words',
          'Could you speak more ___, please? (Говорите, пожалуйста, медленнее. Начните с s.)',
          'Please write it down ___. (Пожалуйста, записывайте медленно. Начните с s.)',
          'Slowly — медленно. Slow — медленный, а slowly — наречие: speak slowly.')
    k.lex('pardon', 'простите? (переспросить)', 'words',
          '___? I did not hear your name. (Простите? Я не расслышал ваше имя. Начните с p.)',
          'A: It is seven five two. B: ___? A: Seven, five, two. (Б: Простите? Начните с p.)',
          'Pardon? — вежливая просьба повторить, если вы не расслышали. Можно сказать и Sorry?',
          answers=['pardon', 'sorry'])
    k.lex('dot', 'точка (в адресе)', 'words',
          'My email is anna at mail ___ com. (Мой адрес: anna@mail.com. Начните с d.)',
          'In an email address, we say “at” for @ and “___” for the point. (Точку в адресе читают так. Начните с d.)',
          'Dot — точка в адресе: mail dot com. Знак @ читают at.')
    k.lex('book', 'бронировать', 'words',
          'I would like to ___ a table for tonight. (Я хочу забронировать столик на вечер. Начните с b.)',
          'You can ___ online or by phone. (Забронировать можно онлайн или по телефону. Начните с b.)',
          'Book — бронировать, записываться: book a table, book a room.', answers=['book', 'reserve'])
    k.lex('a table for two', 'столик на двоих', 'expressions',
          'Good evening. I’d like ___, please. (Добрый вечер. Мне нужен столик на двоих. Четыре слова. Начните с a.)',
          'Customer: ___ at eight. Host: Of course. (Клиент: Столик на двоих на восемь. Четыре слова. Начните с a.)',
          'A table for two — столик на двоих. Число называют через for: a table for four.')

    k.choice('What ___ your phone number?', 'is', ['are', 'do', 'does'], 'Number — один предмет.',
             'What is your phone number? После what в вопросе с be стоит is.')
    k.choice('Can you ___ that, please?', 'repeat', ['repeats', 'repeating', 'to repeat'],
             'После can глагол без to и без -s.', 'Can you repeat that? После can глагол стоит в начальной форме.')
    k.cloze('My email is anna ___ mail dot com. (В адресе: anna@mail.com.)', ['at'], 'Так читают знак @.',
            'At — так читают @ в адресе: anna at mail dot com.',
            review=('Her email is tom ___ work dot com. (tom@work.com.)',
                    'At — так читают @ в адресе: tom at work dot com.'))
    k.cloze('The appointment is ___ Tuesday at ten. (Запись на вторник в десять.)', ['on'],
            'Перед днём недели нужен предлог.', 'On Tuesday — во вторник. Перед днями недели используется on.',
            review=('My lesson is ___ Friday at four. (Урок в пятницу в четыре.)',
                    'On Friday — в пятницу. Перед днями недели используется on.'))
    k.assemble('Спросите: «Какой у вас номер телефона?»', ["What's your phone number?", 'What is your phone number?'],
               'Начните с What’s.', "What's your phone number? Вопрос о номере телефона.")
    k.assemble('Попросите: «Можно ваш адрес электронной почты?»', ['Can I have your email address?'],
               'Начните с Can I have.', 'Can I have your email address? — вежливая просьба.')
    k.assemble('Скажите: «Мне нужен столик на двоих.»', ['I need a table for two.'], 'Начните с I need.',
               'I need a table for two. Перед table нужен артикль a.')
    k.fix('Can you to repeat that? Исправьте фразу.', ['Can you repeat that'], 'После can нет to.',
          'Can you repeat that? После can глагол стоит без to.')
    k.fix('My name are Anna. Исправьте форму be.', ['My name is Anna'], 'Name — один предмет.',
          'My name is Anna. С одним предметом используется is.')
    k.read('Booking form\nName: Ruth Green\nPhone: 07700 900123\nDate: Friday, 12 June\nTime: 7 p.m.',
           'What day is the booking? Write the day.', ['Friday', 'on Friday'], 'Найдите строку Date.',
           'В строке Date указано Friday, 12 June. Бронь на пятницу.')
    k.read('Hi, this is Sam. Please call me on 07700 900456 after six. Thanks!',
           'When should you call Sam? Write two words.', ['after six', 'after 6'], 'Время названо после слова after.',
           'Sam пишет: call me after six. Звонить нужно после шести.')
    k.listen('My name is Rita Brown. Please call me on Friday.',
             'Звонившая оставляет сообщение. Когда ей перезвонить? Напишите день.', ['Friday', 'on Friday'],
             'День назван в конце сообщения.', 'Говорящая: call me on Friday. Перезвонить нужно в пятницу.')
    k.dialogue(['Clerk: Hello. What is your name?', 'You: Anna Cole.', 'Clerk: How do you spell Cole?',
                'You: C-O-L-E.'],
               'Какую фамилию называет Anna? Напишите одно слово.', ['Cole'], 'Фамилия стоит после имени Anna.',
               'Anna называет фамилию Cole и затем читает её по буквам: C-O-L-E.')
    k.read('Hello Mr Park, your appointment is on Monday at nine thirty. Please bring your ID. Reception',
           'What time is the appointment? Write the time with a colon.', ['9:30', '09:30', '9.30'],
           'Время названо после слов on Monday at.', 'Appointment is at nine thirty — запись на 9:30.')
    k.translate('Можете повторить, пожалуйста? Начните с Can you.',
                ['Can you repeat that, please', 'Can you repeat that please'], 'После can глагол без to.',
                'Can you repeat that, please? — вежливая просьба повторить.')
    k.translate('Какой у вас адрес электронной почты? Начните с What.',
                ["What's your email address", 'What is your email address'], 'Нужен вопрос с be.',
                'What is your email address? — вопрос об адресе электронной почты.')
    k.write('Администратор спрашивает: “Which day do you want?” Ответьте: «В пятницу, пожалуйста.»',
            ['Friday, please', 'On Friday, please', 'Friday please', 'On Friday please'],
            'Назовите день и добавьте please.', 'Friday, please. Вежливый короткий ответ с please.',
            review=('Врач спрашивает: “What day is good for you?” Ответьте: «В пятницу, пожалуйста.» Напишите: ___',
                    'Friday, please. Вежливый короткий ответ с please.'))
    k.write('Вы звоните в ресторан. Скажите: «Я хочу забронировать столик на пятницу.» Начните с I would like to book.',
            ['I would like to book a table for Friday'], 'Столик на пятницу — a table for Friday.',
            'I would like to book a table for Friday. For показывает, на какой день столик.')
    k.relay('Пациент не видит карточку. На карточке: Dr Smith, Monday 9:00\n\n'
            'Скажите ему по-английски, когда запись. Начните с Your appointment is on.',
            ['Your appointment is on Monday at nine', 'Your appointment is on Monday at 9',
             'Your appointment is on Monday at 9:00'],
            'Возьмите день и время с карточки.', 'Your appointment is on Monday at nine. On — перед днём, at — перед временем.')
    k.listen('Hello, this is Tom Green. Please call me back after five.',
             'Том оставляет сообщение. После какого времени ему можно перезвонить? Напишите цифрой.', ['5', 'five'],
             'Время названо после слова after.', 'Говорящий: call me back after five. Перезвонить можно после пяти.',
             transfer=True)
    k.read('Form\nName: Li Wei\nCity: Leeds\nPhone: 07700 900789\nEmail: liwei@mail.com',
           'What is Li Wei’s email address? Write the address.', ['liwei@mail.com'], 'Найдите строку Email.',
           'В строке Email указано liwei@mail.com.', transfer=True)
    k.write('Вы записываетесь к врачу. Скажите: «Мне нужна запись на среду.» Начните с I need an appointment.',
            ['I need an appointment for Wednesday', 'I need an appointment on Wednesday'],
            'Перед appointment нужен артикль an.', 'I need an appointment for Wednesday. An стоит перед гласным звуком.',
            transfer=True)
    k.dialogue(['You: Can I book a table for two?', 'Host: Sorry, we are full on Friday. Is Saturday OK?',
                'You: Yes, Saturday is fine.'],
               'На какой день они забронируют столик? Напишите день.', ['Saturday', 'on Saturday'],
               'Вы соглашаетесь на день, который предлагает сотрудник.',
               'Вы говорите: Saturday is fine. Столик забронирован на субботу.', transfer=True)
    k.apply(units, GOAL, RULE, DESCRIPTORS, MODEL)
