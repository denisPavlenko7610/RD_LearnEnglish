using System.Collections.Generic;
using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal sealed class EffectsPresenter
	{
		private const long FrameMilliseconds = 16;
		private const float ShakeDuration = 0.4f;
		private const long ToastMilliseconds = 3600;
		private const string ToastAwayClass = "reward-toast-away";
		private const string EnterClass = "card-enter";
		private readonly EverydayView _view;
		private readonly Queue<(string Medal, string Title, string Text)> _toasts = new();
		private bool _toastVisible;
		private string _toastMedal;

		internal EffectsPresenter(EverydayView view)
		{
			_view = view;
		}

		internal ISoundEffects Sounds { get; set; }

		private bool MotionEnabled => _view.SettingsSession.MotionEnabled;

		internal void Bind()
		{
			_view.Root.RegisterCallback<ClickEvent>(OnClick, TrickleDown.TrickleDown);
		}

		internal void Play(SoundEffect effect)
		{
			if (_view.SettingsSession.SoundsEnabled)
				Sounds?.Play(effect);
		}

		internal void Enter(VisualElement element)
		{
			if (!MotionEnabled)
				return;

			element.AddToClassList(EnterClass);
			element.schedule.Execute(() => element.RemoveFromClassList(EnterClass)).StartingIn(FrameMilliseconds * 2);
		}

		internal void Shake(VisualElement element)
		{
			if (!MotionEnabled)
				return;

			float started = Time.unscaledTime;
			element.schedule.Execute(() =>
			{
				float progress = Mathf.Clamp01((Time.unscaledTime - started) / ShakeDuration);
				element.style.translate = new Translate(Mathf.Sin(progress * Mathf.PI * 6f) * 4f * (1f - progress), 0f);
			}).Every(FrameMilliseconds).Until(() => Time.unscaledTime - started >= ShakeDuration);
		}

		internal void ShowReward(string medal, string title, string text)
		{
			_toasts.Enqueue((medal, title, text));
			if (!_toastVisible)
				ShowNextToast();
		}

		private void ShowNextToast()
		{
			var toast = _view.E("rewardToast");
			if (_toasts.Count == 0)
			{
				_toastVisible = false;
				return;
			}

			var (medal, title, text) = _toasts.Dequeue();
			_toastVisible = true;
			if (_toastMedal != null)
				toast.RemoveFromClassList(_toastMedal);
			_toastMedal = medal;
			toast.AddToClassList(medal);
			_view.L("rewardTitle").text = title;
			_view.L("rewardText").text = text;
			toast.RemoveFromClassList(ToastAwayClass);
			Play(SoundEffect.Reward);
			toast.schedule.Execute(() => toast.AddToClassList(ToastAwayClass)).StartingIn(ToastMilliseconds);
			toast.schedule.Execute(ShowNextToast).StartingIn(ToastMilliseconds + 400);
		}

		private void OnClick(ClickEvent evt)
		{
			for (var element = evt.target as VisualElement; element != null; element = element.parent)
			{
				if (element is not Button)
					continue;

				if (element.enabledInHierarchy && (element.ClassListContains("navigation-tab") ||
					element.ClassListContains("word-token") || element.ClassListContains("subject-card") ||
					element.ClassListContains("theme-card")))
					Play(SoundEffect.Tap);
				return;
			}
		}
	}
}
