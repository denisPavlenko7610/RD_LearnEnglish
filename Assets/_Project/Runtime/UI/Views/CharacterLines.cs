namespace LearnEnglish
{
	internal static class CharacterLines
	{
		internal const string Home = "Home";
		internal const string Review = "Review";
		internal const string Return = "Return";
		internal const string Morning = "Morning";
		internal const string Evening = "Evening";
		internal const string Correct = "Correct";
		internal const string Wrong = "Wrong";
		internal const string Typo = "Typo";
		internal const string Mission = "Mission";
		private const string KeyPrefix = "talk";
		private const int EveningStarts = 18;
		private const int DayStarts = 5;
		private const int MorningEnds = 11;

		internal static string Key(string character, string moment, int turn)
		{
			int count = Count(moment);
			return KeyPrefix + character + moment + (turn % count + count) % count;
		}

		internal static int Count(string moment) => moment switch
		{
			Home => 6,
			Correct => 5,
			Wrong => 4,
			Typo => 2,
			_ => 1
		};

		internal static string Greeting(int dueReviews, bool lightReturn, int hour, int day)
		{
			if (lightReturn)
				return Return;
			if (dueReviews > 0)
				return Review;
			if (day % 2 == 0)
				return Home;
			return hour >= EveningStarts || hour < DayStarts ? Evening : hour < MorningEnds ? Morning : Home;
		}
	}
}
