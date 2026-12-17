import json
import re
import sys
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
A2_UNITS_WITHOUT_RECORDINGS = {
    'a2.ask-to-repeat',
    'a2.agree-on-time',
    'a2.reschedule-meeting',
    'a2.tell-what-happened',
    'a2.explain-problem',
    'a2.shop-for-items',
    'a2.ask-directions',
    'a2.phone-calls'
}


def parse_json(text, source):
    try:
        return json.loads(text)
    except json.JSONDecodeError as exception:
        raise ValueError(
            f'Invalid JSON in {source}: {exception.msg} at line {exception.lineno}, column {exception.colno}'
        ) from exception


def read_json(path):
    return parse_json(path.read_text(encoding='utf-8'), path)


def validate_audio_manifest(manifest, units, project_root):
    assert manifest.get('schemaVersion') == 1, 'Unsupported audio manifest schemaVersion'
    records = manifest.get('records')
    assert records, 'Audio manifest has no records'
    cards = {card['id']: card for unit in units for card in unit['exercises']}
    by_audio_id = {}
    by_legacy_id = {}
    clip_paths = set()
    cue_paths = set()
    for record in records:
        audio_id = record.get('audioId', '')
        clip_path_text = record.get('clipPath', '')
        cue_path_text = record.get('cueResourcePath', '')
        assert audio_id and audio_id == audio_id.strip(), 'Audio record has an invalid audioId'
        assert audio_id not in by_audio_id, f'Duplicate audioId: {audio_id}'
        assert record.get('source', '').strip() and record.get('license', '').strip(), \
            f'Missing audio provenance or license status: {audio_id}'

        clip_path = Path(clip_path_text)
        assert clip_path_text and not clip_path.is_absolute() and '\\' not in clip_path_text and \
            clip_path.parts[0] == 'Assets' and '.' not in clip_path.parts and '..' not in clip_path.parts, \
            f'Invalid audio clip path: {audio_id}'
        assert clip_path_text not in clip_paths, f'Duplicate audio clip path: {clip_path_text}'
        clip_paths.add(clip_path_text)
        clip = project_root.joinpath(*clip_path.parts)
        assert clip.is_file(), f'Missing audio file for {audio_id}: {clip_path_text}'
        if clip.suffix.lower() == '.ogg':
            with clip.open('rb') as stream:
                assert stream.read(4) == b'OggS', f'Invalid Ogg file: {clip_path_text}'

        cue_path = Path(cue_path_text)
        assert cue_path_text and not cue_path.is_absolute() and '\\' not in cue_path_text and \
            '.' not in cue_path.parts and '..' not in cue_path.parts, \
            f'Invalid AudioCue resource path: {audio_id}'
        assert cue_path_text not in cue_paths, f'Duplicate AudioCue resource path: {cue_path_text}'
        cue_paths.add(cue_path_text)
        cue = project_root / 'Assets/_Project/Content/Resources' / (cue_path_text + '.asset')
        assert cue.is_file(), f'Missing AudioCue for {audio_id}: {cue_path_text}'
        assert cue.with_name(cue.name + '.meta').is_file(), f'Missing AudioCue meta: {cue}'
        clip_meta = Path(str(clip) + '.meta')
        assert clip_meta.is_file(), f'Missing audio clip meta: {clip_meta}'
        guid_match = re.search(r'^guid: ([0-9a-f]{32})$', clip_meta.read_text(encoding='utf-8'), re.M)
        assert guid_match, f'Missing audio clip GUID: {clip_meta}'
        cue_reference = re.search(
            r'_clip:\s*\{fileID:\s*8300000,\s*guid:\s*([0-9a-f]{32}),\s*type:\s*3\}',
            cue.read_text(encoding='utf-8')
        )
        assert cue_reference and cue_reference.group(1) == guid_match.group(1), \
            f'AudioCue does not reference manifest clip: {audio_id}'

        transcript_id = record.get('transcriptExerciseId', '')
        transcript = record.get('transcript', '')
        assert bool(transcript.strip()) != bool(transcript_id.strip()), \
            f'Audio record needs one transcript or transcriptExerciseId: {audio_id}'
        if transcript_id:
            assert transcript_id in cards and cards[transcript_id].get('speechText', '').strip(), \
                f'Unknown transcript exercise for {audio_id}: {transcript_id}'
            transcript = cards[transcript_id]['speechText']

        voice_id = record.get('voiceExerciseId', '')
        voice = record.get('voice', '')
        assert bool(voice.strip()) != bool(voice_id.strip()), \
            f'Audio record needs one voice or voiceExerciseId: {audio_id}'
        if voice_id:
            assert voice_id in cards and cards[voice_id].get('recordingVoice', '').strip(), \
                f'Unknown voice exercise for {audio_id}: {voice_id}'
            voice = cards[voice_id]['recordingVoice']

        legacy_id = record.get('legacyExerciseId', '')
        resolved_record = dict(record)
        resolved_record['_resolvedTranscript'] = transcript
        resolved_record['_resolvedVoice'] = voice
        if legacy_id:
            assert legacy_id in cards, f'Unknown legacy exercise for {audio_id}: {legacy_id}'
            assert legacy_id not in by_legacy_id, f'Duplicate legacy audio exercise ID: {legacy_id}'
            by_legacy_id[legacy_id] = resolved_record

        by_audio_id[audio_id] = resolved_record

    for legacy_id, record in by_legacy_id.items():
        audio_id_record = by_audio_id.get(legacy_id)
        assert audio_id_record is None or audio_id_record['audioId'] == record['audioId'], \
            f'Legacy audio ID conflicts with audio ID: {legacy_id}'

    return by_audio_id, by_legacy_id


