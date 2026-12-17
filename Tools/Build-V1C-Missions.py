import json
from pathlib import Path


ROOT = Path(__file__).resolve().parents[1]
RESOURCES = ROOT / 'Assets/_Project/Content/Resources'
SKILL_CATALOG_PATH = RESOURCES / 'SkillCatalog.json'
MISSION_CONTENT_PATH = RESOURCES / 'MissionContent.json'


def build_skills():
    return [
        {
            'id': 'intent:share-opinion-with-reason',
            'kind': 'intent',
            'level': 'B1',
            'theme': 'ideas',
            'title': 'Share an opinion with a reason',
            'meaning': 'State a clear preference and support it with one relevant practical reason.',
            'tags': ['opinions', 'reasons', 'communication'],
            'prerequisites': [],
            'exposureSkillIds': [],
        },
        {
            'id': 'intent:negotiate-work-compromise',
            'kind': 'intent',
            'level': 'B2',
            'theme': 'work',
            'title': 'Negotiate a workable compromise',
            'meaning': 'Balance practical constraints by proposing a staged action and an explicit condition.',
            'tags': ['negotiation', 'conditions', 'planning'],
            'prerequisites': [],
            'exposureSkillIds': [],
        },
        {
            'id': 'intent:summarize-agreed-actions',
            'kind': 'intent',
            'level': 'B2',
            'theme': 'work',
            'title': 'Summarize agreed actions',
            'meaning': 'Summarize a confirmed decision, owners and deadlines without adding commitments.',
            'tags': ['meetings', 'summaries', 'follow-up'],
            'prerequisites': [],
            'exposureSkillIds': [],
        },
    ]


def response_node(node_id, npc_line, learner_prompt, hint, fallback, destination, skill_id, responses):
    return {
        'id': node_id,
        'npcLine': npc_line,
        'learnerPrompt': learner_prompt,
        'hint': hint,
        'fallbackNodeId': fallback,
        'transitions': [
            {
                'intentId': skill_id,
                'nextNodeId': destination,
                'responseAlternatives': responses,
            }
        ],
    }


def mission_entry(mission_id, goal, role, introduction, context_id, start_node_id,
                  final_node_id, skill_id, estimated_seconds, nodes, transfer_variant_id):
    return {
        'mission': {
            'id': mission_id,
            'contentVersion': 'mission-graph-v1',
            'goal': goal,
            'role': role,
            'introduction': introduction,
            'contextId': context_id,
            'startNodeId': start_node_id,
            'finalNodeId': final_node_id,
            'primarySkillIds': [skill_id],
            'estimatedSeconds': estimated_seconds,
            'nodes': nodes,
        },
        'transferVariantId': transfer_variant_id,
        'status': 'reviewed',
    }


def transfer_lesson(lesson_id, title, goal, introduction, model_phrase, skill_id, level, theme,
                    variant_id, context_id, prompt, context, hint, explanation, answers):
    return {
        'id': lesson_id,
        'title': title,
        'goal': goal,
        'introduction': introduction,
        'modelPhrase': model_phrase,
        'skillIds': [skill_id],
        'level': level,
        'theme': theme,
        'legacyLessonNumber': 0,
        'isLegacy': False,
        'variants': [
            {
                'id': variant_id,
                'primarySkillId': skill_id,
                'exposureSkillIds': [],
                'contextId': context_id,
                'lessonId': lesson_id,
                'mode': 'TypedRecall',
                'difficulty': 2,
                'stage': 'use',
                'estimatedSeconds': 60,
                'answers': answers,
                'intentAlternatives': [],
                'audioId': '',
                'prompt': prompt,
                'context': context,
                'hint': hint,
                'explanation': explanation,
                'alternateContext': '',
                'alternateHint': '',
                'alternateExplanation': '',
                'options': [],
                'tokens': [],
                'distractors': [],
                'pairs': [],
                'dialogue': '',
                'speechText': '',
                'recordingVoice': '',
                'vocabularyTerm': '',
                'vocabularyMeaning': '',
                'vocabularyKind': '',
                'status': 'reviewed',
                'legacySenseId': '',
                'legacyTransferIntent': False,
                'isLegacy': False,
            }
        ],
    }


