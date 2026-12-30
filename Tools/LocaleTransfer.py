import json
import os
import re
import tempfile
from pathlib import Path

from ContentLocales import CYRILLIC, exercise_slots, source_hash, source_texts, unit_slots

ROOT = Path(__file__).resolve().parents[1]
MAX_BATCH_SIZE = 50
LANGUAGE_CODE = re.compile(r'[a-z]{2,3}(?:-[A-Za-z0-9]{2,8})*')


def validate_language(language):
    if not isinstance(language, str) or not LANGUAGE_CODE.fullmatch(language) or language == 'ru':
        raise ValueError(f'Invalid target language: {language!r}')
    return language


def read_json(path):
    try:
        return json.loads(path.read_text(encoding='utf-8'))
    except json.JSONDecodeError as exception:
        raise ValueError(f'Invalid JSON in {path}: {exception.msg} at line {exception.lineno}') from exception


def answer_for(owner, field, is_unit):
    if is_unit:
        return owner.get('modelPhrase', '')
    match = re.fullmatch(r'pairs\.(\d+)', field)
    if match:
        pairs = owner.get('pairs') or []
        index = int(match.group(1))
        return pairs[index].get('right', '') if index < len(pairs) else ''
    return owner.get('answers', owner.get('right', ''))


def context_for(owner, is_unit):
    if is_unit:
        return owner.get('goal', '')
    return owner.get('context') or (owner.get('reviewContext') or {}).get('context', '')


def load_catalog(root=ROOT):
    root = Path(root)
    content = root / 'Content'
    order = read_json(content / 'Course.json').get('units', [])
    if len(set(order)) != len(order):
        raise ValueError('Course.json lists a unit more than once')
    unit_paths = {path.stem: path for path in (content / 'Units').glob('*.json')}
    if missing := [unit_id for unit_id in order if unit_id not in unit_paths]:
        raise ValueError(f'Units listed without a source file: {", ".join(missing)}')
    if unlisted := sorted(unit_paths.keys() - set(order)):
        raise ValueError(f'Unit files missing from Course.json: {", ".join(unlisted)}')

    items = []
    groups = {}
    item_ids = set()
    for unit_id in order:
        unit = read_json(unit_paths[unit_id])
        if unit.get('id') != unit_id:
            raise ValueError(f'{unit_paths[unit_id].name} contains unit {unit.get("id")!r}')
        for owner, fields, is_unit in [(unit, unit_slots(unit), True)] + [
            (exercise, exercise_slots(exercise), False) for exercise in unit.get('exercises', [])
        ]:
            item_id = owner.get('id')
            if not isinstance(item_id, str) or not item_id:
                raise ValueError(f'{unit_id} contains an item without an id')
            if item_id in item_ids:
                raise ValueError(f'Duplicate translation item id: {item_id}')
            item_ids.add(item_id)
            place = (unit_id, item_id)
            expected = source_texts(fields)
            groups[place] = {
                'unitId': unit_id,
                'id': item_id,
                'isUnit': is_unit,
                'sourceHash': source_hash(expected),
                'fieldHashes': {field: source_hash({field: text}) for field, text in expected.items()},
            }
            for field, field_owner, name in fields:
                source_text = field_owner[name]
                if not isinstance(source_text, str) or not CYRILLIC.search(source_text):
                    continue
                items.append({
                    'unitId': unit_id,
                    'id': item_id,
                    'field': field,
                    'sourceText': source_text,
                    'sourceHash': source_hash({field: source_text}),
                    'englishAnswer': answer_for(owner, field, is_unit),
                    'context': context_for(owner, is_unit),
                    '_groupSourceHash': groups[place]['sourceHash'],
                })
    return items, groups


def overlay_path(root, language, unit_id):
    return Path(root) / 'Content' / 'Locales' / language / 'Units' / f'{unit_id}.json'


def load_overlay(root, language, unit_id):
    path = overlay_path(root, language, unit_id)
    if not path.is_file():
        return None
    overlay = read_json(path)
    if not isinstance(overlay, dict) or overlay.get('id') != unit_id or overlay.get('language') != language:
        raise ValueError(f'{path} has a wrong id or language')
    if 'unit' in overlay and not isinstance(overlay['unit'], dict):
        raise ValueError(f'{path}.unit must be an object')
    if 'exercises' in overlay and not isinstance(overlay['exercises'], dict):
        raise ValueError(f'{path}.exercises must be an object')
    return overlay


