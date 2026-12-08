import re

DISTRACTORS = {
    'a1.introductions.09': ['do', 'is'],
    'a1.introductions.10': ['met'],
    'a1.numbers-money.05': ['many', 'are'],
    'a1.numbers-money.06': ['in'],
    'a1.numbers-money.07': ['cost', 'twelve'],
    'a1.question-words.05': ['does'],
    'a1.question-words.06': ['is', 'do'],
    'a1.question-words.07': ['are', 'you'],
    'a1.routines.09': ['on', 'in'],
    'a1.routines.10': ["don't", 'works'],
    'a1.routines.11': ['does', 'starts'],
    'a1.services.10': ['an', 'has'],
    'a1.services.11': ['many', 'are'],
    'a1.bus-stop.02': ['do', 'goes'],
    'a1.bus-stop.12': ['are', 'does'],
    'a1.bus-vocabulary.05': ['are', 'an'],
    'a1.bus-vocabulary.06': ['in', 'goes'],
    'a1.public-transport-actions.05': ['break', 'broken'],
    'a1.public-transport-actions.06': ['slowly', 'to'],
    'a1.shop-size.02': ['in', 'off'],
    'a1.shop-size.10': ['does', 'these'],
    'a1.shop-size.11': ['is', 'much'],
    'a1.shop-size.12': ['takes', 'taking'],
    'a1.opening-hours.02': ['do', 'opens'],
    'a1.opening-hours.10': ['do', 'closes'],
    'a1.opening-hours.11': ['are', 'at'],
    'a1.opening-hours.12': ['are', 'in'],
    'a1.dates-and-days.05': ['are', 'dates'],
    'a1.dates-and-days.06': ['on', 'at'],
    'a1.dates-and-days.07': ['in', 'at'],
    'a1.room-viewing.02': ['are', 'an'],
    'a1.room-viewing.10': ['are', 'on'],
    'a1.room-viewing.11': ['is', 'bed'],
    'a1.room-viewing.12': ["aren't", 'an'],
    'a1.contact-details.02': ['do', 'repeats'],
    'a1.contact-details.10': ['you', 'numbers'],
    'a1.contact-details.11': ['you', 'has'],
    'a1.contact-details.12': ['needs', 'an'],
    'a1.health-basics.05': ['has', 'an'],
    'a1.health-basics.06': ['are', 'matters'],
    'a1.health-basics.07': ['to', 'resting'],
    'a1.meet-up.02': ['to', 'meeting'],
    'a1.meet-up.10': ['to', 'on'],
    'a1.meet-up.11': ['are', 'meets'],
    'a1.meet-up.12': ['are', 'at'],
    'a1.weekend-hobbies.02': ['read', 'reads'],
    'a1.weekend-hobbies.10': ['swims', 'to'],
    'a1.weekend-hobbies.11': ['watch', 'watches'],
    'a1.weekend-hobbies.12': ['does', 'on'],
    'a1.weather-clothes.05': ['are', 'how'],
    'a1.weather-clothes.06': ['are', 'in'],
    'a1.weather-clothes.07': ['has', 'an'],
    'a1.everyday-words.05': ['is', 'going'],
    'a1.everyday-words.06': ['are', 'much'],
    'a1.family-people.05': ['is', 'years'],
    'a1.family-people.06': ['are', 'mine'],
    'a1.family-people.07': ['has', 'brother'],
    'a1.everyday-expressions.05': ['is', 'do'],
    'a1.everyday-expressions.06': ['has', 'an'],
    'a1.everyday-phrasal.05': ['on', 'wakes'],
    'a1.everyday-phrasal.06': ['eats', 'ate'],
    'a1.home-essentials.05': ['are', 'soaps'],
    'a1.home-essentials.06': ['is', 'at'],
    'a1.ordering-food.05': ['are', 'these'],
    'a1.ordering-food.06': ['a', 'has'],
    'a1.food-shopping.05': ['an', 'apple'],
    'a1.food-shopping.06': ['many', 'are'],
    'a1.food-shopping.07': ['needs', 'an'],
    'a1.getting-around.05': ['is', 'lose'],
    'a1.getting-around.06': ['goes', 'in'],
    'a1.workplace.05': ['do', 'helps'],
    'a1.workplace.06': ['needs', 'an'],
    'a1.workplace.07': ['are', 'meet'],
    'a1.work-messages.05': ['sent', 'sends'],
    'a1.work-messages.06': ['replies', 'replied'],
    'a1.work-messages.07': ['was', 'in'],
    'a1.classroom.05': ['do', 'means'],
    'a1.classroom.06': ['does', 'spells'],
    'a1.classroom.07': ['has', 'an'],
}


def word(value):
    return re.sub(r"^[^\w']+|[^\w']+$", '', value.replace('’', "'")).lower()


def add_tile_distractors(units):
    pending = set(DISTRACTORS)
    for unit in units:
        for card in unit['exercises']:
            if card['id'] not in DISTRACTORS:
                continue
            assert unit['level'] == 'A1' and card.get('tokens'), card['id']
            pending.discard(card['id'])
            card['distractors'] = list(DISTRACTORS[card['id']])
    assert not pending, sorted(pending)
