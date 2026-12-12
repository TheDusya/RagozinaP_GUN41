using System;
using EcsWebinar.Proto.Core;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace EcsWebinar.Proto.Steps
{
    public sealed class StepsAspect : ProtoAspectInject
    {
        public ProtoPool<StepCounter> StepCounterPool;
        public ProtoPool<FootstepEvent> FootstepPool;
    }

    public sealed class StepsModule : IProtoModule
    {
        public void Init(IProtoSystems systems)
        {
            systems
                .AddSystem(new StepsInitSystem(), FramePoint.Simulation)
                .AddSystem(new FootstepSystem(), FramePoint.Simulation)
                .DelHere<FootstepEvent>(default, FramePoint.Cleanup);
        }

        public IProtoAspect[] Aspects() => new IProtoAspect[] { new StepsAspect() };

        public Type[] Dependencies() => new[] { typeof(CoreModule) };
    }
}
