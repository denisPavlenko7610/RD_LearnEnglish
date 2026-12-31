import copy
import importlib.util
import json
import unittest
import xml.etree.ElementTree as ET
from pathlib import Path
from runpy import run_path


ROOT = Path(__file__).resolve().parents[1]
VALIDATOR_PATH = ROOT / 'Tools/Validate-Content.py'
SPEC = importlib.util.spec_from_file_location('validate_content', VALIDATOR_PATH)
VALIDATOR = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(VALIDATOR)
from ContentLocales import LOCALES, mark_problems, merge, overlay_problems
from EnglishTextCheck import english_text_problems

BUILD = run_path(str(ROOT / 'Tools/Build-Content.py'))


def source_units(unit_ids):
    return [json.loads((ROOT / 'Content/Units' / f'{unit_id}.json').read_text(encoding='utf-8')) for unit_id in unit_ids]


class ContentValidatorFixtureTests(unittest.TestCase):
    def test_full_build_is_byte_identical_to_checked_in_catalogue(self):
        checked_in = (ROOT / 'Assets/_Project/Content/Resources/Curriculum.json').read_bytes().decode('utf-8')
        self.assertTrue(BUILD['build_text']() == checked_in.replace('\r\n', '\n'),
                        'Content sources differ from the checked-in catalogue')

    def test_rebuilt_catalogue_cannot_drop_published_exercise(self):
        published = {'units': [{'id': 'sample', 'exercises': [{'id': 'sample.01'}, {'id': 'sample.02'}]}]}
        rebuilt = {'units': [{'id': 'sample', 'exercises': [{'id': 'sample.01'}]}]}
        self.assertEqual(BUILD['lost_exercise_ids'](published, rebuilt), ['sample.02'])

    @classmethod
    def setUpClass(cls):
        resources = ROOT / 'Assets/_Project/Content/Resources'
        cls.curriculum = VALIDATOR.read_json(resources / 'Curriculum.json')
        cls.units = cls.curriculum['units']
        cls.placement = cls.curriculum['placement']
        cls.missions = VALIDATOR.read_json(resources / 'MissionContent.json')
        cls.skills = VALIDATOR.read_json(resources / 'SkillCatalog.json')['skills']
        cls.manifest = VALIDATOR.read_json(resources / 'ContentPackManifest.json')
        cls.available_resources = {
            path.relative_to(resources).with_suffix('').as_posix() for path in resources.rglob('*.json')
        }

    def english_problems(self, exercise):
        unit = {'id': 'sample', 'exercises': [dict({
            'id': 'sample.01', 'prompt': 'Ответьте', 'context': 'Where is the station?', 'answers': ['near the park'],
            'options': [], 'hint': 'Подумайте.', 'explanation': 'Ответ: near the park.',
        }, **exercise)]}
        return english_text_problems({'units': [unit]}, {}, {}, lexicon={
            'where', 'is', 'the', 'station', 'near', 'park',
        }, allowed=set())

    def test_english_check_accepts_known_words_and_inflections(self):
        self.assertEqual(self.english_problems({}), [])

    def test_english_check_flags_misspelled_word(self):
        problems = self.english_problems({'answers': ['naer the park']})
        self.assertIn('Unknown English word "naer" in sample.01.answers', problems)

    def test_english_check_ignores_answer_start_hint(self):
        self.assertEqual(self.english_problems({'hint': 'Начало ответа: ne…'}), [])

    def test_english_check_flags_duplicate_answers_after_normalization(self):
        problems = self.english_problems({'answers': ['near the park', 'Near the park.']})
        self.assertIn('Duplicate answers in sample.01', problems)

    def test_english_check_flags_long_typed_answer(self):
        problems = self.english_problems({'answers': ['near the park ' * 12]})
        self.assertIn('answers longer than 160 characters in sample.01', problems)

    def test_english_check_flags_repeated_word_and_double_space(self):
        problems = self.english_problems({'context': 'Where is the  the station?'})
        self.assertIn('Double space in sample.01.context', problems)
        self.assertIn('Repeated word "the" in sample.01.context', problems)

    def test_english_check_requires_expanded_alternative_for_typed_contraction(self):
        problems = self.english_problems({'answers': ["It isn't near the park"]})
        self.assertIn('Missing expanded alternative "It is not near the park" in sample.01', problems)

    def test_english_check_skips_question_inversion_and_choice_cards(self):
        self.assertFalse(any('expanded' in problem for problem in self.english_problems({
            'answers': ["Isn't it near the park?"],
        })))
        self.assertFalse(any('expanded' in problem for problem in self.english_problems({
            'answers': ["It isn't"], 'options': ["It isn't", 'It is'],
        })))

    def test_invalid_json_reports_fixture_source(self):
        with self.assertRaisesRegex(ValueError, 'invalid-fixture.json'):
            VALIDATOR.parse_json('{', 'invalid-fixture.json')

    def test_ui_rejects_duplicate_name(self):
        fixture = ET.fromstring('<UXML><Button name="duplicate"/><Label name="duplicate"/></UXML>')

        with self.assertRaisesRegex(AssertionError, 'Duplicate UI name: duplicate-fixture.uxml'):
            VALIDATOR.validate_ui_names(fixture, 'duplicate-fixture.uxml')

    def test_choice_card_cannot_show_its_own_answer(self):
        card = {'id': 'sample.01', 'transcript': 'Tea, please.', 'options': ['Tea, please.'], 'answers': ['Tea, please']}

        with self.assertRaisesRegex(AssertionError, 'Card shows its own answer'):
            VALIDATOR.validate_visible_answers([card])

    def test_gapped_text_needs_unique_ordered_words(self):
        card = {'id': 'sample.01', 'transcript': 'Please take notes. We meet here. Wear a warm coat.',
                'gaps': ['notes', 'meet', 'warm'], 'gapDistractors': ['look']}
        VALIDATOR.validate_gapped_texts([card])
        for change in ({'gaps': ['notes', 'meet']}, {'gaps': ['meet', 'notes', 'warm']}, {'gaps': ['notes', 'meet', 'wear']},
                       {'gapDistractors': ['meet']}, {'dialogue': 'Ann: Hello.'}, {'gaps': []}):
            with self.subTest(change=change), self.assertRaisesRegex(AssertionError, 'sample.01'):
                VALIDATOR.validate_gapped_texts([{**card, **change}])

    def test_can_do_requires_a_typed_card(self):
        unit = {'id': 'sample', 'canDo': ['x'], 'exercises': [{'lesson': 1, 'pairs': [{}]}]}

        with self.assertRaisesRegex(AssertionError, 'cannot be confirmed'):
            VALIDATOR.validate_can_do_attainable([unit])

    def test_content_pack_rejects_invalid_locale(self):
        manifest = copy.deepcopy(self.manifest)
        manifest['locale'] = ' en '

        with self.assertRaisesRegex(AssertionError, 'Invalid pack locale'):
            VALIDATOR.validate_content_pack(manifest, self.available_resources)

    def test_content_pack_rejects_missing_resource_reference(self):
        manifest = copy.deepcopy(self.manifest)
        manifest['skillsResource'] = 'MissingSkills'

        with self.assertRaisesRegex(AssertionError, 'Missing resource'):
            VALIDATOR.validate_content_pack(manifest, self.available_resources)

    def test_content_pack_rejects_audio_resource(self):
        manifest = copy.deepcopy(self.manifest)
        manifest['audioResource'] = 'AudioManifest'

        with self.assertRaisesRegex(AssertionError, 'must not reference bundled audio'):
            VALIDATOR.validate_content_pack(manifest, self.available_resources)

    def test_localization_rejects_missing_runtime_key(self):
        with self.assertRaisesRegex(AssertionError, 'missing.runtime.key'):
            VALIDATOR.validate_localization_keys(
                {'known.key': 'Known'},
                {'Example.cs': 'T("known.key"); T("missing.runtime.key");'}
            )

    def test_translated_interface_strings_report_missing_keys_and_placeholders(self):
        source = {'title': 'Тема {0}', 'retry': 'Ещё раз', 'talkFox': 'Привет'}
        partial = {'zh-Hans': [{'key': 'title', 'text': '主题'}, {'key': 'extra', 'text': '多余'}]}
        self.assertEqual(3, len(VALIDATOR.translated_string_problems(source, partial, {'ru'})))
        self.assertEqual(4, len(VALIDATOR.translated_string_problems(source, partial, {'ru', 'zh-Hans'})))
        self.assertEqual(1, len(VALIDATOR.translated_string_problems(source, {}, {'ru', 'es'})))

    def test_localization_checks_ui_enum_keys_and_ignores_dynamic_prefixes(self):
        VALIDATOR.validate_localization_keys(
            {'known.key': 'Known', 'buttonLabel': 'Button', 'buttonArray': 'Array'},
            {
                'Example.cs': (
                    'T("known.key"); T("vocabularyPos_" + pos); '
                    'foreach (Ui id in new[] { Ui.buttonLabel })\n'
                    '    label.text = T(id.ToString());\n'
                    'foreach (string buttonName in new[] { "buttonArray" })\n'
                    '    button.text = T(buttonName);'
                )
            }
        )

    def test_localization_rejects_missing_key_from_string_array(self):
        with self.assertRaisesRegex(AssertionError, 'missing.button.key'):
            VALIDATOR.validate_localization_keys(
                {},
                {
                    'Example.cs': (
                        'foreach (string buttonName in new[] { "missing.button.key" })\n'
                        '    button.text = T(buttonName);'
                    )
                }
            )

    def test_localization_rejects_missing_key_assigned_from_switch(self):
        with self.assertRaisesRegex(AssertionError, 'missing.switch.key'):
            VALIDATOR.validate_localization_keys(
                {},
                {
                    'Example.cs': (
                        'string key = state ? "known.key" : "missing.switch.key";\n'
                        '    label.text = T(key);'
                    )
                }
            )

    def test_story_catalog_accepts_no_authored_stories_yet(self):
        VALIDATOR.validate_story_content({'stories': []})

    def test_story_catalog_requires_two_stories_per_level_within_word_targets(self):
        def sample(level, words, status='validated'):
            return {'id': f'story.{level}', 'level': level, 'status': status,
                    'episodes': [{'text': ' '.join(['word'] * words)}]}

        stories = [sample(level, 150) for level in ('A2', 'B1', 'B2')] * 2 + [sample('C1', 200)] * 2
        stories += [sample('A1', 150), sample('A1', 80, 'draft')]
        problems = VALIDATOR.story_catalog_problems(stories)
        self.assertIn('story.A1 has 150 words; A1 stories need 60-120', problems)
        self.assertIn('A1 needs at least two non-draft stories', problems)
        self.assertEqual(len(problems), 2)

    def test_listening_mode_is_rejected_while_out_of_scope(self):
        content = {'transferLessons': [{'variants': [{'mode': 'TypedRecall'}, {'mode': 'Listening'}]}]}
        self.assertEqual(list(VALIDATOR.listening_content_paths(content)), ['$.transferLessons[0].variants[1].mode'])

    def test_adventure_season_needs_its_own_cover_and_a_character_as_lead(self):
        content = VALIDATOR.read_json(ROOT / 'Assets/_Project/Content/Resources/AdventureContent.json')
        unit_ids = {unit['id'] for unit in self.units}
        self.assertEqual(VALIDATOR.adventure_problems(content, unit_ids), [])

        second = copy.deepcopy(content['seasons'][0])
        second['id'], second['lead'] = 'adventure.second', 'Fox'
        content['seasons'].append(second)
        problems = VALIDATOR.adventure_problems(content, unit_ids)
        self.assertIn('Season cover is used twice: midnight', problems)
        self.assertIn('adventure.second needs a character as its lead', problems)

        second['cover'] = 'unknown'
        self.assertIn('Unknown season cover: unknown', VALIDATOR.adventure_problems(content, unit_ids))

        content['seasons'] = [second] * (VALIDATOR.MAXIMUM_ADVENTURE_SEASONS + 1)
        self.assertIn('The shelf shows at most 10 seasons', VALIDATOR.adventure_problems(content, unit_ids))

    def test_story_rejects_episode_count_outside_four_to_six(self):
        story = self.story_fixture()
        story['episodes'].pop()

        with self.assertRaisesRegex(AssertionError, '4–6 episodes'):
            VALIDATOR.validate_story_content({'stories': [story]})

    def test_story_rejects_unknown_publication_status(self):
        story = self.story_fixture()
        story['status'] = 'published'

        with self.assertRaisesRegex(AssertionError, 'Invalid story status'):
            VALIDATOR.validate_story_content({'stories': [story]})

    def test_story_choices_cannot_be_graded(self):
        story = self.story_fixture()
        story['episodes'][0]['choices'][0]['answer'] = True

        with self.assertRaisesRegex(AssertionError, 'must not be graded'):
            VALIDATOR.validate_story_content({'stories': [story]})

    def test_story_episode_cannot_declare_a_correct_choice(self):
        story = self.story_fixture()
        story['episodes'][0]['correctChoiceId'] = 'story.sample.choice.1'

        with self.assertRaisesRegex(AssertionError, 'episode must not be graded'):
            VALIDATOR.validate_story_content({'stories': [story]})

    def test_story_rejects_audio_metadata(self):
        story = self.story_fixture()
        story['episodes'][0]['audioId'] = 'story-audio'

        with self.assertRaisesRegex(AssertionError, 'audio metadata'):
            VALIDATOR.validate_story_content({'stories': [story]})

    def test_curriculum_rejects_duplicate_exercise_id(self):
        units = copy.deepcopy(self.units)
        units[1]['exercises'][0]['id'] = units[0]['exercises'][0]['id']

        with self.assertRaisesRegex(AssertionError, 'Duplicate exercise ID'):
            VALIDATOR.validate_curriculum_structure(units)

    def test_curriculum_rejects_invalid_stage(self):
        units = copy.deepcopy(self.units)
        units[0]['exercises'][0]['stage'] = 'unsupported'

        with self.assertRaisesRegex(AssertionError, 'Unknown stage'):
            VALIDATOR.validate_curriculum_structure(units)

    def test_placement_probes_require_one_writing_probe_for_each_level(self):
        probes = copy.deepcopy(self.curriculum['placementProbes'])
        probes.pop(0)
        occupied_ids = {exercise['id'] for unit in self.units for exercise in unit['exercises']}
        occupied_ids.update(item['id'] for item in self.placement)

        with self.assertRaisesRegex(AssertionError, 'A1 needs one writing probe'):
            VALIDATOR.validate_placement_probes(probes, occupied_ids)

    def test_placement_probe_resource_matches_authoring_source(self):
        source = json.loads((ROOT / 'Content/PlacementProbes.json').read_text(encoding='utf-8'))
        self.assertEqual(self.curriculum['placementProbes'], source)

    def test_placement_probes_reject_duplicate_ids(self):
        probes = copy.deepcopy(self.curriculum['placementProbes'])
        occupied_ids = {exercise['id'] for unit in self.units for exercise in unit['exercises']}
        occupied_ids.update(item['id'] for item in self.placement)
        probes[0]['id'] = self.placement[0]['id']

        with self.assertRaisesRegex(AssertionError, 'Duplicate placement probe ID'):
            VALIDATOR.validate_placement_probes(probes, occupied_ids)

    def test_listening_placement_probe_is_not_supported(self):
        probes = copy.deepcopy(self.curriculum['placementProbes'])
        probes.append({
            'id': 'placement.listening.a1',
            'level': 'A1',
            'skill': 'listening',
            'prompt': 'What does the speaker need to do next?',
            'audioId': 'placement-audio-a1',
            'options': ['Check the names', 'Cancel the meeting', 'Send the report', 'Call the manager'],
            'answer': 'Check the names'
        })
        occupied_ids = {exercise['id'] for unit in self.units for exercise in unit['exercises']}
        occupied_ids.update(item['id'] for item in self.placement)

        with self.assertRaisesRegex(AssertionError, 'Unknown placement probe skill'):
            VALIDATOR.validate_placement_probes(probes, occupied_ids)

    def test_curriculum_rejects_unknown_status(self):
        units = copy.deepcopy(self.units)
        units[0]['status'] = 'published'

        with self.assertRaisesRegex(AssertionError, 'Unknown unit status'):
            VALIDATOR.validate_curriculum_structure(units)

    def test_exercise_rejects_ambiguous_alternatives(self):
        card = copy.deepcopy(self.units[0]['exercises'][0])
        card['answers'] = ['Hello']
        card['options'] = ['Hello', 'hello.']

        with self.assertRaises(AssertionError):
            VALIDATOR.validate_answer_alternatives([card])

    def test_mission_rejects_unknown_skill_reference(self):
        missions = copy.deepcopy(self.missions)
        missions['entries'][0]['mission']['primarySkillIds'][0] = 'intent:missing'

        with self.assertRaises(AssertionError):
            VALIDATOR.validate_mission_content(missions, copy.deepcopy(self.skills))

    def test_mission_rejects_duplicate_response_alternative(self):
        missions = copy.deepcopy(self.missions)
        transition = missions['entries'][0]['mission']['nodes'][0]['transitions'][0]
        transition['responseAlternatives'][1] = transition['responseAlternatives'][0].lower() + '.'

        with self.assertRaisesRegex(AssertionError, 'Empty or ambiguous response'):
            VALIDATOR.validate_mission_content(missions, copy.deepcopy(self.skills))

    def test_choice_cues_punctuation_and_format_runs_are_rejected(self):
        word = {'id': 'word', 'vocabularyTerm': 'leak', 'options': ['leak', 'fuse', 'drain'],
                'context': 'There is a ___. (Протечка.)', 'prompt': 'Выберите подходящий вариант'}
        VALIDATOR.validate_choice_cues([word])
        VALIDATOR.validate_doubled_punctuation([word])
        with self.assertRaisesRegex(AssertionError, 'gives the answer away'):
            VALIDATOR.validate_choice_cues([{**word, 'context': 'There is a ___. (Протечка. Начните с l.)'}])
        with self.assertRaisesRegex(AssertionError, 'Doubled punctuation'):
            VALIDATOR.validate_doubled_punctuation([{**word, 'context': 'Is it a ___? (Это протечка?.)'}])
        unit = {'level': 'B1', 'exercises': [word] * 3}
        VALIDATOR.validate_format_variety([unit])
        with self.assertRaisesRegex(AssertionError, 'one prompt in a row'):
            VALIDATOR.validate_format_variety([{**unit, 'exercises': [word] * 4}])

    def test_topic_plot_keeps_recurring_characters_and_closes_in_a_dialogue(self):
        prompt = 'Прочитайте и ответьте по-английски'
        cards = [{'id': f'plot.{name}', 'prompt': prompt, 'context': f'Message from {name}.'}
                 for name in ('Maya', 'Sam', 'Leo', 'Anna', 'Tom')]
        closing = {'id': 'plot.end', 'prompt': 'Выберите', 'context': 'Кто это был?', 'dialogue': 'Ben: It was me.'}
        problems = VALIDATOR.plot_problems
        self.assertEqual(problems({'id': 'plot', 'exercises': cards + [closing]}), [])
        self.assertIn('at least 6 scenes', problems({'id': 'plot', 'exercises': cards})[0])
        stranger = {**cards[0], 'context': 'Message from Kate.'}
        self.assertEqual(problems({'id': 'plot', 'exercises': [stranger] + cards[1:] + [closing]}),
                         ['Plot scene without a recurring character: plot.Maya'])
        self.assertEqual(problems({'id': 'plot', 'exercises': [closing] + cards}),
                         ['Plot must end in a dialogue: plot.Tom'])
        same = [{**card, 'context': 'Message from Ben.'} for card in cards]
        self.assertEqual(problems({'id': 'plot', 'exercises': same + [closing]}),
                         ['Plot needs at least 3 recurring characters: plot'])

    def test_topic_plots_reject_an_unknown_unit(self):
        with self.assertRaisesRegex(AssertionError, 'known unit'):
            VALIDATOR.validate_topic_plots([])

    def test_mission_rejects_cycle(self):
        missions = copy.deepcopy(self.missions)
        mission = missions['entries'][0]['mission']
        mission['nodes'][0]['transitions'][0]['nextNodeId'] = mission['nodes'][0]['id']

        with self.assertRaisesRegex(AssertionError, 'cycle'):
            VALIDATOR.validate_mission_content(missions, copy.deepcopy(self.skills))

    def test_mission_rejects_transfer_in_same_context(self):
        missions = copy.deepcopy(self.missions)
        entry = missions['entries'][0]
        transfer_id = entry['transferVariantId']
        variant = next(
            variant for lesson in missions['transferLessons'] for variant in lesson['variants']
            if variant['id'] == transfer_id
        )
        variant['contextId'] = entry['mission']['contextId']

        with self.assertRaises(AssertionError):
            VALIDATOR.validate_mission_content(missions, copy.deepcopy(self.skills))

    def test_mission_rejects_unknown_status(self):
        missions = copy.deepcopy(self.missions)
        missions['entries'][0]['status'] = 'published'

        with self.assertRaisesRegex(AssertionError, 'Unknown mission status'):
            VALIDATOR.validate_mission_content(missions, copy.deepcopy(self.skills))

    def test_v1c_source_has_six_lessons_with_expected_card_counts_without_vocab_targets(self):
        units = source_units((
            'b1.share-opinion',
            'b1.support-a-point',
            'b1.express-concerns',
            'b2.negotiate-compromise',
            'b2.write-clear-email',
            'b2.summarize-discussion',
        ))

        expected_exercise_counts = {
            unit['id']: 10 if unit['id'] == 'b2.write-clear-email' else 8
            for unit in units
        }
        for unit in units:
            original = unit['exercises'][:expected_exercise_counts[unit['id']]]
            self.assertEqual(len(original), expected_exercise_counts[unit['id']], unit['id'])
            self.assertFalse(any(exercise.get('vocabularyTerm') for exercise in original), unit['id'])
            self.assertTrue(all(exercise['answers'] for exercise in unit['exercises']), unit['id'])
        email_unit = next(unit for unit in units if unit['id'] == 'b2.write-clear-email')
        email_ids = {exercise['id'] for exercise in email_unit['exercises']}
        self.assertTrue({'b2.write-clear-email.09', 'b2.write-clear-email.10'}.issubset(email_ids))

    def test_v1d_source_has_six_applied_b2_lessons_with_expected_card_counts(self):
        units = source_units((
            'b2.weigh-trade-offs',
            'b2.code-review-feedback',
            'b2.write-procedure',
            'b2.follow-complex-instructions',
            'b2.meeting-follow-up',
            'b2.disagree-with-evidence',
        ))

        expected_exercise_counts = {
            unit['id']: 12 if unit['id'] == 'b2.weigh-trade-offs' else 8
            for unit in units
        }
        for unit in units:
            self.assertEqual(unit['level'], 'B2', unit['id'])
            original = unit['exercises'][:expected_exercise_counts[unit['id']]]
            self.assertEqual(len(original), expected_exercise_counts[unit['id']], unit['id'])
            self.assertFalse(any(exercise.get('vocabularyTerm') for exercise in original), unit['id'])
            self.assertTrue(all(exercise['answers'] for exercise in unit['exercises']), unit['id'])
        trade_off_unit = next(unit for unit in units if unit['id'] == 'b2.weigh-trade-offs')
        trade_off_ids = {exercise['id'] for exercise in trade_off_unit['exercises']}
        self.assertTrue({
                            'b2.weigh-trade-offs.09',
                            'b2.weigh-trade-offs.10',
                            'b2.weigh-trade-offs.11',
                            'b2.weigh-trade-offs.12',
                        }.issubset(trade_off_ids))

    def test_v1d_missions_are_reviewed_and_have_distinct_transfer_contexts(self):
        entries = [
            entry for entry in self.missions['entries']
            if entry['mission']['id'].startswith('mission.b2.')
               and entry['mission']['id'] in {
                   'mission.b2.shared-report-options',
                   'mission.b2.empty-filter-code-review',
                   'mission.b2.setup-guide-release-review',
               }
        ]
        self.assertEqual(len(entries), 3)
        transfers = {
            variant['id']: (lesson, variant)
            for lesson in self.missions['transferLessons']
            for variant in lesson['variants']
        }
        for entry in entries:
            mission = entry['mission']
            self.assertEqual(entry['status'], 'reviewed', mission['id'])
            self.assertEqual(len(mission['nodes']), 5, mission['id'])
            transfer_lesson, transfer = transfers[entry['transferVariantId']]
            self.assertEqual(transfer['status'], 'reviewed', mission['id'])
            self.assertNotEqual(transfer['contextId'], mission['contextId'], mission['id'])
            self.assertEqual(transfer_lesson['skillIds'], mission['primarySkillIds'], mission['id'])

    def test_v1_route_has_thirty_six_units_and_full_catalogue_has_twenty_one_missions(self):
        route_unit_ids = {
            'a2.ask-to-repeat',
            'a2.agree-on-time',
            'a2.reschedule-meeting',
            'a2.tell-what-happened',
            'a2.explain-problem',
            'b1.learning-progress',
            'b1.clarify-requirements',
            'b1.propose-solutions',
            'b1.explain-reasons',
            'b1.share-experience',
            'b1.disagree-politely',
            'b1.meeting-summary',
            'a2.shop-for-items',
            'a2.ask-directions',
            'a2.phone-calls',
            'b1.meet-new-people',
            'b1.return-refund',
            'b1.household-repair',
            'b1.cv-profile',
            'b1.work-experience',
            'b1.work-requirements',
            'b1.negotiate-deadline',
            'b2.bug-report',
            'b2.architecture-options',
            'b1.share-opinion',
            'b1.support-a-point',
            'b1.express-concerns',
            'b2.negotiate-compromise',
            'b2.write-clear-email',
            'b2.summarize-discussion',
            'b2.weigh-trade-offs',
            'b2.code-review-feedback',
            'b2.write-procedure',
            'b2.follow-complex-instructions',
            'b2.meeting-follow-up',
            'b2.disagree-with-evidence',
        }
        selected_units = [unit for unit in self.units if unit['id'] in route_unit_ids]
        mission_ids = [entry['mission']['id'] for entry in self.missions['entries']]

        self.assertEqual(len(route_unit_ids), 36)
        self.assertEqual({unit['id'] for unit in selected_units}, route_unit_ids)
        self.assertEqual(len(mission_ids), 21)
        self.assertEqual(sum(mission_id != 'mission.clinic.reschedule' for mission_id in mission_ids), 20)
        self.assertEqual(len(self.missions['transferLessons']), 21)

        theme_counts = {}
        for unit in self.units:
            theme_counts[unit['theme']] = theme_counts.get(unit['theme'], 0) + 1
        uxml_path = ROOT / 'Assets/_Project/Runtime/UI/Everyday.uxml'
        uxml = uxml_path.read_text(encoding='utf-8')
        row_count = uxml.count('class="ladder-row"')
        view_source = (ROOT / 'Assets/_Project/Runtime/UI/Views/EverydayView.cs').read_text(encoding='utf-8')

        self.assertGreaterEqual(row_count, max(theme_counts.values()))
        self.assertIn(f'private const int LadderRowCount = {row_count};', view_source)
        for row_index in range(row_count):
            self.assertIn(f'name="ladderRow{row_index:02d}"', uxml)

    @staticmethod
    def story_fixture():
        return {
            'contentVersion': 'story-v1',
            'id': 'story.sample',
            'title': 'A planned day',
            'level': 'B1',
            'status': 'validated',
            'episodes': [
                {
                    'id': f'story.sample.episode.{index}',
                    'text': f'Maya made a practical decision during episode {index}.',
                    'glosses': [{'term': 'practical', 'meaning': 'практичный'}],
                    'choices': [{'id': f'story.sample.choice.{index}', 'text': 'Ask for more information.'}]
                }
                for index in range(1, 5)
            ]
        }

    def test_translation_overlay_keeps_english_content(self):
        unit = source_units(['a0.hello'])[0]
        overlay = json.loads((LOCALES / 'zh-Hans/Units/a0.hello.json').read_text(encoding='utf-8'))
        self.assertEqual([], overlay_problems(unit, overlay, 'zh-Hans'))
        merged = merge(unit, overlay)
        self.assertNotEqual(unit['title'], merged['title'])
        for before, after in zip(unit['exercises'], merged['exercises']):
            for field in ('id', 'answers', 'options', 'tokens', 'dialogue'):
                self.assertEqual(before.get(field), after.get(field))

    def test_translation_overlay_reports_damaged_entries(self):
        unit = source_units(['a0.hello'])[0]
        overlay = json.loads((LOCALES / 'zh-Hans/Units/a0.hello.json').read_text(encoding='utf-8'))
        overlay['exercises']['a0.hello.04']['texts']['context'] = 'x'
        del overlay['exercises']['a0.hello.05']['texts']['hint']
        overlay['exercises']['a0.hello.06']['source'] = 'old'
        overlay['exercises']['a0.hello.unknown'] = {}
        self.assertEqual(4, len(overlay_problems(unit, overlay, 'zh-Hans')))

    def test_localization_marks_are_required_and_checked(self):
        unit = source_units(['a0.hello'])[0]
        self.assertEqual([], mark_problems(unit))
        del unit['exercises'][0]['localization']
        unit['exercises'][1]['localization'] = 'skip'
        unit['localization'] = 'translate'
        self.assertEqual(3, len(mark_problems(unit)))


if __name__ == '__main__':
    unittest.main()