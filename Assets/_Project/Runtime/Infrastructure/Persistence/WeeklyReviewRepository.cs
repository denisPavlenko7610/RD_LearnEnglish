using System;
using System.IO;
using LearnEnglish.Core;
using RD.Save;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class WeeklyReviewRepository : IWeeklyReviewRepository
	{
		public const string Slot = "weekly-review-v1";
		private readonly SaveStore _store;

		public bool WritesBlocked { get; private set; }

		public WeeklyReviewRepository(SaveStore store)
		{
			_store = store ?? throw new ArgumentNullException(nameof(store));
		}

		public async Awaitable<WeeklyReviewDocument> LoadAsync()
		{
			WritesBlocked = false;
			try
			{
				var document = await _store.LoadAsync<WeeklyReviewDocument>(Slot, ValidateDocument);
				document.Validate();
				return document.Copy();
			}
			catch (FileNotFoundException)
			{
				return new WeeklyReviewDocument();
			}
			catch (InvalidSaveDataException error)
			{
				Debug.LogWarning("Weekly review data is unreadable and is preserved unchanged: " + error.Message);
				WritesBlocked = true;
				return new WeeklyReviewDocument();
			}
		}

		public async Awaitable SaveAsync(WeeklyReviewDocument snapshot)
		{
			if (snapshot == null)
				throw new ArgumentNullException(nameof(snapshot));
			if (WritesBlocked)
				throw new InvalidOperationException("Unsupported weekly review data is preserved unchanged.");

			var detached = snapshot.Copy();
			detached.Validate();
			await _store.SaveAsync(Slot, detached);
		}

		private static void ValidateDocument(WeeklyReviewDocument document)
		{
			try
			{
				if (document == null)
					throw new ArgumentException("Empty weekly review document.");

				document.Validate();
			}
			catch (ArgumentException error)
			{
				throw new InvalidSaveDataException("Invalid weekly review data; original files preserved.", error);
			}
		}
	}
}