import json
import re
import sys
import unicodedata
import xml.etree.ElementTree as ET
from collections import Counter
from pathlib import Path

from ContentLocales import locale_problems, mark_problems
from ContentThemes import THEMES, THEME_BY_UNIT
from LessonPlan import lesson_problems
from CoursePlan import CLUSTERS, LEXICAL_LESSONS, TEMPLATE_UNITS
from CourseDescriptors import DESCRIPTORS
from EnglishTextCheck import english_text_problems
from TopicPlots import PLOTS, plot_problems
from UnitTemplate import lexical_template_problems, template_problems
ROOT = Path(__file__).resolve().parents[1]
STATUSES = ('draft', 'validated', 'reviewed', 'native', 'trialled')
AUDIO_FIELDS = {'audioId', 'audioResource', 'speechText', 'recordingVoice'}


def parse_json(text, source):
    try:
        return json.loads(text)
    except json.JSONDecodeError as exception:
        raise ValueError(
            f'Invalid JSON in {source}: {exception.msg} at line {exception.lineno}, column {exception.colno}'
        ) from exception


def read_json(path):
    return parse_json(path.read_text(encoding='utf-8'), path)


def assert_text_only(value, source):
    if isinstance(value, dict):
        assert not AUDIO_FIELDS.intersection(value), f'{source} contains audio metadata'
        for item in value.values():
            assert_text_only(item, source)
    elif isinstance(value, list):
        for item in value:
            assert_text_only(item, source)


def validate_content_pack(manifest, available_resources):
    assert type(manifest.get('schemaVersion')) is int and manifest['schemaVersion'] == 3, \
        'Unsupported content pack manifest schemaVersion'
    assert 'audioResource' not in manifest, 'Content pack must not reference bundled audio.'
    pack_id = manifest.get('packId', '')
    assert isinstance(pack_id, str) and re.fullmatch(r'[a-z0-9](?:[a-z0-9._-]*[a-z0-9])?', pack_id), \
        'Invalid content pack ID'
    assert type(manifest.get('packVersion')) is int and manifest['packVersion'] > 0, \
        f'Invalid content pack version: {pack_id}'
    locale = manifest.get('locale')
    assert isinstance(locale, str) and locale.strip() and locale.strip() == locale, f'Invalid pack locale: {pack_id}'

    resource_names = [
        manifest.get('unitsResource', ''),
        manifest.get('skillsResource', ''),
        manifest.get('missionsResource', ''),
        manifest.get('storiesResource', ''),
        manifest.get('skillMappingResource', ''),
        manifest.get('vocabularyResource', '')
    ]
    variant_resources = manifest.get('variantResources')
    assert isinstance(variant_resources, list) and variant_resources and all(
        isinstance(resource, str) for resource in variant_resources
    ), f'Missing or invalid variant resources: {pack_id}'
    assert len(set(variant_resources)) == len(variant_resources), f'Duplicate variant resource: {pack_id}'
    assert manifest['storiesResource'] not in variant_resources, f'Story resource cannot be a variant source: {pack_id}'
    assert manifest['unitsResource'] in variant_resources and manifest['missionsResource'] in variant_resources, \
        f'Variant sources do not cover units and mission transfers: {pack_id}'
    resource_names.extend(variant_resources)

    for resource_name in resource_names:
        assert isinstance(resource_name, str) and resource_name.strip() == resource_name and resource_name, \
            f'Invalid resource path in content pack {pack_id}'
        path = Path(resource_name)
        assert not path.is_absolute() and '\\' not in resource_name and ':' not in resource_name and \
            all(part not in ('', '.', '..') for part in resource_name.split('/')), \
            f'Unsafe resource path in content pack {pack_id}: {resource_name}'
        assert not resource_name.lower().endswith('.json'), \
            f'Resources path must omit the file extension in content pack {pack_id}: {resource_name}'
        assert resource_name in available_resources, f'Missing resource in content pack {pack_id}: {resource_name}'


def check_content_pack(project_root=ROOT):
    resources = project_root / 'Assets/_Project/Content/Resources'
    manifest_path = resources / 'ContentPackManifest.json'
    manifest = read_json(manifest_path)
    available_resources = {
        path.relative_to(resources).with_suffix('').as_posix() for path in resources.rglob('*.json')
    }
    validate_content_pack(manifest, available_resources)
    return manifest


def validate_visible_answers(cards):
    for card in cards:
        shown = card.get('transcript', '')
        if card.get('options') and shown:
            assert normalize_text(shown) not in [normalize_text(a) for a in card['answers']], \
                f'Card shows its own answer: {card["id"]}'


VARIED_LEVELS = ('A2', 'B1', 'B2')
MAX_SAME_PROMPT_RUN = 3
CHOICE_LETTER_CUE = re.compile(r'(?:Начните с|Используйте) [A-Za-z]')
DOUBLED_PUNCTUATION = re.compile(r'[?!]\.(?=\)|\s|$)')


def validate_choice_cues(cards):
    for card in cards:
        assert not (card.get('vocabularyTerm') and card['options'] and CHOICE_LETTER_CUE.search(card['context'])), \
            f'Vocabulary choice gives the answer away: {card["id"]}'


def validate_arranged_dialogues(cards):
    for card in cards:
        if 'arrange' not in card:
            continue
        assert card['arrange'] is True, f'Arrange must be true or absent: {card["id"]}'
        assert not any(card.get(key) for key in ('tokens', 'pairs', 'transcript', 'faulty', 'openResponse')), \
            f'Arranged dialogue mixes formats: {card["id"]}'
        lines = [line.strip() for line in card.get('dialogue', '').split('\n') if line.strip()]
        assert 3 <= len(lines) <= 5 and len(set(lines)) == len(lines), \
            f'Arranged dialogue needs three to five different lines: {card["id"]}'


def validate_gapped_texts(cards):
    for card in cards:
        if 'gaps' not in card and 'gapDistractors' not in card:
            continue
        gaps, extra = card.get('gaps', []), card.get('gapDistractors', [])
        assert not any(card.get(key) for key in ('tokens', 'pairs', 'dialogue', 'faulty', 'arrange', 'openResponse')), \
            f'Text with gaps mixes formats: {card["id"]}'
        bank = gaps + extra
        assert 3 <= len(gaps) <= 5 and len(extra) <= 2 and len(set(bank)) == len(bank) and \
            all(re.fullmatch(r"[a-z]+(?:['’-][a-z]+)*", word) for word in bank), \
            f'Text with gaps needs three to five different lower-case words and at most two extra: {card["id"]}'
        position = 0
        for word in gaps:
            found = list(re.finditer(rf"(?<![\w'’-]){re.escape(word)}(?![\w'’-])", card.get('transcript', ''), re.I))
            assert len(found) == 1 and found[0].group() == word and found[0].start() >= position, \
                f'Gap must occur once, in lower case and in text order: {card["id"]} {word}'
            position = found[0].end()


