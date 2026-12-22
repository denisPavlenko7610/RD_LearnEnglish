using System;
using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;

namespace LearnEnglish
{
	public sealed class SessionBudget
	{
		public static readonly int[] Options = { 5, 10, 15 };
		private readonly IClock _clock;
		private readonly List<string> _canDo = new();
		private double? _startedMonotonicSeconds;
		private double _activeSeconds;
		private bool _paused;
		public int Minutes { get; private set; }
		public int Lessons { get; private set; }
		public IReadOnlyList<string> CanDo => _canDo;
		public double ActiveSeconds => _activeSeconds + (_startedMonotonicSeconds == null
			? 0d
			: Math.Max(0d, _clock.MonotonicSeconds - _startedMonotonicSeconds.Value));
		public bool IsSet => Minutes > 0;

		public SessionBudget(IClock clock)
		{
			_clock = clock ?? throw new ArgumentNullException(nameof(clock));
		}

		public void Choose(int minutes)
		{
			if (minutes != 0 && Array.IndexOf(Options, minutes) < 0)
				throw new ArgumentOutOfRangeException(nameof(minutes));

			Minutes = minutes;
			ResetElapsedTime();
			Lessons = 0;
			_canDo.Clear();
		}

		public void Restore(int minutes, double activeSeconds, IEnumerable<SessionStepOutcome> outcomes)
		{
			if (double.IsNaN(activeSeconds) || double.IsInfinity(activeSeconds) || activeSeconds < 0d)
				throw new ArgumentOutOfRangeException(nameof(activeSeconds));

			Choose(minutes);
			_activeSeconds = activeSeconds;
			foreach (var outcome in outcomes ?? Enumerable.Empty<SessionStepOutcome>())
			{
				if (outcome.lessonFinished)
					Lessons++;
				if (outcome.canDoConfirmed && !string.IsNullOrWhiteSpace(outcome.canDo) && !_canDo.Contains(outcome.canDo))
					_canDo.Add(outcome.canDo);
			}
		}

		public void Begin()
		{
			if (IsSet && !_paused && _startedMonotonicSeconds == null)
				_startedMonotonicSeconds = _clock.MonotonicSeconds;
		}

		public void Pause()
		{
			if (_startedMonotonicSeconds == null)
				return;

			_activeSeconds += Math.Max(0d, _clock.MonotonicSeconds - _startedMonotonicSeconds.Value);
			_startedMonotonicSeconds = null;
			_paused = true;
		}

		public void Resume()
		{
			if (!_paused)
				return;

			_startedMonotonicSeconds = _clock.MonotonicSeconds;
			_paused = false;
		}

		public bool Reached => IsSet &&
			_activeSeconds + (_startedMonotonicSeconds == null
				? 0d
				: Math.Max(0d, _clock.MonotonicSeconds - _startedMonotonicSeconds.Value)) >= Minutes * 60d;

		public void LessonDone(string canDo)
		{
			Lessons++;
			if (!string.IsNullOrWhiteSpace(canDo) && !_canDo.Contains(canDo))
				_canDo.Add(canDo);
		}

		public void Restart()
		{
			ResetElapsedTime();
			Lessons = 0;
			_canDo.Clear();
		}

		private void ResetElapsedTime()
		{
			_startedMonotonicSeconds = null;
			_activeSeconds = 0d;
			_paused = false;
		}
	}
}
