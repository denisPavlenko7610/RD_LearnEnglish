from UnitKit import Kit

WORK_DESCRIPTORS = (
    'a1.interaction.information',
    'a1.listening.short-statements',
    'a1.reading.messages',
    'a1.writing.messages',
    'a1.mediation.relay',
    'a1.vocabulary.range',
)


def build_workplace(units):
    k = Kit('a1.workplace', 1)
    k.lex('desk', 'рабочий стол', 'words',
          'My laptop is on my ___. (Мой ноутбук на моём рабочем столе. Начните с d.)',
          'Please put the files on my ___. (Пожалуйста, положите файлы на мой стол. Начните с d.)',
          'Desk — рабочий стол. Table — стол вообще.')
    k.lex('computer', 'компьютер', 'words',
          'I work on a ___ all day. (Я целый день работаю за компьютером. Начните с c.)',
          'My ___ is slow today. (Мой компьютер сегодня тормозит. Начните с c.)',
          'Computer — компьютер. On a computer — за компьютером.')
    k.lex('printer', 'принтер', 'words',
          'The ___ is next to the door. (Принтер стоит у двери. Начните с p.)',
          'There is no paper in the ___. (В принтере нет бумаги. Начните с p.)',
          'Printer — принтер. Глагол print — печатать.')
    k.lex('meeting', 'рабочая встреча, совещание', 'words',
          'I have a ___ at ten. (У меня встреча в десять. Начните с m.)',
          'The team ___ is on Tuesday. (Командное совещание во вторник. Начните с m.)',
          'Meeting — рабочая встреча, совещание. Have a meeting — иметь встречу.')
    k.lex('email', 'электронное письмо', 'words',
          'I will send you an ___ today. (Я пришлю вам письмо сегодня. Начните с e.)',
          'Please read my ___ before the meeting. (Прочитайте моё письмо до встречи. Начните с e.)',
          'Email — электронное письмо. Перед гласным звуком нужен an: an email.')
    k.lex('file', 'файл, документ', 'words',
          'Can you send me the ___, please? (Можете прислать мне файл? Начните с f.)',
          'I cannot open the ___. (Я не могу открыть файл. Начните с f.)',
          'File — файл, документ.')
    k.lex('notebook', 'блокнот, тетрадь', 'words',
          'I write the date in my ___. (Я записываю дату в блокнот. Начните с n.)',
          'She has a pen and a ___. (У неё ручка и блокнот. Начните с n.)',
          'Notebook — блокнот, тетрадь для записей.')
    k.lex('office', 'офис', 'words',
          'I work in an ___ in the city centre. (Я работаю в офисе в центре города. Начните с o.)',
          'The ___ opens at nine. (Офис открывается в девять. Начните с o.)',
          'Office — офис. In the office — в офисе.')
    k.lex('help', 'помогать, помощь', 'words',
          'Can you ___ me, please? (Можете мне помочь, пожалуйста? Начните с h.)',
          'I need some ___ with this form. (Мне нужна помощь с этой формой. Начните с h.)',
          'Help — помогать и помощь. Help me — помогите мне, без to.')
    k.lex('send', 'посылать, отправлять', 'words',
          'Please ___ me the file. (Пожалуйста, пришлите мне файл. Начните с s.)',
          'I will ___ you the address by email. (Я пришлю вам адрес по почте. Начните с s.)',
          'Send — посылать. Send me — пришлите мне; send an email — отправить письмо.')
    k.lex('print', 'печатать, распечатывать', 'words',
          'Can I ___ this page here? (Можно распечатать эту страницу здесь? Начните с p.)',
          'Please ___ two copies. (Пожалуйста, распечатайте две копии. Начните с p.)',
          'Print — печатать, распечатывать.')
    k.lex('meeting room', 'переговорная', 'expressions',
          'The team is in the ___. (Команда в переговорной. Два слова. Начните с m.)',
          'Is the ___ free at three? (Переговорная свободна в три? Два слова. Начните с m.)',
          'Meeting room — переговорная комната.')

    k.choice('Can you ___ me, please?', 'help', ['helps', 'helping', 'to help'], 'После can глагол без to и без -s.',
             'Can you help me? После can глагол стоит в начальной форме.')
    k.choice('There ___ a printer in the office.', 'is', ['are', 'be', 'do'], 'Printer — один предмет.',
             'There is a printer. С одним предметом используется there is.')
    k.cloze('I have a meeting ___ ten o’clock. (В десять.)', ['at'], 'Перед точным временем нужен предлог.',
            'At ten o’clock — в десять часов. Перед точным временем используется at.',
            review=('The lesson starts ___ nine. (Урок начинается в девять.)',
                    'At nine — в девять. Перед точным временем используется at.'))
    k.cloze('Can you send ___ the file? (Можете прислать мне файл?)', ['me'], 'Нужно местоимение «мне».',
            'Send me the file — пришлите мне файл. Me — форма местоимения I после глагола.',
            review=('Please give ___ the notebook. (Пожалуйста, дайте мне блокнот.)',
                    'Give me the notebook — дайте мне блокнот. Me — форма местоимения I после глагола.'))
    k.assemble('Попросите: «Можете помочь мне, пожалуйста?»', ['Can you help me, please?'], 'Начните с Can you.',
               'Can you help me, please? — вежливая просьба о помощи.')
    k.assemble('Скажите: «Мне нужна ручка.»', ['I need a pen.'], 'Начните с I need.',
               'I need a pen. Перед pen нужен артикль a.')
    k.assemble('Спросите: «Где переговорная?»', ['Where is the meeting room?'], 'Начните с Where is.',
               'Where is the meeting room? В вопросе с be глагол стоит перед подлежащим.')
    k.fix('Can you to help me? Исправьте фразу.', ['Can you help me'], 'После can нет to.',
          'Can you help me? После can глагол стоит без to.')
    k.fix('I need pen. Добавьте пропущенное слово.', ['I need a pen'], 'Перед pen нужен артикль.',
          'I need a pen. Перед исчисляемым предметом в единственном числе нужен a или an.')
    k.translate('У меня встреча в десять. Начните с I have.', ['I have a meeting at ten', 'I have a meeting at 10'],
                'Перед точным временем нужен at.', 'I have a meeting at ten. Have a meeting — иметь встречу.')
    k.translate('Можете прислать мне файл? Начните с Can you.', ['Can you send me the file'],
                'После can глагол без to.', 'Can you send me the file? Send me — пришлите мне.')
    k.write('Коллега просит: “Can you print this?” Ответьте: «Да, конечно.»',
            ['Yes, of course', 'Yes of course', 'Of course'], 'Of course — конечно.',
            'Yes, of course. Of course — вежливое согласие.',
            review=('Менеджер просит: “Can you help me?” Ответьте: «Да, конечно.» Напишите: ___',
                    'Yes, of course. Of course — вежливое согласие.'))
    k.write('Попросите коллегу: «Пожалуйста, пришлите мне письмо.» Начните с Please.',
            ['Please send me an email'], 'Перед email нужен an.', 'Please send me an email. An стоит перед гласным звуком.')
    k.relay('Гость не видит табличку. На табличке: Meeting room 2 — second floor\n\n'
            'Скажите ему по-английски, где переговорная 2. Начните с Meeting room 2 is.',
            ['Meeting room 2 is on the second floor'], 'Возьмите этаж с таблички.',
            'Meeting room 2 is on the second floor. Перед этажом используется on.')
    k.read('Notice: The printer is not working today. Please use the printer in room 5.',
           'Where can you print today? Write the room number in digits.', ['5', 'room 5'],
           'Найдите слова use the printer in.', 'Notice говорит: use the printer in room 5. Печатать можно в комнате 5.')
    k.read('Hi Tom, the team meeting is on Wednesday at nine in the meeting room. Please bring your notebook. Anna',
           'What should Tom bring? Write one word.', ['notebook', 'a notebook', 'his notebook'],
           'Найдите слова please bring.', 'Anna просит: bring your notebook. Нужно принести блокнот.')
    k.read('Subject: Files\nHi, I am in the office on Monday and Tuesday. Please send me the files by Monday. Thanks, Eva',
           'When must Eva get the files? Write the day.', ['Monday', 'by Monday'], 'Срок назван после слова by.',
           'Eva просит: send me the files by Monday. Файлы нужны не позже понедельника.')
    k.listen('The meeting is at ten in the meeting room.',
             'Коллега напоминает о встрече. Во сколько встреча? Напишите цифрой.', ['10', 'ten'],
             'Время названо после слова at.', 'Говорящий: The meeting is at ten. Встреча в десять.')
    k.dialogue(['Anna: Can you help me with the printer?', 'Tom: Sure. What is the problem?',
                'Anna: There is no paper.'],
               'Чего нет в принтере? Напишите одно слово.', ['paper'], 'Ответ Анны на вопрос о проблеме.',
               'Анна говорит: There is no paper. В принтере нет бумаги.')
    k.dialogue(['Boss: Is the report ready?', 'You: Not yet. I need one more hour.', 'Boss: OK, send it by three.'],
               'К какому времени нужно прислать отчёт? Напишите цифрой.', ['3', 'three'],
               'Срок назван после слова by.', 'Руководитель говорит: send it by three. Отчёт нужен к трём.')
    k.listen('Please send the file to Anna by Friday.',
             'Коллега просит прислать файл. Кому нужно его отправить? Напишите имя.', ['Anna'],
             'Имя названо после слова to.', 'Говорящий: send the file to Anna. Файл нужно отправить Анне.',
             transfer=True)
    k.read('Office notice\nThe printer is in room 3.\nThe meeting room is in room 7.\nThe kitchen is in room 9.',
           'Which room is the meeting room? Write the number in digits.', ['7', 'room 7'],
           'Найдите строку meeting room.', 'The meeting room is in room 7. Переговорная в комнате 7.', transfer=True)
    k.write('Коллега спрашивает: “Where is the meeting?” Ответьте: «В переговорной.» Начните с It is in the.',
            ['It is in the meeting room'], 'Место называют после in the.',
            'It is in the meeting room. In the meeting room — в переговорной.', transfer=True)
    k.dialogue(['You: Can you send me the file?',
                'Colleague: Sorry, I am out of the office today. I can send it tomorrow.', 'You: OK, thanks.'],
               'Когда коллега пришлёт файл? Напишите одно слово.', ['tomorrow'],
               'Коллега называет день после слов I can send it.',
               'Коллега говорит: I can send it tomorrow. Файл придёт завтра.', transfer=True)
    k.create(units, 'A1', 'Рабочее место и помощь',
             'Назвать вещи на рабочем месте, попросить о помощи и понять простую просьбу коллеги.', (
                 'Can you help me? — просьба о помощи; Can you send me the file? — просьба что-то сделать. Please и '
                 'thanks делают просьбу вежливой. I need … — «мне нужно …», I have a meeting — «у меня встреча». '
                 'Для русскоязычных: перед исчисляемым предметом нужен артикль (a computer), а после can глагол '
                 'стоит без to.'
                 '\n\nCan you help me, please? — Можете мне помочь, пожалуйста?\nI need a pen. — Мне нужна ручка.'),
             WORK_DESCRIPTORS, 'Can you help me with this email, please?')


