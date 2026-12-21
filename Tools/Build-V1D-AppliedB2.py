from pathlib import Path

from ContentStartCanDo import CAN_DO
from ContentThemes import THEME_BY_UNIT
from ContentV1DAppliedB2 import build_v1d_applied_b2
from CurriculumBuild import update_curriculum
from LessonPlan import assign_lessons


ROOT = Path(__file__).resolve().parents[1]
CURRICULUM_PATH = ROOT / 'Assets/_Project/Content/Resources/Curriculum.json'
UNIT_IDS = {
    'b2.weigh-trade-offs',
    'b2.code-review-feedback',
    'b2.write-procedure',
    'b2.follow-complex-instructions',
    'b2.meeting-follow-up',
    'b2.disagree-with-evidence',
}


def build_units():
    units = []
    build_v1d_applied_b2(units)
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
    print(f'Built {unit_count} V1D applied B2 units / {exercise_count} exercises.')