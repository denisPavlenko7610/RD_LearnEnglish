using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class SceneConfigurationTests
	{
		[Test]
		public void BootSceneKeepsSaveDirectoryOverrideEmpty()
		{
			string scene = File.ReadAllText("Assets/_Project/Scenes/Boot.unity");
			var values = Regex.Matches(scene, @"^[ \t]*_saveDirectoryOverride:[ \t]*(.*?)\r?$", RegexOptions.Multiline);

			Assert.That(values, Has.Count.EqualTo(1));
			Assert.That(values[0].Groups[1].Value, Is.Empty);
		}
	}
}
