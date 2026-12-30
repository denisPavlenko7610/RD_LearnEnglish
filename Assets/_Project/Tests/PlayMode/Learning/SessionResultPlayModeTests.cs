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
	public sealed class SessionResultPlayModeTests : BootFlowTestBase
	{
		[UnityTest]
		public IEnumerator PlanResultShowsCanDoConfirmedByIndependentTypedRecall()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var candidateUnit = curriculum.units.Single(unit => unit.id == "a2.ask-to-repeat");
			Assert.That(candidateUnit.status, Is.EqualTo(UnitStatus.Validated));
			var candidate = candidateUnit.exercises
				.Where(card => card.lesson > 0 && card.stage == LessonStage.Recall && card.options.Length == 0 &&
					!card.HasTokens && !card.HasPairs && !card.HasTranscript && !card.IsOpenResponse &&
					candidateUnit.exercises.Any(sibling => sibling.id != card.id && sibling.lesson == card.lesson &&
						Array.IndexOf(candidateUnit.exercises, sibling) > Array.IndexOf(candidateUnit.exercises, card)))
				.Select(card => new { Unit = candidateUnit, Card = card })
				.FirstOrDefault();
			Assert.That(candidate, Is.Not.Null);
			int targetIndex = Array.IndexOf(candidate.Unit.exercises, candidate.Card);
			var now = DateTime.UtcNow;
			var profile = new Profile();
			foreach (var card in candidate.Unit.exercises.Where(card => card.id != candidate.Card.id &&
				(Array.IndexOf(candidate.Unit.exercises, card) < targetIndex || card.lesson == candidate.Card.lesson)))
			{
				profile = LearningPolicy.Record(profile, candidate.Unit.id, card, true, false, now);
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
			Directory.CreateDirectory(_directory);
			string path = Path.Combine(_directory, "adult-english-v1.json");
			File.WriteAllText(path, JsonUtility.ToJson(profile));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(
				() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text),
				"home loads for can-do plan result"
			);
			PreferTyping();

			Press("continueButton");
			Assert.That(Shown("lessonIntro"), Is.True);
			Press("beginButton");
			Assert.That(Shown("answerInput"), Is.True);
			Root.Q<TextField>("answerInput").value = candidate.Card.answers[0];
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"), "first plan answer feedback");
			Press("advanceButton");
			Assert.That(Shown("lessonDone"), Is.False);
			Assert.That(Shown("lessonNote"), Is.True);
			StringAssert.Contains(candidate.Unit.canDo[candidate.Card.lesson - 1], Root.Q<Label>("lessonNote").text);
			Assert.That(Shown("lessonIntro") || Shown("exerciseBody"), Is.True);
			if (Shown("lessonIntro"))
				Press("beginButton");

			for (int index = 1; index < expectedPlan.steps.Length; index++)
			{
				Press("skipButton");
				yield return WaitFor(() => Shown("advanceButton"), "continuation plan skip feedback");
				Press("advanceButton");
				if (index + 1 < expectedPlan.steps.Length && Shown("lessonIntro"))
					Press("beginButton");
			}

			Assert.That(Shown("missionPanel"), Is.True);
			Assert.That(expectedPlan.mission, Is.Not.Null);
			var missionContent = JsonUtility.FromJson<MissionContentCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.MissionContentResource).text
			);
			var mission = missionContent.entries.Single(entry => entry.mission.id == expectedPlan.mission.missionId).mission;
			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			var missionSession = GetPrivateMember<MissionSession>(view, "MissionPresenter.MissionSession");
			for (int turn = 0; missionSession.State != MissionSessionState.Completed && turn < mission.nodes.Length; turn++)
			{
				var currentNode = mission.nodes.Single(node => node.id == missionSession.CurrentNodeId);
				Assert.That(currentNode.transitions, Is.Not.Null.And.Not.Empty);
				var transition = currentNode.transitions[0];
				Root.Q<TextField>("missionAnswer").value = transition.responseAlternatives[0];
				Press("missionSubmit");
				yield return WaitFor(
					() => !missionSession.HasPendingSave &&
						missionSession.State != MissionSessionState.Persisting &&
						(missionSession.State != MissionSessionState.Running || missionSession.CurrentNodeId != currentNode.id),
					$"mission advances from {currentNode.id}"
				);
			}
			Assert.That(missionSession.State, Is.EqualTo(MissionSessionState.Completed));
			yield return WaitFor(
				() => Root.Q<Label>("missionResultTitle").text == "Диалог завершён",
				"mission completion result"
			);
			Assert.That(Shown("missionPlanCanDo"), Is.True);
			StringAssert.Contains(candidate.Unit.canDo[candidate.Card.lesson - 1], Root.Q<Label>("missionPlanCanDo").text);
			StringAssert.Contains("не диалогом", Root.Q<Label>("missionPlanCanDoTitle").text);
			Press("missionFinish");
			yield return WaitFor(() => Shown("homeScreen"), "return to home after mission");
			SetPrivateMember(view, "MissionPresenter.MissionSessionFactory", null);
			var continuationProfile = JsonUtility.FromJson<Profile>(ReadSave(path));
			var continuationRequest = new SessionRequest
			{
				source = SessionPlanner.TodaySource,
				budget = 10,
				seed = continuationProfile.attempts,
				resumeUnitId = candidate.Unit.id,
				maxRepairs = 2
			};
			var continuationPlan = BuildExpectedPlan(continuationRequest, curriculum, continuationProfile, DateTime.UtcNow, false);
			Assert.That(continuationPlan.steps, Is.Not.Empty);
			Press("continueButton");
			Assert.That(Shown("lessonIntro"), Is.True);
			Assert.That(Root.Q<Label>("lessonStep").text, Is.EqualTo($"Шаг 1 из {continuationPlan.steps.Length}"));
			Press("beginButton");
			for (int index = 0; index < continuationPlan.steps.Length; index++)
			{
				Press("skipButton");
				yield return WaitFor(() => Shown("advanceButton"), "final plan skip feedback");
				Press("advanceButton");
				if (index + 1 < continuationPlan.steps.Length && Shown("lessonIntro"))
					Press("beginButton");
			}

			Assert.That(Shown("lessonDone"), Is.True);
			Assert.That(Shown("doneCanDoTitle"), Is.False);
		}

		[UnityTest]
		public IEnumerator IncorrectFinalAttemptCompletesLessonWithoutClaimingCanDo()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			const string exerciseId = "a0.hello.20";
			var unit = curriculum.UnitFor(exerciseId);
			var exercise = unit.exercises.Single(card => card.id == exerciseId);
			var profile = new Profile();
			var now = DateTime.UtcNow;
			foreach (var card in unit.exercises.Where(card => card.id != exerciseId))
				profile = LearningPolicy.Record(profile, unit.id, card, true, false, now);

			Directory.CreateDirectory(_directory);
			string path = Path.Combine(_directory, "adult-english-v1.json");
			File.WriteAllText(path, JsonUtility.ToJson(profile));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			SetPrivateMember(view, "SelectedUnitIndex", Array.IndexOf(curriculum.units, unit));
			InvokePrivate(view, "PracticePresenter.RenderTopic");
			Press("startButton");
			if (Shown("lessonIntro"))
				Press("beginButton");
			Assert.That(Shown("choices"), Is.True);
			var wrong = Enumerable.Range(0, 4)
				.Select(index => Root.Q<Button>("option" + index))
				.First(option => !AnswerMatcher.Matches(option.text, exercise.answers));
			Press(wrong.name);
			yield return WaitFor(() => Shown("advanceButton"));

			var saved = JsonUtility.FromJson<Profile>(ReadSave(path)).items.Single(item => item.id == exerciseId);
			Assert.That(saved.failed, Is.True);
			Press("advanceButton");
			Assert.That(Shown("lessonDone"), Is.True);
			Assert.That(Root.Q<Label>("doneTitle").text, Does.Contain("завершён"));
			Assert.That(Shown("doneCanDoTitle"), Is.True);
			Assert.That(Root.Q<Label>("doneCanDoTitle").text, Is.EqualTo("Цель пока не подтверждена"));
			Assert.That(Shown("doneCanDo"), Is.False);
			Assert.That(Root.Q<Label>("doneCanDoNote").text, Does.Contain("Практика завершена"));
		}

		[UnityTest]
		public IEnumerator ResultAddsOnlySelectedNewWordToPersonalVocabularyWithoutLearningEvidence()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var unit = curriculum.units.Single(candidate => candidate.id == "a1.everyday-words");
			var firstLesson = unit.exercises.Where(exercise => exercise.lesson == 1).ToArray();
			var firstWord = firstLesson.First(exercise => !string.IsNullOrWhiteSpace(exercise.vocabularyTerm));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text),
				"home loads for a new-word result");

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			SetPrivateMember(view, "SelectedUnitIndex", Array.IndexOf(curriculum.units, unit));
			InvokePrivate(view, "PracticePresenter.RenderTopic");
			Press("startButton");
			if (Shown("lessonIntro"))
				Press("beginButton");

			for (int index = 0; index < firstLesson.Length - 1; index++)
			{
				Press("skipButton");
				yield return WaitFor(() => Shown("advanceButton"), "manual lesson skip feedback");
				Press("advanceButton");
				if (Shown("lessonIntro"))
					Press("beginButton");
			}

			Assert.That(Shown("choices"), Is.True);
			Press("option0");
			yield return WaitFor(() => Shown("advanceButton"), "last card answer feedback");
			Press("advanceButton");

			Assert.That(Shown("lessonDone"), Is.True);
			Assert.That(Shown("doneWords"), Is.True);
			var wordToggle = Root.Q<Toggle>("doneWord0");
			StringAssert.Contains(firstWord.vocabularyTerm, wordToggle.text);
			StringAssert.Contains(firstWord.vocabularyMeaning, wordToggle.text);
			wordToggle.value = true;
			Press("doneWordsAdd");
			yield return WaitFor(() => Root.Q<Label>("doneWordsStatus").text.Contains("Добавлено записей"),
				"selected result word save");

			var personalVocabulary = GetPrivateMember<PersonalVocabularySession>(view,
				"PersonalVocabularyPresenter.PersonalVocabularySession");
			var savedEntries = personalVocabulary.Entries;
			Assert.That(savedEntries, Has.Length.EqualTo(1));
			Assert.That(savedEntries[0].term, Is.EqualTo(firstWord.vocabularyTerm));
			Assert.That(savedEntries[0].meaning, Is.EqualTo(firstWord.vocabularyMeaning));
			Assert.That(GetPrivateMember<LessonSession>(view, "Session").Profile.items.Select(item => item.id),
				Is.EqualTo(new[] { firstLesson.Last().id }));
			Assert.That(Shown("lessonDone"), Is.True);
		}
	}
}