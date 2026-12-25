using System;
using System.Globalization;
using System.IO;

namespace LearnEnglish
{
	public static class DamagedSaveQuarantine
	{
		private const string PrimaryExtension = ".json";

		public static string Move(string directory, string slot, DateTime utcNow)
		{
			string target = CreateTarget(directory, utcNow);
			foreach (string name in new[] { slot + PrimaryExtension, slot + PrimaryExtension + ".bak" })
			{
				string source = Path.Combine(directory, name);
				if (File.Exists(source))
					File.Move(source, Path.Combine(target, name));
			}

			return target;
		}

		public static string CopyPrimary(string directory, string slot, DateTime utcNow)
		{
			string name = slot + PrimaryExtension;
			string source = Path.Combine(directory, name);
			if (!File.Exists(source))
				return null;

			string target = CreateTarget(directory, utcNow);
			File.Copy(source, Path.Combine(target, name));
			return target;
		}

		private static string CreateTarget(string directory, DateTime utcNow)
		{
			string target = Path.Combine(directory, "damaged-" + utcNow.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture));
			Directory.CreateDirectory(target);
			return target;
		}
	}
}
