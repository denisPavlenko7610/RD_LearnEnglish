using System;
using System.Collections.Generic;

namespace LearnEnglish.Core
{
	public sealed class CompanionRotation
	{
		public const string Fox = "Fox";
		public const int CardsPerHost = 3;
		private const int StoryStride = 7;
		private static readonly string[] Cast = { Fox, "Nora", "Kai", "Rin", "Jun", "Lilia", "Sam", "Aravind", "Zoya", "Vera", "Lada", "Dina", "Timur", "Mark", "Arsen", "Selma", "Hugo" };
		private static readonly string[] HomeCast = { Fox, "Nora", "Kai", "Jun", "Lilia", "Sam", "Aravind" };
		private readonly Dictionary<string, int> _stories = new(StringComparer.Ordinal);
		private int _day = -1;
		private int _index;
		private int _cards;
		private string _guest;

		public static IReadOnlyList<string> Hosts => Cast;
		public static IReadOnlyList<string> HomeHosts => HomeCast;
		public string Host => _guest ?? Cast[_index];
		public string HomeHost => HomeCast[Math.Max(_day, 0) % HomeCast.Length];

		public void StartDay(int day)
		{
			if (day < 0)
				throw new ArgumentOutOfRangeException(nameof(day));
			if (day == _day)
				return;

			_day = day;
			_index = Array.IndexOf(Cast, HomeHost);
			_cards = 0;
			_guest = null;
		}

		public void BeginCard(string guest)
		{
			_guest = guest;
			if (guest != null)
				return;

			if (_cards == CardsPerHost)
				Next();
			_cards++;
		}

		public void Next()
		{
			_guest = null;
			_index = (_index + 1) % Cast.Length;
			_cards = 0;
		}

		public void ResumeAfter(string host, int story)
		{
			if (story >= 0 && Array.IndexOf(Cast, host) >= 0)
				_stories[host] = story;
		}

		public int NextStory(string host, int count)
		{
			if (count <= 0)
				throw new ArgumentOutOfRangeException(nameof(count));

			int story = _stories.TryGetValue(host, out int previous)
				? (previous % count + 1) % count
				: (int)((long)Math.Max(_day, 0) * StoryStride % count);
			_stories[host] = story;
			return story;
		}
	}
}
