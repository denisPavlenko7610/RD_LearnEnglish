using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal sealed class PartnerPresenter
	{
		private const string HappyClass = "partner-happy";
		private const string WorriedClass = "partner-worried";
		private const string AwayClass = "partner-away";
		private const long EnterMilliseconds = 32;
		private const long BreathMilliseconds = 33;
		private const float BreathSpeed = 1.6f;
		private const float BreathHeight = 1.6f;
		private const string MoodPrefix = "partner-mood-";
		private const string HeroPrefix = "hero-";
		private static readonly string[] CorrectMoods = { null, "laugh", "proud" };
		private static readonly string[] IncorrectMoods = { null, "surprised", "thinking" };
		private static readonly string[] Moods = { "laugh", "shy", "surprised", "thinking", "proud", "determined" };
		private static readonly string[] HomeCast = { "Nora", "Kai", "Lilia", "Sam", "Jun", "Aravind" };
		private static readonly string[] HomeMoods = { string.Empty, "-laugh", "-proud" };
		private readonly EverydayView _view;
		private string _homeClass;
		private string _homeCharacter;
		private string _partnerCharacter;
		private string _partnerName;
		private int _homeLine;
		private int _reaction;

		internal PartnerPresenter(EverydayView view)
		{
			_view = view;
		}

		internal void Bind()
		{
			_view.Root.schedule.Execute(Breathe).Every(BreathMilliseconds);
			_view.B("homeTalkButton").tooltip = _view.T("talkNext");
			_view.B("homeTalkButton").clicked += TalkAtHome;
			_view.E("homeCharacter").RegisterCallback<ClickEvent>(_ => TalkAtHome());
		}

		internal void ShowDialogue(string dialogue)
		{
			string speaker = DialogueCast.PartnerIn(dialogue);
			_view.Show("dialoguePartner", speaker != null);
			_view.Show("feedbackPartnerSay", false);
			_partnerCharacter = null;
			if (speaker != null)
				Enter("dialoguePortrait", "dialoguePartnerName", speaker, DialogueCast.PortraitFor(speaker));
		}

		internal void ShowMission(string role)
		{
			string speaker = DialogueCast.NameInRole(role);
			if (!DialogueCast.IsName(speaker))
				speaker = DialogueCast.CharacterOf(DialogueCast.PortraitFor(speaker));
			Enter("missionPortrait", "missionPartnerName", speaker, DialogueCast.PortraitFor(speaker));
			_view.L("missionPartnerSay").text = PartnerLine(CharacterLines.Mission);
		}

		internal void React(string portraitName, AnswerOutcome outcome)
		{
			var portrait = _view.E(portraitName);
			portrait.EnableInClassList(HappyClass, outcome == AnswerOutcome.Correct);
			portrait.EnableInClassList(WorriedClass, outcome == AnswerOutcome.Incorrect);
			string mood = outcome switch
			{
				AnswerOutcome.Correct => CorrectMoods[_reaction % CorrectMoods.Length],
				AnswerOutcome.Incorrect => IncorrectMoods[_reaction % IncorrectMoods.Length],
				AnswerOutcome.MinorTypo => "shy",
				_ => "determined"
			};
			SetMood(portrait, mood);
			string moment = outcome switch
			{
				AnswerOutcome.Correct => CharacterLines.Correct,
				AnswerOutcome.Incorrect => CharacterLines.Wrong,
				AnswerOutcome.MinorTypo => CharacterLines.Typo,
				_ => null
			};
			bool speaks = moment != null && _partnerCharacter != null;
			if (portraitName == "dialoguePortrait")
			{
				_view.Show("feedbackPartnerSay", speaks);
				if (speaks)
					_view.L("feedbackPartnerSay").text = PartnerLine(moment);
			}
			else if (speaks)
				_view.L("missionPartnerSay").text = PartnerLine(moment);
			_reaction++;
		}

		internal void Ponder(string portraitName) => SetMood(_view.E(portraitName), "thinking");

		internal void ShowHome(int dueReviews, bool lightReturn)
		{
			var character = _view.E("homeCharacter");
			if (_homeClass != null)
				character.RemoveFromClassList(_homeClass);
			var now = _view.Clock.UtcNow.ToLocalTime();
			int day = now.DayOfYear;
			string mood = lightReturn ? "-laugh" : dueReviews > 0 ? "-proud" : HomeMoods[day / HomeCast.Length % HomeMoods.Length];
			_homeCharacter = HomeCast[day % HomeCast.Length];
			_homeClass = HeroPrefix + _homeCharacter.ToLowerInvariant() + mood;
			character.AddToClassList(_homeClass);
			_homeLine = day;
			SayAtHome(CharacterLines.Greeting(dueReviews, lightReturn, now.Hour, day));
		}

		private void TalkAtHome()
		{
			if (_homeCharacter == null)
				return;

			_homeLine++;
			SayAtHome(CharacterLines.Home);
			var character = _view.E("homeCharacter");
			character.RemoveFromClassList(_homeClass);
			_homeClass = HeroPrefix + _homeCharacter.ToLowerInvariant() + HomeMoods[_homeLine % HomeMoods.Length];
			character.AddToClassList(_homeClass);
		}

		private void SayAtHome(string moment)
		{
			_view.L("homeTalkName").text = _homeCharacter;
			_view.L("homeTalkText").text = _view.T(CharacterLines.Key(_homeCharacter, moment, _homeLine));
		}

		private string PartnerLine(string moment) =>
			$"{_partnerName}: {_view.T(CharacterLines.Key(_partnerCharacter, moment, _reaction))}";

		private static void SetMood(VisualElement portrait, string mood)
		{
			foreach (string known in Moods)
				portrait.EnableInClassList(MoodPrefix + known, known == mood);
		}

		private void Enter(string portraitName, string labelName, string speaker, string portraitClass)
		{
			_partnerName = speaker;
			_partnerCharacter = DialogueCast.CharacterOf(portraitClass);
			var portrait = _view.E(portraitName);
			foreach (string known in DialogueCast.Portraits)
				portrait.EnableInClassList(known, known == portraitClass);
			portrait.RemoveFromClassList(HappyClass);
			portrait.RemoveFromClassList(WorriedClass);
			SetMood(portrait, null);
			_view.L(labelName).text = speaker;
			if (!_view.SettingsSession.MotionEnabled)
				return;

			portrait.AddToClassList(AwayClass);
			portrait.schedule.Execute(() => portrait.RemoveFromClassList(AwayClass)).StartingIn(EnterMilliseconds);
		}

		private void Breathe()
		{
			if (!_view.SettingsSession.MotionEnabled)
				return;

			float lift = Mathf.Sin(Time.unscaledTime * BreathSpeed) * BreathHeight;
			_view.E("homeCharacter").style.translate = new Translate(0f, lift);
		}
	}
}
