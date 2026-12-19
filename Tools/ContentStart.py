from ContentStartLife import DAYS, DAYS_RULE, FAMILY, FAMILY_RULE, LISTEN_PROMPT, WHERE, WHERE_RULE
from UnitKit import CHOICE, Kit

LEVEL = 'A0'


def pick(k, context, answers, wrong, hint, explanation, transcript=None):
    answers = answers if isinstance(answers, list) else [answers]
    extra = dict(transcript=transcript) if transcript else {}
    k.card(CHOICE, context, answers, hint, explanation, options=[answers[0]] + list(wrong), **extra)


def chat(k, lines, context, answers, wrong, hint, explanation):
    answers = answers if isinstance(answers, list) else [answers]
    k.card(CHOICE, context, answers, hint, explanation, options=[answers[0]] + list(wrong),
           dialogue='\n\n'.join(lines))


def run(unit_id, items):
    k = Kit(unit_id, 1)
    ordered = []
    for kind, *args in items:
        if kind == 'lex':
            k.lex(*args)
            ordered.append(k.lexical.pop())
            continue
        if kind == 'pick':
            pick(k, *args)
        elif kind == 'chat':
            chat(k, *args)
        else:
            getattr(k, kind)(*args)
        ordered.append(k.skills.pop())
    return ordered


def add_unit(units, unit_id, title, goal, rule, model, items):
    units.append(dict(id=unit_id, level=LEVEL, title=title, goal=goal, rule=rule, exercises=run(unit_id, items),
                      descriptors=[], modelPhrase=model))


HELLO_RULE = (
    'Hello и Hi — «привет». Good morning — «доброе утро». Goodbye и Bye — «до свидания», «пока». '
    'Thank you — «спасибо». Please — «пожалуйста», когда вы о чём-то просите. '
    'Читаются: hello [хэлоу], goodbye [гудбай], thank you [сэнк ю], please [плиз].'
    '\n\nHello! — Здравствуйте!\nThank you. Goodbye! — Спасибо. До свидания!'
)