def group_entry(overlay, group):
    if not overlay:
        return {}
    if group['isUnit']:
        entry = overlay.get('unit') or {}
    else:
        entry = (overlay.get('exercises') or {}).get(group['id'], {})
    if entry is None:
        return {}
    if not isinstance(entry, dict):
        raise ValueError(f'{group["id"]} translation entry must be an object')
    for field in ('texts', '_sources'):
        if field in entry and not isinstance(entry[field], dict):
            raise ValueError(f'{group["id"]}.{field} must be an object')
    return entry


def item_status(group_entry_value, group, item, translation):
    if not translation:
        return 'needs-translation'
    sources = group_entry_value.get('_sources') or {}
    if item['field'] in sources:
        return 'current' if sources[item['field']] == item['sourceHash'] else 'source-changed'
    if group_entry_value.get('source') == group['_groupSourceHash']:
        return 'current'
    return 'source-changed'


def progress_for(language, root=ROOT):
    validate_language(language)
    items, groups = load_catalog(root)
    statuses = []
    overlays = {}
    for item in items:
        if item['unitId'] not in overlays:
            overlays[item['unitId']] = load_overlay(root, language, item['unitId'])
        overlay = overlays[item['unitId']]
        group = groups[item['unitId'], item['id']]
        entry = group_entry(overlay, group)
        translation = (entry.get('texts') or {}).get(item['field'], '')
        if not isinstance(translation, str):
            raise ValueError(f'{language}/{item["id"]}.{item["field"]} must be a string')
        statuses.append(item_status(entry, group, item, translation))
    return {
        'total': len(items),
        'translated': sum(status != 'needs-translation' for status in statuses),
        'current': sum(status == 'current' for status in statuses),
        'sourceChanged': sum(status == 'source-changed' for status in statuses),
        'missing': sum(status == 'needs-translation' for status in statuses),
        'percentComplete': round(100 * sum(status == 'current' for status in statuses) / len(items)) if items else 100,
    }


def export_batch(language, batch_number=1, batch_size=MAX_BATCH_SIZE, root=ROOT):
    validate_language(language)
    if type(batch_size) is not int or not 1 <= batch_size <= MAX_BATCH_SIZE:
        raise ValueError(f'Batch size must be between 1 and {MAX_BATCH_SIZE}')
    if type(batch_number) is not int or batch_number < 1:
        raise ValueError('Batch number must be a positive integer')
    items, groups = load_catalog(root)
    if not items:
        raise ValueError('No Russian source texts were found')
    progress = progress_for(language, root)
    total_batches = (len(items) + batch_size - 1) // batch_size
    if batch_number > total_batches:
        raise ValueError(f'Batch {batch_number} is outside 1..{total_batches}')
    overlays = {}
    for item in items:
        if item['unitId'] not in overlays:
            overlays[item['unitId']] = load_overlay(root, language, item['unitId'])
        overlay = overlays[item['unitId']]
        group = groups[item['unitId'], item['id']]
        entry = group_entry(overlay, group)
        item['translation'] = (entry.get('texts') or {}).get(item['field'], '')
        item['status'] = item_status(entry, group, item, item['translation'])
        item.pop('_groupSourceHash')
    start = (batch_number - 1) * batch_size
    return {
        'schemaVersion': 1,
        'language': language,
        'batch': {'index': batch_number, 'count': total_batches, 'size': batch_size},
        'progress': progress,
        'items': items[start:start + batch_size],
    }


def validate_translation(value, item):
    if not isinstance(value, str) or not value.strip():
        raise ValueError(f'{item["id"]}.{item["field"]} has no translation')
    if CYRILLIC.search(value):
        raise ValueError(f'{item["id"]}.{item["field"]} still contains Cyrillic')
    for marker in ('___', '\n'):
        if value.count(marker) != item['sourceText'].count(marker):
            raise ValueError(f'{item["id"]}.{item["field"]} changes the number of {marker!r}')


