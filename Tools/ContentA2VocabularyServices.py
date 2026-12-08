from UnitKit import Kit

DESCRIPTORS = ('a2.vocabulary.range', 'a2.reading.messages')


def extend_health_visit(units):
    k = Kit('a2.health-visit', 1)
    k.lex('waiting room', 'зал ожидания', 'words',
          'Please take a seat in the ___. (Зал ожидания, два слова на w.)',
          'The dentist called my name while I was in the ___. (Зал ожидания, два слова на w.)',
          'Waiting room — зал ожидания. In the waiting room — в зале ожидания.')
    k.lex('receptionist', 'администратор на стойке регистрации', 'words',
          'Tell the ___ your name when you arrive at the clinic. (Администратор, на r.)',
          'The ___ at the dental clinic moved my appointment to Friday. (Администратор, на r.)',
          'Receptionist — человек на стойке, reception — стойка или зона приёма.')
    k.lex('runny nose', 'насморк', 'words',
          'My eyes are fine, but I have a ___. (Насморк, два слова на r.)',
          'I woke up with a ___ and a cough. (Насморк, два слова на r.)',
          'A runny nose — насморк. Говорят have a runny nose.')
    k.lex('medical history', 'история перенесённых заболеваний', 'words',
          'The doctor asked about my ___ before the examination. (История болезней, два слова на m.)',
          'On the form, write about past illnesses under “___”. (История болезней, два слова на m.)',
          'Medical history — сведения о перенесённых заболеваниях и лечении.')
    k.lex('check-up', 'профилактический осмотр', 'words',
          'I feel fine. I am here for a routine ___. (Профилактический осмотр, на c.)',
          'I booked a dental ___, although my teeth feel fine. (Профилактический осмотр, на c.)',
          'Check-up — профилактический осмотр. Американское написание: checkup.',
          answers=['check-up', 'checkup'])
    k.lex('painkiller', 'обезболивающее', 'words',
          'I asked the pharmacist whether this ___ could help with my headache. (Обезболивающее, на p.)',
          'The dentist told me the name of a ___ for my toothache. (Обезболивающее, на p.)',
          'Painkiller — лекарство, которое уменьшает боль.')
    k.lex('side effect', 'побочный эффект', 'words',
          'Is feeling sleepy a common ___ of this medicine? (Побочный эффект, два слова на s.)',
          'I asked the pharmacist if dry mouth could be a ___. (Побочный эффект, два слова на s.)',
          'Side effect — побочный эффект. A side effect of the medicine — побочный эффект лекарства.')
    k.lex('follow-up', 'повторный приём', 'words',
          'The nurse booked a ___ for next week so we can discuss the test results. (Повторный приём, на f.)',
          'After my first visit, the clinic called to arrange a ___. (Повторный приём, на f.)',
          'Follow-up — повторный приём в этом контексте. Как глагол follow up пишется без дефиса.')
    k.lex('blood test', 'анализ крови', 'words',
          'The nurse took a small sample for a ___. (Анализ крови, два слова на b.)',
          'I will get the results of my ___ on Monday. (Анализ крови, два слова на b.)',
          'Blood test — анализ крови. The results of a blood test — результаты анализа крови.')

    k.choice('I would like to ___ an appointment with Dr Lee.', 'make', ['do', 'put', 'take'],
             'Как говорят «записаться на приём»?', 'Make an appointment — записаться на приём.')
    k.choice('I have a fever. I still need to see the doctor. A fever is a ___.', 'symptom',
             ['prescription', 'receptionist', 'check-up'], 'Жар — признак болезни.',
             'Symptom — симптом. Prescription — рецепт, а check-up — осмотр.')
    k.fix('I have runny nose. Добавьте пропущенное слово.', ['I have a runny nose'],
          'Перед runny nose нужен артикль.', 'A runny nose — устойчивое сочетание с артиклем a.')
    k.translate('У меня кашель. Начните с I have.', ['I have a cough'], 'Перед cough нужен артикль a.',
                'I have a cough — у меня кашель.')
    k.assemble('Спросите: «Это побочный эффект?»', ['Is this a side effect?'], 'Начните с Is this.',
               'В общем вопросе Is стоит перед this.')
    k.assemble('Скажите: «Мне нужен повторный приём».', ['I need a follow-up.'], 'Начните с I need.',
               'A follow-up — повторный приём после первого визита.')
    k.read('Clinic message: Your check-up on Monday will start at 10:30. Please wait in room 4.',
           'Which room should you wait in? Write the number.', ['4'], 'Ищите room.',
           'Room 4 — кабинет 4. 10:30 — время начала.')
    k.apply(units, None, (
        'Для записи скажите make an appointment. Routine check-up — профилактический осмотр, а follow-up — '
        'повторный приём после первого визита. Symptom — признак болезни, prescription — рецепт на лекарство. '
        'В русском «у меня кашель» нет артикля, а по-английски нужен a: a cough, a fever, a runny nose.'
        '\n\nI’d like to make an appointment. — Я хотел бы записаться.\n'
        'I have a runny nose. — У меня насморк.'), DESCRIPTORS, None)


