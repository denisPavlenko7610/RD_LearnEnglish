using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class ReasonsLessonTests : LearningTestBase
	{
		protected override bool SharesCurriculum => true;

		[Test]
		public void ReasonsLessonContrastsBecauseSoAndAlthoughWithTypedChangedDecisionAnswers()
		{
			var unit = _curriculum.units.Single(x => x.id == "b1.explain-reasons");
			var exercises = unit.exercises.Where(x => x.lesson == 1).ToArray();
			var because = exercises.Single(x => x.id == "b1.explain-reasons.recognise-because");
			var so = exercises.Single(x => x.id == "b1.explain-reasons.recognise-so");
			var although = exercises.Single(x => x.id == "b1.explain-reasons.recognise-although");
			var recallAlthough = exercises.Single(x => x.id == "b1.explain-reasons.recall-although");
			var changedDecision = exercises.Single(x => x.id == "b1.explain-reasons.use-changed-decision");
			var authoredUnit = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			).units.Single(x => x.id == unit.id);

			Assert.That(authoredUnit.status, Is.EqualTo("validated"));
			Assert.That(unit.canDo, Has.Length.GreaterThanOrEqualTo(1));
			Assert.That(exercises, Has.Length.EqualTo(8));
			Assert.That(unit.rule, Does.Contain("because"));
			Assert.That(unit.rule, Does.Contain("So вводит следствие"));
			Assert.That(unit.modelPhrase.Length, Is.LessThanOrEqualTo(80));
			Assert.That(unit.rule, Does.Contain("Although вводит контраст"));
			Assert.That(because.options.Count(option => option == because.answers.Single()), Is.EqualTo(1));
			Assert.That(so.options.Count(option => option == so.answers.Single()), Is.EqualTo(1));
			Assert.That(although.options.Count(option => option == although.answers.Single()), Is.EqualTo(1));
			Assert.That(recallAlthough.stage, Is.EqualTo("recall"));
			Assert.That(recallAlthough.answers, Has.Length.EqualTo(2));
			Assert.That(changedDecision.stage, Is.EqualTo("use"));
			Assert.That(changedDecision.options, Is.Empty);
			Assert.That(changedDecision.answers.Any(answer => answer.Contains("because")), Is.True);
			Assert.That(changedDecision.answers.Any(answer => answer.Contains("so")), Is.True);
			Assert.That(changedDecision.answers.Any(answer => answer.Contains("although") && answer.Contains(", but")), Is.False);

			foreach (string answer in changedDecision.answers)
			{
				Assert.That(
					AnswerEvaluator.EvaluateTypedRecall(answer, changedDecision.answers, EvidenceChannel.Writing).Outcome,
					Is.EqualTo(AnswerOutcome.Correct)
				);
			}
			Assert.That(
				AnswerEvaluator.EvaluateTypedRecall(
					"Although I changed the plan, but the figures needed another check.",
					changedDecision.answers,
					EvidenceChannel.Writing
				).Outcome,
				Is.EqualTo(AnswerOutcome.Incorrect)
			);
		}
	}
}