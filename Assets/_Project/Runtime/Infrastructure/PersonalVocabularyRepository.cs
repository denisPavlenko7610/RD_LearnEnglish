using System;
using System.IO;
using LearnEnglish.Core;
using RD.Save;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class PersonalVocabularyRepository : IPersonalVocabularyRepository
	{
		public const string Slot = "personal-vocabulary-v1";
		private readonly SaveStore _store;
		private readonly SkillCatalog _skillCatalog;
		public bool WritesBlocked { get; private set; }

		public PersonalVocabularyRepository(SaveStore store, SkillCatalog skillCatalog = null)
		{
			_store = store ?? throw new ArgumentNullException(nameof(store));
			_skillCatalog = skillCatalog;
		}

		public async Awaitable<PersonalVocabulary> LoadAsync()
		{
			WritesBlocked = false;
			try
			{
				var stored = await _store.LoadAsync<PersonalVocabulary>(
					Slot,
					data =>
					{
						try
						{
							if (data == null)
								throw new ArgumentException("Empty personal vocabulary.");

							data.Validate(_skillCatalog);
						}
						catch (ArgumentException error)
						{
							throw new InvalidSaveDataException("Invalid personal vocabulary; original files preserved.", error);
						}
					}
				);
				return stored.Copy();
			}
			catch (FileNotFoundException)
			{
				return new PersonalVocabulary();
			}
			catch (InvalidSaveDataException error)
			{
				Debug.LogWarning("Personal vocabulary could not be loaded and is preserved unchanged: " + error.Message);
				WritesBlocked = true;
				return new PersonalVocabulary();
			}
		}

		public async Awaitable SaveAsync(PersonalVocabulary snapshot)
		{
			if (WritesBlocked)
				throw new InvalidOperationException("Unsupported personal vocabulary data is preserved unchanged.");
			if (snapshot == null)
				throw new ArgumentNullException(nameof(snapshot));

			snapshot.Validate(_skillCatalog);
			await _store.SaveAsync(Slot, snapshot.Copy());
		}
	}
}