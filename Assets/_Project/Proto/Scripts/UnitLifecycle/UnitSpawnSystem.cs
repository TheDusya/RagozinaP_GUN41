using EcsWebinar.Proto.Core;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;
using UnityEngine.AI;
using static EcsWebinar.Proto.Assets._Project.Proto.Scripts.UnitLifecycle.UnitLifecycleComponents;

namespace EcsWebinar.Proto.UnitLifecycle
{
    // «Ручное запекание» (в DOTS — Baker). Только компоненты ядра: свои компоненты фичи
    // навешивают сами (MovementInitSystem, StepsInitSystem).
    public sealed class UnitSpawnSystem : IProtoInitSystem, IProtoRunSystem
    {
        private const float searchRadius = 10f;
        [DI] private readonly CoreAspect core = default;
        [DI] private readonly UnitViewPool unitViewPool = default;
        [DI] private readonly SceneUnits sceneUnits = default;
        [DI] private readonly ProtoItExc newUnitsIt = new(It.Inc<PlayerUnit>(), It.Exc<UnitViewRef>());
        [DI] private readonly ProtoIt despawnIt = new(It.Inc<DespawnOrder>());

        public void Init(IProtoSystems systems)
        {
            foreach (var view in sceneUnits.Views)
            {
                core.PositionPool.NewEntity(out var e).Value = view.transform.position;
                core.RotationPool.Add(e).Value = view.transform.rotation;
                core.PlayerUnitPool.Add(e);
                ref var viewRef = ref core.ViewPool.Add(e);
                viewRef.Value = view;
                viewRef.Handle = unitViewPool.RegisterExisting(view);
                view.Entity = core.World().PackEntity(e);
            }
        }
        public void Run()
        {
            foreach (var e in despawnIt)
            {
                if (core.ViewPool.Has(e))
                {
                    var handle = core.ViewPool.Get(e).Handle;
                    unitViewPool.Hide(handle);
                }
                core.World().DelEntity(e);
            }

            foreach (var e in newUnitsIt)
            {
                if (!TryGetAnyPoint(Vector3.zero, searchRadius, out var pos))
                    continue;
                var handle = unitViewPool.Show(pos, out var view);
                if (handle == 0)
                    continue;
                core.PositionPool.GetOrAdd(e).Value = pos;
                core.RotationPool.Add(e).Value = default;
                ref var viewRef = ref core.ViewPool.GetOrAdd(e);
                viewRef.Handle = handle;
                viewRef.Value = view;
            }
        }

        public static bool TryGetAnyPoint(Vector3 around, float searchRadius, out Vector3 result)
        {
            var dir = Random.insideUnitCircle * searchRadius;
            var candidate = around + new Vector3(dir.x, 0f, dir.y);
            if (NavMesh.SamplePosition(candidate, out var hit, searchRadius, NavMesh.AllAreas))
            {
                result = hit.position;
                return true;
            }
            Debug.Log("Random point fail!");
            result = around;
            return false;
        }
    }
}
