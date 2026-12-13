using System;
using System.Linq;
using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	public sealed partial class EverydayView
	{
		private static readonly Ui[] PlacementOptions = { Ui.place0, Ui.place1, Ui.place2, Ui.place3 };
		private static readonly Ui[] PlacementListeningOptions =
			{ Ui.placementListeningOption0, Ui.placementListeningOption1, Ui.placementListeningOption2, Ui.placementListeningOption3 };
		private static readonly Ui[] PlacementSpeakingOptions =
			{ Ui.placementSpeakingNeedSupport, Ui.placementSpeakingFamiliar, Ui.placementSpeakingDetailed };
		private PlacementCheck _placement;
		private PlacementDiagnostic _placementDiagnostic;
		private PlacementProbeItem _writingProbe;
		private PlacementProbeItem _listeningProbe;
		private bool _placementOpen;

		private void BindPlacement()
		{
			foreach (Ui id in new[]
				{
					Ui.placementTitle, Ui.placementNote, Ui.placementResultNote, Ui.welcomeFindNote,
					Ui.placementProbeTitle, Ui.placementProbeNote, Ui.placementWritingTitle,
					Ui.placementWritingStatus, Ui.placementWritingSamples, Ui.placementListeningTitle,
					Ui.placementListeningStatus, Ui.placementListeningUnavailable, Ui.placementSpeakingTitle,
					Ui.placementSpeakingPrompt, Ui.placementSpeakingStatus
				})
				L(id).text = T(id.ToString());

			foreach (Ui id in new[]
				{
					Ui.welcomeFind, Ui.placementButton, Ui.placeUnknown, Ui.placeLeave, Ui.placementManual,
					Ui.placementAgain, Ui.placementDiagnosticsButton, Ui.placementWritingCheck,
					Ui.placementListeningPlay, Ui.placementProbeSkip, Ui.placementProbeManual
				})
				B(id).text = T(id.ToString());

			for (int i = 0; i < PlacementOptions.Length; i++)
			{
				int index = i;
				B(PlacementOptions[i]).clicked += () => AnswerPlacement(index);
			}
			B(Ui.placeUnknown).clicked += () => AnswerPlacement(-1);
			B(Ui.placeLeave).clicked += LeavePlacement;
			B(Ui.welcomeFind).clicked += OpenPlacement;
			B(Ui.placementButton).clicked += OpenPlacement;
			B(Ui.placementStart).clicked += AcceptPlacement;
			B(Ui.placementManual).clicked += ChooseAfterPlacement;
			B(Ui.placementAgain).clicked += OpenPlacement;
			B(Ui.placementDiagnosticsButton).clicked += OpenPlacementDiagnostics;
			B(Ui.placementWritingCheck).clicked += CheckPlacementWriting;
			B(Ui.placementListeningPlay).clicked += PlayPlacementListening;
			B(Ui.placementProbeSkip).clicked += SkipPlacementDiagnostics;
			B(Ui.placementProbeManual).clicked += ChooseAfterPlacement;
			for (int i = 0; i < PlacementListeningOptions.Length; i++)
			{
				int index = i;
				B(PlacementListeningOptions[i]).clicked += () => AnswerPlacementListening(index);
			}
			for (int i = 0; i < PlacementSpeakingOptions.Length; i++)
			{
				int index = i;
				B(PlacementSpeakingOptions[i]).clicked += () => ReportSpeakingSelfAssessment(index);
			}
			Show(Ui.welcomeFind, _curriculum.HasPlacement);
			Show(Ui.welcomeFindNote, _curriculum.HasPlacement);
			Show(Ui.placementButton, _curriculum.HasPlacement);
			Show(Ui.placementDiagnosticsButton, false);
			Show(Ui.placementDiagnostics, false);
		}

		private void OpenPlacement()
		{
			if (_busy || _session.CheckpointUnavailable || _session.HasPendingSave || !_curriculum.HasPlacement)
				return;

			ClearRehearsal();
			StopWordSpeech();
			_placement = new PlacementCheck(_curriculum.placement);
			_placementDiagnostic = null;
			_writingProbe = null;
			_listeningProbe = null;
			_placementOpen = true;
			_lesson = false;
			_vocabularyOpen = false;
			Show(Ui.homeScreen, false);
			Show(Ui.lessonScreen, false);
			Show(Ui.vocabularyScreen, false);
			Show(Ui.settingsScreen, false);
			Show(Ui.placementScreen, true);
			RenderPlacement();
		}

		private void ClosePlacement()
		{
			_listeningPlayback?.Stop();
			_placementOpen = false;
			_placement = null;
			_placementDiagnostic = null;
			_writingProbe = null;
			_listeningProbe = null;
			Show(Ui.placementScreen, false);
		}

		private void LeavePlacement()
		{
			ClosePlacement();
			ShowHome();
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
			Show(Ui.placementQuestion, !finished);
			Show(Ui.placementResult, finished);
			Show(Ui.placementDiagnostics, false);
			_root.Q<ScrollView>(nameof(Ui.placementScreen)).scrollOffset = Vector2.zero;
			if (finished)
			{
				RenderPlacementResult(_placement.Result);
				return;
			}
			var item = _placement.Current;
			L(Ui.placementStep).text = T("placementStep", _placement.Answered + 1);
			L(Ui.placementPrompt).text = item.prompt;
			L(Ui.placementText).text = item.text;
			for (int i = 0; i < PlacementOptions.Length; i++)
				B(PlacementOptions[i]).text = item.options[i];
		}

		private void RenderPlacementResult(PlacementResult result)
		{
			L(Ui.placementResultTitle).text = T("placementResultTitle", LevelLabel(result.Level));
			L(Ui.placementReason).text = PlacementReason(result);
			B(Ui.placementStart).text = T("placementStart");
			Show(Ui.placementDiagnosticsButton, _curriculum.placementProbes != null &&
				_curriculum.placementProbes.Any(probe => probe.skill == PlacementSkills.Writing));
		}

		private void OpenPlacementDiagnostics()
		{
			if (_placement == null || !_placement.Finished)
				return;

			string level = _placement.Result.Level == PlacementCheck.StartLevel ? "A1" : _placement.Result.Level;
			_writingProbe = _curriculum.placementProbes?.FirstOrDefault(probe =>
				probe.skill == PlacementSkills.Writing && probe.level == level);
			if (_writingProbe == null)
				return;

			_listeningProbe = _curriculum.placementProbes.FirstOrDefault(probe =>
				probe.skill == PlacementSkills.Listening && probe.level == level);
			_placementDiagnostic = new PlacementDiagnostic(_writingProbe, _listeningProbe);
			L(Ui.placementWritingPrompt).text = _writingProbe.prompt;
			_root.Q<TextField>(nameof(Ui.placementWritingInput)).value = string.Empty;
			L(Ui.placementWritingStatus).text = string.Empty;
			L(Ui.placementWritingSamples).text = string.Empty;
			Show(Ui.placementWritingSamples, false);
			L(Ui.placementListeningStatus).text = string.Empty;
			Show(Ui.placementListeningPanel, _listeningProbe != null);
			Show(Ui.placementListeningUnavailable, _listeningProbe == null);
			Show(Ui.placementListeningChoices, false);
			if (_listeningProbe != null)
			{
				L(Ui.placementListeningPrompt).text = _listeningProbe.prompt;
				for (int i = 0; i < PlacementListeningOptions.Length; i++)
				{
					B(PlacementListeningOptions[i]).text = _listeningProbe.options[i];
					B(PlacementListeningOptions[i]).SetEnabled(false);
				}
			}

			L(Ui.placementSpeakingStatus).text = string.Empty;
			foreach (Ui id in PlacementSpeakingOptions)
				B(id).EnableInClassList(Selected, false);
			Show(Ui.placementResult, false);
			Show(Ui.placementDiagnostics, true);
			_root.Q<ScrollView>(nameof(Ui.placementScreen)).scrollOffset = Vector2.zero;
		}

		private void CheckPlacementWriting()
		{
			if (_placementDiagnostic == null)
				return;

			string response = _root.Q<TextField>(nameof(Ui.placementWritingInput)).value;
			if (string.IsNullOrWhiteSpace(response))
			{
				L(Ui.placementWritingStatus).text = T("placementWritingEmpty");
				return;
			}

			_placementDiagnostic.AnswerWriting(response);
			L(Ui.placementWritingStatus).text = T(_placementDiagnostic.WritingMatchesSample
				? "placementWritingMatches"
				: "placementWritingCompare");
			L(Ui.placementWritingSamples).text = string.Join("\n", _writingProbe.samples);
			Show(Ui.placementWritingSamples, true);
		}

		private void PlayPlacementListening()
		{
			if (_placementDiagnostic == null || _listeningProbe == null)
				return;

			AudioPlaybackResult result;
			try
			{
				_listeningPlayback?.Stop();
				result = _listeningPlayback?.Play(_listeningProbe.audioId) ?? AudioPlaybackResult.Unavailable;
			}
			catch (Exception error)
			{
				Debug.LogWarning("English placement diagnostic listening failed: " + error.Message);
				result = AudioPlaybackResult.PlaybackFailed;
			}

			bool started = _placementDiagnostic.ReportListeningPlaybackStarted(result == AudioPlaybackResult.Started);
			L(Ui.placementListeningStatus).text = T(started ? "placementListeningStarted" : "placementListeningUnavailable");
			Show(Ui.placementListeningPanel, started);
			Show(Ui.placementListeningUnavailable, !started);
			Show(Ui.placementListeningChoices, started);
			foreach (Ui id in PlacementListeningOptions)
				B(id).SetEnabled(started);
		}

		private void AnswerPlacementListening(int index)
		{
			if (_placementDiagnostic == null || _listeningProbe == null ||
				!_placementDiagnostic.AnswerListening(_listeningProbe.options[index]))
				return;

			_listeningPlayback?.Stop();
			L(Ui.placementListeningStatus).text = T(_placementDiagnostic.ListeningMatchesAnswer
				? "placementListeningMatches"
				: "placementListeningCompare");
			Show(Ui.placementListeningChoices, false);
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
				B(PlacementSpeakingOptions[i]).EnableInClassList(Selected, i == index);
			L(Ui.placementSpeakingStatus).text = T("placementSpeakingNotSaved");
		}

		private void SkipPlacementDiagnostics()
		{
			if (_placementDiagnostic != null)
				_placementDiagnostic.Skip();

			_listeningPlayback?.Stop();
			_root.Q<TextField>(nameof(Ui.placementWritingInput)).value = string.Empty;
			Show(Ui.placementDiagnostics, false);
			Show(Ui.placementResult, true);
		}

		private string PlacementReason(PlacementResult result)
		{
			var bands = result.Bands;
			var last = bands[bands.Count - 1];
			if (result.ReachedTop)
				return T("placementReasonTop", last.Correct, last.Asked);

			if (result.Level == PlacementCheck.StartLevel)
				return T("placementReasonStart", last.Correct, last.Asked);

			var passed = bands[bands.Count - 2];
			return T("placementReason", passed.Level, passed.Correct, passed.Asked, last.Level, last.Correct,
				last.Asked);
		}

		private void AcceptPlacement()
		{
			if (_placement == null || !_placement.Finished)
				return;

			string level = _placement.Result.Level;
			ClosePlacement();
			RememberWelcome();
			_track = null;
			_subject = null;
			SelectLevel(level);
			StartTopic(true);
		}

		private void ChooseAfterPlacement()
		{
			if (_placement == null || !_placement.Finished)
				return;

			string level = _placement.Result.Level;
			ClosePlacement();
			RememberWelcome();
			_track = null;
			_subject = null;
			ShowHome();
			SelectLevel(level);
			var scroll = _root.Q<ScrollView>(nameof(Ui.homeScreen));
			scroll.schedule.Execute(() => scroll.ScrollTo(E(Ui.levelTabs)));
		}
	}
}
