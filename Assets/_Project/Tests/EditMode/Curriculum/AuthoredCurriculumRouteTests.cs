using System;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class AuthoredCurriculumRouteTests
	{
		[Test]
		public void V1AEverydayUnitsAreReviewedAndUseExactAuthoredModels()
		{
			var authoredCurriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var unitIds = new[]
			{
				"a2.shop-for-items",
				"a2.ask-directions",
				"a2.phone-calls",
				"b1.meet-new-people",
				"b1.return-refund",
				"b1.household-repair"
			};
			var units = authoredCurriculum.units.Where(unit => unitIds.Contains(unit.id)).ToArray();

			Assert.That(units.Select(unit => unit.id), Is.EquivalentTo(unitIds));
			foreach (var unit in units)
			{
				Assert.That(unit.status, Is.EqualTo(UnitStatus.Reviewed));
				Assert.That(unit.exercises, Has.Length.GreaterThanOrEqualTo(8));
				var original = unit.exercises.Where(exercise => !exercise.id.EndsWith(".scene")).Take(8).ToArray();
				Assert.That(unit.canDo, Has.Length.GreaterThanOrEqualTo(1));
			}

			foreach (string exerciseId in unitIds.Select(id => id + ".06"))
			{
				var exercise = units.SelectMany(unit => unit.exercises).Single(card => card.id == exerciseId);
				foreach (string answer in exercise.answers)
				{
					Assert.That(
						AnswerEvaluator.EvaluateTypedRecall(answer, exercise.answers, EvidenceChannel.Writing).Outcome,
						Is.EqualTo(AnswerOutcome.Correct),
						exerciseId
					);
				}
			}
		}

		[Test]
		public void V1BWorkUnitsCoverFourPracticeDirectionsAndCompleteTheTwentyFourUnitRoute()
		{
			var authoredCurriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var routeUnitIds = new[]
			{
				"a2.ask-to-repeat",
				"a2.agree-on-time",
				"a2.reschedule-meeting",
				"a2.tell-what-happened",
				"a2.explain-problem",
				"b1.learning-progress",
				"b1.clarify-requirements",
				"b1.propose-solutions",
				"b1.explain-reasons",
				"b1.share-experience",
				"b1.disagree-politely",
				"b1.meeting-summary",
				"a2.shop-for-items",
				"a2.ask-directions",
				"a2.phone-calls",
				"b1.meet-new-people",
				"b1.return-refund",
				"b1.household-repair",
				"b1.cv-profile",
				"b1.work-experience",
				"b1.work-requirements",
				"b1.negotiate-deadline",
				"b2.bug-report",
				"b2.architecture-options"
			};
			var routeUnits = routeUnitIds
				.Select(id => authoredCurriculum.units.Single(unit => unit.id == id))
				.ToArray();

			Assert.That(routeUnits, Has.Length.EqualTo(24));
			Assert.That(routeUnits.Any(unit => unit.theme != "work" && unit.theme != "tech"), Is.True);
			Assert.That(routeUnits.Any(unit => unit.theme == "work"), Is.True);

			var workUnitIds = new[]
			{
				"b1.cv-profile",
				"b1.work-experience",
				"b1.work-requirements",
				"b1.negotiate-deadline",
				"b2.bug-report",
				"b2.architecture-options"
			};
			var workUnits = authoredCurriculum.units.Where(unit => workUnitIds.Contains(unit.id)).ToArray();
			Assert.That(workUnits.Select(unit => unit.id), Is.EquivalentTo(workUnitIds));

			foreach (var unit in workUnits)
			{
				Assert.That(unit.status, Is.EqualTo(UnitStatus.Reviewed), unit.id);
				Assert.That(unit.exercises, Has.Length.GreaterThanOrEqualTo(8), unit.id);
				var original = unit.exercises.Where(exercise => !exercise.id.EndsWith(".scene")).Take(8).ToArray();
				Assert.That(unit.canDo, Has.Length.GreaterThanOrEqualTo(1), unit.id);
				Assert.That(original.Any(exercise => exercise.prompt.StartsWith("Прочитайте", StringComparison.Ordinal)), Is.True, unit.id);
				Assert.That(original.Any(exercise => exercise.HasTranscript), Is.True, unit.id);
				Assert.That(original.Any(exercise => exercise.IsDialogue), Is.True, unit.id);

				var writtenTask = original.Single(exercise => exercise.openResponse);
				foreach (string answer in writtenTask.answers)
				{
					Assert.That(
						AnswerEvaluator.EvaluateOpenResponse(answer, writtenTask.answers, EvidenceChannel.Writing).Outcome,
						Is.EqualTo(AnswerOutcome.Correct),
						writtenTask.id
					);
				}
				Assert.That(
					AnswerEvaluator.EvaluateOpenResponse(
						"I prefer the other option for my own reasons.",
						writtenTask.answers,
						EvidenceChannel.Writing
					).Outcome,
					Is.EqualTo(AnswerOutcome.NeedsSelfCheck),
					unit.id
				);
			}
		}

		[Test]
		public void V1CCommunicationUnitsCompleteTheThirtyUnitRouteWithoutVocabularyExpansion()
		{
			var authoredCurriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var routeUnitIds = new[]
			{
				"a2.ask-to-repeat",
				"a2.agree-on-time",
				"a2.reschedule-meeting",
				"a2.tell-what-happened",
				"a2.explain-problem",
				"b1.learning-progress",
				"b1.clarify-requirements",
				"b1.propose-solutions",
				"b1.explain-reasons",
				"b1.share-experience",
				"b1.disagree-politely",
				"b1.meeting-summary",
				"a2.shop-for-items",
				"a2.ask-directions",
				"a2.phone-calls",
				"b1.meet-new-people",
				"b1.return-refund",
				"b1.household-repair",
				"b1.cv-profile",
				"b1.work-experience",
				"b1.work-requirements",
				"b1.negotiate-deadline",
				"b2.bug-report",
				"b2.architecture-options",
				"b1.share-opinion",
				"b1.support-a-point",
				"b1.express-concerns",
				"b2.negotiate-compromise",
				"b2.write-clear-email",
				"b2.summarize-discussion"
			};
			var routeUnits = routeUnitIds
				.Select(id => authoredCurriculum.units.Single(unit => unit.id == id))
				.ToArray();

			Assert.That(routeUnits, Has.Length.EqualTo(30));
			Assert.That(routeUnits.Any(unit => unit.theme == "ideas"), Is.True);
			Assert.That(routeUnits.Any(unit => unit.theme == "work"), Is.True);

			var communicationUnitIds = new[]
			{
				"b1.share-opinion",
				"b1.support-a-point",
				"b1.express-concerns",
				"b2.negotiate-compromise",
				"b2.write-clear-email",
				"b2.summarize-discussion"
			};
			var communicationUnits = authoredCurriculum.units
				.Where(unit => communicationUnitIds.Contains(unit.id))
				.ToArray();
			Assert.That(communicationUnits.Select(unit => unit.id), Is.EquivalentTo(communicationUnitIds));

			foreach (var unit in communicationUnits)
			{
				Assert.That(unit.status, Is.EqualTo(UnitStatus.Reviewed), unit.id);
				int expectedExerciseCount = unit.id == "b2.write-clear-email" ? 10 : 8;
				Assert.That(unit.exercises, Has.Length.GreaterThanOrEqualTo(expectedExerciseCount), unit.id);
				var original = unit.exercises.Where(exercise => !exercise.id.EndsWith(".scene")).Take(expectedExerciseCount).ToArray();
				Assert.That(unit.canDo, Has.Length.GreaterThanOrEqualTo(1), unit.id);
				Assert.That(original.Any(exercise => !string.IsNullOrEmpty(exercise.vocabularyTerm)), Is.False, unit.id);
				Assert.That(original.Any(exercise => exercise.HasTranscript), Is.False, unit.id);
				int expectedOpenResponseCount = unit.id == "b2.write-clear-email" ? 4 : 1;
				Assert.That(original.Count(exercise => exercise.openResponse), Is.EqualTo(expectedOpenResponseCount), unit.id);

				foreach (var writtenTask in original.Where(exercise => exercise.openResponse))
				{
					foreach (string answer in writtenTask.answers)
					{
						Assert.That(
							AnswerEvaluator.EvaluateOpenResponse(answer, writtenTask.answers, EvidenceChannel.Writing).Outcome,
							Is.EqualTo(AnswerOutcome.Correct),
							writtenTask.id
						);
					}
				}
			}
		}

		[Test]
		public void V1DAppliedB2UnitsCompleteTheThirtySixUnitRouteWithoutVocabularyExpansion()
		{
			var authoredCurriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var routeUnitIds = new[]
			{
				"a2.ask-to-repeat",
				"a2.agree-on-time",
				"a2.reschedule-meeting",
				"a2.tell-what-happened",
				"a2.explain-problem",
				"b1.learning-progress",
				"b1.clarify-requirements",
				"b1.propose-solutions",
				"b1.explain-reasons",
				"b1.share-experience",
				"b1.disagree-politely",
				"b1.meeting-summary",
				"a2.shop-for-items",
				"a2.ask-directions",
				"a2.phone-calls",
				"b1.meet-new-people",
				"b1.return-refund",
				"b1.household-repair",
				"b1.cv-profile",
				"b1.work-experience",
				"b1.work-requirements",
				"b1.negotiate-deadline",
				"b2.bug-report",
				"b2.architecture-options",
				"b1.share-opinion",
				"b1.support-a-point",
				"b1.express-concerns",
				"b2.negotiate-compromise",
				"b2.write-clear-email",
				"b2.summarize-discussion",
				"b2.weigh-trade-offs",
				"b2.code-review-feedback",
				"b2.write-procedure",
				"b2.follow-complex-instructions",
				"b2.meeting-follow-up",
				"b2.disagree-with-evidence"
			};
			var routeUnits = routeUnitIds
				.Select(id => authoredCurriculum.units.Single(unit => unit.id == id))
				.ToArray();

			Assert.That(routeUnits, Has.Length.EqualTo(36));
			Assert.That(routeUnits.Any(unit => unit.theme == "ideas"), Is.True);
			Assert.That(routeUnits.Any(unit => unit.theme == "work"), Is.True);

			var appliedB2UnitIds = new[]
			{
				"b2.weigh-trade-offs",
				"b2.code-review-feedback",
				"b2.write-procedure",
				"b2.follow-complex-instructions",
				"b2.meeting-follow-up",
				"b2.disagree-with-evidence"
			};
			var appliedB2Units = authoredCurriculum.units
				.Where(unit => appliedB2UnitIds.Contains(unit.id))
				.ToArray();
			Assert.That(appliedB2Units.Select(unit => unit.id), Is.EquivalentTo(appliedB2UnitIds));

			foreach (var unit in appliedB2Units)
			{
				Assert.That(unit.status, Is.EqualTo(UnitStatus.Reviewed), unit.id);
				Assert.That(unit.level, Is.EqualTo("B2"), unit.id);
				bool hasExtendedCoverage = unit.id == "b2.weigh-trade-offs";
				Assert.That(unit.exercises, Has.Length.GreaterThanOrEqualTo(hasExtendedCoverage ? 12 : 8), unit.id);
				var original = unit.exercises.Where(exercise => !exercise.id.EndsWith(".scene")).Take(hasExtendedCoverage ? 12 : 8).ToArray();
				Assert.That(unit.canDo, Has.Length.GreaterThanOrEqualTo(hasExtendedCoverage ? 2 : 1), unit.id);
				Assert.That(original.Any(exercise => !string.IsNullOrEmpty(exercise.vocabularyTerm)), Is.False, unit.id);
				var writtenTasks = original.Where(exercise => exercise.openResponse).ToArray();
				Assert.That(writtenTasks, Has.Length.EqualTo(hasExtendedCoverage ? 4 : 1), unit.id);

				foreach (var writtenTask in writtenTasks)
				foreach (string answer in writtenTask.answers)
				{
					Assert.That(
						AnswerEvaluator.EvaluateTypedRecall(answer, writtenTask.answers, EvidenceChannel.Writing).Outcome,
						Is.EqualTo(AnswerOutcome.Correct),
						writtenTask.id
					);
				}
			}
		}
	}
}