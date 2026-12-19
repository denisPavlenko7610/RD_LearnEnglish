from CourseDescriptors import BUS_UNIT

UNIT_ID = 'a1.bus-stop'
VOCABULARY = 'Введите английское слово или выражение по смыслу.'
ASSEMBLE = 'Соберите английскую фразу из слов.'
FIX = 'Исправьте английскую фразу целиком.'
WRITE = 'Напишите короткое сообщение по-английски'
RELAY = 'Передайте информацию по-английски'
ANNOUNCEMENT = 'Поймите объявление на остановке'

GOAL = 'Найти нужный автобус, спросить водителя, купить билет и сказать, где вы выйдете.'

RULE = (
    'Does this bus go to …? — «Этот автобус едет до …?». После does глагол без -s. '
    'Which bus goes to …? — «Какой автобус едет до …?»: Which bus здесь подлежащее, поэтому does не нужен. '
    'Get off — выйти, get on — сесть, wait for — ждать. '
    'Для русскоязычных: be обязателен (The bus is late), перед ticket нужен артикль (a ticket), после wait нужен for.'
    '\n\nDoes this bus go to the airport? — Этот автобус едет в аэропорт?\n'
    'Get off at the next stop. — Выйдите на следующей остановке.'
)

LEXICAL = (
    ('seat', ['seat'], 'words', 'место для сидения',
     'Excuse me, is this ___ free? (Это место свободно? Начните с s.)',
     'There is one free ___ at the back of the bus. (Одно свободное место сзади. Начните с s.)',
     'A seat — место, на котором сидят. Is this seat free? — вежливый вопрос в автобусе.'),
    ('timetable', ['timetable'], 'words', 'расписание',
     'Where can I see the bus ___? (Где посмотреть расписание автобусов? Начните с t.)',
     'The ___ says the next bus is at nine. (В расписании сказано, что следующий автобус в девять. Начните с t.)',
     'Timetable — расписание движения транспорта. Check the timetable — посмотреть расписание.'),
    ('fare', ['fare'], 'words', 'стоимость проезда',
     'What is the ___ to the airport? (Сколько стоит проезд до аэропорта? Начните с f.)',
     'The ___ is two pounds for adults. (Проезд для взрослых стоит два фунта. Начните с f.)',
     'Fare — плата за проезд. Ticket — документ на поездку, а fare — его цена.'),
    ('passenger', ['passenger'], 'words', 'пассажир',
     'Every ___ must show a ticket. (Каждый пассажир должен показать билет. Начните с p.)',
     'The bus was full, so one ___ stood near the door. (Автобус был полон, и один пассажир стоял у двери. Начните с p.)',
     'Passenger — человек, который едет в транспорте, но не управляет им.'),
    ('late', ['late'], 'words', 'позже нужного времени',
     'The bus is ten minutes ___ today. (Сегодня автобус опаздывает на десять минут. Начните с l.)',
     'I am ___ for work because the bus was slow. (Я опаздываю на работу, потому что автобус задержался. Начните с l.)',
     'Late — позже назначенного времени. Be late for work — опоздать на работу. Противоположность — early.'),
    ('pay', ['pay'], 'words', 'платить',
     'Can I ___ by card on the bus? (Можно заплатить картой в автобусе? Начните с p.)',
     'Please ___ the driver when you get on. (Заплатите водителю при посадке. Начните с p.)',
     'Pay by card — заплатить картой. Pay the driver — заплатить водителю.'),
    ('ticket machine', ['ticket machine'], 'expressions', 'автомат для продажи билетов',
     'I bought my ticket at the ___. (Я купил билет в автомате. Два слова. Начните с t.)',
     'The ___ is broken. Please ask the driver. (Автомат не работает. Спросите водителя. Два слова. Начните с t.)',
     'Ticket machine — автомат, в котором покупают билеты. Machine — машина, аппарат.'),
    ('single ticket', ['single ticket', 'one-way ticket'], 'expressions', 'билет в один конец',
     'I only need a ___ to the market. I will walk back. (Мне нужен билет в один конец. Два слова. Начните с s.)',
     'A ___ is cheaper if you travel one way. (Билет в один конец дешевле, если едешь в одну сторону. Два слова. Начните с s.)',
     'Single ticket (и one-way ticket) — билет в один конец.'),
    ('wait for', ['wait for'], 'expressions', 'ждать кого-то или что-то',
     'I usually ___ the bus at this stop. (Я обычно жду автобус на этой остановке. Два слова. Начните с w.)',
     'Please ___ me at the bus stop. (Подождите меня на остановке. Два слова. Начните с w.)',
     'Wait for + кого-то или что-то: wait for the bus. После wait нужен предлог for.'),
    ('every ten minutes', ['every ten minutes', 'every 10 minutes'], 'expressions', 'каждые десять минут',
     'A bus comes ___. (Автобус приходит каждые десять минут. Три слова. Начните с e.)',
     'There is a bus to the airport ___. (Автобус до аэропорта ходит каждые десять минут. Три слова. Начните с e.)',
     'Every ten minutes — каждые десять минут. Every + число + minutes описывает регулярность.'),
    ('city centre', ['city centre', 'city center'], 'expressions', 'центр города',
     'I work in the ___, near the station. (Я работаю в центре города рядом с вокзалом. Два слова. Начните с c.)',
     'Many shops are in the ___. (Много магазинов находятся в центре города. Два слова. Начните с c.)',
     'City centre — центр города (британское написание; американское — city center).'),
)


