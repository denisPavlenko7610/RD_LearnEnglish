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
		public const string Writing = "writing";
		public const string Listening = "listening";

		public static bool IsKnown(string skill) => skill is Vocabulary or Grammar or Reading;
	}

	[Serializable]
	public sealed class PlacementProbeItem
	{
		public string id;
		public string level;
		public string skill;
		public string prompt;
		public string[] samples;
		public string audioId;
		public string[] options;
		public string answer;

		public bool Matches(string response) => skill == PlacementSkills.Writing
			? AnswerMatcher.Matches(response, samples)
			: skill == PlacementSkills.Listening && AnswerMatcher.Matches(response, new[] { answer });

		public void Validate()
		{
			if (string.IsNullOrWhiteSpace(id) || id != id.Trim() ||
				Array.IndexOf(PlacementCheck.Levels, level) < 0 ||
				string.IsNullOrWhiteSpace(prompt) || prompt != prompt.Trim())
				throw new ArgumentException("Invalid placement probe.");

			if (skill == PlacementSkills.Writing)
			{
				if (samples == null || samples.Length == 0 || samples.Any(sample =>
					string.IsNullOrWhiteSpace(sample) || sample != sample.Trim()) ||
					samples.Select(AnswerMatcher.Normalize).Distinct().Count() != samples.Length ||
					!string.IsNullOrEmpty(audioId) || options is { Length: > 0 } || !string.IsNullOrEmpty(answer))
					throw new ArgumentException("Invalid writing placement probe " + id + ".");

				return;
			}

			if (skill != PlacementSkills.Listening || string.IsNullOrWhiteSpace(audioId) || audioId != audioId.Trim() ||
				samples is { Length: > 0 } || options == null || options.Length != PlacementItem.OptionCount ||
				options.Any(option => string.IsNullOrWhiteSpace(option) || option != option.Trim()) ||
				options.Select(AnswerMatcher.Normalize).Distinct().Count() != PlacementItem.OptionCount ||
				string.IsNullOrWhiteSpace(answer) || answer != answer.Trim() || options.Count(x => x == answer) != 1)
				throw new ArgumentException("Invalid listening placement probe " + id + ".");
		}
	}

	public enum PlacementSpeakingSelfReport
	{
		NotReported,
		NeedSupport,
		CanManageFamiliarTopics,
		CanExplainWithDetail
	}

	public sealed class PlacementDiagnostic
	{
		private readonly PlacementProbeItem _writing;
		private readonly PlacementProbeItem _listening;

		public bool Skipped { get; private set; }
		public bool WritingAnswered { get; private set; }
		public bool WritingMatchesSample { get; private set; }
		public bool ListeningPlaybackStarted { get; private set; }
		public bool ListeningAnswered { get; private set; }
		public bool ListeningMatchesAnswer { get; private set; }
		public PlacementSpeakingSelfReport SpeakingSelfReport { get; private set; }

		public PlacementDiagnostic(PlacementProbeItem writing, PlacementProbeItem listening)
		{
			if (writing == null || writing.skill != PlacementSkills.Writing)
				throw new ArgumentException("A writing probe is required.", nameof(writing));

			writing.Validate();
			if (listening != null)
			{
				listening.Validate();
				if (listening.skill != PlacementSkills.Listening || listening.level != writing.level)
					throw new ArgumentException("Listening probe must match the writing probe level.", nameof(listening));
			}

			_writing = writing;
			_listening = listening;
		}

		public void AnswerWriting(string response)
		{
			EnsureNotSkipped();
			if (string.IsNullOrWhiteSpace(response))
				throw new ArgumentException("Writing response cannot be empty.", nameof(response));

			WritingAnswered = true;
			WritingMatchesSample = _writing.Matches(response);
		}

		public bool ReportListeningPlaybackStarted(bool started)
		{
			EnsureNotSkipped();
			ListeningPlaybackStarted = _listening != null && started;
			ListeningAnswered = false;
			ListeningMatchesAnswer = false;

			return ListeningPlaybackStarted;
		}

		public bool AnswerListening(string response)
		{
			EnsureNotSkipped();
			if (_listening == null || !ListeningPlaybackStarted || string.IsNullOrWhiteSpace(response))
				return false;

			ListeningAnswered = true;
			ListeningMatchesAnswer = _listening.Matches(response);
			return true;
		}

		public void ReportSpeakingSelfAssessment(PlacementSpeakingSelfReport report)
		{
			EnsureNotSkipped();
			if (report is PlacementSpeakingSelfReport.NotReported ||
				!Enum.IsDefined(typeof(PlacementSpeakingSelfReport), report))
				throw new ArgumentOutOfRangeException(nameof(report));

			SpeakingSelfReport = report;
		}

		public void Skip()
		{
			Skipped = true;
		}

		private void EnsureNotSkipped()
		{
			if (Skipped)
				throw new InvalidOperationException("The placement diagnostics were skipped.");
		}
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
			bool passStillReachable = _correct + ItemsPerLevel - _index >= PassMark;
			if (_index < ItemsPerLevel && (_misses < StopAfterMisses || passStillReachable))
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