HELLO = [
    ('pick', 'Как по-английски «Здравствуйте!»?', ['Hello', 'Hi'], ['Goodbye', 'Please', 'Thank you'],
     'Это слово говорят при встрече.',
     'Hello — «здравствуйте», «привет». Hi — короткий неформальный вариант.'),
    ('pick', LISTEN_PROMPT, 'Goodbye', ['Hello', 'Please', 'Thank you'],
     'Это слово говорят, когда уходят.', 'Goodbye — «до свидания». Короткий вариант — Bye.', 'Goodbye!'),
    ('pick', 'Как по-английски «Спасибо»?', ['Thank you', 'Thanks'], ['Hello', 'Goodbye', 'Please'],
     'Это слово говорят, когда вас поблагодарили или помогли.',
     'Thank you — «спасибо». Thanks — короче и неформальнее.'),
    ('pick', 'Вы просите воду. Какое слово пропущено? Water, ___. (Воды, пожалуйста.)', 'please',
     ['hello', 'goodbye', 'good morning'], 'Это вежливое слово в просьбе.',
     'Please — «пожалуйста» в просьбе: Water, please.'),
    ('pick', LISTEN_PROMPT, 'Good morning', ['Goodbye', 'Hello', 'Thank you'],
     'Первое слово — good, «хороший».',
     'Good morning — «доброе утро». Так здороваются утром, примерно до полудня.', 'Good morning!'),
    ('chat', ['Anna: Hello!'], 'Что ответит Том?', ['Hi, Anna.', 'Hello, Anna.'],
     ['Goodbye, Anna.', 'Please, Anna.', 'Thank you, Anna.'], 'Анна поздоровалась. Ответьте тем же.',
     'Hi, Anna. — «Привет, Анна». После приветствия имя называют через запятую.'),
    ('assemble', 'Поздоровайтесь с Анной утром: «Доброе утро, Анна!»', ['Good morning, Anna'],
     'Сначала приветствие, потом имя.', 'Good morning, Anna. Имя после запятой.'),
    ('pick', 'Вам дали ключ. Что вы скажете?', ['Thank you', 'Thanks'], ['Goodbye', 'Hello', 'Please'],
     'Вы получили то, что просили.', 'Thank you — «спасибо» за помощь или вещь.'),
    ('pick', LISTEN_PROMPT, 'Thank you', ['Please', 'Hello', 'Good morning'],
     'Это слово говорят в ответ на помощь.', 'Thank you — «спасибо». Читается [сэнк ю].', 'Thank you!'),
    ('assemble', 'Скажите: «Привет, Том!»', ['Hello, Tom', 'Hi, Tom'],
     'Приветствие и имя через запятую.', 'Hello, Tom. Можно и Hi, Tom.'),
    ('pick', 'Вы уходите с работы. Что вы скажете коллеге?', ['Goodbye', 'Bye'],
     ['Hello', 'Good morning', 'Please'], 'Вы прощаетесь.', 'Goodbye — «до свидания». Bye — «пока».'),
    ('chat', ['Tom: Water, please.', 'Anna: Here you are.'],
     'Анна подала воду. (Here you are — «вот, пожалуйста».) Что скажет Том?', ['Thank you.', 'Thanks.'],
     ['Goodbye.', 'Good morning.', 'Please.'], 'Том получил воду.',
     'Thank you. — «Спасибо». Here you are говорят, когда что-то подают.'),
    ('assemble', 'Попросите воду вежливо: «Воды, пожалуйста.»', ['Water, please'],
     'Сначала то, что просите, потом please.', 'Water, please. Please ставят в конце просьбы.'),
    ('pick', 'Вы пришли на работу утром. Какая фраза подходит?', 'Good morning',
     ['Goodbye', 'Thank you', 'Please'], 'Утро — morning.', 'Good morning — «доброе утро».'),
    ('pick', 'Как по-английски «пожалуйста», когда вы просите?', 'Please', ['Hello', 'Goodbye', 'Thank you'],
     'Слово из просьбы Water, ___.', 'Please — «пожалуйста» в просьбе. Читается [плиз].'),
    ('lex', 'hello', 'привет, здравствуйте', 'words',
     'Say ___ to a new colleague. (Скажите «привет» новому коллеге. Начните с h.)',
     'I say ___ when I arrive. (Я здороваюсь, когда прихожу. Начните с h.)',
     'Hello — «здравствуйте», «привет». Читается [хэлоу].'),
    ('translate', 'Спасибо.', ['Thank you', 'Thanks'], 'Два слова: thank и you.',
     'Thank you — «спасибо». Thanks — короткая форма.'),
    ('chat', ['Maya: Good morning, Ben!'], 'Что ответит Бен?', ['Good morning, Maya.', 'Hello, Maya.'],
     ['Goodbye, Maya.', 'Please, Maya.', 'Thank you, Maya.'], 'Майя пожелала доброго утра.',
     'Good morning, Maya. — «Доброе утро, Майя». Утреннее приветствие возвращают тем же.'),
    ('pick', LISTEN_PROMPT, 'Hello', ['Goodbye', 'Please', 'Thank you'],
     'Это слово говорят при встрече.', 'Hello — «здравствуйте». Читается [хэлоу].', 'Hello!'),
    ('assemble', 'Скажите: «Спасибо, до свидания!»', ['Thank you, goodbye', 'Thanks, goodbye'],
     'Сначала благодарность, потом прощание.', 'Thank you, goodbye. Слова ставят через запятую.'),
    ('pick', 'Вы просите что-то у коллеги. Что добавите в конце?', 'please',
     ['hello', 'goodbye', 'good morning'], 'Вежливое слово просьбы.', 'Please — «пожалуйста» в просьбе.'),
]

NAME_RULE = (
    "My name is Anna — «Меня зовут Анна». Короче: I'm Anna (I'm = I am). What's your name? — «Как вас зовут?». "
    "Nice to meet you — «приятно познакомиться». Where are you from? — «Откуда вы?». "
    "I'm from Ukraine — «Я из Украины»."
    "\n\nWhat's your name? — Как вас зовут?\nI'm from Poland. — Я из Польши."
)

