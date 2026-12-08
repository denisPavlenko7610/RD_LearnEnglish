import json
import re
import unicodedata
import xml.etree.ElementTree as ET
from collections import Counter
from pathlib import Path

from ContentThemes import THEMES, THEME_BY_UNIT
from LessonPlan import lesson_problems
from CoursePlan import CLUSTERS, LEXICAL_LESSONS, TEMPLATE_UNITS
from CourseDescriptors import DESCRIPTORS
from UnitTemplate import lexical_template_problems, template_problems
from ContentA2Listening import VOICES

ROOT = Path(__file__).resolve().parents[1]
STATUSES = ('draft', 'validated', 'reviewed', 'native', 'trialled')


def check_a2_recordings(units):
    content = ROOT / 'Assets/_Project/Content'
    audio = content / 'Audio/A2'
    cues = content / 'Resources/Listening/A2'
    ids = set()
    transcripts = set()
    for unit in units:
        recordings = [card for card in unit['exercises'] if 'recordingVoice' in card]
        assert len(recordings) == (2 if unit['level'] == 'A2' else 0), f'Invalid recording count: {unit["id"]}'
        for card in recordings:
            card_id = card['id']
            assert card['recordingVoice'] in VOICES
            assert card['speechText'].strip() and card['speechText'] not in transcripts
            assert not {'tokens', 'dialogue', 'vocabularyTerm', 'reviewContext'} & card.keys()
            assert card['speechText'] not in card['context'], f'Visible listening transcript: {card_id}'
            clip = audio / f'{card_id}.ogg'
            with clip.open('rb') as stream:
                assert stream.read(4) == b'OggS', f'Invalid Ogg file: {clip}'
            clip_meta = audio / f'{card_id}.ogg.meta'
            guid = next(line for line in clip_meta.read_text(encoding='utf-8').splitlines()
                        if line.startswith('guid: '))
            cue = cues / f'{card_id}.asset'
            assert f'_clip: {{fileID: 8300000, {guid}, type: 3}}' in cue.read_text(encoding='utf-8')
            assert cue.with_name(f'{cue.name}.meta').is_file()
            ids.add(card_id)
            transcripts.add(card['speechText'])
    assert {path.stem for path in audio.glob('*.ogg')} == {path.stem for path in cues.glob('*.asset')} == ids


INSTRUCTION_TAIL = re.compile(r'(Write|Напишите|Запишите|Выпишите)[^.]*\.$')


def tile_word(value):
    return re.sub(r"^[^\w']+|[^\w']+$", '', value.replace('’', "'")).lower()


def normalize(value):
    return re.sub(r'\s+', ' ', unicodedata.normalize('NFC', value).strip()).rstrip('.!?').rstrip().lower()


def check_pilot_baseline(units):
    baseline = json.loads((ROOT / 'Tools/PilotBaseline.json').read_text(encoding='utf-8'))
    by_id = {u['id']: u for u in units}
    cards = {c['id']: c for u in units for c in u['exercises']}
    for unit_id, expected in baseline['units'].items():
        assert unit_id in by_id, f'Pilot unit removed: {unit_id}'
        assert by_id[unit_id]['level'] == expected['level'], f'Pilot unit level changed: {unit_id}'
        present = {c['id'] for c in by_id[unit_id]['exercises']}
        missing = [e for e in expected['exercises'] if e not in present]
        assert not missing, f'Pilot exercises removed or moved from {unit_id}: {missing}'
    for key, field in (('assembly', 'tokens'), ('dialogue', 'dialogue'), ('review', 'reviewContext')):
        lost = [i for i in baseline[key] if field not in cards[i]]
        assert not lost, f'Pilot exercises lost {field}: {lost}'
    for card_id, (term, kind) in baseline['lexical'].items():
        card = cards[card_id]
        assert (card.get('vocabularyTerm'), card.get('vocabularyKind')) == (term, kind), \
            f'Pilot vocabulary target changed: {card_id}'


