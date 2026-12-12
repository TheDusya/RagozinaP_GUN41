using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace EcsWebinar.Proto.Core
{
    // «Ручное запекание» (в DOTS — Baker). Только компоненты ядра: свои компоненты фичи
    // навешивают сами (MovementInitSystem, StepsInitSystem).
    public sealed class UnitSpawnSystem : IProtoInitSystem
    {
        [DI] private readonly CoreAspect core = default;
        [DI] private readonly SceneUnits sceneUnits = default;

        public void Init(IProtoSystems systems)
        {
            foreach (var view in sceneUnits.Views)
            {
                // В EcsProto сущность создаётся вместе с первым компонентом.
                core.PositionPool.NewEntity(out var e).Value = view.transform.position;
                core.RotationPool.Add(e).Value = view.transform.rotation;
                core.PlayerUnitPool.Add(e);
                core.ViewPool.Add(e).Value = view;

                view.Entity = core.World().PackEntity(e);
            }
        }
    }
}
