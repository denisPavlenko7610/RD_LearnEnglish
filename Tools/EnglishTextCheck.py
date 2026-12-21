import json
import re
import unicodedata
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
RESOURCES = ROOT / 'Assets/_Project/Content/Resources'
ALLOWED_WORDS_PATH = ROOT / 'Content/EnglishWords.txt'

WORD = re.compile(r"[A-Za-z]+(?:['\u2019][A-Za-z]+)*")
SKIPPED_KEYS = {
    'id', 'senseId', 'skillId', 'contextId', 'audioId', 'status', 'level', 'theme', 'stage', 'vocabularyKind',
    'cluster', 'track', 'kind', 'type', 'mode', 'source', 'variantId', 'missionId', 'unitId', 'storyId', 'next',
    'contentVersion',
}
LENGTH_LIMITS = {
    'answers': 160,
    'options': 160,
    'tokens': 40,
    'distractors': 40,
    'vocabularyTerm': 60,
    'prompt': 400,
    'hint': 300,
    'explanation': 900,
}
SUFFIXES = (
    ("'s", ''), ("s'", 's'), ('ies', 'y'), ('es', ''), ('s', ''), ('ied', 'y'), ('ed', ''), ('ed', 'e'), ('ing', ''),
    ('ing', 'e'), ('er', ''), ('er', 'e'), ('est', ''), ('est', 'e'), ('ier', 'y'), ('iest', 'y'), ('ly', ''),
    ('ily', 'y'), ('ness', ''), ('ment', ''), ('ful', ''), ('less', ''),
)
CONTRACTIONS = ("n't", "'re", "'ve", "'ll", "'d", "'m", "'s")
CONTRACTION_STEMS = {'ca', 'wo', 'sha'}
NUMBER_WORDS = {'zero', 'oh', 'one', 'two', 'three', 'four', 'five', 'six', 'seven', 'eight', 'nine'}
OPEN_RESPONSE_ANSWER_LIMIT = 320
EXPANSIONS = {
    "can't": 'cannot', "won't": 'will not', "don't": 'do not', "doesn't": 'does not', "didn't": 'did not',
    "isn't": 'is not', "aren't": 'are not', "wasn't": 'was not', "weren't": 'were not', "haven't": 'have not',
    "hasn't": 'has not', "hadn't": 'had not', "couldn't": 'could not', "shouldn't": 'should not',
    "wouldn't": 'would not', "mustn't": 'must not', "i'm": 'I am', "i've": 'I have', "i'll": 'I will',
    "you're": 'you are', "you've": 'you have', "you'll": 'you will', "we're": 'we are', "we've": 'we have',
    "we'll": 'we will', "they're": 'they are', "they've": 'they have', "they'll": 'they will', "he'll": 'he will',
    "she'll": 'she will', "it'll": 'it will',
}
SUBJECT_PRONOUNS = {'i', 'you', 'we', 'they', 'he', 'she', 'it'}
CONTRACTION = re.compile(r"\b([A-Za-z]+['\u2019][A-Za-z]+)\b(\s+[A-Za-z]+)?")


def read_json(path):
    return json.loads(path.read_text(encoding='utf-8'))


def load_lexicon():
    words = set()
    for entry in read_json(RESOURCES / 'VocabularyReference.json')['entries']:
        words.update(re.findall(r'[a-z]+', entry['term'].lower()))
    for term in re.findall(r'"(?:term|word)":\s*"([^"]+)"', (RESOURCES / 'DailyWordCatalog.json').read_text('utf-8')):
        words.update(re.findall(r'[a-z]+', term.lower()))
    return words


def load_allowed_words(path=ALLOWED_WORDS_PATH):
    lines = path.read_text(encoding='utf-8').splitlines()
    return {line.strip().lower() for line in lines if line.strip() and not line.startswith('#')}


def candidate_stems(word):
    stems = {word}
    for suffix, replacement in SUFFIXES:
        if word.endswith(suffix) and len(word) > len(suffix) + 1:
            stem = word[:-len(suffix)] + replacement
            stems.add(stem)
            if len(stem) > 2 and stem[-1] == stem[-2]:
                stems.add(stem[:-1])
    return stems


def is_known(word, lexicon, allowed):
    word = word.replace('\u2019', "'")
    if word in allowed or any(stem in lexicon or stem in allowed for stem in candidate_stems(word)):
        return True
    for contraction in CONTRACTIONS:
        if word.endswith(contraction):
            stem = word[:-len(contraction)]
            if stem in CONTRACTION_STEMS or is_known(stem, lexicon, allowed):
                return True
    return False


def english_words(text):
    for match in WORD.finditer(text):
        word = match.group(0)
        following = text[match.end():match.end() + 1]
        preceding = text[max(0, match.start() - 1):match.start()]
        if len(word) < 2 or following in ('\u2026', '-') or preceding == '-':
            continue
        yield word.lower()


def strings(value, path):
    if isinstance(value, dict):
        for key, child in value.items():
            if key not in SKIPPED_KEYS:
                yield from strings(child, path + (key,))
    elif isinstance(value, list):
        for child in value:
            yield from strings(child, path)
    elif isinstance(value, str):
        yield path, value


