LEVELS = ('A1', 'A2', 'B1', 'B2', 'C1')

BUDGET = {
    'A1': dict(units=28, lexical=500, skill_grammar=672, recordings=56, writing_words=(20, 40)),
    'A2': dict(units=28, lexical=700, skill_grammar=672, recordings=56, writing_words=(50, 90)),
    'B1': dict(units=32, lexical=1000, skill_grammar=768, recordings=96, writing_words=(100, 150)),
    'B2': dict(units=36, lexical=1100, skill_grammar=864, recordings=108, writing_words=(150, 220)),
    'C1': dict(units=24, lexical=1200, skill_grammar=576, recordings=96, writing_words=(250, 320)),
}

SKILL_GRAMMAR_PER_UNIT = 24

TEMPLATE_UNITS = (
    'a1.bus-stop', 'a1.introductions', 'a1.routines', 'a1.services', 'a1.room-viewing', 'a1.shop-size',
    'a1.weekend-hobbies', 'a1.opening-hours', 'a1.contact-details', 'a1.meet-up', 'a1.workplace',
    'a1.work-messages', 'a1.classroom', 'a1.dates-and-days', 'a1.food-shopping', 'a1.health-basics',
    'a1.numbers-money', 'a1.family-people', 'a1.weather-clothes', 'a1.question-words',
    'a2.past', 'a2.plans', 'a2.experience', 'a2.last-weekend', 'a2.past-continuous', 'a2.conversation',
    'a2.delivery-update', 'a2.change-booking', 'a2.return-item', 'a2.during-outage', 'a2.packing',
    'a2.technical-help', 'a2.invitations', 'a2.delays-luggage', 'a2.choosing-flat', 'a2.progress-update',
    'a2.health-advice', 'a2.video-calls',
    'b1.video-support', 'b2.meeting-actions', 'b1.troubleshooting', 'b2.professional-correspondence',
    'b1.learning-progress', 'b2.presentation-brief',
)

CLUSTERS = {
    'A1': (('Identity and introductions', 4), ('Routines and time', 3), ('Food and shopping', 5),
           ('Places, directions and transport', 4), ('Home and family', 4), ('Work and study', 3),
           ('Health and services', 2), ('Free time', 3)),
    'A2': (('Past experiences', 4), ('Plans and arrangements', 4), ('Travel problems', 4),
           ('Appointments and services', 4), ('Home and housing', 3), ('Work updates and messages', 4),
           ('Health', 2), ('Technology help', 3)),
    'B1': (('Projects and workplace', 5), ('Explaining and troubleshooting', 5), ('Opinions and discussion', 4),
           ('Correspondence', 4), ('Travel and service problems', 3), ('Narrating events', 4),
           ('Learning and study', 3), ('Media and technology', 4)),
    'B2': (('Meetings', 5), ('Negotiation and decisions', 5), ('Technical discussion', 5),
           ('Longer articles and arguments', 5), ('Reports and recommendations', 4),
           ('Professional correspondence', 4), ('Interviews and presentations', 4),
           ('Mediation and summaries', 4)),
    'C1': (('Professional writing', 4), ('Complex talks and lectures', 4), ('Source synthesis', 4),
           ('Implied meaning and tone', 3), ('Hedging and emphasis', 3), ('Register shifts', 3),
           ('Discussion and objections', 3)),
}

LEXICAL_LESSONS = (
    'a1.bus-vocabulary', 'a1.public-transport-actions', 'a1.everyday-words', 'a1.everyday-expressions',
    'a1.everyday-phrasal', 'a1.home-essentials', 'a1.ordering-food', 'a1.getting-around',
    'a2.health-visit', 'a2.service-desk', 'a2.travel-changes', 'a2.word-use', 'a2.word-choice',
    'a2.phrasal-morning', 'a2.everyday-words', 'a2.everyday-expressions', 'a2.everyday-phrasal',
    'a2.forms-and-changes',
)

ANATOMY = (
    ('input', 'Input: dialogue, reading or recording'),
    ('explanation', 'Russian explanation with examples'),
    ('guided', 'Guided practice: choice or assembly'),
    ('recall', 'Typed recall: cloze, translation or correction'),
    ('writing', 'Written production'),
    ('speaking', 'Guided spoken reply'),
    ('lexical', 'Lexical targets with typed recall'),
    ('review', 'Alternate review situation'),
    ('descriptors', 'CEFR descriptor links'),
    ('transfer', 'Transfer task'),
)

NOT_MODELLED = (
    'Native recording review and licensed source metadata',
)


def validate_plan():
    for level in LEVELS:
        budget = BUDGET[level]
        assert sum(count for _, count in CLUSTERS[level]) == budget['units'], f'Cluster mismatch: {level}'
        assert budget['skill_grammar'] == budget['units'] * SKILL_GRAMMAR_PER_UNIT, f'Budget mismatch: {level}'
    assert sum(b['units'] for b in BUDGET.values()) == 148
    assert sum(b['lexical'] for b in BUDGET.values()) == 4500
    assert sum(b['skill_grammar'] for b in BUDGET.values()) == 3552
    assert sum(b['recordings'] for b in BUDGET.values()) == 412


validate_plan()
