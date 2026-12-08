from UnitKit import Kit

GOAL = 'Спросить о размере и цвете, примерить вещь и сказать, что вы берёте.'

RULE = (
    'Do you have this in …? — «У вас это есть в …?». Try it on — «примерить это». Местоимение it ставится между '
    'try и on. This и that — для одной вещи, these и those — для нескольких: these shoes. Too big — «слишком большой». '
    'Для русскоязычных: shoes, jeans и trousers — во множественном числе, поэтому these jeans, try them on.'
    '\n\nDo you have this in a larger size? — Есть это на размер больше?\n'
    'Can I try it on? — Можно это примерить?'
)

MODEL = 'Do you have this in a larger size?'

DESCRIPTORS = (
    'a1.interaction.transactions',
    'a1.reading.orientation',
    'a1.listening.short-statements',
    'a1.interaction.information',
    'a1.writing.messages',
    'a1.mediation.relay',
)


def extend_shop_size(units):
    k = Kit('a1.shop-size', 6)
    k.lex('size', 'размер', 'words',
          'What ___ are you? — Medium. (Какой у вас размер? Начните с s.)',
          'Do you have this in a bigger ___? (Есть это размером больше? Начните с s.)',
          'Size — размер. A larger size — размер побольше.')
    k.lex('colour', 'цвет', 'words',
          'What ___ is the shirt? — Blue. (Какого цвета рубашка? Начните с c.)',
          'Do you have this jacket in another ___? (Есть эта куртка другого цвета? Начните с c.)',
          'Colour — цвет (британское написание; американское — color).', answers=['colour', 'color'])
    k.lex('shirt', 'рубашка', 'words',
          'I need a white ___ for work. (Мне нужна белая рубашка для работы. Начните с s.)',
          'This ___ is blue. (Эта рубашка синяя. Начните с s.)',
          'Shirt — рубашка. Перед названием одной вещи нужен артикль: a shirt.')
    k.lex('trousers', 'брюки', 'words',
          'These ___ are black. (Эти брюки чёрные. Начните с t.)',
          'I need new ___ for work. (Мне нужны новые брюки для работы. Начните с t.)',
          'Trousers — брюки. Слово всегда во множественном числе: these trousers, a pair of trousers.')
    k.lex('shoes', 'обувь, туфли', 'words',
          'My ___ are old. (Моя обувь старая. Начните с s.)',
          'Can I try these ___ in size 42? (Можно примерить эти туфли сорок второго размера? Начните с s.)',
          'Shoes — обувь, туфли. Обычно во множественном числе: a pair of shoes.')
    k.lex('too big', 'слишком большой, велик', 'expressions',
          'This jacket is ___ for me. (Эта куртка мне велика. Два слова. Начните с t.)',
          'The shoes are ___. I need a smaller size. (Туфли велики. Мне нужен размер поменьше. Два слова. Начните с t.)',
          'Too big — слишком большой, велик. Too стоит перед прилагательным.')
    k.lex('too small', 'слишком маленький, мал', 'expressions',
          'These trousers are ___. Do you have a larger size? (Эти брюки малы. Есть размер побольше? Два слова. Начните с t.)',
          'The shirt is ___ for me. (Рубашка мне мала. Два слова. Начните с t.)',
          'Too small — слишком маленький, мал.')
    k.lex('try on', 'примерить', 'phrasal',
          'Can I ___ these shoes, please? (Можно примерить эти туфли? Два слова. Начните с t.)',
          'I want to ___ the blue shirt first. (Сначала я хочу примерить синюю рубашку. Два слова. Начните с t.)',
          'Try on — примерить одежду. С существительным: try on a jacket; с местоимением: try it on.')
    k.lex('fitting room', 'примерочная', 'expressions',
          'The ___ is on the second floor. (Примерочная на втором этаже. Два слова. Начните с f.)',
          'Where is the ___? I want to try this on. (Где примерочная? Хочу это примерить. Два слова. Начните с f.)',
          'Fitting room — примерочная. Также говорят changing room.', answers=['fitting room', 'changing room'])
    k.lex('receipt', 'чек', 'words',
          'Can I have a ___, please? (Можно чек, пожалуйста? Начните с r.)',
          'Keep the ___ if you want to return it. (Сохраните чек, если захотите вернуть вещь. Начните с r.)',
          'Receipt — чек, подтверждение покупки.')
    k.lex("I'll take it", 'я беру это', 'expressions',
          'It fits well. ___ (Мне подходит. Я беру. Три слова. Начните с i.)',
          'Customer: ___. Assistant: Great, this way to the checkout. (Покупатель: Беру. Три слова. Начните с i.)',
          'I’ll take it — решение купить на месте. Will используется для решения в момент речи.',
          answers=["I'll take it", 'I will take it'])
    k.lex('sale', 'распродажа', 'words',
          'There is a ___ in the shop this week. (На этой неделе в магазине распродажа. Начните с s.)',
          'These jeans are in the ___. (Эти джинсы в распродаже. Начните с s.)',
          'Sale — распродажа: товары продаются дешевле. On sale — со скидкой.')

    k.choice('I like ___ jacket. How much is it?', 'this', ['these', 'those', 'them'], 'Jacket — один предмет.',
             'This jacket — эта куртка. Для одной вещи рядом с вами используется this.')
    k.choice('___ shoes are too small.', 'These', ['This', 'That', 'It'], 'Shoes — несколько предметов.',
             'These shoes — эти туфли. Для нескольких вещей рядом с вами используется these.')
    k.cloze('I like these jeans. Can I try ___ on? (Можно их примерить?)', ['them'], 'Jeans — несколько предметов.',
            'Try them on — примерить их. Местоимение ставится между try и on.',
            review=('I like these shoes. Can I try ___ on? (Можно их примерить?)',
                    'Try them on — примерить их. Местоимение ставится между try и on.'))
    k.cloze('This jacket is ___ big for me. (Мне эта куртка велика.)', ['too'], 'Нужно слово «слишком».',
            'Too big — слишком большой. Too стоит перед прилагательным.',
            review=('The shoes are ___ small for me. (Туфли мне малы.)',
                    'Too small — слишком маленький. Too стоит перед прилагательным.'))
    k.assemble('Спросите: «Эта рубашка есть синего цвета?»', ['Do you have this shirt in blue?'],
               'Начните с Do you have.', 'Do you have this shirt in blue? In blue — синего цвета.')
    k.assemble('Скажите: «Эти брюки мне велики.»', ['These trousers are too big.'], 'Начните с These.',
               'These trousers are too big. Trousers — множественное число, поэтому these и are.')
    k.assemble('Скажите: «Я беру это.»', ["I'll take it.", 'I will take it.'], 'Начните с I’ll.',
               'I’ll take it. Будущее с will — решение на месте.')
    k.fix('This shoes are too small. Исправьте слово this.', ['These shoes are too small'],
          'Shoes — несколько предметов.', 'These shoes are too small. Для нескольких вещей нужно these.')
    k.fix('Can I try on it? Исправьте порядок слов.', ['Can I try it on'], 'Местоимение ставится между try и on.',
          'Can I try it on? С местоимением it стоит между try и on.')
    k.read('Price list\nJacket £60\nShirt £25\nShoes £45',
           'How much are the shirt and the shoes together? Write the number in digits.', ['70', '£70'],
           'Сложите цены рубашки и туфель.', 'Shirt — £25, shoes — £45. Вместе £70.')
    k.read('Sale: all jeans £20. Shoes are not in the sale.', 'Are the shoes in the sale? Write yes or no.', ['no'],
           'Слова are not in the sale означают, что скидки нет.', 'Shoes are not in the sale — на туфли скидки нет.')
    k.listen('The blue shirt is size medium. It is twenty pounds.',
             'Продавец говорит о рубашке. Сколько она стоит? Напишите цифрой.', ['20', '£20', 'twenty'],
             'Цена названа после слов It is.', 'Продавец говорит: It is twenty pounds. Рубашка стоит 20 фунтов.')
    k.dialogue(['Customer: Excuse me, do you have these shoes in size 40?',
                'Assistant: Let me check. Yes, here you are.', 'Customer: Thanks. Can I try them on?'],
               'Какой размер просит покупатель? Напишите цифрой.', ['40', 'forty'],
               'Размер назван в первой реплике.', 'Покупатель просит size 40 — сороковой размер.')
    k.read('Hi Mia, I am at the shop. They have your jacket in black and grey. Which colour do you want? Ben',
           'In which two colours is the jacket? Write two colours with and.', ['black and grey', 'black and gray'],
           'Цвета названы после слов in.', 'Ben пишет: in black and grey. Куртка чёрная и серая.')
    k.translate('Эта куртка мне мала. Начните с This jacket.',
                ['This jacket is too small for me', 'This jacket is too small'], 'Нужны be и too.',
                'This jacket is too small for me. Too small — слишком маленькая.')
    k.translate('Можно их примерить? Начните с Can I try.', ['Can I try them on'],
                'Их — это them, оно стоит между try и on.', 'Can I try them on? Them — «их», стоит между try и on.')
    k.write('Продавец спрашивает: “What size are you?” Ответьте: «Мой размер средний (medium).» Начните с I am.',
            ['I am medium', 'I am a medium', "I'm medium", "I'm a medium"], 'Начните с I am и назовите размер.',
            'I am medium. Можно сказать и I am a medium.')
    k.write('Продавец спрашивает: “Is it OK?” Ответьте: «Да, беру.»',
            ["Yes, I'll take it", 'Yes, I will take it', "Yes I'll take it", 'Yes I will take it'],
            'Решение на месте — I’ll или I will.', 'Yes, I’ll take it. Будущее с will — решение на месте.',
            review=('Продавец спрашивает: “Does it fit?” Ответьте: «Да, беру.» Напишите: ___',
                    'Yes, I’ll take it. Будущее с will — решение на месте.'))
    k.relay('Турист не понимает табличку. На табличке: Fitting rooms: second floor\n\n'
            'Скажите ему по-английски, где примерочные. Начните с The fitting rooms are.',
            ['The fitting rooms are on the second floor'], 'Возьмите этаж с таблички.',
            'The fitting rooms are on the second floor. Fitting rooms — множественное число, поэтому are.')
    k.listen('The black jeans are size thirty. They are on sale.',
             'Продавец описывает джинсы. Какого они размера? Напишите цифрой.', ['30', 'thirty'],
             'Размер назван после слова size.', 'Продавец говорит: size thirty. Размер — 30.', transfer=True)
    k.read('Price list\nSocks £4\nBelt £12\nHat £9',
           'How much are the socks and the hat together? Write the number in digits.', ['13', '£13'],
           'Сложите цены носков и шляпы.', 'Socks — £4, hat — £9. Вместе £13.', transfer=True)
    k.write('Продавец спрашивает: “Do you need a different size?” Ответьте: «Да, мне нужен размер побольше.» '
            'Начните с Yes, I need.',
            ['Yes, I need a larger size', 'Yes, I need a bigger size'], 'Larger или bigger — побольше.',
            'Yes, I need a larger size. Larger size — размер побольше.', transfer=True)
    k.dialogue(['Customer: Can I try this shirt on?', 'Assistant: Sorry, the fitting rooms are closed today.',
                'Customer: Oh. Can I return it later?'],
               'Можно ли сегодня примерить рубашку? Напишите yes или no.', ['no'],
               'Ассистент говорит, что примерочные закрыты.', 'The fitting rooms are closed — примерочные закрыты, примерить нельзя.',
               transfer=True)
    k.apply(units, GOAL, RULE, DESCRIPTORS, MODEL)
