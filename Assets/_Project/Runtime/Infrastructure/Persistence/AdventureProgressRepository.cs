using System;
using System.IO;
using LearnEnglish.Core;
using RD.Save;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class AdventureProgressRepository : IAdventureProgressRepository
	{
		public const string Slot = "adventure-progress-v1";
		private readonly SaveStore _store;

		public bool WritesBlocked { get; private set; }

		public AdventureProgressRepository(SaveStore store)
		{
			_store = store ?? throw new ArgumentNullException(nameof(store));
		}

		public async Awaitable<AdventureProgressDocument> LoadAsync()
		{
			WritesBlocked = false;
			try
			{
				var document = await _store.LoadAsync<AdventureProgressDocument>(Slot, ValidateDocument);
				document.Validate();
				return document.Copy();
			}
			catch (FileNotFoundException)
			{
				return new AdventureProgressDocument();
			}
			catch (InvalidSaveDataException)
			{
				WritesBlocked = true;
				return new AdventureProgressDocument();
			}
		}

		public async Awaitable SaveAsync(AdventureProgressDocument snapshot)
		{
			if (snapshot == null)
				throw new ArgumentNullException(nameof(snapshot));
			if (WritesBlocked)
				throw new InvalidOperationException("Unsupported adventure progress is preserved unchanged.");

			var detached = snapshot.Copy();
			detached.Validate();
			await _store.SaveAsync(Slot, detached);
		}

		private static void ValidateDocument(AdventureProgressDocument document)
		{
			try
			{
				if (document == null)
					throw new ArgumentException("Empty adventure progress document.");

				document.Validate();
			}
			catch (ArgumentException error)
			{
				throw new InvalidSaveDataException("Invalid adventure progress; original files preserved.", error);
			}
		}
	}
}