def validate_faulty_sentences(cards):
    for card in cards:
        if 'faulty' not in card:
            continue
        assert not any(card.get(key) for key in ('options', 'tokens', 'pairs', 'transcript', 'dialogue', 'openResponse')), \
            f'Find the mistake must be a plain sentence card: {card["id"]}'
        words, corrected = card['faulty'].split(), card['answers'][0].split()
        assert 2 <= len(words) <= 12 and len(words) == len(corrected) and \
            sum(tile_word(a) != tile_word(b) for a, b in zip(words, corrected)) == 1, \
            f'Find the mistake needs exactly one replaced word: {card["id"]}'


def validate_doubled_punctuation(cards):
    for card in cards:
        review = card.get('reviewContext') or {}
        texts = [card.get(key, '') for key in ('context', 'hint', 'explanation', 'dialogue')] + list(review.values())
        assert not any(DOUBLED_PUNCTUATION.search(text or '') for text in texts), f'Doubled punctuation: {card["id"]}'


def validate_format_variety(units):
    for unit in units:
        if unit['level'] not in VARIED_LEVELS:
            continue
        run = 0
        previous = None
        for card in unit['exercises']:
            run = run + 1 if card['prompt'] == previous else 1
            previous = card['prompt']
            assert run <= MAX_SAME_PROMPT_RUN, f'Too many cards with one prompt in a row: {card["id"]}'


def validate_topic_plots(units):
    by_id = {unit['id']: unit for unit in units}
    for unit_id, question in PLOTS.items():
        assert unit_id in by_id and question.endswith('?'), f'Plot needs a known unit and a question: {unit_id}'
        problems = plot_problems(by_id[unit_id])
        assert not problems, '\n'.join(problems)


def validate_can_do_attainable(units):
    for unit in units:
        for index, statement in enumerate(unit.get('canDo') or [], 1):
            cards = [c for c in unit['exercises'] if c.get('lesson') == index]
            assert not statement or any(not c.get('pairs') and not c.get('openResponse') for c in cards), \
                f'Can-do cannot be confirmed by typed recall: {unit["id"]} lesson {index}'


def validate_ui_names(root, source):
    names = [element.attrib['name'] for element in root.iter() if 'name' in element.attrib]
    assert len(names) == len(set(names)), f'Duplicate UI name: {source}'
    return names


def validate_localization_keys(strings, source_texts, generated_keys=()):
    references = {}
    lookup_pattern = re.compile(
        r'\bT\s*\(\s*"([^"]+)"(?=\s*(?:,|\)))|'
        r'\b_strings\??\.Get\s*\(\s*"([^"]+)"(?=\s*(?:,|\)))'
    )
    array_pattern = re.compile(
        r'foreach\s*\(\s*[A-Za-z_]\w*\s+(?P<name>[A-Za-z_]\w*)\s+in\s+new\[\]\s*\{(?P<items>[^}]*)\}',
        re.S
    )
    assignment_pattern = re.compile(r'\b(?:string\s+)?(?P<name>[A-Za-z_]\w*)\s*=\s*(?P<value>[^;]+);', re.S)

    def add_reference(key, source):
        references.setdefault(key, set()).add(source)

    for source_name, source_text in source_texts.items():
        for match in lookup_pattern.finditer(source_text):
            add_reference(match.group(1) or match.group(2), source_name)

        for match in array_pattern.finditer(source_text):
            name = re.escape(match.group('name'))
            tail = source_text[match.end():match.end() + 256]
            if not re.search(
                r'\bT\s*\(\s*' + name + r'(?:\.ToString\s*\(\s*\))?\s*\)',
                tail
            ):
                continue

            for key in re.findall(r'"([^"]+)"', match.group('items')):
                add_reference(key, source_name)
            for key in re.findall(r'\bUi\.([A-Za-z_]\w*)', match.group('items')):
                add_reference(key, source_name)

        for match in assignment_pattern.finditer(source_text):
            name = re.escape(match.group('name'))
            if not re.search(r'\bT\s*\(\s*' + name + r'\s*\)', source_text):
                continue

            for key in re.findall(r'"([^"]+)"', match.group('value')):
                add_reference(key, source_name)

    for key in generated_keys:
        add_reference(key, '<generated localization key>')

    missing = {
        key: sorted(sources)
        for key, sources in references.items()
        if key not in strings
    }
    assert not missing, f'Missing localization keys: {missing}'


def check_localization(project_root=ROOT):
    localization_path = project_root / 'Assets/_Project/Localization/Resources/UIStrings.json'
    document = read_json(localization_path)
    entries = document.get('entries') if isinstance(document, dict) else None
    assert isinstance(entries, list) and entries, 'Localization resource requires an entries array'
    assert all(
        isinstance(entry, dict) and isinstance(entry.get('key'), str) and entry['key'].strip() == entry['key'] and
        entry['key'] and isinstance(entry.get('text'), str) and entry['text'].strip()
        for entry in entries
    ), 'Localization resource contains a null or invalid entry'

    strings = {entry['key']: entry['text'] for entry in entries}
    assert len(strings) == len(entries), 'Duplicate localization key'
    runtime_root = project_root / 'Assets/_Project/Runtime'
    sources = {
        path.relative_to(project_root).as_posix(): path.read_text(encoding='utf-8')
        for path in runtime_root.rglob('*.cs')
    }
    generated_keys = {'subject_' + theme for theme in THEME_BY_UNIT.values()}
    settings_source = sources.get('Assets/_Project/Runtime/Core/Profiles/AppSettings.cs', '')
    for class_name in ('StudyFocus', 'AppThemes'):
        class_match = re.search(
            r'public static class ' + class_name + r'\s*\{(?P<body>.*?)\n\t\}',
            settings_source,
            re.S
        )
        if class_match is None:
            continue

        body = class_match.group('body')
        constants = dict(re.findall(r'public const string\s+(\w+)\s*=\s*"([^"]+)"', body))
        array_match = re.search(r'public static string\[\]\s+All\s*=>\s*new\[\]\s*\{([^}]+)\}', body, re.S)
        if array_match is None:
            continue

        values = [constants[name.strip()] for name in array_match.group(1).split(',') if name.strip() in constants]
        if class_name == 'StudyFocus':
            generated_keys.update('focus' + value[0].upper() + value[1:] for value in values)
        else:
            view_source = sources.get('Assets/_Project/Runtime/UI/Views/EverydayView.cs', '')
            prefix_match = re.search(r'private const string ThemeCardPrefix\s*=\s*"([^"]+)"', view_source)
            if prefix_match is not None:
                generated_keys.update(
                    prefix_match.group(1) + value[0].upper() + value[1:] + suffix
                    for value in values
                    for suffix in ('Name', 'Note')
                )

    view_source = sources.get('Assets/_Project/Runtime/UI/Views/EverydayView.cs', '')
    navigation_match = re.search(r'string\[\]\s+targets\s*=\s*\{([^}]+)\}', view_source)
    navigation_constants = dict(re.findall(r'private const string\s+(\w+)\s*=\s*"([^"]+)"', view_source))
    if navigation_match is not None:
        generated_keys.update(
            navigation_constants[name]
            for name in re.findall(r'\b[A-Za-z_]\w*\b', navigation_match.group(1))
            if name in navigation_constants
        )
    generated_keys.update(f'talkTopic_{theme}_{index}' for theme, _ in THEMES for index in range(2))
    validate_localization_keys(strings, sources, generated_keys)
    if problems := translated_string_problems(strings, *read_translated_strings(project_root)):
        raise AssertionError('Translated interface strings: ' + '; '.join(problems[:10]))
    return strings


