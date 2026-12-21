using System;
using System.Collections.Generic;
using System.Linq;
using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	public sealed partial class EverydayView
	{
		private void RenderExercise()
		{
			HideMissionPanel();
			BeginPractice();
			var exercise = _session.Current;
			B(Ui.homeButton).text = T(
				_returnToVocabulary ? "vocabularyReturn" :
				_returnToPersonalVocabulary ? "personalVocabularyReturn" :
				_session.Source == SessionPlanner.ManualPracticeSource ? "skipTopicButton" : "homeButton"
			);
			UpdateHintButton();
			bool hasSource = exercise.HasTranscript;
			Show(Ui.sourcePractice, hasSource);
			L(Ui.sourceTranscript).text = exercise.transcript;
			L(Ui.assistedStatus).text = string.Empty;
			Show(Ui.sourceTranscript, hasSource);
			var unit = _curriculum.UnitFor(exercise.id);
			L(Ui.lessonLevel).text = unit.level == "C1" ? T("levelPreview") : LevelLabel(unit.level);
			L(Ui.lessonTopic).text = unit.title;
			_done = false;
			ReopenAfterClosing();
			Show(Ui.lessonDone, false);
			Show(Ui.lessonStep, _session.IsPlanSession || exercise.lesson > 0);
			if (_session.IsPlanSession)
				L(Ui.lessonStep).text = T("sessionStep", _session.PlanStepNumber, _session.PlanStepCount);
			else if (exercise.lesson > 0)
				L(Ui.lessonStep).text = T(
					"lessonStep",
					exercise.lesson,
					unit.LessonCount,
					unit.PositionInLesson(exercise),
					unit.LessonSize(exercise.lesson)
				);
			L(Ui.lessonEvidence).text = T(EvidenceKeyForExercise(exercise.id));
			L(Ui.prompt).text = _session.AlternateContext != null ? T("contextReviewPrompt") :
				exercise.HasTokens && !_session.UsesAssembly ? T("assemblyRecall") :
				(exercise.options.Length > 0 && !_session.UsesChoices) || (exercise.HasPairs && !_session.UsesPairs)
					? T("recallPrompt") : exercise.prompt;
			L(Ui.context).text = _session.AlternateContext?.context ?? exercise.context;
			Show(Ui.context, !_session.UsesPairs && !string.IsNullOrEmpty(_session.AlternateContext?.context ?? exercise.context));
			Show(Ui.addExerciseToPersonalVocabulary,
				!string.IsNullOrWhiteSpace(exercise.vocabularyTerm) && _personalVocabulary.CanWrite &&
				!_session.HasPersonalVocabularySteps);
			L(Ui.dialogueText).text = exercise.dialogue ?? string.Empty;
			Show(Ui.dialogueText, exercise.IsDialogue);
			Show(Ui.reference, false);
			Show(Ui.feedback, false);
			Show(Ui.selfReportButton, false);
			Show(Ui.selfReportStatus, false);
			Show(Ui.retryButton, false);
			Show(Ui.advanceButton, false);
			Show(Ui.choices, _session.UsesChoices);
			Show(Ui.answerInput, !_session.UsesChoices && !_session.UsesAssembly && !_session.UsesPairs);
			Show(Ui.assembly, _session.UsesAssembly);
			Show(Ui.pairs, _session.UsesPairs);
			Show(Ui.checkButton, !_session.UsesChoices && !_session.UsesPairs);
			E(Ui.answerControls).SetEnabled(true);
			B(Ui.skipButton).SetEnabled(true);
			Input.SetValueWithoutNotify(string.Empty);
			ConfigureAssembly(exercise);
			ConfigurePairs(exercise);
			L(Ui.saveStatus).text = string.Empty;
			_options = exercise.options.OrderBy(_ => UnityEngine.Random.value).ToArray();
			foreach (Ui id in new[] { Ui.option0, Ui.option1, Ui.option2, Ui.option3 })
			{
				int index = (int)id - (int)Ui.option0;
				Show(id, index < _options.Length);
				B(id).EnableInClassList(ChoiceCorrect, false);
				B(id).EnableInClassList(ChoiceWrong, false);
				if (index < _options.Length)
					B(id).text = _options[index];
			}
			_root.Q<ScrollView>(Ui.lessonScreen.ToString()).scrollOffset = Vector2.zero;
		}

		private string EvidenceKeyForExercise(string exerciseId)
		{
			if (_session.IsMappedExercise(exerciseId))
			{
				var progress = _session.SkillProgressForExercise(exerciseId);
				if (progress?.history.Any(evidence => evidence.result != AttemptOutcome.SelfReported) != true)
					return "evidenceNew";

				if (progress.lastOutcome == AttemptOutcome.Incorrect)
					return "evidenceMistake";
				if (!string.IsNullOrEmpty(progress.lastDelayedRecallUtc))
					return "evidenceRetained";
				return progress.independentCount > 0 ? "evidenceRecall" : "evidenceSeen";
			}

			var evidence = _session.Profile.items.SingleOrDefault(item => item.id == exerciseId);
			return evidence == null ? "evidenceNew" :
				evidence.failed ? "evidenceMistake" :
				evidence.delayedRecalls > 0 ? "evidenceRetained" :
				evidence.recalls > 0 ? "evidenceRecall" : "evidenceSeen";
		}

		private void ShowReference(bool rule)
		{
			_session.UseHint();
			L(Ui.referenceTitle).text = T(rule ? "ruleTitle" : "hintTitle");
			L(Ui.referenceText).text =
				rule
					? _curriculum.UnitFor(_session.Current.id).rule
					: _session.AlternateContext?.hint ?? _session.Current.hint;
			L(Ui.assistedStatus).text = _session.Assisted ? T("assisted") : string.Empty;
			Show(Ui.reference, true);
		}

		private void ShowNextHint()
		{
			int rung = _session.RevealNextHint();
			if (rung == 0)
				return;

			var exercise = _session.Current;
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
				2 => T("hintFirstWord", FirstAnswerWord(exercise)),
				3 => T("hintWordBank", HintWordBank(exercise)),
				_ => T("hintModel", exercise.answers[0])
			};
			L(Ui.referenceTitle).text = T(titleKey);
			L(Ui.referenceText).text = text;
			L(Ui.assistedStatus).text = T("assisted");
			Show(Ui.reference, true);
			UpdateHintButton();
		}

		private string MeaningHint(Exercise exercise)
		{
			string hint = _session.AlternateContext?.hint;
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
			string key = _session.HintRung switch
			{
				0 => "hintButtonMeaning",
				1 => "hintButtonFirstWord",
				2 => "hintButtonWordBank",
				_ => "hintButtonModel"
			};
			B(Ui.hintButton).text = T(key);
		}


		private void ConfigureAssembly(Exercise exercise)
		{
			_pickedTokens.Clear();
			B(Ui.checkButton).SetEnabled(!_session.UsesAssembly);
			if (!_session.UsesAssembly)
				return;

			_tokens = exercise.tokens.Concat(exercise.distractors ?? Array.Empty<string>())
				.OrderBy(_ => UnityEngine.Random.value).ToArray();
			if (_tokens.SequenceEqual(exercise.tokens))
				Array.Reverse(_tokens);
			for (int i = 0; i < _tokenButtons.Length; i++)
			{
				var button = _tokenButtons[i];
				button.EnableInClassList(Hidden, i >= _tokens.Length);
				button.SetEnabled(true);
				if (i < _tokens.Length)
					button.text = _tokens[i];
			}
			RenderAssembly();
		}

		private string AssembledAnswer => string.Join(" ", _pickedTokens.Select(i => _tokens[i]));

		private void PickToken(int index)
		{
			if (_session.Answered || _pickedTokens.Contains(index) || _pickedTokens.Count >= _session.Current.tokens.Length)
				return;

			_pickedTokens.Add(index);
			RenderAssembly();
		}

		private void UndoToken()
		{
			if (_pickedTokens.Count == 0 || _session.Answered)
				return;

			_pickedTokens.RemoveAt(_pickedTokens.Count - 1);
			RenderAssembly();
		}

		private void RenderAssembly()
		{
			bool full = _pickedTokens.Count == _session.Current.tokens.Length;
			L(Ui.assemblyAnswer).text = _pickedTokens.Count == 0 ? T("assemblyEmpty") : AssembledAnswer;
			B(Ui.assemblyUndo).SetEnabled(_pickedTokens.Count > 0);
			B(Ui.checkButton).SetEnabled(full);
			for (int i = 0; i < _tokens.Length; i++)
				_tokenButtons[i].SetEnabled(!full && !_pickedTokens.Contains(i));
		}

		private void Check()
		{
			if (_session.UsesAssembly && _pickedTokens.Count != _session.Current.tokens.Length)
				return;

			Submit(_session.UsesAssembly ? AssembledAnswer : Input.value);
		}

		private void SaveSelfReport()
		{
			if (_busy || !_session.ReportSelfCheck(_clock.UtcNow))
				return;

			Show(Ui.selfReportButton, false);
			Save();
		}

		private void Submit(string answer)
		{
			if (_busy || _session.Answered)
				return;

			if (!_session.Submit(answer, _clock.UtcNow))
			{
				L(Ui.saveStatus).text = T("emptyAnswer");
				return;
			}
			ShowAnswerFeedback(answer);
		}

		private void ShowAnswerFeedback(string picked)
		{
			MarkChoices(picked);
			E(Ui.answerControls).SetEnabled(false);
			B(Ui.skipButton).SetEnabled(false);
			B(Ui.homeButton).text = T("homeButton");
			Show(Ui.reference, false);
			Show(Ui.feedback, true);
			AnswerOutcome outcome = _session.Evaluation.Outcome;
			E(Ui.feedback).EnableInClassList("incorrect", outcome == AnswerOutcome.Incorrect);
			string feedbackKey = outcome switch
			{
				AnswerOutcome.Correct => "correct",
				AnswerOutcome.MinorTypo => "minorTypo",
				AnswerOutcome.NeedsSelfCheck => "needsSelfCheck",
				_ => "incorrect"
			};
			L(Ui.feedbackTitle).text = T(feedbackKey);
			L(Ui.expectedAnswer).text = outcome == AnswerOutcome.NeedsSelfCheck
				? T("selfCheckExamples", string.Join("\n", _session.Current.answers))
				: T("expected", _session.Current.answers[0]);
			Show(Ui.expectedAnswer, !_session.UsesPairs);
			L(Ui.explanation).text = _session.AlternateContext?.explanation ?? _session.Current.explanation;
			Show(Ui.selfReportButton, _session.CanSelfReport);
			Show(Ui.selfReportStatus, _session.SelfReportSaved);
			if (_session.SelfReportSaved)
				L(Ui.selfReportStatus).text = T("selfReportSaved");
			Save();
		}

		private void SkipCurrent()
		{
			if (_busy || !_session.Skip())
				return;

			E(Ui.answerControls).SetEnabled(false);
			B(Ui.skipButton).SetEnabled(false);
			B(Ui.homeButton).text = T("homeButton");
			Show(Ui.reference, false);
			Show(Ui.feedback, true);
			Show(Ui.selfReportButton, false);
			Show(Ui.selfReportStatus, false);
			E(Ui.feedback).EnableInClassList("incorrect", false);
			L(Ui.feedbackTitle).text = T("skipped");
			L(Ui.expectedAnswer).text = T("expected", _session.Current.answers[0]);
			Show(Ui.expectedAnswer, !_session.UsesPairs);
			L(Ui.explanation).text = _session.AlternateContext?.explanation ?? _session.Current.explanation;
			Show(Ui.retryButton, false);
			Show(Ui.advanceButton, !_session.IsPlanSession);
			if (_session.IsPlanSession)
				Save();
			else
			{
				L(Ui.saveStatus).text = T("skipNoProgress");
				FocusAndReveal(B(Ui.advanceButton));
			}
		}

		private void MarkChoices(string picked)
		{
			if (!_session.UsesChoices)
				return;

			foreach (Ui id in new[] { Ui.option0, Ui.option1, Ui.option2, Ui.option3 })
			{
				int index = (int)id - (int)Ui.option0;
				if (index >= _options.Length)
					continue;

				bool correct = AnswerMatcher.Matches(_options[index], _session.Current.answers);
				B(id).EnableInClassList(ChoiceCorrect, correct);
				B(id).EnableInClassList(ChoiceWrong, !correct && _options[index] == picked);
			}
		}
	}
}
