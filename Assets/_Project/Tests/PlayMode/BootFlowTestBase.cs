using System;
using System.Collections;
using System.IO;
using System.Threading;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace LearnEnglish.PlayTests
{
public class BootFlowTestBase
{
	protected const BindingFlags PrivateMemberFlags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
	protected string _directory;
	protected bool _removeBootLoadingOnNextBoot;
	protected Label _removedBootLoading;
	protected VisualElement _removedBootLoadingParent;
	protected VisualElement Root => UnityEngine.Object.FindAnyObjectByType<EverydayView>()
		?.GetComponent<UIDocument>().rootVisualElement;
	protected VisualElement BootRoot => UnityEngine.Object.FindAnyObjectByType<EnglishBootstrap>()
		?.GetComponent<UIDocument>().rootVisualElement;

	[SetUp]
	public void SetUp()
	{
		Assert.That(
			UnityEngine.Object.FindAnyObjectByType<EnglishBootstrap>(),
			Is.Null,
			"Disable Play-from-Boot for test execution; refusing to touch an existing profile."
		);
		_directory = Path.GetFullPath(Path.Combine("TestResults", "play-saves", Guid.NewGuid().ToString("N")));
		SceneManager.sceneLoaded += IsolateSave;
	}

	private void IsolateSave(Scene scene, LoadSceneMode mode)
	{
		if (scene.name != "Boot")
			return;

		var boots = UnityEngine.Object.FindObjectsByType<EnglishBootstrap>();
		Assert.That(boots, Is.Not.Empty);
		string saveOverride = JsonUtility.ToJson(new SaveOverride { _saveDirectoryOverride = _directory });
		foreach (var boot in boots)
		{
			JsonUtility.FromJsonOverwrite(saveOverride, boot);
			Assert.That(
				typeof(EnglishBootstrap).GetField("_saveDirectoryOverride", BindingFlags.Instance | BindingFlags.NonPublic)
					.GetValue(boot),
				Is.EqualTo(_directory)
			);
			if (_removeBootLoadingOnNextBoot)
			{
				_removedBootLoading = boot.GetComponent<UIDocument>().rootVisualElement.Q<Label>("bootLoading");
				_removedBootLoadingParent = _removedBootLoading.parent;
				_removedBootLoading.RemoveFromHierarchy();
				_removeBootLoadingOnNextBoot = false;
			}
		}
	}

	[UnityTearDown]
	public IEnumerator TearDown()
	{
		SceneManager.sceneLoaded -= IsolateSave;
		yield return DestroyOwners();
	}

	protected static string ReadSave(string path)
	{
		for (int attempt = 0; ; attempt++)
		{
			try
			{
				return File.ReadAllText(path);
			}
			catch (IOException) when (attempt < 50)
			{
				Thread.Sleep(20);
			}
		}
	}

	protected static IEnumerator WaitFor(Func<bool> condition, string operation = "Boot/UI operation")
	{
		float deadline = Time.realtimeSinceStartup + 25;
		while (!condition())
		{
			Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline), operation + " timed out.");
			yield return null;
		}
	}

	protected static IEnumerator DestroyOwners()
	{
		foreach (var view in UnityEngine.Object.FindObjectsByType<EverydayView>())
			UnityEngine.Object.Destroy(view.gameObject);
		yield return null;

		foreach (var boot in UnityEngine.Object.FindObjectsByType<EnglishBootstrap>())
			UnityEngine.Object.Destroy(boot.gameObject);
		yield return null;
	}

	protected bool Shown(string name) => Root?.Q(name) != null && !Root.Q(name).ClassListContains("hidden");

	protected void Press(string name)
	{
		var button = Root.Q<Button>(name);
		Assert.That(button, Is.Not.Null);
		Assert.That(button.enabledInHierarchy, Is.True);
		using var submit = NavigationSubmitEvent.GetPooled();
		submit.target = button;
		button.SendEvent(submit);
	}

	protected static void Press(Button button)
	{
		Assert.That(button, Is.Not.Null);
		Assert.That(button.enabledInHierarchy, Is.True);
		using var submit = NavigationSubmitEvent.GetPooled();
		submit.target = button;
		button.SendEvent(submit);
	}

	protected static void PreferTyping() =>
		GetPrivateMember<LessonSession>(UnityEngine.Object.FindAnyObjectByType<EverydayView>(), "Session").PrefersTyping = true;

	protected string CourseSummary()
	{
		Press("progressButton");
		string summary = Root.Q<Label>("courseProgressSummary").text;
		Press("progressBackButton");
		return summary;
	}

	protected IEnumerator FillSeasonShelf()
	{
		var catalog = GetPrivateMember<LearnEnglish.Core.AdventureCatalog>(
			UnityEngine.Object.FindAnyObjectByType<EverydayView>(), "AdventurePresenter.Session._catalog");
		while (catalog.seasons.Length < LearnEnglish.Core.AdventureCatalog.MaximumSeasons)
		{
			var copy = JsonUtility.FromJson<LearnEnglish.Core.AdventureSeason>(JsonUtility.ToJson(catalog.seasons[0]));
			copy.id = "adventure.copy-" + catalog.seasons.Length;
			copy.title = "Season " + catalog.seasons.Length;
			copy.cover = "sunrise";
			copy.lead = "Jun";
			catalog.seasons = catalog.seasons.Append(copy).ToArray();
		}

		Press("mainNavProgress");
		yield return WaitFor(() => Shown("progressScreen"));
		Press("mainNavPractice");
		yield return WaitFor(() => Shown("season9") && Root.Q("season9").worldBound.height > 0);
	}

	protected void PressVocabularyExercise()
	{
		Press(Root.Q("vocabularyRow0").Q<Button>(className: "vocabulary-entry"));
		var button = Root.Q("vocabularyRow0").Q<Button>(className: "vocabulary-practice");
		Assert.That(button.ClassListContains("hidden"), Is.False);
		using var submit = NavigationSubmitEvent.GetPooled();
		submit.target = button;
		button.SendEvent(submit);
	}

	protected void AssertTodayOverviewVisible()
	{
		Assert.That(Shown("todayOverview"), Is.True);
		Assert.That(Root.Q<Button>("todayDetailsButton"), Is.Null);
	}

	protected void OpenTodayDetails() => AssertTodayOverviewVisible();

	protected SessionPlan BuildExpectedPlan(
		SessionRequest request,
		Curriculum curriculum,
		Profile profile,
		DateTime utcNow,
		bool includeMission = true
	)
	{
		if (request.source == SessionPlanner.TodaySource && string.IsNullOrEmpty(request.focus))
			request.focus = StudyFocus.General;

		var skillCatalog = JsonUtility.FromJson<SkillCatalog>(
			Resources.Load<TextAsset>(EnglishBootstrap.SkillCatalogResource).text
		);
		var missionContent = JsonUtility.FromJson<MissionContentCatalog>(
			Resources.Load<TextAsset>(EnglishBootstrap.MissionContentResource).text
		);
		missionContent.Validate(skillCatalog);
		var mapping = JsonUtility.FromJson<LegacyProfileMappingManifest>(
			Resources.Load<TextAsset>(EnglishBootstrap.SkillMappingResource).text
		);
		var lessons = LegacyCurriculumAdapter.Adapt(curriculum);
		var indexedLessons = lessons
			.Concat(missionContent.transferLessons)
			.ToArray();
		var index = SkillCatalogIndex.Build(skillCatalog, indexedLessons, mapping.exerciseSkills);
		string skillPath = Path.Combine(_directory, SkillProfileRepository.Slot + ".json");
		var skillProfile = File.Exists(skillPath)
			? JsonUtility.FromJson<SkillProfile>(ReadSave(skillPath))
			: new SkillProfile();
		var plan = SkillTodayPlanBuilder.Build(request, curriculum, profile, skillProfile, index, lessons, utcNow);
		if (includeMission && (request.source == SessionPlanner.TodaySource ||
			(request.source == SessionPlanner.ReviewOnlySource && plan.steps.Any(step => step.isDueReview || step.isRepair)))
		)
		{
			int firstEntry = Math.Abs(plan.seed % missionContent.entries.Length);
			for (int offset = 0; offset < missionContent.entries.Length; offset++)
			{
				var entry = missionContent.entries[(firstEntry + offset) % missionContent.entries.Length];
				string missionLevel = index.FindLesson(index.FindVariant(entry.transferVariantId).lessonId).level;
				if (!missionContent.IsEligibleForToday(entry) ||
					!MissionLevelPolicy.Suits(plan, missionLevel, curriculum))
					continue;

				if (MissionSessionPlanBuilder.TryAttach(
					plan,
					entry.mission,
					skillCatalog,
					index,
					entry.transferVariantId,
					out var attached
				) && (request.source != SessionPlanner.ReviewOnlySource || attached.steps.Length > 0))
				{
					plan = attached;
					break;
				}
			}
		}

		return plan;
	}

	protected void StartToday(EverydayView view)
	{
		var start = view.GetType().GetMethod(
			"StartTopic",
			BindingFlags.Instance | BindingFlags.NonPublic,
			null,
			new[] { typeof(string), typeof(int), typeof(int), typeof(bool) },
			null
		);
		Assert.That(start, Is.Not.Null);
		start.Invoke(view, new object[] { SessionPlanner.TodaySource, 2, 0, true });
	}

	protected void WriteRouteProfile(string unitId)
	{
		Directory.CreateDirectory(_directory);
		File.WriteAllText(
			Path.Combine(_directory, ProfileRepository.Slot + ".json"),
			JsonUtility.ToJson(new Profile { lastUnit = unitId })
		);
	}

	protected IEnumerator AdvanceToMission()
	{
		for (int index = 0; index < 32 && !Shown("missionPanel"); index++)
		{
			if (Shown("lessonIntro"))
			{
				Press("beginButton");
				yield return null;
				continue;
			}

			if (Shown("advanceButton"))
			{
				Press("advanceButton");
				yield return null;
				continue;
			}

			if (Shown("skipButton"))
			{
				Press("skipButton");
				yield return WaitFor(
					() => Shown("advanceButton") || Shown("missionPanel"),
					"mission lesson skip persistence"
				);
				continue;
			}

			yield return null;
		}

		Assert.That(Shown("missionPanel"), Is.True, "Today plan did not advance to its authored mission.");
	}

	protected SessionCheckpoint ReadStoredCheckpoint()
	{
		string skillPath = Path.Combine(_directory, SkillProfileRepository.Slot + ".json");
		if (File.Exists(skillPath))
		{
			var skillProfile = JsonUtility.FromJson<SkillProfile>(ReadSave(skillPath));
			skillProfile.Normalize();
			var checkpoint = skillProfile.sessionCheckpoint;
			checkpoint?.Normalize();
			if (checkpoint?.missionCheckpoint != null)
				return checkpoint;
		}

		string profilePath = Path.Combine(_directory, ProfileRepository.Slot + ".json");
		var legacyCheckpoint = File.Exists(profilePath)
			? JsonUtility.FromJson<ProfileDocument>(ReadSave(profilePath)).CheckpointOrNull
			: null;
		return legacyCheckpoint?.missionCheckpoint != null ? legacyCheckpoint : null;
	}

	protected static void SendKey(VisualElement target, KeyCode keyCode)
	{
		char character = keyCode == KeyCode.Return || keyCode == KeyCode.KeypadEnter ? '\n' : '\0';
		using var key = KeyDownEvent.GetPooled(character, keyCode, EventModifiers.None);
		key.target = target;
		target.SendEvent(key);
	}

	protected static void SetPrivateMember(object instance, string path, object value)
	{
		var (target, name) = ResolvePrivateMember(instance, path);
		var field = target.GetType().GetField(name, PrivateMemberFlags);
		if (field != null)
		{
			field.SetValue(target, value);
			return;
		}

		var property = target.GetType().GetProperty(name, PrivateMemberFlags);
		Assert.That(property, Is.Not.Null, path);
		property.SetValue(target, value);
	}

	protected static void InvokePrivate(object instance, string path)
	{
		var (target, name) = ResolvePrivateMember(instance, path);
		var method = target.GetType().GetMethod(name, PrivateMemberFlags);
		Assert.That(method, Is.Not.Null, path);
		method.Invoke(target, null);
	}

	protected static T GetPrivateMember<T>(object instance, string path)
	{
		var (target, name) = ResolvePrivateMember(instance, path);
		return (T)ReadPrivateMember(target, name);
	}

	protected static (object Target, string Name) ResolvePrivateMember(object instance, string path)
	{
		string[] parts = path.Split('.');
		object target = instance;
		for (int index = 0; index < parts.Length - 1; index++)
			target = ReadPrivateMember(target, parts[index]);
		return (target, parts[^1]);
	}

	private static object ReadPrivateMember(object target, string name)
	{
		var field = target.GetType().GetField(name, PrivateMemberFlags);
		if (field != null)
			return field.GetValue(target);

		var property = target.GetType().GetProperty(name, PrivateMemberFlags);
		Assert.That(property, Is.Not.Null, name);
		return property.GetValue(target);
	}

	protected sealed class FakeClock : IClock
	{
		public DateTime UtcNow { get; set; } = DateTime.UtcNow;
		public double MonotonicSeconds { get; set; }
	}

	[Serializable]
	private sealed class SaveOverride
	{
		public string _saveDirectoryOverride;
	}
}

}
