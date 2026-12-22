using UnityEngine;

namespace LearnEnglish
{
	public static class DeviceLayout
	{
		public const float CompactWidth = 1100;
		public const float ShortHeight = 600;
		public static readonly Vector2Int TouchReferenceResolution = new(960, 540);

		public static Vector4 SafeInsets(Rect safeArea, Vector2 screen, float panelWidth)
		{
			if (screen.x <= 0 || screen.y <= 0 || panelWidth <= 0 || float.IsNaN(panelWidth))
				return Vector4.zero;

			float scale = panelWidth / screen.x;
			return new Vector4(
				Mathf.Max(0, safeArea.xMin),
				Mathf.Max(0, screen.y - safeArea.yMax),
				Mathf.Max(0, screen.x - safeArea.xMax),
				Mathf.Max(0, safeArea.yMin)
			) * scale;
		}
	}
}
