using System;
using System.Linq;
using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	public sealed partial class EverydayView
	{
		private const int MissionHistoryMessageCount = 11;
		private MissionSessionFactory _missionSessionFactory;
		private MissionSession _missionSession;
		private MissionDefinition _missionDefinition;
		private TextField _missionAnswerField;
		private string _missionDisplayedNodeId;
		private string _missionModelPhrase;
		private bool _missionModelRevealed;
		private bool _missionAssisted;
		private bool _missionActivityPending;
		private bool MissionSlowSpeechAvailable => _wordSpeech?.IsAvailable == true &&
			_wordSpeech is ISlowWordSpeech slowSpeech && slowSpeech.SupportsSlowPlayback;

		private void BindMissionUi()
		{
			_missionAnswerField = _root.Q<TextField>("missionAnswer");
			_missionAnswerField.label = T("missionAnswerLabel");
			foreach (string buttonName in new[]
				{
					"missionSpeak", "missionSpeakSlow", "missionHint", "missionSkip", "missionSubmit", "missionRetry", "missionContinue",
					"missionFinish", "missionModelReveal"
				})
				_root.Q<Button>(buttonName).text = T(buttonName);
			MissionButton("missionModelSpeak").text = T("speakModel");
			MissionLabel("missionPracticeInstruction").text = T("missionPracticeInstruction");

			_root.Q<Button>("missionSpeak").clicked += PlayMissionNpc;
			_root.Q<Button>("missionSpeakSlow").clicked += PlayMissionNpcSlow;
			MissionButton("missionModelReveal").clicked += ToggleMissionModel;
			MissionButton("missionModelSpeak").clicked += PlayMissionModel;
			BindMissionRehearsal();
			_root.Q<Button>("missionHint").clicked += RevealMissionHint;
			_root.Q<Button>("missionSkip").clicked += SkipMission;
			_root.Q<Button>("missionSubmit").clicked += SubmitMissionResponse;
			_root.Q<Button>("missionRetry").clicked += RetryMissionSave;
			_root.Q<Button>("missionContinue").clicked += ContinueMission;
			_root.Q<Button>("missionFinish").clicked += FinishMission;
			HideMissionPanel();
		}

		private void StartMission(SessionPlan plan, SessionCheckpoint checkpoint)
		{
			if (_missionSessionFactory == null || plan?.mission == null)
				return;

			ClearRehearsal();
			StopWordSpeech();
			_missionDefinition = _missionSessionFactory.FindDefinition(plan.mission.missionId);
			if (_missionDefinition == null)
				throw new InvalidOperationException("Planned mission content is unavailable.");
			bool checkpointInSkillProfile = _session.LastCheckpoint != null
				? _session.CheckpointInSkillProfile
				: plan.contentVersion == SessionPlanner.SkillContentVersion;
			_missionSession = _missionSessionFactory.Create(
				plan,
				_session.Profile,
				_session.SkillProfile,
				checkpoint,
				checkpointInSkillProfile
			);
			_missionDisplayedNodeId = null;
			_missionAssisted = false;
			_missionActivityPending = false;
			_intro = false;
			_done = false;
			_lesson = true;
			Show(Ui.homeScreen, false);
			Show(Ui.lessonScreen, true);
			Show(Ui.lessonIntro, false);
			Show(Ui.lessonDone, false);
			Show(Ui.lessonStep, false);
			Show(Ui.exerciseBody, false);
			B(Ui.homeButton).text = T("missionExit");
			string level = _missionSessionFactory.FindMissionLevel(_missionDefinition.id);
			L(Ui.lessonLevel).text = string.IsNullOrEmpty(level) ? string.Empty : LevelLabel(level);
			ShowMissionPanel(true);
			RenderMission();
		}

		private void RenderMission()
		{
			if (_missionSession == null || _missionDefinition == null)
				return;

			var state = _missionSession.State switch
			{
				MissionSessionState.Completed => MissionRunState.Completed,
				MissionSessionState.Exited => MissionRunState.Exited,
				_ => MissionRunState.Running
			};
			var evidence = _missionSession.Evidence;
			RenderMissionHistory(evidence, _missionSession.CurrentNodeId);
			MissionLabel("missionGoal").text = _missionDefinition.goal;
			MissionLabel("missionRole").text = _missionDefinition.role;
			MissionLabel("missionIntroduction").text = _missionDefinition.introduction;
			L(Ui.lessonTopic).text = T("missionTitle");
			L(Ui.lessonEvidence).text = T("missionEvidenceNote");

			bool terminal = state != MissionRunState.Running;
			MissionElement("missionActive").EnableInClassList(Hidden, terminal);
			MissionElement("missionResult").EnableInClassList(Hidden, !terminal);
			Show(Ui.homeButton, !terminal);
			if (terminal)
			{
				ClearRehearsal();
				StopWordSpeech();
				MissionLabel("missionResultTitle").text = T(
					state == MissionRunState.Completed ? "missionCompletedTitle" : "missionExitedTitle"
				);
				MissionLabel("missionResultNote").text = T("missionResultNote");
				var plan = _missionSession.Plan;
				bool hasPlan = plan.steps.Length > 0;
				MissionElement("missionPlanSummary").EnableInClassList(Hidden, !hasPlan);
				if (hasPlan)
				{
					var titles = plan.steps.Select(step => step.unitId)
						.Distinct(StringComparer.Ordinal)
						.Select(unitId => _curriculum.UnitById(unitId).title);
					MissionLabel("missionPlanSummary").text = T(
						"sessionPlanPractice",
						plan.steps.Length,
						string.Join(" · ", titles)
					);
				}

				string canDo = plan.source == SessionPlanner.TodaySource ? SessionCanDo() : null;
				bool hasCanDo = hasPlan && !string.IsNullOrEmpty(canDo);
				MissionElement("missionPlanCanDoTitle").EnableInClassList(Hidden, !hasCanDo);
				MissionElement("missionPlanCanDo").EnableInClassList(Hidden, !hasCanDo);
				MissionElement("missionPlanCanDoNote").EnableInClassList(Hidden, !hasCanDo);
				if (hasCanDo)
				{
					MissionLabel("missionPlanCanDoTitle").text = T("missionPlanCanDoTitle");
					MissionLabel("missionPlanCanDo").text = canDo;
					MissionLabel("missionPlanCanDoNote").text = T("missionPlanCanDoNote");
				}

				MissionButton("missionFinish").text = T("missionFinish");
				MissionButton("missionFinish").SetEnabled(!_busy);
				MissionElement("missionContinue").EnableInClassList(Hidden, false);
				MissionButton("missionContinue").text = T("missionContinue");
				MissionButton("missionContinue").SetEnabled(!_busy);
				FocusAndReveal(MissionButton("missionContinue"));
				return;
			}

			MissionElement("missionContinue").EnableInClassList(Hidden, true);

			var node = FindMissionNode(_missionSession.CurrentNodeId);
			if (node == null)
				throw new InvalidOperationException("Current mission node is missing from authored content.");

			if (_missionDisplayedNodeId != node.id)
			{
				ClearRehearsal();
				StopWordSpeech();
				_missionDisplayedNodeId = node.id;
				_missionModelPhrase = node.transitions?.SelectMany(
					transition => transition.responseAlternatives ?? Array.Empty<string>()
				)
					.FirstOrDefault();
				_missionModelRevealed = false;
				_missionAssisted = false;
				_missionAnswerField.SetValueWithoutNotify(string.Empty);
				MissionElement("missionHintText").EnableInClassList(Hidden, true);
			}

			int interactiveNodes = _missionDefinition.nodes.Count(item => item.id != _missionDefinition.finalNodeId);
			MissionLabel("missionProgress").text = T("missionProgress", Math.Min(evidence.Length + 1, interactiveNodes), interactiveNodes);
			MissionLabel("missionPrompt").text = node.learnerPrompt;
			MissionLabel("missionHintText").text = node.hint;
			RenderMissionModel();
			MissionButton("missionSpeak").SetEnabled(_wordSpeech?.IsAvailable == true && !_busy && !_recording);
			MissionButton("missionSpeak").EnableInClassList(Hidden, _wordSpeech?.IsAvailable != true);
			MissionButton("missionSpeakSlow").SetEnabled(MissionSlowSpeechAvailable && !_busy && !_recording);
			MissionButton("missionSpeakSlow").EnableInClassList(Hidden, !MissionSlowSpeechAvailable);
			MissionLabel("missionAudioStatus").text = _wordSpeech?.IsAvailable != true
				? T("missionAudioUnavailable")
				: string.Empty;
			MissionButton("missionHint").SetEnabled(!_busy && !_recording && !_missionSession.HasPendingSave);
			MissionButton("missionSkip").SetEnabled(!_busy && !_recording && !_missionSession.HasPendingSave);
			MissionButton("missionSubmit").SetEnabled(!_busy && !_recording && !_missionSession.HasPendingSave);
			MissionButton("missionRetry").SetEnabled(!_busy && _missionSession.HasPendingSave);
			_missionAnswerField.SetEnabled(!_busy && !_recording && !_missionSession.HasPendingSave);
			MissionElement("missionRetry").EnableInClassList(Hidden, !_missionSession.HasPendingSave);
			UpdateRecordingControls();
			RenderMissionFeedback(evidence);

			var history = MissionElement("missionHistory") as ScrollView;
			var lastMessage = _root.Q<VisualElement>("missionMessage" + (MissionMessageCount(evidence) - 1));
			history.schedule.Execute(() => history.ScrollTo(lastMessage));
			FocusMissionResponse();
		}

		private void FocusMissionResponse()
		{
			if (_missionSession == null || _missionDefinition == null)
				return;

			VisualElement target = _missionSession.HasPendingSave
				? MissionButton("missionRetry")
				: _missionSession.State == MissionSessionState.Running
					? _missionAnswerField
					: MissionButton("missionContinue");
			FocusAndReveal(target);
		}

		private int MissionMessageCount(MissionNodeEvidence[] evidence) => Math.Min(MissionHistoryMessageCount, evidence.Length * 2 + 1);

		private void RenderMissionHistory(MissionNodeEvidence[] evidence, string currentNodeId)
		{
			for (int index = 0; index < MissionHistoryMessageCount; index++)
				MissionElement("missionMessage" + index).EnableInClassList(Hidden, true);

			int messageIndex = 0;
			string nodeId = _missionDefinition.startNodeId;
			foreach (var entry in evidence)
			{
				var node = FindMissionNode(nodeId);
				if (node == null)
					break;

				AddMissionMessage(ref messageIndex, _missionDefinition.role, node.npcLine, true);
				string response = entry.Outcome switch
				{
					AnswerOutcome.Correct => entry.ResponseAlternative + (entry.Assisted ? " · " + T("missionAssistedMarker") : string.Empty),
					AnswerOutcome.Skipped => T("missionSkippedBubble"),
					_ => T("missionUnmatchedBubble")
				};
				AddMissionMessage(ref messageIndex, T("missionLearner"), response, false);
				nodeId = entry.NextNodeId;
			}

			var currentNode = FindMissionNode(currentNodeId);
			if (currentNode != null)
				AddMissionMessage(ref messageIndex, _missionDefinition.role, currentNode.npcLine, true);
		}

		private void AddMissionMessage(ref int index, string speaker, string text, bool npc)
		{
			if (index >= MissionHistoryMessageCount)
				return;

			string messageName = "missionMessage" + index;
			var message = MissionElement(messageName);
			message.EnableInClassList(Hidden, false);
			message.EnableInClassList("npc-message", npc);
			message.EnableInClassList("learner-message", !npc);
			_root.Q<Label>("missionSpeaker" + index).text = speaker;
			_root.Q<Label>("missionText" + index).text = text;
			index++;
		}

		private void RenderMissionFeedback(MissionNodeEvidence[] evidence)
		{
			var feedback = MissionElement("missionFeedback");
			if (evidence.Length == 0)
			{
				feedback.EnableInClassList(Hidden, true);
				MissionLabel("missionSaveStatus").text = _missionSession.HasPendingSave ? T("saveError") : string.Empty;
				return;
			}

			var last = evidence[evidence.Length - 1];
			if (last.Outcome is AnswerOutcome.NeedsSelfCheck or AnswerOutcome.Incorrect or AnswerOutcome.MinorTypo)
			{
				var previousNode = FindMissionNode(last.NodeId);
				string examples = string.Join("\n", previousNode.transitions
					.SelectMany(transition => transition.responseAlternatives)
					.Select(alternative => "– " + alternative));
				MissionLabel("missionFeedback").text = T("missionSelfCheck", examples);
				feedback.EnableInClassList(Hidden, false);
				MissionLabel("missionSaveStatus").text = _missionSession.HasPendingSave
					? T("saveError")
					: T("missionSelfCheckSaved");
			}
			else
			{
				feedback.EnableInClassList(Hidden, true);
				MissionLabel("missionSaveStatus").text = _missionSession.HasPendingSave
					? T("saveError")
					: last.Outcome == AnswerOutcome.Skipped
						? T("missionSkipSaved")
						: T("missionResponseSaved");
			}
		}

		private void RevealMissionHint()
		{
			if (_busy || _recording || _missionSession?.State != MissionSessionState.Running)
				return;

			_missionAssisted = true;
			MissionLabel("missionHintText").text = _missionSession.CurrentHint;
			MissionElement("missionHintText").EnableInClassList(Hidden, false);
			MissionLabel("missionSaveStatus").text = T("missionHintDisplayed");
		}

		private void PlayMissionNpc()
		{
			if (_recording || _missionSession?.State != MissionSessionState.Running)
				return;

			SpeakWord(_missionSession.CurrentNpcLine, Ui.missionAudioStatus, "missionAudioUnavailable");
		}

		private void PlayMissionNpcSlow()
		{
			if (_recording || _missionSession?.State != MissionSessionState.Running)
				return;

			SpeakWord(_missionSession.CurrentNpcLine, Ui.missionAudioStatus, "missionAudioUnavailable", slow: true);
		}

		private void ToggleMissionModel()
		{
			if (_busy || _recording || _missionSession?.State != MissionSessionState.Running)
				return;

			_missionModelRevealed = !_missionModelRevealed;
			if (_missionModelRevealed)
				_missionAssisted = true;
			else
				StopWordSpeech();

			RenderMissionModel();
		}

		private void RenderMissionModel()
		{
			bool canShow = !_busy && !_recording && _missionSession?.State == MissionSessionState.Running &&
				!string.IsNullOrWhiteSpace(_missionModelPhrase);
			bool speechAvailable = _wordSpeech?.IsAvailable == true;
			MissionButton("missionModelReveal").text = T(_missionModelRevealed ? "missionModelHide" : "missionModelReveal");
			MissionButton("missionModelReveal").SetEnabled(canShow);
			MissionLabel("missionModelPhrase").text = _missionModelPhrase ?? string.Empty;
			MissionElement("missionModelPhrase").EnableInClassList(Hidden, !_missionModelRevealed);
			MissionButton("missionModelSpeak").EnableInClassList(Hidden, !_missionModelRevealed || !speechAvailable);
			MissionButton("missionModelSpeak").SetEnabled(canShow && speechAvailable);
			MissionLabel("missionModelStatus").text = _missionModelRevealed && !speechAvailable
				? T("missionAudioUnavailable")
				: string.Empty;
		}

		private async void SubmitMissionResponse()
		{
			if (_busy || _recording || _missionSession?.State != MissionSessionState.Running)
				return;

			string answer = _missionAnswerField.value;
			if (string.IsNullOrWhiteSpace(answer))
			{
				MissionLabel("missionSaveStatus").text = T("missionAnswerRequired");
				return;
			}

			MissionResponseEvaluation evaluation;
			try
			{
				evaluation = MissionResponseEvaluator.Evaluate(FindMissionNode(_missionSession.CurrentNodeId), answer);
			}
			catch (Exception error)
			{
				Debug.LogWarning("Mission response evaluation failed: " + error.Message);
				MissionLabel("missionSaveStatus").text = T("missionContentUnavailable");
				return;
			}

			bool recordsActivity = evaluation.Evaluation.Outcome is
				AnswerOutcome.Correct or AnswerOutcome.Incorrect or AnswerOutcome.MinorTypo;
			_missionActivityPending = recordsActivity;
			await PersistMissionActionAsync(() => _missionSession.SubmitResponseAsync(
				evaluation.IntentId,
				evaluation.Evaluation,
				_missionAssisted,
				_budget.ActiveSeconds
			), recordsActivity);
		}

		private async void SkipMission()
		{
			if (_recording || _missionSession?.State != MissionSessionState.Running)
				return;

			await PersistMissionActionAsync(() => _missionSession.SkipCurrentAsync(_budget.ActiveSeconds));
		}

		private async void ExitMission()
		{
			await ExitMissionAsync();
		}

		private async Awaitable ExitMissionAsync()
		{
			if (_busy || _missionSession?.State != MissionSessionState.Running)
				return;

			ClearRehearsal();
			StopWordSpeech();
			await PersistMissionActionAsync(() => _missionSession.ExitAsync(_budget.ActiveSeconds));
		}

		private async Awaitable PersistMissionActionAsync(Func<Awaitable<bool>> action, bool recordsLearningActivity = false)
		{
			if (_busy)
				return;

			_busy = true;
			SetMissionControlsEnabled(false);
			MissionLabel("missionSaveStatus").text = T("saving");
			MissionElement("missionRetry").EnableInClassList(Hidden, true);
			try
			{
				bool saved = await action();
				if (!this)
					return;
				if (recordsLearningActivity)
				{
					_missionActivityPending = _missionSession.HasPendingSave;
					if (saved)
					{
						_missionActivityPending = false;
						RecordLearningActivity();
					}
				}

				_missionAnswerField.SetValueWithoutNotify(string.Empty);
				RenderMission();
			}
			catch (Exception error)
			{
				Debug.LogWarning("Mission checkpoint save failed: " + error.Message);
				if (!this)
					return;

				MissionLabel("missionSaveStatus").text = T("saveError");
				MissionElement("missionRetry").EnableInClassList(Hidden, false);
			}
			finally
			{
				if (this)
				{
					_busy = false;
					SetMissionControlsEnabled(true);
					FocusMissionResponse();
				}
			}
		}

		private async void RetryMissionSave()
		{
			if (_busy || _missionSession?.HasPendingSave != true)
				return;

			_busy = true;
			SetMissionControlsEnabled(false);
			MissionLabel("missionSaveStatus").text = T("saving");
			try
			{
				await _missionSession.RetrySaveAsync();
				if (!this)
					return;
				if (_missionActivityPending && !_missionSession.HasPendingSave)
				{
					_missionActivityPending = false;
					RecordLearningActivity();
				}

				_missionAnswerField.SetValueWithoutNotify(string.Empty);
				RenderMission();
			}
			catch (Exception error)
			{
				Debug.LogWarning("Mission checkpoint retry failed: " + error.Message);
				if (this)
					MissionLabel("missionSaveStatus").text = T("saveError");
			}
			finally
			{
				if (this)
				{
					_busy = false;
					SetMissionControlsEnabled(true);
					FocusMissionResponse();
				}
			}
		}

		private async void FinishMission()
		{
			await CloseMissionAsync(false);
		}

		private async void ContinueMission()
		{
			await CloseMissionAsync(true);
		}

		private async Awaitable CloseMissionAsync(bool continueToday)
		{
			if (_busy || _missionSession == null || _missionSession.State == MissionSessionState.Running)
				return;

			_busy = true;
			SetMissionControlsEnabled(false);
			MissionLabel("missionResultNote").text = T("saving");
			try
			{
				await _missionSession.ClearCheckpointAsync();
				if (!this)
					return;
				_session.ConfirmExternalCheckpointCleared();
				if (!_session.TryExit())
					return;

			ClearRehearsal();
			_missionSession = null;
			_missionDefinition = null;
			_missionDisplayedNodeId = null;
			_missionModelPhrase = null;
			_missionModelRevealed = false;
				_lesson = false;
				_done = false;
				_intro = false;
				HideMissionPanel();
				_busy = false;
				if (continueToday)
				{
					_budget.Choose(5);
					RenderTime();
					RenderTodayPreview();
					StartTopic(SessionPlanner.TodaySource, 2, 5, false);
				}
				else
					ShowHome();
			}
			catch (Exception error)
			{
				Debug.LogWarning("Mission checkpoint close failed: " + error.Message);
				if (this)
					MissionLabel("missionResultNote").text = T("saveError");
			}
			finally
			{
				if (this)
				{
					_busy = false;
					SetMissionControlsEnabled(true);
				}
			}
		}

		private void SetMissionControlsEnabled(bool enabled)
		{
			bool canEdit = enabled && _missionSession?.State == MissionSessionState.Running && !_missionSession.HasPendingSave;
			foreach (string buttonName in new[] { "missionSpeak", "missionSpeakSlow", "missionHint", "missionSkip", "missionSubmit" })
				MissionButton(buttonName).SetEnabled(
					canEdit && !_recording &&
					(buttonName != "missionSpeak" || _wordSpeech?.IsAvailable == true) &&
					(buttonName != "missionSpeakSlow" || MissionSlowSpeechAvailable)
				);
			_missionAnswerField.SetEnabled(canEdit && !_recording);
			MissionButton("missionModelReveal").SetEnabled(canEdit && !_recording &&
				!string.IsNullOrWhiteSpace(_missionModelPhrase));
			MissionButton("missionModelSpeak").SetEnabled(canEdit && !_recording &&
				_wordSpeech?.IsAvailable == true && _missionModelRevealed);
			MissionButton("missionRecord").SetEnabled(canEdit);
			MissionButton("missionPlayRecording").SetEnabled(canEdit && !_recording && _recordedSamples > 0);
			MissionButton("missionPlayRecordingSlow").SetEnabled(canEdit && !_recording && _recordedSamples > 0);
			MissionButton("missionClearRecording").SetEnabled(canEdit && _rehearsalClip != null);
			MissionButton("missionRetry").SetEnabled(enabled && _missionSession?.HasPendingSave == true);
			MissionElement("missionRetry").EnableInClassList(Hidden, _missionSession?.HasPendingSave != true);
			MissionButton("missionFinish").SetEnabled(enabled && _missionSession != null &&
				_missionSession.State is MissionSessionState.Completed or MissionSessionState.Exited);
			MissionButton("missionContinue").SetEnabled(enabled && _missionSession != null &&
				_missionSession.State is MissionSessionState.Completed or MissionSessionState.Exited);
		}

		private MissionNode FindMissionNode(string nodeId) =>
			Array.Find(_missionDefinition?.nodes ?? Array.Empty<MissionNode>(), node => node.id == nodeId);

		private VisualElement MissionElement(string name) => _root.Q<VisualElement>(name);
		private Label MissionLabel(string name) => _root.Q<Label>(name);
		private Button MissionButton(string name) => _root.Q<Button>(name);
		private void ShowMissionPanel(bool visible) => MissionElement("missionPanel").EnableInClassList(Hidden, !visible);
		private void HideMissionPanel() => ShowMissionPanel(false);
}
}
