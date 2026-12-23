using System;
using System.Collections.Generic;
using System.Linq;

namespace LearnEnglish.Core
{
	public enum MilestoneMetric
	{
		Practised,
		Recalled,
		Remembered,
		ConfirmedSkills,
		CompletedTopics
	}

	public sealed class Milestone
	{
		public Milestone(string id, MilestoneMetric metric, int goal)
		{
			Id = id;
			Metric = metric;
			Goal = goal;
		}

		public string Id { get; }
		public MilestoneMetric Metric { get; }
		public int Goal { get; }
	}

	public sealed class MilestoneProgress
	{
		public MilestoneProgress(Milestone milestone, int value)
		{
			Milestone = milestone;
			Value = Math.Min(value, milestone.Goal);
		}

		public Milestone Milestone { get; }
		public int Value { get; }
		public bool Earned => Value >= Milestone.Goal;
	}

	public static class Milestones
	{
		public static readonly IReadOnlyList<Milestone> All = new[]
		{
			new Milestone("FirstStep", MilestoneMetric.Practised, 1),
			new Milestone("Recall10", MilestoneMetric.Recalled, 10),
			new Milestone("Skill1", MilestoneMetric.ConfirmedSkills, 1),
			new Milestone("Memory5", MilestoneMetric.Remembered, 5),
			new Milestone("Topic1", MilestoneMetric.CompletedTopics, 1),
			new Milestone("Skill10", MilestoneMetric.ConfirmedSkills, 10),
			new Milestone("Memory50", MilestoneMetric.Remembered, 50),
			new Milestone("Recall100", MilestoneMetric.Recalled, 100),
			new Milestone("Topic10", MilestoneMetric.CompletedTopics, 10),
			new Milestone("Skill40", MilestoneMetric.ConfirmedSkills, 40),
			new Milestone("Memory250", MilestoneMetric.Remembered, 250),
			new Milestone("Recall500", MilestoneMetric.Recalled, 500)
		};

		public static IReadOnlyList<MilestoneProgress> Evaluate(Profile profile, Curriculum curriculum)
		{
			if (profile == null)
				throw new ArgumentNullException(nameof(profile));

			if (curriculum == null)
				throw new ArgumentNullException(nameof(curriculum));

			var practised = new HashSet<string>(
				profile.items.Where(item => item.successes > 0).Select(item => item.id),
				StringComparer.Ordinal
			);
			var values = new Dictionary<MilestoneMetric, int>
			{
				[MilestoneMetric.Practised] = practised.Count,
				[MilestoneMetric.Recalled] = profile.items.Count(item => item.recalls > 0),
				[MilestoneMetric.Remembered] = profile.items.Count(item => item.delayedRecalls > 0),
				[MilestoneMetric.ConfirmedSkills] = profile.confirmedLessons.Count,
				[MilestoneMetric.CompletedTopics] = curriculum.units.Count(unit =>
					unit.exercises.All(exercise => practised.Contains(exercise.id)))
			};
			return All.Select(milestone => new MilestoneProgress(milestone, values[milestone.Metric])).ToArray();
		}
	}
}
