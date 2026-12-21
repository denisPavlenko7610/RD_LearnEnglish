from pathlib import Path

from ContentStartCanDo import CAN_DO
from ContentThemes import THEME_BY_UNIT
from ContentV1AEveryday import build_v1a_everyday
from CurriculumBuild import update_curriculum
from LessonPlan import assign_lessons


ROOT = Path(__file__).resolve().parents[1]
CURRICULUM_PATH = ROOT / 'Assets/_Project/Content/Resources/Curriculum.json'
UNIT_IDS = {
    'a2.ask-directions',
    'a2.phone-calls',
    'a2.shop-for-items',
    'b1.household-repair',
    'b1.meet-new-people',
    'b1.return-refund',
}


def build_units():
    units = []
    build_v1a_everyday(units)
    if len(units) != len(UNIT_IDS) or {unit['id'] for unit in units} != UNIT_IDS:
        raise ValueError('Generated unit IDs do not match the registered pack')
    for unit in units:
        unit['theme'] = THEME_BY_UNIT[unit['id']]
        unit['canDo'] = CAN_DO[unit['id']]
        unit['status'] = 'reviewed'
        assign_lessons(unit)
    return units


def build():
    units = build_units()
    update_curriculum(CURRICULUM_PATH, units)
    return len(units), sum(len(unit['exercises']) for unit in units)


if __name__ == '__main__':
    unit_count, exercise_count = build()
    print(f'Built {unit_count} V1A everyday units / {exercise_count} exercises.')