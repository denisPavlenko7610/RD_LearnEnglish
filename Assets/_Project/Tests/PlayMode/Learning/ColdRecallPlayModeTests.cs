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
	public sealed class ColdRecallPlayModeTests : BootFlowTestBase
	{
		[UnityTest]
		public IEnumerator ManualSkipTopicReturnsToCatalogWithoutRecordingAnAttempt()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Press("levelA1");
			Press("startButton");
			Assert.That(Shown("lessonIntro"), Is.True);
			Assert.That(Root.Q<Button>("homeButton").text, Is.EqualTo("Пропустить тему"));
			Press("homeButton");
			yield return WaitFor(() => Shown("homeScreen"));

			string path = Path.Combine(_directory, ProfileRepository.Slot + ".json");
			Assert.That(File.Exists(path), Is.False);
		}

		[UnityTest]
		public IEnumerator ManualPracticeDoesNotOfferColdRecallBeforeCompletion()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Press("levelA1");
			Press("startButton");
			Assert.That(Shown("lessonIntro"), Is.True);
			Press("beginButton");
			Assert.That(Shown("exerciseBody"), Is.True);
			Assert.That(Shown("lessonDone"), Is.False);
			Assert.That(Shown("coldRecallNote"), Is.False);
			Assert.That(Shown("coldRecallButton"), Is.False);
			Press("homeButton");
			yield return WaitFor(() => Shown("homeScreen"));
			Assert.That(File.Exists(Path.Combine(_directory, ProfileRepository.Slot + ".json")), Is.False);
		}

		[UnityTest]
		public IEnumerator EasyRatingOffersColdRecallWithoutChangingProgressUntilTypedAnswer()
		{
			var curriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var candidate = curriculum.units
				.Where(unit => unit.level == "A1")
				.SelectMany(unit => unit.exercises.GroupBy(exercise => exercise.lesson)
					.OrderBy(group => group.Key)
					.Take(1)
					.Select(group => new { Unit = unit, Cards = group.OrderBy(exercise => Array.IndexOf(unit.exercises, exercise)).ToArray() }))
				.First(entry => entry.Cards.Length > 0 &&
					entry.Cards[^1].options.Length == 0 && !entry.Cards[^1].HasTokens && !entry.Cards[^1].HasPairs);
			var target = candidate.Cards[^1];
			var profile = new Profile { lastUnit = candidate.Unit.id };
			foreach (var card in candidate.Unit.exercises.Where(exercise =>
				exercise.lesson < target.lesson || exercise.lesson == target.lesson && exercise.id != target.id))
				profile = LearningPolicy.Record(profile, candidate.Unit.id, card, true, false, DateTime.UtcNow.AddDays(-2));

			Directory.CreateDirectory(_directory);
			string path = Path.Combine(_directory, ProfileRepository.Slot + ".json");
			File.WriteAllText(path, JsonUtility.ToJson(profile));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));
			PreferTyping();

			Press("startButton");
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(candidate.Unit.title));
			if (Shown("lessonIntro"))
				Press("beginButton");
			Assert.That(Root.Q<Label>("prompt").text, Is.EqualTo(target.prompt));
			Root.Q<TextField>("answerInput").value = target.answers[0];
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));
			Press("advanceButton");
			Assert.That(Shown("lessonDone"), Is.True);

			var beforeRating = JsonUtility.FromJson<Profile>(ReadSave(path));
			Press("rateEasy");
			Assert.That(Shown("coldRecallNote"), Is.True);
			Assert.That(Shown("coldRecallButton"), Is.True);
			var afterRating = JsonUtility.FromJson<Profile>(ReadSave(path));
			Assert.That(afterRating.attempts, Is.EqualTo(beforeRating.attempts));
			Assert.That(afterRating.items.Single(item => item.id == target.id).recalls,
				Is.EqualTo(beforeRating.items.Single(item => item.id == target.id).recalls));

			Press("coldRecallButton");
			Assert.That(Shown("lessonDone"), Is.False);
			Assert.That(Shown("choices"), Is.False);
			Assert.That(Shown("assembly"), Is.False);
			Assert.That(Shown("pairs"), Is.False);
			Assert.That(Shown("answerInput"), Is.True);
			var beforeAnswer = JsonUtility.FromJson<Profile>(ReadSave(path));
			Assert.That(beforeAnswer.attempts, Is.EqualTo(beforeRating.attempts));

			Root.Q<TextField>("answerInput").value = target.answers[0];
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));
			var afterRecall = JsonUtility.FromJson<Profile>(ReadSave(path));
			Assert.That(afterRecall.attempts, Is.EqualTo(beforeRating.attempts + 1));
			Assert.That(afterRecall.items.Single(item => item.id == target.id).recalls,
				Is.EqualTo(beforeRating.items.Single(item => item.id == target.id).recalls + 1));
			Press("advanceButton");
			Assert.That(Shown("lessonDone"), Is.True);
			Assert.That(Shown("rateRow"), Is.False);
		}
	}
}