def read_translated_strings(project_root):
    provider = project_root / 'Assets/_Project/Runtime/Infrastructure/Localization/JsonLocalizationProvider.cs'
    declared = re.search(r'Languages \{ get; \} = Array\.AsReadOnly\(new\[\] \{([^}]*)\}',
                         provider.read_text(encoding='utf-8'))
    assert declared, 'JsonLocalizationProvider must declare its language list'
    enabled = set(re.findall(r'"([^"]+)"', declared[1]))
    tables = {}
    for path in (project_root / 'Assets/_Project/Localization/Resources').glob('UIStrings.*.json'):
        tables[path.name.split('.')[1]] = read_json(path).get('entries') or []
    return tables, enabled


def placeholders(text):
    return set(re.findall(r'\{(\d+)', text))


def translated_string_problems(source, tables, enabled):
    problems = [f'{language} is offered but has no table' for language in sorted(enabled - {'ru'} - tables.keys())]
    for language, entries in sorted(tables.items()):
        strings = {entry.get('key'): str(entry.get('text', '')) for entry in entries}
        if len(strings) != len(entries):
            problems.append(f'{language} has duplicate keys')
        problems += [f'{language} has an unknown key {key}' for key in strings if key not in source]
        problems += [f'{language} misses {key}' for key in source
                     if key not in strings and (language in enabled or not key.startswith('talk'))]
        for key in strings.keys() & source.keys():
            if not strings[key].strip():
                problems.append(f'{language} has an empty {key}')
            elif placeholders(strings[key]) != placeholders(source[key]):
                problems.append(f'{language} changes the placeholders of {key}')
    return problems




INSTRUCTION_TAIL = re.compile(r'(Write|Напишите|Запишите|Выпишите)[^.]*\.$')


def tile_word(value):
    return re.sub(r"^[^\w']+|[^\w']+$", '', value.replace('’', "'")).lower()


def normalize(value):
    return re.sub(r'\s+', ' ', unicodedata.normalize('NFC', value).strip()).rstrip('.!?').rstrip().lower()


def check_pilot_baseline(units):
    baseline = read_json(ROOT / 'Tools/PilotBaseline.json')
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

    probes = data.get('placementProbes', [])
    occupied_ids = exercise_ids | {item['id'] for item in items}
    validate_placement_probes(probes, occupied_ids)


def validate_placement_probes(probes, occupied_ids):
    assert isinstance(probes, list), 'Placement probes must be an array'
    seen = set(occupied_ids)
    writing_counts = Counter()
    levels = ('A1', 'A2', 'B1', 'B2')

    for probe in probes:
        assert isinstance(probe, dict), 'Invalid placement probe'
        probe_id = probe.get('id', '')
        level = probe.get('level', '')
        skill = probe.get('skill', '')
        prompt = probe.get('prompt', '')
        assert isinstance(probe_id, str) and re.fullmatch(r'[a-z0-9][a-z0-9._-]*', probe_id), \
            'Invalid placement probe ID'
        assert probe_id not in seen, f'Duplicate placement probe ID: {probe_id}'
        seen.add(probe_id)
        assert level in levels, f'Invalid placement probe level: {probe_id}'
        assert isinstance(prompt, str) and prompt.strip() == prompt and prompt, \
            f'Missing placement probe prompt: {probe_id}'

        assert skill == 'writing', f'Unknown placement probe skill: {probe_id}'
        samples = probe.get('samples')
        assert isinstance(samples, list) and samples and all(
            isinstance(sample, str) and sample.strip() == sample and sample for sample in samples
        ), f'Writing probe needs authored samples: {probe_id}'
        assert len({normalize(sample) for sample in samples}) == len(samples), \
            f'Duplicate writing probe sample: {probe_id}'
        assert not {'audioId', 'options', 'answer'}.intersection(probe), \
            f'Writing probe has non-writing fields: {probe_id}'
        writing_counts[level] += 1

    for level in levels:
        assert writing_counts[level] == 1, f'{level} needs one writing probe'


def check_mission_content(project_root=ROOT):
    resources = project_root / 'Assets/_Project/Content/Resources'
    missions = read_json(resources / 'MissionContent.json')
    skills = read_json(resources / 'SkillCatalog.json')['skills']
    validate_mission_content(missions, skills)
    return missions


