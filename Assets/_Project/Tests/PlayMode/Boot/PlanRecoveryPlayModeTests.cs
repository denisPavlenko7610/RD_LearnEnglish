using System.Text.RegularExpressions;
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
	public sealed class PlanRecoveryPlayModeTests : BootFlowTestBase
	{
		private static ProfileDocument CreateUnavailableCheckpointDocument(Curriculum curriculum)
		{
			var unit = curriculum.units.Single(x => x.id == "a1.introductions");
			var profile = LearningPolicy.Record(new Profile(), unit.id, unit.exercises[0], true, false, DateTime.UtcNow);
			var staleUnit = curriculum.units.First(x => x.id != unit.id && x.exercises.Length > 0);
			var plan = SessionPlanner.Build(new SessionRequest
			{
				source = SessionPlanner.TodaySource,
				budget = 5,
				seed = profile.attempts,
				resumeUnitId = staleUnit.id,
				maxRepairs = 0
			}, curriculum, profile, DateTime.UtcNow);
			var step = plan.steps[0];
			const string attemptId = "playmode-stale-attempt";
			return new ProfileDocument
			{
				version = profile.version,
				attempts = profile.attempts,
				lastUnit = profile.lastUnit,
				items = profile.items,
				recentReviews = profile.recentReviews,
				checkpoint = new SessionCheckpoint
				{
					plan = plan,
					cursor = 1,
					outcomes = new[]
					{
						new SessionStepOutcome
						{
							stepIndex = 0,
							exerciseId = step.exerciseId,
							attemptId = attemptId,
							isMainPractice = true
						}
					},
					activeSeconds = 7d,
					contentVersion = "outdated-content",
					attemptId = attemptId
				}
			};
		}

		private static string Visible(string markup) => Regex.Replace(markup, "<[^>]*>", string.Empty);

		[UnityTest]
		public IEnumerator UnsupportedSavedPlanOffersDiscardAndStartsFromSavedProgress()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var document = CreateUnavailableCheckpointDocument(curriculum);
			Directory.CreateDirectory(_directory);
			string path = Path.Combine(_directory, ProfileRepository.Slot + ".json");
			File.WriteAllText(path, JsonUtility.ToJson(document));
			string savedUnitId = document.lastUnit;
			var profile = document.ToProfile();
			var expectedPlan = BuildExpectedPlan(
				new SessionRequest
				{
					source = SessionPlanner.TodaySource,
					budget = 10,
					seed = profile.attempts,
					resumeUnitId = profile.lastUnit,
					maxRepairs = 2
				},
				curriculum,
				profile,
				DateTime.UtcNow
			);
			Assert.That(expectedPlan.steps, Is.Not.Empty);
			var fallbackUnit = curriculum.UnitFor(expectedPlan.steps[0].exerciseId);

			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && Shown("checkpointRecovery"));

			StringAssert.Contains($"встречалось: {document.items.Count}", CourseSummary());
			Assert.That(Root.Q<Button>("continueButton").enabledSelf, Is.False);
			Assert.That(Root.Q<Label>("checkpointRecoveryNote").text, Does.Contain("Прогресс сохранён"));
			Press("checkpointDiscard");
			yield return WaitFor(() => Shown("lessonScreen") && !Shown("checkpointRecovery"));

			var saved = JsonUtility.FromJson<ProfileDocument>(ReadSave(path));
			Assert.That(saved.CheckpointOrNull, Is.Null);
			Assert.That(saved.attempts, Is.EqualTo(document.attempts));
			Assert.That(saved.lastUnit, Is.EqualTo(savedUnitId));
			Assert.That(Root.Q<Label>("lessonTopic").text, Is.EqualTo(fallbackUnit.title));
			Assert.That(Root.Q<Label>("lessonStep").text, Does.StartWith("Шаг 1 из"));
		}

		[UnityTest]
		public IEnumerator BootExplanationAnswerHintPersistenceAndRestart()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var resumeUnit = curriculum.units.Single(x => x.id == "a2.agree-on-time");
			var preCompletedBuild = resumeUnit.exercises.Single(x => x.id == "a2.agree-on-time.assembly.availability");
			var initialProfile = LearningPolicy.Record(
				new Profile { lastUnit = resumeUnit.id },
				resumeUnit.id,
				preCompletedBuild,
				true,
				false,
				DateTime.UtcNow
			);
			Directory.CreateDirectory(_directory);
			File.WriteAllText(
				Path.Combine(_directory, ProfileRepository.Slot + ".json"),
				JsonUtility.ToJson(initialProfile)
			);
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text),
				"home after loading initial profile"
			);
			PreferTyping();

			Assert.That(Root.Q("topicRule").Q<Label>("ruleExplanation").text.Length, Is.GreaterThan(50));
			Press("continueButton");
			Assert.That(Shown("lessonIntro"), Is.True);
			Press("beginButton");
			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			var session = GetPrivateMember<LessonSession>(view, "Session");
			var firstExercise = resumeUnit.exercises.Single(x => x.id == "a2.agree-on-time.recognition.availability");
			Assert.That(session.Current.id, Is.EqualTo(firstExercise.id));
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(resumeUnit.title));
			Assert.That(Shown("choices"), Is.True);
			var wrong = Enumerable.Range(0, 4).Select(i => Root.Q<Button>("option" + i))
				.First(button => button.text != firstExercise.answers[0]);
			Press(wrong.name);
			yield return WaitFor(() => Shown("advanceButton"), "saved feedback after recognition answer");

			Assert.That(Root.Q("answerControls").enabledSelf, Is.False);
			Assert.That(Root.Q<Label>("explanation").text.Length, Is.GreaterThan(10));
			Assert.That(File.Exists(Path.Combine(_directory, "adult-english-v1.json")), Is.True);
			Press("advanceButton");
			Assert.That(session.Current.id, Is.EqualTo("a2.agree-on-time.recall.meeting"));
			Press("hintButton");
			Assert.That(Shown("reference"), Is.True);
			Assert.That(Root.Q<Label>("referenceTitle").text, Is.EqualTo("Подсказка · смысл"));
			Assert.That(Root.Q<Button>("hintButton").text, Is.EqualTo("Подсказка: первое слово"));
			Press("hintButton");
			Assert.That(Root.Q<Label>("referenceTitle").text, Is.EqualTo("Подсказка · первое слово"));
			Press("hintButton");
			Assert.That(Root.Q<Label>("referenceTitle").text, Is.EqualTo("Подсказка · банк слов"));
			Press("hintButton");
			Assert.That(Root.Q<Label>("referenceTitle").text, Is.EqualTo("Модель ответа"));
			StringAssert.Contains("Friday evening", Root.Q<Label>("referenceText").text);
			Assert.That(Root.Q<Label>("assistedStatus").text, Is.Not.Empty);
			Root.Q<TextField>("answerInput").value = "is";
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"), "saved feedback after typed recall");

			var saved = JsonUtility.FromJson<Profile>(ReadSave(Path.Combine(_directory, "adult-english-v1.json")));
			Assert.That(saved.attempts, Is.EqualTo(initialProfile.attempts + 2));
			Assert.That(saved.lastUnit, Is.EqualTo(resumeUnit.id));
			Assert.That(saved.items.Single(x => x.id == firstExercise.id).failed, Is.True);
			Assert.That(saved.items.Single(x => x.id == preCompletedBuild.id).successes, Is.EqualTo(1));
			var saveDocument = JsonUtility.FromJson<ProfileDocument>(
				ReadSave(Path.Combine(_directory, ProfileRepository.Slot + ".json"))
			);
			var checkpoint = saveDocument.checkpoint;
			Assert.That(checkpoint, Is.Not.Null);
			Assert.That(checkpoint.cursor, Is.LessThan(checkpoint.plan.steps.Length));
			var expectedStep = checkpoint.plan.steps[checkpoint.cursor];
			var expectedUnit = curriculum.units.Single(unit => unit.id == expectedStep.unitId);
			var expectedExercise = expectedUnit.exercises.Single(card => card.id == expectedStep.exerciseId);
			Assert.That(checkpoint.outcomes[checkpoint.cursor - 1].exerciseId,
				Is.EqualTo("a2.agree-on-time.recall.meeting"));
			var previousUnit = curriculum.UnitFor(checkpoint.outcomes[checkpoint.cursor - 1].exerciseId);
			bool expectIntro = previousUnit != expectedUnit && saved.items.All(item => item.id != expectedExercise.id);
			yield return DestroyOwners();

			SceneManager.LoadScene("Boot");
			string expectedAttempts = (initialProfile.attempts + 2).ToString();
			yield return WaitFor(
				() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text),
				"home screen after restart"
			);
			StringAssert.Contains($"встречалось: {expectedAttempts}", CourseSummary());

			Assert.That(UnityEngine.Object.FindObjectsByType<EnglishBootstrap>().Length, Is.EqualTo(1));
			Assert.That(Root.Q<Label>("headline").text, Is.EqualTo(expectedUnit.title));
			Assert.That(Root.Q<Label>("subtitle").text, Is.EqualTo(expectedUnit.goal));
			StringAssert.Contains(
				$"Шаг {checkpoint.cursor + 1} из {checkpoint.plan.steps.Length}",
				Root.Q<Label>("todayComposition").text
			);
			Press("continueButton");
			Assert.That(Shown("lessonIntro"), Is.EqualTo(expectIntro));
			Assert.That(Root.Q<Label>("lessonStep").text,
				Is.EqualTo($"Шаг {checkpoint.cursor + 1} из {checkpoint.plan.steps.Length}"));
			Assert.That(Root.Q<Label>("prompt").text, Is.EqualTo(expectedExercise.prompt));
			if (expectIntro)
			{
				var card = Root.Q("introRule");
				Assert.That(Visible(card.Q<Label>("ruleExplanation").text),
					Is.EqualTo(Visible(LessonTextMarkup.Explanation(expectedUnit.Explanation, default))));
				Assert.That(Visible(card.Q<Label>("ruleExamples").text),
					Is.EqualTo(Visible(LessonTextMarkup.Examples(expectedUnit.Examples, default, expectedUnit.focus))));
				Assert.That(Visible(card.Q<Label>("rulePattern").text),
					Is.EqualTo(Visible(LessonTextMarkup.Pattern(expectedUnit.pattern, default, expectedUnit.focus))));
				Assert.That(Visible(card.Q<Label>("ruleMistake").text),
					Is.EqualTo(Visible(LessonTextMarkup.Mixed(expectedUnit.mistake, default))));
			}
		}

		[UnityTest]
		public IEnumerator RestartAfterPlanCommitResumesNextStepWithoutCountingAgain()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var candidateUnit = curriculum.units.Single(unit => unit.id == "a2.ask-to-repeat");
			Assert.That(candidateUnit.status, Is.EqualTo(UnitStatus.Validated));
			var candidate = candidateUnit.exercises
				.Select((card, index) => new { Unit = candidateUnit, Card = card, Index = index })
				.FirstOrDefault(entry => entry.Card.lesson > 0 &&
					entry.Card.stage == LessonStage.Recall && entry.Card.options.Length == 0 &&
					!entry.Card.HasTokens && !entry.Card.HasPairs && !entry.Card.HasTranscript &&
					!entry.Card.IsOpenResponse &&
					candidateUnit.exercises.Any(sibling => sibling.id != entry.Card.id &&
						sibling.lesson == entry.Card.lesson &&
						Array.IndexOf(candidateUnit.exercises, sibling) > entry.Index));
			Assert.That(candidate, Is.Not.Null);

			var now = DateTime.UtcNow;
			var profile = new Profile { lastUnit = candidate.Unit.id };
			foreach (var card in candidate.Unit.exercises.Take(candidate.Index))
			{
				profile = LearningPolicy.Record(profile, candidate.Unit.id, card, true, false, now.AddDays(-2));
				profile.items.Single(item => item.id == card.id).dueTicks = now.AddDays(1).Ticks;
			}
			var request = new SessionRequest
			{
				source = SessionPlanner.TodaySource,
				budget = 10,
				seed = profile.attempts,
				resumeUnitId = candidate.Unit.id,
				maxRepairs = 2
			};
			var expectedPlan = BuildExpectedPlan(request, curriculum, profile, now);
			Assert.That(expectedPlan.steps[0].exerciseId, Is.EqualTo(candidate.Card.id));
			Assert.That(expectedPlan.steps.Length, Is.GreaterThan(1));
			Directory.CreateDirectory(_directory);
			File.WriteAllText(
				Path.Combine(_directory, ProfileRepository.Slot + ".json"),
				JsonUtility.ToJson(new ProfileDocument
				{
					version = profile.version,
					attempts = profile.attempts,
					lastUnit = profile.lastUnit,
					items = profile.items,
					recentReviews = profile.recentReviews
				})
			);

			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));
			PreferTyping();
			Press("continueButton");
			if (Shown("lessonIntro"))
				Press("beginButton");
			Root.Q<TextField>("answerInput").value = candidate.Card.answers[0];
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			int committedAttempts = profile.attempts + 1;
			string savePath = Path.Combine(_directory, ProfileRepository.Slot + ".json");
			var savedDocument = JsonUtility.FromJson<ProfileDocument>(ReadSave(savePath));
			Assert.That(savedDocument.attempts, Is.EqualTo(committedAttempts));
			Assert.That(savedDocument.checkpoint, Is.Not.Null);
			Assert.That(savedDocument.checkpoint.plan.contentVersion, Is.EqualTo(expectedPlan.contentVersion));
			Assert.That(savedDocument.checkpoint.contentVersion, Is.EqualTo(expectedPlan.contentVersion));
			yield return DestroyOwners();
			savedDocument = JsonUtility.FromJson<ProfileDocument>(ReadSave(savePath));
			Assert.That(savedDocument.checkpoint.plan.contentVersion, Is.EqualTo(expectedPlan.contentVersion));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var pausedCheckpoint = savedDocument.checkpoint;
			var pausedStep = pausedCheckpoint.plan.steps[pausedCheckpoint.cursor];
			var pausedUnit = curriculum.units.Single(unit => unit.id == pausedStep.unitId);
			Assert.That(Root.Q<Label>("headline").text, Is.EqualTo(pausedUnit.title));
			Assert.That(Root.Q<Label>("subtitle").text, Is.EqualTo(pausedUnit.goal));
			StringAssert.Contains(
				$"Шаг {pausedCheckpoint.cursor + 1} из {pausedCheckpoint.plan.steps.Length}",
				Root.Q<Label>("todayComposition").text
			);

			Press("continueButton");
			Assert.That(Root.Q<Label>("lessonStep").text, Is.EqualTo($"Шаг 2 из {expectedPlan.steps.Length}"));
			var nextStep = expectedPlan.steps[1];
			var nextExercise = curriculum.units.Single(unit => unit.id == nextStep.unitId).exercises
				.Single(card => card.id == nextStep.exerciseId);
			Assert.That(Root.Q<Label>("prompt").text, Is.EqualTo(nextExercise.prompt));
			Assert.That(JsonUtility.FromJson<ProfileDocument>(ReadSave(savePath)).attempts, Is.EqualTo(committedAttempts));
		}
	}
}