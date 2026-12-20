using EcsWebinar.Proto.Assets._Project.Proto.Scripts.Selection;
using EcsWebinar.Proto.Core;
using EcsWebinar.Shared;
using EcsWebinar.Shared.UI;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace EcsWebinar.Proto.Movement
{
    // Только ввод -> данные: что делать с запросом, решают другие системы.
    // Скорость — настройка игрока, пишем сразу: запрос-компонент был бы лишним звеном.
    public sealed class PlayerInputSystem : IProtoRunSystem
    {
        [DI] private readonly MovementAspect move = default;
        [DI] private readonly PointerInput pointer = default;
        [DI] private readonly IStopCommandView stopView = default;
        [DI] private readonly ISpeedControlView speedView = default;

        [DI] private readonly ProtoIt playerIt = new(It.Inc<PlayerUnit, MoveSpeed>());

        public void Run()
        {
            var clicked = pointer.TryGetRightClick(out var point);
            var stop = stopView.ConsumeStopClick();
            var speedChanged = speedView.TryConsumeSpeedChange(out var speed);

            foreach (var e in playerIt)
            {
                if (speedChanged)
                    move.MoveSpeedPool.Get(e).Value = speed;
                if (clicked)
                    move.MoveOrderPool.GetOrAdd(e).Point = point;
                if (stop)
                    move.StopOrderPool.GetOrAdd(e);
            }
        }
    }
}