def build_entries():
    opinion_skill = 'intent:share-opinion-with-reason'
    compromise_skill = 'intent:negotiate-work-compromise'
    recap_skill = 'intent:summarize-agreed-actions'

    opinion_mission_id = 'mission.b1.share-opinion-community-event'
    opinion_lesson_id = 'lesson.community-garden-tool-choice-transfer'
    opinion_variant_id = 'variant.v1c-community-garden-opinion-transfer'
    opinion_nodes = [
        response_node(
            'event-choice',
            'We can start with a short book exchange or an outdoor reading hour. Which would you recommend?',
            'Выберите подходящее мероприятие и объясните выбор одной практической причиной.',
            'Начните с I think или In my view и свяжите выбор с причиной через because.',
            'event-choice-clarify', 'event-volunteers', opinion_skill,
            [
                'I think a short book exchange would be easier because the library room is already available.',
                'In my view, the book exchange is a good first event because visitors can drop in for an hour.',
            ],
        ),
        response_node(
            'event-choice-clarify',
            'What makes your choice practical for visitors?',
            'Повторите предпочтение и объясните, чем этот вариант удобен посетителям.',
            'Назовите один практический плюс, не объявляя другие варианты неправильными.',
            'event-volunteers', 'event-volunteers', opinion_skill,
            [
                'I think people can visit at different times, so it is easier to fit into a busy day.',
                'In my view, a short event is practical because visitors do not need to stay long.',
            ],
        ),
        response_node(
            'event-volunteers',
            'Most volunteers are free on Saturday morning. Does that support your choice?',
            'Скажите, поддерживает ли расписание волонтёров ваш выбор, и объясните почему.',
            'Свяжите субботнее утро с выбранным мероприятием через because.',
            'event-trial', 'event-trial', opinion_skill,
            [
                'Yes, I think it fits because the book exchange can run in the available room.',
                'It does; in my view, a morning session would work because the volunteers are free then.',
            ],
        ),
        response_node(
            'event-trial',
            'Would you recommend trying the activity once before planning a regular schedule?',
            'Скажите, стоит ли провести одну пробную встречу, и назовите причину.',
            'Выразите мнение о пробном мероприятии и объясните, что оно позволит проверить.',
            'event-finished', 'event-finished', opinion_skill,
            [
                'I think a one-day trial is sensible because it lets us check interest before setting more dates.',
                'In my view, we should try it once because the volunteers can see how the event works.',
            ],
        ),
        {'id': 'event-finished', 'npcLine': 'Thanks. I will suggest a short Saturday trial to the volunteer group.'},
    ]
    opinion_entry = mission_entry(
        opinion_mission_id,
        'Выразите мнение о районном мероприятии и обоснуйте практический выбор.',
        'Maya · координатор библиотеки',
        'The library can host a short book exchange or an outdoor reading hour. Recommend a practical first event and explain why it suits the volunteers and visitors.',
        'community.library.weekend-activity',
        'event-choice', 'event-finished', opinion_skill, 150, opinion_nodes,
        opinion_variant_id,
    )
    opinion_transfer = transfer_lesson(
        opinion_lesson_id,
        'Выбрать полезное улучшение для общественного сада',
        'Объяснить практическое предпочтение в новом общественном контексте.',
        'The community garden can add a shared tool shelf or a watering chart. Recommend one small improvement and explain its practical value.',
        'I think a shared tool shelf would help because everyone can return tools to one place.',
        opinion_skill, 'B1', 'ideas', opinion_variant_id,
        'community.garden.shared-tools',
        'Выберите одно улучшение для сада и объясните выбор одной практической причиной.',
        'Участники общественного сада выбирают способ организовать общие инструменты.',
        'Используйте I think или In my view и назовите причину через because.',
        'Это новая ситуация для применения мнения с практической причиной; засчитываются только авторские модели.',
        [
            'I think a shared tool shelf would help because everyone can return tools to one place.',
            'In my view, a watering chart is useful because members can see when the plants were last watered.',
        ],
    )

    compromise_mission_id = 'mission.b2.release-update-compromise'
    compromise_lesson_id = 'lesson.support-desk-coverage-transfer'
    compromise_variant_id = 'variant.v1c-support-desk-compromise-transfer'
    compromise_nodes = [
        response_node(
            'release-update',
            'The client needs an update on Thursday, but testing will finish on Friday. What could we send on Thursday?',
            'Предложите промежуточный статус, сохранив время для завершения проверки.',
            'Разделите краткое обновление и проверенную версию на два шага.',
            'release-clarify', 'release-checks', compromise_skill,
            [
                'We could send a brief progress note on Thursday and deliver the tested package on Friday.',
                'I suggest a short status update on Thursday, provided that we keep Friday for the completed checks.',
            ],
        ),
        response_node(
            'release-clarify',
            'The project lead needs a date for the final file. How could we preserve both the update and the checks?',
            'Уточните компромисс так, чтобы клиент получил новость, а проверка осталась в плане.',
            'Назовите промежуточное действие и конкретный срок для финального файла.',
            'release-checks', 'release-checks', compromise_skill,
            [
                'We could share what is ready on Thursday, as long as the final file goes out after Friday’s checks.',
                'A brief update on Thursday would work if we keep the full test before sending the final file.',
            ],
        ),
        response_node(
            'release-checks',
            'What condition should be met before the final package goes out?',
            'Назовите условие отправки финального пакета.',
            'Используйте as long as или provided that и назовите завершённую проверку.',
            'release-confirm', 'release-confirm', compromise_skill,
            [
                'We can send the final package on Friday, provided that the checks are complete.',
                'The Friday delivery is workable as long as the test results are clear.',
            ],
        ),
        response_node(
            'release-confirm',
            'Would it help to tell the client what is complete now and reserve the rest for Friday?',
            'Подтвердите компромисс и повторите условие для окончательной отправки.',
            'Согласуйте раннее обновление и проверенный итог без преждевременного обещания.',
            'release-finished', 'release-finished', compromise_skill,
            [
                'Yes, we can send the status Thursday and the final package Friday if testing is complete.',
                'That works, provided that we describe Thursday’s message as a progress update.',
            ],
        ),
        {'id': 'release-finished', 'npcLine': 'That plan gives the client an update while keeping the agreed time for checks.'},
    ]
    compromise_entry = mission_entry(
        compromise_mission_id,
        'Согласуйте промежуточное обновление и условие отправки проверенного результата.',
        'Nadia · руководитель проекта',
        'The client needs an update on Thursday, while the final package needs checks through Friday. Propose a plan that communicates progress without presenting an untested result as complete.',
        'work.release.status-and-testing',
        'release-update', 'release-finished', compromise_skill, 165, compromise_nodes,
        compromise_variant_id,
    )
    compromise_transfer = transfer_lesson(
        compromise_lesson_id,
        'Согласовать план дежурств службы поддержки',
        'Предложить поэтапный план покрытия смен с явным условием.',
        'The support desk needs to publish Monday coverage today, but the full rota depends on two availability checks. Suggest a workable staged plan.',
        'We could publish Monday’s confirmed cover today and share the full rota once everyone has confirmed availability.',
        compromise_skill, 'B2', 'work', compromise_variant_id,
        'work.support-desk.coverage-plan',
        'Предложите, как опубликовать подтверждённую часть расписания сейчас, а остальное после проверки доступности.',
        'Команда поддержки согласует расписание дежурств на ближайшую неделю.',
        'Разделите подтверждённую смену и полный график; укажите условие для второго шага.',
        'Новый контекст сохраняет принцип компромисса, но меняет задачу и проверяемые условия.',
        [
            'We could publish Monday’s confirmed cover today and share the full rota once everyone has confirmed availability.',
            'How about posting the fixed morning shift now and adding the remaining slots after the team checks coverage?',
        ],
    )

    recap_mission_id = 'mission.b2.service-review-action-recap'
    recap_lesson_id = 'lesson.office-move-action-recap-transfer'
    recap_variant_id = 'variant.v1c-office-move-action-recap-transfer'
    recap_nodes = [
        response_node(
            'review-recap',
            'We will keep the fortnightly service review. Lee will check the revised booking flow by Friday, and Nora will send the updated notes on Monday. Could you recap the plan?',
            'Кратко повторите решение, ответственных и сроки.',
            'Включите принятое решение, задачу Lee до пятницы и задачу Nora до понедельника.',
            'review-owners', 'review-next-step', recap_skill,
            [
                'We agreed to keep the fortnightly review. Lee will check the booking flow by Friday, and Nora will send the notes on Monday.',
                'The review stays fortnightly; Lee checks the revised flow by Friday, and Nora shares the updated notes on Monday.',
            ],
        ),
        response_node(
            'review-owners',
            'Could you include both owners and their deadlines?',
            'Уточните, кто выполняет каждую задачу и к какому сроку.',
            'Свяжите Lee с проверкой до пятницы, а Nora — с заметками до понедельника.',
            'review-next-step', 'review-next-step', recap_skill,
            [
                'Lee owns the booking-flow check by Friday; Nora will send the notes by Monday.',
                'Lee will finish the flow check on Friday, and Nora is responsible for Monday’s notes.',
            ],
        ),
        response_node(
            'review-next-step',
            'What should happen after Lee completes the check?',
            'Объясните, как проверка связана со следующим действием.',
            'Скажите, что Nora отправит обновлённые заметки после или к понедельнику.',
            'review-confirm', 'review-confirm', recap_skill,
            [
                'After Lee checks the flow, Nora will send the updated notes by Monday.',
                'Lee’s check is due Friday, and Nora will share the revised notes on Monday.',
            ],
        ),
        response_node(
            'review-confirm',
            'Please give me the short version I can post to the team.',
            'Составьте итог для команды, не добавляя новых задач.',
            'Повторите решение, владельцев действий и сроки из обсуждения.',
            'review-finished', 'review-finished', recap_skill,
            [
                'We will keep the fortnightly review. Lee checks the booking flow by Friday, and Nora sends the notes by Monday.',
                'The review remains fortnightly; Lee completes the check Friday, and Nora posts the update Monday.',
            ],
        ),
        {'id': 'review-finished', 'npcLine': 'Thanks. I will share that recap with the team.'},
    ]
    recap_entry = mission_entry(
        recap_mission_id,
        'Подведите итог обсуждения, указав решение, ответственных и сроки.',
        'Sam · координатор команды',
        'A team has agreed to keep a fortnightly service review. Lee will check the revised booking flow by Friday, and Nora will send updated notes on Monday. Summarize only the agreed actions.',
        'work.service-review.follow-up',
        'review-recap', 'review-finished', recap_skill, 165, recap_nodes,
        recap_variant_id,
    )
    recap_transfer = transfer_lesson(
        recap_lesson_id,
        'Подвести итог плана переезда офиса',
        'Кратко зафиксировать решение, ответственных и сроки в новом рабочем контексте.',
        'The office team has agreed to keep the current desk layout. Elena will check delivery access by Monday, and Sam will send the updated floor plan by Wednesday. Write a short recap.',
        'We agreed to keep the current layout. Elena will check delivery access by Monday, and Sam will send the floor plan by Wednesday.',
        recap_skill, 'B2', 'work', recap_variant_id,
        'work.office-move.action-list',
        'Подведите итог плана переезда: повторите решение, действия Elena и Sam и сроки.',
        'Команда готовит переезд офиса и фиксирует задачи по плану помещения.',
        'Не добавляйте новые обещания: укажите согласованное решение, владельцев и их сроки.',
        'Перенесите навык резюме договорённостей в отдельный сценарий с другими участниками и действиями.',
        [
            'We agreed to keep the current layout. Elena will check delivery access by Monday, and Sam will send the floor plan by Wednesday.',
            'The layout stays the same; Elena checks delivery access Monday, and Sam shares the revised plan by Wednesday.',
        ],
    )

    return [opinion_entry, compromise_entry, recap_entry], [opinion_transfer, compromise_transfer, recap_transfer]


