using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal enum FoxMood
	{
		Idle,
		Greet,
		Happy,
		Think,
		Comfort,
		Read
	}

	internal sealed class FoxPuppet
	{
		private const float BlinkPeriod = 4.3f;
		private const float BlinkDuration = 0.14f;
		private const float GreetDuration = 2.4f;
		private const float SettleDuration = 6f;
		private const string MoodPrefix = "fox-mood-";
		private const string ActivityPrefix = "fox-act-";
		private const string BlinkClass = "fox-blink";
		private static readonly Dictionary<FoxActivity, float> Durations = new()
		{
			[FoxActivity.Look] = 3.6f,
			[FoxActivity.Listen] = 1.8f,
			[FoxActivity.Yawn] = 2.6f,
			[FoxActivity.Stretch] = 3f,
			[FoxActivity.Nap] = 11f,
			[FoxActivity.Butterfly] = 8f,
			[FoxActivity.Leaf] = 6f,
			[FoxActivity.TailSweep] = 3.2f
		};
		private readonly VisualElement _slot;
		private readonly VisualElement _fox;
		private readonly VisualElement _tail;
		private readonly VisualElement _body;
		private readonly VisualElement _head;
		private readonly VisualElement _eyes;
		private readonly VisualElement _leftEar;
		private readonly VisualElement _rightEar;
		private readonly VisualElement _leaf;
		private readonly VisualElement _butterfly;
		private readonly FoxActivity[] _repertoire;
		private readonly Vector2 _pause;
		private readonly float _phase;
		private FoxActivity _activity;
		private FoxActivity _previousActivity;
		private float _activityStarted;
		private float _nextActivity;
		private float _moodStarted;
		private float _tilt;
		private float _earDrop;
		private float _time;

		internal FoxPuppet(
			VisualElement slot,
			float phase,
			Vector2 pause,
			FoxActivity[] repertoire
		)
		{
			_slot = slot;
			_phase = phase;
			_pause = pause;
			_repertoire = repertoire;
			_fox = slot.Q(className: "fox");
			_tail = slot.Q(className: "fox-tail");
			_body = slot.Q(className: "fox-body");
			_head = slot.Q(className: "fox-head");
			_eyes = slot.Q(className: "fox-eyes");
			_leftEar = slot.Q(className: "fox-ear-left");
			_rightEar = slot.Q(className: "fox-ear-right");
			_leaf = slot.Q(className: "fox-leaf");
			_butterfly = slot.Q(className: "fox-butterfly");
			foreach (var moving in new[]
			{
				_fox, _tail, _body, _head, _eyes, _leftEar, _rightEar, _leaf, _butterfly
			})
				moving.usageHints = UsageHints.DynamicTransform;
			_nextActivity = pause.x;
			SetMood(FoxMood.Idle);
		}

		internal FoxMood Mood { get; private set; }
		internal FoxActivity Activity => _activity;

		private bool Visible => _slot.panel != null && _slot.worldBound.width > 1f;

		internal void SetMood(FoxMood mood)
		{
			_fox.RemoveFromClassList(ClassFor(MoodPrefix, Mood.ToString()));
			Mood = mood;
			_moodStarted = _time;
			_fox.AddToClassList(ClassFor(MoodPrefix, mood.ToString()));
			EndActivity();
			_nextActivity = _time + SettleDuration + Random.Range(_pause.x, _pause.y);
		}

		internal void Play(FoxActivity activity)
		{
			EndActivity();
			_activity = activity;
			_activityStarted = _time;
			_slot.AddToClassList(ClassFor(ActivityPrefix, activity.ToString()));
		}

		internal void Hold()
		{
			EndActivity();
			_fox.RemoveFromClassList(BlinkClass);
			_tilt = TiltFor(Mood);
			_earDrop = EarDropFor(Mood);
			var pose = FoxPose.Rest;
			pose.Tilt = _tilt;
			pose.EarDrop = _earDrop;
			Apply(pose);
		}

		internal void Tick(float time)
		{
			_time = time;
			if (!Visible)
				return;

			float moodTime = time - _moodStarted;
			if (Mood == FoxMood.Greet && moodTime > GreetDuration)
			{
				SetMood(FoxMood.Idle);
				moodTime = 0f;
			}
			AdvanceActivity();
			float local = time + _phase;
			_tilt = Mathf.Lerp(_tilt, TiltFor(Mood), 0.1f);
			_earDrop = Mathf.Lerp(_earDrop, EarDropFor(Mood), 0.1f);
			bool lively = Mood is FoxMood.Happy or FoxMood.Greet && moodTime < SettleDuration;
			float breath = Mathf.Sin(local * 1.9f) * 0.012f;
			var pose = FoxPose.Rest;
			pose.Tilt = _tilt + Mathf.Sin(local * 0.7f) * 1.2f;
			pose.EarDrop = _earDrop;
			pose.Head = new Vector2(0f, Mathf.Sin(local * 1.9f) * 0.6f);
			pose.TailAngle = Mathf.Sin(local * (lively ? 4.2f : 1.7f)) * (lively ? 7f : 3.5f);
			if (_activity != FoxActivity.None)
				ActivityPose(time - _activityStarted, ref pose);
			_body.style.scale = new Scale(new Vector2(1f - breath * 0.5f, 1f + breath));
			Apply(pose);
			_fox.EnableInClassList(BlinkClass, Mathf.Repeat(local, BlinkPeriod) < BlinkDuration);
		}

		private void AdvanceActivity()
		{
			if (_activity != FoxActivity.None)
			{
				if (_time - _activityStarted < Durations[_activity])
					return;

				EndActivity();
				_nextActivity = _time + Random.Range(_pause.x, _pause.y);
				return;
			}
			if (_time < _nextActivity)
				return;

			int choice = Random.Range(0, _repertoire.Length);
			if (_repertoire[choice] == _previousActivity)
				choice = (choice + 1) % _repertoire.Length;
			_previousActivity = _repertoire[choice];
			Play(_repertoire[choice]);
		}

		private void EndActivity()
		{
			if (_activity == FoxActivity.None)
				return;

			_slot.RemoveFromClassList(ClassFor(ActivityPrefix, _activity.ToString()));
			_activity = FoxActivity.None;
		}

		private void ActivityPose(float elapsed, ref FoxPose pose)
		{
			float duration = Durations[_activity];
			float progress = Mathf.Clamp01(elapsed / duration);
			float weight = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Mathf.Min(elapsed, duration - elapsed) / 0.5f));
			switch (_activity)
			{
				case FoxActivity.Look:
					float glance = Mathf.Clamp(Mathf.Sin(progress * Mathf.PI * 2f) * 2f, -1f, 1f);
					pose.Tilt -= glance * 6f;
					pose.Head.x -= glance * 2f;
					pose.Eyes.x -= glance * 1.3f;
					pose.EarTwitch = Mathf.Sin(elapsed * 20f) * 3f * weight;
					break;
				case FoxActivity.Listen:
					pose.Tilt += 7f * weight;
					pose.EarTwitch = Mathf.Sin(elapsed * 24f) * 7f * weight;
					break;
				case FoxActivity.Yawn:
					pose.Tilt -= 9f * weight;
					pose.Head.y -= 2.5f * weight;
					pose.EarDrop += 14f * weight;
					pose.Scale = new Vector2(1f - 0.02f * weight, 1f + 0.03f * weight);
					break;
				case FoxActivity.Stretch:
					float reach = Mathf.Sin(progress * Mathf.PI);
					pose.Scale = progress < 0.4f
						? new Vector2(1f + 0.05f * reach, 1f - 0.07f * reach)
						: new Vector2(1f - 0.03f * reach, 1f + 0.05f * reach);
					pose.TailAngle -= 16f * reach;
					pose.EarDrop += 10f * reach;
					break;
				case FoxActivity.Nap:
					pose.Tilt += (9f + Mathf.Sin(elapsed * 1.3f) * 1.5f) * weight;
					pose.Head.y += 5f * weight;
					pose.EarDrop += 18f * weight;
					pose.Scale = new Vector2(1f + 0.03f * weight, 1f - (0.05f + Mathf.Sin(elapsed * 1.3f) * 0.012f) * weight);
					pose.TailAngle *= 1f - 0.8f * weight;
					break;
				case FoxActivity.Butterfly:
					FollowButterfly(elapsed, progress, weight, ref pose);
					break;
				case FoxActivity.Leaf:
					FollowLeaf(progress, weight, ref pose);
					break;
				case FoxActivity.TailSweep:
					pose.TailAngle -= Mathf.Sin(progress * Mathf.PI * 3f) * 13f * weight;
					pose.Tilt += 4f * weight;
					break;
			}
		}

		private void FollowButterfly(float elapsed, float progress, float weight, ref FoxPose pose)
		{
			bool resting = progress is > 0.55f and < 0.82f;
			var flight = new Vector2(
				50f + Mathf.Sin(progress * Mathf.PI * 5f) * 38f,
				16f + Mathf.Sin(progress * Mathf.PI * 9f) * 9f - (1f - weight) * 20f
			);
			float landing = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Mathf.Min(progress - 0.45f, 0.92f - progress) / 0.1f));
			var position = Vector2.Lerp(flight, new Vector2(48.5f, 41f), landing);
			_butterfly.style.left = Length.Percent(position.x - 9f);
			_butterfly.style.top = Length.Percent(position.y - 6f);
			_butterfly.style.scale = new Scale(new Vector2(0.35f + 0.65f * Mathf.Abs(Mathf.Sin(elapsed * (resting ? 3f : 16f))), 1f));
			_butterfly.style.opacity = weight;
			float side = Mathf.Clamp((position.x - 48f) / 38f, -1f, 1f);
			pose.Eyes = new Vector2(side * 1.2f, resting ? 0.8f : -0.8f) * weight;
			pose.Tilt += side * 8f * weight;
			pose.EarTwitch = Mathf.Sin(elapsed * 12f) * 3f * weight;
		}

		private void FollowLeaf(float progress, float weight, ref FoxPose pose)
		{
			float fall = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(progress / 0.5f));
			float shake = progress > 0.72f ? Mathf.Sin(progress * 160f) * Mathf.Clamp01((1f - progress) / 0.15f) : 0f;
			float drop = progress > 0.8f ? (progress - 0.8f) * 5f : 0f;
			_leaf.style.translate = new Translate(
				Length.Percent(Mathf.Sin(progress * 16f) * 9f * (1f - fall) + drop * 40f),
				Length.Percent((1f - fall) * -26f + drop * 45f)
			);
			_leaf.style.rotate = new Rotate(Angle.Degrees(Mathf.Sin(progress * 14f) * 16f * (1f - fall) + drop * 120f));
			_leaf.style.opacity = weight * (1f - drop);
			pose.Eyes.y -= weight;
			pose.Tilt += shake * 10f;
		}

		private void Apply(FoxPose pose)
		{
			Rotate(_head, pose.Tilt);
			Rotate(_leftEar, -pose.EarDrop + pose.EarTwitch);
			Rotate(_rightEar, pose.EarDrop + pose.EarTwitch * 0.5f);
			Rotate(_tail, pose.TailAngle);
			Move(_head, pose.Head);
			Move(_eyes, pose.Eyes);
			_fox.style.scale = new Scale(pose.Scale);
		}

		private static string ClassFor(string prefix, string name) => prefix + name.ToLowerInvariant();

		private static float TiltFor(FoxMood mood) => mood switch
		{
			FoxMood.Think => 5f,
			FoxMood.Greet => -5f,
			FoxMood.Comfort => -6f,
			_ => 0f
		};

		private static float EarDropFor(FoxMood mood) => mood == FoxMood.Comfort ? 16f : 0f;

		private static void Rotate(VisualElement element, float degrees) =>
			element.style.rotate = new Rotate(Angle.Degrees(degrees));

		private static void Move(VisualElement element, Vector2 percent) =>
			element.style.translate = new Translate(Length.Percent(percent.x), Length.Percent(percent.y));
	}
}
