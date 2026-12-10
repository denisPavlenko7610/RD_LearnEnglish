using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	public sealed partial class EverydayView
	{
		private static readonly Ui[] PlacementOptions = { Ui.place0, Ui.place1, Ui.place2, Ui.place3 };
		private PlacementCheck _placement;
		private bool _placementOpen;

		private void BindPlacement()
		{
			foreach (Ui id in new[] { Ui.placementTitle, Ui.placementNote, Ui.placementResultNote, Ui.welcomeFindNote })
				L(id).text = T(id.ToString());

			foreach (Ui id in new[]
				{
					Ui.welcomeFind, Ui.placementButton, Ui.placeUnknown, Ui.placeLeave, Ui.placementManual,
					Ui.placementAgain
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
			Show(Ui.welcomeFind, _curriculum.HasPlacement);
			Show(Ui.welcomeFindNote, _curriculum.HasPlacement);
			Show(Ui.placementButton, _curriculum.HasPlacement);
		}

		private void OpenPlacement()
		{
			if (_busy || _session.CheckpointUnavailable || _session.HasPendingSave || !_curriculum.HasPlacement)
				return;

			ClearRehearsal();
			StopWordSpeech();
			_placement = new PlacementCheck(_curriculum.placement);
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
			_placementOpen = false;
			_placement = null;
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
			B(Ui.placementStart).text = T("placementStart", LevelLabel(result.Level));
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
			scroll.schedule.Execute(() => scroll.ScrollTo(E(Ui.courseLabel)));
		}
	}
}
