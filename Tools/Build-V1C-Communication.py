import json
from pathlib import Path

from ContentStartCanDo import CAN_DO
from ContentThemes import THEME_BY_UNIT
from ContentV1CCommunication import build_v1c_communication
from LessonPlan import assign_lessons


ROOT = Path(__file__).resolve().parents[1]
CURRICULUM_PATH = ROOT / 'Assets/_Project/Content/Resources/Curriculum.json'
UNIT_IDS = {
    'b1.share-opinion',
    'b1.support-a-point',
    'b1.express-concerns',
    'b2.negotiate-compromise',
    'b2.write-clear-email',
    'b2.summarize-discussion',
}


def build():
    text = CURRICULUM_PATH.read_text(encoding='utf-8')
    curriculum = json.loads(text)
    new_units = []
    build_v1c_communication(new_units)
    if {unit['id'] for unit in new_units} != UNIT_IDS:
        raise ValueError('V1C communication content IDs do not match the registered unit set')

    existing_ids = [unit['id'] for unit in curriculum['units']]
    if len(existing_ids) != len(set(existing_ids)):
        raise ValueError('Existing curriculum contains duplicate unit IDs')
    existing_v1c_ids = UNIT_IDS.intersection(existing_ids)
    if existing_v1c_ids and existing_v1c_ids != UNIT_IDS:
        raise ValueError('Curriculum contains only part of the V1C communication unit set')

    for unit in new_units:
        unit['theme'] = THEME_BY_UNIT[unit['id']]
        unit['canDo'] = CAN_DO[unit['id']]
        unit['status'] = 'reviewed'
        assign_lessons(unit)

    if existing_v1c_ids:
        for unit in new_units:
            marker = f'    {{\n      "id": "{unit["id"]}"'
            position = text.find(marker)
            if position < 0:
                raise ValueError(f'Cannot locate existing V1C unit {unit["id"]}')
            _, object_end = json.JSONDecoder().raw_decode(text, position + 4)
            serialized = '\n'.join(
                '    ' + line for line in json.dumps(unit, ensure_ascii=False, indent=2).splitlines()
            )
            text = text[:position] + serialized + text[object_end:]
    else:
        for level, next_level in (('B1', 'B2'), ('B2', 'C1')):
            additions = [unit for unit in new_units if unit['level'] == level]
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
    print(f'Built {unit_count} V1C communication units / {exercise_count} exercises.')