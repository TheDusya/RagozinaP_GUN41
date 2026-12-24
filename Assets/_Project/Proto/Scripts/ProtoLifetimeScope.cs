using EcsWebinar.Proto.UnitLifecycle;
using EcsWebinar.Shared;
using EcsWebinar.Shared.Beacon;
using EcsWebinar.Shared.UI;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace EcsWebinar.Proto
{
    public sealed class ProtoLifetimeScope : LifetimeScope
    {
        [SerializeField] private PointerInput pointerInput;
        [SerializeField] private UnitHud hud;
        [SerializeField] private ClickMarker clickMarker;
        [SerializeField] private SelectionBox selectionBox;
        [SerializeField] private BeaconViewPool beaconViewPool;
        [SerializeField] private UnitViewPool unitViewPool;
        [SerializeField] private BeaconConfig beaconConfig;
        [SerializeField] private ProtoUnitView[] units;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponent(pointerInput);
            builder.RegisterComponent(hud.Status).As<IUnitStatusView>();
            builder.RegisterComponent(hud.Speed).As<ISpeedControlView>();
            builder.RegisterComponent(hud.Stop).As<IStopCommandView>();
            builder.RegisterComponent(hud.Spawn).As<ISpawnCommandView>();
            builder.RegisterComponent(hud.Despawn).As<IDespawnCommandView>();
            builder.RegisterComponent(clickMarker);
            builder.RegisterComponent(selectionBox);
            builder.RegisterComponent(beaconViewPool);
            builder.RegisterComponent(unitViewPool);
            builder.RegisterInstance(beaconConfig);
            builder.Register<PathService>(Lifetime.Singleton);
            builder.RegisterInstance(new SceneUnits(units));

            builder.RegisterEntryPoint<ProtoEcsRunner>();
        }
    }

    public sealed class SceneUnits
    {
        public readonly ProtoUnitView[] Views;

        public SceneUnits(ProtoUnitView[] views)
        {
            Views = views;
        }
    }
}
