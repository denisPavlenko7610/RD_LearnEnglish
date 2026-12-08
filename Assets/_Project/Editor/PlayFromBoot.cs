using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.TestTools;

namespace LearnEnglish.Editor
{
	[InitializeOnLoad]
	public static class PlayFromBoot
	{
		private const string TestRunKey = "LearnEnglish.TestRunActive";

		static PlayFromBoot() => Apply();

		internal static void SetTestRun(bool running)
		{
			SessionState.SetBool(TestRunKey, running);
			Apply();
		}

		private static void Apply()
		{
			EditorSceneManager.playModeStartScene = Application.isBatchMode || SessionState.GetBool(TestRunKey, false)
				? null
				: AssetDatabase.LoadAssetAtPath<SceneAsset>(EnglishProjectSetup.BootScene);
		}
	}

	public sealed class PlayFromBootTestScope : IPrebuildSetup, IPostBuildCleanup
	{
		public void Setup() => PlayFromBoot.SetTestRun(true);

		public void Cleanup() => PlayFromBoot.SetTestRun(false);
	}
}
