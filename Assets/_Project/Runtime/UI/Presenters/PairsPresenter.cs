using System;
using System.Linq;
using UnityEngine.UIElements;
using LearnEnglish.Core;

namespace LearnEnglish
{
	internal sealed class PairsPresenter
	{
		private readonly EverydayView _view;

		internal PairsPresenter(EverydayView view)
		{
			_view = view;
		}

		private const string PairLeftPrefix = "pairLeft";
		private const string PairRightPrefix = "pairRight";
		private const string PairMatchedClass = "pair-matched";
		private const string PairWrongClass = "pair-wrong";
		private const string SelectedClass = "selected";
		private const long PairWrongMilliseconds = 700;
		internal Button[] PairLeftButtons { get; set; }
		private Button[] _pairRightButtons;
		private int[] _pairRightOrder = Array.Empty<int>();
		private bool[] _pairMatched = Array.Empty<bool>();
		private int _pairLeft = -1;
		private int _pairRight = -1;
		private int _pairMistakes;

		internal void BindPairs()
		{
			PairLeftButtons = Enumerable.Range(0, Exercise.MaxPairs)
				.Select(i => _view.Root.Q<Button>(PairLeftPrefix + i)).ToArray();
			_pairRightButtons = Enumerable.Range(0, Exercise.MaxPairs)
				.Select(i => _view.Root.Q<Button>(PairRightPrefix + i)).ToArray();
			for (int i = 0; i < Exercise.MaxPairs; i++)
			{
				int index = i;
				PairLeftButtons[i].clicked += () => PickPairLeft(index);
				_pairRightButtons[i].clicked += () => PickPairRight(index);
			}
		}

		internal void ConfigurePairs(Exercise exercise)
		{
			_pairLeft = -1;
			_pairRight = -1;
			_pairMistakes = 0;
			if (!_view.Session.UsesPairs)
				return;

			int count = exercise.pairs.Length;
			_pairMatched = new bool[count];
			_pairRightOrder = Enumerable.Range(0, count).OrderBy(_ => UnityEngine.Random.value).ToArray();
			if (_pairRightOrder.SequenceEqual(Enumerable.Range(0, count)))
				Array.Reverse(_pairRightOrder);
			for (int i = 0; i < Exercise.MaxPairs; i++)
			{
				bool used = i < count;
				foreach (var button in new[] { PairLeftButtons[i], _pairRightButtons[i] })
				{
					button.EnableInClassList(EverydayView.Hidden, !used);
					button.EnableInClassList(PairMatchedClass, false);
					button.EnableInClassList(PairWrongClass, false);
					button.EnableInClassList(SelectedClass, false);
					SetFeedbackCue(button, string.Empty);
					button.SetEnabled(true);
				}
				if (!used)
					continue;

				PairLeftButtons[i].text = exercise.pairs[i].left;
				_pairRightButtons[i].text = exercise.pairs[_pairRightOrder[i]].right;
			}
		}

		private void PickPairLeft(int index)
		{
			if (!_view.Session.UsesPairs || _view.Session.Answered || _pairMatched[index])
				return;

			_pairLeft = _pairLeft == index ? -1 : index;
			ResolvePair();
		}

		private void PickPairRight(int index)
		{
			if (!_view.Session.UsesPairs || _view.Session.Answered || _pairMatched[_pairRightOrder[index]])
				return;

			_pairRight = _pairRight == index ? -1 : index;
			ResolvePair();
		}

		private void ResolvePair()
		{
			for (int i = 0; i < _pairMatched.Length; i++)
			{
				PairLeftButtons[i].EnableInClassList(SelectedClass, _pairLeft == i);
				_pairRightButtons[i].EnableInClassList(SelectedClass, _pairRight == i);
			}
			if (_pairLeft < 0 || _pairRight < 0)
				return;

			var leftButton = PairLeftButtons[_pairLeft];
			var rightButton = _pairRightButtons[_pairRight];
			bool match = _pairRightOrder[_pairRight] == _pairLeft;
			if (match)
				_pairMatched[_pairLeft] = true;
			_pairLeft = -1;
			_pairRight = -1;
			leftButton.EnableInClassList(SelectedClass, false);
			rightButton.EnableInClassList(SelectedClass, false);
			if (match)
			{
				foreach (var button in new[] { leftButton, rightButton })
				{
					button.EnableInClassList(PairMatchedClass, true);
					SetFeedbackCue(button, EverydayView.CorrectFeedbackCue);
					button.SetEnabled(false);
				}
				if (_pairMatched.All(x => x))
					FinishPairs();
				return;
			}
			_pairMistakes++;
			foreach (var button in new[] { leftButton, rightButton })
			{
				button.EnableInClassList(PairWrongClass, true);
				SetFeedbackCue(button, EverydayView.IncorrectFeedbackCue);
			}
			leftButton.schedule.Execute(() =>
			{
				leftButton.EnableInClassList(PairWrongClass, false);
				rightButton.EnableInClassList(PairWrongClass, false);
				SetFeedbackCue(leftButton, string.Empty);
				SetFeedbackCue(rightButton, string.Empty);
			}).StartingIn(PairWrongMilliseconds);
		}

		private static void SetFeedbackCue(Button button, string text)
		{
			var cue = button.Q<Label>(className: EverydayView.FeedbackCueClass);
			cue.text = text;
			cue.EnableInClassList(EverydayView.Hidden, string.IsNullOrEmpty(text));
		}

		private void FinishPairs()
		{
			if (_view.Busy)
				return;
			if (!_view.Session.SubmitPairs(_pairMistakes == 0, _view.Clock.UtcNow))
				return;

			_view.ExercisePresenter.ShowAnswerFeedback(null);
		}
	}
}
