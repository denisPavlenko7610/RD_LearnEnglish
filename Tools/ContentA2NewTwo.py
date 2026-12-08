from UnitKit import Kit

INFO = (
    'a2.interaction.information',
    'a2.listening.short-messages',
    'a2.reading.messages',
    'a2.writing.messages',
    'a2.mediation.relay',
    'a2.vocabulary.range',
)


def build_progress_update(units):
    k = Kit('a2.progress-update', 1)
    k.lex('draft', 'черновик', 'words',
          'I have written the first ___. (Я написал первый черновик. Начните с d.)',
          'Please read the ___ and tell me. (Пожалуйста, прочитайте черновик и скажите мне. Начните с d.)',
          'Draft — черновик.')
    k.lex('progress', 'прогресс, продвижение', 'words',
          'How is the ___? (Как продвигается работа? Начните с p.)',
          'We are making good ___. (Мы хорошо продвигаемся. Начните с p.)',
          'Progress — прогресс, продвижение. Слово несчитаемое: make progress.')
    k.lex('task', 'задача', 'words',
          'This ___ is easy. (Эта задача лёгкая. Начните с t.)',
          'The next ___ is testing. (Следующая задача — тестирование. Начните с t.)',
          'Task — задача, рабочее задание.')
    k.lex('complete', 'завершать', 'words',
          'I will ___ the task today. (Я завершу задачу сегодня. Начните с c.)',
          'We need to ___ the form. (Нам нужно заполнить форму до конца. Начните с c.)',
          'Complete — завершать, дописывать до конца.')
    k.lex('review', 'просматривать, проверять', 'words',
          'Can you ___ my draft? (Можете проверить мой черновик? Начните с r.)',
          'I will ___ it tomorrow. (Я проверю это завтра. Начните с r.)',
          'Review — просматривать, проверять.')
    k.lex('feedback', 'обратная связь', 'words',
          'Thank you for your ___. (Спасибо за ваши отзывы. Начните с f.)',
          'I need some ___ on my draft. (Мне нужна обратная связь по черновику. Начните с f.)',
          'Feedback — обратная связь; слово несчитаемое.')
    k.lex('approve', 'одобрять, утверждать', 'words',
          'The manager must ___ the plan. (Руководитель должен утвердить план. Начните с a.)',
          'I hope they will ___ my idea. (Надеюсь, они одобрят мою идею. Начните с a.)',
          'Approve — одобрять, утверждать.')
    k.lex('on schedule', 'по графику', 'expressions',
          'We are ___. (Мы идём по графику. Два слова. Начните с o.)',
          'The project is ___. (Проект идёт по графику. Два слова. Начните с o.)',
          'On schedule — по графику.')
    k.lex('behind schedule', 'с отставанием от графика', 'expressions',
          'We are ___ because of the delay. (Мы отстаём от графика из-за задержки. Два слова. Начните с b.)',
          'The report is ___. (Отчёт отстаёт от графика. Два слова. Начните с b.)',
          'Behind schedule — с отставанием от графика.')
    k.lex('half done', 'сделано наполовину', 'expressions',
          'The report is ___. (Отчёт готов наполовину. Два слова. Начните с h.)',
          'My work is only ___. (Моя работа сделана только наполовину. Два слова. Начните с h.)',
          'Half done — сделано наполовину.')
    k.lex('next step', 'следующий шаг', 'expressions',
          'What is the ___? (Какой следующий шаг? Два слова. Начните с n.)',
          'The ___ is to test it. (Следующий шаг — протестировать. Два слова. Начните с n.)',
          'Next step — следующий шаг.')
    k.lex('test', 'тестировать, тест', 'words',
          'We need to ___ the app. (Нам нужно протестировать приложение. Начните с t.)',
          'The ___ went well. (Тест прошёл хорошо. Начните с t.)',
          'Test — тестировать и тест.')

    k.choice('I ___ already finished the draft.', 'have', ['has', 'did', 'am'], 'Подлежащее I.',
             'I have already finished the draft. С I используется have.')
    k.choice('We ___ not started the test yet.', 'have', ['has', 'did', 'are'], 'Подлежащее we.',
             'We have not started the test yet. С we используется have.')
    k.cloze('I have not sent the report ___. (Я ещё не отправил отчёт.)', ['yet'], 'Слово стоит в конце отрицания.',
            'I have not sent the report yet. Yet — «ещё» в отрицании.',
            review=('Have you read the draft ___? (Вы уже прочитали черновик?)', 'Have you read the draft yet? Yet — «уже» в вопросе.'))
    k.cloze('She has ___ finished the first part. (Она уже закончила первую часть.)', ['already'], 'Слово стоит после has.',
            'She has already finished the first part. Already — «уже» в утверждении.',
            review=('We have ___ sent the invitations. (Мы уже отправили приглашения.)',
                    'We have already sent the invitations. Already — «уже» в утверждении.'))
    k.assemble('Скажите: «Я ещё не начал отчёт.»', ["I haven't started the report yet.", 'I have not started the report yet.'],
               'Начните с I haven’t.', "I haven't started the report yet. Yet стоит в конце отрицания.")
    k.assemble('Спросите: «Вы уже проверили черновик?»', ['Have you reviewed the draft yet?'], 'Начните с Have you.',
               'Have you reviewed the draft yet? Present Perfect с yet.')
    k.assemble('Скажите: «Мы идём по графику.»', ['We are on schedule.'], 'Начните с We are.',
               'We are on schedule. On schedule — по графику.')
    k.fix('I have finished it yesterday. Исправьте фразу.', ['I finished it yesterday'],
          'Со словом yesterday нужен Past Simple.', 'I finished it yesterday. Точное время в прошлом требует Past Simple.')
    k.fix('She has not start the test yet. Исправьте глагол.',
          ['She has not started the test yet', "She hasn't started the test yet", 'She hasn’t started the test yet'],
          'После has нужно причастие.', 'She has not started the test yet. После has глагол в форме причастия.')
    k.translate('Мы уже закончили первую часть. Начните с We have.',
                ['We have already finished the first part', "We've already finished the first part"],
                'Already стоит после have.', 'We have already finished the first part. Present Perfect с already.')
    k.translate('Мы отстаём от графика. Начните с We are.', ['We are behind schedule', 'We are behind the schedule'],
                'Нужно выражение behind schedule.', 'We are behind schedule. Behind schedule — с отставанием.')
    k.write('Менеджер спрашивает: “How is the report going?” Ответьте: «Он готов наполовину.» Начните с It is.',
            ['It is half done', 'It is half finished'], 'Нужно выражение half done.',
            'It is half done. Half done — сделано наполовину.',
            review=('Коллега спрашивает: “What is the progress?” Ответьте: «Он готов наполовину.» Напишите: ___',
                    'It is half done. Half done — сделано наполовину.'))
    k.write('Сообщите о следующем шаге: «Завтра я отправлю его.» Начните с Tomorrow.',
            ['Tomorrow I will send it', "Tomorrow I'll send it", 'Tomorrow I’ll send it'], 'Нужно will.',
            'Tomorrow I will send it. Will — обещание или решение.')
    k.relay('Коллега не видит таблицу. В таблице: Task 1 — done, Task 2 — half done, Task 3 — not started\n\n'
            'Скажите ему по-английски, что сделано. Начните с Task 1 is.',
            ['Task 1 is done', 'Task 1 is finished', 'Task 1 is complete'], 'Возьмите статус из таблицы.',
            'Task 1 is done. Done — сделано.')
    k.read('Project update: The design is finished. The first draft is half done. We have not tested the app yet. We are '
           'slightly behind schedule because of the holidays.', 'Why is the project behind schedule? Write two words.',
           ['the holidays', 'holidays', 'because of the holidays'], 'Найдите слова because of.',
           'Because of the holidays — отставание из-за праздников.')
    k.read('Message: Hi Tom, I have reviewed your draft. It is very good, but I have a few comments. Please check them by '
           'Friday. Anna', 'By when should Tom check the comments? Write the day.', ['Friday', 'by Friday'],
           'Найдите слова check them by.', 'Check them by Friday — проверить нужно к пятнице.')
    k.read('Checklist\nWrite draft — done\nSend for review — done\nFix comments — not yet\nSubmit — not yet',
           'How many tasks are done? Write the number in digits.', ['2'], 'Сосчитайте строки со словом done.',
           'Две задачи имеют статус done: черновик и отправка на проверку.')
    k.listen('I have finished the draft, but I have not sent it yet.', 'Коллега докладывает. Что ещё не сделано? Напишите два слова.',
             ['sent it', 'sent the draft'], 'Невыполненное названо после слова but.',
             'Говорящий: I have not sent it yet. Он ещё не отправил черновик.')
    k.dialogue(['Boss: How is the project going?', 'You: We are on schedule. The design is finished.',
                'Boss: Have you started testing?', 'You: Not yet. We will start on Monday.'],
               'Когда начнётся тестирование? Напишите день.', ['Monday', 'on Monday'], 'День назван в последней реплике.',
               'Вы говорите: We will start on Monday. Тестирование начнётся в понедельник.')
    k.dialogue(['Kate: Have you sent the invitations yet?', 'You: I have sent half of them.',
                'Kate: OK. Please send the rest today.'],
               'Сколько приглашений отправлено? Напишите одно слово.', ['half', 'half of them'], 'Ответ героя во второй реплике.',
               'Вы говорите: I have sent half of them. Отправлена половина.')
    k.listen('The first part is done. The second part is half done.', 'Отчёт о работе. Какая часть готова наполовину? Напишите одно слово.',
             ['second', 'the second'], 'Вторая часть названа во втором предложении.',
             'Говорящий: The second part is half done. Наполовину готова вторая часть.', transfer=True)
    k.read('Message: I have finished my part of the report, but I am waiting for your feedback. I cannot send it until you '
           'reply. Sam', 'What is Sam waiting for? Write two words.', ['your feedback', 'feedback'],
           'Найдите слова waiting for.', 'I am waiting for your feedback — Сэм ждёт ответа с замечаниями.', transfer=True)
    k.write('Начальник спрашивает: “Have you finished the test?” Ответьте: «Нет, ещё не закончил.» Начните с No.',
            ["No, I haven't finished it yet", 'No, I have not finished it yet', 'No, I haven’t finished it yet', 'No, not yet'],
            'Нужны have not и yet.', 'No, I haven’t finished it yet. Yet стоит в конце отрицания.', transfer=True)
    k.dialogue(['You: Has the manager approved the plan?', 'Colleague: Not yet. He is going to review it tomorrow.',
                'You: OK, thanks.'],
               'Когда руководитель проверит план? Напишите одно слово.', ['tomorrow'], 'Время названо во второй реплике.',
               'Коллега говорит: going to review it tomorrow. Проверит завтра.', transfer=True)
    k.create(units, 'A2', 'Что уже сделано',
             'Рассказать о прогрессе работы: что сделано, что ещё нет и каков следующий шаг.', (
                 'Прогресс описывают Present Perfect: I have finished the draft — «я закончил черновик»; I haven’t '
                 'started the report yet — «я ещё не начал отчёт». Для частичного результата: half done, on schedule, '
                 'behind schedule. Следующий шаг: I will send it tomorrow. Для русскоязычных: результат к сегодняшнему '
                 'дню — Present Perfect, а точное время — Past Simple: I finished it yesterday.'
                 '\n\nI have finished the first draft. — Я закончил первый черновик.\n'
                 'I haven’t started the report yet. — Я ещё не начал отчёт.'),
             INFO, 'I have finished the draft, but I have not sent it yet.')


