using System.Collections;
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
	public sealed class StoryReaderPlayModeTests : BootFlowTestBase
	{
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

		[UnityTest]
		public IEnumerator StoryReaderContinuesWithoutChoicePersistsPositionAndAllowsRereading()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			var repository = new MemoryStoryProgressRepository();
			var progress = new StoryProgressSession(ReaderStoryCatalog(), repository, new StoryProgressDocument(), new SystemClock());
			var view = UnityEngine.Object.FindAnyObjectByType<EverydayView>();
			SetPrivateMember(view, "StoriesPresenter.StoryProgressSession", progress);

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
	}
}