using System;
using EcsWebinar.Proto.Assets._Project.Proto.Scripts.Selection;
using EcsWebinar.Proto.Beacon;
using EcsWebinar.Proto.Core;
using EcsWebinar.Proto.Movement;
using EcsWebinar.Proto.Presentation;
using EcsWebinar.Proto.Steps;
using EcsWebinar.Shared;
using EcsWebinar.Shared.Beacon;
using EcsWebinar.Shared.UI;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Leopotam.EcsProto.Unity;
using UnityEngine;
using VContainer.Unity;

namespace EcsWebinar.Proto
{
    // Сервисы — из контейнера в конструктор, в мир — через AddService; дальше системы берут их через [DI].
    public sealed class ProtoEcsRunner : IStartable, ITickable, IDisposable
    {
        private readonly PointerInput pointerInput;
        private readonly IUnitStatusView statusView;
        private readonly ISpeedControlView speedView;
        private readonly IStopCommandView stopView;
        private readonly ClickMarker clickMarker;
        private readonly SelectionBox selectionBox;
        private readonly PathService pathService;
        private readonly SceneUnits units;
        private readonly BeaconViewPool beaconViewPool;
        private readonly BeaconConfig beaconConfig;

        private ProtoWorld world;
        private IProtoSystems systems;

        public ProtoEcsRunner(PointerInput pointerInput, IUnitStatusView statusView, ISpeedControlView speedView,
            IStopCommandView stopView, ClickMarker clickMarker, SelectionBox selectionBox, PathService pathService, SceneUnits units,
            BeaconViewPool beaconViewPool, BeaconConfig beaconConfig)
        {
            this.pointerInput = pointerInput;
            this.statusView = statusView;
            this.speedView = speedView;
            this.stopView = stopView;
            this.clickMarker = clickMarker;
            this.selectionBox = selectionBox;
            this.pathService = pathService;
            this.units = units;
            this.beaconViewPool = beaconViewPool;
            this.beaconConfig = beaconConfig;
        }

        public void Start()
        {
            var modules = new ProtoModules(
                new AutoInjectModule(injectToServices: true), // заполняет поля [DI] в системах
                new UnityModule(),                            // ProtoUnityAction и отладка мира в Hierarchy
                // Зависимость — раньше зависимого.
                new CoreModule(),
                new MovementModule(),
                new StepsModule(),
                new BeaconModule(),
                new SelectionModule(),
                new PresentationModule());

            world = new ProtoWorld(modules.BuildAspect());
            systems = new ProtoSystems(world);
            systems
                .AddModule(modules.BuildModule())
                // Ключ — тип, под которым их ищет [DI].
                .AddService(pointerInput)
                .AddService(statusView, typeof(IUnitStatusView))
                .AddService(speedView, typeof(ISpeedControlView))
                .AddService(stopView, typeof(IStopCommandView))
                .AddService(clickMarker)
                .AddService(selectionBox)
                .AddService(pathService)
                .AddService(units)
                .AddService(beaconViewPool)
                .AddService(beaconConfig)
                .Init();
        }

        public void Tick()
        {
            systems?.Run();
        }

        public void Dispose()
        {
            systems?.Destroy();
            systems = null;
            world?.Destroy();
            world = null;
        }
    }
}
