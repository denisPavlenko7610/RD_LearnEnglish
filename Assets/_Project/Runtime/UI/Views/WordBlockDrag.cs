using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace LearnEnglish
{
	internal sealed class WordBlockDrag : PointerManipulator
	{
		private const float DragThreshold = 8f;
		private const string DraggingClass = "dragging";
		private const string DropTargetClass = "drop-target";
		private readonly VisualElement _dropArea;
		private readonly Action<Vector2> _dropped;
		private Vector2 _start;
		private int _pointerId;
		private bool _pressed;
		private bool _dragging;
		private bool _ignoreClick;

		internal WordBlockDrag(VisualElement dropArea, Action<Vector2> dropped)
		{
			_dropArea = dropArea;
			_dropped = dropped;
		}

		internal bool ConsumeClick()
		{
			bool ignored = _ignoreClick;
			_ignoreClick = false;
			return ignored;
		}

		protected override void RegisterCallbacksOnTarget()
		{
			target.RegisterCallback<PointerDownEvent>(OnDown, TrickleDown.TrickleDown);
			target.RegisterCallback<PointerMoveEvent>(OnMove, TrickleDown.TrickleDown);
			target.RegisterCallback<PointerUpEvent>(OnUp, TrickleDown.TrickleDown);
			target.RegisterCallback<PointerCancelEvent>(OnCancel, TrickleDown.TrickleDown);
			target.RegisterCallback<PointerCaptureOutEvent>(OnCaptureOut);
		}

		protected override void UnregisterCallbacksFromTarget()
		{
			target.UnregisterCallback<PointerDownEvent>(OnDown, TrickleDown.TrickleDown);
			target.UnregisterCallback<PointerMoveEvent>(OnMove, TrickleDown.TrickleDown);
			target.UnregisterCallback<PointerUpEvent>(OnUp, TrickleDown.TrickleDown);
			target.UnregisterCallback<PointerCancelEvent>(OnCancel, TrickleDown.TrickleDown);
			target.UnregisterCallback<PointerCaptureOutEvent>(OnCaptureOut);
		}

		private void OnDown(PointerDownEvent evt)
		{
			if (evt.button != 0 || _pressed || !target.enabledInHierarchy)
				return;

			_ignoreClick = false;
			_pressed = true;
			_pointerId = evt.pointerId;
			_start = evt.position;
		}

		private void OnMove(PointerMoveEvent evt)
		{
			if (!_pressed || evt.pointerId != _pointerId)
				return;

			evt.StopPropagation();
			Vector2 position = evt.position;
			Vector2 offset = position - _start;
			if (!_dragging && offset.magnitude < DragThreshold)
				return;

			_dragging = true;
			target.AddToClassList(DraggingClass);
			target.style.translate = new Translate(offset.x, offset.y);
			_dropArea.EnableInClassList(DropTargetClass, _dropArea.worldBound.Contains(position));
		}

		private void OnUp(PointerUpEvent evt)
		{
			if (!_pressed || evt.pointerId != _pointerId)
				return;

			bool dropped = _dragging;
			Reset();
			if (!dropped)
				return;

			_ignoreClick = true;
			_dropped(evt.position);
		}

		private void OnCancel(PointerCancelEvent _) => Reset();

		private void OnCaptureOut(PointerCaptureOutEvent _) => Reset();

		private void Reset()
		{
			_pressed = false;
			_dragging = false;
			target.style.translate = StyleKeyword.Null;
			target.RemoveFromClassList(DraggingClass);
			_dropArea.RemoveFromClassList(DropTargetClass);
		}
	}
}