def append_json_objects(text, values, array_end_marker, existing_ids, id_getter, label):
    value_ids = [id_getter(value) for value in values]
    if len(value_ids) != len(set(value_ids)):
        raise ValueError(f'New {label} contain duplicate IDs')
    present = set(existing_ids).intersection(value_ids)
    if present and present != set(value_ids):
        raise ValueError(f'Content contains only part of the V1C {label} set')
    if present:
        return text, False

    insertion = text.rfind(array_end_marker)
    if insertion < 0:
        raise ValueError(f'Cannot locate the {label} insertion point')
    serialized = [
        '\n'.join('    ' + line for line in json.dumps(value, ensure_ascii=False, indent=2).splitlines())
        for value in values
    ]
    updated = text[:insertion].rstrip() + ',\n' + ',\n'.join(serialized) + text[insertion:]
    return updated, True


def build():
    skills = build_skills()
    entries, transfers = build_entries()

    skill_text = SKILL_CATALOG_PATH.read_text(encoding='utf-8')
    skill_data = json.loads(skill_text)
    skill_ids = [skill['id'] for skill in skill_data['skills']]
    if len(skill_ids) != len(set(skill_ids)):
        raise ValueError('Existing skill catalog contains duplicate IDs')
    skill_text, changed_skills = append_json_objects(
        skill_text,
        skills,
        '\n  ]\n}',
        skill_ids,
        lambda value: value['id'],
        'skill IDs',
    )

    mission_text = MISSION_CONTENT_PATH.read_text(encoding='utf-8')
    mission_data = json.loads(mission_text)
    mission_ids = [entry['mission']['id'] for entry in mission_data['entries']]
    lesson_ids = [lesson['id'] for lesson in mission_data['transferLessons']]
    if len(mission_ids) != len(set(mission_ids)) or len(lesson_ids) != len(set(lesson_ids)):
        raise ValueError('Existing mission content contains duplicate IDs')

    mission_text, changed_entries = append_json_objects(
        mission_text,
        entries,
        '\n  ],\n  "transferLessons": [',
        mission_ids,
        lambda value: value['mission']['id'],
        'mission IDs',
    )
    mission_text, changed_transfers = append_json_objects(
        mission_text,
        transfers,
        '\n  ]\n}',
        lesson_ids,
        lambda value: value['id'],
        'transfer lesson IDs',
    )

    json.loads(skill_text)
    json.loads(mission_text)
    if changed_skills:
        SKILL_CATALOG_PATH.write_text(skill_text, encoding='utf-8')
    if changed_entries or changed_transfers:
        MISSION_CONTENT_PATH.write_text(mission_text, encoding='utf-8')
    return sum((changed_skills, changed_entries, changed_transfers))


if __name__ == '__main__':
    changed = build()
    print(f'Updated {changed} V1C mission content collections.')