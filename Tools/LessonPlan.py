STAGES = ('meet', 'recognise', 'build', 'recall', 'use')

LESSON_CARDS = 8
LESSON_CARDS_BY_LEVEL = {'A0': 7}
MAX_LESSON_CARDS = 10
SHORT_LESSON_CARDS = 4

NEW_TARGET_CAP = {'A0': 4, 'A1': 5, 'A2': 6, 'B1': 7, 'B2': 7, 'C1': 7}

RECALL_PROMPTS = (
    'Введите английское слово или выражение по смыслу',
    'Введите пропущенное слово или выражение',
    'Переведите на английский',
    'Исправьте английскую фразу целиком',
)


def stage_of(card):
    if card.get('options') or card.get('pairs'):
        return 'recognise'
    if card.get('tokens'):
        return 'build'
    if card.get('recordingVoice') or card.get('dialogue'):
        return 'use'
    if card['prompt'].rstrip('.') in RECALL_PROMPTS:
        return 'recall'
    return 'use'


def is_target(card):
    return 'vocabularyTerm' in card


def split_lessons(unit):
    cap = NEW_TARGET_CAP[unit['level']]
    size = LESSON_CARDS_BY_LEVEL.get(unit['level'], LESSON_CARDS)
    lessons = []
    current = []
    targets = 0
    for card in unit['exercises']:
        if current and (len(current) >= size or (is_target(card) and targets >= cap)):
            lessons.append(current)
            current = []
            targets = 0
        current.append(card)
        targets += is_target(card)
    lessons.append(current)
    if len(lessons) > 1 and len(lessons[-1]) < SHORT_LESSON_CARDS:
        merged = lessons[-2] + lessons[-1]
        if len(merged) <= MAX_LESSON_CARDS and sum(map(is_target, merged)) <= cap:
            lessons[-2:] = [merged]
    return lessons


def assign_lessons(unit):
    for number, lesson in enumerate(split_lessons(unit), start=1):
        for card in lesson:
            card['lesson'] = number
            card['stage'] = stage_of(card)


def lesson_problems(unit):
    problems = []
    cap = NEW_TARGET_CAP[unit['level']]
    numbers = [c.get('lesson') for c in unit['exercises']]
    if None in numbers:
        return [f'Exercise without lesson: {unit["id"]}']
    if numbers != sorted(numbers) or sorted(set(numbers)) != list(range(1, max(numbers) + 1)):
        problems.append(f'Lessons are not contiguous from 1: {unit["id"]}')
    for number in sorted(set(numbers)):
        cards = [c for c in unit['exercises'] if c['lesson'] == number]
        if len(cards) > MAX_LESSON_CARDS:
            problems.append(f'Lesson over {MAX_LESSON_CARDS} cards: {unit["id"]} #{number}')
        if sum(map(is_target, cards)) > cap:
            problems.append(f'Lesson over {cap} new targets: {unit["id"]} #{number}')
    for card in unit['exercises']:
        if card.get('stage') not in STAGES:
            problems.append(f'Unknown stage: {card["id"]}')
    return problems
