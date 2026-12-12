using EcsWebinar.Proto.Core;
using EcsWebinar.Proto.Movement;
using EcsWebinar.Proto.Steps;
using EcsWebinar.Shared;
using EcsWebinar.Shared.UI;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace EcsWebinar.Proto.Presentation
{
    // Show каждый кадр: виджет сам отсекает неизменившиеся значения.
    public sealed class HudSystem : IProtoRunSystem
    {
        [DI] private readonly CoreAspect core = default;
        [DI] private readonly MovementAspect move = default;
        [DI] private readonly StepsAspect steps = default;
        [DI] private readonly IUnitStatusView statusView = default;
        [DI] private readonly ISpeedControlView speedView = default;

        [DI] private readonly ProtoIt playerIt = new(It.Inc<PlayerUnit, Position, StepCounter, MoveSpeed>());

        public void Run()
        {
            foreach (var e in playerIt)
            {
                var moving = move.MovePathPool.Has(e);
                var left = moving ? RemainingDistance(e) : 0f;
                statusView.Show(moving, left, steps.StepCounterPool.Get(e).Value);
                speedView.ShowSpeed(move.MoveSpeedPool.Get(e).Value);
            }
        }

        private float RemainingDistance(ProtoEntity e)
        {
            ref var path = ref move.MovePathPool.Get(e);
            var position = core.PositionPool.Get(e).Value;
            var sum = PathService.FlatDistance(position, path.Corners[path.Index]);
            for (var i = path.Index + 1; i < path.Count; i++)
            {
                sum += PathService.FlatDistance(path.Corners[i - 1], path.Corners[i]);
            }
            return sum;
        }
    }
}
