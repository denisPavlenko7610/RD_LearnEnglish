import re

READ_PROMPT = 'Прочитайте и выберите ответ'
DIALOGUE_PROMPT = 'Прочитайте диалог и выберите ответ'
YES_NO = ['yes']

WRONG = {
    'a1.introductions.04': ['a driver', 'a teacher', 'a doctor'],
    'a1.introductions.dialogue.office-introduction': ['sales', 'design', 'finance'],
    'a1.introductions.14': ['London', 'Bristol', 'Oxford'],
    'a1.introductions.15': ['nurse', 'teacher', 'doctor'],
    'a1.introductions.16': ['manager', 'teacher', 'driver'],
    'a1.numbers-money.15': ['6', '7', '9'],
    'a1.numbers-money.16': ['0', '18', '80'],
    'a1.question-words.15': ['London', 'Bristol', 'Manchester'],
    'a1.question-words.16': ['Leeds', 'London', 'Madrid'],
    'a1.routines.04': ['Tuesday', 'Wednesday', 'Friday'],
    'a1.routines.14': ['6', '8', '5'],
    'a1.routines.16': ['8', '3', '5'],
    'a1.routines.17': ['Monday', 'Wednesday', 'Friday'],
    'a1.services.04': ['three pounds', 'five pounds', 'two pounds'],
    'a1.services.dialogue.coffee-order': ['medium', 'large', 'big'],
    'a1.services.14': ['6', '8', '9'],
    'a1.services.15': YES_NO,
    'a1.bus-stop.04': ['last', 'first', 'same'],
    'a1.bus-stop.05': ['9', '7', '16'],
    'a1.bus-stop.15': ['20', '12', '0'],
    'a1.shop-size.04': ['in', 'at', 'to'],
    'a1.shop-size.05': ['downstairs', 'entrance', 'checkout'],
    'a1.shop-size.15': ['85', '105', '60'],
    'a1.shop-size.16': YES_NO,
    'a1.shop-size.18': ['14', '44', '38'],
    'a1.shop-size.19': ['black and white', 'blue and grey', 'blue and white'],
    'a1.opening-hours.04': ['on', 'to', 'of'],
    'a1.opening-hours.05': ['18:00', '10:00', '9:00'],
    'a1.opening-hours.15': ['9:00', '14:00', '17:30'],
    'a1.opening-hours.16': ['Monday', 'Wednesday', 'Sunday'],
    'a1.opening-hours.18': ['10', '11', '2'],
    'a1.opening-hours.19': ['5:00', '10:00', '4:00'],
    'a1.dates-and-days.15': ['Monday', 'Tuesday', 'Thursday'],
    'a1.dates-and-days.16': ['May', 'July', 'October'],
    'a1.room-viewing.04': ['Are', 'Do', 'Does'],
    'a1.room-viewing.05': ['bathroom', 'bedroom'],
    'a1.room-viewing.15': ['80', '600', '1000'],
    'a1.room-viewing.16': YES_NO,
    'a1.room-viewing.18': YES_NO,
    'a1.room-viewing.19': ['park', 'station', 'bank'],
    'a1.contact-details.04': ['spells', 'spelling', 'to spell'],
    'a1.contact-details.05': ['Ben', 'Anna', 'Sam'],
    'a1.contact-details.15': ['Thursday', 'Saturday', 'Sunday'],
    'a1.contact-details.16': ['before six', 'at six', 'after seven'],
    'a1.contact-details.18': ['Anna', 'Coal', 'Cold'],
    'a1.contact-details.19': ['9:00', '10:30', '8:30'],
    'a1.health-basics.15': ['1', '3', '7'],
    'a1.health-basics.16': ['work', 'school', 'hospital'],
    'a1.meet-up.04': ['meets', 'meeting', 'to meet'],
    'a1.meet-up.05': ['green', 'red', 'black'],
    'a1.meet-up.15': ['at the park', 'inside the café', 'outside the park'],
    'a1.meet-up.16': ['cinema', 'bank', 'station'],
    'a1.meet-up.18': ['6', '8', '5'],
    'a1.meet-up.19': ['blue', 'red', 'black'],
    'a1.weekend-hobbies.04': ['cook', 'cooks', 'to cook'],
    'a1.weekend-hobbies.05': ['Saturday', 'Friday', 'Monday'],
    'a1.weekend-hobbies.15': ['likes cooking', 'plays tennis', 'watches football'],
    'a1.weekend-hobbies.16': ['Thursday', 'Saturday', 'Sunday'],
    'a1.weekend-hobbies.18': ['play football with friends', 'go to the cinema', 'swim with my sister'],
    'a1.weekend-hobbies.19': ['play football', 'watch tennis', 'go swimming'],
    'a1.weather-clothes.15': ['sunny', 'windy', 'cold'],
    'a1.weather-clothes.16': ['black', 'blue', 'red'],
    'a1.family-people.15': ['20', '7', '70'],
    'a1.family-people.16': ['nurse', 'student', 'teacher'],
    'a1.food-shopping.15': ['3', '5', '6'],
    'a1.food-shopping.16': ['4', '5', '6'],
    'a1.workplace.15': ['3', '4', '6'],
    'a1.workplace.16': ['laptop', 'pen', 'phone'],
    'a1.work-messages.15': ['Tuesday', 'Wednesday', 'Friday'],
    'a1.work-messages.16': ['photo', 'list', 'menu'],
    'a1.classroom.15': ['Monday', 'Wednesday', 'Sunday'],
    'a1.classroom.16': ['notebook', 'pencil', 'laptop'],
}

CONTEXTS = {
    'a1.routines.16': 'Во сколько Том заканчивает работу? Ответьте цифрой.',
    'a1.bus-stop.05': ('Route 6 stops at the library. Route 9 stops at the station.\n\n'
                       'Какой автобус едет до библиотеки? Ответьте номером.'),
    'a1.opening-hours.05': ('Mon–Fri: 9:00–18:00. Saturday: 10:00–14:00. Sunday: closed.\n\n'
                            'Во сколько магазин закрывается в субботу? Ответьте в формате ЧЧ:ММ.'),
    'a1.room-viewing.05': ('The flat has two bedrooms and one bathroom. There is no lift.\n\n'
                           'Какого удобства нет? Ответьте одним словом из объявления.'),
}

REPLACEMENTS = {
    'Напишите цифрой.': 'Ответьте цифрой.',
    'Напишите yes или no.': 'Ответьте yes или no.',
    'Напишите одно слово.': 'Ответьте одним словом.',
    'Напишите четыре слова.': 'Ответьте четырьмя словами.',
    'Write two colours with and.': 'Answer with two colours joined by and.',
    'Write the time with a colon.': 'Answer with the time, like 9:15.',
}

INSTRUCTION = re.compile(r'\bWrite (.+)\.$')


def neutral(context):
    for old, new in REPLACEMENTS.items():
        if context.endswith(old):
            return context[:-len(old)] + new
    return INSTRUCTION.sub(r'Answer with \1.', context)


def add_comprehension_choices(units):
    pending = set(WRONG)
    for unit in units:
        for card in unit['exercises']:
            if card['id'] not in WRONG:
                continue
            assert unit['level'] == 'A1' and not card['options'] and not card.get('transfer'), card['id']
            pending.discard(card['id'])
            card['options'] = [card['answers'][0]] + WRONG[card['id']]
            card['prompt'] = DIALOGUE_PROMPT if card.get('dialogue') else READ_PROMPT
            card['context'] = CONTEXTS.get(card['id']) or neutral(card['context'])
    assert not pending, sorted(pending)
