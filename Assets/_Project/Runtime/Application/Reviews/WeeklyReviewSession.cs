using System;
using System.Linq;
using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class WeeklyReviewSession
	{
		private const double MinimumCaptureSeconds = 30d;
		private const double InactivityTimeoutSeconds = 60d;
		private readonly IWeeklyReviewRepository _repository;
		private readonly IClock _clock;
		private WeeklyReviewDocument _document;
		private string _selectedStrand;
		private string _activeStrand;
		private double _lastCaptureMonotonicSeconds;
		private double _lastInteractionMonotonicSeconds;
		private bool _dirty;
		private bool _saving;
		private bool _suspended;

		public bool WritesBlocked => _repository.WritesBlocked;
		public bool HasPendingSave => _dirty || _saving;

		public WeeklyReviewSession(
			IWeeklyReviewRepository repository,
			WeeklyReviewDocument document,
			IClock clock
		)
		{
			_repository = repository ?? throw new ArgumentNullException(nameof(repository));
			_document = document?.Copy() ?? throw new ArgumentNullException(nameof(document));
			_document.Validate();
			_clock = clock ?? throw new ArgumentNullException(nameof(clock));
		}

		public WeeklyPracticeWeek CurrentWeek
		{
			get
			{
				var weekStart = WeeklyReviewDocument.WeekStartUtc(_clock.UtcNow);
				string weekId = weekStart.ToString("O", System.Globalization.CultureInfo.InvariantCulture);
				var week = _document.weeks.SingleOrDefault(item => item.weekStartUtc == weekId)?.Copy() ??
					new WeeklyPracticeWeek { weekStartUtc = weekId };
				if (_activeStrand != null)
					week.AddSeconds(_activeStrand, PendingSeconds());

				return week;
			}
		}

		public bool TrackActivity(string strand)
		{
			if (strand != null && !PracticeStrand.IsKnown(strand))
				throw new ArgumentException("Unknown practice strand.", nameof(strand));
			if (_suspended)
				return false;

			double monotonicNow = _clock.MonotonicSeconds;
			if (double.IsNaN(monotonicNow) || double.IsInfinity(monotonicNow))
				throw new InvalidOperationException("Monotonic clock returned an invalid time.");

			DateTime utcNow = _clock.UtcNow;
			if (utcNow.Kind != DateTimeKind.Utc)
				throw new InvalidOperationException("Weekly review clock must return UTC.");

			if (_selectedStrand != strand)
			{
				bool captured = CaptureActiveUntil(monotonicNow, utcNow);
				_selectedStrand = strand;
				_activeStrand = strand;
				_lastCaptureMonotonicSeconds = monotonicNow;
				_lastInteractionMonotonicSeconds = monotonicNow;
				return captured;
			}

			if (_activeStrand == null)
				return false;

			double activeUntil = _lastInteractionMonotonicSeconds + InactivityTimeoutSeconds;
			if (monotonicNow >= activeUntil)
			{
				bool captured = CaptureElapsed(activeUntil, utcNow);
				_lastCaptureMonotonicSeconds = activeUntil;
				_activeStrand = null;
				return captured;
			}
			if (monotonicNow - _lastCaptureMonotonicSeconds < MinimumCaptureSeconds)
				return false;

			bool updated = CaptureElapsed(monotonicNow, utcNow);
			_lastCaptureMonotonicSeconds = monotonicNow;
			return updated;
		}

		public void RecordUserInteraction(string strand)
		{
			_suspended = false;
			TrackActivity(strand);
			if (strand == null)
				return;

			double monotonicNow = _clock.MonotonicSeconds;
			if (double.IsNaN(monotonicNow) || double.IsInfinity(monotonicNow))
				throw new InvalidOperationException("Monotonic clock returned an invalid time.");

			if (_activeStrand == null)
			{
				_activeStrand = strand;
				_selectedStrand = strand;
				_lastCaptureMonotonicSeconds = monotonicNow;
			}

			_lastInteractionMonotonicSeconds = monotonicNow;
		}

		public void SuspendTracking()
		{
			if (_suspended)
				return;

			TrackActivity(null);
			_suspended = true;
		}

		public async Awaitable PersistAsync()
		{
			if (_saving)
				return;

			_saving = true;
			try
			{
				while (_dirty)
				{
					_dirty = false;
					try
					{
						await _repository.SaveAsync(_document.Copy());
					}
					catch
					{
						_dirty = true;
						throw;
					}
				}
			}
			finally
			{
				_saving = false;
			}
		}

		private bool CaptureElapsed(double monotonicNow, DateTime utcNow)
		{
			if (_activeStrand == null)
				return false;

			double elapsed = Math.Max(0d, monotonicNow - _lastCaptureMonotonicSeconds);
			if (elapsed <= 0d)
				return false;

			var weekStart = WeeklyReviewDocument.WeekStartUtc(utcNow);
			string weekId = weekStart.ToString("O", System.Globalization.CultureInfo.InvariantCulture);
			var week = _document.weeks.SingleOrDefault(item => item.weekStartUtc == weekId);
			if (week == null)
			{
				week = new WeeklyPracticeWeek { weekStartUtc = weekId };
				_document.weeks = _document.weeks.Concat(new[] { week }).ToArray();
			}

			week.AddSeconds(_activeStrand, elapsed);
			_dirty = true;
			return true;
		}

		private bool CaptureActiveUntil(double monotonicNow, DateTime utcNow)
		{
			if (_activeStrand == null)
				return false;

			double activeUntil = Math.Min(monotonicNow, _lastInteractionMonotonicSeconds + InactivityTimeoutSeconds);
			bool captured = CaptureElapsed(activeUntil, utcNow);
			_lastCaptureMonotonicSeconds = activeUntil;
			return captured;
		}

		private double PendingSeconds() =>
			Math.Max(0d, Math.Min(_clock.MonotonicSeconds,
				_lastInteractionMonotonicSeconds + InactivityTimeoutSeconds) - _lastCaptureMonotonicSeconds);
	}
}