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
	public sealed class SessionPlanFlowPlayModeTests : BootFlowTestBase
	{
		private static SkillProfile CreateDueAppointmentConfirmationProfile(DateTime utcNow)
		{
			const string skillId = "chunk:confirm-appointment-time";
			var progress = ReviewPolicy.Apply(
				null,
				new AttemptEvidence
				{
					attemptId = "previous-confirmation-attempt",
					sessionId = "previous-confirmation-session",
					variantId = "a2.change-booking.14",
					skillId = skillId,
					contextId = "health.appointment-confirmation.friday",
					mode = ExerciseMode.TypedRecall,
					channel = EvidenceChannel.Writing,
					result = AttemptOutcome.Correct,
					utc = utcNow.AddDays(-4).ToString("O"),
					durationSeconds = 12
				}
			);
			progress.dueUtc = utcNow.AddMinutes(-1).ToString("O");
			var profile = new SkillProfile { skills = new System.Collections.Generic.List<SkillProgress> { progress } };
			profile.Validate();
			return profile;
		}

		[UnityTest]
		public IEnumerator TodayPlanUsesTheExistingExerciseViewsAndAdvancesToItsEnd()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var resumeUnit = curriculum.units.First(x => UnitStatus.IsEligibleForToday(x.status));
			var profile = new Profile();
			var request = new SessionRequest
			{
				source = SessionPlanner.TodaySource,
				budget = 10,
				seed = 0,
				resumeUnitId = resumeUnit.id,
				maxRepairs = 2
			};
			var expectedPlan = BuildExpectedPlan(request, curriculum, profile, DateTime.UtcNow, false);
			Assert.That(expectedPlan.steps.Length, Is.GreaterThan(1));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));
			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			SetPrivateMember(view, "MissionPresenter.MissionSessionFactory", null);

			Assert.That(Shown("reviewButton"), Is.False);
			Press("welcomeChoose");
			Press("level" + resumeUnit.level);
			SetPrivateMember(view, "SelectedUnitIndex", Array.IndexOf(curriculum.units, resumeUnit));
			InvokePrivate(view, "PracticePresenter.RenderTopic");
			Press("continueButton");
			Assert.That(Shown("lessonIntro"), Is.True);
			Press("beginButton");

			for (int index = 0; index < expectedPlan.steps.Length; index++)
			{
				var step = expectedPlan.steps[index];
				var exercise = curriculum.UnitFor(step.exerciseId).exercises.Single(x => x.id == step.exerciseId);
				Assert.That(Root.Q<Label>("lessonTopic").text, Is.EqualTo(curriculum.UnitFor(step.exerciseId).title));
				Assert.That(Root.Q<Label>("lessonStep").text, Is.EqualTo($"Шаг {index + 1} из {expectedPlan.steps.Length}"));
				Assert.That(Shown(exercise.HasPairs ? "pairs" : exercise.HasTokens ? "assembly" :
					exercise.options.Length > 0 ? "choices" : "answerInput"), Is.True);

				if (index == 0)
				{
					Press("hintButton");
					Assert.That(Root.Q<Label>("assistedStatus").text, Is.Not.Empty);
					Press("dismissButton");
				}

				Press("skipButton");
				Assert.That(Root.Q<Label>("saveStatus").text, Is.Not.Empty);
				yield return WaitFor(() => Shown("advanceButton"));
				Press("advanceButton");
				if (index + 1 < expectedPlan.steps.Length && Shown("lessonIntro"))
					Press("beginButton");
			}

			Assert.That(Shown("lessonDone"), Is.True);
			Assert.That(Root.Q<Label>("doneTitle").text, Is.EqualTo("План занятий завершён"));
			Assert.That(Shown("rateRow"), Is.False);
			Assert.That(Shown("coldRecallButton"), Is.False);
			Assert.That(Root.Q<Label>("doneNote").text, Does.Contain("не подтверждают владение темой"));
			Assert.That(Root.Q<Label>("donePractice"), Is.Not.Null);
			StringAssert.Contains($"В плане: {expectedPlan.steps.Length} шагов", Root.Q<Label>("donePractice").text);
			StringAssert.Contains(resumeUnit.title, Root.Q<Label>("donePractice").text);
			Assert.That(Shown("doneCanDoTitle"), Is.False);
			Assert.That(Root.Q<Label>("doneTip"), Is.Not.Null);
			Assert.That(Root.Q<Label>("doneTip").text, Is.Not.Empty);
			Assert.That(Shown("doneContinue"), Is.True);
			Assert.That(Root.Q<Button>("doneContinue").text, Is.EqualTo("Ещё 5 минут"));
			Assert.That(Root.Q<Button>("doneHome").text, Is.EqualTo("Завершить"));
			Assert.That(Root.focusController.focusedElement, Is.SameAs(Root.Q<Button>("doneHome")));
			string savePath = Path.Combine(_directory, "adult-english-v1.json");
			var savedState = JsonUtility.FromJson<ProfileDocument>(ReadSave(savePath));
			Assert.That(savedState.attempts, Is.EqualTo(profile.attempts));
			Assert.That(savedState.checkpoint, Is.Not.Null);
			Assert.That(savedState.checkpoint.cursor, Is.EqualTo(expectedPlan.steps.Length));
			var continuationRequest = new SessionRequest
			{
				source = SessionPlanner.TodaySource,
				budget = 5,
				seed = profile.attempts,
				resumeUnitId = resumeUnit.id,
				maxRepairs = 2
			};
			var continuationPlan = BuildExpectedPlan(continuationRequest, curriculum, profile, DateTime.UtcNow, false);
			continuationRequest.maxRepairs = Math.Min(
				continuationRequest.maxRepairs,
				Math.Max(0, 5 - continuationPlan.steps.Length)
			);
			continuationPlan = BuildExpectedPlan(continuationRequest, curriculum, profile, DateTime.UtcNow, false);
			Assert.That(continuationPlan.steps, Is.Not.Empty.And.Length.LessThanOrEqualTo(5));
			Assert.That(continuationPlan.maxRepairs, Is.LessThanOrEqualTo(5 - continuationPlan.steps.Length));
			Assert.That(continuationPlan.steps.Length, Is.LessThan(expectedPlan.steps.Length));
			Press("doneContinue");
			yield return WaitFor(() => Shown("lessonIntro"));
			var clearedCheckpoint = JsonUtility.FromJson<ProfileDocument>(ReadSave(savePath)).CheckpointOrNull;
			Assert.That(clearedCheckpoint, Is.Null);
			Assert.That(Root.Q<Label>("lessonStep").text, Is.EqualTo($"Шаг 1 из {continuationPlan.steps.Length}"));
			Press("homeButton");
			Assert.That(Shown("homeScreen"), Is.True);
		}

		[UnityTest]
		public IEnumerator ReviewOnlyButtonRunsDuePlanWithoutChangingSavedCourseRoute()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var skillMapping = JsonUtility.FromJson<LegacyProfileMappingManifest>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillMappingResource).text
			);
			var mappedExerciseIds = skillMapping.exerciseSkills.Select(mapping => mapping.exerciseId).ToArray();
			var dueExercises = curriculum.units
				.Where(unit => UnitStatus.IsEligibleForToday(unit.status) && unit.exercises is { Length: > 0 })
				.Select(unit => new
				{
					Unit = unit,
					Exercise = unit.exercises.FirstOrDefault(exercise => exercise != null &&
						!mappedExerciseIds.Contains(exercise.id, StringComparer.Ordinal))
				})
				.Where(entry => entry.Exercise != null)
				.Take(2)
				.ToArray();
			var profile = new Profile();
			foreach (var entry in dueExercises)
			{
				profile = LearningPolicy.Record(
					profile,
					entry.Unit.id,
					entry.Exercise,
					true,
					false,
					DateTime.UtcNow.AddDays(-3),
					false);
				profile.items.Single(x => x.id == entry.Exercise.id).dueTicks = DateTime.UtcNow.AddDays(-1).Ticks;
			}
			string resumeUnitId = profile.lastUnit;
			var request = new SessionRequest
			{
				source = SessionPlanner.ReviewOnlySource,
				budget = 10,
				seed = profile.attempts,
				resumeUnitId = resumeUnitId,
				maxRepairs = 0
			};
			var expectedPlan = BuildExpectedPlan(request, curriculum, profile, DateTime.UtcNow, includeMission: false);
			Assert.That(expectedPlan.steps, Has.Length.EqualTo(2));
			Assert.That(expectedPlan.resumeUnitId, Is.EqualTo(resumeUnitId));
			Directory.CreateDirectory(_directory);
			string profilePath = Path.Combine(_directory, "adult-english-v1.json");
			File.WriteAllText(profilePath, JsonUtility.ToJson(profile));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Assert.That(Shown("reviewButton"), Is.True);
			Press("reviewButton");
			Assert.That(Shown("lessonIntro"), Is.True);
			Press("beginButton");
			for (int index = 0; index < expectedPlan.steps.Length; index++)
			{
				Assert.That(Root.Q<Label>("lessonStep").text, Is.EqualTo($"Шаг {index + 1} из {expectedPlan.steps.Length}"));
				Press("skipButton");
				yield return WaitFor(() => Shown("advanceButton"));
				Press("advanceButton");
			}

			var session = GetPrivateMember<LessonSession>(UnityEngine.Object.FindAnyObjectByType<EverydayView>(), "Session");
			bool hasMission = session.LastCheckpoint?.plan?.mission != null;
			Assert.That(Shown("missionPanel"), Is.EqualTo(hasMission));
			if (hasMission)
			{
				Assert.That(Root.Q<Label>("missionGoal").text, Is.Not.Empty);
			}
			else
			{
				Assert.That(Shown("lessonDone"), Is.True);
				Assert.That(Root.Q<Label>("doneTitle").text, Is.EqualTo("План занятий завершён"));
			}

			var saved = JsonUtility.FromJson<Profile>(ReadSave(profilePath));
			Assert.That(saved.attempts, Is.EqualTo(profile.attempts));
			Assert.That(saved.lastUnit, Is.EqualTo(resumeUnitId));
			if (Shown("lessonDone"))
			{
				Press("doneHome");
				yield return WaitFor(() => Shown("homeScreen"));
			}
		}
	}
}