def validate_story_content(content):
    assert_text_only(content, 'Story content')
    assert isinstance(content, dict) and isinstance(content.get('stories'), list), 'Story content requires a stories array'
    stories = content['stories']
    story_ids = set()
    for story in stories:
        assert isinstance(story, dict), 'Story definition must be an object'
        story_id = story.get('id', '')
        assert isinstance(story_id, str) and re.fullmatch(r'[a-z0-9](?:[a-z0-9._-]*[a-z0-9])?', story_id), \
            f'Invalid story ID: {story_id}'
        assert story_id not in story_ids, f'Duplicate story ID: {story_id}'
        story_ids.add(story_id)
        assert story.get('contentVersion') == 'story-v1', f'Unsupported story version: {story_id}'
        assert isinstance(story.get('title'), str) and story['title'].strip() == story['title'] and story['title'], story_id
        assert story.get('level') in {'A1', 'A2', 'B1', 'B2', 'C1'}, f'Invalid story level: {story_id}'
        assert story.get('status') in STATUSES, f'Invalid story status: {story_id}'
        episodes = story.get('episodes')
        assert isinstance(episodes, list) and 4 <= len(episodes) <= 6, f'Story must have 4–6 episodes: {story_id}'
        episode_ids = set()
        for episode in episodes:
            assert isinstance(episode, dict), f'Story episode must be an object: {story_id}'
            assert not {'answerKey', 'correctChoiceId', 'correctOptionId'}.intersection(episode), \
                f'Story episode must not be graded: {story_id}'
            episode_id = episode.get('id', '')
            assert isinstance(episode_id, str) and re.fullmatch(r'[a-z0-9](?:[a-z0-9._-]*[a-z0-9])?', episode_id), \
                f'Invalid story episode ID: {story_id}/{episode_id}'
            assert episode_id not in episode_ids, f'Duplicate story episode ID: {story_id}/{episode_id}'
            episode_ids.add(episode_id)
            assert isinstance(episode.get('text'), str) and episode['text'].strip() == episode['text'] and episode['text'], \
                f'Missing or malformed story text: {story_id}/{episode_id}'

            glosses = episode.get('glosses', [])
            assert isinstance(glosses, list) and len(glosses) <= 8, f'Invalid story glossary: {story_id}/{episode_id}'
            terms = set()
            for gloss in glosses:
                assert isinstance(gloss, dict), f'Invalid story gloss: {story_id}/{episode_id}'
                term, meaning = gloss.get('term'), gloss.get('meaning')
                assert isinstance(term, str) and term.strip() == term and term and \
                    isinstance(meaning, str) and meaning.strip() == meaning and meaning, \
                    f'Invalid story gloss: {story_id}/{episode_id}'
                assert term.casefold() not in terms, f'Duplicate story gloss: {story_id}/{episode_id}/{term}'
                terms.add(term.casefold())

            choices = episode.get('choices', [])
            assert isinstance(choices, list) and len(choices) <= 3, f'Invalid story choices: {story_id}/{episode_id}'
            choice_ids = set()
            for choice in choices:
                assert isinstance(choice, dict), f'Invalid story choice: {story_id}/{episode_id}'
                choice_id, text = choice.get('id'), choice.get('text')
                assert isinstance(choice_id, str) and re.fullmatch(r'[a-z0-9](?:[a-z0-9._-]*[a-z0-9])?', choice_id), \
                    f'Invalid story choice ID: {story_id}/{episode_id}'
                assert choice_id not in choice_ids and isinstance(text, str) and text.strip() == text and text, \
                    f'Invalid or duplicate story choice: {story_id}/{episode_id}/{choice_id}'
                assert not {'answer', 'answerKey', 'correct', 'isCorrect', 'score'}.intersection(choice), \
                    f'Story choice must not be graded: {story_id}/{episode_id}/{choice_id}'
                choice_ids.add(choice_id)


def listening_content_paths(value, path='$'):
    if isinstance(value, dict):
        for key, child in value.items():
            if key in ('mode', 'channel') and child == 'Listening':
                yield f'{path}.{key}'
            yield from listening_content_paths(child, f'{path}.{key}')
    elif isinstance(value, list):
        for index, child in enumerate(value):
            yield from listening_content_paths(child, f'{path}[{index}]')


STORY_WORD_TARGETS = {'A1': (60, 120), 'A2': (100, 180), 'B1': (100, 200), 'B2': (150, 260), 'C1': (180, 320)}


def story_catalog_problems(stories):
    problems = []
    for story in stories:
        low, high = STORY_WORD_TARGETS[story['level']]
        words = sum(len(episode['text'].split()) for episode in story['episodes'])
        if not low <= words <= high:
            problems.append(f'{story["id"]} has {words} words; {story["level"]} stories need {low}-{high}')
    for level in STORY_WORD_TARGETS:
        published = [story for story in stories if story['level'] == level and story['status'] != 'draft']
        if len(published) < 2:
            problems.append(f'{level} needs at least two non-draft stories')
    return problems


ADVENTURE_SPEAKERS = {'Fox', 'Radio', 'Recording', 'Nora', 'Jun', 'Sam', 'Aravind'}
ADVENTURE_COVERS = {'daylight', 'dusk', 'ember', 'forest', 'lavender', 'meadow', 'midnight', 'ocean', 'sky', 'sunrise'}
MAXIMUM_ADVENTURE_SEASONS = 10
ADVENTURE_KINDS = {'choose', 'listen', 'build', 'type'}


def adventure_problems(content, unit_ids):
    problems = []
    if len(content['seasons']) > MAXIMUM_ADVENTURE_SEASONS:
        problems.append(f'The shelf shows at most {MAXIMUM_ADVENTURE_SEASONS} seasons')
    for cover, count in Counter(season.get('cover') for season in content['seasons']).items():
        if cover not in ADVENTURE_COVERS:
            problems.append(f'Unknown season cover: {cover}')
        elif count > 1:
            problems.append(f'Season cover is used twice: {cover}')
    for season in content['seasons']:
        if season.get('lead') not in ADVENTURE_SPEAKERS - {'Fox', 'Radio', 'Recording'}:
            problems.append(f'{season["id"]} needs a character as its lead')
        if len(season['episodes']) != 6:
            problems.append(f'{season["id"]} needs six episodes')
        for episode in season['episodes']:
            place = f'{season["id"]}/{episode["id"]}'
            nodes = {node['id']: node for node in episode['nodes']}
            tasks = [node['task'] for node in episode['nodes'] if node.get('task')]
            if episode['practiceUnitId'] not in unit_ids:
                problems.append(f'{place} links to an unknown topic')
            if not 8 <= len(tasks) <= 12:
                problems.append(f'{place} has {len(tasks)} tasks; an episode needs 8-12')
            if {task['kind'] for task in tasks} != ADVENTURE_KINDS:
                problems.append(f'{place} must use all four task formats')
            if not any(node.get('choices') for node in episode['nodes']):
                problems.append(f'{place} has no plot choice')
            for node in episode['nodes']:
                targets = [choice['next'] for choice in node.get('choices', [])] or ([node['next']] if node['next'] else [])
                if node['speaker'] not in ADVENTURE_SPEAKERS:
                    problems.append(f'{place}/{node["id"]} has an unknown speaker')
                if any(target not in nodes for target in targets):
                    problems.append(f'{place}/{node["id"]} leads nowhere')
                if len(node['text']) > 160:
                    problems.append(f'{place}/{node["id"]} is longer than 160 characters')
            lengths = {}
            for node in reversed(episode['nodes']):
                following = [choice['next'] for choice in node.get('choices', [])] or ([node['next']] if node['next'] else [])
                lengths[node['id']] = {count + bool(node.get('task')) for target in following for count in lengths.get(target, {0})} \
                    or {int(bool(node.get('task')))}
            if len(lengths[episode['startNodeId']]) != 1:
                problems.append(f'{place} gives a different number of tasks on different paths')
    return problems


