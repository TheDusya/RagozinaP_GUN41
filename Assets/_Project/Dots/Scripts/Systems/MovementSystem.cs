using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace EcsWebinar.Dots.Systems
{
    // Только данные, без GameObject — поэтому ISystem + Burst + параллельная задача.
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateAfter(typeof(OrderSystem))]
    [BurstCompile]
    public partial struct MovementSystem : ISystem
    {
        private const float TurnSpeed = 720f;  // градусов в секунду

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var dt = SystemAPI.Time.DeltaTime;
            // state.Dependency: системы, читающие LocalTransform, дождутся этой задачи автоматически.
            state.Dependency = new MoveJob
            {
                Dt = dt,
                MaxTurn = math.radians(TurnSpeed) * dt
            }.ScheduleParallel(state.Dependency);
        }

        // EnabledRefRW<Moving> сам фильтрует: задача получает только идущих.
        [BurstCompile]
        private partial struct MoveJob : IJobEntity
        {
            private const float CornerReached = 0.1f;

            public float Dt;
            public float MaxTurn;

            private void Execute(ref LocalTransform transform, ref PathState state, ref Velocity velocity,
                in MoveSpeed speed, in DynamicBuffer<PathPoint> path, EnabledRefRW<Moving> moving)
            {
                if (path.Length == 0)
                {
                    Arrive(ref velocity, moving);
                    return;
                }

                var corner = path[state.Index].Value;
                var delta = corner - transform.Position;
                delta.y = 0f;
                var distance = math.length(delta);
                if (distance < CornerReached)
                {
                    if (state.Index < path.Length - 1)
                        state.Index++;
                    else
                        Arrive(ref velocity, moving);
                    return;
                }

                var direction = delta / distance;
                var step = math.min(speed.Value * Dt, distance);
                var position = transform.Position + direction * step;
                position.y = MoveTowards(transform.Position.y, corner.y, step);

                var target = quaternion.LookRotationSafe(direction, math.up());
                var angle = math.angle(transform.Rotation, target);
                var rotation = angle <= MaxTurn ? target : math.slerp(transform.Rotation, target, MaxTurn / angle);

                transform = LocalTransform.FromPositionRotation(position, rotation);
                velocity.Value = speed.Value;
            }

            private static void Arrive(ref Velocity velocity, EnabledRefRW<Moving> moving)
            {
                velocity.Value = 0f;
                moving.ValueRW = false; // переключить бит можно прямо из параллельной задачи
            }

            private static float MoveTowards(float current, float target, float maxDelta)
            {
                return math.abs(target - current) <= maxDelta ? target : current + math.sign(target - current) * maxDelta;
            }
        }
    }
}
