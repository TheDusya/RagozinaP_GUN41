using System;
using EcsWebinar.Shared;
using EcsWebinar.Shared.Beacon;
using EcsWebinar.Shared.UI;
using Unity.Entities;
using UnityEngine;
using VContainer.Unity;

namespace EcsWebinar.Dots.Bridge
{
    // Сервисы уходят в мир сущностью-скоупом, по managed-компоненту на сервис: система требует только
    // нужные (RequireForUpdate) и спит, пока скоупа нет.
    public sealed class DotsServicesInstaller : IStartable, IDisposable
    {
        private readonly PointerInput pointerInput;
        private readonly IUnitStatusView statusView;
        private readonly ISpeedControlView speedView;
        private readonly IStopCommandView stopView;
        private readonly ClickMarker clickMarker;
        private readonly PathService pathService;
        private readonly Transform viewsRoot;
        private readonly BeaconViewPool beaconViewPool;
        private readonly BeaconConfig beaconConfig;

        private Entity scope;

        public DotsServicesInstaller(PointerInput pointerInput, IUnitStatusView statusView,
            ISpeedControlView speedView, IStopCommandView stopView, ClickMarker clickMarker, PathService pathService,
            Transform viewsRoot, BeaconViewPool beaconViewPool, BeaconConfig beaconConfig)
        {
            this.pointerInput = pointerInput;
            this.statusView = statusView;
            this.speedView = speedView;
            this.stopView = stopView;
            this.clickMarker = clickMarker;
            this.pathService = pathService;
            this.viewsRoot = viewsRoot;
            this.beaconViewPool = beaconViewPool;
            this.beaconConfig = beaconConfig;
        }

        public void Start()
        {
            var world = World.DefaultGameObjectInjectionWorld;
            if (world == null)
                return;

            var entityManager = world.EntityManager;
            scope = entityManager.CreateEntity(typeof(SceneScope));
            entityManager.SetName(scope, "SceneScope");
            entityManager.AddComponentObject(scope, new PointerRef { Value = pointerInput });
            entityManager.AddComponentObject(scope, new StatusViewRef { Value = statusView });
            entityManager.AddComponentObject(scope, new SpeedViewRef { Value = speedView });
            entityManager.AddComponentObject(scope, new StopViewRef { Value = stopView });
            entityManager.AddComponentObject(scope, new MarkerRef { Value = clickMarker });
            entityManager.AddComponentObject(scope, new PathRef { Value = pathService });
            entityManager.AddComponentObject(scope, new ViewsRootRef { Value = viewsRoot });
            entityManager.AddComponentObject(scope, new BeaconPoolRef { Value = beaconViewPool });
            entityManager.AddComponentData(scope, new BeaconSettings { Lifetime = beaconConfig.Lifetime });
        }

        public void Dispose()
        {
            var world = World.DefaultGameObjectInjectionWorld;
            if (world == null || !world.IsCreated)
                return;

            if (world.EntityManager.Exists(scope))
                world.EntityManager.DestroyEntity(scope);
        }
    }
}
