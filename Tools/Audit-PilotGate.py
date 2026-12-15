import json
import sys
from collections import Counter, defaultdict
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
PILOT_LESSON_IDS = (
    'a2.ask-to-repeat',
    'a2.agree-on-time',
    'a2.reschedule-meeting',
    'a2.tell-what-happened',
    'a2.explain-problem',
    'b1.daily-standup',
    'b1.clarify-requirements',
    'b1.propose-solutions',
    'b1.explain-reasons',
    'b1.share-experience',
    'b1.disagree-politely',
    'b1.meeting-summary',
)
PILOT_MISSION_IDS = (
    'mission.meeting-reschedule',
    'mission.software-incident',
    'mission.daily-standup',
    'mission.task-clarification-solution',
    'mission.b1.work-interview',
    'mission.b1.code-review-agreement',
)


def audit_pilot(curriculum, mission_content, mapping_manifest=None):
    units_by_id = {unit['id']: unit for unit in curriculum.get('units', [])}
    entries_by_id = {
        entry['mission']['id']: entry
        for entry in mission_content.get('entries', [])
        if entry.get('mission', {}).get('id')
    }
    variants_by_id = {
        variant['id']: (lesson, variant)
        for lesson in mission_content.get('transferLessons', [])
        for variant in lesson.get('variants', [])
        if variant.get('id')
    }

    lessons = [units_by_id[unit_id] for unit_id in PILOT_LESSON_IDS if unit_id in units_by_id]
    missions = [entries_by_id[mission_id] for mission_id in PILOT_MISSION_IDS if mission_id in entries_by_id]
    pilot_exercise_ids = {
        exercise['id']
        for lesson in lessons
        for exercise in lesson.get('exercises', [])
        if exercise.get('id')
    }
    skill_contexts = defaultdict(set)
    lesson_skill_contexts = defaultdict(set)
    mission_rows = []

    for entry in missions:
        mission = entry['mission']
        context_id = mission.get('contextId', '')
        skill_ids = mission.get('primarySkillIds', [])
        for skill_id in skill_ids:
            if context_id:
                skill_contexts[skill_id].add(context_id)

        transfer_id = entry.get('transferVariantId', '')
        transfer = variants_by_id.get(transfer_id)
        transfer_skill_id = ''
        transfer_context_id = ''
        transfer_status = 'missing'
        if transfer:
            _, variant = transfer
            transfer_skill_id = variant.get('primarySkillId', '')
            transfer_context_id = variant.get('contextId', '')
            transfer_status = variant.get('status', 'none')
            if transfer_skill_id and transfer_context_id:
                skill_contexts[transfer_skill_id].add(transfer_context_id)

        mission_rows.append({
            'id': mission['id'],
            'status': entry.get('status', 'none'),
            'context_id': context_id,
            'skill_ids': skill_ids,
            'transfer_id': transfer_id,
            'transfer_status': transfer_status,
            'transfer_skill_id': transfer_skill_id,
            'transfer_context_id': transfer_context_id,
        })

    pilot_skill_ids = set(skill_contexts)
    for mapping in (mapping_manifest or {}).get('exerciseSkills', []):
        skill_id = mapping.get('skillId', '')
        context_id = mapping.get('contextId', '')
        if mapping.get('exerciseId') in pilot_exercise_ids and skill_id in pilot_skill_ids and context_id:
            skill_contexts[skill_id].add(context_id)
            lesson_skill_contexts[skill_id].add(context_id)

    lesson_statuses = Counter(unit.get('status', 'none') for unit in lessons)
    mission_statuses = Counter(entry.get('status', 'none') for entry in missions)
    transfer_statuses = Counter(row['transfer_status'] for row in mission_rows)
    missing_lessons = [unit_id for unit_id in PILOT_LESSON_IDS if unit_id not in units_by_id]
    missing_missions = [mission_id for mission_id in PILOT_MISSION_IDS if mission_id not in entries_by_id]
    insufficient_contexts = {
        skill_id: sorted(context_ids)
        for skill_id, context_ids in sorted(skill_contexts.items())
        if len(context_ids) < 2
    }

    return {
        'lessons': lessons,
        'missions': mission_rows,
        'lesson_statuses': lesson_statuses,
        'mission_statuses': mission_statuses,
        'transfer_statuses': transfer_statuses,
        'lesson_exercise_count': sum(len(unit.get('exercises', [])) for unit in lessons),
        'missing_lessons': missing_lessons,
        'missing_missions': missing_missions,
        'skill_contexts': {skill_id: sorted(context_ids) for skill_id, context_ids in sorted(skill_contexts.items())},
        'lesson_skill_contexts': {
            skill_id: sorted(context_ids) for skill_id, context_ids in sorted(lesson_skill_contexts.items())
        },
        'insufficient_contexts': insufficient_contexts,
        'target_count': None,
    }


def load_json(path):
    return json.loads(path.read_text(encoding='utf-8'))


def is_blocked(audit):
    return bool(
        audit['missing_lessons']
        or audit['missing_missions']
        or audit['insufficient_contexts']
    )


def report(audit):
    print(f'Pilot lessons present: {len(audit["lessons"])}/{len(PILOT_LESSON_IDS)}')
    print(f'Lesson exercises: {audit["lesson_exercise_count"]}')
    print('Lesson statuses: ' + ', '.join(
        f'{status}={count}' for status, count in sorted(audit['lesson_statuses'].items())
    ))
    print(f'Pilot missions present: {len(audit["missions"])}/{len(PILOT_MISSION_IDS)}')
    print('Mission statuses: ' + ', '.join(
        f'{status}={count}' for status, count in sorted(audit['mission_statuses'].items())
    ))
    print('Pilot transfer statuses: ' + ', '.join(
        f'{status}={count}' for status, count in sorted(audit['transfer_statuses'].items())
    ))
    print('Target units: NOT MEASURABLE; the 60-90 estimate is informational, and an authored target register is not a gate requirement.')
    print('Explicit pilot mission/transfer/lesson context coverage:')
    for skill_id, contexts in audit['skill_contexts'].items():
        print(f'- {skill_id}: {len(contexts)} [{", ".join(contexts)}]')
    if audit['missing_lessons']:
        print('Missing lessons: ' + ', '.join(audit['missing_lessons']))
    if audit['missing_missions']:
        print('Missing missions: ' + ', '.join(audit['missing_missions']))
    if audit['insufficient_contexts']:
        print('Skills with fewer than two explicit contexts: ' + ', '.join(audit['insufficient_contexts']))

    blocked = is_blocked(audit)
    print('Scoped pilot content audit: BLOCKED' if blocked else 'Scoped pilot content audit: PASS')
    return 2 if blocked else 0


def main():
    resources = ROOT / 'Assets/_Project/Content/Resources'
    audit = audit_pilot(
        load_json(resources / 'Curriculum.json'),
        load_json(resources / 'MissionContent.json'),
        load_json(resources / 'LegacyProfileMappingManifest.json'),
    )
    return report(audit)


if __name__ == '__main__':
    sys.exit(main())