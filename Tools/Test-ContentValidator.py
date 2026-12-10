import copy
import importlib.util
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
VALIDATOR_PATH = ROOT / 'Tools/Validate-Content.py'
SPEC = importlib.util.spec_from_file_location('validate_content', VALIDATOR_PATH)
VALIDATOR = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(VALIDATOR)


class ContentValidatorFixtureTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        resources = ROOT / 'Assets/_Project/Content/Resources'
        cls.units = VALIDATOR.read_json(resources / 'Curriculum.json')['units']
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


if __name__ == '__main__':
    unittest.main()