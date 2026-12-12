using System;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace EcsWebinar.Proto.Core
{
    // Аспект — пулы одной фичи. Система берёт через [DI] только аспекты своих фич.
    public sealed class CoreAspect : ProtoAspectInject
    {
        public ProtoPool<Position> PositionPool;
        public ProtoPool<Rotation> RotationPool;
        public ProtoPool<PlayerUnit> PlayerUnitPool;
        public ProtoPool<UnitViewRef> ViewPool;
    }

    public sealed class CoreModule : IProtoModule
    {
        public void Init(IProtoSystems systems)
        {
            systems.AddSystem(new UnitSpawnSystem(), FramePoint.Simulation);
        }

        public IProtoAspect[] Aspects() => new IProtoAspect[] { new CoreAspect() };

        public Type[] Dependencies() => null;
    }
}
