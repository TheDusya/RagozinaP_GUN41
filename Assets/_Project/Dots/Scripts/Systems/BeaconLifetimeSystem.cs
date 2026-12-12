using Unity.Burst;
using Unity.Entities;

namespace EcsWebinar.Dots.Systems
{
    // Удалять сущность посреди перебора нельзя: команда уходит в EntityCommandBuffer
    // и выполнится разом в конце симуляции.
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [BurstCompile]
    public partial struct BeaconLifetimeSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<EndSimulationEntityCommandBufferSystem.Singleton>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var dt = SystemAPI.Time.DeltaTime;
            var commands = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>()
                .CreateCommandBuffer(state.WorldUnmanaged);

            foreach (var (lifetime, entity) in SystemAPI.Query<RefRW<BeaconLifetime>>().WithEntityAccess())
            {
                lifetime.ValueRW.Remaining -= dt;
                if (lifetime.ValueRO.Remaining <= 0f)
                    commands.DestroyEntity(entity);
            }
        }
    }
}
