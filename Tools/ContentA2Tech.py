from UnitKit import Kit

TECH_DESCRIPTORS = (
    'a2.interaction.information',
    'a2.listening.short-messages',
    'a2.reading.messages',
    'a2.writing.messages',
    'a2.mediation.relay',
    'a2.vocabulary.range',
)

PACK_DESCRIPTORS = (
    'a2.production.plans',
    'a2.listening.short-messages',
    'a2.reading.messages',
    'a2.writing.messages',
    'a2.mediation.relay',
    'a2.vocabulary.range',
)


def extend_during_outage(units):
    k = Kit('a2.during-outage', 6)
    k.lex('connection', 'соединение, связь', 'words',
          'My internet ___ is slow. (Моё интернет-соединение медленное. Начните с c.)',
          'We lost the ___ during the call. (Во время звонка пропала связь. Начните с c.)',
          'Connection — соединение, связь.')
    k.lex('signal', 'сигнал', 'words',
          'I have no ___ here. (Здесь у меня нет сигнала. Начните с s.)',
          'The ___ is weak in the basement. (В подвале слабый сигнал. Начните с s.)',
          'Signal — сигнал связи.')
    k.lex('screen', 'экран', 'words',
          'The ___ went black. (Экран стал чёрным. Начните с s.)',
          'The ___ is too bright. (Экран слишком яркий. Начните с s.)',
          'Screen — экран.')
    k.lex('battery', 'батарея, аккумулятор', 'words',
          'My phone ___ is dead. (У моего телефона села батарея. Начните с b.)',
          'The ___ lasts all day. (Батареи хватает на весь день. Начните с b.)',
          'Battery — батарея, аккумулятор.')
    k.lex('freeze', 'зависать', 'words',
          'The app can ___ if the connection is slow. (Приложение может зависнуть при медленном соединении. Начните с f.)',
          'I hope my laptop will not ___ again. (Надеюсь, ноутбук снова не зависнет. Начните с f.)',
          'Freeze — зависать. Прошедшее время: froze.')
    k.lex('restart', 'перезагружать', 'words',
          'Please ___ the computer. (Пожалуйста, перезагрузите компьютер. Начните с r.)',
          'I had to ___ my phone. (Мне пришлось перезагрузить телефон. Начните с r.)',
          'Restart — перезапустить, перезагрузить.')
    k.lex('power cut', 'отключение электричества', 'expressions',
          'There was a ___ last night. (Прошлой ночью отключили электричество. Два слова. Начните с p.)',
          'During the ___, we used candles. (Во время отключения электричества мы зажгли свечи. Два слова. Начните с p.)',
          'Power cut — отключение электричества. Также говорят power outage.', answers=['power cut', 'power outage'])
    k.lex('crash', 'вылетать, аварийно завершаться', 'words',
          'The app can ___ if you open too many files. (Приложение может вылететь, если открыть много файлов. Начните с c.)',
          'My computer started to ___. (Мой компьютер начал сбоить. Начните с c.)',
          'Crash — аварийно завершиться, вылететь.')
    k.lex('drop', 'обрываться', 'words',
          'The call began to ___. (Звонок начал прерываться. Начните с d.)',
          'I do not want the connection to ___. (Не хочу, чтобы связь оборвалась. Начните с d.)',
          'Drop — оборваться (о связи); также «уронить».')
    k.lex('save', 'сохранять', 'words',
          'Please ___ the file before you close it. (Пожалуйста, сохраните файл перед закрытием. Начните с s.)',
          'I forgot to ___ my work. (Я забыл сохранить работу. Начните с s.)',
          'Save — сохранять.')
    k.lex('lose signal', 'потерять сигнал', 'expressions',
          'I often ___ in the tunnel. (В туннеле я часто теряю сигнал. Два слова. Начните с l.)',
          'The phone can ___ in the lift. (В лифте телефон может потерять сигнал. Два слова. Начните с l.)',
          'Lose signal — потерять сигнал связи.')
    k.lex('work again', 'снова заработать', 'expressions',
          'I hope it will ___ soon. (Надеюсь, скоро снова заработает. Два слова. Начните с w.)',
          'After the restart, the app began to ___. (После перезагрузки приложение снова начало работать. Два слова. Начните с w.)',
          'Work again — снова заработать.')

    k.choice('I was writing an email when the screen ___.', 'went black', ['go black', 'was going black', 'goes black'],
             'Короткое событие прервало процесс.', 'The screen went black — короткое событие в Past Simple.')
    k.cloze('We were waiting ___ the lights went out. (Мы ждали, когда погас свет.)', ['when'],
            'Нужен союз для короткого события.', 'We were waiting when the lights went out. When вводит короткое событие.',
            review=('I was saving the file ___ the power went out. (Я сохранял файл, когда отключили электричество.)',
                    'I was saving the file when the power went out. When вводит короткое событие.'))
    k.cloze('What ___ you doing when the call dropped? (Что вы делали, когда оборвался звонок?)', ['were'],
            'Подлежащее you.', 'What were you doing? С you и they используется were.',
            review=('What ___ they doing when the screen froze? (Что они делали, когда экран завис?)',
                    'What were they doing? С you и they используется were.'))
    k.assemble('Скажите: «Я говорил, когда звонок оборвался.»', ['I was talking when the call dropped.'],
               'Начните с I was.', 'I was talking when the call dropped. Был процесс, и его прервал обрыв.')
    k.assemble('Спросите: «Что вы делали, когда оно зависло?»', ['What were you doing when it froze?'],
               'Начните с What were.', 'What were you doing when it froze? Past Continuous и Past Simple.')
    k.assemble('Скажите: «Мы не работали, когда погас свет.»',
               ["We weren't working when the lights went out.", 'We were not working when the lights went out.'],
               'Начните с We.', "We weren't working when the lights went out. Отрицание: weren't и -ing.")
    k.fix('I was save the file when the power went out. Исправьте фразу.', ['I was saving the file when the power went out'],
          'После was нужен -ing.', 'I was saving the file when the power went out. После was глагол получает -ing.')
    k.fix('The call dropped while I am talking. Исправьте фразу.', ['The call dropped while I was talking'],
          'Рассказ о прошлом.', 'The call dropped while I was talking. В прошлом нужен Past Continuous.')
    k.translate('Я сохранял файл, когда отключили электричество. Начните с I was.',
                ['I was saving the file when the power went out', 'I was saving a file when the power went out'],
                'Нужны was и -ing.', 'I was saving the file when the power went out. Процесс и короткое событие.')
    k.write('Коллега спрашивает: “What happened to your call?” Ответьте: «Я потерял сигнал.» Начните с I lost.',
            ['I lost the signal', 'I lost signal'], 'Lose — неправильный глагол.', 'I lost the signal. Lost — Past Simple от lose.')
    k.write('Объясните: «Я не слышал вас, потому что связь была плохая.» Начните с I could not hear you.',
            ['I could not hear you because the connection was bad', "I couldn't hear you because the connection was bad",
             'I couldn’t hear you because the connection was bad'], 'Причину вводит слово because.',
            'I could not hear you because the connection was bad. Because вводит причину.')
    k.relay('Коллега не видит экран. На экране: No signal\n\n'
            'Скажите ему по-английски, что на телефоне нет сигнала. Начните с There is.',
            ['There is no signal', 'There is no signal on the phone'], 'Возьмите сообщение с экрана.',
            'There is no signal. There is no — «нет».')
    k.read('Yesterday I was writing a report when the power went out. I had not saved the file, so I lost one hour of work. '
           'After the power came back, I restarted the laptop and began again.',
           'What was the writer doing when the power went out? Write three words.', ['writing a report'],
           'Найдите слова was writing.', 'I was writing a report when the power went out — автор писал отчёт.')
    k.listen('The call dropped when I was driving.', 'Говорящий рассказывает. Что он делал, когда оборвался звонок? Напишите одно слово.',
             ['driving'], 'Процесс назван после слов I was.', 'Говорящий: I was driving. Он вёл машину.')
    k.dialogue(['Jo: Why did the call drop?', 'You: I was in the lift and I lost the signal.',
                'Jo: OK. Call me back when you are out.'],
               'Где был герой? Напишите три слова.', ['in the lift'], 'Место названо во второй реплике.',
               'Вы говорите: I was in the lift. Вы были в лифте.')
    k.listen('We were talking when the screen suddenly froze.',
             'Говорящий рассказывает. Что произошло с экраном? Напишите одно слово.', ['froze', 'it froze'],
             'Событие названо после слова suddenly.', 'Говорящий: the screen suddenly froze. Экран завис.', transfer=True)
    k.read('Message: Sorry, my battery was dead and I could not call. I was working when the phone switched off. I am '
           'charging it now. Ben', 'Why could Ben not call? Write three words.',
           ['battery was dead', 'his battery was dead', 'the battery was dead', 'my battery was dead'],
           'Найдите слова could not call.', 'My battery was dead — у Бена села батарея.', transfer=True)
    k.write('Менеджер спрашивает: “What were you doing when the power went out?” Ответьте: «Я сохранял файл.» '
            'Начните с I was.', ['I was saving a file', 'I was saving the file'], 'После was нужен -ing.',
            'I was saving the file. После was глагол получает -ing.', transfer=True)
    k.dialogue(['You: What happened to the app?', 'Colleague: It crashed while I was uploading the photos.',
                'You: Did you lose them?'],
               'Что делал коллега, когда приложение вылетело? Напишите три слова.', ['uploading the photos', 'uploading photos'],
               'Процесс назван после слова while.', 'Коллега говорит: while I was uploading the photos. Он загружал фотографии.',
               transfer=True)
    k.apply(units, None, (
        'Past Continuous (was или were + -ing) описывает процесс в прошлом. Past Simple называет короткое событие на его '
        'фоне. When вводит короткое событие, while — процесс. Для русскоязычных: после was и were нужен -ing.'
        '\n\nI was talking when the call dropped. — Я говорил, когда звонок оборвался.\n'
        'We were waiting when the lights went out. — Мы ждали, когда погас свет.'),
        TECH_DESCRIPTORS, 'I was talking when the call dropped.')


