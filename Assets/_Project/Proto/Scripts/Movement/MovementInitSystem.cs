using EcsWebinar.Proto.Beacon;
using EcsWebinar.Proto.Core;
using EcsWebinar.Proto.UnitLifecycle;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace EcsWebinar.Proto.Movement
{
    // Ядро про движение не знает — фича сама навешивает свои компоненты.
    public sealed class MovementInitSystem : IProtoRunSystem
    {
        [DI] private readonly CoreAspect core = default;
        [DI] private readonly MovementAspect move = default;
        [DI] private readonly ProtoItExc newUnitsIt = new(It.Inc<PlayerUnit, UnitViewRef>(), It.Exc<MoveSpeed>());

        public void Run()
        {
            foreach (var e in newUnitsIt)
                InitEntity(e);
        }
        private void InitEntity(ProtoEntity e)
        {
            move.MoveSpeedPool.Add(e).Value = core.ViewPool.Get(e).Value.MoveSpeed;
            move.VelocityPool.Add(e);
        }
    }
}
