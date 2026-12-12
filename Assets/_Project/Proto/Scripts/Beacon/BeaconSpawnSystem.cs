using EcsWebinar.Proto.Core;
using EcsWebinar.Shared;
using EcsWebinar.Shared.Beacon;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace EcsWebinar.Proto.Beacon
{
    // Сущности не пулим: NewEntity переиспользует номер и ячейки удалённых — мусора нет.
    public sealed class BeaconSpawnSystem : IProtoRunSystem
    {
        [DI] private readonly CoreAspect core = default;
        [DI] private readonly BeaconAspect beacon = default;
        [DI] private readonly PointerInput pointer = default;
        [DI] private readonly BeaconConfig config = default;

        public void Run()
        {
            if (!pointer.TryGetPlacementClick(out var point))
                return;

            core.PositionPool.NewEntity(out var e).Value = point;
            beacon.LifetimePool.Add(e).Remaining = config.Lifetime;
        }
    }
}
