namespace LearnEnglish.Core
{
	public static class ListeningEvaluator
	{
		public static AnswerEvaluation Evaluate(
			string answer,
			string[] acceptedAnswers,
			bool audioPlayed,
			bool transcriptRevealed
		)
		{
			if (transcriptRevealed)
				return AnswerEvaluator.Evaluate(answer, acceptedAnswers, EvidenceChannel.Reading);

			if (!audioPlayed)
				return new AnswerEvaluation(AnswerOutcome.Unavailable, EvidenceChannel.Listening);

			return AnswerEvaluator.Evaluate(answer, acceptedAnswers, EvidenceChannel.Listening);
		}
	}
}