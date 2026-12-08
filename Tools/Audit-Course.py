import json
import re
import sys
from collections import Counter, defaultdict
from pathlib import Path

from CoursePlan import ANATOMY, BUDGET, CLUSTERS, LEVELS, LEXICAL_LESSONS, NOT_MODELLED
from ContentThemes import THEMES, THEME_BY_UNIT, theme_problems
from LessonPlan import NEW_TARGET_CAP, STAGES, lesson_problems
from UnitTemplate import anatomy, is_lexical, lexical_counts, lexical_template_problems

ALL_LEVELS = ('A0',) + LEVELS
ROOT = Path(__file__).resolve().parents[1]
A2_RECORDINGS = ROOT / 'Assets/_Project/Content/Audio/A2'


def load_units():
    path = ROOT / 'Assets/_Project/Content/Resources/Curriculum.json'
    return json.loads(path.read_text(encoding='utf-8'))['units']


def check_gdd_budget():
    text = (ROOT / 'docs/GDD.md').read_text(encoding='utf-8')
    section = text[text.index('### 13.3 Volume budget'):text.index('### 13.4')]
    problems = []
    for level in LEVELS:
        row = re.search(rf'^\| {level} +\|([^\n]+)$', section, re.M)
        if not row:
            problems.append(f'{level}: row missing in GDD 13.3')
            continue
        cells = [c.strip().replace(',', '') for c in row.group(1).split('|')]
        budget = BUDGET[level]
        expected = [str(budget['units']), str(budget['lexical']), str(budget['skill_grammar']),
                    str(budget['lexical'] + budget['skill_grammar']), str(budget['recordings'])]
        if cells[:5] != expected:
            problems.append(f'{level}: GDD {cells[:5]} != plan {expected}')
    return problems


def percent(have, plan):
    return f'{have / plan:.0%}'


