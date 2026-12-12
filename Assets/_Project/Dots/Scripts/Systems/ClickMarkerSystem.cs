using Unity.Entities;

namespace EcsWebinar.Dots.Systems
{
    // Метка — по состоянию: Moving включён — в конце пути (NavMesh мог сдвинуть точку клика).
    // Событий-компонентов в DOTS избегаем: это лишние биты или архетипы.
    [UpdateInGroup(typeof(PresentationSystemGroup))]
    [UpdateAfter(typeof(UnitViewSyncSystem))]
    public partial class ClickMarkerSystem : SystemBase
    {
        protected override void OnCreate()
        {
            RequireForUpdate<MarkerRef>();
        }

        protected override void OnUpdate()
        {
            var marker = SystemAPI.ManagedAPI.GetSingleton<MarkerRef>().Value;

            foreach (var (path, moving) in SystemAPI
                         .Query<DynamicBuffer<PathPoint>, EnabledRefRO<Moving>>()
                         .WithAll<PlayerUnit>()
                         .WithOptions(EntityQueryOptions.IgnoreComponentEnabledState))
            {
                if (moving.ValueRO && path.Length > 0) marker.Show(path[^1].Value);
                else marker.Hide();
            }
        }
    }
}
