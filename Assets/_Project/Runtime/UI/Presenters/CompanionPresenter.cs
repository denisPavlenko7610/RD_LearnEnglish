using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal sealed class CompanionPresenter
	{
		private const long FrameMilliseconds = 16;
		private const long EnterMilliseconds = 32;
		private const float BreathSpeed = 1.6f;
		private const float BreathHeight = 1.6f;
		private const string HappyClass = "partner-happy";
		private const string WorriedClass = "partner-worried";
		private const string AwayClass = "partner-away";
		private const string MoodPrefix = "partner-mood-";
		private const string HeroPrefix = "hero-";
		private static readonly Regex EnglishPhrase = new("[A-Za-z]+(?:[ '’-][A-Za-z]+)*", RegexOptions.CultureInvariant);
		private static readonly Vector2 IdlePause = new(2.5f, 6f);
		private static readonly Vector2 StudyPause = new(7f, 14f);
		private static readonly FoxActivity[] Idle =
		{
			FoxActivity.Look, FoxActivity.Listen, FoxActivity.Yawn, FoxActivity.Stretch, FoxActivity.Nap,
			FoxActivity.Butterfly, FoxActivity.Leaf, FoxActivity.TailSweep
		};
		private static readonly FoxActivity[] Study =
		{
			FoxActivity.Look, FoxActivity.Listen, FoxActivity.Stretch, FoxActivity.TailSweep, FoxActivity.Leaf
		};
		private static readonly string[] CorrectMoods = { null, "laugh", "proud" };
		private static readonly string[] IncorrectMoods = { null, "surprised", "thinking" };
		private static readonly string[] StoryMoods = { null, "laugh", "proud", "surprised", "shy", "determined" };
		private static readonly string[] Moods = { "laugh", "shy", "surprised", "thinking", "proud", "determined" };
		private static readonly string[] HomeMoods = { string.Empty, "-laugh", "-proud" };
		private readonly EverydayView _view;
		private readonly CompanionRotation _rotation = new();
		private FoxPuppet _homeFox;
		private FoxPuppet _fox;
		private VisualElement _homeCharacter;
		private VisualElement _portrait;
		private IVisualElementScheduledItem _motion;
		private string _homeClass;
		private string _homeHost;
		private string _shownName;
		private string _shownHost;
		private string _cardId;
		private int _reaction;
		private int _topicStoryTurn;
		private readonly Button[] _hostQuizChoices = new Button[3];
		private int _inventedChoice;

		internal CompanionPresenter(EverydayView view)
		{
			_view = view;
		}

		internal void Bind()
		{
			_homeFox = new FoxPuppet(_view.E("homeFox"), 0f, IdlePause, Idle);
			_fox = new FoxPuppet(_view.E("companionFox"), 1.7f, StudyPause, Study);
			_homeCharacter = _view.E("homeCharacter");
			_portrait = _view.E("companionPortrait");
			_view.B("companionButton").tooltip = _view.T("talkNext");
			_view.B("companionButton").clicked += TalkInRail;
			_view.B("homeFoxButton").tooltip = _view.T("talkNext");
			_view.B("homeFoxButton").clicked += TalkAtHome;
			_view.B("homeTalkButton").tooltip = _view.T("talkNext");
			_view.B("homeTalkButton").clicked += TalkAtHome;
			_homeCharacter.RegisterCallback<ClickEvent>(_ => TalkAtHome());
			BindHostQuiz();
			_motion = _view.Root.schedule.Execute(Tick).Every(FrameMilliseconds);
			ApplyMotion();
		}

		internal void ApplyMotion()
		{
			if (_view.SettingsSession.MotionEnabled)
			{
				_motion.Resume();
				return;
			}

			_motion.Pause();
			_homeFox.Hold();
			_fox.Hold();
			_homeCharacter.style.translate = StyleKeyword.Null;
		}

		internal void ShowHome(int dueReviews, bool lightReturn)
		{
			var now = _view.Clock.UtcNow.ToLocalTime();
			int day = now.DayOfYear;
			_rotation.StartDay(day);
			_cardId = null;
			_homeHost = _rotation.HomeHost;
			_inventedChoice = day % _hostQuizChoices.Length;
			SetHostQuizOpen(false);
			bool fox = _homeHost == CompanionRotation.Fox;
			_view.Show("homeCharacter", !fox);
			_view.Show("homeFoxButton", fox);
			SetHomePose(lightReturn ? "-laugh" : dueReviews > 0 ? "-proud" : HomeMoods[day % HomeMoods.Length]);
			SetFoxMood(_homeFox, FoxMood.Greet);
			string moment = CharacterLines.Greeting(dueReviews, lightReturn, now.Hour, day);
			SayAtHome(moment == CharacterLines.Story ? NextStory(_homeHost, _ => true) : Line(_homeHost, moment));
		}

		private void BindHostQuiz()
		{
			var open = _view.B("hostQuizOpen");
			open.text = _view.T("hostQuizOpen");
			open.clicked += OpenHostQuiz;
			var close = _view.B("hostQuizClose");
			close.text = _view.T("hostQuizClose");
			close.clicked += () =>
			{
				SetHostQuizOpen(false);
				open.Focus();
			};

			for (int i = 0; i < _hostQuizChoices.Length; i++)
			{
				int choice = i;
				var button = _view.B($"hostQuizChoice{i}");
				_hostQuizChoices[i] = button;
				button.clicked += () => RevealHostQuiz(choice);
			}
		}

		private void OpenHostQuiz()
		{
			string prefix = "hostQuiz" + _homeHost;
			_view.L("hostQuizPrompt").text = _view.T("hostQuizPrompt", _homeHost);
			int truth = 0;
			for (int i = 0; i < _hostQuizChoices.Length; i++)
			{
				string suffix = i == _inventedChoice ? "Invention" : $"Truth{++truth}";
				_hostQuizChoices[i].text = _view.T(prefix + suffix);
				_hostQuizChoices[i].SetEnabled(true);
			}

			_view.Show("hostQuizResult", false);
			SetHostQuizOpen(true);
			_hostQuizChoices[0].Focus();
		}

		private void RevealHostQuiz(int choice)
		{
			string feedback = choice == _inventedChoice ? "hostQuizCorrect" : "hostQuizReveal";
			_view.L("hostQuizResult").text = _view.T(feedback, _hostQuizChoices[_inventedChoice].text,
				_view.T("hostQuiz" + _homeHost + "Explanation"));
			foreach (var button in _hostQuizChoices)
				button.SetEnabled(false);
			_view.Show("hostQuizResult", true);
			_view.B("hostQuizClose").Focus();
		}

		private void SetHostQuizOpen(bool open)
		{
			_view.Show("hostQuiz", open);
			_view.Show("hostQuizOpen", !open);
		}

		internal void ShowTask()
		{
			var exercise = _view.Session.Current;
			if (exercise.id == _cardId)
				return;

			_cardId = exercise.id;
			string speaker = exercise.IsDialogue ? DialogueCast.PartnerIn(exercise.dialogue) : null;
			_rotation.BeginCard(speaker == null ? null : DialogueCast.CharacterOf(DialogueCast.PortraitFor(speaker)));
			Enter(speaker ?? _rotation.Host);
			TellStory(onNewCard: true);
		}

		internal void ShowMission(string role)
		{
			string speaker = DialogueCast.NameInRole(role);
			string character = DialogueCast.CharacterOf(DialogueCast.PortraitFor(speaker));
			_cardId = null;
			_rotation.BeginCard(character);
			Enter(DialogueCast.IsName(speaker) ? speaker : character);
			Say(Line(_rotation.Host, CharacterLines.Mission));
			SetPose(FoxMood.Greet, null);
		}

		internal void ShowGuide()
		{
			_cardId = null;
			_rotation.Next();
			Enter(_rotation.Host);
			TellStory();
		}

		internal void ShowHint()
		{
			Say(Line(_rotation.Host, CharacterLines.Hint));
			SetPose(FoxMood.Think, "thinking");
			_view.EffectsPresenter.Play(SoundEffect.Hint);
		}

		internal void ShowSkipped()
		{
			_cardId = null;
			Say(Line(_rotation.Host, CharacterLines.Skip));
			SetPose(FoxMood.Idle, null);
		}

		internal void React(AnswerOutcome outcome)
		{
			_cardId = null;
			ShowReaction(outcome, _view.Session.Assisted);
			if (outcome == AnswerOutcome.Correct)
				_view.EffectsPresenter.Play(SoundEffect.Correct);
			else if (outcome == AnswerOutcome.Incorrect)
				_view.EffectsPresenter.Play(SoundEffect.Wrong);
		}

		internal void ReactInMission(AnswerOutcome outcome) => ShowReaction(outcome, false);

		internal void Celebrate()
		{
			_cardId = null;
			_reaction++;
			Say(Line(_rotation.Host, CharacterLines.Done));
			SetPose(FoxMood.Happy, "laugh");
			_view.EffectsPresenter.Enter(_view.E("lessonDone"));
			_view.EffectsPresenter.Play(SoundEffect.LessonDone);
		}

		private void ShowReaction(AnswerOutcome outcome, bool assisted)
		{
			_reaction++;
			switch (outcome)
			{
				case AnswerOutcome.Correct:
					Say(Line(_rotation.Host, assisted ? CharacterLines.Helped : CharacterLines.Correct));
					SetPose(FoxMood.Happy, CorrectMoods[_reaction % CorrectMoods.Length]);
					_portrait.AddToClassList(HappyClass);
					break;
				case AnswerOutcome.Incorrect:
					Say(Line(_rotation.Host, CharacterLines.Wrong));
					SetPose(FoxMood.Comfort, IncorrectMoods[_reaction % IncorrectMoods.Length]);
					_portrait.AddToClassList(WorriedClass);
					break;
				case AnswerOutcome.MinorTypo:
					Say(Line(_rotation.Host, CharacterLines.Typo));
					SetPose(FoxMood.Read, "shy");
					break;
				default:
					Say(Line(_rotation.Host, CharacterLines.SelfCheck));
					SetPose(FoxMood.Read, "determined");
					break;
			}
		}

		private void TalkInRail()
		{
			if (!_view.Busy)
				TellStory();
		}

		private void TalkAtHome()
		{
			SayAtHome(NextStory(_homeHost, _ => true));
			SetFoxMood(_homeFox, FoxMood.Happy);
			_reaction++;
			SetHomePose(HomeMoods[_reaction % HomeMoods.Length]);
		}

		private void TellStory(bool onNewCard = false)
		{
			Say(NextStory(_rotation.Host, StoryFilter(), onNewCard));
			_reaction++;
			SetPose(FoxMood.Greet, StoryMoods[_reaction % StoryMoods.Length]);
		}

		private Func<string, bool> StoryFilter()
		{
			if (!_view.LessonOpen || _view.MissionPresenter.MissionPanelOpen || _view.Session.Current == null)
				return CompanionChatter.IsPlain;

			var texts = new List<string>(CompanionChatter.CardTexts(_view.Session.Current));
			return line => !CompanionChatter.SharesWord(line, texts);
		}

		private string NextStory(string host, Func<string, bool> suits, bool onNewCard = false)
		{
			int count = CharacterLines.Count(CharacterLines.Story);
			int standaloneCount = CharacterLines.StandaloneStoryCount;
			int? previous = _view.SettingsSession.ToldStory(host);
			bool chainPending = previous >= standaloneCount - 1 && previous < count - 1;
			if (onNewCard && !chainPending && TopicStory(suits) is string topicLine)
				return topicLine;

			int story = previous is int told && told < count
				? (told + 1) % count
				: _rotation.NextStory(host, standaloneCount);

			for (; story < standaloneCount; story++)
			{
				string line = _view.T(CharacterLines.Key(host, CharacterLines.Story, story));
				if (suits(line))
					return RememberStory(host, story, line);
			}

			if (onNewCard)
			{
				string part = _view.T(CharacterLines.Key(host, CharacterLines.Story, story));
				if (suits(part))
					return RememberStory(host, story, part);
			}

			for (int offset = 0; offset < standaloneCount; offset++)
			{
				int index = (_reaction + offset) % standaloneCount;
				string line = _view.T(CharacterLines.Key(host, CharacterLines.Story, index));
				if (suits(line))
					return line;
			}

			return string.Empty;
		}

		private string TopicStory(Func<string, bool> suits)
		{
			int turn = _topicStoryTurn++;
			if (turn % 2 != 0)
				return null;

			var exercise = _view.Session.Current;
			string theme = _view.Curriculum.PlanningUnits
				.FirstOrDefault(unit => unit.exercises.Any(card => card.id == exercise.id))?.theme;
			if (string.IsNullOrEmpty(theme))
				return null;

			for (int offset = 0; offset < 2; offset++)
			{
				string key = CharacterLines.TopicKey(theme, turn / 2 + offset);
				string line = _view.T(key);
				if (!string.IsNullOrWhiteSpace(line) && line != key && suits(line))
					return line;
			}

			return null;
		}

		private string RememberStory(string host, int story, string line)
		{
			_view.SettingsSession.RecordToldStory(host, story);
			return line;
		}

		private string Line(string host, string moment) => _view.T(CharacterLines.Key(host, moment, _reaction));

		private void Say(string line) => _view.L("companionSay").text = MarkEnglish(line);

		private void SayAtHome(string line)
		{
			_view.L("homeTalkName").text = _homeHost;
			_view.L("homeTalkText").text = MarkEnglish(line);
		}

		private static string MarkEnglish(string line) => EnglishPhrase.Replace(line, "<b>$0</b>");

		private void Enter(string name)
		{
			string host = _rotation.Host;
			_view.L("companionName").text = name;
			if (host == _shownHost && name == _shownName)
				return;

			_shownHost = host;
			_shownName = name;
			bool fox = host == CompanionRotation.Fox;
			_view.Show("companionFox", fox);
			_view.Show("companionPortrait", !fox);
			string shown = DialogueCast.PortraitOf(host);
			foreach (string known in DialogueCast.Portraits)
				_portrait.EnableInClassList(known, known == shown);
			if (!_view.SettingsSession.MotionEnabled)
				return;

			_portrait.AddToClassList(AwayClass);
			_portrait.schedule.Execute(() => _portrait.RemoveFromClassList(AwayClass)).StartingIn(EnterMilliseconds);
		}

		private void SetPose(FoxMood foxMood, string mood)
		{
			SetFoxMood(_fox, foxMood);
			_portrait.RemoveFromClassList(HappyClass);
			_portrait.RemoveFromClassList(WorriedClass);
			foreach (string known in Moods)
				_portrait.EnableInClassList(MoodPrefix + known, known == mood);
		}

		private void SetHomePose(string mood)
		{
			if (_homeClass != null)
				_homeCharacter.RemoveFromClassList(_homeClass);
			_homeClass = HeroPrefix + _homeHost.ToLowerInvariant() + mood;
			_homeCharacter.AddToClassList(_homeClass);
		}

		private void SetFoxMood(FoxPuppet fox, FoxMood mood)
		{
			fox.SetMood(mood);
			if (!_view.SettingsSession.MotionEnabled)
				fox.Hold();
		}

		private void Tick()
		{
			float time = Time.unscaledTime;
			_homeFox.Tick(time);
			_fox.Tick(time);
			_homeCharacter.style.translate = new Translate(0f, Mathf.Sin(time * BreathSpeed) * BreathHeight);
		}
	}
}
