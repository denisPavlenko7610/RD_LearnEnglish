import json
import re
import sys
from collections import Counter
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
LEVELS = ('A1', 'A2', 'B1', 'B2')
OUTCOME_AREAS = ('R', 'L', 'SP', 'SI', 'WP', 'WI')
OUTCOME_PATTERN = re.compile(r'^\|\s*((?:A1|A2|B1|B2)-(?:R|L|SP|SI|WP|WI))\s*\|', re.M)
WRITTEN_OUTCOME_SKILLS = {
    'A1-WI': ('chunk:write-a1-short-message', (
        'a1.rainy-walk.06', 'a1.rainy-walk.08', 'a1.rainy-walk.17', 'a1.rainy-walk.18')),
    'A2-WI': ('chunk:write-a2-practical-message', (
        'a2.missing-keys.08', 'a2.neighbourhood-picnic.08', 'a2.missing-keys.12', 'a2.neighbourhood-picnic.12')),
    'B1-WI': ('chunk:write-b1-message-reply', (
        'b1.neighbour-project.06', 'b1.neighbour-project.08', 'b1.neighbour-project.13', 'b1.neighbour-project.14')),
    'B2-WI': ('chunk:write-b2-exchange-reply', (
        'b2.write-clear-email.06', 'b2.write-clear-email.08', 'b2.write-clear-email.09', 'b2.write-clear-email.10')),
}
READING_OUTCOME_SKILLS = {
    'A1-R': ('chunk:read-a1-simple-notices', (
        'a1.rainy-walk.09', 'a1.rainy-walk.10', 'a1.rainy-walk.13', 'a1.rainy-walk.14')),
    'A2-R': ('chunk:read-a2-practical-texts', (
        'a2.shop-for-items.04', 'a2.ask-directions.04', 'a2.missing-keys.10', 'a2.neighbourhood-picnic.10')),
    'B1-R': ('chunk:read-b1-factual-work-texts', (
        'b1.cv-profile.04', 'b1.work-requirements.04', 'b1.neighbour-project.09', 'b1.neighbour-project.10')),
    'B2-R': ('chunk:read-b2-detailed-work-texts', (
        'b2.weigh-trade-offs.04', 'b2.disagree-with-evidence.04', 'b2.weigh-trade-offs.09', 'b2.weigh-trade-offs.10')),
}
WRITTEN_PRODUCTION_OUTCOME_SKILLS = {
    'A1-WP': ('chunk:write-a1-simple-description', (
        'a1.rainy-walk.11', 'a1.rainy-walk.12', 'a1.rainy-walk.15', 'a1.rainy-walk.16')),
    'A2-WP': ('chunk:write-a2-familiar-account', (
        'a2.missing-keys.09', 'a2.neighbourhood-picnic.09', 'a2.missing-keys.11', 'a2.neighbourhood-picnic.11')),
    'B1-WP': ('chunk:write-b1-connected-text', (
        'b1.cv-profile.08', 'b1.work-experience.08', 'b1.neighbour-project.11', 'b1.neighbour-project.12')),
    'B2-WP': ('chunk:write-b2-practical-recommendation', (
        'b2.weigh-trade-offs.06', 'b2.weigh-trade-offs.08', 'b2.weigh-trade-offs.11', 'b2.weigh-trade-offs.12')),
}


def load_units():
    path = ROOT / 'Assets/_Project/Content/Resources/Curriculum.json'
    return json.loads(path.read_text(encoding='utf-8'))['units']


def check_course_sources():
    gdd_path = ROOT / 'docs/02_GDD.md'
    matrix_path = ROOT / 'docs/COURSE_OUTCOME_MATRIX.md'
    problems = []
    if not gdd_path.is_file():
        return [f'Missing product and course source: {gdd_path.relative_to(ROOT)}']
    if not matrix_path.is_file():
        return [f'Missing course outcome matrix: {matrix_path.relative_to(ROOT)}']

    gdd = gdd_path.read_text(encoding='utf-8')
    matrix = matrix_path.read_text(encoding='utf-8')
    if '## Full A1–B2 course completion gate' not in gdd:
        problems.append('Full A1–B2 course completion gate is missing from docs/02_GDD.md')

    expected = {f'{level}-{area}' for level in LEVELS for area in OUTCOME_AREAS}
    actual = set(OUTCOME_PATTERN.findall(matrix))
    for outcome_id in sorted(expected - actual):
        problems.append(f'{outcome_id}: outcome row missing from docs/COURSE_OUTCOME_MATRIX.md')
    for outcome_id in sorted(actual - expected):
        problems.append(f'{outcome_id}: unexpected course outcome row')
    problems.extend(check_written_outcome_mappings(matrix))
    problems.extend(check_reading_outcome_mappings(matrix))
    problems.extend(check_written_production_outcome_mappings(matrix))
    return problems


