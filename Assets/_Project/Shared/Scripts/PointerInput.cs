using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace EcsWebinar.Shared
{
    // Колбэк Input System приходит в любой момент кадра, поэтому он только кладёт клик в очередь:
    // ECS-система разбирает её в свой ход, и порядок задают системы, а не колбэк.
    public sealed class PointerInput : MonoBehaviour
    {
        [SerializeField] private Camera worldCamera;
        [SerializeField] private float maxDistance = 500f;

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

        private readonly Queue<Vector2> pendingClicks = new();
        private readonly Queue<Vector2> pendingRightClicks = new();
        private readonly List<RaycastResult> uiHits = new();
        private PointerEventData uiPointer;

        private void OnEnable()
        {
            clickAction.action.performed += OnClick;
            rightClickAction.action.performed += OnRightClick;
            clickAction.action.Enable();
            rightClickAction.action.Enable();
            pointAction.action.Enable();
        }

        private void OnDisable()
        {
            clickAction.action.performed -= OnClick;
            rightClickAction.action.performed -= OnRightClick;
            pendingClicks.Clear();
            pendingRightClicks.Clear();
        }

        // Click и RightClick — PassThrough: приходят и на нажатие, и на отпускание; берём нажатие.
        private void OnClick(InputAction.CallbackContext context)
        {
            Enqueue(context, pendingClicks);
        }

        private void OnRightClick(InputAction.CallbackContext context)
        {
            Enqueue(context, pendingRightClicks);
        }

        private void Enqueue(InputAction.CallbackContext context, Queue<Vector2> queue)
        {
            if (!context.ReadValueAsButton())
                return;

            queue.Enqueue(pointAction.action.ReadValue<Vector2>());
        }

        // Юнит один — важен последний клик, попавший в землю мимо HUD.
        public bool TryGetGroundClick(out Vector3 point)
        {
            return TryTakeGroundPoint(pendingClicks, out point);
        }

        public bool TryGetPlacementClick(out Vector3 point)
        {
            return TryTakePoint(pendingRightClicks, placementMask, minPlacementUp, out point);
        }

        private bool TryTakeGroundPoint(Queue<Vector2> queue, out Vector3 point)
        {
            return TryTakePoint(queue, groundMask, 0f, out point);
        }

        private bool TryTakePoint(Queue<Vector2> queue, LayerMask mask, float minUp, out Vector3 point)
        {
            point = default;
            var found = false;
            while (queue.Count > 0)
            {
                var screen = queue.Dequeue();
                if (IsOverUi(screen))
                    continue;

                var ray = worldCamera.ScreenPointToRay(screen);
                if (!Physics.Raycast(ray, out var hit, maxDistance, mask))
                    continue;

                if (hit.normal.y < minUp)
                    continue;

                point = hit.point;
                found = true;
            }

            return found;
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
