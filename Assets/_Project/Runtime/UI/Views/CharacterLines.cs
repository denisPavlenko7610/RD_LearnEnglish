namespace LearnEnglish
{
	internal static class CharacterLines
	{
		internal const string Story = "Story";
		internal const string Review = "Review";
		internal const string Return = "Return";
		internal const string Morning = "Morning";
		internal const string Evening = "Evening";
		internal const string Correct = "Correct";
		internal const string Helped = "Helped";
		internal const string Wrong = "Wrong";
		internal const string Typo = "Typo";
		internal const string SelfCheck = "SelfCheck";
		internal const string Skip = "Skip";
		internal const string Hint = "Hint";
		internal const string Mission = "Mission";
		internal const string Done = "Done";
		internal const int StandaloneStoryCount = 24;
		private const int StoryChainCount = 4;
		private const int PartsPerChain = 3;
		private const string KeyPrefix = "talk";
		private const int EveningStarts = 18;
		private const int DayStarts = 5;
		private const int MorningEnds = 11;

		internal static string Key(string character, string moment, int turn)
		{
			int count = Count(moment);
			return KeyPrefix + character + moment + (turn % count + count) % count;
		}

		internal static string TopicKey(string theme, int turn) => $"talkTopic_{theme}_{turn % 2}";

		internal static int Count(string moment) => moment switch
		{
			Story => StandaloneStoryCount + StoryChainCount * PartsPerChain,
			Correct => 5,
			Wrong => 4,
			Typo => 2,
			Done => 2,
			_ => 1
		};

		internal static string Greeting(int dueReviews, bool lightReturn, int hour, int day)
		{
			if (lightReturn)
				return Return;
			if (dueReviews > 0)
				return Review;
			if (day % 2 == 0)
				return Story;
			return hour >= EveningStarts || hour < DayStarts ? Evening : hour < MorningEnds ? Morning : Story;
		}
	}
}
