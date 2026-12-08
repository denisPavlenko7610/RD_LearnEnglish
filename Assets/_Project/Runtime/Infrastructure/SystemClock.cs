using System;
using System.Diagnostics;

namespace LearnEnglish
{
	public sealed class SystemClock : IClock
	{
		public DateTime UtcNow => DateTime.UtcNow;
		public double MonotonicSeconds => Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency;
	}
}