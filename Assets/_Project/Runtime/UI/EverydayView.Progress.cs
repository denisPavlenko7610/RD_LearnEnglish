using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	public sealed partial class EverydayView
	{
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
		private bool _weeklyReviewSaveFailed;
		private bool _weeklyGoalSaveFailed;

		private ListView _progressSkillList;
		private List<ProgressSkillRow> _progressRows = new();
		private bool _progressOpen;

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

		private void BindProgressUi()
		{
			B("progressButton").text = T("progressButton");
			B("progressButton").clicked += OpenProgress;
			B("progressBackButton").text = T("progressBackButton");
			B("progressBackButton").clicked += CloseProgress;
			L("progressScreenTitle").text = T("progressScreenTitle");
			L("progressScreenNote").text = T("progressScreenNote");
			L("progressSkillCountLabel").text = T("progressSkillCountLabel");
			L("progressIndependentCountLabel").text = T("progressIndependentCountLabel");
			L("progressAppliedCountLabel").text = T("progressAppliedCountLabel");
			L("progressNeedsRefreshCountLabel").text = T("progressNeedsRefreshCountLabel");
			L("progressChannelsNote").text = T("progressChannelsNote");
			L("progressSkillListEmpty").text = T("progressSkillListEmpty");
			L("weeklyReviewTitle").text = T("weeklyReviewTitle");
			L("weeklyReviewActivityNote").text = T("weeklyReviewActivityNote");
			L("weeklyReviewGoalLabel").text = T("weeklyReviewGoalLabel");
			L("weeklyReviewGoalNote").text = T("weeklyReviewGoalNote");
			B("weeklyReviewRetry").text = T("weeklyReviewRetry");
			B("weeklyGoalRetry").text = T("weeklyGoalRetry");
			B("weeklyReviewRetry").clicked += RetryWeeklyReviewSave;
			B("weeklyGoalRetry").clicked += RetryWeeklyGoalSave;
			var weeklyGoalChoice = _root.Q<DropdownField>("weeklyGoalChoice");
			weeklyGoalChoice.choices = AppSettings.WeeklyGoalOptions.Select(WeeklyGoalChoiceLabel).ToList();
			weeklyGoalChoice.RegisterValueChangedCallback(evt => SelectWeeklyGoal(evt.newValue));
			_progressSkillList = _root.Q<ListView>("progressSkillList");
			if (_progressSkillList == null || _progressSkillList.itemTemplate == null)
				throw new InvalidOperationException("Progress screen requires its authored ListView item template.");

			_progressSkillList.selectionType = SelectionType.None;
			_progressSkillList.bindItem = BindProgressSkillRow;
		}

		private void OpenProgress()
		{
			bool fromHome = !E(Ui.homeScreen).ClassListContains(Hidden);
			bool fromPersonalVocabulary = _personalVocabularyOpen &&
				!E(Ui.personalVocabularyList).ClassListContains(Hidden) &&
				E(Ui.personalEntryForm).ClassListContains(Hidden) &&
				E(Ui.personalDeleteConfirmation).ClassListContains(Hidden);
			if (_busy || _session.HasPendingSave || _personalVocabulary.HasPendingSave ||
				_storyProgress?.HasPendingSave == true || (!fromHome && !fromPersonalVocabulary))
				return;

			ClearRehearsal();
			StopWordSpeech();
			_listeningPlayback?.Stop();
			_progressOpen = true;
			_settingsOpen = false;
			_vocabularyOpen = false;
			_personalVocabularyOpen = false;
			_placementOpen = false;
			Show(Ui.homeScreen, false);
			Show(Ui.lessonScreen, false);
			Show(Ui.settingsScreen, false);
			Show(Ui.vocabularyScreen, false);
			Show(Ui.personalVocabularyScreen, false);
			Show(Ui.placementScreen, false);
			Show("storyScreen", false);
			Show("progressScreen", true);
			B(Ui.settingsButton).EnableInClassList(Selected, false);
			_root.Q<ScrollView>("progressScreen").scrollOffset = Vector2.zero;
			RenderProgress();
			SetMainNavigationSelection(MainNavProgress);
		}

		private void CloseProgress()
		{
			if (!_progressOpen || _busy || _session.HasPendingSave || _personalVocabulary.HasPendingSave ||
				_storyProgress?.HasPendingSave == true)
				return;

			_progressOpen = false;
			Show("progressScreen", false);
			ShowHome();
		}

		private void RenderProgress()
		{
			RenderWeeklyReview();
			var profile = _session.SkillProfile;
			var progressById = profile.skills.ToDictionary(progress => progress.skillId, StringComparer.Ordinal);
			IEnumerable<SkillItem> skills = _skillCatalog == null ? Array.Empty<SkillItem>() : _skillCatalog.Skills;
			_progressRows = skills
				.OrderBy(skill => skill.theme, StringComparer.Ordinal)
				.ThenBy(skill => Array.IndexOf(Curriculum.Levels, skill.level))
				.ThenBy(skill => skill.title, StringComparer.Ordinal)
				.Select(skill =>
				{
					var progress = progressById.TryGetValue(skill.id, out var savedProgress)
						? savedProgress
						: new SkillProgress { skillId = skill.id };
					var assessment = SkillKnowledgePolicy.Assess(progress, _clock.UtcNow);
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

			L("progressSkillCount").text = _progressRows.Count.ToString();
			L("progressIndependentCount").text = _progressRows.Count(row => row.IndependentCount > 0).ToString();
			L("progressAppliedCount").text = _progressRows.Count(row => row.Status == SkillKnowledgeStatus.Applied).ToString();
			L("progressNeedsRefreshCount").text = _progressRows.Count(row => row.NeedsRefresh).ToString();
			_progressSkillList.itemsSource = _progressRows;
			_progressSkillList.EnableInClassList(Hidden, _progressRows.Count == 0);
			Show("progressSkillListEmpty", _progressRows.Count == 0);
			_progressSkillList.Rebuild();
		}

		private void RenderWeeklyReview()
		{
			Show("weeklyReviewCard", _weeklyReview != null);
			if (_weeklyReview == null)
				return;

			var week = _weeklyReview.CurrentWeek;
			int minutes = (int)Math.Floor(week.TotalSeconds / 60d);
			int goal = _settings.WeeklyGoalMinutes;
			L("weeklyReviewTime").text = T(
				goal == 0 ? "weeklyReviewTimeNoGoal" : "weeklyReviewTimeWithGoal",
				goal == 0 ? new object[] { minutes } : new object[] { minutes, goal }
			);
			var goalChoice = _root.Q<DropdownField>("weeklyGoalChoice");
			goalChoice.SetValueWithoutNotify(WeeklyGoalChoiceLabel(goal));
			int completedStories = 0;
			int storiesCompletedThisWeek = 0;
			DateTime weekStart = WeeklyReviewDocument.WeekStartUtc(_clock.UtcNow);
			if (_storyProgress != null)
			{
				foreach (var story in _storyProgress.Stories)
				{
					var progress = _storyProgress.ProgressFor(story.id);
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

			L("weeklyReviewStories").text = T("weeklyReviewStories", completedStories, storiesCompletedThisWeek);
			double totalSeconds = Math.Max(1d, week.TotalSeconds);
			RenderWeeklyStrand(PracticeStrand.Input, "weeklyReviewInput", "weeklyReviewInputMeter", "weeklyReviewStrandInput", week, totalSeconds);
			RenderWeeklyStrand(PracticeStrand.Output, "weeklyReviewOutput", "weeklyReviewOutputMeter", "weeklyReviewStrandOutput", week, totalSeconds);
			RenderWeeklyStrand(PracticeStrand.LanguageFocus, "weeklyReviewLanguage", "weeklyReviewLanguageMeter", "weeklyReviewStrandLanguage", week, totalSeconds);
			RenderWeeklyStrand(PracticeStrand.Fluency, "weeklyReviewFluency", "weeklyReviewFluencyMeter", "weeklyReviewStrandFluency", week, totalSeconds);
			string status = _weeklyReview.WritesBlocked
				? T("weeklyReviewSaveBlocked")
				: _weeklyReviewSaveFailed ? T("weeklyReviewSaveFailed") : string.Empty;
			L("weeklyReviewStatus").text = status;
			Show("weeklyReviewStatus", !string.IsNullOrEmpty(status));
			Show("weeklyReviewRetry", _weeklyReviewSaveFailed && !_weeklyReview.WritesBlocked);
			if (!_weeklyGoalSaveFailed && !_settings.HasPendingSave)
				L("weeklyGoalStatus").text = string.Empty;
			Show("weeklyGoalRetry", _weeklyGoalSaveFailed);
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
			L(labelName).text = T(labelKey, (int)Math.Floor(seconds / 60d));
			var meter = _root.Q<ProgressBar>(meterName);
			meter.lowValue = 0f;
			meter.highValue = (float)totalSeconds;
			meter.value = (float)seconds;
		}

		private string WeeklyGoalChoiceLabel(int minutes) => minutes == 0
			? T("weeklyReviewGoalOff")
			: T("weeklyReviewGoalMinutes", minutes);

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

			if (minutes < 0 || !_settings.SelectWeeklyGoalMinutes(minutes))
				return;

			_weeklyGoalSaveFailed = false;
			L("weeklyGoalStatus").text = string.Empty;
			Show("weeklyGoalRetry", false);
			RenderWeeklyReview();
			SaveSettings(false);
		}

		private void RetryWeeklyGoalSave()
		{
			_weeklyGoalSaveFailed = false;
			SaveSettings(false);
		}

		private void RetryWeeklyReviewSave()
		{
			_weeklyReviewSaveFailed = false;
			PersistWeeklyReview();
		}

		private async void PersistWeeklyReview()
		{
			if (_weeklyReview == null || _weeklyReview.WritesBlocked || !_weeklyReview.HasPendingSave || _weeklyReviewSaving)
				return;

			_weeklyReviewSaving = true;
			try
			{
				await _weeklyReview.PersistAsync();
				_weeklyReviewSaveFailed = false;
			}
			catch (Exception error)
			{
				Debug.LogWarning("Weekly review save failed: " + error.Message);
				_weeklyReviewSaveFailed = true;
			}
			finally
			{
				_weeklyReviewSaving = false;
				if (this && _progressOpen)
					RenderWeeklyReview();
			}
		}

		private string CurrentPracticeStrand()
		{
			if (_root == null || _settingsOpen || _progressOpen || _vocabularyOpen || _personalVocabularyOpen ||
				_placementOpen || _lessonExitOpen)
				return null;

			if (_storyProgress?.CurrentStory != null && !E("storyReader").ClassListContains(Hidden))
				return PracticeStrand.Input;
			if (!_lesson || _done)
				return null;
			if (IsFluencyPracticeActive)
				return PracticeStrand.Fluency;
			if (_missionSession?.State == MissionSessionState.Running)
				return PracticeStrand.Output;
			if (_intro)
				return PracticeStrand.LanguageFocus;

			return PracticeStrand.ForExercise(_session.Current);
		}

		private void BindProgressSkillRow(VisualElement element, int index)
		{
			if (index < 0 || index >= _progressRows.Count)
				return;

			var row = _progressRows[index];
			element.Q<Label>("progressSkillTheme").text = T("subject_" + row.Skill.theme);
			element.Q<Label>("progressSkillLevel").text = T("progressSkillIntendedLevel", LevelLabel(row.Skill.level));
			element.Q<Label>("progressSkillStatus").text = T(ProgressStatusKey(row.Status));
			element.Q<Label>("progressSkillTitle").text = row.Skill.title;
			element.Q<Label>("progressSkillChannels").text = row.ChannelSummary;
			element.Q<Label>("progressSkillDelayed").text = T(
				row.HasDelayedRecall ? "progressDelayedConfirmed" : "progressDelayedMissing"
			);
			element.Q<Label>("progressSkillTransfer").text = row.DistinctContextCount > 1
				? T("progressTransferConfirmed", row.DistinctContextCount)
				: T("progressTransferMissing");
			var refresh = element.Q<Label>("progressSkillRefresh");
			refresh.text = T("progressRefreshDue");
			refresh.EnableInClassList(Hidden, !row.NeedsRefresh);
		}

		private string ProgressChannelSummary(SkillProgress progress)
		{
			var counts = progress.history
				.Where(evidence => evidence.result is not (AttemptOutcome.Skipped or AttemptOutcome.Unavailable))
				.GroupBy(evidence => evidence.channel)
				.ToDictionary(group => group.Key, group => group.Count(), StringComparer.Ordinal);
			string[] labels = ProgressChannelOrder
				.Where(counts.ContainsKey)
				.Select(channel => T("progressChannel" + channel, counts[channel]))
				.ToArray();
			return labels.Length == 0 ? T("progressNoChannels") : string.Join(" · ", labels);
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