using EcsWebinar.Proto.Assets._Project.Proto.Scripts.Selection;
using EcsWebinar.Proto.Core;
using EcsWebinar.Proto.UnitLifecycle;
using EcsWebinar.Shared;
using EcsWebinar.Shared.UI;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace EcsWebinar.Proto.Movement
{
    // Только ввод -> данные: что делать с запросом, решают другие системы.
    // Скорость — настройка игрока, пишем сразу: запрос-компонент был бы лишним звеном.
    public sealed class PlayerInputSystem : IProtoRunSystem
    {
        [DI] private readonly CoreAspect core = default;
        [DI] private readonly MovementAspect move = default;
        [DI] private readonly PointerInput pointer = default;
        [DI] private readonly IStopCommandView stopView = default;
        [DI] private readonly ISpawnCommandView spawnView = default;
        [DI] private readonly IDespawnCommandView despawnView = default;
        [DI] private readonly ISpeedControlView speedView = default;

        [DI] private readonly ProtoIt playerIt = new(It.Inc<PlayerUnit, MoveSpeed, Selected>());
        private const float Spacing = 1f;
        private readonly List<ProtoEntity> selectedBuffer = new();

        public void Run()
        {
            var clicked = pointer.TryGetRightClick(out var point);
            var stop = stopView.ConsumeStopClick();
            var spawn = spawnView.ConsumeSpawnClick();
            var despawn = despawnView.ConsumeDespawnClick();
            var speedChanged = speedView.TryConsumeSpeedChange(out var speed);

            selectedBuffer.Clear();
            foreach (var e in playerIt)
                selectedBuffer.Add(e);
            if (spawn)
            {
                core.PlayerUnitPool.NewEntity();
                Debug.Log("spaawwn");
            }
            foreach (var e in playerIt)
            {
                if (speedChanged)
                    move.MoveSpeedPool.Get(e).Value = speed;
                if (stop)
                {
                    move.StopOrderPool.GetOrAdd(e);
                    continue;
                }
                if (clicked)
                {
                    var target = TryGetFormationTarget(e, point);
                    move.MoveOrderPool.GetOrAdd(e).Point = target;
                }
                if (despawn)
                    core.DespawnPool.Add(e);
            }
        }

        private Vector3 TryGetFormationTarget(ProtoEntity e, Vector3 clickPoint)
        {
            int index = selectedBuffer.IndexOf(e);
            if (index < 0)
                return clickPoint;
            int count = selectedBuffer.Count;
            Vector3 center = Vector3.zero;
            foreach (var s in selectedBuffer)
                center += core.PositionPool.Get(s).Value;
            center /= count;
            
            Vector3 forward = clickPoint - center;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.0001f)
                forward = Vector3.forward;
            forward.Normalize();
            
            int columns = Mathf.CeilToInt(Mathf.Sqrt(count));
            int row = index / columns;
            int column = index % columns;

            var offset = new Vector3((column - (columns - 1)*0.5f) * Spacing, 0f, -row*Spacing);
            var target = clickPoint + Quaternion.LookRotation(forward)*offset;
            if (NavMesh.SamplePosition(target, out var hit, 2f, NavMesh.AllAreas))
                target = hit.position;

            return target;
        }
    }
}