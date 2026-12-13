import copy
import importlib.util
import unittest
from pathlib import Path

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
    @classmethod
    def setUpClass(cls):
        resources = ROOT / 'Assets/_Project/Content/Resources'
        cls.curriculum = VALIDATOR.read_json(resources / 'Curriculum.json')
        cls.units = cls.curriculum['units']
        cls.placement = cls.curriculum['placement']
        cls.missions = VALIDATOR.read_json(resources / 'MissionContent.json')
        cls.skills = VALIDATOR.read_json(resources / 'SkillCatalog.json')['skills']
        cls.manifest = VALIDATOR.read_json(resources / 'ContentPackManifest.json')
        cls.audio_manifest = VALIDATOR.read_json(resources / 'AudioManifest.json')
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

    def test_story_catalog_accepts_no_authored_stories_yet(self):
        VALIDATOR.validate_story_content({'stories': []}, {})

    def test_story_rejects_episode_count_outside_four_to_six(self):
        story = self.story_fixture()
        story['episodes'].pop()

        with self.assertRaisesRegex(AssertionError, '4–6 episodes'):
            VALIDATOR.validate_story_content({'stories': [story]}, {})

    def test_story_rejects_unknown_publication_status(self):
        story = self.story_fixture()
        story['status'] = 'published'

        with self.assertRaisesRegex(AssertionError, 'Invalid story status'):
            VALIDATOR.validate_story_content({'stories': [story]}, {})

    def test_story_choices_cannot_be_graded(self):
        story = self.story_fixture()
        story['episodes'][0]['choices'][0]['answer'] = True

        with self.assertRaisesRegex(AssertionError, 'must not be graded'):
            VALIDATOR.validate_story_content({'stories': [story]}, {})

    def test_story_episode_cannot_declare_a_correct_choice(self):
        story = self.story_fixture()
        story['episodes'][0]['correctChoiceId'] = 'story.sample.choice.1'

        with self.assertRaisesRegex(AssertionError, 'episode must not be graded'):
            VALIDATOR.validate_story_content({'stories': [story]}, {})

    def test_story_audio_requires_verified_source_and_license(self):
        story = self.story_fixture()
        story['episodes'][0]['audioId'] = 'story-audio'
        audio_records = {
            'story-audio': {'source': 'verified-source', 'license': 'unverified'}
        }

        with self.assertRaisesRegex(AssertionError, 'Unverified story audio'):
            VALIDATOR.validate_story_content({'stories': [story]}, audio_records)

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
            VALIDATOR.validate_placement_probes(probes, occupied_ids, {})

    def test_placement_probe_resource_matches_authoring_source(self):
        self.assertEqual(self.curriculum['placementProbes'], PLACEMENT.build_placement_probes())

    def test_placement_probes_reject_duplicate_ids(self):
        probes = copy.deepcopy(self.curriculum['placementProbes'])
        occupied_ids = {exercise['id'] for unit in self.units for exercise in unit['exercises']}
        occupied_ids.update(item['id'] for item in self.placement)
        probes[0]['id'] = self.placement[0]['id']

        with self.assertRaisesRegex(AssertionError, 'Duplicate placement probe ID'):
            VALIDATOR.validate_placement_probes(probes, occupied_ids, {})

    def test_listening_placement_probe_rejects_unverified_audio(self):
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

        with self.assertRaisesRegex(AssertionError, 'Unverified listening probe audio'):
            VALIDATOR.validate_placement_probes(
                probes,
                occupied_ids,
                {'placement-audio-a1': {'source': 'unverified', 'license': 'unverified'}}
            )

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
                    'audioId': '',
                    'glosses': [{'term': 'practical', 'meaning': 'практичный'}],
                    'choices': [{'id': f'story.sample.choice.{index}', 'text': 'Ask for more information.'}]
                }
                for index in range(1, 5)
            ]
        }


if __name__ == '__main__':
    unittest.main()