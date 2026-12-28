using System;
using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;

namespace LearnEnglish.Tests
{
	public sealed class CompanionRotationTests
	{
		[Test]
		public void EveryHomeHostGetsADayWithinAWeek()
		{
			var rotation = new CompanionRotation();
			var seen = new HashSet<string>();
			for (int day = 1; day <= CompanionRotation.HomeHosts.Count; day++)
			{
				rotation.StartDay(day);
				Assert.That(rotation.Host, Is.EqualTo(rotation.HomeHost));
				seen.Add(rotation.HomeHost);
			}

			Assert.That(seen, Is.EquivalentTo(CompanionRotation.HomeHosts));
		}

		[Test]
		public void HostChangesAfterThreeCardsAndEveryoneTakesATurn()
		{
			var rotation = new CompanionRotation();
			rotation.StartDay(7);
			var hosts = new List<string>();
			for (int card = 0; card < CompanionRotation.CardsPerHost * CompanionRotation.Hosts.Count; card++)
			{
				rotation.BeginCard(null);
				hosts.Add(rotation.Host);
			}

			Assert.That(hosts.Distinct(), Is.EquivalentTo(CompanionRotation.Hosts));
			Assert.That(hosts.GroupBy(host => host).Select(group => group.Count()), Is.All.EqualTo(CompanionRotation.CardsPerHost));
		}

		[Test]
		public void DialogueGuestReplacesTheHostOnlyForThatCard()
		{
			var rotation = new CompanionRotation();
			rotation.StartDay(7);
			rotation.BeginCard(null);
			string host = rotation.Host;
			rotation.BeginCard("Sam");
			Assert.That(rotation.Host, Is.EqualTo("Sam"));
			rotation.BeginCard(null);
			Assert.That(rotation.Host, Is.EqualTo(host));
		}

		[Test]
		public void ReturningHomeOnTheSameDayDoesNotRestartTheRotation()
		{
			var rotation = new CompanionRotation();
			rotation.StartDay(7);
			rotation.Next();
			string host = rotation.Host;
			rotation.StartDay(7);
			Assert.That(rotation.Host, Is.EqualTo(host));
			Assert.That(rotation.HomeHost, Is.Not.EqualTo(host));
		}

		[Test]
		public void StoriesDoNotRepeatUntilAllWereTold()
		{
			var rotation = new CompanionRotation();
			rotation.StartDay(200);
			var told = Enumerable.Range(0, 24).Select(_ => rotation.NextStory("Nora", 24)).ToArray();
			Assert.That(told, Is.Unique);
			Assert.That(told, Is.All.InRange(0, 23));
		}

		[Test]
		public void ToldStoriesContinueOnAnotherDay()
		{
			var rotation = new CompanionRotation();
			rotation.ResumeAfter("Nora", 22);
			rotation.StartDay(200);
			Assert.That(rotation.NextStory("Nora", 24), Is.EqualTo(23));
			Assert.That(rotation.NextStory("Nora", 24), Is.Zero);
		}

		[TestCase("Nora", -1)]
		[TestCase("Stranger", 3)]
		public void DamagedPositionFallsBackToTheDate(string host, int story)
		{
			var damaged = new CompanionRotation();
			damaged.ResumeAfter(host, story);
			damaged.StartDay(200);
			var fresh = new CompanionRotation();
			fresh.StartDay(200);
			Assert.That(damaged.NextStory(host, 24), Is.EqualTo(fresh.NextStory(host, 24)));
		}

		[Test]
		public void InvalidArgumentsAreRejected()
		{
			var rotation = new CompanionRotation();
			Assert.Throws<ArgumentOutOfRangeException>(() => rotation.StartDay(-1));
			Assert.Throws<ArgumentOutOfRangeException>(() => rotation.NextStory("Nora", 0));
		}
	}
}
