using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace EcsWebinar.Proto.Beacon
{
    public sealed class BeaconLifetimeSystem : IProtoRunSystem
    {
        [DI] private readonly BeaconAspect beacon = default;
        [DI] private readonly ProtoItExc aliveIt = new(It.Inc<BeaconLifetime>(), It.Exc<Despawn>());

        public void Run()
        {
            var dt = Time.deltaTime;
            foreach (var e in aliveIt)
            {
                ref var lifetime = ref beacon.LifetimePool.Get(e);
                lifetime.Remaining -= dt;
                if (lifetime.Remaining <= 0f)
                    beacon.DespawnPool.Add(e);
            }
        }
    }
}
