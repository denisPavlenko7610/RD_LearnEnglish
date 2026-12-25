namespace LearnEnglish.Core
{
	public static class AnswerInputPolicy
	{
		private const int SuccessesBeforeBasicTyping = 2;
		private const int BasicTypingInterval = 2;

		public static bool IsBasicLevel(string level) => level is "A0" or "A1" or "A2";

		public static bool StartsWithTyping(string level, bool openResponse, int successes, bool failed, bool topicPractised)
		{
			if (!IsBasicLevel(level))
				return openResponse || (successes > 0 && !failed);

			return topicPractised && !failed && successes >= SuccessesBeforeBasicTyping &&
				successes % BasicTypingInterval == 0;
		}
	}
}