def validate_audio_id_references(units, by_audio_id):
    for unit in units:
        for card in unit['exercises']:
            audio_id = card.get('audioId', '')
            if not audio_id:
                continue

            assert isinstance(audio_id, str) and audio_id.strip() == audio_id, \
                f'Invalid audioId reference: {card["id"]}'
            record = by_audio_id.get(audio_id)
            assert record is not None, f'Unknown audioId reference: {card["id"]}/{audio_id}'
            assert card.get('speechText', '').strip() and \
                card['speechText'] == record['_resolvedTranscript'], \
                f'Audio transcript does not match explicit audioId: {card["id"]}/{audio_id}'


def validate_content_pack(manifest, available_resources):
    assert type(manifest.get('schemaVersion')) is int and manifest['schemaVersion'] == 2, \
        'Unsupported content pack manifest schemaVersion'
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
        manifest.get('audioResource', ''),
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
    settings_source = sources.get('Assets/_Project/Runtime/Core/AppSettings.cs', '')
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
            view_source = sources.get('Assets/_Project/Runtime/UI/EverydayView.cs', '')
            prefix_match = re.search(r'private const string ThemeCardPrefix\s*=\s*"([^"]+)"', view_source)
            if prefix_match is not None:
                generated_keys.update(
                    prefix_match.group(1) + value[0].upper() + value[1:] + suffix
                    for value in values
                    for suffix in ('Name', 'Note')
                )

    view_source = sources.get('Assets/_Project/Runtime/UI/EverydayView.cs', '')
    navigation_match = re.search(r'string\[\]\s+targets\s*=\s*\{([^}]+)\}', view_source)
    navigation_constants = dict(re.findall(r'private const string\s+(\w+)\s*=\s*"([^"]+)"', view_source))
    if navigation_match is not None:
        generated_keys.update(
            navigation_constants[name]
            for name in re.findall(r'\b[A-Za-z_]\w*\b', navigation_match.group(1))
            if name in navigation_constants
        )
    validate_localization_keys(strings, sources, generated_keys)
    return strings


