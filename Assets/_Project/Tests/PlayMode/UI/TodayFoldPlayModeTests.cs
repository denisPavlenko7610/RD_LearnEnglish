#if UNITY_EDITOR
using System.Collections;
using System.IO;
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
	public sealed class TodayFoldPlayModeTests : BootFlowTestBase
	{
		private static readonly string[] Looks = { "city", "manga", "neon", "race", "calm" };
		private static readonly string[] TimeButtons = { "time5", "time10", "time15", "timeFree" };

		private PanelSettings _panel;
		private PanelScaleMode _scaleMode;
		private float _scale;
		private uint _previousWidth;
		private uint _previousHeight;

		[UnityTest]
		public IEnumerator TodayShowsDurationAndStartWithoutScrolling()
		{
			Application.runInBackground = true;
			PlayModeWindow.GetRenderingResolution(out _previousWidth, out _previousHeight);
			PlayModeWindow.SetCustomRenderingResolution(1280, 720, "Fold 1280x720");
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() => Shown("homeScreen"));
			_panel = Object.FindAnyObjectByType<EverydayView>().GetComponent<UIDocument>().panelSettings;
			_scaleMode = _panel.scaleMode;
			_scale = _panel.scale;
			Press("welcomeChoose");
			Press("mainNavToday");
			Root.Q<Label>("headline").text = "Зафиксировать итог встречи без выдуманных решений";
			Root.Q<Label>("subtitle").text =
				"Рассказать, что вам нравится делать в свободное время, сказать, что вы умеете, и спросить об этом собеседника.";

			yield return Verify(1280, 720);

			PlayModeWindow.SetCustomRenderingResolution(960, 540, "Fold 960x540");
			_panel.scaleMode = PanelScaleMode.ConstantPixelSize;
			_panel.scale = 1;
			yield return Verify(960, 540);
			Root.AddToClassList("touch");
			yield return Verify(960, 540);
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

		private IEnumerator Verify(int width, int height)
		{
			yield return WaitFor(
				() => Mathf.Abs(Root.layout.width - width) < 1 && Mathf.Abs(Root.layout.height - height) < 1,
				"panel size " + width + "x" + height
			);
			var app = Root.Q("appRoot");
			foreach (string look in Looks)
			{
				foreach (string name in Looks)
					app.EnableInClassList("look-" + name, name == look);
				app.EnableInClassList("look-poster", look != "calm");
				for (int frame = 0; frame < 20; frame++)
					yield return null;

				yield return Capture(width + "x" + height + "-" + look);
				var viewport = Root.Q<ScrollView>("homeScreen").contentViewport.worldBound;
				string context = width + "x" + height + " " + look;
				foreach (string name in new[] { "headline", "continueButton", "time5", "time10", "time15", "timeFree" })
				{
					var bounds = Root.Q(name).worldBound;
					Assert.That(bounds.yMin, Is.GreaterThanOrEqualTo(viewport.yMin - 1), context + " " + name);
					Assert.That(bounds.yMax, Is.LessThanOrEqualTo(viewport.yMax + 1), context + " " + name);
				}

				float row = Root.Q(TimeButtons[0]).worldBound.y;
				foreach (string name in TimeButtons)
					Assert.That(Root.Q(name).worldBound.y, Is.EqualTo(row).Within(1), context + " " + name);
			}
		}

		private static IEnumerator Capture(string name)
		{
			string directory = Path.GetFullPath(Path.Combine("TestResults", "captures", "today"));
			Directory.CreateDirectory(directory);
			yield return new WaitForEndOfFrame();
			var texture = ScreenCapture.CaptureScreenshotAsTexture();
			File.WriteAllBytes(Path.Combine(directory, name + ".png"), texture.EncodeToPNG());
			Object.Destroy(texture);
		}
	}
}
#endif
