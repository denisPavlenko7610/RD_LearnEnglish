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
	public sealed class ProgressDashboardPlayModeTests : BootFlowTestBase
	{
		private static AttemptEvidence CreateProgressAttempt(
			string attemptId,
			string skillId,
			string contextId,
			DateTime utc,
			string channel = EvidenceChannel.Writing,
			string mode = ExerciseMode.TypedRecall
		) => new()
		{
			attemptId = attemptId,
			sessionId = "progress-test-session",
			variantId = "progress-test-" + attemptId,
			skillId = skillId,
			contextId = contextId,
			mode = mode,
			channel = channel,
			result = AttemptOutcome.Correct,
			utc = utc.ToString("O"),
			durationSeconds = 12
		};

		[UnityTest]
		public IEnumerator ProgressGroupsTopicsInOneScrollAreaAndOpensATopic()
		{
			var curriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var first = curriculum.units.First(unit => unit.level == "A0");
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));
			Press("progressButton");
			var list = Root.Q<ListView>("courseRoadmapListA0");
			yield return WaitFor(() => list.Query<Button>("roadmapUnitRow").ToList().Count == list.itemsSource.Count &&
				list.worldBound.height > 0);

			Assert.That(Root.Q<Foldout>("courseRoadmapGroupA0").value, Is.True);
			Assert.That(list.worldBound.height, Is.EqualTo(list.itemsSource.Count * list.fixedItemHeight).Within(1));
			var rows = list.Query<Button>("roadmapUnitRow").ToList();
			foreach (var row in rows)
				Assert.That(row.Q("roadmapUnitBar").parent.worldBound.yMax, Is.LessThanOrEqualTo(row.worldBound.yMax + 1));
			var skills = Root.Q<ListView>("progressSkillList");
			foreach (var card in skills.Query<VisualElement>(className: "progress-skill-card").ToList())
				Assert.That(card.Q("progressSkillTransfer").parent.worldBound.yMax,
					Is.LessThanOrEqualTo(card.worldBound.yMax + 1));

			var button = rows.Single(row => row.Q<Label>("roadmapUnitTitle").text == first.title);
			Press(button);

			Assert.That(Shown("progressScreen"), Is.False);
			Assert.That(Shown("homeScreen"), Is.True);
			Assert.That(Shown("practiceTopic"), Is.True);
		}

		[UnityTest]
		public IEnumerator ProgressSeparatesKnowledgeStatusDelayedRecallTransferAndRefresh()
		{
			var catalog = JsonUtility.FromJson<SkillCatalog>(
				Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource).text
			);
			var orderedSkills = catalog.skills
				.OrderBy(skill => skill.theme, StringComparer.Ordinal)
				.ThenBy(skill => Array.IndexOf(Curriculum.Levels, skill.level))
				.ThenBy(skill => skill.title, StringComparer.Ordinal)
				.ToArray();
			var appliedSkill = orderedSkills[0];
			var familiarSkill = orderedSkills[1];
			DateTime now = DateTime.UtcNow;
			var appliedProgress = ReviewPolicy.Apply(
				null,
				CreateProgressAttempt("progress-applied-first", appliedSkill.id, "progress.context.first", now.AddDays(-20))
			);
			appliedProgress = ReviewPolicy.Apply(
				appliedProgress,
				CreateProgressAttempt("progress-applied-second", appliedSkill.id, "progress.context.second", now.AddDays(-12))
			);
			var familiarProgress = ReviewPolicy.Apply(
				null,
				CreateProgressAttempt(
					"progress-choice",
					familiarSkill.id,
					"progress.context.choice",
					now,
					EvidenceChannel.Choice,
					ExerciseMode.Recognition
				)
			);
			var skillProfile = new SkillProfile();
			skillProfile.skills.Add(appliedProgress);
			skillProfile.skills.Add(familiarProgress);
			skillProfile.Validate();
			Directory.CreateDirectory(_directory);
			File.WriteAllText(
				Path.Combine(_directory, SkillProfileRepository.Slot + ".json"),
				JsonUtility.ToJson(skillProfile)
			);

			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));
			Press("progressButton");
			yield return WaitFor(() =>
			{
				var list = Root?.Q<ListView>("progressSkillList");
				return Shown("progressScreen") && list?.itemsSource != null && list.itemsSource.Count == catalog.skills.Length;
			});

			var progressList = Root.Q<ListView>("progressSkillList");
			Assert.That(progressList.itemTemplate, Is.Not.Null);
			Assert.That(Root.Q<Label>("progressSkillCount").text, Is.EqualTo(catalog.skills.Length.ToString()));
			yield return WaitFor(() => progressList.Query<VisualElement>(className: "progress-skill-card").ToList()
				.Any(row => row.Q<Label>("progressSkillTitle")?.text == appliedSkill.title));

			var appliedCard = progressList.Query<VisualElement>(className: "progress-skill-card").ToList()
				.Single(row => row.Q<Label>("progressSkillTitle").text == appliedSkill.title);
			Assert.That(appliedCard.Q<Label>("progressSkillStatus").text, Is.EqualTo("Применено в новом контексте"));
			Assert.That(appliedCard.Q<Label>("progressSkillChannels").text, Does.Contain("письмо: 2"));
			Assert.That(appliedCard.Q<Label>("progressSkillDelayed").text, Does.Contain("подтверждено"));
			Assert.That(appliedCard.Q<Label>("progressSkillTransfer").text, Does.Contain("2"));
			Assert.That(appliedCard.Q<Label>("progressSkillRefresh").ClassListContains("hidden"), Is.False);

			yield return WaitFor(() => progressList.Query<VisualElement>(className: "progress-skill-card").ToList()
				.Any(row => row.Q<Label>("progressSkillTitle")?.text == familiarSkill.title));
			var familiarCard = progressList.Query<VisualElement>(className: "progress-skill-card").ToList()
				.Single(row => row.Q<Label>("progressSkillTitle").text == familiarSkill.title);
			Assert.That(familiarCard.Q<Label>("progressSkillStatus").text, Is.EqualTo("Узнавание"));
			Assert.That(familiarCard.Q<Label>("progressSkillChannels").text, Does.Contain("выбор: 1"));
			Assert.That(
				string.Join(" ", familiarCard.Query<Label>().ToList().Select(label => label.text)),
				Does.Not.Contain("говорение")
			);
			Assert.That(Root.Q<Label>("progressAppliedCount").text, Is.EqualTo("1"));
			Assert.That(Root.Q<Label>("progressNeedsRefreshCount").text, Is.EqualTo("1"));

			Press("progressBackButton");
			Assert.That(Shown("homeScreen"), Is.True);
			Assert.That(Shown("progressScreen"), Is.False);
		}
	}
}