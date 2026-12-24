using System;
using System.Collections.Generic;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class CourseProgressTests
	{
		[Test]
		public void LegacyItemsMapToCumulativeTiers()
		{
			var profile = new Profile
			{
				items = new List<ExerciseProgress>
				{
					new() { id = "a1-1", successes = 0 },
					new() { id = "a1-2", successes = 1, recalls = 1 },
					new() { id = "a2-1", successes = 2, recalls = 2, delayedRecalls = 1 }
				}
			};

			var progress = CourseProgress.Build(CreateCurriculum(), profile, new SkillProfile(), null);

			Assert.That(progress.StateOf("a1-1"), Is.EqualTo(CardProgressState.Practised));
			Assert.That(progress.StateOf("a1-2"), Is.EqualTo(CardProgressState.Recalled));
			Assert.That(progress.StateOf("a2-1"), Is.EqualTo(CardProgressState.Delayed));
			Assert.That(progress.StateOf("a1-3"), Is.EqualTo(CardProgressState.NotStarted));
			AssertTally(progress.Course, 5, 3, 2, 1);
			AssertTally(progress.ForLevel("A1"), 3, 2, 1, 0);
			AssertTally(progress.ForTheme("work"), 2, 1, 1, 1);
			AssertTally(progress.ForUnit("unit-a1"), 3, 2, 1, 0);
		}

		[Test]
		public void MappedExercisesUseSkillEvidenceAndIgnoreLegacyRecords()
		{
			var profile = new Profile
			{
				items = new List<ExerciseProgress> { new() { id = "a2-2", successes = 1, recalls = 1, delayedRecalls = 1 } }
			};
			var skillProfile = new SkillProfile
			{
				skills = new List<SkillProgress>
				{
					new()
					{
						skillId = "intent:test",
						history = new List<AttemptEvidence>
						{
							Evidence("a2-2", AttemptOutcome.Correct, EvidenceChannel.Choice, false, false)
						}
					}
				}
			};

			var progress = CourseProgress.Build(CreateCurriculum(), profile, skillProfile, new[] { "a2-2" });

			Assert.That(progress.StateOf("a2-2"), Is.EqualTo(CardProgressState.Practised));
		}

		[Test]
		public void SkillEvidenceSeparatesAssistedRecallDelayedAndIgnoredOutcomes()
		{
			var skillProfile = new SkillProfile
			{
				skills = new List<SkillProgress>
				{
					new()
					{
						skillId = "intent:test",
						history = new List<AttemptEvidence>
						{
							Evidence("a1-1", AttemptOutcome.Correct, EvidenceChannel.Writing, true, false),
							Evidence("a1-2", AttemptOutcome.Correct, EvidenceChannel.Writing, false, false),
							Evidence("a1-3", AttemptOutcome.Correct, EvidenceChannel.Writing, false, true),
							Evidence("a2-1", AttemptOutcome.Skipped, EvidenceChannel.Writing, false, false),
							Evidence("a2-2", AttemptOutcome.SelfReported, EvidenceChannel.SelfReported, false, false),
							Evidence("a2-2", AttemptOutcome.Incorrect, EvidenceChannel.Writing, false, true),
							Evidence("personal-1", AttemptOutcome.Correct, EvidenceChannel.Writing, false, false)
						}
					}
				}
			};

			var progress = CourseProgress.Build(CreateCurriculum(), new Profile(), skillProfile, null);

			Assert.That(progress.StateOf("a1-1"), Is.EqualTo(CardProgressState.Practised));
			Assert.That(progress.StateOf("a1-2"), Is.EqualTo(CardProgressState.Recalled));
			Assert.That(progress.StateOf("a1-3"), Is.EqualTo(CardProgressState.Delayed));
			Assert.That(progress.StateOf("a2-1"), Is.EqualTo(CardProgressState.NotStarted));
			Assert.That(progress.StateOf("a2-2"), Is.EqualTo(CardProgressState.Practised));
			Assert.That(progress.StateOf("personal-1"), Is.EqualTo(CardProgressState.NotStarted));
			Assert.That(progress.Course.Total, Is.EqualTo(5));
		}

		[Test]
		public void LaterMistakesNeverLowerAnEarnedTier()
		{
			var skillProfile = new SkillProfile
			{
				skills = new List<SkillProgress>
				{
					new()
					{
						skillId = "intent:test",
						history = new List<AttemptEvidence>
						{
							Evidence("a1-1", AttemptOutcome.Correct, EvidenceChannel.Writing, false, false),
							Evidence("a1-1", AttemptOutcome.Incorrect, EvidenceChannel.Writing, false, true)
						}
					}
				}
			};

			var progress = CourseProgress.Build(CreateCurriculum(), new Profile(), skillProfile, null);

			Assert.That(progress.StateOf("a1-1"), Is.EqualTo(CardProgressState.Recalled));
		}

		[Test]
		public void TopicCountsDistinguishStartedFromFullyRecalled()
		{
			var profile = new Profile
			{
				items = new List<ExerciseProgress>
				{
					new() { id = "a1-1", recalls = 1, successes = 1 },
					new() { id = "a2-1", recalls = 1, successes = 1 },
					new() { id = "a2-2", recalls = 1, successes = 1 }
				}
			};

			var progress = CourseProgress.Build(CreateCurriculum(), profile, new SkillProfile(), null);

			Assert.That(progress.Topics, Is.EqualTo(2));
			Assert.That(progress.TopicsStarted, Is.EqualTo(2));
			Assert.That(progress.TopicsRecalled, Is.EqualTo(1));
		}

		[Test]
		public void GainsCountOnlyTierChangesSinceTheBaseline()
		{
			var curriculum = CreateCurriculum();
			var before = CourseProgress.Build(curriculum, new Profile
			{
				items = new List<ExerciseProgress>
				{
					new() { id = "a1-1", successes = 1, recalls = 1 },
					new() { id = "a1-2" }
				}
			}, new SkillProfile(), null);
			var after = CourseProgress.Build(curriculum, new Profile
			{
				items = new List<ExerciseProgress>
				{
					new() { id = "a1-1", successes = 2, recalls = 2, delayedRecalls = 1 },
					new() { id = "a1-2", successes = 1, recalls = 1 },
					new() { id = "a1-3" }
				}
			}, new SkillProfile(), null);

			var gain = after.GainsSince(before);

			Assert.That(gain.Practised, Is.EqualTo(1));
			Assert.That(gain.Recalled, Is.EqualTo(1));
			Assert.That(gain.Delayed, Is.EqualTo(1));
			Assert.That(before.GainsSince(before).IsEmpty, Is.True);
		}

		[Test]
		public void GainsSinceRejectsNullBaseline()
		{
			var progress = CourseProgress.Build(CreateCurriculum(), new Profile(), new SkillProfile(), null);
			var exception = Assert.Throws<ArgumentNullException>(() => progress.GainsSince(null));

			Assert.That(exception.ParamName, Is.EqualTo("baseline"));
		}

		[Test]
		public void BuildRequiresCurriculumAndToleratesMissingProfiles()
		{
			Assert.Throws<ArgumentNullException>(() => CourseProgress.Build(null, new Profile(), new SkillProfile(), null));

			var progress = CourseProgress.Build(CreateCurriculum(), null, null, null);

			AssertTally(progress.Course, 5, 0, 0, 0);
			Assert.That(progress.TopicsStarted, Is.Zero);
		}

		private static void AssertTally(ProgressTally tally, int total, int practised, int recalled, int delayed)
		{
			Assert.That(tally.Total, Is.EqualTo(total), "total");
			Assert.That(tally.Practised, Is.EqualTo(practised), "practised");
			Assert.That(tally.Recalled, Is.EqualTo(recalled), "recalled");
			Assert.That(tally.Delayed, Is.EqualTo(delayed), "delayed");
		}

		private static AttemptEvidence Evidence(string exerciseId, string result, string channel, bool assisted, bool due) =>
			new()
			{
				variantId = exerciseId,
				skillId = "intent:test",
				result = result,
				channel = channel,
				assisted = assisted,
				isDueReview = due
			};

		private static Curriculum CreateCurriculum() => new()
		{
			units = new[]
			{
				new Unit
				{
					id = "unit-a1",
					level = "A1",
					theme = "people",
					title = "People",
					exercises = new[] { new Exercise { id = "a1-1" }, new Exercise { id = "a1-2" }, new Exercise { id = "a1-3" } }
				},
				new Unit
				{
					id = "unit-a2",
					level = "A2",
					theme = "work",
					title = "Work",
					exercises = new[] { new Exercise { id = "a2-1" }, new Exercise { id = "a2-2" } }
				}
			}
		};
	}
}