def build_work_messages(units):
    k = Kit('a1.work-messages', 1)
    k.lex('message', 'сообщение', 'words',
          'I will send you a ___ later. (Я пришлю вам сообщение позже. Начните с m.)',
          'Please read my ___ about the meeting. (Прочитайте моё сообщение о встрече. Начните с m.)',
          'Message — сообщение. Send a message — отправить сообщение.')
    k.lex('report', 'отчёт', 'words',
          'The ___ is ready. (Отчёт готов. Начните с r.)',
          'Please send me the ___ by Friday. (Пришлите мне отчёт до пятницы. Начните с r.)',
          'Report — отчёт.')
    k.lex('reply', 'отвечать', 'words',
          'Please ___ to this email today. (Пожалуйста, ответьте на это письмо сегодня. Начните с r.)',
          'I will ___ tomorrow. (Я отвечу завтра. Начните с r.)',
          'Reply — отвечать. Reply to an email — ответить на письмо; после reply нужен предлог to.')
    k.lex('attach', 'прикреплять', 'words',
          'I ___ the file to this email. (Я прикрепляю файл к этому письму. Начните с a.)',
          'Please ___ your photo to the form. (Пожалуйста, прикрепите фото к форме. Начните с a.)',
          'Attach — прикреплять. Attached — во вложении.')
    k.lex('today', 'сегодня', 'words',
          'I am in the office ___. (Сегодня я в офисе. Начните с t.)',
          'The meeting is ___ at three. (Встреча сегодня в три. Начните с t.)',
          'Today — сегодня.')
    k.lex('tomorrow', 'завтра', 'words',
          'I can send it ___. (Я могу прислать это завтра. Начните с t.)',
          'See you ___ morning. (Увидимся завтра утром. Начните с t.)',
          'Tomorrow — завтра.')
    k.lex('next week', 'на следующей неделе', 'expressions',
          'The new manager starts ___. (Новый руководитель начинает на следующей неделе. Два слова. Начните с n.)',
          'Let’s meet ___ on Monday. (Давайте встретимся на следующей неделе в понедельник. Два слова. Начните с n.)',
          'Next week — на следующей неделе. Перед next week предлог не нужен.')
    k.lex('this week', 'на этой неделе', 'expressions',
          'I am very busy ___. (Я очень занят на этой неделе. Два слова. Начните с t.)',
          'Is the report ready ___? (Отчёт будет готов на этой неделе? Два слова. Начните с t.)',
          'This week — на этой неделе, без предлога.')
    k.lex('by Friday', 'до пятницы', 'expressions',
          'Please send me the report ___. (Пришлите мне отчёт до пятницы. Два слова. Начните с b.)',
          'I will finish it ___. (Я закончу это к пятнице. Два слова. Начните с b.)',
          'By Friday — не позже пятницы. By показывает срок.')
    k.lex('best wishes', 'с наилучшими пожеланиями', 'expressions',
          'Thanks for your help. ___, Anna (Спасибо за помощь. С наилучшими пожеланиями, Анна. Два слова. Начните с b.)',
          'At the end of an email, you can write “___”. (В конце письма можно написать «С наилучшими пожеланиями». Два слова. Начните с b.)',
          'Best wishes — вежливая концовка письма. Также: best regards.',
          answers=['best wishes', 'best regards', 'kind regards'])
    k.lex('thanks for your help', 'спасибо за помощь', 'expressions',
          '___, Tom. I can do it now. (Спасибо за помощь, Том. Теперь я справлюсь. Четыре слова. Начните с t.)',
          'At the end of the message, write “___”. (В конце сообщения напишите «Спасибо за помощь». Четыре слова. Начните с t.)',
          'Thanks for your help — спасибо за помощь. После for идёт существительное.',
          answers=['thanks for your help', 'thank you for your help'])
    k.lex('out of the office', 'вне офиса', 'expressions',
          'I am ___ on Friday. (В пятницу меня не будет в офисе. Четыре слова. Начните с o.)',
          'She is ___ this week. (На этой неделе её нет в офисе. Четыре слова. Начните с o.)',
          'Out of the office — вне офиса (в отпуске или в командировке).')

    k.choice('Please send me the report ___ Friday.', 'by', ['to', 'at', 'in'], 'Нужно слово «не позже».',
             'By Friday — не позже пятницы. Срок называют после by.')
    k.choice('I ___ call you tomorrow.', 'will', ['am', 'do', 'does'], 'Это обещание о будущем.',
             'I will call you — я позвоню. Will показывает решение или обещание.')
    k.cloze('The meeting is ___ Tuesday. (Встреча во вторник.)', ['on'], 'Перед днём недели нужен предлог.',
            'On Tuesday — во вторник. Перед днями недели используется on.',
            review=('We have a class ___ Thursday. (Занятие в четверг.)',
                    'On Thursday — в четверг. Перед днями недели используется on.'))
    k.cloze('Please reply ___ this email. (Пожалуйста, ответьте на это письмо.)', ['to'],
            'После reply нужен предлог.', 'Reply to this email — ответить на это письмо. После reply ставится to.',
            review=('Can you reply ___ my message? (Можете ответить на моё сообщение?)',
                    'Reply to my message — ответить на моё сообщение. После reply ставится to.'))
    k.assemble('Скажите: «Я пришлю вам файл завтра.»', ['I will send you the file tomorrow.'], 'Начните с I will.',
               'I will send you the file tomorrow. Will — обещание.')
    k.assemble('Попросите: «Пожалуйста, ответьте сегодня.»', ['Please reply today.'], 'Начните с Please.',
               'Please reply today. Please делает просьбу вежливой.')
    k.assemble('Скажите: «Отчёт будет готов в пятницу.»', ['The report will be ready on Friday.'],
               'Начните с The report.', 'The report will be ready on Friday. Перед днём недели используется on.')
    k.fix('I send you the file tomorrow. Исправьте фразу, чтобы это было обещание.',
          ['I will send you the file tomorrow'], 'Для обещания нужно will.',
          'I will send you the file tomorrow. Will показывает обещание о будущем.')
    k.fix('Please send me the file to Friday. Исправьте предлог.', ['Please send me the file by Friday'],
          'Срок называют с другим предлогом.', 'Please send me the file by Friday. By Friday — не позже пятницы.')
    k.translate('Я позвоню вам в десять. Начните с I will.', ['I will call you at ten', 'I will call you at 10'],
                'Нужны will и at.', 'I will call you at ten. Call you — позвоню вам, без to.')
    k.translate('Пожалуйста, пришлите мне отчёт. Начните с Please.', ['Please send me the report'],
                'Начните с Please send.', 'Please send me the report. Send me — пришлите мне.')
    k.write('Коллега пишет: “Can you send the report today?” Ответьте: «Да, пришлю сегодня.» Начните с Yes, I will.',
            ['Yes, I will send it today', 'Yes, I will send the report today'], 'Нужны will и today.',
            'Yes, I will send it today. Will — обещание.')
    k.write('Напишите концовку письма: «Спасибо за помощь.» Начните с Thanks.',
            ['Thanks for your help', 'Thank you for your help'], 'После for идёт существительное.',
            'Thanks for your help. For your help — за вашу помощь.',
            review=('Закончите сообщение коллеге: «Спасибо за помощь.» Напишите: ___',
                    'Thanks for your help. For your help — за вашу помощь.'))
    k.relay('Гость не видит объявление. В объявлении: Meeting: next week, Monday 10:00\n\n'
            'Скажите ему по-английски, в какой день встреча. Начните с The meeting is on.',
            ['The meeting is on Monday'], 'Возьмите день из объявления.',
            'The meeting is on Monday. Перед днём недели используется on.')
    k.read('Hi Ben, I am out of the office this week. I will reply to your email on Monday. Best wishes, Kate',
           'When will Kate reply? Write the day.', ['Monday', 'on Monday'], 'День назван после слов reply to your email on.',
           'Kate пишет: I will reply on Monday. Она ответит в понедельник.')
    k.read('Subject: Report\nHi Dan, the report is attached. Please read it by Thursday and reply with your ideas. '
           'Thanks, Mia', 'What is attached to the email? Write one word.', ['report', 'the report'],
           'Найдите слово attached.', 'Mia пишет: the report is attached. К письму прикреплён отчёт.')
    k.read('Message: Meeting today? Sorry, I cannot come at ten. I can come at eleven. Is that OK?',
           'What time can the person come? Write the time in words.', ['eleven', 'at eleven'],
           'Время названо после слов I can come at.', 'The person says: I can come at eleven. Он может прийти в одиннадцать.')
    k.listen('I will send you the report by Friday.',
             'Коллега обещает прислать отчёт. К какому дню? Напишите день.', ['Friday', 'by Friday'],
             'Срок назван после слова by.', 'Говорящий: by Friday. Отчёт будет к пятнице.')
    k.dialogue(['Anna: Is the report ready?', 'Tom: Not yet. I will finish it tomorrow.',
                'Anna: OK. Please send it by ten.'],
               'Когда Том закончит отчёт? Напишите одно слово.', ['tomorrow'],
               'Ответ Тома на вопрос о готовности.', 'Том говорит: I will finish it tomorrow. Отчёт будет завтра.')
    k.dialogue(['Kate: Can you reply to Ben today?', 'You: Sorry, I am busy this week.',
                'Kate: OK, I will write to him.'],
               'Кто напишет Бену? Напишите одно слово.', ['Kate'], 'Ответ в последней реплике.',
               'Кейт говорит: I will write to him. Бену напишет Кейт.')
    k.listen('I am out of the office until Monday.',
             'Автоответчик сообщает, что человека нет. До какого дня его не будет? Напишите день.',
             ['Monday', 'until Monday'], 'День назван после слова until.',
             'Говорящий: until Monday. Человека не будет до понедельника.', transfer=True)
    k.read('Hi team, the meeting is next week on Wednesday at nine. Please read the report before the meeting. Sam',
           'What should the team read? Write one word.', ['report', 'the report'], 'Найдите слова please read.',
           'Sam просит: read the report. Команде нужно прочитать отчёт.', transfer=True)
    k.write('Начальник спрашивает: “When will you send the file?” Ответьте: «Я пришлю его завтра.» Начните с I will.',
            ['I will send it tomorrow', 'I will send the file tomorrow'], 'Нужны will и tomorrow.',
            'I will send it tomorrow. Will — обещание.', transfer=True)
    k.dialogue(['You: Is the report ready?', 'Colleague: Almost. I will send it by two.', 'You: Great, thanks.'],
               'К какому времени коллега пришлёт отчёт? Напишите цифрой.', ['2', 'two'],
               'Срок назван после слова by.', 'Коллега говорит: by two. Отчёт будет к двум.', transfer=True)
    k.create(units, 'A1', 'Короткие сообщения коллегам',
             'Написать и понять короткое рабочее сообщение: просьба, срок и подтверждение.', (
                 'В коротком сообщении используют простые структуры: Can you …? — просьба, I will … — обещание, '
                 'Please … — вежливое указание. Время и срок: at ten, on Monday, by Friday — «не позже пятницы». '
                 'Thanks for your help и Best wishes завершают письмо. Для русскоязычных: после by нужен срок '
                 '(by Friday), а не «to Friday».'
                 '\n\nPlease send me the file by Friday. — Пришлите мне файл до пятницы.\n'
                 'I will call you at ten. — Я позвоню вам в десять.'),
             WORK_DESCRIPTORS, 'I will send you the file by Friday.')


