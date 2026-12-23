using EcsWebinar.Proto.Core;
using EcsWebinar.Shared;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace EcsWebinar.Proto.Assets._Project.Proto.Scripts.Selection
{
    public sealed class SelectionSystem : IProtoRunSystem
    {
        private const double _unitDistThreshold = 1; //TODO: put this in configs 

        [DI] private readonly ProtoIt playerIt = new(It.Inc<Position, PlayerUnit>());
        [DI] private readonly CoreAspect core = default;

        [DI] private readonly PointerInput pointer = default;
        [DI] private readonly SelectionAspect selection = default;
        [DI] private readonly SelectionBox selectionBox = default;
        public void Run()
        {
            if (pointer.TryPeekCurrentGesture(out var current) && current.IsDrag)
            {
                var rect = Rect.MinMaxRect(
                    Mathf.Min(current.Start.x, current.End.x),
                    Mathf.Min(current.Start.y, current.End.y),
                    Mathf.Max(current.Start.x, current.End.x),
                    Mathf.Max(current.Start.y, current.End.y));
                ApplyBoxSelection(rect);
            }
            else
            {
                selectionBox.Hide();
                if (!pointer.TryGetGroundGesture(out var groundGesture))
                    return;
                ClearSelection();
                HandleClickSelection(groundGesture.Start);
            }
        }

        private void ApplyBoxSelection(Rect rect)
        {
            selectionBox.Set(rect);
            var camera = pointer.Camera;
            if (camera == null)
            {
                Debug.LogError("No camera found!");
                return;
            }

            foreach (var e in playerIt)
            {
                var position = core.PositionPool.Get(e).Value;
                var screen = camera.WorldToScreenPoint(position);
                if (screen.z <= 0f)
                    continue;
                if (!rect.Contains(screen))
                    selection.SelectedPool.DelIfExists(e);
                else
                    selection.SelectedPool.GetOrAdd(e);
            }
        }

        private void HandleClickSelection(Vector3 point)
        {
            double min = _unitDistThreshold;
            ProtoEntity closestUnit = default;
            bool found = false;
            foreach (var e in playerIt)
            {
                var distance = (core.PositionPool.Get(e).Value - point).magnitude;
                if (distance < min)
                {
                    closestUnit = e;
                    min = distance;
                    found = true;
                }
            }
            if (found)
                selection.SelectedPool.Add(closestUnit);
        }

        private void ClearSelection()
        {
            var buffer = new System.Collections.Generic.List<ProtoEntity>();
            foreach (var e in selection.SelectedPool)
                buffer.Add(e);

            foreach (var e in buffer)
                selection.SelectedPool.Del(e);
        }
    }
}
