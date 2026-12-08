from UnitKit import Kit

DESCRIPTORS = ('a2.vocabulary.range', 'a2.reading.messages')


def extend_a2_forms_and_changes(units):
    k = Kit('a2.forms-and-changes', 1)
    k.lex('signature', 'подпись', 'words',
          'Please write your ___ at the bottom. (Пожалуйста, поставьте подпись внизу. Начните с s.)',
          'The form is not valid without a ___. (Без подписи форма недействительна. Начните с s.)',
          'Signature — подпись. Глагол от этого слова: sign.')
    k.lex('tick', 'отметить галочкой', 'words',
          '___ the box if you agree. (Поставьте галочку в окошке, если вы согласны. Начните с t.)',
          'Please ___ one answer. (Пожалуйста, отметьте галочкой один ответ. Начните с t.)',
          'Tick — поставить галочку. В американском английском чаще check.')
    k.lex('details', 'подробности, данные', 'words',
          'Please send me the ___ of the meeting. (Пожалуйста, пришлите мне подробности встречи. Начните с d.)',
          'Please give your contact ___. (Пожалуйста, укажите свои контактные данные. Начните с d.)',
          'Details — подробности, данные. Слово обычно во множественном числе: contact details.')
    k.lex('hang up', 'положить трубку', 'phrasal',
          'Please don’t ___. I will find the answer. (Пожалуйста, не вешайте трубку. Я найду ответ. Два слова с hang.)',
          'I have to ___ now. My train is coming. (Мне нужно положить трубку. Мой поезд подходит. Два слова с hang.)',
          'Hang up — закончить телефонный разговор. Hold on — подождать на линии.')
    k.lex('call off', 'отменить', 'phrasal',
          'They will ___ the match because of the rain. (Они отменят матч из-за дождя. Два слова с call.)',
          'We had to ___ the meeting. (Нам пришлось отменить встречу. Два слова с call.)',
          'Call off — отменить запланированное событие. Звучит разговорнее, чем cancel.')
    k.lex('leave a message', 'оставить сообщение', 'expressions',
          'She is not here. Can I ___? (Её нет. Можно оставить сообщение? Три слова с leave.)',
          'I called twice, so I will ___ this time. (Я звонил дважды, поэтому в этот раз оставлю сообщение. Три слова с leave.)',
          'Leave a message — оставить сообщение. Принимающий звонок говорит take a message.')
    k.lex('get through', 'дозвониться', 'phrasal',
          'I can’t ___ to the doctor’s office. The line is busy. (Не могу дозвониться до кабинета врача. Линия занята. Два слова с get.)',
          'It is hard to ___ on Monday morning. (В понедельник утром трудно дозвониться. Два слова с get.)',
          'Get through — дозвониться. После through часто идёт to: get through to the office.')
    k.lex('cross out', 'зачеркнуть', 'phrasal',
          'Please ___ the wrong answer. (Пожалуйста, зачеркните неверный ответ. Два слова с cross.)',
          'If you make a mistake, ___ the word and write it again. (Если ошибётесь, зачеркните слово и напишите заново. Два слова с cross.)',
          'Cross out — зачеркнуть. Не путайте с tick — отметить галочкой.')
    k.lex('application form', 'заявление, анкета', 'expressions',
          'Please fill in the ___ and sign it. (Пожалуйста, заполните анкету и подпишите её. Два слова. Начните с a.)',
          'I downloaded the ___ from the website. (Я скачал анкету с сайта. Два слова. Начните с a.)',
          'Application form — анкета или заявление, которое заполняют, чтобы что-то получить.')

    k.choice('Please ___ the box next to your answer.', 'tick', ['hang up', 'call off', 'get through'],
             'Нужно действие с формой.', 'Tick — отметить галочкой. Hang up — положить трубку.')
    k.choice('Hello? I can’t hear you. I will ___ and call you back.', 'hang up',
             ['call off', 'cross out', 'tick'], 'Речь о телефонном разговоре.',
             'Hang up — положить трубку. Call off — отменить событие.')
    k.fix('We had to cancel off the meeting. Исправьте фразу.', ['We had to call off the meeting'],
          'Нужен фразовый глагол с call.', 'We had to call off the meeting. Call off — отменить запланированное.')
    k.translate('Пожалуйста, не вешайте трубку. Начните с Please.',
                ['Please do not hang up', 'Please don’t hang up', "Please don't hang up"],
                'Нужны do not и hang up.', 'Please do not hang up. Do not стоит перед начальной формой глагола.')
    k.assemble('Скажите: «Пожалуйста, поставьте подпись внизу.»', ['Please write your signature at the bottom.'],
               'Начните с Please write.', 'Please write your signature at the bottom. Signature — подпись.')
    k.assemble('Спросите: «Можно оставить сообщение?»', ['Can I leave a message?'], 'Начните с Can I.',
               'Can I leave a message? Leave a message — оставить сообщение.')
    k.read('You can change your booking by phone. Call us and give your name and the date of your booking. If nobody '
           'answers, leave a message with your details. We will call you back the same day.',
           'When will they call you back? Write three words.', ['the same day', 'same day'],
           'Найдите слова call you back.', 'We will call you back the same day — вам перезвонят в тот же день.')
    k.apply(units, None, (
        'Формы и звонки состоят из коротких действий. Fill in — заполнить, tick — отметить галочкой, cross out — '
        'зачеркнуть, write down — записать. По телефону: call back — перезвонить, hang up — положить трубку, get '
        'through — дозвониться, leave a message — оставить сообщение. Call off — отменить. Для русскоязычных: слово '
        'details чаще стоит во множественном числе: please send me the details.'
        '\n\nPlease tick the box. — Пожалуйста, поставьте галочку.\n'
        'I will call you back. — Я вам перезвоню.'), DESCRIPTORS, None)
