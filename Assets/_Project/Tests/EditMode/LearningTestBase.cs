using System;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public abstract class LearningTestBase
	{
		protected Curriculum _curriculum;
		protected DateTime _now;
		protected Unit First => _curriculum.units.Single(x => x.id == "a1.introductions");
		protected Unit Second => _curriculum.units[Array.IndexOf(_curriculum.units, First) + 1];
		protected Exercise Card => First.exercises[0];

		protected virtual bool SharesCurriculum => false;

		[SetUp]
		public void SetUp()
		{
			_now = TestClock.UtcNow;
			if (SharesCurriculum && _curriculum != null)
				return;

			_curriculum =
				JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text);
			foreach (var unit in _curriculum.units)
				unit.status = UnitStatus.Validated;
		}
	}
}