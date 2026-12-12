using EcsWebinar.Proto.Core;
using EcsWebinar.Shared.Beacon;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace EcsWebinar.Proto.Beacon
{
    // Вид берём из пула, когда сущность появилась, и возвращаем до её удаления —
    // иначе ключ вида пропадёт вместе с сущностью и GameObject «утечёт» из пула.
    public sealed class BeaconViewSystem : IProtoRunSystem
    {
        [DI] private readonly CoreAspect core = default;
        [DI] private readonly BeaconAspect beacon = default;
        [DI] private readonly BeaconViewPool viewPool = default;

        [DI] private readonly ProtoItExc newIt = new(It.Inc<BeaconLifetime, Position>(), It.Exc<BeaconView>());
        [DI] private readonly ProtoIt despawnIt = new(It.Inc<Despawn>());

        public void Run()
        {
            foreach (var e in newIt)
                beacon.ViewPool.Add(e).Handle = viewPool.Show(core.PositionPool.Get(e).Value);

            var world = beacon.World();
            foreach (var e in despawnIt)
            {
                if (beacon.ViewPool.Has(e))
                    viewPool.Hide(beacon.ViewPool.Get(e).Handle);

                world.DelEntity(e);
            }
        }
    }
}
