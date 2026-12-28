using System;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish.Tests
{
	public sealed class PictureChoiceCatalogTests
	{
		[Test]
		public void AuthoredChoicesAreValidAndEveryPictureExists()
		{
			var curriculum = LoadCurriculum();
			var catalog = JsonUtility.FromJson<PictureChoiceCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.PictureChoiceResource).text);

			Assert.DoesNotThrow(() => catalog.Validate(curriculum));
			Assert.That(catalog.items.Where(item => !Resources.Load<VectorImage>("PictureChoiceArt/" + item.picture)),
				Is.Empty);
		}

		[Test]
		public void DistractorsNeverShareTheTargetPictureTermOrGroup()
		{
			var catalog = JsonUtility.FromJson<PictureChoiceCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.PictureChoiceResource).text);
			catalog.Validate(LoadCurriculum());

			foreach (var item in catalog.items.Where(item => item.askPicture))
			{
				var target = catalog.Find(item.exerciseId);
				var distractors = catalog.Distractors(target, count => count - 1);

				Assert.That(distractors, Has.Length.EqualTo(PictureChoiceCatalog.DistractorCount));
				Assert.That(distractors.Append(target).Select(choice => choice.Group), Is.Unique);
				Assert.That(distractors.Append(target).Select(choice => choice.Picture), Is.Unique);
				Assert.That(distractors.Append(target).Select(choice => choice.Term.ToLowerInvariant()), Is.Unique);
			}
		}

		[Test]
		public void UnknownExerciseIsRejected()
		{
			var catalog = new PictureChoiceCatalog
			{
				items = new[] { new PictureChoiceItem { exerciseId = "missing", picture = "key" } }
			};

			Assert.Throws<ArgumentException>(() => catalog.Validate(LoadCurriculum()));
			Assert.That(catalog.Find("missing"), Is.Null);
		}

		private static Curriculum LoadCurriculum() =>
			JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
	}
}
