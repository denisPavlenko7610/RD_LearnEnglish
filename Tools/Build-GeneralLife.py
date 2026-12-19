import json
from pathlib import Path

from ContentGeneralLife import build_general_life
from ContentStartCanDo import CAN_DO
from ContentThemes import THEME_BY_UNIT
from LessonPlan import assign_lessons


ROOT = Path(__file__).resolve().parents[1]
CURRICULUM_PATH = ROOT / 'Assets/_Project/Content/Resources/Curriculum.json'
UNIT_IDS = {
    'a1.rainy-walk',
    'a2.missing-keys',
    'a2.neighbourhood-picnic',
    'b1.neighbour-surprise-day',
    'b1.neighbour-project',
    'b2.lunch-space',
}
VALIDATED_OUTCOME_UNITS = {
    'a1.rainy-walk',
    'a2.missing-keys',
    'a2.neighbourhood-picnic',
    'b1.neighbour-project',
}


def build():
    text = CURRICULUM_PATH.read_text(encoding='utf-8')
    curriculum = json.loads(text)
    new_units = []
    build_general_life(new_units)
    if {unit['id'] for unit in new_units} != UNIT_IDS:
        raise ValueError('General-life content IDs do not match the registered unit set')

    existing_ids = [unit['id'] for unit in curriculum['units']]
    if len(existing_ids) != len(set(existing_ids)):
        raise ValueError('Existing curriculum contains duplicate unit IDs')
    existing_ids = UNIT_IDS.intersection(existing_ids)
    if existing_ids and existing_ids != UNIT_IDS:
        raise ValueError('Curriculum contains only part of the general-life unit set')

    for unit in new_units:
        unit['theme'] = THEME_BY_UNIT[unit['id']]
        unit['canDo'] = CAN_DO[unit['id']]
        unit['status'] = 'validated' if unit['id'] in VALIDATED_OUTCOME_UNITS else 'draft'
        assign_lessons(unit)

    if existing_ids:
        for unit in new_units:
            marker = f'    {{\n      "id": "{unit["id"]}"'
            position = text.find(marker)
            if position < 0:
                raise ValueError(f'Cannot locate existing general-life unit {unit["id"]}')
            _, object_end = json.JSONDecoder().raw_decode(text, position + 4)
            serialized = '\n'.join(
                '    ' + line for line in json.dumps(unit, ensure_ascii=False, indent=2).splitlines()
            )
            text = text[:position] + serialized + text[object_end:]
    else:
        for level, next_level in (('A1', 'A2'), ('A2', 'B1'), ('B1', 'B2'), ('B2', 'C1')):
            additions = [unit for unit in new_units if unit['level'] == level]
            if not additions:
                continue
            next_unit_id = next(unit['id'] for unit in curriculum['units'] if unit['level'] == next_level)
            marker = f'    {{\n      "id": "{next_unit_id}"'
            position = text.find(marker)
            if position < 0:
                raise ValueError(f'Cannot locate the {next_level} insertion point in Curriculum.json')
            serialized = [
                '\n'.join('    ' + line for line in json.dumps(unit, ensure_ascii=False, indent=2).splitlines())
                for unit in additions
            ]
            text = text[:position] + ',\n'.join(serialized) + ',\n' + text[position:]

    CURRICULUM_PATH.write_text(text, encoding='utf-8')
    return len(new_units), sum(len(unit['exercises']) for unit in new_units)


if __name__ == '__main__':
    unit_count, exercise_count = build()
    print(f'Built {unit_count} general-life units / {exercise_count} exercises.')
