using System;
using System.Reflection;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class MissionResponseEvaluationTests
	{
		[Test]
		public void ConstructorRejectsNullEvaluation()
		{
			var constructor = typeof(MissionResponseEvaluation).GetConstructor(
				BindingFlags.Instance | BindingFlags.NonPublic,
				null,
				new[] { typeof(string), typeof(AnswerEvaluation) },
				null
			);
			Assert.That(constructor, Is.Not.Null);

			var exception = Assert.Throws<TargetInvocationException>(() => constructor.Invoke(new object[] { "intent", null }));

			Assert.That(exception.InnerException, Is.TypeOf<ArgumentNullException>());
			Assert.That(((ArgumentException)exception.InnerException).ParamName, Is.EqualTo("evaluation"));
		}
	}
}