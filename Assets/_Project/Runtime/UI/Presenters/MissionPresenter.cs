using System;
using System.Linq;
using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal sealed class MissionPresenter
	{
		private readonly EverydayView _view;

		internal MissionPresenter(EverydayView view)
		{
			_view = view;
		}

		private const int MissionHistoryMessageCount = 11;
		internal MissionSessionFactory MissionSessionFactory { get; set; }
		internal MissionSession MissionSession { get; set; }
		private MissionDefinition _missionDefinition;
		internal TextField MissionAnswerField { get; set; }
		private string _missionDisplayedNodeId;
		internal string MissionModelPhrase { get; set; }
		private bool _missionModelRevealed;
		private bool _missionAssisted;
		private bool _missionActivityPending;

		internal void BindMissionUi()
		{
			MissionAnswerField = _view.Root.Q<TextField>("missionAnswer");
			MissionAnswerField.label = _view.T("missionAnswerLabel");
			foreach (string buttonName in new[]
				{
					"missionHint", "missionSkip", "missionSubmit", "missionRetry", "missionContinue",
					"missionFinish", "missionModelReveal"
				})
				_view.Root.Q<Button>(buttonName).text = _view.T(buttonName);
			MissionLabel("missionPracticeInstruction").text = _view.T("missionPracticeInstruction");

			MissionButton("missionModelReveal").clicked += ToggleMissionModel;
			_view.RehearsalPresenter.BindMissionRehearsal();
			_view.Root.Q<Button>("missionHint").clicked += RevealMissionHint;
			_view.Root.Q<Button>("missionSkip").clicked += SkipMission;
			_view.Root.Q<Button>("missionSubmit").clicked += SubmitMissionResponse;
			_view.Root.Q<Button>("missionRetry").clicked += RetryMissionSave;
			_view.Root.Q<Button>("missionContinue").clicked += ContinueMission;
			_view.Root.Q<Button>("missionFinish").clicked += FinishMission;
			HideMissionPanel();
		}

		internal void StartMission(SessionPlan plan, SessionCheckpoint checkpoint)
		{
			if (MissionSessionFactory == null || plan?.mission == null)
				return;

			_view.RehearsalPresenter.ClearRehearsal();
			_missionDefinition = MissionSessionFactory.FindDefinition(plan.mission.missionId);
			if (_missionDefinition == null)
				throw new InvalidOperationException("Planned mission content is unavailable.");
			bool checkpointInSkillProfile = _view.Session.LastCheckpoint != null
				? _view.Session.CheckpointInSkillProfile
				: plan.contentVersion == SessionPlanner.SkillContentVersion;
			MissionSession = MissionSessionFactory.Create(
				plan,
				_view.Session.Profile,
				_view.Session.SkillProfile,
				checkpoint,
				checkpointInSkillProfile
			);
			_missionDisplayedNodeId = null;
			_missionAssisted = false;
			_missionActivityPending = false;
			_view.IntroOpen = false;
			_view.LessonDone = false;
			_view.LessonOpen = true;
			_view.Show(EverydayUi.homeScreen, false);
			_view.Show(EverydayUi.lessonScreen, true);
			_view.Show(EverydayUi.lessonIntro, false);
			_view.Show(EverydayUi.lessonDone, false);
			_view.Show(EverydayUi.lessonStep, false);
			_view.Show(EverydayUi.exerciseBody, false);
			_view.B(EverydayUi.homeButton).text = _view.T("missionExit");
			string level = MissionSessionFactory.FindMissionLevel(_missionDefinition.id);
			_view.L(EverydayUi.lessonLevel).text = string.IsNullOrEmpty(level) ? string.Empty
				: _view.PracticePresenter.LevelLabel(level);
			ShowMissionPanel(true);
			_view.PartnerPresenter.ShowMission(_missionDefinition.role);
			RenderMission();
		}

		private void RenderMission()
		{
			if (MissionSession == null || _missionDefinition == null)
				return;

			var state = MissionSession.State switch
			{
				MissionSessionState.Completed => MissionRunState.Completed,
				MissionSessionState.Exited => MissionRunState.Exited,
				_ => MissionRunState.Running
			};
			var evidence = MissionSession.Evidence;
			RenderMissionHistory(evidence, MissionSession.CurrentNodeId);
			if (evidence.Length > 0)
				_view.PartnerPresenter.React("missionPortrait", evidence[evidence.Length - 1].Outcome);
			MissionLabel("missionGoal").text = _missionDefinition.goal;
			MissionLabel("missionRole").text = _missionDefinition.role;
			MissionLabel("missionIntroduction").text = _missionDefinition.introduction;
			_view.L(EverydayUi.lessonTopic).text = _view.T("missionTitle");
			_view.L(EverydayUi.lessonEvidence).text = _view.T("missionEvidenceNote");

			bool terminal = state != MissionRunState.Running;
			MissionElement("missionActive").EnableInClassList(EverydayView.Hidden, terminal);
			MissionElement("missionResult").EnableInClassList(EverydayView.Hidden, !terminal);
			_view.Show(EverydayUi.homeButton, !terminal);
			if (terminal)
			{
				_view.RehearsalPresenter.ClearRehearsal();
				MissionLabel("missionResultTitle").text = _view.T(
					state == MissionRunState.Completed ? "missionCompletedTitle" : "missionExitedTitle"
				);
				MissionLabel("missionResultNote").text = _view.T("missionResultNote");
				var plan = MissionSession.Plan;
				bool hasPlan = plan.steps.Length > 0;
				MissionElement("missionPlanSummary").EnableInClassList(EverydayView.Hidden, !hasPlan);
				if (hasPlan)
				{
					var titles = plan.steps.Select(step => step.unitId)
						.Distinct(StringComparer.Ordinal)
						.Select(unitId => _view.Curriculum.UnitById(unitId).title);
					MissionLabel("missionPlanSummary").text = _view.T(
						"sessionPlanPractice",
						plan.steps.Length,
						string.Join(" · ", titles)
					);
				}

				string canDo = plan.source == SessionPlanner.TodaySource ? _view.SessionCanDo() : null;
				bool hasCanDo = hasPlan && !string.IsNullOrEmpty(canDo);
				MissionElement("missionPlanCanDoTitle").EnableInClassList(EverydayView.Hidden, !hasCanDo);
				MissionElement("missionPlanCanDo").EnableInClassList(EverydayView.Hidden, !hasCanDo);
				MissionElement("missionPlanCanDoNote").EnableInClassList(EverydayView.Hidden, !hasCanDo);
				if (hasCanDo)
				{
					MissionLabel("missionPlanCanDoTitle").text = _view.T("missionPlanCanDoTitle");
					MissionLabel("missionPlanCanDo").text = canDo;
					MissionLabel("missionPlanCanDoNote").text = _view.T("missionPlanCanDoNote");
				}

				MissionButton("missionFinish").text = _view.T("missionFinish");
				MissionButton("missionFinish").SetEnabled(!_view.Busy);
				MissionElement("missionContinue").EnableInClassList(EverydayView.Hidden, false);
				MissionButton("missionContinue").text = _view.T("missionContinue");
				MissionButton("missionContinue").SetEnabled(!_view.Busy);
				_view.FocusAndReveal(MissionButton("missionContinue"));
				return;
			}

			MissionElement("missionContinue").EnableInClassList(EverydayView.Hidden, true);

			var node = FindMissionNode(MissionSession.CurrentNodeId);
			if (node == null)
				throw new InvalidOperationException("Current mission node is missing from authored content.");

			if (_missionDisplayedNodeId != node.id)
			{
				_view.RehearsalPresenter.ClearRehearsal();
				_missionDisplayedNodeId = node.id;
				MissionModelPhrase = node.transitions?.SelectMany(
					transition => transition.responseAlternatives ?? Array.Empty<string>()
				)
					.FirstOrDefault();
				_missionModelRevealed = false;
				_missionAssisted = false;
				MissionAnswerField.SetValueWithoutNotify(string.Empty);
				MissionElement("missionHintText").EnableInClassList(EverydayView.Hidden, true);
			}

			int interactiveNodes = _missionDefinition.nodes.Count(item => item.id != _missionDefinition.finalNodeId);
			MissionLabel("missionProgress").text = _view.T("missionProgress", Math.Min(evidence.Length + 1,
				interactiveNodes), interactiveNodes);
			MissionLabel("missionPrompt").text = node.learnerPrompt;
			MissionLabel("missionHintText").text = node.hint;
			RenderMissionModel();
			MissionButton("missionHint").SetEnabled(!_view.Busy && !_view.RehearsalPresenter.Recording &&
				!MissionSession.HasPendingSave);
			MissionButton("missionSkip").SetEnabled(!_view.Busy && !_view.RehearsalPresenter.Recording &&
				!MissionSession.HasPendingSave);
			MissionButton("missionSubmit").SetEnabled(!_view.Busy && !_view.RehearsalPresenter.Recording &&
				!MissionSession.HasPendingSave);
			MissionButton("missionRetry").SetEnabled(!_view.Busy && MissionSession.HasPendingSave);
			MissionAnswerField.SetEnabled(!_view.Busy && !_view.RehearsalPresenter.Recording &&
				!MissionSession.HasPendingSave);
			MissionElement("missionRetry").EnableInClassList(EverydayView.Hidden, !MissionSession.HasPendingSave);
			_view.RehearsalPresenter.UpdateRecordingControls();
			RenderMissionFeedback(evidence);

			var history = MissionElement("missionHistory") as ScrollView;
			var lastMessage = _view.Root.Q<VisualElement>("missionMessage" + (MissionMessageCount(evidence) - 1));
			history.schedule.Execute(() => history.ScrollTo(lastMessage));
			FocusMissionResponse();
		}

		private void FocusMissionResponse()
		{
			if (MissionSession == null || _missionDefinition == null)
				return;

			VisualElement target = MissionSession.HasPendingSave
				? MissionButton("missionRetry")
				: MissionSession.State == MissionSessionState.Running
					? MissionAnswerField
					: MissionButton("missionContinue");
			_view.FocusAndReveal(target);
		}

		private int MissionMessageCount(MissionNodeEvidence[] evidence) => Math.Min(MissionHistoryMessageCount,
			evidence.Length * 2 + 1);

		private void RenderMissionHistory(MissionNodeEvidence[] evidence, string currentNodeId)
		{
			for (int index = 0; index < MissionHistoryMessageCount; index++)
				MissionElement("missionMessage" + index).EnableInClassList(EverydayView.Hidden, true);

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
					AnswerOutcome.Correct => entry.ResponseAlternative + (entry.Assisted ? " · " +
						_view.T("missionAssistedMarker") : string.Empty),
					AnswerOutcome.Skipped => _view.T("missionSkippedBubble"),
					_ => _view.T("missionUnmatchedBubble")
				};
				AddMissionMessage(ref messageIndex, _view.T("missionLearner"), response, false);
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
			message.EnableInClassList(EverydayView.Hidden, false);
			message.EnableInClassList("npc-message", npc);
			message.EnableInClassList("learner-message", !npc);
			_view.Root.Q<Label>("missionSpeaker" + index).text = speaker;
			_view.Root.Q<Label>("missionText" + index).text = text;
			index++;
		}

		private void RenderMissionFeedback(MissionNodeEvidence[] evidence)
		{
			var feedback = MissionElement("missionFeedback");
			if (evidence.Length == 0)
			{
				feedback.EnableInClassList(EverydayView.Hidden, true);
				MissionLabel("missionSaveStatus").text = MissionSession.HasPendingSave ? _view.T("saveError")
					: string.Empty;
				return;
			}

			var last = evidence[evidence.Length - 1];
			if (last.Outcome is AnswerOutcome.NeedsSelfCheck or AnswerOutcome.Incorrect or AnswerOutcome.MinorTypo)
			{
				var previousNode = FindMissionNode(last.NodeId);
				string examples = string.Join("\n", previousNode.transitions
					.SelectMany(transition => transition.responseAlternatives)
					.Select(alternative => "– " + alternative));
				MissionLabel("missionFeedback").text = _view.T("missionSelfCheck", examples);
				feedback.EnableInClassList(EverydayView.Hidden, false);
				MissionLabel("missionSaveStatus").text = MissionSession.HasPendingSave
					? _view.T("saveError")
					: _view.T("missionSelfCheckSaved");
			}
			else
			{
				feedback.EnableInClassList(EverydayView.Hidden, true);
				MissionLabel("missionSaveStatus").text = MissionSession.HasPendingSave
					? _view.T("saveError")
					: last.Outcome == AnswerOutcome.Skipped
						? _view.T("missionSkipSaved")
						: _view.T("missionResponseSaved");
			}
		}

		private void RevealMissionHint()
		{
			if (_view.Busy || _view.RehearsalPresenter.Recording ||
				MissionSession?.State != MissionSessionState.Running)
				return;

			_missionAssisted = true;
			var hint = MissionLabel("missionHintText");
			var screen = _view.E("lessonScreen") as ScrollView;
			hint.RegisterCallbackOnce<GeometryChangedEvent>(_ => screen.schedule.Execute(() => screen.ScrollTo(hint)));
			hint.text = MissionSession.CurrentHint;
			hint.EnableInClassList(EverydayView.Hidden, false);
			MissionLabel("missionSaveStatus").text = _view.T("missionHintDisplayed");
		}


		private void ToggleMissionModel()
		{
			if (_view.Busy || _view.RehearsalPresenter.Recording ||
				MissionSession?.State != MissionSessionState.Running)
				return;

			_missionModelRevealed = !_missionModelRevealed;
			if (_missionModelRevealed)
				_missionAssisted = true;
			RenderMissionModel();
		}

		private void RenderMissionModel()
		{
			bool canShow = !_view.Busy && !_view.RehearsalPresenter.Recording &&
				MissionSession?.State == MissionSessionState.Running &&
				!string.IsNullOrWhiteSpace(MissionModelPhrase);
			MissionButton("missionModelReveal").text = _view.T(_missionModelRevealed ? "missionModelHide"
				: "missionModelReveal");
			MissionButton("missionModelReveal").SetEnabled(canShow);
			MissionLabel("missionModelPhrase").text = MissionModelPhrase ?? string.Empty;
			MissionElement("missionModelPhrase").EnableInClassList(EverydayView.Hidden, !_missionModelRevealed);
		}

		internal async void SubmitMissionResponse()
		{
			if (_view.Busy || _view.RehearsalPresenter.Recording ||
				MissionSession?.State != MissionSessionState.Running)
				return;

			string answer = MissionAnswerField.value;
			if (string.IsNullOrWhiteSpace(answer))
			{
				MissionLabel("missionSaveStatus").text = _view.T("missionAnswerRequired");
				return;
			}

			MissionResponseEvaluation evaluation;
			try
			{
				evaluation = MissionResponseEvaluator.Evaluate(FindMissionNode(MissionSession.CurrentNodeId), answer);
			}
			catch (Exception error)
			{
				Debug.LogWarning("Mission response evaluation failed: " + error);
				MissionLabel("missionSaveStatus").text = _view.T("missionContentUnavailable");
				return;
			}

			bool recordsActivity = evaluation.Evaluation.Outcome is
				AnswerOutcome.Correct or AnswerOutcome.Incorrect or AnswerOutcome.MinorTypo;
			_missionActivityPending = recordsActivity;
			await PersistMissionActionAsync(() => MissionSession.SubmitResponseAsync(
				evaluation.IntentId,
				evaluation.Evaluation,
				_missionAssisted,
				_view.Budget.ActiveSeconds
			), recordsActivity);
		}

		private async void SkipMission()
		{
			if (_view.RehearsalPresenter.Recording || MissionSession?.State != MissionSessionState.Running)
				return;

			await PersistMissionActionAsync(() => MissionSession.SkipCurrentAsync(_view.Budget.ActiveSeconds));
		}

		private async void ExitMission()
		{
			try
			{
				await ExitMissionAsync();
			}
			catch (Exception error)
			{
				RecoverMissionAsyncFailure(error);
			}
		}

		internal async Awaitable ExitMissionAsync()
		{
			if (_view.Busy || MissionSession?.State != MissionSessionState.Running)
				return;

			_view.RehearsalPresenter.ClearRehearsal();
			await PersistMissionActionAsync(() => MissionSession.ExitAsync(_view.Budget.ActiveSeconds));
		}

		private async Awaitable PersistMissionActionAsync(Func<Awaitable<bool>> action, bool recordsLearningActivity =
			false)
		{
			if (_view.Busy)
				return;

			bool saved = false;
			await _view.RunBusyAsync(
				async () =>
				{
					saved = await action();
				},
				() => SetMissionControlsEnabled(!_view.Busy),
				error =>
				{
					Debug.LogWarning("Mission checkpoint save failed: " + error);
					MissionLabel("missionSaveStatus").text = _view.T("saveError");
				},
				() =>
				{
					SetMissionControlsEnabled(false);
					MissionLabel("missionSaveStatus").text = _view.T("saving");
				},
				() =>
				{
					if (recordsLearningActivity)
					{
						_missionActivityPending = MissionSession.HasPendingSave;
						if (saved)
						{
							_missionActivityPending = false;
							_view.RecordLearningActivity();
						}
					}

					MissionAnswerField.SetValueWithoutNotify(string.Empty);
					RenderMission();
				},
				FocusMissionResponse
			);
		}

		private async void RetryMissionSave()
		{
			if (_view.Busy || MissionSession?.HasPendingSave != true)
				return;

			await _view.RunBusyAsync(
				() => MissionSession.RetrySaveAsync(),
				() => SetMissionControlsEnabled(!_view.Busy),
				error =>
				{
					Debug.LogWarning("Mission checkpoint retry failed: " + error);
					MissionLabel("missionSaveStatus").text = _view.T("saveError");
				},
				() =>
				{
					SetMissionControlsEnabled(false);
					MissionLabel("missionSaveStatus").text = _view.T("saving");
				},
				() =>
				{
					if (_missionActivityPending && !MissionSession.HasPendingSave)
					{
						_missionActivityPending = false;
						_view.RecordLearningActivity();
					}

					MissionAnswerField.SetValueWithoutNotify(string.Empty);
					RenderMission();
				},
				FocusMissionResponse
			);
		}

		private async void FinishMission()
		{
			try
			{
				await CloseMissionAsync(false);
			}
			catch (Exception error)
			{
				RecoverMissionAsyncFailure(error);
			}
		}

		private async void ContinueMission()
		{
			try
			{
				await CloseMissionAsync(true);
			}
			catch (Exception error)
			{
				RecoverMissionAsyncFailure(error);
			}
		}

		private async Awaitable CloseMissionAsync(bool continueToday)
		{
			if (_view.Busy || MissionSession == null || MissionSession.State == MissionSessionState.Running)
				return;

			bool finished = MissionSession.State == MissionSessionState.Completed;
			bool missionClosed = false;
			await _view.RunBusyAsync(
				() => MissionSession.ClearCheckpointAsync(),
				() => SetMissionControlsEnabled(!_view.Busy),
				error =>
				{
					Debug.LogWarning("Mission checkpoint close failed: " + error);
					if (MissionSession == null)
					{
						_view.ShowHome();
						return;
					}

					MissionLabel("missionResultNote").text = _view.T("saveError");
				},
				() =>
				{
					SetMissionControlsEnabled(false);
					MissionLabel("missionResultNote").text = _view.T("saving");
				},
				() =>
				{
					_view.Session.ConfirmExternalCheckpointCleared();
					if (!_view.Session.TryExit())
					{
						MissionLabel("missionResultNote").text = _view.T("saveError");
						return;
					}

					MissionSession = null;
					_missionDefinition = null;
					_missionDisplayedNodeId = null;
					MissionModelPhrase = null;
					_missionModelRevealed = false;
					_view.LessonOpen = false;
					_view.LessonDone = false;
					_view.IntroOpen = false;
					HideMissionPanel();
					missionClosed = true;
				}
			);

			if (!missionClosed || !_view)
				return;

			if (continueToday)
			{
				_view.Budget.Choose(5);
				_view.RenderTime();
				_view.RenderTodayPreview();
				_view.StartTopic(SessionPlanner.TodaySource, 2, 5, false);
			}
			else if (finished)
				_view.ShowHomeAfterFinishedSession();
			else
				_view.ShowHome();
		}

		private void RecoverMissionAsyncFailure(Exception error)
		{
			Debug.LogWarning("Mission continuation failed: " + error);
			if (!_view)
				return;

			try
			{
				if (MissionSession == null)
					_view.ShowHome();
				else
				{
					MissionLabel("missionResultNote").text = _view.T("saveError");
					SetMissionControlsEnabled(!_view.Busy);
				}
			}
			catch (Exception recoveryError)
			{
				Debug.LogWarning("Mission recovery failed: " + recoveryError);
			}
		}

		private void SetMissionControlsEnabled(bool enabled)
		{
			bool canEdit = enabled && MissionSession?.State == MissionSessionState.Running &&
				!MissionSession.HasPendingSave;
			foreach (string buttonName in new[] { "missionHint", "missionSkip", "missionSubmit" })
				MissionButton(buttonName).SetEnabled(
					canEdit && !_view.RehearsalPresenter.Recording
				);
			MissionAnswerField.SetEnabled(canEdit && !_view.RehearsalPresenter.Recording);
			MissionButton("missionModelReveal").SetEnabled(canEdit && !_view.RehearsalPresenter.Recording &&
				!string.IsNullOrWhiteSpace(MissionModelPhrase));
			MissionButton("missionRecord").SetEnabled(canEdit);
			MissionButton("missionPlayRecording").SetEnabled(canEdit && !_view.RehearsalPresenter.Recording &&
				_view.RehearsalPresenter.RecordedSamples > 0);
			MissionButton("missionPlayRecordingSlow").SetEnabled(canEdit && !_view.RehearsalPresenter.Recording &&
				_view.RehearsalPresenter.RecordedSamples > 0);
			MissionButton("missionClearRecording").SetEnabled(canEdit &&
				_view.RehearsalPresenter.RehearsalClip != null);
			MissionButton("missionRetry").SetEnabled(enabled && MissionSession?.HasPendingSave == true);
			MissionElement("missionRetry").EnableInClassList(EverydayView.Hidden,
				MissionSession?.HasPendingSave != true);
			MissionButton("missionFinish").SetEnabled(enabled && MissionSession != null &&
				MissionSession.State is MissionSessionState.Completed or MissionSessionState.Exited);
			MissionButton("missionContinue").SetEnabled(enabled && MissionSession != null &&
				MissionSession.State is MissionSessionState.Completed or MissionSessionState.Exited);
		}

		private MissionNode FindMissionNode(string nodeId) =>
			Array.Find(_missionDefinition?.nodes ?? Array.Empty<MissionNode>(), node => node.id == nodeId);

		private VisualElement MissionElement(string name) => _view.Root.Q<VisualElement>(name);
		internal Label MissionLabel(string name) => _view.Root.Q<Label>(name);
		internal Button MissionButton(string name) => _view.Root.Q<Button>(name);
		private void ShowMissionPanel(bool visible) =>
			MissionElement("missionPanel").EnableInClassList(EverydayView.Hidden, !visible);
		internal bool MissionPanelOpen => !_view.E("missionPanel").ClassListContains(EverydayView.Hidden);

		internal void HideMissionPanel() => ShowMissionPanel(false);
	}
}