def slug(term):
    return ''.join(c if c.isalnum() else '-' for c in term.lower()).strip('-')


def lexical_cards():
    cards = []
    for term, answers, kind, meaning, context, review, explanation in LEXICAL:
        hint = f'Начало ответа: {term[:max(2, len(term) // 2)].rstrip()}…'
        cards.append(dict(
            id=f'{UNIT_ID}.{slug(term)}', prompt=VOCABULARY, context=context, answers=answers, options=[],
            hint=hint, explanation=explanation, vocabularyTerm=term, vocabularyMeaning=meaning,
            vocabularyKind=kind, reviewContext=dict(context=review, hint=hint, explanation=explanation)))
    return cards


def card(number, prompt, context, answers, hint, explanation, options=None, **extra):
    base = dict(id=f'{UNIT_ID}.{number:02}', prompt=prompt, context=context, answers=answers,
                options=options or [], hint=hint, explanation=explanation)
    base.update(extra)
    return base


def skill_cards(choice, gap, translate, read, dialogue_prompt):
    return [
        card(9, gap, '___ this bus go to the airport? (Этот автобус едет в аэропорт?)', ['Does'],
             'Это вопрос о регулярном маршруте, подлежащее this bus.',
             'Does this bus go to the airport? После this bus в вопросе нужен does, а go остаётся без -s.',
             reviewContext=dict(
                 context='___ this bus stop at the hospital? (Этот автобус останавливается у больницы?)',
                 hint='Вопрос о маршруте с подлежащим this bus.',
                 explanation='Does this bus stop at the hospital? Does стоит перед this bus, а stop остаётся без -s.')),
        card(10, choice, '___ this the bus to the airport?', ['Is'],
             'Здесь нет другого глагола, кроме be.',
             'Is this the bus to the airport? В вопросе с be глагол стоит перед подлежащим. '
             'Does нужен перед обычным глаголом, например Does this bus go…?',
             options=['Is', 'Does', 'Are', 'Do']),
        card(11, choice, 'Which bus ___ to the market?', ['goes'],
             'Which bus отвечает на вопрос «какой автобус?» и сам является подлежащим.',
             'Which bus goes to the market? Which bus — подлежащее, как he, she или it, поэтому нужна форма goes '
             'и не нужен does. Сравните: Does this bus go…?',
             options=['goes', 'go', 'does goes', 'going']),
        card(12, ASSEMBLE, 'Спросите: «Когда следующий автобус?»', ['When is the next bus?'],
             'Начните с When is.',
             'When is the next bus? — вопрос о времени. Be стоит перед подлежащим the next bus.',
             tokens=['When', 'is', 'the', 'next', 'bus?']),
        card(13, gap, 'The bus to the airport leaves ___ the station at nine. (От вокзала. Одно слово.)', ['from'],
             'Нужно слово для места отправления.',
             'Leaves from the station — отправляется от вокзала. At стоит перед временем: at nine.',
             reviewContext=dict(
                 context='The bus to the museum leaves ___ stop B at ten. (От остановки B. Одно слово.)',
                 hint='Нужно слово для места отправления.',
                 explanation='Leaves from stop B — отправляется от остановки B. At ten — в десять.')),
        card(14, FIX, 'Does this bus goes to the station? Исправьте только форму глагола.',
             ['Does this bus go to the station?'],
             'После does глагол стоит в начальной форме.',
             'Does this bus go to the station? Окончание -s уже передаёт does, поэтому go без -s.'),
        card(15, read,
             'Bus 12 to the hospital\nMonday to Friday: every 20 minutes\nSaturday: every 40 minutes\nSunday: no bus\n\n'
             'How many minutes are there between buses on Saturday? Write the number in digits.',
             ['40'], 'Найдите строку Saturday.',
             'В строке Saturday указано every 40 minutes — автобусы ходят каждые 40 минут.'),
        card(16, read,
             'Notice at the stop: Bus 3 does not stop here today. Please use the stop on Green Street.\n\n'
             'Where should passengers wait for bus 3 today? Write the street name only.',
             ['Green Street', 'Green'], 'Найдите слова use the stop on.',
             'В объявлении сказано: use the stop on Green Street. Сегодня автобус 3 здесь не останавливается, '
             'поэтому ждать нужно на Green Street.'),
        card(17, dialogue_prompt, 'Сколько фунтов стоит билет? Напишите только число цифрой.', ['3', '£3'],
             'Водитель называет цену во второй реплике.',
             'Водитель говорит: Three pounds, please. Билет стоит три фунта.',
             dialogue='You: A single ticket to the station, please.\n\nDriver: Three pounds, please.\n\nYou: Here you are.'),
        card(18, translate, 'Мне нужен билет до вокзала, пожалуйста. Начните с I need.',
             ['I need a ticket to the station, please', 'I need a ticket to the station please'],
             'Ticket — исчисляемое существительное, поэтому нужен артикль a.',
             'I need a ticket to the station, please. A ставится перед ticket, а to the station отвечает на вопрос «куда».'),
        card(19, WRITE,
             'Подруга пишет: “When is your bus?” Ответьте: «Мой автобус в девять часов.» '
             'Начните с My bus is at и назовите время словом nine.',
             ['My bus is at nine', "My bus is at nine o'clock"],
             'Нужна структура My bus is at + время.',
             'My bus is at nine. At стоит перед точным временем. O’clock можно добавить, но это не обязательно.',
             reviewContext=dict(
                 context='Коллега спрашивает: “What time is your bus?” Ответьте: «Мой автобус в девять часов.» '
                         'Напишите полное предложение: ___ Используйте слово nine.',
                 hint='Нужна структура My bus is at + время.',
                 explanation='My bus is at nine. At стоит перед точным временем.')),
        card(20, RELAY,
             'Турист не видит табло. На табло написано:\nStation — 9:15\n\n'
             'Скажите ему по-английски, во сколько отправляется автобус. Начните с The bus leaves at и назовите время цифрами.',
             ['The bus leaves at 9:15', 'The bus leaves at 9.15'],
             'Используйте время с табло: 9:15.',
             'The bus leaves at 9:15 — автобус отправляется в 9:15. Leave at + время передаёт информацию из расписания.'),
        card(21, dialogue_prompt,
             'Вы хотите узнать, где сесть. Допишите вопрос: Where can I get ___ bus 9? (Где я могу сесть на автобус 9?)',
             ['on'], 'Get on — сесть в автобус.',
             'Where can I get on bus 9? Get on — сесть в транспорт, get off — выйти из него.',
             dialogue='You: Does this bus go to the hospital?\n\nDriver: No, it doesn’t. Take bus 9 from the other side '
                      'of the road.\n\nYou: Thank you.', transfer=True),
        card(22, read,
             'Bus 21: Market → School → Park\nBus 34: Market → Station → Bridge\n\n'
             'You are at the market and want to go to the bridge. Write the number of the bus.',
             ['34', 'bus 34'], 'Найдите маршрут, в котором есть Bridge.',
             'Bridge есть только в маршруте Bus 34, значит нужен автобус 34.', transfer=True),
        card(23, WRITE,
             'Подруга спрашивает: “Which bus goes to your office?” Ответьте: «Автобус 15 едет до моего офиса.» '
             'Начните с Bus 15.',
             ['Bus 15 goes to my office', 'Bus fifteen goes to my office'],
             'Подлежащее Bus 15 соответствует it, поэтому глагол с -s.',
             'Bus 15 goes to my office. Для автобуса в Present Simple добавляется -s: goes.', transfer=True),
        card(24, ANNOUNCEMENT,
             'Диктор объявляет следующий автобус до вокзала. Какой у него номер? Укажите цифрой.',
             ['9', 'nine'], 'Номер назван после слова number.',
             'Диктор говорит: The next bus to the station is number nine. Нужная цифра — 9.',
             transcript='The next bus to the station is number nine. It leaves at ten past two.', transfer=True),
        card(25, 'Прочитайте реплику водителя',
             'Вы едете в музей. Водитель говорит, где нужно выйти. Укажите по-английски название остановки.',
             ['River Road'], 'Ищите название сразу после get off at.',
             'Get off at River Road означает «выйдите на остановке River Road».',
             transcript='For the museum, get off at River Road. It is the second stop.', transfer=True),
    ]


def extend_bus_unit(units, choice, gap, translate, read, dialogue_prompt):
    topic = next(u for u in units if u['id'] == UNIT_ID)
    topic['goal'] = GOAL
    topic['rule'] = RULE
    topic['descriptors'] = list(BUS_UNIT)
    topic['exercises'].extend(lexical_cards())
    topic['exercises'].extend(skill_cards(choice, gap, translate, read, dialogue_prompt))