def build_health_advice(units):
    k = Kit('a2.health-advice', 1)
    k.lex('healthy', 'здоровый, полезный', 'words',
          'Fruit and vegetables are ___. (Фрукты и овощи полезны. Начните с h.)',
          'I want to be more ___. (Я хочу быть здоровее. Начните с h.)',
          'Healthy — здоровый, полезный.')
    k.lex('sleep', 'спать, сон', 'words',
          'I need more ___. (Мне нужно больше сна. Начните с s.)',
          'Try to ___ eight hours. (Постарайтесь спать восемь часов. Начните с s.)',
          'Sleep — спать и сон.')
    k.lex('diet', 'питание, диета', 'words',
          'A good ___ includes fruit. (Хорошее питание включает фрукты. Начните с d.)',
          'I am on a ___. (Я на диете. Начните с d.)',
          'Diet — питание, диета.')
    k.lex('stress', 'стресс', 'words',
          'Too much ___ is bad for you. (Слишком много стресса вредно. Начните с s.)',
          'Walking helps with ___. (Прогулки помогают от стресса. Начните с s.)',
          'Stress — стресс; слово несчитаемое.')
    k.lex('advice', 'совет', 'words',
          'Can I ask for your ___? (Можно попросить у вас совета? Начните с a.)',
          'That is good ___. (Это хороший совет. Начните с a.)',
          'Advice — совет. Слово несчитаемое: some advice, а не an advice.')
    k.lex('flu', 'грипп', 'words',
          'I have the ___. (У меня грипп. Начните с f.)',
          'Stay at home if you have the ___. (Оставайтесь дома, если у вас грипп. Начните с f.)',
          'Flu — грипп.')
    k.lex('recover', 'поправляться', 'words',
          'It takes a week to ___. (Нужна неделя, чтобы выздороветь. Начните с r.)',
          'I hope you ___ soon. (Надеюсь, вы скоро поправитесь. Начните с r.)',
          'Recover — поправляться, восстанавливаться.')
    k.lex('stay in bed', 'лежать в постели', 'expressions',
          'You should ___ today. (Сегодня вам стоит остаться в постели. Три слова. Начните с s.)',
          'The doctor says I must ___. (Врач говорит, что мне нужно лежать. Три слова. Начните с s.)',
          'Stay in bed — оставаться в постели.')
    k.lex('take care', 'беречь себя', 'expressions',
          'Goodbye, and ___! (До свидания, берегите себя! Два слова. Начните с t.)',
          '___ of your back. (Берегите спину. Два слова. Начните с t.)',
          'Take care — беречь себя, позаботиться.')
    k.lex('plenty of', 'много, в достатке', 'expressions',
          'Drink ___ water. (Пейте много воды. Два слова. Начните с p.)',
          'You need ___ rest. (Вам нужно много отдыха. Два слова. Начните с p.)',
          'Plenty of — много, в достатке.')
    k.lex('get some rest', 'отдохнуть', 'expressions',
          'You should ___ tonight. (Вам стоит отдохнуть сегодня вечером. Три слова. Начните с g.)',
          'I need to ___ before the trip. (Мне нужно отдохнуть перед поездкой. Три слова. Начните с g.)',
          'Get some rest — отдохнуть.')
    k.lex('a good idea', 'хорошая идея', 'expressions',
          'It is ___ to see a doctor. (Хорошая идея сходить к врачу. Три слова. Начните с a.)',
          'That is ___. (Это хорошая идея. Три слова. Начните с a.)',
          'A good idea — хорошая идея.')

    k.choice('You ___ see a doctor.', 'should', ['should to', 'are should', 'shoulds'], 'После should глагол без to.',
             'You should see a doctor. После should глагол стоит в начальной форме.')
    k.choice('You ___ work tonight. You are very tired.', "shouldn't", ['should', 'must', 'can'], 'Нужен совет не делать.',
             "You shouldn't work tonight. Shouldn't — «не стоит».")
    k.cloze('What ___ I do? I have a headache. (Что мне делать?)', ['should'], 'Просьба о совете.',
            'What should I do? Should — совет.',
            review=('What ___ we do? It is very late. (Что нам делать?)', 'What should we do? Should — совет.'))
    k.cloze('You should not eat ___ sugar. (Не стоит есть слишком много сахара.)', ['too much'], 'Sugar несчитаемое.',
            'You should not eat too much sugar. С несчитаемыми используется too much.',
            review=('You should not drink ___ coffee. (Не стоит пить слишком много кофе.)',
                    'You should not drink too much coffee. С несчитаемыми используется too much.'))
    k.assemble('Посоветуйте: «Вам стоит отдохнуть.»', ['You should get some rest.'], 'Начните с You should.',
               'You should get some rest. Get some rest — отдохнуть.')
    k.assemble('Спросите: «Что мне делать?»', ['What should I do?'], 'Начните с What should.',
               'What should I do? Should — совет.')
    k.assemble('Скажите: «Вам не стоит так много работать.»', ["You shouldn't work so much.", 'You should not work so much.'],
               'Начните с You shouldn’t.', "You shouldn't work so much. Shouldn't — «не стоит».")
    k.fix('You should to drink more water. Исправьте фразу.', ['You should drink more water'],
          'После should нет to.', 'You should drink more water. После should глагол стоит без to.')
    k.fix('She should goes to bed early. Исправьте фразу.', ['She should go to bed early'],
          'После should глагол без -s.', 'She should go to bed early. После should глагол не меняется.')
    k.translate('Вам стоит сходить к врачу. Начните с You should.',
                ['You should see a doctor', 'You should go to the doctor', 'You should see the doctor'],
                'После should глагол без to.', 'You should see a doctor. See a doctor — сходить к врачу.')
    k.translate('Не стоит пить много кофе. Начните с You shouldn’t.',
                ["You shouldn't drink too much coffee", 'You should not drink too much coffee',
                 'You shouldn’t drink too much coffee', "You shouldn't drink much coffee",
                 'You shouldn’t drink much coffee'], 'После shouldn’t глагол без to.',
                "You shouldn't drink too much coffee. Shouldn't — «не стоит».")
    k.write('Друг говорит: “I have a sore throat.” Посоветуйте: «Вам стоит пить больше чая.» Начните с You should.',
            ['You should drink more tea'], 'После should глагол без to.',
            'You should drink more tea. После should глагол в начальной форме.',
            review=('Коллега жалуется: “My throat hurts.” Посоветуйте: «Вам стоит пить больше чая.» Напишите: ___',
                    'You should drink more tea. После should глагол в начальной форме.'))
    k.write('Объясните совет: «Вам стоит остаться в постели, потому что у вас грипп.» Начните с You should.',
            ['You should stay in bed because you have the flu', 'You should stay in bed because you have flu'],
            'Причину вводит слово because.', 'You should stay in bed because you have the flu. Because вводит причину.')
    k.relay('Пациент не видит записку. В записке: Rest for three days. Drink plenty of water.\n\n'
            'Скажите ему по-английски, сколько дней отдыхать. Начните с You should rest.',
            ['You should rest for three days', 'You should rest for 3 days'], 'Возьмите срок из записки.',
            'You should rest for three days. For — на какой срок.')
    k.read('Doctor’s advice: You have the flu. You should stay in bed for three days. Drink plenty of water and take one '
           'tablet in the evening. Do not go to work.', 'How many days should the patient stay in bed? Write the number in digits.',
           ['3'], 'Найдите слова stay in bed.', 'Stay in bed for three days — лежать три дня.')
    k.read('Message: I feel much better, thank you for the advice. I am going to sleep eight hours every night and eat more '
           'fruit. Mia', 'What will Mia eat more of? Write one word.', ['fruit'], 'Найдите слова eat more.',
           'Eat more fruit — Миа будет есть больше фруктов.')
    k.read('Health tips\n1. Sleep seven to eight hours.\n2. Walk for thirty minutes a day.\n3. Do not eat too much sugar.',
           'How long should you walk every day? Write the number in digits.', ['30', 'thirty'], 'Найдите слово Walk.',
           'Walk for thirty minutes — гулять нужно тридцать минут.')
    k.listen('You should rest and drink plenty of water.', 'Врач даёт совет. Что нужно пить? Напишите одно слово.',
             ['water'], 'Напиток назван в конце.', 'Врач: drink plenty of water. Нужно пить воду.')
    k.dialogue(['Doctor: What is the matter?', 'You: I feel tired all the time.', 'Doctor: Do you sleep enough?',
                'You: No, only five hours.'],
               'Сколько часов спит герой? Напишите цифрой.', ['5', 'five'], 'Число названо в последней реплике.',
               'Вы говорите: only five hours. Вы спите пять часов.')
    k.dialogue(['Anna: I have a headache again.', 'Tom: You should drink more water and take a break.', 'Anna: Good idea.'],
               'Что советует Том сначала? Напишите три слова.', ['drink more water'], 'Первый совет в реплике Тома.',
               'Том говорит: drink more water. Сначала нужно пить больше воды.')
    k.listen('You should not work tonight. Get some rest.', 'Совет. Что нельзя делать сегодня вечером? Напишите одно слово.',
             ['work'], 'Запрещённое действие названо после слов should not.', 'Говорящий: should not work. Работать нельзя.',
             transfer=True)
    k.read('Note: Take care! You have a cold, so you should stay at home and rest. Call me if you need anything. Max',
           'Where should the reader stay? Write two words.', ['at home'], 'Найдите слова stay at.',
           'Stay at home — оставаться дома.', transfer=True)
    k.write('Друг спрашивает: “What should I do?” Посоветуйте: «Вам стоит отдохнуть.» Начните с You should.',
            ['You should rest', 'You should get some rest', 'You should have a rest'], 'После should глагол без to.',
            'You should rest. Should — совет.', transfer=True)
    k.dialogue(['You: I do not feel well.', 'Colleague: You should go home and sleep.', 'You: Yes, I will go now.'],
               'Куда должен пойти герой? Напишите одно слово.', ['home'], 'Место названо во второй реплике.',
               'Коллега говорит: go home. Нужно идти домой.', transfer=True)
    k.create(units, 'A2', 'Советы и здоровье',
             'Попросить совета, дать совет и объяснить его причину.', (
                 'Совет дают с should и shouldn’t: You should rest — «Вам стоит отдохнуть», You shouldn’t work '
                 'tonight — «Не стоит работать». Вопрос: What should I do? Количество: too much с несчитаемыми, too many '
                 'с исчисляемыми, plenty of — «много». Для русскоязычных: после should глагол без to — You should see a '
                 'doctor, а не «You should to see».'
                 '\n\nYou should drink more water. — Вам стоит пить больше воды.\n'
                 'You shouldn’t sit all day. — Не стоит сидеть весь день.'),
             INFO, 'You should rest and drink more water.')


