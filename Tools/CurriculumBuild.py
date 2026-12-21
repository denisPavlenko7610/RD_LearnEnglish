import json
from pathlib import Path
from tempfile import NamedTemporaryFile

LEVELS = ('A0', 'A1', 'A2', 'B1', 'B2', 'C1')


def index_units(units):
    indexed = {unit['id']: unit for unit in units}
    if len(indexed) != len(units):
        raise ValueError('Curriculum contains duplicate unit IDs')
    return indexed


def merge_units(existing, generated):
    published = index_units(existing)
    authored = index_units(generated)
    for unit_id in published.keys() & authored.keys():
        previous = {card['id'] for card in published[unit_id]['exercises']}
        current = {card['id'] for card in authored[unit_id]['exercises']}
        if missing := previous - current:
            raise ValueError(f'{unit_id} would lose exercise IDs: {", ".join(sorted(missing))}')

    units = [authored.get(unit['id'], unit) for unit in existing]
    for unit in generated:
        if unit['id'] in published:
            continue
        level = LEVELS.index(unit['level'])
        position = next(
            (i for i, current in enumerate(units) if LEVELS.index(current['level']) > level),
            len(units),
        )
        units.insert(position, unit)
    return units


def write_curriculum(path, current, updated):
    if current == updated:
        return

    with NamedTemporaryFile(dir=path.parent, suffix='.tmp', delete=False) as temporary:
        candidate = Path(temporary.name)
    try:
        candidate.write_text(json.dumps(updated, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
        candidate.replace(path)
    finally:
        candidate.unlink(missing_ok=True)


def update_curriculum(path, generated):
    current = json.loads(path.read_text(encoding='utf-8'))
    existing_ids = index_units(current['units']).keys() & index_units(generated).keys()
    if existing_ids and len(existing_ids) != len(generated):
        raise ValueError('Curriculum contains only part of the generated pack')
    updated = dict(current, units=merge_units(current['units'], generated))
    write_curriculum(path, current, updated)