def write_overlay(path, overlay):
    path.parent.mkdir(parents=True, exist_ok=True)
    temporary_path = None
    try:
        with tempfile.NamedTemporaryFile(mode='w', encoding='utf-8', newline='\n', dir=path.parent,
                                         delete=False) as stream:
            temporary_path = Path(stream.name)
            json.dump(overlay, stream, ensure_ascii=False, indent=2)
            stream.write('\n')
        os.replace(temporary_path, path)
    finally:
        if temporary_path is not None and temporary_path.exists():
            temporary_path.unlink()


def import_batch(batch, language, root=ROOT):
    validate_language(language)
    if not isinstance(batch, dict) or batch.get('schemaVersion') != 1 or batch.get('language') != language:
        raise ValueError('Batch schema or language does not match')
    batch_items = batch.get('items')
    if not isinstance(batch_items, list) or not 1 <= len(batch_items) <= MAX_BATCH_SIZE:
        raise ValueError(f'A batch must contain between 1 and {MAX_BATCH_SIZE} items')
    items, groups = load_catalog(root)
    current_items = {(item['unitId'], item['id'], item['field']): item for item in items}
    working_overlays = {}
    updates = []
    seen = set()
    for imported in batch_items:
        if not isinstance(imported, dict):
            raise ValueError('Every batch item must be an object')
        item_id = imported.get('id')
        unit_id = imported.get('unitId')
        field = imported.get('field')
        if not all(isinstance(value, str) and value for value in (unit_id, item_id, field)):
            raise ValueError('Every batch item must have a unit id, item id and field')
        key = (unit_id, item_id, field)
        if key in seen:
            raise ValueError(f'Duplicate translation item: {key}')
        seen.add(key)
        current = current_items.get(key)
        if current is None:
            raise ValueError(f'Unknown translation item: {key}')
        for field in ('sourceText', 'sourceHash', 'englishAnswer', 'context'):
            if imported.get(field) != current[field]:
                raise ValueError(f'{current["id"]}.{current["field"]} has a changed {field}')
        translation = imported.get('translation')
        validate_translation(translation, current)
        unit_id = current['unitId']
        overlay = working_overlays.get(unit_id)
        if overlay is None:
            overlay = load_overlay(root, language, unit_id) or {
                'id': unit_id, 'language': language, 'unit': {'source': '', 'texts': {}}, 'exercises': {},
            }
            working_overlays[unit_id] = overlay
        group = groups[unit_id, current['id']]
        entry = group_entry(overlay, group)
        texts = entry.get('texts') or {}
        previous = texts.get(current['field'], '')
        status = item_status(entry, group, current, previous)
        if previous == translation:
            if status == 'source-changed':
                raise ValueError(f'{current["id"]}.{current["field"]} source changed; retranslate this item')
            continue
        updates.append((overlay, group, current, translation))
    if not updates:
        return {'updated': 0, 'progress': progress_for(language, root)}

    initialized = set()
    for overlay, group, item, translation in updates:
        entry = group_entry(overlay, group)
        key = (item['unitId'], item['id'])
        if key not in initialized:
            texts = entry.setdefault('texts', {})
            versions = entry.setdefault('_sources', {})
            previous_source_is_current = entry.get('source') == group['sourceHash']
            for field in texts:
                versions.setdefault(field, group['fieldHashes'].get(field, '') if previous_source_is_current else '')
            if group['isUnit']:
                overlay['unit'] = entry
            else:
                overlay.setdefault('exercises', {})[item['id']] = entry
            initialized.add(key)
        entry['texts'][item['field']] = translation
        entry['_sources'][item['field']] = item['sourceHash']
        entry['source'] = group['sourceHash']

    updated_unit_ids = {item['unitId'] for _, _, item, _ in updates}
    for unit_id in updated_unit_ids:
        overlay = working_overlays[unit_id]
        path = overlay_path(root, language, unit_id)
        write_overlay(path, overlay)
    return {'updated': len(updates), 'progress': progress_for(language, root)}


def dump_json(value):
    return json.dumps(value, ensure_ascii=False, indent=2) + '\n'


def load_batch(path):
    return read_json(Path(path))


def format_progress(language, result):
    progress = result['progress']
    return (f'{language}: {progress["current"]}/{progress["total"]} current '
            f'({progress["percentComplete"]}%), {progress["sourceChanged"]} source-changed, '
            f'{progress["missing"]} missing')