def check_adventure_content(unit_ids, project_root=ROOT):
    content = read_json(project_root / 'Assets/_Project/Content/Resources/AdventureContent.json')
    assert_text_only(content, 'Adventure content')
    problems = adventure_problems(content, unit_ids)
    assert not problems, 'Adventure problems:\n' + '\n'.join(problems)
    return sum(len(season['episodes']) for season in content['seasons'])


def check_story_content(project_root=ROOT):
    resources = project_root / 'Assets/_Project/Content/Resources'
    pack = read_json(resources / 'ContentPackManifest.json')
    content = read_json(resources / (pack['storiesResource'] + '.json'))
    validate_story_content(content)
    problems = story_catalog_problems(content['stories'])
    assert not problems, 'Story catalogue problems:\n' + '\n'.join(problems)
    return len(content['stories'])


def validate_mission_content(missions, skills):
    assert_text_only(missions, 'Mission content')
    skills_by_id = {skill['id']: skill for skill in skills}
    assert len(skills_by_id) == len(skills), 'Duplicate skill ID'
    entries = missions['entries']
    transfer_lessons = missions['transferLessons']
    assert entries and transfer_lessons, 'Mission content requires separate transfer lessons'
    assert len({entry['mission']['id'] for entry in entries}) == len(entries), 'Duplicate mission ID'
    variants = {}
    lesson_ids = set()
    for lesson in transfer_lessons:
        assert lesson['id'] not in lesson_ids and not lesson['isLegacy'], f'Invalid transfer lesson: {lesson["id"]}'
        lesson_ids.add(lesson['id'])
        assert lesson['skillIds'] and lesson['variants'], f'Empty transfer lesson: {lesson["id"]}'
        for variant in lesson['variants']:
            assert variant['id'] not in variants, f'Duplicate transfer variant ID: {variant["id"]}'
            variants[variant['id']] = (lesson, variant)

    for entry in entries:
        mission = entry['mission']
        assert entry.get('status') in STATUSES, f'Unknown mission status: {mission.get("id", "<missing>")}'
        assert mission['contentVersion'] == 'mission-graph-v1', f'Unsupported mission version: {mission["id"]}'
        assert all(mission.get(key, '').strip() for key in ('id', 'goal', 'role', 'introduction', 'contextId'))
        assert re.fullmatch(r'[a-z0-9][a-z0-9._-]*', mission['contextId']), mission['id']
        assert mission['estimatedSeconds'] > 0, mission['id']
        assert 1 <= len(mission['primarySkillIds']) <= 2, mission['id']
        assert all(skill_id in skills_by_id for skill_id in mission['primarySkillIds']), mission['id']
        nodes = mission['nodes']
        node_ids = [node['id'] for node in nodes]
        assert 3 <= len(nodes) <= 6 and len(set(node_ids)) == len(node_ids), mission['id']
        assert mission['startNodeId'] in node_ids and mission['finalNodeId'] in node_ids, mission['id']
        nodes_by_id = {node['id']: node for node in nodes}
        edges = {node_id: [] for node_id in node_ids}
        for node in nodes:
            assert node.get('npcLine', '').strip(), f'Missing NPC line: {mission["id"]}/{node["id"]}'
            if node['id'] == mission['finalNodeId']:
                assert not node.get('learnerPrompt') and not node.get('hint')
                assert not node.get('fallbackNodeId') and not node.get('transitions')
                continue

            transitions = node.get('transitions', [])
            assert node.get('learnerPrompt', '').strip() and node.get('hint', '').strip()
            assert 1 <= len(transitions) <= 3, f'Invalid transition count: {mission["id"]}/{node["id"]}'
            fallback = node.get('fallbackNodeId', '')
            assert fallback in nodes_by_id, f'Unknown fallback: {mission["id"]}/{node["id"]}'
            edges[node['id']].append(fallback)
            intents = set()
            answers = set()
            for transition in transitions:
                intent_id = transition.get('intentId', '')
                assert intent_id in skills_by_id and skills_by_id[intent_id]['kind'] == 'intent', intent_id
                assert intent_id not in intents, f'Duplicate intent: {mission["id"]}/{node["id"]}'
                intents.add(intent_id)
                destination = transition.get('nextNodeId', '')
                assert destination in nodes_by_id, f'Unknown transition target: {mission["id"]}/{node["id"]}'
                edges[node['id']].append(destination)
                alternatives = transition.get('responseAlternatives', [])
                assert 1 <= len(alternatives) <= 6, f'Missing authored response: {mission["id"]}/{node["id"]}'
                for alternative in alternatives:
                    normalized = normalize(alternative)
                    assert normalized and normalized not in answers, f'Empty or ambiguous response: {mission["id"]}/{node["id"]}'
                    answers.add(normalized)

        reachable = set()
        pending = [mission['startNodeId']]
        while pending:
            node_id = pending.pop()
            if node_id in reachable:
                continue
            reachable.add(node_id)
            pending.extend(edges[node_id])
        assert reachable == set(node_ids), f'Unreachable mission node: {mission["id"]}'

        reverse_edges = {node_id: [] for node_id in node_ids}
        indegree = {node_id: 0 for node_id in node_ids}
        for source, destinations in edges.items():
            for destination in destinations:
                reverse_edges[destination].append(source)
                indegree[destination] += 1
        reaches_final = set()
        pending = [mission['finalNodeId']]
        while pending:
            node_id = pending.pop()
            if node_id in reaches_final:
                continue
            reaches_final.add(node_id)
            pending.extend(reverse_edges[node_id])
        assert reaches_final == set(node_ids), f'Mission branch cannot reach finale: {mission["id"]}'

        ready = [node_id for node_id, count in indegree.items() if count == 0]
        visited = 0
        while ready:
            source = ready.pop()
            visited += 1
            for destination in edges[source]:
                indegree[destination] -= 1
                if indegree[destination] == 0:
                    ready.append(destination)
        assert visited == len(node_ids), f'Mission graph contains a cycle: {mission["id"]}'

        transfer_id = entry['transferVariantId']
        assert transfer_id in variants, f'Missing mission transfer variant: {mission["id"]}/{transfer_id}'
        lesson, variant = variants[transfer_id]
        assert not variant['isLegacy'] and variant['lessonId'] == lesson['id']
        assert variant['primarySkillId'] in mission['primarySkillIds'] and variant['primarySkillId'] in lesson['skillIds']
        assert variant['primarySkillId'] in skills_by_id
        assert variant['contextId'] != mission['contextId'] and re.fullmatch(r'[a-z0-9][a-z0-9._-]*', variant['contextId'])
        assert variant['mode'] in ('TypedRecall', 'Reading')
        assert variant['estimatedSeconds'] > 0
        assert variant['answers'] and all(normalize(answer) for answer in variant['answers'])
        assert len({normalize(answer) for answer in variant['answers']}) == len(variant['answers'])
        assert variant['status'] in STATUSES


