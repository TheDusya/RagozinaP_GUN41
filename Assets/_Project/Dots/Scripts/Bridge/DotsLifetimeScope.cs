using EcsWebinar.Shared;
using EcsWebinar.Shared.Beacon;
using EcsWebinar.Shared.UI;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace EcsWebinar.Dots.Bridge
{
    // Системы DOTS создаёт сам Unity, контейнер в них не внедряет: сервисы в мир кладёт DotsServicesInstaller.
    public sealed class DotsLifetimeScope : LifetimeScope
    {
        [SerializeField] private PointerInput pointerInput;
        [SerializeField] private UnitHud hud;
        [SerializeField] private ClickMarker clickMarker;
        [SerializeField] private Transform viewsRoot;
        [SerializeField] private BeaconViewPool beaconViewPool;
        [SerializeField] private BeaconConfig beaconConfig;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponent(pointerInput);
            builder.RegisterComponent(hud.Status).As<IUnitStatusView>();
            builder.RegisterComponent(hud.Speed).As<ISpeedControlView>();
            builder.RegisterComponent(hud.Stop).As<IStopCommandView>();
            builder.RegisterComponent(clickMarker);
            builder.RegisterComponent(beaconViewPool);
            builder.RegisterInstance(beaconConfig);
            builder.Register<PathService>(Lifetime.Singleton);

            builder.RegisterEntryPoint<DotsServicesInstaller>().WithParameter(viewsRoot);
        }
    }
}
