using EcsWebinar.Proto.Core;
using EcsWebinar.Shared;
using EcsWebinar.Shared.Beacon;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using System.Reflection;
using UnityEngine;
using static UnityEngine.UI.CanvasScaler;

namespace EcsWebinar.Proto.Assets._Project.Proto.Scripts.Selection
{
    public sealed class SelectionSystem : IProtoRunSystem
    {
        private const double _unitDistThreshold = 5; //TODO: put this in configs 

        [DI] private readonly ProtoIt playerIt = new(It.Inc<Position, PlayerUnit>());
        [DI] private readonly CoreAspect core = default;

        [DI] private readonly PointerInput pointer = default;
        [DI] private readonly SelectionAspect selection = default;
        public void Run()
        {
            if (!pointer.TryGetGroundGesture(out var groundGesture))
                return;
            foreach (var el in selection.SelectedPool)
                selection.SelectedPool.Del(el);
            if (groundGesture.IsDrag) //TODO
            {
                foreach (var e in playerIt)
                {

                }
            }
            else
            {
                double min = _unitDistThreshold;
                ProtoEntity closestUnit = default;
                bool found = false;
                foreach (var e in playerIt)
                {
                    var distance = (core.PositionPool.Get(e).Value - groundGesture.Start).magnitude;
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
        }
    }
}
