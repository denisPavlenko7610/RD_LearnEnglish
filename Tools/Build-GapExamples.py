import json
from pathlib import Path

from LessonPlan import assign_lessons


ROOT = Path(__file__).resolve().parents[1]
CURRICULUM_PATH = ROOT / 'Assets/_Project/Content/Resources/Curriculum.json'

EXTRA_CARDS = {
    'a1.everyday-expressions': [
        {
            'id': 'a1.everyday-expressions.08',
            'prompt': 'Напишите короткое сообщение по-английски',
            'context': 'Сосед написал: «I have your keys». Напишите ему короткое сообщение: поблагодарите и скажите, когда заберёте ключи.',
            'answers': [
                'Thanks for the keys. I will get them at six.',
                'Thank you for the keys. I will get them at six.',
            ],
            'options': [],
            'hint': 'Начните с Thanks или Thank you, затем назовите время получения.',
            'explanation': 'Thanks и Thank you здесь равноправны. I will get them называет конкретное время, а не просто обещание.',
            'openResponse': True,
            'reviewContext': {
                'context': 'Друг написал: «I have your umbrella». Напишите короткое сообщение: «Thanks for the ___. I will get it at seven.»',
                'hint': 'Начните с Thanks, вставьте umbrella и назовите время.',
                'explanation': 'После thanks for нужен предмет, а I will get it уточняет время получения.',
            },
        }
    ],
    'b2.decisions': [
        {
            'id': 'b2.decisions.05',
            'prompt': 'Прочитайте и ответьте по-английски',
            'context': 'Library notice\nSaturday book exchange: 10:00–12:00 in Room 2. Room 2 has 20 chairs. If more people come, the library will use the hall from 12:30. Bring one book to swap.\n\nWhy might the event move to the hall? Write one short reason.',
            'answers': [
                'More people than twenty may come',
                'Room 2 may not have enough chairs',
            ],
            'options': [],
            'hint': 'Сопоставьте число мест и условие в объявлении.',
            'explanation': 'В объявлении есть ограничение по местам и условие. Форма с may сохраняет осторожность: это可能性, не подтверждённый переезд.',
        },
        {
            'id': 'b2.decisions.06',
            'prompt': 'Напишите короткое сообщение по-английски',
            'context': 'Менеджер библиотеки пишет: «A volunteer wants to keep the book exchange in Room 2 because it feels personal. I am worried about the number of chairs. What do you suggest?» Ответьте в трёх предложениях: признайте довод волонтёра, используйте факты из объявления и предложите проверяемый следующий шаг.',
            'answers': [
                'I see the point about keeping it personal. Room 2 has only twenty chairs, so more people may need the hall from 12:30. Could we start in Room 2 and move the extra chairs before noon?',
                'The volunteer is right that a small room feels personal. As Room 2 has twenty chairs, we may need the hall from 12:30 if more people come. Could we check the number of guests on Friday and confirm the room then?',
            ],
            'options': [],
            'hint': 'Признайте довод, назовите ограничение и предложите проверку.',
            'explanation': 'Признание чужой точки зрения плюс конкретная проверка делает ответ вежливым и полезным без лишних обещаний.',
            'openResponse': True,
            'reviewContext': {
                'context': 'A community centre asks about a repair café. The small room feels friendly, but the ___ are limited. Write a short reply: accept the point, name the limit and suggest a check.',
                'hint': 'Используйте that point, but и could we check...',
                'explanation': 'Короткая уступка и проверяемый шаг сохраняют вежливый практический тон.',
            },
        },
    ],
    'c1.synthesis': [
        {
            'id': 'c1.synthesis.05',
            'prompt': 'Напишите короткое сообщение по-английски',
            'context': 'Два коротких источника. A: «The pilot reduced waiting time by 15%; the sample covered one location.» B: «Waiting time fell in the pilot, but the report does not say why.» Напишите три предложения: отметьте совпадение, уточните ограничение и предложите осторожный вывод.',
            'answers': [
                'Both sources report shorter waiting times in the pilot. Source A gives a 15% reduction, whereas Source B does not explain the cause. The finding is promising, but it may not apply to other locations.',
                'Both pilot reports note a fall in waiting time. A puts the fall at 15% in one location, while B leaves the cause open. It may be useful, but broader evidence would be needed.',
            ],
            'options': [],
            'hint': 'Используйте Both sources, whereas или while и may not.',
            'explanation': 'Совпадение факта не снимает ограничения источника: сохраняйте may и различайте данные и причину.',
            'openResponse': True,
            'reviewContext': {
                'context': 'Two short notes disagree: one calls the change effective, the other calls it ___. Write a short reply: name the shared fact, the difference and a cautious conclusion.',
                'hint': 'Сохраните whereas и hedging: may, not yet established.',
                'explanation': 'Точное сравнение оставляет вывод в пределах того, что подтверждают источники.',
            },
        }
    ],
}


def build():
    with open(CURRICULUM_PATH, 'r', encoding='utf-8', newline='') as handle:
        raw = handle.read()
    curriculum = json.loads(raw)
    known_ids = {unit['id'] for unit in curriculum['units']}
    if not set(EXTRA_CARDS).issubset(known_ids):
        raise ValueError('Gap-example units are missing from the curriculum')

    for unit in curriculum['units']:
        additions = EXTRA_CARDS.get(unit['id'])
        if not additions:
            continue
        addition_ids = {card['id'] for card in additions}
        unit['exercises'] = [card for card in unit['exercises'] if card['id'] not in addition_ids]
        unit['exercises'].extend(additions)
        assign_lessons(unit)

    suffix = '\r\n' if raw.endswith('\r\n') else ''
    text = json.dumps(curriculum, ensure_ascii=False, indent=2).replace('\n', '\r\n') + suffix
    with open(CURRICULUM_PATH, 'w', encoding='utf-8', newline='') as handle:
        handle.write(text)
    print(f'Added {sum(map(len, EXTRA_CARDS.values()))} gap examples to {len(EXTRA_CARDS)} units.')


if __name__ == '__main__':
    build()
