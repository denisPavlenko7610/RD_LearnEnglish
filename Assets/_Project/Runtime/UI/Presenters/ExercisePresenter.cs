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
		private readonly EverydayView _view;

		internal ExercisePresenter(EverydayView view)
		{
			_view = view;
		}

		internal void RenderExercise()
		{
			_view.MissionPresenter.HideMissionPanel();
			_view.BeginPractice();
			var exercise = _view.Session.Current;
			_view.B(EverydayUi.homeButton).text = !_view.VocabularyPresenter.ReturnToVocabulary &&
				!_view.PersonalVocabularyPresenter.ReturnToPersonalVocabulary &&
				_view.Session.Source == SessionPlanner.ManualPracticeSource
					? _view.T("skipTopicButton")
					: _view.NavigationPresenter.LessonReturnLabel();
			UpdateHintButton();
			bool hasSource = exercise.HasTranscript;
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
			_view.L(EverydayUi.prompt).text = _view.Session.AlternateContext != null ? _view.T("contextReviewPrompt") :
				_view.Session.UsesBlocks ? BlocksPrompt(exercise) :
				exercise.HasTokens && !_view.Session.UsesAssembly ? _view.T("assemblyRecall") :
				exercise.options.Length > 0 && !_view.Session.UsesChoices && !string.IsNullOrEmpty(exercise.vocabularyTerm)
					? _view.T("recallWordPrompt", exercise.answers[0].Substring(0, 1)) :
				(exercise.options.Length > 0 && !_view.Session.UsesChoices) || (exercise.HasPairs &&
				!_view.Session.UsesPairs)
					? _view.T("recallPrompt") : exercise.prompt;
			string context = _view.Session.AlternateContext?.context ?? exercise.context;
			LessonText.Set(_view.L(EverydayUi.context), palette => LessonTextMarkup.Mixed(context, palette));
			_view.Show(EverydayUi.context, !_view.Session.UsesPairs &&
				!string.IsNullOrEmpty(context));
			_view.Show(EverydayUi.addExerciseToPersonalVocabulary,
				!string.IsNullOrWhiteSpace(exercise.vocabularyTerm) &&
				_view.PersonalVocabularyPresenter.PersonalVocabularySession.CanWrite &&
				!_view.Session.HasPersonalVocabularySteps);
			_view.L(EverydayUi.dialogueText).text = exercise.dialogue ?? string.Empty;
			_view.Show(EverydayUi.dialogueText, exercise.IsDialogue);
			_view.Show(EverydayUi.reference, false);
			_view.Show(EverydayUi.feedback, false);
			_view.Show(EverydayUi.selfReportButton, false);
			_view.Show(EverydayUi.selfReportStatus, false);
			_view.Show(EverydayUi.retryButton, false);
			_view.Show(EverydayUi.advanceButton, false);
			_view.Show(EverydayUi.choices, _view.Session.UsesChoices);
			_view.Show(EverydayUi.answerInput, !_view.Session.UsesChoices && !_view.Session.UsesTiles &&
				!_view.Session.UsesPairs);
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
			_view.L(EverydayUi.saveStatus).text = string.Empty;
			_view.Options = exercise.options.OrderBy(_ => UnityEngine.Random.value).ToArray();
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
				if (index < _view.Options.Length)
					_view.B(id).text = _view.Options[index];
			}
			_view.Root.Q<ScrollView>(EverydayUi.lessonScreen.ToString()).scrollOffset = Vector2.zero;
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
			_view.B(EverydayUi.hintButton).text = _view.T(key);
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
				: _view.T("expected", _view.Session.Current.answers[0]);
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
			string explanation = _view.Session.AlternateContext?.explanation ?? _view.Session.Current.explanation;
			LessonText.Set(_view.L(EverydayUi.explanation),
				palette => LessonTextMarkup.Mixed(explanation, palette));
		}

		private void ShowGivenAnswer(string given, AnswerOutcome outcome)
		{
			bool visible = outcome != AnswerOutcome.Correct && !string.IsNullOrWhiteSpace(given) &&
				!_view.Session.UsesChoices && !_view.Session.UsesPairs;
			_view.Show(EverydayUi.givenAnswer, visible);
			if (!visible)
				return;

			if (outcome == AnswerOutcome.NeedsSelfCheck)
			{
				_view.L(EverydayUi.givenAnswer).text = _view.T("givenAnswer", PlainText(given.Trim()));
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
			_view.Show(EverydayUi.selfReportButton, false);
			_view.Show(EverydayUi.selfReportStatus, false);
			_view.E(EverydayUi.feedback).EnableInClassList("incorrect", false);
			_view.Show(EverydayUi.givenAnswer, false);
			_view.L(EverydayUi.feedbackTitle).text = _view.T("skipped");
			_view.CompanionPresenter.ShowSkipped();
			_view.L(EverydayUi.expectedAnswer).text = _view.T("expected", _view.Session.Current.answers[0]);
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
