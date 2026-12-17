using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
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
	public sealed class BootFlowTests
	{
		private sealed class FakeClock : IClock
		{
			public DateTime UtcNow { get; set; } = DateTime.UtcNow;
			public double MonotonicSeconds { get; set; }
		}

		private sealed class ListeningPlaybackProbe : IListeningPlayback
		{
			public int Stops;
			public bool IsAvailable => true;

			public AudioPlaybackResult Play(string exerciseId) => AudioPlaybackResult.Started;
			public void Stop() => Stops++;
		}

		private sealed class FailOncePersonalVocabularyRepository : IPersonalVocabularyRepository
		{
			public PersonalVocabulary Stored = new();
			public bool WritesBlocked => false;
			public int SaveCalls { get; private set; }

			public async Awaitable<PersonalVocabulary> LoadAsync()
			{
				await Awaitable.MainThreadAsync();
				return Stored.Copy();
			}

			public async Awaitable SaveAsync(PersonalVocabulary snapshot)
			{
				SaveCalls++;
				await Awaitable.MainThreadAsync();
				if (SaveCalls == 1)
					throw new IOException("Simulated personal vocabulary save failure.");

				Stored = snapshot.Copy();
			}
		}

		private sealed class MemoryStoryProgressRepository : IStoryProgressRepository
		{
			public StoryProgressDocument Stored = new();
			public bool WritesBlocked => false;

			public async Awaitable<StoryProgressDocument> LoadAsync()
			{
				await Awaitable.MainThreadAsync();
				return Stored.Copy();
			}

			public async Awaitable SaveAsync(StoryProgressDocument snapshot)
			{
				await Awaitable.MainThreadAsync();
				Stored = snapshot.Copy();
			}
		}

		private string _directory;
		private bool _removeBootLoadingOnNextBoot;
		private Label _removedBootLoading;
		private VisualElement _removedBootLoadingParent;
		private VisualElement Root => UnityEngine.Object.FindAnyObjectByType<EverydayView>()
			?.GetComponent<UIDocument>().rootVisualElement;
		private VisualElement BootRoot => UnityEngine.Object.FindAnyObjectByType<EnglishBootstrap>()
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

		private SessionPlan BuildExpectedPlan(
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
				? JsonUtility.FromJson<SkillProfile>(File.ReadAllText(skillPath))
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
					if (!missionContent.IsEligibleForToday(entry))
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

		[UnityTearDown]
		public IEnumerator TearDown()
		{
			SceneManager.sceneLoaded -= IsolateSave;
			yield return DestroyOwners();
		}

		private static IEnumerator WaitFor(Func<bool> condition, string operation = "Boot/UI operation")
		{
			float deadline = Time.realtimeSinceStartup + 25;
			while (!condition())
			{
				Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline), operation + " timed out.");
				yield return null;
			}
		}

		private IEnumerator PlayListeningSource(Exercise exercise, StartedWordSpeech speaker)
		{
			if (!exercise.HasListeningPrompt)
				yield break;

			if (exercise.HasRecording)
			{
				Press("playRecording");
				yield break;
			}

			Press("speakSource");
			yield return WaitFor(() => speaker.Term == exercise.speechText &&
				Root.Q<Label>("sourceStatus").text == string.Empty);
		}

		private static IEnumerator DestroyOwners()
		{
			foreach (var view in UnityEngine.Object.FindObjectsByType<EverydayView>())
				UnityEngine.Object.Destroy(view.gameObject);
			yield return null;

			foreach (var boot in UnityEngine.Object.FindObjectsByType<EnglishBootstrap>())
				UnityEngine.Object.Destroy(boot.gameObject);
			yield return null;
		}

		private bool Shown(string name) => Root?.Q(name) != null && !Root.Q(name).ClassListContains("hidden");

		private void StartToday(EverydayView view)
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

		private IEnumerator AdvanceToMission()
		{
			for (int index = 0; index < 12 && !Shown("missionPanel"); index++)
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

		private SessionCheckpoint ReadStoredCheckpoint()
		{
			string skillPath = Path.Combine(_directory, SkillProfileRepository.Slot + ".json");
			if (File.Exists(skillPath))
			{
				var skillProfile = JsonUtility.FromJson<SkillProfile>(File.ReadAllText(skillPath));
				skillProfile.Normalize();
				var checkpoint = skillProfile.sessionCheckpoint;
				checkpoint?.Normalize();
				if (checkpoint?.missionCheckpoint != null)
					return checkpoint;
			}

			string profilePath = Path.Combine(_directory, ProfileRepository.Slot + ".json");
			var legacyCheckpoint = File.Exists(profilePath)
				? JsonUtility.FromJson<ProfileDocument>(File.ReadAllText(profilePath)).CheckpointOrNull
				: null;
			return legacyCheckpoint?.missionCheckpoint != null ? legacyCheckpoint : null;
		}

		private SessionCheckpoint[] ReadStoredCheckpoints()
		{
			var checkpoints = new System.Collections.Generic.List<SessionCheckpoint>();
			string skillPath = Path.Combine(_directory, SkillProfileRepository.Slot + ".json");
			if (File.Exists(skillPath))
			{
				var skillProfile = JsonUtility.FromJson<SkillProfile>(File.ReadAllText(skillPath));
				skillProfile.Normalize();
				if (skillProfile.sessionCheckpoint != null && !skillProfile.sessionCheckpoint.IsEmpty)
					checkpoints.Add(skillProfile.sessionCheckpoint);
			}

			string profilePath = Path.Combine(_directory, ProfileRepository.Slot + ".json");
			if (File.Exists(profilePath))
			{
				var checkpoint = JsonUtility.FromJson<ProfileDocument>(File.ReadAllText(profilePath)).CheckpointOrNull;
				if (checkpoint != null)
					checkpoints.Add(checkpoint);
			}

			return checkpoints.Where(checkpoint => checkpoint != null).ToArray();
		}

		private void Press(string name)
		{
			var button = Root.Q<Button>(name);
			Assert.That(button, Is.Not.Null);
			Assert.That(button.enabledInHierarchy, Is.True);
			using var submit = NavigationSubmitEvent.GetPooled();
			submit.target = button;
			button.SendEvent(submit);
		}

		private static void SendKey(VisualElement target, KeyCode keyCode)
		{
			char character = keyCode == KeyCode.Return || keyCode == KeyCode.KeypadEnter ? '\n' : '\0';
			using var key = KeyDownEvent.GetPooled(character, keyCode, EventModifiers.None);
			key.target = target;
			target.SendEvent(key);
		}

		private static void Press(Button button)
		{
			Assert.That(button, Is.Not.Null);
			Assert.That(button.enabledInHierarchy, Is.True);
			using var submit = NavigationSubmitEvent.GetPooled();
			submit.target = button;
			button.SendEvent(submit);
		}

		private static void SetPrivateField(object instance, string name, object value)
		{
			var field = instance.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
			Assert.That(field, Is.Not.Null);
			field.SetValue(instance, value);
		}

		private static T GetPrivateField<T>(object instance, string name)
		{
			var field = instance.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
			Assert.That(field, Is.Not.Null);
			return (T)field.GetValue(instance);
		}

		[UnityTest]
		public IEnumerator FirstLaunchWelcomeStartsFromZeroAndIsNotShownAgain()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Assert.That(Shown("welcomeCard"), Is.True);
			Press("welcomeZero");
			Assert.That(Shown("lessonScreen"), Is.True);
			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			var session = (LessonSession)typeof(EverydayView)
				.GetField("_session", BindingFlags.Instance | BindingFlags.NonPublic)
				.GetValue(view);
			Assert.That(UnitStatus.IsEligibleForToday(session.CurrentExerciseUnit.status), Is.True);
			yield return WaitFor(() => File.Exists(Path.Combine(_directory, "settings-v1.json")));
			yield return DestroyOwners();

			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Assert.That(Shown("welcomeCard"), Is.False);
		}

		[UnityTest]
		public IEnumerator BootRetryAfterPartialInitializationCreatesOneOwner()
		{
			_removeBootLoadingOnNextBoot = true;
			LogAssert.Expect(LogType.Exception, new Regex("NullReferenceException"));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() =>
			{
				var error = BootRoot?.Q<Label>("bootError");
				return error != null && !error.ClassListContains("hidden");
			}, "boot failure surface after partial initialization");

			var bootstrap = UnityEngine.Object.FindAnyObjectByType<EnglishBootstrap>();
			string errorMessage = BootRoot.Q<Label>("bootError").text;
			Assert.That(errorMessage, Does.Contain("Не удалось загрузить данные"));
			Assert.That(errorMessage, Does.Contain("Object reference"));
			var previousPlayback = GetPrivateField<object>(bootstrap, "_playback");
			Assert.That(previousPlayback, Is.Not.Null);

			_removedBootLoadingParent.Insert(1, _removedBootLoading);
			Press(BootRoot.Q<Button>("bootRetry"));
			yield return WaitFor(
				() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text),
				"successful retry after boot failure"
			);

			Assert.That(UnityEngine.Object.FindObjectsByType<EnglishBootstrap>(), Has.Length.EqualTo(1));
			Assert.That(UnityEngine.Object.FindObjectsByType<EverydayView>(), Has.Length.EqualTo(1));
			Assert.That(UnityEngine.Object.FindAnyObjectByType<EnglishBootstrap>(), Is.SameAs(bootstrap));
			Assert.That(GetPrivateField<object>(bootstrap, "_playback"), Is.Not.SameAs(previousPlayback));
			Assert.That(GetPrivateField<bool>(bootstrap, "_initializing"), Is.False);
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
		public IEnumerator ThemeChipFiltersTopicsAndMovesToTheNearestLevelWithContent()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Assert.That(Shown("subjectNote"), Is.False);
			var techCard = Root.Q<Button>("subjectTech");
			Assert.That(techCard.Q<Label>(className: "subject-name").text, Is.Not.Empty);
			Assert.That(techCard.Q<Label>(className: "subject-rung").text, Is.EqualTo("A2"));
			Assert.That(techCard.Q<Label>(className: "subject-evidence").text, Does.Contain(" 0 "));
			Assert.That(Root.Q<Button>("subjectPeople").Q<Label>(className: "subject-rung").text, Is.EqualTo("Старт"));
			Press("subjectTech");
			var tech = curriculum.units.First(x => x.theme == "tech");
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(tech.title));
			Assert.That(Shown("subjectNote"), Is.True);
			Assert.That(Root.Q<Button>("levelA1").ClassListContains("empty"), Is.True);
			Assert.That(Root.Q<Button>("levelA2").ClassListContains("empty"), Is.False);
			Press("levelA1");
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(tech.title));
			Press("subjectAll");
			Assert.That(Shown("subjectNote"), Is.False);
			Assert.That(Root.Q<Button>("levelA1").ClassListContains("empty"), Is.False);
			Assert.That(Shown("ladder"), Is.False);
		}

		[UnityTest]
		public IEnumerator NextUnitStaysWithinTheSelectedTheme()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var siblings = curriculum.units
				.GroupBy(x => new { x.theme, x.level })
				.First(x => x.Count() > 1)
				.ToArray();
			string subject = char.ToUpperInvariant(siblings[0].theme[0]) + siblings[0].theme.Substring(1);
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Press("subject" + subject);
			Press("level" + siblings[0].level);
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(siblings[0].title));
			Press("nextUnit");
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(siblings[1].title));
			Assert.That(Shown("subjectNote"), Is.True);
		}

		[UnityTest]
		public IEnumerator ThemeLadderListsEveryUnitOfTheChosenThemeAndSelectsOne()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Assert.That(Shown("ladder"), Is.False);
			Press("subjectWork");
			Assert.That(Shown("ladder"), Is.True);
			var units = curriculum.units.Where(x => x.theme == "work").ToArray();
			var rows = Root.Query<Button>(className: "ladder-row").ToList().ToArray();
			var listed = rows.Take(units.Length).ToArray();
			Assert.That(rows.Count(x => !x.ClassListContains("hidden")), Is.EqualTo(units.Length));
			Assert.That(listed[0].Q<Label>(className: "ladder-title").text, Is.EqualTo(units[0].title));
			Assert.That(listed[0].Q<Label>(className: "ladder-level").text, Is.EqualTo(units[0].level));
			Assert.That(listed[0].ClassListContains("selected"), Is.True);
			Assert.That(listed.Count(x => !x.Q<Label>(className: "ladder-tag").ClassListContains("hidden")), Is.EqualTo(1));
			Assert.That(listed[0].Q<Label>(className: "ladder-tag").ClassListContains("hidden"), Is.False);
			int levelSections = units.Select((unit, index) => index == 0 || unit.level != units[index - 1].level).Count(isNewSection => isNewSection);
			Assert.That(
				listed.Count(x => x.Q<Label>(className: "ladder-level").text != string.Empty),
				Is.EqualTo(levelSections)
			);

			int last = units.Length - 1;
			Press("ladderRow" + last.ToString("00"));
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(units[last].title));
			Assert.That(listed[last].ClassListContains("selected"), Is.True);
			Assert.That(listed[0].ClassListContains("selected"), Is.False);
			Press("filterWords");
			Assert.That(Shown("ladder"), Is.False);
		}

		[UnityTest]
		public IEnumerator EveryAvailableThemeOpensItsTopicsAndManualPracticePreservesTodayRoute()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var routeUnit = curriculum.units.Single(unit => unit.id == "a1.introductions");
			var profile = new Profile { lastUnit = routeUnit.id };
			Directory.CreateDirectory(_directory);
			string profilePath = Path.Combine(_directory, ProfileRepository.Slot + ".json");
			File.WriteAllText(profilePath, JsonUtility.ToJson(profile));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var themes = Themes.Ids.Where(theme => curriculum.units.Any(unit => unit.theme == theme)).ToArray();
			Assert.That(themes, Is.Not.Empty);
			foreach (string theme in themes)
			{
				var units = curriculum.units.Where(unit => unit.theme == theme).ToArray();
				string buttonName = "subject" + char.ToUpperInvariant(theme[0]) + theme.Substring(1);
				var subjectButton = Root.Q<Button>(buttonName);
				Assert.That(subjectButton, Is.Not.Null);
				Assert.That(subjectButton.enabledInHierarchy, Is.True);
				Press(subjectButton);

				var rows = Root.Query<Button>(className: "ladder-row").ToList()
					.Where(row => !row.ClassListContains("hidden"))
					.ToArray();
				Assert.That(rows, Has.Length.EqualTo(units.Length));
				for (int index = 0; index < units.Length; index++)
				{
					Assert.That(rows[index].Q<Label>(className: "ladder-title").text, Is.EqualTo(units[index].title));
					Press(rows[index]);
					Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(units[index].title));
					Assert.That(Root.Q<Label>("todayGoal").text, Does.Contain(routeUnit.title));
				}

				Press(subjectButton);
				Press(rows[0]);
				Press("startButton");
				var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
				var session = GetPrivateField<LessonSession>(view, "_session");
				Assert.That(session.Source, Is.EqualTo(SessionPlanner.ManualPracticeSource));
				Assert.That(session.Unit.id, Is.EqualTo(units[0].id));
				Assert.That(session.Profile.lastUnit, Is.EqualTo(routeUnit.id));
				Press("homeButton");
				yield return WaitFor(() => Shown("homeScreen"));
				var saved = JsonUtility.FromJson<Profile>(File.ReadAllText(profilePath));
				Assert.That(saved.lastUnit, Is.EqualTo(routeUnit.id));
			}
		}

		[UnityTest]
		public IEnumerator PlacementRecommendsALevelStartsEligibleContentAndWritesNoProgress()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Assert.That(Shown("welcomeFind"), Is.True);
			Press("welcomeFind");
			Assert.That(Shown("placementScreen"), Is.True);
			Assert.That(Shown("homeScreen"), Is.False);
			foreach (var item in curriculum.placement)
			{
				Assert.That(Shown("placementQuestion"), Is.True);
				Assert.That(Root.Q<Label>("placementText").text, Is.EqualTo(item.text));
				Press(Enumerable.Range(0, 4).Select(x => "place" + x).First(x => Root.Q<Button>(x).text == item.answer));
			}
			Assert.That(Shown("placementResult"), Is.True);
			Assert.That(Shown("placementQuestion"), Is.False);
			StringAssert.Contains("B2", Root.Q<Label>("placementResultTitle").text);
			Assert.That(Root.Q<Button>("placementStart").text, Is.EqualTo("Начать доступное занятие"));
			Press("placementStart");
			Assert.That(Shown("lessonScreen"), Is.True);
			string startedLevel = Root.Q<Label>("lessonLevel").text;
			Assert.That(
				curriculum.units.Any(unit => unit.level == startedLevel && UnitStatus.IsEligibleForToday(unit.status)),
				Is.True
			);
			var session = GetPrivateField<LessonSession>(
				UnityEngine.Object.FindAnyObjectByType<EverydayView>(),
				"_session"
			);
			Assert.That(session.Profile.attempts, Is.Zero);
		}

		[UnityTest]
		public IEnumerator PlacementManualChoiceShowsLevelTabsAndAllowsAnotherLevel()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Press("welcomeFind");
			foreach (var item in curriculum.placement)
				Press(Enumerable.Range(0, 4).Select(x => "place" + x)
					.First(x => Root.Q<Button>(x).text == item.answer));

			Press("placementManual");
			Assert.That(Shown("homeScreen"), Is.True);
			Assert.That(Shown("levelTabs"), Is.True);
			Assert.That(Root.Q<Button>("levelB2").ClassListContains("selected"), Is.True);
			Press("levelA1");
			Assert.That(Root.Q<Button>("levelA1").ClassListContains("selected"), Is.True);
			Assert.That(Root.Q<Label>("topicTitle").text,
				Is.EqualTo(curriculum.units.First(unit => unit.level == "A1").title));
		}

		[UnityTest]
		public IEnumerator PlacementDiagnosticsShowWritingAndSafeAudioFallbackWithoutProgress()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var writing = curriculum.placementProbes.Single(probe =>
				probe.skill == PlacementSkills.Writing && probe.level == "A1");
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Press("welcomeFind");
			Press("placeUnknown");
			Press("placeUnknown");
			Press("placeUnknown");
			Assert.That(Shown("placementResult"), Is.True);
			Press("placementDiagnosticsButton");
			Assert.That(Shown("placementDiagnostics"), Is.True);
			Assert.That(Root.Q<Label>("placementWritingPrompt").text, Is.EqualTo(writing.prompt));
			Assert.That(Root.Q<TextField>("placementWritingInput"), Is.Not.Null);
			Assert.That(Shown("placementListeningPanel"), Is.False);
			Assert.That(Shown("placementListeningUnavailable"), Is.True);

			Root.Q<TextField>("placementWritingInput").value = writing.samples[0];
			Press("placementWritingCheck");
			Assert.That(Shown("placementWritingSamples"), Is.True);
			StringAssert.Contains("Ответ совпал", Root.Q<Label>("placementWritingStatus").text);
			Press("placementSpeakingFamiliar");
			StringAssert.Contains("не подтверждает навык", Root.Q<Label>("placementSpeakingStatus").text);
			Press("placementProbeSkip");
			Assert.That(Shown("placementResult"), Is.True);
			Press("placementManual");
			Assert.That(Shown("homeScreen"), Is.True);
			Assert.That(Root.Q<Label>("statSeen").text, Is.EqualTo("0"));
			Assert.That(Root.Q<Label>("statRecall").text, Is.EqualTo("0"));
			Assert.That(Root.Q<Label>("statDelayed").text, Is.EqualTo("0"));
		}

		[UnityTest]
		public IEnumerator PlacementWithNoAnswersRecommendsStartAndLeavingKeepsTheWelcome()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Press("welcomeFind");
			Press("placeUnknown");
			Press("placeUnknown");
			Press("placeUnknown");
			Assert.That(Shown("placementResult"), Is.True);
			StringAssert.Contains("Старт", Root.Q<Label>("placementResultTitle").text);
			Press("placementAgain");
			Assert.That(Shown("placementQuestion"), Is.True);
			Press("placeLeave");
			Assert.That(Shown("homeScreen"), Is.True);
			Assert.That(Shown("placementScreen"), Is.False);
			Assert.That(Shown("welcomeCard"), Is.True);
		}

		[UnityTest]
		public IEnumerator TimeChoiceDefaultsToTenMinutesAndCanChooseALightDayOrFreeTime()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Assert.That(Root.Q<Button>("time10").ClassListContains("selected"), Is.True);
			Assert.That(Root.Q<Button>("timeFree").ClassListContains("selected"), Is.False);
			Press("time5");
			Assert.That(Root.Q<Button>("time5").ClassListContains("selected"), Is.True);
			StringAssert.Contains("Лёгкий день", Root.Q<Label>("timeNote").text);
			Press("timeFree");
			Assert.That(Root.Q<Button>("time5").ClassListContains("selected"), Is.False);
			Assert.That(Root.Q<Button>("timeFree").ClassListContains("selected"), Is.True);
		}

		[UnityTest]
		public IEnumerator LightReturnAndFocusCanBeChangedWithoutBlockingTodayStart()
		{
			var settings = new AppSettings
			{
				welcomed = true,
				lastLearningUtc = DateTime.UtcNow.AddDays(-14).ToString("O")
			};
			Directory.CreateDirectory(_directory);
			string settingsPath = Path.Combine(_directory, SettingsRepository.Slot + ".json");
			File.WriteAllText(settingsPath, JsonUtility.ToJson(settings));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") &&
				!string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Assert.That(Root.Q<Button>("time5").ClassListContains("selected"), Is.True);
			StringAssert.Contains("После перерыва", Root.Q<Label>("timeNote").text);
			Assert.That(Root.Q<Button>("continueButton").enabledSelf, Is.True);
			Press("settingsButton");
			Assert.That(Root.Q<Button>("focusGeneral").ClassListContains("selected"), Is.True);
			Press("focusWork");
			yield return WaitFor(() => Root.Q<Label>("settingsStatus").text == "Настройки сохранены");
			Assert.That(Root.Q<Button>("focusWork").ClassListContains("selected"), Is.True);
			Press("settingsDone");

			var savedSettings = JsonUtility.FromJson<AppSettings>(File.ReadAllText(settingsPath));
			Assert.That(savedSettings.focus, Is.EqualTo(StudyFocus.Work));
			Assert.That(savedSettings.lastLearningUtc, Is.EqualTo(settings.lastLearningUtc));
			Assert.That(Root.Q<Button>("time5").ClassListContains("selected"), Is.True);
			Press("time10");
			Assert.That(Root.Q<Button>("time10").ClassListContains("selected"), Is.True);
			Assert.That(Root.Q<Button>("continueButton").enabledSelf, Is.True);
			Press("continueButton");
			Assert.That(Shown("lessonIntro"), Is.True);
		}

		[UnityTest]
		public IEnumerator MainNavigationKeepsSavedSettingsAndBlocksUnsavedPersonalEntryExit()
		{
			var settings = new AppSettings
			{
				theme = AppThemes.Ocean,
				focus = StudyFocus.Work,
				welcomed = true,
				lastLearningUtc = DateTime.UtcNow.AddDays(-1).ToString("O")
			};
			Directory.CreateDirectory(_directory);
			string settingsPath = Path.Combine(_directory, SettingsRepository.Slot + ".json");
			File.WriteAllText(settingsPath, JsonUtility.ToJson(settings));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && Shown("mainNavigation"));

			Assert.That(Root.Q<Button>("mainNavToday").text, Is.EqualTo("Сегодня"));
			Assert.That(Root.Q<Button>("mainNavPractice").text, Is.EqualTo("Практика"));
			Assert.That(Root.Q<Button>("mainNavWords").text, Is.EqualTo("Мои слова"));
			Assert.That(Root.Q<Button>("mainNavProgress").text, Is.EqualTo("Прогресс"));
			Press("mainNavPractice");
			Assert.That(Root.Q<Button>("mainNavPractice").ClassListContains("selected"), Is.True);
			Press("mainNavWords");
			Assert.That(Shown("personalVocabularyScreen"), Is.True);
			Assert.That(Shown("personalVocabularyExport"), Is.True);
			Press("personalVocabularyAdd");
			Root.Q<TextField>("personalEntryTerm").value = "meeting";
			Assert.That(Shown("mainNavigation"), Is.False);
			Assert.That(Root.Q<Button>("mainNavProgress").enabledSelf, Is.False);
			Assert.That(Root.Q<TextField>("personalEntryTerm").value, Is.EqualTo("meeting"));
			Press("personalEntryCancel");
			Assert.That(Shown("mainNavigation"), Is.True);

			Press("mainNavProgress");
			Assert.That(Shown("progressScreen"), Is.True);
			Assert.That(Root.Q<Button>("mainNavProgress").ClassListContains("selected"), Is.True);
			Press("mainNavWords");
			Assert.That(Shown("personalVocabularyScreen"), Is.True);
			Press("mainNavProgress");
			Assert.That(Shown("progressScreen"), Is.True);
			Press("mainNavPractice");
			Assert.That(Shown("homeScreen"), Is.True);
			Assert.That(Root.Q<Button>("mainNavPractice").ClassListContains("selected"), Is.True);
			Press("mainNavProgress");
			Assert.That(Shown("progressScreen"), Is.True);
			Press("settingsButton");
			Assert.That(Root.Q<Button>("themeOcean").ClassListContains("selected"), Is.True);
			Assert.That(Root.Q<Button>("focusWork").ClassListContains("selected"), Is.True);
			Press("themeForest");
			yield return WaitFor(() => Root.Q<Label>("settingsStatus").text == "Настройки сохранены");
			Press("mainNavToday");
			Assert.That(Shown("homeScreen"), Is.True);
			Assert.That(Shown("progressScreen"), Is.False);
			Assert.That(Root.Q<Button>("mainNavToday").ClassListContains("selected"), Is.True);

			var savedSettings = JsonUtility.FromJson<AppSettings>(File.ReadAllText(settingsPath));
			Assert.That(savedSettings.theme, Is.EqualTo(AppThemes.Forest));
			Assert.That(savedSettings.focus, Is.EqualTo(StudyFocus.Work));
			Assert.That(savedSettings.welcomed, Is.True);
			Assert.That(savedSettings.lastLearningUtc, Is.EqualTo(settings.lastLearningUtc));
		}

		[UnityTest]
		public IEnumerator MissionKeyboardRestoresResponseFocusAndGuardsEnterAndEscape()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			Press("time5");
			StartToday(view);
			yield return AdvanceToMission();

			var answer = Root.Q<TextField>("missionAnswer");
			var lessonScroll = Root.Q<ScrollView>("lessonScreen");
			yield return WaitFor(
				() => Root.panel.focusController.focusedElement == answer && lessonScroll.worldBound.Overlaps(answer.worldBound),
				"mission response receives visible keyboard focus"
			);
			SendKey(answer, KeyCode.Escape);
			Assert.That(Shown("lessonExitConfirmation"), Is.True);
			var panelSettings = UnityEngine.Object.FindAnyObjectByType<UIDocument>().panelSettings;
			float originalScale = panelSettings.scale;
			foreach (float scale in new[] { 1f, 1.25f, 1.5f })
			{
				panelSettings.scale = scale;
				yield return null;
				var viewport = lessonScroll.contentViewport.worldBound;
				var stay = Root.Q<Button>("lessonExitStay");
				var confirm = Root.Q<Button>("lessonExitConfirm");
				Assert.That(viewport.Contains(stay.worldBound.min) && viewport.Contains(stay.worldBound.max), Is.True);
				Assert.That(viewport.Contains(confirm.worldBound.min) && viewport.Contains(confirm.worldBound.max), Is.True);
			}
			panelSettings.scale = originalScale;
			yield return null;
			Press("lessonExitStay");
			yield return WaitFor(
				() => Root.panel.focusController.focusedElement == answer && lessonScroll.worldBound.Overlaps(answer.worldBound),
				"cancelled lesson exit restores response focus"
			);
			Assert.That(Shown("missionResult"), Is.False);

			Press("missionModelReveal");
			answer.value = Root.Q<Label>("missionModelPhrase").text;
			SendKey(answer, KeyCode.Return);
			SendKey(answer, KeyCode.Return);
			yield return WaitFor(
				() => ReadStoredCheckpoint()?.missionCheckpoint?.evidence?.Length == 1 &&
					answer.enabledInHierarchy && Root.panel.focusController.focusedElement == answer &&
					lessonScroll.worldBound.Overlaps(answer.worldBound),
				"mission save completes and restores response focus"
			);

			Assert.That(ReadStoredCheckpoint().missionCheckpoint.evidence, Has.Length.EqualTo(1));
			var mission = GetPrivateField<MissionSession>(view, "_missionSession");
			SetPrivateField(mission, "_pendingCheckpoint", ReadStoredCheckpoint());
			view.SendMessage("RenderMission");
			Assert.That(Root.Q<Label>("missionSaveStatus").text, Does.Contain("сохран"));
			Assert.That(Root.Q<Button>("missionRetry").enabledSelf, Is.True);
			Assert.That(answer.enabledSelf, Is.False);
			SendKey(Root.Q<Button>("missionRetry"), KeyCode.Escape);
			Assert.That(Root.Q<Button>("lessonExitConfirm").enabledSelf, Is.False);
			Assert.That(Root.Q<Label>("lessonExitNote").text, Does.Contain("несохранён"));
			Press("lessonExitStay");
			yield return WaitFor(
				() => Root.panel.focusController.focusedElement == Root.Q<Button>("missionRetry") &&
					lessonScroll.worldBound.Overlaps(Root.Q<Button>("missionRetry").worldBound),
				"pending save restores focus to retry"
			);
			Press("missionRetry");
			yield return WaitFor(
				() => !mission.HasPendingSave && answer.enabledSelf && Root.panel.focusController.focusedElement == answer &&
					lessonScroll.worldBound.Overlaps(answer.worldBound),
				"retry persists once and restores response focus"
			);
			Assert.That(ReadStoredCheckpoint().missionCheckpoint.evidence, Has.Length.EqualTo(1));

			var missionDefinition = GetPrivateField<MissionDefinition>(view, "_missionDefinition");
			string checkpointBeforeUnavailable = JsonUtility.ToJson(ReadStoredCheckpoint());
			SetPrivateField(view, "_missionDefinition", null);
			answer.value = "A response while authored content is unavailable.";
			Press("missionSubmit");
			Assert.That(
				Root.Q<Label>("missionSaveStatus").text,
				Is.EqualTo("Этот диалог временно недоступен. Учебный прогресс не изменён.")
			);
			Assert.That(JsonUtility.ToJson(ReadStoredCheckpoint()), Is.EqualTo(checkpointBeforeUnavailable));
			SetPrivateField(view, "_missionDefinition", missionDefinition);

			answer.value = "Unsubmitted text must not be stored.";
			SendKey(answer, KeyCode.Escape);
			Assert.That(Shown("lessonExitConfirmation"), Is.True);
			Assert.That(Shown("missionResult"), Is.False);
			Press("lessonExitConfirm");
			yield return WaitFor(() => Root.Q<Label>("missionResultTitle").text == "Диалог остановлен");

			Assert.That(ReadStoredCheckpoint().missionCheckpoint.evidence, Has.Length.EqualTo(1));
		}

		[UnityTest]
		public IEnumerator TodayCardShowsRouteGoalAndPlanPreviewAndStartsInOneClick()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var routeUnit = curriculum.units[0];
			var profile = new Profile();
			var request = new SessionRequest
			{
				source = SessionPlanner.TodaySource,
				budget = 10,
				seed = profile.attempts,
				resumeUnitId = routeUnit.id,
				maxRepairs = 2
			};
			var expectedPlan = BuildExpectedPlan(request, curriculum, profile, DateTime.UtcNow);
			Assert.That(expectedPlan.steps, Is.Not.Empty);
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Assert.That(Root.Q<Button>("time10").ClassListContains("selected"), Is.True);
			StringAssert.Contains(routeUnit.goal, Root.Q<Label>("todayGoal").text);
			int newGoalCount = expectedPlan.steps.Select(step => step.unitId).Distinct().Count();
			Assert.That(
				Root.Q<Label>("todayComposition").text,
				Is.EqualTo($"План: {expectedPlan.steps.Length} шагов · повторений: 0 · новых целей: {newGoalCount} · сценарный диалог"));
			Assert.That(Root.Q<Button>("continueButton").text, Is.EqualTo("Начать занятие"));
			Assert.That(Shown("courseLabel"), Is.True);
			Assert.That(Shown("startButton"), Is.True);
			var lightPlan = BuildExpectedPlan(
				new SessionRequest
				{
					source = SessionPlanner.TodaySource,
					budget = 5,
					seed = profile.attempts,
					resumeUnitId = routeUnit.id,
					maxRepairs = 2
				},
				curriculum,
				profile,
				DateTime.UtcNow
			);
			Press("time5");
			Assert.That(
				Root.Q<Label>("todayComposition").text,
				Is.EqualTo($"План: {lightPlan.steps.Length} шагов · повторений: 0 · новых целей: {lightPlan.steps.Select(step => step.unitId).Distinct().Count()} · сценарный диалог"));
			Assert.That(profile.attempts, Is.Zero);
			Press("time10");

			Press("continueButton");
			Assert.That(Shown("lessonIntro"), Is.True);
			Press("beginButton");
			Assert.That(Root.Q<Label>("lessonStep").text, Is.EqualTo($"Шаг 1 из {expectedPlan.steps.Length}"));
			Press("homeButton");
			Assert.That(Shown("homeScreen"), Is.True);
		}

		[UnityTest]
		public IEnumerator MissionOffersOptionalModelWithoutBlockingTextPractice()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			Press("time5");
			StartToday(view);
			yield return AdvanceToMission();

			SetPrivateField(view, "_wordSpeech", null);
			view.GetType().GetMethod("RenderMission", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(view, null);
			var storedCheckpoint = JsonUtility.ToJson(ReadStoredCheckpoint());
			Assert.That(Root.Q<Label>("missionAudioStatus").text, Is.EqualTo("Озвучивание недоступно; прочитайте реплику."));
			Assert.That(Shown("missionModelPhrase"), Is.False);
			Assert.That(Root.Q<TextField>("missionAnswer").enabledSelf, Is.True);
			Assert.That(Root.Q<Button>("missionSubmit").enabledSelf, Is.True);
			Assert.That(Root.Q<Button>("missionRecord"), Is.Not.Null);
			Assert.That(Root.Q<Button>("missionPlayRecording"), Is.Not.Null);
			Assert.That(Root.Q<Button>("missionPlayRecordingSlow"), Is.Not.Null);
			Assert.That(Root.Q<Button>("missionClearRecording"), Is.Not.Null);

			Press("missionModelReveal");
			Assert.That(Shown("missionModelPhrase"), Is.True);
			Assert.That(Root.Q<Label>("missionModelPhrase").text, Is.Not.Empty);
			Assert.That(Shown("missionModelSpeak"), Is.False);
			Assert.That(JsonUtility.ToJson(ReadStoredCheckpoint()), Is.EqualTo(storedCheckpoint));

			Root.Q<TextField>("missionAnswer").value = Root.Q<Label>("missionModelPhrase").text;
			Press("missionSubmit");
			yield return WaitFor(() => ReadStoredCheckpoint()?.missionCheckpoint?.evidence?.Length == 1);
			Assert.That(ReadStoredCheckpoint().missionCheckpoint.evidence[0].assisted, Is.True);
		}

		[UnityTest]
		public IEnumerator MissionRecordingIsDiscardedWhenLeavingTheMission()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			Press("time5");
			StartToday(view);
			yield return AdvanceToMission();

			SetPrivateField(view, "_rehearsalClip", AudioClip.Create("mission-rehearsal", 8, 1, 8000, false));
			SetPrivateField(view, "_recordedSamples", 8);
			Press("homeButton");
			yield return WaitFor(() => Root.Q<Label>("missionResultTitle").text == "Диалог остановлен");

			Assert.That(GetPrivateField<AudioClip>(view, "_rehearsalClip"), Is.Null);
			Assert.That(GetPrivateField<int>(view, "_recordedSamples"), Is.Zero);
			Assert.That(Root.Q<Button>("missionPlayRecording").enabledSelf, Is.False);
			Assert.That(Root.Q<Button>("missionPlayRecordingSlow").enabledSelf, Is.False);
		}

		[UnityTest]
		public IEnumerator ApplicationPauseDiscardsMissionRecordingWithoutChangingTheCheckpoint()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			Press("time5");
			StartToday(view);
			yield return AdvanceToMission();

			string checkpointBefore = JsonUtility.ToJson(ReadStoredCheckpoint());
			SetPrivateField(view, "_rehearsalClip", AudioClip.Create("mission-rehearsal", 8, 1, 8000, false));
			SetPrivateField(view, "_recordedSamples", 8);
			view.SendMessage("OnApplicationPause", true);

			Assert.That(GetPrivateField<AudioClip>(view, "_rehearsalClip"), Is.Null);
			Assert.That(GetPrivateField<int>(view, "_recordedSamples"), Is.Zero);
			Assert.That(Root.Q<Button>("missionPlayRecording").enabledSelf, Is.False);
			Assert.That(Root.Q<Button>("missionPlayRecordingSlow").enabledSelf, Is.False);
			Assert.That(JsonUtility.ToJson(ReadStoredCheckpoint()), Is.EqualTo(checkpointBefore));
		}

		[UnityTest]
		public IEnumerator MissionShadowingOffersRepeatSpeedsWithoutRecordingLearningEvidence()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			Press("time5");
			StartToday(view);
			yield return AdvanceToMission();

			string checkpointBefore = JsonUtility.ToJson(ReadStoredCheckpoint());
			var speech = new StartedWordSpeech();
			view.ConfigureWordSpeech(speech);
			view.SendMessage("RenderMission");
			string missionLine = Root.Q<Label>("missionText0").text;
			Assert.That(Root.Q<Button>("missionSpeak").enabledSelf, Is.True);
			Assert.That(Root.Q<Button>("missionSpeakSlow").enabledSelf, Is.True);

			Press("missionSpeak");
			Press("missionSpeakSlow");
			Assert.That(speech.Term, Is.EqualTo(missionLine));
			Assert.That(speech.NormalPlayCount, Is.EqualTo(1));
			Assert.That(speech.SlowPlayCount, Is.EqualTo(1));

			SetPrivateField(view, "_wordSpeech", null);
			view.SendMessage("RenderMission");
			Assert.That(Shown("missionSpeakSlow"), Is.False);
			SetPrivateField(view, "_rehearsalClip", AudioClip.Create("mission-self-check", 8, 1, 8000, false));
			SetPrivateField(view, "_recordedSamples", 8);
			view.SendMessage("UpdateRecordingControls");
			Assert.That(Root.Q<Button>("missionPlayRecordingSlow").enabledSelf, Is.True);
			Press("missionPlayRecordingSlow");
			Assert.That(GetPrivateField<AudioSource>(view, "_rehearsalPlayer").pitch, Is.EqualTo(0.8f));
			Assert.That(JsonUtility.ToJson(ReadStoredCheckpoint()), Is.EqualTo(checkpointBefore));
			Assert.That(Root.Q<TextField>("missionAnswer").value, Is.Empty);
			view.SendMessage("ClearRehearsal");
		}

		[UnityTest]
		public IEnumerator MissionChatKeepsOnlyAuthoredSelfCheckAndRetriesExitCheckpointSafely()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text),
				"home before authored clinic mission"
			);

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			Press("time5");
			StartToday(view);
			yield return AdvanceToMission();

			SetPrivateField(view, "_wordSpeech", null);
			view.GetType().GetMethod("RenderMission", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(view, null);
			Assert.That(Shown("missionSpeak"), Is.False);
			Assert.That(Shown("missionSpeakSlow"), Is.False);
			StringAssert.Contains("Озвучивание недоступно", Root.Q<Label>("missionAudioStatus").text);
			Assert.That(Root.Q<Label>("missionRole").text, Is.EqualTo("Сэм · администратор клиники"));
			StringAssert.Contains("Попросите перенести", Root.Q<Label>("missionGoal").text);
			Assert.That(Root.Q<Label>("missionSpeaker0").text, Is.EqualTo("Сэм · администратор клиники"));
			StringAssert.Contains("Tuesday at 10 a.m.", Root.Q<Label>("missionText0").text);

			const string unlistedResponse = "Could you change my visit to later?";
			Root.Q<TextField>("missionAnswer").value = unlistedResponse;
			Press("missionSubmit");
			yield return WaitFor(
				() => Shown("missionFeedback") && Root.Q<Label>("missionSaveStatus").text.Contains("Самопроверка"),
				"saved self-check feedback for unlisted response"
			);
			StringAssert.Contains("Could we move the appointment to the afternoon?", Root.Q<Label>("missionFeedback").text);
			Assert.That(Root.Q<Label>("missionText1").text, Is.EqualTo("Ответ для самопроверки"));
			var checkpoint = ReadStoredCheckpoint();
			Assert.That(checkpoint.missionCheckpoint.evidence[0].outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			StringAssert.DoesNotContain(unlistedResponse, JsonUtility.ToJson(checkpoint));

			Press("missionHint");
			Assert.That(Shown("missionHintText"), Is.True);
			StringAssert.Contains("Could I have an afternoon appointment", Root.Q<Label>("missionHintText").text);
			Root.Q<TextField>("missionAnswer").value = "Could I have an afternoon appointment?";
			Press("missionSubmit");
			yield return WaitFor(() => Root.Q<Label>("missionPrompt").text.Contains("Подтвердите"));
			checkpoint = ReadStoredCheckpoint();
			Assert.That(checkpoint.missionCheckpoint.evidence, Has.Length.EqualTo(2));
			Assert.That(checkpoint.missionCheckpoint.evidence[1].assisted, Is.True);
			Assert.That(checkpoint.missionCheckpoint.evidence[1].responseAlternative, Is.EqualTo("Could I have an afternoon appointment?"));
			StringAssert.DoesNotContain(unlistedResponse, JsonUtility.ToJson(checkpoint));
			string missionEvidenceBeforeExit = JsonUtility.ToJson(checkpoint.missionCheckpoint.evidence);

			Press("homeButton");
			yield return WaitFor(
				() => Root.Q<Label>("missionResultTitle").text == "Диалог остановлен",
				"persisted exit state for clinic mission"
			);
			Assert.That(ReadStoredCheckpoint().missionCheckpoint.state, Is.EqualTo(MissionRunState.Exited));
			Press("missionFinish");
			yield return WaitFor(
				() => Shown("homeScreen") ||
					Root.Q<Label>("missionResultNote")?.text.Contains("Не удалось сохранить") == true,
				"mission checkpoint clear or retryable save error"
			);
			if (!Shown("homeScreen"))
			{
				StringAssert.Contains("Не удалось сохранить", Root.Q<Label>("missionResultNote").text);
				var checkpointAfterFailedClose = ReadStoredCheckpoint();
				Assert.That(checkpointAfterFailedClose, Is.Not.Null);
				Assert.That(checkpointAfterFailedClose.missionCheckpoint.state, Is.EqualTo(MissionRunState.Exited));
				Assert.That(
					JsonUtility.ToJson(checkpointAfterFailedClose.missionCheckpoint.evidence),
					Is.EqualTo(missionEvidenceBeforeExit)
				);
				Press("missionFinish");
				yield return WaitFor(() => Shown("homeScreen"), "retry clearing the exited mission checkpoint");
			}
			Assert.That(ReadStoredCheckpoints(), Is.Empty);
		}

		[UnityTest]
		public IEnumerator MissionChatCanReachCompletedResultWithoutConfirmingMastery()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			Press("time5");
			StartToday(view);
			yield return AdvanceToMission();

			Root.Q<TextField>("missionAnswer").value = "Could we move the appointment to the afternoon?";
			Press("missionSubmit");
			yield return WaitFor(() => Root.Q<Label>("missionPrompt").text.Contains("Подтвердите"));
			Root.Q<TextField>("missionAnswer").value = "That time works for me.";
			Press("missionSubmit");
			yield return WaitFor(() => Root.Q<Label>("missionResultTitle").text == "Диалог завершён");
			Assert.That(ReadStoredCheckpoint().missionCheckpoint.state, Is.EqualTo(MissionRunState.Completed));
			Assert.That(Root.Q<Label>("lessonEvidence").text, Does.Contain("не подтверждает"));
			Assert.That(Shown("missionPlanSummary"), Is.True);
			Assert.That(Shown("missionPlanCanDo"), Is.False);
			Assert.That(Shown("missionContinue"), Is.True);
			Press("missionContinue");
			yield return WaitFor(() => Shown("lessonIntro"));
			Assert.That(Shown("missionPanel"), Is.False);
			Assert.That(Root.Q<Label>("lessonStep").text, Does.StartWith("Шаг 1 из "));
			Press("homeButton");
			yield return WaitFor(() => Shown("homeScreen"));
			Assert.That(ReadStoredCheckpoints(), Is.Empty);
		}

		[UnityTest]
		public IEnumerator BootPreservesV1ProfileWithoutCreatingOrMigratingV2BeforeFirstRelease()
		{
			var curriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			var unit = curriculum.units.Single(item => item.id == "a2.change-booking");
			var profile = LearningPolicy.Record(new Profile(), unit.id, unit.exercises[0], true, false, DateTime.UtcNow);
			var document = new ProfileDocument
			{
				version = profile.version,
				attempts = profile.attempts,
				lastUnit = profile.lastUnit,
				items = profile.items,
				recentReviews = profile.recentReviews
			};
			Directory.CreateDirectory(_directory);
			string v1Path = Path.Combine(_directory, ProfileRepository.Slot + ".json");
			string originalV1 = JsonUtility.ToJson(document);
			File.WriteAllText(v1Path, originalV1);
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Assert.That(File.ReadAllText(v1Path), Is.EqualTo(originalV1));
			Assert.That(File.Exists(Path.Combine(_directory, SkillProfileRepository.Slot + ".json")), Is.False);
		}

		[UnityTest]
		public IEnumerator MappedDialogueOffersSelfReportAndPersistsItWithoutChangingReviewSchedule()
		{
			DateTime now = DateTime.UtcNow;
			var skillProfile = CreateDueAppointmentConfirmationProfile(now);
			Directory.CreateDirectory(_directory);
			string skillPath = Path.Combine(_directory, SkillProfileRepository.Slot + ".json");
			File.WriteAllText(skillPath, JsonUtility.ToJson(skillProfile));
			string profilePath = Path.Combine(_directory, ProfileRepository.Slot + ".json");
			var routeProfile = new Profile { lastUnit = "a2.change-booking" };
			File.WriteAllText(profilePath, JsonUtility.ToJson(new ProfileDocument
			{
				version = routeProfile.version,
				attempts = routeProfile.attempts,
				lastUnit = routeProfile.lastUnit,
				items = routeProfile.items,
				recentReviews = routeProfile.recentReviews
			}));
			string dueUtc = skillProfile.skills[0].dueUtc;
			var curriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			);
			int routeIndex = Array.FindIndex(curriculum.units, unit => unit.id == "a2.change-booking");
			Assert.That(routeIndex, Is.GreaterThanOrEqualTo(0));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			SetPrivateField(view, "_selected", routeIndex);
			GetPrivateField<Curriculum>(view, "_curriculum").UnitById("a2.change-booking").status = UnitStatus.Reviewed;
			var skillCatalog = GetPrivateField<SkillCatalogIndex>(view, "_skillCatalog");
			skillCatalog.FindVariant("a2.change-booking.14").status = UnitStatus.Reviewed;
			skillCatalog.FindVariant("a2.change-booking.16").status = UnitStatus.Reviewed;
			view.GetType().GetMethod("RenderTopic", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(view, null);
			Press("continueButton");
			if (Shown("lessonIntro"))
				Press("beginButton");

			var session = GetPrivateField<LessonSession>(view, "_session");
			Assert.That(session.IsPlanSession, Is.True);
			Assert.That(session.Current, Is.Not.Null);
			var planSteps = GetPrivateField<System.Collections.Generic.List<SessionStep>>(session, "_planSteps");
			int planIndex = GetPrivateField<int>(session, "_planIndex");
			Assert.That(planSteps[planIndex].skillId, Is.EqualTo("chunk:confirm-appointment-time"));
			Assert.That(session.Current.id, Is.EqualTo("a2.change-booking.16"));
			Assert.That(session.Current.IsOpenResponse, Is.True);
			Assert.That(session.UsesChoices || session.UsesAssembly || session.UsesPairs, Is.False);
			Assert.That(Root.Q<Label>("lessonStep").text, Does.StartWith("Шаг 1 из "));
			Assert.That(Root.Q<Label>("dialogueText").text, Does.Contain("Tuesday"));
			Root.Q<TextField>("answerInput").value = "Yes, Tuesday at three works for me, thank you.";
			Press("checkButton");
			Assert.That(session.Evaluation?.Outcome, Is.EqualTo(AnswerOutcome.NeedsSelfCheck));
			yield return WaitFor(() => !session.HasPendingSave || Shown("retryButton"), "mapped-skill answer persistence");
			Assert.That(Shown("retryButton"), Is.False, Root.Q<Label>("saveStatus").text);
			Assert.That(session.CanSelfReport, Is.True);
			Assert.That(Shown("advanceButton"), Is.True);
			Assert.That(Shown("selfReportButton"), Is.True);

			var afterAnswer = JsonUtility.FromJson<SkillProfile>(File.ReadAllText(skillPath));
			Assert.That(afterAnswer.skills.Single().history, Has.Count.EqualTo(1));
			Assert.That(afterAnswer.skills.Single().history[0].attemptId, Is.EqualTo("previous-confirmation-attempt"));
			Assert.That(afterAnswer.sessionCheckpoint.cursor, Is.EqualTo(1));
			Press("selfReportButton");
			yield return WaitFor(() => Shown("selfReportStatus") &&
				Root.Q<Label>("selfReportStatus").text.Contains("не влияет"), "self-report persistence message");

			var afterSelfReport = JsonUtility.FromJson<SkillProfile>(File.ReadAllText(skillPath));
			var updatedProgress = afterSelfReport.skills.Single();
			Assert.That(updatedProgress.history, Has.Count.EqualTo(2));
			Assert.That(updatedProgress.history[1].result, Is.EqualTo(AttemptOutcome.SelfReported));
			Assert.That(updatedProgress.history[1].channel, Is.EqualTo(EvidenceChannel.SelfReported));
			Assert.That(updatedProgress.history[1].mode, Is.EqualTo(ExerciseMode.SelfCheck));
			Assert.That(updatedProgress.recognitionCount, Is.EqualTo(skillProfile.skills[0].recognitionCount));
			Assert.That(updatedProgress.independentCount, Is.EqualTo(skillProfile.skills[0].independentCount));
			Assert.That(updatedProgress.stage, Is.EqualTo(skillProfile.skills[0].stage));
			Assert.That(updatedProgress.dueUtc, Is.EqualTo(dueUtc));
			var unchangedProfile = JsonUtility.FromJson<Profile>(File.ReadAllText(profilePath));
			Assert.That(unchangedProfile.attempts, Is.Zero);
			Assert.That(unchangedProfile.lastUnit, Is.EqualTo("a2.change-booking"));
		}

		[UnityTest]
		public IEnumerator FiveMinuteTodayBudgetAllowsCurrentStepThenOffersExitAfterSaving()
		{
			yield return VerifyTodayBudgetAllowsCurrentStepThenOffersExitAfterSaving(5);
		}

		[UnityTest]
		public IEnumerator TenMinuteTodayBudgetAllowsCurrentStepThenOffersExitAfterSaving()
		{
			yield return VerifyTodayBudgetAllowsCurrentStepThenOffersExitAfterSaving(10);
		}

		[UnityTest]
		public IEnumerator FifteenMinuteTodayBudgetAllowsCurrentStepThenOffersExitAfterSaving()
		{
			yield return VerifyTodayBudgetAllowsCurrentStepThenOffersExitAfterSaving(15);
		}

		private IEnumerator VerifyTodayBudgetAllowsCurrentStepThenOffersExitAfterSaving(int budgetMinutes)
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			var clock = new FakeClock();
			SetPrivateField(view, "_clock", clock);
			SetPrivateField(view, "_budget", new SessionBudget(clock));
			Press("welcomeChoose");
			Press("levelA0");
			Press("time" + budgetMinutes);
			Press("continueButton");
			if (Shown("lessonIntro"))
				Press("beginButton");

			clock.MonotonicSeconds = budgetMinutes * 60d + 1d;
			Assert.That(Shown("exerciseBody"), Is.True);
			Assert.That(Shown("skipButton"), Is.True);
			Press("skipButton");
			yield return WaitFor(() => Shown("advanceButton"));

			string savePath = Path.Combine(_directory, ProfileRepository.Slot + ".json");
			var saved = JsonUtility.FromJson<ProfileDocument>(File.ReadAllText(savePath));
			Assert.That(saved.attempts, Is.Zero);
			Assert.That(saved.checkpoint, Is.Not.Null);
			Assert.That(saved.checkpoint.plan.steps.Length, Is.GreaterThan(1));
			Assert.That(saved.checkpoint.cursor, Is.EqualTo(1));
			Assert.That(saved.checkpoint.outcomes[0].skipped, Is.True);

			Press("advanceButton");
			Assert.That(Shown("lessonDone"), Is.True);
			Assert.That(Root.Q<Label>("doneTitle").text, Is.EqualTo("Здесь можно остановиться"));
			Assert.That(Root.Q<Label>("doneNote").text, Does.Contain("Прогресс сохранён."));
			Assert.That(Root.Q<Button>("doneContinue").text, Is.EqualTo("Продолжить занятие"));
			Assert.That(Root.Q<Button>("doneHome").text, Is.EqualTo("На главную"));

			Press("doneContinue");
			Assert.That(Root.Q<Label>("lessonStep").text, Does.StartWith("Шаг 2 из "));
			Press("homeButton");
			Assert.That(Shown("homeScreen"), Is.True);
			yield return DestroyOwners();

			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));
			Press("continueButton");
			Assert.That(Shown("lessonScreen"), Is.True);
			Assert.That(Root.Q<Label>("lessonStep").text, Does.StartWith("Шаг 2 из "));
			Press("homeButton");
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
			SetPrivateField(view, "_missionSessionFactory", null);

			Assert.That(Shown("reviewButton"), Is.False);
			Press("welcomeChoose");
			Press("level" + resumeUnit.level);
			SetPrivateField(view, "_selected", Array.IndexOf(curriculum.units, resumeUnit));
			view.SendMessage("RenderTopic");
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
			string savePath = Path.Combine(_directory, "adult-english-v1.json");
			var savedState = JsonUtility.FromJson<ProfileDocument>(File.ReadAllText(savePath));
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
			var clearedCheckpoint = JsonUtility.FromJson<ProfileDocument>(File.ReadAllText(savePath)).CheckpointOrNull;
			Assert.That(clearedCheckpoint, Is.Null);
			Assert.That(
				Root.Q<Label>("lessonStep").text,
				Is.EqualTo($"Шаг 1 из {continuationPlan.steps.Length}")
			);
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

			var session = GetPrivateField<LessonSession>(
				UnityEngine.Object.FindAnyObjectByType<EverydayView>(),
				"_session"
			);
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

			var saved = JsonUtility.FromJson<Profile>(File.ReadAllText(profilePath));
			Assert.That(saved.attempts, Is.EqualTo(profile.attempts));
			Assert.That(saved.lastUnit, Is.EqualTo(resumeUnitId));
			if (Shown("lessonDone"))
			{
				Press("doneHome");
				yield return WaitFor(() => Shown("homeScreen"));
			}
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

			Assert.That(Root.Q<Label>("topicRule").text.Length, Is.GreaterThan(50));
			Press("continueButton");
			Assert.That(Shown("lessonIntro"), Is.True);
			Press("beginButton");
			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			var session = GetPrivateField<LessonSession>(view, "_session");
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
			Assert.That(Root.Q<Button>("hintButton").text, Is.EqualTo("Первое слово"));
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

			var saved = JsonUtility.FromJson<Profile>(
				File.ReadAllText(Path.Combine(_directory, "adult-english-v1.json"))
			);
			Assert.That(saved.attempts, Is.EqualTo(initialProfile.attempts + 2));
			Assert.That(saved.lastUnit, Is.EqualTo(resumeUnit.id));
			Assert.That(saved.items.Single(x => x.id == firstExercise.id).failed, Is.True);
			Assert.That(saved.items.Single(x => x.id == preCompletedBuild.id).successes, Is.EqualTo(1));
			var saveDocument = JsonUtility.FromJson<ProfileDocument>(
				File.ReadAllText(Path.Combine(_directory, ProfileRepository.Slot + ".json"))
			);
			var checkpoint = saveDocument.checkpoint;
			Assert.That(checkpoint, Is.Not.Null);
			Assert.That(checkpoint.cursor, Is.LessThan(checkpoint.plan.steps.Length));
			var expectedStep = checkpoint.plan.steps[checkpoint.cursor];
			var expectedUnit = curriculum.units.Single(unit => unit.id == expectedStep.unitId);
			var expectedExercise = expectedUnit.exercises.Single(card => card.id == expectedStep.exerciseId);
			Assert.That(
				checkpoint.outcomes[checkpoint.cursor - 1].exerciseId,
				Is.EqualTo("a2.agree-on-time.recall.meeting")
			);
			var previousUnit = curriculum.UnitFor(checkpoint.outcomes[checkpoint.cursor - 1].exerciseId);
			bool expectIntro = previousUnit != expectedUnit && saved.items.All(item => item.id != expectedExercise.id);
			yield return DestroyOwners();

			SceneManager.LoadScene("Boot");
			string expectedAttempts = (initialProfile.attempts + 2).ToString();
			yield return WaitFor(
				() => Shown("homeScreen") && Root.Q<Label>("statSeen").text == expectedAttempts,
				"home screen with cumulative attempt count after restart"
			);

			Assert.That(
				UnityEngine.Object.FindObjectsByType<EnglishBootstrap>().Length,
				Is.EqualTo(1)
			);
			Press("continueButton");
			Assert.That(Shown("lessonIntro"), Is.EqualTo(expectIntro));
			Assert.That(Root.Q<Label>("lessonStep").text, Is.EqualTo($"Шаг {checkpoint.cursor + 1} из {checkpoint.plan.steps.Length}"));
			Assert.That(Root.Q<Label>("prompt").text, Is.EqualTo(expectedExercise.prompt));
			if (expectIntro)
				Assert.That(Root.Q<Label>("introRule").text, Is.EqualTo(expectedUnit.rule));
		}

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

			var beforeRating = JsonUtility.FromJson<Profile>(File.ReadAllText(path));
			Press("rateEasy");
			Assert.That(Shown("coldRecallNote"), Is.True);
			Assert.That(Shown("coldRecallButton"), Is.True);
			var afterRating = JsonUtility.FromJson<Profile>(File.ReadAllText(path));
			Assert.That(afterRating.attempts, Is.EqualTo(beforeRating.attempts));
			Assert.That(afterRating.items.Single(item => item.id == target.id).recalls,
				Is.EqualTo(beforeRating.items.Single(item => item.id == target.id).recalls));

			Press("coldRecallButton");
			Assert.That(Shown("lessonDone"), Is.False);
			Assert.That(Shown("choices"), Is.False);
			Assert.That(Shown("assembly"), Is.False);
			Assert.That(Shown("pairs"), Is.False);
			Assert.That(Shown("answerInput"), Is.True);
			var beforeAnswer = JsonUtility.FromJson<Profile>(File.ReadAllText(path));
			Assert.That(beforeAnswer.attempts, Is.EqualTo(beforeRating.attempts));

			Root.Q<TextField>("answerInput").value = target.answers[0];
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));
			var afterRecall = JsonUtility.FromJson<Profile>(File.ReadAllText(path));
			Assert.That(afterRecall.attempts, Is.EqualTo(beforeRating.attempts + 1));
			Assert.That(afterRecall.items.Single(item => item.id == target.id).recalls,
				Is.EqualTo(beforeRating.items.Single(item => item.id == target.id).recalls + 1));
			Press("advanceButton");
			Assert.That(Shown("lessonDone"), Is.True);
			Assert.That(Shown("rateRow"), Is.False);
		}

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

			Assert.That(Root.Q<Label>("statSeen").text, Is.EqualTo(document.items.Count.ToString()));
			Assert.That(Root.Q<Button>("continueButton").enabledSelf, Is.False);
			Assert.That(Root.Q<Label>("checkpointRecoveryNote").text, Does.Contain("Ваш прогресс сохранён"));
			Press("checkpointDiscard");
			yield return WaitFor(() => Shown("lessonScreen") && !Shown("checkpointRecovery"));

			var saved = JsonUtility.FromJson<ProfileDocument>(File.ReadAllText(path));
			Assert.That(saved.CheckpointOrNull, Is.Null);
			Assert.That(saved.attempts, Is.EqualTo(document.attempts));
			Assert.That(saved.lastUnit, Is.EqualTo(savedUnitId));
			Assert.That(Root.Q<Label>("lessonTopic").text, Is.EqualTo(fallbackUnit.title));
			Assert.That(Root.Q<Label>("lessonStep").text, Does.StartWith("Шаг 1 из"));
		}

		[UnityTest]
		public IEnumerator ApplicationPauseStopsListeningPlayback()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen"));

			var playback = new ListeningPlaybackProbe();
			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			view.ConfigureListeningPlayback(playback);
			view.SendMessage("OnApplicationPause", true);

			Assert.That(playback.Stops, Is.EqualTo(1));
		}

		[UnityTest]
		public IEnumerator DialogueIsReadableBeforeAnswerAndSavesAGuidedChoice()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var unit = curriculum.units.Single(x => x.id == "a1.introductions");
			var profile = new Profile();
			foreach (var card in unit.exercises.Where(x => !x.IsDialogue))
			{
				profile = LearningPolicy.Record(profile, unit.id, card, true, false, DateTime.UtcNow);
			}
			Directory.CreateDirectory(_directory);
			string path = Path.Combine(_directory, "adult-english-v1.json");
			File.WriteAllText(path, JsonUtility.ToJson(profile));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Press("startButton");
			Press("beginButton");
			Assert.That(Shown("dialogueText"), Is.True);
			Assert.That(Root.Q<Label>("dialogueText").text, Does.Contain("Maya:"));
			Assert.That(Shown("feedback"), Is.False);
			Assert.That(Shown("choices"), Is.True);
			Assert.That(Shown("answerInput"), Is.False);
			var support = Enumerable.Range(0, 4).Select(i => Root.Q<Button>("option" + i)).Single(x => x.text == "support");
			Press(support.name);
			yield return WaitFor(() => Shown("advanceButton"));

			Assert.That(Root.Q<Label>("explanation").text, Does.Contain("службе поддержки"));
			var saved = JsonUtility.FromJson<Profile>(File.ReadAllText(path));
			var dialogue = saved.items.Single(x => x.id.Contains(".dialogue."));
			Assert.That(dialogue.successes, Is.EqualTo(1));
			Assert.That(dialogue.recalls, Is.Zero);
		}

		private Exercise PrepareMatchingCard()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var unit = curriculum.units.Single(x => x.id == "a1.introductions");
			var matching = unit.exercises.Single(x => x.HasPairs);
			var profile = new Profile();
			foreach (var card in unit.exercises.Where(x => x != matching))
			{
				profile = LearningPolicy.Record(profile, unit.id, card, true, false, DateTime.UtcNow);
			}
			Directory.CreateDirectory(_directory);
			File.WriteAllText(Path.Combine(_directory, "adult-english-v1.json"), JsonUtility.ToJson(profile));
			return matching;
		}

		private Button PairLeft(int index) => Root.Q<Button>("pairLeft" + index);

		private Button PairRight(Exercise matching, string meaning) =>
			Enumerable.Range(0, matching.pairs.Length).Select(i => Root.Q<Button>("pairRight" + i))
				.Single(x => x.text == meaning);

		[UnityTest]
		public IEnumerator MatchingPairsLockEachRightPairAndSaveOneGuidedAttempt()
		{
			var matching = PrepareMatchingCard();
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Press("startButton");
			Press("beginButton");
			Assert.That(Shown("pairs"), Is.True);
			Assert.That(Shown("choices"), Is.False);
			Assert.That(Shown("answerInput"), Is.False);
			Assert.That(Shown("checkButton"), Is.False);
			Assert.That(Shown("context"), Is.False);
			Assert.That(PairLeft(0).text, Is.EqualTo(matching.pairs[0].left));
			for (int i = 0; i < matching.pairs.Length; i++)
			{
				Press(PairLeft(i).name);
				Assert.That(PairLeft(i).ClassListContains("selected"), Is.True);
				Press(PairRight(matching, matching.pairs[i].right).name);
				Assert.That(PairLeft(i).enabledSelf, Is.False);
				Assert.That(PairLeft(i).ClassListContains("pair-matched"), Is.True);
			}
			yield return WaitFor(() => Shown("advanceButton"));

			Assert.That(Root.Q("feedback").ClassListContains("incorrect"), Is.False);
			Assert.That(Shown("expectedAnswer"), Is.False);
			var saved = JsonUtility.FromJson<Profile>(File.ReadAllText(Path.Combine(_directory, "adult-english-v1.json")))
				.items.Single(x => x.id == matching.id);
			Assert.That(saved.successes, Is.EqualTo(1));
			Assert.That(saved.recalls, Is.Zero);
		}

		[UnityTest]
		public IEnumerator AWrongPairIsMarkedCountedAndSavedAsAMistake()
		{
			var matching = PrepareMatchingCard();
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Press("startButton");
			Press("beginButton");
			Press(PairLeft(0).name);
			Press(PairRight(matching, matching.pairs[1].right).name);
			Assert.That(PairLeft(0).ClassListContains("pair-wrong"), Is.True);
			Assert.That(PairLeft(0).enabledSelf, Is.True);
			Assert.That(PairLeft(0).ClassListContains("selected"), Is.False);
			Assert.That(Shown("advanceButton"), Is.False);
			for (int i = 0; i < matching.pairs.Length; i++)
			{
				Press(PairLeft(i).name);
				Press(PairRight(matching, matching.pairs[i].right).name);
			}
			yield return WaitFor(() => Shown("advanceButton"));

			Assert.That(Root.Q("feedback").ClassListContains("incorrect"), Is.True);
			var saved = JsonUtility.FromJson<Profile>(File.ReadAllText(Path.Combine(_directory, "adult-english-v1.json")))
				.items.Single(x => x.id == matching.id);
			Assert.That(saved.failed, Is.True);
			Assert.That(saved.successes, Is.Zero);
		}

		[UnityTest]
		public IEnumerator WordFilterAndAssemblyUndoSaveGuidedAttempt()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var unit = curriculum.units.Single(x => x.id == "a2.word-choice");
			var cardToAssemble = unit.exercises.Single(x => x.id == "a2.word-choice.04");
			var profile = new Profile();
			foreach (var card in unit.exercises.Where(x => !x.HasTokens))
			{
				profile = LearningPolicy.Record(profile, unit.id, card, true, false, DateTime.UtcNow);
			}
			Directory.CreateDirectory(_directory);
			string path = Path.Combine(_directory, "adult-english-v1.json");
			File.WriteAllText(path, JsonUtility.ToJson(profile));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Press("filterPhrasal");
			Assert.That(
				Root.Q<Label>("topicTitle").text,
				Is.EqualTo(curriculum.units.First(x => x.track == Unit.PhrasalTrack).title)
			);
			Assert.That(Shown("levelTabs"), Is.False);
			Assert.That(Root.Q("topicPreview").ClassListContains("topic-phrasal"), Is.True);
			Assert.That(Shown("topicRule"), Is.False);
			Press("previewRule");
			Assert.That(Shown("topicRule"), Is.True);
			Press("filterWords");
			int wordIndex = Array.IndexOf(curriculum.units.Where(x => x.track == Unit.WordTrack).ToArray(), unit);
			for (int i = 0; i < wordIndex; i++)
			{
				Press("nextUnit");
			}
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(unit.title));
			Assert.That(Root.Q("topicPreview").ClassListContains("topic-words"), Is.True);
			Assert.That(Shown("topicRule"), Is.False);
			Assert.That(Root.Q<ProgressBar>("topicMeter").value, Is.EqualTo(profile.items.Count));
			Press("startButton");
			Press("beginButton");
			Assert.That(Shown("assembly"), Is.True);
			Assert.That(Shown("answerInput"), Is.False);
			Assert.That(Root.Q<Button>("checkButton").enabledSelf, Is.False);
			Button Word(string value) => Enumerable.Range(0, cardToAssemble.tokens.Length)
				.Select(i => Root.Q<Button>("token" + i)).Single(x => x.text == value);

			Press(Word("trying").name);
			Assert.That(Word("trying").enabledSelf, Is.False);
			Press("assemblyUndo");
			Assert.That(Word("trying").enabledSelf, Is.True);
			foreach (string token in cardToAssemble.tokens)
			{
				Press(Word(token).name);
			}
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			var saved = JsonUtility.FromJson<Profile>(File.ReadAllText(path)).items
				.Single(x => x.id == cardToAssemble.id);
			Assert.That(saved.successes, Is.EqualTo(1));
			Assert.That(saved.recalls, Is.Zero);
		}

		[UnityTest]
		public IEnumerator BusScenarioMovesFromRecognitionToIndependentRecall()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var unit = curriculum.units.Single(x => x.id == "a1.bus-stop");
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Press("levelA1");
			int topicIndex = Array.IndexOf(curriculum.units.Where(x => x.level == unit.level).ToArray(), unit);
			for (int i = 0; i < topicIndex; i++)
				Press("nextUnit");
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(unit.title));
			var speaker = new StartedWordSpeech();
			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			view.ConfigureWordSpeech(speaker);
			view.ConfigureListeningPlayback(new ListeningPlaybackProbe());
			Press("startButton");
			view.ConfigureWordSpeech(speaker);
			view.SendMessage("ShowIntroduction");
			Assert.That(Root.Q<Label>("introRule").text, Does.Contain("Get off"));
			Assert.That(Shown("modelPractice"), Is.True);
			Assert.That(Root.Q<Button>("playRecording").enabledSelf, Is.False);
			Assert.That(Shown("speakModel"), Is.True);
			Press("speakModel");
			Assert.That(speaker.Term, Is.EqualTo(unit.modelPhrase));
			Press("beginButton");
			yield return PlayListeningSource(unit.exercises[0], speaker);

			Assert.That(Shown("choices"), Is.True);
			var option = Enumerable.Range(0, 4).Select(i => Root.Q<Button>("option" + i)).Single(x => x.text == "go");
			Press(option.name);
			yield return WaitFor(() => Shown("advanceButton"));

			Press("advanceButton");

			Assert.That(Shown("assembly"), Is.True);
			var assembly = unit.exercises.First(x => x.HasTokens);
			yield return PlayListeningSource(assembly, speaker);
			Assert.That(assembly.HasDistractors, Is.True);
			Button[] buttons = Enumerable.Range(0, assembly.tokens.Length + assembly.distractors.Length)
				.Select(i => Root.Q<Button>("token" + i)).ToArray();
			Assert.That(buttons.Select(x => x.text), Is.SupersetOf(assembly.distractors));
			foreach (string token in assembly.tokens)
				Press(buttons.Single(x => x.text == token).name);
			Assert.That(buttons.Where(x => assembly.distractors.Contains(x.text)).All(x => !x.enabledSelf), Is.True);
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			Press("advanceButton");

			int exerciseIndex = 2;
			foreach (string answer in new[]
				{ "off", "next", "6", "I will get off at the next stop.", "8", "I'll take bus 7" })
			{
				Exercise currentExercise = unit.exercises[exerciseIndex++];
				yield return PlayListeningSource(currentExercise, speaker);
				bool choice = answer is "next" or "6";
				Assert.That(Shown("choices"), Is.EqualTo(choice));
				Assert.That(Shown("answerInput"), Is.EqualTo(!choice));
				Assert.That(Shown("dialogueText"), Is.EqualTo(answer == "next"));
				if (answer == "8")
				{
					Assert.That(Shown("sourceTranscript"), Is.False);
					Assert.That(Root.Q<Button>("speakSource").text, Is.EqualTo("Послушать онлайн"));
					Assert.That(speaker.Term, Is.EqualTo(unit.exercises[6].speechText));
					Assert.That(Root.Q<Button>("speakSource").enabledSelf, Is.True);
					Assert.That(Shown("sourceTranscript"), Is.False);
				}
				if (choice)
					Press(Enumerable.Range(0, 4).Select(i => Root.Q<Button>("option" + i)).Single(x => x.text == answer).name);
				else
				{
					Root.Q<TextField>("answerInput").value = answer;
					Press("checkButton");
				}
				yield return WaitFor(() => Shown("advanceButton"));

				Press("advanceButton");
			}

			string path = Path.Combine(_directory, "adult-english-v1.json");
			var saved = JsonUtility.FromJson<Profile>(File.ReadAllText(path));
			Assert.That(saved.items.Count(x => x.successes == 1), Is.EqualTo(8));
			Assert.That(saved.items.Count(x => x.recalls == 1), Is.EqualTo(4));
			Assert.That(saved.items.Single(x => x.id == "a1.bus-stop.06").recalls, Is.EqualTo(1));
			Assert.That(Shown("choices"), Is.False);
			Assert.That(Shown("assembly"), Is.False);
			Assert.That(Shown("answerInput"), Is.True);
		}

		[UnityTest]
		public IEnumerator OfflineListeningWithoutPlaybackRequiresTranscriptAndDoesNotAwardRecall()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			const string exerciseId = "a1.bus-stop.25";
			var unit = curriculum.UnitFor(exerciseId);
			var exercise = unit.exercises.Single(card => card.id == exerciseId);
			Assert.That(exercise.HasRecording, Is.False);
			var profile = new Profile();
			DateTime now = DateTime.UtcNow;
			foreach (var card in unit.exercises.Where(card => card.id != exerciseId))
				profile = LearningPolicy.Record(profile, unit.id, card, true, false, now);

			Directory.CreateDirectory(_directory);
			string path = Path.Combine(_directory, "adult-english-v1.json");
			File.WriteAllText(path, JsonUtility.ToJson(profile));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			typeof(EverydayView).GetField(
				"_wordSpeech",
				System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic
			).SetValue(view, null);
			SetPrivateField(view, "_selected", Array.IndexOf(curriculum.units, unit));
			view.SendMessage("RenderTopic");
			Press("startButton");
			Press("beginButton");

			Assert.That(Shown("sourcePractice"), Is.True);
			Assert.That(Shown("speakSource"), Is.False);
			Assert.That(Shown("showSource"), Is.True);
			Assert.That(Shown("sourceTranscript"), Is.False);
			Assert.That(Root.Q<Label>("sourceStatus").text, Does.Contain("недоступна"));
			Assert.That(Root.Q<Label>("assistedStatus").text, Is.Empty);
			int previousAttempts = profile.attempts;

			Root.Q<TextField>("answerInput").value = "River Road";
			Press("checkButton");
			Assert.That(Shown("advanceButton"), Is.False);
			Assert.That(Root.Q<Label>("saveStatus").text, Does.Contain("послушайте"));
			Assert.That(JsonUtility.FromJson<Profile>(File.ReadAllText(path)).attempts, Is.EqualTo(previousAttempts));

			Press("showSource");
			Assert.That(Shown("sourceChannelStatus"), Is.True);
			Assert.That(Root.Q<Label>("sourceChannelStatus").text, Does.Contain("Канал чтения"));
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			var saved = JsonUtility.FromJson<Profile>(File.ReadAllText(path));
			var progress = saved.items.Single(item => item.id == exerciseId);
			Assert.That(saved.attempts, Is.EqualTo(previousAttempts + 1));
			Assert.That(progress.successes, Is.Zero);
			Assert.That(progress.recalls, Is.Zero);
			Press("advanceButton");
			Assert.That(Shown("lessonDone"), Is.True);
		}

		[UnityTest]
		public IEnumerator BusDriverTranscriptIsAssistedAndListeningRecallRequiresStartedPlayback()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			const string exerciseId = "a1.bus-stop.25";
			var unit = curriculum.UnitFor(exerciseId);
			var exercise = unit.exercises.Single(card => card.id == exerciseId);
			var profile = new Profile();
			var now = DateTime.UtcNow;
			foreach (var card in unit.exercises.Where(card => card.id != exerciseId))
			{
				profile = LearningPolicy.Record(profile, unit.id, card, true, false, now);
			}
			Directory.CreateDirectory(_directory);
			string path = Path.Combine(_directory, "adult-english-v1.json");
			File.WriteAllText(path, JsonUtility.ToJson(profile));

			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			var speaker = new UnavailableWordSpeech();
			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			SetPrivateField(view, "_selected", Array.IndexOf(curriculum.units, unit));
			view.SendMessage("RenderTopic");
			GetPrivateField<Curriculum>(view, "_curriculum").UnitById(unit.id).status = UnitStatus.Reviewed;
			view.ConfigureWordSpeech(speaker);
			Press("startButton");
			Press("beginButton");
			Assert.That(Root.Q<Label>("context").text, Is.EqualTo(exercise.context));
			Assert.That(Shown("sourceTranscript"), Is.False);
			Assert.That(Shown("sourceChannelStatus"), Is.False);
			Press("speakSource");
			Assert.That(speaker.Term, Is.EqualTo(exercise.speechText));
			Assert.That(Root.Q<Label>("assistedStatus").text, Is.Empty);
			Press("showSource");
			Assert.That(Shown("sourceTranscript"), Is.True);
			Assert.That(Shown("sourceChannelStatus"), Is.True);
			Assert.That(Root.Q<Label>("sourceChannelStatus").text, Does.Contain("Канал чтения"));
			Press("showSource");
			Assert.That(Shown("sourceTranscript"), Is.False);
			Assert.That(Root.Q<Label>("assistedStatus").text, Is.Not.Empty);
			Root.Q<TextField>("answerInput").value = "River Road";
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			var assistedProfile = JsonUtility.FromJson<Profile>(File.ReadAllText(path));
			var assisted = assistedProfile.items.Single(x => x.id == exerciseId);
			Assert.That(assisted.failed, Is.False);
			Assert.That(assisted.successes, Is.Zero);
			Assert.That(assisted.recalls, Is.Zero);
			Press("advanceButton");
			Assert.That(Shown("lessonDone"), Is.True);
			Assert.That(Shown("doneCanDoTitle"), Is.False);
			Press("doneHome");

			assistedProfile.items.Single(x => x.id == exerciseId).repairTicks = 0;
			assistedProfile.items.Single(x => x.id == exerciseId).dueTicks = DateTime.UtcNow.AddMinutes(-1).Ticks;
			File.WriteAllText(path, JsonUtility.ToJson(assistedProfile));
			yield return DestroyOwners();
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));
			Assert.That(Shown("reviewButton"), Is.True);
			view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			GetPrivateField<Curriculum>(view, "_curriculum").UnitById(unit.id).status = UnitStatus.Reviewed;
			Press("reviewButton");
			Press("beginButton");
			Assert.That(Root.Q<Label>("context").text, Is.EqualTo(exercise.context));
			Assert.That(Shown("sourceTranscript"), Is.False);
			Assert.That(Shown("sourceChannelStatus"), Is.False);
			Assert.That(Root.Q<Label>("assistedStatus").text, Is.Empty);
			var startedSpeaker = new StartedWordSpeech();
			UnityEngine.Object.FindAnyObjectByType<EverydayView>().ConfigureWordSpeech(startedSpeaker);
			Press("speakSource");
			yield return WaitFor(() => startedSpeaker.Term == exercise.speechText &&
				Root.Q<Label>("sourceStatus").text == string.Empty);
			Root.Q<TextField>("answerInput").value = "River Road";
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			Assert.That(Shown("sourceTranscript"), Is.True);
			Assert.That(Root.Q<Label>("assistedStatus").text, Is.Empty);
			var independent = JsonUtility.FromJson<Profile>(File.ReadAllText(path)).items
				.Single(x => x.id == exerciseId);
			Assert.That(independent.successes, Is.EqualTo(1));
			Assert.That(independent.recalls, Is.EqualTo(1));
		}

		[UnityTest]
		public IEnumerator PlanResultShowsCanDoConfirmedByIndependentTypedRecall()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var candidate = curriculum.units
				.Where(unit => unit.canDo != null && UnitStatus.IsEligibleForToday(unit.status))
				.SelectMany(unit => unit.exercises
					.Where(card => card.lesson > 0 && card.options.Length == 0 && !card.HasTokens && !card.HasPairs &&
						unit.exercises.Any(sibling => sibling.id != card.id && sibling.lesson == card.lesson))
					.Select(card => new { Unit = unit, Card = card }))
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
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Press("continueButton");
			Assert.That(Shown("lessonIntro"), Is.True);
			Press("beginButton");
			Assert.That(Shown("answerInput"), Is.True);
			Root.Q<TextField>("answerInput").value = candidate.Card.answers[0];
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));
			Press("advanceButton");
			Assert.That(Shown("lessonDone"), Is.True);
			Assert.That(Shown("doneCanDo"), Is.True);
			StringAssert.Contains(candidate.Unit.canDo[candidate.Card.lesson - 1], Root.Q<Label>("doneCanDo").text);
			Press("doneContinue");
			yield return WaitFor(() => Shown("lessonIntro") || Shown("exerciseBody"));
			if (Shown("lessonIntro"))
				Press("beginButton");

			for (int index = 1; index < expectedPlan.steps.Length; index++)
			{
				Press("skipButton");
				yield return WaitFor(() => Shown("advanceButton"));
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
			var missionSession = GetPrivateField<MissionSession>(view, "_missionSession");
			var firstNode = mission.nodes.Single(node => node.id == missionSession.CurrentNodeId);
			var firstTransition = firstNode.transitions[0];
			Root.Q<TextField>("missionAnswer").value = firstTransition.responseAlternatives[0];
			Press("missionSubmit");
			var secondNode = mission.nodes.Single(node => node.id == firstTransition.nextNodeId);
			yield return WaitFor(() => missionSession.CurrentNodeId == secondNode.id &&
				Root.Q<Label>("missionPrompt").text == secondNode.learnerPrompt);
			Root.Q<TextField>("missionAnswer").value = secondNode.transitions[0].responseAlternatives[0];
			Press("missionSubmit");
			yield return WaitFor(() => Root.Q<Label>("missionResultTitle").text == "Диалог завершён");
			Assert.That(Shown("missionPlanCanDo"), Is.True);
			StringAssert.Contains(candidate.Unit.canDo[candidate.Card.lesson - 1], Root.Q<Label>("missionPlanCanDo").text);
			StringAssert.Contains("не диалогом", Root.Q<Label>("missionPlanCanDoTitle").text);
			Press("missionFinish");
			yield return WaitFor(() => Shown("homeScreen"));
			SetPrivateField(view, "_missionSessionFactory", null);
			var continuationProfile = JsonUtility.FromJson<Profile>(File.ReadAllText(path));
			var continuationRequest = new SessionRequest
			{
				source = SessionPlanner.TodaySource,
				budget = 10,
				seed = continuationProfile.attempts,
				resumeUnitId = candidate.Unit.id,
				maxRepairs = 2
			};
			var continuationPlan = BuildExpectedPlan(
				continuationRequest,
				curriculum,
				continuationProfile,
				DateTime.UtcNow,
				false
			);
			Assert.That(continuationPlan.steps, Is.Not.Empty);
			Press("continueButton");
			Assert.That(Shown("lessonIntro"), Is.True);
			Assert.That(
				Root.Q<Label>("lessonStep").text,
				Is.EqualTo($"Шаг 1 из {continuationPlan.steps.Length}")
			);
			Press("beginButton");
			for (int index = 0; index < continuationPlan.steps.Length; index++)
			{
				Press("skipButton");
				yield return WaitFor(() => Shown("advanceButton"));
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
			SetPrivateField(view, "_selected", Array.IndexOf(curriculum.units, unit));
			view.SendMessage("RenderTopic");
			Press("startButton");
			if (Shown("lessonIntro"))
				Press("beginButton");
			Assert.That(Shown("choices"), Is.True);
			var wrong = Enumerable.Range(0, 4)
				.Select(index => Root.Q<Button>("option" + index))
				.First(option => !AnswerMatcher.Matches(option.text, exercise.answers));
			Press(wrong.name);
			yield return WaitFor(() => Shown("advanceButton"));

			var saved = JsonUtility.FromJson<Profile>(File.ReadAllText(path)).items.Single(x => x.id == exerciseId);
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
		public IEnumerator VocabularySearchShowsSavedRecallAfterMistakeAndRestart()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			var speaker = new UnavailableWordSpeech();
			UnityEngine.Object.FindAnyObjectByType<EverydayView>().ConfigureWordSpeech(speaker);
			Press("vocabularyButton");
			Assert.That(Shown("vocabularyScreen"), Is.True);
			Root.Q<DropdownField>("vocabularyScope").index = 1;
			var search = Root.Q<TextField>("vocabularySearch");
			search.value = "oak";
			Assert.That(Root.Q("vocabularyRow0").Q<Label>(className: "vocabulary-term").text, Does.StartWith("oak"));
			Assert.That(Root.Q("vocabularyRow0").Q<Button>().ClassListContains("hidden"), Is.True);
			var pronunciation = Root.Q("vocabularyRow0").Q<Button>(className: "vocabulary-speak");
			Assert.That(pronunciation.ClassListContains("hidden"), Is.False);
			using (var submit = NavigationSubmitEvent.GetPooled())
			{
				submit.target = pronunciation;
				pronunciation.SendEvent(submit);
			}
			yield return WaitFor(() => Root.Q<Label>("vocabularySpeechStatus").text.Contains("недоступна"));

			Assert.That(speaker.Term, Is.EqualTo("oak"));

			Root.Q<DropdownField>("vocabularyScope").index = 0;
			Root.Q<DropdownField>("vocabularyLevel").value = "C1";
			Root.Q<DropdownField>("vocabularyKind").index = 3;
			search.value = "вывести";
			Assert.That(
				Root.Q("vocabularyRow0").Q<Label>(className: "vocabulary-term").text,
				Does.StartWith("phase out")
			);
			PressVocabularyExercise();
			Assert.That(Root.Q<Label>("context").text, Does.Contain("old system"));
			Root.Q<TextField>("answerInput").value = "phase in";
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			Press("homeButton");
			Root.Q<DropdownField>("vocabularyScope").index = 2;
			Assert.That(VocabularyEntryStatus(), Does.Contain("Нужно повторить"));
			PressVocabularyExercise();
			Assert.That(Root.Q<Label>("context").text, Does.Contain("printed invoices"));
			Root.Q<TextField>("answerInput").value = "phase out";
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			Press("homeButton");
			Assert.That(Shown("vocabularyEmpty"), Is.True);

			yield return DestroyOwners();

			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && Root.Q<Label>("statSeen").text == "1");

			Press("vocabularyButton");
			Root.Q<TextField>("vocabularySearch").value = "phase out";
			Assert.That(VocabularyEntryStatus(), Does.Contain("Вспомнили самостоятельно"));
		}

		[UnityTest]
		public IEnumerator VocabularyAdvanceReturnsToTheFilteredListAndPreservesCourseTopic()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			string courseTopic = Root.Q<Label>("topicTitle").text;
			Press("vocabularyButton");
			Root.Q<DropdownField>("vocabularyLevel").value = "C1";
			Root.Q<DropdownField>("vocabularyKind").index = 3;
			Root.Q<TextField>("vocabularySearch").value = "вывести";
			Assert.That(
				Root.Q("vocabularyRow0").Q<Label>(className: "vocabulary-term").text,
				Does.StartWith("phase out")
			);

			PressVocabularyExercise();
			Root.Q<TextField>("answerInput").value = "phase out";
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));
			Press("advanceButton");

			Assert.That(Shown("vocabularyScreen"), Is.True);
			Assert.That(Shown("lessonScreen"), Is.False);
			Assert.That(Root.Q<DropdownField>("vocabularyLevel").value, Is.EqualTo("C1"));
			Assert.That(Root.Q<DropdownField>("vocabularyKind").index, Is.EqualTo(3));
			Assert.That(Root.Q<TextField>("vocabularySearch").value, Is.EqualTo("вывести"));
			Assert.That(
				Root.Q("vocabularyRow0").Q<Label>(className: "vocabulary-term").text,
				Does.StartWith("phase out")
			);

			string profilePath = Path.Combine(_directory, "adult-english-v1.json");
			yield return WaitFor(() => File.Exists(profilePath));
			Assert.That(JsonUtility.FromJson<Profile>(File.ReadAllText(profilePath)).lastUnit, Is.Empty);
			Press("vocabularyBack");
			Assert.That(Root.Q<Label>("topicTitle").text, Is.EqualTo(courseTopic));
		}

		[UnityTest]
		public IEnumerator DarkThemeIsDefaultSwitchesLiveAndSurvivesRestart()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			var app = Root.Q("appRoot");
			Assert.That(app.ClassListContains("theme-midnight"), Is.True);
			Press("settingsButton");
			Assert.That(Shown("settingsScreen"), Is.True);
			Assert.That(Shown("homeScreen"), Is.False);
			Assert.That(Root.Q<Button>("themeMidnight").ClassListContains("selected"), Is.True);
			Press("themeDaylight");
			Assert.That(app.ClassListContains("theme-daylight"), Is.True);
			Assert.That(app.ClassListContains("theme-midnight"), Is.False);
			Assert.That(Root.Q<Button>("themeDaylight").ClassListContains("selected"), Is.True);
			Assert.That(Root.Q<Button>("themeMidnight").ClassListContains("selected"), Is.False);
			yield return WaitFor(() => !string.IsNullOrEmpty(Root.Q<Label>("settingsStatus").text));

			string path = Path.Combine(_directory, "settings-v1.json");
			Assert.That(File.ReadAllText(path), Does.Contain("daylight"));
			Press("settingsDone");
			Assert.That(Shown("homeScreen"), Is.True);
			Assert.That(Shown("settingsScreen"), Is.False);
			yield return DestroyOwners();

			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Assert.That(Root.Q("appRoot").ClassListContains("theme-daylight"), Is.True);
			Assert.That(Root.Q<Button>("themeDaylight").ClassListContains("selected"), Is.True);
		}

		private string VocabularyEntryStatus() =>
			Root.Q("vocabularyRow0").Q<Label>(className: "vocabulary-meaning").text;

		[UnityTest]
		public IEnumerator RestartAfterPlanCommitResumesNextStepWithoutCountingAgain()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var candidate = curriculum.units
				.Where(unit => UnitStatus.IsEligibleForToday(unit.status))
				.SelectMany(unit => unit.exercises
					.Where(card => card.lesson > 0 && card.options.Length == 0 && !card.HasTokens && !card.HasPairs &&
						unit.exercises.Any(sibling => sibling.id != card.id && sibling.lesson == card.lesson &&
							Array.IndexOf(unit.exercises, sibling) > Array.IndexOf(unit.exercises, card)))
					.Select(card => new { Unit = unit, Card = card, Index = Array.IndexOf(unit.exercises, card) }))
				.FirstOrDefault();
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
			Press("continueButton");
			if (Shown("lessonIntro"))
				Press("beginButton");
			Root.Q<TextField>("answerInput").value = candidate.Card.answers[0];
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			int committedAttempts = profile.attempts + 1;
			string savePath = Path.Combine(_directory, ProfileRepository.Slot + ".json");
			var savedDocument = JsonUtility.FromJson<ProfileDocument>(File.ReadAllText(savePath));
			Assert.That(savedDocument.attempts, Is.EqualTo(committedAttempts));
			Assert.That(savedDocument.checkpoint, Is.Not.Null);
			Assert.That(savedDocument.checkpoint.plan.contentVersion, Is.EqualTo(expectedPlan.contentVersion));
			Assert.That(savedDocument.checkpoint.contentVersion, Is.EqualTo(expectedPlan.contentVersion));
			yield return DestroyOwners();
			savedDocument = JsonUtility.FromJson<ProfileDocument>(File.ReadAllText(savePath));
			Assert.That(savedDocument.checkpoint.plan.contentVersion, Is.EqualTo(expectedPlan.contentVersion));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Press("continueButton");
			Assert.That(Root.Q<Label>("lessonStep").text, Is.EqualTo($"Шаг 2 из {expectedPlan.steps.Length}"));
			var nextStep = expectedPlan.steps[1];
			var nextExercise = curriculum.units.Single(unit => unit.id == nextStep.unitId).exercises
				.Single(card => card.id == nextStep.exerciseId);
			Assert.That(Root.Q<Label>("prompt").text, Is.EqualTo(nextExercise.prompt));
			Assert.That(JsonUtility.FromJson<ProfileDocument>(File.ReadAllText(savePath)).attempts, Is.EqualTo(committedAttempts));
		}

		[UnityTest]
		public IEnumerator PhrasebookListsOnlyTermsRecalledWithoutHelpAndDropsOneAfterAMistake()
		{
			var curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var unit = curriculum.units.First(x => x.exercises.Any(e => e.vocabularyTerm == "phase out"));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text)
			);

			Press("phrasebookButton");
			Assert.That(Shown("vocabularyScreen"), Is.True);
			Assert.That(Root.Q<DropdownField>("vocabularyScope").index, Is.EqualTo(3));
			Assert.That(Shown("vocabularyEmpty"), Is.True);
			Assert.That(Root.Q<Label>("vocabularyEmpty").text, Does.Contain("разговорнике"));
			Assert.That(Root.Q<Label>("vocabularyTitle").text, Is.EqualTo("Мой разговорник"));

			Root.Q<DropdownField>("vocabularyScope").index = 0;
			Root.Q<DropdownField>("vocabularyLevel").value = "C1";
			Root.Q<DropdownField>("vocabularyKind").index = 3;
			Root.Q<TextField>("vocabularySearch").value = "вывести";
			PressVocabularyExercise();
			Root.Q<TextField>("answerInput").value = "phase out";
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			Press("homeButton");
			Root.Q<DropdownField>("vocabularyLevel").index = 0;
			Root.Q<DropdownField>("vocabularyKind").index = 0;
			Root.Q<TextField>("vocabularySearch").value = string.Empty;
			Root.Q<DropdownField>("vocabularyScope").index = 3;
			Assert.That(Shown("vocabularyEmpty"), Is.False);
			Assert.That(Root.Q("vocabularyRow0").Q<Label>(className: "vocabulary-term").text, Does.StartWith("phase out"));
			Assert.That(Root.Q("vocabularyRow1").ClassListContains("hidden"), Is.True);

			int theme = Array.IndexOf(Themes.Ids, unit.theme) + 1;
			Root.Q<DropdownField>("vocabularyTheme").index = theme % Themes.Ids.Length + 1;
			Assert.That(Shown("vocabularyEmpty"), Is.True);
			Root.Q<DropdownField>("vocabularyTheme").index = theme;
			Assert.That(Shown("vocabularyEmpty"), Is.False);

			PressVocabularyExercise();
			Root.Q<TextField>("answerInput").value = "phase in";
			Press("checkButton");
			yield return WaitFor(() => Shown("advanceButton"));

			Press("homeButton");
			Assert.That(Shown("vocabularyEmpty"), Is.True);
		}

		[UnityTest]
		public IEnumerator PersonalVocabularySearchFavoriteEditAndDeleteRequireConfirmation()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Press("personalVocabularyButton");
			Assert.That(Shown("personalVocabularyScreen"), Is.True);
			Assert.That(Shown("personalVocabularyEmpty"), Is.True);
			Press("personalVocabularyAdd");
			Press("personalEntrySave");
			yield return WaitFor(() => Root.Q<Label>("personalVocabularyStatus").text.Contains("Укажите английское слово"));
			Assert.That(Shown("personalVocabularyStatus"), Is.True);
			Assert.That(Shown("personalEntryForm"), Is.True);
			Root.Q<TextField>("personalEntryTerm").value = "issue";
			Root.Q<TextField>("personalEntryMeaning").value = "a problem";
			Root.Q<TextField>("personalEntryExample").value = "I have an issue.";
			Root.Q<TextField>("personalEntrySourceNote").value = "Работа";
			Press("personalEntrySave");
			yield return WaitFor(() => Shown("personalVocabularyRow0"));

			string path = Path.Combine(_directory, PersonalVocabularyRepository.Slot + ".json");
			var saved = JsonUtility.FromJson<PersonalVocabulary>(File.ReadAllText(path));
			Assert.That(saved.entries, Has.Count.EqualTo(1));
			Assert.That(saved.entries[0].term, Is.EqualTo("issue"));
			Assert.That(saved.entries[0].meaning, Is.EqualTo("a problem"));

			Root.Q<TextField>("personalVocabularySearch").value = "Работа";
			Assert.That(Shown("personalVocabularyRow0"), Is.True);
			var row = Root.Q("personalVocabularyRow0");
			Press(row.Q<Button>(className: "personal-vocabulary-favorite"));
			yield return WaitFor(() => row.Q<Button>(className: "personal-vocabulary-favorite").text == "Убрать из избранного");
			Assert.That(JsonUtility.FromJson<PersonalVocabulary>(File.ReadAllText(path)).entries[0].favorite, Is.True);

			Press(row.Q<Button>(className: "personal-vocabulary-edit"));
			Root.Q<TextField>("personalEntryMeaning").value = "a concern";
			Press("personalEntrySave");
			yield return WaitFor(() => row.Q<Label>(className: "personal-vocabulary-detail").text.Contains("a concern"));
			Assert.That(JsonUtility.FromJson<PersonalVocabulary>(File.ReadAllText(path)).entries[0].meaning, Is.EqualTo("a concern"));

			Press(row.Q<Button>(className: "personal-vocabulary-delete"));
			Assert.That(Shown("personalDeleteConfirmation"), Is.True);
			Assert.That(JsonUtility.FromJson<PersonalVocabulary>(File.ReadAllText(path)).entries, Has.Count.EqualTo(1));
			Press("personalDeleteCancel");
			Assert.That(Shown("personalVocabularyRow0"), Is.True);
			Press(row.Q<Button>(className: "personal-vocabulary-delete"));
			Press("personalDeleteConfirm");
			yield return WaitFor(() => JsonUtility.FromJson<PersonalVocabulary>(File.ReadAllText(path)).entries.Count == 0 &&
				Shown("personalVocabularyEmpty"));
			Assert.That(Shown("personalVocabularyEmpty"), Is.True);
			Assert.That(File.Exists(Path.Combine(_directory, ProfileRepository.Slot + ".json")), Is.False);
		}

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
			Assert.That(Root.Q<Label>("introRule").text, Does.Contain("Вспомните слово"));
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
			var session = (LessonSession)typeof(EverydayView)
				.GetField("_session", BindingFlags.Instance | BindingFlags.NonPublic)
				.GetValue(view);
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Completed));
			Assert.That(session.HasPendingSave, Is.False);
			Assert.That((bool)typeof(EverydayView)
				.GetField("_busy", BindingFlags.Instance | BindingFlags.NonPublic)
				.GetValue(view), Is.False);
			Assert.That((bool)typeof(EverydayView)
				.GetField("_returnToPersonalVocabulary", BindingFlags.Instance | BindingFlags.NonPublic)
				.GetValue(view), Is.True);
			Press("doneHome");
			Assert.That(session.State, Is.EqualTo(LessonSessionState.Ready), "The done-home handler did not exit the session.");
			yield return null;
			Assert.That(Shown("personalVocabularyScreen"), Is.True, "The done-home handler did not open the personal vocabulary screen.");
			Assert.That(Shown("lessonScreen"), Is.False);
			Assert.That(Shown("personalVocabularyRow0"), Is.True, "Personal vocabulary entry was not restored in the list.");
		}

		[UnityTest]
		public IEnumerator PersonalVocabularyExportPreviewAndMergeUsesVerifiedBackup()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			Press("personalVocabularyButton");
			Press("personalVocabularyAdd");
			Root.Q<TextField>("personalEntryTerm").value = "issue";
			Root.Q<TextField>("personalEntryMeaning").value = "a problem";
			Root.Q<TextField>("personalEntryExample").value = "I have an issue.";
			Root.Q<TextField>("personalEntrySourceNote").value = "Work";
			Press("personalEntrySave");
			yield return WaitFor(() => Shown("personalVocabularyRow0"), "Personal vocabulary export fixture");

			Press("personalVocabularyExport");
			yield return WaitFor(() => Shown("personalVocabularyTransferPanel"), "Personal vocabulary export panel");
			string exportedJson = Root.Q<TextField>("personalVocabularyTransferJson").value;
			var exported = new PersonalVocabularyTransferCodec().Deserialize(exportedJson);
			Assert.That(exported.entries, Has.Length.EqualTo(1));
			Press("personalVocabularyTransferCopy");
			Assert.That(GUIUtility.systemCopyBuffer, Is.EqualTo(exportedJson));
			Press("personalVocabularyTransferClose");

			var incoming = new PersonalVocabularyExportDocument
			{
				entries = new[]
				{
					new PersonalEntry
					{
						id = "copied-issue",
						term = "issue",
						meaning = "a problem",
						example = "I have an issue.",
						sourceNote = "Work",
						createdUtc = "2026-12-11T09:00:00.0000000Z"
					},
					new PersonalEntry
					{
						id = "issue-topic",
						term = "issue",
						meaning = "a subject being discussed",
						createdUtc = "2026-12-11T09:00:00.0000000Z"
					}
				}
			};
			string importJson = new PersonalVocabularyTransferCodec().Serialize(incoming);
			Press("personalVocabularyImport");
			Root.Q<TextField>("personalVocabularyTransferJson").value = importJson;
			Press("personalVocabularyTransferPreview");
			yield return WaitFor(() => Shown("personalVocabularyTransferActions"), "Personal vocabulary import preview");
			Assert.That(Root.Q<Label>("personalVocabularyTransferStatus").text, Does.Contain("совпадений по смыслу: 1"));
			Assert.That(Root.Q<Button>("personalVocabularyTransferMerge").text, Does.Contain("2"));

			Press("personalVocabularyTransferMerge");
			string path = Path.Combine(_directory, PersonalVocabularyRepository.Slot + ".json");
			yield return WaitFor(() =>
				!Shown("personalVocabularyTransferPanel") && JsonUtility.FromJson<PersonalVocabulary>(File.ReadAllText(path)).entries.Count == 2,
				"Personal vocabulary import commit"
			);
			var saved = JsonUtility.FromJson<PersonalVocabulary>(File.ReadAllText(path));
			Assert.That(saved.entries.Any(entry => entry.meaning == "a subject being discussed"), Is.True);
			var backupFiles = Directory.GetFiles(_directory,
				PersonalVocabularyImportBackupRepository.BackupSlotPrefix + "*.json");
			Assert.That(backupFiles, Has.Length.EqualTo(1));
			var backup = JsonUtility.FromJson<PersonalVocabulary>(File.ReadAllText(backupFiles[0]));
			Assert.That(backup.entries, Has.Count.EqualTo(1));
			Assert.That(backup.entries[0].meaning, Is.EqualTo("a problem"));
			Assert.That(Root.Q<Label>("personalVocabularyStatus").text, Does.Contain("объединены"));
		}

		[UnityTest]
		public IEnumerator StoryReaderContinuesWithoutChoicePersistsPositionAndAllowsRereading()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var repository = new MemoryStoryProgressRepository();
			var progress = new StoryProgressSession(ReaderStoryCatalog(), repository, new StoryProgressDocument(), new SystemClock());
			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			typeof(EverydayView).GetField("_storyProgress", BindingFlags.Instance | BindingFlags.NonPublic)
				.SetValue(view, progress);

			Press("storiesButton");
			Assert.That(Shown("storyScreen"), Is.True);
			Assert.That(Shown("storyCard0"), Is.True);
			Assert.That(Root.Q<Label>("storyCardTitle0").text, Is.EqualTo("A delivery update"));
			Press("storyCardOpen0");
			yield return WaitFor(() => Root.Q<Label>("storyEpisodeCounter").text == "Эпизод 1 из 4", "Story first episode");
			Assert.That(Shown("storyChoice0"), Is.True);

			Press("storyAdvance");
			yield return WaitFor(() => Root.Q<Label>("storyEpisodeCounter").text == "Эпизод 2 из 4", "Continue without a choice");
			Assert.That(progress.SelectedChoiceId, Is.Empty);
			Assert.That(progress.ProgressFor("story.sample.delivery").resumeEpisodeId,
				Is.EqualTo("story.sample.delivery.episode.2"));

			Press("storyLibraryBack");
			Press("storyCardOpen0");
			yield return WaitFor(() => Root.Q<Label>("storyEpisodeCounter").text == "Эпизод 2 из 4", "Resume story episode");
			Press("storyPrevious");
			yield return WaitFor(() => Root.Q<Label>("storyEpisodeCounter").text == "Эпизод 1 из 4", "Previous story episode");
			Press("storyChoice0");
			Assert.That(progress.SelectedChoiceId, Is.EqualTo("choice.contact-service"));
			Press("storyAdvance");
			yield return WaitFor(() => Root.Q<Label>("storyEpisodeCounter").text == "Эпизод 2 из 4", "Continue after optional choice");

			Press("storyAdvance");
			yield return WaitFor(() => Root.Q<Label>("storyEpisodeCounter").text == "Эпизод 3 из 4", "Story episode three");
			Press("storyAdvance");
			yield return WaitFor(() => Root.Q<Label>("storyEpisodeCounter").text == "Эпизод 4 из 4", "Story final episode");
			Press("storyAdvance");
			yield return WaitFor(() => Root.Q<Label>("storyReaderStatus").text.Contains("История завершена"), "Story completion");
			Assert.That(progress.ProgressFor("story.sample.delivery").completed, Is.True);

			Assert.That(repository.Stored.stories.Single().completed, Is.True);

			Press("storyAdvance");
			yield return WaitFor(() => Root.Q<Label>("storyEpisodeCounter").text == "Эпизод 1 из 4", "Reread completed story");
			Assert.That(progress.ProgressFor("story.sample.delivery").completed, Is.True);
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
			Assert.That(JsonUtility.FromJson<PersonalVocabulary>(File.ReadAllText(path)).entries, Has.Count.EqualTo(2));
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
		public IEnumerator PersonalVocabularySaveFailureLeavesRetryVisibleAndAppliesOnce()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var repository = new FailOncePersonalVocabularyRepository();
			var vocabulary = new PersonalVocabularySession(repository, new PersonalVocabulary(), new SystemClock());
			SetPrivateField(UnityEngine.Object.FindAnyObjectByType<EverydayView>(), "_personalVocabulary", vocabulary);
			Press("personalVocabularyButton");
			Press("personalVocabularyAdd");
			Root.Q<TextField>("personalEntryTerm").value = "coffee";
			Root.Q<TextField>("personalEntryMeaning").value = "a drink";
			Press("personalEntrySave");
			yield return WaitFor(() => Shown("personalVocabularyRetry"));

			Assert.That(Shown("personalEntryForm"), Is.True);
			Assert.That(Root.Q<Label>("personalVocabularyStatus").text, Does.Contain("Не удалось сохранить"));
			Assert.That(vocabulary.Entries, Is.Empty);
			Press("personalVocabularyRetry");
			yield return WaitFor(() => Shown("personalVocabularyRow0") && !Shown("personalEntryForm"));

			Assert.That(repository.SaveCalls, Is.EqualTo(2));
			Assert.That(repository.Stored.entries, Has.Count.EqualTo(1));
			Assert.That(vocabulary.Entries, Has.Length.EqualTo(1));
		}

		private void PressVocabularyExercise()
		{
			var button = Root.Q("vocabularyRow0").Q<Button>();
			Assert.That(button.ClassListContains("hidden"), Is.False);
			using var submit = NavigationSubmitEvent.GetPooled();
			submit.target = button;
			button.SendEvent(submit);
		}

		private sealed class UnavailableWordSpeech : IWordSpeech
		{
			public string Term { get; private set; }
			public bool IsAvailable => true;

			public async Awaitable<AudioPlaybackResult> SpeakAsync(
				string term,
				CancellationToken cancellationToken = default
			)
			{
				Term = term;
				await Awaitable.MainThreadAsync();
				return AudioPlaybackResult.NetworkError;
			}

			public void Stop() { }
		}

		private sealed class StartedWordSpeech : ISlowWordSpeech
		{
			public string Term { get; private set; }
			public bool IsAvailable => true;
			public bool SupportsSlowPlayback => true;
			public int NormalPlayCount { get; private set; }
			public int SlowPlayCount { get; private set; }

			public async Awaitable<AudioPlaybackResult> SpeakAsync(
				string term,
				CancellationToken cancellationToken = default
			)
			{
				Term = term;
				NormalPlayCount++;
				await Awaitable.MainThreadAsync();
				return AudioPlaybackResult.Started;
			}

			public async Awaitable<AudioPlaybackResult> SpeakSlowAsync(
				string term,
				CancellationToken cancellationToken = default
			)
			{
				Term = term;
				SlowPlayCount++;
				await Awaitable.MainThreadAsync();
				return AudioPlaybackResult.Started;
			}

			public void Stop() { }
		}

		private static StoryContentCatalog ReaderStoryCatalog()
		{
			var catalog = new StoryContentCatalog
			{
				stories = new[]
				{
					new StoryDefinition
					{
						contentVersion = StoryDefinition.CurrentContentVersion,
						id = "story.sample.delivery",
						title = "A delivery update",
						level = "B1",
						status = UnitStatus.Reviewed,
						episodes = new[]
						{
							new StoryEpisodeDefinition
							{
								id = "story.sample.delivery.episode.1",
								text = "Maya checks the delivery details.",
								glosses = new[] { new StoryGlossDefinition { term = "details", meaning = "сведения" } },
								choices = new[]
								{
									new StoryChoiceDefinition
									{
										id = "choice.contact-service",
										text = "Contact the delivery service."
									}
								}
							},
							ReaderStoryEpisode(2),
							ReaderStoryEpisode(3),
							ReaderStoryEpisode(4)
						}
					}
				}
			};
			catalog.Validate();
			return catalog;
		}

		private static StoryEpisodeDefinition ReaderStoryEpisode(int index) => new()
		{
			id = "story.sample.delivery.episode." + index,
			text = "The delivery service confirms the next step."
		};

		[Serializable]
		private sealed class SaveOverride
		{
			public string _saveDirectoryOverride;
		}
	}
}
