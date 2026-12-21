using System;
using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	public sealed partial class EverydayView
	{
		private void RenderTopic()
		{
			var unit = _curriculum.units[_selected];
			if (_previewUnitId != unit.id)
			{
				_previewUnitId = unit.id;
				SetRulePreview(false);
			}
			bool wordTopic = unit.track == Unit.WordTrack;
			bool phrasalTopic = unit.track == Unit.PhrasalTrack;
			E(Ui.topicPreview).EnableInClassList(WordTheme, wordTopic);
			E(Ui.topicPreview).EnableInClassList(PhrasalTheme, phrasalTopic);
			L(Ui.topicLevel).text = T(
				wordTopic ? "wordTopicLabel" : phrasalTopic ? "phrasalTopicLabel" : "generalTopicLabel",
				LevelLabel(unit.level)
			);
			L(Ui.topicTitle).text = unit.title;
			L(Ui.topicGoal).text = unit.goal;
			L(Ui.topicRule).text = unit.rule;
			var recalledIds = RecalledIds();
			var delayedIds = DelayedRecallIds();
			int recalled = unit.exercises.Count(exercise => recalledIds.Contains(exercise.id));
			var meter = _root.Q<ProgressBar>(nameof(Ui.topicMeter));
			meter.highValue = unit.exercises.Length;
			meter.value = recalled;
			L(Ui.topicProgress).text = T(
				"topicEvidence",
				recalled,
				unit.exercises.Count(exercise => delayedIds.Contains(exercise.id)),
				unit.exercises.Length
			);
			var siblings = VisibleTopics();
			string position = T("unitCounter", Array.IndexOf(siblings, unit) + 1, siblings.Length);
			L(Ui.unitCounter).text = _track == null ? position : LevelLabel(unit.level) + " · " + position;
			Show(Ui.levelTabs, _track == null);
			Show(Ui.subjectTabs, _track == null);
			B(Ui.subjectAll).EnableInClassList(Selected, _subject == null);
			foreach (string subject in Themes.Ids)
				_root.Q<Button>(SubjectButtonName(subject)).EnableInClassList(Selected, subject == _subject);
			RenderSubjectCards();
			RenderLadder();
			RenderSubjectNote();
			RenderAdvice(unit);
			B(Ui.filterAll).EnableInClassList(Selected, _track == null);
			B(Ui.filterWords).EnableInClassList(Selected, _track == Unit.WordTrack);
			B(Ui.filterPhrasal).EnableInClassList(Selected, _track == Unit.PhrasalTrack);
			foreach (Ui id in new[] { Ui.levelA0, Ui.levelA1, Ui.levelA2, Ui.levelB1, Ui.levelB2, Ui.levelC1 })
			{
				string level = id.ToString().Substring(5);
				B(id).EnableInClassList(Selected, level == unit.level);
				B(id).EnableInClassList("empty", !_curriculum.units.Any(x => x.level == level && InSubject(x)));
			}
			Show(Ui.topicImage, unit.id == CafeUnit);
			Show(Ui.topicDialogue, unit.exercises.Any(x => x.IsDialogue));
			RenderTodayPreview();
		}

		private void ToggleRulePreview()
		{
			SetRulePreview(!_rulePreviewOpen);
			if (_rulePreviewOpen)
			{
				var scroll = _root.Q<ScrollView>(nameof(Ui.homeScreen));
				scroll.schedule.Execute(() => scroll.ScrollTo(E(Ui.topicRule)));
			}
		}

		private void SetRulePreview(bool open)
		{
			_rulePreviewOpen = open;
			Show(Ui.topicRule, open);
			B(Ui.previewRule).text = T(open ? "closePreviewRule" : "openPreviewRule");
		}

		private void RenderSubjectNote()
		{
			Show(Ui.subjectNote, _subject != null && _track == null);
			if (_subject == null || _track != null)
				return;

			var units = _curriculum.units.Where(x => x.theme == _subject).ToArray();
			var recalled = RecalledIds();
			string first = LevelLabel(units.First().level);
			string last = LevelLabel(units.Last().level);
			L(Ui.subjectNote).text = T(
				"subjectNote",
				T("subject_" + _subject),
				units.Length,
				first == last ? first : first + "–" + last,
				units.Sum(x => x.exercises.Count(e => recalled.Contains(e.id))),
				units.Sum(x => x.exercises.Length)
			);
		}

		private HashSet<string> RecalledIds()
		{
			var mappedExerciseIds = new HashSet<string>(_skillCatalog?.LegacyMappedExerciseIds ?? Array.Empty<string>(),
				StringComparer.Ordinal);
			var recalled = _session.Profile.items
				.Where(item => !mappedExerciseIds.Contains(item.id) && item.recalls > 0)
				.Select(item => item.id)
				.ToHashSet(StringComparer.Ordinal);
			foreach (var progress in _session.SkillProfile.skills)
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
			var mappedExerciseIds = new HashSet<string>(_skillCatalog?.LegacyMappedExerciseIds ?? Array.Empty<string>(),
				StringComparer.Ordinal);
			var delayed = _session.Profile.items
				.Where(item => !mappedExerciseIds.Contains(item.id) && item.delayedRecalls > 0)
				.Select(item => item.id)
				.ToHashSet(StringComparer.Ordinal);
			foreach (var progress in _session.SkillProfile.skills)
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
				var summary = ThemeLadder.Summarize(_curriculum, subject, recalled);
				var card = _root.Q<Button>(SubjectButtonName(subject));
				card.SetEnabled(summary.Units > 0);
				if (summary.Units == 0)
					continue;

				string first = LevelLabel(_curriculum.units[summary.FirstUnit].level);
				string last = LevelLabel(_curriculum.units[summary.LastUnit].level);
				card.Q<Label>(className: SubjectRungClass).text = LevelLabel(_curriculum.units[summary.RungUnit].level);
				card.Q<Label>(className: SubjectRangeClass).text = T(
					"subjectRange",
					summary.Units,
					first == last ? first : first + "–" + last
				);
				card.Q<Label>(className: SubjectEvidenceClass).text = T(
					"subjectEvidence",
					summary.Recalled,
					summary.Total
				);
			}
		}

		private void RenderLadder()
		{
			bool visible = _subject != null && _track == null;
			Show(Ui.ladder, visible);
			if (!visible)
				return;

			var recalled = RecalledIds();
			int rung = ThemeLadder.Summarize(_curriculum, _subject, recalled).RungUnit;
			_ladderUnits = Enumerable.Range(0, _curriculum.units.Length)
				.Where(i => _curriculum.units[i].theme == _subject).Take(_ladderRows.Length).ToArray();
			L(Ui.ladderTitle).text = T("ladderTitle", T("subject_" + _subject));
			string level = null;
			for (int i = 0; i < _ladderRows.Length; i++)
			{
				var row = _ladderRows[i];
				row.EnableInClassList(Hidden, i >= _ladderUnits.Length);
				if (i >= _ladderUnits.Length)
					continue;

				int index = _ladderUnits[i];
				var unit = _curriculum.units[index];
				row.Q<Label>(className: LadderLevelClass).text = unit.level == level ? string.Empty : LevelLabel(unit.level);
				level = unit.level;
				row.Q<Label>(className: LadderTitleClass).text = unit.title;
				var tag = row.Q<Label>(className: LadderTagClass);
				tag.text = T("ladderRung");
				tag.EnableInClassList(Hidden, index != rung);
				row.Q<Label>(className: LadderEvidenceClass).text = T(
					"subjectEvidence",
					unit.exercises.Count(e => recalled.Contains(e.id)),
					unit.exercises.Length
				);
				row.EnableInClassList(Selected, index == _selected);
			}
		}

		private void SelectLadderRow(int row)
		{
			if (row >= _ladderUnits.Length)
				return;

			_selected = _ladderUnits[row];
			RenderTopic();
			var scroll = _root.Q<ScrollView>(nameof(Ui.homeScreen));
			scroll.schedule.Execute(() => scroll.ScrollTo(E(Ui.topicPreview)));
		}

		private void SelectSubject(string subject)
		{
			_subject = subject;
			_track = null;
			if (subject != null)
				_selected = ThemeLadder.Summarize(_curriculum, subject, RecalledIds()).RungUnit;

			RenderTopic();
		}

		private string LevelLabel(string level) => level == "A0" ? T("levelStart") : level;

		private void SelectLevel(string level)
		{
			int index = Array.FindIndex(_curriculum.units, x => x.level == level && InSubject(x));
			_selected = index >= 0 ? index : _curriculum.NearestUnit(level, _subject);
			RenderTopic();
		}

		private Unit[] VisibleTopics()
		{
			string level = _curriculum.units[_selected].level;
			return _curriculum.units.Where(x => _track == null ? x.level == level && InSubject(x) : x.track == _track)
				.ToArray();
		}

		private void SelectTrack(string track)
		{
			if (track != null)
			{
				int first = Array.FindIndex(_curriculum.units, x => x.track == track);
				if (first < 0)
					return;

				if (_curriculum.units[_selected].track != track)
					_selected = first;
			}
			_track = track;
			_subject = null;
			RenderTopic();
		}

		private void MoveTopic(int direction)
		{
			var siblings = VisibleTopics();
			int index = (Array.IndexOf(siblings, _curriculum.units[_selected]) + direction + siblings.Length) %
				siblings.Length;
			_selected = Array.IndexOf(_curriculum.units, siblings[index]);
			RenderTopic();
		}
	}
}
