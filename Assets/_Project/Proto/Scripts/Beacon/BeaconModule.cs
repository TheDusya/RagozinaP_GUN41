using System;
using EcsWebinar.Proto.Core;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace EcsWebinar.Proto.Beacon
{
    public sealed class BeaconAspect : ProtoAspectInject
    {
        public ProtoPool<BeaconLifetime> LifetimePool;
        public ProtoPool<BeaconView> ViewPool;
        public ProtoPool<Despawn> DespawnPool;
    }

    public sealed class BeaconModule : IProtoModule
    {
        public void Init(IProtoSystems systems)
        {
            systems
                .AddSystem(new BeaconSpawnSystem(), FramePoint.Simulation)
                .AddSystem(new BeaconLifetimeSystem(), FramePoint.Simulation)
                .AddSystem(new BeaconViewSystem(), FramePoint.Presentation);
        }

        public IProtoAspect[] Aspects() => new IProtoAspect[] { new BeaconAspect() };

        public Type[] Dependencies() => new[] { typeof(CoreModule) };
    }
}
