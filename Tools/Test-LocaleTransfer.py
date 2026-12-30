import json
import tempfile
import unittest
from pathlib import Path

from LocaleTransfer import export_batch, import_batch


class LocaleTransferTests(unittest.TestCase):
	def setUp(self):
		self.temporary = tempfile.TemporaryDirectory()
		self.root = Path(self.temporary.name)
		(self.root / 'Content/Units').mkdir(parents=True)
		(self.root / 'Content/Course.json').write_text(
			json.dumps({'units': ['sample']}), encoding='utf-8')
		self.unit_path = self.root / 'Content/Units/sample.json'
		self.write_unit({
			'id': 'sample',
			'title': 'Приветствие',
			'goal': 'Поздороваться по-английски.',
			'rule': 'Hello означает привет.',
			'modelPhrase': 'Hello, Anna.',
			'exercises': [{
				'id': 'sample.01',
				'prompt': 'Выберите ответ.',
				'context': 'Как поздороваться с Anna?',
				'answers': ['Hello, Anna.'],
				'hint': 'Начните с приветствия.',
				'explanation': 'Hello — привет.',
			}],
		})

	def tearDown(self):
		self.temporary.cleanup()

	def write_unit(self, unit):
		self.unit_path.write_text(json.dumps(unit, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')

	def translated_batch(self):
		batch = export_batch('zh-Hans', root=self.root)
		for item in batch['items']:
			item['translation'] = '翻译'
		return batch

	def test_export_and_import_round_trip_preserves_translation_state(self):
		batch = self.translated_batch()
		self.assertEqual(len(batch['items']), 7)
		exercise = next(item for item in batch['items'] if item['id'] == 'sample.01')
		self.assertEqual(exercise['englishAnswer'], ['Hello, Anna.'])
		self.assertEqual(exercise['context'], 'Как поздороваться с Anna?')
		self.assertEqual(import_batch(batch, 'zh-Hans', self.root)['updated'], len(batch['items']))
		reexported = export_batch('zh-Hans', root=self.root)
		self.assertTrue(all(item['status'] == 'current' for item in reexported['items']))
		self.assertTrue(all(item['translation'] == '翻译' for item in reexported['items']))

	def test_importing_an_unchanged_batch_does_not_rewrite_overlay(self):
		batch = self.translated_batch()
		import_batch(batch, 'zh-Hans', self.root)
		overlay_path = self.root / 'Content/Locales/zh-Hans/Units/sample.json'
		before = overlay_path.read_bytes()
		unchanged = export_batch('zh-Hans', root=self.root)
		self.assertEqual(import_batch(unchanged, 'zh-Hans', self.root)['updated'], 0)
		self.assertEqual(overlay_path.read_bytes(), before)

	def test_export_marks_only_changed_source_field_as_stale(self):
		import_batch(self.translated_batch(), 'zh-Hans', self.root)
		unit = json.loads(self.unit_path.read_text(encoding='utf-8'))
		unit['exercises'][0]['hint'] = 'Подумайте о приветствии.'
		self.write_unit(unit)
		batch = export_batch('zh-Hans', root=self.root)
		statuses = {item['field']: item['status'] for item in batch['items'] if item['id'] == 'sample.01'}
		self.assertEqual(statuses['hint'], 'source-changed')
		self.assertEqual(statuses['prompt'], 'current')

	def test_import_rejects_a_batch_after_its_source_changes(self):
		batch = self.translated_batch()
		unit = json.loads(self.unit_path.read_text(encoding='utf-8'))
		unit['exercises'][0]['prompt'] = 'Укажите ответ.'
		self.write_unit(unit)
		with self.assertRaisesRegex(ValueError, 'changed sourceText'):
			import_batch(batch, 'zh-Hans', self.root)
		self.assertFalse((self.root / 'Content/Locales/zh-Hans/Units/sample.json').exists())

	def test_stale_translation_must_be_rewritten_before_import(self):
		import_batch(self.translated_batch(), 'zh-Hans', self.root)
		unit = json.loads(self.unit_path.read_text(encoding='utf-8'))
		unit['exercises'][0]['hint'] = 'Подумайте о приветствии.'
		self.write_unit(unit)
		batch = export_batch('zh-Hans', root=self.root)
		hint = next(item for item in batch['items'] if item['id'] == 'sample.01' and item['field'] == 'hint')
		self.assertEqual(hint['status'], 'source-changed')
		with self.assertRaisesRegex(ValueError, 'retranslate this item'):
			import_batch(batch, 'zh-Hans', self.root)

	def test_export_batches_never_exceed_fifty_items(self):
		unit = json.loads(self.unit_path.read_text(encoding='utf-8'))
		unit['canDo'] = [f'Описание {index}.' for index in range(55)]
		self.write_unit(unit)
		first = export_batch('zh-Hans', batch_number=1, root=self.root)
		second = export_batch('zh-Hans', batch_number=2, root=self.root)
		self.assertEqual(len(first['items']), 50)
		self.assertLessEqual(len(second['items']), 50)
		self.assertEqual(first['batch']['count'], 2)
		with self.assertRaisesRegex(ValueError, 'Batch size'):
			export_batch('zh-Hans', batch_size=51, root=self.root)


if __name__ == '__main__':
	unittest.main()