def check_written_outcome_mappings(matrix):
    resources = ROOT / 'Assets/_Project/Content/Resources'
    skills = json.loads((resources / 'SkillCatalog.json').read_text(encoding='utf-8'))['skills']
    mappings = json.loads((resources / 'LegacyProfileMappingManifest.json').read_text(encoding='utf-8'))['exerciseSkills']
    units = load_units()
    skills_by_id = {skill.get('id'): skill for skill in skills}
    exercises = {
        exercise.get('id'): (unit, exercise)
        for unit in units
        for exercise in unit.get('exercises', [])
    }
    problems = []

    for outcome_id, (skill_id, expected_exercise_ids) in WRITTEN_OUTCOME_SKILLS.items():
        outcome_row = next((line for line in matrix.splitlines() if line.startswith(f'| {outcome_id} |')), None)
        if outcome_row is None or '**Partial:**' not in outcome_row:
            problems.append(f'{outcome_id}: written practice must remain labelled Partial in the outcome matrix')

        skill = skills_by_id.get(skill_id)
        if skill is None:
            problems.append(f'{outcome_id}: missing skill {skill_id}')
        elif skill.get('level') != outcome_id.split('-')[0]:
            problems.append(f'{outcome_id}: {skill_id} has level {skill.get("level")}, expected {outcome_id.split("-")[0]}')

        skill_mappings = [mapping for mapping in mappings if mapping.get('skillId') == skill_id]
        actual_exercise_ids = {mapping.get('exerciseId') for mapping in skill_mappings}
        missing_exercise_ids = set(expected_exercise_ids) - actual_exercise_ids
        if missing_exercise_ids:
            problems.append(f'{outcome_id}: missing expected mapped exercises {sorted(missing_exercise_ids)}')

        context_ids = [mapping.get('contextId') for mapping in skill_mappings]
        if (len(context_ids) < 4 or len(set(context_ids)) != len(context_ids) or
                any(not context_id or not re.fullmatch(r'[a-z0-9][a-z0-9._-]*', context_id)
                    for context_id in context_ids)):
            problems.append(f'{outcome_id}: expected at least four distinct stable context IDs, got {context_ids}')

        for mapping in skill_mappings:
            exercise_id = mapping.get('exerciseId')
            content = exercises.get(exercise_id)
            if content is None:
                problems.append(f'{outcome_id}: mapped exercise {exercise_id} is missing from Curriculum.json')
                continue
            unit, exercise = content
            if unit.get('status') not in ('validated', 'reviewed'):
                problems.append(f'{outcome_id}: {unit["id"]} is not structurally publishable')
            if not exercise.get('openResponse') or len(exercise.get('answers', [])) < 2:
                problems.append(f'{outcome_id}: {exercise_id} needs an open-response task and at least two authored models')

    return problems


