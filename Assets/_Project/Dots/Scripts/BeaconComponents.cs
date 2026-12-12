using EcsWebinar.Shared.Beacon;
using Unity.Entities;

namespace EcsWebinar.Dots
{
    public struct BeaconLifetime : IComponentData { public float Remaining; }

    // Cleanup-компонент переживает DestroyEntity: сущность остаётся только с ним,
    // и система вида успевает вернуть GameObject в пул, а потом снимает компонент.
    public struct BeaconViewHandle : ICleanupComponentData { public int Value; }

    // Настройки — unmanaged-синглтон: их читает Burst-система.
    public struct BeaconSettings : IComponentData { public float Lifetime; }

    public class BeaconPoolRef : IComponentData
    {
        public BeaconViewPool Value;
    }
}
