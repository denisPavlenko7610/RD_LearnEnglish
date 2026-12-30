using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal sealed class ProgressPresenter
	{
		private readonly EverydayView _view;

		internal ProgressPresenter(EverydayView view)
		{
			_view = view;
		}

		private static readonly string[] ProgressChannelOrder =
		{
			EvidenceChannel.Viewing,
			EvidenceChannel.Choice,
			EvidenceChannel.Matching,
			EvidenceChannel.Assembly,
			EvidenceChannel.Writing,
			EvidenceChannel.Reading,
			EvidenceChannel.Listening,
			EvidenceChannel.SelfReported
		};
		private bool _weeklyReviewSaving;
		internal bool WeeklyReviewSaveFailed { get; set; }
		internal bool WeeklyGoalSaveFailed { get; set; }

		private const int RoadmapRowHeight = 108;
		private const int SkillRowHeight = 250;
		private ListView _progressSkillList;
		private List<ProgressSkillRow> _progressRows = new();
		private const string RoadmapRowName = "roadmapUnitRow";
		private readonly Dictionary<string, ListView> _courseRoadmapLists = new(StringComparer.Ordinal);
		private CourseProgress _sessionBaseline;
		internal bool ProgressOpen { get; set; }

		private sealed class ProgressSkillRow
		{
			public ProgressSkillRow(
				SkillItem skill,
				SkillKnowledgeStatus status,
				int independentCount,
				bool hasDelayedRecall,
				int distinctContextCount,
				bool needsRefresh,
				string channelSummary
			)
			{
				Skill = skill;
				Status = status;
				IndependentCount = independentCount;
				HasDelayedRecall = hasDelayedRecall;
				DistinctContextCount = distinctContextCount;
				NeedsRefresh = needsRefresh;
				ChannelSummary = channelSummary;
			}

			public SkillItem Skill { get; }
			public SkillKnowledgeStatus Status { get; }
			public int IndependentCount { get; }
			public bool HasDelayedRecall { get; }
			public int DistinctContextCount { get; }
			public bool NeedsRefresh { get; }
			public string ChannelSummary { get; }
		}

		private sealed class CourseRoadmapRow
		{
			public CourseRoadmapRow(Unit unit, ProgressTally progress, bool isCurrent, bool placed)
			{
				Unit = unit;
				Progress = progress;
				IsCurrent = isCurrent;
				Placed = placed;
			}

			public Unit Unit { get; }
			public ProgressTally Progress { get; }
			public bool IsCurrent { get; }
			public bool Placed { get; }
		}

		internal void BindProgressUi()
		{
			_view.B("progressButton").text = _view.T("progressButton");
			_view.B("progressButton").clicked += OpenProgress;
			_view.B("progressBackButton").clicked += CloseProgress;
			_view.Root.Q<Foldout>("progressBreakdown").text = _view.T("progressBreakdown");
			_view.L("progressScreenTitle").text = _view.T("progressScreenTitle");
			_view.L("progressScreenNote").text = _view.T("progressScreenNote");
			_view.L("progressSkillCountLabel").text = _view.T("progressSkillCountLabel");
			_view.L("progressIndependentCountLabel").text = _view.T("progressIndependentCountLabel");
			_view.L("progressAppliedCountLabel").text = _view.T("progressAppliedCountLabel");
			_view.L("progressNeedsRefreshCountLabel").text = _view.T("progressNeedsRefreshCountLabel");
			_view.L("progressChannelsNote").text = _view.T("progressChannelsNote");
			_view.L("progressSkillListEmpty").text = _view.T("progressSkillListEmpty");
			_view.L("progressSkillsTitle").text = _view.T("progressSkillsTitle");
			foreach (string key in new[]
				{
					"courseProgressTitle", "courseLegendDelayed", "courseLegendRecalled", "courseLegendPractised",
					"courseLegendNotStarted", "courseProgressNote", "levelProgressTitle", "levelProgressNote",
					"themeProgressTitle", "courseRoadmapTitle", "courseRoadmapNote", "courseRoadmapEmpty"
				})
				_view.L(key).text = _view.T(key);
			_view.L("weeklyReviewTitle").text = _view.T("weeklyReviewTitle");
			_view.L("weeklyReviewActivityNote").text = _view.T("weeklyReviewActivityNote");
			_view.L("weeklyReviewGoalLabel").text = _view.T("weeklyReviewGoalLabel");
			_view.L("weeklyReviewGoalNote").text = _view.T("weeklyReviewGoalNote");
			_view.B("weeklyReviewRetry").text = _view.T("weeklyReviewRetry");
			_view.B("weeklyGoalRetry").text = _view.T("weeklyGoalRetry");
			_view.B("weeklyReviewRetry").clicked += RetryWeeklyReviewSave;
			_view.B("weeklyGoalRetry").clicked += RetryWeeklyGoalSave;
			var weeklyGoalChoice = _view.Root.Q<DropdownField>("weeklyGoalChoice");
			weeklyGoalChoice.choices = AppSettings.WeeklyGoalOptions.Select(WeeklyGoalChoiceLabel).ToList();
			weeklyGoalChoice.RegisterValueChangedCallback(evt => SelectWeeklyGoal(evt.newValue));
			_progressSkillList = _view.Root.Q<ListView>("progressSkillList");
			if (_progressSkillList == null || _progressSkillList.itemTemplate == null)
				throw new InvalidOperationException("Progress screen requires its authored ListView item template.");

			_progressSkillList.selectionType = SelectionType.None;
			_progressSkillList.bindItem = BindProgressSkillRow;
			foreach (string level in Curriculum.Levels)
			{
				var list = _view.Root.Q<ListView>("courseRoadmapList" + level);
				if (list == null || list.itemTemplate == null)
					throw new InvalidOperationException("Progress screen requires its authored course roadmap ListView item template.");

				list.selectionType = SelectionType.None;
				list.bindItem = (element, index) => BindCourseRoadmapRow(list, element, index);
				_courseRoadmapLists[level] = list;
			}

			ApplyTextScale(_view.SettingsSession.TextScale);
		}

		internal void ApplyTextScale(int percent)
		{
			int extra = (percent - TextScales.Default) * 32 / 30;
			foreach (var list in _courseRoadmapLists.Values)
				ResizeRows(list, RoadmapRowHeight + extra);

			ResizeRows(_progressSkillList, SkillRowHeight + extra * 2);
		}

		private static void ResizeRows(ListView list, int height)
		{
			if (list == null)
				return;

			list.fixedItemHeight = height;
			if (list.itemsSource != null)
				list.style.height = list.itemsSource.Count * height;
		}

		internal void OpenProgress()
		{
			if (!_view.NavigationPresenter.CanNavigateMainNavigation())
				return;

			_view.RehearsalPresenter.ClearRehearsal();
			ProgressOpen = true;
			_view.SettingsOpen = false;
			_view.VocabularyPresenter.VocabularyOpen = false;
			_view.PersonalVocabularyPresenter.PersonalVocabularyOpen = false;
			_view.StoriesPresenter.CloseReader();
			_view.AdventurePresenter.Close();
			_view.Show(EverydayUi.homeScreen, false);
			_view.Show(EverydayUi.lessonScreen, false);
			_view.Show(EverydayUi.settingsScreen, false);
			_view.Show(EverydayUi.vocabularyScreen, false);
			_view.Show(EverydayUi.personalVocabularyScreen, false);
			_view.Show(EverydayUi.placementScreen, false);
			_view.Show("storyScreen", false);
			_view.Show("adventureScreen", false);
			_view.Show("progressScreen", true);
			_view.B(EverydayUi.settingsButton).EnableInClassList(EverydayView.Selected, false);
			_view.Root.Q<ScrollView>("progressScreen").scrollOffset = Vector2.zero;
			RenderProgress();
			_view.B("progressBackButton").text = _view.NavigationPresenter.HomeLabel();
		}

		internal void CloseProgress()
		{
			if (!CanLeaveProgress())
				return;

			ProgressOpen = false;
			_view.Show("progressScreen", false);
			_view.ShowHome();
		}

		private bool CanLeaveProgress() => ProgressOpen && !_view.Busy && !_view.Session.HasPendingSave &&
			!_view.PersonalVocabularyPresenter.PersonalVocabularySession.HasPendingSave &&
			_view.StoriesPresenter.StoryProgressSession?.HasPendingSave != true;

		private void OpenTopic(Unit unit)
		{
			if (!CanLeaveProgress())
				return;

			ProgressOpen = false;
			_view.HomeNavigationTarget = EverydayView.MainNavPractice;
			_view.PracticePresenter.OpenCatalog();
			_view.ShowHome();
			_view.PracticePresenter.OpenUnit(Array.IndexOf(_view.Curriculum.units, unit));
		}

		internal CourseProgress BuildCourseProgress() => CourseProgress.Build(
			_view.Curriculum,
			_view.Session.Profile,
			_view.Session.SkillProfile,
			_view.SkillCatalog?.LegacyMappedExerciseIds
		);

		internal void RenderHomeProgress()
		{
			var progress = BuildCourseProgress();
			var routeUnit = _view.CourseTopic;
			if (routeUnit == null)
			{
				_view.L("homeRouteProgress").text = _view.T("homeRouteProgressNone");
				return;
			}

			var unitTally = progress.ForUnit(routeUnit.id);
			_view.L("homeRouteProgress").text = _view.T(
				"homeRouteProgress",
				_view.PracticePresenter.LevelLabel(routeUnit.level),
				routeUnit.title,
				unitTally.Recalled,
				unitTally.Total
			);
		}

		internal void CaptureSessionBaseline() => _sessionBaseline = BuildCourseProgress();

		internal void RenderLessonTopicProgress(Unit unit)
		{
			bool visible = unit != null && unit.personalEntryId == null && _view.Curriculum.units.Contains(unit);
			_view.Show("lessonTopicProgress", visible);
			if (!visible)
				return;

			var tally = BuildCourseProgress().ForUnit(unit.id);
			_view.L("lessonTopicProgress").text = _view.T("lessonTopicProgress", tally.Recalled, tally.Total);
		}

		internal void RenderSessionProgress(Unit unit)
		{
			bool visible = _sessionBaseline != null && !_view.Session.CurrentIsPersonalVocabulary;
			_view.Show("doneProgress", visible);
			if (!visible)
				return;

			var progress = BuildCourseProgress();
			var gain = progress.GainsSince(_sessionBaseline);
			string text = gain.IsEmpty
				? _view.T("doneProgressNone")
				: _view.T("doneProgressGain", gain.Practised, gain.Recalled, gain.Delayed);
			if (unit != null && unit.personalEntryId == null && _view.Curriculum.units.Contains(unit))
			{
				var tally = progress.ForUnit(unit.id);
				text += " " + _view.T("doneProgressTopic", unit.title, tally.Recalled, tally.Total);
			}

			_view.L("doneProgress").text = text;
		}

		internal static void RenderStack(VisualElement bar, ProgressTally tally)
		{
			float total = Math.Max(1, tally.Total);
			bar.Q(className: "progress-stack-delayed").style.width = Length.Percent(100f * tally.Delayed / total);
			bar.Q(className: "progress-stack-recalled").style.width =
				Length.Percent(100f * (tally.Recalled - tally.Delayed) / total);
			bar.Q(className: "progress-stack-practised").style.width =
				Length.Percent(100f * (tally.Practised - tally.Recalled) / total);
		}

		private void RenderCourseProgress(CourseProgress progress)
		{
			var course = progress.Course;
			_view.L("courseProgressSummary").text = _view.T(
				"courseProgressSummary",
				course.Recalled,
				course.Delayed,
				course.Practised,
				course.Total
			);
			RenderStack(_view.E("courseProgressBar"), course);
			_view.L("courseProgressTopics").text = _view.T(
				"courseProgressTopics",
				progress.TopicsStarted,
				progress.TopicsRecalled,
				progress.Topics
			);
			foreach (string level in Curriculum.Levels)
				RenderBreakdownRow("levelProgress" + level, _view.PracticePresenter.LevelLabel(level), progress.ForLevel(level));
			foreach (string theme in Themes.Ids)
				RenderBreakdownRow("themeProgress" + theme, _view.T("subject_" + theme), progress.ForTheme(theme));
		}

		private void RenderCourseRoadmap()
		{
			string currentUnitId = _view.CourseTopic?.id;
			var profile = _view.Session.Profile;
			var attempted = profile.items.Select(item => item.id).ToHashSet(StringComparer.Ordinal);
			var rows = CourseRoute.Available(_view.Curriculum)
				.Select(unit => new CourseRoadmapRow(
					unit,
					new ProgressTally(unit.exercises.Length,
						unit.exercises.Count(exercise => attempted.Contains(exercise.id)), 0, 0),
					string.Equals(unit.id, currentUnitId, StringComparison.Ordinal),
					CourseRoute.PassedByPlacement(profile, unit)
				))
				.ToList();
			_view.Show("courseRoadmapEmpty", rows.Count == 0);
			foreach (string level in Curriculum.Levels)
			{
				var levelRows = rows.Where(row => row.Unit.level == level).ToList();
				int complete = levelRows.Count(row => row.Placed || row.Progress.Practised == row.Progress.Total);
				var group = _view.Root.Q<Foldout>("courseRoadmapGroup" + level);
				group.EnableInClassList(EverydayView.Hidden, levelRows.Count == 0);
				group.text = _view.T("courseRoadmapLevel", _view.PracticePresenter.LevelLabel(level), complete,
					levelRows.Count);
				group.SetValueWithoutNotify(levelRows.Any(row => row.IsCurrent));
				var list = _courseRoadmapLists[level];
				var strips = Enumerable.Range(0, (levelRows.Count + 1) / 2)
					.Select(index => levelRows.Skip(index * 2).Take(2).ToArray()).ToList();
				list.style.height = strips.Count * list.fixedItemHeight;
				list.itemsSource = strips;
				list.Rebuild();
			}
		}

		private void RenderBreakdownRow(string name, string title, ProgressTally tally)
		{
			_view.Show(name + "Row", tally.Total > 0);
			if (tally.Total == 0)
				return;

			_view.L(name).text = _view.T(
				"progressBreakdownRow",
				title,
				tally.Recalled,
				tally.Delayed,
				tally.Practised,
				tally.Total
			);
			RenderStack(_view.E(name + "Bar"), tally);
		}

		private void RenderProgress()
		{
			var courseProgress = BuildCourseProgress();
			_view.RewardPresenter.RenderProgress();
			RenderCourseProgress(courseProgress);
			RenderCourseRoadmap();
			RenderWeeklyReview();
			var profile = _view.Session.SkillProfile;
			var progressById = profile.skills.ToDictionary(progress => progress.skillId, StringComparer.Ordinal);
			IEnumerable<SkillItem> skills = _view.SkillCatalog == null ? Array.Empty<SkillItem>()
				: _view.SkillCatalog.Skills;
			_progressRows = skills
				.OrderBy(skill => skill.theme, StringComparer.Ordinal)
				.ThenBy(skill => Array.IndexOf(Curriculum.Levels, skill.level))
				.ThenBy(skill => skill.title, StringComparer.Ordinal)
				.Select(skill =>
				{
					var progress = progressById.TryGetValue(skill.id, out var savedProgress)
						? savedProgress
						: new SkillProgress { skillId = skill.id };
					var assessment = SkillKnowledgePolicy.Assess(progress, _view.Clock.UtcNow);
					return new ProgressSkillRow(
						skill,
						assessment.Status,
						progress.independentCount,
						!string.IsNullOrEmpty(progress.lastDelayedRecallUtc),
						progress.distinctContextCount,
						assessment.NeedsRefresh,
						ProgressChannelSummary(progress)
					);
				})
				.ToList();

			_view.L("progressSkillCount").text = _progressRows.Count.ToString();
			_view.L("progressIndependentCount").text = _progressRows.Count(row => row.IndependentCount > 0).ToString();
			_view.L("progressAppliedCount").text = _progressRows.Count(row =>
				row.Status == SkillKnowledgeStatus.Applied).ToString();
			_view.L("progressNeedsRefreshCount").text = _progressRows.Count(row => row.NeedsRefresh).ToString();
			_progressSkillList.style.height = _progressRows.Count * _progressSkillList.fixedItemHeight;
			_progressSkillList.itemsSource = _progressRows;
			_progressSkillList.EnableInClassList(EverydayView.Hidden, _progressRows.Count == 0);
			_view.Show("progressSkillListEmpty", _progressRows.Count == 0);
			_progressSkillList.Rebuild();
		}

		private void RenderWeeklyReview()
		{
			_view.Show("weeklyReviewCard", _view.WeeklyReviewSession != null);
			if (_view.WeeklyReviewSession == null)
				return;

			var week = _view.WeeklyReviewSession.CurrentWeek;
			int minutes = (int)Math.Floor(week.TotalSeconds / 60d);
			int goal = _view.SettingsSession.WeeklyGoalMinutes;
			_view.L("weeklyReviewTime").text = _view.T(
				goal == 0 ? "weeklyReviewTimeNoGoal" : "weeklyReviewTimeWithGoal",
				goal == 0 ? new object[] { minutes } : new object[] { minutes, goal }
			);
			var goalChoice = _view.Root.Q<DropdownField>("weeklyGoalChoice");
			goalChoice.SetValueWithoutNotify(WeeklyGoalChoiceLabel(goal));
			int completedStories = 0;
			int storiesCompletedThisWeek = 0;
			DateTime weekStart = WeeklyReviewDocument.WeekStartUtc(_view.Clock.UtcNow);
			if (_view.StoriesPresenter.StoryProgressSession != null)
			{
				foreach (var story in _view.StoriesPresenter.StoryProgressSession.Stories)
				{
					var progress = _view.StoriesPresenter.StoryProgressSession.ProgressFor(story.id);
					if (progress?.completed != true)
						continue;

					completedStories++;
					if (DateTime.TryParse(
						progress.completedUtc,
						CultureInfo.InvariantCulture,
						DateTimeStyles.RoundtripKind,
						out var completedUtc
					) && completedUtc >= weekStart && completedUtc < weekStart.AddDays(7))
						storiesCompletedThisWeek++;
				}
			}

			_view.L("weeklyReviewStories").text = _view.T("weeklyReviewStories", completedStories,
				storiesCompletedThisWeek);
			double totalSeconds = Math.Max(1d, week.TotalSeconds);
			RenderWeeklyStrand(PracticeStrand.Input, "weeklyReviewInput", "weeklyReviewInputMeter",
				"weeklyReviewStrandInput", week, totalSeconds);
			RenderWeeklyStrand(PracticeStrand.Output, "weeklyReviewOutput", "weeklyReviewOutputMeter",
				"weeklyReviewStrandOutput", week, totalSeconds);
			RenderWeeklyStrand(PracticeStrand.LanguageFocus, "weeklyReviewLanguage", "weeklyReviewLanguageMeter",
				"weeklyReviewStrandLanguage", week, totalSeconds);
			RenderWeeklyStrand(PracticeStrand.Fluency, "weeklyReviewFluency", "weeklyReviewFluencyMeter",
				"weeklyReviewStrandFluency", week, totalSeconds);
			string status = _view.WeeklyReviewSession.WritesBlocked
				? _view.T("weeklyReviewSaveBlocked")
				: WeeklyReviewSaveFailed ? _view.T("weeklyReviewSaveFailed") : string.Empty;
			_view.L("weeklyReviewStatus").text = status;
			_view.Show("weeklyReviewStatus", !string.IsNullOrEmpty(status));
			_view.Show("weeklyReviewRetry", WeeklyReviewSaveFailed && !_view.WeeklyReviewSession.WritesBlocked);
			if (!WeeklyGoalSaveFailed && !_view.SettingsSession.HasPendingSave)
				_view.L("weeklyGoalStatus").text = string.Empty;
			_view.Show("weeklyGoalRetry", WeeklyGoalSaveFailed);
		}

		private void RenderWeeklyStrand(
			string strand,
			string labelName,
			string meterName,
			string labelKey,
			WeeklyPracticeWeek week,
			double totalSeconds
		)
		{
			double seconds = week.SecondsFor(strand);
			_view.L(labelName).text = _view.T(labelKey, (int)Math.Floor(seconds / 60d));
			var meter = _view.Root.Q<ProgressBar>(meterName);
			meter.lowValue = 0f;
			meter.highValue = (float)totalSeconds;
			meter.value = (float)seconds;
		}

		private string WeeklyGoalChoiceLabel(int minutes) => minutes == 0
			? _view.T("weeklyReviewGoalOff")
			: _view.T("weeklyReviewGoalMinutes", minutes);

		private void SelectWeeklyGoal(string value)
		{
			int minutes = -1;
			foreach (int option in AppSettings.WeeklyGoalOptions)
			{
				if (WeeklyGoalChoiceLabel(option) == value)
				{
					minutes = option;
					break;
				}
			}

			if (minutes < 0 || !_view.SettingsSession.SelectWeeklyGoalMinutes(minutes))
				return;

			WeeklyGoalSaveFailed = false;
			_view.L("weeklyGoalStatus").text = string.Empty;
			_view.Show("weeklyGoalRetry", false);
			RenderWeeklyReview();
			_view.SettingsPresenter.SaveSettings(false);
		}

		private void RetryWeeklyGoalSave()
		{
			WeeklyGoalSaveFailed = false;
			_view.SettingsPresenter.SaveSettings(false);
		}

		private void RetryWeeklyReviewSave()
		{
			WeeklyReviewSaveFailed = false;
			PersistWeeklyReview();
		}

		internal async void PersistWeeklyReview()
		{
			if (_view.WeeklyReviewSession == null || _view.WeeklyReviewSession.WritesBlocked ||
				!_view.WeeklyReviewSession.HasPendingSave || _weeklyReviewSaving)
				return;

			_weeklyReviewSaving = true;
			await _view.RunBusyAsync(
				() => _view.WeeklyReviewSession.PersistAsync(),
				() =>
				{
					if (ProgressOpen)
						RenderWeeklyReview();
				},
				error =>
				{
					Debug.LogWarning("Weekly review save failed: " + error);
					WeeklyReviewSaveFailed = true;
				},
				onSuccess: () => WeeklyReviewSaveFailed = false,
				onFinally: () => _weeklyReviewSaving = false,
				trackBusy: false
			);
		}

		internal string CurrentPracticeStrand()
		{
			if (_view.Root == null || _view.SettingsOpen || ProgressOpen || _view.VocabularyPresenter.VocabularyOpen ||
				_view.PersonalVocabularyPresenter.PersonalVocabularyOpen ||
				_view.PlacementPresenter.PlacementOpen || _view.LessonExitOpen)
				return null;

			if (_view.StoriesPresenter.StoryProgressSession?.CurrentStory != null &&
				!_view.E("storyReader").ClassListContains(EverydayView.Hidden))
				return PracticeStrand.Input;
			if (_view.AdventurePresenter.InScene)
				return PracticeStrand.Input;
			if (!_view.LessonOpen || _view.LessonDone)
				return null;
			if (_view.RehearsalPresenter.IsFluencyPracticeActive)
				return PracticeStrand.Fluency;
			if (_view.MissionPresenter.MissionSession?.State == MissionSessionState.Running)
				return PracticeStrand.Output;
			if (_view.IntroOpen)
				return PracticeStrand.LanguageFocus;

			return PracticeStrand.ForExercise(_view.Session.Current);
		}

		private void BindProgressSkillRow(VisualElement element, int index)
		{
			if (index < 0 || index >= _progressRows.Count)
				return;

			var row = _progressRows[index];
			element.Q<Label>("progressSkillTheme").text = _view.T("subject_" + row.Skill.theme);
			element.Q<Label>("progressSkillLevel").text = _view.T("progressSkillIntendedLevel",
				_view.PracticePresenter.LevelLabel(row.Skill.level));
			element.Q<Label>("progressSkillStatus").text = _view.T(ProgressStatusKey(row.Status));
			element.Q<Label>("progressSkillTitle").text = row.Skill.title;
			element.Q<Label>("progressSkillChannels").text = row.ChannelSummary;
			element.Q<Label>("progressSkillDelayed").text = _view.T(
				row.HasDelayedRecall ? "progressDelayedConfirmed" : "progressDelayedMissing"
			);
			element.Q<Label>("progressSkillTransfer").text = row.DistinctContextCount > 1
				? _view.T("progressTransferConfirmed", row.DistinctContextCount)
				: _view.T("progressTransferMissing");
			var refresh = element.Q<Label>("progressSkillRefresh");
			refresh.text = _view.T("progressRefreshDue");
			refresh.EnableInClassList(EverydayView.Hidden, !row.NeedsRefresh);
		}

		private void BindCourseRoadmapRow(ListView list, VisualElement element, int index)
		{
			if (list.itemsSource is not List<CourseRoadmapRow[]> rows || index < 0 || index >= rows.Count)
				return;

			var strip = rows[index];
			BindCourseTile(element.Q<Button>(RoadmapRowName), strip[0]);
			var second = element.Q<Button>(RoadmapRowName + "Second");
			second.EnableInClassList(EverydayView.Hidden, strip.Length == 1);
			if (strip.Length == 2)
				BindCourseTile(second, strip[1], "Second");
		}

		private void BindCourseTile(Button button, CourseRoadmapRow row, string suffix = "")
		{
			if (button.userData == null)
				button.clicked += () => OpenTopic((Unit)button.userData);
			button.userData = row.Unit;
			button.Q<Label>("roadmapUnitLevel" + suffix).text = _view.PracticePresenter.LevelLabel(row.Unit.level);
			button.Q<Label>("roadmapUnitTitle" + suffix).text = row.Unit.title;
			var current = button.Q<Label>("roadmapUnitCurrent" + suffix);
			current.text = row.Placed ? _view.T("courseRoutePlaced") : _view.T("courseRoadmapCurrent");
			current.EnableInClassList(EverydayView.Hidden, !row.IsCurrent && !row.Placed);
			var tally = button.Q<Label>("roadmapUnitTally" + suffix);
			tally.text = _view.T("courseRoadmapUnitTally", row.Progress.Practised, row.Progress.Total);
			tally.EnableInClassList(EverydayView.Hidden, row.Placed);
			var bar = button.Q<VisualElement>("roadmapUnitBar" + suffix);
			bar.EnableInClassList(EverydayView.Hidden, row.Placed);
			RenderStack(bar, row.Progress);
			button.EnableInClassList("current-route", row.IsCurrent);
			button.EnableInClassList("placed-route", row.Placed);
		}

		private string ProgressChannelSummary(SkillProgress progress)
		{
			var counts = progress.history
				.Where(evidence => evidence.result is not (AttemptOutcome.Skipped or AttemptOutcome.Unavailable))
				.GroupBy(evidence => evidence.channel)
				.ToDictionary(group => group.Key, group => group.Count(), StringComparer.Ordinal);
			string[] labels = ProgressChannelOrder
				.Where(counts.ContainsKey)
				.Select(channel => _view.T("progressChannel" + channel, counts[channel]))
				.ToArray();
			return labels.Length == 0 ? _view.T("progressNoChannels") : string.Join(" · ", labels);
		}

		private static string ProgressStatusKey(SkillKnowledgeStatus status) => status switch
		{
			SkillKnowledgeStatus.New => "progressStatusNew",
			SkillKnowledgeStatus.Familiar => "progressStatusFamiliar",
			SkillKnowledgeStatus.Recalled => "progressStatusRecalled",
			SkillKnowledgeStatus.Retained => "progressStatusRetained",
			SkillKnowledgeStatus.Applied => "progressStatusApplied",
			_ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
		};
	}
}