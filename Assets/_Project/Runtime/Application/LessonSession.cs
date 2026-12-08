using System;
using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;
using UnityEngine;

namespace LearnEnglish
{
	public sealed class LessonSession
	{
		private readonly Curriculum _curriculum;
		private readonly IProfileRepository _repository;
		private Profile _pending;
		private bool _saving;
		private bool _currentIsReview;
		private bool _isMainPractice;
		private bool _isVocabularyPractice;
		public Profile Profile { get; private set; }
		public Unit Unit { get; private set; }
		public Unit CurrentExerciseUnit { get; private set; }
		public Exercise Current { get; private set; }
		public ReviewContext AlternateContext { get; private set; }
		public bool Assisted { get; private set; }
		public bool Answered { get; private set; }
		public bool Correct { get; private set; }
		public bool LessonFinished { get; private set; }
		public bool CanDoConfirmed { get; private set; }
		public bool HasPendingSave => _pending != null;
		private bool IsFirstAttempt => Current != null && Profile.items.All(x => x.id != Current.id);
		private bool NeedsScaffolding
		{
			get
			{
				var progress = Current == null ? null : Profile.items.SingleOrDefault(x => x.id == Current.id);
				return progress == null || progress.successes == 0 || progress.failed;
			}
		}
		public bool UsesChoices => Current != null && Current.options.Length > 0 && NeedsScaffolding;
		public bool UsesAssembly => Current != null && Current.HasTokens && NeedsScaffolding;
		public bool UsesPairs => Current != null && Current.HasPairs && NeedsScaffolding;
		public int PendingCount(DateTime utcNow) => Profile.items.Count(x => LearningPolicy.NeedsReview(x, utcNow));

		public LessonSession(Curriculum curriculum, IProfileRepository repository, Profile profile)
		{
			curriculum.Validate();
			profile.Validate(curriculum);
			_curriculum = curriculum;
			_repository = repository ?? throw new ArgumentNullException(nameof(repository));
			Profile = profile.Copy();
		}

		public void Start(Unit unit, DateTime utcNow)
		{
			if (HasPendingSave)
				throw new InvalidOperationException("Save the pending answer first.");
			if (!_curriculum.units.Contains(unit))
				throw new ArgumentException("Unknown unit.");

			Unit = unit;
			_isMainPractice = true;
			_isVocabularyPractice = false;
			Current = null;
			CurrentExerciseUnit = null;
			Assisted = false;
			Answered = false;
			LessonFinished = false;
			CanDoConfirmed = false;
			_currentIsReview = false;
			Next(utcNow);
		}

		public void UseHint()
		{
			if (Current != null && !Answered)
				Assisted = true;
		}

		public void StartVocabulary(string exerciseId, DateTime utcNow)
		{
			if (HasPendingSave)
				throw new InvalidOperationException("Save the pending answer first.");

			var unit = _curriculum.UnitFor(exerciseId);
			var exercise = unit.exercises.Single(x => x.id == exerciseId);
			if (string.IsNullOrEmpty(exercise.vocabularyTerm))
				throw new ArgumentException("Unknown vocabulary exercise.", nameof(exerciseId));

			_isMainPractice = false;
			_isVocabularyPractice = true;
			CurrentExerciseUnit = unit;
			Current = exercise;
			Answered = false;
			Assisted = false;
			LessonFinished = false;
			CanDoConfirmed = false;
			var evidence = Profile.items.SingleOrDefault(x => x.id == exerciseId);
			_currentIsReview = evidence != null && LearningPolicy.NeedsReview(evidence, utcNow);
			SetReviewContext(evidence);
		}

		public bool Submit(string answer, DateTime utcNow)
		{
			if (Current == null || Answered || HasPendingSave || string.IsNullOrWhiteSpace(answer))
				return false;

			return Record(AnswerMatcher.Matches(answer, Current.answers), utcNow);
		}

