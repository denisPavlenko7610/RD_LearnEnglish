using System;
using System.Collections;
using System.IO;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace LearnEnglish.PlayTests
{
#if UNITY_EDITOR
	[PrebuildSetup("LearnEnglish.Editor.PlayFromBootTestScope")]
	[PostBuildCleanup("LearnEnglish.Editor.PlayFromBootTestScope")]
#endif
	public sealed class MatchingPairPlayModeTests : BootFlowTestBase
	{
		private Exercise PrepareMatchingCard()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var unit = curriculum.units.Single(x => x.id == "a1.introductions");
			var matching = unit.exercises.Single(x => x.HasPairs);
			var profile = new Profile();
			foreach (var card in unit.exercises.Where(x => x != matching))
				profile = LearningPolicy.Record(profile, unit.id, card, true, false, DateTime.UtcNow);
			Directory.CreateDirectory(_directory);
			File.WriteAllText(Path.Combine(_directory, "adult-english-v1.json"), JsonUtility.ToJson(profile));
			return matching;
		}

		private Button PairLeft(int index) => Root.Q<Button>("pairLeft" + index);

		private Button PairRight(Exercise matching, string meaning) =>
			Enumerable.Range(0, matching.pairs.Length).Select(i => Root.Q<Button>("pairRight" + i))
				.Single(x => x.text == meaning);

		private sealed class HeldWeeklyReviewRepository : IWeeklyReviewRepository
		{
			private AwaitableCompletionSource _pendingWrite;

			public bool WritesBlocked => false;
			public bool SaveStarted => _pendingWrite != null;

			public async Awaitable<WeeklyReviewDocument> LoadAsync()
			{
				await Awaitable.MainThreadAsync();
				return new WeeklyReviewDocument();
			}

			public async Awaitable SaveAsync(WeeklyReviewDocument snapshot)
			{
				_pendingWrite = new AwaitableCompletionSource();
				await _pendingWrite.Awaitable;
				_pendingWrite = null;
			}

			public void CompletePendingWrite()
			{
				var pendingWrite = _pendingWrite;
				if (pendingWrite == null)
					throw new InvalidOperationException("There is no pending weekly review write.");

				_pendingWrite = null;
				pendingWrite.SetResult();
			}
		}

		private sealed class MemoryWeeklyReviewRepository : IWeeklyReviewRepository
		{
			public WeeklyReviewDocument Stored;
			public bool WritesBlocked => false;

			public async Awaitable<WeeklyReviewDocument> LoadAsync()
			{
				await Awaitable.MainThreadAsync();
				return Stored?.Copy() ?? new WeeklyReviewDocument();
			}

			public async Awaitable SaveAsync(WeeklyReviewDocument snapshot)
			{
				await Awaitable.MainThreadAsync();
				Stored = snapshot.Copy();
			}
		}

		[UnityTest]
		public IEnumerator MatchingPairsCompleteWhileWeeklyReviewWriteIsHeld()
		{
			var matching = PrepareMatchingCard();
			var clock = new FakeClock
			{
				UtcNow = new DateTime(2026, 11, 18, 12, 0, 0, DateTimeKind.Utc)
			};
			var weeklyRepository = new HeldWeeklyReviewRepository();
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			SetPrivateMember(view, "Clock", clock);
			var weeklyReview = new WeeklyReviewSession(weeklyRepository, new WeeklyReviewDocument(), clock);
			SetPrivateMember(view, "WeeklyReviewSession", weeklyReview);
			Press("startButton");
			view.SendMessage("Update");
			Press("beginButton");
			clock.MonotonicSeconds = 31;
			try
			{
				view.SendMessage("Update");
				Assert.That(weeklyRepository.SaveStarted, Is.True);

				for (int index = 0; index < matching.pairs.Length; index++)
				{
					Press(PairLeft(index).name);
					Press(PairRight(matching, matching.pairs[index].right).name);
				}
				yield return WaitFor(() => Shown("advanceButton"));

				Assert.That(weeklyRepository.SaveStarted, Is.True);
				weeklyRepository.CompletePendingWrite();
				yield return WaitFor(() => !weeklyReview.HasPendingSave);
			}
			finally
			{
				if (weeklyRepository.SaveStarted)
					weeklyRepository.CompletePendingWrite();
			}
		}

		[UnityTest]
		public IEnumerator WeeklyReviewFocusLossStopsTrackingUntilTheNextUiInteraction()
		{
			var clock = new FakeClock
			{
				UtcNow = new DateTime(2026, 11, 18, 12, 0, 0, DateTimeKind.Utc)
			};
			var weeklyRepository = new MemoryWeeklyReviewRepository();
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			SetPrivateMember(view, "Clock", clock);
			var weeklyReview = new WeeklyReviewSession(weeklyRepository, new WeeklyReviewDocument(), clock);
			SetPrivateMember(view, "WeeklyReviewSession", weeklyReview);
			Press("startButton");
			Press("beginButton");
			view.SendMessage("Update");
			clock.MonotonicSeconds = 20d;
			clock.UtcNow = clock.UtcNow.AddSeconds(20d);
			view.SendMessage("Update");
			Assert.That(weeklyReview.CurrentWeek.TotalSeconds, Is.EqualTo(20d));

			view.SendMessage("OnApplicationFocus", false);
			yield return WaitFor(() => !weeklyReview.HasPendingSave, "weekly review focus-loss save");
			clock.MonotonicSeconds += 3600d;
			clock.UtcNow = clock.UtcNow.AddSeconds(3600d);
			view.SendMessage("Update");
			Assert.That(weeklyReview.CurrentWeek.TotalSeconds, Is.EqualTo(20d));

			view.SendMessage("OnApplicationFocus", true);
			view.SendMessage("Update");
			clock.MonotonicSeconds += 15d;
			clock.UtcNow = clock.UtcNow.AddSeconds(15d);
			view.SendMessage("Update");
			Assert.That(weeklyReview.CurrentWeek.TotalSeconds, Is.EqualTo(20d));

			var lessonScreen = Root.Q("lessonScreen");
			using (var pointer = PointerDownEvent.GetPooled())
			{
				pointer.target = lessonScreen;
				lessonScreen.SendEvent(pointer);
			}
			clock.MonotonicSeconds += 10d;
			clock.UtcNow = clock.UtcNow.AddSeconds(10d);
			view.SendMessage("Update");

			Assert.That(weeklyReview.CurrentWeek.TotalSeconds, Is.EqualTo(30d));
		}

		[UnityTest]
		public IEnumerator MatchingPairsLockEachRightPairAndSaveOneGuidedAttempt()
		{
			var matching = PrepareMatchingCard();
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Press("startButton");
			Press("beginButton");
			Assert.That(Shown("pairs"), Is.True);
			Assert.That(Shown("choices"), Is.False);
			Assert.That(Shown("answerInput"), Is.False);
			Assert.That(Shown("checkButton"), Is.False);
			Assert.That(Shown("context"), Is.False);
			Assert.That(PairLeft(0).text, Is.EqualTo(matching.pairs[0].left));
			for (int index = 0; index < matching.pairs.Length; index++)
			{
				Press(PairLeft(index).name);
				Assert.That(PairLeft(index).ClassListContains("selected"), Is.True);
				Press(PairRight(matching, matching.pairs[index].right).name);
				Assert.That(PairLeft(index).enabledSelf, Is.False);
				Assert.That(PairLeft(index).ClassListContains("pair-matched"), Is.True);
				var leftCue = PairLeft(index).Q<Label>(className: "answer-feedback-cue");
				var rightCue = PairRight(matching, matching.pairs[index].right).Q<Label>(className: "answer-feedback-cue");
				Assert.That(leftCue, Is.Not.Null, "A matched left pair must expose a text marker.");
				Assert.That(rightCue, Is.Not.Null, "A matched right pair must expose a text marker.");
				Assert.That(leftCue.text, Is.EqualTo("✓"));
				Assert.That(rightCue.text, Is.EqualTo("✓"));
				Assert.That(leftCue.ClassListContains("hidden"), Is.False);
				Assert.That(rightCue.ClassListContains("hidden"), Is.False);
			}
			yield return WaitFor(() => Shown("advanceButton"));

			Assert.That(Root.Q("feedback").ClassListContains("incorrect"), Is.False);
			Assert.That(Shown("expectedAnswer"), Is.False);
			var saved = JsonUtility.FromJson<Profile>(ReadSave(Path.Combine(_directory, "adult-english-v1.json")))
				.items.Single(x => x.id == matching.id);
			Assert.That(saved.successes, Is.EqualTo(1));
			Assert.That(saved.recalls, Is.Zero);
		}

		[UnityTest]
		public IEnumerator AWrongPairIsMarkedCountedAndSavedAsAMistake()
		{
			var matching = PrepareMatchingCard();
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Press("startButton");
			Press("beginButton");
			Press(PairLeft(0).name);
			var wrongRight = PairRight(matching, matching.pairs[1].right);
			Press(wrongRight.name);
			Assert.That(PairLeft(0).ClassListContains("pair-wrong"), Is.True);
			Assert.That(PairLeft(0).enabledSelf, Is.True);
			Assert.That(PairLeft(0).ClassListContains("selected"), Is.False);
			var leftCue = PairLeft(0).Q<Label>(className: "answer-feedback-cue");
			var rightCue = wrongRight.Q<Label>(className: "answer-feedback-cue");
			Assert.That(leftCue, Is.Not.Null, "An incorrect left pair must expose a text marker.");
			Assert.That(rightCue, Is.Not.Null, "An incorrect right pair must expose a text marker.");
			Assert.That(leftCue.text, Is.EqualTo("×"));
			Assert.That(rightCue.text, Is.EqualTo("×"));
			Assert.That(leftCue.ClassListContains("hidden"), Is.False);
			Assert.That(rightCue.ClassListContains("hidden"), Is.False);
			Assert.That(Shown("advanceButton"), Is.False);
			yield return WaitFor(() => leftCue.ClassListContains("hidden") && rightCue.ClassListContains("hidden"));
			Assert.That(leftCue.text, Is.Empty);
			Assert.That(rightCue.text, Is.Empty);
			for (int index = 0; index < matching.pairs.Length; index++)
			{
				Press(PairLeft(index).name);
				Press(PairRight(matching, matching.pairs[index].right).name);
			}
			yield return WaitFor(() => Shown("advanceButton"));

			Assert.That(Root.Q("feedback").ClassListContains("incorrect"), Is.True);
			var saved = JsonUtility.FromJson<Profile>(ReadSave(Path.Combine(_directory, "adult-english-v1.json")))
				.items.Single(x => x.id == matching.id);
			Assert.That(saved.failed, Is.True);
			Assert.That(saved.successes, Is.Zero);
		}
	}
}