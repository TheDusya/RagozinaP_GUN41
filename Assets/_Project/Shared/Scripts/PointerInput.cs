using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Device;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace EcsWebinar.Shared
{
    // Колбэк Input System приходит в любой момент кадра, поэтому он только кладёт клик в очередь:
    // ECS-система разбирает её в свой ход, и порядок задают системы, а не колбэк.
    public sealed class PointerInput : MonoBehaviour
    {
        [SerializeField] private Camera worldCamera;
        public Camera Camera { get => worldCamera; } //TODO: better
        [SerializeField] private float maxDistance = 500f;
        private static float dragThreshold = 15f;

        [Tooltip("Куда можно идти: луч проходит сквозь препятствия до земли, NavMesh сам подтянет точку к краю")]
        [SerializeField] private LayerMask groundMask;

        [Tooltip("Куда можно ставить: первая поверхность на пути луча — земля или крыша препятствия")]
        [SerializeField] private LayerMask placementMask;

        [Tooltip("Насколько поверхность должна смотреть вверх: круче — стенка, ставить нельзя")]
        [SerializeField, Range(0f, 1f)] private float minPlacementUp = 0.7f;

        // Действия карты UI: мышь, перо и касание сразу.
        [SerializeField] private InputActionReference clickAction;
        [SerializeField] private InputActionReference rightClickAction;
        [SerializeField] private InputActionReference pointAction;

        public class ScreenGesture
        {
            public readonly Vector2 Start;
            public Vector2 End;
            public bool IsDrag => (End - Start).magnitude > dragThreshold;
            public bool IsFinished;
            public ScreenGesture(Vector2 start, bool isUnfinished)
            {
                Start = start;
                End = start;
                IsFinished = !isUnfinished;
            }
            public void Finish(Vector2 end)
            {
                if (IsFinished)
                    Debug.LogError("Gesture was already finished!");
                End = end;
                IsFinished = true;
            }
        }
        
        public class GroundGesture
        {
            public readonly Vector3 Start;
            public readonly Vector3 End;
            public readonly bool IsDrag;

            public GroundGesture(Vector3 start, Vector3 end, bool isDrag)
            {
                Start = start;
                End = end;
                IsDrag = isDrag;
            }

            public GroundGesture(Vector3 start)
            {
                Start = start;
                End = start;
                IsDrag = false;
            }
        }

        private readonly Queue<ScreenGesture> pendingGesturesLeft = new();
        private readonly Queue<ScreenGesture> pendingGesturesRight = new();
        private readonly List<RaycastResult> uiHits = new();
        private PointerEventData uiPointer;

        private void OnEnable()
        {
            clickAction.action.performed += OnClickStart;
            clickAction.action.canceled += OnClickEnd;
            rightClickAction.action.performed += OnRightClick;
            clickAction.action.Enable();
            rightClickAction.action.Enable();
            pointAction.action.Enable();
        }

        private void OnDisable()
        {
            clickAction.action.performed -= OnClickStart;
            clickAction.action.canceled -= OnClickEnd;
            rightClickAction.action.performed -= OnRightClick;
            pendingGesturesLeft.Clear();
            pendingGesturesRight.Clear();
        }

        // Click и RightClick — PassThrough: приходят и на нажатие, и на отпускание; берём нажатие.
        private void OnClickStart(InputAction.CallbackContext context)
        {
            Enqueue(context, pendingGesturesLeft, true);
        }
        private void OnClickEnd(InputAction.CallbackContext context)
        {
            FinishGesture(context, pendingGesturesLeft);
        }
        
        private void OnRightClick(InputAction.CallbackContext context)
        {
            Enqueue(context, pendingGesturesRight, false);
        }

        private void Enqueue(InputAction.CallbackContext context, Queue<ScreenGesture> queue, bool isUnfinished)
        {
            if (!context.ReadValueAsButton())
                return;
            queue.Enqueue(new ScreenGesture(pointAction.action.ReadValue<Vector2>(), isUnfinished));
        }

        public void FinishGesture(InputAction.CallbackContext context, Queue<ScreenGesture> queue)
        {
            if (context.ReadValueAsButton())
                return;
            if (!queue.Any())
                return;
            queue.Last().Finish(pointAction.action.ReadValue<Vector2>());
            if (queue.Last().IsDrag)
                queue.Clear();
        }

        // Юнит один — важен последний клик, попавший в землю мимо HUD.
        public bool TryGetGroundGesture(out GroundGesture gesture) 
        {
            return TryTakeGroundGesture(pendingGesturesLeft, out gesture);
        }
        public bool TryPeekCurrentGesture(out ScreenGesture gesture)
        {
            gesture = default;
            if (pendingGesturesLeft.Count == 0) 
                return false;

            var last = pendingGesturesLeft.Last();
            if (last.IsFinished) 
                return false;

            last.End = pointAction.action.ReadValue<Vector2>();
            gesture = last;
            return true;
        }

        public bool TryGetRightClick(out Vector3 point)
        {
            point = default;
            if (!TryTakeGesture(pendingGesturesRight, placementMask, minPlacementUp, out var gesture))
                return false;
            else if (gesture.IsDrag)
                return false;
            else
            {
                point = gesture.Start;
                return true;
            }
        }
        private bool TryTakeGroundGesture(Queue<ScreenGesture> queue, out GroundGesture gesture)
        {
            return TryTakeGesture(queue, groundMask, 0f, out gesture);
        }
        private bool TryTakeGesture(Queue<ScreenGesture> queue, LayerMask mask, float minUp, out GroundGesture gesture)
        {
            gesture = default;
            var found = false;

            while (queue.Count > 0)
            {
                var screenGesture = queue.Peek();
                if (!screenGesture.IsFinished)
                    break;
                queue.Dequeue();
                if (!TryConvertToGround(screenGesture.Start, mask, minUp, out var hitPointStart))
                    continue;
                if (!screenGesture.IsDrag)
                    gesture = new GroundGesture(hitPointStart);
                else
                {
                    if (!TryConvertToGround(screenGesture.End, mask, minUp, out var hitPointEnd))
                        continue;
                    gesture = new GroundGesture(hitPointStart, hitPointEnd, true);
                }
                found = true;
            }
            return found;
        }

        private bool TryConvertToGround(Vector2 screenPoint, LayerMask mask, float minUp, out Vector3 hitPoint)
        {
            hitPoint = default;

            if (IsOverUi(screenPoint))
                return false;
            var ray = worldCamera.ScreenPointToRay(screenPoint);
            if (!Physics.Raycast(ray, out var hit, maxDistance, mask))
                return false;
            if (hit.normal.y < minUp)
                return false;
            hitPoint = hit.point;
            return true;
        }

        // Не в колбэке: внутри обработки событий Input System EventSystem отвечает неверно.
        private bool IsOverUi(Vector2 screen)
        {
            var eventSystem = EventSystem.current;
            if (eventSystem == null)
                return false;

            uiPointer ??= new PointerEventData(eventSystem);
            uiPointer.position = screen;
            eventSystem.RaycastAll(uiPointer, uiHits);
            return uiHits.Count > 0;
        }
    }
}
