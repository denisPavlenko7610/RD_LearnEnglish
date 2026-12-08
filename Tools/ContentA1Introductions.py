from UnitKit import Kit

GOAL = 'Представиться, спросить имя и профессию, сказать, откуда вы, и представить коллегу.'

RULE = (
    'Для I используйте am, для he/she/it — is, для you/we/they — are. В вопросе be стоит перед подлежащим: '
    'Are you ready? Where are you from? — «Откуда вы?». Перед профессией нужен артикль: a teacher, an engineer. '
    'Притяжательные слова: my, your, his, her. Для русскоязычных: be обязателен — I am a teacher, а не «I teacher».'
    '\n\nI am an engineer. — Я инженер.\nAre you ready? — Вы готовы?'
)

MODEL = 'Hello, I am Anna. Nice to meet you.'

DESCRIPTORS = (
    'a1.interaction.conversation',
    'a1.production.self-description',
    'a1.listening.short-statements',
    'a1.reading.messages',
    'a1.writing.messages',
    'a1.mediation.relay',
)


def extend_introductions(units):
    k = Kit('a1.introductions', 5)
    k.lex('first name', 'личное имя', 'expressions',
          'What is your ___? — Anna. (Как ваше имя? Два слова. Начните с f.)',
          'Please write your ___ in the first box. (Напишите ваше имя в первой строке. Два слова. Начните с f.)',
          'First name — личное имя. Surname — фамилия.')
    k.lex('surname', 'фамилия', 'words',
          'My ___ is Brown. (Моя фамилия Браун. Начните с s.)',
          'Please write your first name and your ___. (Напишите имя и фамилию. Начните с s.)',
          'Surname — фамилия. Можно сказать и family name.', answers=['surname', 'family name'])
    k.lex('job', 'работа, профессия', 'words',
          'What is your ___? — I am a nurse. (Кем вы работаете? Начните с j.)',
          'I like my ___ because I help people. (Мне нравится моя работа, потому что я помогаю людям. Начните с j.)',
          'Job — работа, профессия. What is your job? — Кем вы работаете?')
    k.lex('teacher', 'учитель, учительница', 'words',
          'My sister is a ___ at a school. (Моя сестра — учительница в школе. Начните с t.)',
          'The ___ is in the classroom. (Учитель в классе. Начните с t.)',
          'Teacher — человек, который преподаёт. Перед профессией нужен артикль: a teacher.')
    k.lex('nurse', 'медсестра, медбрат', 'words',
          'She is a ___ in a hospital. (Она медсестра в больнице. Начните с n.)',
          'The ___ helps the doctor. (Медсестра помогает врачу. Начните с n.)',
          'Nurse — медсестра или медбрат. Перед профессией нужен артикль: a nurse.')
    k.lex('manager', 'руководитель, менеджер', 'words',
          'Ask the ___ about your schedule. (Спросите руководителя о графике. Начните с m.)',
          'The new ___ starts on Monday. (Новый руководитель начинает в понедельник. Начните с m.)',
          'Manager — человек, который руководит командой или отделом.')
    k.lex('student', 'студент, учащийся', 'words',
          'I am a ___ at a language school. (Я учусь в языковой школе. Начните с s.)',
          'Every ___ has a card. (У каждого студента есть карта. Начните с s.)',
          'Student — человек, который учится.')
    k.lex('colleague', 'коллега', 'words',
          'This is my ___, Anna. We work together. (Это моя коллега Анна. Начните с c.)',
          'My ___ helps me with new tasks. (Мой коллега помогает мне с новыми задачами. Начните с c.)',
          'Colleague — человек, с которым вы работаете.')
    k.lex('country', 'страна', 'words',
          'Spain is a ___ in Europe. (Испания — страна в Европе. Начните с c.)',
          'Which ___ are you from? (Из какой вы страны? Начните с c.)',
          'Country — страна. Названия стран пишутся с большой буквы: Spain, Poland.')
    k.lex('nice to meet you', 'приятно познакомиться', 'expressions',
          'Hello, I am Tom. ___ (Рад познакомиться. Четыре слова. Начните с n.)',
          'Anna: This is Mark. — Mark: Hello, Anna. ___ (Приятно познакомиться. Четыре слова. Начните с n.)',
          'Nice to meet you — вежливая фраза при знакомстве. Ответ: Nice to meet you too.')
    k.lex('what do you do', 'чем вы занимаетесь', 'expressions',
          'A: ___? B: I am a teacher. (А: Чем вы занимаетесь? Четыре слова. Начните с w.)',
          'At a party, people ask: “___?” (На вечеринке спрашивают: «Чем вы занимаетесь?» Четыре слова. Начните с w.)',
          'What do you do? — вопрос о профессии, а не о том, что человек делает сейчас. Ответ: I am a …')
    k.lex('this is', 'это (при представлении)', 'expressions',
          '___ my colleague, Anna. (Это моя коллега Анна. Два слова. Начните с t.)',
          '___ Tom. He is from Canada. (Это Том. Он из Канады. Два слова. Начните с t.)',
          'This is … — так представляют человека, который рядом с вами.')

    k.choice('Where ___ you from?', 'are', ['is', 'am', 'do'], 'Подлежащее you, нужна форма be.',
             'Where are you from? После where в вопросе с be глагол стоит перед подлежащим: are you.')
    k.choice('Anna is my colleague. ___ job is support.', 'Her', ['She', 'His', 'Hers'],
             'Нужно притяжательное слово перед job.',
             'Her job — её работа. She — «она», а her показывает, кому принадлежит работа.')
    k.cloze('I am ___ engineer. (Я инженер.)', ['an'], 'Следующее слово начинается с гласного звука.',
            'An engineer: an стоит перед гласным звуком.',
            review=('She is ___ electrician. (Она электрик.)', 'An electrician: electrician начинается с гласного звука, поэтому an.'))
    k.cloze('We ___ from Spain.', ['are'], 'Подлежащее we.',
            'We are from Spain. С we, you и they используется are.',
            review=('They ___ from Poland.', 'They are from Poland. С they используется are.'))
    k.assemble('Спросите: «Откуда вы?»', ['Where are you from?'], 'Начните с Where are.',
               'Where are you from? — вопрос о стране или городе. Be стоит перед you.')
    k.assemble('Скажите: «Приятно познакомиться.»', ['Nice to meet you.'], 'Начните со слова Nice.',
               'Nice to meet you. — вежливая фраза при знакомстве.')
    k.fix('I am teacher. Добавьте пропущенное слово.', ['I am a teacher'], 'Перед профессией нужен артикль.',
          'I am a teacher. В русском артикля нет, а в английском перед названием профессии нужен a или an.')
    k.fix('He are from Italy. Исправьте форму be.', ['He is from Italy'], 'Для he нужна форма is.',
          'He is from Italy. С he, she и it используется is.')
    k.listen('My name is Maria. I am from Poland. I am a nurse.',
             'Мария представляется. Из какой она страны? Напишите страну.', ['Poland'],
             'Страна названа после слов I am from.', 'Мария говорит: I am from Poland. Страна — Poland.')
    k.read('Hi! I am Sam. I live in Leeds. I am a driver.', 'Where does Sam live? Write the city.',
           ['Leeds', 'in Leeds'], 'Город назван после слов I live in.', 'Sam says: I live in Leeds. Он живёт в Лидсе.')
    k.read('Name: Omar Hassan\nJob: driver\nCity: Bristol', 'What is Omar’s job? Write one word.', ['driver'],
           'Найдите строку Job.', 'В строке Job написано driver — Омар водитель.')
    k.dialogue(['Anna: Hello, I am Anna. Are you the new designer?', 'Tom: Yes, I am. My name is Tom.',
                'Anna: Nice to meet you, Tom.'],
               'What is Tom’s job? Write one word.', ['designer', 'a designer'],
               'Анна спрашивает о должности, Том отвечает Yes, I am.',
               'Анна спрашивает: Are you the new designer? Том отвечает: Yes, I am. Значит, он дизайнер.')
    k.translate('Меня зовут Тим. Начните с My name.', ['My name is Tim'], 'Здесь нужна форма is.',
                'My name is Tim. My — «мой», name is — «имя есть»: be обязателен.')
    k.translate('Я из Испании.', ['I am from Spain', "I'm from Spain"], 'Нужны be и from.',
                'I am from Spain. Сокращённая форма: I’m from Spain.')
    k.write('Коллега спрашивает: “What is your job?” Ответьте: «Я врач.» Используйте doctor.',
            ['I am a doctor', "I'm a doctor"], 'Перед doctor нужен артикль a.',
            'I am a doctor. Артикль a нужен перед названием профессии.',
            review=('Новый сосед спрашивает: “What do you do?” Ответьте: «Я врач.» Напишите полное предложение: ___',
                    'I am a doctor. Артикль a нужен перед названием профессии.'))
    k.write('Представьте коллегу: «Это моя коллега Анна.» Начните с This is.',
            ['This is my colleague Anna', 'This is my colleague, Anna'], 'Перед colleague нужно слово my.',
            'This is my colleague Anna. This is вводит человека, my показывает, чья это коллега.')
    k.relay('Гость не видит табличку. На табличке:\nManager: Ms Lee\n\n'
            'Скажите ему по-английски, кто менеджер. Начните с The manager is.',
            ['The manager is Ms Lee'], 'Возьмите имя с таблички.', 'The manager is Ms Lee. Be связывает менеджера и имя.')
    k.dialogue(['Guest: Hello. Are you the manager?', 'You: No, I am a developer.',
                'Guest: Oh, sorry. Who is the manager?'],
               'Вы знаете, что менеджер — Ms Lee, женщина. Допишите ответ: ___ is the manager. (Она — менеджер.)',
               ['She'], 'Ms Lee — женщина, нужно местоимение she.',
               'She is the manager. Для женщины вместо имени используют she.', transfer=True)
    k.read('Name: Lucia Torres\nJob: nurse\nCity: Madrid', 'What is Lucia’s job? Write one word.', ['nurse'],
           'Найдите строку Job.', 'В строке Job написано nurse.', transfer=True)
    k.write('Новая коллега спрашивает: “Where are you from?” Ответьте: «Я из Италии.»',
            ['I am from Italy', "I'm from Italy"], 'Нужны be и from.',
            'I am from Italy. Названия стран пишутся с большой буквы.', transfer=True)
    k.listen('Hello, I am Peter. I am a teacher from Canada.',
             'Питер представляется. Кем он работает? Напишите одно слово.', ['teacher', 'a teacher'],
             'Профессия названа после слов I am a.', 'Питер говорит: I am a teacher. Профессия — teacher.',
             transfer=True)
    k.apply(units, GOAL, RULE, DESCRIPTORS, MODEL)
