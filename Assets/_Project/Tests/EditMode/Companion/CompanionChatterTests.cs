using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class CompanionChatterTests
	{
		private const int LongestLine = 120;
		private const int FewestPlainStories = 12;

		[TestCase("Мой cat считает закладки игрушками.", "The cat is black.", true)]
		[TestCase("Мой cat считает закладки игрушками.", "Two CATS", true)]
		[TestCase("Мой cat считает закладки игрушками.", "The dog is black.", false)]
		[TestCase("Кот спит.", "The cat is black.", false)]
		[TestCase("Мой cat спит.", null, false)]
		public void StoryIsRejectedWhenItRepeatsAWordOfTheCard(string line, string card, bool shares)
		{
			Assert.That(CompanionChatter.SharesWord(line, new[] { card }), Is.EqualTo(shares));
		}

		[Test]
		public void CardTextsIncludeEveryPlaceWhereAnAnswerCanStand()
		{
			var exercise = new Exercise
			{
				prompt = "prompt",
				answers = new[] { "answer" },
				options = new[] { "option" },
				tokens = new[] { "token" },
				distractors = new[] { "distractor" },
				gapDistractors = new[] { "gap distractor" },
				pairs = new[] { new MatchPair { left = "left", right = "right" } },
				vocabularyTerm = "term",
				dialogue = "dialogue",
				transcript = "transcript",
				context = "context",
				reviewContext = new ReviewContext { context = "review" }
			};
			Assert.That(CompanionChatter.CardTexts(exercise), Is.EquivalentTo(new[]
			{
				"prompt", "answer", "option", "token", "distractor", "gap distractor", "left", "right", "term", "dialogue", "transcript",
				"context", "review"
			}));
		}

		[Test]
		public void EveryHostHasShortUniqueStoriesAndEnoughWithoutEnglish()
		{
			var strings = JsonUtility.FromJson<StringTable>(Resources.Load<TextAsset>("UIStrings").text).entries;
			Assert.That(strings.Where(entry => entry.key.StartsWith("talk") && entry.text.Length > LongestLine)
				.Select(entry => entry.key), Is.Empty);
			foreach (string host in CompanionRotation.Hosts)
			{
				var stories = strings.Where(entry => Regex.IsMatch(entry.key, "^talk" + host + "Story[0-9]+$"))
					.Select(entry => entry.text).ToArray();
				Assert.That(stories, Is.Unique, host);
				Assert.That(stories.Count(CompanionChatter.IsPlain), Is.AtLeast(FewestPlainStories), host);
				Assert.That(stories.Any(story => !CompanionChatter.IsPlain(story)), Is.True, host);
			}
		}

		[Test]
		public void EveryHostHasFourCompleteChainsWithNoEnglish()
		{
			var strings = JsonUtility.FromJson<StringTable>(Resources.Load<TextAsset>("UIStrings").text).entries;
			var byKey = strings.ToDictionary(entry => entry.key, entry => entry.text);
			foreach (string host in CompanionRotation.Hosts)
			{
				for (int chainStart = 24; chainStart < 36; chainStart += 3)
				{
					var parts = Enumerable.Range(chainStart, 3)
						.Select(index => byKey["talk" + host + "Story" + index]).ToArray();
					Assert.That(parts.All(CompanionChatter.IsPlain), Is.True, host);
					Assert.That(parts[0], Does.EndWith("?"), host);
					Assert.That(parts[2], Does.EndWith("."), host);
				}
			}
		}

		[Test]
		public void EveryCourseCardLeavesEveryHostSomethingToTell()
		{
			var strings = JsonUtility.FromJson<StringTable>(Resources.Load<TextAsset>("UIStrings").text).entries;
			var curriculum = JsonUtility.FromJson<Curriculum>(Resources.Load<TextAsset>("Curriculum").text);
			var stories = CompanionRotation.Hosts.ToDictionary(
				host => host,
				host => strings.Where(entry => entry.key.StartsWith("talk" + host + "Story")).Select(entry => entry.text).ToArray()
			);
			var silent = new List<string>();
			foreach (var exercise in curriculum.units.SelectMany(unit => unit.exercises))
			{
				var texts = CompanionChatter.CardTexts(exercise).ToArray();
				silent.AddRange(stories.Where(host => host.Value.All(story => CompanionChatter.SharesWord(story, texts)))
					.Select(host => exercise.id + " " + host.Key));
			}

			Assert.That(silent, Is.Empty);
		}

		[System.Serializable]
		private sealed class StringTable
		{
			public StringEntry[] entries;
		}

		[System.Serializable]
		private sealed class StringEntry
		{
			public string key;
			public string text;
		}
	}
}
