from UnitKit import Kit

GOAL = 'Рассказать, что вам нравится делать в свободное время, сказать, что вы умеете, и спросить об этом собеседника.'

RULE = (
    'Like + действие с -ing подходит для увлечений. Enjoy тоже требует -ing. Для отрицания после I используйте '
    'don’t. Can и can’t показывают умение: I can swim. После can глагол без to и без -s: She can swim. '
    'Для русскоязычных: после like и enjoy нужен -ing (I like reading), а после can — начальная форма.'
    '\n\nI like reading in the evening. — Мне нравится читать вечером.\n'
    'I enjoy cooking at weekends. — Я люблю готовить по выходным.'
)

MODEL = 'I like reading and I enjoy cooking at weekends.'

DESCRIPTORS = (
    'a1.interaction.conversation',
    'a1.production.self-description',
    'a1.listening.short-statements',
    'a1.reading.messages',
    'a1.writing.messages',
    'a1.mediation.relay',
)


def extend_weekend_hobbies(units):
    k = Kit('a1.weekend-hobbies', 6)
    k.lex('hobby', 'увлечение', 'words',
          'My ___ is photography. (Моё увлечение — фотография. Начните с h.)',
          'Cooking is a good ___. (Готовить — хорошее увлечение. Начните с h.)',
          'Hobby — занятие для удовольствия в свободное время. Множественное число: hobbies.')
    k.lex('weekend', 'выходные', 'words',
          'What do you do on the ___? (Что вы делаете в выходные? Начните с w.)',
          'Saturday and Sunday are the ___. (Суббота и воскресенье — это выходные. Начните с w.)',
          'Weekend — выходные, суббота и воскресенье. Слово стоит в единственном числе.')
    k.lex('free time', 'свободное время', 'expressions',
          'What do you do in your ___? (Что вы делаете в свободное время? Два слова. Начните с f.)',
          'I have little ___ on weekdays. (У меня мало свободного времени в будни. Два слова. Начните с f.)',
          'Free time — свободное время. Слово time здесь несчитаемое.')
    k.lex('cook', 'готовить еду', 'words',
          'I like to ___ dinner for my friends. (Я люблю готовить ужин для друзей. Начните с c.)',
          'She will ___ lunch today. (Сегодня она приготовит обед. Начните с c.)',
          'Cook — готовить еду. Cook dinner — готовить ужин.')
    k.lex('swim', 'плавать', 'words',
          'I can ___, but I am not fast. (Я умею плавать, но не быстро. Начните с s.)',
          'Can you ___? (Вы умеете плавать? Начните с s.)',
          'Swim — плавать. После can глагол стоит без to: I can swim.')
    k.lex('go for a walk', 'пойти погулять', 'expressions',
          'After dinner we ___. (После ужина мы идём гулять. Четыре слова. Начните с g.)',
          'Let’s ___ in the park. (Давайте погуляем в парке. Четыре слова. Начните с g.)',
          'Go for a walk — пойти погулять.')
    k.lex('go swimming', 'пойти плавать', 'expressions',
          'On Sundays I ___. (По воскресеньям я хожу плавать. Два слова. Начните с g.)',
          'Do you want to ___ with us? (Хотите пойти плавать с нами? Два слова. Начните с g.)',
          'Go swimming — пойти плавать. Так же: go running, go shopping.')
    k.lex('play football', 'играть в футбол', 'expressions',
          'My brother likes to ___ on Saturdays. (Мой брат любит играть в футбол по субботам. Два слова. Начните с p.)',
          'We ___ every Sunday in the park. (Мы играем в футбол каждое воскресенье в парке. Два слова. Начните с p.)',
          'Play football — играть в футбол. Со спортивными играми используется play: play football, play tennis.',
          answers=['play football', 'play soccer'])
    k.lex('play the guitar', 'играть на гитаре', 'expressions',
          'I can ___ a little. (Я немного умею играть на гитаре. Три слова. Начните с p.)',
          'He wants to ___ in a band. (Он хочет играть на гитаре в группе. Три слова. Начните с p.)',
          'Play the guitar — играть на гитаре. С музыкальными инструментами используется the.')
    k.lex('watch a film', 'смотреть фильм', 'expressions',
          'We ___ on Friday evenings. (По пятничным вечерам мы смотрим фильм. Три слова. Начните с w.)',
          'Do you want to ___ tonight? (Хотите посмотреть фильм сегодня вечером? Три слова. Начните с w.)',
          'Watch a film — смотреть фильм (британский вариант); watch a movie — американский.',
          answers=['watch a film', 'watch a movie'])
    k.lex('listen to music', 'слушать музыку', 'expressions',
          'I ___ on the bus. (Я слушаю музыку в автобусе. Три слова. Начните с l.)',
          'She likes to ___ while she cooks. (Она любит слушать музыку, пока готовит. Три слова. Начните с l.)',
          'Listen to music — слушать музыку. После listen нужен предлог to.')
    k.lex('meet friends', 'встречаться с друзьями', 'expressions',
          'I ___ on Saturday afternoons. (По субботам днём я встречаюсь с друзьями. Два слова. Начните с m.)',
          'Do you ___ at the weekend? (Вы встречаетесь с друзьями по выходным? Два слова. Начните с m.)',
          'Meet friends — встречаться с друзьями. Глагол meet не требует предлога with.')

    k.choice('I can ___ the guitar.', 'play', ['plays', 'playing', 'to play'], 'После can глагол без to и без -s.',
             'I can play the guitar. После can глагол стоит в начальной форме.')
    k.choice('She likes ___ in the evening.', 'cooking', ['cook', 'cooks', 'cooked'], 'После likes нужно действие с -ing.',
             'She likes cooking. После like и enjoy глагол получает -ing.')
    k.cloze('He ___ swim, but he can run fast. (Он не умеет плавать.)', ["can't", 'cannot', 'can’t'],
            'Нужно отрицание от can.', "He can't swim. Can't — не умеет, не может.",
            review=('I ___ play the piano, but I can sing. (Я не умею играть на пианино.)',
                    "I can't play the piano. Can't — не умею, не могу."))
    k.cloze('My sister enjoys ___ to music. (Моя сестра любит слушать музыку.)', ['listening'],
            'После enjoy нужно действие с -ing.', 'Enjoys listening — любит слушать. Listen to music — слушать музыку.',
            review=('Do you enjoy ___ to the radio? (Вам нравится слушать радио?)',
                    'Enjoy listening — любить слушать. После enjoy глагол получает -ing.'))
    k.assemble('Скажите: «Я умею плавать.»', ['I can swim.'], 'После can глагол без to.',
               'I can swim. Can показывает умение, а swim остаётся без to.')
    k.assemble('Скажите: «Мне нравится смотреть фильмы.»', ['I like watching films.'], 'После like — форма с -ing.',
               'I like watching films. Like + глагол с -ing описывает увлечение.')
    k.assemble('Спросите: «Что вы делаете в свободное время?»', ['What do you do in your free time?'],
               'Начните с What do you do.', 'What do you do in your free time? После do глагол без -s.')
    k.fix('I like swim at weekends. Исправьте форму глагола.',
          ['I like swimming at weekends', 'I like to swim at weekends'], 'После like — -ing или to + глагол.',
          'I like swimming at weekends. После like нужно действие с -ing или to + глагол.')
    k.fix('She can plays the guitar. Исправьте форму глагола.', ['She can play the guitar'],
          'После can глагол без -s.', 'She can play the guitar. После can глагол стоит в начальной форме, даже с she.')
    k.read('Tom likes cooking and listening to music. He plays football on Sundays.',
           'What does Tom do on Sundays? Write two words.', ['plays football', 'play football'],
           'Найдите слово Sundays.', 'Tom plays football on Sundays — по воскресеньям он играет в футбол.')
    k.read('Poster: Free film night. Friday at seven. Bring your friends!', 'What day is the film night? Write the day.',
           ['Friday', 'on Friday'], 'День назван после слов film night.', 'Film night — в пятницу, в семь часов.')
    k.listen('I like cooking and I can play the guitar.',
             'Говорящий рассказывает о себе. Что он умеет делать? Напишите три слова.', ['play the guitar'],
             'Умение называют после слова can.', 'Говорящий: I can play the guitar. Он умеет играть на гитаре.')
    k.dialogue(['Mia: What do you do at weekends?', 'Ben: I play football with friends.', 'Mia: Nice! I go for a walk.'],
               'Что делает Мия в выходные? Напишите четыре слова.', ['go for a walk'],
               'Ответ Мии — в последней реплике.', 'Мия говорит: I go for a walk. Она ходит гулять.')
    k.read('Hi Sam, are you free on Saturday? I want to play tennis in the park at ten. Can you come? Dan',
           'What does Dan want to do on Saturday? Write two words.', ['play tennis'],
           'Желание называют после слов I want to.', 'Dan пишет: I want to play tennis. Он хочет играть в теннис.')
    k.translate('Мне нравится готовить. Начните с I like.', ['I like cooking', 'I like to cook'],
                'После like — -ing или to + глагол.', 'I like cooking. Like + действие с -ing описывает увлечение.')
    k.translate('Я не люблю играть в футбол. Начните с I don’t like.',
                ["I don't like playing football", "I don't like to play football", 'I don’t like playing football',
                 'I don’t like to play football'],
                'Отрицание: don’t like.', "I don't like playing football. Don't like — не люблю, после неё идёт -ing.")
    k.write('Друг спрашивает: “Can you swim?” Ответьте: «Да, умею.»', ['Yes, I can', 'Yes I can'],
            'Краткий ответ повторяет can.', 'Yes, I can. В кратком ответе повторяется can.',
            review=('Тренер спрашивает: “Can you play the guitar?” Ответьте: «Да, умею.» Напишите: ___',
                    'Yes, I can. В кратком ответе повторяется can.'))
    k.write('Коллега спрашивает: “What do you do at weekends?” Ответьте: «Я хожу плавать.» Начните с I go.',
            ['I go swimming', 'I go swimming at weekends'], 'Go swimming — хожу плавать.',
            'I go swimming. Go swimming — пойти плавать.')
    k.relay('Турист не видит афишу. На афише: Concert: Saturday, 8 p.m.\n\n'
            'Скажите ему по-английски, в какой день концерт. Начните с The concert is on.',
            ['The concert is on Saturday'], 'Возьмите день с афиши.',
            'The concert is on Saturday. Перед днём недели используется on.')
    k.listen('On Sundays I go swimming with my sister.',
             'Говорящий рассказывает о воскресенье. С кем он ходит плавать? Напишите два слова.', ['my sister'],
             'Кто рядом, называют после слова with.', 'Говорящий: with my sister. Он ходит плавать с сестрой.',
             transfer=True)
    k.read('Club notice: Guitar lesson on Monday. Football on Wednesday. Film night on Friday.',
           'What is on Wednesday? Write one word.', ['football'], 'Найдите слово Wednesday.',
           'Football on Wednesday — в среду футбол.', transfer=True)
    k.write('Новый знакомый спрашивает: “Do you like cooking?” Ответьте целым предложением: «Да, мне нравится готовить.» '
            'Начните с Yes, I like.',
            ['Yes, I like cooking', 'Yes, I like to cook'], 'После like — -ing или to + глагол.',
            'Yes, I like cooking. Like + действие с -ing описывает увлечение.', transfer=True)
    k.dialogue(['Anna: Do you play football?', 'You: No, I don’t. But I can swim.', 'Anna: Oh, I can’t swim.'],
               'Умеет ли Анна плавать? Напишите yes или no.', ['no'], 'Анна говорит I can’t swim.',
               'I can’t swim — Анна не умеет плавать.', transfer=True)
    k.apply(units, GOAL, RULE, DESCRIPTORS, MODEL)
