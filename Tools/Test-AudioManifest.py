import copy
import importlib.util
import json
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
VALIDATOR_PATH = ROOT / 'Tools/Validate-Content.py'
SPEC = importlib.util.spec_from_file_location('validate_content', VALIDATOR_PATH)
VALIDATOR = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(VALIDATOR)


class AudioManifestValidationTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.units = json.loads(
            (ROOT / 'Assets/_Project/Content/Resources/Curriculum.json').read_text(encoding='utf-8')
        )['units']
        cls.manifest = json.loads(
            (ROOT / 'Assets/_Project/Content/Resources/AudioManifest.json').read_text(encoding='utf-8')
        )

    def test_existing_manifest_resolves_all_legacy_recordings(self):
        _, legacy_records = VALIDATOR.validate_audio_manifest(self.manifest, self.units, ROOT)

        self.assertEqual(len(legacy_records), 56)

    def test_text_only_a2_lessons_are_explicitly_exempt_from_recording_count(self):
        self.assertEqual(
            VALIDATOR.A2_UNITS_WITHOUT_RECORDINGS,
            {
                'a2.ask-to-repeat',
                'a2.agree-on-time',
                'a2.reschedule-meeting',
                'a2.tell-what-happened',
                'a2.explain-problem',
                'a2.shop-for-items',
                'a2.ask-directions',
                'a2.phone-calls'
            }
        )
        self.assertEqual(VALIDATOR.check_a2_recordings(self.units), 56)

    def test_unlisted_a2_unit_still_requires_two_recordings(self):
        units = copy.deepcopy(self.units)
        units.append({'id': 'a2.unlisted-listening', 'level': 'A2', 'exercises': []})

        with self.assertRaisesRegex(AssertionError, 'Invalid recording count: a2.unlisted-listening'):
            VALIDATOR.check_a2_recordings(units)

    def test_explicit_audio_id_reuses_existing_clip_with_matching_transcript(self):
        audio_records, _ = VALIDATOR.validate_audio_manifest(self.manifest, self.units, ROOT)

        VALIDATOR.validate_audio_id_references(self.units, audio_records)

    def test_unknown_explicit_audio_id_is_rejected(self):
        units = copy.deepcopy(self.units)
        unit = next(item for item in units if item['id'] == 'b1.daily-standup')
        unit['exercises'][-2]['audioId'] = 'missing.audio'
        audio_records, _ = VALIDATOR.validate_audio_manifest(self.manifest, units, ROOT)

        with self.assertRaisesRegex(AssertionError, 'Unknown audioId reference'):
            VALIDATOR.validate_audio_id_references(units, audio_records)

    def test_explicit_audio_id_rejects_a_mismatched_transcript(self):
        units = copy.deepcopy(self.units)
        unit = next(item for item in units if item['id'] == 'b1.daily-standup')
        unit['exercises'][-2]['speechText'] = 'A different recording transcript.'
        audio_records, _ = VALIDATOR.validate_audio_manifest(self.manifest, units, ROOT)

        with self.assertRaisesRegex(AssertionError, 'Audio transcript does not match explicit audioId'):
            VALIDATOR.validate_audio_id_references(units, audio_records)

    def test_duplicate_audio_id_is_rejected(self):
        manifest = copy.deepcopy(self.manifest)
        manifest['records'][1]['audioId'] = manifest['records'][0]['audioId']

        with self.assertRaisesRegex(AssertionError, 'Duplicate audioId'):
            VALIDATOR.validate_audio_manifest(manifest, self.units, ROOT)

    def test_duplicate_legacy_id_is_rejected(self):
        manifest = copy.deepcopy(self.manifest)
        manifest['records'][1]['legacyExerciseId'] = manifest['records'][0]['legacyExerciseId']

        with self.assertRaisesRegex(AssertionError, 'Duplicate legacy audio exercise ID'):
            VALIDATOR.validate_audio_manifest(manifest, self.units, ROOT)

    def test_legacy_id_conflicting_with_another_audio_id_is_rejected(self):
        manifest = copy.deepcopy(self.manifest)
        manifest['records'][0]['legacyExerciseId'] = ''
        manifest['records'][1]['legacyExerciseId'] = manifest['records'][0]['audioId']

        with self.assertRaisesRegex(AssertionError, 'conflicts with audio ID'):
            VALIDATOR.validate_audio_manifest(manifest, self.units, ROOT)

    def test_missing_clip_file_is_rejected(self):
        manifest = copy.deepcopy(self.manifest)
        manifest['records'][0]['clipPath'] = 'Assets/_Project/Content/Audio/A2/missing.ogg'

        with self.assertRaisesRegex(AssertionError, 'Missing audio file'):
            VALIDATOR.validate_audio_manifest(manifest, self.units, ROOT)

    def test_duplicate_clip_path_is_rejected(self):
        manifest = copy.deepcopy(self.manifest)
        manifest['records'][1]['clipPath'] = manifest['records'][0]['clipPath']

        with self.assertRaisesRegex(AssertionError, 'Duplicate audio clip path'):
            VALIDATOR.validate_audio_manifest(manifest, self.units, ROOT)


if __name__ == '__main__':
    unittest.main()