def report():
    units = load_units()
    by_level = defaultdict(list)
    for unit in units:
        by_level[unit['level']].append(unit)
    print('## Volume against the GDD section 13.3 budget\n')
    print(
        '| Level | Units | Lexical | Skill and grammar | Total | Online-voice items | Bundled draft clips | Reviewed recordings |')
    print(
        '|-------|-------|---------|-------------------|-------|-------------------:|--------------------:|--------------------:|')
    totals = Counter()
    for level in LEVELS:
        cards = [c for u in by_level[level] for c in u['exercises']]
        have = dict(units=len(by_level[level]), lexical=sum(map(is_lexical, cards)),
                    skill_grammar=sum(not is_lexical(c) for c in cards))
        listening = sum(bool(c.get('speechText')) and not c.get('recordingVoice') for c in cards)
        bundled = sum(bool(c.get('recordingVoice')) and (A2_RECORDINGS / f'{c["id"]}.ogg').is_file() for c in cards)
        plan = BUDGET[level]
        totals.update(have)
        totals['listening'] += listening
        totals['bundled'] += bundled
        print(f'| {level} | {have["units"]}/{plan["units"]} ({percent(have["units"], plan["units"])}) '
              f'| {have["lexical"]}/{plan["lexical"]} ({percent(have["lexical"], plan["lexical"])}) '
              f'| {have["skill_grammar"]}/{plan["skill_grammar"]} '
              f'({percent(have["skill_grammar"], plan["skill_grammar"])}) '
              f'| {have["lexical"] + have["skill_grammar"]}/{plan["lexical"] + plan["skill_grammar"]} '
              f'| {listening} | {bundled}/{plan["recordings"]} | 0/{plan["recordings"]} |')
    plan_units = sum(b['units'] for b in BUDGET.values())
    plan_lexical = sum(b['lexical'] for b in BUDGET.values())
    plan_skill = sum(b['skill_grammar'] for b in BUDGET.values())
    plan_recordings = sum(b['recordings'] for b in BUDGET.values())
    total_have = totals['lexical'] + totals['skill_grammar']
    print(f'| **Total** | {totals["units"]}/{plan_units} ({percent(totals["units"], plan_units)}) '
          f'| {totals["lexical"]}/{plan_lexical} ({percent(totals["lexical"], plan_lexical)}) '
          f'| {totals["skill_grammar"]}/{plan_skill} ({percent(totals["skill_grammar"], plan_skill)}) '
          f'| {total_have}/{plan_lexical + plan_skill} ({percent(total_have, plan_lexical + plan_skill)}) '
          f'| {totals["listening"]} | {totals["bundled"]}/{plan_recordings} | 0/{plan_recordings} |')

    print('\n## Unit anatomy (GDD section 13.2), measurable parts only\n')
    keys = [key for key, _ in ANATOMY]
    print('| Level | Units | ' + ' | '.join(label for _, label in ANATOMY) + ' | All measurable parts |')
    print('|-------|------:|' + '|'.join('---:' for _ in ANATOMY) + '|---:|')
    complete = Counter()
    for level in LEVELS:
        rows = [anatomy(u) for u in by_level[level]]
        counts = [sum(r[k] for r in rows) for k in keys]
        full = sum(all(r.values()) for r in rows)
        complete[level] = full
        print(f'| {level} | {len(rows)} | ' + ' | '.join(map(str, counts)) + f' | {full} |')
    print(f'\nUnits with every measurable part: {sum(complete.values())} of {len(units)}.')
    full_units = [u['id'] for u in units if all(anatomy(u).values())]
    print('Complete by this measure:', ', '.join(full_units) if full_units else 'none')

    print('\n## Lexical lessons (GDD section 13.2)\n')
    by_id = {u['id']: u for u in units}
    ready = 0
    for lesson_id in LEXICAL_LESSONS:
        problems = lexical_template_problems(by_id[lesson_id])
        ready += not problems
        have = lexical_counts(by_id[lesson_id])
        status = 'meets the lexical template' if not problems else '; '.join(problems)
        print(f'- {lesson_id}: {have["lexical"]} lexical, {have["skill_grammar"]} other, {status}')
    print(f'\nLexical lessons meeting the template: {ready} of {len(LEXICAL_LESSONS)}.')

    print('\n## Situation clusters (GDD section 13.5)\n')
    print('| Level | Cluster | Units | Plan |')
    print('|-------|---------|------:|-----:|')
    for level in LEVELS:
        assigned = Counter(u.get('cluster') for u in by_level[level])
        for name, planned in CLUSTERS[level]:
            print(f'| {level} | {name} | {assigned[name]} | {planned} |')
        unassigned = sum(1 for u in by_level[level] if not u.get('cluster'))
        if unassigned:
            print(f'| {level} | unassigned | {unassigned} | - |')

    print('\n## Data model coverage\n')
    cards = [c for u in units for c in u['exercises']]
    lexical = [c for c in cards if is_lexical(c)]
    statuses = Counter(u.get('status') or 'none' for u in units)
    print(f'- Units with a cluster: {sum(bool(u.get("cluster")) for u in units)} of {len(units)}')
    print(f'- Units with a theme: {sum(u["id"] in THEME_BY_UNIT for u in units)} of {len(units)}')
    print(f'- Units with lessons and stages: {sum(not lesson_problems(u) for u in units)} of {len(units)}')
    print(f'- Units with descriptor links: {sum(bool(u.get("descriptors")) for u in units)} of {len(units)}')
    print('- Unit status: ' + ', '.join(f'{name} {count}' for name, count in sorted(statuses.items())))
    print(f'- Lexical exercises with a sense ID: {sum(bool(c.get("senseId")) for c in lexical)} of {len(lexical)}')
    print(f'- Transfer tasks: {sum(bool(c.get("transfer")) for c in cards)} (one or more per unit planned)')
    print('\n## Theme by level\n')
    print('| Theme | ' + ' | '.join(ALL_LEVELS) + ' |')
    print('|---|' + '--:|' * len(ALL_LEVELS))
    for theme_id, _ in THEMES:
        counts = [sum(THEME_BY_UNIT.get(u['id']) == theme_id and u['level'] == level for u in units)
                  for level in ALL_LEVELS]
        print(f'| {theme_id} | ' + ' | '.join(str(n) if n else '-' for n in counts) + ' |')
    print('\n## Card stages by level\n')
    print('| Level | ' + ' | '.join(STAGES) + ' | Largest lesson targets (cap) |')
    print('|---|' + '--:|' * (len(STAGES) + 1))
    for level in ALL_LEVELS:
        level_cards = [c for u in units if u['level'] == level for c in u['exercises']]
        shares = [f'{100 * sum(c.get("stage") == s for c in level_cards) // max(len(level_cards), 1)}%'
                  for s in STAGES]
        peak = max((sum(is_lexical(c) for c in u['exercises'] if c.get('lesson') == n)
                    for u in units if u['level'] == level for n in {c.get('lesson') for c in u['exercises']}),
                   default=0)
        print(f'| {level} | ' + ' | '.join(shares) + f' | {peak} ({NEW_TARGET_CAP[level]}) |')
    print()
    for item in NOT_MODELLED:
        print(f'- Not modelled: {item}')

    remaining_lexical = plan_lexical - totals['lexical']
    remaining_skill = plan_skill - totals['skill_grammar']
    print(f'\nRemaining to author: {plan_units - totals["units"]} units, {remaining_lexical} lexical and '
          f'{remaining_skill} skill and grammar exercises. Reviewed recordings remaining: {plan_recordings}.')


def main():
    problems = check_gdd_budget()
    problems += theme_problems(load_units())
    problems += [p for u in load_units() for p in lesson_problems(u)]
    for problem in problems:
        print('MISMATCH:', problem, file=sys.stderr)
    report()
    return 1 if problems else 0


if __name__ == '__main__':
    sys.exit(main())