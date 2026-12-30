using System.Linq;
using LearnEnglish.Core;
using NUnit.Framework;
using UnityEngine;

namespace LearnEnglish.Tests
{
	public sealed class EarlyLessonContentTests : LearningTestBase
	{
		protected override bool SharesCurriculum => true;

		[Test]
		public void AskToRepeatLessonHasTypedRecallInAddressAndColleagueContexts()
		{
			var unit = _curriculum.units.Single(x => x.id == "a2.ask-to-repeat");
			var exercises = unit.exercises.Where(x => x.lesson == 1).ToArray();
			var recallContexts = exercises.Where(x => x.stage == "recall").Select(x => x.context).ToArray();

			Assert.That(exercises.Length, Is.InRange(4, 10));
			Assert.That(unit.modelPhrase, Is.EqualTo("Could you say that again, please?"));
			Assert.That(recallContexts.Any(context => context.Contains("адрес")), Is.True);
			Assert.That(recallContexts.Any(context => context.Contains("коллег")), Is.True);
			Assert.That(exercises.SelectMany(x => x.answers), Does.Contain("Could you say that again, please?"));
			Assert.That(exercises.SelectMany(x => x.answers), Does.Contain("Could you speak a bit more slowly, please?"));
		}

		[Test]
		public void AgreeOnTimeLessonPracticesAvailabilityAndConfirmationAcrossContexts()
		{
			var unit = _curriculum.units.Single(x => x.id == "a2.agree-on-time");
			var exercises = unit.exercises.Where(x => x.lesson == 1).ToArray();
			var recallContexts = exercises.Where(x => x.stage == "recall").Select(x => x.context).ToArray();

			Assert.That(exercises.Length, Is.InRange(4, 10));
			Assert.That(unit.modelPhrase, Is.EqualTo("Are you free on Friday afternoon?"));
			Assert.That(unit.rule, Does.Contain("Does 3 p.m. work for you?"));
			Assert.That(recallContexts.Any(context => context.Contains("встрет")), Is.True);
			Assert.That(recallContexts.Any(context => context.Contains("гости")), Is.True);
			Assert.That(exercises.SelectMany(x => x.answers), Does.Contain("Are you free on Friday evening?"));
			Assert.That(exercises.SelectMany(x => x.answers), Does.Contain("Does Sunday afternoon work for you?"));
			Assert.That(exercises.SelectMany(x => x.answers), Does.Contain("Yes, that works for me."));
		}

		[Test]
		public void RescheduleLessonPracticesRequestsAndConfirmationInMeetingAndBookingContexts()
		{
			var unit = _curriculum.units.Single(x => x.id == "a2.reschedule-meeting");
			var exercises = unit.exercises.Where(x => x.lesson == 1).ToArray();
			var recallContexts = exercises.Where(x => x.stage == "recall").Select(x => x.context).ToArray();

			Assert.That(unit.status, Is.EqualTo("validated"));
			Assert.That(exercises.Length, Is.EqualTo(10));
			Assert.That(unit.modelPhrase, Is.EqualTo("Could we move our meeting to Thursday afternoon?"));
			Assert.That(unit.rule, Does.Contain("Can we reschedule for this afternoon?"));
			Assert.That(recallContexts.Any(context => context.Contains("звон")), Is.True);
			Assert.That(recallContexts.Any(context => context.Contains("клиник")), Is.True);
			Assert.That(exercises.SelectMany(x => x.answers), Does.Contain("Can I reschedule my appointment for Friday morning?"));
			Assert.That(exercises.SelectMany(x => x.answers), Does.Contain("Friday morning works for me."));
		}

		[Test]
		public void PastEventsLessonPracticesYesterdayAgoAndTransfersRecallToTravel()
		{
			var unit = _curriculum.units.Single(x => x.id == "a2.tell-what-happened");
			var exercises = unit.exercises.Where(x => x.lesson == 1).ToArray();
			var recallContexts = exercises.Where(x => x.stage == "recall").Select(x => x.context).ToArray();
			var authoredUnit = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			).units.Single(x => x.id == unit.id);

			Assert.That(authoredUnit.status, Is.EqualTo("validated"));
			Assert.That(authoredUnit.canDo, Has.Length.EqualTo(1));
			Assert.That(exercises.Length, Is.EqualTo(10));
			Assert.That(unit.modelPhrase, Is.EqualTo("I reported the bug yesterday."));
			Assert.That(unit.rule, Does.Contain("yesterday"));
			Assert.That(unit.rule, Does.Contain("ago"));
			Assert.That(exercises.SelectMany(x => x.answers), Does.Contain("The parcel arrived two days ago."));
			Assert.That(exercises.SelectMany(x => x.answers), Does.Contain("I didn't receive the parcel yesterday."));
			Assert.That(recallContexts.Any(context => context.Contains("платформе") && context.Contains("час назад")), Is.True);
		}

		[Test]
		public void ProblemLessonSeparatesSingularAndPluralNegativesAndTransfersRecallToAnAppliance()
		{
			var unit = _curriculum.units.Single(x => x.id == "a2.explain-problem");
			var exercises = unit.exercises.Where(x => x.lesson == 1).ToArray();
			var recallContexts = exercises.Where(x => x.stage == "recall").Select(x => x.context).ToArray();
			var authoredUnit = JsonUtility.FromJson<Curriculum>(
				Resources.Load<TextAsset>(EnglishBootstrap.CurriculumResource).text
			).units.Single(x => x.id == unit.id);
			var answers = exercises.SelectMany(x => x.answers).ToArray();

			Assert.That(authoredUnit.status, Is.EqualTo("validated"));
			Assert.That(authoredUnit.canDo, Has.Length.EqualTo(1));
			Assert.That(exercises.Length, Is.EqualTo(10));
			Assert.That(unit.modelPhrase, Is.EqualTo("The problem is that the app doesn't open when I tap the icon."));
			Assert.That(unit.rule, Does.Contain("doesn't"));
			Assert.That(unit.rule, Does.Contain("don't"));
			Assert.That(answers, Does.Contain("The problem is that the sign-in page doesn't load when I enter my password."));
			Assert.That(answers, Does.Contain("The sign-in page doesn't load when I enter my password."));
			Assert.That(answers, Does.Contain("The buttons don't respond after I sign in."));
			Assert.That(answers, Does.Not.Contain("The app doesn't opens when I tap the icon."));
			Assert.That(answers, Does.Not.Contain("The buttons doesn't respond after I sign in."));
			Assert.That(recallContexts.Any(context => context.ToLowerInvariant().Contains("coffee machine")), Is.True);
		}
	}
}