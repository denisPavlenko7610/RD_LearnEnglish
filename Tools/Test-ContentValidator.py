import copy
import importlib.util
import json
import unittest
from pathlib import Path
from runpy import run_path
from unittest.mock import patch

from CurriculumBuild import merge_units
from ContentV1CCommunication import build_v1c_communication
from ContentV1DAppliedB2 import build_v1d_applied_b2

ROOT = Path(__file__).resolve().parents[1]
VALIDATOR_PATH = ROOT / 'Tools/Validate-Content.py'
SPEC = importlib.util.spec_from_file_location('validate_content', VALIDATOR_PATH)
VALIDATOR = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(VALIDATOR)
PLACEMENT_PATH = ROOT / 'Tools/ContentPlacement.py'
PLACEMENT_SPEC = importlib.util.spec_from_file_location('content_placement', PLACEMENT_PATH)
PLACEMENT = importlib.util.module_from_spec(PLACEMENT_SPEC)
PLACEMENT_SPEC.loader.exec_module(PLACEMENT)


class ContentValidatorFixtureTests(unittest.TestCase):
    def test_full_build_preserves_checked_in_catalogue(self):
        build = run_path(str(ROOT / 'Tools/Build-Content.py'))
        with patch('builtins.print'):
            rebuilt = build['build_curriculum'](copy.deepcopy(self.curriculum))
        self.assertTrue(rebuilt == self.curriculum, 'Full build differs from the checked-in catalogue')

    def test_generated_unit_cannot_drop_existing_exercise(self):
        existing = {
            'id': 'sample',
            'level': 'A1',
            'exercises': [{'id': 'sample.01'}, {'id': 'sample.02'}],
        }
        generated = dict(existing, exercises=[{'id': 'sample.01'}])
        with self.assertRaisesRegex(ValueError, r'sample\.02'):
            merge_units([existing], [generated])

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

    def test_invalid_json_reports_fixture_source(self):
        with self.assertRaisesRegex(ValueError, 'invalid-fixture.json'):
            VALIDATOR.parse_json('{', 'invalid-fixture.json')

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
        self.assertEqual(self.curriculum['placementProbes'], PLACEMENT.build_placement_probes())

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

    def test_v1c_builder_adds_six_lessons_with_expected_card_counts_without_vocab_targets(self):
        units = []
        build_v1c_communication(units)

        self.assertEqual(
            {unit['id'] for unit in units},
            {
                'b1.share-opinion',
                'b1.support-a-point',
                'b1.express-concerns',
                'b2.negotiate-compromise',
                'b2.write-clear-email',
                'b2.summarize-discussion',
            }
        )
        expected_exercise_counts = {
            unit['id']: 10 if unit['id'] == 'b2.write-clear-email' else 8
            for unit in units
        }
        for unit in units:
            self.assertEqual(len(unit['exercises']), expected_exercise_counts[unit['id']], unit['id'])
            self.assertFalse(any(exercise.get('vocabularyTerm') for exercise in unit['exercises']), unit['id'])
            self.assertTrue(all(exercise['answers'] for exercise in unit['exercises']), unit['id'])
        email_unit = next(unit for unit in units if unit['id'] == 'b2.write-clear-email')
        email_ids = {exercise['id'] for exercise in email_unit['exercises']}
        self.assertTrue({'b2.write-clear-email.09', 'b2.write-clear-email.10'}.issubset(email_ids))

    def test_v1d_builder_adds_six_applied_b2_lessons_with_expected_card_counts(self):
        units = []
        build_v1d_applied_b2(units)

        self.assertEqual(
            {unit['id'] for unit in units},
            {
                'b2.weigh-trade-offs',
                'b2.code-review-feedback',
                'b2.write-procedure',
                'b2.follow-complex-instructions',
                'b2.meeting-follow-up',
                'b2.disagree-with-evidence',
            }
        )
        expected_exercise_counts = {
            unit['id']: 12 if unit['id'] == 'b2.weigh-trade-offs' else 8
            for unit in units
        }
        for unit in units:
            self.assertEqual(unit['level'], 'B2', unit['id'])
            self.assertEqual(len(unit['exercises']), expected_exercise_counts[unit['id']], unit['id'])
            self.assertFalse(any(exercise.get('vocabularyTerm') for exercise in unit['exercises']), unit['id'])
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
        view_source = (ROOT / 'Assets/_Project/Runtime/UI/EverydayView.cs').read_text(encoding='utf-8')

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


if __name__ == '__main__':
    unittest.main()