using System;
using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal sealed class ExercisePresenter
	{
		private const string PickedWordClass = "mistake-picked";
		private const string ActiveGapClass = "gap-active";
		private const string PictureResourcePath = "PictureChoiceArt/";
		private const string PictureChoiceClass = "picture-choice";
		private readonly EverydayView _view;
		private PictureChoice _picture;
		private PictureChoice[] _pictureOptions = Array.Empty<PictureChoice>();
		private string _writtenExerciseId;
		private int _pickedWord = -1;
		private readonly List<int> _placedLines = new();
		private int[] _shownLines = Array.Empty<int>();
		private string[] _bankWords = Array.Empty<string>();
		private string[] _gapWords = Array.Empty<string>();
		private int _activeGap = -1;

		internal ExercisePresenter(EverydayView view)
		{
			_view = view;
		}

		internal void RenderExercise()
		{
			_view.MissionPresenter.HideMissionPanel();
			_view.BeginPractice();
			var exercise = _view.Session.Current;
			_view.PersonalVocabularyPresenter.CaptureNewSessionVocabulary();
			_view.B(EverydayUi.homeButton).text = !_view.VocabularyPresenter.ReturnToVocabulary &&
				!_view.PersonalVocabularyPresenter.ReturnToPersonalVocabulary &&
				!_view.IsCourseLesson &&
				_view.Session.Source == SessionPlanner.ManualPracticeSource
					? _view.T("skipTopicButton")
					: _view.NavigationPresenter.LessonReturnLabel();
			bool hasSource = exercise.HasTranscript && !_view.Session.UsesGaps;
			_view.Show(EverydayUi.sourcePractice, hasSource);
			_view.L(EverydayUi.sourceTranscript).text = exercise.transcript;
			_view.L(EverydayUi.assistedStatus).text = string.Empty;
			_view.Show(EverydayUi.sourceTranscript, hasSource);
			var unit = _view.Curriculum.UnitFor(exercise.id);
			_view.L(EverydayUi.lessonLevel).text = unit.level == "C1" ? _view.T("levelPreview")
				: _view.PracticePresenter.LevelLabel(unit.level);
			_view.L(EverydayUi.lessonTopic).text = unit.title;
			_view.LessonDone = false;
			_view.Show(EverydayUi.lessonDone, false);
			_view.Show("lessonNote", false);
			_view.Show(EverydayUi.lessonStep, _view.Session.IsPlanSession || exercise.lesson > 0);
			if (_view.Session.IsPlanSession)
				_view.L(EverydayUi.lessonStep).text = _view.T("sessionStep", _view.Session.PlanStepNumber,
					_view.Session.PlanStepCount);
			else if (exercise.lesson > 0)
				_view.L(EverydayUi.lessonStep).text = _view.T(
					"lessonStep",
					exercise.lesson,
					unit.LessonCount,
					unit.PositionInLesson(exercise),
					unit.LessonSize(exercise.lesson)
				);
			var progress = _view.Root.Q<ProgressBar>("lessonProgress");
			progress.highValue = _view.Session.PlanStepCount;
			progress.value = _view.Session.PlanStepNumber;
			_view.Show("lessonProgress", _view.Session.IsPlanSession);
			_view.ProgressPresenter.RenderLessonTopicProgress(unit);
			_view.L(EverydayUi.lessonEvidence).text = _view.T(EvidenceKeyForExercise(exercise.id));
			_view.L(EverydayUi.prompt).text = _view.Session.UsesMistake ? _view.T("mistakePrompt") :
				_view.Session.UsesOrder ? _view.T("orderPrompt") :
				_view.Session.UsesGaps ? _view.T("gapsPrompt") :
				_view.Session.AlternateContext != null ? _view.T("contextReviewPrompt") :
				_view.Session.UsesBlocks ? BlocksPrompt(exercise) :
				exercise.HasTokens && !_view.Session.UsesAssembly ? _view.T("assemblyRecall") :
				exercise.options.Length > 0 && !_view.Session.UsesChoices && !string.IsNullOrEmpty(exercise.vocabularyTerm)
					? _view.T("recallWordPrompt", exercise.answers[0].Substring(0, 1)) :
				(exercise.options.Length > 0 && !_view.Session.UsesChoices) || (exercise.HasPairs &&
				!_view.Session.UsesPairs)
					? _view.T("recallPrompt") : exercise.prompt;
			string context = _view.Session.AlternateContext?.context ?? exercise.context;
			if (_view.Session.UsesMistake)
				context = SentenceMistake.Instruction(exercise, context);
			LessonText.Set(_view.L(EverydayUi.context), palette => LessonTextMarkup.Mixed(context, palette));
			var listed = _view.Session.UsesChoices && _view.Session.AlternateContext == null
				? _view.PictureChoices?.Find(exercise.id)
				: null;
			_picture = exercise.id == _writtenExerciseId ? null : listed;
			if (_picture != null)
				_view.L(EverydayUi.prompt).text = _picture.AskPicture
					? _view.T("pictureChoosePicture", _picture.Term)
					: _view.T("pictureChooseWord");
			_view.Show(EverydayUi.context, _picture == null && !_view.Session.UsesPairs && !_view.Session.UsesOrder &&
				!_view.Session.UsesGaps && !string.IsNullOrEmpty(context));
			_view.Show(EverydayUi.pictureTextButton, listed != null);
			if (listed != null)
				_view.B(EverydayUi.pictureTextButton).text =
					_view.T(_picture == null ? "pictureShowPicture" : "pictureShowText");
			var shown = _view.Root.Q<Image>(nameof(EverydayUi.exercisePicture));
			_view.Show(EverydayUi.exercisePicture, _picture is { AskPicture: false });
			shown.vectorImage = _picture is { AskPicture: false } ? LoadPicture(_picture) : null;
			_view.Show(EverydayUi.addExerciseToPersonalVocabulary,
				!string.IsNullOrWhiteSpace(exercise.vocabularyTerm) &&
				_view.PersonalVocabularyPresenter.PersonalVocabularySession.CanWrite &&
				!_view.Session.HasPersonalVocabularySteps);
			_view.L(EverydayUi.dialogueText).text = exercise.dialogue ?? string.Empty;
			_view.Show(EverydayUi.dialogueText, exercise.IsDialogue && !_view.Session.UsesOrder);
			_view.Show(EverydayUi.reference, false);
			_view.Show(EverydayUi.feedback, false);
			_view.Show(EverydayUi.selfReportButton, false);
			_view.Show(EverydayUi.selfReportStatus, false);
			_view.Show(EverydayUi.retryButton, false);
			_view.Show(EverydayUi.advanceButton, false);
			_view.Show(EverydayUi.choices, _view.Session.UsesChoices);
			_view.Show(EverydayUi.answerInput, !_view.Session.UsesChoices && !_view.Session.UsesTiles &&
				!_view.Session.UsesPairs && !_view.Session.UsesMistake && !_view.Session.UsesOrder &&
				!_view.Session.UsesGaps);
			_view.Show(EverydayUi.assembly, _view.Session.UsesTiles);
			_view.Show("switchInput", _view.Session.CanSwitchInput);
			_view.B("switchInput").text = _view.T(_view.Session.UsesBlocks ? "switchToTyping" : "switchToBlocks");
			_view.Show(EverydayUi.pairs, _view.Session.UsesPairs);
			_view.Show(EverydayUi.checkButton, !_view.Session.UsesChoices && !_view.Session.UsesPairs);
			_view.E(EverydayUi.answerControls).SetEnabled(true);
			_view.B(EverydayUi.skipButton).SetEnabled(true);
			_view.Input.SetValueWithoutNotify(string.Empty);
			ConfigureAssembly(exercise);
			_view.PairsPresenter.ConfigurePairs(exercise);
			ConfigureMistake();
			ConfigureOrder();
			ConfigureGaps();
			UpdateHintButton();
			_view.L(EverydayUi.saveStatus).text = string.Empty;
			_pictureOptions = _picture is { AskPicture: true }
				? _view.PictureChoices.Distractors(_picture, count => UnityEngine.Random.Range(0, count))
					.Append(_picture)
					.OrderBy(_ => UnityEngine.Random.value)
					.ToArray()
				: Array.Empty<PictureChoice>();
			_view.Options = _pictureOptions.Length > 0
				? _pictureOptions.Select(choice => choice.Term).ToArray()
				: exercise.options.OrderBy(_ => UnityEngine.Random.value).ToArray();
			foreach (EverydayUi id in new[] { EverydayUi.option0, EverydayUi.option1, EverydayUi.option2,
				EverydayUi.option3 })
			{
				int index = (int)id - (int)EverydayUi.option0;
				_view.Show(id, index < _view.Options.Length);
				_view.B(id).EnableInClassList(EverydayView.ChoiceCorrect, false);
				_view.B(id).EnableInClassList(EverydayView.ChoiceWrong, false);
				var cue = _view.B(id).Q<Label>(className: EverydayView.FeedbackCueClass);
				cue.text = string.Empty;
				cue.EnableInClassList(EverydayView.Hidden, true);
				bool pictured = index < _pictureOptions.Length;
				_view.B(id).EnableInClassList(PictureChoiceClass, pictured);
				var image = _view.B(id).Q<Image>();
				image.EnableInClassList(EverydayView.Hidden, !pictured);
				image.vectorImage = pictured ? LoadPicture(_pictureOptions[index]) : null;
				if (index < _view.Options.Length)
					_view.B(id).text = pictured ? string.Empty : _view.Options[index];
			}
			_view.Root.Q<ScrollView>(EverydayUi.lessonScreen.ToString()).scrollOffset = Vector2.zero;
		}

		internal void TogglePictureText()
		{
			if (_view.Busy || _view.Session.Answered)
				return;

			_writtenExerciseId = _picture == null ? null : _view.Session.Current.id;
			RenderExercise();
			_view.FocusCurrentResponse();
		}

		private static VectorImage LoadPicture(PictureChoice choice) =>
			UnityEngine.Resources.Load<VectorImage>(PictureResourcePath + choice.Picture);

		private void RevealPictureText()
		{
			_view.Show(EverydayUi.pictureTextButton, false);
			if (_picture == null)
				return;

			_view.Show(EverydayUi.context, !string.IsNullOrEmpty(_view.Session.Current.context));
			var buttons = new[] { EverydayUi.option0, EverydayUi.option1, EverydayUi.option2, EverydayUi.option3 };
			for (int i = 0; i < _pictureOptions.Length; i++)
				_view.B(buttons[i]).text = _pictureOptions[i].Term;
		}

		private void ConfigureMistake()
		{
			var mistake = _view.Session.Mistake;
			_pickedWord = -1;
			_view.Show("mistake", mistake != null);
			for (int i = 0; i < _view.MistakeButtons.Length; i++)
			{
				var button = _view.MistakeButtons[i];
				bool visible = mistake != null && i < mistake.Words.Length;
				button.EnableInClassList(EverydayView.Hidden, !visible);
				button.RemoveFromClassList(PickedWordClass);
				if (visible)
					button.text = mistake.Words[i];
			}
			if (mistake != null)
			{
				_view.L("mistakeFix").text = _view.T("mistakePick");
				_view.B(EverydayUi.checkButton).SetEnabled(false);
			}
		}

		internal void PickMistake(int index)
		{
			var mistake = _view.Session.Mistake;
			if (mistake == null || _view.Session.Answered || index >= mistake.Words.Length)
				return;

			_pickedWord = index;
			for (int i = 0; i < _view.MistakeButtons.Length; i++)
				_view.MistakeButtons[i].EnableInClassList(PickedWordClass, i == index);
			_view.L("mistakeFix").text = _view.T("mistakeFix", PlainText(mistake.BareWord(index)));
			_view.Show(EverydayUi.answerInput, true);
			_view.B(EverydayUi.checkButton).SetEnabled(true);
			_view.FocusAndReveal(_view.Input);
		}

		private void CheckMistake()
		{
			if (_view.Busy || _view.Session.Answered)
				return;

			var mistake = _view.Session.Mistake;
			string fix = _view.Input.value;
			if (!_view.Session.SubmitMistake(_pickedWord, fix, _view.Clock.UtcNow))
			{
				_view.L(EverydayUi.saveStatus).text = _view.T("emptyAnswer");
				return;
			}
			ShowAnswerFeedback(mistake.Replace(_pickedWord, fix));
		}

		private void ConfigureOrder()
		{
			var order = _view.Session.Order;
			_placedLines.Clear();
			_view.Show("order", order != null);
			if (order == null)
			{
				_shownLines = Array.Empty<int>();
				return;
			}

			_shownLines = Enumerable.Range(0, order.Lines.Length).OrderBy(_ => UnityEngine.Random.value).ToArray();
			if (order.IsCorrect(_shownLines))
				Array.Reverse(_shownLines);
			RenderOrder();
		}

		internal void PlaceLine(int index)
		{
			if (_view.Session.Order == null || _view.Session.Answered || index >= _shownLines.Length ||
				_placedLines.Contains(_shownLines[index]))
				return;

			_placedLines.Add(_shownLines[index]);
			RenderOrder();
			var next = _view.OrderButtons.FirstOrDefault(button => !button.ClassListContains(EverydayView.Hidden));
			_view.FocusAndReveal(next ?? _view.B(EverydayUi.checkButton));
		}

		internal void ReturnLine(int position)
		{
			if (_view.Session.Order == null || _view.Session.Answered || position >= _placedLines.Count)
				return;

			int line = _placedLines[position];
			_placedLines.RemoveAt(position);
			RenderOrder();
			_view.FocusAndReveal(_view.OrderButtons[Array.IndexOf(_shownLines, line)]);
		}

		private void RenderOrder()
		{
			var order = _view.Session.Order;
			_view.Show("orderEmpty", _placedLines.Count == 0);
			for (int i = 0; i < ConversationOrder.MaxLines; i++)
			{
				bool placed = i < _placedLines.Count;
				var target = _view.PlacedOrderButtons[i];
				target.EnableInClassList(EverydayView.Hidden, !placed);
				if (placed)
					target.text = _view.T("orderLine", i + 1, PlainText(order.Lines[_placedLines[i]]));

				bool waiting = i < _shownLines.Length && !_placedLines.Contains(_shownLines[i]);
				var source = _view.OrderButtons[i];
				source.EnableInClassList(EverydayView.Hidden, !waiting);
				if (waiting)
					source.text = PlainText(order.Lines[_shownLines[i]]);
			}
			_view.B(EverydayUi.checkButton).SetEnabled(_placedLines.Count == order.Lines.Length);
		}

		private void CheckOrder()
		{
			if (_view.Busy || _view.Session.Answered)
				return;

			string given = string.Join(" ", _placedLines);
			if (_view.Session.SubmitOrder(_placedLines, _view.Clock.UtcNow))
				ShowAnswerFeedback(given);
		}

		private void ConfigureGaps()
		{
			var text = _view.Session.Gaps;
			_view.Show("gaps", text != null);
			_bankWords = text == null
				? Array.Empty<string>()
				: text.Bank.OrderBy(_ => UnityEngine.Random.value).ToArray();
			_gapWords = new string[text?.Words.Length ?? 0];
			_activeGap = text == null ? -1 : 0;
			if (text == null)
				return;

			if (_bankWords.SequenceEqual(text.Bank))
				Array.Reverse(_bankWords);
			RenderGaps();
		}

		internal void PlaceGapWord(int index)
		{
			if (!_view.Session.UsesGaps || _view.Session.Answered || _activeGap < 0 || index >= _bankWords.Length ||
				_gapWords.Contains(_bankWords[index]))
				return;

			_gapWords[_activeGap] = _bankWords[index];
			_activeGap = Enumerable.Range(1, _gapWords.Length)
				.Select(offset => (_activeGap + offset) % _gapWords.Length)
				.Where(gap => _gapWords[gap] == null)
				.DefaultIfEmpty(-1)
				.First();
			RenderGaps();
			_view.FocusAndReveal(_activeGap < 0 ? _view.B(EverydayUi.checkButton) : FirstFreeGapWord());
		}

		internal void SelectGap(int index)
		{
			if (!_view.Session.UsesGaps || _view.Session.Answered || index >= _gapWords.Length)
				return;

			_gapWords[index] = null;
			_activeGap = index;
			RenderGaps();
			_view.FocusAndReveal(FirstFreeGapWord());
		}

		private Button FirstFreeGapWord() => _view.GapWordButtons.First(button => button.enabledSelf);

		private void RenderGaps()
		{
			var text = _view.Session.Gaps;
			string[] placed = _gapWords.ToArray();
			int active = _activeGap;
			LessonText.Set(_view.L("gapText"), palette => LessonTextMarkup.Gaps(text, placed, active, palette));
			for (int i = 0; i < _view.GapSlotButtons.Length; i++)
			{
				var slot = _view.GapSlotButtons[i];
				bool used = i < placed.Length;
				slot.EnableInClassList(EverydayView.Hidden, !used);
				slot.EnableInClassList(ActiveGapClass, i == active);
				if (used)
					slot.text = _view.T("gapsSlot", i + 1, placed[i] ?? "…");
			}
			for (int i = 0; i < _view.GapWordButtons.Length; i++)
			{
				var word = _view.GapWordButtons[i];
				bool used = i < _bankWords.Length;
				word.EnableInClassList(EverydayView.Hidden, !used);
				word.SetEnabled(used && active >= 0 && !placed.Contains(_bankWords[i]));
				if (used)
					word.text = _bankWords[i];
			}
			_view.B(EverydayUi.checkButton).SetEnabled(active < 0);
		}

		private void CheckGaps()
		{
			if (_view.Busy || _view.Session.Answered)
				return;

			if (_view.Session.SubmitGaps(_gapWords, _view.Clock.UtcNow))
				ShowAnswerFeedback(string.Join(" ", _gapWords));
		}

		private string GivenGapWords()
		{
			string[] expected = _view.Session.Gaps.Words;
			return string.Join(" · ", _gapWords.Select((word, i) =>
				_view.T("gapsSlot", i + 1, word == expected[i] ? word : "<b><u>" + word + "</u></b>")));
		}

		private string ExpectedText()
		{
			if (_view.Session.UsesGaps)
				return _view.T("gapsExpected", LessonTextMarkup.FilledGaps(_view.Session.Gaps));

			var exercise = _view.Session.Current;
			var order = ConversationOrder.For(exercise);
			return _view.Session.UsesOrder
				? _view.T("orderExpected", PlainText(string.Join("\n", order.Lines)))
				: _view.T("expected", exercise.answers[0]);
		}

		private string BlocksPrompt(Exercise exercise)
		{
			if (exercise.context.Contains("___"))
				return _view.T("blocksGapPrompt");

			return exercise.options.Length > 0 || exercise.HasPairs ? _view.T("blocksPrompt") : exercise.prompt;
		}

		internal void SwitchInput()
		{
			if (_view.Busy || !_view.Session.SwitchInput())
				return;

			RenderExercise();
			_view.L(EverydayUi.assistedStatus).text = _view.Session.Assisted ? _view.T("assisted") : string.Empty;
			_view.FocusCurrentResponse();
		}

		private string EvidenceKeyForExercise(string exerciseId)
		{
			if (_view.Session.IsMappedExercise(exerciseId))
			{
				var progress = _view.Session.SkillProgressForExercise(exerciseId);
				if (progress?.history.Any(evidence => evidence.result != AttemptOutcome.SelfReported) != true)
					return "evidenceNew";

				if (progress.lastOutcome == AttemptOutcome.Incorrect)
					return "evidenceMistake";
				if (!string.IsNullOrEmpty(progress.lastDelayedRecallUtc))
					return "evidenceRetained";
				return progress.independentCount > 0 ? "evidenceRecall" : "evidenceSeen";
			}

			var evidence = _view.Session.Profile.items.SingleOrDefault(item => item.id == exerciseId);
			return evidence == null ? "evidenceNew" :
				evidence.failed ? "evidenceMistake" :
				evidence.delayedRecalls > 0 ? "evidenceRetained" :
				evidence.recalls > 0 ? "evidenceRecall" : "evidenceSeen";
		}

		internal void ShowReference(bool rule)
		{
			_view.Session.UseHint();
			_view.L(EverydayUi.referenceTitle).text = _view.T(rule ? "ruleTitle" : "hintTitle");
			if (rule)
				RuleCard.Show(_view.E(EverydayUi.referenceRule),
					_view.Curriculum.UnitFor(_view.Session.Current.id), key => _view.T(key));
			else
				_view.L(EverydayUi.referenceText).text =
					_view.Session.AlternateContext?.hint ?? _view.Session.Current.hint;
			ShowReferenceRule(rule);
			_view.L(EverydayUi.assistedStatus).text = _view.Session.Assisted ? _view.T("assisted") : string.Empty;
			_view.Show(EverydayUi.reference, true);
		}

		private void ShowReferenceRule(bool rule)
		{
			_view.Show(EverydayUi.referenceRule, rule);
			_view.Show(EverydayUi.referenceText, !rule);
		}

		internal void ShowNextHint()
		{
			if (_view.Session.UsesOrder)
			{
				ShowSingleHint(_view.T("orderHint", PlainText(_view.Session.Order.Lines[0])));
				return;
			}

			if (_view.Session.UsesGaps)
			{
				int gap = Math.Max(_activeGap, 0);
				ShowSingleHint(_view.T("gapsHint", gap + 1, _view.Session.Gaps.Words[gap]));
				return;
			}

			int rung = _view.Session.RevealNextHint();
			if (rung == 0)
				return;

			var exercise = _view.Session.Current;
			string titleKey = rung switch
			{
				1 => "hintTitleMeaning",
				2 => "hintTitleFirstWord",
				3 => "hintTitleWordBank",
				_ => "hintTitleModel"
			};
			string text = rung switch
			{
				1 => MeaningHint(exercise),
				2 => _view.T("hintFirstWord", FirstAnswerWord(exercise)),
				3 => _view.T("hintWordBank", HintWordBank(exercise)),
				_ => _view.T("hintModel", exercise.answers[0])
			};
			_view.L(EverydayUi.referenceTitle).text = _view.T(titleKey);
			_view.L(EverydayUi.referenceText).text = text;
			ShowReferenceRule(false);
			_view.L(EverydayUi.assistedStatus).text = _view.T("assisted");
			_view.Show(EverydayUi.reference, true);
			_view.CompanionPresenter.ShowHint();
			UpdateHintButton();
		}

		private void ShowSingleHint(string text)
		{
			_view.Session.UseHint();
			_view.L(EverydayUi.referenceTitle).text = _view.T("hintTitle");
			_view.L(EverydayUi.referenceText).text = text;
			ShowReferenceRule(false);
			_view.L(EverydayUi.assistedStatus).text = _view.T("assisted");
			_view.Show(EverydayUi.reference, true);
			_view.CompanionPresenter.ShowHint();
		}

		private string MeaningHint(Exercise exercise)
		{
			string hint = _view.Session.AlternateContext?.hint;
			if (string.IsNullOrWhiteSpace(hint))
				hint = exercise.hint;
			if (string.IsNullOrWhiteSpace(hint))
				hint = exercise.explanation;
			return hint ?? string.Empty;
		}

		private string FirstAnswerWord(Exercise exercise) =>
			exercise.answers[0].Split((char[])null, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ??
			exercise.answers[0];

		private string HintWordBank(Exercise exercise)
		{
			var words = exercise.HasTokens
				? exercise.tokens.Concat(exercise.distractors ?? Array.Empty<string>())
				: exercise.options != null && exercise.options.Length > 0
					? exercise.options
					: exercise.answers[0].Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
			return string.Join(
				" · ",
				words.Where(word => !string.IsNullOrWhiteSpace(word))
					.Distinct(StringComparer.OrdinalIgnoreCase)
					.OrderBy(word => word, StringComparer.OrdinalIgnoreCase)
			);
		}

		private void UpdateHintButton()
		{
			string key = _view.Session.HintRung switch
			{
				0 => "hintButtonMeaning",
				1 => "hintButtonFirstWord",
				2 => "hintButtonWordBank",
				_ => "hintButtonModel"
			};
			_view.B(EverydayUi.hintButton).text = _view.T(
				_view.Session.UsesOrder || _view.Session.UsesGaps ? "hintTitle" : key);
		}


		private void ConfigureAssembly(Exercise exercise)
		{
			_view.PickedTokens.Clear();
			_view.B(EverydayUi.checkButton).SetEnabled(!_view.Session.UsesTiles);
			if (!_view.Session.UsesTiles)
				return;

			string[] blocks = _view.Session.UsesBlocks
				? _view.Session.Blocks.All
				: exercise.tokens.Concat(exercise.distractors ?? Array.Empty<string>()).ToArray();
			_view.Tokens = blocks.OrderBy(_ => UnityEngine.Random.value).ToArray();
			if (_view.Tokens.SequenceEqual(blocks))
				Array.Reverse(_view.Tokens);
			for (int i = 0; i < _view.TokenButtons.Length; i++)
			{
				var button = _view.TokenButtons[i];
				button.EnableInClassList(EverydayView.Hidden, i >= _view.Tokens.Length);
				button.SetEnabled(true);
				if (i < _view.Tokens.Length)
					button.text = _view.Tokens[i];
			}
			RenderAssembly();
		}

		private string AssembledAnswer => string.Join(" ", _view.PickedTokens.Select(i => _view.Tokens[i]));

		private int PickLimit => _view.Session.UsesBlocks ? _view.Tokens.Length : _view.Session.Current.tokens.Length;

		private bool ReadyToCheck => _view.Session.UsesBlocks
			? _view.PickedTokens.Count > 0
			: _view.PickedTokens.Count == PickLimit;

		internal void PickToken(int index) => InsertToken(index, _view.PickedTokens.Count);

		internal void DropToken(int index, Vector2 position)
		{
			if (AnswerRow.Contains(position))
				InsertToken(index, InsertionIndex(position, -1));
		}

		internal void RemovePicked(int index)
		{
			if (_view.Session.Answered || index >= _view.PickedTokens.Count)
				return;

			_view.PickedTokens.RemoveAt(index);
			RenderAssembly();
		}

		internal void DropPicked(int index, Vector2 position)
		{
			if (_view.Session.Answered || index >= _view.PickedTokens.Count)
				return;
			if (!AnswerRow.Contains(position))
			{
				RemovePicked(index);
				return;
			}

			int target = InsertionIndex(position, index);
			int token = _view.PickedTokens[index];
			_view.PickedTokens.RemoveAt(index);
			_view.PickedTokens.Insert(target, token);
			RenderAssembly();
		}

		private void InsertToken(int index, int position)
		{
			if (_view.Session.Answered || _view.PickedTokens.Contains(index) || _view.PickedTokens.Count >= PickLimit)
				return;

			_view.PickedTokens.Insert(position, index);
			RenderAssembly();
		}

		private Rect AnswerRow => _view.E(EverydayUi.assemblyAnswer).worldBound;

		private int InsertionIndex(Vector2 position, int moved) => _view.PickedButtons
			.Take(_view.PickedTokens.Count)
			.Where((button, index) => index != moved &&
				(button.worldBound.yMax < position.y ||
					(button.worldBound.yMin <= position.y && button.worldBound.center.x < position.x)))
			.Count();

		internal void UndoToken()
		{
			if (_view.PickedTokens.Count == 0 || _view.Session.Answered)
				return;

			_view.PickedTokens.RemoveAt(_view.PickedTokens.Count - 1);
			RenderAssembly();
		}

		private void RenderAssembly()
		{
			bool full = _view.PickedTokens.Count == PickLimit;
			_view.Show("assemblyEmpty", _view.PickedTokens.Count == 0);
			for (int i = 0; i < _view.PickedButtons.Length; i++)
			{
				bool visible = i < _view.PickedTokens.Count;
				_view.PickedButtons[i].EnableInClassList(EverydayView.Hidden, !visible);
				if (visible)
					_view.PickedButtons[i].text = _view.Tokens[_view.PickedTokens[i]];
			}
			_view.B(EverydayUi.assemblyUndo).SetEnabled(_view.PickedTokens.Count > 0);
			_view.B(EverydayUi.checkButton).SetEnabled(ReadyToCheck);
			for (int i = 0; i < _view.Tokens.Length; i++)
				_view.TokenButtons[i].SetEnabled(!full && !_view.PickedTokens.Contains(i));
		}

		internal void Check()
		{
			if (_view.Session.UsesOrder)
			{
				CheckOrder();
				return;
			}

			if (_view.Session.UsesGaps)
			{
				CheckGaps();
				return;
			}

			if (_view.Session.UsesMistake)
			{
				CheckMistake();
				return;
			}

			if (_view.Session.UsesTiles && !ReadyToCheck)
				return;

			Submit(_view.Session.UsesTiles ? AssembledAnswer : _view.Input.value);
		}

		internal void SaveSelfReport()
		{
			if (_view.Busy || !_view.Session.ReportSelfCheck(_view.Clock.UtcNow))
				return;

			_view.Show(EverydayUi.selfReportButton, false);
			_view.Save();
		}

		internal void Submit(string answer)
		{
			if (_view.Busy || _view.Session.Answered)
				return;

			if (!_view.Session.Submit(answer, _view.Clock.UtcNow))
			{
				_view.L(EverydayUi.saveStatus).text = _view.T("emptyAnswer");
				return;
			}
			ShowAnswerFeedback(answer);
		}

		internal void ShowAnswerFeedback(string picked)
		{
			MarkChoices(picked);
			RevealPictureText();
			_view.E(EverydayUi.answerControls).SetEnabled(false);
			_view.B(EverydayUi.skipButton).SetEnabled(false);
			_view.B(EverydayUi.homeButton).text = _view.NavigationPresenter.LessonReturnLabel();
			_view.Show(EverydayUi.reference, false);
			_view.Show(EverydayUi.feedback, true);
			AnswerOutcome outcome = _view.Session.Evaluation.Outcome;
			_view.E(EverydayUi.feedback).EnableInClassList("incorrect", outcome == AnswerOutcome.Incorrect);
			string feedbackKey = outcome switch
			{
				AnswerOutcome.Correct => "correct",
				AnswerOutcome.MinorTypo => "minorTypo",
				AnswerOutcome.NeedsSelfCheck => "needsSelfCheck",
				_ => "incorrect"
			};
			_view.L(EverydayUi.feedbackTitle).text = _view.T(feedbackKey);
			_view.L(EverydayUi.expectedAnswer).text = outcome == AnswerOutcome.NeedsSelfCheck
				? _view.T("selfCheckExamples", string.Join("\n", _view.Session.Current.answers))
				: ExpectedText();
			ShowGivenAnswer(picked, outcome);
			_view.CompanionPresenter.React(outcome);
			_view.Show(EverydayUi.expectedAnswer, !_view.Session.UsesPairs);
			ShowExplanation();
			_view.Show(EverydayUi.selfReportButton, _view.Session.CanSelfReport);
			_view.Show(EverydayUi.selfReportStatus, _view.Session.SelfReportSaved);
			if (_view.Session.SelfReportSaved)
				_view.L(EverydayUi.selfReportStatus).text = _view.T("selfReportSaved");
			_view.Save();
		}

		private void ShowExplanation()
		{
			_view.Show(EverydayUi.explanation, !_view.Session.UsesOrder && !_view.Session.UsesGaps);
			string explanation = _view.Session.AlternateContext?.explanation ?? _view.Session.Current.explanation;
			LessonText.Set(_view.L(EverydayUi.explanation),
				palette => LessonTextMarkup.Mixed(explanation, palette));
		}

		private void ShowGivenAnswer(string given, AnswerOutcome outcome)
		{
			bool visible = outcome != AnswerOutcome.Correct && !string.IsNullOrWhiteSpace(given) &&
				!_view.Session.UsesChoices && !_view.Session.UsesPairs && !_view.Session.UsesOrder;
			_view.Show(EverydayUi.givenAnswer, visible);
			if (!visible)
				return;

			if (outcome == AnswerOutcome.NeedsSelfCheck)
			{
				_view.L(EverydayUi.givenAnswer).text = _view.T("givenAnswer", PlainText(given.Trim()));
				return;
			}

			if (_view.Session.UsesGaps)
			{
				_view.L(EverydayUi.givenAnswer).text = _view.T("givenAnswer", GivenGapWords());
				return;
			}

			var difference = AnswerDifference.Compare(given, _view.Session.Current.answers);
			_view.L(EverydayUi.givenAnswer).text = _view.T("givenAnswer", MarkedText(difference.Given));
			_view.L(EverydayUi.expectedAnswer).text = _view.T("expected", MarkedText(difference.Expected));
		}

		private static string MarkedText(IEnumerable<AnswerWord> words) => string.Join(" ", words.Select(word =>
			word.Differs ? "<b><u>" + PlainText(word.Text) + "</u></b>" : PlainText(word.Text)));

		private static string PlainText(string value) => value.Replace('<', '\u2039').Replace('>', '\u203A');

		internal void SkipCurrent()
		{
			if (_view.Busy || !_view.Session.Skip())
				return;

			_view.E(EverydayUi.answerControls).SetEnabled(false);
			_view.B(EverydayUi.skipButton).SetEnabled(false);
			_view.B(EverydayUi.homeButton).text = _view.NavigationPresenter.LessonReturnLabel();
			_view.Show(EverydayUi.reference, false);
			_view.Show(EverydayUi.feedback, true);
			RevealPictureText();
			_view.Show(EverydayUi.selfReportButton, false);
			_view.Show(EverydayUi.selfReportStatus, false);
			_view.E(EverydayUi.feedback).EnableInClassList("incorrect", false);
			_view.Show(EverydayUi.givenAnswer, false);
			_view.L(EverydayUi.feedbackTitle).text = _view.T("skipped");
			_view.CompanionPresenter.ShowSkipped();
			_view.L(EverydayUi.expectedAnswer).text = ExpectedText();
			_view.Show(EverydayUi.expectedAnswer, !_view.Session.UsesPairs);
			ShowExplanation();
			_view.Show(EverydayUi.retryButton, false);
			_view.Show(EverydayUi.advanceButton, !_view.Session.IsPlanSession);
			if (_view.Session.IsPlanSession)
				_view.Save();
			else
			{
				_view.L(EverydayUi.saveStatus).text = _view.T("skipNoProgress");
				_view.FocusAndReveal(_view.B(EverydayUi.advanceButton));
			}
		}

		private void MarkChoices(string picked)
		{
			if (!_view.Session.UsesChoices)
				return;

			foreach (EverydayUi id in new[] { EverydayUi.option0, EverydayUi.option1, EverydayUi.option2,
				EverydayUi.option3 })
			{
				int index = (int)id - (int)EverydayUi.option0;
				if (index >= _view.Options.Length)
					continue;

				bool correct = AnswerMatcher.Matches(_view.Options[index], _view.Session.Current.answers);
				bool selectedIncorrect = !correct && _view.Options[index] == picked;
				var choice = _view.B(id);
				choice.EnableInClassList(EverydayView.ChoiceCorrect, correct);
				choice.EnableInClassList(EverydayView.ChoiceWrong, selectedIncorrect);
				if (selectedIncorrect)
					_view.EffectsPresenter.Shake(choice);
				var cue = choice.Q<Label>(className: EverydayView.FeedbackCueClass);
				cue.text = correct
					? EverydayView.CorrectFeedbackCue
					: selectedIncorrect ? EverydayView.IncorrectFeedbackCue : string.Empty;
				cue.EnableInClassList(EverydayView.Hidden, !correct && !selectedIncorrect);
			}
		}
	}
}