def check_reading_outcome_mappings(matrix):
    resources = ROOT / 'Assets/_Project/Content/Resources'
    skills = json.loads((resources / 'SkillCatalog.json').read_text(encoding='utf-8'))['skills']
    mappings = json.loads((resources / 'LegacyProfileMappingManifest.json').read_text(encoding='utf-8'))['exerciseSkills']
    units = load_units()
    skills_by_id = {skill.get('id'): skill for skill in skills}
    exercises = {
        exercise.get('id'): (unit, exercise)
        for unit in units
        for exercise in unit.get('exercises', [])
    }
    problems = []

    for outcome_id, (skill_id, expected_exercise_ids) in READING_OUTCOME_SKILLS.items():
        outcome_row = next((line for line in matrix.splitlines() if line.startswith(f'| {outcome_id} |')), None)
        if outcome_row is None or '**Partial:**' not in outcome_row:
            problems.append(f'{outcome_id}: mapped reading practice must remain labelled Partial')

        skill = skills_by_id.get(skill_id)
        if skill is None:
            problems.append(f'{outcome_id}: missing skill {skill_id}')
        elif skill.get('level') != outcome_id.split('-')[0]:
            problems.append(f'{outcome_id}: {skill_id} has level {skill.get("level")}, expected {outcome_id.split("-")[0]}')

        skill_mappings = [mapping for mapping in mappings if mapping.get('skillId') == skill_id]
        actual_exercise_ids = {mapping.get('exerciseId') for mapping in skill_mappings}
        missing_exercise_ids = set(expected_exercise_ids) - actual_exercise_ids
        if missing_exercise_ids:
            problems.append(f'{outcome_id}: missing expected mapped exercises {sorted(missing_exercise_ids)}')

        context_ids = [mapping.get('contextId') for mapping in skill_mappings]
        if (len(context_ids) < 4 or len(set(context_ids)) != len(context_ids) or
                any(not context_id or not re.fullmatch(r'[a-z0-9][a-z0-9._-]*', context_id)
                    for context_id in context_ids)):
            problems.append(f'{outcome_id}: expected at least four distinct stable context IDs, got {context_ids}')

        for mapping in skill_mappings:
            exercise_id = mapping.get('exerciseId')
            content = exercises.get(exercise_id)
            if content is None:
                problems.append(f'{outcome_id}: mapped exercise {exercise_id} is missing from Curriculum.json')
                continue
            unit, exercise = content
            if unit.get('status') not in ('validated', 'reviewed'):
                problems.append(f'{outcome_id}: {unit["id"]} is not structurally publishable')
            source = exercise.get('transcript', '')
            question = exercise.get('context', '')
            if (exercise.get('prompt') != 'Прочитайте и ответьте по-английски' or
                    exercise.get('options') or exercise.get('dialogue') or not source.strip() or
                    not question.strip() or source in question or '\n\n' in question or
                    not exercise.get('answers')):
                problems.append(f'{outcome_id}: {exercise_id} must independently answer a question from a text')

    return problems


def check_written_production_outcome_mappings(matrix):
    resources = ROOT / 'Assets/_Project/Content/Resources'
    skills = json.loads((resources / 'SkillCatalog.json').read_text(encoding='utf-8'))['skills']
    mappings = json.loads((resources / 'LegacyProfileMappingManifest.json').read_text(encoding='utf-8'))['exerciseSkills']
    units = load_units()
    skills_by_id = {skill.get('id'): skill for skill in skills}
    exercises = {
        exercise.get('id'): (unit, exercise)
        for unit in units
        for exercise in unit.get('exercises', [])
    }
    problems = []

    for outcome_id, (skill_id, expected_exercise_ids) in WRITTEN_PRODUCTION_OUTCOME_SKILLS.items():
        outcome_row = next((line for line in matrix.splitlines() if line.startswith(f'| {outcome_id} |')), None)
        if outcome_row is None or '**Partial:**' not in outcome_row:
            problems.append(f'{outcome_id}: mapped written-production practice must remain labelled Partial')

        skill = skills_by_id.get(skill_id)
        if skill is None:
            problems.append(f'{outcome_id}: missing skill {skill_id}')
        elif skill.get('level') != outcome_id.split('-')[0]:
            problems.append(f'{outcome_id}: {skill_id} has level {skill.get("level")}, expected {outcome_id.split("-")[0]}')

        skill_mappings = [mapping for mapping in mappings if mapping.get('skillId') == skill_id]
        actual_exercise_ids = {mapping.get('exerciseId') for mapping in skill_mappings}
        missing_exercise_ids = set(expected_exercise_ids) - actual_exercise_ids
        if missing_exercise_ids:
            problems.append(f'{outcome_id}: missing expected mapped exercises {sorted(missing_exercise_ids)}')

        context_ids = [mapping.get('contextId') for mapping in skill_mappings]
        if (len(context_ids) < 4 or len(set(context_ids)) != len(context_ids) or
                any(not context_id or not re.fullmatch(r'[a-z0-9][a-z0-9._-]*', context_id)
                    for context_id in context_ids)):
            problems.append(f'{outcome_id}: expected at least four distinct stable context IDs, got {context_ids}')

        for mapping in skill_mappings:
            exercise_id = mapping.get('exerciseId')
            content = exercises.get(exercise_id)
            if content is None:
                problems.append(f'{outcome_id}: mapped exercise {exercise_id} is missing from Curriculum.json')
                continue
            unit, exercise = content
            if unit.get('status') not in ('validated', 'reviewed'):
                problems.append(f'{outcome_id}: {unit["id"]} is not structurally publishable')
            if (exercise.get('prompt') != 'Напишите короткое сообщение по-английски' or
                    exercise.get('options') or exercise.get('dialogue') or exercise.get('transcript') or
                    exercise.get('tokens') or exercise.get('pairs') or not exercise.get('answers')):
                problems.append(f'{outcome_id}: {exercise_id} must be a typed writing task without choice/assembly')

    return problems


