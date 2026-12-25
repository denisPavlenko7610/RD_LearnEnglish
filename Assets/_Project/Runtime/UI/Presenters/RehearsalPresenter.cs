using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal sealed class RehearsalPresenter
	{
		private readonly EverydayView _view;

		internal RehearsalPresenter(EverydayView view)
		{
			_view = view;
		}

		private const int RecordingSeconds = 10;
		private const int RecordingSampleRate = 16000;
		private const float SlowRecordingPlaybackPitch = 0.8f;
		internal AudioClip RehearsalClip { get; set; }
		private AudioSource _rehearsalPlayer;
		private Label _activeRecordingStatus;
		private IVisualElementScheduledItem _recordingMonitor;
		internal bool Recording { get; set; }
		internal int RecordedSamples { get; set; }
		private float _recordingDeadline;
		internal bool IsFluencyPracticeActive => Recording ||
			(_rehearsalPlayer != null && _rehearsalPlayer.isPlaying);

		internal void BindRehearsal()
		{
			_view.B(EverydayUi.recorderOpen).text = _view.T("recorderOpen");
			_view.L(EverydayUi.recorderNote).text = _view.T("recorderNote");
			_view.B(EverydayUi.recorderOpen).clicked += OpenRecorder;
			_view.B(EverydayUi.playRecording).text = _view.T("playRecording");
			_view.B(EverydayUi.clearRecording).text = _view.T("clearRecording");
			_view.B(EverydayUi.recordModel).clicked += () => ToggleRecording(_view.L(EverydayUi.recordingStatus));
			_view.B(EverydayUi.playRecording).clicked += PlayRecording;
			_view.B(EverydayUi.clearRecording).clicked += DiscardRecording;
			UpdateRecordingControls();
		}

		internal void BindMissionRehearsal()
		{
			_view.MissionPresenter.MissionButton("missionRecorderOpen").text = _view.T("recorderOpen");
			_view.MissionPresenter.MissionLabel("missionRecorderNote").text = _view.T("recorderNote");
			_view.MissionPresenter.MissionButton("missionRecorderOpen").clicked += OpenMissionRecorder;
			_view.MissionPresenter.MissionButton("missionRecord").text = _view.T("recordModel");
			_view.MissionPresenter.MissionButton("missionPlayRecording").text = _view.T("playRecording");
			_view.MissionPresenter.MissionButton("missionPlayRecordingSlow").text = _view.T("playRecordingSlow");
			_view.MissionPresenter.MissionButton("missionClearRecording").text = _view.T("clearRecording");
			_view.MissionPresenter.MissionButton("missionRecord").clicked += () =>
				ToggleRecording(_view.MissionPresenter.MissionLabel("missionRecordingStatus"));
			_view.MissionPresenter.MissionButton("missionPlayRecording").clicked += PlayRecording;
			_view.MissionPresenter.MissionButton("missionPlayRecordingSlow").clicked += PlayRecordingSlow;
			_view.MissionPresenter.MissionButton("missionClearRecording").clicked += DiscardRecording;
			UpdateRecordingControls();
		}

		private void OpenRecorder()
		{
			_view.Show(EverydayUi.recorderOpen, false);
			_view.Show(EverydayUi.recorder, true);
			_view.FocusAndReveal(_view.B(EverydayUi.recordModel));
		}

		private void OpenMissionRecorder()
		{
			ShowMissionRecorder(true);
			_view.FocusAndReveal(_view.MissionPresenter.MissionButton("missionRecord"));
		}

		private void ShowMissionRecorder(bool open)
		{
			_view.MissionPresenter.MissionButton("missionRecorderOpen")
				.EnableInClassList(EverydayView.Hidden, open);
			_view.MissionPresenter.MissionElement("missionRecorder").EnableInClassList(EverydayView.Hidden, !open);
		}

		private void ToggleRecording(Label status)
		{
			if (Recording)
			{
				FinishRecording();
				return;
			}
			#if UNITY_ANDROID && !UNITY_EDITOR
			if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone))
			{
				status.text = _view.T("microphonePermission");
				UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Microphone);
				return;
			}
			#endif
			DiscardRecording();
			if (Microphone.devices.Length == 0)
			{
				status.text = _view.T("microphoneUnavailable");
				return;
			}
			RehearsalClip = Microphone.Start(null, false, RecordingSeconds, RecordingSampleRate);
			if (!RehearsalClip)
			{
				status.text = _view.T("microphoneUnavailable");
				return;
			}
			Recording = true;
			_activeRecordingStatus = status;
			_recordingDeadline = Time.realtimeSinceStartup + RecordingSeconds + 0.5f;
			status.text = _view.T("recordingActive");
			_recordingMonitor = _view.Root.schedule.Execute(UpdateRecordingPosition).Every(100);
			UpdateRecordingControls();
		}

		private void UpdateRecordingPosition()
		{
			RecordedSamples = Mathf.Max(RecordedSamples, Microphone.GetPosition(null));
			if ((RecordedSamples > 0 && !Microphone.IsRecording(null)) ||
				Time.realtimeSinceStartup >= _recordingDeadline)
			{
				FinishRecording();
			}
		}

		private void FinishRecording()
		{
			RecordedSamples = Mathf.Max(RecordedSamples, Microphone.GetPosition(null));
			Microphone.End(null);
			_recordingMonitor?.Pause();
			Recording = false;
			(_activeRecordingStatus ?? _view.L(EverydayUi.recordingStatus)).text =
				RecordedSamples > 0 ? string.Empty : _view.T("microphoneUnavailable");
			_activeRecordingStatus = null;
			UpdateRecordingControls();
		}

		private void PlayRecording() => PlayRecording(false);

		private void PlayRecordingSlow() => PlayRecording(true);

		private void PlayRecording(bool slow)
		{
			if (!RehearsalClip || Recording || RecordedSamples <= 0)
			{
				return;
			}
			if (!_rehearsalPlayer)
			{
				_rehearsalPlayer = _view.gameObject.AddComponent<AudioSource>();
				_rehearsalPlayer.playOnAwake = false;
			}
			_rehearsalPlayer.Stop();
			float playbackPitch = slow ? SlowRecordingPlaybackPitch : 1f;
			_rehearsalPlayer.pitch = playbackPitch;
			_rehearsalPlayer.clip = RehearsalClip;
			double start = AudioSettings.dspTime + 0.05;
			_rehearsalPlayer.PlayScheduled(start);
			_rehearsalPlayer.SetScheduledEndTime(
				start + (double)RecordedSamples / RehearsalClip.frequency / playbackPitch
			);
		}

		internal void ClearRehearsal()
		{
			DiscardRecording();
			_view.Show(EverydayUi.recorderOpen, true);
			_view.Show(EverydayUi.recorder, false);
			ShowMissionRecorder(false);
		}

		private void DiscardRecording()
		{
			ReleaseRecording();
			_activeRecordingStatus = null;
			_view.L(EverydayUi.recordingStatus).text = string.Empty;
			_view.MissionPresenter.MissionLabel("missionRecordingStatus").text = string.Empty;
			UpdateRecordingControls();
		}

		internal void ReleaseRecording()
		{
			_recordingMonitor?.Pause();
			_recordingMonitor = null;
			if (Recording)
			{
				Microphone.End(null);
				Recording = false;
			}
			if (_rehearsalPlayer)
			{
				_rehearsalPlayer.Stop();
				_rehearsalPlayer.pitch = 1f;
				_rehearsalPlayer.clip = null;
			}
			if (RehearsalClip)
			{
				Object.Destroy(RehearsalClip);
				RehearsalClip = null;
			}
			RecordedSamples = 0;
		}

		internal void UpdateRecordingControls()
		{
			_view.B(EverydayUi.recordModel).text = _view.T(Recording ? "stopRecording" : "recordModel");
			_view.B(EverydayUi.playRecording).SetEnabled(!Recording && RecordedSamples > 0);
			_view.B(EverydayUi.clearRecording).SetEnabled(RehearsalClip != null);
			_view.Show(EverydayUi.playRecording, RecordedSamples > 0);
			_view.Show(EverydayUi.clearRecording, RehearsalClip != null);

			bool canPracticeMission = !_view.Busy &&
				_view.MissionPresenter.MissionSession?.State == MissionSessionState.Running &&
				!_view.MissionPresenter.MissionSession.HasPendingSave;
			bool canAnswerMission = canPracticeMission && !Recording;
			_view.MissionPresenter.MissionButton("missionRecord").text = _view.T(Recording ? "stopRecording"
				: "recordModel");
			_view.MissionPresenter.MissionButton("missionRecorderOpen").SetEnabled(canPracticeMission);
			_view.MissionPresenter.MissionButton("missionRecord").SetEnabled(canPracticeMission);
			_view.MissionPresenter.MissionButton("missionHint").SetEnabled(canAnswerMission);
			_view.MissionPresenter.MissionButton("missionSkip").SetEnabled(canAnswerMission);
			_view.MissionPresenter.MissionButton("missionSubmit").SetEnabled(canAnswerMission);
			_view.MissionPresenter.MissionButton("missionModelReveal").SetEnabled(
				canAnswerMission && !string.IsNullOrWhiteSpace(_view.MissionPresenter.MissionModelPhrase)
			);
			_view.MissionPresenter.MissionButton("missionPlayRecording").SetEnabled(
				canAnswerMission && RecordedSamples > 0
			);
			_view.MissionPresenter.MissionButton("missionPlayRecordingSlow").SetEnabled(
				canAnswerMission && RecordedSamples > 0
			);
			_view.MissionPresenter.MissionButton("missionClearRecording").SetEnabled(canPracticeMission &&
				RehearsalClip != null);
			foreach (string name in new[] { "missionPlayRecording", "missionPlayRecordingSlow" })
				_view.MissionPresenter.MissionButton(name)
					.EnableInClassList(EverydayView.Hidden, RecordedSamples <= 0);
			_view.MissionPresenter.MissionButton("missionClearRecording")
				.EnableInClassList(EverydayView.Hidden, RehearsalClip == null);
			if (_view.MissionPresenter.MissionAnswerField != null)
				_view.MissionPresenter.MissionAnswerField.SetEnabled(canAnswerMission);
		}

		internal void HandleApplicationPause(bool paused)
		{
			_view.SettingsPresenter.RefreshDailyWordReminder();
			if (paused && _view.Root != null)
			{
				_view.VocabularyPresenter.StopWordSpeech();
				_view.WeeklyReviewSession?.SuspendTracking();
				_view.ProgressPresenter.PersistWeeklyReview();
				DiscardRecording();
			}
		}

		internal void HandleApplicationFocus(bool hasFocus)
		{
			if (hasFocus || _view.WeeklyReviewSession == null)
				return;

			_view.WeeklyReviewSession.SuspendTracking();
			_view.ProgressPresenter.PersistWeeklyReview();
		}
	}
}