def extend_packing(units):
    k = Kit('a2.packing', 6)
    k.lex('luggage', 'багаж', 'words',
          'I have too much ___. (У меня слишком много багажа. Начните с l.)',
          'Where can I leave my ___? (Где можно оставить багаж? Начните с l.)',
          'Luggage — багаж. Слово несчитаемое: some luggage, a piece of luggage.')
    k.lex('suitcase', 'чемодан', 'words',
          'My ___ is very heavy. (Мой чемодан очень тяжёлый. Начните с s.)',
          'She packed a small ___. (Она собрала небольшой чемодан. Начните с s.)',
          'Suitcase — чемодан.')
    k.lex('backpack', 'рюкзак', 'words',
          'I carry my laptop in a ___. (Я ношу ноутбук в рюкзаке. Начните с b.)',
          'A ___ is good for short trips. (Рюкзак хорош для коротких поездок. Начните с b.)',
          'Backpack — рюкзак.')
    k.lex('charger', 'зарядное устройство', 'words',
          'Do not forget your phone ___. (Не забудьте зарядное устройство для телефона. Начните с c.)',
          'I need a ___ for my laptop. (Мне нужно зарядное устройство для ноутбука. Начните с c.)',
          'Charger — зарядное устройство.')
    k.lex('passport', 'паспорт', 'words',
          'You need your ___ at the airport. (В аэропорту нужен паспорт. Начните с p.)',
          'I cannot find my ___. (Я не могу найти свой паспорт. Начните с p.)',
          'Passport — паспорт.')
    k.lex('pack', 'собирать вещи', 'words',
          'I need to ___ tonight. (Мне нужно собрать вещи сегодня вечером. Начните с p.)',
          'Did you ___ your charger? (Вы положили зарядку в багаж? Начните с p.)',
          'Pack — собирать вещи, укладывать.')
    k.lex('bring', 'принести, взять с собой', 'words',
          'Please ___ a warm coat. (Пожалуйста, возьмите тёплое пальто. Начните с b.)',
          'Can I ___ a friend? (Можно привести друга? Начните с b.)',
          'Bring — принести, привести, взять с собой.')
    k.lex('spare', 'запасной', 'words',
          'Take a ___ battery. (Возьмите запасную батарею. Начните с s.)',
          'I always have a ___ key. (У меня всегда есть запасной ключ. Начните с s.)',
          'Spare — запасной.')
    k.lex('a few', 'несколько', 'expressions',
          'I have ___ friends in London. (У меня есть несколько друзей в Лондоне. Два слова. Начните с a.)',
          'We need ___ more bottles. (Нам нужно ещё несколько бутылок. Два слова. Начните с a.)',
          'A few — несколько (с исчисляемыми).')
    k.lex('a little', 'немного', 'expressions',
          'I have ___ time. (У меня есть немного времени. Два слова. Начните с a.)',
          'Add ___ milk, please. (Добавьте немного молока, пожалуйста. Два слова. Начните с a.)',
          'A little — немного (с неисчисляемыми).')
    k.lex('too many', 'слишком много (исчисляемое)', 'expressions',
          'You packed ___ shoes. (Вы взяли слишком много обуви. Два слова. Начните с t.)',
          'There are ___ people in the room. (В комнате слишком много людей. Два слова. Начните с t.)',
          'Too many — слишком много (с исчисляемыми).')
    k.lex('too much', 'слишком много (несчитаемое)', 'expressions',
          'I have ___ luggage. (У меня слишком много багажа. Два слова. Начните с t.)',
          'There is ___ traffic today. (Сегодня слишком много машин. Два слова. Начните с t.)',
          'Too much — слишком много (с несчитаемыми).')

    k.choice('We have ___ water for the trip.', 'enough', ['too many', 'a few', 'a lot'], 'Воды достаточно.',
             'We have enough water. Enough перед существительным — «достаточно».')
    k.cloze('There are not ___ chairs for everyone. (Стульев на всех не хватает.)', ['enough'], 'Нужно слово «достаточно».',
            'There are not enough chairs. Not enough — не хватает.',
            review=('We do not have ___ time. (У нас не хватает времени.)', 'We do not have enough time. Not enough — не хватает.'))
    k.cloze('How ___ bags do you have? (Сколько у вас сумок?)', ['many'], 'Сумки можно посчитать.',
            'How many bags — сколько сумок. Для исчисляемых используется how many.',
            review=('How ___ people are coming? (Сколько людей придёт?)',
                    'How many people are coming? Для исчисляемых используется how many.'))
    k.assemble('Скажите: «У нас достаточно еды.»', ['We have enough food.'], 'Начните с We have.',
               'We have enough food. Enough стоит перед существительным.')
    k.assemble('Спросите: «Сколько у вас чемоданов?»', ['How many suitcases do you have?'], 'Начните с How many.',
               'How many suitcases do you have? Suitcases можно посчитать.')
    k.assemble('Скажите: «Эта сумка слишком тяжёлая.»', ['This bag is too heavy.'], 'Начните с This bag.',
               'This bag is too heavy. Too heavy — слишком тяжёлая.')
    k.fix('We have too much bags. Исправьте фразу.', ['We have too many bags'], 'Bags можно посчитать.',
          'We have too many bags. С исчисляемыми используется too many.')
    k.fix('I have too many luggage. Исправьте фразу.', ['I have too much luggage'], 'Luggage нельзя посчитать.',
          'I have too much luggage. С несчитаемыми используется too much.')
    k.translate('У нас не хватает места. Начните с We do not have.',
                ['We do not have enough space', "We don't have enough space", 'We don’t have enough space',
                 'We do not have enough room', "We don't have enough room", 'We don’t have enough room'],
                'Нужно слово enough.', 'We do not have enough space. Not enough — не хватает.')
    k.write('Друг спрашивает: “Do we have enough food?” Ответьте: «Да, достаточно.» Начните с Yes.',
            ['Yes, we do', 'Yes we do', 'Yes, we have enough', 'Yes we have enough'], 'Краткий ответ повторяет do.',
            'Yes, we do. В кратком ответе повторяется do.')
    k.write('Скажите, что что-то лишнее: «Вы взяли слишком много обуви.» Начните с You packed.',
            ['You packed too many shoes', 'You have packed too many shoes'], 'Shoes можно посчитать.',
            'You packed too many shoes. С исчисляемыми используется too many.')
    k.relay('Турист не видит список. В списке: Bring: passport, charger, water\n\n'
            'Скажите ему по-английски, что нужно взять. Назовите только первый предмет. Начните с You need to bring your.',
            ['You need to bring your passport'], 'Возьмите первый предмет из списка.',
            'You need to bring your passport. Bring — взять с собой.')
    k.read('Packing list\nShoes — 2 pairs\nT-shirts — 5\nCharger — 1\nBooks — 3 (too many!)',
           'How many T-shirts are on the list? Write the number in digits.', ['5'], 'Найдите строку T-shirts.',
           'T-shirts — 5: в списке пять футболок.')
    k.listen('We have too many bags and not enough space.', 'Говорящий жалуется. Чего не хватает? Напишите одно слово.',
             ['space', 'room'], 'Нехватку называют после слов not enough.', 'Говорящий: not enough space. Не хватает места.')
    k.dialogue(['Al: Do we have enough water?', 'You: No, only one bottle. We need a few more.', 'Al: OK, I will buy three.'],
               'Сколько бутылок купит Al? Напишите цифрой.', ['3', 'three'], 'Число названо в последней реплике.',
               'Al говорит: I will buy three. Он купит три бутылки.')
    k.listen('Do not forget your passport and your charger.', 'Напоминание о вещах. Какой документ нужно взять? Напишите одно слово.',
             ['passport', 'your passport'], 'Документ назван первым.', 'Говорящий: your passport. Нужен паспорт.',
             transfer=True)
    k.read('Message: I packed too much! My suitcase is full, so I will leave two books at home. I will take a small '
           'backpack for the trip. Mia', 'What will Mia leave at home? Write two words.', ['two books'],
           'Найдите слова leave … at home.', 'I will leave two books at home — Миа оставит две книги.', transfer=True)
    k.write('Друг спрашивает: “Is the bag big enough?” Ответьте: «Нет, она слишком маленькая.» Начните с No.',
            ['No, it is too small', "No, it's too small", 'No, it’s too small'], 'Нужны it is и too small.',
            'No, it is too small. Too small — слишком маленькая.', transfer=True)
    k.dialogue(['You: Is there enough space in the car?', 'Friend: Not for three suitcases. Two is OK.',
                'You: Then I will take a backpack.'],
               'Сколько чемоданов поместится? Напишите цифрой.', ['2', 'two'], 'Число названо во второй реплике.',
               'Друг говорит: Two is OK. Поместятся два чемодана.', transfer=True)
    k.apply(units, None, (
        'Enough перед существительным означает «достаточно»; после прилагательного он стоит после него: big enough. '
        'Too many употребляйте с исчисляемыми предметами, too much — с неисчисляемыми; a few — несколько, a little — '
        'немного. Для русскоязычных: enough стоит перед существительным (enough water), но после прилагательного.'
        '\n\nWe have enough water. — У нас достаточно воды.\nYou packed too many bags. — Вы взяли слишком много сумок.'),
        PACK_DESCRIPTORS, 'We have enough water, but too many bags.')


