using EcsWebinar.Proto.UnitLifecycle;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using System;
using static EcsWebinar.Proto.Assets._Project.Proto.Scripts.UnitLifecycle.UnitLifecycleComponents;

namespace EcsWebinar.Proto.Core
{
    // Аспект — пулы одной фичи. Система берёт через [DI] только аспекты своих фич.
    public sealed class CoreAspect : ProtoAspectInject
    {
        public ProtoPool<Position> PositionPool;
        public ProtoPool<Rotation> RotationPool;
        public ProtoPool<PlayerUnit> PlayerUnitPool;
        public ProtoPool<UnitViewRef> ViewPool;
        public ProtoPool<DespawnOrder> DespawnPool;
    }

    public sealed class CoreModule : IProtoModule
    {
        public void Init(IProtoSystems systems)
        {
            systems.AddSystem(new UnitSpawnSystem(), FramePoint.Simulation);
                //.DelHere<DespawnOrder>(default, FramePoint.Cleanup);
        }

        public IProtoAspect[] Aspects() => new IProtoAspect[] { new CoreAspect() };
        public Type[] Dependencies() => null;
    }
}
