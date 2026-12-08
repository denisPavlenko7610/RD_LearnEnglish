using System;
using System.Collections.Generic;
using System.Linq;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class PlacementItem
	{
		public const int OptionCount = 4;
		public string id;
		public string level;
		public string skill;
		public string prompt;
		public string text;
		public string[] options;
		public string answer;
	}

	public static class PlacementSkills
	{
		public const string Vocabulary = "vocabulary";
		public const string Grammar = "grammar";
		public const string Reading = "reading";

		public static bool IsKnown(string skill) => skill is Vocabulary or Grammar or Reading;
	}

	public sealed class PlacementBand
	{
		public string Level { get; }
		public int Asked { get; }
		public int Correct { get; }
		public bool Passed { get; }

		public PlacementBand(string level, int asked, int correct, bool passed)
		{
			Level = level;
			Asked = asked;
			Correct = correct;
			Passed = passed;
		}
	}

	public sealed class PlacementResult
	{
		public string Level { get; }
		public IReadOnlyList<PlacementBand> Bands { get; }
		public bool ReachedTop { get; }

		public PlacementResult(string level, IReadOnlyList<PlacementBand> bands, bool reachedTop)
		{
			Level = level;
			Bands = bands;
			ReachedTop = reachedTop;
		}
	}

	public sealed class PlacementCheck
	{
		public const int ItemsPerLevel = 6;
		public const int PassMark = 4;
		public const int StopAfterMisses = 2;
		public const string StartLevel = "A0";
		public static readonly string[] Levels = { "A1", "A2", "B1", "B2" };
		private readonly PlacementItem[][] _bands;
		private readonly List<PlacementBand> _finished = new();
		private int _band;
		private int _index;
		private int _correct;
		private int _misses;
		public bool Finished { get; private set; }
		public int Answered { get; private set; }
		public PlacementItem Current => Finished ? null : _bands[_band][_index];

		public PlacementCheck(IReadOnlyList<PlacementItem> items)
		{
			if (items == null)
				throw new ArgumentNullException(nameof(items));

			_bands = Levels.Select(level => items.Where(x => x.level == level).ToArray()).ToArray();
			if (_bands.Any(x => x.Length != ItemsPerLevel))
				throw new ArgumentException("Placement needs six items for each level from A1 to B2.");
		}

		public void Answer(string choice)
		{
			if (Finished)
				throw new InvalidOperationException("The placement check is finished.");

			bool correct = choice != null && choice == Current.answer;
			Answered++;
			_index++;
			if (correct)
			{
				_correct++;
				_misses = 0;
			}
			else
			{
				_misses++;
			}
			if (_index < ItemsPerLevel && _misses < StopAfterMisses)
				return;

			bool passed = _correct >= PassMark;
			_finished.Add(new PlacementBand(Levels[_band], _index, _correct, passed));
			if (!passed || _band == Levels.Length - 1)
			{
				Finished = true;
				return;
			}
			_band++;
			_index = 0;
			_correct = 0;
			_misses = 0;
		}

		public PlacementResult Result
		{
			get
			{
				if (!Finished)
					throw new InvalidOperationException("The placement check is not finished.");

				string level = StartLevel;
				foreach (var band in _finished)
				{
					if (!band.Passed)
						break;

					level = band.Level;
				}
				return new PlacementResult(level, _finished.ToArray(), _finished.Count == Levels.Length &&
					_finished[^1].Passed);
			}
		}
	}
}
