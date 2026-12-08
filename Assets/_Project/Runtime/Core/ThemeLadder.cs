using System.Collections.Generic;
using System.Linq;

namespace LearnEnglish.Core
{
	public sealed class ThemeSummary
	{
		public ThemeSummary(string theme, int units, int firstUnit, int rungUnit, int lastUnit, int recalled, int total)
		{
			Theme = theme;
			Units = units;
			FirstUnit = firstUnit;
			RungUnit = rungUnit;
			LastUnit = lastUnit;
			Recalled = recalled;
			Total = total;
		}

		public string Theme { get; }
		public int Units { get; }
		public int FirstUnit { get; }
		public int RungUnit { get; }
		public int LastUnit { get; }
		public int Recalled { get; }
		public int Total { get; }
	}

	public static class ThemeLadder
	{
		public const double RungShare = 0.8;

		public static ThemeSummary Summarize(Curriculum curriculum, string theme, HashSet<string> recalledIds)
		{
			int units = 0;
			int first = -1;
			int rung = -1;
			int last = -1;
			int recalled = 0;
			int total = 0;
			for (int i = 0; i < curriculum.units.Length; i++)
			{
				var unit = curriculum.units[i];
				if (unit.theme != theme)
					continue;

				int unitRecalled = unit.exercises.Count(x => recalledIds.Contains(x.id));
				units++;
				recalled += unitRecalled;
				total += unit.exercises.Length;
				if (first < 0)
					first = i;

				if (rung < 0 && unitRecalled < unit.exercises.Length * RungShare)
					rung = i;

				last = i;
			}
			return new ThemeSummary(theme, units, first, rung >= 0 ? rung : last, last, recalled, total);
		}
	}
}
