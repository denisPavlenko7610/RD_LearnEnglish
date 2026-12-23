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
		private readonly EverydayView _view;

		internal PartnerPresenter(EverydayView view)
		{
			_view = view;
		}

		internal void Bind() => _view.Root.schedule.Execute(Breathe).Every(BreathMilliseconds);

		internal void ShowDialogue(string dialogue)
		{
			string speaker = DialogueCast.PartnerIn(dialogue);
			_view.Show("dialoguePartner", speaker != null);
			if (speaker != null)
				Enter("dialoguePortrait", "dialoguePartnerName", speaker, DialogueCast.PortraitFor(speaker));
		}

		internal void ShowMission(string role)
		{
			string speaker = DialogueCast.NameInRole(role);
			Enter("missionPortrait", "missionPartnerName", speaker, DialogueCast.PortraitFor(speaker));
		}

		internal void React(string portraitName, AnswerOutcome outcome)
		{
			var portrait = _view.E(portraitName);
			portrait.EnableInClassList(HappyClass, outcome == AnswerOutcome.Correct);
			portrait.EnableInClassList(WorriedClass, outcome == AnswerOutcome.Incorrect);
		}

		private void Enter(string portraitName, string labelName, string speaker, string portraitClass)
		{
			var portrait = _view.E(portraitName);
			foreach (string known in DialogueCast.Portraits)
				portrait.EnableInClassList(known, known == portraitClass);
			portrait.RemoveFromClassList(HappyClass);
			portrait.RemoveFromClassList(WorriedClass);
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
