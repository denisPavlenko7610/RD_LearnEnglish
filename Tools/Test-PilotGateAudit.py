import importlib.util
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
AUDIT_PATH = ROOT / 'Tools/Audit-PilotGate.py'
SPEC = importlib.util.spec_from_file_location('audit_pilot_gate', AUDIT_PATH)
AUDIT = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(AUDIT)


def pilot_fixture():
    curriculum = {
        'units': [
            {'id': unit_id, 'status': 'draft', 'exercises': [{'id': f'{unit_id}.exercise'}]}
            for unit_id in AUDIT.PILOT_LESSON_IDS
        ]
    }
    entries = []
    transfer_lessons = []
    for index, mission_id in enumerate(AUDIT.PILOT_MISSION_IDS):
        transfer_id = f'variant.transfer.{index}'
        first_skill = f'intent:skill-{index}.one'
        second_skill = f'intent:skill-{index}.two'
        entries.append({
            'mission': {
                'id': mission_id,
                'contextId': f'context.mission.{index}',
                'primarySkillIds': [first_skill, second_skill],
            },
            'transferVariantId': transfer_id,
            'status': 'validated',
        })
        transfer_lessons.append({
            'id': f'lesson.transfer.{index}',
            'variants': [{
                'id': transfer_id,
                'primarySkillId': first_skill,
                'contextId': f'context.transfer.{index}',
                'status': 'draft',
            }],
        })
    return curriculum, {'entries': entries, 'transferLessons': transfer_lessons}


class PilotGateAuditTests(unittest.TestCase):
    def test_scoped_pilot_ids_and_statuses_are_counted(self):
        curriculum, mission_content = pilot_fixture()

        audit = AUDIT.audit_pilot(curriculum, mission_content)

        self.assertEqual(len(AUDIT.PILOT_LESSON_IDS), len(audit['lessons']))
        self.assertEqual(len(AUDIT.PILOT_MISSION_IDS), len(audit['missions']))
        self.assertEqual(len(AUDIT.PILOT_LESSON_IDS), audit['lesson_statuses']['draft'])
        self.assertEqual(len(AUDIT.PILOT_MISSION_IDS), audit['mission_statuses']['validated'])
        self.assertEqual(len(AUDIT.PILOT_MISSION_IDS), audit['transfer_statuses']['draft'])

    def test_transfer_context_is_counted_only_for_its_primary_skill(self):
        curriculum, mission_content = pilot_fixture()

        audit = AUDIT.audit_pilot(curriculum, mission_content)

        first_skill = 'intent:skill-0.one'
        second_skill = 'intent:skill-0.two'
        self.assertEqual(2, len(audit['skill_contexts'][first_skill]))
        self.assertEqual(1, len(audit['skill_contexts'][second_skill]))
        self.assertIn(second_skill, audit['insufficient_contexts'])

    def test_explicit_pilot_lesson_context_is_counted_for_its_mapped_skill(self):
        curriculum, mission_content = pilot_fixture()
        second_skill = 'intent:skill-0.two'
        mapping_manifest = {
            'exerciseSkills': [{
                'exerciseId': f'{AUDIT.PILOT_LESSON_IDS[0]}.exercise',
                'skillId': second_skill,
                'contextId': 'context.lesson.independent',
            }]
        }

        audit = AUDIT.audit_pilot(curriculum, mission_content, mapping_manifest)

        self.assertEqual(2, len(audit['skill_contexts'][second_skill]))
        self.assertEqual(['context.lesson.independent'], audit['lesson_skill_contexts'][second_skill])
        self.assertNotIn(second_skill, audit['insufficient_contexts'])

    def test_repository_pilot_has_two_explicit_contexts_per_mission_skill(self):
        resources = AUDIT.ROOT / 'Assets/_Project/Content/Resources'
        audit = AUDIT.audit_pilot(
            AUDIT.load_json(resources / 'Curriculum.json'),
            AUDIT.load_json(resources / 'MissionContent.json'),
            AUDIT.load_json(resources / 'LegacyProfileMappingManifest.json'),
        )

        self.assertFalse(audit['insufficient_contexts'], audit['insufficient_contexts'])

    def test_unmeasured_target_estimate_does_not_block_gate(self):
        curriculum, mission_content = pilot_fixture()

        audit = AUDIT.audit_pilot(curriculum, mission_content)
        audit['insufficient_contexts'] = {}

        self.assertEqual(len(AUDIT.PILOT_LESSON_IDS), audit['lesson_exercise_count'])
        self.assertIsNone(audit['target_count'])
        self.assertFalse(AUDIT.is_blocked(audit))

    def test_missing_pilot_content_is_reported(self):
        curriculum, mission_content = pilot_fixture()
        curriculum['units'].pop()
        mission_content['entries'].pop()

        audit = AUDIT.audit_pilot(curriculum, mission_content)

        self.assertEqual([AUDIT.PILOT_LESSON_IDS[-1]], audit['missing_lessons'])
        self.assertEqual([AUDIT.PILOT_MISSION_IDS[-1]], audit['missing_missions'])


if __name__ == '__main__':
    unittest.main()