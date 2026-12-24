using EcsWebinar.Proto.Core;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace EcsWebinar.Proto.Steps
{
    public sealed class StepsInitSystem : IProtoRunSystem
    {
        [DI] private readonly StepsAspect steps = default;
        [DI] private readonly ProtoItExc unitIt = new(It.Inc<PlayerUnit>(), It.Exc<StepCounter>());

        public void Run()
        {
            foreach (var e in unitIt)
                steps.StepCounterPool.Add(e);
        }
    }
}
