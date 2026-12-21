from pathlib import Path

from ContentGeneralLife import build_general_life
from ContentStartCanDo import CAN_DO
from ContentThemes import THEME_BY_UNIT
from CurriculumBuild import update_curriculum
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


def build_units():
    units = []
    build_general_life(units)
    if len(units) != len(UNIT_IDS) or {unit['id'] for unit in units} != UNIT_IDS:
        raise ValueError('Generated unit IDs do not match the registered pack')
    for unit in units:
        unit['theme'] = THEME_BY_UNIT[unit['id']]
        unit['canDo'] = CAN_DO[unit['id']]
        unit['status'] = 'validated' if unit['id'] in VALIDATED_OUTCOME_UNITS else 'draft'
        assign_lessons(unit)
    return units


def build():
    units = build_units()
    update_curriculum(CURRICULUM_PATH, units)
    return len(units), sum(len(unit['exercises']) for unit in units)


if __name__ == '__main__':
    unit_count, exercise_count = build()
    print(f'Built {unit_count} general-life units / {exercise_count} exercises.')