def answer_prefixes(exercise):
    words = {word.lower() for answer in exercise.get('answers', []) for word in WORD.findall(answer)}
    return {word[:length] for word in words for length in range(2, len(word))}


def collect_unknown(unknown, document, where, lexicon, allowed, prefixes=frozenset()):
    for path, text in strings(document, ()):
        for word in english_words(text):
            if word not in prefixes and not is_known(word, lexicon, allowed):
                unknown.setdefault(word, f'{where}.{".".join(path)}' if path else where)


def spelling_problems(documents, lexicon, allowed):
    unknown = {}
    for name, document in documents:
        if name != 'Curriculum':
            collect_unknown(unknown, document, name, lexicon, allowed)
            continue
        for unit in document['units']:
            header = {key: value for key, value in unit.items() if key != 'exercises'}
            collect_unknown(unknown, header, unit['id'], lexicon, allowed)
            for exercise in unit['exercises']:
                collect_unknown(unknown, exercise, exercise['id'], lexicon, allowed, answer_prefixes(exercise))
        collect_unknown(unknown, {key: value for key, value in document.items() if key != 'units'}, name, lexicon,
                        allowed)
    return [f'Unknown English word "{word}" in {where}' for word, where in sorted(unknown.items())]


def expansion_sites(answer):
    sites = []
    for match in CONTRACTION.finditer(answer):
        key = match.group(1).lower().replace('\u2019', "'")
        following = (match.group(2) or '').strip().lower()
        if key in EXPANSIONS and following not in SUBJECT_PRONOUNS:
            sites.append((match.start(1), match.end(1), match.group(1)))
    return sites


def expanded(answer, sites, mask):
    result = answer
    for index in reversed(range(len(sites))):
        if mask >> index & 1:
            start, end, original = sites[index]
            full = EXPANSIONS[original.lower().replace('\u2019', "'")]
            if original[0].isupper() and full[0].islower():
                full = full[0].upper() + full[1:]
            result = result[:start] + full + result[end:]
    return result


def missing_expansions(answers):
    present = {normalized(answer) for answer in answers}
    missing = []
    for answer in answers:
        sites = expansion_sites(answer)
        for mask in range(1, 2 ** len(sites)):
            candidate = expanded(answer, sites, mask)
            if normalized(candidate) not in present:
                present.add(normalized(candidate))
                missing.append(candidate)
    return missing


def is_typed(exercise):
    return not (exercise.get('options') or exercise.get('tokens') or exercise.get('pairs') or
                exercise.get('openResponse') or exercise.get('dialogue') and not exercise.get('answers'))


def normalized(text):
    text = unicodedata.normalize('NFC', text)
    for apostrophe in '\u2018\u2019\u02bc\uff07':
        text = text.replace(apostrophe, "'")
    return re.sub(r'\s+', ' ', text.strip()).rstrip('.!?').rstrip().lower()


def text_problems(text, where):
    problems = []
    if text != text.strip():
        problems.append(f'Leading or trailing space in {where}')
    if re.search(r'[^\S\n]{2,}', text):
        problems.append(f'Double space in {where}')
    for repeated in re.finditer(r'\b([A-Za-z]+)[^\S\n]+\1\b', text, re.IGNORECASE):
        if repeated.group(1).lower() not in NUMBER_WORDS:
            problems.append(f'Repeated word "{repeated.group(1)}" in {where}')
    return problems


def exercise_problems(unit_id, exercise):
    where = exercise['id']
    problems = []
    for key, limit in LENGTH_LIMITS.items():
        if key == 'answers' and exercise.get('openResponse'):
            limit = OPEN_RESPONSE_ANSWER_LIMIT
        values = exercise.get(key)
        for value in values if isinstance(values, list) else [values] if values is not None else []:
            if isinstance(value, str) and len(value) > limit:
                problems.append(f'{key} longer than {limit} characters in {where}')
    for key in ('answers', 'options'):
        values = [normalized(value) for value in exercise.get(key, [])]
        if len(set(values)) != len(values):
            problems.append(f'Duplicate {key} in {where}')
    if is_typed(exercise):
        for alternative in missing_expansions(exercise['answers']):
            problems.append(f'Missing expanded alternative "{alternative}" in {where}')
    for path, text in strings(exercise, ()):
        problems.extend(text_problems(text, f'{where}.{".".join(path)}'))
    return problems


def unit_problems(unit):
    problems = []
    seen = {}
    for exercise in unit['exercises']:
        problems.extend(exercise_problems(unit['id'], exercise))
        key = (normalized(exercise['prompt']), normalized(exercise['context']), exercise.get('transcript', ''),
               exercise.get('dialogue', ''))
        if key in seen:
            problems.append(f'Duplicate prompt and context in {seen[key]} and {exercise["id"]}')
        seen.setdefault(key, exercise['id'])
    return problems


def english_text_problems(curriculum, missions, stories, lexicon=None, allowed=None):
    lexicon = load_lexicon() if lexicon is None else lexicon
    allowed = load_allowed_words() if allowed is None else allowed
    problems = []
    for unit in curriculum['units']:
        problems.extend(unit_problems(unit))
    documents = [('Curriculum', curriculum), ('MissionContent', missions), ('StoryContent', stories)]
    problems.extend(spelling_problems(documents, lexicon, allowed))
    return problems
