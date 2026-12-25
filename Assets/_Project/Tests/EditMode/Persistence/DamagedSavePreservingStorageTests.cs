using System;
using System.Collections;
using System.IO;
using LearnEnglish.Core;
using NUnit.Framework;
using RD.Save;
using UnityEngine;
using UnityEngine.TestTools;

namespace LearnEnglish.Tests
{
	public sealed class DamagedSavePreservingStorageTests
	{
		private const string FileName = SettingsRepository.Slot + ".json";
		private string _directory;
		private string PrimaryPath => Path.Combine(_directory, FileName);
		private string BackupPath => PrimaryPath + ".bak";

		[SetUp]
		public void SetUp()
		{
			_directory = Path.GetFullPath(Path.Combine("TestResults", "saves", Guid.NewGuid().ToString("N")));
			Directory.CreateDirectory(_directory);
		}

		[UnityTest]
		public IEnumerator RejectedPrimarySurvivesSavesAfterTheBackupIsLoaded(
			[Values("null", "{ not valid JSON", "{\"version\":99,\"theme\":\"ocean\"}")] string rejected
		)
		{
			WriteSettings(BackupPath, AppThemes.Ocean);
			File.WriteAllText(PrimaryPath, rejected);
			var repository = CreateRepository();
			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			Assert.That(load.GetResult().theme, Is.EqualTo(AppThemes.Ocean));
			Assert.That(repository.WritesBlocked, Is.False);
			for (int index = 0; index < 3; index++)
			{
				var save = repository.SaveAsync(new AppSettings { theme = AppThemes.Midnight }).GetAwaiter();
				while (!save.IsCompleted)
					yield return null;

				save.GetResult();
			}

			string[] preserved = PreservedDirectories();
			Assert.That(preserved, Has.Length.EqualTo(1));
			Assert.That(File.ReadAllText(Path.Combine(preserved[0], FileName)), Is.EqualTo(rejected));
			Assert.That(File.ReadAllText(PrimaryPath), Does.Contain(AppThemes.Midnight));
		}

		[UnityTest]
		public IEnumerator FailedPreservationStopsTheWriteAndARetryKeepsTheFile()
		{
			const string rejected = "null";
			WriteSettings(BackupPath, AppThemes.Ocean);
			File.WriteAllText(PrimaryPath, rejected);
			var repository = CreateRepository();
			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			load.GetResult();
			using (new FileStream(PrimaryPath, FileMode.Open, FileAccess.Read, FileShare.None))
			{
				var blocked = repository.SaveAsync(new AppSettings { theme = AppThemes.Midnight }).GetAwaiter();
				while (!blocked.IsCompleted)
					yield return null;

				Assert.That(() => blocked.GetResult(), Throws.InstanceOf<IOException>());
			}

			Assert.That(File.ReadAllText(PrimaryPath), Is.EqualTo(rejected));
			var retry = repository.SaveAsync(new AppSettings { theme = AppThemes.Midnight }).GetAwaiter();
			while (!retry.IsCompleted)
				yield return null;

			retry.GetResult();
			Assert.That(
				Array.Exists(PreservedDirectories(), directory =>
					File.Exists(Path.Combine(directory, FileName)) &&
					File.ReadAllText(Path.Combine(directory, FileName)) == rejected),
				Is.True
			);
		}

		[UnityTest]
		public IEnumerator ReadablePrimaryOrMissingPrimaryCreatesNoCopy([Values(true, false)] bool primaryExists)
		{
			WriteSettings(BackupPath, AppThemes.Ocean);
			if (primaryExists)
				WriteSettings(PrimaryPath, AppThemes.Sunrise);

			var repository = CreateRepository();
			var load = repository.LoadAsync().GetAwaiter();
			while (!load.IsCompleted)
				yield return null;

			load.GetResult();
			var save = repository.SaveAsync(new AppSettings { theme = AppThemes.Midnight }).GetAwaiter();
			while (!save.IsCompleted)
				yield return null;

			save.GetResult();
			Assert.That(PreservedDirectories(), Is.Empty);
		}

		private SettingsRepository CreateRepository() => new(
			new SaveStore(new DamagedSavePreservingStorage(_directory), new UnityJsonSaveSerializer())
		);

		private string[] PreservedDirectories() => Directory.GetDirectories(_directory, "damaged-*");

		private static void WriteSettings(string path, string theme) =>
			File.WriteAllText(path, JsonUtility.ToJson(new AppSettings { theme = theme }));
	}
}