def extend_service_desk(units):
    k = Kit('a2.service-desk', 1)
    k.lex('request', 'запрос, просьба', 'words',
          'I sent a ___ to move my booking to Friday. (Запрос, на r.)',
          'The hotel received our ___ for a quiet room. (Просьба, на r.)',
          'Request как существительное означает «запрос» или «просьба»: send a request.')
    k.lex('confirm in writing', 'подтвердить письменно', 'expressions',
          'Could you ___ that the new time is 3 p.m.? (Подтвердить письменно, три слова на c.)',
          'The agent agreed to ___ that the fee had been removed. (Подтвердить письменно, три слова на c.)',
          'Confirm in writing — подтвердить письменно, например по электронной почте.')
    k.lex('reference number', 'номер обращения или брони', 'words',
          'Please quote your ___ when you call us about the booking. (Номер брони, два слова на r.)',
          'The email gives a ___ for my repair request: R341. (Номер обращения, два слова на r.)',
          'Reference number — номер, по которому можно найти ваше обращение или бронь.')
    k.lex('customer service', 'служба поддержки клиентов', 'words',
          'Contact ___ if your order does not arrive. (Служба поддержки, два слова на c.)',
          'The shop asked me to email ___ for a copy of the receipt. (Служба поддержки, два слова на c.)',
          'Customer service — служба поддержки или обслуживание клиентов, в зависимости от контекста.')
    k.lex('get back to', 'ответить позже, снова связаться с', 'phrasal',
          'I need to check the fee. I will ___ you tomorrow. (Снова свяжусь, три слова на g.)',
          'Could you ___ me after you speak to the manager? (Связаться со мной после, три слова на g.)',
          'Get back to someone — ответить или связаться с человеком позже.')
    k.lex('within two days', 'в течение двух дней', 'expressions',
          'We will reply ___. (В течение двух дней, три слова на w.)',
          'If the form is complete, you will receive an email ___. (В течение двух дней, три слова на w.)',
          'Within two days — в любой момент до истечения двух дней.')
    k.lex('as soon as possible', 'как можно скорее', 'expressions',
          'Please send the missing details ___. (Как можно скорее, четыре слова на a.)',
          'Call us ___ if you cannot open the file. (Как можно скорее, четыре слова на a.)',
          'As soon as possible — как можно скорее. Выражение не задаёт точный срок.')
    k.lex('would you mind', 'вы не против', 'expressions',
          '___ repeating the last number? (Вы не против повторить, три слова на w.)',
          '___ checking the new address? (Вы не против проверить, три слова на w.)',
          'Would you mind + глагол с -ing — вежливая просьба.')
    k.lex('thank you for your patience', 'спасибо за терпение', 'expressions',
          '___ while we check your request. (Спасибо за терпение, пять слов на t.)',
          'The agent ended the call by saying, “___.” (Спасибо за терпение, пять слов на t.)',
          'Thank you for your patience — вежливая благодарность за ожидание.')

    k.choice('Please let me ___ if you need a new copy.', 'know', ['to know', 'knowing', 'knew'],
             'После let me нужен глагол без to.', 'Let me know — сообщите мне.')
    k.choice('It is now 2 p.m. I need your reply by 4 p.m. ___.', 'at the latest',
             ['in advance', 'as usual', 'on average'], 'Четыре часа — крайний срок.',
             'By 4 p.m. at the latest — не позднее четырёх часов.')
    k.fix('Would you mind to check the date? Замените to check.', ['Would you mind checking the date'],
          'После mind используйте форму с -ing.', 'Would you mind checking the date? — Не могли бы вы проверить дату?')
    k.translate('Пожалуйста, сообщите мне заранее. Начните с Please let me.',
                ['Please let me know in advance'], 'Заранее — in advance.',
                'Please let me know — пожалуйста, сообщите мне. In advance уточняет, когда.')
    k.assemble('Спросите: «Можно ли изменить дату?»', ['Is it possible to change the date?'],
               'Начните с Is it.', 'Is it possible to + глагол — вежливый вопрос о возможности.')
    k.assemble('Скажите: «Я отвечу вам завтра».', ['I will get back to you tomorrow.'], 'Используйте get back to.',
               'Get back to you — ответить вам позже. Tomorrow уточняет срок.')
    k.read('Thanks for your request. Your reference number is R341. We will get back to you within two days.',
           'What is the reference number?', ['R341'], 'Номер стоит после reference number.',
           'R341 — номер обращения. Within two days — срок ответа.')
    k.apply(units, None, (
        'В службе поддержки удобно спросить Is it possible to …? или Would you mind …? После possible ставьте to '
        'перед глаголом, после mind — форму с -ing. In advance означает «заранее», at the latest — «самое позднее», '
        'а within two days — «в течение двух дней». В переводе «сообщите мне» в выражении let me know нужен глагол '
        'know без to.'
        '\n\nWould you mind checking the date? — Не могли бы вы проверить дату?\n'
        'Please let me know by Friday at the latest. — Сообщите мне самое позднее к пятнице.'), DESCRIPTORS, None)