def check_a2_recordings(units):
    manifest_path = ROOT / 'Assets/_Project/Content/Resources/AudioManifest.json'
    manifest = read_json(manifest_path)
    by_audio_id, by_legacy_id = validate_audio_manifest(manifest, units, ROOT)
    transcripts = set()
    expected_legacy_ids = set()
    for unit in units:
        recordings = [card for card in unit['exercises'] if 'recordingVoice' in card]
        expected_count = 0 if unit['id'] in A2_UNITS_WITHOUT_RECORDINGS else (2 if unit['level'] == 'A2' else 0)
        assert len(recordings) == expected_count, f'Invalid recording count: {unit["id"]}'
        for card in recordings:
            card_id = card['id']
            record = by_legacy_id.get(card_id)
            assert record is not None, f'Missing audio manifest mapping for legacy exercise: {card_id}'
            assert record['transcriptExerciseId'] == card_id and record['_resolvedTranscript'] == card['speechText'], \
                f'Audio transcript does not match curriculum: {card_id}'
            assert record['voiceExerciseId'] == card_id and record['_resolvedVoice'] == card['recordingVoice'], \
                f'Audio voice does not match curriculum: {card_id}'
            assert card['recordingVoice'] in VOICES
            assert card['speechText'].strip() and card['speechText'] not in transcripts
            transcripts.add(card['speechText'])
            assert not {'tokens', 'dialogue', 'vocabularyTerm', 'reviewContext'} & card.keys()
            assert card['speechText'] not in card['context'], f'Visible listening transcript: {card_id}'
            expected_legacy_ids.add(card_id)

    validate_audio_id_references(units, by_audio_id)
    assert set(by_legacy_id) == expected_legacy_ids, 'Audio manifest contains missing or stale legacy exercise mappings'
    return len(by_legacy_id)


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
    audio_records = {}
    if any(probe.get('skill') == 'listening' for probe in probes):
        audio_manifest = read_json(ROOT / 'Assets/_Project/Content/Resources/AudioManifest.json')
        audio_records = {record['audioId']: record for record in audio_manifest['records']}
    occupied_ids = exercise_ids | {item['id'] for item in items}
    validate_placement_probes(probes, occupied_ids, audio_records)


def validate_placement_probes(probes, occupied_ids, audio_records):
    assert isinstance(probes, list), 'Placement probes must be an array'
    seen = set(occupied_ids)
    writing_counts = Counter()
    listening_counts = Counter()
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

        if skill == 'writing':
            samples = probe.get('samples')
            assert isinstance(samples, list) and samples and all(
                isinstance(sample, str) and sample.strip() == sample and sample for sample in samples
            ), f'Writing probe needs authored samples: {probe_id}'
            assert len({normalize(sample) for sample in samples}) == len(samples), \
                f'Duplicate writing probe sample: {probe_id}'
            assert not probe.get('audioId') and not probe.get('options') and not probe.get('answer'), \
                f'Writing probe has listening fields: {probe_id}'
            writing_counts[level] += 1
            continue

        assert skill == 'listening', f'Unknown placement probe skill: {probe_id}'
        audio_id = probe.get('audioId', '')
        options = probe.get('options')
        answer = probe.get('answer', '')
        assert isinstance(audio_id, str) and audio_id.strip() == audio_id and audio_id, \
            f'Listening probe needs an audioId: {probe_id}'
        record = audio_records.get(audio_id)
        assert record is not None, f'Unknown placement probe audioId: {probe_id}/{audio_id}'
        source = record.get('source')
        license = record.get('license')
        assert isinstance(source, str) and source.strip() and \
            source.strip().lower() not in ('unverified', 'unknown', 'pending', 'tbd') and \
            isinstance(license, str) and license.strip() and \
            license.strip().lower() not in ('unverified', 'unknown', 'pending', 'tbd'), \
            f'Unverified listening probe audio: {probe_id}/{audio_id}'
        assert isinstance(options, list) and len(options) == 4 and \
            all(isinstance(option, str) and option.strip() == option and option for option in options), \
            f'Listening probe needs four options: {probe_id}'
        assert len({normalize(option) for option in options}) == 4 and options.count(answer) == 1, \
            f'Invalid listening probe answer/options: {probe_id}'
        assert not probe.get('samples'), f'Listening probe has writing samples: {probe_id}'
        listening_counts[level] += 1

    for level in levels:
        assert writing_counts[level] == 1, f'{level} needs one writing probe'
        assert listening_counts[level] <= 1, f'{level} has multiple listening probes'