def validate_curriculum_structure(units):
    assert_text_only(units, 'Curriculum')
    assert len({unit['id'] for unit in units}) == len(units), 'Duplicate unit ID'
    cards = [card for unit in units for card in unit['exercises']]
    assert len({card['id'] for card in cards}) == len(cards), 'Duplicate exercise ID'
    for unit in units:
        assert unit.get('status') in STATUSES, f'Unknown unit status: {unit["id"]}'
        problems = lesson_problems(unit)
        assert not problems, f'Curriculum problems for {unit["id"]}: {problems}'
    return cards


def validate_answer_alternatives(cards):
    for card in cards:
        answers = card['answers']
        options = card['options']
        assert answers and all(answer.strip() for answer in answers), card['id']
        assert all(normalize(answer) for answer in answers), card['id']
        assert len({normalize(option) for option in options}) == len(options), card['id']
        if options:
            assert 2 <= len(options) <= 4, card['id']
            assert sum(normalize(option) in {normalize(answer) for answer in answers} for option in options) == 1, \
                card['id']


SEPARABLE_PHRASALS = (
    'bring up', 'call off', 'carry out', 'fill in', 'fill out', 'find out', 'give up', 'hand in', 'look up',
    'pick up', 'point out', 'put off', 'send back', 'set up', 'sort out', 'turn down', 'turn off', 'turn on',
    'write down'
)
MISPLACED_OBJECT = re.compile(
    r'\b(?:' + '|'.join(SEPARABLE_PHRASALS) + r')\s+(?:(?:it|them|me|him|us)\b|(?:this|that)(?:\s+now)?\s*[.?!])',
    re.IGNORECASE)


def validate_phrasal_order(card):
    for context in (card, card.get('reviewContext') or {}):
        filled = context.get('context', '')
        answers = card.get('answers') or []
        if answers:
            filled = filled.replace('___', answers[0])
        if 'Исправьте' in filled + card.get('prompt', ''):
            continue
        for text in (filled, context.get('explanation', '')):
            for sentence in re.split(r'(?<=[.?!])\s+', re.sub(r'\([^)]*\)', '', text)):
                if not re.search('[А-Яа-я]', sentence):
                    assert not MISPLACED_OBJECT.search(sentence), \
                        f'Misplaced phrasal verb object: {card["id"]}: {sentence}'


def validate_daily_word_catalog():
    catalog = read_json(ROOT / 'Assets/_Project/Content/Resources/DailyWordCatalog.json')
    assert isinstance(catalog, dict), 'Daily word catalog must be an object'
    entries = catalog.get('entries')
    levels = ('A1', 'A2', 'B1', 'B2', 'C1')
    assert isinstance(entries, list) and entries, 'Daily word catalog has no entries'
    additions = catalog.get('additions', [])
    assert isinstance(additions, list), 'Daily word additions must be an array'
    reference = read_json(ROOT / 'Assets/_Project/Content/Resources/VocabularyReference.json').get('entries', [])
    for index, addition in enumerate(additions):
        assert isinstance(addition, str), f'Invalid compact daily word entry at index {index}'
        fields = addition.split('|')
        assert 4 <= len(fields) <= 5, f'Invalid compact daily word entry at index {index}'
        level = fields[0]
        if fields[1] == 'p':
            assert len(fields) == 5, f'Invalid compact daily phrasal entry at index {index}'
            kind = 'phrasal'
            term, transcription, meaning = fields[2:]
        else:
            part_of_speech = {
                'n': 'noun', 'v': 'verb', 'adj': 'adjective', 'adv': 'adverb', 'mod': 'modal auxiliary'
            }.get(fields[1])
            assert part_of_speech is not None, f'Unknown compact daily word part of speech at index {index}'
            assert len(fields) in (4, 5), f'Invalid compact daily word entry at index {index}'
            kind = 'word'
            term, transcription = fields[2:4]
            meaning = fields[4] if len(fields) == 5 else ''
        if kind == 'word':
            source = next((entry for entry in reference
                           if entry.get('level') == level and entry.get('pos') == part_of_speech and
                           entry.get('term', '').casefold() == term.casefold() and entry.get('meaning', '').strip()), None)
            assert source is not None, f'Missing vocabulary reference gloss for {level} {part_of_speech} {term}'
            if not meaning.strip():
                meaning = source['meaning'].split(',')[0].strip().replace('[[', '').replace(']]', '')
        entry_id = f'dailyword.{level.lower()}.{term.lower().replace(" ", "-")}'
        entries.append(dict(
            id=entry_id,
            level=level,
            kind=kind,
            term=term,
            transcription=transcription,
            meaning=meaning
        ))

    ids = set()
    terms = set()
    counts = {level: Counter() for level in levels}
    for entry in entries:
        assert isinstance(entry, dict), 'Invalid daily word entry'
        entry_id = entry.get('id', '')
        level = entry.get('level', '')
        kind = entry.get('kind', '')
        term = entry.get('term', '')
        transcription = entry.get('transcription', '')
        meaning = entry.get('meaning', '')
        assert isinstance(entry_id, str) and re.fullmatch(
            r'dailyword\.(?:a1|a2|b1|b2|c1)\.[a-z0-9]+(?:[.-][a-z0-9]+)*', entry_id
        ), \
            f'Invalid daily word ID: {entry_id}'
        assert entry_id not in ids, f'Duplicate daily word ID: {entry_id}'
        assert level in levels, f'Unknown daily word level: {level}'
        assert entry_id.startswith('dailyword.' + level.lower() + '.'), f'Daily word ID level mismatch: {entry_id}'
        assert kind in ('word', 'phrasal'), f'Unknown daily word kind: {kind}'
        assert isinstance(term, str) and term.strip() == term and term, f'Invalid daily word term: {entry_id}'
        assert isinstance(transcription, str) and len(transcription) > 2 and \
            transcription.startswith('/') and transcription.endswith('/'), \
            f'Invalid daily word transcription: {entry_id}'
        assert isinstance(meaning, str) and meaning.strip() == meaning and meaning, \
            f'Invalid daily word meaning: {entry_id}'
        term_key = (level, term.casefold())
        assert term_key not in terms, f'Duplicate daily word term: {level} {term}'
        ids.add(entry_id)
        terms.add(term_key)
        counts[level][kind] += 1

    assert {entry['level'] for entry in entries} == set(levels), 'Daily word catalog levels are incomplete'
    assert len(entries) >= 1000, 'Daily word catalog must contain at least 1000 entries'
    for level in levels:
        assert counts[level]['word'] >= 175, f'Too few daily words for {level}'
        assert counts[level]['phrasal'] >= 25, f'Too few daily phrasal verbs for {level}'
    return len(entries), counts


