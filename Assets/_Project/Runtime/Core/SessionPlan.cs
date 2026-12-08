using System;

namespace LearnEnglish.Core
{
	[Serializable]
	public sealed class SessionRequest
	{
		public string source;
		public int budget;
		public int seed;
		public string resumeUnitId;
		public int maxRepairs;
	}

	[Serializable]
	public sealed class SessionPlan
	{
		public string id;
		public string source;
		public string resumeUnitId;
		public int budget;
		public int seed;
		public SessionStep[] steps = Array.Empty<SessionStep>();
		public int maxRepairs;
		public string plannedUtc;
		public string contentVersion;
	}

	[Serializable]
	public sealed class SessionStep
	{
		public string unitId;
		public string exerciseId;
	}
}