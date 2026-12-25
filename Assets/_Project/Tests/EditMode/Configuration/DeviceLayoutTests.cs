using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class DeviceLayoutTests
	{
		[Test]
		public void SafeInsetsScaleScreenPixelsToPanelUnits()
		{
			var insets = DeviceLayout.SafeInsets(new Rect(100, 40, 2200, 1000), new Vector2(2400, 1080), 1200);

			Assert.That(insets, Is.EqualTo(new Vector4(50, 20, 50, 20)));
		}

		[Test]
		public void SafeInsetsStayEmptyBeforeThePanelHasASize()
		{
			var insets = DeviceLayout.SafeInsets(new Rect(0, 0, 100, 100), new Vector2(100, 100), float.NaN);

			Assert.That(insets, Is.EqualTo(Vector4.zero));
		}

		[Test]
		public void KeyboardInsetScalesScreenPixelsToPanelUnits()
		{
			float inset = DeviceLayout.KeyboardInset(new Rect(0, 0, 2400, 500), new Vector2(2400, 1080), 1200);

			Assert.That(inset, Is.EqualTo(250));
		}

		[Test]
		public void HiddenKeyboardAddsNoInset()
		{
			Assert.That(DeviceLayout.KeyboardInset(default, new Vector2(2400, 1080), 1200), Is.Zero);
		}
	}
}
