import json
import sys
from pathlib import Path
from runpy import run_path

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / 'Content'
CURRICULUM_PATH = ROOT / 'Assets/_Project/Content/Resources/Curriculum.json'


def read_source(path):
    text = path.read_text(encoding='utf-8').replace('\r\n', '\n')
    if not text.endswith('\n'):
        raise ValueError(f'{path.relative_to(ROOT)} must end with a newline')
    return text[:-1]


def indent(text, prefix):
    lines = text.split('\n')
    return '\n'.join([lines[0]] + [prefix + line if line else line for line in lines[1:]])


def load_units():
    order = json.loads(read_source(SOURCE / 'Course.json'))['units']
    if len(set(order)) != len(order):
        raise ValueError('Course.json lists a unit more than once')
    files = {path.stem: path for path in (SOURCE / 'Units').glob('*.json')}
    if missing := [unit_id for unit_id in order if unit_id not in files]:
        raise ValueError(f'Units listed without a source file: {", ".join(missing)}')
    if unlisted := sorted(files.keys() - set(order)):
        raise ValueError(f'Unit files missing from Course.json: {", ".join(unlisted)}')

    units = []
    for unit_id in order:
        text = read_source(files[unit_id])
        unit = json.loads(text)
        if unit.get('id') != unit_id:
            raise ValueError(f'{files[unit_id].name} contains unit {unit.get("id")!r}')
        units.append((unit, text))
    return units


def build_text():
    units = load_units()
    placement = read_source(SOURCE / 'Placement.json')
    probes = read_source(SOURCE / 'PlacementProbes.json')
    return (
        '{\n  "units": [\n'
        + ',\n'.join('    ' + indent(text, '    ') for _, text in units)
        + '\n  ],\n  "placement": ' + indent(placement, '  ')
        + ',\n  "placementProbes": ' + indent(probes, '  ')
        + '\n}\n'
    )


def lost_exercise_ids(published, rebuilt):
    current = {exercise['id'] for unit in rebuilt['units'] for exercise in unit['exercises']}
    return sorted(
        exercise['id'] for unit in published['units'] for exercise in unit['exercises']
        if exercise['id'] not in current
    )


def build_curriculum():
    curriculum = json.loads(build_text())
    run_path(str(Path(__file__).with_name('Validate-Content.py')))['validate'](curriculum)
    return curriculum


def write(check_only):
    text = build_text()
    build_curriculum()
    current = CURRICULUM_PATH.read_bytes().decode('utf-8')
    if lost := lost_exercise_ids(json.loads(current), json.loads(text)):
        raise ValueError(f'The Content sources would drop published exercise IDs: {", ".join(lost)}')
    newline = '\r\n' if '\r\n' in current else '\n'
    if current.replace('\r\n', '\n') == text:
        print('Curriculum.json is up to date.')
        return 0
    if check_only:
        print('Curriculum.json differs from the Content sources. Run python Tools/Build-Content.py.')
        return 1
    CURRICULUM_PATH.write_bytes(text.replace('\n', newline).encode('utf-8'))
    print('Curriculum.json rebuilt from the Content sources.')
    return 0


if __name__ == '__main__':
    sys.exit(write('--check' in sys.argv[1:]))
