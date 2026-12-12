using EcsWebinar.Dots.Bridge;
using EcsWebinar.Shared;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace EcsWebinar.Dots.Systems
{
    // Animator в Entities нет: данные — в сущности, картинка — на GameObject-компаньоне.
    [UpdateInGroup(typeof(PresentationSystemGroup), OrderFirst = true)]
    public partial class UnitViewSpawnSystem : SystemBase
    {
        protected override void OnCreate()
        {
            RequireForUpdate<ViewsRootRef>();
        }

        protected override void OnUpdate()
        {
            var root = SystemAPI.ManagedAPI.GetSingleton<ViewsRootRef>().Value;

            // Добавление компонента — структурное изменение: посреди перебора нельзя, поэтому сначала собираем.
            var pending = new NativeList<Entity>(Allocator.Temp);
            foreach (var (_, entity) in SystemAPI.Query<UnitViewPrefab>().WithNone<UnitViewRef>().WithEntityAccess())
            {
                pending.Add(entity);
            }

            foreach (var entity in pending)
            {
                var prefab = EntityManager.GetComponentObject<UnitViewPrefab>(entity).Value;
                var transform = EntityManager.GetComponentData<LocalTransform>(entity);
                var view = Object.Instantiate(prefab, transform.Position, transform.Rotation, root);
                view.name = $"UnitView_{entity.Index}";

                EntityManager.AddComponentObject(entity, new UnitViewRef
                {
                    Transform = view.transform,
                    Animator = view.GetComponentInChildren<UnitAnimator>(),
                    Footsteps = view.GetComponentInChildren<FootstepCounter>()
                });
            }
        }
    }

    [UpdateInGroup(typeof(PresentationSystemGroup))]
    [UpdateAfter(typeof(UnitViewSpawnSystem))]
    public partial class UnitViewSyncSystem : SystemBase
    {
        protected override void OnUpdate()
        {
            // Чтение LocalTransform само дождётся задачи MovementSystem.
            foreach (var (view, transform, velocity, steps) in SystemAPI
                         .Query<UnitViewRef, RefRO<LocalTransform>, RefRO<Velocity>, RefRW<StepCounter>>())
            {
                view.Transform.SetPositionAndRotation(transform.ValueRO.Position, transform.ValueRO.Rotation);
                view.Animator.SetSpeed(velocity.ValueRO.Value);
                steps.ValueRW.Value += view.Footsteps.Take();
            }
        }
    }
}
