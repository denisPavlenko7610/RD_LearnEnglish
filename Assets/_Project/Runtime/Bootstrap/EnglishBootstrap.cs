using System;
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
		public const string CurriculumResource = "Curriculum";
		public const string SkillCatalogResource = "SkillCatalog";
		public const string SkillMappingResource = "LegacyProfileMappingManifest";
		private const string VocabularyResource = "VocabularyReference";
		public const string StringsResource = "UIStrings";
		public const string SaveFolder = "EnglishEveryday";
		[SerializeField] private SceneCatalog _scenes;
		[SerializeField] private string _saveDirectoryOverride;
		private BundledListeningPlayback _listening;
		private WebWordSpeech _speech;
		private LocalizationService _strings;
		private bool _initializing;
		private UIDocument _document;
		private Button _retry;

		private void Awake()
		{
			DontDestroyOnLoad(gameObject);
			_document = GetComponent<UIDocument>();
			_retry = _document.rootVisualElement.Q<Button>("bootRetry");
			_retry.clicked += Initialize;
		}

		private void Start() => Initialize();

		private async void Initialize()
		{
			if (_initializing)
				return;

			_initializing = true;
			_retry.SetEnabled(false);
			try
			{
				var curriculum = JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(CurriculumResource).text);
				curriculum.vocabularyReference =
					JsonUtility.FromJson<VocabularyReference>(Resources.Load<TextAsset>(VocabularyResource).text);
				curriculum.Validate();
				var skillCatalog = JsonUtility.FromJson<SkillCatalog>(Resources.Load<TextAsset>(SkillCatalogResource).text);
				var skillMapping = JsonUtility.FromJson<LegacyProfileMappingManifest>(
					Resources.Load<TextAsset>(SkillMappingResource).text
				);
				var skillLessons = LegacyCurriculumAdapter.Adapt(curriculum);
				var skillIndex = SkillCatalogIndex.Build(skillCatalog, skillLessons, skillMapping.exerciseSkills);
				_ = LegacyProfileMappingIndex.Build(skillCatalog, skillLessons, skillMapping);
				var table = JsonUtility.FromJson<LocalizedTable>(Resources.Load<TextAsset>(StringsResource).text);
				DisposeServices();
				_strings = new LocalizationService(new JsonLocalizationProvider(table));
				string directory = string.IsNullOrWhiteSpace(_saveDirectoryOverride)
					? Path.Combine(UnityEngine.Application.persistentDataPath, SaveFolder)
					: _saveDirectoryOverride;
				var store = new SaveStore(directory);
				var repository = new ProfileRepository(store, curriculum);
				var skillRepository = new SkillProfileRepository(store, curriculum);
				var settingsRepository = new SettingsRepository(store);
				var sceneFlow = new RD.SceneFlow.SceneFlow(_scenes);
				_listening = new BundledListeningPlayback(transform);
				_speech = Debug.isDebugBuild ? new WebWordSpeech(transform) : null;
				await _strings.SetLocaleAsync("ru");
				if (!this)
					return;

				var settings = await settingsRepository.LoadAsync();
				if (!this)
					return;

				_document.rootVisualElement.Q(className: "app")?.AddToClassList(AppThemes.ClassName(settings.theme));
				_document.rootVisualElement.Q<Label>("bootLoading").text = _strings.Get("bootLoading");
				var saveState = await repository.LoadStateAsync();
				if (!this)
					return;

				var skillProfile = await skillRepository.LoadAsync();
				if (!this)
					return;

			bool skillCheckpointUnavailable = skillRepository.CheckpointUnavailable;
			SessionCheckpoint skillCheckpoint = skillCheckpointUnavailable ? null : skillProfile.sessionCheckpoint;
			bool checkpointConflict = false;
			try
			{
				if (skillCheckpoint != null)
					ValidateSkillCheckpoint(skillCheckpoint, curriculum, skillIndex);
			}
			catch (ArgumentException)
			{
				checkpointConflict = true;
				skillCheckpoint = null;
			}

			SessionCheckpoint checkpoint = saveState.checkpoint;
			if (checkpoint != null)
			{
				try
				{
					ValidateSkillCheckpoint(checkpoint, curriculum, skillIndex);
				}
				catch (ArgumentException)
				{
					checkpointConflict = true;
					checkpoint = null;
				}
			}

			bool checkpointInSkillProfile = false;
			bool checkpointUnavailable = saveState.checkpointUnavailable || skillCheckpointUnavailable;
			if (!checkpointUnavailable && checkpoint != null && skillCheckpoint != null)
			{
				if (checkpoint.plan.id != skillCheckpoint.plan.id)
					checkpointConflict = true;
				else if (checkpoint.cursor == skillCheckpoint.cursor &&
					JsonUtility.ToJson(checkpoint) != JsonUtility.ToJson(skillCheckpoint))
					checkpointConflict = true;
				else if (skillCheckpoint.cursor > checkpoint.cursor)
				{
					checkpoint = skillCheckpoint;
					checkpointInSkillProfile = true;
				}
			}
			else if (!checkpointUnavailable && skillCheckpoint != null)
			{
				checkpoint = skillCheckpoint;
				checkpointInSkillProfile = true;
			}

			checkpointUnavailable |= checkpointConflict;
			if (checkpointUnavailable)
				checkpoint = null;

			await sceneFlow.ChangeSceneAsync(AppSceneId, destroyCancellationToken);
				if (!this)
					return;

				var scene = SceneManager.GetSceneByPath(_scenes.GetPath(AppSceneId));
				var view = scene.GetRootGameObjects().SelectMany(x => x.GetComponentsInChildren<EverydayView>(true))
					.Single();
				view.Construct(
					curriculum,
					repository,
					saveState.profile,
					_strings,
					new SettingsSession(settingsRepository, settings),
					new SystemClock(),
					checkpoint,
					saveState.checkpointUnavailable,
					skillRepository,
					skillProfile,
					skillIndex,
					skillLessons,
					skillCheckpointUnavailable,
					checkpointInSkillProfile,
					checkpointConflict
				);
				view.ConfigureListeningPlayback(_listening);
				if (_speech != null)
				{
					view.ConfigureWordSpeech(_speech);
				}
				_document.enabled = false;
			}
			catch (Exception error)
			{
				Debug.LogException(error);
				if (!this)
					return;

				var root = _document.rootVisualElement;
				var failure = root.Q<Label>("bootError");
				failure.text = _strings?.Get("bootError") ?? error.Message;
				failure.RemoveFromClassList("hidden");
				_retry.text = _strings?.Get("bootRetry") ?? "Retry";
				_retry.RemoveFromClassList("hidden");
				_retry.SetEnabled(true);
			}
			finally
			{
				_initializing = false;
			}
		}

		private static void ValidateSkillCheckpoint(
			SessionCheckpoint checkpoint,
			Curriculum curriculum,
			SkillCatalogIndex skillCatalog
		)
		{
			checkpoint.Validate(curriculum);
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
			if (_retry != null)
				_retry.clicked -= Initialize;
			DisposeServices();
		}

		private void DisposeServices()
		{
			_listening?.Dispose();
			_listening = null;
			_speech?.Dispose();
			_speech = null;
		}
	}
}