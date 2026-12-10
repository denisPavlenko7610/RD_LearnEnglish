using System;
using System.Linq;
using UnityEngine.UIElements;
using LearnEnglish.Core;

namespace LearnEnglish
{
	public sealed partial class EverydayView
	{
		private const string PairLeftPrefix = "pairLeft";
		private const string PairRightPrefix = "pairRight";
		private const string PairMatchedClass = "pair-matched";
		private const string PairWrongClass = "pair-wrong";
		private const string SelectedClass = "selected";
		private const long PairWrongMilliseconds = 700;
		private Button[] _pairLeftButtons;
		private Button[] _pairRightButtons;
		private int[] _pairRightOrder = Array.Empty<int>();
		private bool[] _pairMatched = Array.Empty<bool>();
		private int _pairLeft = -1;
		private int _pairRight = -1;
		private int _pairMistakes;

		private void BindPairs()
		{
			_pairLeftButtons = Enumerable.Range(0, Exercise.MaxPairs)
				.Select(i => _root.Q<Button>(PairLeftPrefix + i)).ToArray();
			_pairRightButtons = Enumerable.Range(0, Exercise.MaxPairs)
				.Select(i => _root.Q<Button>(PairRightPrefix + i)).ToArray();
			for (int i = 0; i < Exercise.MaxPairs; i++)
			{
				int index = i;
				_pairLeftButtons[i].clicked += () => PickPairLeft(index);
				_pairRightButtons[i].clicked += () => PickPairRight(index);
			}
		}

		private void ConfigurePairs(Exercise exercise)
		{
			_pairLeft = -1;
			_pairRight = -1;
			_pairMistakes = 0;
			if (!_session.UsesPairs)
				return;

			int count = exercise.pairs.Length;
			_pairMatched = new bool[count];
			_pairRightOrder = Enumerable.Range(0, count).OrderBy(_ => UnityEngine.Random.value).ToArray();
			if (_pairRightOrder.SequenceEqual(Enumerable.Range(0, count)))
				Array.Reverse(_pairRightOrder);
			for (int i = 0; i < Exercise.MaxPairs; i++)
			{
				bool used = i < count;
				foreach (var button in new[] { _pairLeftButtons[i], _pairRightButtons[i] })
				{
					button.EnableInClassList(Hidden, !used);
					button.EnableInClassList(PairMatchedClass, false);
					button.EnableInClassList(PairWrongClass, false);
					button.EnableInClassList(SelectedClass, false);
					button.SetEnabled(true);
				}
				if (!used)
					continue;

				_pairLeftButtons[i].text = exercise.pairs[i].left;
				_pairRightButtons[i].text = exercise.pairs[_pairRightOrder[i]].right;
			}
		}

		private void PickPairLeft(int index)
		{
			if (!_session.UsesPairs || _session.Answered || _pairMatched[index])
				return;

			_pairLeft = _pairLeft == index ? -1 : index;
			ResolvePair();
		}

		private void PickPairRight(int index)
		{
			if (!_session.UsesPairs || _session.Answered || _pairMatched[_pairRightOrder[index]])
				return;

			_pairRight = _pairRight == index ? -1 : index;
			ResolvePair();
		}

		private void ResolvePair()
		{
			for (int i = 0; i < _pairMatched.Length; i++)
			{
				_pairLeftButtons[i].EnableInClassList(SelectedClass, _pairLeft == i);
				_pairRightButtons[i].EnableInClassList(SelectedClass, _pairRight == i);
			}
			if (_pairLeft < 0 || _pairRight < 0)
				return;

			var leftButton = _pairLeftButtons[_pairLeft];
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
					button.SetEnabled(false);
				}
				if (_pairMatched.All(x => x))
					FinishPairs();
				return;
			}
			_pairMistakes++;
			foreach (var button in new[] { leftButton, rightButton })
				button.EnableInClassList(PairWrongClass, true);
			leftButton.schedule.Execute(() =>
			{
				leftButton.EnableInClassList(PairWrongClass, false);
				rightButton.EnableInClassList(PairWrongClass, false);
			}).StartingIn(PairWrongMilliseconds);
		}

		private void FinishPairs()
		{
			if (_busy)
				return;
			if (!_session.SubmitPairs(_pairMistakes == 0, _clock.UtcNow))
			{
				if (_session.Evaluation?.Outcome == AnswerOutcome.Unavailable)
				{
					L(Ui.saveStatus).text = T("listeningRequired");
					ConfigurePairs(_session.Current);
				}
				return;
			}

			ShowAnswerFeedback(null);
		}
	}
}
