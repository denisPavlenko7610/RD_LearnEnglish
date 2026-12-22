using System;
using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal sealed class PracticePresenter
	{
		private readonly EverydayView _view;

		internal PracticePresenter(EverydayView view)
		{
			_view = view;
		}

		internal void ShowTopic(bool open)
		{
			_view.TopicOpen = open;
			_view.Show("practiceCatalog", !open);
			_view.Show("practiceTopic", open);
			if (!open)
				return;

			var scroll = _view.Root.Q<ScrollView>(nameof(EverydayUi.homeScreen));
			scroll.scrollOffset = UnityEngine.Vector2.zero;
		}

		internal void RenderTopic()
		{
			var unit = _view.Curriculum.units[_view.SelectedUnitIndex];
			if (_view.PreviewUnitId != unit.id)
			{
				_view.PreviewUnitId = unit.id;
				SetRulePreview(false);
			}
			bool wordTopic = unit.track == Unit.WordTrack;
			bool phrasalTopic = unit.track == Unit.PhrasalTrack;
			_view.E(EverydayUi.topicPreview).EnableInClassList(EverydayView.WordTheme, wordTopic);
			_view.E(EverydayUi.topicPreview).EnableInClassList(EverydayView.PhrasalTheme, phrasalTopic);
			_view.L(EverydayUi.topicLevel).text = _view.T(
				wordTopic ? "wordTopicLabel" : phrasalTopic ? "phrasalTopicLabel" : "generalTopicLabel",
				LevelLabel(unit.level)
			);
			_view.L(EverydayUi.topicTitle).text = unit.title;
			_view.L(EverydayUi.topicGoal).text = unit.goal;
			_view.L(EverydayUi.topicRule).text = unit.rule;
			var recalledIds = RecalledIds();
			var delayedIds = DelayedRecallIds();
			int recalled = unit.exercises.Count(exercise => recalledIds.Contains(exercise.id));
			var meter = _view.Root.Q<ProgressBar>(nameof(EverydayUi.topicMeter));
			meter.highValue = unit.exercises.Length;
			meter.value = recalled;
			_view.L(EverydayUi.topicProgress).text = _view.T(
				"topicEvidence",
				recalled,
				unit.exercises.Count(exercise => delayedIds.Contains(exercise.id)),
				unit.exercises.Length
			);
			var siblings = VisibleTopics();
			string position = _view.T("unitCounter", Array.IndexOf(siblings, unit) + 1, siblings.Length);
			_view.L(EverydayUi.unitCounter).text = _view.Track == null ? position : LevelLabel(unit.level) + " · " +
				position;
			_view.Show(EverydayUi.levelTabs, _view.Track == null);
			_view.Show(EverydayUi.subjectTabs, _view.Track == null);
			_view.B(EverydayUi.subjectAll).EnableInClassList(EverydayView.Selected, _view.Subject == null);
			foreach (string subject in Themes.Ids)
				_view.Root.Q<Button>(EverydayView.SubjectButtonName(subject)).EnableInClassList(EverydayView.Selected,
					subject == _view.Subject);
			RenderSubjectCards();
			RenderLadder();
			RenderSubjectNote();
			_view.RenderAdvice(unit);
			_view.B(EverydayUi.filterAll).EnableInClassList(EverydayView.Selected, _view.Track == null);
			_view.B(EverydayUi.filterWords).EnableInClassList(EverydayView.Selected, _view.Track == Unit.WordTrack);
			_view.B(EverydayUi.filterPhrasal).EnableInClassList(EverydayView.Selected,
				_view.Track == Unit.PhrasalTrack);
			foreach (EverydayUi id in new[] { EverydayUi.levelA0, EverydayUi.levelA1, EverydayUi.levelA2,
				EverydayUi.levelB1, EverydayUi.levelB2, EverydayUi.levelC1 })
			{
				string level = id.ToString().Substring(5);
				_view.B(id).EnableInClassList(EverydayView.Selected, level == unit.level);
				_view.B(id).EnableInClassList("empty", !_view.Curriculum.units.Any(x => x.level == level &&
					_view.InSubject(x)));
			}
			_view.Show(EverydayUi.topicImage, unit.id == EverydayView.CafeUnit);
			_view.Show(EverydayUi.topicDialogue, unit.exercises.Any(x => x.IsDialogue));
			_view.RenderTodayPreview();
		}

		internal void ToggleRulePreview()
		{
			SetRulePreview(!_view.RulePreviewOpen);
			if (_view.RulePreviewOpen)
			{
				var scroll = _view.Root.Q<ScrollView>(nameof(EverydayUi.homeScreen));
				scroll.schedule.Execute(() => scroll.ScrollTo(_view.E(EverydayUi.topicRule)));
			}
		}

		private void SetRulePreview(bool open)
		{
			_view.RulePreviewOpen = open;
			_view.Show(EverydayUi.topicRule, open);
			_view.B(EverydayUi.previewRule).text = _view.T(open ? "closePreviewRule" : "openPreviewRule");
		}

		private void RenderSubjectNote()
		{
			_view.Show(EverydayUi.subjectNote, _view.Subject != null && _view.Track == null);
			if (_view.Subject == null || _view.Track != null)
				return;

			var units = _view.Curriculum.units.Where(x => x.theme == _view.Subject).ToArray();
			var recalled = RecalledIds();
			string first = LevelLabel(units.First().level);
			string last = LevelLabel(units.Last().level);
			_view.L(EverydayUi.subjectNote).text = _view.T(
				"subjectNote",
				_view.T("subject_" + _view.Subject),
				units.Length,
				first == last ? first : first + "–" + last,
				units.Sum(x => x.exercises.Count(e => recalled.Contains(e.id))),
				units.Sum(x => x.exercises.Length)
			);
		}

		private HashSet<string> RecalledIds()
		{
			var mappedExerciseIds = new HashSet<string>(_view.SkillCatalog?.LegacyMappedExerciseIds
				?? Array.Empty<string>(),
				StringComparer.Ordinal);
			var recalled = _view.Session.Profile.items
				.Where(item => !mappedExerciseIds.Contains(item.id) && item.recalls > 0)
				.Select(item => item.id)
				.ToHashSet(StringComparer.Ordinal);
			foreach (var progress in _view.Session.SkillProfile.skills)
			{
				foreach (var evidence in progress.history)
				{
					if (IsIndependentSkillEvidence(evidence))
						recalled.Add(evidence.variantId);
				}
			}

			return recalled;
		}

		private HashSet<string> DelayedRecallIds()
		{
			var mappedExerciseIds = new HashSet<string>(_view.SkillCatalog?.LegacyMappedExerciseIds
				?? Array.Empty<string>(),
				StringComparer.Ordinal);
			var delayed = _view.Session.Profile.items
				.Where(item => !mappedExerciseIds.Contains(item.id) && item.delayedRecalls > 0)
				.Select(item => item.id)
				.ToHashSet(StringComparer.Ordinal);
			foreach (var progress in _view.Session.SkillProfile.skills)
			{
				foreach (var evidence in progress.history)
				{
					if (evidence.isDueReview && IsIndependentSkillEvidence(evidence))
						delayed.Add(evidence.variantId);
				}
			}

			return delayed;
		}

		private static bool IsIndependentSkillEvidence(AttemptEvidence evidence) =>
			evidence.result == AttemptOutcome.Correct && !evidence.assisted &&
			evidence.channel is EvidenceChannel.Writing or EvidenceChannel.Listening;

		private void RenderSubjectCards()
		{
			var recalled = RecalledIds();
			foreach (string subject in Themes.Ids)
			{
				var summary = ThemeLadder.Summarize(_view.Curriculum, subject, recalled);
				var card = _view.Root.Q<Button>(EverydayView.SubjectButtonName(subject));
				card.SetEnabled(summary.Units > 0);
				if (summary.Units == 0)
					continue;

				string first = LevelLabel(_view.Curriculum.units[summary.FirstUnit].level);
				string last = LevelLabel(_view.Curriculum.units[summary.LastUnit].level);
				card.Q<Label>(className: EverydayView.SubjectRungClass).text =
					LevelLabel(_view.Curriculum.units[summary.RungUnit].level);
				card.Q<Label>(className: EverydayView.SubjectRangeClass).text = _view.T(
					"subjectRange",
					summary.Units,
					first == last ? first : first + "–" + last
				);
				card.Q<Label>(className: EverydayView.SubjectEvidenceClass).text = _view.T(
					"subjectEvidence",
					summary.Recalled,
					summary.Total
				);
			}
		}

		private void RenderLadder()
		{
			bool visible = _view.Subject != null && _view.Track == null;
			_view.Show(EverydayUi.ladder, visible);
			if (!visible)
				return;

			var recalled = RecalledIds();
			int rung = ThemeLadder.Summarize(_view.Curriculum, _view.Subject, recalled).RungUnit;
			_view.LadderUnits = Enumerable.Range(0, _view.Curriculum.units.Length)
				.Where(i => _view.Curriculum.units[i].theme == _view.Subject).Take(_view.LadderRows.Length).ToArray();
			_view.L(EverydayUi.ladderTitle).text = _view.T("ladderTitle", _view.T("subject_" + _view.Subject));
			string level = null;
			for (int i = 0; i < _view.LadderRows.Length; i++)
			{
				var row = _view.LadderRows[i];
				row.EnableInClassList(EverydayView.Hidden, i >= _view.LadderUnits.Length);
				if (i >= _view.LadderUnits.Length)
					continue;

				int index = _view.LadderUnits[i];
				var unit = _view.Curriculum.units[index];
				row.Q<Label>(className: EverydayView.LadderLevelClass).text = unit.level == level ? string.Empty
					: LevelLabel(unit.level);
				level = unit.level;
				row.Q<Label>(className: EverydayView.LadderTitleClass).text = unit.title;
				var tag = row.Q<Label>(className: EverydayView.LadderTagClass);
				tag.text = _view.T("ladderRung");
				tag.EnableInClassList(EverydayView.Hidden, index != rung);
				row.Q<Label>(className: EverydayView.LadderEvidenceClass).text = _view.T(
					"subjectEvidence",
					unit.exercises.Count(e => recalled.Contains(e.id)),
					unit.exercises.Length
				);
				row.EnableInClassList(EverydayView.Selected, index == _view.SelectedUnitIndex);
			}
		}

		internal void SelectLadderRow(int row)
		{
			if (row >= _view.LadderUnits.Length)
				return;

			_view.SelectedUnitIndex = _view.LadderUnits[row];
			ShowTopic(true);
			RenderTopic();
			var scroll = _view.Root.Q<ScrollView>(nameof(EverydayUi.homeScreen));
			scroll.schedule.Execute(() => scroll.ScrollTo(_view.E(EverydayUi.topicPreview)));
		}

		internal void SelectSubject(string subject)
		{
			_view.Subject = subject;
			_view.Track = null;
			if (subject != null)
				_view.SelectedUnitIndex = ThemeLadder.Summarize(_view.Curriculum, subject, RecalledIds()).RungUnit;

			ShowTopic(true);
			RenderTopic();
		}

		internal string LevelLabel(string level) => level == "A0" ? _view.T("levelStart") : level;

		internal void SelectLevel(string level)
		{
			int index = Array.FindIndex(_view.Curriculum.units, x => x.level == level && _view.InSubject(x));
			_view.SelectedUnitIndex = index >= 0 ? index : _view.Curriculum.NearestUnit(level, _view.Subject);
			ShowTopic(true);
			RenderTopic();
		}

		private Unit[] VisibleTopics()
		{
			string level = _view.Curriculum.units[_view.SelectedUnitIndex].level;
			return _view.Curriculum.units.Where(x => _view.Track == null ? x.level == level && _view.InSubject(x)
				: x.track == _view.Track)
				.ToArray();
		}

		internal void SelectTrack(string track)
		{
			if (track != null)
			{
				int first = Array.FindIndex(_view.Curriculum.units, x => x.track == track);
				if (first < 0)
					return;

				if (_view.Curriculum.units[_view.SelectedUnitIndex].track != track)
					_view.SelectedUnitIndex = first;
			}
			_view.Track = track;
			_view.Subject = null;
			ShowTopic(track != null);
			RenderTopic();
		}

		internal void MoveTopic(int direction)
		{
			var siblings = VisibleTopics();
			int index = (Array.IndexOf(siblings, _view.Curriculum.units[_view.SelectedUnitIndex]) + direction +
				siblings.Length) %
				siblings.Length;
			_view.SelectedUnitIndex = Array.IndexOf(_view.Curriculum.units, siblings[index]);
			RenderTopic();
		}
	}
}
