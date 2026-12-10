using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace LearnEnglish.Editor
{
	public static class ContentValidatorMenu
	{
		private const string ValidatorRelativePath = "Tools/Validate-Content.py";
		private const string PythonEnvironmentVariable = "LEARN_ENGLISH_PYTHON";

		[MenuItem("Learn English/Validate Content")]
		public static void ValidateContent()
		{
			string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
			string validatorPath = Path.Combine(projectRoot, ValidatorRelativePath);
			if (!File.Exists(validatorPath))
			{
				UnityEngine.Debug.LogError("Content validator was not found: " + validatorPath);
				return;
			}

			string python = Environment.GetEnvironmentVariable(PythonEnvironmentVariable);
			if (string.IsNullOrWhiteSpace(python))
				python = Application.platform == RuntimePlatform.WindowsEditor ? "python" : "python3";

			try
			{
				var startInfo = new System.Diagnostics.ProcessStartInfo
				{
					FileName = python,
					Arguments = "\"" + validatorPath + "\"",
					WorkingDirectory = projectRoot,
					UseShellExecute = false,
					RedirectStandardOutput = true,
					RedirectStandardError = true,
					CreateNoWindow = true
				};

				using (var process = System.Diagnostics.Process.Start(startInfo))
				{
					if (process == null)
						throw new InvalidOperationException("Could not start the Python content validator.");

					string output = process.StandardOutput.ReadToEnd();
					string error = process.StandardError.ReadToEnd();
					process.WaitForExit();

					if (!string.IsNullOrWhiteSpace(output))
						UnityEngine.Debug.Log(output.TrimEnd());

					if (process.ExitCode != 0)
						UnityEngine.Debug.LogError("Content validation failed (exit " + process.ExitCode + "): " + error.Trim());
				}
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogError("Could not run content validation. Install Python or set " +
					PythonEnvironmentVariable + " to its executable path. " + exception.Message);
			}
		}
	}
}