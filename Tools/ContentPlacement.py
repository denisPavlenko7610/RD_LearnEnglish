import zlib

PROMPTS = {
    'vocabulary': 'Выберите слово, которое подходит по смыслу.',
    'grammar': 'Выберите правильный вариант.',
    'reading': 'Прочитайте текст и выберите ответ.',
}

ITEMS = [
    ('A1', 'vocabulary', 'I drink ___ in the morning.', 'tea', ['shoe', 'window', 'bus']),
    ('A1', 'vocabulary', 'It is hot in the room. Please open the ___.', 'window', ['apple', 'pencil', 'bread']),
    ('A1', 'grammar', 'My brother ___ a student.', 'is', ['am', 'are', 'be']),
    ('A1', 'grammar', 'We ___ a small garden.', 'have', ['has', 'having', 'to have']),
    ('A1', 'reading',
     'Hi, I’m Anna. I’m from Spain. I work in a shop. I like tennis.\n\nWhere does Anna work?',
     'In a shop', ['In a school', 'In a café', 'In Spain']),
    ('A1', 'reading',
     'The bus to the city centre leaves at 8:15 and 9:15. The ticket costs two euros.\n\nHow much is the ticket?',
     'Two euros', ['Eight euros', 'Nine euros', 'Fifteen euros']),
    ('A2', 'vocabulary', 'Could you ___ me your pen for a minute?', 'lend', ['borrow', 'rent', 'win']),
    ('A2', 'vocabulary', 'My flight was ___ because of the storm, so I arrived three hours late.',
     'delayed', ['refused', 'forgotten', 'reserved']),
    ('A2', 'grammar', 'I ___ to the gym three times last week.', 'went', ['go', 'have gone', 'was going']),
    ('A2', 'grammar', 'If it rains tomorrow, we ___ at home.', 'will stay', ['stayed', 'would stay', 'have stayed']),
    ('A2', 'reading',
     'Dear Tom, our class trip is on Friday, not Thursday. We meet at the school gate at 8:00. '
     'Please bring lunch and a bottle of water. Best wishes, Mrs Brown\n\nWhat should Tom bring?',
     'Lunch and water', ['A map and a pen', 'Money for tickets', 'A school bag only']),
    ('A2', 'reading',
     'Hotel Sunrise is a small hotel near the beach. Breakfast is included in the price, but dinner costs extra. '
     'There is no parking, so most guests come by train.\n\nWhat do guests pay extra for?',
     'Dinner', ['Breakfast', 'Parking', 'The beach']),
    ('B1', 'vocabulary', 'She was so ___ when she heard the good news that she could not stop smiling.',
     'delighted', ['disappointed', 'furious', 'anxious']),
    ('B1', 'vocabulary', 'The company decided to ___ a new manager because the old one had retired.',
     'appoint', ['arrange', 'apply', 'attend']),
    ('B1', 'grammar', 'I wish I ___ more free time at weekends.', 'had', ['have', 'would have', 'will have']),
    ('B1', 'grammar', 'By the time we arrived, the film ___.',
     'had already started', ['has already started', 'would already start', 'is already starting']),
    ('B1', 'reading',
     'Many cities now have bike-sharing schemes. Users pick up a bike at one station and leave it at another. '
     'The schemes reduce traffic, but some cities have had problems with bikes being damaged or left in the wrong '
     'places.\n\nWhat problem do some cities have?',
     'Bikes are damaged or left in the wrong places',
     ['There are too few stations', 'Users do not like cycling', 'Traffic has increased']),
    ('B1', 'reading',
     'Although Mark was tired after the long journey, he agreed to help his friends move furniture because they had '
     'no one else to ask.\n\nWhy did Mark help his friends?',
     'They had nobody else to ask', ['He was not tired', 'He wanted to earn money', 'The journey was short']),
    ('B2', 'vocabulary', 'We need to ___ a decision before the end of the week.',
     'reach', ['catch', 'reply', 'carry']),
    ('B2', 'vocabulary', 'Prices have risen ___ over the last decade, and many people can no longer afford to rent a flat.',
     'dramatically', ['hardly', 'barely', 'rarely']),
    ('B2', 'grammar', 'If I had known about the delay, I ___ earlier.',
     'would have left', ['will leave', 'would leave', 'had left']),
    ('B2', 'grammar', 'The report, ___ was published last month, has caused a lot of debate.',
     'which', ['what', 'who', 'whose']),
    ('B2', 'reading',
     'Critics of remote work argue that it weakens team spirit, since colleagues rarely meet in person. Supporters '
     'reply that clear communication tools and occasional meetings can offset this, and that employees often become '
     'more productive when they avoid long commutes.\n\nWhich statement matches the supporters’ view?',
     'Productivity can improve when people do not commute',
     ['Team spirit is not important', 'Meetings should never take place',
      'Communication tools make offices unnecessary']),
    ('B2', 'reading',
     'The museum’s director admitted that attendance had fallen, but insisted that the decline was temporary and '
     'linked to the road works that had made the area difficult to reach.\n\n'
     'What does the director say about the fall in attendance?',
     'It is temporary and caused by road works',
     ['It shows the exhibitions are poor', 'It is not real', 'It will continue for years']),
]

PROBES = [
    ('placement.writing.a1', 'A1',
     'Напишите 1–2 предложения на английском: представьтесь новому коллеге и назовите свою работу.',
     ["Hi, I'm Alex. I work in a café.", 'Hello, my name is Alex. I work in a café.']),
    ('placement.writing.a2', 'A2',
     'Напишите короткое сообщение коллеге: вы опоздаете на 15 минут из-за задержки автобуса.',
     ['I will be 15 minutes late because the bus is delayed.', "The bus is delayed, so I'll be 15 minutes late."]),
    ('placement.writing.b1', 'B1',
     'Вежливо предложите перенести встречу на вторую половину дня и объясните причину.',
     ['Could we move the meeting to this afternoon? I have another call in the morning.',
      'Would this afternoon work for the meeting? I have a call in the morning.']),
    ('placement.writing.b2', 'B2',
     'Напишите короткое обновление: объясните задержку проекта и назовите следующий шаг.',
     ["The project is running behind because testing uncovered two issues. I'll share an updated timeline tomorrow.",
      "Testing revealed two issues, so the project is delayed. I'll send a revised timeline tomorrow."]),
]


def build_placement():
    counters = {}
    items = []
    for level, skill, text, answer, wrong in ITEMS:
        counters[level] = counters.get(level, 0) + 1
        item_id = f'placement.{level.lower()}.{counters[level]:02d}'
        options = list(wrong)
        options.insert(zlib.crc32(item_id.encode('utf-8')) % 4, answer)
        items.append(dict(id=item_id, level=level, skill=skill, prompt=PROMPTS[skill], text=text,
                          options=options, answer=answer))
    return items


def build_placement_probes():
    return [dict(id=probe_id, level=level, skill='writing', prompt=prompt, samples=list(samples))
            for probe_id, level, prompt, samples in PROBES]