def normalize_text(value):
    return re.sub(r'[^a-z0-9]+', ' ', value.lower()).strip()


def check_placement(data, units):
    items = data.get('placement', [])
    assert len(items) == 24, 'Placement needs 24 items'
    exercise_ids = {c['id'] for u in units for c in u['exercises']}
    corpus = []
    for unit in units:
        for card in unit['exercises']:
            corpus.append(normalize_text(card['context'].replace('___', card['answers'][0])))
            corpus.extend(normalize_text(a) for a in card['answers'])
    seen = set()
    for level in ('A1', 'A2', 'B1', 'B2'):
        level_items = [i for i in items if i['level'] == level]
        assert len(level_items) == 6, f'Placement level {level} needs six items'
        for skill in ('vocabulary', 'grammar', 'reading'):
            assert sum(1 for i in level_items if i['skill'] == skill) == 2, f'{level} needs two {skill} items'
    for item in items:
        assert item['id'] not in seen and item['id'] not in exercise_ids, f'Duplicate placement ID: {item["id"]}'
        seen.add(item['id'])
        assert len(item['options']) == 4 and item['options'].count(item['answer']) == 1, item['id']
        assert len({normalize_text(o) for o in item['options']}) == 4, item['id']
        stimulus = item['text'].split('\n\n')[0] if item['skill'] == 'reading' else item['text'].replace('___',
                                                                                                         item['answer'])
        if item['skill'] != 'reading':
            assert item['text'].count('___') == 1, item['id']
        key = normalize_text(stimulus)
        assert not any(key in text for text in corpus), f'Placement item is not held out: {item["id"]}'
        for option in item['options']:
            assert option == option.strip() and option, item['id']


