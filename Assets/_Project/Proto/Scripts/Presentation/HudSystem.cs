using EcsWebinar.Proto.Assets._Project.Proto.Scripts.Selection;
using EcsWebinar.Proto.Core;
using EcsWebinar.Proto.Movement;
using EcsWebinar.Proto.Steps;
using EcsWebinar.Proto.UnitLifecycle;
using EcsWebinar.Shared;
using EcsWebinar.Shared.UI;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using System;

namespace EcsWebinar.Proto.Presentation
{
    // Show каждый кадр: виджет сам отсекает неизменившиеся значения.
    public sealed class HudSystem : IProtoRunSystem
    {
        [DI] private readonly CoreAspect core = default;
        [DI] private readonly MovementAspect move = default;
        [DI] private readonly StepsAspect steps = default;
        [DI] private readonly SelectionAspect selection = default;
        [DI] private readonly IUnitStatusView statusView = default;
        [DI] private readonly ISpeedControlView speedView = default;
        [DI] private readonly UnitViewPool unitViewPool = default;

        [DI] private readonly ProtoIt playerIt = new(It.Inc<PlayerUnit, Position, StepCounter, MoveSpeed>());

        public void Run()
        {
            bool moving = false;
            float left = 0;
            int movingCount = 0;
            int selectedCount = 0;
            int stepsCount = 0;
            float totalSpeed = 0;
            foreach (var e in playerIt)
            {
                if (move.MovePathPool.Has(e))
                {
                    moving = true;
                    movingCount++;
                    left += RemainingDistance(e);
                    stepsCount += steps.StepCounterPool.Get(e).Value;
                    totalSpeed += move.MoveSpeedPool.Get(e).Value;
                }
                if (selection.SelectedPool.Has(e))
                    selectedCount++;
            }
            statusView.Show(moving, movingCount == 0 ? left : left/movingCount, movingCount, selectedCount, stepsCount, unitViewPool.LeftCount);
            speedView.ShowSpeed(movingCount == 0 ? 0 : totalSpeed/movingCount);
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