def check_mission_content(project_root=ROOT):
    resources = project_root / 'Assets/_Project/Content/Resources'
    missions = read_json(resources / 'MissionContent.json')
    skills = read_json(resources / 'SkillCatalog.json')['skills']
    validate_mission_content(missions, skills)
    return missions


def validate_story_content(content, audio_records):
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
            audio_id = episode.get('audioId', '')
            assert isinstance(audio_id, str) and (not audio_id or audio_id.strip() == audio_id), \
                f'Invalid story audio ID: {story_id}/{episode_id}'
            if audio_id:
                record = audio_records.get(audio_id)
                assert record is not None, f'Unknown story audio ID: {story_id}/{episode_id}/{audio_id}'
                assert record.get('source', '').strip().lower() not in ('', 'unverified', 'unknown', 'pending', 'tbd') and \
                    record.get('license', '').strip().lower() not in ('', 'unverified', 'unknown', 'pending', 'tbd'), \
                    f'Unverified story audio: {story_id}/{episode_id}/{audio_id}'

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


def check_story_content(project_root=ROOT):
    resources = project_root / 'Assets/_Project/Content/Resources'
    pack = read_json(resources / 'ContentPackManifest.json')
    content = read_json(resources / (pack['storiesResource'] + '.json'))
    audio = read_json(resources / (pack['audioResource'] + '.json'))
    audio_records = {record['audioId']: record for record in audio.get('records', [])}
    validate_story_content(content, audio_records)
    return len(content['stories'])


def validate_mission_content(missions, skills):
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
        assert variant['mode'] in ('TypedRecall', 'Listening')
        assert variant['estimatedSeconds'] > 0
        assert variant['answers'] and all(normalize(answer) for answer in variant['answers'])
        assert len({normalize(answer) for answer in variant['answers']}) == len(variant['answers'])
        assert variant['status'] in STATUSES


def validate_curriculum_structure(units):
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


def validate():
    pack = check_content_pack()
    data = read_json(ROOT / 'Assets/_Project/Content/Resources/Curriculum.json')
    units = data['units']
    cards = validate_curriculum_structure(units)
    check_pilot_baseline(units)
    check_placement(data, units)
    audio_record_count = check_a2_recordings(units)
    missions = check_mission_content()
    story_count = check_story_content()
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
    for c in cards:
        if 'speechText' in c:
            assert c['speechText'].strip()
            if 'recordingVoice' not in c and 'audioId' not in c:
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
        for c in u['exercises']:
            if 'reviewContext' in c:
                review = c['reviewContext']
                assert all(review.get(k, '').strip() for k in ('context', 'hint', 'explanation'))
                assert review['context'] != c['context'] and review['context'].count('___') == 1
            assert all(c.get(k, '').strip() for k in ('id', 'prompt', 'context', 'hint', 'explanation'))
    validate_answer_alternatives(cards)
    strings = check_localization()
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
    unit_statuses = Counter(unit['status'] for unit in units)
    mission_statuses = Counter(entry['status'] for entry in missions['entries'])
    transfer_variants = [variant for lesson in missions['transferLessons'] for variant in lesson['variants']]
    transfer_statuses = Counter(variant['status'] for variant in transfer_variants)
    print('PASS: JSON, pack resources, unique IDs, references, stages, alternatives, contexts, mission graphs, stories, audio, locale/status, localization, UXML, project metadata and build scenes.')
    print(f'REPORT: pack={pack["packId"]}@{pack["packVersion"]} locale={pack["locale"]}; units={len(units)} exercises={len(cards)} unitStatuses={dict(unit_statuses)}')
    print(f'REPORT: missions={len(missions["entries"])} missionStatuses={dict(mission_statuses)} transfers={len(transfer_variants)} transferStatuses={dict(transfer_statuses)} audioRecords={audio_record_count}; levels={dict(Counter(u["level"] for u in units))}')
    print(f'REPORT: stories={story_count}')


if __name__ == '__main__':
    try:
        validate()
    except Exception as exception:
        print(f'FAIL: {exception}', file=sys.stderr)
        raise SystemExit(1)