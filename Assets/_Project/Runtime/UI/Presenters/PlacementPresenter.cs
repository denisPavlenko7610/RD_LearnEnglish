using System;
using System.Linq;
using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal sealed class PlacementPresenter
	{
		private readonly EverydayView _view;

		internal PlacementPresenter(EverydayView view)
		{
			_view = view;
		}

		private static readonly EverydayUi[] PlacementOptions = { EverydayUi.place0, EverydayUi.place1,
			EverydayUi.place2, EverydayUi.place3 };
		private static readonly EverydayUi[] PlacementSpeakingOptions =
			{ EverydayUi.placementSpeakingNeedSupport, EverydayUi.placementSpeakingFamiliar,
			EverydayUi.placementSpeakingDetailed };
		private PlacementCheck _placement;
		private PlacementDiagnostic _placementDiagnostic;
		private PlacementProbeItem _writingProbe;
		internal bool PlacementOpen { get; set; }

		internal void BindPlacement()
		{
			foreach (EverydayUi id in new[]
				{
					EverydayUi.placementTitle, EverydayUi.placementNote, EverydayUi.placementResultNote,
					EverydayUi.welcomeFindNote,
					EverydayUi.placementProbeTitle, EverydayUi.placementProbeNote, EverydayUi.placementWritingTitle,
					EverydayUi.placementWritingStatus, EverydayUi.placementWritingSamples,
					EverydayUi.placementSpeakingTitle,
					EverydayUi.placementSpeakingPrompt, EverydayUi.placementSpeakingStatus
				})
				_view.L(id).text = _view.T(id.ToString());

			foreach (EverydayUi id in new[]
				{
					EverydayUi.welcomeFind, EverydayUi.placeUnknown,
					EverydayUi.placementManual,
					EverydayUi.placementAgain, EverydayUi.placementDiagnosticsButton, EverydayUi.placementWritingCheck,
					EverydayUi.placementProbeSkip, EverydayUi.placementProbeManual
				})
				_view.B(id).text = _view.T(id.ToString());

			for (int i = 0; i < PlacementOptions.Length; i++)
			{
				int index = i;
				_view.B(PlacementOptions[i]).clicked += () => AnswerPlacement(index);
			}
			_view.B(EverydayUi.placeUnknown).clicked += () => AnswerPlacement(-1);
			_view.B(EverydayUi.placementBack).clicked += BackFromPlacement;
			_view.B(EverydayUi.welcomeFind).clicked += OpenPlacement;
			_view.B(EverydayUi.placementButton).clicked += OpenPlacement;
			_view.B(EverydayUi.placementStart).clicked += AcceptPlacement;
			_view.B(EverydayUi.placementManual).clicked += ChooseAfterPlacement;
			_view.B(EverydayUi.placementAgain).clicked += OpenPlacement;
			_view.B(EverydayUi.placementDiagnosticsButton).clicked += OpenPlacementDiagnostics;
			_view.B(EverydayUi.placementWritingCheck).clicked += CheckPlacementWriting;
			_view.B(EverydayUi.placementProbeSkip).clicked += SkipPlacementDiagnostics;
			_view.B(EverydayUi.placementProbeManual).clicked += ChooseAfterPlacement;
			for (int i = 0; i < PlacementSpeakingOptions.Length; i++)
			{
				int index = i;
				_view.B(PlacementSpeakingOptions[i]).clicked += () => ReportSpeakingSelfAssessment(index);
			}
			_view.Show(EverydayUi.welcomeFind, _view.Curriculum.HasPlacement);
			_view.Show(EverydayUi.welcomeFindNote, _view.Curriculum.HasPlacement);
			_view.Show(EverydayUi.placementButton, _view.Curriculum.HasPlacement);
			_view.Show(EverydayUi.placementDiagnosticsButton, false);
			_view.Show(EverydayUi.placementDiagnostics, false);
		}

		private void OpenPlacement()
		{
			if (_view.Busy || _view.Session.CheckpointUnavailable || _view.Session.HasPendingSave ||
				!_view.Curriculum.HasPlacement)
				return;

			_view.RehearsalPresenter.ClearRehearsal();
			_placement = new PlacementCheck(_view.Curriculum.placement);
			_placementDiagnostic = null;
			_writingProbe = null;
			PlacementOpen = true;
			_view.LessonOpen = false;
			_view.VocabularyPresenter.VocabularyOpen = false;
			_view.Show(EverydayUi.homeScreen, false);
			_view.Show(EverydayUi.lessonScreen, false);
			_view.Show(EverydayUi.vocabularyScreen, false);
			_view.Show(EverydayUi.settingsScreen, false);
			_view.Show(EverydayUi.placementScreen, true);
			RenderPlacement();
		}

		private void ClosePlacement()
		{
			PlacementOpen = false;
			_placement = null;
			_placementDiagnostic = null;
			_writingProbe = null;
			_view.Show(EverydayUi.placementScreen, false);
		}

		internal void BackFromPlacement()
		{
			if (_placementDiagnostic != null)
			{
				SkipPlacementDiagnostics();
				return;
			}

			ClosePlacement();
			_view.ShowHome();
		}

		private void AnswerPlacement(int index)
		{
			if (_placement == null || _placement.Finished)
				return;

			_placement.Answer(index < 0 ? null : _placement.Current.options[index]);
			RenderPlacement();
		}

		private void RenderPlacement()
		{
			bool finished = _placement.Finished;
			_view.B(EverydayUi.placementBack).text = _view.NavigationPresenter.HomeLabel();
			_view.Show(EverydayUi.placementQuestion, !finished);
			_view.Show(EverydayUi.placementResult, finished);
			_view.Show(EverydayUi.placementDiagnostics, false);
			_view.Root.Q<ScrollView>(nameof(EverydayUi.placementScreen)).scrollOffset = Vector2.zero;
			if (finished)
			{
				RenderPlacementResult(_placement.Result);
				return;
			}
			var item = _placement.Current;
			_view.L(EverydayUi.placementStep).text = _view.T("placementStep", _placement.Answered + 1);
			_view.L(EverydayUi.placementPrompt).text = item.prompt;
			_view.L(EverydayUi.placementText).text = item.text;
			for (int i = 0; i < PlacementOptions.Length; i++)
				_view.B(PlacementOptions[i]).text = item.options[i];
		}

		private void RenderPlacementResult(PlacementResult result)
		{
			_view.L(EverydayUi.placementResultTitle).text = _view.T("placementResultTitle",
			_view.PracticePresenter.LevelLabel(result.Level));
			_view.L(EverydayUi.placementReason).text = PlacementReason(result);
			_view.B(EverydayUi.placementStart).text = _view.T("placementStart");
			_view.Show(EverydayUi.placementDiagnosticsButton, _view.Curriculum.placementProbes != null &&
				_view.Curriculum.placementProbes.Any(probe => probe.skill == PlacementSkills.Writing));
		}

		private void OpenPlacementDiagnostics()
		{
			if (_placement == null || !_placement.Finished)
				return;

			string level = _placement.Result.Level == PlacementCheck.StartLevel ? "A1" : _placement.Result.Level;
			_writingProbe = _view.Curriculum.placementProbes?.FirstOrDefault(probe =>
				probe.skill == PlacementSkills.Writing && probe.level == level);
			if (_writingProbe == null)
				return;

			_placementDiagnostic = new PlacementDiagnostic(_writingProbe);
			_view.B(EverydayUi.placementBack).text = _view.T("backToPlacementResult");
			_view.L(EverydayUi.placementWritingPrompt).text = _writingProbe.prompt;
			_view.Root.Q<TextField>(nameof(EverydayUi.placementWritingInput)).value = string.Empty;
			_view.L(EverydayUi.placementWritingStatus).text = string.Empty;
			_view.L(EverydayUi.placementWritingSamples).text = string.Empty;
			_view.Show(EverydayUi.placementWritingSamples, false);

			_view.L(EverydayUi.placementSpeakingStatus).text = string.Empty;
			foreach (EverydayUi id in PlacementSpeakingOptions)
				_view.B(id).EnableInClassList(EverydayView.Selected, false);
			_view.Show(EverydayUi.placementResult, false);
			_view.Show(EverydayUi.placementDiagnostics, true);
			_view.Root.Q<ScrollView>(nameof(EverydayUi.placementScreen)).scrollOffset = Vector2.zero;
		}

		private void CheckPlacementWriting()
		{
			if (_placementDiagnostic == null)
				return;

			string response = _view.Root.Q<TextField>(nameof(EverydayUi.placementWritingInput)).value;
			if (string.IsNullOrWhiteSpace(response))
			{
				_view.L(EverydayUi.placementWritingStatus).text = _view.T("placementWritingEmpty");
				return;
			}

			_placementDiagnostic.AnswerWriting(response);
			_view.L(EverydayUi.placementWritingStatus).text = _view.T(_placementDiagnostic.WritingMatchesSample
				? "placementWritingMatches"
				: "placementWritingCompare");
			_view.L(EverydayUi.placementWritingSamples).text = string.Join("\n", _writingProbe.samples);
			_view.Show(EverydayUi.placementWritingSamples, true);
		}


		private void ReportSpeakingSelfAssessment(int index)
		{
			if (_placementDiagnostic == null)
				return;

			var report = index switch
			{
				0 => PlacementSpeakingSelfReport.NeedSupport,
				1 => PlacementSpeakingSelfReport.CanManageFamiliarTopics,
				_ => PlacementSpeakingSelfReport.CanExplainWithDetail
			};
			_placementDiagnostic.ReportSpeakingSelfAssessment(report);
			for (int i = 0; i < PlacementSpeakingOptions.Length; i++)
				_view.B(PlacementSpeakingOptions[i]).EnableInClassList(EverydayView.Selected, i == index);
			_view.L(EverydayUi.placementSpeakingStatus).text = _view.T("placementSpeakingNotSaved");
		}

		private void SkipPlacementDiagnostics()
		{
			if (_placementDiagnostic != null)
				_placementDiagnostic.Skip();
			_placementDiagnostic = null;
			_view.B(EverydayUi.placementBack).text = _view.NavigationPresenter.HomeLabel();

			_view.Root.Q<TextField>(nameof(EverydayUi.placementWritingInput)).value = string.Empty;
			_view.Show(EverydayUi.placementDiagnostics, false);
			_view.Show(EverydayUi.placementResult, true);
		}

		private string PlacementReason(PlacementResult result)
		{
			var bands = result.Bands;
			var last = bands[bands.Count - 1];
			if (result.ReachedTop)
				return _view.T("placementReasonTop", last.Correct, last.Asked);

			if (result.Level == PlacementCheck.StartLevel)
				return _view.T("placementReasonStart", last.Correct, last.Asked);

			var passed = bands[bands.Count - 2];
			return _view.T("placementReason", passed.Level, passed.Correct, passed.Asked, last.Level, last.Correct,
				last.Asked);
		}

		private void AcceptPlacement()
		{
			if (_placement == null || !_placement.Finished)
				return;

			int target = Array.IndexOf(Curriculum.Levels, _placement.Result.Level);
			string level = CourseRoute.Available(_view.Curriculum).Select(unit => unit.level)
				.LastOrDefault(candidate => Array.IndexOf(Curriculum.Levels, candidate) <= target);
			ClosePlacement();
			if (level != null)
				_view.StartCourseAt(level);
		}

		private void ChooseAfterPlacement()
		{
			if (_placement == null || !_placement.Finished)
				return;

			string level = _placement.Result.Level;
			ClosePlacement();
			_view.RememberWelcome();
			_view.Track = null;
			_view.Subject = null;
			_view.HomeNavigationTarget = EverydayView.MainNavPractice;
			_view.ShowHome();
			_view.PracticePresenter.SelectLevel(level);
			var scroll = _view.Root.Q<ScrollView>(nameof(EverydayUi.homeScreen));
			scroll.schedule.Execute(() => scroll.ScrollTo(_view.E(EverydayUi.levelTabs)));
		}
	}
}
