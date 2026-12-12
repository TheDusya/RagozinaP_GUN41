using EcsWebinar.Proto.Core;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace EcsWebinar.Proto.Movement
{
    // Ядро про движение не знает — фича сама навешивает свои компоненты.
    public sealed class MovementInitSystem : IProtoInitSystem
    {
        [DI] private readonly CoreAspect core = default;
        [DI] private readonly MovementAspect move = default;
        [DI] private readonly ProtoIt unitIt = new(It.Inc<PlayerUnit, UnitViewRef>());

        public void Init(IProtoSystems systems)
        {
            foreach (var e in unitIt)
            {
                move.MoveSpeedPool.Add(e).Value = core.ViewPool.Get(e).Value.MoveSpeed;
                move.VelocityPool.Add(e);
            }
        }
    }
}
