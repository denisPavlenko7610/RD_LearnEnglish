using System;
using LearnEnglish.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	public sealed partial class EverydayView
	{
		private PersonalVocabularyTransferService _personalVocabularyTransfer;
		private PersonalVocabularyImportPreview _personalVocabularyImportPreview;
		private bool _personalVocabularyTransferExport;

		private void BindPersonalVocabularyTransfer()
		{
			B("personalVocabularyExport").text = T("personalVocabularyExport");
			B("personalVocabularyExport").clicked += ExportPersonalVocabulary;
			B("personalVocabularyImport").text = T("personalVocabularyImport");
			B("personalVocabularyImport").clicked += OpenPersonalVocabularyImport;
			B("personalVocabularyTransferCopy").text = T("personalVocabularyTransferCopy");
			B("personalVocabularyTransferCopy").clicked += CopyPersonalVocabularyExport;
			B("personalVocabularyTransferPreview").text = T("personalVocabularyTransferPreviewButton");
			B("personalVocabularyTransferPreview").clicked += PreviewPersonalVocabularyImport;
			B("personalVocabularyTransferMerge").clicked += () =>
				ApplyPersonalVocabularyImport(PersonalVocabularyImportMode.Merge);
			B("personalVocabularyTransferReplace").clicked += () =>
				ApplyPersonalVocabularyImport(PersonalVocabularyImportMode.Replace);
			B("personalVocabularyTransferClose").text = T("personalVocabularyTransferClose");
			B("personalVocabularyTransferClose").clicked += ClosePersonalVocabularyTransfer;
			L("personalVocabularyTransferTitle").text = T("personalVocabularyTransferTitle");
			_root.Q<TextField>("personalVocabularyTransferJson").RegisterValueChangedCallback(OnPersonalVocabularyImportTextChanged);
		}

		private void OpenPersonalVocabularyImport()
		{
			if (_busy || !_personalVocabulary.CanWrite || _personalVocabularyTransfer == null)
				return;

			OpenPersonalVocabularyTransferPanel(false, string.Empty);
			_root.Q<Label>("personalVocabularyTransferStatus").text = string.Empty;
		}

		private async void ExportPersonalVocabulary()
		{
			if (_busy || !_personalVocabulary.CanWrite || _personalVocabularyTransfer == null)
				return;

			_busy = true;
			UpdatePersonalVocabularyControls();
			try
			{
				string json = await _personalVocabularyTransfer.ExportAsync();
				OpenPersonalVocabularyTransferPanel(true, json);
				_root.Q<Label>("personalVocabularyTransferStatus").text = T("personalVocabularyTransferExportReady");
			}
			catch (Exception error)
			{
				Debug.LogWarning("Personal vocabulary export failed: " + error.Message);
				L(Ui.personalVocabularyStatus).text = T("personalVocabularyTransferUnavailable");
			}
			finally
			{
				if (this)
				{
					_busy = false;
					UpdatePersonalVocabularyControls();
				}
			}
		}

		private void OpenPersonalVocabularyTransferPanel(bool isExport, string json)
		{
			_personalVocabularyTransferExport = isExport;
			_personalVocabularyImportPreview = null;
			Show(Ui.personalVocabularyList, false);
			Show(Ui.personalEntryForm, false);
			Show(Ui.personalDeleteConfirmation, false);
			ShowPersonalVocabularyTransferPanel(true);
			L("personalVocabularyTransferTitle").text = T(isExport
				? "personalVocabularyTransferExportTitle"
				: "personalVocabularyTransferImportTitle");
			L("personalVocabularyTransferNote").text = T(isExport
				? "personalVocabularyTransferExportNote"
				: "personalVocabularyTransferImportNote");
			var jsonField = _root.Q<TextField>("personalVocabularyTransferJson");
			jsonField.label = T(isExport ? "personalVocabularyTransferExportJson" : "personalVocabularyTransferImportJson");
			jsonField.isReadOnly = isExport;
			jsonField.value = json ?? string.Empty;
			_root.Q<Label>("personalVocabularyTransferStatus").text = string.Empty;
			UpdatePersonalVocabularyTransferControls();
		}

		private async void PreviewPersonalVocabularyImport()
		{
			if (_busy || _personalVocabularyTransferExport || _personalVocabularyTransfer == null ||
				string.IsNullOrWhiteSpace(_root.Q<TextField>("personalVocabularyTransferJson").value))
				return;

			_busy = true;
			_personalVocabularyImportPreview = null;
			UpdatePersonalVocabularyControls();
			try
			{
				_personalVocabularyImportPreview = await _personalVocabularyTransfer.PreviewImportAsync(
					_root.Q<TextField>("personalVocabularyTransferJson").value
				);
				var preview = _personalVocabularyImportPreview;
				B("personalVocabularyTransferMerge").text = T("personalVocabularyTransferMerge", preview.MergeEntryCount);
				B("personalVocabularyTransferReplace").text = T("personalVocabularyTransferReplace", preview.ReplaceEntryCount);
				_root.Q<Label>("personalVocabularyTransferStatus").text = T(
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
			}
			catch (Exception error)
			{
				Debug.LogWarning("Personal vocabulary import preview failed: " + error.Message);
				_root.Q<Label>("personalVocabularyTransferStatus").text = T("personalVocabularyTransferPreviewError");
			}
			finally
			{
				if (this)
				{
					_busy = false;
					UpdatePersonalVocabularyControls();
				}
			}
		}

		private async void ApplyPersonalVocabularyImport(PersonalVocabularyImportMode mode)
		{
			if (_busy || _personalVocabularyImportPreview == null || _personalVocabularyTransfer == null ||
				!_personalVocabulary.CanWrite)
				return;

			_busy = true;
			UpdatePersonalVocabularyControls();
			try
			{
				var importedVocabulary = await _personalVocabularyTransfer.ApplyImportAsync(_personalVocabularyImportPreview, mode);
				_personalVocabulary.AcceptVerifiedImport(importedVocabulary);
				_session.UpdatePersonalVocabularyEntries(_personalVocabulary.Entries);
				_personalVocabularyImportPreview = null;
				ShowPersonalVocabularyTransferPanel(false);
				Show(Ui.personalVocabularyList, true);
				L(Ui.personalVocabularyStatus).text = T(mode == PersonalVocabularyImportMode.Merge
					? "personalVocabularyTransferMergeDone"
					: "personalVocabularyTransferReplaceDone");
				RenderPersonalVocabulary();
			}
			catch (Exception error)
			{
				Debug.LogWarning("Personal vocabulary import failed: " + error.Message);
				_root.Q<Label>("personalVocabularyTransferStatus").text = T("personalVocabularyTransferApplyError");
			}
			finally
			{
				if (this)
				{
					_busy = false;
					UpdatePersonalVocabularyControls();
				}
			}
		}

		private void CopyPersonalVocabularyExport()
		{
			if (_busy || !_personalVocabularyTransferExport)
				return;

			GUIUtility.systemCopyBuffer = _root.Q<TextField>("personalVocabularyTransferJson").value;
			_root.Q<Label>("personalVocabularyTransferStatus").text = T("personalVocabularyTransferCopied");
		}

		private void OnPersonalVocabularyImportTextChanged(ChangeEvent<string> evt)
		{
			if (_personalVocabularyTransferExport)
				return;

			if (_personalVocabularyImportPreview != null)
			{
				_personalVocabularyImportPreview = null;
				_root.Q<Label>("personalVocabularyTransferStatus").text = string.Empty;
			}

			UpdatePersonalVocabularyTransferControls();
		}

		private void ClosePersonalVocabularyTransfer()
		{
			if (_busy)
				return;

			_personalVocabularyImportPreview = null;
			ShowPersonalVocabularyTransferPanel(false);
			Show(Ui.personalVocabularyList, true);
			RenderPersonalVocabulary();
		}

		private bool IsPersonalVocabularyTransferPanelOpen() =>
			!_root.Q("personalVocabularyTransferPanel").ClassListContains(Hidden);

		private void ShowPersonalVocabularyTransferPanel(bool visible) =>
			_root.Q("personalVocabularyTransferPanel").EnableInClassList(Hidden, !visible);

		private void UpdatePersonalVocabularyTransferControls()
		{
			bool writable = _personalVocabulary.CanWrite && !_busy && _personalVocabularyTransfer != null;
			bool panelOpen = IsPersonalVocabularyTransferPanelOpen();
			bool hasPreview = !_personalVocabularyTransferExport && _personalVocabularyImportPreview != null;
			B("personalVocabularyExport").SetEnabled(writable);
			B("personalVocabularyImport").SetEnabled(writable);
			B("personalVocabularyTransferCopy").SetEnabled(panelOpen && _personalVocabularyTransferExport && !_busy);
			B("personalVocabularyTransferPreview").SetEnabled(panelOpen && !_personalVocabularyTransferExport && writable &&
				!string.IsNullOrWhiteSpace(_root.Q<TextField>("personalVocabularyTransferJson").value));
			B("personalVocabularyTransferMerge").SetEnabled(hasPreview && writable);
			B("personalVocabularyTransferReplace").SetEnabled(hasPreview && writable);
			B("personalVocabularyTransferClose").SetEnabled(!_busy);
			_root.Q<TextField>("personalVocabularyTransferJson").SetEnabled(!_busy && !_personalVocabularyTransferExport && writable);
			Show("personalVocabularyTransferCopy", panelOpen && _personalVocabularyTransferExport);
			Show("personalVocabularyTransferPreview", panelOpen && !_personalVocabularyTransferExport);
			Show("personalVocabularyTransferActions", hasPreview);
			Show("personalVocabularyTransferMerge", hasPreview);
			Show("personalVocabularyTransferReplace", hasPreview);
		}
	}
}