def extend_travel_changes(units):
    k = Kit('a2.travel-changes', 1)
    k.lex('replacement bus', 'автобус взамен поезда', 'words',
          'No trains are running today. Take the ___ outside the station. (Автобус взамен поезда, два слова на r.)',
          'We got to Bath on a ___ while the railway line was closed. (Автобус взамен поезда, два слова на r.)',
          'Replacement bus — автобус, который заменяет отменённый поезд или другой транспорт.')
    k.lex('departure board', 'табло отправлений', 'words',
          'Look at the ___ to see if the 9:15 train is late. (Табло отправлений, два слова на d.)',
          'The new gate for our flight is on the ___. (Табло отправлений, два слова на d.)',
          'Departure board — табло отправлений. Arrival board показывает прибытия.')
    k.lex('ticket office', 'билетная касса', 'words',
          'The machine is broken. Buy your ticket at the ___. (Билетная касса, два слова на t.)',
          'The ___ at the bus station closes at six. (Билетная касса, два слова на t.)',
          'Ticket office — касса, где продают билеты.')
    k.lex('track number', 'номер пути', 'words',
          'In New York, check the ___ for your train on the screen. (Номер пути, два слова на t.)',
          'My ticket shows a seat number, but it does not show the ___. (Номер пути, два слова на t.)',
          'Track number — номер пути. В США на табло часто пишут Track 3, в Великобритании — Platform 3.')
    k.lex('final stop', 'конечная остановка', 'words',
          'The bus goes no farther than the airport. That is its ___. (Конечная остановка, два слова на f.)',
          'Please take all your bags with you. This is the ___. (Конечная остановка, два слова на f.)',
          'Final stop — конечная остановка маршрута.')
    k.lex('waiting area', 'зона ожидания', 'words',
          'Stay in the ___ until the gate opens. (Зона ожидания, два слова на w.)',
          'There are seats near the bus station entrance in the ___. (Зона ожидания, два слова на w.)',
          'Waiting area — зона ожидания, которая может быть частью большого помещения.')
    k.lex('connecting train', 'поезд для пересадки', 'words',
          'Our first train is late, so we may miss the ___ to Leeds. (Поезд для пересадки, два слова на c.)',
          'Change at York. The ___ leaves from platform two. (Поезд для пересадки, два слова на c.)',
          'Connecting train — следующий поезд, на который пересаживаются по пути.')
    k.lex('rail pass', 'железнодорожный проездной', 'words',
          'I will take several trains this week, so I bought a ___. (Железнодорожный проездной, два слова на r.)',
          'Can I use this ___ on trains to Oxford? (Железнодорожный проездной, два слова на r.)',
          'Rail pass — проездной, который действует на нескольких поездках или маршрутах.')
    k.lex('seat reservation', 'бронь места', 'words',
          'My ticket lets me travel, but I still need a ___ to be sure I can sit down. (Бронь места, два слова на s.)',
          'The ___ says I am in seat 12A. (Бронь места, два слова на s.)',
          'Seat reservation — бронь конкретного места. Билет и бронь могут оформляться отдельно.')

    k.choice('The 8:15 was ___. It will not run at all.', 'cancelled', ['delayed', 'full', 'early'],
             'Поезд вообще не поедет.', 'Cancelled означает «отменён». Delayed означает «задерживается».')
    k.choice('I am going to York and coming back today. I need a ___.', 'return ticket',
             ['single ticket', 'seat number', 'departure board'], 'Нужен билет туда и обратно.',
             'Return ticket — билет туда и обратно. Single ticket — билет в одну сторону.')
    k.fix('The train leaves from the platform three. Уберите лишнее слово.',
          ['The train leaves from platform three'], 'Перед обозначением platform three артикль не нужен.',
          'Говорят from platform three, как from gate five.')
    k.translate('Поезд задерживается. Используйте delayed.', ['The train is delayed'],
                'Перед delayed поставьте is.', 'The train is delayed — поезд задерживается.')
    k.assemble('Спросите: «Где билетная касса?»', ['Where is the ticket office?'], 'Начните с Where is.',
               'Where is …? — вопрос о местоположении.')
    k.assemble('Скажите: «Я пропустил поезд для пересадки».', ['I missed my connecting train.'],
               'Используйте missed my.', 'Missed my connecting train — не успел на поезд при пересадке.')
    k.read('No trains to Bath today. The replacement bus leaves from the side entrance at 11:20.',
           'Which entrance does the replacement bus leave from? Use two words.', ['side entrance'],
           'Найдите место после leaves from.', 'Side entrance — боковой вход. 11:20 — время отправления.')
    k.apply(units, None, (
        'На табло delayed означает задержку, а cancelled — отмену. При отмене рейса ищите replacement bus. '
        'Return ticket — билет туда и обратно, seat reservation — бронь конкретного места. '
        'В русском говорят «с третьей платформы», а в английском номер обычно стоит после слова platform: '
        'from platform three, без артикля.'
        '\n\nThe train is delayed. — Поезд задерживается.\n'
        'The replacement bus leaves from the main entrance. — Автобус взамен поезда отправляется от главного входа.'),
            DESCRIPTORS, None)