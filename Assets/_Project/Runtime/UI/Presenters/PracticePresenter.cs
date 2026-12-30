using System;
using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal sealed class PracticePresenter
	{
		private const int TopicResultCount = 8;
		private const int ApproximateExerciseSeconds = 45;
		private const int ApproximateTimeBlockMinutes = 5;
		private const int ApproximateTimeBlockSeconds = ApproximateTimeBlockMinutes * 60;
		private static readonly string[] ToolButtons =
		{
			nameof(EverydayUi.vocabularyButton), nameof(EverydayUi.pictureVocabularyButton),
			nameof(EverydayUi.personalVocabularyButton), nameof(EverydayUi.phrasebookButton), "storiesButton",
			nameof(EverydayUi.placementButton)
		};

		private readonly EverydayView _view;
		private TopicSearch _topicSearch;
		private int[] _foundUnits = Array.Empty<int>();

		internal PracticePresenter(EverydayView view)
		{
			_view = view;
		}

		internal void BindCatalog()
		{
			_view.L("practiceToolsTitle").text = _view.T("practiceToolsTitle");
			foreach (string name in ToolButtons)
			{
				var button = _view.B(name);
				button.Q<Label>(className: "tool-name").text = _view.T(name);
				button.Q<Label>(className: "tool-note").text = _view.T(name + "Note");
			}

			_topicSearch = new TopicSearch(_view.Curriculum, theme => _view.T("subject_" + theme));
			var search = _view.Root.Q<TextField>("topicSearch");
			search.label = _view.T("topicSearch");
			search.RegisterValueChangedCallback(change => RenderSearch(change.newValue));
			_view.B("topicSearchClear").text = _view.T("topicSearchClear");
			_view.B("topicSearchClear").clicked += () =>
			{
				ClearSearch();
				search.Focus();
			};
			for (int i = 0; i < TopicResultCount; i++)
			{
				int row = i;
				_view.B("topicResult" + i).clicked += () => SelectSearchResult(row);
			}
		}

		internal void OpenCatalog()
		{
			ClearSearch();
			ReturnToCatalog();
		}

		internal void ReturnToCatalog()
		{
			if (_view.Track != null)
				SelectTrack(null);
			else
				ShowTopic(false);
		}

		private void ClearSearch()
		{
			_view.Root.Q<TextField>("topicSearch").SetValueWithoutNotify(string.Empty);
			RenderSearch(string.Empty);
		}

		private void RenderSearch(string query)
		{
			bool searching = !string.IsNullOrWhiteSpace(query);
			_foundUnits = _topicSearch.Find(query);
			_view.Show("topicResults", searching);
			_view.Show("practiceSubjectsHead", !searching);
			_view.Show(nameof(EverydayUi.subjectTabs), !searching);
			_view.Show("practiceTools", !searching);
			_view.L("topicResultsNote").text = _foundUnits.Length == 0
				? _view.T("topicSearchEmpty")
				: _view.T(_foundUnits.Length > TopicResultCount ? "topicSearchMore" : "topicSearchFound",
					_foundUnits.Length, TopicResultCount);
			for (int i = 0; i < TopicResultCount; i++)
			{
				var row = _view.B("topicResult" + i);
				bool found = i < _foundUnits.Length;
				row.EnableInClassList(EverydayView.Hidden, !found);
				if (!found)
					continue;

				var unit = _view.Curriculum.units[_foundUnits[i]];
				row.Q<Label>(className: EverydayView.LadderLevelClass).text = LevelLabel(unit.level);
				row.Q<Label>(className: EverydayView.LadderTitleClass).text = unit.title;
				row.Q<Label>(className: EverydayView.LadderEvidenceClass).text = string.IsNullOrEmpty(unit.theme)
					? string.Empty
					: _view.T("subject_" + unit.theme);
			}
		}

		private void SelectSearchResult(int row)
		{
			if (row >= _foundUnits.Length)
				return;

			OpenUnit(_foundUnits[row]);
		}

		internal void OpenUnit(int index)
		{
			_view.SelectedUnitIndex = index;
			_view.Track = null;
			string theme = _view.Curriculum.units[index].theme;
			_view.Subject = string.IsNullOrEmpty(theme) ? null : theme;
			ShowTopic(true);
			RenderTopic();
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
			RuleCard.Show(_view.E(EverydayUi.topicRule), unit, key => _view.T(key));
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
			RenderTopicOverview(unit);
			_view.RenderTodayPreview();
		}

		private void RenderTopicOverview(Unit unit)
		{
			var exercises = unit.exercises;
			var activityNames = new List<string>();
			if (exercises.Any(exercise => exercise.options.Length > 0))
				activityNames.Add(_view.T("topicActivityChoice"));
			if (exercises.Any(exercise => exercise.HasPairs))
				activityNames.Add(_view.T("topicActivityMatching"));
			if (exercises.Any(exercise => exercise.HasTokens))
				activityNames.Add(_view.T("topicActivityAssembly"));
			if (exercises.Any(exercise => exercise.HasTranscript))
				activityNames.Add(_view.T("topicActivityReading"));
			if (exercises.Any(exercise => exercise.IsDialogue))
				activityNames.Add(_view.T("topicActivityDialogue"));
			if (exercises.Any(exercise => exercise.arrange))
				activityNames.Add(_view.T("topicActivityArrange"));
			if (exercises.Any(exercise => exercise.HasGaps))
				activityNames.Add(_view.T("topicActivityGaps"));
			if (exercises.Any(exercise => exercise.HasFaulty))
				activityNames.Add(_view.T("topicActivityCorrection"));
			if (activityNames.Count == 0 || exercises.Any(exercise =>
				exercise.options.Length == 0 && !exercise.HasPairs && !exercise.HasTokens && !exercise.HasTranscript &&
				!exercise.IsDialogue && !exercise.arrange && !exercise.HasFaulty))
				activityNames.Add(_view.T("topicActivityAnswer"));

			_view.L(EverydayUi.topicActivities).text = _view.T("topicActivities", string.Join(" · ", activityNames));
			int lessonCount = exercises.Where(exercise => exercise.lesson > 0)
				.Select(exercise => exercise.lesson)
				.Distinct()
				.Count();
			if (lessonCount == 0)
				lessonCount = 1;
			int durationBlocks = Math.Max(1,
				(exercises.Length * ApproximateExerciseSeconds + ApproximateTimeBlockSeconds - 1) / ApproximateTimeBlockSeconds);
			int approximateMinutes = durationBlocks * ApproximateTimeBlockMinutes;
			_view.L(EverydayUi.topicLessonEstimate).text = _view.T("topicLessonEstimate", lessonCount, approximateMinutes);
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

		private HashSet<string> RecalledIds() => CardIds(CardProgressState.Recalled);

		private HashSet<string> DelayedRecallIds() => CardIds(CardProgressState.Delayed);

		private HashSet<string> CardIds(CardProgressState minimum)
		{
			var progress = _view.ProgressPresenter.BuildCourseProgress();
			return _view.Curriculum.units
				.SelectMany(unit => unit.exercises)
				.Where(exercise => progress.StateOf(exercise.id) >= minimum)
				.Select(exercise => exercise.id)
				.ToHashSet(StringComparer.Ordinal);
		}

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

				card.Q(className: "subject-bar-fill").style.width =
					Length.Percent(summary.Total == 0 ? 0f : 100f * summary.Recalled / summary.Total);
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
