using Unity.Entities;
using Unity.Transforms;

namespace EcsWebinar.Dots.Systems
{
    // Managed: читает ввод сцены. Создание сущности — структурное изменение, поэтому оно
    // в начале симуляции, на главном потоке, до того как стартуют задачи.
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateAfter(typeof(PlayerInputSystem))]
    public partial class BeaconSpawnSystem : SystemBase
    {
        protected override void OnCreate()
        {
            RequireForUpdate<PointerRef>();
            RequireForUpdate<BeaconSettings>();
        }

        protected override void OnUpdate()
        {
            var pointer = SystemAPI.ManagedAPI.GetSingleton<PointerRef>().Value;
            if (!pointer.TryGetPlacementClick(out var point))
                return;

            var settings = SystemAPI.GetSingleton<BeaconSettings>();
            var beacon = EntityManager.CreateEntity(typeof(LocalTransform), typeof(BeaconLifetime));
            EntityManager.SetName(beacon, "Beacon");
            EntityManager.SetComponentData(beacon, LocalTransform.FromPosition(point));
            EntityManager.SetComponentData(beacon, new BeaconLifetime { Remaining = settings.Lifetime });
        }
    }
}
