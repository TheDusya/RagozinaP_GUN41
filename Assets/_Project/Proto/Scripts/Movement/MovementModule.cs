using EcsWebinar.Proto.Beacon;
using EcsWebinar.Proto.Core;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using System;
using static EcsWebinar.Proto.Assets._Project.Proto.Scripts.UnitLifecycle.UnitLifecycleComponents;

namespace EcsWebinar.Proto.Movement
{
    public sealed class MovementAspect : ProtoAspectInject
    {
        public ProtoPool<MoveSpeed> MoveSpeedPool;
        public ProtoPool<Velocity> VelocityPool;
        public ProtoPool<MovePath> MovePathPool;

        public ProtoPool<MoveOrder> MoveOrderPool;
        public ProtoPool<StopOrder> StopOrderPool;
        public ProtoPool<Arrived> ArrivedPool;
    }

    public sealed class MovementModule : IProtoModule
    {
        public void Init(IProtoSystems systems)
        {
            systems
                .AddSystem(new MovementInitSystem(), FramePoint.Simulation)
                .AddSystem(new PlayerInputSystem(), FramePoint.Simulation)
                .AddSystem(new OrderSystem(), FramePoint.Simulation)
                .AddSystem(new MovementSystem(), FramePoint.Simulation)
                // Cleanup — после презентеров: они успевают прочитать события этого кадра.
                .DelHere<MoveOrder>(default, FramePoint.Cleanup)
                .DelHere<StopOrder>(default, FramePoint.Cleanup)
                .DelHere<Arrived>(default, FramePoint.Cleanup);
        }

        public IProtoAspect[] Aspects() => new IProtoAspect[] { new MovementAspect() };

        public Type[] Dependencies() => new[] { typeof(CoreModule) };
    }
}
