using EcsWebinar.Proto.Core;
using EcsWebinar.Proto.Movement;
using EcsWebinar.Shared;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace EcsWebinar.Proto.Presentation
{
    // Метка — по событиям: приказ принят — в конце пути (NavMesh мог сдвинуть точку клика),
    // Arrived / StopOrder — спрятать. Сначала прячем: «Стоп» и новый клик в одном кадре оставят метку.
    public sealed class ClickMarkerSystem : IProtoRunSystem
    {
        [DI] private readonly MovementAspect move = default;
        [DI] private readonly ClickMarker marker = default;

        [DI] private readonly ProtoIt arrivedIt = new(It.Inc<PlayerUnit, Arrived>());
        [DI] private readonly ProtoIt stoppedIt = new(It.Inc<PlayerUnit, StopOrder>());
        [DI] private readonly ProtoIt orderedIt = new(It.Inc<PlayerUnit, MoveOrder, MovePath>());

        public void Run()
        {
            foreach (var _ in arrivedIt)
                marker.Hide();
            foreach (var _ in stoppedIt)
                marker.Hide();

            foreach (var e in orderedIt)
            {
                ref var path = ref move.MovePathPool.Get(e);
                marker.Show(path.Corners[path.Count - 1]);
            }
        }
    }
}
