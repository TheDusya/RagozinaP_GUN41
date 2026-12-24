using EcsWebinar.Proto.Core;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace EcsWebinar.Proto.Movement
{
    public sealed class PushSystem : IProtoRunSystem
    {
        [DI] private readonly CoreAspect core = default;
        [DI] private readonly ProtoIt unitIt = new(It.Inc<Position, PlayerUnit>());
        private const float Radius = 0.4f;
        private const float DistEps = 0.0001f;
        private readonly List<ProtoEntity> entities = new();
        private readonly List<Vector3> positions = new();

        public void Run()
        {
            entities.Clear();
            positions.Clear();
            foreach (var e in unitIt)
            {
                entities.Add(e);
                positions.Add(core.PositionPool.Get(e).Value);
            }
            var count = entities.Count;
            if (count < 2)
                return;
            for (var i = 0; i < count; i++)
                for (var j = i + 1; j < count; j++)
                {
                    var delta = positions[j] - positions[i];
                    delta.y = 0f;
                    var distance = delta.magnitude;

                    if (distance >= Radius || distance < DistEps)
                        continue;

                    var push = delta / distance * ((Radius - distance) * 0.5f);
                    positions[i] -= push;
                    positions[j] += push;
                }

            for (var i = 0; i < count; i++)
            {
                ref var pos = ref core.PositionPool.Get(entities[i]);
                pos.Value = positions[i];
                if (NavMesh.SamplePosition(pos.Value, out var hit, Radius, NavMesh.AllAreas))
                    pos.Value = hit.position;
            }
        }
    }
}