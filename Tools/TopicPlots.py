import re

RECURRING_CHARACTERS = ('Maya', 'Sam', 'Leo', 'Anna', 'Tom', 'Ben')
MINIMUM_CAST = 3
MINIMUM_SCENES = 6

PLOTS = {
    'a1.introductions': 'Who will show Ben around the community centre?',
    'a2.past-continuous': 'Who left a box without a name at the door?',
    'a2.delays-luggage': 'Will the suitcase with the present for Leo be found in time?',
    'a2.choosing-flat': 'What does the music in the advert for Flat B mean?',
    'a2.invitations': 'Why is everybody busy on Friday?',
    'a2.health-advice': 'Who will be well enough for the Sunday walk?',
    'a2.video-calls': 'Who is Guest 7?',
}


def is_plot_scene(card):
    return bool(card.get('dialogue') or card.get('transcript')) or card['prompt'].startswith('Прочитайте')


def characters_in(card):
    text = ' '.join(card.get(key, '') for key in ('context', 'dialogue', 'transcript'))
    return {name for name in RECURRING_CHARACTERS if re.search(rf'\b{name}\b', text)}


def plot_problems(unit):
    scenes = [card for card in unit['exercises'] if is_plot_scene(card)]
    if len(scenes) < MINIMUM_SCENES:
        return [f'Plot needs at least {MINIMUM_SCENES} scenes: {unit["id"]}']
    problems = [f'Plot scene without a recurring character: {card["id"]}' for card in scenes if not characters_in(card)]
    if len(set().union(*map(characters_in, scenes))) < MINIMUM_CAST:
        problems.append(f'Plot needs at least {MINIMUM_CAST} recurring characters: {unit["id"]}')
    if not scenes[-1].get('dialogue'):
        problems.append(f'Plot must end in a dialogue: {scenes[-1]["id"]}')
    return problems