def validate():
    data = json.loads((ROOT / 'Assets/_Project/Content/Resources/Curriculum.json').read_text(encoding='utf-8'))
    units = data['units']
    cards = [c for u in units for c in u['exercises']]
    check_pilot_baseline(units)
    check_placement(data, units)
    check_a2_recordings(units)
    for unit_id in TEMPLATE_UNITS:
        problems = template_problems(next(u for u in units if u['id'] == unit_id))
        assert not problems, f'Unit template problems in {unit_id}: {problems}'
    for unit_id in LEXICAL_LESSONS:
        problems = lexical_template_problems(next(u for u in units if u['id'] == unit_id))
        assert not problems, f'Lexical lesson problems in {unit_id}: {problems}'
    assert all(u['track'] in ('words', 'phrasal') for u in units if 'track' in u)
    assembly = [c for c in cards if 'tokens' in c]
    for card in assembly:
        assert not card['options'] and 2 <= len(card['tokens']) <= 8
        assert normalize(' '.join(card['tokens'])) in {normalize(a) for a in card['answers']}
    dialogues = [c for c in cards if 'dialogue' in c]
    for card in dialogues:
        turns = len(card['dialogue'].split('\n\n'))
        assert turns >= (1 if card['options'] else 3), f'Short dialogue: {card["id"]}'
    assert len({u['id'] for u in units}) == len(units), 'Duplicate unit ID'
    for u in units:
        if 'canDo' in u:
            assert len(u['canDo']) == max(c['lesson'] for c in u['exercises']), f'Can-do count: {u["id"]}'
            assert all(s.strip() and len(s) <= 110 for s in u['canDo']), f'Can-do text: {u["id"]}'
    assert len({c['id'] for c in cards}) == len(cards), 'Duplicate exercise ID'
    vocabulary = [(u['level'], c) for u in units for c in u['exercises'] if 'vocabularyTerm' in c]
    assert all(kind in ('words', 'expressions', 'phrasal') for kind in (c['vocabularyKind'] for _, c in vocabulary))
    sense_ids = [c.get('senseId', '') for _, c in vocabulary]
    assert all(re.fullmatch(r'(words|expressions|phrasal)\.[a-z0-9]+(-[a-z0-9]+)*(\.[0-9]+)?', s) for s in sense_ids), \
        'Invalid sense ID'
    assert len(set(sense_ids)) == len(sense_ids), 'Duplicate sense ID'
    assert not any('senseId' in c for c in cards if 'vocabularyTerm' not in c), 'Sense ID without vocabulary term'
    for u in units:
        assert u.get('status') in STATUSES, f'Unknown unit status: {u["id"]}'
        assert u.get('cluster', '') == '' or u['cluster'] in {n for n, _ in CLUSTERS[u['level']]}, \
            f'Unknown cluster: {u["id"]}'
        assert u.get('theme') in {theme_id for theme_id, _ in THEMES} and u['theme'] == THEME_BY_UNIT[u['id']], \
            f'Missing or unknown theme: {u["id"]}'
        assert not lesson_problems(u), lesson_problems(u)
        for d in u.get('descriptors', []):
            assert d in DESCRIPTORS and DESCRIPTORS[d]['level'] == u['level'], f'Unknown descriptor {d}: {u["id"]}'
    for u in units:
        if 'modelPhrase' in u:
            assert 0 < len(u['modelPhrase'].strip()) <= 80
    for c in cards:
        if 'speechText' in c:
            assert c['speechText'].strip()
            if 'recordingVoice' not in c:
                assert len(c['speechText'].strip()) <= 80
            assert 'reviewContext' not in c
    assert len({(level, c['vocabularyTerm']) for level, c in vocabulary}) == len(vocabulary)
    for level, card in vocabulary:
        assert card['answers'][0] == card['vocabularyTerm']
        assert bool(card['options']) == (level == 'A1'), f'Lexical choices only at A1: {card["id"]}'
        assert level != 'A1' or len(card['options']) >= 3, f'Too few lexical options: {card["id"]}'
        assert card['options'][:1] in ([], [card['vocabularyTerm']])
        assert card['context'].count('___') == 1 and card['vocabularyMeaning']
    assert all(not c.get('pairs') for u in units if u['level'] != 'A1' for c in u['exercises']), 'Matching pairs are A1 only'
    for u in units:
        if u['level'] != 'A1':
            continue
        closing = max(c['lesson'] for c in u['exercises'])
        terms = {x['vocabularyTerm']: x['vocabularyMeaning'] for x in u['exercises'] if x.get('vocabularyTerm')}
        matching = [c for c in u['exercises'] if c.get('pairs')]
        assert len(matching) == 1, f'A1 unit needs one matching card: {u["id"]}'
        for c in matching:
            assert 3 <= len(c['pairs']) <= 4 and not c['options'] and not c.get('tokens') and c['stage'] == 'recognise'
            assert all(terms.get(p['left']) == p['right'] for p in c['pairs']), f'Pair outside the unit: {c["id"]}'
            assert c['pairs'][0]['left'] in c['answers'], f'Typed repeat must ask the first pair: {c["id"]}'
            assert len({p['left'] for p in c['pairs']}) == len(c['pairs']) == len({p['right'] for p in c['pairs']})
        for c in u['exercises']:
            if c.get('tokens'):
                assert 1 <= len(c.get('distractors', [])) <= 2, f'A1 assembly needs one or two distractor tiles: {c["id"]}'
                assert len(c['tokens']) + len(c['distractors']) <= 10, f'Too many tiles: {c["id"]}'
                answer_words = {tile_word(w) for a in c['answers'] for w in a.split()}
                assert all(tile_word(x) not in answer_words for x in c['distractors']),                     f'Distractor tile is part of an accepted answer: {c["id"]}'
        for c in u['exercises']:
            if c.get('vocabularyTerm') or c.get('tokens') or not c['prompt'].startswith('Прочитайте'):
                continue
            expected = not c.get('transfer') and c['lesson'] < closing
            assert bool(c['options']) == expected, f'A1 comprehension choices only before the closing lesson: {c["id"]}'
            if expected:
                assert not INSTRUCTION_TAIL.search(c['context']), f'Choice wording must suit typed recall too: {c["id"]}'
    reference = json.loads((ROOT / 'Assets/_Project/Content/Resources/VocabularyReference.json')
                           .read_text(encoding='utf-8'))['entries']
    assert len(reference) == 8693
    assert {r['level'] for r in reference} == {'A1', 'A2', 'B1', 'B2', 'C1'}
    assert len({(r['term'].lower(), r['pos']) for r in reference}) == len(reference)
    assert all(r['term'] and r['rank'] >= 0 for r in reference)
    for u in units:
        assert all(u.get(k, '').strip() for k in ('id', 'title', 'goal', 'rule'))
        assert '\n\n' in u['rule'], f'Missing examples: {u["id"]}'
        assert len(u['rule']) <= 750, f'Explanation too long: {u["id"]}'
        assert re.search('[А-Яа-я]', u['rule']), f'Missing Russian explanation: {u["id"]}'
        for c in u['exercises']:
            if 'reviewContext' in c:
                review = c['reviewContext']
                assert all(review.get(k, '').strip() for k in ('context', 'hint', 'explanation'))
                assert review['context'] != c['context'] and review['context'].count('___') == 1
            assert all(c.get(k, '').strip() for k in ('id', 'prompt', 'context', 'hint', 'explanation'))
            assert c['answers'] and all(a.strip() for a in c['answers'])
            assert all(normalize(a) for a in c['answers'])
            assert len({normalize(o) for o in c['options']}) == len(c['options'])
            if c['options']:
                assert 2 <= len(c['options']) <= 4
                assert sum(normalize(o) in {normalize(a) for a in c['answers']} for o in c['options']) == 1
    table = json.loads((ROOT / 'Assets/_Project/Localization/Resources/UIStrings.json').read_text(encoding='utf-8'))[
        'entries']
    strings = {e['key']: e['text'] for e in table}
    assert len(strings) == len(table), 'Duplicate localization key'
    assert all(v.strip() for v in strings.values())
    assert all('vocabularyPos_' + r['pos'] in strings for r in reference)
    for path in (ROOT / 'Assets/_Project/Runtime/UI').glob('*.uxml'):
        tree = ET.parse(path)
        names = [e.attrib['name'] for e in tree.iter() if 'name' in e.attrib]
        assert len(names) == len(set(names)), f'Duplicate UI name: {path}'
        assert not any('style' in e.attrib for e in tree.iter()), 'Inline styles are forbidden'
        ladder_rows = sum(1 for name in names if re.fullmatch(r'ladderRow\d\d', name))
        if ladder_rows:
            largest = max(Counter(u['theme'] for u in units).values())
            assert ladder_rows >= largest, f'Theme ladder has {ladder_rows} rows for a theme of {largest} units'
    for path in (ROOT / 'Assets/_Project').rglob('*'):
        if path.suffix != '.meta' and not (path.is_file() and path.name.endswith('.gen.csproj')):
            assert Path(str(path) + '.meta').exists(), f'Missing meta: {path}'
    guids = []
    for path in (ROOT / 'Assets/_Project').rglob('*.meta'):
        match = re.search(r'^guid: ([0-9a-f]{32})$', path.read_text(encoding='utf-8'), re.M)
        assert match, f'Missing GUID: {path}'
        assert Path(str(path)[:-5]).exists(), f'Orphan meta: {path}'
        guids.append(match.group(1))
    assert len(set(guids)) == len(guids), 'Duplicate project GUID'
    build_settings = (ROOT / 'ProjectSettings/EditorBuildSettings.asset').read_text(encoding='utf-8')
    for scene in re.findall(r'^\s+path: (.+)$', build_settings, re.M):
        assert (ROOT / scene).is_file(), f'Unknown build scene: {scene}'
    print(
        'PASS: content, original IDs, answers, concise Russian explanations, localization, UXML, project metadata and build scenes')
    print('Pilot only:', dict(Counter(u['level'] for u in units)), f'/ {len(cards)} exercises')


if __name__ == '__main__':
    validate()