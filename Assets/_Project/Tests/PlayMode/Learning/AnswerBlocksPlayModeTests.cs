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
	public sealed class AnswerBlocksPlayModeTests : BootFlowTestBase
	{
		private static EverydayView View => UnityEngine.Object.FindAnyObjectByType<EverydayView>();

		private static LessonSession Session => GetPrivateMember<LessonSession>(View, "Session");

		private string[] Placed => Enumerable.Range(0, Exercise.MaxTiles).Select(index => Root.Q<Button>("picked" + index))
			.Where(button => !button.ClassListContains("hidden")).Select(button => button.text).ToArray();

		private Button Block(string text) => Enumerable.Range(0, Exercise.MaxTiles)
			.Select(index => Root.Q<Button>("token" + index))
			.First(button => !button.ClassListContains("hidden") && button.enabledSelf && button.text == text);

		private static void Send(VisualElement target, EventType type, Vector2 position)
		{
			var source = new Event { type = type, mousePosition = position, button = 0, clickCount = 1 };
			using EventBase pointer = type switch
			{
				EventType.MouseDown => PointerDownEvent.GetPooled(source),
				EventType.MouseUp => PointerUpEvent.GetPooled(source),
				_ => PointerMoveEvent.GetPooled(source)
			};
			pointer.target = target;
			target.SendEvent(pointer);
		}

		private static IEnumerator Drag(VisualElement target, Vector2 destination)
		{
			Vector2 start = target.worldBound.center;
			Send(target, EventType.MouseDown, start);
			yield return null;
			Send(target, EventType.MouseDrag, Vector2.Lerp(start, destination, 0.5f));
			yield return null;
			Send(target, EventType.MouseDrag, destination);
			yield return null;
			Send(target, EventType.MouseUp, destination);
			yield return null;
			yield return null;
		}

		private IEnumerator OpenBlocks()
		{
			var curriculum = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			var card = curriculum.units.Where(unit => unit.level == "A1").SelectMany(unit => unit.exercises)
				.First(exercise => exercise.options.Length == 0 && !exercise.HasTokens && !exercise.HasPairs &&
					!exercise.HasTranscript && !exercise.IsOpenResponse &&
					exercise.answers[0].Split(' ').Distinct().Count() is 4 or 5 &&
					exercise.answers[0].Split(' ').Distinct().Count() == exercise.answers[0].Split(' ').Length);
			var unit = curriculum.UnitFor(card.id);
			var profile = new Profile();
			foreach (var other in unit.exercises.Where(exercise => exercise.id != card.id))
				profile = LearningPolicy.Record(profile, unit.id, other, true, false, DateTime.UtcNow);
			Directory.CreateDirectory(_directory);
			File.WriteAllText(Path.Combine(_directory, "adult-english-v1.json"), JsonUtility.ToJson(profile));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text));

			SetPrivateMember(View, "SelectedUnitIndex", Array.IndexOf(curriculum.units, unit));
			InvokePrivate(View, "PracticePresenter.RenderTopic");
			Press("startButton");
			Press("beginButton");
			Assert.That(Session.Current.id, Is.EqualTo(card.id));
			yield return null;
			yield return null;
		}

		[UnityTest]
		public IEnumerator TappedBlocksBuildTheAnswerAndReturnToTheBank()
		{
			yield return OpenBlocks();
			Assert.That(Shown("assembly"), Is.True);
			Assert.That(Shown("answerInput"), Is.False);
			Assert.That(Root.Q<Button>("checkButton").enabledSelf, Is.False);
			string[] words = Session.Blocks.Words;
			Press(Block(words[1]));
			Assert.That(Placed, Is.EqualTo(new[] { words[1] }));
			Press("picked0");
			Assert.That(Placed, Is.Empty);
			foreach (string word in words)
				Press(Block(word));
			Assert.That(Placed, Is.EqualTo(words));
			Press("checkButton");
			yield return WaitFor(() => Session.Answered && !Session.HasPendingSave);

			Assert.That(Session.Correct, Is.True);
		}

		[UnityTest]
		public IEnumerator TappingAnyPlacedBlockReturnsItToTheBank()
		{
			yield return OpenBlocks();
			string[] words = Session.Blocks.Words;
			for (int i = 0; i < 3; i++)
				Press(Block(words[i]));

			Assert.That(Placed, Is.EqualTo(words.Take(3).ToArray()));
			Press("picked1");
			Assert.That(Placed, Is.EqualTo(new[] { words[0], words[2] }));

			Press(Block(words[1]));
			Assert.That(Placed, Is.EqualTo(new[] { words[0], words[2], words[1] }));
		}

		[UnityTest]
		public IEnumerator DraggingInsertsMovesAndRemovesBlocks()
		{
			yield return OpenBlocks();
			string[] words = Session.Blocks.Words;
			Rect row = Root.Q("assemblyAnswer").worldBound;
			yield return Drag(Block(words[1]), row.center);
			Assert.That(Placed, Is.EqualTo(new[] { words[1] }));

			Rect first = Root.Q("picked0").worldBound;
			yield return Drag(Block(words[0]), new Vector2(first.xMin + 2f, first.center.y));
			Assert.That(Placed, Is.EqualTo(new[] { words[0], words[1] }));

			Rect last = Root.Q("picked1").worldBound;
			yield return Drag(Root.Q("picked0"), new Vector2(last.xMax - 2f, last.center.y));
			Assert.That(Placed, Is.EqualTo(new[] { words[1], words[0] }));

			row = Root.Q("assemblyAnswer").worldBound;
			yield return Drag(Root.Q("picked0"), new Vector2(row.center.x, row.yMin - 30f));
			Assert.That(Placed, Is.EqualTo(new[] { words[0] }));
			yield return Drag(Block(words[2]), new Vector2(row.center.x, row.yMin - 30f));
			Assert.That(Placed, Is.EqualTo(new[] { words[0] }));
		}

		[UnityTest]
		public IEnumerator SwitchButtonChangesBetweenBlocksAndTyping()
		{
			yield return OpenBlocks();
			Press("switchInput");
			Assert.That(Shown("answerInput"), Is.True);
			Assert.That(Shown("assembly"), Is.False);
			Assert.That(Root.Q<Button>("checkButton").enabledSelf, Is.True);
			Press("switchInput");
			Assert.That(Shown("assembly"), Is.True);
			Assert.That(Shown("answerInput"), Is.False);
		}
	}
}