def validate_daily_word_localization():
    document = read_json(ROOT / 'Assets/_Project/Localization/Resources/UIStrings.json')
    entries = document.get('entries') if isinstance(document, dict) else None
    assert isinstance(entries, list), 'Localization resource requires an entries array'
    strings = {
        entry['key']: entry['text']
        for entry in entries
        if isinstance(entry, dict) and isinstance(entry.get('key'), str) and isinstance(entry.get('text'), str)
    }
    required_keys = (
        'dailyWordReminderTitle',
        'dailyWordReminderLabel',
        'dailyWordReminderNote',
        'dailyWordSchedulingError',
        'dailyWordNotificationTitle',
        'dailyWordNotificationBody',
        'dailyWordChannelName',
        'dailyWordChannelDescription'
    )
    missing = [key for key in required_keys if not strings.get(key, '').strip()]
    assert not missing, f'Missing daily word localization keys: {missing}'
    assert strings['dailyWordNotificationTitle'].count('{0}') == 1, 'Invalid daily word title format'
    assert all('{%s}' % index in strings['dailyWordNotificationBody'] for index in range(3)), \
        'Invalid daily word notification body format'


def report_daily_word_catalog():
    entry_count, counts = validate_daily_word_catalog()
    levels = dict((level, dict(level_counts)) for level, level_counts in counts.items())
    print(f'PASS: daily word catalog ({entry_count} entries; counts={levels}).')
    validate_daily_word_localization()
    print('PASS: daily word notification localization (8 keys).')
    return entry_count, counts


def rule_card_problem(unit):
    if unit['rule'].count('\n\n') != 1:
        return f'Rule must be an explanation and examples: {unit["id"]}'
    for key, limit in (('pattern', 120), ('mistake', 220)):
        value = unit.get(key, '').strip()
        if not value or len(value) > limit:
            return f'Missing or long {key}: {unit["id"]}'
    return rule_emphasis_problem(unit)


def rule_emphasis_problem(unit):
    focus = unit.get('focus', [])
    pair = [unit.get('wrong', '').strip(), unit.get('right', '').strip()]
    if not (focus and all(pair)):
        return f'Missing focus or wrong/right pair: {unit["id"]}'
    if any(pair) and (not all(pair) or pair[0] == pair[1] or max(map(len, pair)) > 80):
        return f'Wrong/right pair must be two different short phrases: {unit["id"]}'
    shown = unit.get('pattern', '') + '\n' + unit['rule'].partition('\n\n')[2]
    if len(focus) > 2 or any(
            not re.search(rf'(?<![A-Za-z]){re.escape(item)}(?![A-Za-z])', shown, re.I) for item in focus):
        return f'Focus must be up to two fragments of the pattern or examples: {unit["id"]}'
    return None