def build_video_calls(units):
    k = Kit('a2.video-calls', 1)
    k.lex('microphone', 'микрофон', 'words',
          'My ___ does not work. (Мой микрофон не работает. Начните с m.)',
          'Please check your ___. (Пожалуйста, проверьте микрофон. Начните с m.)',
          'Microphone — микрофон.')
    k.lex('camera', 'камера', 'words',
          'Please turn on your ___. (Пожалуйста, включите камеру. Начните с c.)',
          'The ___ is off. (Камера выключена. Начните с c.)',
          'Camera — камера.')
    k.lex('speaker', 'динамик, докладчик', 'words',
          'The ___ is too quiet. (Динамик слишком тихий. Начните с s.)',
          'Who is the next ___? (Кто следующий докладчик? Начните с s.)',
          'Speaker — динамик, а также докладчик.')
    k.lex('mute', 'отключать звук', 'words',
          'Please ___ your microphone. (Пожалуйста, отключите свой микрофон. Начните с m.)',
          'I will ___ myself while others speak. (Я отключу звук, пока говорят другие. Начните с m.)',
          'Mute — отключить звук.')
    k.lex('share', 'делиться, показывать', 'words',
          'I will ___ my screen. (Я покажу свой экран. Начните с s.)',
          'Can you ___ the file? (Можете поделиться файлом? Начните с s.)',
          'Share — делиться, показывать.')
    k.lex('link', 'ссылка', 'words',
          'I will send you the ___. (Я пришлю вам ссылку. Начните с l.)',
          'Click the ___ to join. (Нажмите на ссылку, чтобы подключиться. Начните с l.)',
          'Link — ссылка.')
    k.lex('echo', 'эхо', 'words',
          'There is an ___ on the line. (В линии эхо. Начните с e.)',
          'I can hear an ___ when you speak. (Я слышу эхо, когда вы говорите. Начните с e.)',
          'Echo — эхо.')
    k.lex('volume', 'громкость', 'words',
          'Please turn the ___ up. (Пожалуйста, сделайте громче. Начните с v.)',
          'The ___ is too low. (Громкость слишком низкая. Начните с v.)',
          'Volume — громкость.')
    k.lex('turn up', 'сделать громче', 'phrasal',
          'Could you ___ the sound? (Можете сделать звук громче? Два слова. Начните с t.)',
          'I will ___ the volume. (Я сделаю громче. Два слова. Начните с t.)',
          'Turn up — сделать громче. Turn down — сделать тише.')
    k.lex('turn down', 'сделать тише', 'phrasal',
          'Please ___ the music. (Пожалуйста, сделайте музыку потише. Два слова. Начните с t.)',
          'Could you ___ the volume? (Можете убавить громкость? Два слова. Начните с t.)',
          'Turn down — сделать тише.')
    k.lex('break up', 'прерываться', 'phrasal',
          'Your voice is starting to ___. (Ваш голос начинает прерываться. Два слова. Начните с b.)',
          'I think the line will ___. (Думаю, связь будет прерываться. Два слова. Начните с b.)',
          'Break up — прерываться (о связи или звуке).')
    k.lex('on mute', 'с выключенным микрофоном', 'expressions',
          'Sorry, I was ___. (Простите, у меня был выключен микрофон. Три слова. Начните с o.)',
          'You are ___. We cannot hear you. (У вас выключен микрофон. Нас не слышно. Три слова. Начните с o.)',
          'On mute — с выключенным микрофоном.')

    k.choice('Can you ___ me?', 'hear', ['listen', 'hearing', 'hears'], 'Нужно слово о звуке.',
             'Can you hear me? После can глагол без to.')
    k.choice('You are ___ mute. We cannot hear you.', 'on', ['in', 'at', 'by'], 'Устойчивое выражение.',
             'On mute — с выключенным микрофоном.')
    k.cloze('I cannot ___ your screen. (Я не вижу ваш экран.)', ['see'], 'Нужен глагол зрения.',
            'I cannot see your screen. После cannot глагол без to.',
            review=('We cannot ___ you. Please turn on the camera. (Мы вас не видим. Включите камеру.)',
                    'We cannot see you. После cannot глагол без to.'))
    k.cloze('Could you turn the volume ___? (Можете сделать громче?)', ['up'], 'Громче — вверх.',
            'Turn the volume up — сделать громче.',
            review=('Please turn the sound ___. (Пожалуйста, сделайте звук громче.)', 'Turn the sound up — сделать звук громче.'))
    k.assemble('Спросите: «Вы меня слышите?»', ['Can you hear me?'], 'Начните с Can you.',
               'Can you hear me? После can глагол без to.')
    k.assemble('Скажите: «Я не вижу ваш экран.»', ["I can't see your screen.", 'I cannot see your screen.'],
               'Начните с I can’t.', "I can't see your screen. После can't глагол без to.")
    k.assemble('Скажите: «Я покажу свой экран.»', ['I will share my screen.'], 'Начните с I will.',
               'I will share my screen. Share — показывать.')
    k.fix('I cannot hear you good. Исправьте фразу.', ['I cannot hear you well', "I can't hear you well", 'I can’t hear you well'],
          'Нужно наречие.', 'I cannot hear you well. Well — наречие, good — прилагательное.')
    k.fix('You are in mute. Исправьте предлог.', ['You are on mute'], 'Нужен другой предлог.',
          'You are on mute. On mute — устойчивое выражение.')
    k.translate('У вас выключен микрофон. Начните с You are.', ['You are on mute', "You're on mute", 'You’re on mute'],
                'Нужно выражение on mute.', 'You are on mute. On mute — с выключенным микрофоном.')
    k.translate('Можете сделать погромче? Начните с Could you.',
                ['Could you turn it up', 'Could you turn the volume up', 'Could you turn up the volume'],
                'Нужно turn up.', 'Could you turn it up? Turn up — сделать громче.')
    k.write('Докладчик молчит. Скажите: «Мы вас не слышим.» Начните с We cannot.',
            ['We cannot hear you', "We can't hear you", 'We can’t hear you'], 'После cannot глагол без to.',
            'We cannot hear you. После cannot глагол стоит без to.',
            review=('Докладчик говорит, но звука нет. Скажите: «Мы вас не слышим.» Напишите: ___',
                    'We cannot hear you. После cannot глагол стоит без to.'))
    k.write('Предложите: «Я пришлю вам ссылку.» Начните с I will.', ['I will send you the link', 'I will send you a link'],
            'Нужно слово link.', 'I will send you the link. Will — обещание.')
    k.relay('Коллега не видит чат. В чате: Meeting link: meet.example.com/abc\n\n'
            'Скажите ему по-английски, что ссылка в чате. Начните с The link is.', ['The link is in the chat'],
            'Возьмите место ссылки из чата.', 'The link is in the chat. In the chat — в чате.')
    k.read('Message: The call is at ten. Click the link, turn on your camera and mute your microphone until you speak. If '
           'the sound is bad, use headphones.', 'What should you mute? Write two words.',
           ['your microphone', 'the microphone', 'microphone'], 'Найдите слово mute.',
           'Mute your microphone — отключите микрофон, пока не говорите.')
    k.read('Chat: Anna: I can hear an echo. Tom: Sorry, I will turn down the speaker. Anna: Better now, thanks.',
           'What will Tom turn down? Write two words.', ['the speaker', 'speaker'], 'Найдите слова turn down.',
           'I will turn down the speaker — Том убавит динамик.')
    k.read('Message: The link does not work. I will send you a new one in five minutes. Please wait. Eva',
           'How long will Eva take? Write the number in digits.', ['5', 'five'], 'Найдите слова in … minutes.',
           'In five minutes — через пять минут.')
    k.listen('Sorry, I was on mute. Can you hear me now?', 'Говорящий извиняется. Что с его микрофоном было? Напишите одно слово.',
             ['mute', 'on mute', 'muted'], 'Причина названа после слов I was.', 'Говорящий: I was on mute. Микрофон был выключен.')
    k.dialogue(['Sam: Can you see my screen?', 'You: No, I cannot. It is black.', 'Sam: Wait, I will share it again.',
                'You: Now I can see it.'],
               'Что Sam сделает снова? Напишите три слова.', ['share it again'], 'Действие названо в третьей реплике.',
               'Sam говорит: I will share it again. Он снова покажет экран.')
    k.dialogue(['Jo: Your voice is breaking up.', 'You: Sorry, my connection is bad. I will turn off the camera.',
                'Jo: Good idea.'],
               'Что выключит герой? Напишите два слова.', ['the camera', 'camera'], 'Действие названо во второй реплике.',
               'Вы говорите: I will turn off the camera. Вы выключите камеру.')
    k.listen('Please turn on your camera and mute your microphone.', 'Инструкция. Что нужно включить? Напишите два слова.',
             ['your camera', 'the camera', 'camera'], 'Включить нужно первое названное.', 'Инструкция: turn on your camera. Нужно включить камеру.',
             transfer=True)
    k.read('Note: I cannot join the call because my microphone does not work. I will write in the chat. Please share the '
           'link again. Ben', 'Where will Ben write? Write two words.', ['the chat', 'in the chat'], 'Найдите слова I will write.',
           'I will write in the chat — Бен будет писать в чате.', transfer=True)
    k.write('Коллега спрашивает: “Can you hear me?” Ответьте: «Да, но звук слишком тихий.» Начните с Yes.',
            ['Yes, but the sound is too quiet', 'Yes but the sound is too quiet', 'Yes, but the volume is too low',
             'Yes but the volume is too low'], 'Нужно слово too.', 'Yes, but the sound is too quiet. Too quiet — слишком тихий.',
            transfer=True)
    k.dialogue(['You: I can hear an echo.', 'Colleague: Sorry, I will use headphones.', 'You: Thanks, that is better.'],
               'Чем воспользуется коллега? Напишите одно слово.', ['headphones'], 'Предмет назван во второй реплике.',
               'Коллега говорит: I will use headphones. Он наденет наушники.', transfer=True)
    k.create(units, 'A2', 'Видеозвонки и сообщения',
             'Провести рабочий видеозвонок: проверить звук, показать экран и исправить простые проблемы.', (
                 'На видеозвонке часто нужны фразы: Can you hear me? — «Вы меня слышите?», You’re on mute — «У вас '
                 'выключен микрофон», I can’t see your screen — «Я не вижу ваш экран». Share your screen — показать '
                 'экран, turn up и turn down — сделать громче и тише. Для русскоязычных: после can’t hear и can’t see '
                 'нужен объект — I can’t hear you.'
                 '\n\nCan you hear me? — Вы меня слышите?\nYou’re on mute. — У вас выключен микрофон.'),
             INFO, 'Can you hear me? I will share my screen.')
