using EcsWebinar.Proto.Core;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace EcsWebinar.Proto.Steps
{
    public sealed class StepsInitSystem : IProtoInitSystem
    {
        [DI] private readonly StepsAspect steps = default;
        [DI] private readonly ProtoIt unitIt = new(It.Inc<PlayerUnit>());

        public void Init(IProtoSystems systems)
        {
            foreach (var e in unitIt)
            {
                steps.StepCounterPool.Add(e);
            }
        }
    }
}
