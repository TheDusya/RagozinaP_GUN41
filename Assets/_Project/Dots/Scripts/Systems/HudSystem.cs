using EcsWebinar.Shared;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace EcsWebinar.Dots.Systems
{
    [UpdateInGroup(typeof(PresentationSystemGroup))]
    [UpdateAfter(typeof(UnitViewSyncSystem))]
    public partial class HudSystem : SystemBase
    {
        protected override void OnCreate()
        {
            RequireForUpdate<StatusViewRef>();
            RequireForUpdate<SpeedViewRef>();
        }

        protected override void OnUpdate()
        {
            var statusView = SystemAPI.ManagedAPI.GetSingleton<StatusViewRef>().Value;
            var speedView = SystemAPI.ManagedAPI.GetSingleton<SpeedViewRef>().Value;

            foreach (var (transform, state, path, steps, speed, moving) in SystemAPI
                         .Query<RefRO<LocalTransform>, RefRO<PathState>, DynamicBuffer<PathPoint>,
                             RefRO<StepCounter>, RefRO<MoveSpeed>, EnabledRefRO<Moving>>()
                         .WithAll<PlayerUnit>()
                         .WithOptions(EntityQueryOptions.IgnoreComponentEnabledState))
            {
                var isMoving = moving.ValueRO;
                var left = isMoving ? RemainingDistance(transform.ValueRO.Position, state.ValueRO.Index, path) : 0f;
                //statusView.Show(isMoving, left, steps.ValueRO.Value); //not now
                speedView.ShowSpeed(speed.ValueRO.Value);
            }
        }

        private static float RemainingDistance(float3 position, int index, DynamicBuffer<PathPoint> path)
        {
            if (path.Length == 0)
                return 0f;

            var sum = PathService.FlatDistance(position, path[index].Value);
            for (var i = index + 1; i < path.Length; i++)
            {
                sum += PathService.FlatDistance(path[i - 1].Value, path[i].Value);
            }
            return sum;
        }
    }
}