NAME = [
    ('pick', 'Как по-английски «Меня зовут Анна»?', ['My name is Anna', "I'm Anna", 'I am Anna'],
     ['Your name is Anna', 'His name is Anna', 'What is your name'], 'Меня — это my.',
     "My name is Anna — «Меня зовут Анна». Короче: I'm Anna."),
    ('pick', LISTEN_PROMPT, "What's your name?",
     ['Where are you from?', 'Nice to meet you.', 'Thank you.'],
     'Вопрос про имя.', "What's your name? — «Как вас зовут?»", "What's your name?"),
    ('pick', 'Как спросить «Как вас зовут?»', ["What's your name?", 'What is your name?'],
     ['Where are you from?', 'My name is Anna.', 'Nice to meet you.'], 'Слово name — «имя».',
     "What's your name? — «Как вас зовут?»"),
    ('pick', 'Вам представили человека. Что вы скажете?', 'Nice to meet you.',
     ['Goodbye.', 'Please.', 'Where are you from?'], 'Вы рады знакомству.',
     'Nice to meet you. — «Приятно познакомиться».'),
    ('pick', LISTEN_PROMPT, "I'm from Ukraine.",
     ["I'm from Poland.", "I'm from Spain.", "I'm from Italy."], 'Слушайте название страны.',
     "I'm from Ukraine. — «Я из Украины». From — «из».", "I'm from Ukraine."),
    ('chat', ["Anna: Hello! What's your name?", "Tom: I'm Tom. What's your name?"], 'Что ответит Анна?',
     ["I'm Anna.", 'My name is Anna.', 'I am Anna.'], ["I'm from Anna.", "You're Anna.", 'Anna, please.'],
     'Анна называет своё имя.', "I'm Anna. — «Я Анна». Можно и My name is Anna."),
    ('assemble', 'Скажите: «Меня зовут Том.»', ['My name is Tom', "I'm Tom"],
     'Начните со слова my.', "My name is Tom. Короче: I'm Tom."),
    ('pick', 'Как сказать «Я из Польши»?', ["I'm from Poland", 'I am from Poland'],
     ["I'm from Germany", "I'm from Spain", "I'm from Italy"], 'Poland — «Польша».',
     "I'm from Poland — «Я из Польши»."),
    ('pick', 'Как по-английски «Откуда вы?»', 'Where are you from?',
     ["What's your name?", 'Nice to meet you.', 'Thank you.'], 'Вопрос начинается с where — «где, откуда».',
     'Where are you from? — «Откуда вы?»'),
    ('chat', ["Ben: Nice to meet you. I'm Ben."], 'Что ответит Майя?',
     ['Nice to meet you, Ben.'], ['Goodbye, Ben.', 'Please, Ben.', 'Where is Ben?'],
     'Ответьте так же вежливо.', 'Nice to meet you, Ben. — «Приятно познакомиться, Бен».'),
    ('assemble', 'Спросите: «Откуда вы?»', ['Where are you from?'], 'Вопрос начинается с where.',
     'Where are you from? В конце стоит from.'),
    ('assemble', 'Скажите: «Приятно познакомиться, Анна.»', ['Nice to meet you, Anna'],
     'Имя ставят в конце.', 'Nice to meet you, Anna.'),
    ('pick', LISTEN_PROMPT, 'My name is Maya.', ['My name is Tom.', 'My name is Ben.', 'My name is Anna.'],
     'Слушайте имя в конце.', 'My name is Maya. — «Меня зовут Майя».', 'My name is Maya.'),
    ('chat', ['Tom: Where are you from?'], 'Анна из Польши. Что она ответит?',
     ["I'm from Poland.", 'I am from Poland.'], ["I'm from Germany.", "I'm from Spain.", "I'm from Italy."],
     'Poland — «Польша».', "I'm from Poland. — «Я из Польши»."),
    ('lex', 'name', 'имя, название', 'words',
     'What is your ___? (Как ваше имя? Начните с n.)',
     'My ___ is Tom. (Меня зовут Том. Начните с n.)',
     'Name — «имя». My name is… — «Меня зовут…».'),
    ('translate', 'Приятно познакомиться.', ['Nice to meet you'], 'Слово meet — «встретить».',
     'Nice to meet you. — «Приятно познакомиться».'),
    ('assemble', 'Скажите Тому: «Я из Германии.»', ["I'm from Germany", 'I am from Germany'],
     "Начните с I'm.", "I'm from Germany. — «Я из Германии»."),
    ('pick', 'Вас спросили: «Where are you from?» Выберите ответ.', "I'm from Ukraine.",
     ['My name is Anna.', 'Nice to meet you.', 'Goodbye.'], 'Нужен ответ про страну.',
     "I'm from Ukraine. — «Я из Украины»."),
    ('pick', 'Выберите полное приветствие.', "Hello! I'm Anna.",
     ["Goodbye! I'm Anna.", "Please! I'm Anna.", "Thank you! I'm Anna."], 'Так знакомятся.',
     "Hello! I'm Anna. — «Здравствуйте! Я Анна»."),
    ('pick', LISTEN_PROMPT, 'Nice to meet you, Tom.',
     ['Nice to meet you, Ben.', 'Nice to meet you, Anna.', 'Nice to meet you, Maya.'],
     'Слушайте имя в конце.', 'Nice to meet you, Tom. — «Приятно познакомиться, Том».',
     'Nice to meet you, Tom.'),
    ('chat', ['Maya: Where are you from?', "Ben: I'm from Germany. Where are you from?"],
     'Майя из Испании. Что она ответит?', ["I'm from Spain.", 'I am from Spain.'],
     ["I'm from Germany.", "I'm from Poland.", "I'm from Italy."], 'Spain — «Испания».',
     "I'm from Spain. — «Я из Испании»."),
]

