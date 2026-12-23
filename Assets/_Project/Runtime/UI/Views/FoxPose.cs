using UnityEngine;

namespace LearnEnglish
{
	internal struct FoxPose
	{
		internal float Tilt;
		internal float EarDrop;
		internal float EarTwitch;
		internal float TailAngle;
		internal Vector2 Head;
		internal Vector2 Eyes;
		internal Vector2 Scale;

		internal static FoxPose Rest => new() { Scale = Vector2.one };
	}
}
