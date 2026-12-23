using System;
using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal sealed class CompanionPresenter
	{
		private const long FrameMilliseconds = 16;
		private const long OfferHelpMilliseconds = 45000;
		private const int ReactionVariants = 3;
		private const int NightStarts = 20;
		private const int DayStarts = 6;
		private static readonly Vector2 IdlePause = new(2.5f, 6f);
		private static readonly Vector2 StudyPause = new(7f, 14f);
		private static readonly FoxActivity[] Idle =
		{
			FoxActivity.Look, FoxActivity.Listen, FoxActivity.Yawn, FoxActivity.Stretch, FoxActivity.Nap,
			FoxActivity.Butterfly, FoxActivity.Leaf, FoxActivity.TailSweep
		};
		private static readonly FoxActivity[] Study =
		{
			FoxActivity.Look, FoxActivity.Listen, FoxActivity.Stretch, FoxActivity.TailSweep, FoxActivity.Leaf
		};
		private readonly EverydayView _view;
		private FoxPuppet _home;
		private FoxPuppet _lesson;
		private FoxPuppet _done;
		private IVisualElementScheduledItem _motion;
		private IVisualElementScheduledItem _offerHelp;
		private int _reaction;

		internal CompanionPresenter(EverydayView view)
		{
			_view = view;
		}

		internal void Bind()
		{
			_home = new FoxPuppet(_view.E("homeFox"), 0f, IdlePause, Idle);
			_lesson = new FoxPuppet(_view.E("lessonFox"), 1.7f, StudyPause, Study);
			_done = new FoxPuppet(_view.E("doneFox"), 3.1f, IdlePause, Study);
			_view.B("lessonFoxButton").tooltip = _view.T("foxHintTooltip");
			_view.B("lessonFoxButton").clicked += OnLessonFoxPressed;
			_view.B("homeFoxButton").tooltip = _view.T("foxHomeTooltip");
			_view.B("homeFoxButton").clicked += OnHomeFoxPressed;
			_motion = _view.Root.schedule.Execute(Tick).Every(FrameMilliseconds);
			_offerHelp = _view.Root.schedule.Execute(OfferHelp);
			_offerHelp.Pause();
			ApplyMotion();
		}

		internal void ApplyMotion()
		{
			if (_view.SettingsSession.MotionEnabled)
			{
				_motion.Resume();
				return;
			}

			_motion.Pause();
			HoldPoses();
		}

		internal void Greet(int dueReviews, bool lightReturn)
		{
			_offerHelp.Pause();
			int hour = _view.Clock.UtcNow.ToLocalTime().Hour;
			bool night = hour >= NightStarts || hour < DayStarts;
			string key = lightReturn ? "foxGreetReturn"
				: _view.Session.Profile.attempts == 0 ? "foxGreetFirst"
				: dueReviews > 0 ? "foxGreetReview"
				: night ? "foxGreetNight"
				: hour < 12 ? "foxGreetMorning" : "foxGreetDay";
			_view.L("homeFoxSay").text = _view.T(key, dueReviews);
			SetMood(_home, FoxMood.Greet);
		}

		internal void ShowTask()
		{
			SayInLesson(_view.T(TaskTipKey()));
			SetMood(_lesson, _view.Session.Current.HasTranscript ? FoxMood.Read : FoxMood.Think);
			_offerHelp.ExecuteLater(OfferHelpMilliseconds);
		}

		internal void ShowRule()
		{
			_offerHelp.Pause();
			SayInLesson(_view.T("foxRule"));
			SetMood(_lesson, FoxMood.Read);
		}

		internal void ShowHint()
		{
			_offerHelp.Pause();
			SayInLesson(_view.T("foxHint"));
			SetMood(_lesson, FoxMood.Think);
			_view.EffectsPresenter.Play(SoundEffect.Hint);
		}

		internal void ShowSkipped()
		{
			_offerHelp.Pause();
			SayInLesson(_view.T("foxSkipped"));
			SetMood(_lesson, FoxMood.Idle);
		}

		internal void React(AnswerOutcome outcome)
		{
			_offerHelp.Pause();
			_reaction = (_reaction + 1) % ReactionVariants;
			switch (outcome)
			{
				case AnswerOutcome.Correct:
					SayInLesson(_view.T(_view.Session.Assisted ? "foxCorrectAssisted" : "foxCorrect" + _reaction));
					SetMood(_lesson, FoxMood.Happy);
					_view.EffectsPresenter.Play(SoundEffect.Correct);
					break;
				case AnswerOutcome.Incorrect:
					SayInLesson(_view.T("foxWrong" + _reaction));
					SetMood(_lesson, FoxMood.Comfort);
					_view.EffectsPresenter.Play(SoundEffect.Wrong);
					break;
				default:
					SayInLesson(_view.T(outcome == AnswerOutcome.MinorTypo ? "foxTypo" : "foxSelfCheck"));
					SetMood(_lesson, FoxMood.Read);
					break;
			}
		}

		internal void Celebrate()
		{
			_offerHelp.Pause();
			SetMood(_done, FoxMood.Happy);
			_view.EffectsPresenter.Enter(_view.E("lessonDone"));
			_view.EffectsPresenter.Play(SoundEffect.LessonDone);
		}

		internal void ShowGuide(string key)
		{
			_offerHelp.Pause();
			SayInLesson(_view.T(key));
			if (_lesson.Mood != FoxMood.Idle)
				SetMood(_lesson, FoxMood.Idle);
		}

		private string TaskTipKey()
		{
			var session = _view.Session;
			var exercise = session.Current;
			if (session.UsesPairs)
				return "foxTipPairs";
			if (session.UsesAssembly)
				return "foxTipAssembly";
			if (exercise.HasTranscript)
				return "foxTipReading";
			if (exercise.IsDialogue)
				return session.UsesChoices ? "foxTipScene" : "foxTipDialogue";
			if (session.UsesChoices)
				return "foxTipChoice";
			return exercise.openResponse ? "foxTipOpen" : "foxTipTyped";
		}

		private void OnLessonFoxPressed()
		{
			if (_view.LessonOpen && !_view.LessonDone && !_view.IntroOpen && !_view.LessonExitOpen && !_view.Busy &&
				_view.Session.Current != null && !_view.Session.Answered && !_view.MissionPresenter.MissionPanelOpen)
			{
				_view.ExercisePresenter.ShowNextHint();
				return;
			}

			_reaction = (_reaction + 1) % ReactionVariants;
			if (!_view.LessonOpen)
				SayInLesson(_view.T("foxFact" + _reaction));
			SetMood(_lesson, FoxMood.Greet);
		}

		private void OnHomeFoxPressed()
		{
			_reaction = (_reaction + 1) % ReactionVariants;
			_view.L("homeFoxSay").text = _view.T("foxFact" + _reaction);
			SetMood(_home, FoxMood.Happy);
		}

		private void OfferHelp()
		{
			if (_view.LessonOpen && _view.Session.Current != null && !_view.Session.Answered)
				SayInLesson(_view.T("foxOfferHelp"));
		}

		private void SayInLesson(string text) => _view.L("lessonFoxSay").text = text;

		private void SetMood(FoxPuppet fox, FoxMood mood)
		{
			fox.SetMood(mood);
			if (!_view.SettingsSession.MotionEnabled)
				fox.Hold();
		}

		private void HoldPoses()
		{
			_home.Hold();
			_lesson.Hold();
			_done.Hold();
		}

		private void Tick()
		{
			float time = Time.unscaledTime;
			_home.Tick(time);
			_lesson.Tick(time);
			_done.Tick(time);
		}
	}
}
