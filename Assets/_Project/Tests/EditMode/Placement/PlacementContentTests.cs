using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class PlacementContentTests : LearningTestBase
	{
		[Test]
		public void PlacementHasSixHeldOutItemsPerLevelAndCurriculumStillValidates()
		{
			_curriculum.Validate();
			Assert.That(_curriculum.HasPlacement, Is.True);
			Assert.That(_curriculum.placement.Length, Is.EqualTo(24));
			foreach (string level in PlacementCheck.Levels)
				Assert.That(_curriculum.placement.Count(x => x.level == level), Is.EqualTo(PlacementCheck.ItemsPerLevel));

			var exerciseIds = _curriculum.Exercises.Select(x => x.id).ToHashSet();
			Assert.That(_curriculum.placement.Any(x => exerciseIds.Contains(x.id)), Is.False);
		}

		[Test]
		public void PlacementWritingProbesAreHeldOutAndOnlyCompareAuthoredExamples()
		{
			_curriculum.Validate();
			var writingProbes = _curriculum.placementProbes
				.Where(probe => probe.skill == PlacementSkills.Writing).ToArray();
			Assert.That(writingProbes, Has.Length.EqualTo(PlacementCheck.Levels.Length));
			Assert.That(writingProbes.Select(probe => probe.level).OrderBy(level => level),
				Is.EqualTo(PlacementCheck.Levels.OrderBy(level => level)));

			var exerciseIds = _curriculum.Exercises.Select(exercise => exercise.id).ToHashSet();
			Assert.That(writingProbes.Any(probe => exerciseIds.Contains(probe.id)), Is.False);
			Assert.That(writingProbes.Any(probe => _curriculum.placement.Any(item => item.id == probe.id)), Is.False);

			var probe = writingProbes.Single(item => item.level == "A1");
			var diagnostic = new PlacementDiagnostic(probe);
			diagnostic.AnswerWriting(probe.samples[0]);
			Assert.That(diagnostic.WritingAnswered, Is.True);
			Assert.That(diagnostic.WritingMatchesSample, Is.True);
			diagnostic.AnswerWriting("Hi Alex, I work in a café.");
			Assert.That(diagnostic.WritingAnswered, Is.True);
			Assert.That(diagnostic.WritingMatchesSample, Is.False);
		}

		[Test]
		public void PlacementWritingProbeRejectsUntrimmedAuthoredSample()
		{
			var probe = _curriculum.placementProbes.Single(item =>
				item.skill == PlacementSkills.Writing && item.level == "A1");
			probe.samples[0] = " " + probe.samples[0];

			Assert.Throws<System.ArgumentException>(() => probe.Validate());
		}

		[Test]
		public void PlacementDiagnosticKeepsSpeakingAsSelfReported()
		{
			var writing = _curriculum.placementProbes.Single(probe =>
				probe.skill == PlacementSkills.Writing && probe.level == "A2");
			var diagnostic = new PlacementDiagnostic(writing);

			diagnostic.ReportSpeakingSelfAssessment(PlacementSpeakingSelfReport.NeedSupport);
			Assert.That(diagnostic.SpeakingSelfReport, Is.EqualTo(PlacementSpeakingSelfReport.NeedSupport));
		}

		[Test]
		public void PlacementDiagnosticsCanBeSkippedWithoutAcceptingLaterResponses()
		{
			var writing = _curriculum.placementProbes.Single(probe =>
				probe.skill == PlacementSkills.Writing && probe.level == "B1");
			var diagnostic = new PlacementDiagnostic(writing);

			diagnostic.Skip();

			Assert.That(diagnostic.Skipped, Is.True);
			Assert.Throws<System.InvalidOperationException>(() => diagnostic.AnswerWriting(writing.samples[0]));
			Assert.Throws<System.InvalidOperationException>(() =>
				diagnostic.ReportSpeakingSelfAssessment(PlacementSpeakingSelfReport.CanManageFamiliarTopics));
		}
	}
}