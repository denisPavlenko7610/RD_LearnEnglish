using System;
using System.Collections.Generic;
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
			_progressSkillList = _root.Q<ListView>("progressSkillList");
			if (_progressSkillList == null || _progressSkillList.itemTemplate == null)
				throw new InvalidOperationException("Progress screen requires its authored ListView item template.");

			_progressSkillList.selectionType = SelectionType.None;
			_progressSkillList.bindItem = BindProgressSkillRow;
		}

		private void OpenProgress()
		{
			if (_busy || _session.HasPendingSave || _personalVocabulary.HasPendingSave ||
				_storyProgress?.HasPendingSave == true || E(Ui.homeScreen).ClassListContains(Hidden))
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