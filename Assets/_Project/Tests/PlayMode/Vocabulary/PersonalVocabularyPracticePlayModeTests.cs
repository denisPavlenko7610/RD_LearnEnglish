using System;
using System.Collections;
using System.Globalization;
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
	public sealed class PersonalVocabularyPracticePlayModeTests : BootFlowTestBase
	{
		[UnityTest]
		public IEnumerator PersonalVocabularyPracticeUsesTheSharedRecallFlowAndReturnsToTheList()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(
				() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text),
				"Personal vocabulary practice boot"
			);

			Press("personalVocabularyButton");
			Press("personalVocabularyAdd");
			Root.Q<TextField>("personalEntryTerm").value = "issue";
			Root.Q<TextField>("personalEntryMeaning").value = "a problem";
			Root.Q<TextField>("personalEntryExample").value = "There is an issue with the schedule.";
			Press("personalEntrySave");
			yield return WaitFor(() => Shown("personalVocabularyRow0"), "Personal vocabulary practice entry save");

			var practice = Root.Q("personalVocabularyRow0").Q<Button>(className: "personal-vocabulary-practice");
			Assert.That(practice.text, Is.EqualTo("Повторить"));
			Press(practice);
			yield return WaitFor(() => Shown("lessonScreen") && Shown("lessonIntro"), "Personal vocabulary practice intro");
			Assert.That(Root.Q("introRule").Q<Label>("ruleExplanation").text, Does.Contain("Вспомните слово"));
			Press("beginButton");
			Assert.That(Root.Q<Label>("prompt").text, Is.EqualTo("a problem"));
			Root.Q<TextField>("answerInput").value = "issue";
			Press("checkButton");
			yield return WaitFor(
				() => Shown("feedback") && Shown("advanceButton"),
				"Personal vocabulary first recall feedback"
			);
			Press("advanceButton");
			yield return WaitFor(
				() => Root.Q<Label>("prompt").text == "issue" && !Shown("feedback"),
				"Personal vocabulary second recall prompt"
			);
			Root.Q<TextField>("answerInput").value = "a problem";
			Press("checkButton");
			yield return WaitFor(
				() => Shown("feedback") && Shown("advanceButton"),
				"Personal vocabulary final recall feedback"
			);
			Press("advanceButton");
			yield return WaitFor(() => Shown("lessonDone"), "Personal vocabulary practice completion");
			Assert.That(Shown("doneCanDoTitle"), Is.False);

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			var session = GetPrivateMember<LessonSession>(view, "Session");
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Completed));
			Assert.That(session.HasPendingSave, Is.False);
			Assert.That(GetPrivateMember<bool>(view, "Busy"), Is.False);
			Assert.That(GetPrivateMember<bool>(view, "PersonalVocabularyPresenter.ReturnToPersonalVocabulary"), Is.True);
			Press("doneHome");
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Ready), "The done-home handler did not exit the session.");
			yield return null;
			Assert.That(Shown("personalVocabularyScreen"), Is.True, "The done-home handler did not open the personal vocabulary screen.");
			Assert.That(Shown("lessonScreen"), Is.False);
			Assert.That(Shown("personalVocabularyRow0"), Is.True, "Personal vocabulary entry was not restored in the list.");
		}

		[UnityTest]
		public IEnumerator PersonalVocabularyAddsFromCatalogAndExerciseAndSurvivesRestart()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Press("vocabularyButton");
			Root.Q<TextField>("vocabularySearch").value = "phase out";
			Assert.That(Root.Q("vocabularyRow0").Q<Label>(className: "vocabulary-term").text, Does.StartWith("phase out"));
			Press(Root.Q("vocabularyRow0").Q<Button>(className: "vocabulary-save"));
			Assert.That(Shown("personalEntryForm"), Is.True);
			Assert.That(Root.Q<TextField>("personalEntryTerm").value, Is.EqualTo("phase out"));
			Press("personalEntrySave");
			yield return WaitFor(() => Shown("vocabularyScreen"));

			PressVocabularyExercise();
			if (Shown("lessonIntro"))
				Press("beginButton");
			Assert.That(Shown("addExerciseToPersonalVocabulary"), Is.True);
			Press("addExerciseToPersonalVocabulary");
			Assert.That(Shown("personalEntryForm"), Is.True);
			Assert.That(Root.Q<TextField>("personalEntryTerm").value, Is.EqualTo("phase out"));
			Root.Q<TextField>("personalEntryMeaning").value = "to stop using something gradually";
			Press("personalEntrySave");
			yield return WaitFor(() => Shown("lessonScreen") && Shown("addExerciseToPersonalVocabulary"));

			string path = Path.Combine(_directory, PersonalVocabularyRepository.Slot + ".json");
			Assert.That(JsonUtility.FromJson<PersonalVocabulary>(ReadSave(path)).entries, Has.Count.EqualTo(2));
			Press("homeButton");
			Assert.That(Shown("vocabularyScreen"), Is.True);
			Press("vocabularyBack");
			yield return DestroyOwners();

			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));
			Press("personalVocabularyButton");
			Root.Q<TextField>("personalVocabularySearch").value = "phase out";
			Assert.That(Shown("personalVocabularyRow0"), Is.True);
			Assert.That(Shown("personalVocabularyRow1"), Is.True);
			string[] details = Enumerable.Range(0, 2)
				.Select(index => Root.Q("personalVocabularyRow" + index)
					.Q<Label>(className: "personal-vocabulary-detail").text)
				.ToArray();
			Assert.That(details.Any(detail => detail.Contains("to stop using something gradually")), Is.True);
		}

		[UnityTest]
		public IEnumerator EditingAWordRemovesOnlyItsCardFromThePausedPlan()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var unit = curriculum.units.Single(x => x.id == "a1.introductions");
			var entry = new PersonalEntry
			{
				id = "personal-issue",
				term = "issue",
				meaning = "a problem",
				createdUtc = "2026-11-18T12:00:00.0000000Z"
			};
			curriculum.SetPersonalVocabularyEntries(new[] { entry });
			var vocabulary = new PersonalVocabulary();
			vocabulary.entries.Add(entry);
			const string attemptId = "paused-attempt";
			var checkpoint = new SessionCheckpoint
			{
				plan = new SessionPlan
				{
					id = "plan.paused-personal",
					source = SessionPlanner.TodaySource,
					resumeUnitId = unit.id,
					budget = 10,
					steps = new[]
					{
						new SessionStep { unitId = unit.id, exerciseId = unit.exercises[0].id },
						new SessionStep
						{
							unitId = PersonalVocabularyCurriculumBuilder.UnitId(entry.id),
							exerciseId = PersonalVocabularyCurriculumBuilder.ExerciseId(entry.id, true),
							source = SessionPlanner.PersonalVocabularySource,
							personalEntryId = entry.id,
							personalEntryVersion = curriculum.PersonalEntryVersion(entry.id)
						},
						new SessionStep { unitId = unit.id, exerciseId = unit.exercises[1].id }
					},
					plannedUtc = DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture),
					contentVersion = SessionPlanner.ContentVersion
				},
				cursor = 1,
				outcomes = new[]
				{
					new SessionStepOutcome
					{
						exerciseId = unit.exercises[0].id,
						attemptId = attemptId,
						isMainPractice = true
					}
				},
				activeSeconds = 7d,
				contentVersion = SessionPlanner.ContentVersion,
				attemptId = attemptId
			};
			checkpoint.Validate(curriculum);
			var profile = LearningPolicy.Record(new Profile(), unit.id, unit.exercises[0], true, false, DateTime.UtcNow);
			Directory.CreateDirectory(_directory);
			File.WriteAllText(Path.Combine(_directory, PersonalVocabularyRepository.Slot + ".json"),
				JsonUtility.ToJson(vocabulary));
			File.WriteAllText(Path.Combine(_directory, ProfileRepository.Slot + ".json"), JsonUtility.ToJson(new ProfileDocument
			{
				version = profile.version,
				attempts = profile.attempts,
				lastUnit = profile.lastUnit,
				items = profile.items,
				recentReviews = profile.recentReviews,
				checkpoint = checkpoint
			}));

			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));
			Assert.That(Shown("checkpointRecovery"), Is.False);
			Press("personalVocabularyButton");
			Press(Root.Q("personalVocabularyRow0").Q<Button>(className: "personal-vocabulary-edit"));
			Root.Q<TextField>("personalEntryMeaning").value = "a concern";
			Press("personalEntrySave");
			yield return WaitFor(() => !Shown("personalEntryForm"), "Personal vocabulary edit");
			Assert.That(Root.Q<Label>("personalVocabularyStatus").text, Does.Contain("убраны из отложенного занятия"));
			Press("personalVocabularyBack");
			Assert.That(Shown("checkpointRecovery"), Is.False);
			Press("continueButton");
			Assert.That(Root.Q<Label>("lessonStep").text, Is.EqualTo("Шаг 2 из 2"));
			AssertResumedGapCard(unit.exercises[1]);
			yield return DestroyOwners();

			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));
			Assert.That(Shown("checkpointRecovery"), Is.False);
			Press("continueButton");
			Assert.That(Root.Q<Label>("lessonStep").text, Is.EqualTo("Шаг 2 из 2"));
			AssertResumedGapCard(unit.exercises[1]);
		}

		private void AssertResumedGapCard(Exercise exercise)
		{
			Assert.That(Root.Q<Label>("prompt").text, Is.EqualTo("Подставьте подходящий блок вместо пропуска"));
			Press("switchInput");
			Assert.That(Shown("answerInput"), Is.True);
			Assert.That(Root.Q<Label>("prompt").text, Is.EqualTo(exercise.prompt));
		}
	}
}