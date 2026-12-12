using EcsWebinar.Shared;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace EcsWebinar.Dots.Systems
{
    // NavMesh — managed API главного потока, поэтому SystemBase без Burst.
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateAfter(typeof(PlayerInputSystem))]
    public partial class OrderSystem : SystemBase
    {
        private Vector3[] corners = new Vector3[PathService.InitialCornersCapacity];

        protected override void OnCreate()
        {
            RequireForUpdate<PathRef>();
        }

        protected override void OnUpdate()
        {
            var pathService = SystemAPI.ManagedAPI.GetSingleton<PathRef>().Value;

            foreach (var (stopOn, moving, velocity) in SystemAPI
                         .Query<EnabledRefRW<StopRequest>, EnabledRefRW<Moving>, RefRW<Velocity>>()
                         .WithOptions(EntityQueryOptions.IgnoreComponentEnabledState))
            {
                if (!stopOn.ValueRO)
                    continue;

                stopOn.ValueRW = false;
                moving.ValueRW = false;
                velocity.ValueRW.Value = 0f;
            }

            foreach (var (request, requestOn, moving, transform, state, path) in SystemAPI
                         .Query<RefRO<MoveRequest>, EnabledRefRW<MoveRequest>, EnabledRefRW<Moving>,
                             RefRO<LocalTransform>, RefRW<PathState>, DynamicBuffer<PathPoint>>()
                         .WithOptions(EntityQueryOptions.IgnoreComponentEnabledState))
            {
                if (!requestOn.ValueRO)
                    continue;

                requestOn.ValueRW = false;

                var count = pathService.Calculate(transform.ValueRO.Position, request.ValueRO.Point, ref corners);
                path.Clear();
                for (var i = 0; i < count; i++)
                    path.Add(new PathPoint { Value = corners[i] });
                state.ValueRW.Index = count > 1 ? 1 : 0; // угол 0 — там, где юнит стоит сейчас

                moving.ValueRW = count > 0;
                if (count == 0)
                    Debug.Log("[DOTS] точка вне NavMesh — приказ отменён");
            }
        }
    }
}
