MINIMUM = dict(skill_grammar=24, lexical=10, recordings=2, transfer=4, dialogues=2, assembly=2)


def is_lexical(card):
    return bool(card.get('vocabularyTerm'))


def is_writing(card):
    return bool(card.get('dialogue')) or card['prompt'].startswith('Напишите')


def is_typed_recall(card):
    return (not card['options'] and not card.get('tokens') and not card.get('dialogue')
            and not card['prompt'].startswith('Прочитайте'))


def is_input(card):
    return (bool(card.get('dialogue')) or bool(card.get('speechText'))
            or card['prompt'].startswith('Прочитайте'))


def anatomy(unit):
    cards = unit['exercises']
    return {
        'input': any(is_input(c) for c in cards),
        'explanation': '\n\n' in unit['rule'],
        'guided': any(c['options'] or c.get('tokens') for c in cards),
        'recall': any(is_typed_recall(c) and not is_lexical(c) for c in cards),
        'writing': any(is_writing(c) for c in cards),
        'speaking': bool(unit.get('modelPhrase')),
        'lexical': any(is_lexical(c) for c in cards),
        'review': any(c.get('reviewContext') for c in cards),
        'descriptors': bool(unit.get('descriptors')),
        'transfer': any(c.get('transfer') for c in cards),
    }


def counts(unit):
    cards = unit['exercises']
    return dict(
        skill_grammar=sum(not is_lexical(c) for c in cards),
        lexical=sum(is_lexical(c) for c in cards),
        recordings=sum(bool(c.get('speechText')) for c in cards),
        transfer=sum(bool(c.get('transfer')) for c in cards),
        dialogues=sum(bool(c.get('dialogue')) for c in cards),
        assembly=sum(bool(c.get('tokens')) for c in cards),
    )


def template_problems(unit):
    problems = [f'missing part: {key}' for key, present in anatomy(unit).items() if not present]
    have = counts(unit)
    problems += [f'{key} {have[key]} below {minimum}' for key, minimum in MINIMUM.items() if have[key] < minimum]
    return problems


LEXICAL_MINIMUM = dict(lexical=14, skill_grammar=7, choice=2, fix=1, translate=1, assembly=1)
PLACEHOLDER_RULE = 'Прочитайте всю фразу'


def lexical_counts(unit):
    cards = unit['exercises']
    return dict(
        lexical=sum(is_lexical(c) for c in cards),
        skill_grammar=sum(not is_lexical(c) for c in cards),
        choice=sum(bool(c['options']) for c in cards),
        fix=sum(c['prompt'].startswith('Исправьте') for c in cards),
        translate=sum(c['prompt'].startswith('Переведите') for c in cards),
        assembly=sum(bool(c.get('tokens')) for c in cards),
    )


def lexical_template_problems(unit):
    problems = []
    if unit['rule'].startswith(PLACEHOLDER_RULE) or '\n\n' not in unit['rule']:
        problems.append('explanation is a placeholder or has no examples')
    if not unit.get('descriptors'):
        problems.append('missing descriptors')
    if any(is_lexical(c) and not c.get('reviewContext') for c in unit['exercises']):
        problems.append('lexical target without a second situation')
    have = lexical_counts(unit)
    problems += [f'{key} {have[key]} below {minimum}' for key, minimum in LEXICAL_MINIMUM.items()
                 if have[key] < minimum]
    return problems
