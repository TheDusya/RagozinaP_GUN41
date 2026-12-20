using Unity.Entities;

namespace EcsWebinar.Dots.Systems
{
    // Только ввод -> данные: биты запросов и MoveSpeed. Что делать с запросом, решают другие системы.
    [UpdateInGroup(typeof(SimulationSystemGroup), OrderFirst = true)]
    public partial class PlayerInputSystem : SystemBase
    {
        protected override void OnCreate()
        {
            // Пока скоуп сцены не положил сервисы в мир, система спит.
            RequireForUpdate<PointerRef>();
            RequireForUpdate<StopViewRef>();
            RequireForUpdate<SpeedViewRef>();
        }

        protected override void OnUpdate()
        {
            var clicked = SystemAPI.ManagedAPI.GetSingleton<PointerRef>().Value.TryGetRightClick(out var point);
            var stop = SystemAPI.ManagedAPI.GetSingleton<StopViewRef>().Value.ConsumeStopClick();
            var speedView = SystemAPI.ManagedAPI.GetSingleton<SpeedViewRef>().Value;
            var speedChanged = speedView.TryConsumeSpeedChange(out var speed);
            if (!clicked && !stop && !speedChanged) 
                return;

            // IgnoreComponentEnabledState: биты сейчас выключены — мы их как раз и включаем.
            foreach (var (request, requestOn, stopOn, moveSpeed) in SystemAPI
                         .Query<RefRW<MoveRequest>, EnabledRefRW<MoveRequest>, EnabledRefRW<StopRequest>, RefRW<MoveSpeed>>()
                         .WithAll<PlayerUnit>()
                         .WithOptions(EntityQueryOptions.IgnoreComponentEnabledState))
            {
                if (speedChanged)
                    moveSpeed.ValueRW.Value = speed;
                if (stop)
                    stopOn.ValueRW = true;
                if (clicked)
                {
                    request.ValueRW.Point = point;
                    requestOn.ValueRW = true;
                }
            }
        }
    }
}
