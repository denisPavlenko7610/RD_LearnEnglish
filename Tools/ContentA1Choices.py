import re
import zlib

LEVEL = 'A1'
CHOICE_PROMPT = 'Выберите подходящий вариант'
STOP_STEMS = {'кого', 'чего', 'чему', 'этот', 'свой', 'себя', 'кто-', 'что-', 'чтобы', 'очень'}


def normalize(text):
    return re.sub(r'\s+', ' ', re.sub(r"[^a-z0-9’' ]+", ' ', text.lower())).strip()


def stems(text):
    return {w[:4] for w in re.findall(r'[а-яё]+', text.lower()) if len(w) >= 4} - STOP_STEMS


def clashes(answers, term):
    n = set(normalize(term).split())
    return any(n <= set(a.split()) or set(a.split()) <= n for a in answers)


def distractors(card, pool):
    answers = [normalize(a) for a in card['answers']]
    context = card['context'].lower()
    own = stems(card['vocabularyMeaning'])
    size = len(normalize(card['answers'][0]).split())
    usable = []
    for other in pool:
        term = other['vocabularyTerm']
        if clashes(answers, term) or re.search(r'(?<![a-z])' + re.escape(term.lower()) + r'(?![a-z])', context):
            continue
        usable.append(other)

    def rank(other):
        return (other['vocabularyKind'] != card['vocabularyKind'],
                abs(len(other['vocabularyTerm'].split()) - size),
                zlib.crc32((card['id'] + other['id']).encode()))

    distinct = [o for o in usable if not stems(o['vocabularyMeaning']) & own]
    chosen = sorted(distinct, key=rank)[:3]
    rest = [o for o in sorted(usable, key=rank) if o not in chosen]
    return (chosen + rest)[:3]


def add_lexical_choices(units):
    for unit in units:
        if unit['level'] != LEVEL:
            continue
        pool = [c for c in unit['exercises'] if c.get('vocabularyTerm')]
        for card in pool:
            others = distractors(card, [c for c in pool if c is not card])
            options = [card['answers'][0]] + [o['vocabularyTerm'] for o in others]
            assert len(options) >= 3, card['id']
            card['options'] = options
            card['prompt'] = CHOICE_PROMPT
