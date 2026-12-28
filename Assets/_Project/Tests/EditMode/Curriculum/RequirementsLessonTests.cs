using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class RequirementsLessonTests : LearningTestBase
	{
		protected override bool SharesCurriculum => true;

		[Test]
		public void RequirementsLessonClarifiesTicketsAndReviewsTheQuestionInAnOrderContext()
		{
			var unit = _curriculum.units.Single(x => x.id == "b1.clarify-requirements");
			var exercises = unit.exercises.Where(x => x.lesson == 1).ToArray();
			var recall = exercises.Single(x => x.id == "b1.clarify-requirements.recall-soon");
			var authoredUnit = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			).units.Single(x => x.id == unit.id);
			var answers = exercises.SelectMany(x => x.answers).ToArray();

			Assert.That(authoredUnit.status, Is.EqualTo("validated"));
			Assert.That(unit.canDo, Has.Length.GreaterThanOrEqualTo(4));
			Assert.That(exercises, Has.Length.EqualTo(8));
			Assert.That(unit.modelPhrase, Is.EqualTo("What do you mean by “soon”? Do you mean today?"));
			Assert.That(unit.rule, Does.Contain("What do you mean by"));
			Assert.That(unit.rule, Does.Contain("Do you mean"));
			Assert.That(answers, Does.Contain("What do you mean by soon?"));
			Assert.That(answers, Does.Contain("Do you mean the main entrance to the building?"));
			Assert.That(recall.context, Does.Contain("тикете"));
			Assert.That(recall.reviewContext.context, Does.Contain("интернет-заказа"));
			Assert.That(recall.reviewContext.context, Does.Not.EqualTo(recall.context));
		}
	}
}