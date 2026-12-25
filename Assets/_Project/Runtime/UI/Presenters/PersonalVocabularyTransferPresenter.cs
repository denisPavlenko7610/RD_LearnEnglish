using System;
using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal sealed class PersonalVocabularyTransferPresenter
	{
		private readonly EverydayView _view;

		internal PersonalVocabularyTransferPresenter(EverydayView view)
		{
			_view = view;
		}

		internal PersonalVocabularyTransferService PersonalVocabularyTransferService { get; set; }
		private PersonalVocabularyImportPreview _personalVocabularyImportPreview;
		private bool _personalVocabularyTransferExport;

		internal void BindPersonalVocabularyTransfer()
		{
			_view.B("personalVocabularyExport").text = _view.T("personalVocabularyExport");
			_view.B("personalVocabularyExport").clicked += ExportPersonalVocabulary;
			_view.B("personalVocabularyImport").text = _view.T("personalVocabularyImport");
			_view.B("personalVocabularyImport").clicked += OpenPersonalVocabularyImport;
			_view.B("personalVocabularyTransferCopy").text = _view.T("personalVocabularyTransferCopy");
			_view.B("personalVocabularyTransferCopy").clicked += CopyPersonalVocabularyExport;
			_view.B("personalVocabularyTransferPreview").text = _view.T("personalVocabularyTransferPreviewButton");
			_view.B("personalVocabularyTransferPreview").clicked += PreviewPersonalVocabularyImport;
			_view.B("personalVocabularyTransferMerge").clicked += () =>
				ApplyPersonalVocabularyImport(PersonalVocabularyImportMode.Merge);
			_view.B("personalVocabularyTransferReplace").clicked += () =>
				ApplyPersonalVocabularyImport(PersonalVocabularyImportMode.Replace);
			_view.B("personalVocabularyTransferClose").text = _view.T("personalVocabularyTransferClose");
			_view.B("personalVocabularyTransferClose").clicked += ClosePersonalVocabularyTransfer;
			_view.L("personalVocabularyTransferTitle").text = _view.T("personalVocabularyTransferTitle");
			var transferJson = _view.Root.Q<TextField>("personalVocabularyTransferJson");
			transferJson.RegisterValueChangedCallback(OnPersonalVocabularyImportTextChanged);
		}

		private void OpenPersonalVocabularyImport()
		{
			if (_view.Busy || !_view.PersonalVocabularyPresenter.PersonalVocabularySession.CanWrite ||
				PersonalVocabularyTransferService == null)
				return;

			OpenPersonalVocabularyTransferPanel(false, string.Empty);
			_view.Root.Q<Label>("personalVocabularyTransferStatus").text = string.Empty;
		}

		private async void ExportPersonalVocabulary()
		{
			if (_view.Busy || !_view.PersonalVocabularyPresenter.PersonalVocabularySession.CanWrite ||
				PersonalVocabularyTransferService == null)
				return;

			await _view.RunBusyAsync(
				async () =>
				{
					string json = await PersonalVocabularyTransferService.ExportAsync();
					OpenPersonalVocabularyTransferPanel(true, json);
					_view.Root.Q<Label>("personalVocabularyTransferStatus").text =
						_view.T("personalVocabularyTransferExportReady");
				},
				_view.PersonalVocabularyPresenter.UpdatePersonalVocabularyControls,
				error =>
				{
					Debug.LogWarning("Personal vocabulary export failed: " + error);
					_view.L(EverydayUi.personalVocabularyStatus).text = _view.T("personalVocabularyTransferUnavailable");
				}
			);
		}

		private void OpenPersonalVocabularyTransferPanel(bool isExport, string json)
		{
			_personalVocabularyTransferExport = isExport;
			_personalVocabularyImportPreview = null;
			_view.Show(EverydayUi.personalVocabularyList, false);
			_view.Show(EverydayUi.personalEntryForm, false);
			_view.Show(EverydayUi.personalDeleteConfirmation, false);
			ShowPersonalVocabularyTransferPanel(true);
			_view.L("personalVocabularyTransferTitle").text = _view.T(isExport
				? "personalVocabularyTransferExportTitle"
				: "personalVocabularyTransferImportTitle");
			_view.L("personalVocabularyTransferNote").text = _view.T(isExport
				? "personalVocabularyTransferExportNote"
				: "personalVocabularyTransferImportNote");
			var jsonField = _view.Root.Q<TextField>("personalVocabularyTransferJson");
			jsonField.label = _view.T(isExport ? "personalVocabularyTransferExportJson"
				: "personalVocabularyTransferImportJson");
			jsonField.isReadOnly = isExport;
			jsonField.value = json ?? string.Empty;
			_view.Root.Q<Label>("personalVocabularyTransferStatus").text = string.Empty;
			UpdatePersonalVocabularyTransferControls();
		}

		private async void PreviewPersonalVocabularyImport()
		{
			if (_view.Busy || _personalVocabularyTransferExport || PersonalVocabularyTransferService == null ||
				string.IsNullOrWhiteSpace(_view.Root.Q<TextField>("personalVocabularyTransferJson").value))
				return;

			_personalVocabularyImportPreview = null;
			await _view.RunBusyAsync(
				async () =>
				{
					_personalVocabularyImportPreview = await PersonalVocabularyTransferService.PreviewImportAsync(
						_view.Root.Q<TextField>("personalVocabularyTransferJson").value
					);
					var preview = _personalVocabularyImportPreview;
					_view.B("personalVocabularyTransferMerge").text = _view.T("personalVocabularyTransferMerge",
						preview.MergeEntryCount);
					_view.B("personalVocabularyTransferReplace").text = _view.T("personalVocabularyTransferReplace",
						preview.ReplaceEntryCount);
					_view.Root.Q<Label>("personalVocabularyTransferStatus").text = _view.T(
						"personalVocabularyTransferPreviewSummary",
						preview.CurrentEntryCount,
						preview.IncomingEntryCount,
						preview.MergeEntryCount,
						preview.MergeAddedCount,
						preview.DuplicateSenseCount,
						preview.ContextConflictCount,
						preview.MergeEntryIdCollisionCount,
						preview.ReplaceEntryCount,
						preview.ReplaceRemovedCount,
						preview.ReplaceEntryIdCollisionCount
					);
				},
				_view.PersonalVocabularyPresenter.UpdatePersonalVocabularyControls,
				error =>
				{
					Debug.LogWarning("Personal vocabulary import preview failed: " + error);
					_view.Root.Q<Label>("personalVocabularyTransferStatus").text =
						_view.T("personalVocabularyTransferPreviewError");
				}
			);
		}

		private async void ApplyPersonalVocabularyImport(PersonalVocabularyImportMode mode)
		{
			if (_view.Busy || _personalVocabularyImportPreview == null || PersonalVocabularyTransferService == null ||
				!_view.PersonalVocabularyPresenter.PersonalVocabularySession.CanWrite)
				return;

			await _view.RunBusyAsync(
				async () =>
				{
					var importedVocabulary =
						await PersonalVocabularyTransferService.ApplyImportAsync(_personalVocabularyImportPreview, mode);
					var personalVocabulary = _view.PersonalVocabularyPresenter.PersonalVocabularySession;
					personalVocabulary.AcceptVerifiedImport(importedVocabulary);
					bool planStepsDropped = _view.Session.UpdatePersonalVocabularyEntries(personalVocabulary.Entries);
					_personalVocabularyImportPreview = null;
					ShowPersonalVocabularyTransferPanel(false);
					_view.Show(EverydayUi.personalVocabularyList, true);
					_view.L(EverydayUi.personalVocabularyStatus).text = _view.T(mode == PersonalVocabularyImportMode.Merge
						? "personalVocabularyTransferMergeDone"
						: "personalVocabularyTransferReplaceDone") +
						(planStepsDropped ? " " + _view.T("personalVocabularyPlanStepsDropped") : string.Empty);
					_view.PersonalVocabularyPresenter.RenderPersonalVocabulary();
				},
				_view.PersonalVocabularyPresenter.UpdatePersonalVocabularyControls,
				error =>
				{
					Debug.LogWarning("Personal vocabulary import failed: " + error);
					_view.Root.Q<Label>("personalVocabularyTransferStatus").text =
						_view.T("personalVocabularyTransferApplyError");
				}
			);
		}

		private void CopyPersonalVocabularyExport()
		{
			if (_view.Busy || !_personalVocabularyTransferExport)
				return;

			GUIUtility.systemCopyBuffer = _view.Root.Q<TextField>("personalVocabularyTransferJson").value;
			_view.Root.Q<Label>("personalVocabularyTransferStatus").text = _view.T("personalVocabularyTransferCopied");
		}

		private void OnPersonalVocabularyImportTextChanged(ChangeEvent<string> evt)
		{
			if (_personalVocabularyTransferExport)
				return;

			if (_personalVocabularyImportPreview != null)
			{
				_personalVocabularyImportPreview = null;
				_view.Root.Q<Label>("personalVocabularyTransferStatus").text = string.Empty;
			}

			UpdatePersonalVocabularyTransferControls();
		}

		internal void ClosePersonalVocabularyTransfer()
		{
			if (_view.Busy)
				return;

			_personalVocabularyImportPreview = null;
			ShowPersonalVocabularyTransferPanel(false);
			_view.Show(EverydayUi.personalVocabularyList, true);
			_view.PersonalVocabularyPresenter.RenderPersonalVocabulary();
		}

		internal bool IsPersonalVocabularyTransferPanelOpen() =>
			!_view.Root.Q("personalVocabularyTransferPanel").ClassListContains(EverydayView.Hidden);

		internal void ShowPersonalVocabularyTransferPanel(bool visible) =>
			_view.Root.Q("personalVocabularyTransferPanel").EnableInClassList(EverydayView.Hidden, !visible);

		internal void UpdatePersonalVocabularyTransferControls()
		{
			bool writable = _view.PersonalVocabularyPresenter.PersonalVocabularySession.CanWrite && !_view.Busy &&
				PersonalVocabularyTransferService != null;
			bool panelOpen = IsPersonalVocabularyTransferPanelOpen();
			bool hasPreview = !_personalVocabularyTransferExport && _personalVocabularyImportPreview != null;
			_view.B("personalVocabularyExport").SetEnabled(writable);
			_view.B("personalVocabularyImport").SetEnabled(writable);
			_view.B("personalVocabularyTransferCopy").SetEnabled(panelOpen && _personalVocabularyTransferExport &&
				!_view.Busy);
			_view.B("personalVocabularyTransferPreview").SetEnabled(panelOpen && !_personalVocabularyTransferExport &&
				writable &&
				!string.IsNullOrWhiteSpace(_view.Root.Q<TextField>("personalVocabularyTransferJson").value));
			_view.B("personalVocabularyTransferMerge").SetEnabled(hasPreview && writable);
			_view.B("personalVocabularyTransferReplace").SetEnabled(hasPreview && writable);
			_view.B("personalVocabularyTransferClose").SetEnabled(!_view.Busy);
			_view.Root.Q<TextField>("personalVocabularyTransferJson").SetEnabled(!_view.Busy &&
				!_personalVocabularyTransferExport && writable);
			_view.Show("personalVocabularyTransferCopy", panelOpen && _personalVocabularyTransferExport);
			_view.Show("personalVocabularyTransferPreview", panelOpen && !_personalVocabularyTransferExport);
			_view.Show("personalVocabularyTransferActions", hasPreview);
			_view.Show("personalVocabularyTransferMerge", hasPreview);
			_view.Show("personalVocabularyTransferReplace", hasPreview);
			_view.PersonalVocabularyPresenter.RenderBack();
		}
	}
}