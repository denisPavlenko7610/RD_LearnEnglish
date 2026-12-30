import copy
import hashlib
import json
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
UNITS = ROOT / 'Content/Units'
LOCALES = ROOT / 'Content/Locales'
CYRILLIC = re.compile('[А-Яа-яЁё]')
UNIT_FIELDS = ('title', 'goal', 'rule', 'pattern', 'mistake', 'wrong', 'canDo')
EXERCISE_FIELDS = ('prompt', 'context', 'hint', 'explanation', 'vocabularyMeaning')
REVIEW_FIELDS = ('context', 'hint', 'explanation')
MARKS = ('translate', 'rewrite', 'russian-only')
RUSSIAN_DEPENDENT = re.compile(r'[Рр]усск|по-русски|\[[^\]\n]*[а-яё][^\]\n]*\]')


def slots(record, fields):
    for field in fields:
        value = record.get(field)
        if isinstance(value, list):
            yield from ((f'{field}.{index}', value, index) for index in range(len(value)))
        elif value is not None:
            yield field, record, field


def unit_slots(unit):
    return list(slots(unit, UNIT_FIELDS))


def exercise_slots(exercise):
    found = list(slots(exercise, EXERCISE_FIELDS))
    found += [(f'pairs.{index}', pair, 'right') for index, pair in enumerate(exercise.get('pairs') or [])]
    found += [(f'reviewContext.{key}', owner, name)
              for key, owner, name in slots(exercise.get('reviewContext') or {}, REVIEW_FIELDS)]
    return found


def source_texts(found):
    return {key: owner[name] for key, owner, name in found if CYRILLIC.search(owner[name])}


def source_hash(texts):
    return hashlib.sha256(json.dumps(texts, ensure_ascii=False, sort_keys=True).encode('utf-8')).hexdigest()[:12]


def entry_problems(place, found, entry):
    if not isinstance(entry, dict):
        return [f'{place} translation entry must be an object']
    expected = source_texts(found)
    texts = entry.get('texts', {})
    versions = entry.get('_sources', {})
    if not isinstance(texts, dict) or not isinstance(versions, dict):
        return [f'{place} texts and _sources must be objects']
    problems = [f'{place} misses {key}' for key in expected if key not in texts]
    problems += [f'{place} translates an unknown or English-only field {key}' for key in texts if key not in expected]
    if entry.get('source') != source_hash(expected):
        problems.append(f'{place} has an outdated source; expected {source_hash(expected)}')
    for key in expected.keys() & texts.keys():
        if not isinstance(texts[key], str) or not texts[key].strip():
            problems.append(f'{place}.{key} must be a nonempty translation string')
            continue
        if key in versions and versions[key] != source_hash({key: expected[key]}):
            problems.append(f'{place}.{key} has an outdated source')
        if CYRILLIC.search(texts[key]):
            problems.append(f'{place}.{key} still contains Cyrillic')
        for mark in ('___', '\n'):
            if texts[key].count(mark) != expected[key].count(mark):
                problems.append(f'{place}.{key} changes the number of {mark!r}')
    return problems


def overlay_problems(unit, overlay, language):
    place = f'{language}/{unit["id"]}'
    if not isinstance(overlay, dict) or overlay.get('id') != unit['id'] or overlay.get('language') != language:
        return [f'{place} has a wrong id or language']
    problems = entry_problems(place, unit_slots(unit), overlay.get('unit', {}))
    exercises = {exercise['id']: exercise for exercise in unit['exercises']}
    entries = overlay.get('exercises', {})
    if not isinstance(entries, dict):
        return problems + [f'{place}.exercises must be an object']
    problems += [f'{place} translates an unknown exercise {key}' for key in entries if key not in exercises]
    for key, exercise in exercises.items():
        problems += entry_problems(f'{language}/{key}', exercise_slots(exercise), entries.get(key, {}))
    return problems


def merge(unit, overlay):
    merged = copy.deepcopy(unit)
    for found, entry in [(unit_slots(merged), overlay['unit'])] + [
        (exercise_slots(exercise), overlay['exercises'][exercise['id']]) for exercise in merged['exercises']
    ]:
        for key, owner, name in found:
            owner[name] = entry['texts'].get(key, owner[name])
    return merged


def strings(value):
    if isinstance(value, str):
        yield value
    elif isinstance(value, dict):
        for item in value.values():
            yield from strings(item)
    elif isinstance(value, list):
        for item in value:
            yield from strings(item)


def mark_problem(place, record):
    texts = list(strings({key: value for key, value in record.items() if key not in ('exercises', 'localization')}))
    mark = record.get('localization')
    if not any(CYRILLIC.search(text) for text in texts):
        return f'{place} has a localization mark but no Russian text' if mark else None
    if mark not in MARKS:
        return f'{place} needs a localization mark: {", ".join(MARKS)}'
    if mark == 'translate' and any(RUSSIAN_DEPENDENT.search(text) for text in texts):
        return f'{place} depends on Russian and cannot be marked translate'
    return None


def mark_problems(unit):
    return [problem for record in [unit, *unit['exercises']] if (problem := mark_problem(record['id'], record))]


def locale_problems():
    problems = []
    for path in sorted(LOCALES.glob('*/Units/*.json')):
        language = path.parents[1].name
        source = UNITS / path.name
        if not source.is_file():
            problems.append(f'{language}/{path.stem} has no source unit')
            continue
        unit = json.loads(source.read_text(encoding='utf-8'))
        problems += overlay_problems(unit, json.loads(path.read_text(encoding='utf-8')), language)
    return problems


if __name__ == '__main__':
    found_problems = locale_problems()
    for problem in found_problems:
        print(f'FAIL: {problem}', file=sys.stderr)
    if not found_problems:
        print(f'PASS: {len(list(LOCALES.glob("*/Units/*.json")))} translated unit file(s).')
    sys.exit(bool(found_problems))