COFFEE_RULE = (
    'Назовите напиток и добавьте please: Coffee, please. — «Кофе, пожалуйста». Coffee — кофе, tea — чай, '
    'water — вода. Here you are — «вот, пожалуйста», когда что-то подают. Can I have …? — «Можно мне …?». '
    'Читаются: coffee [кофи], tea [ти], water [уотэ].'
    '\n\nCoffee, please. — Кофе, пожалуйста.\nCan I have tea, please? — Можно мне чай, пожалуйста?'
)

COFFEE = [
    ('pick', 'Как по-английски «кофе»?', 'Coffee', ['Tea', 'Water', 'Hello'], 'Слово читается [кофи].',
     'Coffee — «кофе».'),
    ('pick', LISTEN_PROMPT, 'Tea, please.', ['Coffee, please.', 'Water, please.', 'Thank you.'],
     'Первое слово — напиток.', 'Tea, please. — «Чай, пожалуйста».', 'Tea, please.'),
    ('pick', 'Как по-английски «чай»?', 'Tea', ['Coffee', 'Water', 'Please'], 'Слово читается [ти].',
     'Tea — «чай».'),
    ('pick', 'Как по-английски «вода»?', 'Water', ['Tea', 'Coffee', 'Please'], 'Слово читается [уотэ].',
     'Water — «вода».'),
    ('pick', LISTEN_PROMPT, 'Water, please.', ['Tea, please.', 'Coffee, please.', 'Thank you.'],
     'Первое слово — напиток.', 'Water, please. — «Воды, пожалуйста».', 'Water, please.'),
    ('chat', ['Anna: Coffee, please.', 'Waiter: Here you are.'],
     'Что ответит Анна? (Here you are — «вот, пожалуйста».)', ['Thank you.', 'Thanks.'],
     ['Goodbye.', 'Good morning.', 'Please.'], 'Анна получила кофе.',
     'Thank you. — «Спасибо». Here you are говорят, когда что-то подают.'),
    ('assemble', 'Закажите кофе: «Кофе, пожалуйста.»', ['Coffee, please'],
     'Сначала напиток, потом please.', 'Coffee, please.'),
    ('pick', 'Вы просите чай. Как сказать вежливо?', 'Tea, please.',
     ['Tea, hello.', 'Tea, goodbye.', 'Tea, good morning.'], 'Вежливое слово — в конце.',
     'Tea, please. — «Чай, пожалуйста».'),
    ('pick', LISTEN_PROMPT, 'Here you are.', ['Thank you.', 'Good morning.', 'Coffee, please.'],
     'Это говорит официант, когда подаёт напиток.', 'Here you are. — «Вот, пожалуйста».',
     'Here you are.'),
    ('pick', 'Официант подал вам кофе. Что вы скажете?', ['Thank you.', 'Thanks.'],
     ['Coffee, please.', 'Goodbye.', 'Good morning.'], 'Вас обслужили.', 'Thank you. — «Спасибо».'),
    ('assemble', 'Закажите воду: «Воды, пожалуйста.»', ['Water, please'], 'Напиток, потом please.',
     'Water, please.'),
    ('chat', ['Anna: Can I have coffee, please?', 'Waiter: Yes. Here you are.'],
     'Какая фраза Анны значит «Можно мне кофе, пожалуйста?»', ['Can I have coffee, please?'],
     ['Here you are.', 'Coffee, goodbye.', 'Thank you, coffee.'], 'Начало фразы — can I have.',
     'Can I have coffee, please? — «Можно мне кофе, пожалуйста?»'),
    ('assemble', 'Спросите вежливо: «Можно мне чай, пожалуйста?»', ['Can I have tea, please?'],
     'Начните с can I have.', 'Can I have tea, please? — вежливая просьба.'),
    ('pick', LISTEN_PROMPT, 'Can I have water, please?',
     ['Can I have tea, please?', 'Can I have coffee, please?', 'Water, please.'], 'Слушайте напиток.',
     'Can I have water, please? — «Можно мне воду, пожалуйста?»', 'Can I have water, please?'),
    ('lex', 'coffee', 'кофе', 'words',
     'I would like a cup of ___. (Я хочу чашку кофе. Начните с c.)',
     'Good morning! ___, please. (Доброе утро! Кофе, пожалуйста. Начните с c.)',
     'Coffee — «кофе». Читается [кофи].'),
    ('translate', 'Воды, пожалуйста.', ['Water, please'], 'Напиток, потом please.',
     'Water, please. — «Воды, пожалуйста».'),
    ('pick', 'Официант подаёт вам чай. Что он говорит?', 'Here you are.',
     ['Tea, please.', 'Goodbye.', 'Good morning.'], 'Так говорят, когда что-то подают.',
     'Here you are. — «Вот, пожалуйста».'),
    ('chat', ['Waiter: Good morning!', 'Maya: Good morning. Tea, please.'], 'Как Майя поздоровалась?',
     ['Good morning.'], ['Goodbye.', 'Tea, please.', 'Here you are.'], 'Первая фраза Майи.',
     'Good morning. — «Доброе утро».'),
    ('assemble', 'Скажите: «Доброе утро! Кофе, пожалуйста.»', ['Good morning! Coffee, please'],
     'Сначала приветствие.', 'Good morning! Coffee, please.'),
    ('pick', LISTEN_PROMPT, 'Good morning! Coffee, please.',
     ['Good morning! Tea, please.', 'Goodbye! Coffee, please.', 'Good morning! Water, please.'],
     'Слушайте и приветствие, и напиток.',
     'Good morning! Coffee, please. — «Доброе утро! Кофе, пожалуйста».', 'Good morning! Coffee, please.'),
    ('chat', ['Tom: Water, please.', 'Waiter: Here you are.', 'Tom: Thank you.'], 'Что заказал Том?',
     ['Water.'], ['Tea.', 'Coffee.', 'Please.'], 'Первая реплика Тома.', 'Water — «вода». Том просит воду.'),
]

