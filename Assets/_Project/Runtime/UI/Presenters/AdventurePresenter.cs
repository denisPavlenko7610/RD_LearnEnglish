using System;
using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal sealed class AdventurePresenter
	{
		private const int HistoryLines = 2;
		private const int OptionCount = AdventureTask.MaximumOptions;
		private const int TileCount = AdventureTask.MaximumTiles;
		private const int ChoiceCount = 3;
		private const string CoverPrefix = "season-cover-";
		private const string PortraitPrefix = "partner-";
		private const string RadioClass = "adventure-signal";
		private const string LearnerClass = "adventure-own-line";
		private readonly EverydayView _view;
		private readonly List<int> _tiles = new();
		private bool _meaningShown;
		private bool _textShown;
		private bool _hintShown;
		private bool _revealed;
		private string _wrongOption;
		private AdventureSeason _season;

		internal AdventurePresenter(EverydayView view)
		{
			_view = view;
		}

		internal AdventureSession Session { get; set; }
		internal bool InScene => Session?.Episode != null;
		private TextField Answer => _view.Root.Q<TextField>("adventureAnswer");
		private bool Speaks => _view.VocabularyPresenter.WordSpeech?.IsAvailable == true;

		internal void Bind()
		{
			bool available = Session?.Seasons.Length > 0;
			_view.Show("seasonShelf", available);
			if (!available)
				return;

			_view.L("seasonShelfTitle").text = _view.T("adventureLabel");
			SetButton("seasonToTopics", "adventureToTopics", ScrollToTopics);
			for (int i = 0; i < AdventureCatalog.MaximumSeasons; i++)
			{
				int index = i;
				SeasonCard(i).clicked += () => OpenSeason(index);
			}

			RenderSeasons();
			_view.B("adventureBack").clicked += Back;
			_view.L("adventureWarning").text = _view.T("storyProgressReadOnly");
			_view.L("adventureDoneTitle").text = _view.T("adventureDone");
			_view.L("adventureNextTitle").text = _view.T("adventureNextTitle");
			SetButton("adventureMeaningButton", "adventureMeaning", ShowMeaning);
			SetButton("adventureListen", "wordSpeech", Speak);
			SetButton("adventureShowText", "adventureShowText", ShowText);
			SetButton("adventureHint", "adventureHint", ShowHint);
			SetButton("adventureReveal", "adventureReveal", Reveal);
			SetButton("adventureUndo", "assemblyUndo", UndoTile);
			SetButton("adventureRetry", "storyRetry", () => Run(() => Session.RetryPendingSaveAsync()));
			SetButton("adventurePractice", "adventurePractice", OpenPractice);
			SetButton("adventureShelfButton", "adventureShelf", CloseScene);
			_view.B("adventureNext").clicked += PressNext;
			_view.B("adventureNextEpisode").text = _view.T("adventureNextEpisode");
			_view.B("adventureNextEpisode").clicked += () => OpenEpisode(EpisodeIndex + 1);
			for (int i = 0; i < AdventureSeason.EpisodeCount; i++)
			{
				int index = i;
				_view.B("adventureEpisodeOpen" + i).clicked += () => OpenEpisode(index);
			}

			for (int i = 0; i < OptionCount; i++)
			{
				int index = i;
				_view.B("adventureOption" + i).clicked += () => SelectOption(index);
			}

			for (int i = 0; i < TileCount; i++)
			{
				int index = i;
				_view.B("adventureTile" + i).clicked += () => AddTile(index);
			}

			for (int i = 0; i < ChoiceCount; i++)
			{
				int index = i;
				_view.B("adventureChoice" + i).clicked += () => Run(() => Session.ChooseAsync(index));
			}
		}

		internal void Back()
		{
			if (_view.Busy || Session.HasPendingSave)
				return;

			if (InScene)
				CloseScene();
			else
				_view.ShowHome();
		}

		internal void Close()
		{
			if (Session?.Episode == null || Session.HasPendingSave)
				return;

			_view.VocabularyPresenter.WordSpeech?.Stop();
			Session.Close();
			_view.Show("adventureScene", false);
			_view.Show("adventureShelf", true);
		}

		internal bool HandleKey(KeyDownEvent evt)
		{
			if (!InScene || _view.SettingsOpen || _view.Busy)
				return false;

			if (evt.keyCode is KeyCode.Return or KeyCode.KeypadEnter)
			{
				if (evt.target is Button || Session.Finished || _view.E("adventureNext").ClassListContains(EverydayView.Hidden))
					return false;

				PressNext();
				return true;
			}

			int index = evt.keyCode switch
			{
				KeyCode.Alpha1 or KeyCode.Keypad1 => 0,
				KeyCode.Alpha2 or KeyCode.Keypad2 => 1,
				KeyCode.Alpha3 or KeyCode.Keypad3 => 2,
				KeyCode.Alpha4 or KeyCode.Keypad4 => 3,
				_ => -1
			};
			if (index < 0 || Session.Finished)
				return false;

			var node = Session.Node;
			if (index < node.choices.Length && !Session.HasPendingSave)
			{
				Run(() => Session.ChooseAsync(index));
				return true;
			}

			if (!node.HasTask || !node.task.UsesOptions || index >= node.task.options.Length)
				return false;

			SelectOption(index);
			return true;
		}

		private int EpisodeIndex => Array.IndexOf(_season.episodes, Session.Episode);

		private Button SeasonCard(int index) => _view.E("season" + index).Q<Button>();

		internal void RenderSeasons()
		{
			var seasons = Session?.Seasons ?? Array.Empty<AdventureSeason>();
			for (int i = 0; i < AdventureCatalog.MaximumSeasons; i++)
			{
				bool visible = i < seasons.Length;
				_view.Show("season" + i, visible);
				if (visible)
					RenderSeason(SeasonCard(i), seasons[i]);
			}
		}

		private void RenderSeason(Button card, AdventureSeason season)
		{
			int reached = Session.ReachedEpisode(season);
			int completed = Session.CompletedEpisodes(season);
			card.Q<Label>("seasonLevel").text = _view.T("adventureSeasonLevel", season.level);
			card.Q<Label>("seasonTitle").text = season.title;
			card.Q<Label>("seasonQuestion").text = season.question;
			card.Q<Label>("seasonReached").text = reached < 0
				? _view.T("adventureSeasonDone")
				: _view.T("adventureSeasonReached", reached + 1, season.episodes.Length, season.episodes[reached].title);
			card.Q("seasonProgress").style.width = Length.Percent(100f * completed / season.episodes.Length);
			SetVariant(card.Q("seasonCover"), CoverPrefix, CoverPrefix + season.cover);
			SetVariant(card.Q("seasonLead"), PortraitPrefix, DialogueCast.PortraitOf(season.lead));
		}

		private static void SetVariant(VisualElement element, string prefix, string variant)
		{
			foreach (string previous in element.GetClasses().Where(name => name.StartsWith(prefix, StringComparison.Ordinal)).ToArray())
				element.RemoveFromClassList(previous);
			element.AddToClassList(variant);
		}

		private void ScrollToTopics()
		{
			var scroll = _view.Root.Q<ScrollView>(nameof(EverydayUi.homeScreen));
			var topics = _view.E("practiceFinder");
			scroll.scrollOffset = new Vector2(0f, topics.worldBound.yMin - scroll.contentContainer.worldBound.yMin);
			_view.B(_view.IsVisible("topicResults") ? "topicSearchClear" : nameof(EverydayUi.subjectAll)).Focus();
		}

		private void SetButton(string name, string key, Action action)
		{
			_view.B(name).text = _view.T(key);
			_view.B(name).clicked += action;
		}

		private void OpenSeason(int index)
		{
			if (_view.Busy || _view.Session.CheckpointUnavailable)
				return;

			_season = Session.Seasons[index];
			_view.Show(EverydayUi.homeScreen, false);
			_view.Show("adventureScreen", true);
			RenderShelf();
		}

		private void CloseScene()
		{
			if (_view.Busy || Session.HasPendingSave)
				return;

			Close();
			RenderShelf();
		}

		private void RenderShelf()
		{
			_view.Show("adventureScene", false);
			_view.Show("adventureShelf", true);
			_view.L("adventureTitle").text = _season.title;
			_view.L("adventureSeasonQuestion").text = _season.question;
			_view.L("adventureSeasonNote").text = _view.T("adventureNote", _season.level);
			_view.B("adventureBack").text = _view.NavigationPresenter.HomeLabel();
			_view.Show("adventureWarning", Session.WritesBlocked);
			for (int i = 0; i < _season.episodes.Length; i++)
			{
				bool open = Session.IsOpen(_season, i);
				bool completed = Session.IsCompleted(_season, i);
				bool started = Session.IsStarted(_season, i);
				_view.L("adventureEpisodeTitle" + i).text = _view.T("adventureEpisode", i + 1, _season.episodes[i].title);
				_view.L("adventureEpisodeStatus" + i).text = _view.T(started ? "adventureStarted"
					: completed ? "adventureCompleted"
					: open ? "adventureReady" : "adventureLocked");
				var button = _view.B("adventureEpisodeOpen" + i);
				button.text = _view.T(started ? "adventureContinue" : completed ? "adventureReplay" : "adventureOpen");
				button.EnableInClassList(EverydayView.Hidden, !open);
			}
		}

		private void OpenEpisode(int index)
		{
			if (_view.Busy || Session.HasPendingSave)
				return;

			Session.Open(_season, index);
			_view.Show("adventureShelf", false);
			_view.Show("adventureScene", true);
			_view.L("adventureTitle").text = Session.Episode.title;
			_view.B("adventureBack").text = _view.T("adventureShelf");
			EnterNode();
		}

		private void EnterNode()
		{
			_tiles.Clear();
			_meaningShown = false;
			_textShown = false;
			_hintShown = false;
			_revealed = false;
			_wrongOption = null;
			Answer.SetValueWithoutNotify(string.Empty);
			_view.VocabularyPresenter.WordSpeech?.Stop();
			Render();
			_view.Root.Q<ScrollView>("adventureScreen").scrollOffset = Vector2.zero;
			if (Session.Finished)
				return;

			if (IsHidden(Session.Node))
				Speak();
			if (Session.Node.HasTask && Session.Node.task.kind == AdventureTask.Type)
				Answer.Focus();
		}

		private bool IsHidden(AdventureNode node) => node.HasTask && node.task.kind == AdventureTask.Listen &&
			Speaks && !_textShown && !Session.Solved;

		private void Render()
		{
			bool finished = Session.Finished;
			_view.Show("adventurePlay", !finished);
			_view.Show("adventureDone", finished);
			_view.Root.Q<ProgressBar>("adventureProgress").value = Session.Completion * 100f;
			_view.Show("adventureRetry", Session.HasPendingSave);
			if (finished)
			{
				RenderDone();
				return;
			}

			RenderHistory();
			RenderLine();
			RenderTask();
			RenderChoices();
		}

		private void RenderHistory()
		{
			var lines = Session.History();
			int start = Math.Max(0, lines.Count - HistoryLines);
			for (int i = 0; i < HistoryLines; i++)
			{
				bool visible = start + i < lines.Count;
				var label = _view.L("adventureHistory" + i);
				label.EnableInClassList(EverydayView.Hidden, !visible);
				if (!visible)
					continue;

				var (speaker, text) = lines[start + i];
				label.text = "<b>" + SpeakerName(speaker) + "</b>  " + text;
				label.EnableInClassList(LearnerClass, speaker == AdventureNode.Learner);
			}
		}

		private void RenderLine()
		{
			var node = Session.Node;
			bool hidden = IsHidden(node);
			bool english = !string.IsNullOrEmpty(Session.Meaning);
			_view.L("adventureSpeaker").text = SpeakerName(node.speaker);
			_view.L("adventureText").text = hidden ? _view.T("adventureHiddenText") : Session.Text;
			_view.L("adventureMeaningText").text = Session.Meaning;
			_view.Show("adventureMeaningText", english && !hidden && (_meaningShown || Session.Solved));
			_view.Show("adventureMeaningButton", english && !hidden && !_meaningShown && !Session.Solved);
			_view.Show("adventureListen", english && Speaks);
			_view.Show("adventureShowText", hidden);
			bool fox = node.speaker == AdventureNode.Narrator;
			bool signal = node.speaker is AdventureNode.Radio or AdventureNode.Recording;
			_view.Show("adventureFox", fox);
			_view.Show("adventurePortrait", !fox);
			var portrait = _view.E("adventurePortrait");
			portrait.EnableInClassList(RadioClass, signal);
			string shown = fox || signal ? null : DialogueCast.PortraitOf(node.speaker);
			foreach (string known in DialogueCast.Portraits)
				portrait.EnableInClassList(known, known == shown);
		}

		private void RenderTask()
		{
			var task = Session.Node.HasTask ? Session.Node.task : null;
			bool solved = Session.Solved;
			bool waiting = task != null && !solved;
			_view.Show("adventureTask", task != null);
			_view.Show("adventureHint", waiting && !_hintShown);
			_view.Show("adventureReveal", waiting && (_hintShown || Session.Mistaken));
			bool check = waiting && !task.UsesOptions;
			_view.Show("adventureNext", check || Session.CanContinue);
			_view.B("adventureNext").text = _view.T(check ? "adventureCheck"
				: Session.Node.IsEnd ? "adventureFinish" : "adventureContinue");
			_view.B("adventureNext").SetEnabled(!_view.Busy && !Session.HasPendingSave);
			if (task == null)
				return;

			_view.L("adventurePrompt").text = task.prompt;
			_view.L("adventureHintText").text = task.hint;
			_view.Show("adventureHintText", _hintShown && waiting && !Session.Mistaken);
			_view.Show("adventureOptions", task.UsesOptions);
			for (int i = 0; i < OptionCount; i++)
			{
				bool visible = task.UsesOptions && i < task.options.Length;
				var button = _view.B("adventureOption" + i);
				button.EnableInClassList(EverydayView.Hidden, !visible);
				if (!visible)
					continue;

				button.text = task.options[i];
				button.SetEnabled(waiting);
				button.EnableInClassList(EverydayView.ChoiceCorrect, solved && task.options[i] == task.answers[0]);
				button.EnableInClassList(EverydayView.ChoiceWrong, waiting && task.options[i] == _wrongOption);
			}

			bool build = task.kind == AdventureTask.Build;
			_view.Show("adventureAssembly", build);
			if (build)
				RenderTiles(task, waiting);
			_view.Show("adventureAnswer", task.kind == AdventureTask.Type && waiting);
			RenderFeedback(task);
		}

		private void RenderTiles(AdventureTask task, bool waiting)
		{
			_view.L("adventureBuilt").text = waiting ? BuiltAnswer(task) : task.answers[0];
			_view.Show("adventureTiles", waiting);
			_view.Show("adventureUndo", waiting && _tiles.Count > 0);
			for (int i = 0; i < TileCount; i++)
			{
				bool visible = i < task.options.Length;
				var button = _view.B("adventureTile" + i);
				button.EnableInClassList(EverydayView.Hidden, !visible);
				if (!visible)
					continue;

				button.text = task.options[i];
				button.SetEnabled(!_tiles.Contains(i));
			}
		}

		private void RenderFeedback(AdventureTask task)
		{
			bool visible = Session.Solved || Session.Mistaken;
			_view.Show("adventureFeedback", visible);
			_view.E("adventureFeedback").EnableInClassList("incorrect", !Session.Solved);
			_view.L("adventureFeedbackTitle").text = _view.T(!Session.Solved ? "adventureTryAgain"
				: _revealed ? "adventureShown" : "adventureRight");
			_view.L("adventureFeedbackText").text = Session.Solved
				? (task.kind == AdventureTask.Type ? AnswerLine(task) + "\n" : string.Empty) + task.explanation
				: task.hint;
		}

		private static string AnswerLine(AdventureTask task) =>
			"<b>" + (string.IsNullOrEmpty(task.spoken) ? task.answers[0] : task.spoken) + "</b>";

		private void RenderChoices()
		{
			var choices = Session.Node.choices;
			_view.Show("adventureChoices", choices.Length > 0);
			_view.L("adventureChoicePrompt").text = _view.T("adventureChoicePrompt");
			for (int i = 0; i < ChoiceCount; i++)
			{
				bool visible = i < choices.Length;
				var button = _view.B("adventureChoice" + i);
				button.EnableInClassList(EverydayView.Hidden, !visible);
				if (!visible)
					continue;

				button.text = choices[i].text + "\n<size=80%>" + choices[i].meaning + "</size>";
				button.SetEnabled(!_view.Busy && !Session.HasPendingSave);
			}
		}

		private void RenderDone()
		{
			var missed = Session.Missed;
			_view.L("adventureMissedTitle").text = _view.T(missed.Count == 0 ? "adventureNoneMissed" : "adventureMissed");
			_view.L("adventureMissedText").text = string.Join("\n", missed.Select(node => "•  " + MissedLine(node)));
			_view.Show("adventureMissedText", missed.Count > 0);
			_view.L("adventureTeaser").text = Session.Episode.teaser;
			bool last = EpisodeIndex == _season.episodes.Length - 1;
			_view.Show("adventureNextTitle", !last);
			_view.Show("adventureNextEpisode", !last);
		}

		private static string MissedLine(AdventureNode node)
		{
			if (node.task.kind == AdventureTask.Listen || string.IsNullOrEmpty(node.task.spoken))
				return node.task.explanation;

			return "<b>" + node.task.spoken + "</b>  " + node.task.explanation;
		}

		private string SpeakerName(string speaker) => speaker switch
		{
			AdventureNode.Learner => _view.T("adventureYou"),
			AdventureNode.Radio => _view.T("adventureRadio"),
			AdventureNode.Recording => _view.T("adventureRecording"),
			_ => speaker
		};

		private void ShowMeaning()
		{
			_meaningShown = true;
			Session.UseHint();
			Render();
		}

		private void ShowText()
		{
			_textShown = true;
			Session.UseHint();
			Render();
		}

		private void ShowHint()
		{
			_hintShown = true;
			Session.UseHint();
			Render();
		}

		private void Reveal()
		{
			Session.Reveal();
			_revealed = true;
			Render();
		}

		private void Speak()
		{
			try
			{
				if (_view.VocabularyPresenter.WordSpeech?.TrySpeak(Session.Text) == true)
					return;
			}
			catch (Exception error)
			{
				Debug.LogWarning("Adventure line could not be spoken: " + error);
			}

			_textShown = true;
			Render();
		}

		private void SelectOption(int index)
		{
			if (Session.Solved)
				return;

			string option = Session.Node.task.options[index];
			_wrongOption = Session.Submit(option) ? null : option;
			AfterAnswer();
		}

		private void AddTile(int index)
		{
			if (Session.Solved || _tiles.Contains(index))
				return;

			_tiles.Add(index);
			Render();
		}

		private void UndoTile()
		{
			if (_tiles.Count == 0)
				return;

			_tiles.RemoveAt(_tiles.Count - 1);
			Render();
		}

		private string BuiltAnswer(AdventureTask task) => string.Join(" ", _tiles.Select(index => task.options[index]));

		private void PressNext()
		{
			if (Session.CanContinue)
			{
				Run(() => Session.ContinueAsync());
				return;
			}

			var task = Session.Node.HasTask ? Session.Node.task : null;
			if (task == null || task.UsesOptions || Session.Solved)
				return;

			string answer = task.kind == AdventureTask.Build ? BuiltAnswer(task) : Answer.value;
			if (string.IsNullOrWhiteSpace(answer))
				return;

			if (!Session.Submit(answer) && task.kind == AdventureTask.Build)
				_tiles.Clear();
			AfterAnswer();
		}

		private void AfterAnswer()
		{
			_view.EffectsPresenter.Play(Session.Solved ? SoundEffect.Correct : SoundEffect.Wrong);
			Render();
			var feedback = _view.E("adventureActions");
			feedback.schedule.Execute(() => _view.Root.Q<ScrollView>("adventureScreen").ScrollTo(feedback));
		}

		private async void Run(Func<Awaitable> action)
		{
			if (_view.Busy)
				return;

			bool saved = false;
			await _view.RunBusyAsync(
				action,
				null,
				error => Debug.LogWarning("Adventure progress could not be saved: " + error),
				onSuccess: () => saved = true
			);
			if (!_view || !InScene)
				return;

			if (saved)
				EnterNode();
			else
				Render();
		}

		private void OpenPractice()
		{
			if (_view.Busy)
				return;

			int unit = Array.FindIndex(_view.Curriculum.units, candidate => candidate.id == Session.Episode.practiceUnitId);
			_view.ShowHome();
			_view.Track = null;
			_view.Subject = null;
			_view.SelectedUnitIndex = unit;
			_view.StartTopic();
		}
	}
}