def build_classroom(units):
    k = Kit('a1.classroom', 1)
    k.lex('lesson', 'урок, занятие', 'words',
          'The English ___ starts at six. (Урок английского начинается в шесть. Начните с l.)',
          'Today’s ___ is about food. (Сегодняшний урок посвящён еде. Начните с l.)',
          'Lesson — урок, занятие.')
    k.lex('homework', 'домашнее задание', 'words',
          'I do my ___ in the evening. (Я делаю домашнее задание вечером. Начните с h.)',
          'There is no ___ today. (Сегодня нет домашнего задания. Начните с h.)',
          'Homework — домашнее задание. Слово несчитаемое: some homework.')
    k.lex('exercise', 'упражнение', 'words',
          'Please do ___ five on page ten. (Сделайте упражнение пять на странице десять. Начните с e.)',
          'This ___ is easy. (Это упражнение лёгкое. Начните с e.)',
          'Exercise — упражнение.')
    k.lex('question', 'вопрос', 'words',
          'I have a ___. (У меня есть вопрос. Начните с q.)',
          'Can I ask a ___, please? (Можно задать вопрос? Начните с q.)',
          'Question — вопрос. Ask a question — задать вопрос.')
    k.lex('answer', 'ответ, отвечать', 'words',
          'What is the ___? (Какой ответ? Начните с a.)',
          'I do not know the ___. (Я не знаю ответа. Начните с a.)',
          'Answer — ответ и отвечать.')
    k.lex('word', 'слово', 'words',
          'I do not know this ___. (Я не знаю это слово. Начните с w.)',
          'What does this ___ mean? (Что значит это слово? Начните с w.)',
          'Word — слово.')
    k.lex('sentence', 'предложение', 'words',
          'Please write a short ___. (Напишите, пожалуйста, короткое предложение. Начните с s.)',
          'This ___ has five words. (В этом предложении пять слов. Начните с s.)',
          'Sentence — предложение.')
    k.lex('mistake', 'ошибка', 'words',
          'There is one ___ in this sentence. (В этом предложении одна ошибка. Начните с m.)',
          'Do not worry about a ___. (Не переживайте из-за ошибки. Начните с m.)',
          'Mistake — ошибка. Make a mistake — сделать ошибку.')
    k.lex('page', 'страница', 'words',
          'Open your book at ___ ten. (Откройте книгу на странице десять. Начните с p.)',
          'Please read the next ___. (Пожалуйста, прочитайте следующую страницу. Начните с p.)',
          'Page — страница. On page ten — на странице десять.')
    k.lex('dictionary', 'словарь', 'words',
          'I look in the ___ when I do not know a word. (Я смотрю в словарь, когда не знаю слова. Начните с d.)',
          'Can I use a ___? (Можно пользоваться словарём? Начните с d.)',
          'Dictionary — словарь.')
    k.lex('mean', 'значить, иметь в виду', 'words',
          'What does this word ___? (Что значит это слово? Начните с m.)',
          'I do not understand. What do you ___? (Я не понимаю. Что вы имеете в виду? Начните с m.)',
          'Mean — значить, иметь в виду. What does it mean? — Что это значит?')
    k.lex('ask', 'спрашивать, просить', 'words',
          'Please ___ me if you have a question. (Пожалуйста, спросите меня, если есть вопрос. Начните с a.)',
          'I want to ___ the teacher about the homework. (Я хочу спросить учителя о домашнем задании. Начните с a.)',
          'Ask — спрашивать, просить. Ask a question — задать вопрос.')

    k.choice('What does this word ___?', 'mean', ['means', 'meaning', 'to mean'], 'После does глагол без -s.',
             'What does this word mean? После does глагол стоит в начальной форме.')
    k.choice('Please ___ your book at page ten.', 'open', ['opens', 'opening', 'to open'], 'Это указание учителя.',
             'Open your book — откройте книгу. Указание строится с глаголом без -s.')
    k.cloze('Can you repeat that, ___? (Пожалуйста.)', ['please'], 'Нужно вежливое слово.',
            'Can you repeat that, please? Please делает просьбу вежливой.',
            review=('Can I have a pen, ___? (Можно ручку, пожалуйста?)',
                    'Can I have a pen, please? Please делает просьбу вежливой.'))
    k.cloze('How do you say “вокзал” ___ English? (Как сказать «вокзал» по-английски?)', ['in'],
            'Нужен предлог для языка.', 'In English — по-английски. Перед названием языка используется in.',
            review=('How do you say “thank you” ___ Polish? (Как сказать «спасибо» по-польски?)',
                    'In Polish — по-польски. Перед названием языка используется in.'))
    k.assemble('Спросите: «Что значит это слово?»', ['What does this word mean?'], 'Начните с What does.',
               'What does this word mean? После does глагол mean без -s.')
    k.assemble('Спросите: «Как это пишется?»', ['How do you spell it?'], 'Начните с How do you.',
               'How do you spell it? Spell — назвать слово по буквам.')
    k.assemble('Скажите: «У меня есть вопрос.»', ['I have a question.'], 'Начните с I have.',
               'I have a question. Перед question нужен артикль a.')
    k.fix('What means this word? Исправьте порядок слов.', ['What does this word mean'], 'В вопросе нужен does.',
          'What does this word mean? В вопросе перед подлежащим стоит does.')
    k.fix('I have mistake. Исправьте фразу.', ['I have a mistake'], 'Перед mistake нужен артикль.',
          'I have a mistake. Перед исчисляемым предметом в единственном числе нужен a.')
    k.translate('Как сказать это по-английски? Начните с How.',
                ['How do you say it in English', 'How do you say this in English'], 'Нужны do you say.',
                'How do you say it in English? — вопрос о том, как перевести слово.')
    k.translate('Можно задать вопрос? Начните с Can I.', ['Can I ask a question'], 'Нужен глагол ask.',
                'Can I ask a question? Ask a question — задать вопрос.')
    k.write('Учитель спрашивает: “Do you have a question?” Ответьте: «Да, есть.»',
            ['Yes, I do', 'Yes I do', 'Yes, I have a question', 'Yes I have a question'],
            'Краткий ответ повторяет do.', 'Yes, I do. В кратком ответе повторяется do.')
    k.write('Вы не расслышали слово. Попросите: «Повторите, пожалуйста, слово.» Начните с Can you repeat.',
            ['Can you repeat the word, please', 'Can you repeat the word please'], 'После can глагол без to.',
            'Can you repeat the word, please? — вежливая просьба повторить.')
    k.relay('Одногруппник не видит доску. На доске: Homework: page 12, exercise 3\n\n'
            'Скажите ему по-английски, какое домашнее задание. Начните с The homework is.',
            ['The homework is page 12, exercise 3', 'The homework is page 12 exercise 3',
             'The homework is exercise 3 on page 12'],
            'Возьмите страницу и упражнение с доски.',
            'The homework is page 12, exercise 3. Домашнее задание — страница 12, упражнение 3.')
    k.read('Teacher’s note: Please do exercise four on page nine. Write five sentences. Homework is for Friday.',
           'When is the homework for? Write the day.', ['Friday', 'for Friday'], 'Срок назван после слов for.',
           'Homework is for Friday — задание к пятнице.')
    k.read('Today’s lesson: Monday 10:00, room 4. Bring your dictionary.', 'What should you bring? Write one word.',
           ['dictionary', 'your dictionary', 'a dictionary'], 'Найдите слово bring.',
           'Bring your dictionary — принесите словарь.')
    k.read('Anna: What does “borrow” mean? Teacher: It means “take something and give it back”.',
           'What word does Anna ask about? Write one word.', ['borrow'], 'Слово стоит в кавычках.',
           'Анна спрашивает про слово borrow.')
    k.listen('Open your book at page twelve, please.',
             'Учитель просит открыть книгу. На какой странице? Напишите цифрами.', ['12', 'twelve'],
             'Номер назван после слова page.', 'Учитель говорит: page twelve. Нужна страница 12.')
    k.dialogue(['Teacher: Do you have any questions?', 'Anna: Yes. How do you spell “restaurant”?',
                'Teacher: R-E-S-T-A-U-R-A-N-T.'],
               'Какое слово спрашивает Анна? Напишите слово.', ['restaurant'], 'Слово названо в кавычках.',
               'Анна спрашивает: How do you spell “restaurant”?')
    k.dialogue(['Tom: Sorry, I do not understand.', 'Teacher: Let me explain. A mistake is not a problem.',
                'Tom: Thank you.'],
               'Какое слово учитель использует, чтобы сказать «ошибка»? Напишите одно слово.', ['mistake'],
               'Слово стоит во второй реплике после A.', 'Teacher говорит: A mistake is not a problem. Ошибка — mistake.')
    k.listen('Please write five sentences for homework.',
             'Учитель задаёт домашнее задание. Сколько предложений нужно написать? Напишите цифрой.', ['5', 'five'],
             'Число названо перед словом sentences.', 'Говорящий: five sentences. Нужно написать пять предложений.',
             transfer=True)
    k.read('Note: Lesson 3 is on Wednesday at six. Please do exercise two before the lesson.',
           'Which exercise should you do before the lesson? Write the number in digits.', ['2', 'two'],
           'Найдите слова do exercise.', 'Note просит: do exercise two. Нужно сделать упражнение 2.', transfer=True)
    k.write('Вы не поняли слово mistake. Спросите: «Что значит mistake?» Начните с What.',
            ['What does mistake mean', 'What does “mistake” mean', 'What does "mistake" mean'],
            'После does глагол без -s.', 'What does mistake mean? После does глагол mean без -s.', transfer=True)
    k.dialogue(['You: Excuse me, how do you spell “homework”?', 'Teacher: H-O-M-E-W-O-R-K.', 'You: Thank you!'],
               'Какое слово спрашивает герой? Напишите слово.', ['homework'], 'Слово стоит в кавычках.',
               'Герой спрашивает: How do you spell “homework”?', transfer=True)
    k.create(units, 'A1', 'Занятие английским',
             'Понимать простые указания на занятии, спрашивать значение слова и просить повторить.', (
                 'На занятии часто нужны вопросы: What does … mean? — «Что значит …?», How do you say … in English? — '
                 '«Как сказать … по-английски?», How do you spell it? — «Как это пишется?». Учитель говорит: Open '
                 'your book, Listen, Write. После please и в указаниях глагол без to. Для русскоязычных: say — '
                 '«сказать» (say it), а tell требует человека (tell me).'
                 '\n\nWhat does “borrow” mean? — Что значит «borrow»?\n'
                 'Can you repeat that, please? — Можете повторить, пожалуйста?'),
             WORK_DESCRIPTORS, 'What does this word mean?')
