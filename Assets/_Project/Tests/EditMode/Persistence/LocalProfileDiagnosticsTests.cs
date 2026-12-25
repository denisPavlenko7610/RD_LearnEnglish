using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using LearnEnglish.Core;
using NUnit.Framework;
using RD.Save;
using UnityEngine;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class LocalProfileDiagnosticsTests
	{
		private const string Utc = "2026-12-09T12:00:00.0000000Z";

		[Test]
		public void GetJsonUtf8ByteCountCountsSerializedUtf8Bytes()
		{
			var snapshot = new ProfileDocument { lastUnit = "ёж" };
			string json = JsonUtility.ToJson(snapshot);

			Assert.That(json, Does.Contain("ёж"));
			Assert.That(Encoding.UTF8.GetByteCount(json), Is.GreaterThan(json.Length));
			Assert.That(
				LocalProfileDiagnostics.GetJsonUtf8ByteCount(snapshot),
				Is.EqualTo(Encoding.UTF8.GetByteCount(json))
			);
		}

		[Test]
		public void GetJsonUtf8ByteCountRejectsNullSnapshot()
		{
			var exception = Assert.Throws<ArgumentNullException>(() =>
				LocalProfileDiagnostics.GetJsonUtf8ByteCount<ProfileDocument>(null));

			Assert.That(exception.ParamName, Is.EqualTo("snapshot"));
		}

		[UnityTest]
		public IEnumerator SaveAsyncRejectsNullStore()
		{
			var save = LocalProfileDiagnostics.SaveAsync<ProfileDocument>(null, "profile-test", new ProfileDocument())
				.GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			var exception = Assert.Throws<ArgumentNullException>(() => save.GetResult());

			Assert.That(exception.ParamName, Is.EqualTo("store"));
		}

		[UnityTest]
		public IEnumerator SaveAsyncWritesSnapshotAndReturnsMeasuredMetrics()
		{
			string directory = Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N"));
			const string slot = "profile-diagnostics-test";
			var snapshot = new ProfileDocument { lastUnit = "a1.everyday-words" };
			int expectedBytes = LocalProfileDiagnostics.GetJsonUtf8ByteCount(snapshot);
			LogAssert.Expect(LogType.Log, new Regex(
				"^Local profile save: slot=" + slot + "; jsonUtf8Bytes=" + expectedBytes + "; elapsedMs=[0-9]+\\.[0-9]{3}$"));

			var save = LocalProfileDiagnostics.SaveAsync(new SaveStore(directory), slot, snapshot).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;
			ProfileSaveMetrics metrics = save.GetResult();

			Assert.That(metrics.IsMeasured, Is.True);
			Assert.That(metrics.JsonUtf8Bytes, Is.EqualTo(expectedBytes));
			Assert.That(metrics.ElapsedMilliseconds, Is.GreaterThanOrEqualTo(0d));
			Assert.That(new FileInfo(Path.Combine(directory, slot + ".json")).Length, Is.EqualTo(expectedBytes));
		}

		[Test]
		public void LogLearningActivityWritesAggregatesWithoutLearningIdentifiers()
		{
			const string privatePhrase = "private learner phrase must not appear";
			var profile = new SkillProfile
			{
				skills =
				{
					new SkillProgress
					{
						skillId = privatePhrase,
						lastOutcome = AttemptOutcome.Correct,
						history =
						{
							CreateEvidence(privatePhrase + " attempt one", privatePhrase, 4),
							CreateEvidence(privatePhrase + " attempt two", privatePhrase, 7)
						}
					}
				}
			};
			LogAssert.Expect(
				LogType.Log,
				"Local learning aggregates (mode/outcome/count/seconds): Recognition/Correct:count=2,seconds=11"
			);

			LocalProfileDiagnostics.LogLearningActivity(profile);
		}

		[Test]
		public void LogLearningActivityDoesNotWriteWhenThereIsNoActivity()
		{
			LocalProfileDiagnostics.LogLearningActivity(new SkillProfile());

			LogAssert.NoUnexpectedReceived();
		}

		[Test]
		public void LogLearningActivityRejectsNullProfile()
		{
			var exception = Assert.Throws<ArgumentNullException>(() =>
				LocalProfileDiagnostics.LogLearningActivity(null));

			Assert.That(exception.ParamName, Is.EqualTo("profile"));
		}

		private static AttemptEvidence CreateEvidence(string attemptId, string skillId, int durationSeconds)
		{
			return new AttemptEvidence
			{
				attemptId = attemptId,
				sessionId = "session-" + attemptId,
				variantId = "variant-" + attemptId,
				skillId = skillId,
				mode = ExerciseMode.Recognition,
				channel = EvidenceChannel.Choice,
				result = AttemptOutcome.Correct,
				utc = Utc,
				durationSeconds = durationSeconds
			};
		}
	}
}