using System;
using System.Globalization;
using System.IO;

namespace LearnEnglish
{
	public static class DamagedSaveQuarantine
	{
		public static string Move(string directory, string slot, DateTime utcNow)
		{
			string target = Path.Combine(directory, "damaged-" + utcNow.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture));
			Directory.CreateDirectory(target);
			foreach (string name in new[] { slot + ".json", slot + ".json.bak" })
			{
				string source = Path.Combine(directory, name);
				if (File.Exists(source))
					File.Move(source, Path.Combine(target, name));
			}

			return target;
		}
	}
}
