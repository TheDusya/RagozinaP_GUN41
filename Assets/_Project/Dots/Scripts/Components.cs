using EcsWebinar.Dots.Bridge;
using EcsWebinar.Shared;
using EcsWebinar.Shared.UI;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace EcsWebinar.Dots
{
    // Позицию и поворот хранит стандартный LocalTransform (Unity.Transforms) — свой компонент не нужен.

    public struct MoveSpeed : IComponentData { public float Value; }
    public struct Velocity : IComponentData { public float Value; }
    public struct PlayerUnit : IComponentData { }
    public struct StepCounter : IComponentData { public int Value; }

    public struct PathState : IComponentData { public int Index; }

    // Короткий путь (до InlineCapacity углов) хранится прямо в чанке, длинный уходит в отдельную память.
    [InternalBufferCapacity(InlineCapacity)]
    public struct PathPoint : IBufferElementData
    {
        public const int InlineCapacity = 8;

        public float3 Value;
    }

    // Включаемые компоненты: добавить/удалить компонент — переезд в другой архетип (структурное изменение),
    // а переключить бит дёшево и можно из параллельной задачи. Поэтому приказы и «идёт» — биты.

    public struct Moving : IComponentData, IEnableableComponent { }
    public struct MoveRequest : IComponentData, IEnableableComponent { public float3 Point; }
    public struct StopRequest : IComponentData, IEnableableComponent { }

    // Managed-компоненты (class) — ссылки на объекты Unity, Burst их не видит.

    public class UnitViewPrefab : IComponentData
    {
        public GameObject Value;
    }

    public class UnitViewRef : IComponentData
    {
        public Transform Transform;
        public UnitAnimator Animator;
        public FootstepCounter Footsteps;
    }

    // Сервисы сцены: по компоненту на сервис, все на одной сущности-скоупе (DotsServicesInstaller).
    public struct SceneScope : IComponentData
    {
    }

    public class PointerRef : IComponentData
    {
        public PointerInput Value;
    }

    public class StatusViewRef : IComponentData
    {
        public IUnitStatusView Value;
    }

    public class SpeedViewRef : IComponentData
    {
        public ISpeedControlView Value;
    }

    public class StopViewRef : IComponentData
    {
        public IStopCommandView Value;
    }

    public class MarkerRef : IComponentData
    {
        public ClickMarker Value;
    }

    public class PathRef : IComponentData
    {
        public PathService Value;
    }

    public class ViewsRootRef : IComponentData
    {
        public Transform Value;
    }
}
