using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LearnEnglish.Core;
using RD.Localization;
using RD.Save;
using RD.SceneFlow;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	[RequireComponent(typeof(UIDocument))]
	public sealed class EnglishBootstrap : MonoBehaviour
	{
		public const string AppSceneId = "app";
		public const string ContentPackManifestResource = "ContentPackManifest";
		public const string CurriculumResource = "Curriculum";
		public const string SkillCatalogResource = "SkillCatalog";
		public const string SkillMappingResource = "LegacyProfileMappingManifest";
		public const string MissionContentResource = "MissionContent";
		public const string DailyWordCatalogResource = "DailyWordCatalog";
		public const string PictureVocabularyCatalogResource = "PictureVocabulary/Catalog";
		public const string PictureChoiceResource = "PictureChoices";
		public const string AdventureResource = "AdventureContent";
		public const string StringsResource = "UIStrings";
		public const string SaveFolder = "EnglishEveryday";
		[SerializeField] private SceneCatalog _scenes;
		[SerializeField] private SoundBank _soundBank;
		[SerializeField] private string _saveDirectoryOverride;
		private LocalizationService _strings;
		private bool _initializing;
		private UIDocument _document;
		private Button _retry;
		private Button _recover;
		private string _damagedSlot;
		private string _saveDirectory;
		private bool _recoveryConfirmed;
		private string _fallbackBootError;
		private string _fallbackBootRetry;

		private IWordSpeech _wordSpeech;
		private IInterstitialAds _ads;
		private BankSoundEffects _sounds;

		private void Awake()
		{
			DontDestroyOnLoad(gameObject);
			_document = GetComponent<UIDocument>();
			_retry = _document.rootVisualElement.Q<Button>("bootRetry");
			_fallbackBootRetry = _retry.text;
			_fallbackBootError = _document.rootVisualElement.Q<Label>("bootError").text;
			_retry.clicked += Initialize;
			_recover = _document.rootVisualElement.Q<Button>("bootRecover");
			_recover.clicked += Recover;
		}

		private void Start() => Initialize();

		private void Recover()
		{
			if (_initializing || _damagedSlot == null)
				return;

			if (!_recoveryConfirmed)
			{
				_recoveryConfirmed = true;
				_recover.text = _strings.Get("bootRecoverConfirm");
				return;
			}

			try
			{
				DamagedSaveQuarantine.Move(_saveDirectory, _damagedSlot, DateTime.UtcNow);
			}
			catch (Exception error)
			{
				Debug.LogException(error);
				_document.rootVisualElement.Q<Label>("bootError").text = FormatBootError(
					_strings?.Get("bootError"),
					_fallbackBootError
				);
				return;
			}

			Initialize();
		}

		private async Awaitable<T> LoadSlotAsync<T>(string slot, Awaitable<T> load)
		{
			try
			{
				return await load;
			}
			catch (InvalidSaveDataException)
			{
				_damagedSlot = slot;
				throw;
			}
		}

		private async void Initialize()
		{
			if (_initializing)
				return;

			_initializing = true;
			_retry.SetEnabled(false);
			_damagedSlot = null;
			_recoveryConfirmed = false;
			_recover.AddToClassList("hidden");
			try
			{
				_strings = null;
				var table = LoadRequiredResource<LocalizedTable>(StringsResource, "<localization>");
				_strings = new LocalizationService(new JsonLocalizationProvider(table, FindTranslatedTables()));
				await _strings.SetLocaleAsync(JsonLocalizationProvider.SourceLocale);
				if (!this)
					return;

				var pack = LoadRequiredResource<ContentPackManifest>(ContentPackManifestResource, "<manifest>");
				ValidateResource(pack.packId, ContentPackManifestResource, pack.Validate);
				foreach (string variantResource in pack.variantResources)
					EnsureResourceExists(variantResource, pack.packId);

				var curriculum = LoadRequiredResource<Curriculum>(pack.unitsResource, pack.packId);
				curriculum.vocabularyReference = LoadRequiredResource<VocabularyReference>(pack.vocabularyResource, pack.packId);
				ValidateResource(pack.packId, pack.unitsResource, curriculum.Validate);
				var stories = LoadRequiredResource<StoryContentCatalog>(pack.storiesResource, pack.packId);
				ValidateResource(pack.packId, pack.storiesResource, stories.Validate);
				var adventures = LoadRequiredResource<AdventureCatalog>(AdventureResource, pack.packId);
				ValidateResource(pack.packId, AdventureResource, adventures.Validate);
				var skillCatalog = LoadRequiredResource<SkillCatalog>(pack.skillsResource, pack.packId);
				var missionContent = LoadRequiredResource<MissionContentCatalog>(pack.missionsResource, pack.packId);
				ValidateResource(pack.packId, pack.missionsResource, () => missionContent.Validate(skillCatalog));
				var dailyWordCatalog = LoadRequiredResource<DailyWordCatalog>(DailyWordCatalogResource, pack.packId);
				ValidateResource(
					pack.packId,
					DailyWordCatalogResource,
					() => dailyWordCatalog.Validate(curriculum.vocabularyReference)
				);
				var pictureVocabularyCatalog = LoadRequiredResource<PictureVocabularyCatalog>(
					PictureVocabularyCatalogResource,
					pack.packId
				);
				ValidateResource(pack.packId, PictureVocabularyCatalogResource, pictureVocabularyCatalog.Validate);
				var pictureChoices = LoadRequiredResource<PictureChoiceCatalog>(PictureChoiceResource, pack.packId);
				ValidateResource(pack.packId, PictureChoiceResource, () => pictureChoices.Validate(curriculum));
				var skillMapping = LoadRequiredResource<LegacyProfileMappingManifest>(pack.skillMappingResource, pack.packId);
				var skillLessons = ValidateResource(
					pack.packId,
					pack.unitsResource,
					() => LegacyCurriculumAdapter.Adapt(curriculum)
				);
				var indexedLessons = skillLessons
					.Concat(missionContent.EligibleTransferLessons)
					.ToArray();
				var skillIndex = ValidateResource(
					pack.packId,
					pack.skillsResource,
					() => SkillCatalogIndex.Build(skillCatalog, indexedLessons, skillMapping.exerciseSkills)
				);
				_ = ValidateResource(
					pack.packId,
					pack.skillMappingResource,
					() => LegacyProfileMappingIndex.Build(skillCatalog, indexedLessons, skillMapping)
				);
				string directory = string.IsNullOrWhiteSpace(_saveDirectoryOverride)
					? Path.Combine(UnityEngine.Application.persistentDataPath, SaveFolder)
					: _saveDirectoryOverride;
				_saveDirectory = directory;
				var store = new SaveStore(new DamagedSavePreservingStorage(directory), new UnityJsonSaveSerializer());
				var repository = new ProfileRepository(store, curriculum);
				var skillRepository = new SkillProfileRepository(store, curriculum);
				var missionSessionFactory = new MissionSessionFactory(
					curriculum,
					missionContent,
					skillCatalog,
					skillIndex,
					repository,
					skillRepository
				);
				var personalVocabularyRepository = new PersonalVocabularyRepository(store, skillCatalog);
				var storyProgressRepository = new StoryProgressRepository(store);
				var adventureProgressRepository = new AdventureProgressRepository(store);
				var weeklyReviewRepository = new WeeklyReviewRepository(store);
				var personalVocabularyTransferService = new PersonalVocabularyTransferService(
					personalVocabularyRepository,
					new PersonalVocabularyTransferCodec(skillCatalog),
					new PersonalVocabularyImportBackupRepository(store, skillCatalog),
					skillCatalog
				);
				var settingsRepository = new SettingsRepository(store);
				var sceneFlow = new RD.SceneFlow.SceneFlow(_scenes);
				var settings = await settingsRepository.LoadAsync();
				if (!this)
					return;

				var appRoot = _document.rootVisualElement.Q(className: "app");
				appRoot?.AddToClassList(AppThemes.ClassName(settings.theme));
				appRoot?.AddToClassList(AppLooks.ClassName(settings.look));
				appRoot?.AddToClassList(TextScales.ClassName(settings.textScale));
				appRoot?.EnableInClassList(AppLooks.PosterClass, AppLooks.IsPoster(settings.look));
				_document.rootVisualElement.Q<Label>("bootLoading").text = _strings.Get("bootLoading");
				var personalVocabulary = await LoadSlotAsync(PersonalVocabularyRepository.Slot, personalVocabularyRepository.LoadAsync());
				if (!this)
					return;
				var storyProgress = await LoadSlotAsync(StoryProgressRepository.Slot, storyProgressRepository.LoadAsync());
				if (!this)
					return;
				var adventureProgress = await LoadSlotAsync(AdventureProgressRepository.Slot, adventureProgressRepository.LoadAsync());
				if (!this)
					return;
				var weeklyReview = await LoadSlotAsync(WeeklyReviewRepository.Slot, weeklyReviewRepository.LoadAsync());
				if (!this)
					return;

				curriculum.SetPersonalVocabularyEntries(personalVocabulary.entries.ToArray());
				var saveState = await LoadSlotAsync(ProfileRepository.Slot, repository.LoadStateAsync());
				if (!this)
					return;

				var skillProfile = await LoadSlotAsync(SkillProfileRepository.Slot, skillRepository.LoadAsync());
				if (!this)
					return;
				LocalProfileDiagnostics.LogLearningActivity(skillProfile);

				bool skillCheckpointUnavailable = skillRepository.CheckpointUnavailable;
				var (checkpoint, checkpointInSkillProfile, checkpointConflict) = ResolveCheckpoint(
					saveState.checkpoint,
					saveState.checkpointUnavailable,
					skillProfile.sessionCheckpoint,
					skillCheckpointUnavailable,
					curriculum,
					skillIndex,
					missionSessionFactory
				);
				await sceneFlow.ChangeSceneAsync(AppSceneId, destroyCancellationToken);
				if (!this)
					return;

				var scene = SceneManager.GetSceneByPath(_scenes.GetPath(AppSceneId));
				var view = scene.GetRootGameObjects().SelectMany(x => x.GetComponentsInChildren<EverydayView>(true))
					.Single();
				_wordSpeech ??= SystemWordSpeech.Create();
				_ads ??= PlatformAds.Create();
				if (_soundBank)
					_sounds ??= new BankSoundEffects(_soundBank, transform);
				view.Construct(
					curriculum,
					pictureVocabularyCatalog,
					repository,
					saveState.profile,
					_strings,
					new SettingsSession(settingsRepository, settings),
					new SystemClock(),
					new PersonalVocabularySession(personalVocabularyRepository, personalVocabulary, new SystemClock()),
					checkpoint,
					saveState.checkpointUnavailable,
					skillRepository,
					skillProfile,
					skillIndex,
					skillLessons,
					skillCheckpointUnavailable,
					checkpointInSkillProfile,
					checkpointConflict,
					missionSessionFactory,
					personalVocabularyTransferService,
					new StoryProgressSession(stories, storyProgressRepository, storyProgress, new SystemClock()),
					new WeeklyReviewSession(weeklyReviewRepository, weeklyReview, new SystemClock()),
					new DailyWordReminderSession(
						dailyWordCatalog,
						new AndroidDailyWordNotificationScheduler(
							_strings.Get("dailyWordChannelName"),
							_strings.Get("dailyWordChannelDescription")
						)
					),
					_wordSpeech,
					_ads,
					_sounds,
					new AdventureSession(adventures, adventureProgressRepository, adventureProgress),
					pictureChoices: pictureChoices
				);
				_document.enabled = false;
			}
			catch (Exception error)
			{
				Debug.LogException(error);
				if (!this)
					return;

				var root = _document.rootVisualElement;
				var failure = root.Q<Label>("bootError");
				failure.text = FormatBootError(_strings?.Get("bootError"), _fallbackBootError);
				failure.RemoveFromClassList("hidden");
				string retryText = _strings?.Get("bootRetry");
				_retry.text = string.IsNullOrWhiteSpace(retryText) || retryText == "bootRetry"
					? _fallbackBootRetry
					: retryText;
				_retry.RemoveFromClassList("hidden");
				_retry.SetEnabled(true);
				if (_damagedSlot != null && _strings != null)
				{
					_recover.text = _strings.Get("bootRecover");
					_recover.RemoveFromClassList("hidden");
				}
			}
			finally
			{
				_initializing = false;
			}
		}

		private static string FormatBootError(string localizedMessage, string fallbackMessage)
		{
			return string.IsNullOrWhiteSpace(localizedMessage) || localizedMessage == "bootError"
				? fallbackMessage
				: localizedMessage;
		}

		private static Dictionary<string, Func<LocalizedTable>> FindTranslatedTables()
		{
			var tables = new Dictionary<string, Func<LocalizedTable>>(StringComparer.Ordinal);
			foreach (string language in JsonLocalizationProvider.Languages)
			{
				string resourceName = StringsResource + "." + language;
				if (language != JsonLocalizationProvider.SourceLocale && Resources.Load<TextAsset>(resourceName) != null)
					tables.Add(language, () => LoadRequiredResource<LocalizedTable>(resourceName, "<localization>"));
			}

			return tables;
		}

		private static T LoadRequiredResource<T>(string resourceName, string packId) where T : class
		{
			var resource = Resources.Load<TextAsset>(resourceName);
			if (resource == null)
				throw new InvalidOperationException("Content pack '" + packId + "' is missing resource '" + resourceName + "'.");

			T document;
			try
			{
				document = JsonUtility.FromJson<T>(resource.text);
			}
			catch (Exception error)
			{
				throw new InvalidOperationException("Content pack '" + packId + "' could not parse resource '" +
					resourceName + "': " + error.Message, error);
			}

			if (document == null)
				throw new InvalidOperationException("Content pack '" + packId + "' resource '" + resourceName + "' is empty.");

			return document;
		}

		private static void ValidateResource(string packId, string resourceName, Action validate)
		{
			try
			{
				validate();
			}
			catch (Exception error)
			{
				throw new InvalidOperationException("Content pack '" + packId + "' resource '" + resourceName +
					"' is invalid: " + error.Message, error);
			}
		}

		private static T ValidateResource<T>(string packId, string resourceName, Func<T> validate)
		{
			try
			{
				return validate();
			}
			catch (Exception error)
			{
				throw new InvalidOperationException("Content pack '" + packId + "' resource '" + resourceName +
					"' is invalid: " + error.Message, error);
			}
		}

		private static void EnsureResourceExists(string resourceName, string packId)
		{
			if (Resources.Load<TextAsset>(resourceName) == null)
				throw new InvalidOperationException("Content pack '" + packId + "' is missing variant resource '" + resourceName + "'.");
		}

		private static (SessionCheckpoint Checkpoint, bool InSkillProfile, bool Conflict) ResolveCheckpoint(
			SessionCheckpoint savedCheckpoint,
			bool profileCheckpointUnavailable,
			SessionCheckpoint savedSkillCheckpoint,
			bool skillCheckpointUnavailable,
			Curriculum curriculum,
			SkillCatalogIndex skillIndex,
			MissionSessionFactory missionSessionFactory
		)
		{
			SessionCheckpoint skillCheckpoint = skillCheckpointUnavailable ? null : savedSkillCheckpoint;
			bool checkpointConflict = false;
			try
			{
				if (skillCheckpoint != null)
					ValidateSkillCheckpoint(skillCheckpoint, curriculum, skillIndex, missionSessionFactory);
			}
			catch (ArgumentException)
			{
				checkpointConflict = true;
				skillCheckpoint = null;
			}

			SessionCheckpoint checkpoint = savedCheckpoint;
			if (checkpoint != null)
			{
				try
				{
					ValidateSkillCheckpoint(checkpoint, curriculum, skillIndex, missionSessionFactory);
				}
				catch (ArgumentException)
				{
					checkpointConflict = true;
					checkpoint = null;
				}
			}

			bool checkpointInSkillProfile = false;
			bool checkpointUnavailable = profileCheckpointUnavailable || skillCheckpointUnavailable;
			if (!checkpointUnavailable)
			{
				var chosen = LessonCheckpointStore.Choose(checkpoint, skillCheckpoint);
				checkpoint = chosen.Checkpoint;
				checkpointInSkillProfile = chosen.InSkillProfile;
				checkpointConflict |= chosen.Conflict;
			}

			checkpointUnavailable |= checkpointConflict;
			if (checkpointUnavailable)
				checkpoint = null;

			return (checkpoint, checkpointInSkillProfile, checkpointConflict);
		}

		private static void ValidateSkillCheckpoint(
			SessionCheckpoint checkpoint,
			Curriculum curriculum,
			SkillCatalogIndex skillCatalog,
			MissionSessionFactory missionSessionFactory
		)
		{
			checkpoint.Validate(curriculum);
			missionSessionFactory.ValidateCheckpoint(checkpoint);
			foreach (var step in checkpoint.plan.steps)
			{
				var skill = skillCatalog.FindSkillForExercise(step.exerciseId);
				if (step.isSkillStep)
				{
					var variant = skillCatalog.FindVariant(step.exerciseId);
					if (skill == null || variant == null || skill.id != step.skillId ||
						step.contextId != skillCatalog.FindContextIdForExercise(step.exerciseId) ||
						step.mode != variant.mode)
						throw new ArgumentException("Skill checkpoint mappings no longer match current authored content.");
				}
				else if (skill != null)
					throw new ArgumentException("Legacy checkpoint contains an exercise now mapped to v2.");
			}
		}

		private void OnDestroy()
		{
			(_wordSpeech as IDisposable)?.Dispose();
			(_ads as IDisposable)?.Dispose();
			_sounds?.Dispose();
			if (_retry != null)
				_retry.clicked -= Initialize;
		}
	}
}