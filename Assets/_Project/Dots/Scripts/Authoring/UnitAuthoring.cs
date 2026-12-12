using Unity.Entities;
using UnityEngine;

namespace EcsWebinar.Dots.Authoring
{
    // Живёт только в SubScene: Baker превращает его в компоненты сущности, сам GameObject в игру не попадает.
    public sealed class UnitAuthoring : MonoBehaviour
    {
        public float MoveSpeed = 3.5f;
        public GameObject ViewPrefab;

        private sealed class Baker : Baker<UnitAuthoring>
        {
            public override void Bake(UnitAuthoring authoring)
            {
                // Dynamic: у сущности будет LocalTransform, его двигают системы.
                var e = GetEntity(TransformUsageFlags.Dynamic);

                AddComponent(e, new MoveSpeed { Value = authoring.MoveSpeed });
                AddComponent<Velocity>(e);
                AddComponent<PlayerUnit>(e);
                AddComponent<StepCounter>(e);
                AddComponent<PathState>(e);
                AddBuffer<PathPoint>(e);

                // Включаемые компоненты добавляем сразу и выключаем: архетип юнита больше не меняется.
                AddDisabled<Moving>(e);
                AddDisabled<MoveRequest>(e);
                AddDisabled<StopRequest>(e);

                AddComponentObject(e, new UnitViewPrefab { Value = authoring.ViewPrefab });
            }

            private void AddDisabled<T>(Entity e) where T : unmanaged, IComponentData, IEnableableComponent
            {
                AddComponent<T>(e);
                SetComponentEnabled<T>(e, false);
            }
        }
    }
}
