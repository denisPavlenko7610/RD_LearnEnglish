using System;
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
	public sealed class PictureChoicePlayModeTests : BootFlowTestBase
	{
		private const string UnitId = "a0.where-things";

		private EverydayView View => UnityEngine.Object.FindAnyObjectByType<EverydayView>();
		private LessonSession Session => GetPrivateMember<LessonSession>(View, "Session");

		[UnityTest]
		public IEnumerator PictureCardsAskForTheWordAndKeepTheWrittenForm()
		{
			yield return OpenCard(UnitId + ".01");
			var picture = Root.Q<Image>("exercisePicture");
			Assert.That(Shown("exercisePicture"), Is.True);
			Assert.That(picture.vectorImage.name, Is.EqualTo("key"));
			Assert.That(Shown("context"), Is.False);

			Press("pictureTextButton");
			Assert.That(Shown("exercisePicture"), Is.False);
			Assert.That(Shown("context"), Is.True);
			Assert.That(Session.Assisted, Is.False);
			Press("pictureTextButton");
			Assert.That(Shown("exercisePicture"), Is.True);

			PressOption(Session.Current.answers[0]);
			yield return WaitFor(() => Session.Answered && !Session.HasPendingSave);
			Assert.That(Session.Correct, Is.True);
			Assert.That(Shown("context"), Is.True);
			Assert.That(Shown("pictureTextButton"), Is.False);
		}

		[UnityTest]
		public IEnumerator PictureOptionsAnswerAWordAndShowTheirWordsAfterwards()
		{
			yield return OpenCard(UnitId + ".03");
			string answer = Session.Current.answers[0];
			var options = Root.Q("choices").Query<Button>().ToList();
			Assert.That(options, Has.Count.EqualTo(4));
			Assert.That(options.Select(button => button.text), Is.All.Empty);
			Assert.That(options.Select(button => button.Q<Image>().vectorImage.name), Is.Unique);
			Assert.That(Root.Q<Label>("prompt").text, Does.Contain(answer));
			Assert.That(Shown("context"), Is.False);

			Press(options.Single(button => button.Q<Image>().vectorImage.name == "phone"));
			yield return WaitFor(() => Session.Answered && !Session.HasPendingSave);
			Assert.That(Session.Correct, Is.True);
			Assert.That(options.Select(button => button.text), Has.None.Empty);
			Assert.That(Shown("context"), Is.True);
		}

		private void PressOption(string text) =>
			Press(Root.Q("choices").Query<Button>().ToList().Single(button => button.text == text));

		private IEnumerator OpenCard(string exerciseId)
		{
			var curriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			SetPrivateMember(View, "SelectedUnitIndex",
				Array.FindIndex(curriculum.units, unit => unit.id == UnitId));
			InvokePrivate(View, "PracticePresenter.RenderTopic");
			Press("startButton");
			if (Shown("lessonIntro"))
				Press("beginButton");
			for (int step = 0; step < 16 && Session.Current.id != exerciseId; step++)
			{
				Press("skipButton");
				yield return null;
				Press("advanceButton");
				yield return null;
				if (Shown("lessonIntro"))
					Press("beginButton");
			}
			Assert.That(Session.Current.id, Is.EqualTo(exerciseId));
			yield return null;
		}
	}
}
