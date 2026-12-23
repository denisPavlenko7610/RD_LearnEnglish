using System;
using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal sealed class RewardPresenter
	{
		private const string EarnedClass = "milestone-earned";
		private const string StampClass = "week-stamp-earned";
		private const string PostcardMedal = "milestone-postcard";
		private readonly EverydayView _view;
		private readonly HashSet<string> _earned = new(StringComparer.Ordinal);
		private string _nextMedal;
		private string _weekIcon;

		internal RewardPresenter(EverydayView view)
		{
			_view = view;
		}

		internal void Bind()
		{
			foreach (string key in new[] { "milestonesTitle", "milestonesNote" })
				_view.L(key).text = _view.T(key);
			foreach (var milestone in Milestones.All)
				_view.E("milestone" + milestone.Id).Q<Label>(className: "milestone-name").text =
					_view.T("milestone" + milestone.Id);
			_view.B("weekOpen").text = _view.T("weekOpen");
			_view.B("weekOpen").clicked += OpenWeeklyTheme;
			foreach (var progress in Evaluate().Where(progress => progress.Earned))
				_earned.Add(progress.Milestone.Id);
		}

		internal void AnnounceNewMilestones()
		{
			foreach (var progress in Evaluate())
			{
				var milestone = progress.Milestone;
				if (!progress.Earned || !_earned.Add(milestone.Id))
					continue;

				_view.EffectsPresenter.ShowReward(
					MedalClass(milestone.Metric),
					_view.T("milestoneEarned"),
					_view.T("milestone" + milestone.Id)
				);
			}
		}

		internal void RecordFinishedLesson(Unit unit, int lesson)
		{
			var now = _view.Clock.UtcNow;
			int postcards = _view.SettingsSession.Postcards;
			if (!_view.SettingsSession.RecordWeeklyThemeLesson(unit.theme, unit.id + "#" + lesson, now))
				return;

			_view.SettingsPresenter.SaveSettings(false);
			if (_view.SettingsSession.Postcards > postcards)
				_view.EffectsPresenter.ShowReward(PostcardMedal, _view.T("postcardEarned"),
					_view.T("postcardEarnedNote", ThemeName(now)));
		}

		internal void RenderHome()
		{
			var now = _view.Clock.UtcNow;
			int lessons = _view.SettingsSession.WeeklyThemeLessons(now);
			_view.L("weekTitle").text = _view.T("weekTitle", ThemeName(now));
			_view.L("weekNote").text = lessons >= WeeklyTheme.LessonGoal
				? _view.T("weekDone")
				: _view.T("weekNote", lessons, WeeklyTheme.LessonGoal);
			var icon = _view.E("weekIcon");
			if (_weekIcon != null)
				icon.RemoveFromClassList(_weekIcon);
			_weekIcon = "subject-icon-" + WeeklyTheme.ThemeOf(now);
			icon.AddToClassList(_weekIcon);
			int stamp = 0;
			foreach (var element in _view.E("weekCard").Query(className: "week-stamp").ToList())
				element.EnableInClassList(StampClass, stamp++ < lessons);

			var next = Evaluate().FirstOrDefault(progress => !progress.Earned);
			_view.Show("nextMilestone", next != null);
			if (next == null)
				return;

			var card = _view.E("nextMilestone");
			if (_nextMedal != null)
				card.RemoveFromClassList(_nextMedal);
			_nextMedal = MedalClass(next.Milestone.Metric);
			card.AddToClassList(_nextMedal);
			_view.L("nextMilestoneText").text = _view.T("nextMilestone", _view.T("milestone" + next.Milestone.Id),
				next.Value, next.Milestone.Goal);
		}

		internal void RenderProgress()
		{
			_view.L("postcardCount").text = _view.T("postcardCount", _view.SettingsSession.Postcards);
			foreach (var progress in Evaluate())
			{
				var badge = _view.E("milestone" + progress.Milestone.Id);
				badge.EnableInClassList(EarnedClass, progress.Earned);
				badge.Q<Label>(className: "milestone-value").text = progress.Earned
					? _view.T("milestoneDone")
					: _view.T("milestoneValue", progress.Value, progress.Milestone.Goal);
			}
		}

		private IReadOnlyList<MilestoneProgress> Evaluate() =>
			Milestones.Evaluate(_view.Session.Profile, _view.Curriculum);

		private string ThemeName(DateTime now) => _view.T("subject_" + WeeklyTheme.ThemeOf(now));

		private void OpenWeeklyTheme()
		{
			_view.NavigationPresenter.NavigateToPractice();
			_view.PracticePresenter.SelectSubject(WeeklyTheme.ThemeOf(_view.Clock.UtcNow));
		}

		private static string MedalClass(MilestoneMetric metric) => metric switch
		{
			MilestoneMetric.Practised => "milestone-first",
			MilestoneMetric.Recalled => "milestone-recall",
			MilestoneMetric.Remembered => "milestone-memory",
			MilestoneMetric.ConfirmedSkills => "milestone-skill",
			_ => "milestone-topic"
		};
	}
}
