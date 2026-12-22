using System;
using System.IO;
using LearnEnglish.Core;
using RD.Save;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class StoryProgressRepository : IStoryProgressRepository
	{
		public const string Slot = "story-progress-v1";
		private readonly SaveStore _store;

		public bool WritesBlocked { get; private set; }

		public StoryProgressRepository(SaveStore store)
		{
			_store = store ?? throw new ArgumentNullException(nameof(store));
		}

		public async Awaitable<StoryProgressDocument> LoadAsync()
		{
			WritesBlocked = false;
			try
			{
				var document = await _store.LoadAsync<StoryProgressDocument>(Slot, ValidateDocument);
				document.Validate();
				return document.Copy();
			}
			catch (FileNotFoundException)
			{
				return new StoryProgressDocument();
			}
			catch (InvalidSaveDataException)
			{
				WritesBlocked = true;
				return new StoryProgressDocument();
			}
		}

		public async Awaitable SaveAsync(StoryProgressDocument snapshot)
		{
			if (snapshot == null)
				throw new ArgumentNullException(nameof(snapshot));
			if (WritesBlocked)
				throw new InvalidOperationException("Unsupported story progress is preserved unchanged.");

			var detached = snapshot.Copy();
			detached.Validate();
			await _store.SaveAsync(Slot, detached);
		}

		private static void ValidateDocument(StoryProgressDocument document)
		{
			try
			{
				if (document == null)
					throw new ArgumentException("Empty story progress document.");

				document.Validate();
			}
			catch (ArgumentException error)
			{
				throw new InvalidSaveDataException("Invalid story progress; original files preserved.", error);
			}
		}
	}
}