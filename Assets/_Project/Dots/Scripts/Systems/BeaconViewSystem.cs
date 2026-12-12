using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;

namespace EcsWebinar.Dots.Systems
{
    [UpdateInGroup(typeof(PresentationSystemGroup))]
    public partial class BeaconViewSystem : SystemBase
    {
        protected override void OnCreate()
        {
            RequireForUpdate<BeaconPoolRef>();
        }

        protected override void OnUpdate()
        {
            var pool = SystemAPI.ManagedAPI.GetSingleton<BeaconPoolRef>().Value;

            // Добавить или снять компонент посреди перебора нельзя — копим команды и выполняем после.
            var commands = new EntityCommandBuffer(Allocator.Temp);

            foreach (var (transform, entity) in SystemAPI.Query<RefRO<LocalTransform>>()
                         .WithAll<BeaconLifetime>()
                         .WithNone<BeaconViewHandle>()
                         .WithEntityAccess())
            {
                var handle = pool.Show(transform.ValueRO.Position);
                commands.AddComponent(entity, new BeaconViewHandle { Value = handle });
            }

            // Сущность уже удалена, остался только cleanup-компонент: вернуть вид и отпустить сущность.
            foreach (var (handle, entity) in SystemAPI.Query<RefRO<BeaconViewHandle>>()
                         .WithNone<BeaconLifetime>()
                         .WithEntityAccess())
            {
                pool.Hide(handle.ValueRO.Value);
                commands.RemoveComponent<BeaconViewHandle>(entity);
            }

            commands.Playback(EntityManager);
            commands.Dispose();
        }
    }
}
