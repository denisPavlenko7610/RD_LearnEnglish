import argparse
import json
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
RESOURCES = ROOT / 'Assets/_Project/Content/Resources'
CURRICULUM_PATH = RESOURCES / 'Curriculum.json'
MISSION_PATH = RESOURCES / 'MissionContent.json'
STORY_PATH = RESOURCES / 'StoryContent.json'
AUDIO_KEYS = {'audioId', 'recordingVoice', 'speechText'}
READ_PROMPT = 'Прочитайте и ответьте по-английски'


def load_json(path):
    raw = path.read_text(encoding='utf-8')
    return raw, json.loads(raw)


def linked_text(audio_id, cards):
    source = cards.get(audio_id)
    if source is None:
        return ''
    return source.get('transcript') or source.get('speechText') or source.get('vocabularyTerm', '')


def remove_property(output, key_line, has_comma):
    if has_comma:
        return

    for index in range(len(output) - 1, -1, -1):
        previous = output[index].rstrip('\r\n')
        if previous.strip():
            if not previous.rstrip().endswith(','):
                raise ValueError(f'Cannot safely remove final JSON property: {key_line.strip()}')
            newline = output[index][len(previous):]
            output[index] = previous.rstrip()[:-1] + newline
            return

    raise ValueError(f'Cannot safely remove JSON property: {key_line.strip()}')


def transform_json_text(raw, cards=None):
    cards = cards or {}
    card_ids = set(cards)
    active_id = None
    active_indent = None
    converted = set()
    transcript_count = sum(bool(
        card.get('speechText') or card.get('transcript') or
        (card.get('audioId') and linked_text(card['audioId'], cards))
    ) for card in cards.values())
    output = []
    property_pattern = re.compile(r'^(\s*)"([^"]+)":\s*(.*?)(,?)(\r?\n)?$')
    id_pattern = re.compile(r'^\s*"id":\s*"([^"]+)"\s*,?\s*$')

    for line in raw.splitlines(keepends=True):
        object_id = id_pattern.match(line.rstrip('\r\n'))
        if object_id and object_id.group(1) in card_ids:
            active_id = object_id.group(1)
            active_indent = len(line) - len(line.lstrip())

        match = property_pattern.match(line)
        if match is None:
            if active_indent is not None and line.lstrip().startswith('}'):
                indent = len(line) - len(line.lstrip())
                if indent == active_indent - 2:
                    active_id = None
                    active_indent = None
            output.append(line)
            continue

        indent, key, value, comma, newline = match.groups()
        newline = newline or ''
        if key == 'speechText':
            line = f'{indent}"transcript": {value}{comma}{newline}'
            key = 'transcript'

        if key == 'mode' and json.loads(value.rstrip(',').strip()) == 'Listening':
            line = f'{indent}"mode": "Reading"{comma}{newline}'

        if key == 'audioId':
            if active_id is not None:
                card = cards[active_id]
                audio_id = card.get('audioId', '')
                transcript = card.get('transcript') or card.get('speechText', '')
                if audio_id:
                    linked = linked_text(audio_id, cards)
                    transcript = transcript or linked
                    if not transcript:
                        raise ValueError(f'Audio exercise has no usable transcript: {active_id}')
                    if linked and transcript != linked:
                        raise ValueError(f'Linked transcript differs from exercise: {active_id}')
                    if not card.get('speechText') and not card.get('transcript'):
                        output.append(f'{indent}"transcript": {json.dumps(transcript, ensure_ascii=False)}{comma}{newline}')
                    converted.add(active_id)
            remove_property(output, line, bool(comma))
            continue

        if key == 'recordingVoice':
            remove_property(output, line, bool(comma))
            continue

        if active_id is not None and key in ('prompt', 'context'):
            card = cards[active_id]
            field = card.get(key, '')
            if key == 'prompt' and re.search(r'listen|hear|прослуш|послуш', field, re.IGNORECASE):
                field = READ_PROMPT
            elif key == 'context' and re.search(r'послушайте и выберите, что вы услышали', field, re.IGNORECASE):
                field = 'Прочитайте текст и выберите подходящее выражение.'
            if field != card.get(key, ''):
                line = f'{indent}"{key}": {json.dumps(field, ensure_ascii=False)}{comma}{newline}'

        output.append(line)
        if active_id is not None and line.lstrip().startswith('}'):
            indent_count = len(line) - len(line.lstrip())
            if indent_count == active_indent - 2:
                active_id = None
                active_indent = None

    transformed = ''.join(output)
    json.loads(transformed)
    return transformed, len(converted), transcript_count


def migrate_files(apply_changes):
    curriculum_raw, curriculum = load_json(CURRICULUM_PATH)
    missions_raw, missions = load_json(MISSION_PATH)
    stories_raw, stories = load_json(STORY_PATH)
    cards = {card['id']: card for unit in curriculum.get('units', []) for card in unit.get('exercises', [])}
    transformed_curriculum, converted, transcript_count = transform_json_text(curriculum_raw, cards)
    transformed_missions, _, _ = transform_json_text(missions_raw)
    transformed_stories, _, _ = transform_json_text(stories_raw)
    serialized = (
        (CURRICULUM_PATH, transformed_curriculum),
        (MISSION_PATH, transformed_missions),
        (STORY_PATH, transformed_stories)
    )

    for path, text in serialized:
        if any_audio_fields(json.loads(text)):
            raise ValueError(f'Audio metadata remains after conversion in {path}')

    if apply_changes:
        for path, text in serialized:
            with path.open('w', encoding='utf-8', newline='') as stream:
                stream.write(text)

    action = 'Updated' if apply_changes else 'Would update'
    print(f'{action} curriculum transcripts: {transcript_count}; audio-linked exercise IDs converted: {converted}')
    print(f'{action} mission/story resources: {len(serialized) - 1}')


def any_audio_fields(value):
    if isinstance(value, dict):
        return bool(AUDIO_KEYS.intersection(value)) or any(any_audio_fields(item) for item in value.values())
    if isinstance(value, list):
        return any(any_audio_fields(item) for item in value)
    return False


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--apply', action='store_true')
    args = parser.parse_args()
    migrate_files(args.apply)


if __name__ == '__main__':
    main()