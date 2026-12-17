using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	public sealed partial class EverydayView
	{
		private const int RecordingSeconds = 10;
		private const int RecordingSampleRate = 16000;
		private const float SlowRecordingPlaybackPitch = 0.8f;
		private AudioClip _rehearsalClip;
		private AudioSource _rehearsalPlayer;
		private Label _activeRecordingStatus;
		private IVisualElementScheduledItem _recordingMonitor;
		private bool _recording;
		private int _recordedSamples;
		private float _recordingDeadline;
		private bool IsFluencyPracticeActive => _recording ||
			(_rehearsalPlayer != null && _rehearsalPlayer.isPlaying);

		private void BindRehearsal()
		{
			B(Ui.playRecording).text = T("playRecording");
			B(Ui.clearRecording).text = T("clearRecording");
			B(Ui.recordModel).clicked += () => ToggleRecording(L(Ui.recordingStatus));
			B(Ui.playRecording).clicked += PlayRecording;
			B(Ui.clearRecording).clicked += ClearRehearsal;
			UpdateRecordingControls();
		}

		private void BindMissionRehearsal()
		{
			MissionButton("missionRecord").text = T("recordModel");
			MissionButton("missionPlayRecording").text = T("playRecording");
			MissionButton("missionPlayRecordingSlow").text = T("playRecordingSlow");
			MissionButton("missionClearRecording").text = T("clearRecording");
			MissionButton("missionRecord").clicked += () => ToggleRecording(MissionLabel("missionRecordingStatus"));
			MissionButton("missionPlayRecording").clicked += PlayRecording;
			MissionButton("missionPlayRecordingSlow").clicked += PlayRecordingSlow;
			MissionButton("missionClearRecording").clicked += ClearRehearsal;
			UpdateRecordingControls();
		}

		private void ToggleRecording(Label status)
		{
			if (_recording)
			{
				FinishRecording();
				return;
			}
			#if UNITY_ANDROID && !UNITY_EDITOR
			if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone))
			{
				status.text = T("microphonePermission");
				UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Microphone);
				return;
			}
			#endif
			ClearRehearsal();
			StopWordSpeech();
			if (Microphone.devices.Length == 0)
			{
				status.text = T("microphoneUnavailable");
				return;
			}
			_rehearsalClip = Microphone.Start(null, false, RecordingSeconds, RecordingSampleRate);
			if (!_rehearsalClip)
			{
				status.text = T("microphoneUnavailable");
				return;
			}
			_recording = true;
			_activeRecordingStatus = status;
			_recordingDeadline = Time.realtimeSinceStartup + RecordingSeconds + 0.5f;
			status.text = T("recordingActive");
			_recordingMonitor = _root.schedule.Execute(UpdateRecordingPosition).Every(100);
			UpdateRecordingControls();
		}

		private void UpdateRecordingPosition()
		{
			_recordedSamples = Mathf.Max(_recordedSamples, Microphone.GetPosition(null));
			if ((_recordedSamples > 0 && !Microphone.IsRecording(null)) ||
				Time.realtimeSinceStartup >= _recordingDeadline)
			{
				FinishRecording();
			}
		}

		private void FinishRecording()
		{
			_recordedSamples = Mathf.Max(_recordedSamples, Microphone.GetPosition(null));
			Microphone.End(null);
			_recordingMonitor?.Pause();
			_recording = false;
			(_activeRecordingStatus ?? L(Ui.recordingStatus)).text =
				_recordedSamples > 0 ? string.Empty : T("microphoneUnavailable");
			_activeRecordingStatus = null;
			UpdateRecordingControls();
		}

		private void PlayRehearsalModel()
		{
			PlayRehearsal(L(Ui.modelPhrase).text, Ui.modelStatus);
		}

		private void PlayMissionModel()
		{
			PlayRehearsal(_missionModelPhrase, Ui.missionModelStatus);
		}

		private void PlayRehearsal(string phrase, Ui status)
		{
			if (_rehearsalPlayer)
			{
				_rehearsalPlayer.Stop();
			}
			SpeakWord(phrase, status);
		}

		private void PlayRecording() => PlayRecording(false);

		private void PlayRecordingSlow() => PlayRecording(true);

		private void PlayRecording(bool slow)
		{
			if (!_rehearsalClip || _recording || _recordedSamples <= 0)
			{
				return;
			}
			StopWordSpeech();
			if (!_rehearsalPlayer)
			{
				_rehearsalPlayer = gameObject.AddComponent<AudioSource>();
				_rehearsalPlayer.playOnAwake = false;
			}
			_rehearsalPlayer.Stop();
			float playbackPitch = slow ? SlowRecordingPlaybackPitch : 1f;
			_rehearsalPlayer.pitch = playbackPitch;
			_rehearsalPlayer.clip = _rehearsalClip;
			double start = AudioSettings.dspTime + 0.05;
			_rehearsalPlayer.PlayScheduled(start);
			_rehearsalPlayer.SetScheduledEndTime(
				start + (double)_recordedSamples / _rehearsalClip.frequency / playbackPitch
			);
		}

		private void ClearRehearsal()
		{
			ReleaseRecording();
			_activeRecordingStatus = null;
			L(Ui.recordingStatus).text = string.Empty;
			MissionLabel("missionRecordingStatus").text = string.Empty;
			UpdateRecordingControls();
		}

		private void ReleaseRecording()
		{
			_recordingMonitor?.Pause();
			_recordingMonitor = null;
			if (_recording)
			{
				Microphone.End(null);
				_recording = false;
			}
			if (_rehearsalPlayer)
			{
				_rehearsalPlayer.Stop();
				_rehearsalPlayer.pitch = 1f;
				_rehearsalPlayer.clip = null;
			}
			if (_rehearsalClip)
			{
				Destroy(_rehearsalClip);
				_rehearsalClip = null;
			}
			_recordedSamples = 0;
		}

		private void UpdateRecordingControls()
		{
			B(Ui.recordModel).text = T(_recording ? "stopRecording" : "recordModel");
			B(Ui.speakModel).SetEnabled(!_recording && _wordSpeech?.IsAvailable == true);
			B(Ui.playRecording).SetEnabled(!_recording && _recordedSamples > 0);
			B(Ui.clearRecording).SetEnabled(_rehearsalClip != null);

			bool canPracticeMission = !_busy && _missionSession?.State == MissionSessionState.Running &&
				!_missionSession.HasPendingSave;
			bool canAnswerMission = canPracticeMission && !_recording;
			MissionButton("missionRecord").text = T(_recording ? "stopRecording" : "recordModel");
			MissionButton("missionRecord").SetEnabled(canPracticeMission);
			MissionButton("missionHint").SetEnabled(canAnswerMission);
			MissionButton("missionSkip").SetEnabled(canAnswerMission);
			MissionButton("missionSubmit").SetEnabled(canAnswerMission);
			MissionButton("missionModelReveal").SetEnabled(
				canAnswerMission && !string.IsNullOrWhiteSpace(_missionModelPhrase)
			);
			MissionButton("missionModelSpeak").SetEnabled(
				canAnswerMission && _missionModelRevealed && _wordSpeech?.IsAvailable == true
			);
			MissionButton("missionSpeak").SetEnabled(
				canAnswerMission && _wordSpeech?.IsAvailable == true
			);
			MissionButton("missionSpeakSlow").SetEnabled(canAnswerMission && MissionSlowSpeechAvailable);
			MissionButton("missionPlayRecording").SetEnabled(
				canAnswerMission && _recordedSamples > 0
			);
			MissionButton("missionPlayRecordingSlow").SetEnabled(
				canAnswerMission && _recordedSamples > 0
			);
			MissionButton("missionClearRecording").SetEnabled(canPracticeMission && _rehearsalClip != null);
			if (_missionAnswerField != null)
				_missionAnswerField.SetEnabled(canAnswerMission);
		}

		private void OnApplicationPause(bool paused)
		{
			if (_clock != null)
			{
				if (paused)
					_budget.Pause();
				else
					_budget.Resume();
			}

			if (paused && _root != null)
			{
				_weeklyReview?.TrackActivity(null);
				PersistWeeklyReview();
				ClearRehearsal();
				StopWordSpeech();
			}
		}

		private void OnApplicationFocus(bool hasFocus)
		{
			if (hasFocus || _weeklyReview == null)
				return;

			_weeklyReview.TrackActivity(null);
			PersistWeeklyReview();
		}
	}
}