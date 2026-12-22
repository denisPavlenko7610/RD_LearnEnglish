using System;
using System.IO;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class CheckpointChoiceTests
	{
		private static SessionCheckpoint Checkpoint(string id, string plannedUtc) => new()
		{
			plan = new SessionPlan { id = id, plannedUtc = plannedUtc }
		};

		[Test]
		public void NewerPlanWinsInEitherSaveSlot()
		{
			var older = Checkpoint("plan.a", "2026-01-01T10:00:00.0000000Z");
			var newer = Checkpoint("plan.b", "2026-01-01T11:00:00.0000000Z");

			var fromSkill = LessonCheckpointStore.Choose(older, newer);
			var fromProfile = LessonCheckpointStore.Choose(newer, older);

			Assert.That(fromSkill.Checkpoint, Is.SameAs(newer));
			Assert.That(fromSkill.InSkillProfile, Is.True);
			Assert.That(fromProfile.Checkpoint, Is.SameAs(newer));
			Assert.That(fromProfile.InSkillProfile, Is.False);
			Assert.That(fromSkill.Conflict || fromProfile.Conflict, Is.False);
		}

		[Test]
		public void DifferentPlansWithoutAnOrderRemainAConflict()
		{
			var result = LessonCheckpointStore.Choose(Checkpoint("plan.a", null), Checkpoint("plan.b", null));

			Assert.That(result.Conflict, Is.True);
		}

		[Test]
		public void QuarantineKeepsBothDamagedCopies()
		{
			string directory = Path.GetFullPath(Path.Combine("TestResults", "quarantine", Guid.NewGuid().ToString("N")));
			Directory.CreateDirectory(directory);
			File.WriteAllText(Path.Combine(directory, "slot.json"), "primary");
			File.WriteAllText(Path.Combine(directory, "slot.json.bak"), "backup");

			string target = DamagedSaveQuarantine.Move(directory, "slot", DateTime.UtcNow);

			Assert.That(File.Exists(Path.Combine(directory, "slot.json")), Is.False);
			Assert.That(File.ReadAllText(Path.Combine(target, "slot.json")), Is.EqualTo("primary"));
			Assert.That(File.ReadAllText(Path.Combine(target, "slot.json.bak")), Is.EqualTo("backup"));
		}
	}
}
