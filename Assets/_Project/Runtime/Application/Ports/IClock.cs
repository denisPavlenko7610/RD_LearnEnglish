using System;

namespace LearnEnglish
{
	public interface IClock
	{
		DateTime UtcNow { get; }
		double MonotonicSeconds { get; }
	}
}