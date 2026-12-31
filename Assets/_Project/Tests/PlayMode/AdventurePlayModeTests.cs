using System.Collections;
using System.Linq;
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
	public sealed class AdventurePlayModeTests : BootFlowTestBase
	{
		private AdventureSession Session =>
			GetPrivateMember<AdventureSession>(Object.FindAnyObjectByType<EverydayView>(), "AdventurePresenter.Session");

		[UnityTest]
		public IEnumerator FirstEpisodePlaysResumesAfterRestartAndOpensTheNextOne()
		{
			yield return OpenShelf();
			Assert.That(Shown("adventureEpisodeOpen1"), Is.False);
			Press("adventureEpisodeOpen0");
			Assert.That(Shown("adventureFox"), Is.True);
			Assert.That(Shown("lessonCompanion"), Is.False);

			yield return PlayUntil(() => Shown("adventureChoices"));
			Press("adventureChoice1");
			yield return WaitFor(() => Session.Node.id == "where", "chosen branch");
			Press("adventureNext");
			yield return WaitFor(() => Session.Node.id == "code", "branches meet");

			yield return DestroyOwners();
			yield return OpenShelf();
			Press("adventureEpisodeOpen0");
			Assert.That(Session.Node.id, Is.EqualTo("code"));
			Assert.That(Root.Q<Label>("adventureHistory0").text, Does.Contain("Where is everybody?"));

			string wrong = Session.Node.task.options.First(option => option != Session.Node.task.answers[0]);
			Press("adventureOption" + System.Array.IndexOf(Session.Node.task.options, wrong));
			Assert.That(Shown("adventureFeedback"), Is.True);
			Assert.That(Shown("adventureNext"), Is.False);

			yield return PlayUntil(() => Shown("adventureDone"));
			Assert.That(Root.Q<Label>("adventureMissedText").text, Does.Contain("Recipe"));
			Press("adventureNextEpisode");
			Assert.That(Session.Episode.id, Is.EqualTo("dustless-shelf"));

			Press("settingsButton");
			Press("settingsButton");
			Assert.That(Shown("adventureScreen"), Is.True);
			Press("mainNavToday");
			Assert.That(Shown("adventureScreen"), Is.False);
			Assert.That(Session.Episode, Is.Null);
		}

		[UnityTest]
		public IEnumerator EveryEpisodePlaysWithWrongHintedAndRevealedAnswers([Values(0, 1)] int choice)
		{
			yield return OpenShelf();
			Press("adventureEpisodeOpen0");
			for (int episode = 0; episode < LearnEnglish.Core.AdventureSeason.EpisodeCount; episode++)
			{
				int task = 0;
				int helped = 0;
				for (int step = 0; step < 60 && !Session.Finished; step++)
				{
					var node = Session.Node;
					if (Shown("adventureChoices"))
						Press("adventureChoice" + choice);
					else
					{
						if (node.HasTask)
						{
							helped += task % 4 == 0 ? 0 : 1;
							AnswerWithHelp(node.task, task++ % 4);
						}

						Press("adventureNext");
					}

					yield return WaitFor(() => Session.Finished || Session.Node != node, "next scene after " + node.id);
					yield return null;
				}

				Assert.That(Shown("adventureDone"), Is.True, "episode " + episode);
				Assert.That(Session.Missed.Count, Is.EqualTo(helped), "episode " + episode);
				if (episode + 1 < LearnEnglish.Core.AdventureSeason.EpisodeCount)
					Press("adventureNextEpisode");
			}

			Assert.That(Shown("adventureNextEpisode"), Is.False);
		}

		private void AnswerWithHelp(LearnEnglish.Core.AdventureTask task, int help)
		{
			if (help == 1)
			{
				AnswerWrong(task);
				Assert.That(Session.Solved, Is.False, task.prompt);
				Assert.That(Shown("adventureFeedback"), Is.True, task.prompt);
				Assert.That(Shown("adventureHintText") && Shown("adventureFeedbackText"), Is.False, task.prompt);
				Answer(task);
				return;
			}

			if (help == 2)
			{
				Press("adventureHint");
				Assert.That(Shown("adventureHintText"), Is.True, task.prompt);
				AnswerWrong(task);
				Assert.That(Shown("adventureHintText"), Is.False, "Hint shown twice: " + task.prompt);
				Answer(task);
				Assert.That(FeedbackTitle, Is.EqualTo("Верно"), task.prompt);
				return;
			}

			if (help == 3)
			{
				Press("adventureHint");
				Press("adventureReveal");
				Assert.That(Session.Solved, Is.True, task.prompt);
				Assert.That(FeedbackTitle, Is.EqualTo("Вот правильный ответ"), task.prompt);
				return;
			}

			Answer(task);
		}

		private string FeedbackTitle => Root.Q<Label>("adventureFeedbackTitle").text;

		private void AnswerWrong(LearnEnglish.Core.AdventureTask task)
		{
			if (task.UsesOptions)
			{
				Press("adventureOption" + System.Array.FindIndex(task.options, option => option != task.answers[0]));
				return;
			}

			if (task.kind == LearnEnglish.Core.AdventureTask.Build)
				Press("adventureTile0");
			else
				Root.Q<TextField>("adventureAnswer").value = "wrong";

			Press("adventureNext");
		}

		[UnityTest]
		public IEnumerator FinishedEpisodeOpensOrdinaryCardsOfItsTopic()
		{
			yield return OpenShelf();
			Press("adventureEpisodeOpen0");
			yield return PlayUntil(() => Shown("adventureDone"));

			Press("adventurePractice");

			yield return WaitFor(() => Shown("lessonScreen"), "topic practice");
			Assert.That(Shown("adventureScreen"), Is.False);
			Assert.That(Root.Q<Label>("lessonTopic").text, Is.EqualTo("Заказ еды и оплата"));
		}

		[UnityTest]
		public IEnumerator PracticeShowsEverySeasonWithItsReachedEpisode()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));
			yield return FillSeasonShelf();
			Assert.That(Root.Q("season1").Q("seasonCover").ClassListContains("season-cover-sunrise"), Is.True);
			Assert.That(Root.Q("season1").Q("seasonLead").ClassListContains("partner-jun"), Is.True);

			Press("seasonToTopics");
			yield return null;
			var home = Root.Q<ScrollView>("homeScreen");
			Assert.That(Root.Q("practiceFinder").worldBound.yMin, Is.EqualTo(home.contentViewport.worldBound.yMin).Within(2f));
			Assert.That(Root.panel.focusController.focusedElement, Is.SameAs(Root.Q("subjectAll")));

			PressSeason(1);
			Assert.That(Root.Q<Label>("adventureTitle").text, Is.EqualTo("Season 1"));
			Press("adventureEpisodeOpen0");
			Assert.That(Session.Season.id, Is.EqualTo("adventure.copy-1"));
			yield return PlayUntil(() => Shown("adventureDone"));
			Press("adventureShelfButton");
			Press("adventureBack");

			Assert.That(Reached(0), Does.StartWith("Серия 1 из 6"));
			Assert.That(Reached(1), Does.StartWith("Серия 2 из 6"));
			PressSeason(0);
			Assert.That(Shown("adventureEpisodeOpen1"), Is.False);
		}

		private void PressSeason(int index) => Press(Root.Q("season" + index).Q<Button>());

		private string Reached(int index) => Root.Q("season" + index).Q<Label>("seasonReached").text;

		private IEnumerator OpenShelf()
		{
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));
			Press("mainNavPractice");
			PressSeason(0);
			Assert.That(Shown("adventureShelf"), Is.True);
		}

		private IEnumerator PlayUntil(System.Func<bool> reached)
		{
			for (int step = 0; step < 60 && !reached(); step++)
			{
				var node = Session.Node;
				if (Shown("adventureChoices"))
					Press("adventureChoice0");
				else
				{
					if (node.HasTask)
						Answer(node.task);
					Press("adventureNext");
				}

				yield return WaitFor(() => Session.Finished || Session.Node != node, "next scene after " + node.id);
				yield return null;
			}

			Assert.That(reached(), Is.True);
		}

		private void Answer(LearnEnglish.Core.AdventureTask task)
		{
			if (task.UsesOptions)
			{
				Press("adventureOption" + System.Array.IndexOf(task.options, task.answers[0]));
				return;
			}

			if (task.kind == LearnEnglish.Core.AdventureTask.Build)
			{
				foreach (string word in task.answers[0].TrimEnd('.', '?', '!').Split(' '))
					Press("adventureTile" + Enumerable.Range(0, task.options.Length).First(index =>
						task.options[index] == word && Root.Q<Button>("adventureTile" + index).enabledSelf));
			}
			else
				Root.Q<TextField>("adventureAnswer").value = task.answers[0];

			Press("adventureNext");
			Assert.That(Session.Solved, Is.True, task.answers[0]);
		}
	}
}
