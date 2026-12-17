import json
import re
from pathlib import Path


ROOT = Path(__file__).resolve().parents[1]
RESOURCES = ROOT / 'Assets/_Project/Content/Resources'
SKILL_CATALOG_PATH = RESOURCES / 'SkillCatalog.json'
MISSION_CONTENT_PATH = RESOURCES / 'MissionContent.json'


def build_skills():
    return [
        {
            'id': 'intent:compare-practical-options',
            'kind': 'intent',
            'level': 'B2',
            'theme': 'work',
            'title': 'Compare practical options',
            'meaning': 'Weigh options against the needs and constraints of a specific situation.',
            'tags': ['trade-offs', 'recommendations', 'constraints'],
            'prerequisites': [],
            'exposureSkillIds': [],
        },
        {
            'id': 'intent:respond-to-review-feedback',
            'kind': 'intent',
            'level': 'B2',
            'theme': 'tech',
            'title': 'Respond to review feedback',
            'meaning': 'Clarify a review concern, propose a bounded change and name a relevant check.',
            'tags': ['code-review', 'feedback', 'testing'],
            'prerequisites': [],
            'exposureSkillIds': [],
        },
        {
            'id': 'intent:disagree-with-evidence',
            'kind': 'intent',
            'level': 'B2',
            'theme': 'work',
            'title': 'Disagree constructively with evidence',
            'meaning': 'State a qualified concern, identify the evidence limit and suggest a proportionate next step.',
            'tags': ['disagreement', 'evidence', 'next-steps'],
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


def mission_entry(mission_id, goal, role, introduction, context_id, skill_id,
                  estimated_seconds, nodes, transfer_variant_id):
    return {
        'mission': {
            'id': mission_id,
            'contentVersion': 'mission-graph-v1',
            'goal': goal,
            'role': role,
            'introduction': introduction,
            'contextId': context_id,
            'startNodeId': nodes[0]['id'],
            'finalNodeId': nodes[-1]['id'],
            'primarySkillIds': [skill_id],
            'estimatedSeconds': estimated_seconds,
            'nodes': nodes,
        },
        'transferVariantId': transfer_variant_id,
        'status': 'reviewed',
    }


def transfer_lesson(lesson_id, title, goal, introduction, model_phrase, skill_id,
                    variant_id, context_id, prompt, context, hint, explanation, answers):
    return {
        'id': lesson_id,
        'title': title,
        'goal': goal,
        'introduction': introduction,
        'modelPhrase': model_phrase,
        'skillIds': [skill_id],
        'level': 'B2',
        'theme': 'work',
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
    tradeoff_skill = 'intent:compare-practical-options'
    review_skill = 'intent:respond-to-review-feedback'
    disagreement_skill = 'intent:disagree-with-evidence'

    tradeoff_variant_id = 'variant.v1d-shared-report-options-transfer'
    tradeoff_nodes = [
        response_node(
            'report-needs',
            'Managers want a short summary, while operations needs to filter the monthly totals. What would you recommend?',
            'Сопоставьте краткий обзор и фильтрацию данных, учитывая задачи обеих групп.',
            'Предложите краткий PDF и CSV для разных задач, сохранив один источник данных.',
            'report-clarify', 'report-maintenance', tradeoff_skill,
            [
                'We could provide a short PDF summary for managers and a CSV for operations to filter the totals.',
                'A PDF is easy to scan, whereas a CSV lets the operations team filter the monthly figures.',
            ],
        ),
        response_node(
            'report-clarify',
            'Would that mean maintaining the figures in two separate places?',
            'Уточните, как использовать два формата без дублирования источника данных.',
            'Скажите, что оба формата создаются из сохранённых данных.',
            'report-maintenance', 'report-maintenance', tradeoff_skill,
            [
                'No. The reporting tool can create both formats from the same saved data.',
                'We can use one saved data source to produce both the summary and the CSV.',
            ],
        ),
        response_node(
            'report-maintenance',
            'How could we check that this approach works before changing the regular report?',
            'Предложите ограниченную проверку на одном отчётном периоде.',
            'Используйте прошлый месяц и проверьте обе задачи до постоянного изменения.',
            'report-confirm', 'report-confirm', tradeoff_skill,
            [
                'We could try it with last month’s figures and check that both groups can use their format.',
                'Let’s test one month first and ask managers and operations to review their respective outputs.',
            ],
        ),
        response_node(
            'report-confirm',
            'What should operations check during the trial?',
            'Назовите полезную проверку для команды, которой нужны фильтруемые цифры.',
            'Укажите фильтрацию итогов по месяцу или команде.',
            'report-finished', 'report-finished', tradeoff_skill,
            [
                'They should check whether the CSV makes it easy to filter totals by month and team.',
                'Operations can test filtering the monthly figures by team before we settle on the format.',
            ],
        ),
        {'id': 'report-finished', 'npcLine': 'Good. We can compare both outputs before changing the regular process.'},
    ]
    tradeoff_entry = mission_entry(
        'mission.b2.shared-report-options',
        'Сопоставьте разные требования к рабочему отчёту и предложите проверяемый вариант.',
        'Maya · координатор отчётности',
        'Managers want a short summary, while operations needs to filter monthly totals. The reporting tool can create a PDF and CSV from the same saved data. Recommend an approach and a small trial.',
        'work.monthly-report-formats', tradeoff_skill, 150, tradeoff_nodes, tradeoff_variant_id,
    )
    tradeoff_transfer = transfer_lesson(
        'lesson.community-centre-notice-options-transfer',
        'Сопоставить форматы расписания общественного центра',
        'Учесть удобство посетителей и организаторов при выборе двух форматов.',
        'A community centre needs a notice visitors can read on site and a schedule organisers can update. The shared schedule is already the single source for changes. Recommend a practical combination.',
        'A short printed notice would be easy to read on site, while the shared schedule would let organisers check updates without keeping two versions.',
        tradeoff_skill, tradeoff_variant_id, 'community.centre.notice-formats',
        'Предложите сочетание форматов для посетителей и организаторов, не создавая два источника обновлений.',
        'Общественный центр размещает расписание занятий и сообщает об изменениях.',
        'Сопоставьте краткое объявление с общим расписанием, которое организаторы могут обновлять.',
        'Это новая ситуация для сопоставления требований к разным форматам.',
        [
            'A short printed notice would be easy to read on site, while the shared schedule would let organisers check updates without keeping two versions.',
            'We could display a concise notice for visitors and keep the shared schedule as the single place for updates.',
        ],
    )

    review_variant_id = 'variant.v1d-event-guide-review-transfer'
    review_nodes = [
        response_node(
            'review-comment',
            'The review notes that an empty date filter shows a blank page. How would you address it?',
            'Ответьте на замечание: назовите конкретное состояние и ограниченную правку.',
            'Предложите понятное сообщение для пустого поля и отдельную проверку.',
            'review-clarify', 'review-scope', review_skill,
            [
                'I would add a clear message for an empty date filter and test that case separately.',
                'Could we explain the empty filter and add a focused test before merging?',
            ],
        ),
        response_node(
            'review-clarify',
            'Should an empty filter be treated like a search with no matching records?',
            'Уточните, что это два разных состояния с отдельными сообщениями.',
            'Не смешивайте отсутствие значения с отсутствием результатов поиска.',
            'review-scope', 'review-scope', review_skill,
            [
                'No. The empty filter needs its own prompt; a completed search with no matches should keep its no-results message.',
                'They are different cases, so I would keep a separate message for an empty filter and for no matches.',
            ],
        ),
        response_node(
            'review-scope',
            'Do you plan to change the whole report screen as part of this fix?',
            'Ограничьте ответ замечанием о пустом фильтре.',
            'Скажите, что правка касается только пустого значения и его отображения.',
            'review-confirm', 'review-confirm', review_skill,
            [
                'No. I would keep this change to the empty-filter state and leave the rest of the report unchanged.',
                'I will limit the change to explaining an empty date filter, rather than refactoring the whole screen.',
            ],
        ),
        response_node(
            'review-confirm',
            'What check would show that the change works?',
            'Назовите отдельный тест для пустого фильтра и запроса без совпадений.',
            'Проверьте оба состояния отдельно.',
            'review-finished', 'review-finished', review_skill,
            [
                'I will test the empty filter and a search with no matching records as two separate cases.',
                'The test should confirm that the empty-filter prompt differs from the no-results message.',
            ],
        ),
        {'id': 'review-finished', 'npcLine': 'That keeps the fix focused and makes the expected behavior clear.'},
    ]
    review_entry = mission_entry(
        'mission.b2.empty-filter-code-review',
        'Обсудите комментарий code review и согласуйте ограниченную правку с проверкой.',
        'Sam · инженер-ревьюер',
        'A report page displays a blank screen when the date filter is empty. The review asks for a clear explanation, while a search with no matching records already has a separate message. Clarify the change and its test.',
        'tech.report-filter-review', review_skill, 150, review_nodes, review_variant_id,
    )
    review_transfer = transfer_lesson(
        'lesson.event-signup-guide-review-transfer',
        'Ответить на замечание к инструкции записи',
        'Уточнить ограниченную правку инструкции и её отдельную проверку.',
        'A reviewer says that the event sign-up guide does not explain what to do when a session is full. The guide already has a separate message for cancelled sessions. Reply with a focused change and check.',
        'Thanks for pointing this out. I will add a clear step for a full session and test it separately from the cancellation message.',
        review_skill, review_variant_id, 'community.event-guide.review',
        'Ответьте на замечание: уточните шаг для полной группы и назовите отдельную проверку.',
        'Волонтёры проверяют инструкцию по записи на занятие общественного центра.',
        'Отделите полную группу от отменённого занятия и предложите проверить оба состояния.',
        'Новый контекст сохраняет ответ на конкретное замечание, но переносит его в инструкцию записи.',
        [
            'Thanks for pointing this out. I will add a clear step for a full session and test it separately from the cancellation message.',
            'Good point. I will explain what to do when a class is full and check it separately from a cancelled session.',
        ],
    )

    disagreement_variant_id = 'variant.v1d-community-trial-feedback-transfer'
    disagreement_nodes = [
        response_node(
            'release-proposal',
            'The new setup guide worked on our internal account. I think we should publish it today. What do you think?',
            'Признайте понятную цель и обозначьте, что пока проверен только внутренний аккаунт.',
            'Сошлитесь на границу проверки и не объявляйте руководство ошибочным.',
            'release-clarify', 'release-evidence', disagreement_skill,
            [
                'I see why we want to publish today, but we have only tested the guide internally so far.',
                'The internal test is encouraging, although it does not show how a first-time user will manage the access step.',
            ],
        ),
        response_node(
            'release-clarify',
            'Are you saying the guide is wrong?',
            'Уточните, что данных недостаточно для такого вывода.',
            'Различите отсутствие внешней проверки и доказанную ошибку.',
            'release-evidence', 'release-evidence', disagreement_skill,
            [
                'Not necessarily. We have not tested it with a first-time user, so I cannot confirm that step yet.',
                'I am not saying it is wrong; the first-time-user check has not been done.',
            ],
        ),
        response_node(
            'release-evidence',
            'What would be a practical next step?',
            'Предложите небольшую проверку перед публикацией.',
            'Попросите одного нового пользователя выполнить шаг доступа.',
            'release-confirm', 'release-confirm', disagreement_skill,
            [
                'Could we ask one first-time user to try the access steps before we publish?',
                'I suggest one short first-time-user check so we can see whether the access step is clear.',
            ],
        ),
        response_node(
            'release-confirm',
            'When can we review that check?',
            'Назовите срок и объясните, что решение о публикации примут после проверки.',
            'Сначала проведите проверку завтра, затем вместе посмотрите результат.',
            'release-finished', 'release-finished', disagreement_skill,
            [
                'We can review the result tomorrow and decide whether the guide is ready to publish.',
                'Let’s check it with a first-time user tomorrow, then make the publication decision together.',
            ],
        ),
        {'id': 'release-finished', 'npcLine': 'That sounds reasonable. We will review the result before making the final decision.'},
    ]
    disagreement_entry = mission_entry(
        'mission.b2.setup-guide-release-review',
        'Вежливо обозначьте ограничение данных и предложите проверку до публикации.',
        'Alex · координатор документации',
        'An internal account completed the new setup guide, but no first-time user has tried it. A colleague proposes publishing today. State the evidence limit and suggest a proportionate next step.',
        'work.setup-guide.release-check', disagreement_skill, 150, disagreement_nodes,
        disagreement_variant_id,
    )
    disagreement_transfer = transfer_lesson(
        'lesson.community-signup-trial-transfer',
        'Обсудить пробный запуск записи в общественном центре',
        'Вежливо обозначить ограничение пробного результата и предложить проверку.',
        'One volunteer has used a new sign-up sheet, but first-time participants have not tried it. A coordinator wants to replace the current sheet today. Respond with a qualified concern and a small check.',
        'I see why we want to simplify the process, but one volunteer test does not show how first-time participants will use the sheet. Could we check it with one new participant first?',
        disagreement_skill, disagreement_variant_id, 'community.centre.signup-trial',
        'Ответьте на предложение заменить форму: укажите, чего не доказывает один тест, и предложите небольшую проверку.',
        'Организаторы общественного центра выбирают, когда заменить форму записи на занятия.',
        'Сошлитесь на то, что форму пробовал только волонтёр, и предложите проверить её с новым участником.',
        'Новый контекст переносит аргументированное несогласие из выпуска инструкции в запись на занятия.',
        [
            'I see why we want to simplify the process, but one volunteer test does not show how first-time participants will use the sheet. Could we check it with one new participant first?',
            'The volunteer test is useful, but we have not checked the form with a new participant yet. I suggest one short trial before replacing the current sheet.',
        ],
    )

    return (
        [tradeoff_entry, review_entry, disagreement_entry],
        [tradeoff_transfer, review_transfer, disagreement_transfer],
    )


def replace_json_objects(text, values, array_start_marker, array_end_marker, id_getter, label):
    section_start = text.find(array_start_marker)
    if section_start < 0:
        raise ValueError(f'Cannot locate the start of the {label} collection')
    section_start += len(array_start_marker)
    section_end = text.find(array_end_marker, section_start)
    if section_end < 0:
        raise ValueError(f'Cannot locate the end of the {label} collection')

    replacements = {id_getter(value): value for value in values}
    matches = list(re.finditer(r'(?m)^    \{', text[section_start:section_end]))
    changed = False
    for match in reversed(matches):
        object_start = section_start + match.start()
        existing, object_end = json.JSONDecoder().raw_decode(text, object_start + 4)
        replacement = replacements.get(id_getter(existing))
        if replacement is None:
            continue
        serialized = '\n'.join(
            '    ' + line for line in json.dumps(replacement, ensure_ascii=False, indent=2).splitlines()
        )
        if text[object_start:object_end] != serialized:
            text = text[:object_start] + serialized + text[object_end:]
            changed = True
    return text, changed


def append_json_objects(text, values, array_start_marker, array_end_marker,
                        existing_ids, id_getter, label):
    value_ids = [id_getter(value) for value in values]
    if len(value_ids) != len(set(value_ids)):
        raise ValueError(f'New {label} contain duplicate IDs')
    present = set(existing_ids).intersection(value_ids)
    if present and present != set(value_ids):
        raise ValueError(f'Content contains only part of the V1D {label} set')
    if present:
        return replace_json_objects(
            text, values, array_start_marker, array_end_marker, id_getter, label
        )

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
        '"skills": [',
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
        '"entries": [',
        '\n  ],\n  "transferLessons": [',
        mission_ids,
        lambda value: value['mission']['id'],
        'mission IDs',
    )
    mission_text, changed_transfers = append_json_objects(
        mission_text,
        transfers,
        '"transferLessons": [',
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
    print(f'Updated {changed} V1D mission content collections.')