def extend_technical_help(units):
    k = Kit('a2.technical-help', 6)
    k.lex('password', 'пароль', 'words',
          'I forgot my ___. (Я забыл пароль. Начните с p.)',
          'Choose a strong ___. (Выберите надёжный пароль. Начните с p.)',
          'Password — пароль.')
    k.lex('username', 'имя пользователя', 'words',
          'Enter your ___ and password. (Введите имя пользователя и пароль. Начните с u.)',
          'My ___ is anna92. (Моё имя пользователя anna92. Начните с u.)',
          'Username — имя пользователя.')
    k.lex('account', 'аккаунт, счёт', 'words',
          'I need to open an ___. (Мне нужно создать аккаунт. Начните с a.)',
          'Please log in to your ___. (Пожалуйста, войдите в свой аккаунт. Начните с a.)',
          'Account — аккаунт, счёт.')
    k.lex('app', 'приложение', 'words',
          'Download the ___ on your phone. (Скачайте приложение на телефон. Начните с a.)',
          'This ___ is free. (Это приложение бесплатное. Начните с a.)',
          'App — приложение.')
    k.lex('update', 'обновлять, обновление', 'words',
          'Please ___ the app. (Пожалуйста, обновите приложение. Начните с u.)',
          'There is a new ___ today. (Сегодня вышло новое обновление. Начните с u.)',
          'Update — обновлять и обновление.')
    k.lex('download', 'скачивать', 'words',
          'You can ___ the form here. (Вы можете скачать форму здесь. Начните с d.)',
          'The ___ is very fast. (Скачивание очень быстрое. Начните с d.)',
          'Download — скачивать.')
    k.lex('click', 'нажимать мышью', 'words',
          '___ on the blue button. (Нажмите на синюю кнопку. Начните с c.)',
          'Do not ___ on strange links. (Не нажимайте на странные ссылки. Начните с c.)',
          'Click — щёлкнуть мышью. На телефоне говорят tap.')
    k.lex('scroll', 'прокручивать', 'words',
          '___ down to see more. (Прокрутите вниз, чтобы увидеть больше. Начните с s.)',
          'You need to ___ to the end of the page. (Нужно прокрутить до конца страницы. Начните с s.)',
          'Scroll — прокручивать.')
    k.lex('settings', 'настройки', 'words',
          'Open the ___. (Откройте настройки. Начните с s.)',
          'You can change it in the ___. (Это можно изменить в настройках. Начните с s.)',
          'Settings — настройки; слово обычно во множественном числе.')
    k.lex('error', 'ошибка (в системе)', 'words',
          'The app shows an ___. (Приложение показывает ошибку. Начните с e.)',
          'I got an ___ message. (Я получил сообщение об ошибке. Начните с e.)',
          'Error — ошибка в системе.')
    k.lex('log in', 'войти в аккаунт', 'phrasal',
          'Please ___ with your work email. (Пожалуйста, войдите с рабочей почтой. Два слова. Начните с l.)',
          'I cannot ___ to my account. (Я не могу войти в свой аккаунт. Два слова. Начните с l.)',
          'Log in — войти в аккаунт. Log out — выйти.', answers=['log in', 'sign in'])
    k.lex('sign up', 'зарегистрироваться', 'phrasal',
          'You need to ___ before you can use the app. (Нужно зарегистрироваться, прежде чем пользоваться приложением. Два слова. Начните с s.)',
          'Do you want to ___ for the newsletter? (Хотите подписаться на рассылку? Два слова. Начните с s.)',
          'Sign up — зарегистрироваться.')

    k.choice('Please log ___ with your work email.', 'in', ['on', 'at', 'up'], 'Нужно войти в аккаунт.',
             'Log in — войти в аккаунт.')
    k.cloze('Turn ___ off and wait a minute. (Выключите его и подождите минуту.)', ['it'],
            'Местоимение стоит между turn и off.', 'Turn it off. С местоимением частица ставится после него.',
            review=('Please switch ___ off. (Пожалуйста, выключите это.)',
                    'Please switch it off. С местоимением частица ставится после него.'))
    k.cloze('Click ___ the blue button. (Нажмите на синюю кнопку.)', ['on'], 'Нужен предлог.',
            'Click on the blue button. После click нужен on.',
            review=('Tap ___ the green icon. (Нажмите на зелёный значок.)', 'Tap on the green icon. После tap нужен on.'))
    k.assemble('Скажите: «Я не могу войти в аккаунт.»', ['I cannot log in to my account.', "I can't log in to my account."],
               'Начните с I cannot.', 'I cannot log in to my account. Log in to — войти в.')
    k.assemble('Попросите: «Пожалуйста, обновите приложение.»', ['Please update the app.'], 'Начните с Please.',
               'Please update the app. Update — обновлять.')
    k.assemble('Спросите: «Где находятся настройки?»', ['Where are the settings?'], 'Начните с Where.',
               'Where are the settings? Settings — множественное число, поэтому are.')
    k.fix('I cannot log on my account. Исправьте фразу.', ['I cannot log in to my account', "I can't log in to my account"],
          'Нужны in и to.', 'I cannot log in to my account. Log in to — войти в.')
    k.fix('Turn off it, please. Исправьте порядок слов.', ['Turn it off, please', 'Turn it off please'],
          'Местоимение стоит между turn и off.', 'Turn it off, please. С местоимением частица ставится после него.')
    k.translate('Введите пароль. Начните с Enter.', ['Enter your password', 'Enter the password'], 'Нужно слово password.',
                'Enter your password. Enter — ввести.')
    k.write('Коллега не может войти. Посоветуйте: «Войдите с рабочей почтой.» Начните с Log in.',
            ['Log in with your work email', 'Log in with your work email address'], 'Нужен предлог with.',
            'Log in with your work email. Log in with — войти с помощью.',
            review=('Сотрудник не может открыть аккаунт. Посоветуйте: «Войдите с рабочей почтой.» Напишите: ___',
                    'Log in with your work email. Log in with — войти с помощью.'))
    k.write('Объясните проблему: «Приложение показывает ошибку.» Начните с The app.',
            ['The app shows an error', 'The app is showing an error'], 'Перед error нужен an.',
            'The app shows an error. An стоит перед гласным звуком.')
    k.relay('Коллега не видит экран. На экране: Error 404 — page not found\n\n'
            'Скажите ему по-английски, что страница не найдена. Начните с The page.',
            ['The page was not found', 'The page is not found', "The page wasn't found", 'The page wasn’t found'],
            'Возьмите сообщение с экрана.', 'The page was not found. Not found — не найдена.')
    k.read('Step 1: Open the app. Step 2: Click Settings. Step 3: Choose Update. Step 4: Restart the app.',
           'What do you do after you click Settings? Write two words.', ['choose update'], 'Найдите Step 3.',
           'Step 3: Choose Update — после настроек нужно выбрать Update.')
    k.listen('Please log in again with your new password.', 'Инструкция. Что нужно сделать снова? Напишите два слова.',
             ['log in', 'login'], 'Действие названо после слова please.', 'Говорящий: log in again. Нужно войти снова.')
    k.dialogue(['Sam: What does the app say?', 'You: It says error, wrong password.',
                'Sam: Click forgot password and choose a new one.'],
               'Что нужно нажать? Напишите два слова.', ['forgot password'], 'Совет Sam в последней реплике.',
               'Sam говорит: Click forgot password. Нужно нажать forgot password.')
    k.listen('Open settings and click update.', 'Инструкция. Что открыть сначала? Напишите одно слово.', ['settings'],
             'Первое действие названо после слова open.', 'Говорящий: Open settings. Сначала нужно открыть настройки.',
             transfer=True)
    k.read('Note: The site is down until three. You can still use the app, but you must update it first. Then log in with '
           'your username.', 'What must you do first? Write two words.', ['update it'], 'Найдите слово first.',
           'You must update it first — сначала нужно обновить приложение.', transfer=True)
    k.write('Помогите коллеге: «Нажмите на синюю кнопку.» Начните с Click.',
            ['Click on the blue button', 'Click the blue button'], 'Цвет стоит перед существительным.',
            'Click on the blue button. Click on — нажать на.', transfer=True)
    k.dialogue(['You: I cannot open my account.', 'Support: Please log out, restart the app and log in again.',
                'You: OK, I will try.'],
               'Что нужно сделать после перезапуска приложения? Напишите три слова.', ['log in again'],
               'Последнее действие названо в конце совета.', 'Support говорит: log in again. После перезапуска нужно войти снова.',
               transfer=True)
    k.apply(units, None, (
        'Log in — войти в аккаунт, log out — выйти. Turn on и turn off — включить и выключить. С местоимением частица '
        'ставится после него: turn it off. Click, scroll, update — действия в приложении. Для русскоязычных: после log in '
        'нужен with или to — log in with your email, а не «log in on».'
        '\n\nLog in with your email. — Войдите с помощью электронной почты.\nTurn it off and wait. — Выключите и подождите.'),
        TECH_DESCRIPTORS, 'Could you help me log in to the app?')
