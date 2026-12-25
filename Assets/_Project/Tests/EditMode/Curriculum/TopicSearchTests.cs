using System;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class TopicSearchTests
	{
		private static Unit CreateUnit(string id, string title, string goal, string rule, string theme) => new()
		{
			id = id,
			title = title,
			goal = goal,
			rule = rule,
			theme = theme,
			exercises = new[] { new Exercise { id = id + ".01" } }
		};

		private static Curriculum CreateCurriculum()
		{
			var travel = CreateUnit("travel", "Поездка на поезде", "Купить билет.", "Use present simple.", "city");
			travel.exercises[0].vocabularyTerm = "boarding pass";
			travel.exercises[0].vocabularyMeaning = "посадочный талон";
			return new Curriculum
			{
				units = new[]
				{
					CreateUnit("goal", "Дела", "Обсудить встречу с коллегой.", "Use will.", "work"),
					CreateUnit("title", "Рабочая встреча", "Начать разговор.", "I've finished it.", "work"),
					travel,
					CreateUnit("plain", "Ёлка и снег", "Описать погоду.", "Use present perfect.", null)
				}
			};
		}

		private static string[] Find(string query)
		{
			var curriculum = CreateCurriculum();
			return new TopicSearch(curriculum, theme => theme == "work" ? "Работа и учёба" : "Город").Find(query)
				.Select(index => curriculum.units[index].id)
				.ToArray();
		}

		[TestCase("встречи", "title,goal")]
		[TestCase("  ВСТРЕЧА ", "title,goal")]
		[TestCase("работа", "goal,title")]
		[TestCase("work", "goal,title")]
		[TestCase("поездки", "travel")]
		[TestCase("boarding", "travel")]
		[TestCase("талон", "travel")]
		[TestCase("present perfect", "plain")]
		[TestCase("елка", "plain")]
		[TestCase("i’ve", "title")]
		[TestCase("встреча билет", "")]
		[TestCase("arding", "")]
		[TestCase("zzz", "")]
		[TestCase("", "")]
		[TestCase(" ?! ", "")]
		[TestCase(null, "")]
		public void FindMatchesEveryWordAndRanksTitlesFirst(string query, string expected)
		{
			Assert.That(string.Join(",", Find(query)), Is.EqualTo(expected));
		}

		[Test]
		public void ConstructorRejectsMissingDependencies()
		{
			Assert.That(() => new TopicSearch(null, theme => theme), Throws.ArgumentNullException);
			Assert.That(() => new TopicSearch(CreateCurriculum(), null), Throws.ArgumentNullException);
		}

		[TestCase("travel")]
		[TestCase("работа")]
		[TestCase("еда")]
		[TestCase("phrasal")]
		[TestCase("B2")]
		[TestCase("present perfect")]
		public void FindReturnsTopicsFromTheAuthoredCurriculum(string query)
		{
			var curriculum = JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>("Curriculum").text);
			var strings = JsonUtility.FromJson<StringTable>(Resources.Load<TextAsset>("UIStrings").text);
			var search = new TopicSearch(
				curriculum,
				theme => strings.entries.Single(entry => entry.key == "subject_" + theme).text
			);

			Assert.That(search.Find(query), Is.Not.Empty);
		}

		[Serializable]
		private sealed class StringTable
		{
			public StringEntry[] entries;
		}

		[Serializable]
		private sealed class StringEntry
		{
			public string key;
			public string text;
		}
	}
}