NUMBERS_RULE = (
    '1 — one, 2 — two, 3 — three, 4 — four, 5 — five, 6 — six, 7 — seven, 8 — eight, 9 — nine, 10 — ten. '
    'Чтобы заказать несколько напитков, назовите число: Two coffees, please. Во множественном числе обычно '
    'добавляют -s: one coffee, two coffees.'
    '\n\nTwo teas, please. — Два чая, пожалуйста.\nOne water, please. — Одну воду, пожалуйста.'
)

NUMBERS = [
    ('pick', 'Как по-английски 1?', 'one', ['two', 'three', 'four'], 'Первое число.', 'One — «один».'),
    ('pick', 'Как по-английски 2?', 'two', ['ten', 'three', 'one'], 'Читается [ту].', 'Two — «два».'),
    ('pick', LISTEN_PROMPT, 'three', ['one', 'two', 'four'], 'Слушайте начало слова.',
     'Three — «три». Читается [сри].', 'three'),
    ('pick', 'Как по-английски 4?', 'four', ['five', 'nine', 'ten'], 'Читается [фо].', 'Four — «четыре».'),
    ('pick', 'Как по-английски 5?', 'five', ['four', 'six', 'nine'], 'Читается [файв].', 'Five — «пять».'),
    ('pick', LISTEN_PROMPT, 'five', ['four', 'six', 'nine'], 'Слушайте конец слова.',
     'Five — «пять». Читается [файв].', 'five'),
    ('assemble', 'Скажите по порядку: 1, 2, 3.', ['one two three'], 'Сначала один.', 'One, two, three.'),
    ('pick', 'Как по-английски 6?', 'six', ['seven', 'eight', 'ten'], 'Читается [сикс].', 'Six — «шесть».'),
    ('pick', 'Как по-английски 7?', 'seven', ['six', 'eight', 'nine'], 'Читается [сэвен].',
     'Seven — «семь».'),
    ('pick', 'Как по-английски 8?', 'eight', ['seven', 'nine', 'ten'], 'Читается [эйт].',
     'Eight — «восемь».'),
    ('pick', LISTEN_PROMPT, 'nine', ['five', 'ten', 'one'], 'Читается [найн].', 'Nine — «девять».',
     'nine'),
    ('pick', 'Как по-английски 10?', 'ten', ['nine', 'two', 'three'], 'Читается [тэн].', 'Ten — «десять».'),
    ('assemble', 'Скажите по порядку: 8, 9, 10.', ['eight nine ten'], 'Сначала восемь.',
     'Eight, nine, ten.'),
    ('chat', ['Tom: Two coffees, please.', 'Waiter: Here you are.'], 'Сколько кофе заказал Том?',
     ['Two.', 'Two coffees.'], ['One.', 'Three.', 'Ten.'], 'Число в первой реплике.',
     'Two — «два». Two coffees — «два кофе».'),
    ('lex', 'two', 'два', 'words',
     'I have ___ coffees. (У меня два кофе. Начните с t.)',
     'Table for ___, please. (Столик на двоих. Начните с t.)',
     'Two — «два». Читается [ту].'),
    ('translate', 'Два кофе, пожалуйста.', ['Two coffees, please'], 'Число, напиток, please.',
     'Two coffees, please. Во множественном числе добавляется -s.'),
    ('pick', 'Закажите три чая. Какая фраза верная?', 'Three teas, please.',
     ['Two teas, please.', 'Four teas, please.', 'One tea, please.'], 'Три — three.',
     'Three teas, please. — «Три чая, пожалуйста».'),
    ('pick', LISTEN_PROMPT, 'Two teas, please.',
     ['Three teas, please.', 'Two coffees, please.', 'Ten teas, please.'], 'Слушайте число и напиток.',
     'Two teas, please. — «Два чая, пожалуйста».', 'Two teas, please.'),
    ('assemble', 'Закажите: «Одна вода, пожалуйста.»', ['One water, please'], 'Число, напиток, please.',
     'One water, please.'),
    ('assemble', 'Закажите: «Четыре кофе, пожалуйста.»', ['Four coffees, please'], 'Число, напиток, please.',
     'Four coffees, please.'),
    ('chat', ['Maya: Two teas, please.', 'Waiter: Two teas. Here you are.'], 'Что скажет Майя?',
     ['Thank you.', 'Thanks.'], ['Goodbye.', 'Good morning.', 'Please.'], 'Майя получила чай.',
     'Thank you. — «Спасибо».'),
]