def report():
    units = load_units()
    statuses = ('draft', 'validated', 'reviewed')
    print('## A1-B2 course-gap inventory\n')
    print('Inventory only: this report does not establish outcome coverage or course completion.\n')
    print('| Level | Units | Exercises | Draft | Validated | Reviewed |')
    print('|-------|------:|----------:|------:|----------:|---------:|')
    for level in LEVELS:
        level_units = [unit for unit in units if unit.get('level') == level]
        counts = Counter(unit.get('status') or 'unlabelled' for unit in level_units)
        exercises = sum(len(unit.get('exercises', [])) for unit in level_units)
        print(f'| {level} | {len(level_units)} | {exercises} | '
              f'{counts[statuses[0]]} | {counts[statuses[1]]} | {counts[statuses[2]]} |')

    matrix = (ROOT / 'docs/COURSE_OUTCOME_MATRIX.md').read_text(encoding='utf-8')
    outcome_rows = [line for line in matrix.splitlines() if OUTCOME_PATTERN.match(line)]
    gaps = Counter()
    for row in outcome_rows:
        if '**Gap:**' in row:
            gaps['Gap'] += 1
        elif '**Partial:**' in row:
            gaps['Partial'] += 1
        else:
            gaps['No status marker'] += 1
    print(f'\nMatrix outcomes: {len(outcome_rows)}; current row labels: ' +
          ', '.join(f'{name.lower()} {gaps[name]}' for name in ('Gap', 'Partial', 'No status marker')) + '.')
    print('\nMapped written-interaction practice (limited exact-model evidence, not outcome completion):')
    mappings = json.loads((ROOT / 'Assets/_Project/Content/Resources/LegacyProfileMappingManifest.json')
                          .read_text(encoding='utf-8'))['exerciseSkills']
    for outcome_id, (skill_id, _) in WRITTEN_OUTCOME_SKILLS.items():
        contexts = [mapping['contextId'] for mapping in mappings if mapping.get('skillId') == skill_id]
        print(f'- {outcome_id}: {len(contexts)} mapped exercises / {len(set(contexts))} distinct contexts.')
    print('\nMapped reading comprehension practice (Reading evidence, not outcome completion):')
    for outcome_id, (skill_id, _) in READING_OUTCOME_SKILLS.items():
        contexts = [mapping['contextId'] for mapping in mappings if mapping.get('skillId') == skill_id]
        print(f'- {outcome_id}: {len(contexts)} mapped exercises / {len(set(contexts))} distinct contexts.')
    print('\nMapped written-production practice (typed writing, not outcome completion):')
    for outcome_id, (skill_id, _) in WRITTEN_PRODUCTION_OUTCOME_SKILLS.items():
        contexts = [mapping['contextId'] for mapping in mappings if mapping.get('skillId') == skill_id]
        print(f'- {outcome_id}: {len(contexts)} mapped exercises / {len(set(contexts))} distinct contexts.')


def main():
    problems = check_course_sources()
    for problem in problems:
        print(f'MISMATCH: {problem}', file=sys.stderr)
    if problems:
        return 1
    report()
    return 0


if __name__ == '__main__':
    sys.exit(main())