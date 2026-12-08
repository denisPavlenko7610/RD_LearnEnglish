from UnitKit import Kit

GOAL = 'Спросить, когда открыто нужное место, и понять расписание работы.'

RULE = (
    'What time does … open? — вопрос о часах открытия. At ставьте перед точным временем, on — перед днями недели. '
    'Open from nine to five — открыто с девяти до пяти; open until six — открыто до шести. '
    'Для русскоязычных: после does глагол без -s (What time does it close?), а время 9:30 читают nine thirty '
    'или half past nine.'
    '\n\nWhat time does the library open? — Во сколько открывается библиотека?\n'
    'It opens at ten on Sundays. — По воскресеньям она открывается в десять.'
)

MODEL = 'What time does the library open on Sundays?'

DESCRIPTORS = (
    'a1.interaction.information',
    'a1.production.routines',
    'a1.listening.short-statements',
    'a1.reading.orientation',
    'a1.writing.messages',
    'a1.mediation.relay',
)


def extend_opening_hours(units):
    k = Kit('a1.opening-hours', 6)
    k.lex('open', 'открытый, открываться', 'words',
          'The shop is ___ from nine to six. (Магазин открыт с девяти до шести. Начните с o.)',
          'What time does the bank ___? (Во сколько банк открывается? Начните с o.)',
          'Open — открытый и открываться: The shop is open. The shop opens at nine.')
    k.lex('closed', 'закрытый', 'words',
          'The museum is ___ on Mondays. (По понедельникам музей закрыт. Начните с c.)',
          'Sorry, we are ___ today. (Простите, сегодня мы закрыты. Начните с c.)',
          'Closed — закрытый. Противоположное слово: open.')
    k.lex('opening hours', 'часы работы', 'expressions',
          'What are your ___? (Каковы ваши часы работы? Два слова. Начните с o.)',
          'The ___ are on the door. (Часы работы указаны на двери. Два слова. Начните с o.)',
          'Opening hours — часы работы. Слово hours всегда во множественном числе.',
          answers=['opening hours', 'opening times'])
    k.lex('half past', 'половина (после часа)', 'expressions',
          'It is ___ nine. (Сейчас половина десятого — девять тридцать. Два слова. Начните с h.)',
          'The shop closes at ___ five. (Магазин закрывается в половине шестого. Два слова. Начните с h.)',
          'Half past nine — девять тридцать (буквально «половина после девяти»).')
    k.lex('quarter to', 'без четверти', 'expressions',
          'The bus leaves at ___ ten. (Автобус отправляется без четверти десять. Два слова. Начните с q.)',
          'It is ___ eight. Let’s go. (Без четверти восемь. Пойдёмте. Два слова. Начните с q.)',
          'Quarter to ten — без пятнадцати десять (9:45). Quarter past ten — десять пятнадцать.')
    k.lex('until', 'до (какого времени)', 'words',
          'The pool is open ___ ten at night. (Бассейн открыт до десяти вечера. Начните с u.)',
          'I work ___ five. (Я работаю до пяти. Начните с u.)',
          'Until — до какого времени. Open until six — открыто до шести.', answers=['until', 'till'])
    k.lex('on weekdays', 'по будням', 'expressions',
          'The office is open ___. (Офис открыт по будням. Три слова. Начните с o.)',
          'I get up at six ___. (По будням я встаю в шесть. Три слова. Начните с o.)',
          'On weekdays — по будням, с понедельника по пятницу.')
    k.lex('public holiday', 'государственный праздник', 'expressions',
          'The bank is closed on a ___. (В государственный праздник банк закрыт. Два слова. Начните с p.)',
          'Monday is a ___, so shops are closed. (Понедельник — праздничный день, магазины закрыты. Два слова. Начните с p.)',
          'Public holiday — официальный нерабочий праздничный день.', answers=['public holiday', 'bank holiday'])
    k.lex('library', 'библиотека', 'words',
          'I borrow books from the ___. (Я беру книги в библиотеке. Начните с l.)',
          'The ___ is quiet, so we can study there. (В библиотеке тихо, поэтому там можно заниматься. Начните с l.)',
          'Library — библиотека. Не путайте с bookshop — книжным магазином.')
    k.lex('swimming pool', 'бассейн', 'expressions',
          'Is there a ___ in the sports centre? (В спортивном центре есть бассейн? Два слова. Начните с s.)',
          'The ___ opens at seven. (Бассейн открывается в семь. Два слова. Начните с s.)',
          'Swimming pool — бассейн, часто просто pool.', answers=['swimming pool', 'pool'])
    k.lex('lunch break', 'обеденный перерыв', 'expressions',
          'The office closes for a ___ from one to two. (Офис закрыт на обеденный перерыв с часу до двух. Два слова. Начните с l.)',
          'I take a short ___ at noon. (В полдень я делаю короткий обеденный перерыв. Два слова. Начните с l.)',
          'Lunch break — обеденный перерыв. Break — перерыв.')
    k.lex("o'clock", 'ровно (о времени)', 'words',
          'The shop opens at nine ___. (Магазин открывается ровно в девять. Начните с o.)',
          'It is five ___. (Сейчас ровно пять часов. Начните с o.)',
          'O’clock — ровно, без минут: five o’clock. Слово пишут с апострофом.', answers=["o'clock", 'o’clock'])

    k.choice('The library is closed ___ Sundays.', 'on', ['at', 'in', 'to'], 'Перед днями недели нужен предлог.',
             'On Sundays — по воскресеньям. Перед днями недели используется on.')
    k.choice('What time ___ the bank close?', 'does', ['do', 'is', 'are'], 'Подлежащее the bank — как it.',
             'What time does the bank close? После does глагол стоит без -s.')
    k.cloze('The pool is open ___ nine to six. (С девяти до шести.)', ['from'], 'Нужно слово для начала периода.',
            'Open from nine to six — открыто с девяти до шести. From показывает начало, to — конец.',
            review=('The office is open ___ eight to four. (С восьми до четырёх.)',
                    'Open from eight to four — открыто с восьми до четырёх. From показывает начало, to — конец.'))
    k.cloze('Does the bank open on Saturday? — No, it ___.', ["doesn't", 'does not', 'doesn’t'],
            'Нужен краткий отрицательный ответ с does.', "No, it doesn't. В кратком ответе повторяется does с not.",
            review=('Does the pool close at nine? — No, it ___.',
                    "No, it doesn't. В кратком ответе повторяется does с not."))
    k.assemble('Спросите: «Во сколько закрывается банк?»', ['What time does the bank close?'],
               'Начните с What time.', 'What time does the bank close? После does глагол close без -s.')
    k.assemble('Скажите: «Магазин открыт с девяти до шести.»', ['The shop is open from nine to six.'],
               'Начните с The shop.', 'The shop is open from nine to six. From — начало, to — конец.')
    k.assemble('Спросите: «Библиотека открыта в воскресенье?»', ['Is the library open on Sunday?'],
               'Начните с Is.', 'Is the library open on Sunday? В вопросе is стоит перед подлежащим.')
    k.fix('What time opens the library? Исправьте порядок слов.', ['What time does the library open'],
          'В вопросе нужен does.', 'What time does the library open? В вопросе перед подлежащим стоит does.')
    k.fix('The shop opens in nine o’clock. Исправьте предлог.',
          ["The shop opens at nine o'clock", 'The shop opens at nine o’clock', 'The shop opens at nine'],
          'Перед точным временем нужен другой предлог.', 'The shop opens at nine. Перед точным временем используется at.')
    k.read('Opening hours\nMonday to Friday: 9:00 to 17:30\nSaturday: 10:00 to 14:00\nSunday: closed',
           'What time does the shop open on Saturday? Write the time with a colon.', ['10:00'],
           'Найдите строку Saturday.', 'В строке Saturday: 10:00 to 14:00. Магазин открывается в 10:00.')
    k.read('Notice: The pool is closed on Monday for cleaning. It opens again on Tuesday at seven.',
           'When does the pool open again? Write the day.', ['Tuesday', 'on Tuesday'],
           'День назван после слов opens again on.', 'Pool opens again on Tuesday — бассейн снова откроется во вторник.')
    k.listen('The library opens at nine and closes at six.',
             'Администратор называет часы работы. Во сколько библиотека закрывается? Напишите цифрой.', ['6', 'six'],
             'Закрытие названо после слова closes.', 'Говорящий: closes at six. Библиотека закрывается в шесть.')
    k.dialogue(['You: Is the bank open on Saturday?', 'Clerk: Yes, from ten to twelve.', 'You: And on Sunday?',
                'Clerk: No, we are closed on Sundays.'],
               'Во сколько банк закрывается в субботу? Напишите цифрой.', ['12', 'twelve'],
               'Время указано после слова to.', 'Клерк говорит: from ten to twelve. В субботу банк закрывается в двенадцать.')
    k.read('Hello, the museum is open from ten to five. The last entry is at four thirty. Best, Sara',
           'What time is the last entry? Write the time with a colon.', ['4:30', '16:30', '4.30'],
           'Найдите слова last entry.', 'Sara пишет: last entry is at four thirty. Последний вход в 4:30.')
    k.translate('Магазин закрыт по воскресеньям. Начните с The shop.',
                ['The shop is closed on Sundays', 'The shop is closed on Sunday'],
                'Нужны be и on.', 'The shop is closed on Sundays. Перед днями недели используется on.')
    k.translate('Во сколько открывается бассейн? Начните с What time.',
                ['What time does the pool open', 'What time does the swimming pool open'],
                'После does глагол без -s.', 'What time does the pool open? После does глагол open без -s.')
    k.write('Друг спрашивает: “When is the pool open?” Ответьте: «С семи до десяти.» Начните с From.',
            ['From seven to ten', 'From 7 to 10'], 'From — начало, to — конец.',
            'From seven to ten. From показывает начало, to — конец.',
            review=('Коллега спрашивает: “What are the opening hours?” Ответьте: «С семи до десяти.» Напишите: ___',
                    'From seven to ten. From показывает начало, to — конец.'))
    k.write('Сосед спрашивает: “Is the bank open on Sunday?” Ответьте кратко: No и isn’t.',
            ["No, it isn't", 'No, it isn’t', 'No, it is not'], 'Краткий ответ повторяет is.',
            "No, it isn't. В кратком отрицательном ответе повторяется is с not.")
    k.relay('Турист не видит табличку. На табличке:\nOpen: 9:00 to 17:00\nClosed: Sunday\n\n'
            'Скажите ему по-английски, во сколько открывается магазин. Начните с It opens at.',
            ['It opens at nine', 'It opens at 9'], 'Возьмите время открытия с таблички.',
            'It opens at nine. Перед точным временем используется at.')
    k.listen('The pool opens at seven and closes at ten.',
             'Администратор называет часы бассейна. Во сколько он открывается? Напишите цифрой.', ['7', 'seven'],
             'Открытие названо после слова opens.', 'Говорящий: opens at seven. Бассейн открывается в семь.',
             transfer=True)
    k.read('Post office\nMonday to Friday: 8:30 to 16:30\nSaturday: closed\nSunday: closed',
           'Is the post office open on Saturday? Write yes or no.', ['no'], 'Найдите строку Saturday.',
           'В строке Saturday написано closed. Ответ no.', transfer=True)
    k.write('Новый коллега спрашивает: “When does the office close?” Ответьте: «В шесть.» Начните с It closes.',
            ['It closes at six', 'It closes at 6'], 'Перед точным временем нужен at.',
            'It closes at six. Перед точным временем используется at.', transfer=True)
    k.dialogue(['You: Is the café open today?', 'Staff: Sorry, it is a public holiday. We open again tomorrow at eight.',
                'You: OK, thanks.'],
               'Во сколько кафе откроется снова? Напишите цифрой.', ['8', 'eight'],
               'Время названо после слов open again tomorrow at.',
               'Сотрудник говорит: open again tomorrow at eight. Кафе откроется завтра в восемь.', transfer=True)
    k.apply(units, GOAL, RULE, DESCRIPTORS, MODEL)