def build_start_band(units):
    add_unit(units, 'a0.hello', 'Привет и пока',
             'Поздороваться, попрощаться и сказать «спасибо» и «пожалуйста».',
             HELLO_RULE, 'Hello! Thank you. Goodbye!', HELLO)
    add_unit(units, 'a0.my-name', 'Меня зовут…', 'Назвать своё имя, спросить имя и сказать, откуда вы.',
             NAME_RULE, 'Hello! My name is Anna.', NAME)
    add_unit(units, 'a0.coffee', 'Кофе, пожалуйста', 'Заказать напиток и поблагодарить.', COFFEE_RULE,
             'Coffee, please.', COFFEE)
    add_unit(units, 'a0.numbers', 'Числа от 1 до 10', 'Назвать число и заказать несколько напитков.',
             NUMBERS_RULE, 'Two coffees, please.', NUMBERS)
    add_unit(units, 'a0.family', 'Моя семья', 'Показать близких и сказать, кто это.', FAMILY_RULE,
             'This is my family.', FAMILY)
    add_unit(units, 'a0.days', 'Дни недели', 'Назвать день недели и сказать, какой сегодня день.', DAYS_RULE,
             'Today is Friday.', DAYS)
    add_unit(units, 'a0.where-things', 'Где что лежит', 'Спросить, где вещь, и сказать, где она лежит.',
             WHERE_RULE, "It's on the table.", WHERE)
