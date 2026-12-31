#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace LearnEnglish.PlayTests
{
	[PrebuildSetup("LearnEnglish.Editor.PlayFromBootTestScope")]
	[PostBuildCleanup("LearnEnglish.Editor.PlayFromBootTestScope")]
	public sealed class ScreenCapturePlayModeTests : BootFlowTestBase
	{
		private static readonly string[] Themes =
		{
			"sunrise", "meadow", "sky", "lavender", "daylight", "dusk", "midnight", "ocean", "forest", "ember"
		};

		private static readonly string[] Looks = { "city", "manga", "neon", "race", "calm" };
		private static readonly string[] CapturedThemes = { "sunrise", "midnight" };

		private readonly SortedSet<string> _findings = new();
		private readonly HashSet<string> _adventureKinds = new();
		private string _output;
		private int _width;
		private int _height;
		private PanelSettings _panel;
		private PanelScaleMode _scaleMode;
		private float _scale;
		private uint _previousWidth;
		private uint _previousHeight;

		[UnityTest]
		[Explicit("Writes captures of every screen; run by name.")]
		[Timeout(900000)]
		public IEnumerator CaptureEveryScreenInEveryLook([Values(600, 960, 1280)] int width)
		{
			yield return StartCapture(width, string.Empty);

			yield return Visit("today-welcome");

			Press("mainNavPractice");
			yield return Visit("practice-catalog");
			Root.Q<TextField>("topicSearch").value = "работа";
			yield return Visit("practice-search");
			Press("topicSearchClear");
			Press("subjectWork");
			yield return Visit("practice-topic");

			Press("mainNavPractice");
			yield return Open("pictureVocabularyButton");
			yield return Visit("pictures");
			Press("vocabularyBack");

			yield return Open("vocabularyButton");
			yield return Visit("vocabulary");
			Press("vocabularyBack");

			yield return Open("personalVocabularyButton");
			yield return Visit("my-words");
			Press("personalVocabularyAdd");
			yield return Visit("my-words-add");
			Press("personalEntryCancel");
			Press("personalVocabularyBack");

			yield return Open("storiesButton");
			yield return Visit("stories");
			Press("storyCardOpen0");
			yield return Visit("story-reading");
			Press("storyLibraryBack");
			yield return Settle();
			Press("storyLibraryBack");

			Press(Root.Q("season0").Q<Button>());
			yield return Settle();
			yield return Visit("adventure-shelf");
			Press("adventureEpisodeOpen0");
			yield return Visit("adventure-fox");
			for (int step = 0; step < 60 && !Shown("adventureDone"); step++)
			{
				if (Shown("adventureChoices"))
				{
					yield return Visit("adventure-choice");
					Press("adventureChoice0");
				}
				else if (Shown("adventureHint"))
				{
					string kind = Shown("adventureOptions") ? "options" : Shown("adventureAssembly") ? "build" : "type";
					Press("adventureHint");
					if (_adventureKinds.Add(kind))
						yield return Visit("adventure-" + kind);
					Press("adventureReveal");
					if (_adventureKinds.Add(kind + "-solved"))
						yield return Visit("adventure-" + kind + "-solved");
				}
				else if (Shown("adventureNext"))
					Press("adventureNext");
				yield return Settle();
			}
			yield return Visit("adventure-done");
			Press("adventureShelfButton");
			Press("adventureBack");

			yield return Open("placementButton");
			yield return Visit("placement-start");
			if (Shown("placementStart"))
				Press("placementStart");
			yield return Visit("placement-question");
			for (int index = 0; index < 3 && Shown("placeUnknown"); index++)
			{
				Press("placeUnknown");
				yield return Settle();
			}
			yield return Visit("placement-result");

			Press(Shown("placementManual") ? "placementManual" : "placementBack");
			yield return Settle();
			Press("mainNavToday");
			yield return Settle();
			StartToday(Object.FindAnyObjectByType<EverydayView>());
			yield return WaitFor(() => Shown("lessonScreen"));
			if (Shown("lessonIntro"))
			{
				yield return Visit("lesson-intro");
				Press("beginButton");
			}
			yield return Visit("lesson-question");
			if (Shown("hintButton"))
			{
				Press("hintButton");
				yield return Visit("lesson-hint");
			}
			if (Shown("skipButton"))
			{
				Press("skipButton");
				yield return Settle();
				yield return Settle();
				yield return Visit("lesson-feedback");
			}
			for (int step = 0; step < 40 && !Shown("lessonDone"); step++)
			{
				if (Shown("lessonIntro"))
					Press("beginButton");
				else if (Shown("advanceButton"))
					Press("advanceButton");
				else if (Shown("skipButton"))
					Press("skipButton");
				yield return Settle();
			}
			Assert.That(Shown("lessonDone"), Is.True, "The plan did not finish.");
			yield return Visit("lesson-done");

			yield return DestroyOwners();
			_directory = Path.Combine(_directory, "mission");
			WriteRouteProfile("a2.past");
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen"));
			StartToday(Object.FindAnyObjectByType<EverydayView>());
			yield return AdvanceToMission();
			yield return Visit("mission");
			if (Shown("missionHint"))
			{
				Press("missionHint");
				yield return Visit("mission-hint");
			}
			SendKey(Root.Q<TextField>("missionAnswer"), KeyCode.Escape);
			Assert.That(Shown("lessonExitConfirmation"), Is.True);
			yield return Visit("mission-exit");
			Press("lessonExitConfirm");
			yield return Settle();

			yield return DestroyOwners();
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen"), "today after leaving the mission");
			yield return Visit("today-returning");
			bool foxDay = Shown("homeFoxButton");
			Root.Q("homeCharacter").EnableInClassList("hidden", !foxDay);
			Root.Q("homeFoxButton").EnableInClassList("hidden", foxDay);
			yield return Visit("today-other-host");
			Press("mainNavProgress");
			yield return WaitFor(() => Shown("progressScreen"));
			yield return Visit("progress");
			Press("settingsButton");
			yield return Visit("settings");

			Assert.That(_findings, Is.Empty, string.Join("\n", _findings));
		}

		[UnityTest]
		[Explicit("Writes captures of a full season shelf; run by name.")]
		public IEnumerator CaptureFullSeasonShelf([Values(600, 960, 1280)] int width)
		{
			yield return StartCapture(width, "seasons-");
			yield return FillSeasonShelf();
			yield return Visit("practice-seasons");
			Assert.That(_findings, Is.Empty, string.Join("\n", _findings));
		}

		private IEnumerator StartCapture(int width, string folder)
		{
			_width = width;
			_height = width == 960 ? 540 : 720;
			_output = Path.GetFullPath(Path.Combine("TestResults", "captures", folder + _width + "x" + _height));
			if (Directory.Exists(_output))
				Directory.Delete(_output, true);
			Directory.CreateDirectory(_output);
			Application.runInBackground = true;
			PlayModeWindow.GetRenderingResolution(out _previousWidth, out _previousHeight);
			PlayModeWindow.SetCustomRenderingResolution((uint)_width, (uint)_height, "Capture " + _width + "x" + _height);

			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen"));
			_panel = Object.FindAnyObjectByType<EverydayView>().GetComponent<UIDocument>().panelSettings;
			_scaleMode = _panel.scaleMode;
			_scale = _panel.scale;
			_panel.scaleMode = PanelScaleMode.ConstantPixelSize;
			_panel.scale = 1;
			yield return WaitFor(
				() => Mathf.Abs(Root.layout.width - _width) < 1 && Mathf.Abs(Root.layout.height - _height) < 1,
				"narrow panel size"
			);
		}

		[UnityTest]
		[Explicit("Overwrites the Google Play screenshots in Store; run by name.")]
		[Timeout(900000)]
		public IEnumerator CaptureStoreScreens()
		{
			_output = Path.GetFullPath(Path.Combine("Store", "screenshots"));
			Application.runInBackground = true;
			PlayModeWindow.GetRenderingResolution(out _previousWidth, out _previousHeight);
			PlayModeWindow.SetCustomRenderingResolution(1920, 1080, "Store 1920x1080");

			string root = _directory;
			_directory = Path.Combine(root, "lesson");
			WriteRouteProfile("b2.bug-report");
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen"));
			StartToday(Object.FindAnyObjectByType<EverydayView>());
			yield return WaitFor(() => Shown("lessonScreen"));
			if (Shown("lessonIntro"))
				Press("beginButton");
			yield return CaptureStoreScreen("4-lesson", "lavender", "neon");

			yield return DestroyOwners();
			_directory = Path.Combine(root, "browse");
			WriteRouteProfile("a2.past");
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen"));
			yield return CaptureStoreScreen("1-today", "sunrise", "city");

			Press("mainNavPractice");
			yield return Settle();
			Press("subjectWork");
			yield return Settle();
			Press("levelB1");
			yield return CaptureStoreScreen("2-practice", "ocean", "manga", "levelTabs");

			Press("mainNavProgress");
			yield return WaitFor(() => Shown("progressScreen"));
			yield return Settle();
			foreach (var group in Root.Query<Foldout>(className: "course-roadmap-group").ToList())
				group.value = false;
			yield return CaptureStoreScreen("3-progress", "dusk", "race", "courseRoadmapCard");
		}

		private IEnumerator CaptureStoreScreen(string name, string theme, string look, string top = null)
		{
			yield return Settle();
			ApplyStyle(Root.Q("appRoot"), theme, look);
			yield return Settle();
			if (top != null)
			{
				var element = Root.Q(top);
				var scroll = element.GetFirstAncestorOfType<ScrollView>();
				float offset = element.worldBound.yMin - scroll.contentViewport.worldBound.yMin - 24;
				scroll.scrollOffset += new Vector2(0, offset);
				yield return Settle();
			}

			yield return new WaitForEndOfFrame();
			var texture = ScreenCapture.CaptureScreenshotAsTexture();
			File.WriteAllBytes(Path.Combine(_output, name + ".png"), texture.EncodeToPNG());
			Object.Destroy(texture);
		}

		[TearDown]
		public void RestoreView()
		{
			if (_panel != null)
			{
				_panel.scaleMode = _scaleMode;
				_panel.scale = _scale;
				_panel = null;
			}

			if (_previousWidth > 0)
				PlayModeWindow.SetCustomRenderingResolution(_previousWidth, _previousHeight, "Restored");
		}

		private IEnumerator Open(string button)
		{
			yield return Settle();
			Press(button);
			yield return Settle();
		}

		private static IEnumerator Settle()
		{
			for (int frame = 0; frame < 20; frame++)
				yield return null;
		}

		private IEnumerator Visit(string screen)
		{
			yield return Settle();
			var app = Root.Q("appRoot");
			var original = app.GetClasses().ToArray();
			var scroll = app.Query<ScrollView>().Where(view => view.name.EndsWith("Screen") && IsShown(view)).ToList()
				.OrderByDescending(Overflow).FirstOrDefault();
			foreach (string look in Looks)
			{
				ApplyStyle(app, CapturedThemes[0], look);
				yield return null;
				yield return null;
				Audit(app, screen + " " + look);
				AuditCharacter(app, screen + " " + look);
			}

			for (int index = 0; index < CapturedThemes.Length; index++)
			{
				string look = Looks[index % Looks.Length];
				ApplyStyle(app, CapturedThemes[index], look);
				yield return null;
				yield return null;
				yield return Capture(scroll, screen, CapturedThemes[index] + "-" + look);
			}

			app.ClearClassList();
			foreach (string name in original)
				app.AddToClassList(name);
			if (scroll != null)
				scroll.scrollOffset = Vector2.zero;
			File.WriteAllLines(Path.Combine(_output, "findings.txt"), _findings);
			yield return null;
		}

		private static void ApplyStyle(VisualElement app, string theme, string look)
		{
			foreach (string name in Themes)
				app.EnableInClassList("theme-" + name, name == theme);
			foreach (string name in Looks)
				app.EnableInClassList("look-" + name, name == look);
			app.EnableInClassList("look-poster", look != "calm");
		}

		private IEnumerator Capture(ScrollView scroll, string screen, string style)
		{
			float page = scroll == null ? 0 : scroll.contentViewport.layout.height;
			float maximum = scroll == null ? 0 : Overflow(scroll);
			int pages = maximum < 1 ? 1 : Mathf.Min(8, Mathf.CeilToInt(maximum / page) + 1);
			for (int index = 0; index < pages; index++)
			{
				if (scroll != null)
					scroll.scrollOffset = new Vector2(0, Mathf.Min(maximum, index * page));
				yield return null;
				yield return null;
				yield return new WaitForEndOfFrame();
				var texture = ScreenCapture.CaptureScreenshotAsTexture();
				File.WriteAllBytes(
					Path.Combine(_output, screen + "_p" + index + "_" + style + ".png"),
					texture.EncodeToPNG()
				);
				Object.Destroy(texture);
			}

			if (scroll != null)
				scroll.scrollOffset = Vector2.zero;
		}

		private static float Overflow(ScrollView scroll)
		{
			float top = scroll.contentContainer.worldBound.yMin;
			float bottom = scroll.contentContainer.Query<VisualElement>().Where(IsShown).ToList()
				.Where(element => element.worldBound.height > 0)
				.Select(element => element.worldBound.yMax)
				.DefaultIfEmpty(top)
				.Max();
			return Mathf.Max(0, bottom - top - scroll.contentViewport.layout.height);
		}

		private void Audit(VisualElement app, string context)
		{
			foreach (var element in app.Query<VisualElement>().ToList())
			{
				if (IsSquashed(element))
					_findings.Add(context + ": " + Describe(element) + " spills below its parent " + element.worldBound + " / " + element.hierarchy.parent.worldBound);

				bool isText = element is TextElement text && !string.IsNullOrEmpty(text.text);
				if ((!isText && element is not Button && element is not TextField) || !IsShown(element) ||
					element.GetFirstAncestorOfType<TextField>() != null)
					continue;

				string label = context + ": " + Describe(element);
				var bounds = element.worldBound;
				if (bounds.width < 1 || bounds.height < 1)
				{
					_findings.Add(label + " has no size");
					continue;
				}

				var scroll = element.GetFirstAncestorOfType<ScrollView>();
				var frame = scroll == null ? app.worldBound : scroll.contentViewport.worldBound;
				if (bounds.xMin < frame.xMin - 1 || bounds.xMax > frame.xMax + 1)
					_findings.Add(label + " leaves the horizontal frame " + bounds + " / " + frame);
				if (scroll == null && (bounds.yMin < frame.yMin - 1 || bounds.yMax > frame.yMax + 1))
					_findings.Add(label + " leaves the vertical frame " + bounds + " / " + frame);

				var parent = element.hierarchy.parent.worldBound;
				if (bounds.yMax > parent.yMax + 2 || bounds.xMax > parent.xMax + 2)
					_findings.Add(label + " overflows its parent " + bounds + " / " + parent);

				if (element is TextElement textElement && !string.IsNullOrEmpty(textElement.text))
					AuditText(textElement, label);
			}
		}

		private static bool IsSquashed(VisualElement element)
		{
			var parent = element.hierarchy.parent;
			return parent != null && IsShown(element) && element.resolvedStyle.position == Position.Relative &&
				element.GetFirstAncestorOfType<ScrollView>() != null && element.GetFirstAncestorOfType<TextField>() == null &&
				parent.name != "unity-content-container" && element.name != "unity-content-container" &&
				element.Query<TextElement>().ToList().Any(child => !string.IsNullOrEmpty(child.text)) &&
				element.worldBound.yMax > parent.worldBound.yMax + 4;
		}

		private void AuditCharacter(VisualElement app, string context)
		{
			var character = app.Q(className: "hero-character");
			if (character == null || !IsShown(character))
				return;

			var art = character.worldBound;
			foreach (var button in app.Query<Button>().ToList())
			{
				if (HasAncestorClass(button, "hero-copy") && IsShown(button) && button.worldBound.Overlaps(art))
					_findings.Add(context + ": " + Describe(button) + " is under the hero character " + button.worldBound + " / " + art);
			}
		}

		private static bool HasAncestorClass(VisualElement element, string name)
		{
			for (var current = element.hierarchy.parent; current != null; current = current.hierarchy.parent)
			{
				if (current.ClassListContains(name))
					return true;
			}

			return false;
		}

		private void AuditText(TextElement element, string label)
		{
			var content = element.contentRect;
			bool wraps = element.resolvedStyle.whiteSpace is WhiteSpace.Normal or WhiteSpace.PreWrap;
			var size = element.MeasureTextSize(
				element.text,
				wraps ? content.width : 0,
				wraps ? VisualElement.MeasureMode.Exactly : VisualElement.MeasureMode.Undefined,
				0,
				VisualElement.MeasureMode.Undefined
			);
			if (size.y > content.height + 2 || (!wraps && size.x > content.width + 2))
				_findings.Add(label + " clips its text " + size + " / " + content.size);
		}

		private static bool IsShown(VisualElement element)
		{
			for (var current = element; current != null; current = current.hierarchy.parent)
			{
				var style = current.resolvedStyle;
				if (style.display == DisplayStyle.None || style.visibility == Visibility.Hidden || style.opacity <= 0.01f)
					return false;
			}

			return true;
		}

		private static string Describe(VisualElement element)
		{
			var named = element;
			while (string.IsNullOrEmpty(named.name) && named.hierarchy.parent != null)
				named = named.hierarchy.parent;
			string text = element is TextElement textElement ? textElement.text : string.Empty;
			if (text.Length > 30)
				text = text.Substring(0, 30);
			return element.GetType().Name + " " + named.name + " \"" + text.Replace('\n', ' ') + "\"";
		}
	}
}
#endif
