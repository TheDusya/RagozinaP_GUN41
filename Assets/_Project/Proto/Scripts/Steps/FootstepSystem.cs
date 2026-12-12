using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace EcsWebinar.Proto.Steps
{
    // Ссылка на юнита упакованная: если юнит уже удалён, TryUnpack вернёт false.
    public sealed class FootstepSystem : IProtoRunSystem
    {
        [DI] private readonly StepsAspect steps = default;
        [DI] private readonly ProtoIt footstepIt = new(It.Inc<FootstepEvent>());

        public void Run()
        {
            var world = steps.World();
            foreach (var ev in footstepIt)
            {
                var packed = steps.FootstepPool.Get(ev).Unit;
                if (!packed.TryUnpack(world, out var e) || !steps.StepCounterPool.Has(e))
                    continue;

                steps.StepCounterPool.Get(e).Value++;
            }
        }
    }
}