		public bool SubmitPairs(bool withoutMistakes, DateTime utcNow)
		{
			if (Current == null || Answered || HasPendingSave || !UsesPairs)
				return false;

			return Record(withoutMistakes, utcNow);
		}

		private bool Record(bool correct, DateTime utcNow)
		{
			Correct = correct;
			bool typedRecall = !UsesChoices && !UsesAssembly && !UsesPairs;
			LessonFinished = !_isVocabularyPractice && CompletesLesson();
			CanDoConfirmed = LessonFinished && correct && !Assisted && typedRecall;
			_pending = LearningPolicy.Record(
				Profile,
				CurrentExerciseUnit.id,
				Current,
				Correct,
				Assisted,
				utcNow,
				typedRecall,
				_currentIsReview,
				_isMainPractice && !_currentIsReview
			);
			_pending.Validate(_curriculum);
			Answered = true;
			return true;
		}

		public async Awaitable PersistAsync()
		{
			if (_pending == null)
				return;

			if (_saving)
				throw new InvalidOperationException("A save is already running.");

			_saving = true;
			try
			{
				await _repository.SaveAsync(_pending.Copy());
				Profile = _pending;
				_pending = null;
			}
			finally
			{
				_saving = false;
			}
		}

		public void Next(DateTime utcNow)
		{
			if (HasPendingSave)
				throw new InvalidOperationException("Save the pending answer first.");
			if (_isVocabularyPractice)
				throw new InvalidOperationException("Return to the vocabulary list before starting another exercise.");
			if (Unit == null)
				throw new InvalidOperationException("No unit selected.");

			if (_isMainPractice && Answered && !_currentIsReview && CurrentExerciseUnit == Unit &&
				Unit.exercises.All(e => Profile.items.Any(p => p.id == e.id && p.recalls > 0)))
			{
				int index = Array.IndexOf(_curriculum.units, Unit);
				if (index + 1 < _curriculum.units.Length &&
					(_curriculum.units[index + 1].level != "C1" || Unit.level == "C1"))
					Unit = _curriculum.units[index + 1];
			}
			string previousId = Current?.id;
			Assisted = false;
			Answered = false;
			LessonFinished = false;
			CanDoConfirmed = false;
			var review = LearningPolicy.SelectReview(_curriculum, Profile, utcNow);
			bool canReview = Profile.recentReviews.Count(x => x) < LearningPolicy.ReviewsPerWindow;
			_currentIsReview = canReview && review != null;
			if (_currentIsReview)
			{
				Current = review;
				CurrentExerciseUnit = _curriculum.UnitFor(review.id);
			}
			else
			{
				var eligible = Unit.exercises.Where(x =>
					{
						var progress = Profile.items.SingleOrDefault(p => p.id == x.id);
						return progress == null ||
							!progress.failed ||
							Profile.attempts - progress.lastAttempt >= LearningPolicy.MistakeSpacing;
					}
				).ToArray();
				if (eligible.Length == 0)
					eligible = Unit.exercises;
				Current = eligible.OrderBy(x => x.id == previousId)
					.ThenBy(x => Profile.items.Any(p => p.id == x.id && p.successes > 0))
					.ThenBy(x => Profile.items.SingleOrDefault(p => p.id == x.id)?.lastAttempt ?? 0).First();
				CurrentExerciseUnit = Unit;
			}
			SetReviewContext(Profile.items.SingleOrDefault(p => p.id == Current.id));
		}

		private bool CompletesLesson() =>
			IsFirstAttempt &&
			Current.lesson > 0 &&
			CurrentExerciseUnit.exercises
				.Where(x => x.lesson == Current.lesson && x.id != Current.id)
				.All(x => Profile.items.Any(p => p.id == x.id));

		private void SetReviewContext(ExerciseProgress evidence)
		{
			AlternateContext = _currentIsReview &&
				evidence != null &&
				(evidence.failed
					? !string.IsNullOrEmpty(Current.vocabularyTerm)
					: evidence.stage % 2 == 1)
					? Current.AlternateReview
					: null;
		}
	}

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
