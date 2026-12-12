using EcsWebinar.Proto.Core;
using EcsWebinar.Proto.Movement;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace EcsWebinar.Proto.Presentation
{
    // Единственное место, где трогаем Transform и Animator. Animator получает число, а не команду:
    // состояние анимации выводится из данных.
    public sealed class ViewSyncSystem : IProtoRunSystem
    {
        [DI] private readonly CoreAspect core = default;
        [DI] private readonly MovementAspect move = default;
        [DI] private readonly ProtoIt viewIt = new(It.Inc<UnitViewRef, Position, Rotation, Velocity>());

        public void Run()
        {
            foreach (var e in viewIt)
            {
                var view = core.ViewPool.Get(e).Value;
                view.transform.SetPositionAndRotation(
                    core.PositionPool.Get(e).Value,
                    core.RotationPool.Get(e).Value);

                view.Animator.SetSpeed(move.VelocityPool.Get(e).Value);
            }
        }
    }
}
