 using EcsWebinar.Proto.Core;
using EcsWebinar.Shared;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace EcsWebinar.Proto.Movement
{
    // Меняем только данные — Transform догонит их в ViewSyncSystem.
    public sealed class MovementSystem : IProtoRunSystem
    {
        private const float CornerReached = 0.1f;
        private const float TurnSpeed = 720f;

        [DI] private readonly CoreAspect core = default;
        [DI] private readonly MovementAspect move = default;
        [DI] private readonly ProtoIt movingIt = new(It.Inc<MovePath, Position, Rotation, MoveSpeed, Velocity>());

        public void Run()
        {
            var dt = Time.deltaTime;
            foreach (var e in movingIt)
            {
                ref var path = ref move.MovePathPool.Get(e);
                ref var position = ref core.PositionPool.Get(e);
                ref var rotation = ref core.RotationPool.Get(e);
                var speed = move.MoveSpeedPool.Get(e).Value;

                var corner = path.Corners[path.Index];
                var distance = PathService.FlatDistance(position.Value, corner);
                if (distance < CornerReached)
                {
                    if (path.Index < path.Count - 1)
                    {
                        path.Index++;
                        continue;
                    }

                    move.MovePathPool.Del(e);
                    move.VelocityPool.Get(e).Value = 0f;
                    move.ArrivedPool.GetOrAdd(e);
                    continue;
                }

                var step = Mathf.Min(speed * dt, distance);
                var direction = corner - position.Value;
                direction.y = 0f;
                direction.Normalize();

                position.Value += direction * step;
                position.Value.y = Mathf.MoveTowards(position.Value.y, corner.y, step);
                rotation.Value = Quaternion.RotateTowards(rotation.Value, Quaternion.LookRotation(direction), TurnSpeed * dt);
                move.VelocityPool.Get(e).Value = speed;
            }
        }
    }
}
