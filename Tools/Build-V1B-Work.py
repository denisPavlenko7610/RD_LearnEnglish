from pathlib import Path

from ContentStartCanDo import CAN_DO
from ContentThemes import THEME_BY_UNIT
from ContentV1BWork import build_v1b_work
from CurriculumBuild import update_curriculum
from LessonPlan import assign_lessons


ROOT = Path(__file__).resolve().parents[1]
CURRICULUM_PATH = ROOT / 'Assets/_Project/Content/Resources/Curriculum.json'
UNIT_IDS = {
    'b1.cv-profile',
    'b1.work-experience',
    'b1.work-requirements',
    'b1.negotiate-deadline',
    'b2.bug-report',
    'b2.architecture-options',
}


def build_units():
    units = []
    build_v1b_work(units)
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
    print(f'Built {unit_count} V1B work units / {exercise_count} exercises.')