def validate(curriculum=None):
    pack = check_content_pack()
    daily_word_entry_count, daily_word_counts = report_daily_word_catalog()
    data = curriculum if curriculum is not None else read_json(ROOT / 'Assets/_Project/Content/Resources/Curriculum.json')
    units = data['units']
    cards = validate_curriculum_structure(units)
    check_pilot_baseline(units)
    check_placement(data, units)
    missions = check_mission_content()
    story_count = check_story_content()
    adventure_count = check_adventure_content({unit['id'] for unit in data['units']})
    resources = ROOT / 'Assets/_Project/Content/Resources'
    text_problems = english_text_problems(
        data, missions, read_json(resources / 'StoryContent.json')
    )
    assert not text_problems, 'English text problems:\n' + '\n'.join(text_problems)
    for name in ('Curriculum', 'MissionContent', 'SkillCatalog', 'StoryContent'):
        listening = list(listening_content_paths(data if name == 'Curriculum' else read_json(resources / f'{name}.json')))
        assert not listening, f'Listening is out of scope (GDD LE-152): {name} {listening[:3]}'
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
    for u in units:
        if 'canDo' in u:
            assert len(u['canDo']) == max(c['lesson'] for c in u['exercises']), f'Can-do count: {u["id"]}'
            assert all(s.strip() and len(s) <= 110 for s in u['canDo']), f'Can-do text: {u["id"]}'
    vocabulary = [(u['level'], c) for u in units for c in u['exercises'] if 'vocabularyTerm' in c]
    assert all(kind in ('words', 'expressions', 'phrasal') for kind in (c['vocabularyKind'] for _, c in vocabulary))
    sense_ids = [c.get('senseId', '') for _, c in vocabulary]
    assert all(re.fullmatch(r'(words|expressions|phrasal)\.[a-z0-9]+(-[a-z0-9]+)*(\.[0-9]+)?', s) for s in sense_ids), \
        'Invalid sense ID'
    assert len(set(sense_ids)) == len(sense_ids), 'Duplicate sense ID'
    assert not any('senseId' in c for c in cards if 'vocabularyTerm' not in c), 'Sense ID without vocabulary term'
    for u in units:
        assert u.get('cluster', '') == '' or u['cluster'] in {n for n, _ in CLUSTERS[u['level']]}, \
            f'Unknown cluster: {u["id"]}'
        assert u.get('theme') in {theme_id for theme_id, _ in THEMES} and u['theme'] == THEME_BY_UNIT[u['id']], \
            f'Missing or unknown theme: {u["id"]}'
        for d in u.get('descriptors', []):
            assert d in DESCRIPTORS and DESCRIPTORS[d]['level'] == u['level'], f'Unknown descriptor {d}: {u["id"]}'
    for u in units:
        if 'modelPhrase' in u:
            assert 0 < len(u['modelPhrase'].strip()) <= 80
    transcript_count = 0
    for c in cards:
        assert not {'audioId', 'speechText', 'recordingVoice'}.intersection(c), \
            f'Audio metadata remains on exercise: {c["id"]}'
        if 'transcript' in c:
            assert isinstance(c['transcript'], str) and c['transcript'].strip(), \
                f'Empty transcript: {c["id"]}'
            assert 'reviewContext' not in c
            transcript_count += 1
    assert len({(level, c['vocabularyTerm']) for level, c in vocabulary}) == len(vocabulary)
    for level, card in vocabulary:
        assert card['answers'][0] == card['vocabularyTerm']
        assert card['options'] or level != 'A1', f'A1 vocabulary starts with a choice: {card["id"]}'
        assert not card['options'] or len(card['options']) >= 3, f'Too few lexical options: {card["id"]}'
        assert card['options'][:1] in ([], [card['vocabularyTerm']])
        assert card['context'].count('___') == 1 and card['vocabularyMeaning']
    for u in units:
        terms = {x['vocabularyTerm']: x['vocabularyMeaning'] for x in u['exercises'] if x.get('vocabularyTerm')}
        matching = [c for c in u['exercises'] if c.get('pairs')]
        needs_matching = u['level'] == 'A1' or u['level'] in VARIED_LEVELS and len(terms) >= 4
        assert len(matching) == int(needs_matching), f'Unit needs exactly one matching card for its vocabulary: {u["id"]}'
        for c in matching:
            assert 3 <= len(c['pairs']) <= 4 and not c['options'] and not c.get('tokens') and c['stage'] == 'recognise'
            assert all(terms.get(p['left']) == p['right'] for p in c['pairs']), f'Pair outside the unit: {c["id"]}'
            assert c['pairs'][0]['left'] in c['answers'], f'Typed repeat must ask the first pair: {c["id"]}'
            assert len({p['left'] for p in c['pairs']}) == len(c['pairs']) == len({p['right'] for p in c['pairs']})
        if u['level'] != 'A1':
            continue
        closing = max(c['lesson'] for c in u['exercises'])
        for c in u['exercises']:
            if c.get('tokens'):
                assert 1 <= len(c.get('distractors', [])) <= 2, f'A1 assembly needs one or two distractor tiles: {c["id"]}'
                assert len(c['tokens']) + len(c['distractors']) <= 10, f'Too many tiles: {c["id"]}'
                answer_words = {tile_word(w) for a in c['answers'] for w in a.split()}
                assert all(tile_word(x) not in answer_words for x in c['distractors']),                     f'Distractor tile is part of an accepted answer: {c["id"]}'
        for c in u['exercises']:
            if c.get('vocabularyTerm') or c.get('tokens') or not c['prompt'].startswith('Прочитайте'):
                continue
            if c.get('transcript'):
                assert c['prompt'].startswith('Прочитайте'), f'Transcript must be framed as reading: {c["id"]}'
            else:
                expected = not c.get('transfer') and c['lesson'] < closing
                assert bool(c['options']) == expected, \
                    f'A1 comprehension choices only before the closing lesson: {c["id"]}'
            if c['options']:
                assert not INSTRUCTION_TAIL.search(c['context']), f'Choice wording must suit typed recall too: {c["id"]}'
    reference = read_json(ROOT / 'Assets/_Project/Content/Resources/VocabularyReference.json')['entries']
    assert len(reference) == 8693
    assert {r['level'] for r in reference} == {'A1', 'A2', 'B1', 'B2', 'C1'}
    assert len({(r['term'].lower(), r['pos']) for r in reference}) == len(reference)
    assert all(r['term'] and r['rank'] >= 0 for r in reference)
    for u in units:
        assert all(u.get(k, '').strip() for k in ('id', 'title', 'goal', 'rule'))
        assert '\n\n' in u['rule'], f'Missing examples: {u["id"]}'
        assert len(u['rule']) <= 750, f'Explanation too long: {u["id"]}'
        assert re.search('[А-Яа-я]', u['rule']), f'Missing Russian explanation: {u["id"]}'
        assert rule_card_problem(u) is None, rule_card_problem(u)
        for c in u['exercises']:
            if 'reviewContext' in c:
                review = c['reviewContext']
                assert all(review.get(k, '').strip() for k in ('context', 'hint', 'explanation'))
                assert review['context'] != c['context'] and review['context'].count('___') == 1
            assert all(c.get(k, '').strip() for k in ('id', 'prompt', 'context', 'hint', 'explanation'))
            validate_phrasal_order(c)
    validate_answer_alternatives(cards)
    validate_visible_answers(cards)
    validate_choice_cues(cards)
    validate_doubled_punctuation(cards)
    validate_faulty_sentences(cards)
    validate_arranged_dialogues(cards)
    validate_gapped_texts(cards)
    validate_format_variety(units)
    validate_topic_plots(units)
    validate_can_do_attainable(units)
    if problems := [problem for unit in units for problem in mark_problems(unit)]:
        raise AssertionError('Localization marks: ' + '; '.join(problems[:10]))
    if problems := locale_problems():
        raise AssertionError('Translation overlay: ' + '; '.join(problems[:10]))
    strings = check_localization()
    assert all('vocabularyPos_' + r['pos'] in strings for r in reference)
    assert not any('[[' in r['meaning'] or ']]' in r['meaning'] for r in reference), 'Wiki markup in vocabulary gloss'
    for path in (ROOT / 'Assets/_Project/Runtime/UI').glob('*.uxml'):
        tree = ET.parse(path)
        names = validate_ui_names(tree, path)
        assert not any('style' in e.attrib for e in tree.iter()), 'Inline styles are forbidden'
        ladder_rows = sum(1 for name in names if re.fullmatch(r'ladderRow\d\d', name))
        if ladder_rows:
            largest = max(Counter(u['theme'] for u in units).values())
            assert ladder_rows >= largest, f'Theme ladder has {ladder_rows} rows for a theme of {largest} units'
    for path in (ROOT / 'Assets/_Project').rglob('*'):
        if any(part.startswith('.') for part in path.relative_to(ROOT).parts):
            continue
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
    unit_statuses = Counter(unit['status'] for unit in units)
    mission_statuses = Counter(entry['status'] for entry in missions['entries'])
    transfer_variants = [variant for lesson in missions['transferLessons'] for variant in lesson['variants']]
    transfer_statuses = Counter(variant['status'] for variant in transfer_variants)
    assert 'audioResource' not in pack, 'Content pack must not reference bundled audio.'
    print('PASS: JSON, text-only pack resources, daily words, unique IDs, references, stages, alternatives, contexts, mission graphs, stories, locale/status, localization, UXML, project metadata and build scenes.')
    print(f'REPORT: dailyWordEntries={daily_word_entry_count}; levels={dict((level, dict(counts)) for level, counts in daily_word_counts.items())}')
    print(f'REPORT: pack={pack["packId"]}@{pack["packVersion"]} locale={pack["locale"]}; units={len(units)} exercises={len(cards)} unitStatuses={dict(unit_statuses)}')
    print(f'REPORT: missions={len(missions["entries"])} missionStatuses={dict(mission_statuses)} transfers={len(transfer_variants)} transferStatuses={dict(transfer_statuses)} transcripts={transcript_count}; levels={dict(Counter(u["level"] for u in units))}')
    print(f'REPORT: stories={story_count}')
    print(f'REPORT: adventure episodes={adventure_count}')


if __name__ == '__main__':
    try:
        if sys.argv[1:] == ['--daily-word-catalog-only']:
            report_daily_word_catalog()
        elif sys.argv[1:]:
            raise ValueError('Unknown validation option: ' + ' '.join(sys.argv[1:]))
        else:
            validate()
    except Exception as exception:
        print(f'FAIL: {exception}', file=sys.stderr)
        raise SystemExit(1)