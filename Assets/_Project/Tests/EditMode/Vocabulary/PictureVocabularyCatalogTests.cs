using System;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class PictureVocabularyCatalogTests
	{
		[Test]
		public void BuiltInCatalogValidates()
		{
			var resource = Resources.Load<TextAsset>(EnglishBootstrap.PictureVocabularyCatalogResource);
			Assert.That(resource, Is.Not.Null);

			var catalog = JsonUtility.FromJson<PictureVocabularyCatalog>(resource.text);
			Assert.That(catalog, Is.Not.Null);
			Assert.DoesNotThrow(catalog.Validate);
			Assert.That(catalog.entries, Is.Not.Empty);
		}

		[Test]
		public void EmptyCatalogIsRejected()
		{
			Assert.Throws<ArgumentException>(() => new PictureVocabularyCatalog().Validate());
			Assert.Throws<ArgumentException>(() => new PictureVocabularyCatalog { entries = Array.Empty<PictureVocabularyEntry>() }
				.Validate());
		}

		[Test]
		public void DuplicateIdsAreRejected()
		{
			var catalog = new PictureVocabularyCatalog
			{
				entries = new[] { CreateEntry(), CreateEntry() }
			};

			Assert.Throws<ArgumentException>(catalog.Validate);
		}

		[Test]
		public void InvalidThemeRankAndImageAreRejected()
		{
			var catalog = CreateCatalog();
			catalog.entries[0].theme = "unknown";
			Assert.Throws<ArgumentException>(catalog.Validate);

			catalog = CreateCatalog();
			catalog.entries[0].rank = -1;
			Assert.Throws<ArgumentException>(catalog.Validate);

			catalog = CreateCatalog();
			catalog.entries[0].image = "../apple";
			Assert.Throws<ArgumentException>(catalog.Validate);
		}

		[Test]
		public void MissingImageFallsBackToEntryIdAndNatureThemeIsSupported()
		{
			var catalog = CreateCatalog();
			catalog.entries[0].image = null;
			catalog.entries[0].theme = PictureVocabularyCatalog.NatureTheme;

			Assert.DoesNotThrow(catalog.Validate);
		}

		private static PictureVocabularyCatalog CreateCatalog() => new()
		{
			entries = new[] { CreateEntry() }
		};

		private static PictureVocabularyEntry CreateEntry() => new()
		{
			id = "apple",
			term = "apple",
			meaning = "яблоко",
			theme = "food",
			image = "apple",
			rank = 1
		};
	}
}