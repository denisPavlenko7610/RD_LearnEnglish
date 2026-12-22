using System.Collections;
using System.IO;
using System.Text.RegularExpressions;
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
	public sealed class BootInitializationTests : BootFlowTestBase
	{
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
			var session = GetPrivateMember<LessonSession>(view, "Session");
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
			LogAssert.Expect(LogType.Exception, new Regex("NullReferenceException[\\s\\S]*Object reference not set"));
			SceneManager.LoadScene("Boot");
			yield return WaitFor(() =>
			{
				var error = BootRoot?.Q<Label>("bootError");
				return error != null && !error.ClassListContains("hidden");
			}, "boot failure surface after partial initialization");

			var bootstrap = UnityEngine.Object.FindAnyObjectByType<EnglishBootstrap>();
			string errorMessage = BootRoot.Q<Label>("bootError").text;
			Assert.That(errorMessage, Is.EqualTo("Не удалось загрузить данные. Файлы прогресса сохранены. Проверьте доступ к папке приложения и повторите запуск."));
			Assert.That(errorMessage, Does.Not.Contain("Object reference"));
			Assert.That(errorMessage, Does.Not.Contain("NullReferenceException"));
			Assert.That(GetPrivateMember<object>(bootstrap, "_wordSpeech"), Is.Null);

			_removedBootLoadingParent.Insert(1, _removedBootLoading);
			Press(BootRoot.Q<Button>("bootRetry"));
			yield return WaitFor(
				() => Shown("homeScreen") && !string.IsNullOrWhiteSpace(Root.Q<Label>("headline").text),
				"successful retry after boot failure"
			);

			Assert.That(UnityEngine.Object.FindObjectsByType<EnglishBootstrap>(), Has.Length.EqualTo(1));
			Assert.That(UnityEngine.Object.FindObjectsByType<EverydayView>(), Has.Length.EqualTo(1));
			Assert.That(UnityEngine.Object.FindAnyObjectByType<EnglishBootstrap>(), Is.SameAs(bootstrap));
			Assert.That(GetPrivateMember<object>(bootstrap, "_wordSpeech"), Is.Not.Null);
			Assert.That(GetPrivateMember<bool>(bootstrap, "_initializing"), Is.False);
		}
	}
}