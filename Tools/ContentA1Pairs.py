LEVEL = 'A1'
PROMPT = 'Соедините слова и значения'
PAIR_COUNT = 4
MAX_TERM = 24
MAX_MEANING = 30


def usable(card):
    return (len(card['vocabularyTerm']) <= MAX_TERM and len(card['vocabularyMeaning']) <= MAX_MEANING
            and '(' not in card['vocabularyMeaning'])


def pick(unit):
    chosen = []
    terms = set()
    meanings = set()
    for index, card in enumerate(unit['exercises']):
        if not card.get('vocabularyTerm') or not usable(card):
            continue
        term = card['vocabularyTerm'].lower()
        meaning = card['vocabularyMeaning'].lower()
        if term in terms or meaning in meanings:
            continue
        terms.add(term)
        meanings.add(meaning)
        chosen.append((index, card))
        if len(chosen) == PAIR_COUNT:
            break
    return chosen


def add_match_pairs(units):
    for unit in units:
        if unit['level'] != LEVEL:
            continue
        chosen = pick(unit)
        if len(chosen) < PAIR_COUNT:
            continue
        focus = chosen[0][1]
        cards = [card for _, card in chosen]
        pairs = [dict(left=c['vocabularyTerm'], right=c['vocabularyMeaning']) for c in cards]
        pair_card = dict(
            id=f'{unit["id"]}.pairs', prompt=PROMPT,
            context=f'Как по-английски: «{focus["vocabularyMeaning"]}»?',
            answers=list(focus['answers']), options=[], hint=focus['hint'],
            explanation='Пары: ' + '; '.join(f'{p["left"]} — {p["right"]}' for p in pairs) + '.',
            pairs=pairs)
        unit['exercises'].insert(chosen[-1][0] + 1, pair_card)
